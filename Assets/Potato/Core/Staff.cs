using System;

namespace Potato
{
    public enum Post { Field, Belt, Store, Stall }

    // Four people for hire. The player decides where each of them works. Everyone is best
    // at one job, but can do any of them.
    public sealed partial class Farm
    {
        public const int FirstHire=65, Hires=4;
        static readonly Post[] talents={Post.Store,Post.Field,Post.Belt,Post.Stall};
        public int[] posts={(int)Post.Store,(int)Post.Field,(int)Post.Belt,(int)Post.Stall};
        public float[] shifts=new float[Hires];   // The part of the current task that is already done.
        public int[] tasksDone=new int[Hires];
        public int wagesToday;

        public static bool IsHire(int id) => id>=FirstHire && id<FirstHire+Hires;
        public static Post Talent(int hire) => talents[hire];
        public Post PostOf(int hire) => (Post)posts[hire];
        public bool Working(int hire) => Active(FirstHire+hire);
        // A fifth of the base speed for each training, half as much again at the favourite job.
        public float StaffPace(int hire) => LevelRate(FirstHire+hire)*(PostOf(hire)==Talent(hire)?1.5f:1);
        public int PeopleAt(Post post)
        {
            int n=0;
            for(int i=0;i<Hires;i++) if(Working(i) && PostOf(i)==post) n++;
            return n;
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
        const float HelpingHand=.6f;
        // What everybody is doing right now: a bed, a machine, or 0 and 1 for the two store jobs. -1 means nothing to do.
        public readonly int[] staffJob={-1,-1,-1,-1};
        internal readonly bool[] staffDone=new bool[Farm.Hires];
        readonly float[] help=new float[Farm.Machines];

        public bool Assign(int hire,Post post)
        {
            if(hire<0 || hire>=Farm.Hires || post<Post.Field || post>Post.Stall || !f.owns[Farm.FirstHire+hire] || f.PostOf(hire)==post) return false;
            f.posts[hire]=(int)post;
            f.shifts[hire]=0;
            staffJob[hire]=-1;
            return true;
        }
        // Without a motor an employee turns the crank. With one, they still speed it up.
        public float Helped(int machine) => help[machine];
        bool BedTaken(int bed,int except=-1)
        {
            for(int i=0;i<Farm.Hires;i++)
                if(i!=except && staffJob[i]==bed && f.Working(i) && f.PostOf(i)==Post.Field) return true;
            return false;
        }

        public void TickStaff(float dt,int workingBed)
        {
            Array.Clear(help,0,help.Length);
            Array.Clear(staffDone,0,staffDone.Length);
            if(!(dt>0) || float.IsInfinity(dt)) return;
            for(int i=0;i<Farm.Hires;i++)
            {
                if(!f.Working(i) || f.cash<StaffPay) { staffJob[i]=-1; continue; }
                Post post=f.PostOf(i);
                int job=post==Post.Field?FieldJob(i,workingBed):post==Post.Belt?BeltJob(i):post==Post.Store?StoreJob(i):StallJob();
                if(job!=staffJob[i] && post==Post.Field) f.shifts[i]=0;
                staffJob[i]=job;
                if(job<0) continue;
                float pace=f.StaffPace(i);
                if(post==Post.Belt) help[job]+=HelpingHand*pace;
                f.shifts[i]+=Math.Min(1,dt*pace/taskTime[(int)post]);
                if(f.shifts[i]<1) continue;
                f.shifts[i]=0;
                bool done=post==Post.Field?WorkBed(job):post==Post.Belt || (post==Post.Store?Haul(job):SellAtStall());
                if(!done) continue;
                staffDone[i]=true;
                f.tasksDone[i]=(int)Math.Min(Farm.MaxCash,(long)f.tasksDone[i]+1);
                f.wagesToday+=StaffPay;
                Pay(StaffPay);
                // At the belt this is the moment to look for a slower machine.
                staffJob[i]=-1;
            }
        }

        bool BedNeedsWork(int i,out int rank)
        {
            rank=0;
            var p=f.plots[i];
            if(!f.Automated(i)) return false;
            switch(p.soil)
            {
                case Soil.Ripe: rank=3; return CanStoreCrop(f.CropSize(i)) || f.OnLane(i) && f.BasketRoom(i/3)>=f.CropSize(i);
                case Soil.Planted: rank=2; return !f.owns[Farm.Sprinkler];
                case Soil.Wet: rank=2; return p.pests>0 && !f.Active(Farm.Guard);
                default: rank=1; return f.cash>=HarvestReserve+Farm.SeedPrice+StaffPay && CanStoreCrop(f.YieldFor(i,false));
            }
        }
        int FieldJob(int hire,int workingBed)
        {
            int now=staffJob[hire], maja=WorkerTarget(), best=-1, high=0;
            bool Free(int i) => i!=workingBed && i!=maja && i!=diggingBed && !BedTaken(i,hire);
            if(now>=0 && now<f.Area && Free(now) && BedNeedsWork(now,out _)) return now;
            for(int i=0;i<f.Area;i++)
                if(Free(i) && BedNeedsWork(i,out int rank) && rank>high) { best=i; high=rank; }
            return best;
        }
        bool WorkBed(int i)
        {
            var p=f.plots[i];
            if(p.soil==Soil.Wet) return Brush(i);
            if(p.soil!=Soil.Ripe) return (p.soil!=Soil.Grass || Field(i)) && Field(i);
            var crop=new Batch(f.CropSize(i),f.GradeFor(i,p.enriched));
            f.Identify(ref crop);
            Harvested(crop.count);
            if(!LoadCrop(i,crop)) Move(ref crop,ref f.rawStock,false);
            p.Clear();
            return true;
        }

        // Goes where the line is waiting: a jam first, then a machine without a motor, then the slowest motor.
        int BeltJob(int hire)
        {
            bool Taken(int machine)
            {
                for(int i=0;i<hire;i++) if(staffJob[i]==machine && f.Working(i) && f.PostOf(i)==Post.Belt) return true;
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

        // 0 carries potatoes to the hopper, 1 carries packets to the shelf.
        int StoreJob(int hire)
        {
            if(!f.workshop) return -1;
            bool packs=!f.autoPack && f.outCount>0 && PackDestination(f.Outbox)>=0;
            bool crop=!f.rawStock.Empty && Intact(f.rawStock) && f.HopperFree>=Math.Min(StaffLoad,f.rawStock.count);
            if(staffJob[hire]==0 && crop) return 0;
            if(packs && (f.outCount>=StaffLoad || !crop)) return 1;
            return crop?0:-1;
        }
        bool Haul(int job)
        {
            if(job==0)
            {
                int count=Math.Min(StaffLoad,Math.Min(f.rawStock.count,f.HopperFree));
                if(count<=0) return false;
                ToHopper(ref f.rawStock,count);
                return true;
            }
            int bin=f.outCount>0?PackDestination(f.Outbox):-1;
            if(bin<0) return false;
            ref Batch stock=ref f.Bin(bin);
            AddPacks(ref stock,TakeOut(Math.Min(StaffLoad,Math.Min(f.outCount,f.RackLimit-stock.count))));
            return true;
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
