using System.Collections.Generic;
using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // What the shop sells and what a level of it gives. The drawing is in ShopPages and ShopDetail.
    public sealed partial class Ranch
    {
        // A tile is named by its icon: an equipment ID, LandCard, Icon.Level plus a level index, or Icon.Flavor plus a recipe.
        const int LandCard=8, FirstLevel=(int)Icon.Level, FirstFlavor=(int)Icon.Flavor;
        // Pictures of machines that are no longer sold.
        const int FeedIcon=10, SpadeIcon=24;
        const int TopPage=0, FieldPage=1, StaffPage=2, MachinePage=3, SalePage=4, DronePage=5, FlavorPage=6, TownPage=7, FreshPage=8;
        static readonly string[] shopTabs={"Polecane","Pole","Ludzie","Maszyny","Sprzedaż","Drony","Smaki","Miasto","Od nowa"};
        static readonly int[] tabIcons={
            (int)Icon.Star,LandCard,Farm.Worker,(int)Icon.Packed,(int)Icon.Coin,Farm.Drone,(int)Icon.Flavor+1,Farm.Fame,(int)Icon.Golden
        };
        // Every department has a colour of its own: the tab, the page and the tiles.
        static readonly Color[] tabTints={
            Hex("FFC94F"),Hex("7CC04B"),Hex("F09A48"),Hex("4FB7A8"),Hex("EE7F68"),Hex("7FA4EE"),Hex("F7A23D"),Hex("D584B4"),Hex("EBC03A")
        };
        static readonly string[] tabHints={
            "To teraz da Ci najwięcej","Więcej ziemniaków i lżejsza praca","Kto gdzie pracuje","Taśma jest tak szybka, jak jej najwolniejsza maszyna",
            "Kto sprzedaje za Ciebie i za ile","Latają nad polem i do miasta","Droższe paczki i codzienna moda","Umowy na paczki i skup obierek","Zacznij od nowa ze stałą premią"
        };
        sealed class Shelf
        {
            public readonly string name;
            public readonly int row;
            public readonly int[] keys;
            public Shelf(int line,string title,params int[] list) { row=line; name=title; keys=list; }
        }
        static readonly Shelf[][] shelves={
            new Shelf[0],
            new[]{new Shelf(0,"Grządki",LandCard,FirstLevel+Farm.Compost,Farm.Sprinkler,Farm.Golden,Farm.Hives,Farm.Silo),
                new Shelf(1,"Praca na polu",Farm.Tools,Farm.Bell,Farm.Lane),new Shelf(1,"Dla Ciebie",Farm.Pail,Farm.Rake,Farm.Boots)},
            new[]{new Shelf(0,"Ludzie",Farm.Worker,Farm.Olek,Farm.Franek,Farm.Zosia,Farm.Staszek,Farm.Bartek,Farm.Kasia,Farm.Hania)},
            new[]{new Shelf(0,"Maszyny w kolejności taśmy",0,1,2,3,4,5),
                new Shelf(1,"Cała taśma",Farm.Slices,Farm.Width,FirstLevel+Farm.Tuning,Farm.Thermostat,Farm.Triple),new Shelf(1,"Początek i koniec",Farm.Intake,Farm.Depot)},
            new[]{new Shelf(0,"Sprzedają za Ciebie",Farm.Driver,Farm.Courier,Farm.Surplus,Farm.Kiosk),
                new Shelf(1,"Wyższe ceny",FirstLevel+Farm.Brand,FirstLevel+Farm.Orders,Farm.Starch)},
            new[]{new Shelf(0,"Twoje drony",Farm.Drone,Farm.Guard,Farm.Cargo)},
            new[]{new Shelf(0,"Przepisy",FirstFlavor,FirstFlavor+1,FirstFlavor+2,FirstFlavor+3,FirstFlavor+4)},
            new Shelf[0],
            new[]{new Shelf(0,"Na zawsze",FirstLevel+Farm.NightShift)}
        };
        static readonly int[][] catalog=System.Array.ConvertAll(shelves,page =>
        {
            var all=new List<int>();
            foreach(var shelf in page) all.AddRange(shelf.keys);
            return all.ToArray();
        });
        // Tabs and single upgrades appear together with the chapters of the campaign,
        // so the shop never shows more than the player can make sense of.
        static readonly int[] opensWith={0,0,1,1,1,3,4,3,5};
        static readonly Dictionary<int,int> unlocks=Unlocks();
        static Dictionary<int,int> Unlocks()
        {
            var list=new Dictionary<int,int> {{Farm.Surplus,1},{Farm.Silo,2},{Farm.Starch,3},{FirstLevel+Farm.Orders,3},{FirstLevel+Farm.NightShift,5}};
            for(int i=0;i<Campaign.Count;i++)
            {
                var m=Campaign.At(i);
                int key=m.goal==Goal.Land?LandCard:m.goal==Goal.Buy?m.id:m.goal==Goal.Raise?FirstLevel+m.id:-1;
                if(key>=0 && !list.ContainsKey(key)) list[key]=m.chapter;
            }
            return list;
        }
        int shopPage;
        // The furthest chapter reached. A save from an older version may have to come back to a few new steps.
        int shopChapter;

        static bool IsFlavor(int key) => key>=FirstFlavor;
        // A place at the belt where the machine itself has not been bought yet.
        bool IsStation(int key) => key>=0 && key<Farm.Machines && key>=f.steps;
        bool Unlocked(int key) => f.stars>0 || RankOf(key)>0 || !unlocks.TryGetValue(key,out int chapter) || shopChapter>=chapter;
        bool Listed(int key) => Unlocked(key) && !(key<FirstLevel && key!=LandCard && game.Outdated(key));
        bool PageOpen(int page) => shopChapter>=opensWith[page] || f.stars>0 || System.Array.Exists(catalog[page],key=>!IsFlavor(key) && RankOf(key)>(key==LandCard?1:0));
        static int PageFor(int key)
        {
            for(int i=0;i<catalog.Length;i++) if(System.Array.IndexOf(catalog[i],key)>=0) return i;
            return FieldPage;
        }

        int RankOf(int key) => key==LandCard?f.land:IsFlavor(key)?f.recipes[key-FirstFlavor]?1:0:key>=FirstLevel?f.levels[key-FirstLevel]:f.Rank(key);
        int MaxOf(int key) => key==LandCard?Farm.MaxBeds:IsFlavor(key)?1:key>=FirstLevel?rules.levels[key-FirstLevel].max:rules.machines[key].max;
        int CostOf(int key) => key==LandCard?game.LandCost:IsFlavor(key)?rules.flavors[key-FirstFlavor].cost:
            key>=FirstLevel?game.LevelCost(key-FirstLevel):IsStation(key)?game.StationCost:game.PriceOf(key);
        string TitleOf(int key) => key==LandCard?"Nowa grządka":IsFlavor(key)?rules.flavors[key-FirstFlavor].label:
            key>=FirstLevel?rules.levels[key-FirstLevel].label:IsStation(key)?rules.recipes[key].station:rules.machines[key].label;
        string AboutOf(int key) => key==LandCard?"Kolejne miejsce na ziemniaki.":
            IsFlavor(key)?key==FirstFlavor?"Klasyczne chipsy bez dodatkowych kosztów.":"Przyprawy: "+rules.flavors[key-FirstFlavor].spice+" zł za 5 szt.":
            key>=FirstLevel?rules.levels[key-FirstLevel].description:IsStation(key)?rules.recipes[key].description:rules.machines[key].description;
        string NeedOf(int key) => key==LandCard?"":IsFlavor(key)?f.steps<Farm.SaltStep?rules.recipes[Farm.SaltStep-1].station:"":
            key<FirstLevel?IsStation(key)?key>f.steps?rules.recipes[key-1].station:"":f.owns[key] && key!=Farm.Lane?"":game.MissingRequirement(key):
            f.steps<Farm.LevelStep(key-FirstLevel)?f.workshop?rules.recipes[Farm.LevelStep(key-FirstLevel)-1].station:"Garaż":"";
        bool CanBuy(int key) => RankOf(key)<MaxOf(key) && f.cash>=CostOf(key) && NeedOf(key)=="";
        bool BuyCard(int key) => key==LandCard?game.BuyLand():IsFlavor(key)?game.ChooseFlavor(key-FirstFlavor):key>=FirstLevel?game.Raise(key-FirstLevel):
            f.owns[key]?game.Improve(key):game.Purchase(key);

        // The one number that a level changes, in the words of the player.
        string Effect(int key,int level)
        {
            string Seconds(float n) => "co "+n.ToString("0.#",digits)+" s";
            float pace=Farm.RateAt(key<FirstLevel && key>=0?key:Farm.Machines,level);
            if(key==LandCard) return level+(level==1?" grządka":level<5?" grządki":" grządek");
            if(IsFlavor(key)) return Money(f.PackPrice(rules,100,key-FirstFlavor));
            if(key>=FirstLevel)
                switch(key-FirstLevel)
                {
                    case Farm.Brand: return "+"+8*level+"%";
                    case Farm.Tuning: return "+"+10*level+"%";
                    case Farm.Compost: return "+"+level+" szt.";
                    case Farm.Orders: return "+"+15*level+"%";
                    default: return 10+5*level+"%, "+(2+level)+" h";
                }
            switch(key)
            {
                case Farm.Rake: return (3.35f+.45f*level).ToString("0.0",digits)+" m";
                case Farm.Boots: case Farm.Tools: return "+"+(key==Farm.Tools?20:10)*level+"%";
                case Farm.Pail: return Farm.Capacity+10*level+" szt.";
                case Farm.Silo: return 100*(1+level)+" szt.";
                case Farm.Lane: return level==0?"brak":Farm.LaneFields(level)+(Farm.LaneFields(level)<5?" pola":" pól");
                case Farm.Depot: return Farm.DepotSize*(1+level)+" szt.";
                case Farm.Triple: return 1+level+(level==0?" rząd":level<4?" rzędy":" rzędów");
                case Farm.Width: return 2+level+" szt.";
                case Farm.Golden: return Farm.GoldenStep*level+"%";
                case Farm.Slices: return 100+10*level+" szt.";
                case Farm.Thermostat: return level==0?"pełny koszt":"−"+10*level+"%";
            }
            if(Farm.IsHire(key)) return level==0?"brak":100+20*(level-1)+"%";
            if(level==0) return key<Farm.Machines?"korba":key==Farm.Sprinkler?"konewka":key==Farm.Starch?"2 zł":"brak";
            if(key<Farm.Machines) return PerSecond(f.RowSize*pace*f.LineRate/rules.machines[key].seconds);
            switch(key)
            {
                case Farm.Sprinkler: return "+"+(5*(level-1)+10*Mathf.Max(0,level-Farm.RoofLevel+1))+"%";
                case Farm.Hives: return Seconds(f.BeeInterval(level));
                case Farm.Bell: return Farm.BellSeconds(level)+" s";
                case Farm.Intake: return PerSecond(f.HopperLimit/2/game.IntakeSeconds(level));
                case Farm.Worker: return 100+20*(level-1)+"%";
                case Farm.Courier: case Farm.Kiosk: return Seconds(rules.machines[key].seconds/pace);
                case Farm.Cargo: return 3*level+" szt.";
                case Farm.Drone:
                    int flying=Mathf.Min(Farm.MaxCollectors,1+level/2);
                    return flying+" × "+(2+2*level)+" szt.";
                case Farm.Guard: return Seconds(rules.machines[key].seconds/f.DroneRate/(1+.25f*(level-1)));
                case Farm.Driver: return 10+10*level+" szt., "+Seconds(rules.machines[Farm.Driver].seconds/(1+.15f*(level-1)));
                case Farm.Starch: return 2+2*level+" zł";
                case Farm.Surplus: return 10*level+" szt.";
                default: return "działa";
            }
        }
        // What that number stands for.
        string Measure(int key)
        {
            if(key==LandCard) return "tyle grządek uprawiasz";
            if(IsFlavor(key)) return "cena paczki o jakości 100";
            if(IsStation(key)) return "cena ziemniaka po tej maszynie";
            if(key<Farm.Machines) return "szybkość maszyny";
            if(key>=FirstLevel)
                switch(key-FirstLevel)
                {
                    case Farm.Brand: return "do ceny całego towaru";
                    case Farm.Tuning: return "do szybkości wszystkich silników";
                    case Farm.Compost: return "z każdego zbioru grządki";
                    case Farm.Orders: return "do nagród za zamówienia";
                    default: return "zarobku, gdy nie grasz, i jak długo";
                }
            if(Farm.IsHire(key) || key==Farm.Worker) return "tempo pracy";
            switch(key)
            {
                case Farm.Rake: return "z tej odległości podnosisz";
                case Farm.Boots: return "do szybkości chodzenia";
                case Farm.Tools: return "do tempa każdego rolnika";
                case Farm.Pail: return "mieści Twoje wiadro";
                case Farm.Silo: case Farm.Depot: return "mieści skrzynia";
                case Farm.Lane: return "obsługuje taśma";
                case Farm.Triple: return "na jeden obrót korby";
                case Farm.Width: return "w każdym rzędzie na taśmie";
                case Farm.Thermostat: return "kosztu oleju i prądu";
                case Farm.Sprinkler: return "do szybkości wzrostu";
                case Farm.Courier: return "zabiera całą skrzynię towarów";
                case Farm.Kiosk: return "sprzedaje jedną paczkę";
                case Farm.Cargo: return "na jeden lot";
                case Farm.Drone: return "tyle dronów i tyle każdy unosi";
                case Farm.Guard: return "przegania jednego chrząszcza";
                case Farm.Driver: return "na jeden kurs";
                case Farm.Starch: return "za 10 obierek";
                case Farm.Surplus: return "ziemniaków na raz";
                case Farm.Intake: return "wjeżdża do leja";
                case Farm.Golden: return "grządek daje podwójny plon";
                case Farm.Hives: return "jedno pole od razu dojrzewa";
                case Farm.Bell: return "całe pole pracuje dwa razy szybciej";
                case Farm.Slices: return "towaru ze 100 ziemniaków";
                default: return "";
            }
        }
        // A level that brings something more than a bigger number, or nothing.
        string Milestone(int key,out int level)
        {
            int rank=RankOf(key);
            var steps=key==Farm.Tools?new[]{(Farm.OnePass,"cała grządka za jednym podejściem"),(Farm.WholeField,"całe pole za jednym podejściem")}:
                key==Farm.Sprinkler?new[]{(1,"nikt już nie podlewa ręcznie"),(Farm.RoofLevel,"szklarnia, od teraz +15% na poziom")}:
                key==Farm.Courier?new[]{(Farm.PalletLevel,"premia za każde 20 paczek naraz")}:
                key==FirstLevel+Farm.Orders?new[]{(Farm.TrustLevel,"miasto też płaci więcej")}:
                key==FirstLevel+Farm.Brand?new[]{(Farm.QualityLevel,"dopłata za jakość od 95")}:
                key==Farm.Drone?new[]{(2,"drugi dron"),(4,"trzeci dron"),(6,"czwarty dron"),(8,"piąty dron")}:null;
            level=0;
            if(steps==null) return "";
            foreach(var step in steps) if(step.Item1>rank) { level=step.Item1; return step.Item2; }
            return "";
        }
        static string PerSecond(float n) => n.ToString("0.0",digits)+" szt./s";
        // Machines that must stand before a page makes sense.
        static int StepFor(int page) => page==MachinePage?1:page==FlavorPage?Farm.SaltStep:page==TownPage?Farm.Machines:0;
        // How many purchases on a page the player can make right now.
        int Affordable(int page)
        {
            int n=0;
            if(f.steps<StepFor(page)) return page==MachinePage && f.cash>=game.StationCost?1:0;
            if(page==TownPage) for(int i=0;i<Farm.ContractCount;i++) if(game.PacksFor(i)>0) n++;
            if(page==TopPage) return tips.FindAll(tip=>f.cash>=game.PriceOf(tip.buy)).Count;
            foreach(int key in catalog[page]) if(CanBuy(key) && Listed(key)) n++;
            return n;
        }

        void Purchased(int key)
        {
            int rank=RankOf(key);
            Notify("Kupiono   •   "+TitleOf(key)+(MaxOf(key)>1 && key!=LandCard && rank>1?"   poziom "+rank:""));
            yard.Refresh(eye,0);
            yard.UpdateCellar(false);
            UpdateEquipment(0);
            RefreshTips();
            sound.Store();
            Save(false);
        }

        string DeviceLabel(int i)
        {
            switch(i)
            {
                case Farm.Worker: return !f.workerToCellar && f.workshop?"Nosi plon do leja":f.Active(Farm.Lane)?"Wsypuje plon do kosza":"Nosi plon do skrzyni";
                case Farm.Intake: return f.autoIntake?"Włączony":"Pauza";
                case Farm.Courier: return !f.autoCourier?"Pauza":f.courierTimer==0?"Czeka na towar":
                    "Odbiór za "+Mathf.CeilToInt(game.CourierInterval-f.courierTimer)+" s";
                case Farm.Driver: return DriverState();
                case Farm.Hives: return f.Active(i)?"Wylot za "+Mathf.CeilToInt(Mathf.Max(0,f.BeeInterval(f.Rank(i))-f.beeTimer))+" s":"Pauza";
                case Farm.Drone: case Farm.Guard: case Farm.Cargo: return f.Active(i)?FleetState(i):"Pauza";
                default: return f.Active(i)?"Działa":"Pauza";
            }
        }
    }
}
