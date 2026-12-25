using UnityEngine;

namespace Potato
{
    public sealed partial class Ranch : MonoBehaviour
    {
        [SerializeField] Products products = null;
        [SerializeField] Recipes recipes = null;
        [SerializeField] Machines machines = null;
        [SerializeField] Progress growth = null;
        [SerializeField] Material paint = null;
        [SerializeField] GameObject cratePrefab = null;
        Farm f;
        Rules rules;
        Business game;
        Yard yard;
        Foley sound;
        Camera eye;
        CharacterController body;
        Transform scene;
        Target aim,last;
        float progress,saveClock,noticeLeft;
        string notice="",lastAction="";
        enum Panel { Play, Store, Pause, Options, Title, Farms, Credits, Intro, Chronicle, Found, Ending, Goods }
        Panel panel;
        // Only the pause button stops the farm. The shop and the menu do not.
        bool waitRelease, canSave, saveOk, paused;
        const float Reach=3.35f;

        void Start()
        {
            rules=new Rules(products.items,machines.items,recipes.items,growth.levels,growth.flavors,growth.land,growth.landGrowth);
            LoadSettings();
            // Positions are set by hand, so the layout pass of OnGUI has nothing to do.
            useGUILayout=false;
            // After a long frame do not make the next ones longer with a pile of physics steps.
            Time.maximumDeltaTime=.1f;
            ShowTitle();
        }
        void Enter(Farm state)
        {
            if(scene)
            {
                scene.gameObject.SetActive(false);
                yard.Dispose();
                Destroy(scene.gameObject);
            }
            scene=new GameObject("Gospodarstwo").transform;
            scene.SetParent(transform,false);
            f=state; game=new Business(f,rules);
            yard=new Yard(scene,game,paint,cratePrefab);
            yard.Detail(detail);
            var player=new GameObject("Gracz").transform;
            player.SetParent(scene,false);
            player.position=new Vector3(Mathf.Clamp(f.playerX,Map.West+.6f,Map.East-.6f),.09f,Mathf.Clamp(f.playerZ,Map.South+.55f,7));
            player.gameObject.layer=2; // Ignore Raycast. Keep the controller out of interaction probes.
            body=player.gameObject.AddComponent<CharacterController>();
            body.height=1.8f; body.radius=.31f; body.center=Vector3.up*.92f;
            body.stepOffset=.23f; body.minMoveDistance=0;
            eye=new GameObject("Main Camera").AddComponent<Camera>();
            eye.tag="MainCamera";
            eye.transform.SetParent(player,false);
            eye.transform.localPosition=Vector3.up*1.63f;
            eye.nearClipPlane=.034f; eye.farClipPlane=95; eye.fieldOfView=fieldOfView;
            eye.clearFlags=CameraClearFlags.SolidColor;
            Look();
            yard.Hands(eye.transform);
            yard.InitFieldwork();
            yard.BuildAgriculture();
            yard.BuildTrade();
            yard.BuildAssistance();
            yard.MakeRake();
            courierPickup=yard.CourierDeparture;
            intakeHold=0;
            CancelField();
            sound=new Foley(eye.gameObject);
            yard.StartPhysics(body,sound);
            StopCrank();
            gainTime=pickDelay=0;
            UpdateEquipment(0);
            yard.Refresh(eye,0);
            yard.Animate(null,0,false);
            yard.DrawTubers(null);
            shownCash=-1;
            goalNow=game.Advice();
            RefreshTips();
            goalClock=goalPop=0;
            aim=last=null;
            progress=saveClock=noticeLeft=0;
            medals.Clear();
            medalTime=endingIn=0;
            canSave=true;
            paused=false;
            Open(Panel.Play);
        }
        void Open(Panel p)
        {
            CancelField();
            if(p!=Panel.Play)
            {
                StopCrank();
                aim=last=null;
                bucketPick=0;
                yard.ClearSelection();
            }
            if(p==Panel.Store && panel==Panel.Play)
            {
                goalNow=game.Advice();
                RefreshTips();
                ShowPage(TopPage);
            }
            panel=p;
            progress=0;
            waitRelease=true;
            Cursor.lockState=p==Panel.Play?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=p!=Panel.Play;
            Pause(paused);
        }
        void Pause(bool stop)
        {
            paused=stop;
            waitRelease=true;
            Time.timeScale=stop?0:1;
            AudioListener.pause=stop;
        }
        void Notify(string msg) { notice=msg; noticeLeft=3.1f; }
        // With a message or while closing, wait for the disk. Otherwise files are written in the background.
        void Save(bool message,bool closing=false)
        {
            if(!canSave || f==null) return;
            yard.Snapshot();
            bool ok=saveOk=SaveGame.Write(f,message || closing);
            saveClock=0;
            if(message || !ok) Notify(ok?"Zapisano gospodarstwo":"Błąd zapisu gry");
        }
        void Load()
        {
            var data=SaveGame.Load(SaveGame.Slot);
            if(data==null) { Notify("Brak poprawnego zapisu"); return; }
            Enter(data);
            Notify("Wczytano gospodarstwo");
        }
        void OnApplicationQuit() => Save(false,true);
        void OnApplicationPause(bool paused) { if(paused) Save(false,true); }
        void OnApplicationFocus(bool focused)
        {
            if(!focused && scene && panel==Panel.Play) Open(Panel.Pause);
        }
        void OnDestroy()
        {
            yard?.Dispose();
            Cursor.lockState=CursorLockMode.None;
            Cursor.visible=true;
            Time.timeScale=1;
            AudioListener.pause=false;
        }
        void Look()
        {
            body.transform.rotation=Quaternion.Euler(0,f.yaw,0);
            eye.transform.localRotation=Quaternion.Euler(f.pitch,0,0);
        }
        void Update()
        {
            if(!scene) return;
            noticeLeft-=Time.unscaledDeltaTime;
            if(SaveGame.TakeFailure()) Notify("Błąd zapisu gry");
            if(pending!=null)
            {
                if(--pendingFrames>0) return;
                var work=pending;
                pending=null;
                work();
                return;
            }
            bool escape=Input.GetKeyDown(KeyCode.Escape);
            if(atTitle)
            {
                if(escape && panel!=Panel.Title) { Open(Panel.Title); deleting=-1; }
                TitleTick(Mathf.Min(.1f,Time.deltaTime));
                return;
            }
            if(panel==Panel.Intro)
            {
                if(escape) EndIntro();
                else IntroTick(Mathf.Min(.1f,Time.deltaTime));
                return;
            }
            WatchCash(Time.unscaledDeltaTime);
            if(panel==Panel.Ending) EndingTick(Time.unscaledDeltaTime);
            if((panel==Panel.Store || panel==Panel.Goods) && Input.GetKeyDown(KeyCode.E)) { Open(Panel.Play); return; }
            if(escape)
            {
                Open(panel==Panel.Play || panel==Panel.Options?Panel.Pause:Panel.Play);
                return;
            }
            if(Input.GetKeyDown(KeyCode.P)) { Pause(!paused); return; }
            if(Input.GetKeyDown(KeyCode.K)) { StaffWindow(); return; }
            if(Input.GetKeyDown(KeyCode.J)) { Open(panel==Panel.Chronicle?Panel.Play:Panel.Chronicle); return; }
            if(panel==Panel.Found && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))) { Open(Panel.Play); return; }
            bool playing=panel==Panel.Play;
            if(playing && Input.GetKeyDown(KeyCode.F9)) { Load(); return; }
            if(playing && Input.GetKeyDown(KeyCode.F5)) Save(true);
            if(paused) return;
            if(playing) TipKeys();
            if(playing && f.owns[Farm.Bell] && Input.GetKeyDown(KeyCode.B)) RingBell();
            float dt=Mathf.Min(.1f,Time.deltaTime);
            gainTime-=dt;
            WatchMissions(dt);
            WatchChronicle(dt);
            game.Tick(dt);
            WatchBeetles();
            yard.Work(dt);
            if(playing) Explore(dt);
            else yard.Animate(null,0,false);
            game.TickAgriculture(dt,workingBed);
            game.TickStaff(dt,workingBed);
            AutomationTick(dt);
            yard.Refresh(eye,dt);
            UpdateEquipment(dt);
            yard.DrawTubers(aim);
            LineSounds();
            saveClock+=dt;
            if(saveClock>45) Save(false);
        }

        void UpdateEquipment(float dt)
        {
            yard.AgricultureView(dt);
            yard.TradeView(dt);
            yard.AssistanceView(dt,panel==Panel.Play?aim:null);
        }

        void Drop()
        {
            // Try the spot under the reticle, then a short arc around it on the player's side.
            Vector3 origin=body.transform.position;
            origin.y=.36f;
            var view=eye.transform;
            float reach=view.forward.y<-.12f
                ?Mathf.Clamp(view.position.y*Vector3.ProjectOnPlane(view.forward,Vector3.up).magnitude/-view.forward.y,.78f,2.2f)
                :1.14f;
            for(int i=0;i<9;i++)
            {
                float distance=i<3?reach:i<6?1.12f:.76f;
                float angle=(i%3==0?0:i%3==1?1:-1)*(i<3?19:i<6?33:57);
                Vector3 dir=Quaternion.AngleAxis(angle,Vector3.up)*body.transform.forward;
                Vector3 point=origin+dir*distance;
                if(!Map.Inside(point.x,point.z,-.52f) || point.z>7) continue;
                if(Physics.CheckBox(point,new Vector3(.29f,.31f,.29f),Quaternion.identity,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide)) continue;
                if(Physics.SphereCast(origin,.13f,dir,out _,distance,Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore)) continue;
                f.bucketX=point.x; f.bucketZ=point.z; f.carrying=false;
                Notify("E   Podnieś wiadro      •      LPM   Wyjmij ziemniaka");
                return;
            }
            Notify("Wybierz wolne miejsce na ziemi");
        }
        void Use(Target t)
        {
            int i=t.index;
            switch(t.kind)
            {
                case Kind.Bucket: sound.Bucket(f.hand.count); f.carrying=true; break;
                case Kind.Shop: Open(Panel.Store); break;
                case Kind.Truck: UseTruck(); break;
                case Kind.Gate: case Kind.Station: BuyStation(); break;
                case Kind.Board: UseBoard(); break;
                case Kind.Peels:
                    int peelings=f.peels, paid=f.cash;
                    if(!game.SellPeels()) break;
                    sound.Store();
                    Notify("Rolnik zabrał "+(peelings-f.peels)+" obierek   +"+Zl(f.cash-paid));
                    break;
                case Kind.Land:
                    if(!game.BuyLand()) break;
                    sound.Store();
                    Notify("Nowa grządka!   Masz "+Effect(LandCard,f.land));
                    Save(false);
                    break;
                case Kind.Sale:
                    int money=f.cash, orders=f.order;
                    sound.Click();
                    var sold=f.hand;
                    if(game.Sell()) yard.ShowSale(sold);
                    else game.OddJob();
                    Notify((f.order>orders?"Zamówienie zrealizowane!":"Sprzedano")+"   +"+Zl(f.cash-money));
                    break;
                case Kind.Hopper: PourIn(); break;
                case Kind.Basket: FillBasket(i); break;
                case Kind.Keepsake: PickUp(i); break;
                case Kind.Vault: UseVault(); break;
                case Kind.Bell: RingBell(); break;
                case Kind.Prize:
                    int bonus=game.CatchPrize();
                    if(bonus==0) break;
                    yard.Sparkle(t.transform.position,1);
                    sound.Store();
                    Notify("Rekordowa bulwa!   Kolekcjoner płaci   +"+Zl(bonus));
                    break;
            }
        }
        string BellState() => f.Ringing?"Dzwoni jeszcze "+Mathf.CeilToInt(f.bellTime)+" s":f.bellRest>0?"Dzwon odpoczywa   "+Mathf.CeilToInt(f.bellRest)+" s":"Dzwon gotowy";
        void RingBell()
        {
            if(!game.Ring()) { Notify(BellState()); return; }
            sound.Bell();
            yard.RingBell();
            Notify("Wszyscy na pole!   Przez "+Farm.BellSeconds(f.Rank(Farm.Bell))+" s wszystko idzie dwa razy szybciej");
        }
        (string label,float duration) Describe(Target t)
        {
            if(!t) return ("",0);
            int i=t.index;
            if(t.kind==Kind.Potato) return ("Chwyć ziemniaka",.01f);
            if(t.kind==Kind.Cellar || t.kind==Kind.Outbox) return ("Skrzynia",.01f);
            if(t.kind==Kind.Bucket) return (bucketPick>0?"E   Wiadro       LPM   Ziemniak":"Podnieś wiadro",.15f);
            if(t.kind==Kind.Shop) return ("Sklep",.13f);
            if(t.kind==Kind.Sale && f.Quote(rules)==0 && f.Broke) return ("Pomóż rozładować dostawę   +"+Zl(Business.OddPay),3);
            if(t.kind==Kind.Gate) return f.cash>=rules.workshop?("Otwórz garaż z myjką   •   "+Zl(rules.workshop),.1f):
                ("Garaż z myjką "+Zl(rules.workshop)+"   •   brakuje "+Zl(rules.workshop-f.cash),0);
            if(t.kind==Kind.Station)
            {
                string name=rules.recipes[i].station;
                if(i>f.steps) return (name+"   •   najpierw "+rules.recipes[f.steps].station.ToLower(),0);
                return f.cash>=game.StationCost?("Postaw: "+name+"   •   "+Zl(game.StationCost),.1f):
                    (name+" "+Zl(game.StationCost)+"   •   brakuje "+Zl(game.StationCost-f.cash),0);
            }
            if(t.kind==Kind.Land) return f.cash>=game.LandCost?("Kup grządkę   •   "+Zl(game.LandCost),.35f):
                ("Nowa grządka "+Zl(game.LandCost)+"   •   brakuje "+Zl(game.LandCost-f.cash),0);
            if(t.kind==Kind.Board) return (game.HandOffer>=0?"Oddaj paczki z wiadra klientowi":"Umowy z miastem",.15f);
            if(t.kind==Kind.Peels) return game.PeelValue>0?("Oddaj obierki rolnikowi   "+f.peels+" szt.   +"+Zl(game.PeelValue),.25f):
                ("Obierki   "+f.peels+" / "+Farm.PeelBag+(f.Active(Farm.Starch)?"   •   skrobiarnia pracuje":""),0);
            if(t.kind==Kind.Prize) return ("Rekordowa bulwa!   +"+Zl(game.PrizeValue),.01f);
            if(t.kind==Kind.Hopper) return HopperLabel();
            if(t.kind==Kind.Truck) return TruckLabel();
            if(t.kind==Kind.Basket) return BasketLabel(i);
            if(t.kind==Kind.Keepsake) return ("Podnieś: "+Keepsakes.At(i).name.ToLower(),.01f);
            if(t.kind==Kind.Vault) return (game.CanOpenVault?"Otwórz piwnicę dziadka":f.vault?"Przeczytaj list z piwnicy":"Piwnica dziadka   •   pamiątki "+f.KeepsakeCount+" z "+Keepsakes.Count,.1f);
            if(t.kind==Kind.Bell) return game.CanRing?("Zadzwoń   •   pole 2 × szybciej przez "+Farm.BellSeconds(f.Rank(Farm.Bell))+" s",.1f):(BellState(),0);
            if(!f.carrying && t.kind!=Kind.Plot) return ("Najpierw podnieś wiadro",0);
            switch(t.kind)
            {
                case Kind.Plot: return (FieldLabel(i),.01f);
                case Kind.Sale:
                    int price=f.Quote(rules);
                    if(price>0) return ("Sprzedaj   "+ProductName(f.hand)+" × "+f.hand.count+"   +"+Zl(price),.48f);
                    return ("Skup ziemniaków i towaru z taśmy",0);
            }
            return ("",0);
        }
    }
}
