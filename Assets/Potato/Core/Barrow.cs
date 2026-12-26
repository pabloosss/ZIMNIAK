using System;

namespace Potato
{
    // Every farmer has a wheelbarrow, later a trailer. A patch is picked and planted at once, then the nearest
    // ripe one follows. The way to the store waits for a full load or an idle field.
    public sealed partial class Farm
    {
        public const int BarrowLimit=20000;
        // Maja carries numbered potatoes in workerLoad, the others only a count and the sum of grades.
        public int[] staffLoad=new int[Hires], staffGrades=new int[Hires];
        // Room for the best crop of so many patches, so a golden one never sends the farmer back early.
        public int BarrowBeds => 3+3*Swath;
        public int BarrowSize => Math.Min(BarrowLimit,BarrowBeds*BestYield*(owns[Golden]?Fields>OldLand?3:2:Fields>OldLand?2:1));

        bool BarrowsValid()
        {
            if(staffLoad?.Length!=Hires || staffGrades?.Length!=Hires) return false;
            for(int i=0;i<Hires;i++)
                if(staffLoad[i]<0 || staffLoad[i]>BarrowLimit || staffGrades[i]<staffLoad[i] || staffGrades[i]>100*staffLoad[i]) return false;
            return true;
        }
    }

    public sealed partial class Business
    {
        const float SoonRipe=5, LitterReach=1.3f;
        // Potatoes that lie by each bed and wait for somebody.
        readonly int[] litter=new int[Farm.MaxBeds];
        readonly int[] filledAt=Array.ConvertAll(new int[Farm.Hires],i => -1);
        // The basket, store or hopper that has just been filled by a person, for the view.
        internal readonly int[] staffDrop=new int[Farm.Hires], staffDropped=new int[Farm.Hires];
        internal bool Drones => f.Active(Farm.Drone);

        // Farmers pick up what lies on the ground until the drones do it for them.
        void FindLitter()
        {
            Array.Clear(litter,0,litter.Length);
            if(Drones) return;
            foreach(var p in f.loose)
            {
                int bed=BedAt(p);
                if(bed>=0 && Collectible(p,playerBed)) litter[bed]++;
            }
        }
        int BedAt(Loose p) => FieldLayout.At(p.x,p.z,LitterReach,f.Fields);
        // Leave the potatoes around the player alone, they may be about to pick them up.
        bool Littered(int bed)
        {
            float dx=f.playerX-FieldLayout.X(bed), dz=f.playerZ-FieldLayout.Z(bed);
            return litter[bed]>0 && dx*dx+dz*dz>16;
        }

        public bool LitterAt(int bed) => Littered(bed);
        bool Fits(int load,int bed) => load==0 || load+f.CropLeft(bed)<=f.BarrowSize;
        bool FreeBed(int i,int hire,int maja) => i!=playerBed && i!=maja && !BedTaken(i,hire);
        // What a farmer does next: a bed, or a place to empty the barrow. Whoever starts a bed finishes it.
        int Chore(int load,int from,int now,int hire,int maja)
        {
            bool Free(int i) => FreeBed(i,hire,maja);
            bool Wants(int i,out int rank) => BedNeedsWork(i,out rank) && (rank<Pickup || Fits(load,i));
            if(now>=0 && now<f.Area && Free(now) && Wants(now,out _)) return now;
            if(load>0 && from>=0 && !Fits(load,from)) return UnloadTarget(load,from);
            int best=-1;
            bool soon=false;
            float least=float.MaxValue, x=WhereX(hire), z=WhereZ(hire);
            Crowds(hire);
            for(int i=0;i<f.Area;i++)
            {
                if(!Free(i)) continue;
                if(!Wants(i,out int rank)) { soon|=f.plots[i].soil==Soil.Growing && (1-f.plots[i].growth)*f.GrowthTime<SoonRipe; continue; }
                // The nearest patch, but rather one in a field where nobody else works.
                float dx=FieldLayout.X(i)-x, dz=FieldLayout.Z(i)-z, far=(float)Math.Sqrt(dx*dx+dz*dz)+Crowd*crowds[Farm.FieldOf(i)]+(rank<Pickup?EmptyField:0);
                if(far<least) { best=i; least=far; }
            }
            if(best>=0 || load==0) return best;
            // The walk to the store takes longer than these few seconds.
            return soon?-1:UnloadTarget(load,from);
        }
        const float Crowd=30, EmptyField=12;
        // How many other farmers work in each field.
        readonly int[] crowds=new int[Farm.Rows];
        void Crowds(int hire)
        {
            Array.Clear(crowds,0,crowds.Length);
            if(hire>=0 && workerBed>=0 && f.owns[Farm.Worker] && !f.workerPaused) crowds[Farm.FieldOf(workerBed)]++;
            for(int i=0;i<Farm.Hires;i++)
                if(i!=hire && f.Working(i) && staffAt[i]==Post.Field && staffJob[i]>=0 && staffJob[i]<Farm.MaxBeds) crowds[Farm.FieldOf(staffJob[i])]++;
        }
        // Where a farmer is: by the last patch or the last place that took a load.
        float WhereX(int hire) => hire<0?f.workerX:staffX[hire];
        float WhereZ(int hire) => hire<0?f.workerZ:staffZ[hire];
        internal readonly float[] staffX=Array.ConvertAll(new float[Farm.Hires],_ => -7f), staffZ=new float[Farm.Hires];
        // Seconds of the way that are still left before the work begins.
        readonly float[] trip=new float[Farm.Hires];
        // Metres per second of a farmer.
        public float FarmerSpeed(int hire) => FarmerSpeed(f.StaffPace(hire,Post.Field));
        public float FarmerSpeed(float pace) => f.Tractors?Math.Min(9,5+.5f*pace):Math.Min(5.6f,2.4f+.35f*pace);
        void SetOut(int hire,int job)
        {
            float x=job<Farm.MaxBeds?FieldLayout.X(job):job==Farm.StoreJob?Handling.CellarX:job==Farm.WashJob?Handling.HopperX:job==Farm.SellJob?DroneDeck.StallX:LaneLayout.BasketX(job-Farm.BasketJob);
            float z=job<Farm.MaxBeds?FieldLayout.Z(job):job==Farm.StoreJob?Handling.CellarZ:job==Farm.WashJob?Handling.LineZ:job==Farm.SellJob?DroneDeck.StallZ:LaneLayout.BasketZ(job-Farm.BasketJob);
            float dx=x-staffX[hire], dz=z-staffZ[hire];
            trip[hire]=(float)Math.Sqrt(dx*dx+dz*dz)/(FarmerSpeed(hire)*f.FieldTempo);
            staffX[hire]=x; staffZ[hire]=z;
        }

        // The basket by the field is always closer than the store. Until a feeder does it,
        // the farmers keep the hopper full before anything goes to the store.
        int UnloadTarget(int count,int bed)
        {
            if(f.OnLane(bed) && f.BasketRoom(Farm.FieldOf(bed))>=Math.Min(count,Farm.BasketLimit/4)) return Farm.BasketJob+Farm.FieldOf(bed);
            int least=Math.Min(count,4);
            bool hopper=f.workshop && f.HopperFree>=least;
            if(hopper && !f.owns[Farm.Intake]) return Farm.WashJob;
            if(f.CellarLimit-f.CellarCount>=least) return Farm.StoreJob;
            return hopper?Farm.WashJob:Farm.SellJob;
        }
        // Empties as much of the barrow as fits and says how many potatoes that was.
        int Unload(ref Batch load,int target)
        {
            int before=load.count;
            if(target==Farm.SellJob) { SellCrop(ref load); return before; }
            int field=target-Farm.BasketJob;
            int count=Math.Min(before,field>=0?f.BasketRoom(field):target==Farm.StoreJob?f.CellarLimit-f.CellarCount:f.HopperFree);
            if(count<=0) return 0;
            if(target==Farm.StoreJob) Pour(ref load,ref f.rawStock,count);
            else if(target==Farm.WashJob) ToHopper(ref load,count);
            else
            {
                Batch part=default;
                Pour(ref load,ref part,count);
                Load(field,count,GradesOf(part));
            }
            return count;
        }
        // Takes what lies by the bed into the barrow.
        int PickUp(int bed,int load,Action<Tuber> take)
        {
            int found=0, room=f.BarrowSize-load;
            for(int i=f.loose.Count-1;i>=0 && found<room;i--)
            {
                var p=f.loose[i];
                if(BedAt(p)!=bed || !Collectible(p,playerBed)) continue;
                f.loose.RemoveAt(i);
                take(p.item);
                found++;
            }
            litter[bed]=0;
            return found;
        }

        bool WorkBed(int hire,int i)
        {
            if(f.plots[i].soil==Soil.Ripe)
            {
                var crop=Reap(i);
                f.staffLoad[hire]+=crop.count;
                f.staffGrades[hire]+=crop.sum;
                filledAt[hire]=i;
                return true;
            }
            if(Littered(i))
            {
                filledAt[hire]=i;
                return PickUp(i,f.staffLoad[hire],t => { f.staffLoad[hire]++; f.staffGrades[hire]+=t.grade; })>0;
            }
            return Sow(i);
        }
        bool EmptyBarrow(int hire,int target)
        {
            int count=f.staffLoad[hire], sum=f.staffGrades[hire];
            if(count==0) return false;
            var load=Numbered(count,sum);
            int done=Unload(ref load,target);
            f.staffLoad[hire]=load.count;
            f.staffGrades[hire]=load.Empty?0:GradesOf(load);
            staffDrop[hire]=target;
            staffDropped[hire]=done;
            return done>0;
        }
        static Batch Numbered(int count,int grades) => RawBatch(count,grades);
    }
}
