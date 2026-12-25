using System.Collections.Generic;
using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Ranch
    {
        // A card is named by its icon: an equipment ID, LandCard, or Icon.Level plus a level index.
        const int LandCard=8, FirstLevel=(int)Icon.Level;
        const int TopPage=0, FieldPage=1, StaffPage=2, MachinePage=3, SalePage=4, DronePage=5, FlavorPage=6, TownPage=7, FreshPage=8;
        static readonly string[] shopTabs={"Polecane","Pole","Pracownicy","Przetwórnia","Sprzedaż","Drony","Smaki","Miasto","Nowa farma"};
        static readonly int[] tabIcons={
            (int)Icon.Star,LandCard,Farm.Worker,(int)Icon.Packed,(int)Icon.Coin,Farm.Drone,(int)Icon.Flavor+1,Farm.Fame,(int)Icon.Golden
        };
        static readonly Color[] tabTints={
            Hex("F6D77A"),Hex("A9D47C"),Hex("F0C17C"),Hex("8FD0C2"),Hex("F2B8A0"),Hex("B9CDF0"),Hex("F4B08A"),Hex("E8B7D0"),Hex("F6D77A")
        };
        static readonly string[] tabHints={
            "Trzy zakupy, które teraz dadzą Ci najwięcej","Więcej ziemniaków i lżejsza praca na polu","Kto gdzie pracuje","Maszyny przy taśmie i miejsce na towar",
            "Kto sprzedaje za Ciebie i za ile","Latają nad polem i do miasta","Droższe paczki i codzienna moda","Umowy na paczki i skup obierek","Zacznij od nowa ze stałą premią"
        };
        static readonly int[][] catalog={
            new int[0],
            new[]{LandCard,FirstLevel+Farm.Compost,Farm.Sprinkler,Farm.Greenhouse,Farm.Pail,Farm.Rake,Farm.Boots,Farm.Silo,Farm.Lane,Farm.Planter,Farm.Feeder,Farm.Digger},
            new[]{Farm.Worker,Farm.Olek,Farm.Franek,Farm.Zosia,Farm.Staszek,Farm.Bartek,Farm.Kasia,Farm.Hania},
            new[]{0,1,2,3,4,5,Farm.Width,Farm.Triple,Farm.Depot,Farm.Rack,Farm.Intake,FirstLevel+Farm.Tuning,Farm.Thermostat,FirstLevel+Farm.Grid},
            new[]{Farm.Driver,Farm.Truck,Farm.Courier,Farm.Surplus,Farm.Kiosk,Farm.Pallet,FirstLevel+Farm.Brand,FirstLevel+Farm.Orders,Farm.Premium},
            new[]{Farm.Drone,Farm.Squad,Farm.Guard,Farm.Rain,Farm.Cargo,Farm.Station},
            new int[0],
            new[]{Farm.Fame,Farm.Starch},
            new[]{FirstLevel+Farm.NightShift}
        };
        // Tabs and single upgrades appear together with the chapters of the campaign,
        // so the shop never shows more than the player can make sense of.
        static readonly int[] opensWith={0,0,1,1,1,3,4,3,5};
        static readonly Dictionary<int,int> unlocks=Unlocks();
        static Dictionary<int,int> Unlocks()
        {
            var list=new Dictionary<int,int> {{Farm.Surplus,1},{Farm.Silo,2},{FirstLevel+Farm.Orders,3},{FirstLevel+Farm.Grid,5},{FirstLevel+Farm.NightShift,5}};
            for(int i=0;i<Campaign.Count;i++)
            {
                var m=Campaign.At(i);
                int key=m.goal==Goal.Land?LandCard:m.goal==Goal.Buy?m.id:m.goal==Goal.Raise?FirstLevel+m.id:-1;
                if(key>=0 && !list.ContainsKey(key)) list[key]=m.chapter;
            }
            return list;
        }
        static readonly int[] flyers={Farm.Drone,Farm.Rain,Farm.Guard,Farm.Cargo};
        int shopPage, planPage;
        // The furthest chapter reached. A save from an older version may have to come back to a few new steps.
        int shopChapter;

        bool Unlocked(int key) => f.stars>0 || RankOf(key)>0 || !unlocks.TryGetValue(key,out int chapter) || shopChapter>=chapter;
        bool Listed(int key) => Unlocked(key) && !(key<FirstLevel && key!=LandCard && game.Outdated(key));
        bool PageOpen(int page) => shopChapter>=opensWith[page] || f.stars>0 || System.Array.Exists(catalog[page],key=>RankOf(key)>(key==LandCard?1:0));
        static int PageFor(int key)
        {
            for(int i=0;i<catalog.Length;i++) if(System.Array.IndexOf(catalog[i],key)>=0) return i;
            return FieldPage;
        }

        int RankOf(int key) => key==LandCard?f.land:key>=FirstLevel?f.levels[key-FirstLevel]:f.Rank(key);
        int MaxOf(int key) => key==LandCard?Farm.MaxBeds:key>=FirstLevel?rules.levels[key-FirstLevel].max:rules.machines[key].max;
        int CostOf(int key) => key==LandCard?game.LandCost:key>=FirstLevel?game.LevelCost(key-FirstLevel):game.PriceOf(key);
        string TitleOf(int key) => key==LandCard?"Nowa grządka":key>=FirstLevel?rules.levels[key-FirstLevel].label:rules.machines[key].label;
        string AboutOf(int key) => key==LandCard?"Kolejne miejsce na ziemniaki.":
            key>=FirstLevel?rules.levels[key-FirstLevel].description:rules.machines[key].description;
        string NeedOf(int key) => key==LandCard?"":key<FirstLevel?f.owns[key] && key!=Farm.Lane?"":game.MissingRequirement(key):
            f.steps<Farm.LevelStep(key-FirstLevel)?f.workshop?rules.recipes[Farm.LevelStep(key-FirstLevel)-1].station:"Przetwórnia":"";
        bool CanBuy(int key) => RankOf(key)<MaxOf(key) && f.cash>=CostOf(key) && NeedOf(key)=="";
        bool BuyCard(int key) => key==LandCard?game.BuyLand():key>=FirstLevel?game.Raise(key-FirstLevel):
            f.owns[key]?game.Improve(key):game.Purchase(key);

        // The one number that a level changes, in the words of the player.
        string Effect(int key,int level)
        {
            string Seconds(float n) => "co "+n.ToString("0.#",digits)+" s";
            float pace=Farm.RateAt(key<FirstLevel && key>=0?key:Farm.Machines,level);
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
                case Farm.Pail: return Farm.Capacity+10*level+" szt.";
                case Farm.Silo: return 100*(1+level)+" szt.";
                case Farm.Lane: return level==0?"brak":Farm.LaneFields(level)+(Farm.LaneFields(level)<5?" pola":" pól");
                case Farm.Depot: return Farm.DepotSize*(1+level)+" szt.";
                case Farm.Rack: return 150*(1+level)+" szt.";
                case Farm.Triple: return 1+level+(level==0?" rząd":level<4?" rzędy":" rzędów");
                case Farm.Width: return 2+level+" szt.";
                case Farm.Thermostat: return level==0?"pełna cena":"−"+10*level+"%";
            }
            if(key==Farm.Truck && level==0) return Seconds(rules.machines[Farm.Driver].seconds);
            if(Farm.IsHire(key)) return level==0?"brak":100+20*(level-1)+"%";
            if(level==0) return key<6?"korba":key==Farm.Sprinkler?"ręcznie":key==Farm.Starch?"2 zł":"brak";
            if(key<6) return PerSecond(f.RowSize*pace*f.LineRate/rules.machines[key].seconds);
            switch(key)
            {
                case Farm.Sprinkler: return level==1?"działają":"+"+5*(level-1)+"%";
                case Farm.Worker: return 100+20*(level-1)+"%";
                case Farm.Greenhouse: return "+"+10*level+"%";
                case Farm.Planter: case Farm.Feeder: case Farm.Digger: return Seconds(rules.machines[key].seconds/f.FieldRate/pace);
                case Farm.Courier: case Farm.Kiosk: return Seconds(rules.machines[key].seconds/pace);
                case Farm.Drone: case Farm.Cargo: return (key==Farm.Cargo?3*level:2+2*level)+" szt.";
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
        // Machines that must stand before a page makes sense.
        static int StepFor(int page) => page==MachinePage?1:page==FlavorPage?Farm.SaltStep:page==TownPage?Farm.Machines:0;
        // How many purchases on a page the player can make right now.
        int Affordable(int page)
        {
            int n=0;
            if(f.steps<StepFor(page)) return page==MachinePage && f.cash>=game.StationCost?1:0;
            if(page==MachinePage && !f.FullLine && f.cash>=game.StationCost) n++;
            if(page==TownPage) for(int i=0;i<Farm.ContractCount;i++) if(game.PacksFor(i)>0) n++;
            if(page==FlavorPage) { for(int i=0;i<Farm.FlavorCount;i++) if(!f.recipes[i] && f.cash>=rules.flavors[i].cost) n++; }
            else if(page==TopPage) n=tips.FindAll(tip=>f.cash>=game.PriceOf(tip.buy)).Count;
            else foreach(int key in catalog[page]) if(CanBuy(key) && Listed(key)) n++;
            return n;
        }

        const float tabHeight=54;
        void ShopTabs(float x,float y)
        {
            var page=Hex("F7E6C2");
            int goal=MissionPage(goalNow), next=-1;
            const float tabStep=60;
            float top=y;
            for(int i=0;i<shopTabs.Length;i++)
            {
                if(!PageOpen(i))
                {
                    if(next<0 || opensWith[i]<next) next=opensWith[i];
                    continue;
                }
                bool open=shopPage==i, over=!open && Paint.Over(x,top,164,tabHeight);
                // The open tab reaches the sheet of paper beside it.
                Paint.Box(x,top,open?184:164,tabHeight,line,12);
                Paint.Box(x+2.5f,top+2.5f,open?179:159,tabHeight-5,open?page:over?Hex("9A6536"):Hex("74451F"),10);
                if(open) Paint.Box(x+168,top+2.5f,19,tabHeight-5,page,0);
                Symbol(tabIcons[i],x+7,top+6,42);
                int count=Affordable(i);
                Text(x+54,top,count>0?80:106,tabHeight,shopTabs[i],15.5f,open?bark:cream,true);
                if(count>0)
                {
                    Paint.Box(x+135,top+14,25,25,line,12);
                    Paint.Box(x+137,top+16,21,21,leaf,10);
                    Text(x+135,top+14,25,24,count.ToString(),15,Color.white,true,TextAnchor.MiddleCenter);
                }
                if(i==goal && !open) Symbol(Icon.Goal,x+138,top-6,28);
                if(Paint.Click(x,top,164,tabHeight) && !open) { shopPage=i; starConfirm=false; sound.Click(); }
                top+=tabStep;
            }
            if(next<0) return;
            Symbol(Icon.Lock,x+8,top+6,26);
            Paragraph(x+40,top+2,122,40,"Nowy dział w rozdziale "+(next+1),13,muted);
        }
        const float CardWidth=214, CardHeight=262;
        static float CardX(float x,int n) => x+n%3*(CardWidth+11);
        static float CardY(float y,int n) => y+44+n/3*(CardHeight+9);

        // A picture on a tinted tile, then a name. Returns the height at which the text starts.
        float Picture(float x,float y,int icon,string title,Color tile,Color edge)
        {
            Sheet(x,y,CardWidth,CardHeight,sheet,edge,edge==line?2.6f:4);
            Paint.Box(x+8,y+8,CardWidth-16,98,Color.Lerp(tile,line,.28f),9);
            Paint.Box(x+10,y+10,CardWidth-20,94,tile,8);
            Paint.Box(x+44,y+16,CardWidth-88,82,new Color(1,1,1,.2f),41);
            float size=88+(Paint.Over(x,y,CardWidth,CardHeight)?5:0);
            Symbol(icon,x+CardWidth/2-size/2,y+57-size/2,size);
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
        void PageTitle(float x,float y)
        {
            Symbol(tabIcons[shopPage],x-4,y-3,40);
            Text(x+42,y,220,36,shopTabs[shopPage],24,bark,true);
            float left=x+60+Paint.Width(shopTabs[shopPage],24,true);
            string hint=f.steps<StepFor(shopPage)?"Czeka na maszynę: "+rules.recipes[StepFor(shopPage)-1].station.ToLower():tabHints[shopPage];
            Text(left,y+3,x+664-left,34,hint,14,soft);
        }

        void ShopItems(float x,float y)
        {
            PageTitle(x,y);
            if(f.steps<StepFor(shopPage)) { StationOffer(x,y); return; }
            if(shopPage==TopPage) { TopItems(x,y); return; }
            if(shopPage==FlavorPage) { FlavorItems(x,y); return; }
            if(shopPage==TownPage) { TownItems(x,y); return; }
            float top=y+44;
            int first=0;
            if(shopPage==MachinePage)
            {
                for(int i=0;i<Farm.Machines;i++)
                {
                    if(i<f.steps) Motor(i,x+i*111,top);
                    else if(StationCard(i,x+i*111,top)) return;
                }
                for(int i=0;i<Farm.Machines-1;i++) Symbol(Icon.Next,x+i*111+97,top+22,25);
                first=Farm.Machines;
                top+=146;
            }
            var keys=catalog[shopPage];
            int n=0, hidden=0;
            for(int k=first;k<keys.Length;k++)
            {
                if(!Listed(keys[k])) { if(!Unlocked(keys[k])) hidden++; continue; }
                if(Cell(keys[k],x+n%2*338,top+n/2*90)) return;
                n++;
            }
            top+=(n+1)/2*90;
            if(shopPage==FreshPage) FreshFarm(x,top+10);
            else if(hidden>0 && top<y+560) Text(x+4,top,656,26,"Kolejne ulepszenia odblokuje kampania. Zostało ich: "+hidden+".",13.5f,soft);
        }

        // One upgrade: what it is, one sentence, now and after, and the price.
        // True when the click has opened another page.
        const float CellWidth=326, CellHeight=83;
        bool Cell(int key,float x,float y)
        {
            int level=RankOf(key), max=MaxOf(key);
            string need=NeedOf(key);
            bool full=level>=max, blocked=need!="", buy=CanBuy(key), wanted=IsGoal(key);
            Sheet(x,y,CellWidth,CellHeight,sheet,wanted?yellow:buy?leaf:line,wanted||buy?4:2.6f);
            Tile(key,x+8,y+8,54,PageFor(key),blocked);
            Text(x+6,y+62,58,17,level==0?"nowe":full?"maks.":(key==LandCard?"masz ":"poz. ")+level,12,level==0?Hex("3F7F24"):soft,true,TextAnchor.MiddleCenter);
            bool runs=level>0 && (key==Farm.Planter || key==Farm.Feeder || key==Farm.Digger || key==Farm.Lane);
            Text(x+74,y+6,wanted || runs?174:242,24,TitleOf(key),17,bark,true);
            if(runs && Toggle(x+CellWidth-68,y+7,key==Farm.Planter?f.autoPlant:key==Farm.Feeder?f.autoFeed:f.Active(key)) && game.ToggleDevice(key)) { sound.Click(); Save(false); }
            if(wanted && !runs) Chip(x+CellWidth-10,y+8,"Cel",brick,Color.white,true,(int)Icon.Goal);
            Text(x+74,y+28,runs?180:242,20,AboutOf(key),13.5f,soft);
            if(blocked)
            {
                if(!Button(x+74,y+48,240,29,"Najpierw: "+need,true,Hex("8A6A48"),(int)Icon.Lock)) return false;
                shopPage=need.StartsWith("Pole ")?FieldPage:need==rules.machines[Farm.Drone].label?DronePage:need==rules.machines[Farm.Driver].label?SalePage:MachinePage;
                sound.Click();
                return true;
            }
            Change(key,level,full,x+74,y+49,full?242:134);
            if(!full) BuyButton(key,x+212,y+47,104,31);
            return false;
        }
        static void Tile(int key,float x,float y,float size,int page,bool faded)
        {
            Paint.Box(x,y,size,size,line,10);
            Paint.Box(x+2,y+2,size-4,size-4,faded?Hex("D9CDB8"):tabTints[page],8);
            Paint.Symbol(key,x+2,y+2,size-4,faded?new Color(1,1,1,.45f):Color.white);
        }
        // The one number that a purchase changes: before, and in green after.
        void Change(int key,int level,bool full,float x,float y,float w)
        {
            string now=Effect(key,level);
            if(full) { Text(x,y,w,27,now,15,Hex("3F7F24"),true); return; }
            string then=Effect(key,level+1);
            float size=15, room=w-22, wide=Paint.Width(now,size,true)+Paint.Width(then,size,true);
            if(wide>room) size*=room/wide*.98f;
            float left=Paint.Width(now,size,true);
            Text(x,y,left+2,27,now,size,soft,true);
            Symbol(Icon.Next,x+left+1,y+4,19);
            Text(x+left+22,y,w-left-22,27,then,size,Hex("3F7F24"),true);
        }
        void BuyButton(int key,float x,float y,float w,float h)
        {
            int cost=CostOf(key);
            if(CanBuy(key))
            {
                if(!Button(x,y,w,h,Zl(cost),true,leaf) || !BuyCard(key)) return;
                Purchased(key);
                return;
            }
            // Fills up like a piggy bank until the player can afford it.
            Paint.Box(x,y,w,h-2,Hex("B99763"),9);
            Paint.Box(x+2,y+2,w-4,h-6,fold,7);
            float part=Mathf.Clamp01((float)f.cash/cost)*(w-4);
            if(part>8) Paint.Box(x+2,y+2,part,h-6,Hex("F2CE77"),7);
            Text(x+4,y,w-8,h-3,Zl(cost),14.5f,bark,true,TextAnchor.MiddleCenter);
        }
        void Purchased(int key)
        {
            int max=key>=FirstLevel+Farm.LevelCount?1:MaxOf(key);
            Notify("Kupiono   •   "+(key>=FirstLevel+Farm.LevelCount?rules.flavors[key-(int)Icon.Flavor].label:TitleOf(key)+(max>1 && key!=LandCard && RankOf(key)>1?"   poziom "+RankOf(key):"")));
            yard.Refresh(eye,0);
            yard.UpdateCellar(-1);
            UpdateEquipment(0);
            RefreshTips();
            Bought(key);
        }
        // Motors stand in the order of the belt, just like on the plan under Tab.
        void Motor(int i,float x,float y)
        {
            bool on=f.owns[i], full=game.Maxed(i), wanted=IsGoal(i), slow=game.Bottleneck()==i;
            const float w=104;
            Sheet(x,y,w,138,slow?Hex("FFE0CC"):sheet,wanted?yellow:slow?brick:CanBuy(i)?leaf:line,wanted||slow||CanBuy(i)?4:2.6f);
            Paint.Symbol(i,x+25,y+5,54,on?Color.white:new Color(1,1,1,.6f));
            Text(x+4,y+57,w-8,20,rules.recipes[i].station+(on?"  "+f.Rank(i):""),14.5f,bark,true,TextAnchor.MiddleCenter);
            Text(x+4,y+75,w-8,18,slow?"tu się korkuje":on?PerSecond(f.RowSize*f.LevelRate(i)*f.LineRate/rules.machines[i].seconds):"korba",12.5f,slow?brick:on?Hex("3F7F24"):soft,true,TextAnchor.MiddleCenter);
            if(full) Text(x+4,y+96,w-8,32,"maks.",14,Hex("3F7F24"),true,TextAnchor.MiddleCenter);
            else BuyButton(i,x+8,y+98,w-16,31);
        }
        // The first page answers one question: what should I buy now?
        void TopItems(float x,float y)
        {
            float top=y+44;
            for(int i=0;i<tips.Count;i++)
            {
                var tip=tips[i];
                int key=TipKey(tip.buy);
                bool afford=f.cash>=game.PriceOf(tip.buy);
                Sheet(x,top,664,108,sheet,i==0?yellow:afford?leaf:line,4);
                Tile(MissionIcon(tip.buy),x+12,top+12,82,Mathf.Max(0,MissionPage(tip.buy)),false);
                Chip(x+108,top+10,tip.reason,i==0 && f.mission<Campaign.Count && tip.reason=="Cel kampanii"?brick:Hex("8A6A48"),Color.white);
                Text(x+108,top+34,360,30,TipTitle(tip.buy),21,bark,true);
                Text(x+108,top+62,360,20,TipHint(tip.buy),14,soft);
                if(key>=0) Change(key,RankOf(key),false,x+108,top+79,250);
                int price=game.PriceOf(tip.buy);
                if(afford)
                {
                    if(Button(x+486,top+28,164,52,Zl(price),true,leaf,(int)Icon.Coin)) { BuyTip(i); return; }
                }
                else
                {
                    Text(x+486,top+18,164,28,Zl(price),20,bark,true,TextAnchor.MiddleCenter);
                    Bar(x+486,top+50,164,16,(float)f.cash/price,yellow);
                    Text(x+486,top+69,164,22,"brakuje "+Zl(price-f.cash),13.5f,soft,true,TextAnchor.MiddleCenter);
                }
                top+=116;
            }
            if(tips.Count<3)
            {
                Text(x+8,top,648,30,tips.Count==0?"Na razie nic więcej nie trzeba kupować.":"Więcej podpowiedzi pojawi się razem z rozwojem farmy.",14,soft);
                top+=36;
            }
            Card(x,y+400,664,166,dark);
            Text(x+16,y+406,400,26,"Tak działa teraz Twoja farma",16,yellow,true);
            Text(x+400,y+406,248,26,"Tab pokaże więcej",13.5f,muted,true,TextAnchor.MiddleRight);
            FarmFlow(x+12,y+434,640);
        }
        // On the machine page: what the line needs, and its two switches.
        void LinePanel(float x,float y)
        {
            Heading(Farm.Width,x,y,"Taśma");
            Paint.Box(x,y+44,250,74,game.Weakest==Choke.Belt?Hex("FFE0CC"):Hex("F0D9A8"),11);
            Paragraph(x+12,y+50,226,64,LineAdvice(),15,bark,TextAnchor.MiddleLeft);
            Row(x,y+128,"Ostatnia minuta",Mathf.RoundToInt((float)game.packed.PerMinute)+" szt.",bark);
            Row(x,y+154,"Koszt sztuki",Money(game.PieceCost),bark);
            Row(x,y+180,"Prąd dzisiaj",Zl(f.powerBill),bark);
            Row(x,y+206,"Na regale",f.GoodsStored+" / "+3*f.RackLimit,bark);
            Divider(x,y+244);
            Text(x,y+252,250,28,"Co działa samo",16,bark,true);
            LineSwitch(Farm.Intake,"Dosypywanie do leja",f.autoIntake,x,y+286);
            LineSwitch(5,"Odkładanie na regał",f.autoPack,x,y+350);
            Paragraph(x,y+424,250,84,"Taśma jest tak szybka, jak jej najwolniejsza maszyna. Czerwona ramka pokazuje, którą ulepszyć najpierw.",14,soft);
        }
        void LineSwitch(int id,string name,bool on,float x,float y)
        {
            bool owned=f.owns[id];
            Sheet(x,y,250,56,sheet,line);
            Text(x+12,y+5,170,26,name,15.5f,bark,true);
            Text(x+12,y+28,170,20,!owned?"Kup: "+rules.machines[id].label.ToLower():on?"Włączone":"Wyłączone",13,owned && on?Hex("3F7F24"):soft,true);
            if(owned && Toggle(x+184,y+13,on) && game.ToggleDevice(id)) { sound.Click(); Save(false); }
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
                case Farm.Worker: return !f.workerToCellar && f.workshop?"Nosi plon do leja":f.Active(Farm.Lane)?"Wsypuje plon do kosza":"Nosi plon do magazynu";
                case Farm.Intake: return f.autoIntake?"Włączony":"Pauza";
                case 5: return f.autoPack?"Towar idzie na regał":"Towar czeka przy taśmie";
                case Farm.Courier: return !f.autoCourier?"Pauza":f.courierTimer==0?"Czeka na towar":
                    "Odbiór za "+Mathf.CeilToInt(game.CourierInterval-f.courierTimer)+" s";
                case Farm.Driver: return DriverState();
                default: return f.Active(i)?"Działa":"Pauza";
            }
        }
    }
}
