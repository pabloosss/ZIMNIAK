using System;
using System.Collections.Generic;

namespace Potato
{
    // The place that holds the whole farm back.
    public enum Choke { None, Field, Hopper, Belt, Shelf }

    // A purchase worth making now and the reason for it.
    public sealed class Tip
    {
        public readonly Mission buy;
        public readonly string reason;
        public Tip(Mission what,string why) { buy=what; reason=why; }
    }

    public sealed partial class Business
    {
        // Real flow over the last minute, measured in five-second steps.
        public sealed class Flow
        {
            const int Steps=12;
            const float Step=5;
            readonly double[] marks=new double[Steps+1];
            int filled;
            double last;
            public double PerMinute { get; private set; }
            internal void Reset(double total) { filled=0; last=total; marks[0]=total; PerMinute=0; }
            internal void Sample(double total)
            {
                // Counters may start again with a new day. Shift the marks instead of showing a loss.
                if(total<last) for(int i=0;i<=filled;i++) marks[i]-=last-total;
                last=total;
                if(filled<Steps) filled++;
                else Array.Copy(marks,1,marks,0,Steps);
                marks[filled]=total;
                PerMinute=(total-marks[0])*60/(filled*Step);
            }
            internal const float Interval=Step;
        }
        public readonly Flow grown=new Flow(), packed=new Flow(), shipped=new Flow(), earning=new Flow();
        public long Grown { get; private set; }
        void Harvested(int count)
        {
            Grown+=count;
            f.harvested=(int)Math.Min(Farm.MaxCash,(long)f.harvested+count);
        }
        float flowClock=-1, chokeClock;
        Choke lately;
        public Choke Weakest { get; private set; }

        double Shipped => (double)f.sold+f.rawSold+f.goodsSold;
        void Watch(float dt)
        {
            if(flowClock<0)
            {
                flowClock=0;
                grown.Reset(Grown); packed.Reset(Delivered); shipped.Reset(Shipped); earning.Reset(f.earned);
                Weakest=lately=FindChoke();
            }
            flowClock+=dt;
            if(flowClock>=Flow.Interval)
            {
                flowClock-=Flow.Interval;
                grown.Sample(Grown); packed.Sample(Delivered); shipped.Sample(Shipped); earning.Sample(f.earned);
            }
            // Report a change only after it has lasted a moment, so the plan does not flicker.
            var now=FindChoke();
            if(now!=lately) { lately=now; chokeClock=0; }
            chokeClock+=dt;
            if(chokeClock>3) Weakest=lately;
        }
        Choke FindChoke()
        {
            if(!f.workshop) return f.CellarCount>=f.CellarLimit?Choke.Shelf:Choke.Field;
            if(f.OutBlocked) return Choke.Shelf;
            if(Bottleneck()>=0 || f.CellarCount>=f.CellarLimit) return Choke.Belt;
            if(f.hopper>0) return Choke.None;
            return f.rawStock.count>=f.RowSize?Choke.Hopper:Choke.Field;
        }

        static readonly int[] morePotatoes={Farm.Sprinkler,Farm.Worker,Farm.Olek,Farm.Franek,Farm.Zosia,Farm.Staszek,Farm.Tools,Farm.Golden,Farm.Hives,Farm.Drone},
            moreFeed={Farm.Bartek,Farm.Intake}, moreSpeed={Farm.Belts},
            moreSales={Farm.Driver,Farm.Hania,Farm.Depot,Farm.Courier};
        Predicate<Mission> offered;   // What the shop shows. Null means everything.
        Mission NextLevel(int id) => MissingRequirement(id)!="" || Maxed(id)?null:new Mission(0,Goal.Buy,id,f.Rank(id)+1,"");
        Mission Cheapest(params Mission[] list)
        {
            Mission best=null;
            foreach(var m in list) if(m!=null && (offered==null || offered(m)) && (best==null || PriceOf(m)<PriceOf(best))) best=m;
            return best;
        }
        Mission CheapestOf(int[] ids) => Cheapest(Array.ConvertAll(ids,NextLevel));
        // The cheapest purchase that helps the weakest place.
        Mission Remedy()
        {
            switch(Weakest)
            {
                case Choke.Field:
                    return Cheapest(CheapestOf(morePotatoes),f.land<Farm.MaxBeds?new Mission(0,Goal.Land,0,f.Fields+1,""):null,
                        CheapestField>=0?new Mission(0,Goal.Field,0,f.TopField+1,""):null,
                        f.levels[Farm.Compost]<rules.levels[Farm.Compost].max?new Mission(0,Goal.Raise,Farm.Compost,f.levels[Farm.Compost]+1,""):null);
                case Choke.Hopper: return CheapestOf(moreFeed);
                case Choke.Belt:
                    // The slowest machine first. More of anything else would only wait in front of it.
                    int jam=Slowest>=0?Slowest:Bottleneck();
                    if(jam>=0 && NextLevel(jam)!=null) return NextLevel(jam);
                    return Cheapest(CheapestOf(moreSpeed),f.levels[Farm.Tuning]<rules.levels[Farm.Tuning].max?new Mission(0,Goal.Raise,Farm.Tuning,f.levels[Farm.Tuning]+1,""):null);
                case Choke.Shelf: return f.workshop?CheapestOf(moreSales):NextLevel(Farm.Silo);
                default: return null;
            }
        }
        // At most three different purchases, the most useful one first.
        public List<Tip> Tips(Predicate<Mission> shown=null)
        {
            offered=shown;
            var list=new List<Tip>();
            void Add(Mission m,string why)
            {
                if(m!=null && m.Paid && !f.Done(m) && list.Count<3 && !list.Exists(t => t.buy.goal==m.goal && t.buy.id==m.id)) list.Add(new Tip(m,why));
            }
            if(f.mission<Campaign.Count) Add(Campaign.At(f.mission),"Cel kampanii");
            if(f.workshop && !f.FullLine) Add(new Mission(0,Goal.Station,0,f.steps+1,""),"Droższy towar");
            Add(Remedy(),Weakest==Choke.Field?"Więcej ziemniaków":Weakest==Choke.Hopper?"Pusty lej":Weakest==Choke.Belt?"Zator na taśmie":"Za mało sprzedajesz");
            var rest=new List<Mission>();
            if(f.land<Farm.MaxBeds) rest.Add(new Mission(0,Goal.Land,0,f.Fields+1,""));
            for(int i=0;i<Farm.LevelCount;i++)
                if(f.levels[i]<rules.levels[i].max && f.levels[i]>0 && !Farm.BundledLevel(i)) rest.Add(new Mission(0,Goal.Raise,i,f.levels[i]+1,""));
            for(int i=0;i<Farm.EquipmentCount;i++) if(Farm.ForSale(i) && f.owns[i] && !Outdated(i)) rest.Add(NextLevel(i));
            rest.RemoveAll(m => m==null || shown!=null && !shown(m));
            rest.Sort((a,b) => PriceOf(a).CompareTo(PriceOf(b)));
            foreach(var m in rest) Add(m,"Najtańsze ulepszenie");
            offered=null;
            return list;
        }
        // Stronger hands are useless once every crank has a motor.
        public bool Outdated(int id) => id==Farm.Triple && Array.TrueForAll(new[]{0,1,2,3,4,5},i => f.owns[i]);
        // Buys the next level, whatever kind of purchase the step names.
        public bool Buy(Mission m)
        {
            switch(m.goal)
            {
                case Goal.Land: return BuyLand();
                case Goal.Field: return RaiseField(CheapestField);
                case Goal.Buy: return f.owns[m.id]?Improve(m.id):Purchase(m.id);
                case Goal.Raise: return Raise(m.id);
                case Goal.Workshop: return OpenWorkshop();
                case Goal.Station: return BuildStation();
                case Goal.Recipe: return BuyRecipe(m.id);
                default: return false;
            }
        }
    }
}
