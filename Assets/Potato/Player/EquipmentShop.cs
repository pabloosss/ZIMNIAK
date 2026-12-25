using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Ranch
    {
        // A card is named by its icon: an equipment ID, LandCard, or Icon.Level plus a level index.
        const int LandCard=8, FirstLevel=(int)Icon.Level;
        const int FieldPage=0, HelpPage=1, DronePage=2, MachinePage=3, LinePage=4, SalePage=5, PricePage=6, TownPage=7,
            FlavorPage=8, FreshPage=9, ControlPage=10;
        static readonly string[] shopTabs={"Pole","Pomocnicy","Drony","Maszyny","Linia","Sprzedaż","Ceny","Miasto","Smaki","Nowa farma","Sterowanie"};
        static readonly int[] tabIcons={
            LandCard,Farm.Worker,Farm.Drone,3,Farm.Width,Farm.Driver,(int)Icon.Coin,Farm.Fame,(int)Icon.Flavor+1,(int)Icon.Golden,(int)Icon.Switch
        };
        static readonly Color[] tabTints={
            Hex("A9D47C"),Hex("F0C17C"),Hex("B9CDF0"),Hex("8FD0C2"),Hex("9CCFE6"),Hex("F2B8A0"),Hex("F6D77A"),Hex("E8B7D0"),Hex("F4B08A"),Hex("F6D77A"),Hex("D8C7A8")
        };
        static readonly string[] tabHints={
            "Więcej ziemi i większy plon","Pracują zamiast Ciebie","Latają nad polem i do miasta","Silnik kręci maszyną zamiast Ciebie",
            "Więcej chipsów z jednej taśmy","Towar sprzedaje się sam, bez noszenia","Więcej pieniędzy za to samo","Umowy na paczki i skup obierek","Droższe paczki i codzienna moda",
            "Zacznij od nowa ze stałą premią","Włączaj i zatrzymuj automaty"
        };
        static readonly int[][] catalog={
            new[]{LandCard,Farm.Sprinkler,Farm.Rake,Farm.Boots,FirstLevel+Farm.Compost,Farm.Greenhouse},
            new[]{Farm.Worker,Farm.Planter,Farm.Feeder,Farm.Digger,Farm.Silo,Farm.Intake},
            new[]{Farm.Drone,Farm.Squad,Farm.Station,Farm.Rain,Farm.Guard,Farm.Cargo},
            new[]{0,1,2,3,4,5},
            new[]{Farm.Triple,Farm.Width,Farm.Thermostat,Farm.Rack,FirstLevel+Farm.Tuning,FirstLevel+Farm.Grid},
            new[]{Farm.Driver,Farm.Truck,Farm.Courier,Farm.Surplus,Farm.Kiosk,Farm.Pallet},
            new[]{FirstLevel+Farm.Brand,FirstLevel+Farm.Orders,Farm.Premium},
            new[]{Farm.Fame,Farm.Starch},
            new int[0],
            new[]{FirstLevel+Farm.NightShift},
            new int[0]
        };
        // New tabs open with the chapters of the campaign, so the first visit is not a wall of cards.
        static readonly int[] opensWith={0,2,4,1,2,1,2,2,3,4,3};
        static readonly int[] controls={Farm.Worker,Farm.Planter,Farm.Feeder,Farm.Digger,Farm.Drone,Farm.Intake,5};
        static readonly int[] flyers={Farm.Drone,Farm.Rain,Farm.Guard,Farm.Cargo};
        int shopPage, planPage;

        bool PageOpen(int page) => f.Chapter>=opensWith[page] || f.stars>0 || System.Array.Exists(catalog[page],key=>RankOf(key)>(key==LandCard?1:0));
        static int PageFor(int key)
        {
            for(int i=0;i<catalog.Length;i++) if(System.Array.IndexOf(catalog[i],key)>=0) return i;
            return FieldPage;
        }

        int RankOf(int key) => key==LandCard?f.land:key>=FirstLevel?f.levels[key-FirstLevel]:f.Rank(key);
        int MaxOf(int key) => key==LandCard?Farm.MaxBeds:key>=FirstLevel?rules.levels[key-FirstLevel].max:rules.machines[key].max;
        int CostOf(int key) => key==LandCard?game.LandCost:key>=FirstLevel?game.LevelCost(key-FirstLevel):game.PriceOf(key);
        string TitleOf(int key) => key==LandCard?"Nowa grządka":key>=FirstLevel?rules.levels[key-FirstLevel].label:rules.machines[key].label;
        string AboutOf(int key) => key==LandCard?"Kolejne miejsce na ziemniaki. Trzy grządki to jedno pole.":
            key>=FirstLevel?rules.levels[key-FirstLevel].description:rules.machines[key].description;
        string NeedOf(int key) => key==LandCard?"":key<FirstLevel?f.owns[key]?"":game.MissingRequirement(key):
            !f.workshop && Farm.LevelNeedsWorkshop(key-FirstLevel)?"Chipsownia":"";
        bool CanBuy(int key) => RankOf(key)<MaxOf(key) && f.cash>=CostOf(key) && NeedOf(key)=="";
        bool BuyCard(int key) => key==LandCard?game.BuyLand():key>=FirstLevel?game.Raise(key-FirstLevel):
            f.owns[key]?game.Improve(key):game.Purchase(key);

        // The one number that a level changes, in the words of the player.
        string Effect(int key,int level)
        {
            string Seconds(float n) => "co "+n.ToString("0.#",digits)+" s";
            float pace=1+.2f*(level-1);
            if(key==LandCard) return level+(level==1?" grządka":level<5?" grządki":" grządek");
            if(key>=FirstLevel)
                switch(key-FirstLevel)
                {
                    case Farm.Brand: return "+"+8*level+"%";
                    case Farm.Tuning: return "+"+10*level+"%";
                    case Farm.Compost: return "+"+level+" szt.";
                    case Farm.Grid: return 10+5*level+" szt.";
                    case Farm.Orders: return "+"+15*level+"%";
                    default: return 10+5*level+"%, "+(2+level)+" h";
                }
            switch(key)
            {
                case Farm.Rake: return (3.35f+.45f*level).ToString("0.0",digits)+" m";
                case Farm.Boots: return "+"+10*level+"%";
                case Farm.Silo: return 100*(1+level)+" szt.";
                case Farm.Rack: return 150*(1+level)+" szt.";
                case Farm.Triple: return 1+level+(level==0?" rząd":level<4?" rzędy":" rzędów");
                case Farm.Width: return 2+level+" szt.";
                case Farm.Thermostat: return level==0?"pełna cena":"−"+10*level+"%";
            }
            if(key==Farm.Truck && level==0) return Seconds(rules.machines[Farm.Driver].seconds);
            if(level==0) return key<6?"korba":key==Farm.Sprinkler?"ręcznie":key==Farm.Starch?"2 zł":"brak";
            if(key<6) return PerSecond(f.RowSize*pace*f.LineRate/rules.machines[key].seconds);
            switch(key)
            {
                case Farm.Sprinkler: return level==1?"same":"+"+5*(level-1)+"%";
                case Farm.Worker: return level==1?"pracuje":"+"+20*(level-1)+"%";
                case Farm.Greenhouse: return "+"+10*level+"%";
                case Farm.Planter: case Farm.Feeder: case Farm.Digger: return Seconds(rules.machines[key].seconds/f.FieldRate/pace);
                case Farm.Courier: case Farm.Kiosk: return Seconds(rules.machines[key].seconds/pace);
                case Farm.Drone: case Farm.Cargo: return (key==Farm.Cargo?3*level:level)+" szt.";
                case Farm.Squad: return "+"+level+(level==1?" dron":level<5?" drony":" dronów");
                case Farm.Rain: return "+"+6*level+"%";
                case Farm.Guard: return Seconds(rules.machines[key].seconds/f.DroneRate/(1+.25f*(level-1)));
                case Farm.Driver: return 10+10*level+" szt.";
                case Farm.Truck: return Seconds(rules.machines[Farm.Driver].seconds/(1+.15f*level));
                case Farm.Station: case Farm.Fame: return "+"+10*level+"%";
                case Farm.Starch: return 2+2*level+" zł";
                case Farm.Surplus: return 10*level+" szt.";
                case Farm.Pallet: return "+"+10*level+" zł";
                case Farm.Premium: return "+"+level+" zł";
                default: return "działa";
            }
        }
        static string PerSecond(float n) => n.ToString("0.0",digits)+" szt./s";
        static bool NeedsGarage(int page) => page==MachinePage || page==FlavorPage || page==TownPage;
        // How many purchases on a page the player can make right now.
        int Affordable(int page)
        {
            int n=0;
            if(!f.workshop && page==MachinePage) return f.cash>=rules.workshop?1:0;
            if(!f.workshop && NeedsGarage(page)) return 0;
            if(page==TownPage) for(int i=0;i<Farm.ContractCount;i++) if(game.PacksFor(i)>0) n++;
            if(page==FlavorPage) { for(int i=0;i<Farm.FlavorCount;i++) if(!f.recipes[i] && f.cash>=rules.flavors[i].cost) n++; }
            else foreach(int key in catalog[page]) if(CanBuy(key)) n++;
            return n;
        }

        const float tabHeight=50;
        void ShopTabs(float x,float y)
        {
            var page=Hex("F7E6C2");
            int goal=MissionPage(goalNow);
            const float tabStep=53.4f;
            for(int i=0;i<shopTabs.Length;i++)
            {
                float top=y+i*tabStep;
                bool open=shopPage==i, ready=PageOpen(i), over=!open && ready && Paint.Over(x,top,164,tabHeight);
                // The open tab reaches the sheet of paper beside it.
                Paint.Box(x,top,open?184:164,tabHeight,line,12);
                Paint.Box(x+2.5f,top+2.5f,open?179:159,tabHeight-5,open?page:over?Hex("9A6536"):ready?Hex("74451F"):Hex("5A3A20"),10);
                if(open) Paint.Box(x+168,top+2.5f,19,tabHeight-5,page,0);
                if(!ready)
                {
                    Symbol(Icon.Lock,x+11,top+8,33);
                    Text(x+54,top+2,104,26,shopTabs[i],16,muted,true);
                    Text(x+54,top+23,104,22,"rozdział "+(opensWith[i]+1),13,muted,true);
                    continue;
                }
                Symbol(tabIcons[i],x+7,top+4,42);
                int count=Affordable(i);
                Text(x+54,top,count>0?82:106,tabHeight,shopTabs[i],count>0 && shopTabs[i].Length>8?15:17,open?bark:cream,true);
                if(count>0)
                {
                    Paint.Box(x+135,top+12,25,25,line,12);
                    Paint.Box(x+137,top+14,21,21,leaf,10);
                    Text(x+135,top+12,25,24,count.ToString(),15,Color.white,true,TextAnchor.MiddleCenter);
                }
                if(i==goal && !open) Symbol(Icon.Goal,x+138,top-6,28);
                if(Paint.Click(x,top,164,tabHeight) && !open) { shopPage=i; starConfirm=false; sound.Click(); }
            }
        }
        const float CardWidth=214, CardHeight=262;
        static float CardX(float x,int n) => x+n%3*(CardWidth+11);
        static float CardY(float y,int n) => y+44+n/3*(CardHeight+9);

        int boughtCard=-1;
        float boughtAt;
        // A picture on a tinted tile, then a name. Returns the height at which the text starts.
        float Picture(float x,float y,int key,int icon,string title,Color tile,Color edge,bool faded,float shift=0)
        {
            Sheet(x,y,CardWidth,CardHeight,sheet,edge,edge==line?2.6f:4);
            Paint.Box(x+8,y+8,CardWidth-16,98,Color.Lerp(tile,line,.28f),9);
            Paint.Box(x+10,y+10,CardWidth-20,94,faded?Hex("D9CDB8"):tile,8);
            Paint.Box(x+44+shift,y+16,CardWidth-88,82,new Color(1,1,1,.2f),41);
            float pop=boughtCard==key?Mathf.Clamp01(1-(Time.unscaledTime-boughtAt)/.35f):0;
            float size=88+(Paint.Over(x,y,CardWidth,CardHeight)?5:0)+Mathf.Sin(pop*Mathf.PI)*18;
            Paint.Symbol(icon,x+shift+CardWidth/2-size/2,y+57-size/2,size,faded?new Color(1,1,1,.45f):Color.white);
            Text(x+8,y+108,CardWidth-16,28,title,18,bark,true,TextAnchor.MiddleCenter);
            return y+134;
        }
        static void Chip(float x,float y,string label,Color color,Color text,bool right=false,int icon=-1)
        {
            float wide=Paint.Width(label,13,true)+16+(icon<0?0:18);
            if(right) x-=wide;
            Paint.Box(x,y,wide,24,line,9);
            Paint.Box(x+2,y+2,wide-4,20,color,7);
            if(icon>=0) Symbol(icon,x+3,y+2,20);
            Text(x+(icon<0?8:25),y,wide-(icon<0?12:28),23,label,13,text,true);
        }
        // The price button fills up like a piggy bank until the item can be bought.
        bool Price(float x,float y,int cost,bool affordable)
        {
            if(affordable) return Button(x+12,y+206,CardWidth-24,44,Zl(cost),true,leaf,(int)Icon.Coin);
            Paint.Box(x+12,y+206,CardWidth-24,42,Hex("B99763"),10);
            Paint.Box(x+14.5f,y+208.5f,CardWidth-29,37,fold,8);
            float part=Mathf.Clamp01((float)f.cash/cost)*(CardWidth-29);
            if(part>8) Paint.Box(x+14.5f,y+208.5f,part,37,Hex("F2CE77"),8);
            Text(x+16,y+207,CardWidth-32,22,Zl(cost),16,bark,true,TextAnchor.MiddleCenter);
            Text(x+16,y+225,CardWidth-32,19,"brakuje "+Zl(cost-f.cash),12.5f,soft,true,TextAnchor.MiddleCenter);
            return false;
        }
        void Celebrate(int key)
        {
            boughtCard=key;
            boughtAt=Time.unscaledTime;
        }
        void PageTitle(float x,float y)
        {
            Symbol(tabIcons[shopPage],x-4,y-3,40);
            Text(x+42,y,220,36,shopTabs[shopPage],24,bark,true);
            float left=x+60+Paint.Width(shopTabs[shopPage],24,true);
            string hint=!f.workshop && NeedsGarage(shopPage)?"Najpierw otwórz garaż":
                shopPage==MachinePage?"Prąd: 1 zł za "+f.UnitsPerZloty+" szt. na maszynie":tabHints[shopPage];
            Text(left,y+3,x+664-left,34,hint,14,soft);
        }

        void ShopItems(float x,float y)
        {
            PageTitle(x,y);
            if(!f.workshop && NeedsGarage(shopPage)) { WorkshopOffer(x,y); return; }
            if(shopPage==ControlPage) { ControlItems(x,y); return; }
            if(shopPage==FlavorPage) { FlavorItems(x,y); return; }
            if(shopPage==TownPage) { TownItems(x,y); return; }
            var keys=catalog[shopPage];
            for(int n=0;n<keys.Length;n++) if(Item(keys[n],CardX(x,n),CardY(y,n))) return;
            if(shopPage==FreshPage) FreshFarm(CardX(x,1),CardY(y,0));
            if(shopPage!=MachinePage) return;
            // Machines form one line, so show the direction between the cards.
            for(int n=0;n<5;n++) if(n!=2) Symbol(Icon.Next,CardX(x,n)+CardWidth-10,CardY(y,n)+40,31);
        }
        // True when the click has opened another page.
        bool Item(int key,float x,float y)
        {
            int level=RankOf(key), max=MaxOf(key), cost=CostOf(key);
            string need=NeedOf(key);
            bool full=level>=max, blocked=need!="", buy=CanBuy(key), wanted=IsGoal(key);
            float text=Picture(x,y,key,key,TitleOf(key),tabTints[shopPage],wanted?yellow:buy?leaf:line,blocked,max>1?18:0);
            if(max>1)
            {
                Chip(x+14,y+14,key==LandCard?level+" / "+max:"Poziom "+level,level>0?yellow:cream,bark);
                Bar(x+18,y+88,CardWidth-36,12,(float)level/max,yellow);
            }
            if(wanted) Chip(x+CardWidth-12,y+14,"Cel",brick,Color.white,true,(int)Icon.Goal);
            else if(full) Symbol(Icon.Check,x+CardWidth-45,y+11,34);
            else if(blocked) Symbol(Icon.Lock,x+CardWidth-45,y+12,34);
            Paragraph(x+10,text,CardWidth-20,38,AboutOf(key),12.5f,soft,TextAnchor.UpperCenter);

            // What the player has now and what the next level gives.
            Paint.Box(x+12,y+173,CardWidth-24,28,Hex("F0D9A8"),8);
            if(full) Text(x+16,y+173,CardWidth-32,27,Effect(key,level),16,bark,true,TextAnchor.MiddleCenter);
            else
            {
                Text(x+14,y+173,80,27,Effect(key,level),15,soft,true,TextAnchor.MiddleCenter);
                Symbol(Icon.Next,x+CardWidth/2-12,y+175,24);
                Text(x+CardWidth-94,y+173,80,27,Effect(key,level+1),15,Hex("3F7F24"),true,TextAnchor.MiddleCenter);
            }
            if(full)
            {
                Paint.Box(x+12,y+206,CardWidth-24,42,Hex("DCEBBE"),10);
                Text(x+16,y+206,CardWidth-32,41,max==1?"Kupione":"Maksymalny poziom",15,Hex("3F7F24"),true,TextAnchor.MiddleCenter);
                return false;
            }
            if(blocked)
            {
                if(!Button(x+12,y+206,CardWidth-24,44,need,true,Hex("8A6A48"),(int)Icon.Lock)) return false;
                shopPage=need==rules.machines[Farm.Drone].label?DronePage:need==rules.machines[Farm.Driver].label?SalePage:MachinePage;
                sound.Click();
                return true;
            }
            if(!Price(x,y,cost,buy) || !BuyCard(key)) return false;
            Notify("Kupiono   •   "+TitleOf(key)+(max>1 && key!=LandCard?"   poziom "+RankOf(key):""));
            yard.Refresh(eye,0);
            yard.UpdateCellar(-1);
            UpdateEquipment(0);
            Bought(key);
            return false;
        }
        void ControlItems(float x,float y)
        {
            for(int i=0;i<controls.Length;i++) DeviceSwitch(controls[i],x+i%2*338,y+46+i/2*85);
            float top=y+396;
            Text(x,top+90,664,28,"Kierowcę, kuriera i resztę sprzedawców włączasz w zakładce Sprzedaż.",14,soft);
            Text(x,top,664,28,"„Połącz linię” włącza podajnik do leja i odkładanie paczek na regał.",14,soft);
            if(Button(x,top+32,326,44,"Połącz linię",game.CanLinkDocks,true,Farm.Intake) && game.LinkDocks())
            {
                sound.Click();
                Save(false);
            }
            if(f.owns[Farm.Worker] && Button(x+338,top+32,326,44,f.workerPaused?"Wznów pracę Mai":"Wstrzymaj Maję",true,false,Farm.Worker))
            {
                f.workerPaused=!f.workerPaused;
                sound.Click();
                Save(false);
            }
        }
        void FieldPlans(float x,float y)
        {
            const int shown=4;
            int pages=(f.Fields+shown-1)/shown;
            Heading(LandCard,x,y,pages>1?"Zasiewy":"Plan zasiewów");
            planPage=Mathf.Clamp(planPage,0,pages-1);
            if(pages>1)
            {
                if(Button(x+182,y+2,32,32,"‹",planPage>0,true)) { planPage--; sound.Click(); }
                if(Button(x+218,y+2,32,32,"›",planPage<pages-1,true)) { planPage++; sound.Click(); }
            }
            Text(x,y+38,250,22,"Zmiany od następnego sadzenia",13,soft);
            for(int n=0;n<shown;n++)
            {
                int r=planPage*shown+n;
                if(r>=f.Fields) break;
                float top=y+64+n*120;
                Sheet(x,top,250,112,sheet,line);
                Text(x+12,top+5,100,30,"Pole "+(r+1),18,bark,true);
                int v=f.plantingPlan[r];
                Text(x+88,top+5,92,30,f.manualField[r]?"Ręczne":"Automat",14,f.manualField[r]?soft:Hex("3F7F24"),true,TextAnchor.MiddleRight);
                if(Toggle(x+184,top+6,!f.manualField[r]) && game.ToggleField(r)) { sound.Click(); Save(false); }
                for(int j=0;j<Farm.Varieties;j++)
                    if(Button(x+8+79*j,top+42,76,34,Farm.Cultivar(j),true,v==j?yellow:Hex("8A6A48")) && game.PlanCrop(r,j))
                    { sound.Click(); Save(false); }
                int yield=Farm.BaseYield(v)+f.levels[Farm.Compost];
                Text(x+12,top+80,228,24,yield+" szt., "+(yield+1)+" z nawozem, "+
                    (Farm.BaseGrowth(v)/f.GrowthRate).ToString("0.#",digits)+" s",14,soft,true);
            }
            Text(x,y+546,250,24,"Na grządce:  F tryb,  R odmiana",13,soft,true,TextAnchor.MiddleCenter);
        }

        string DeviceLabel(int i)
        {
            switch(i)
            {
                case Farm.Planter: return !f.autoPlant?"Pauza":game.PlanterReady?"Włączona":"Brak środków lub miejsca";
                case Farm.Feeder: return !f.autoFeed?"Pauza":game.FeederReady?"Włączony":"Brak środków lub miejsca";
                case Farm.Worker: return f.workerToCellar || !f.workshop?"Nosi plon do magazynu":"Nosi plon do leja";
                case Farm.Intake: return f.autoIntake?"Włączony":"Pauza";
                case 5: return f.autoPack?"Paczki idą na regał":"Paczki czekają w skrzyni";
                case Farm.Courier: return !f.autoCourier?"Pauza":f.courierTimer==0?"Czeka na paczki":
                    "Odbiór za "+Mathf.CeilToInt(game.CourierInterval-f.courierTimer)+" s";
                case Farm.Driver: return DriverState();
                default: return f.Active(i)?"Działa":"Pauza";
            }
        }
        void DeviceSwitch(int i,float x,float y)
        {
            bool on=i==Farm.Planter?f.autoPlant:i==Farm.Feeder?f.autoFeed:i==Farm.Intake?f.autoIntake:
                i==5?f.autoPack:i==Farm.Courier?f.autoCourier:f.Active(i);
            bool owned=f.owns[i], single=i==Farm.Worker && owned && !f.workshop;
            Sheet(x,y,326,78,sheet,line);
            Paint.Box(x+8,y+10,54,56,owned?tabTints[PageFor(i)]:Hex("D9CDB8"),9);
            Paint.Symbol(i,x+11,y+14,48,owned?Color.white:new Color(1,1,1,.5f));
            Text(x+72,y+10,168,28,rules.machines[i].label,17,bark,true);
            Text(x+72,y+38,168,26,owned?DeviceLabel(i):"Do kupienia",13.5f,owned && on?Hex("3F7F24"):soft,true);
            if(single) return;
            bool pressed;
            if(!owned) pressed=PageOpen(PageFor(i)) && Button(x+244,y+18,70,42,"",true,true,(int)Icon.Shop);
            else if(i==Farm.Worker) pressed=Button(x+244,y+18,70,42,"Zmień");
            else pressed=Toggle(x+256,y+24,on);
            if(!pressed) return;
            if(!owned) shopPage=PageFor(i);
            else if(game.ToggleDevice(i)) Save(false);
            sound.Click();
        }
    }
}
