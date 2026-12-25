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
            if(panel==Panel.Play)
            {
                if(Paint.Repaint) Overlay();
            }
            else
            {
                Paint.Box(0,0,width,height,new Color(.1f,.05f,.02f,paused?.66f:.5f),0);
                if(panel==Panel.Store) Store();
                else PauseMenu();
            }
            if(paused && panel!=Panel.Pause) PauseSign();
            if(noticeLeft>0) Toast();
        }
        void PauseSign()
        {
            // Over the open shop there is room only on the bottom plank.
            bool play=panel==Panel.Play;
            float w=play?380:300, x=width/2-w/2, y=play?height/2-150:panel==Panel.Store?Mathf.Max(2,height/2-378):6;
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
            // Slides in from above. In the shop it sits on the bottom plank, away from the buttons.
            bool store=panel==Panel.Store;
            float wide=Mathf.Clamp(PromptWidth(Pieces(notice),17)+56,300,760), slide=Mathf.Clamp01(noticeLeft*5);
            float top=store?height-43:20-62*(1-slide);
            Card(width/2-wide/2,top,wide,store?36:46,store?ink:dark);
            Prompt(width/2-wide/2+18,top,wide-36,store?35:45,notice,17,cream,true);
        }
        (Target focus,string title) Guide()
        {
            if(!f.carrying) return (yard.bucket,f.grip.Present?"Włóż do wiadra":"Podnieś wiadro");
            if(f.grip.Present) return (null,"Ziemniak w dłoni");
            if(aim && aim.kind==Kind.Cellar && !f.hand.Empty && game.PreviewDeposit()>0)
                return (aim,"Rozładuj wiadro   × "+game.PreviewDeposit());
            if(f.workshop && f.Prize>=0 && InGarage) return (yard.prize,"Rekordowa bulwa na taśmie!   +"+Zl(game.PrizeValue));
            if(f.workshop && InGarage && f.hand.Empty) { var job=LineJob(); if(job.focus) return job; }
            if(f.hand.Empty && !GoalAffordable && goalNow!=null && goalNow.goal==Goal.Peels && game.PeelValue>0) return (yard.barrel,"Oddaj obierki rolnikowi");
            if(f.hand.Empty && f.mission<Campaign.Count && GoalAffordable)
                return (goalNow.goal==Goal.Workshop?yard.gate:goalNow.goal==Goal.Land?yard.landSign:yard.shop,MissionTitle(goalNow));
            if(f.hand.Empty || f.hand.stage<=Stage.Peeled && f.hand.count<Farm.Capacity)
            {
                var potato=yard.Closest(body.transform.position);
                if(potato && (!f.Active(Farm.Drone) || aim && aim.kind==Kind.Potato || f.loose.Count>=16 || !f.hand.Empty)
                    && (f.hand.Empty || (potato.transform.position-body.transform.position).sqrMagnitude<9))
                    return (potato,"Zbierz ziemniaki   "+f.hand.count+" / "+Farm.Capacity);
            }
            if(f.hand.Empty && !f.owns[Farm.Guard])
            {
                int eaten=System.Array.FindIndex(f.plots,q => q.pests>0 && q.soil==Soil.Wet);
                if(eaten>=0) return (yard.beds[eaten],"Strząśnij stonkę z grządki");
            }
            if(!f.hand.Empty)
            {
                int i=(int)f.hand.stage;
                if(!f.workshop) return (yard.sale,"Sprzedaj ziemniaki   × "+f.hand.count);
                if(i==6 && game.HandOffer>=0) return (yard.board,"Zanieś paczki na tablicę MIASTO");
                if(i==6) return (yard.sale,"Sprzedaj paczki w skupie");
                if(i==0 && game.PreviewPour()>0) return (yard.hopper,"Wsyp ziemniaki do leja   × "+game.PreviewPour());
                if(i==0 && game.PreviewDeposit()>0) return (yard.cellarDoors[0],"Odłóż do magazynu przy polu");
                if(i==0) return (yard.sale,"Lej i magazyn pełne. Sprzedaj ziemniaki.");
                int bin=game.DepositDestination(0);
                return bin<0?(yard.sale,"Magazyn zajęty"):(yard.bins[bin],"Odłóż do "+Handling.BinName(bin));
            }
            var task=LineJob();
            if(task.focus) return task;
            if(f.autoPack && game.PackBlocked)
            {
                if(!f.PacksCollected && game.DispatchQuote(out int queued)>0) return (yard.sale,"Wyślij paczki   × "+queued);
                if(f.autoCourier && f.courierTimer>0) return (null,DeviceLabel(Farm.Courier));
                if(f.DriverTakes(Farm.Goods.Packs)) return (null,"Kierowca: "+DriverState().ToLower());
                return (yard.bins[0],"Zwolnij miejsce na regale");
            }
            int stored=-1;
            for(int i=0;i<Farm.StockCount;i++)
            {
                Batch b=f.Stock(i);
                if(b.Empty || f.PacksCollected && b.stage==Stage.Packed) continue;
                if(stored<0 || b.stage>f.Stock(stored).stage) stored=i;
            }
            if(game.DispatchQuote(out int ready)>0 && !f.PacksCollected) return (yard.sale,"Wyślij paczki   × "+ready);
            if(!f.rawStock.Empty && (f.workshop?!f.autoIntake && f.HopperFree>0:!f.Active(Farm.Surplus) && !f.DriverTakes(Farm.Goods.Potatoes)) && game.PreviewWithdrawal()>0)
                return (yard.cellarDoors[0],(f.workshop?"Nabierz ziemniaki do leja   × ":"Odbierz z magazynu   × ")+game.PreviewWithdrawal());
            if(stored>=0) return (yard.bins[stored],"Odbierz partię z "+Handling.BinName(stored));
            if(f.Active(Farm.Digger) && f.Active(Farm.Drone) && f.autoPlant && f.owns[Farm.Sprinkler] &&
                !System.Array.Exists(f.manualField,on=>on) && f.autoIntake && f.autoPack && f.PacksCollected &&
                System.Array.IndexOf(f.owns,false,0,6)<0 && f.CellarCount<f.CellarLimit && game.PlanterReady)
                return (null,"Linia działa   •   Tab   Szczegóły");
            int best=0;
            for(int i=1;i<f.Area;i++)
                if(f.plots[i].soil>f.plots[best].soil ||
                   f.plots[i].soil==Soil.Wet && f.plots[best].soil==Soil.Wet &&
                   f.plots[i].growth>f.plots[best].growth) best=i;
            var p=f.plots[best];
            if(p.soil<=Soil.Dug && f.Broke) return (yard.sale,"Zlecenie ratunkowe w skupie");
            string label=p.soil==Soil.Grass?"Przekop grządkę":p.soil==Soil.Dug?"Posadź ziemniaki":
                p.soil==Soil.Planted?"Podlej pole":p.soil==Soil.Ripe?"Wykop ziemniaki":
                "Do zbioru   "+Mathf.CeilToInt((1-p.growth)*f.GrowthFor(best))+" s";
            return (yard.beds[best],label);
        }
        void Overlay()
        {
            float cx=width/2,cy=height/2;
            var guide=Guide();
            Vector3 destination=guide.focus?guide.focus.transform.position:body.transform.position;
            Vector3 screen=eye.WorldToViewportPoint(destination);
            float distance=Vector3.Distance(body.transform.position,destination);
            bool details=Input.GetKey(KeyCode.Tab);
            if(details) LineMonitor();
            else
            {
                CampaignPanel();
                // The step to take right now sits below the longer goal.
                Card(20,goalNow==null?100:168,376,44,dark);
                Symbol(Icon.Goal,29,goalNow==null?105:173,34);
                Prompt(70,goalNow==null?100:168,316,43,guide.title,17,cream);
            }
            if(aim!=guide.focus && distance>1.3f)
            {
                bool behind=screen.z<0;
                float px=behind?(Vector3.Dot(destination-body.transform.position,body.transform.right)<0?66:width-66):
                    Mathf.Clamp(screen.x*width,66,width-66);
                float py=behind?cy:Mathf.Clamp((1-screen.y)*height,140,height-190);
                if(Mathf.Abs(px-cx)<76 && Mathf.Abs(py-cy)<100) py=cy-84;
                py+=Mathf.Sin(Time.unscaledTime*4)*3;
                Marker(px,py,Mathf.RoundToInt(distance)+" m",px<=66?-1:px>=width-66?1:0);
            }
            Wallet();
            Carried();
            PickFeedback();
            OrderBoard();
            var action=Describe(aim);
            Paint.Box(cx-5,cy-5,10,10,Fade(line,.8f),5);
            Paint.Box(cx-3,cy-3,6,6,action.duration>0?yellow:cream,3);
            if(f.grip.Present && AimedThrow) AimArc();
            if(aim && aim.kind==Kind.Cellar) CellarHud(cx,cy);
            else if(aim && aim.kind==Kind.Stock) StockHud(cx,cy);
            else if(aim && aim.kind==Kind.Station) MachineHud(aim.index,cx,cy);
            else if(f.grip.Present || aim && aim.kind==Kind.Potato) GripHud(cx,cy);
            else if(aim && aim.kind==Kind.Plot) FieldHud(cx,cy);
            else if(aim && aim.kind==Kind.Bucket && bucketPick>0)
            {
                Card(cx-189,cy+54,378,50,dark);
                Prompt(cx-178,cy+54,356,49,action.label,17,cream,true);
            }
            else if(aim)
            {
                float y=cy+52;
                Card(cx-216,y,432,52,dark);
                Prompt(cx-202,y,404,51,(action.duration>0?"E / LPM   ":"")+action.label,18,action.duration>0?cream:muted,true);
                if(progress>0) Bar(cx-206,y+47,412,12,progress,yellow);
            }
            if(aim && aim.kind==Kind.Sale)
            {
                int revenue=game.DispatchQuote(out int n);
                Card(cx-216,cy+114,432,44,dark);
                Prompt(cx-204,cy+114,408,43,!f.workshop?"Surowy "+Money(f.RawPrice(rules,90))+"   •   jakość od 95   "+Money(f.RawPrice(rules,100)):n>0?"F   Wyślij z regału   •   "+n+" szt.   •   +"+Zl(revenue):
                    "Wyślij też paczki odłożone na regał",16,n>0?yellow:muted,true);
            }
            // Once the player knows the basics, keep the bottom of the view clear.
            if(f.sold>=24 || f.stars>0) return;
            Card(cx-262,height-56,524,40,dark);
            Prompt(cx-250,height-56,500,39,"WASD   Ruch   Shift   Bieg   E / LPM   Praca   Tab   Linia   P   Pauza   Esc   Menu",14,cream,true);
        }
        // A bouncing price tag that points at the goal. Side is -1 or 1 when the goal is off screen.
        static void Marker(float x,float y,string label,int side)
        {
            Paint.Box(x-37,y-17,74,34,line,12);
            Paint.Box(x-34,y-14,68,28,yellow,10);
            if(side==0) { Paint.Box(x-5,y+14,10,10,line,5); Paint.Box(x-3,y+12,6,9,yellow,3); }
            Text(x-30,y-15,60,29,(side<0?"‹ ":"")+label+(side>0?" ›":""),16,bark,true,TextAnchor.MiddleCenter);
        }
        void Wallet()
        {
            float x=width-268;
            Card(x,18,248,90,dark);
            Symbol(Icon.Coin,x+9,23,50);
            Text(x+66,22,172,50,Zl(Mathf.Abs(shownCash-f.cash)<1?f.cash:Mathf.Round(shownCash)),31,yellow,true);
            int minutes=(420+(int)(f.time*1440/Farm.Day))%1440;
            bool night=minutes>=1140 || minutes<420;
            Symbol(night?Icon.Moon:Icon.Sun,x+17,70,32);
            Text(x+54,73,92,25,"Dzień "+f.day,15,cream,true);
            Text(x+140,73,92,25,$"{minutes/60:00}:{minutes%60:00}",15,muted,true,TextAnchor.MiddleRight);
            float below=116;
            if(f.stars>0)
            {
                Card(x+140,below,108,36,dark);
                Symbol(Icon.Golden,x+147,below+3,29);
                Text(x+181,below,58,35,"× "+f.stars,17,yellow,true);
            }
            if(cashPop<=0 || cashChange==0) return;
            bool gain=cashChange>0;
            float alpha=Mathf.Clamp01(cashPop*1.6f), rise=8*Mathf.Clamp01((1.8f-cashPop)*5);
            string change=(gain?"+":"−")+Zl(Mathf.Abs(cashChange));
            float wide=Paint.Width(change,20,true)+28, top=below-8+rise+(f.stars>0?42:0);
            Paint.Box(x+248-wide,top,wide,34,Fade(line,alpha*.85f),12);
            Text(x+248-wide,top,wide-13,33,change,20,Fade(gain?good:bad,alpha),true,TextAnchor.MiddleRight);
        }
        void Carried()
        {
            float y=height-106;
            bool full=f.CellarCount>=f.CellarLimit, empty=f.hand.Empty;
            Card(20,y-46,330,40,dark);
            Symbol(Icon.Crate,28,y-42,32);
            Text(66,y-46,128,39,"Magazyn przy polu",15,cream,true);
            Bar(201,y-33,66,13,(float)f.CellarCount/f.CellarLimit,full?bad:yellow);
            Text(268,y-46,72,39,f.CellarCount+" / "+f.CellarLimit,14,full?bad:muted,true,TextAnchor.MiddleRight);
            Card(20,y,330,88,dark);
            Symbol(empty?Icon.Bucket:Icon.Raw+(int)f.hand.stage,28,y+10,64);
            string hand=!f.carrying?"Wiadro na ziemi":empty?"Puste wiadro":rules.products[(int)f.hand.stage].label;
            Text(100,y+7,168,30,hand,19,cream,true);
            Text(262,y+7,76,30,f.hand.count+" / "+Farm.Capacity,18,f.hand.count>=Farm.Capacity?yellow:cream,true,TextAnchor.MiddleRight);
            float step=238f/Farm.Capacity;
            for(int i=0;i<Farm.Capacity;i++)
                Paint.Box(100+i*step,y+38,step-2.6f,9,i<f.hand.count?yellow:track,3);
            string detail=!f.carrying?"E   Podnieś":empty?"PPM   Odłóż wiadro":
                f.hand.done>0?"Wykonano "+f.hand.done+" / "+f.hand.count:
                "Jakość "+f.hand.quality+(f.hand.stage<=Stage.Peeled?"      Q   Wyjmij sztukę":"");
            Prompt(100,y+50,238,32,detail,14,muted);
        }
        void OrderBoard()
        {
            float x=width-330, y=height-106;
            if(!f.workshop) { WorkshopGoal(x,y); return; }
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
        void Store()
        {
            // The boxes match Tools/ui/build.js.
            float x=width/2-603,y=height/2-368;
            Paint.Picture(Art.Shop,x,y,1206,736);
            Symbol(Icon.Shop,x+34,y+61,52);
            Embossed(x+94,y+60,330,52,"Sprzęt i ulepszenia",30,cream);
            Bar(x+446,y+79,200,17,(float)f.mission/Campaign.Count,good);
            Embossed(x+656,y+66,180,42,"Kampania "+f.mission+" / "+Campaign.Count,17,cream);
            Card(x+836,y+62,200,50,ink);
            Symbol(Icon.Coin,x+842,y+65,43);
            Text(x+890,y+62,142,49,Zl(f.cash),25,yellow,true);
            PauseButton(x+1045,y+62,62,48,"");
            if(Button(x+1114,y+62,62,48,"",true,brick,(int)Icon.Cross)) { Open(Panel.Play); return; }
            ShopTabs(x+28,y+128);
            ShopItems(x+218,y+130);
            // Buying a fresh farm rebuilds the world, so stop drawing the old one.
            if(panel!=Panel.Store) return;
            x+=918; y+=130;
            if(shopPage==ControlPage) FieldPlans(x,y);
            else if(shopPage==FreshPage) StarPanel(x,y);
            else if(shopPage==FlavorPage) MarketPanel(x,y);
            else if(shopPage==TownPage && f.workshop) PeelPanel(x,y);
            else if(shopPage==DronePage) FleetPanel(x,y);
            else if(shopPage==SalePage) SalesPanel(x,y);
            else Ledger(x,y);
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
            Row(x,y+162,"Wyprodukowano",f.produced+" pacz.",bark);
            Row(x,y+186,"Sprzedano",f.todaySold+" pacz.",bark);
            Row(x,y+210,f.workshop?"Najlepsza paczka":"Najlepszy ziemniak",Money(f.workshop?f.PackPrice(rules,100,f.flavor):f.RawPrice(rules,100)),bark);
            Row(x,y+234,"Koszt paczki",f.workshop?Money(game.PacketCost):"—",bark);
            Divider(x,y+270);

            int slots=0,units=0;
            for(int i=0;i<Farm.StockCount;i++) { var b=f.Stock(i); if(!b.Empty) slots++; units+=b.count; }
            Heading((int)Icon.Crate,x,y+278,"Zapasy");
            Text(x+150,y+278,100,38,f.CellarCount+" / "+f.CellarLimit,16,f.CellarCount>=f.CellarLimit?brick:soft,true,TextAnchor.MiddleRight);
            Row(x,y+318,"Surowe",f.rawStock.count.ToString(),bark,(int)Icon.Raw);
            Row(x,y+344,"W chipsowni",f.workshop?f.OnLine+" szt.":"—",bark,Farm.Width);
            if(f.transferQueue.Length>0) Row(x,y+370,"Do przeniesienia",f.transferQueue.Length+" part.",brick,(int)Icon.Warning);
            else Row(x,y+370,"Regał",units+" / "+3*f.RackLimit,bark,(int)Icon.Packed);
            int quote=game.DispatchQuote(out int ready);
            Row(x,y+396,"Do wysyłki "+ready,"+"+Zl(quote),bark,Farm.Courier);
            Divider(x,y+432);

            Symbol(Farm.Worker,x-6,y+440,76);
            Text(x+76,y+444,174,30,rules.machines[Farm.Worker].label,19,bark,true);
            if(!f.owns[Farm.Worker])
            {
                Paragraph(x+76,y+474,174,44,PageOpen(HelpPage)?"Zatrudnisz ją w zakładce Pomocnicy.":"Pojawi się w dalszej części kampanii.",14,soft);
                if(shopPage!=HelpPage && PageOpen(HelpPage) && Button(x,y+530,250,40,"Pokaż Pomocników",true,true)) { shopPage=HelpPage; sound.Click(); }
                return;
            }
            string state=f.workerPaused?"Wstrzymana":f.rest>0?"Ma przerwę":game.WorkerTarget()>=0?"Pracuje":
                f.cash<Business.WorkerPay?"Za mało gotówki":!f.workerLoad.Empty?"Czeka na miejsce":
                !game.CanStoreCrop(3)?"Magazyn pełny":"Czeka na plony";
            Text(x+76,y+471,174,22,state,15,soft,true);
            Text(x+76,y+491,174,22,"Dostawy "+f.xp,14,soft);
            if(Button(x,y+530,250,40,f.workerPaused?"Wznów pracę":"Wstrzymaj pracę",true,f.workerPaused))
            {
                f.workerPaused=!f.workerPaused;
                sound.Click();
                Save(false);
            }
        }
        void PauseMenu()
        {
            float x=width/2-230,y=Mathf.Max(0,height/2-330);
            Paint.Picture(Art.Menu,x,y,460,640);
            bool fresh=panel==Panel.New;
            Embossed(x+30,y+44,400,66,fresh?"Nowa gra":"Potato Empire",40,cream,TextAnchor.MiddleCenter);
            x+=46; y+=136;
            if(fresh)
            {
                Symbol(Icon.Warning,x+124,y+20,120);
                Text(x,y+160,368,36,"Zastąpić bieżący zapis?",24,bark,true,TextAnchor.MiddleCenter);
                Paragraph(x+24,y+200,320,60,"Zaczniesz z "+Zl(Farm.StartCash)+" i jedną grządką. Obecna farma przepadnie.",16,soft,TextAnchor.UpperCenter);
                if(Button(x,y+284,368,54,"Wróć",true,true)) Open(Panel.Pause);
                if(Button(x,y+348,368,54,"Rozpocznij od nowa",true,brick)) { Enter(new Farm()); Save(true); }
                return;
            }
            if(Button(x,y,180,52,"Wróć",true,true,(int)Icon.Farm)) { Open(Panel.Play); return; }
            PauseButton(x+188,y,180,52,paused?"Wznów":"Pauza");
            if(Button(x,y+60,180,48,"Zapisz (F5)",canSave,false,(int)Icon.Save)) Save(true);
            if(Button(x+188,y+60,180,48,"Wczytaj (F9)",SaveGame.Exists,false,(int)Icon.Clock)) { Load(); return; }
            if(Button(x,y+116,368,48,"Nowa gra",true,sprout,(int)Icon.Level+Farm.Compost)) Open(Panel.New);
#if !UNITY_EDITOR
            if(Button(x,y+172,368,48,"Zapisz i wyjdź",canSave,brick)) { Save(false); Application.Quit(); }
#endif
            Paint.Box(x,y+234,368,2.4f,fold,1);
            Text(x,y+244,368,34,"Ustawienia",21,bark,true);
            Setting(x,y+286,"Czułość myszy",SensitivityKey,ref sensitivity,.25f,3);
            Setting(x,y+332,"Głośność",VolumeKey,ref volume,0,1);
            Setting(x,y+378,"Pole widzenia",ViewKey,ref fieldOfView,60,95);
            Text(x,y+432,368,26,"Gra toczy się dalej. Zatrzymuje ją tylko pauza.",14,soft,false,TextAnchor.MiddleCenter);
        }
        static readonly Color sprout=Hex("2F9A86");

        const string SensitivityKey="mysz", VolumeKey="glosnosc", ViewKey="widok";
        float sensitivity=1, volume=1, fieldOfView=71;
        void LoadSettings()
        {
            sensitivity=Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey,1),.25f,3);
            volume=Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey,1));
            fieldOfView=Mathf.Clamp(PlayerPrefs.GetFloat(ViewKey,71),60,95);
            AudioListener.volume=volume;
        }
        void Setting(float x,float y,string title,string key,ref float value,float min,float max)
        {
            Text(x,y,150,36,title,17,bark,true);
            float step=(max-min)/(key==VolumeKey?10:key==ViewKey?7:11), before=value;
            if(Button(x+152,y,40,36,"−",value>min+.001f,true)) value-=step;
            if(Button(x+328,y,40,36,"+",value<max-.001f,true)) value+=step;
            Bar(x+202,y+10,116,16,Mathf.InverseLerp(min,max,value),leaf);
            if(value==before) return;
            value=Mathf.Clamp(value,min,max);
            PlayerPrefs.SetFloat(key,value);
            PlayerPrefs.Save();
            AudioListener.volume=volume;
            eye.fieldOfView=fieldOfView;
        }
    }
}
