using System;

namespace Potato
{
    public enum Post { Field, Belt, Store, Stall }

    // People for hire. The player decides where each of them works. Everyone is best at one
    // job, but can do any of them. Whoever has nothing to do at their post helps in the field.
    public sealed partial class Farm
    {
        public const int Bartek=65, Olek=66, Kasia=67, Hania=68, Franek=72, Zosia=73, Staszek=74, Hires=7;
        static readonly int[] hireIds={Bartek,Olek,Kasia,Hania,Franek,Zosia,Staszek};
        static readonly Post[] talents={Post.Store,Post.Field,Post.Belt,Post.Stall,Post.Field,Post.Field,Post.Field};
        public int[] posts=Array.ConvertAll(talents,p => (int)p);
        public float[] shifts=new float[Hires];   // The part of the current task that is already done.
        public int[] tasksDone=new int[Hires];
        public int wagesToday;

        public static int HireId(int hire) => hireIds[hire];
        public static bool IsHire(int id) => Array.IndexOf(hireIds,id)>=0;
        public static Post Talent(int hire) => talents[hire];
        public Post PostOf(int hire) => (Post)posts[hire];
        public bool Working(int hire) => Active(hireIds[hire]);
        // A fifth of the base speed for each training, half as much again at the favourite job.
        public float StaffPace(int hire) => StaffPace(hire,PostOf(hire));
        public float StaffPace(int hire,Post post) => LevelRate(hireIds[hire])*(post==Talent(hire)?1.5f:1);
        public int PeopleAt(Post post)
        {
            int n=0;
            for(int i=0;i<Hires;i++) if(Working(i) && PostOf(i)==post) n++;
            return n;
        }

        // Up to format 17 only four people could be hired.
        void WidenStaff()
        {
            int n=posts?.Length??0;
            if(n==0 || n>=Hires || shifts?.Length!=n || tasksDone?.Length!=n) return;
            Array.Resize(ref posts,Hires);
            Array.Resize(ref shifts,Hires);
            Array.Resize(ref tasksDone,Hires);
            for(int i=n;i<Hires;i++) posts[i]=(int)talents[i];
        }
        bool StaffValid()
        {
            if(posts?.Length!=Hires || shifts?.Length!=Hires || tasksDone?.Length!=Hires || wagesToday<0) return false;
            for(int i=0;i<Hires;i++)
                if(posts[i]<0 || posts[i]>(int)Post.Stall || !(shifts[i]>=0 && shifts[i]<1) || tasksDone[i]<0) return false;
            return true;
        }
    }

    public sealed partial class Business
    {
        public const int StaffPay=1, StaffLoad=10;
        // Seconds for one task at each post, the walk included.
        static readonly float[] taskTime={8,10,7,10};
        const float HelpingHand=.6f, Patience=3;
        // The jobs of the store keeper. The first two end when machines take them over, the rest never does.
        public const int FillHopper=0, FillShelf=1, SellBags=2, SellSpare=3, PickLoose=4;
        // What everybody is doing right now: a bed, a machine or a store job. -1 means nothing to do.
        public readonly int[] staffJob=Array.ConvertAll(new int[Farm.Hires],i => -1);
        // The post where a person really works at the moment, the field when their own has no work.
        public readonly Post[] staffAt=new Post[Farm.Hires];
        readonly float[] idle=new float[Farm.Hires];
        public bool Helping(int hire) => staffAt[hire]!=f.PostOf(hire);
        internal readonly bool[] staffDone=new bool[Farm.Hires];
        readonly float[] help=new float[Farm.Machines];

        public bool Assign(int hire,Post post)
        {
            if(hire<0 || hire>=Farm.Hires || post<Post.Field || post>Post.Stall || !f.owns[Farm.HireId(hire)] || f.PostOf(hire)==post) return false;
            f.posts[hire]=(int)post;
            staffAt[hire]=post;
            f.shifts[hire]=idle[hire]=0;
            staffJob[hire]=-1;
            return true;
        }
        // Without a motor an employee turns the crank. With one, they still speed it up.
        public float Helped(int machine) => help[machine];
        bool BedTaken(int bed,int except=-1)
        {
            for(int i=0;i<Farm.Hires;i++)
                if(i!=except && staffJob[i]==bed && f.Working(i) && staffAt[i]==Post.Field) return true;
            return false;
        }

        public void TickStaff(float dt,int workingBed)
        {
            Array.Clear(help,0,help.Length);
            Array.Clear(staffDone,0,staffDone.Length);
            if(!(dt>0) || float.IsInfinity(dt)) return;
            for(int i=0;i<Farm.Hires;i++)
            {
                Post own=f.PostOf(i);
                if(!f.Working(i)) { staffJob[i]=-1; staffAt[i]=own; idle[i]=0; continue; }
                // A helper finishes the bed in hand and then looks whether their own post has work again.
                if(staffAt[i]!=own && staffJob[i]<0) staffAt[i]=own;
                int job=JobAt(staffAt[i],i,workingBed);
                if(job>=0 || staffAt[i]!=own) { if(!Helping(i)) idle[i]=0; }
                else if(own!=Post.Field && (idle[i]+=dt)>=Patience)
                {
                    staffJob[i]=-1;
                    job=FieldJob(i,workingBed);
                    if(job>=0) staffAt[i]=Post.Field;
                }
                Post post=staffAt[i];
                if(job!=staffJob[i] && post==Post.Field) f.shifts[i]=0;
                staffJob[i]=job;
                if(job<0) continue;
                float pace=f.StaffPace(i,post);
                if(post==Post.Belt) help[job]+=HelpingHand*pace;
                f.shifts[i]+=Math.Min(1,dt*pace/taskTime[(int)post]);
                if(f.shifts[i]<1) continue;
                f.shifts[i]=0;
                bool done=post==Post.Field?WorkBed(job):post==Post.Belt || (post==Post.Store?Haul(job):SellAtStall());
                if(!done) continue;
                staffDone[i]=true;
                f.tasksDone[i]=(int)Math.Min(Farm.MaxCash,(long)f.tasksDone[i]+1);
                PayWage(StaffPay);
                // At the belt this is the moment to look for a slower machine.
                staffJob[i]=-1;
            }
        }

        // Nobody goes home because the till is empty. An unpaid harvest is what fills it again.
        void PayWage(int wage)
        {
            wage=Math.Max(0,Math.Min(wage,f.cash));   // The belt may have run up a small debt.
            f.wagesToday+=wage;
            Pay(wage);
        }
        int JobAt(Post post,int hire,int workingBed) =>
            post==Post.Field?FieldJob(hire,workingBed):post==Post.Belt?BeltJob(hire):post==Post.Store?StoreJob():StallJob();

        // Everything a bed may need, the most urgent first: harvest, beetles, water, a new plant, fertilizer.
        bool BedNeedsWork(int i,out int rank)
        {
            rank=0;
            var p=f.plots[i];
            if(!f.Automated(i)) return false;
            switch(p.soil)
            {
                case Soil.Ripe: rank=5; return true;
                case Soil.Planted: rank=3; return !f.owns[Farm.Sprinkler];
                case Soil.Wet:
                    if(p.pests>0 && !f.Active(Farm.Guard)) { rank=4; return true; }
                    rank=1;
                    return !p.enriched && p.growth<.8f && !f.owns[Farm.Feeder] && f.cash>=HarvestReserve+Farm.FeedPrice+StaffPay;
                default: rank=2; return f.cash>=Farm.SeedPrice+StaffPay;
            }
        }
        int FieldJob(int hire,int workingBed)
        {
            playerBed=workingBed;
            return NextBed(staffJob[hire],hire,WorkerTarget());
        }
        // Stays with a bed as long as it needs anything. Otherwise takes the most urgent one that nobody is working on.
        int NextBed(int now,int hire,int maja)
        {
            int best=-1, high=0;
            bool Free(int i) => i!=playerBed && i!=maja && i!=diggingBed && !BedTaken(i,hire);
            if(now>=0 && now<f.Area && Free(now) && BedNeedsWork(now,out _)) return now;
            for(int i=0;i<f.Area;i++)
                if(Free(i) && BedNeedsWork(i,out int rank) && rank>high) { best=i; high=rank; }
            return best;
        }
        int playerBed=-1;
        bool WorkBed(int i)
        {
            var p=f.plots[i];
            if(p.soil==Soil.Wet) return p.pests>0?Brush(i):Field(i);
            if(p.soil!=Soil.Ripe) return (p.soil!=Soil.Grass || Field(i)) && Field(i);
            var crop=new Batch(f.CropSize(i),f.GradeFor(i,p.enriched));
            f.Identify(ref crop);
            Harvested(crop.count);
            if(!LoadCrop(i,crop))
            {
                if(CanStoreCrop(crop.count)) Move(ref crop,ref f.rawStock,false);
                else SellCrop(ref crop);
            }
            p.Clear();
            return true;
        }

        // With the store full the harvest goes straight to the buying station, so the beds never stand idle.
        void SellCrop(ref Batch crop)
        {
            int money=f.RawValue(rules,crop);
            f.CountRaw(crop.count);
            crop=default;
            RecordSale(money,0);
            unattended+=money;
        }

        // Goes where the line is waiting: a jam first, then a machine without a motor, then the slowest motor.
        int BeltJob(int hire)
        {
            bool Taken(int machine)
            {
                for(int i=0;i<hire;i++) if(staffJob[i]==machine && f.Working(i) && staffAt[i]==Post.Belt) return true;
                return false;
            }
            if(!f.workshop) return -1;
            int now=staffJob[hire];
            if(now>=0 && f.Waiting(now) && !Taken(now)) return now;
            int jam=f.OutBlocked?-1:Bottleneck();
            if(jam>=0 && f.Waiting(jam) && !Taken(jam)) return jam;
            int best=-1;
            for(int i=0;i<f.steps;i++)
            {
                if(!f.Waiting(i) || Taken(i)) continue;
                if(best<0 || f.owns[best] && !f.owns[i] || f.owns[best]==f.owns[i] && MotorRate(i)<MotorRate(best)) best=i;
            }
            return best;
        }

        // Whatever has to be carried and has no machine yet. The hopper comes first, because the belt waits for it.
        int StoreJob()
        {
            bool crop=f.workshop && !f.autoIntake && !f.rawStock.Empty && Intact(f.rawStock) && f.HopperFree>=Math.Min(StaffLoad,f.rawStock.count);
            bool goods=f.workshop && !f.autoPack && ShelfLot()>=0;
            if(goods && f.DepotCount>=StaffLoad && (!crop || f.hopper>=StaffLoad)) return FillShelf;
            if(crop) return FillHopper;
            if(goods) return FillShelf;
            if(f.peels>=2*Farm.PeelBag && !f.Active(Farm.Starch)) return SellBags;
            if(SpareCrop>=StaffLoad) return SellSpare;
            return !f.Active(Farm.Drone) && LooseLot()!=null?PickLoose:-1;
        }
        // The last fifth of the store stays free for the next harvest.
        int SpareCrop => Intact(f.rawStock) && !f.Active(Farm.Surplus)?f.rawStock.count-Math.Max(f.RawKept,f.CellarLimit*4/5):0;
        internal Loose LooseLot() => f.CellarCount<f.CellarLimit?f.loose.Find(p => Collectible(p,playerBed)):null;
        bool Haul(int job)
        {
            switch(job)
            {
                case FillHopper:
                    int count=Math.Min(StaffLoad,Math.Min(f.rawStock.count,f.HopperFree));
                    if(count<=0) return false;
                    ToHopper(ref f.rawStock,count);
                    return true;
                case FillShelf: return ToShelf(StaffLoad)>=0;
                case SellBags: return SellPeels();
                case SellSpare:
                    Batch crop=default;
                    if(SpareCrop<StaffLoad) return false;
                    Pour(ref f.rawStock,ref crop,StaffLoad);
                    SellCrop(ref crop);
                    return true;
                default:
                    int found=0;
                    for(Loose p;found<StaffLoad && (p=LooseLot())!=null;found++)
                    {
                        f.loose.Remove(p);
                        Append(ref f.rawStock,p.item);
                    }
                    return found>0;
            }
        }

        int StallBin()
        {
            for(int i=0;i<Farm.StockCount;i++) if(ReadyToShip(f.Stock(i)) && Spare(f.Stock(i))>0) return i;
            return -1;
        }
        int StallJob() => StallBin()>=0 || f.rawStock.count>f.RawKept && Intact(f.rawStock)?0:-1;
        // Goods first. Without them the seller offers potatoes that the line will not miss.
        bool SellAtStall()
        {
            int bin=StallBin(), money;
            Batch lot=default;
            if(bin>=0)
            {
                ref Batch stock=ref f.Bin(bin);
                lot=new Batch(Math.Min(StaffLoad,Spare(stock)),stock.quality,stock.stage) {flavor=stock.flavor};
                money=f.LotPrice(rules,lot)+(IsPacks(lot)?f.BonusAt(lot.count):0);
                stock.count-=lot.count;
                if(stock.count==0) stock=default;
                if(DispatchQuote(out _)==0) f.courierTimer=0;
            }
            else
            {
                Batch crop=default;
                int extra=Math.Min(StaffLoad,f.rawStock.count-f.RawKept);
                if(extra<=0) return false;
                Pour(ref f.rawStock,ref crop,extra);
                money=f.RawValue(rules,crop);
                f.CountRaw(crop.count);
            }
            RecordSale(money,lot);
            unattended+=money;
            return true;
        }
    }
}
