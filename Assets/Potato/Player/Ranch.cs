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
        Target aim;
        float saveClock,noticeLeft;
        string notice="";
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
            HoldVacuum();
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
            courierPickup=yard.CourierDeparture;
            intakeHold=0;
            sound=new Foley(eye.gameObject);
            yard.StartPhysics(body,sound);
            StopCrank();
            StopStream();
            System.Array.Clear(popups,0,popups.Length);
            UpdateEquipment(0);
            yard.Refresh(eye,0);
            yard.Animate(false,0);
            yard.DrawTubers();
            shownCash=-1;
            goalNow=game.Advice();
            RefreshTips();
            goalClock=goalPop=0;
            aim=null;
            saveClock=noticeLeft=0;
            medals.Clear();
            medalTime=endingIn=0;
            canSave=true;
            paused=false;
            Open(Panel.Play);
        }
        void Open(Panel p)
        {
            StopStream();
            Settle();
            if(p!=Panel.Play)
            {
                StopCrank();
                aim=null;
            }
            if(p==Panel.Store && panel==Panel.Play)
            {
                goalNow=game.Advice();
                RefreshTips();
                ShowPage(TreePage);
            }
            panel=p;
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
            if((panel==Panel.Store || panel==Panel.Goods) && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Q))) { Open(Panel.Play); return; }
            if(escape)
            {
                Open(panel==Panel.Play || panel==Panel.Options?Panel.Pause:Panel.Play);
                return;
            }
            if(Input.GetKeyDown(KeyCode.P)) { Pause(!paused); return; }
            if(Input.GetKeyDown(KeyCode.K)) { StaffWindow(); return; }
            if(panel==Panel.Play && Input.GetKeyDown(KeyCode.Q)) { Open(Panel.Store); return; }
            if(Input.GetKeyDown(KeyCode.J)) { Open(panel==Panel.Chronicle?Panel.Play:Panel.Chronicle); return; }
            if(panel==Panel.Found && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))) { Open(Panel.Play); return; }
            bool playing=panel==Panel.Play;
            if(playing && Input.GetKeyDown(KeyCode.F9)) { Load(); return; }
            if(playing && Input.GetKeyDown(KeyCode.F5)) Save(true);
            if(panel==Panel.Store && shopPage==TreePage) TreeTick(Mathf.Min(.1f,Time.unscaledDeltaTime));
            if(paused) return;
            if(playing) TipKeys();
            if(playing && f.owns[Farm.Bell] && Input.GetKeyDown(KeyCode.B)) RingBell();
            float dt=Mathf.Min(.1f,Time.deltaTime);
            PopupsTick(dt);
            WatchMissions(dt);
            WatchChronicle(dt);
            game.Tick(dt);
            WatchBeetles();
            yard.Work(dt);
            if(playing) Explore(dt);
            else yard.Animate(false,dt);
            game.TickAgriculture(dt,workingBed);
            game.TickStaff(dt,workingBed);
            AutomationTick(dt);
            yard.Refresh(eye,dt);
            UpdateEquipment(dt);
            yard.DrawTubers();
            LineSounds();
            saveClock+=dt;
            if(saveClock>45) Save(false);
        }

        void UpdateEquipment(float dt)
        {
            yard.AgricultureView(dt);
            yard.TradeView(dt);
            yard.AssistanceView(dt);
        }

        // Saves from before the vacuum may have a pail on the ground or a potato in the hand.
        void HoldVacuum()
        {
            f.carrying=true;
            if(!f.grip.Present || game.Pocket()) return;
            game.Release(new Loose {x=f.playerX,y=.6f,z=f.playerZ-.5f});
        }
        void Use(Target t)
        {
            int i=t.index;
            switch(t.kind)
            {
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
                    sound.Fanfare();
                    Notify("Nowa grządka!   Masz "+Effect(LandCard,f.land));
                    Save(false);
                    break;
                case Kind.Keepsake: PickUp(i); break;
                case Kind.Vault: UseVault(); break;
                case Kind.Bell: RingBell(); break;
                case Kind.Prize:
                    int bonus=game.CatchPrize();
                    if(bonus==0) break;
                    yard.Sparkle(t.transform.position,1);
                    sound.Fanfare();
                    Pop(t.transform.position+Vector3.up*.3f,"+"+Zl(bonus),yellow,36);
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
            if(t.kind==Kind.Shop) return ("Ulepszenia   •   z każdego miejsca klawiszem  Q",.13f);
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
            if(t.kind==Kind.Board) return ("Umowy z miastem",.15f);
            if(t.kind==Kind.Peels) return game.PeelValue>0?("Oddaj obierki rolnikowi   "+f.peels+" szt.   +"+Zl(game.PeelValue),.25f):
                ("Obierki   "+f.peels+" / "+Farm.PeelBag+(f.Active(Farm.Starch)?"   •   skrobiarnia pracuje":""),0);
            if(t.kind==Kind.Prize) return ("Rekordowa bulwa!   +"+Zl(game.PrizeValue),.01f);
            if(t.kind==Kind.Truck) return TruckLabel();
            if(t.kind==Kind.Keepsake) return ("Podnieś: "+Keepsakes.At(i).name.ToLower(),.01f);
            if(t.kind==Kind.Vault) return (game.CanOpenVault?"Otwórz piwnicę dziadka":f.vault?"Przeczytaj list z piwnicy":"Piwnica dziadka   •   pamiątki "+f.KeepsakeCount+" z "+Keepsakes.Count,.1f);
            if(t.kind==Kind.Bell) return game.CanRing?("Zadzwoń   •   pole 2 × szybciej przez "+Farm.BellSeconds(f.Rank(Farm.Bell))+" s",.1f):(BellState(),0);
            return ("",0);
        }
    }
}
