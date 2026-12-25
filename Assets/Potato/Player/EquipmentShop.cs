using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Ranch
    {
        static readonly string[] shopTabs={
            "Pole","Produkcja","Rozbudowa","Uprawy","Zbiory",
            "Moduły","Logistyka","Handel","Ekwipunek","Sterowanie","Rozwój","Smaki"
        };
        // Pages in the order shown. The numbers above also decide which items they list.
        static readonly int[] tabOrder={0,1,2,3,4,LevelPage,5,6,7,8,9,FlavorPage};
        const int ControlPage=9, LevelPage=10, FlavorPage=11;
        static readonly int[] tabIcons={
            Farm.Land,3,Farm.Intake,Farm.Greenhouse,Farm.Digger,(int)Icon.Gear,Farm.Courier,(int)Icon.Coin,Farm.Boots,
            (int)Icon.Switch,(int)Icon.Level+Farm.Tuning,(int)Icon.Flavor+1
        };
        static readonly Color[] tabTints={
            Hex("A9D47C"),Hex("8FD0C2"),Hex("F0C17C"),Hex("B9DC8A"),Hex("E3B98A"),Hex("BFCBD6"),
            Hex("F2B48C"),Hex("F6D77A"),Hex("9CCFE6"),Hex("D8C7A8"),Hex("F6D77A"),Hex("F4B08A")
        };
        static readonly string[] tabHints={
            "Grządki, podlewanie i pomoc Mai","Każdy automat przejmuje jedno stanowisko","Magazyn, podajnik i odbiór paczek",
            "Szybszy wzrost i lepszy plon","Wykopywanie i zbieranie bez Ciebie","Dodatki do maszyn, które już masz",
            "Nowe pola i transport między maszynami","Wyższe ceny i dodatkowa sprzedaż","Wygoda przy pracy ręcznej",
            "Włączaj i zatrzymuj automaty","Kupuj wiele razy, każdy poziom działa dalej","Droższe paczki i codzienna moda"
        };
        static readonly int[][] catalog={
            new[]{Farm.Rake,Farm.Sprinkler,Farm.Land,Farm.Planter,Farm.Feeder,Farm.Worker},
            new[]{0,1,2,3,4,5},
            new[]{Farm.Triple,Farm.SiloII,Farm.SiloIII,Farm.Intake,Farm.Drive,Farm.Courier}
        };
        static readonly int[] controls={Farm.Planter,Farm.Feeder,Farm.Worker,Farm.Intake,5,Farm.Courier};
        int shopPage;

        static int ItemId(int page,int row) => page<catalog.Length?catalog[page][row]:page*6+row;
        static int PageFor(int id)
        {
            if(id>=Farm.FirstModule) return id/6;
            for(int i=0;i<catalog.Length;i++) if(System.Array.IndexOf(catalog[i],id)>=0) return i;
            return 1;
        }
        int OwnedCount()
        {
            int n=0;
            foreach(bool bought in f.owns) if(bought) n++;
            return n;
        }
        // How many purchases on a page the player can make right now.
        int Affordable(int page)
        {
            int n=0;
            if(!f.workshop && page==1) return f.cash>=rules.workshop?1:0;
            if(!f.workshop && page==FlavorPage) return 0;
            if(page==LevelPage) { for(int i=0;i<Farm.LevelCount;i++) if((f.workshop || !Farm.LevelNeedsWorkshop(i)) && f.levels[i]<rules.levels[i].max && f.cash>=game.LevelCost(i)) n++; }
            else if(page==FlavorPage) { for(int i=0;i<Farm.FlavorCount;i++) if(!f.recipes[i] && f.cash>=rules.flavors[i].cost) n++; }
            else if(page<ControlPage) for(int r=0;r<6;r++) if(CanBuy(ItemId(page,r))) n++;
            return n;
        }
        bool CanBuy(int i) => !f.owns[i] && f.cash>=rules.machines[i].cost && !(i<6 && !f.slots[i].batch.Empty) &&
            game.MissingRequirement(i)=="";

        void ShopTabs(float x,float y)
        {
            var page=Hex("F7E6C2");
            for(int n=0;n<tabOrder.Length;n++)
            {
                int i=tabOrder[n];
                float top=y+n*48.4f;
                bool open=shopPage==i, over=!open && Paint.Over(x,top,164,44);
                // The open tab reaches the sheet of paper beside it.
                Paint.Box(x,top,open?184:164,44,line,11);
                Paint.Box(x+2.5f,top+2.5f,open?179:159,39,open?page:over?Hex("9A6536"):Hex("74451F"),9);
                if(open) Paint.Box(x+168,top+2.5f,19,39,page,0);
                Symbol(tabIcons[i],x+6,top+4,36);
                int ready=Affordable(i);
                bool items=i<ControlPage;
                Text(x+48,top+(items?2:0),ready>0?88:110,items?29:43,shopTabs[i],16,open?bark:cream,true);
                if(items)
                    for(int r=0;r<6;r++)
                        Paint.Box(x+48+13*r,top+31,11,5,f.owns[ItemId(i,r)]?open?leaf:good:open?fold:track,2);
                if(ready>0)
                {
                    Paint.Box(x+137,top+11,23,23,line,12);
                    Paint.Box(x+139,top+13,19,19,leaf,10);
                    Text(x+137,top+11,23,22,ready.ToString(),14,Color.white,true,TextAnchor.MiddleCenter);
                }
                if(Paint.Click(x,top,164,44) && !open) { shopPage=i; starConfirm=false; sound.Click(); }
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
        void PageTitle(float x,float y,int owned)
        {
            Symbol(tabIcons[shopPage],x-4,y-3,40);
            Text(x+42,y,170,36,shopTabs[shopPage],24,bark,true);
            float left=x+52+Paint.Width(shopTabs[shopPage],24,true);
            Text(left+8,y+3,x+664-left-(owned>=0?70:8),34,!f.workshop && (shopPage==1 || shopPage==FlavorPage)?"Najpierw otwórz garaż":shopPage==1?"Prąd: 1 zł za "+f.UnitsPerZloty+" szt. na stanowisku. Ponad 5 szt. trwa dłużej.":
                tabHints[shopPage],14,soft);
            if(owned>=0) Text(x+600,y,64,36,owned+" / 6",18,owned==6?Hex("3F7F24"):soft,true,TextAnchor.MiddleRight);
        }

        void ShopItems(float x,float y)
        {
            int owned=-1;
            if(shopPage<ControlPage)
            {
                owned=0;
                for(int r=0;r<6;r++) if(f.owns[ItemId(shopPage,r)]) owned++;
            }
            PageTitle(x,y,owned);
            if(!f.workshop && (shopPage==1 || shopPage==FlavorPage)) { WorkshopOffer(x,y); return; }
            if(shopPage==ControlPage) { ControlItems(x,y); return; }
            if(shopPage==LevelPage) { LevelItems(x,y); return; }
            if(shopPage==FlavorPage) { FlavorItems(x,y); return; }
            int page=shopPage;
            for(int row=0;row<6;row++) if(Item(ItemId(page,row),CardX(x,row),CardY(y,row))) return;
            if(page!=1) return;
            // Machines form one line, so show the direction between the cards.
            for(int n=0;n<5;n++) if(n!=2) Symbol(Icon.Next,CardX(x,n)+CardWidth-10,CardY(y,n)+40,31);
        }
        // True when the click has opened another page.
        bool Item(int i,float x,float y)
        {
            var d=rules.machines[i];
            bool bought=f.owns[i], module=i>=Farm.FirstModule && i!=Farm.LandIII && i!=Farm.LandIV, running=f.Active(i);
            string need=bought?"":game.MissingRequirement(i);
            bool busy=!bought && i<6 && !f.slots[i].batch.Empty, blocked=need!="", buy=CanBuy(i);
            string stats=i<6?(d.seconds/f.MachineRate(i,5)).ToString("0.#",digits)+" s / 5 szt.":
                i==Farm.Digger || i==Farm.Drone?"co "+(d.seconds/f.FieldRate).ToString("0.#",digits)+" s":
                i==Farm.Planter || i==Farm.Feeder || i==Farm.Courier?
                "co "+(i==Farm.Courier?game.CourierInterval:i==Farm.Planter?d.seconds/f.FieldRate:d.seconds).ToString("0.#",digits)+" s":"";
            float text=Picture(x,y,i,i,d.label,tabTints[shopPage],buy?leaf:line,blocked,stats==""?0:12);
            if(stats!="") Chip(x+14,y+14,stats,cream,bark);
            if(bought) Symbol(Icon.Check,x+CardWidth-45,y+11,34);
            else if(blocked) Symbol(Icon.Lock,x+CardWidth-45,y+12,34);

            string description=i==Farm.Planter && f.SeedPrice==1?d.description.Replace("za 2 zł","za 1 zł"):
                i==Farm.Courier && f.Active(Farm.Express)?d.description.Replace("30 s","10 s"):d.description;
            if(i==Farm.Digger) description="Wykopuje cały plon, jeśli jest miejsce. Limit 20 luźnych bulw na polach automatycznych.";
            if(i==Farm.Drone) description="Zabiera surowe bulwy z pola do magazynu. Omija pola ręczne.";
            Paragraph(x+10,text,CardWidth-20,blocked || busy?54:72,description,13,soft,TextAnchor.UpperCenter);

            if(blocked)
            {
                Text(x+12,y+188,CardWidth-24,18,need.StartsWith("Kup ")?need:"Wymaga: "+need,12.5f,brick,true,TextAnchor.MiddleCenter);
                if(!Button(x+12,y+206,CardWidth-24,44,Zl(d.cost)+"   Pokaż",true,Hex("8A6A48"),(int)Icon.Lock)) return false;
                shopPage=!f.workshop && Farm.NeedsWorkshop(i)?1:PageFor(d.requires>0?d.requires-1:i==Farm.SiloIII?Farm.SiloII:0);
                sound.Click();
                return true;
            }
            if(busy)
            {
                Text(x+12,y+188,CardWidth-24,18,"Najpierw opróżnij stanowisko",12.5f,brick,true,TextAnchor.MiddleCenter);
                Button(x+12,y+206,CardWidth-24,44,Zl(d.cost),false,leaf,(int)Icon.Coin);
                return false;
            }
            if(bought && !module)
            {
                string state=DeviceLabel(i);
                Paint.Box(x+12,y+206,CardWidth-24,42,Hex("DCEBBE"),10);
                Text(x+18,y+206,CardWidth-36,41,state==""?"Kupione":state,15,Hex("3F7F24"),true,TextAnchor.MiddleCenter);
                return false;
            }
            if(bought)
            {
                Paint.Box(x+12,y+206,CardWidth-24,42,running?Hex("DCEBBE"):fold,10);
                Text(x+24,y+206,104,41,running?"Działa":"Wstrzymane",15,running?Hex("3F7F24"):soft,true);
                if(!Toggle(x+CardWidth-76,y+212,running) || !game.ToggleDevice(i)) return false;
                sound.Click();
            }
            else
            {
                if(!Price(x,y,d.cost,buy) || !game.Purchase(i)) return false;
                sound.Store();
                Celebrate(i);
                Notify("Kupiono   •   "+d.label);
            }
            yard.Refresh(eye,0);
            yard.UpdateCellar(-1);
            UpdateEquipment(0);
            Save(false);
            return false;
        }
        void ControlItems(float x,float y)
        {
            for(int i=0;i<controls.Length;i++) DeviceSwitch(controls[i],x,y+46+i*70);
            float top=y+474;
            Text(x,top,664,28,"„Połącz linię” włącza podajnik z magazynu i odbiór paczek na regał.",14,soft);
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
            Heading(Farm.Land,x,y,"Plan zasiewów");
            Text(x,y+38,250,22,"Zmiany od następnego sadzenia",13,soft);
            for(int r=0;r<Farm.Rows;r++)
            {
                float top=y+64+r*120;
                bool opened=3*r<f.Area;
                Sheet(x,top,250,112,sheet,opened?line:Hex("B99763"));
                Text(x+12,top+5,100,30,"Pole "+(r+1),18,bark,true);
                if(!opened)
                {
                    int id=r==1?Farm.Land:r==2?Farm.LandIII:Farm.LandIV;
                    Symbol(id,x+10,top+36,66);
                    if(Button(x+84,top+50,154,42,Zl(rules.machines[id].cost),true,true,(int)Icon.Coin))
                    { shopPage=PageFor(id); sound.Click(); return; }
                    continue;
                }
                int v=f.plantingPlan[r];
                Text(x+88,top+5,92,30,f.manualField[r]?"Ręczne":"Automat",14,f.manualField[r]?soft:Hex("3F7F24"),true,TextAnchor.MiddleRight);
                if(Toggle(x+184,top+6,!f.manualField[r]) && game.ToggleField(r)) { sound.Click(); Save(false); }
                for(int j=0;j<Farm.Varieties;j++)
                    if(Button(x+8+79*j,top+42,76,34,Farm.Cultivar(j),true,v==j?yellow:Hex("8A6A48")) && game.PlanCrop(r,j))
                    { sound.Click(); Save(false); }
                int n=Farm.BaseYield(v);
                float secs=Farm.BaseGrowth(v)*f.GrowthSeconds/Farm.Growth;
                Text(x+12,top+80,228,24,n+" szt., "+(n+(f.Active(Farm.Selector)?2:1))+
                    " z nawozem, "+secs.ToString("0.#",digits)+" s",14,soft,true);
            }
            Text(x,y+546,250,24,"Na grządce:  F tryb,  R odmiana",13,soft,true,TextAnchor.MiddleCenter);
        }

        string DeviceLabel(int i)
        {
            switch(i)
            {
                case Farm.Planter: return !f.autoPlant?"Pauza":game.PlanterReady?"Włączona":"Brak środków lub miejsca";
                case Farm.Feeder: return !f.autoFeed?"Pauza":game.FeederReady?"Włączony":"Brak środków lub miejsca";
                case Farm.Worker: return f.workerToCellar || !f.owns[0]?"Magazyn przy polu":"Najpierw myjka";
                case Farm.Intake: return f.autoIntake?"Włączony":"Pauza";
                case 5: return f.autoPack?"Odbiór na regał":"Odbiór ręczny";
                case Farm.Courier: return !f.autoCourier?"Pauza":f.courierTimer==0?"Czeka na paczki":
                    "Odbiór za "+Mathf.CeilToInt(game.CourierInterval-f.courierTimer)+" s";
                default: return "";
            }
        }
        void DeviceSwitch(int i,float x,float y)
        {
            string label=rules.machines[i].label;
            bool on=false;
            switch(i)
            {
                case Farm.Planter: on=f.autoPlant; break;
                case Farm.Feeder: on=f.autoFeed; break;
                case Farm.Worker: label="Maja: miejsce dostawy"; break;
                case Farm.Intake: on=f.autoIntake; break;
                case 5: label="Pakowarka na regał"; on=f.autoPack; break;
                case Farm.Courier: label="Kurier z regału"; on=f.autoCourier; break;
            }
            bool owned=f.owns[i], needsWasher=i==Farm.Worker && owned && !f.owns[0];
            Sheet(x,y,664,62,sheet,line);
            Paint.Box(x+8,y+8,50,46,owned?tabTints[PageFor(i)]:Hex("D9CDB8"),9);
            Paint.Symbol(i,x+11,y+9,44,owned?Color.white:new Color(1,1,1,.5f));
            Text(x+70,y+7,330,27,label,18,bark,true);
            Text(x+70,y+31,330,23,owned?DeviceLabel(i):"Brak urządzenia",14,owned && on?Hex("3F7F24"):soft,true);
            bool pressed;
            if(!owned || needsWasher) pressed=Button(x+490,y+10,162,42,needsWasher?"Kup myjkę":"Do sklepu",true,true,(int)Icon.Shop);
            else if(i==Farm.Worker) pressed=Button(x+490,y+10,162,42,"Zmień cel");
            else pressed=Toggle(x+592,y+16,on);
            if(!pressed) return;
            if(needsWasher) shopPage=PageFor(0);
            else if(!owned) shopPage=PageFor(i);
            else if(game.ToggleDevice(i)) Save(false);
            sound.Click();
        }
    }
}
