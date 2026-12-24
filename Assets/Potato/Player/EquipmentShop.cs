using UnityEngine;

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
        const int LevelPage=10, FlavorPage=11;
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
        void ShopItems(float x,float y)
        {
            for(int n=0;n<tabOrder.Length;n++)
            {
                int i=tabOrder[n];
                float left=x+120*(n%6), top=y+39*(n/6);
                if(Button(left,top,114,31,shopTabs[i],true,shopPage==i)) { shopPage=i; starConfirm=false; sound.Click(); }
                if(i>=9) continue;
                for(int r=0;r<6;r++)
                    Fill(left+7+17*r,top+32,15,3,f.owns[ItemId(i,r)]?Models.Hex("ADFF99"):ink);
            }
            y+=84;
            if(shopPage==9)
            {
                for(int i=0;i<controls.Length;i++) DeviceSwitch(controls[i],x,y+i*62);
                Text(x,y+380,490,35,"Połącz magazyn z linią, a pakowarkę z regałem.",15,muted);
                if(f.owns[Farm.Worker] && Button(x+500,y+429,214,36,f.workerPaused?"Wznów pracę Mai":"Wstrzymaj Maję"))
                {
                    f.workerPaused=!f.workerPaused;
                    sound.Click();
                    Save(false);
                }
                Text(x,y+427,495,39,"R   Zmień odmianę     F   Zmień tryb na grządce",14,muted);
                if(Button(x+500,y+381,214,36,"Połącz linię",game.CanLinkDocks,true) && game.LinkDocks())
                {
                    sound.Click();
                    Save(false);
                }
                return;
            }
            if(shopPage==LevelPage) { LevelItems(x,y); return; }
            if(shopPage==FlavorPage) { FlavorItems(x,y); return; }
            int page=shopPage;
            if(page==1) Text(x,y+456,714,25,"Prąd   1 zł za "+f.UnitsPerZloty+" szt. na stanowisku     •     Każda kolejna piątka dodaje 20% czasu.",14,muted);
            for(int row=0;row<6;row++)
            {
                int i=ItemId(page,row);
                var d=rules.machines[i];
                float top=y+row*77;
                bool bought=f.owns[i], module=i>=Farm.FirstModule && i!=Farm.LandIII && i!=Farm.LandIV, running=f.Active(i);
                string need=game.MissingRequirement(i);
                bool busy=i<6 && !f.slots[i].batch.Empty;
                bool buy=!bought && !busy && need=="" && f.cash>=d.cost;
                Card(x,top,714,72,ink);
                Stripe(x,top,4,72,bought?(running?green:muted):buy?yellow:dark);
                Text(x+16,top+2,374,27,d.label,18,cream,true);
                string stats=i<6?(d.seconds/f.MachineRate(i,5)).ToString("0.#")+" s / 5 szt.":
                    i==Farm.Digger || i==Farm.Drone?"co "+(d.seconds/f.FieldRate).ToString("0.#")+" s":
                    i==Farm.Planter || i==Farm.Feeder || i==Farm.Courier?
                    "co "+(i==Farm.Courier?game.CourierInterval:i==Farm.Planter?d.seconds/f.FieldRate:d.seconds).ToString("0.#")+" s":"";
                Text(x+375,top+3,151,26,stats,14,muted,true,TextAnchor.MiddleRight);
                style.wordWrap=true;
                string description=i==Farm.Planter && f.SeedPrice==1?d.description.Replace("za 2 zł","za 1 zł"):
                    i==Farm.Courier && f.Active(Farm.Express)?d.description.Replace("30 s","10 s"):d.description;
                if(i==Farm.Digger) description="Wykopuje cały plon, jeśli jest miejsce. Limit 20 luźnych bulw na polach automatycznych.";
                if(i==Farm.Drone) description="Zabiera surowe bulwy z pola do magazynu. Omija pola ręczne.";
                Text(x+16,top+28,514,41,description,14,muted);
                style.wordWrap=false;
                bool toggle=bought && module, blocked=!bought && need!="";
                string label=toggle?(running?"Wstrzymaj":"Włącz"):bought?"Kupiono":busy?"Zajęte":
                    blocked?"Wymaga sprzętu":Zl(d.cost);
                if(blocked && stats=="") Text(x+379,top+3,147,26,Zl(d.cost),14,muted,true,TextAnchor.MiddleRight);
                if(Button(x+538,top+7,168,36,label,buy || toggle || blocked,buy || toggle && !running))
                {
                    if(blocked)
                    {
                        shopPage=PageFor(d.requires>0?d.requires-1:i==Farm.SiloIII?Farm.SiloII:0);
                        sound.Click();
                        return;
                    }
                    if(toggle?game.ToggleDevice(i):game.Purchase(i))
                    {
                        if(toggle) sound.Click(); else sound.Store();
                        yard.Refresh(eye,0);
                        yard.UpdateCellar(-1);
                        UpdateEquipment(0);
                        if(!toggle) Notify("Kupiono   •   "+d.label);
                        Save(false);
                    }
                }
                string hint=toggle?(running?"Aktywne":"Wstrzymano"):bought?DeviceLabel(i):
                    blocked?need:busy?"Opróżnij stanowisko":f.cash<d.cost?"Brakuje "+Zl(d.cost-f.cash):"";
                Text(x+530,top+44,184,25,hint,hint.Length>22?12:13,bought && running?
                    Models.Hex("ADFF99"):muted,true,TextAnchor.MiddleCenter);
            }
        }
        void FieldPlans(float x,float y)
        {
            Text(x,y,306,35,"Plan zasiewów",22,cream,true);
            Text(x,y+34,307,28,"Zmiany od następnego sadzenia",14,muted);
            for(int r=0;r<Farm.Rows;r++)
            {
                float top=y+69+r*113;
                bool opened=3*r<f.Area;
                Card(x,top,308,105,ink);
                Text(x+12,top+4,138,29,"Pole "+(r+1),17,cream,true);
                if(!opened)
                {
                    int id=r==1?Farm.Land:r==2?Farm.LandIII:Farm.LandIV;
                    if(Button(x+12,top+43,280,42,"Rozbuduj   •   "+rules.machines[id].cost+" zł"))
                    { shopPage=PageFor(id); sound.Click(); return; }
                    continue;
                }
                int v=f.plantingPlan[r];
                if(Button(x+141,top+5,154,29,f.manualField[r]?"Ręczne":"Automatyka",true,!f.manualField[r])
                    && game.ToggleField(r)) { sound.Click(); Save(false); }
                for(int j=0;j<Farm.Varieties;j++)
                    if(Button(x+11+96*j,top+40,92,31,Farm.Cultivar(j),true,v==j) && game.PlanCrop(r,j))
                    { sound.Click(); Save(false); }
                int n=Farm.BaseYield(v);
                float secs=Farm.BaseGrowth(v)*f.GrowthSeconds/Farm.Growth;
                Text(x+11,top+76,291,24,n+" szt.   •   "+(n+(f.Active(Farm.Selector)?2:1))+
                    " z nawozem   •   "+secs.ToString("0.#")+" s",14,cream);
            }
            Text(x,y+522,306,30,"Tryb ręczny wyłącza pomoc na polu.",14,muted);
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
                case Farm.Worker: label="Maja   /   miejsce dostawy"; break;
                case Farm.Intake: on=f.autoIntake; break;
                case 5: label="Pakowarka → regał"; on=f.autoPack; break;
                case Farm.Courier: label="Regał → kurier"; on=f.autoCourier; break;
            }
            Card(x,y,714,59,ink);
            Text(x+15,y+9,270,40,label,17,cream,true);
            Text(x+283,y+9,237,40,f.owns[i]?DeviceLabel(i):"Brak urządzenia",15,muted);
            string action=i==Farm.Worker?"Zmień cel":on?"Wstrzymaj":"Włącz";
            bool needsWasher=i==Farm.Worker && f.owns[i] && !f.owns[0];
            if(Button(x+542,y+10,159,39,needsWasher?"Kup myjkę":f.owns[i]?action:"Kup sprzęt",true,f.owns[i]&&!on))
            {
                if(needsWasher) shopPage=PageFor(0);
                else if(!f.owns[i]) shopPage=PageFor(i);
                else if(game.ToggleDevice(i)) Save(false);
                sound.Click();
            }
        }
    }
}
