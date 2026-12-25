using System;

namespace Potato
{
    // Numbers worth remembering. The first ten add up over all farms, the rest describe the current one.
    public enum Stat { Grown, RawSold, Packs, Money, Orders, Contracts, Beetles, Peels, Records, Trips,
        Machines, Motors, People, Drones, Beds, Flavors, Linked, Keepsakes, Stars }

    public sealed class Feat
    {
        public readonly string name, hint;
        public readonly Stat stat;
        public readonly int amount;
        public Feat(string name,string hint,Stat stat,int amount) { this.name=name; this.hint=hint; this.stat=stat; this.amount=amount; }
    }

    // Achievements. They are only a memento and give no bonus.
    public static class Feats
    {
        static readonly Feat[] all=
        {
            new Feat("Pierwsza łopata","Wykop swoje pierwsze ziemniaki",Stat.Grown,1),
            new Feat("Prosto z pola","Sprzedaj 100 surowych ziemniaków",Stat.RawSold,100),
            new Feat("Garaż otwarty","Postaw pierwszą maszynę",Stat.Machines,1),
            new Feat("Pierwszy tysiąc","Zarób łącznie 1000 zł",Stat.Money,1000),
            new Feat("Pełna taśma","Postaw wszystkie sześć maszyn",Stat.Machines,6),
            new Feat("Chrup!","Sprzedaj pierwszą paczkę chipsów",Stat.Packs,1),
            new Feat("Tona szczęścia","Zbierz 1000 ziemniaków",Stat.Grown,1000),
            new Feat("Postrach stonki","Przepędź 50 chrząszczy",Stat.Beetles,50),
            new Feat("Bez korby","Kup silniki do wszystkich maszyn",Stat.Motors,6),
            new Feat("Słowny dostawca","Zrealizuj 10 zamówień",Stat.Orders,10),
            new Feat("Karton za kartonem","Sprzedaj 1000 paczek",Stat.Packs,1000),
            new Feat("Pełna załoga","Zatrudnij pięć osób",Stat.People,5),
            new Feat("Miasto dzwoni","Wykonaj 10 umów z miastem",Stat.Contracts,10),
            new Feat("Nic się nie marnuje","Oddaj 500 obierek",Stat.Peels,500),
            new Feat("Oko do rekordów","Złap pięć rekordowych bulw",Stat.Records,5),
            new Feat("Stały kurs","Wyślij kierowcę do miasta 50 razy",Stat.Trips,50),
            new Feat("Ruch w powietrzu","Miej osiem dronów",Stat.Drones,8),
            new Feat("Kubki smakowe","Kup wszystkie przepisy",Stat.Flavors,5),
            new Feat("Pierwsze sto tysięcy","Zarób łącznie 100 000 zł",Stat.Money,100000),
            new Feat("Po horyzont","Miej wszystkie 30 grządek",Stat.Beds,30),
            new Feat("Dziesięć pól, jedna taśma","Podłącz wszystkie pola do taśmy",Stat.Linked,10),
            new Feat("Spadek po dziadku","Znajdź dwanaście pamiątek",Stat.Keepsakes,12),
            new Feat("Chipsowy baron","Sprzedaj 10 000 paczek",Stat.Packs,10000),
            new Feat("Jeszcze raz od zera","Załóż nową farmę ze złotym ziemniakiem",Stat.Stars,1)
        };
        public static int Count => all.Length;
        public static Feat At(int i) => all[i];
    }

    public sealed partial class Farm
    {
        public const int Summed=(int)Stat.Trips+1;
        public int harvested, records, trips, feats;
        // Totals of the farms before this one.
        public double[] past=new double[Summed];

        double Current(Stat stat)
        {
            int Owned(params int[] ids) => Array.FindAll(ids,id => owns[id]).Length;
            switch(stat)
            {
                case Stat.Grown: return harvested;
                case Stat.RawSold: return rawSold;
                case Stat.Packs: return sold;
                case Stat.Money: return earned;
                case Stat.Orders: return order;
                case Stat.Contracts: return contractsDone;
                case Stat.Beetles: return brushed;
                case Stat.Peels: return peelsSold;
                case Stat.Records: return records;
                case Stat.Trips: return trips;
                case Stat.Machines: return steps;
                case Stat.Motors: return Owned(0,1,2,3,4,5);
                case Stat.People: return Owned(Worker,FirstHire,FirstHire+1,FirstHire+2,FirstHire+3);
                case Stat.Drones: return Collectors+Owned(Rain,Guard,Cargo);
                case Stat.Beds: return land;
                case Stat.Flavors: return Array.FindAll(recipes,r => r).Length;
                case Stat.Linked: return Math.Min(Linked,Fields);
                case Stat.Keepsakes: return KeepsakeCount;
                default: return stars;
            }
        }
        public double Total(Stat stat) => Current(stat)+((int)stat<Summed?past[(int)stat]:0);
        double[] Totals()
        {
            var sum=new double[Summed];
            for(int i=0;i<Summed;i++) sum[i]=Total((Stat)i);
            return sum;
        }
        public bool Achieved(int feat) => (feats>>feat & 1)!=0;
        public int FeatCount => Bits(feats);

        bool ChronicleValid() => harvested>=0 && records>=0 && trips>=0 && feats>=0 && feats<1<<Feats.Count &&
            keepsakes>=0 && keepsakes<1<<Keepsakes.Count && (!vault || KeepsakeCount==Keepsakes.Count) &&
            past?.Length==Summed && Array.TrueForAll(past,n => n>=0 && !double.IsInfinity(n));
        // Counters that did not exist before format 15 start from what is known for sure.
        void StartChronicle()
        {
            past=new double[Summed];
            harvested=(int)Math.Min(MaxCash,Math.Max(dug<1000?dug:0,(long)rawSold+goodsSold+sold));
            records=trips=feats=keepsakes=0;
            vault=false;
        }
    }

    public sealed partial class Business
    {
        // The next achievement that has just been completed, or -1.
        public int NewFeat()
        {
            for(int i=0;i<Feats.Count;i++)
            {
                if(f.Achieved(i) || f.Total(Feats.At(i).stat)<Feats.At(i).amount) continue;
                f.feats|=1<<i;
                return i;
            }
            return -1;
        }
    }
}
