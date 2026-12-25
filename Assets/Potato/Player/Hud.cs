using UnityEngine;
using static Potato.Models;

namespace Potato
{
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
                Paint.Box(0,0,width,height,new Color(.1f,.05f,.02f,panel==Panel.Store && shopPage==TreePage?.86f:paused?.66f:.5f),0);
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
            float wide=Mathf.Clamp(PromptWidth(Pieces(notice),17)+56,300,760), slide=Mathf.Clamp01(noticeLeft*5);
            float top=store?height-43:(game!=null && game.chance!=Chance.None?100:20)-62*(1-slide);
            // The plan under Tab fills the top of the view.
            if(!store && Input.GetKey(KeyCode.Tab)) top=height-56;
            Card(width/2-wide/2,top,wide,store?36:46,store?ink:dark);
            Prompt(width/2-wide/2+18,top,wide-36,store?35:45,notice,17,cream,true);
        }
        // The next step: where to go and what to do there.
        (Target focus,string title) Guide()
        {
            bool raw=f.hand.stage==Stage.Raw;
            if(f.workshop && f.Prize>=0 && InGarage) return (yard.prize,"Rekordowa bulwa na taśmie!   +"+Zl(game.PrizeValue));
            if(f.workshop && InGarage && f.hand.Empty) { var job=LineJob(); if(job.focus) return job; }
            if(f.hand.Empty && !GoalAffordable && goalNow!=null && goalNow.goal==Goal.Peels && game.PeelValue>0) return (yard.barrel,"Oddaj obierki rolnikowi");
            if(f.hand.Empty && f.mission<Campaign.Count && GoalAffordable && (goalNow.goal==Goal.Land || goalNow.goal==Goal.Workshop || goalNow.goal==Goal.Station))
                return (goalNow.goal==Goal.Workshop?yard.gate:goalNow.goal==Goal.Station?yard.stations[f.steps]:yard.landSign,MissionTitle(goalNow));
            if(f.hand.Empty || raw && f.hand.count<f.PailLimit)
            {
                var potato=yard.Closest(body.transform.position);
                if(potato && (potato.transform.position-body.transform.position).sqrMagnitude<(f.hand.Empty?64:9)) return (potato,"Wciągnij ziemniaki");
            }
            if(!f.hand.Empty && (f.hand.count>=f.PailLimit*.6f || !raw))
            {
                if(!f.workshop) return (yard.sale,"Wystrzel ziemniaki w SKUP");
                if(!raw && game.HandOffer>=0) return (yard.board,"Wystrzel paczki w tablicę MIASTO");
                if(!raw) return (yard.sale,"Sprzedaj w SKUPIE   "+rules.products[(int)f.hand.stage].label);
                if(game.PreviewPour()>0) return (yard.hopper,"Wystrzel ziemniaki do leja");
                if(game.PreviewDeposit()>0) return (yard.cellar,"Wystrzel do skrzyni na plony");
                return (yard.sale,"Lej i skrzynia pełne. Sprzedaj w SKUPIE");
            }
            var task=LineJob();
            if(task.focus) return task;
            if(game.DispatchQuote(out int ready)>0 && f.ChestWaits) return (yard.sale,"Sprzedaj towar ze skrzyni   × "+ready);
            if(!f.rawStock.Empty && f.workshop && !f.autoIntake && f.HopperFree>0 && game.PreviewWithdrawal()>0) return (yard.cellar,"Wciągnij plony i zanieś do leja");
            int best=-1;
            float nearest=float.MaxValue;
            for(int i=0;i<f.Area;i++)
            {
                if(f.HasFarmers && f.Automated(i) || !game.BedReady(i) || f.plots[i].soil==Soil.Wet) continue;
                float d=(yard.beds[i].transform.position-body.transform.position).sqrMagnitude-(f.plots[i].soil==Soil.Ripe?60:0);
                if(d<nearest) { nearest=d; best=i; }
            }
            if(best<0) return (null,f.hand.Empty?"Wciągaj kopce z dzikimi ziemniakami":"");
            var soil=f.plots[best].soil;
            return (yard.beds[best],soil==Soil.Grass?"Przekop grządkę":soil==Soil.Dug?"Posadź ziemniaki":soil==Soil.Planted?"Podlej grządkę":"Zbierz plon");
        }
        void Overlay()
        {
            float cx=width/2,cy=height/2;
            bool details=Input.GetKey(KeyCode.Tab);
            if(details) PlanOverlay();
            else
            {
                var guide=Guide();
                CampaignPanel();
                if(guide.title!="")
                {
                    // The step to take right now sits below the longer goal.
                    float at=GoalBottom;
                    Card(20,at,Mathf.Min(330,PromptWidth(Pieces(guide.title),16)+56),38,dark);
                    Symbol(Icon.Goal,27,at+4,30);
                    Prompt(62,at,280,37,guide.title,16,cream);
                }
                if(guide.focus && aim!=guide.focus) Pointer(guide.focus.transform.position,yellow,-1);
                ChanceHud(cx);
            }
            Wallet();
            if(details) { if(!f.workshop) TankCard(); OrderBoard(); PopupsHud(); return; }
            TankCard();
            Sight(cx,cy);
            AimHud(cx,cy);
            PopupsHud();
            // Once the player knows the basics, keep the bottom of the view clear.
            if(f.earned>120 || f.stars>0) return;
            Card(cx-270,height-50,540,38,dark);
            Prompt(cx-258,height-50,516,37,"LPM   Wciągaj    PPM   Wystrzel    WASD   Ruch    Shift   Bieg    Q   Ulepszenia    Tab   Plan    Esc   Menu",14,cream,true);
        }
        // The crosshair closes up in the stream and jumps with every shot.
        void Sight(float cx,float cy)
        {
            float wide=drawing?13+3*Mathf.Sin(Time.time*30):shooting?25:19;
            bool hot=Takes(aim) && !f.hand.Empty;
            var color=hot?good:drawing?yellow:cream;
            for(int i=0;i<4;i++)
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
        // A bouncing price tag that points at the goal. Side is -1 or 1 when the goal is off screen.
        static void Marker(float x,float y,string label,int side,Color color,int icon)
        {
            Paint.Box(x-37,y-17,74,34,line,12);
            Paint.Box(x-34,y-14,68,28,color,10);
            if(side==0) { Paint.Box(x-5,y+14,10,10,line,5); Paint.Box(x-3,y+12,6,9,color,3); }
            if(icon>=0) { Paint.Box(x-24,y-62,48,48,line,24); Paint.Box(x-21,y-59,42,42,color,21); Symbol(icon,x-19,y-57,38); }
            Text(x-30,y-15,60,29,(side<0?"‹ ":"")+label+(side>0?" ›":""),16,bark,true,TextAnchor.MiddleCenter);
        }
        void Wallet()
        {
            string money=Zl(Mathf.Abs(shownCash-f.cash)<1?f.cash:Mathf.Round(shownCash));
            float pop=cashPop>1.6f && cashChange>0?1+(cashPop-1.6f)*.5f:1, size=32*pop;
            float wide=Mathf.Max(190,Paint.Width(money,32,true)+84), x=width-20-wide;
            Card(x,18,wide,56,dark);
            Symbol(Icon.Coin,x+8,23,46);
            Text(x+58,19,wide-72,53,money,size,yellow,true,TextAnchor.MiddleRight);
            ZealHud(width-20,82);
            if(cashPop<=0 || cashChange==0) return;
            bool gain=cashChange>0;
            float alpha=Mathf.Clamp01(cashPop*1.6f), rise=8*Mathf.Clamp01((1.8f-cashPop)*5);
            string change=(gain?"+":"−")+Zl(Mathf.Abs(cashChange));
            float room=Paint.Width(change,20,true)+28, top=24+rise;
            Paint.Box(x-room-6,top,room,34,Fade(line,alpha*.85f),12);
            Text(x-room-6,top,room-13,33,change,20,Fade(gain?good:bad,alpha),true,TextAnchor.MiddleRight);
        }
        static readonly Color[] heat={Hex("E0C7A0"),Hex("FFE07A"),Hex("FFC23C"),Hex("FF9E3D"),Hex("FF7440"),Hex("FF4B3E")};
        // The streak: five steps of the bar, and by how much they raise all prices.
        void ZealHud(float right,float y)
        {
            const float w=248;
            float x=right-w;
            int step=f.ZealStep;
            bool cools=game.ZealCools;
            Card(x,y,w,46,dark);
            float flame=30+(step>0?3*Mathf.Sin(Time.time*(5+2*step)):0);
            Paint.Symbol((int)Icon.Flame,x+25-flame/2,y+23-flame/2,flame,new Color(1,1,1,step>0?1:.45f));
            Text(x+46,y+3,110,20,step==Farm.ZealSteps?"SERIA MAX!":cools?"Seria stygnie":"Seria",14.5f,step>0?heat[step]:muted,true);
            Text(x+140,y+2,96,24,"ceny  × "+f.ZealFactor.ToString("0.0",digits),16,heat[step],true,TextAnchor.MiddleRight);
            for(int i=0;i<Farm.ZealSteps;i++)
            {
                float each=(w-60)/Farm.ZealSteps, part=Mathf.Clamp01(f.zeal*Farm.ZealSteps-i);
                Paint.Box(x+46+i*each,y+26,each-3,11,line,5);
                Paint.Box(x+47.5f+i*each,y+27.5f,each-6,8,track,4);
                if(part>.03f) Paint.Box(x+47.5f+i*each,y+27.5f,Mathf.Max(6,(each-6)*part),8,cools && Mathf.Sin(Time.time*9)<0?muted:heat[i+1],4);
            }
            // Upgrades are one key away wherever the player stands.
            int ready=ReadyUpgrades();
            float beat=ready>0?1.4f+1.4f*Mathf.Sin(Time.unscaledTime*4):0, top=y+54;
            if(ready>0) Paint.Box(x-beat,top-beat,w+2*beat,38+2*beat,Fade(good,.45f),14);
            Card(x,top,w,38,ready>0?Hex("4E9A2B"):dark);
            Prompt(x+10,top,ready>0?170:w-20,37,"Q   Ulepszenia",16.5f,cream);
            if(ready>0) { Paint.Box(x+w-50,top+6,40,26,line,13); Text(x+w-50,top+6,40,25,ready.ToString(),17,yellow,true,TextAnchor.MiddleCenter); }
        }
        // Something worth chasing, on top of the view until it is caught or gone.
        void ChanceHud(float cx)
        {
            var kind=game.chance;
            if(kind==Chance.None) return;
            string title=kind==Chance.Runner?"Złoty uciekinier!":kind==Chance.Giant?"Olbrzym w ziemi!":kind==Chance.Mole?"Kret kradnie ziemniaki!":"Szał zakupów!";
            string hint=kind==Chance.Runner?"LPM   Trzymaj go w strumieniu":kind==Chance.Giant?"LPM   Ciągnij, aż wyskoczy":kind==Chance.Mole?"PPM   Strzelaj, gdy wystawi głowę":"PPM   Skup płaci Ci trzy razy więcej";
            int icon=(int)Icon.Runner+(int)kind-1;
            float age=game.ChanceTime-game.ChanceLeft, slide=1-Mathf.Clamp01(age*3), w=430, x=cx-w/2, y=16-96*slide;
            var tint=game.ChanceLeft<8 && Mathf.Sin(Time.time*12)<0?bad:yellow;
            Paint.Box(x-3,y-3,w+6,82,tint,17);
            Card(x,y,w,76,dark);
            Symbol(icon,x+8,y+6,62);
            Text(x+78,y+5,220,30,title,20.5f,yellow,true);
            Prompt(x+78,y+34,250,24,hint,14.5f,cream);
            if(game.ChancePrize>0) Text(x+w-140,y+5,126,30,"+"+Zl(game.ChancePrize),20,good,true,TextAnchor.MiddleRight);
            Text(x+w-90,y+34,76,24,Mathf.CeilToInt(game.ChanceLeft)+" s",16,tint,true,TextAnchor.MiddleRight);
            Bar(x+78,y+59,w-92,11,game.ChanceDone>0?game.ChanceDone:game.ChanceLeft/game.ChanceTime,game.ChanceDone>0?good:yellow);
            Pointer(yard.ChancePoint+Vector3.up*.3f,yellow,icon);
        }
        // The bell can be rung from anywhere. The bar shows how long it still rings or rests.
        void BellCard(float y)
        {
            Card(20,y,300,40,f.Ringing?Hex("7A5410"):dark);
            Symbol(Farm.Bell,28,y+4,32);
            if(game.CanRing) { Prompt(66,y,276,39,"B   Zadzwoń na pole",15,yellow,true); return; }
            Text(66,y,128,39,f.Ringing?"Pole 2 × szybciej":"Dzwon odpoczywa",15,f.Ringing?yellow:muted,true);
            Bar(192,y+13,72,13,f.Ringing?f.bellTime/Farm.BellSeconds(f.Rank(Farm.Bell)):1-f.bellRest/Farm.BellRest,f.Ringing?yellow:track2);
            Text(262,y,50,39,Mathf.CeilToInt(f.Ringing?f.bellTime:f.bellRest)+" s",14,f.Ringing?yellow:muted,true,TextAnchor.MiddleRight);
        }
        static readonly Color track2=Hex("B99A6A");
        // The tank in the bottom left corner.
        void TankCard()
        {
            float y=height-92, part=(float)f.hand.count/f.PailLimit;
            bool empty=f.hand.Empty, full=part>=1;
            if(f.owns[Farm.Bell]) BellCard(y-48);
            Card(20,y,300,74,dark);
            if(full) Paint.Box(23,y+3,294,68,Fade(bad,.18f+.12f*Mathf.Sin(Time.time*7)),10);
            float jump=popRest>0?popRest*9:0;
            Symbol(empty?(int)Icon.Bucket:f.hand.stage==Stage.Packed?(int)Icon.Flavor+f.hand.flavor:(int)Icon.Raw+(int)f.hand.stage,28-jump/2,y+7-jump/2,60+jump);
            Text(98,y+5,120,28,empty?"Zbiornik":rules.products[(int)f.hand.stage].label,17,cream,true);
            Text(200,y+3,108,32,f.hand.count+" / "+f.PailLimit,21,full?bad:yellow,true,TextAnchor.MiddleRight);
            Bar(98,y+40,210,18,part,full?bad:yellow);
        }
        void OrderBoard()
        {
            float x=width-330, y=height-106;
            if(!f.FullLine) StationGoal(x,y);
            else
            {
                int size=Farm.OrderSize(f.order);
                Card(x,y,310,88,dark);
                Symbol(Icon.Order,x+8,y+11,64);
                Text(x+78,y+7,120,30,"Zamówienie "+(f.order+1),18,cream,true);
                string reward="+"+Zl(f.OrderReward(f.order));
                float wide=Mathf.Min(82,Paint.Width(reward,17,true));
                Symbol(Icon.Coin,x+296-wide-27,y+10,24);
                Text(x+296-wide,y+7,wide+2,30,reward,17,yellow,true);
                Bar(x+78,y+42,218,16,(float)f.orderDone/size,yellow);
                Text(x+78,y+59,218,23,f.orderDone+" / "+size+" paczek",14,muted,true);
            }
            float top=y;
            void Seller(int id,string name)
            {
                if(!f.owns[id]) return;
                top-=46;
                Card(x,top,310,40,dark);
                Symbol(id,x+9,top+3,34);
                Text(x+50,top,80,39,name,15,cream,true);
                Text(x+118,top,180,39,DeviceLabel(id),14,muted,true,TextAnchor.MiddleRight);
            }
            Seller(Farm.Courier,"Kurier");
            Seller(Farm.Driver,"Kierowca");
        }
        static void Heading(int icon,float x,float y,string label)
        {
            Symbol(icon,x-4,y,38);
            Text(x+40,y,210,38,label,22,bark,true);
        }
        static void Divider(float x,float y) => Paint.Box(x,y,250,2.4f,fold,1);
        static void Row(float x,float y,string title,string value,Color color,int icon=-1)
        {
            if(icon>=0) Symbol(icon,x-2,y,26);
            Text(x+(icon<0?0:30),y,150,26,title,15,soft,true);
            Text(x+110,y,140,26,value,16,color,true,TextAnchor.MiddleRight);
        }
        void Ledger(float x,float y)
        {
            Heading((int)Icon.Chart,x,y,"Dzisiaj");
            int result=f.income-f.expenses;
            Row(x,y+44,"Przychody",Zl(f.income),bark);
            Row(x,y+68,"Wydatki",Zl(f.expenses),bark);
            Text(x,y+92,250,18,"w tym prąd "+Zl(f.powerBill),12,soft);
            Paint.Box(x,y+114,250,40,Hex("F0D9A8"),9);
            Text(x+11,y+114,100,39,"Wynik dnia",16,bark,true);
            Text(x+110,y+114,130,39,(result>0?"+":"")+Zl(result),20,result<0?brick:Hex("3F7F24"),true,TextAnchor.MiddleRight);
            Row(x,y+160,"Wyprodukowano",f.produced+" szt.",bark);
            Row(x,y+184,"Sprzedane paczki",f.todaySold.ToString(),bark);
            Row(x,y+208,"Najlepsza sztuka",Money(f.MadePrice(rules,100)),bark);
            Row(x,y+232,"Płace",Zl(f.wagesToday),bark);
            Divider(x,y+268);

            Heading((int)Icon.Crate,x,y+276,"Zapasy");
            Row(x,y+318,"Plony",f.CellarCount+" / "+f.CellarLimit,f.CellarCount>=f.CellarLimit?brick:bark,Farm.Silo);
            Row(x,y+346,"Na taśmie",f.workshop?f.OnLine-f.DepotCount+" szt.":"—",bark,Farm.Width);
            Row(x,y+374,"Towary",f.DepotCount+" / "+f.DepotLimit,f.DepotFree<=0?brick:bark,Farm.Depot);
            int quote=game.DispatchQuote(out _);
            Row(x,y+402,"Warte teraz","+"+Zl(quote),green,(int)Icon.Coin);
            Paragraph(x,y+440,250,60,"Towary sprzedasz w czerwonym SKUPIE klawiszem F albo zrobią to za Ciebie pracownicy.",13.5f,soft);
        }
        void PauseMenu()
        {
            float x=width/2-230,y=Mathf.Max(0,height/2-330);
            Paint.Picture(Art.Menu,x,y,460,640);
            Embossed(x+30,y+44,400,66,"Potato Empire",40,cream,TextAnchor.MiddleCenter);
            x+=46; y+=136;
            if(Button(x,y,180,56,"Wróć",true,true,(int)Icon.Farm)) { Open(Panel.Play); return; }
            PauseButton(x+188,y,180,56,paused?"Wznów":"Pauza");
            if(Button(x,y+66,180,50,"Zapisz (F5)",canSave,false,(int)Icon.Save)) Save(true);
            if(Button(x+188,y+66,180,50,"Wczytaj (F9)",SaveGame.Exists(SaveGame.Slot),false,(int)Icon.Clock)) { Load(); return; }
            if(Button(x,y+126,180,50,"Ustawienia",true,sprout,(int)Icon.Gear)) { sound.Click(); Open(Panel.Options); return; }
            if(Button(x+188,y+126,180,50,"Kronika (J)",true,sprout,(int)Icon.Book)) { sound.Click(); Open(Panel.Chronicle); return; }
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
            Text(x+84,y+330,284,30,"Farma "+(SaveGame.Slot+1)+"   •   dzień "+f.day,20,bark,true);
            Text(x+84,y+358,284,24,f.mission<Campaign.Count?"Rozdział "+(f.Chapter+1)+":  "+Campaign.Chapters[f.Chapter]:"Kampania ukończona",15,soft,true);
            Text(x+84,y+380,284,24,"Czas gry  "+Duration(f.played),15,soft,true);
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
