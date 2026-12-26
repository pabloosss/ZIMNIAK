using UnityEngine;
using static Potato.Words;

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
            f.riding=false;
            HoldVacuum();
            yard=new Yard(scene,game,paint,cratePrefab);
            ShowPicture();
            var player=new GameObject("Gracz").transform;
            player.SetParent(scene,false);
            player.position=new Vector3(Mathf.Clamp(f.playerX,Map.West+.6f,Map.East-.6f),.09f,Mathf.Clamp(f.playerZ,Map.South+.55f,Map.North-.55f));
            // The hall may have grown over the place where the farm was saved.
            if(yard.OnBelt(player.position)) player.position=Yard.Passage(player.position);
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
            rescued=game.Rescued;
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
                ShowPage(UpgradePage);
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
            AudioListener.volume=focused || !quietAway?volume:0;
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
            LanguageTick();
            if(CatchKey()) return;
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
            if((panel==Panel.Store || panel==Panel.Goods) && (Keys.Down(Act.Use) || Keys.Down(Act.Shop))) { Open(Panel.Play); return; }
            if(escape)
            {
                Open(panel==Panel.Play || panel==Panel.Options?Panel.Pause:Panel.Play);
                return;
            }
            if(Keys.Down(Act.Pause)) { Pause(!paused); return; }
            if(panel==Panel.Play && Keys.Down(Act.Shop)) { Open(Panel.Store); return; }
            if(panel==Panel.Found && (Keys.Down(Act.Use) || Input.GetKeyDown(KeyCode.Space))) { Open(Panel.Play); return; }
            bool playing=panel==Panel.Play;
            if(panel==Panel.Store && shopPage==UpgradePage) UpgradesTick(Mathf.Min(.1f,Time.unscaledDeltaTime));
            if(paused) return;
            if(playing) TipKeys();
            float dt=Mathf.Min(.1f,Time.deltaTime);
            PopupsTick(dt);
            WatchMissions(dt);
            WatchChronicle(dt);
            game.Tick(dt);
            WatchGuard();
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
        // What the key does at a thing without a next level. False when nothing has happened.
        bool Use(Target t)
        {
            switch(t.kind)
            {
                case Kind.Sale: return SellChest();
                case Kind.Outbox:
                    if(!f.workshop) return false;
                    Open(Panel.Goods);
                    return true;
                case Kind.Gate: case Kind.Station:
                    if(Dear(game.StationCost) || t.kind==Kind.Station && t.index>f.steps) return false;
                    return BuyStation();
                case Kind.Field: return BuyHere(FirstField+t.index);
                case Kind.Tractor:
                    if(!f.HasTractor) return false;
                    Mount();
                    return false;
                case Kind.Land:
                    if(Dear(game.LandCost) || !game.BuyLand()) return false;
                    sound.Fanfare();
                    Notify(L("Nowe wielkie pole!   Masz ")+L(Effect(LandCard,f.Fields)));
                    RefreshTips();
                    Save(false);
                    return true;
                case Kind.Board:
                    Open(Panel.Store);
                    ShowPage(TownPage);
                    return true;
                case Kind.Keepsake: PickUp(t.index); return true;
                case Kind.Vault: UseVault(); return true;
                case Kind.Bell: return RingBell();
                case Kind.Prize:
                    int bonus=game.CatchPrize();
                    if(bonus==0) return false;
                    yard.Sparkle(t.transform.position,1);
                    sound.Fanfare();
                    Pop(t.transform.position+Vector3.up*.3f,"+"+Zl(bonus),yellow,40,Icon.Golden);
                    return true;
                default: return false;
            }
        }
        // Says how much is missing.
        bool Dear(int price)
        {
            if(f.cash>=price) return false;
            Notify(L("Brakuje ")+Zl(price-f.cash));
            sound.Deny();
            return true;
        }
        bool RingBell()
        {
            if(!game.Ring()) { Notify(f.Ringing?"Dzwon już dzwoni":L("Dzwon odpoczywa jeszcze ")+Mathf.CeilToInt(f.bellRest)+" s"); return false; }
            sound.Bell();
            yard.RingBell();
            Notify(L("Wszyscy na pole!   Przez ")+Farm.BellSeconds(f.Rank(Farm.Bell))+L(" s wszystko idzie dwa razy szybciej"));
            return true;
        }
        // The guard drone has caught something that the player was too late for.
        int rescued;
        void WatchGuard()
        {
            if(game.Rescued==rescued) return;
            rescued=game.Rescued;
            sound.Coin(3);
            Pop(yard.GuardSpot,"+"+Zl(game.ChanceWon),yellow,34,(Icon)Farm.Guard);
        }
    }
}
