using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // What lies over the world while playing. Every corner has one job: the goal on the left, money
    // on the right, a chance on top and the tank at the bottom. Whatever has nothing to say is hidden.
    public sealed partial class Ranch
    {
        // The balance counts up to its new value, and each change pops up beside it.
        float shownCash=-1, cashPop;
        int lastCash, cashChange;
        void WatchCash(float dt)
        {
            if(shownCash<0) { shownCash=lastCash=f.cash; cashPop=0; }
            if(f.cash!=lastCash)
            {
                int change=f.cash-lastCash;
                cashChange=cashPop>0 && change>0==cashChange>0?cashChange+change:change;
                cashPop=1.8f;
                lastCash=f.cash;
            }
            cashPop=Mathf.Max(0,cashPop-dt);
            shownCash=Mathf.MoveTowards(shownCash,f.cash,Mathf.Max(20,Mathf.Abs(f.cash-shownCash)*7)*dt);
        }
        void OnGUI()
        {
            if(!scene || !eye) return;
            float scale=Mathf.Min(Screen.width/1250f,Screen.height/760f);
            width=Screen.width/scale; height=Screen.height/scale;
            Paint.Begin(scale);
            if(atTitle && panel!=Panel.Options) TitleGui();
            else if(panel==Panel.Intro) IntroGui();
            else if(panel==Panel.Play)
            {
                if(Paint.Repaint) Overlay();
            }
            else
            {
                Paint.Box(0,0,width,height,new Color(.1f,.05f,.02f,panel==Panel.Store && shopPage==UpgradePage?.6f:paused?.66f:.5f),0);
                if(panel==Panel.Store) Store();
                else if(panel==Panel.Goods) GoodsWindow();
                else if(panel==Panel.Options) Options();
                else if(panel==Panel.Chronicle) ChronicleWindow();
                else if(panel==Panel.Found) Found();
                else if(panel==Panel.Ending) Ending();
                else PauseMenu();
            }
            if(paused && panel!=Panel.Pause && panel!=Panel.Options) PauseSign();
            if(panel==Panel.Play && !atTitle) MedalCard();
            if(noticeLeft>0) Toast();
            if(pending!=null) Waiting();
        }
        void PauseSign()
        {
            // Over the open shop there is room only on the bottom plank.
            bool play=panel==Panel.Play;
            float w=play?380:300, x=width/2-w/2, y=play?height/2-150:panel==Panel.Store?TopBar+4:panel==Panel.Chronicle?Mathf.Max(2,height/2-378):6;
            Card(x,y,w,play?92:38,play?dark:brick);
            if(!play) { Prompt(x+10,y,w-20,37,"Pauza   •   P   Wznów grę",16,cream,true); return; }
            Symbol(Icon.Pause,x+18,y+18,56);
            Text(x+88,y+8,w-100,44,"Pauza",30,cream,true);
            Prompt(x+88,y+50,w-100,32,"P   Wznów grę      Esc   Menu",15,muted);
        }
        // Stops and starts the farm. The same button stands in the shop and in the menu.
        void PauseButton(float x,float y,float w,float h,string label)
        {
            if(!Button(x,y,w,h,label,true,paused?leaf:sprout,(int)(paused?Icon.Next:Icon.Pause))) return;
            Pause(!paused);
            sound.Click();
        }
        void Toast()
        {
            // Slides in from above. In a large window it sits on the bottom plank, away from the buttons.
            bool store=panel==Panel.Store || panel==Panel.Chronicle;
            float wide=Mathf.Clamp(PromptWidth(Pieces(notice),17)+56,260,760), slide=Mathf.Clamp01(noticeLeft*5);
            float top=store?height-43:(game!=null && game.chance!=Chance.None?92:18)-62*(1-slide);
            // The plan under Tab fills the top of the view.
            if(!store && Keys.Held(Act.Plan)) top=height-56;
            if(store) Card(width/2-wide/2,top,wide,36,ink); else Pill(width/2-wide/2,top,wide,44);
            Prompt(width/2-wide/2+18,top,wide-36,store?35:43,notice,17,cream,true);
        }
        // The patch closest to the player that is ripe, or one that waits for work. -1 when there is none.
        int NearPatch(bool ripe)
        {
            int best=-1;
            float nearest=float.MaxValue;
            for(int i=0;i<f.Area;i++)
            {
                if(ripe?f.plots[i].soil!=Soil.Ripe:!game.BedReady(i)) continue;
                float d=(yard.beds[i].transform.position-body.transform.position).sqrMagnitude;
                if(d<nearest) { nearest=d; best=i; }
            }
            return best;
        }
        // The next step: where to go, which button to use and what will happen.
        (Component focus,string title) Guide()
        {
            bool raw=f.hand.stage==Stage.Raw;
            if(f.workshop && f.Prize>=0 && InGarage) return (yard.prize,L("LPM   Rekordowa bulwa!   +")+Zl(game.PrizeValue));
            if(f.workshop && InGarage && f.hand.Empty) { var job=LineJob(); if(job.focus) return job; }
            if(f.hand.Empty && GoalAffordable && f.mission<Campaign.Count && !InTree(goalNow))
                return goalNow.goal==Goal.Land?(yard.landSign,"E   Kup wielkie pole"):goalNow.goal==Goal.Field?(yard.fieldSigns[game.CheapestField],"E   Ulepsz pole przy tabliczce"):goalNow.goal==Goal.Workshop?(yard.gate,"E   Otwórz garaż"):
                    (yard.stations[f.steps],L("E   Postaw: ")+L(rules.recipes[f.steps].station));
            if(f.hand.Empty && FieldGoal && f.cash>=game.LandCost) return (yard.landSign,"E   "+(f.Fields<Farm.OldLand?L("Kup wielkie pole"):L("Kup pole na złotej ziemi")));
            if(f.hand.Empty || raw && f.hand.count<f.PailLimit)
            {
                var potato=yard.Closest(body.transform.position);
                if(potato && (potato.transform.position-body.transform.position).sqrMagnitude<(f.hand.Empty?64:9)) return (potato,"LPM   Podnieś ziemniaki");
            }
            if(!f.hand.Empty && (f.hand.count>=f.PailLimit || !raw))
            {
                if(!f.workshop) return (yard.sale,"PPM   Sprzedaj w SKUPIE");
                if(!raw && game.HandOffer>=0) return (yard.board,"PPM   Paczki dla miasta");
                if(!raw) return (yard.sale,"PPM   Sprzedaj w SKUPIE");
                if(game.PreviewPour()>0) return (yard.hopper,"PPM   Wrzuć do leja");
                if(game.PreviewDeposit()>0) return (yard.cellar,"PPM   Do skrzyni na plony");
                return (yard.sale,"PPM   Pełno. Sprzedaj w SKUPIE");
            }
            var task=LineJob();
            if(task.focus) return task;
            if(!f.rawStock.Empty && f.workshop && !f.owns[Farm.Intake] && f.HopperFree>0 && game.PreviewWithdrawal()>0) return (yard.cellar,"LPM   Weź plony do leja");
            // A new player learns to plant when the campaign asks for it. Later the empty places come after the ripe ones.
            bool plant=goalNow!=null && goalNow.goal==Goal.Plant && NearPatch(false)>=0;
            int spot=plant?-1:NearPatch(true);
            if(spot>=0) return (yard.beds[spot],"LPM   Zbieraj ziemniaki");
            if(f.HasFarmers && !plant) return ((Component)null,"");
            spot=NearPatch(false);
            if(spot<0) return !f.hand.Empty && raw && !f.workshop?(yard.sale,"PPM   Sprzedaj w SKUPIE"):((Component)null,"");
            return (yard.beds[spot],"LPM   Posadź nowe ziemniaki");
        }
        void Overlay()
        {
            float cx=width/2, cy=height/2;
            if(Keys.Held(Act.Plan)) { PlanOverlay(); MoneySide(); OrderCard(); PopupsHud(); return; }
            var guide=f.riding?((Component)null,""):Guide();
            GoalCard(guide.Item2);
            if(guide.Item1 && (Component)aim!=guide.Item1) Pointer(guide.Item1.transform.position,yellow,-1);
            if(f.riding) RideHud(cx);
            ChanceHud(cx);
            MoneySide();
            if(game.CanRing) Bubble(yard.bell.transform.position+Vector3.up*1.5f,Farm.Bell);
            Sight(cx,cy);
            AimHud(cx,cy);
            TankPill(cx);
            PopupsHud();
            // Once the player knows the basics, keep the bottom of the view clear.
            if(f.earned>120 || f.stars>0) return;
            const string keys="LPM   Zbieraj     PPM   Wrzucaj     Q   Ulepszenia     Esc   Menu";
            float wide=PromptWidth(Pieces(keys),15)+52;
            Pill(cx-wide/2,height-48,wide,36,.85f);
            Prompt(cx-wide/2+20,height-48,wide-30,35,keys,15,cream);
        }
        // The crosshair closes up in the stream and jumps with every shot. A ring around it shows work in progress.
        void Sight(float cx,float cy)
        {
            bool cranks=cranking>=0;
            float done=cranks?Mathf.Max(.05f,crank.phase):!drawing?0:game.Grabbed?game.ChanceDone:workingBed>=0?bedWork[workingBed]/f.BedSeconds:0;
            if(done>0)
            {
                float size=cranks?70+16*crank.speed:66;
                var tint=!cranks?good:Color.Lerp(cream,heat[4],crank.speed);
                Paint.Ring(cx-size/2-2,cy-size/2-2,size+4,1,Fade(line,.55f));
                Paint.Ring(cx-size/2,cy-size/2,size,done,tint);
            }
            float wide=drawing?13+3*Mathf.Sin(Time.time*30):shooting?25:19;
            bool hot=Takes(aim) && !f.hand.Empty;
            var color=hot?good:drawing?yellow:cream;
            if(!cranks) for(int i=0;i<4;i++)
            {
                float a=i*Mathf.PI/2+(drawing?Time.time*7:Mathf.PI/4), x=cx+wide*Mathf.Cos(a), y=cy+wide*Mathf.Sin(a);
                Paint.Box(x-4,y-4,8,8,Fade(line,.75f),4);
                Paint.Box(x-2.5f,y-2.5f,5,5,color,2.5f);
            }
            Paint.Box(cx-3.5f,cy-3.5f,7,7,Fade(line,.75f),3.5f);
            Paint.Box(cx-2,cy-2,4,4,color,2);
        }
        // A tag at a place in the world. At the edge of the view it shows which way to turn.
        void Pointer(Vector3 at,Color color,int icon)
        {
            float distance=Vector3.Distance(body.transform.position,at);
            if(distance<1.6f || icon>=0 && distance<4 && Vector3.Dot(eye.transform.forward,(at-eye.transform.position).normalized)>.8f) return;
            Vector3 screen=eye.WorldToViewportPoint(at);
            bool behind=screen.z<0;
            float x=behind?(Vector3.Dot(at-body.transform.position,body.transform.right)<0?66:width-66):Mathf.Clamp(screen.x*width,66,width-66);
            float y=behind?height/2:Mathf.Clamp((1-screen.y)*height-20,150,height-150);
            if(Mathf.Abs(x-width/2)<86 && y>height/2-60 && y<height/2+210) y=height/2-74;
            Marker(x,y+Mathf.Sin(Time.unscaledTime*4)*3,Mathf.RoundToInt(distance)+" m",x<=66?-1:x>=width-66?1:0,color,icon);
        }
        // A bouncing tag that points at the goal. Side is -1 or 1 when the goal is off screen.
        static void Marker(float x,float y,string label,int side,Color color,int icon)
        {
            Paint.Box(x-37,y-17,74,34,line,17);
            Paint.Box(x-34,y-14,68,28,color,14);
            if(side==0) { Paint.Box(x-6,y+13,12,12,line,6); Paint.Box(x-3.5f,y+11,7,10,color,3.5f); }
            if(icon>=0) Token(icon,x-27,y-68,54,color);
            Text(x-30,y-15,60,29,(side<0?"‹ ":"")+L(label)+(side>0?" ›":""),16,bark,true,TextAnchor.MiddleCenter);
        }
        // Something in the world waits for the player. Shows only when the player looks that way.
        void Bubble(Vector3 at,int icon)
        {
            Vector3 screen=eye.WorldToViewportPoint(at);
            if(screen.z<2.5f || screen.z>34 || screen.x<.03f || screen.x>.97f || screen.y<.1f || screen.y>.9f) return;
            float size=Mathf.Lerp(54,34,screen.z/34)+3*Mathf.Sin(Time.unscaledTime*5);
            Token(icon,screen.x*width-size/2,(1-screen.y)*height-size/2,size,yellow);
        }

        // Money, the streak, purchases that wait and the bell, one under another on the right.
        void MoneySide()
        {
            float right=width-16, y=16;
            string money=Zl(Mathf.Abs(shownCash-f.cash)<1?f.cash:Mathf.Round(shownCash));
            float jump=cashPop>1.6f && cashChange>0?(cashPop-1.6f)*5:0, wide=Mathf.Max(150,Paint.Width(money,33,true)+74), x=right-wide;
            Pill(x+6,y,wide-6,52);
            float coin=60+8*jump;
            Symbol(Icon.Coin,x+24-coin/2,y+26-coin/2,coin);
            Outlined(x+54,y-1,wide-70,53,money,33*(1+.1f*jump),yellow,TextAnchor.MiddleRight);
            if(cashPop>0 && cashChange!=0)
            {
                bool gain=cashChange>0;
                string change=(gain?"+":"−")+Zl(Mathf.Abs(cashChange));
                float rise=8*Mathf.Clamp01((1.8f-cashPop)*5);
                Outlined(x-212,y+4+rise,196,36,change,22,Fade(gain?good:bad,Mathf.Clamp01(cashPop*1.6f)),TextAnchor.MiddleRight);
            }
            y+=62;
            if(f.ZealStep>0) y=Streak(right,y);
            int ready=ReadyUpgrades();
            if(ready>0)
            {
                // Upgrades are one key away wherever the player stands.
                const float w=112;
                float beat=2+2*Mathf.Sin(Time.unscaledTime*4);
                Paint.Box(right-w-beat,y-beat,w+2*beat,42+2*beat,Fade(good,.45f),23);
                Paint.Box(right-w,y,w,42,line,21);
                Paint.Box(right-w+3,y+3,w-6,36,Hex("4E9A2B"),18);
                Prompt(right-w+12,y,30,41,"Q",17,cream);
                Symbol(Icon.Rise,right-w+43,y+6,30);
                Text(right-w+74,y,30,41,ready.ToString(),21,Color.white,true);
                y+=52;
            }
            if(!f.Ringing) return;
            const float bell=112;
            Pill(right-bell,y,bell,38);
            Symbol(Farm.Bell,right-bell+6+2*Mathf.Sin(Time.time*22),y+3,32);
            Bar(right-bell+42,y+13,56,12,f.bellTime/Farm.BellSeconds(f.Rank(Farm.Bell)),yellow);
        }
        static readonly Color[] heat={Hex("E0C7A0"),Hex("FFE07A"),Hex("FFC23C"),Hex("FF9E3D"),Hex("FF7440"),Hex("FF4B3E")};
        // The streak: a flame, by how much it raises all prices, and how much of it is left.
        float Streak(float right,float y)
        {
            const float w=164;
            float x=right-w, flame=38+(f.ZealStep>0?4*Mathf.Sin(Time.time*(5+2*f.ZealStep)):0);
            int step=f.ZealStep;
            bool blink=game.ZealCools && Mathf.Sin(Time.time*9)<0;
            Pill(x,y,w,40);
            Paint.Symbol((int)Icon.Flame,x+20-flame/2,y+18-flame/2,flame,new Color(1,1,1,step>0?1:.5f));
            Text(x+42,y,58,39,"×"+f.ZealFactor.ToString("0.0",digits),19,heat[step],true);
            for(int i=0;i<Farm.ZealSteps;i++)
            {
                float part=Mathf.Clamp01(f.zeal*Farm.ZealSteps-i), at=x+92+i*12;
                Paint.Box(at,y+10,9,20,track,4);
                if(part>.03f) Paint.Box(at,y+30-20*part,9,20*part,blink?muted:heat[i+1],4);
            }
            return y+50;
        }
        // Something worth chasing, on top of the view until it is caught or gone.
        void ChanceHud(float cx)
        {
            var kind=game.chance;
            if(kind==Chance.None) return;
            string title=kind==Chance.Runner?"Złoty uciekinier!":kind==Chance.Giant?"Olbrzym w ziemi!":kind==Chance.Mole?"Kret złodziej!":"Szał zakupów!";
            string hint=kind==Chance.Runner?"LPM   Trzymaj go":kind==Chance.Giant?"LPM   Ciągnij, aż wyskoczy":kind==Chance.Mole?"PPM   Rzucaj, gdy wystawi głowę":"PPM   Skup płaci trzy razy więcej";
            float age=game.ChanceTime-game.ChanceLeft, slide=1-Mathf.Clamp01(age*3), w=340, x=cx-w/2, y=12-100*slide;
            bool hurry=game.ChanceLeft<8 && Mathf.Sin(Time.time*12)<0;
            Pill(x+30,y+7,w-30,54);
            Token((int)Icon.Runner+(int)kind-1,x,y,68,hurry?brick:yellow);
            string prize=game.ChancePrize>0?"+"+Zl(game.ChancePrize):"× 3";
            Outlined(x+78,y+6,152,34,title,19,cream);
            Outlined(x+228,y+6,96,34,prize,19,good,TextAnchor.MiddleRight);
            Bar(x+78,y+41,w-96,11,game.ChanceDone>0?game.ChanceDone:game.ChanceLeft/game.ChanceTime,game.ChanceDone>0?good:hurry?bad:yellow);
            // The hint goes away for good after a few catches.
            if(f.chances<4 && noticeLeft<=0) Hint(cx+15,y+68,hint);
            Pointer(yard.ChancePoint+Vector3.up*.3f,yellow,(int)Icon.Runner+(int)kind-1);
        }
        // On the tractor: how to drive, and later only where to unload.
        void RideHud(float cx)
        {
            bool full=f.hand.count>=f.PailLimit;
            if(full)
            {
                var place=UnloadPlace();
                if(aim!=place) Pointer(place.transform.position+Vector3.up,yellow,-1);
            }
            if(rideTime>14 && !full) return;
            Hint(cx,height-(f.earned>120 || f.stars>0?112:158),full?"Przyczepa jest pełna   •   PPM   Wrzuć do kosza, leja albo skrzyni":"W   Jedź     A / D   Skręcaj     zbiera i sadzi samo     E   Wysiądź");
        }
        // The nearest place that takes the crop of the trailer.
        Target UnloadPlace()
        {
            Target best=f.workshop?game.PreviewDeposit()>0?yard.cellar:yard.sale:yard.sale;
            float nearest=(best.transform.position-body.transform.position).sqrMagnitude;
            for(int i=0;i<f.Linked && i<f.Fields;i++)
            {
                if(f.BasketRoom(i)<f.hand.count/4) continue;
                var basket=yard.BasketTarget(i);
                float d=(basket.transform.position-body.transform.position).sqrMagnitude;
                if(d<nearest) { nearest=d; best=basket; }
            }
            return best;
        }
        // What the player carries. An empty one needs no label.
        void TankPill(float cx)
        {
            if(f.hand.Empty) return;
            const float w=208;
            bool full=f.hand.count>=f.PailLimit;
            float x=cx-w/2+14, y=height-(f.earned>120 || f.stars>0?66:112)-(full?5*Mathf.Abs(Mathf.Sin(Time.time*6)):0);
            float disc=62+(popRest>0?popRest*14:0);
            Pill(x,y,w,48);
            Token(f.hand.stage==Stage.Packed?(int)Icon.Flavor+f.hand.flavor:(int)Icon.Raw+(int)f.hand.stage,x-disc/2,y+24-disc/2,disc,full?bad:Hex("F6E3B4"));
            Outlined(x+38,y+1,w-50,30,Number(f.hand.count)+" / "+Number(f.PailLimit),21,full?bad:yellow,TextAnchor.MiddleCenter);
            Bar(x+40,y+32,w-56,9,(float)f.hand.count/f.PailLimit,full?bad:yellow);
        }
        // Shown together with the plan: the next order and its prize.
        void OrderCard()
        {
            if(!f.FullLine) return;
            const float w=280;
            float x=width-16-w, y=height-84;
            int size=Farm.OrderSize(f.order);
            Pill(x,y,w,60);
            Symbol(Icon.Order,x+10,y+6,48);
            Text(x+66,y+3,110,30,f.orderDone+" / "+size,18,cream,true);
            Text(x+150,y+3,w-168,30,"+"+Zl(f.OrderReward(f.order)),18,yellow,true,TextAnchor.MiddleRight);
            Bar(x+66,y+36,w-84,13,(float)f.orderDone/size,yellow);
        }
        static void Heading(int icon,float x,float y,string label)
        {
            Symbol(icon,x-4,y,38);
            Text(x+40,y,210,38,label,22,bark,true);
        }
        static void Divider(float x,float y) => Paint.Box(x,y,250,2.4f,fold,1);
        void PauseMenu()
        {
            float x=width/2-230,y=Mathf.Max(0,height/2-330);
            Paint.Picture(Art.Menu,x,y,460,640);
            Embossed(x+30,y+44,400,66,"Potato Empire",40,cream,TextAnchor.MiddleCenter);
            x+=46; y+=136;
            if(Button(x,y,180,56,"Wróć",true,true,(int)Icon.Farm)) { Open(Panel.Play); return; }
            PauseButton(x+188,y,180,56,paused?"Wznów":"Pauza");
            if(Button(x,y+66,180,50,"Zapisz",canSave,false,(int)Icon.Save)) Save(true);
            if(Button(x+188,y+66,180,50,"Wczytaj",SaveGame.Exists(SaveGame.Slot),false,(int)Icon.Clock)) { Load(); return; }
            if(Button(x,y+126,180,50,"Ustawienia",true,sprout,(int)Icon.Gear)) { sound.Click(); Open(Panel.Options); return; }
            if(Button(x+188,y+126,180,50,"Kronika",true,sprout,(int)Icon.Book)) { sound.Click(); Open(Panel.Chronicle); return; }
            if(Button(x,y+186,368,50,"Zapisz i wróć do menu głównego",true,sprout,(int)Icon.Order))
            {
                // A farm that cannot be saved stays on, so nothing is lost by a wrong click.
                Save(true);
                if(saveOk) { ShowTitle(); return; }
            }
#if !UNITY_EDITOR
            if(Button(x,y+246,368,50,"Zapisz i wyjdź z gry",canSave,brick)) { Save(false,true); Application.Quit(); }
#endif
            Paint.Box(x,y+316,368,2.4f,fold,1);
            Symbol((int)Icon.Raw+f.steps,x,y+330,70);
            Text(x+84,y+330,284,30,L("Farma ")+(SaveGame.Slot+1)+L("   •   dzień ")+f.day,20,bark,true);
            Text(x+84,y+358,284,24,f.mission<Campaign.Count?L("Rozdział ")+(f.Chapter+1)+":  "+L(Campaign.Chapters[f.Chapter]):"Kampania ukończona",15,soft,true);
            Text(x+84,y+380,284,24,L("Czas gry  ")+Duration(f.played),15,soft,true);
            Text(x,y+426,368,26,"Gra toczy się dalej. Zatrzymuje ją tylko pauza.",14,soft,false,TextAnchor.MiddleCenter);
        }
        void Waiting()
        {
            Paint.Box(0,0,width,height,new Color(.06f,.03f,.01f,.72f),0);
            Card(width/2-170,height/2-46,340,92,dark);
            Symbol(Icon.Raw,width/2-150,height/2-34,68);
            Text(width/2-70,height/2-46,230,90,"Wczytywanie…",25,cream,true);
        }
        static readonly Color sprout=Hex("2F9A86");
    }
}
