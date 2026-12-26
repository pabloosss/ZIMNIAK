using System.Collections.Generic;
using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // What the shop sells and what a level of it gives. The drawing is in UpgradePages, UpgradeCard and LinePage.
    public sealed partial class Ranch
    {
        // An upgrade is named by its icon: an equipment ID, LandCard, Icon.Level plus a level index, or Icon.Flavor plus a recipe.
        const int LandCard=8, FirstLevel=(int)Icon.Level, FirstFlavor=(int)Icon.Flavor;
        // The picture of a machine that is no longer sold.
        const int FeedIcon=10;
        // Upgrades appear together with the chapters of the campaign,
        // so the pages never show more than the player can make sense of.
        static readonly Dictionary<int,int> unlocks=Unlocks();
        static Dictionary<int,int> Unlocks()
        {
            var list=new Dictionary<int,int> {{Farm.Surplus,1},{Farm.Silo,2},{FirstLevel+Farm.Orders,3},{FirstLevel+Farm.NightShift,5}};
            for(int i=0;i<Campaign.Count;i++)
            {
                var m=Campaign.At(i);
                int key=m.goal==Goal.Land?LandCard:m.goal==Goal.Buy?m.id:m.goal==Goal.Raise?FirstLevel+m.id:-1;
                if(key>=0 && !list.ContainsKey(key)) list[key]=m.chapter;
            }
            return list;
        }
        // The furthest chapter reached. A save from an older version may have to come back to a few new steps.
        int shopChapter;

        static bool IsFlavor(int key) => key>=FirstFlavor && key<FirstField;
        // A place at the belt where the machine itself has not been bought yet.
        bool IsStation(int key) => key>=0 && key<Farm.Machines && key>=f.steps;
        bool Unlocked(int key) => IsField(key)?key-FirstField<f.Fields:f.stars>0 || RankOf(key)>0 || IsGoal(key) || !unlocks.TryGetValue(key,out int chapter) || shopChapter>=chapter;
        bool Listed(int key) => Unlocked(key) && !(key<FirstLevel && key!=LandCard && game.Outdated(key));

        int RankOf(int key) => IsField(key)?f.fieldLevels[key-FirstField]:key==LandCard?f.Fields:IsFlavor(key)?f.recipes[key-FirstFlavor]?1:0:key>=FirstLevel?f.levels[key-FirstLevel]:f.Rank(key);
        int MaxOf(int key) => IsField(key)?Farm.FieldLevels:key==LandCard?Farm.Rows:IsFlavor(key)?1:key>=FirstLevel?rules.levels[key-FirstLevel].max:rules.machines[key].max;
        int CostOf(int key) => IsField(key)?game.FieldPrice(key-FirstField):key==LandCard?game.LandCost:IsFlavor(key)?rules.flavors[key-FirstFlavor].cost:
            key>=FirstLevel?game.LevelCost(key-FirstLevel):IsStation(key)?game.StationCost:game.PriceOf(key);
        string TitleOf(int key) => IsField(key)?L("Pole ")+(key-FirstField+1):key==LandCard?f.Fields<Farm.OldLand?"Nowe wielkie pole":"Pole na złotej ziemi":IsFlavor(key)?rules.flavors[key-FirstFlavor].label:
            key>=FirstLevel?rules.levels[key-FirstLevel].label:IsStation(key)?rules.recipes[key].station:key==Farm.Pail?GearName(Mathf.Min(f.Rank(key)+1,MaxOf(key))):rules.machines[key].label;
        // What the player will carry potatoes with at a level.
        static string GearName(int level) => level<=1?"Wiadro":level==Farm.BarrowGear?"Taczka":level<Farm.VacuumGear?"Większa taczka":level==Farm.VacuumGear?"Odkurzacz":level<Farm.TractorGear?"Większy zbiornik":level==Farm.TractorGear?"Traktor":"Większa przyczepa";
        static int GearIcon(int level) => (int)(level<=0?Icon.Hands:level<Farm.BarrowGear?Icon.Pail:level<Farm.VacuumGear?Icon.Cart:Icon.Bucket);
        string AboutOf(int key) => IsField(key)?"O połowę więcej ziemniaków z całego pola.":key==LandCard?f.Fields<Farm.OldLand?"Pełne ziemniaków. Każde pole podnosi też wszystkie ceny.":"Złota ziemia: dwa razy więcej ziemniaków i wyższe ceny.":
            IsFlavor(key)?"Nowy smak. Każda paczka jest droższa.":
            key>=FirstLevel?rules.levels[key-FirstLevel].description:IsStation(key)?rules.recipes[key].description:rules.machines[key].description;
        string NeedOf(int key) => key==LandCard || IsField(key)?"":IsFlavor(key)?f.steps<Farm.SaltStep?rules.recipes[Farm.SaltStep-1].station:"":
            key<FirstLevel?IsStation(key)?key>f.steps?rules.recipes[key-1].station:"":f.owns[key] && key!=Farm.Lane?"":game.MissingRequirement(key):
            f.steps<Farm.LevelStep(key-FirstLevel)?f.workshop?rules.recipes[Farm.LevelStep(key-FirstLevel)-1].station:"Garaż":"";
        bool CanBuy(int key) => RankOf(key)<MaxOf(key) && f.cash>=CostOf(key) && NeedOf(key)=="";
        bool BuyCard(int key) => IsField(key)?game.RaiseField(key-FirstField):key==LandCard?game.BuyLand():IsFlavor(key)?game.BuyRecipe(key-FirstFlavor):key>=FirstLevel?game.Raise(key-FirstLevel):
            f.owns[key]?game.Improve(key):game.Purchase(key);

        // The one number that a level changes, in the words of the player.
        string Effect(int key,int level)
        {
            string Seconds(float n) => L("co ")+n.ToString("0.#",digits)+" s";
            float pace=Farm.RateAt(key<FirstLevel && key>=0?key:Farm.Machines,level);
            if(key==LandCard) return level+(level==1?L(" pole"):level<5?L(" pola"):L(" pól"));
            if(IsField(key)) return Number(f.FieldCrop(key-FirstField,Mathf.Min(level,Farm.FieldLevels)))+L(" szt.");
            if(IsFlavor(key)) return Money(PackPriceWith(key-FirstFlavor,level>0));
            if(key>=FirstLevel)
                switch(key-FirstLevel)
                {
                    case Farm.Brand: return "+"+8*level+"%";
                    case Farm.Tuning: return Farm.RowAt(level)+L(" szt.");
                    case Farm.Compost: return "+"+Farm.SoilYield*level+L(" szt.");
                    case Farm.Orders: return "+"+15*level+"%";
                    default: return 10+5*level+"%, "+(2+level)+" h";
                }
            switch(key)
            {
                case Farm.Rake: return "+"+25*level+"%";
                case Farm.Boots: case Farm.Tools: return "+"+(key==Farm.Tools?20:10)*level+"%";
                case Farm.Pail: return Number(Farm.TankAt(level))+L(" szt.");
                case Farm.Silo: return Number(Farm.CellarAt(level))+L(" szt.");
                case Farm.Lane: return level==0?"brak":Farm.LaneFields(level)+(Farm.LaneFields(level)<5?L(" pola"):L(" pól"));
                case Farm.Depot: return Number(Farm.DepotAt(level))+L(" szt.");
                case Farm.Triple: return 1+level+(level==0?L(" rząd"):level<4?L(" rzędy"):L(" rzędów"));
                case Farm.Golden: return Farm.GoldenStep*level+"%";
                case Farm.Belts: return 1+level+(level==0?L(" taśma"):level<4?L(" taśmy"):L(" taśm"));
                case Farm.Slices: return 100+10*level+L(" szt.");
            }
            if(Farm.IsHire(key)) return level==0?"brak":100+20*(level-1)+"%";
            if(level==0) return key<Farm.Machines?"korba":key==Farm.Sprinkler || key==Farm.Guard?"0%":"brak";
            // With the people who help at this machine, so the number is the same everywhere.
            if(key<Farm.Machines) return PerMinute(f.owns[key]?game.Steady(key)*pace/Farm.MotorAt(f.Rank(key)):60*f.RowSize*pace*f.LineRate/rules.machines[key].seconds);
            switch(key)
            {
                case Farm.Sprinkler: return "+"+(5*level+10*Mathf.Max(0,level-Farm.RoofLevel+1))+"%";
                case Farm.Hives: return Seconds(f.BeeInterval(level));
                case Farm.Bell: return Farm.BellSeconds(level)+" s";
                case Farm.Intake: return PerSecond(f.HopperLimit/2/game.IntakeSeconds(level));
                case Farm.Worker: return 100+20*(level-1)+"%";
                case Farm.Courier: return Seconds(rules.machines[key].seconds/pace);
                case Farm.Cargo: return f.CargoAt(level)+L(" szt.");
                case Farm.Drone:
                    int flying=Mathf.Min(Farm.MaxCollectors,1+level/2);
                    return flying+" × "+(2+2*level)+L(" szt.");
                case Farm.Guard: return Farm.GuardShare(level)+"%";
                case Farm.Driver: return f.TruckAt(level)+L(" szt., ")+L(Seconds(rules.machines[Farm.Driver].seconds/(1+.15f*(level-1))));
                case Farm.Surplus: return f.Scaled(10*level)+L(" szt.");
                default: return "działa";
            }
        }
        // The price of a packet without this recipe or with it, next to all the others.
        double PackPriceWith(int recipe,bool known)
        {
            bool had=f.recipes[recipe];
            f.recipes[recipe]=known;
            double price=f.PackPrice(rules,100);
            f.recipes[recipe]=had;
            return price;
        }
        // What that number stands for.
        string Measure(int key)
        {
            if(key==LandCard) return "tyle wielkich pól uprawiasz";
            if(IsField(key)) return "z całego pola";
            if(IsFlavor(key)) return "cena każdej paczki chipsów";
            if(IsStation(key)) return "cena ziemniaka po tej maszynie";
            if(key<Farm.Machines) return "szybkość maszyny";
            if(key>=FirstLevel)
                switch(key-FirstLevel)
                {
                    case Farm.Brand: return "do ceny całego towaru";
                    case Farm.Tuning: return "w rzędzie";
                    case Farm.Compost: return "z każdego kawałka pola";
                    case Farm.Orders: return "do nagród za zamówienia";
                    default: return "zarobku, gdy nie grasz, i jak długo";
                }
            if(Farm.IsHire(key) || key==Farm.Worker) return "tempo pracy";
            switch(key)
            {
                case Farm.Rake: return "do szybkości zbierania i sadzenia";
                case Farm.Boots: return "do szybkości chodzenia";
                case Farm.Tools: return "do tempa każdego rolnika";
                case Farm.Pail: return "uniesiesz za jednym razem";
                case Farm.Silo: case Farm.Depot: return "mieści skrzynia";
                case Farm.Lane: return "obsługuje taśma";
                case Farm.Triple: return "na jeden obrót korby";
                case Farm.Sprinkler: return "do szybkości wzrostu";
                case Farm.Courier: return "zabiera całą skrzynię towarów";
                case Farm.Cargo: return "na jeden lot";
                case Farm.Drone: return "tyle dronów i tyle każdy unosi";
                case Farm.Guard: return "nagrody za okazję, której nie złapiesz";
                case Farm.Driver: return "na jeden kurs";
                case Farm.Surplus: return "ziemniaków na raz";
                case Farm.Intake: return "wjeżdża do leja";
                case Farm.Golden: return "miejsc na polu daje podwójny plon, a na złotej ziemi potrójny";
                case Farm.Hives: return "jedno pole od razu dojrzewa";
                case Farm.Bell: return "całe pole pracuje dwa razy szybciej";
                case Farm.Belts: return "tyle taśm naraz robi chipsy";
                case Farm.Slices: return "towaru ze 100 ziemniaków";
                default: return "";
            }
        }
        // A level that brings something more than a bigger number, or nothing.
        string Milestone(int key,out int level)
        {
            int rank=RankOf(key);
            var steps=key==Farm.Tools?new[]{(Farm.SmallTractor,"rolnicy na małych traktorach"),(Farm.LargeTractor,"duże traktory, cały pas naraz")}:
                key==Farm.Pail?new[]{(Farm.BarrowGear,"taczka"),(Farm.VacuumGear,"odkurzacz, szeroki pas"),(Farm.TractorGear,"własny traktor, pas na 9 metrów")}:
                key==Farm.Sprinkler?new[]{(Farm.RoofLevel,"szklarnia, od teraz +15% na poziom")}:
                key==Farm.Courier?new[]{(Farm.PalletLevel,"premia za każde 20 paczek naraz")}:
                key==FirstLevel+Farm.Orders?new[]{(Farm.TrustLevel,"miasto też płaci więcej")}:
                key==FirstLevel+Farm.Brand?new[]{(Farm.QualityLevel,"dopłata za jakość od 95")}:
                key==Farm.Drone?new[]{(2,"drugi dron"),(4,"trzeci dron"),(6,"czwarty dron"),(8,"piąty dron")}:null;
            level=0;
            if(steps==null) return "";
            foreach(var step in steps) if(step.Item1>rank) { level=step.Item1; return step.Item2; }
            return "";
        }
        static string PerSecond(float n) => n.ToString("0.0",digits)+L(" szt./s");
        // Everything on the pages that the player can buy at this moment.
        int readyNow;
        float readyClock;
        int ReadyUpgrades()
        {
            readyClock-=Time.unscaledDeltaTime;
            if(readyClock>0) return readyNow;
            readyClock=.4f;
            readyNow=0;
            for(int i=0;i<Farm.Spots;i++) readyNow+=spotReady[i]=ReadyIn(i);
            return readyNow;
        }

        void Purchased(int key)
        {
            int rank=RankOf(key);
            Notify(L("Kupiono   •   ")+L(TitleOf(key))+(MaxOf(key)>1 && key!=LandCard && rank>1?L("   poziom ")+rank:""));
            RefreshFarm();
            sound.Store();
            Save(false);
        }

        string DeviceLabel(int i)
        {
            switch(i)
            {
                case Farm.Courier: return f.courierTimer==0?"Czeka na towar":
                    L("Odbiór za ")+Mathf.CeilToInt(game.CourierInterval-f.courierTimer)+" s";
                case Farm.Drone: return L("W powietrzu ")+game.FlyingDrones+L(" z ")+f.Collectors;
                case Farm.Cargo: return game.cargoSlot>=0?L("Wozi do: ")+L(Farm.Clients[f.contracts[game.cargoSlot].client]):"Czeka na paczki";
                default: return "";
            }
        }
    }
}
