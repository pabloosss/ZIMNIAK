using System;
using System.Collections.Generic;

namespace Potato
{
    [Serializable] public struct Tuber
    {
        public int id, grade;
        public Stage stage;
        public bool Present => id>0;
        public bool Valid => Present && grade>0 && grade<=100 && stage==Stage.Raw;
    }

    [Serializable] public sealed class Loose
    {
        public Tuber item;
        public float x,y,z,vx,vy,vz,rx,ry,rz,wx,wy,wz;
    }

    public sealed partial class Farm
    {
        public const int Capacity=20, Pail=69;
        // Crates and lots hold 20 potatoes. So does the first bucket.
        public int nextId=1;
        public Tuber grip;
        public List<Loose> loose=new List<Loose>();

        // Up to format 26 every potato in a chest or a tank had a number of its own. Now only those that
        // lie on the ground or in the hand have one, and a load is a count and the sum of the grades.
        static bool Flatten(ref Batch b)
        {
            if(b.Empty) { b=default; return true; }
            if(b.stage!=Stage.Raw) { b.items=null; b.sum=0; return true; }
            if(b.items==null || b.items.Length==0)
            {
                // It may have been summed up already.
                if(b.sum/b.count!=b.quality) b.sum=b.quality*b.count;
            }
            else
            {
                if(b.items.Length!=b.count || !Array.TrueForAll(b.items,t => t.Valid)) return false;
                b.sum=0;
                foreach(var t in b.items) b.sum+=t.grade;
            }
            b.items=null;
            b.quality=b.sum/b.count;
            return true;
        }

        public bool Upgrade()
        {
            if(version==SaveVersion) return Valid();
            if(version<1 || version>SaveVersion || plots==null) return false;
            if(version<27) GrowFields();
            WidenCatalog();
            if(version<21) { WidenStaff(); WidenLand(); }
            if(version>=11 && version<SaveVersion) return UpgradeCampaign();
            if(version==10) return UpgradeLine();
            if(version==9) return UpgradeLine();
            if(version==8) return UpgradeLand();
            if(version==7) return UpgradeWorkshop();
            if(version==6) return UpgradeOrders();
            if(version>5 || owns==null || slots==null) return false;
            int expected=version<4?9:version==4?18:EquipmentCount;
            if(owns.Length!=expected && owns.Length!=EquipmentCount) return false;
            Array.Resize(ref owns,EquipmentCount);
            if(version<5) disabled=new bool[EquipmentCount];
            if(disabled?.Length!=EquipmentCount) return false;
            if(version==5)
            {
                // Refund the actual purchase prices of the four removed logistics
                // devices once. Their IDs now refer to land and different machines.
                int[] prices={118,96,76,132};
                for(int i=0;i<prices.Length;i++)
                {
                    if(owns[36+i]) cash+=prices[i];
                    owns[36+i]=disabled[36+i]=false;
                }
            }
            if(version<4 && (!rawStock.Empty || !washedStock.Empty)) return false;
            if(!BaseValid()) return false;
            // Old saves may have left the player, pail or loose crop under the new store.
            bool InStore(float x,float z) => x>Handling.CellarX-1.11f && x<Handling.CellarX+1.02f &&
                z>-3.84f && z<.02f;
            if(version<4 && InStore(playerX,playerZ)) playerX=-6.55f;
            if(version<4 && !carrying && InStore(bucketX,bucketZ)) bucketX=-6.55f;
            if(version<4 && InStore(workerX,workerZ)) workerX=-6.55f;
            if(version<4 && loose!=null)
                foreach(var p in loose) if(p!=null && p.y<1.08f && InStore(p.x,p.z)) p.x=-6.55f;
            if(version==1)
            {
                nextId=1;
                loose=new List<Loose>();
                grip=default;
            }
            if(!MigrateBins()) return false;
            return UpgradeOrders();
        }
        // Up to format 6 there was a single order of 12 packets each day.
        bool UpgradeOrders()
        {
            levels=new int[LevelCount];
            recipes=new[]{true,false,false,false,false};
            flavor=stars=0;
            autoRate=0;
            savedAt=0;
            if(sold<0 || todaySold<0) return false;
            order=sold>=12?1:0;
            orderDone=order==0?sold:0;
            earned=Math.Max(0,6.0*sold);
            return UpgradeWorkshop();
        }
        // Up to format 7 the garage was open from the first day.
        bool UpgradeWorkshop()
        {
            workshop=true;
            return UpgradeLand();
        }
        // Up to format 8 whole fields of three small beds were bought from the catalog, up to format 22 there
        // were small beds that made up a field by six, and up to format 26 a field was six patches. Every field
        // the farm had is a large one now, already on its first level and full of ripe potatoes.
        const int OldSilo3=12, OldField2=8, OldField3=36, OldField4=37;
        void GrowFields()
        {
            bool Had(int id) => owns!=null && id<owns.Length && owns[id];
            int small=version>8?land:version>5 && Had(OldField4)?12:version>5 && Had(OldField3)?9:Had(OldField2)?6:3;
            int fields=Math.Max(1,Math.Min(12,(Math.Max(1,small)+5)/6));
            land=fields*Patches;
            plots=Array.ConvertAll(new int[MaxBeds],_ => new Plot());
            for(int i=0;i<land;i++) plots[i]=new Plot {soil=Soil.Ripe,growth=1,golden=GoldenSoil(i)};
            fieldLevels=new int[Rows];
            for(int i=0;i<fields;i++) fieldLevels[i]=1;
        }
        // Up to format 20 the farm ended after ten fields and up to format 26 after twelve.
        void WidenLand()
        {
            if(baskets!=null && baskets.Length<Rows) Array.Resize(ref baskets,Rows);
            if(basketGrades!=null && basketGrades.Length<Rows) Array.Resize(ref basketGrades,Rows);
        }
        bool UpgradeLand()
        {
            if(owns?.Length!=EquipmentCount || disabled?.Length!=EquipmentCount) return false;
            extra=new int[EquipmentCount];
            MergeMachines();
            // The large silo is now the third level of the first one.
            if(owns[OldSilo3]) { owns[Silo]=true; extra[Silo]=2; }
            for(int i=0;i<EquipmentCount;i++)
            {
                if(!Retired(i)) continue;
                if(owns[i]) cash+=RefundFor(i);
                owns[i]=disabled[i]=false;
            }
            // The first lessons are behind anyone who has already played.
            dug=rawSold=sown=1000;
            return UpgradeLine();
        }
        // Up to format 9 the catalog had 54 entries and a single collecting drone.
        // Format 10 had 61 of them, format 11 had 62, format 12 had 65 and formats 13 and 14 had 70,
        // formats 15 and 16 had 71, format 17 had 72, formats 18 to 20 had 75 and formats 21 to 24 had 79.
        void WidenCatalog()
        {
            bool Old<T>(T[] list) => list?.Length==54 || list?.Length==61 || list?.Length==62 || list?.Length==65 || list?.Length==70 || list?.Length==71 || list?.Length==72 || list?.Length==75 || list?.Length==79;
            if(Old(owns)) Array.Resize(ref owns,EquipmentCount);
            if(Old(disabled)) Array.Resize(ref disabled,EquipmentCount);
            if(Old(extra)) Array.Resize(ref extra,EquipmentCount);
        }
        bool SlotsValid()
        {
            if(slots==null || slots.Length!=0 && slots.Length!=Machines) return false;
            for(int i=0;i<slots.Length;i++)
            {
                var s=slots[i];
                if(s==null || !(s.elapsed>=0) || !(s.belt>=0 && s.belt<1) || !ValidBatch(s.batch)) return false;
                if(!s.batch.Empty && ((int)s.batch.stage!=i || !owns[i] && i!=3) && (int)s.batch.stage!=i+1) return false;
            }
            return true;
        }
        // Up to format 10 lots were carried between stations and could rest at any stage.
        // Half-made potatoes become raw again and half-made chips become packets. What was
        // left inside the old machines is bought back.
        bool UpgradeLine()
        {
            if(!SlotsValid()) return false;
            foreach(var s in slots)
                if(!s.batch.Empty) cash=(int)Math.Min(MaxCash,cash+(long)s.batch.count*(s.batch.stage<=Stage.Peeled?1:5));
            slots=Array.Empty<Slot>();
            basketRaised=false;
            void Settle(ref Batch b)
            {
                b.done=0;
                if(b.Empty) { b=default; return; }
                if(b.stage>Stage.Peeled) { b.stage=Stage.Packed; b.items=null; return; }
                b.stage=Stage.Raw;
                for(int i=0;i<(b.items?.Length??0);i++) b.items[i].stage=Stage.Raw;
            }
            Settle(ref hand); Settle(ref workerLoad); Settle(ref rawStock); Settle(ref washedStock);
            for(int i=0;i<(bins?.Length??0);i++) Settle(ref bins[i]);
            for(int i=0;i<(transferQueue?.Length??0);i++) Settle(ref transferQueue[i]);
            grip.stage=Stage.Raw;
            if(loose!=null) foreach(var p in loose) if(p!=null) p.item.stage=Stage.Raw;
            if(!Flatten(ref washedStock) || !AddCrop(ref rawStock,washedStock.count,washedStock.sum)) return false;
            washedStock=default;
            return UpgradeCampaign();
        }
        // Up to format 21 three small upgrades were sold that hardly changed anything. The money comes back.
        // Machines could be switched off, and there were beetles to chase.
        void Withdraw()
        {
            if(version>21) return;
            (int id,double growth)[] list={(OldThermostat,2.4),(OldKiosk,1.6),(OldStarch,1.6)};
            foreach(var item in list)
            {
                double paid=0;
                for(int n=0;n<Rank(item.id);n++) paid+=RefundFor(item.id)*Math.Pow(item.growth,n);
                cash=(int)Math.Min(MaxCash,cash+paid);
                owns[item.id]=false;
                extra[item.id]=0;
            }
            for(int i=0;i<EquipmentCount;i++) if(i!=Driver && !IsHire(i)) disabled[i]=false;
            energyRemainder%=UnitsPerZloty;
            if(past?.Length==Summed) past[(int)Stat.Chances]=0;
        }
        // Up to format 22 a field was three small beds and there were up to eighteen of them. Six small
        // beds make up one large field now. What was in the baskets and on the belt is sold.
        void JoinFields()
        {
            if(version>26) return;
            if(baskets!=null) foreach(int n in baskets) cash=(int)Math.Min(MaxCash,(long)cash+Math.Max(0,n));
            if(parcels!=null) foreach(var p in parcels) cash=(int)Math.Min(MaxCash,(long)cash+Math.Max(0,p.count));
            baskets=new int[Rows];
            basketGrades=new int[Rows];
            parcels=new List<Parcel>();
            if(extra?.Length==EquipmentCount) extra[Lane]=Math.Min(extra[Lane],10);
            // Loose potatoes might lie where a field is now. The player walks out of the way too.
            if(loose!=null) foreach(var p in loose) if(p!=null) cash=Math.Min(MaxCash,cash+1);
            loose=new List<Loose>();
            playerX=3.25f; playerZ=-7; workerX=-6; workerZ=-1; bucketX=bucketZ=0;
            if(version>22) return;
            // The tank of the vacuum used to hold this much at each level. Now the bucket comes first.
            int[] old={20,30,45,65,90,120,160,220,300};
            int held=old[Math.Min(Rank(Pail),old.Length-1)], gear=1;
            while(TankAt(gear)<held) gear++;
            owns[Pail]=true;
            extra[Pail]=gear-1;
        }
        // Up to format 23 each motor had levels of its own and there was a wider belt beside them.
        // Now a single upgrade carries the whole line. It starts at a level that is at least as fast.
        void JoinLine()
        {
            if(version>23) return;
            int row=2+Rank(OldWidth), level=0;
            float slowest=float.MaxValue;
            for(int i=0;i<Machines;i++)
            {
                if(owns[i]) slowest=Math.Min(slowest,RateAt(i,1+extra[i]));
                extra[i]=0;
            }
            if(slowest==float.MaxValue) slowest=FirstMotor;
            double had=row*slowest*(1+.1*levels[Tuning]);
            while(level<TopLine && (SingleRow(level)<row || SingleRow(level)*FirstMotor*(1+.05*level)<had)) level++;
            levels[Tuning]=steps>0?level:0;
            owns[OldWidth]=disabled[OldWidth]=false;
            extra[OldWidth]=0;
        }
        const int TopLine=18;
        // Up to format 24 there was a single belt, and each level of the line gave two fifths more. The same
        // strength now comes from more belts. Nobody loses speed: the belts that make up for it come free.
        static int SingleRow(int level) => (int)Math.Round(2*Math.Pow(1.4,level));
        void ShareBelts()
        {
            if(version>24) return;
            int had=SingleRow(levels[Tuning]), belts=1;
            if(FullLine && Array.TrueForAll(new[]{0,1,2,3,4,5},i => owns[i]))
                while(belts<MaxBelts && SharedRow(levels[Tuning])*belts<had) belts++;
            if(belts>1) { owns[Belts]=true; extra[Belts]=belts-2; }
            while(levels[Tuning]<TopLine && SharedRow(levels[Tuning])*belts<had) levels[Tuning]++;
        }
        static int SharedRow(int level) => (int)Math.Ceiling(2*Math.Pow(1.285,level)-1e-6);
        // Up to format 25 the line also sped the machines up, and a motor had no levels of its own. Every motor
        // starts at the level that makes up for it, so no farm slows down.
        void SplitSpeed()
        {
            if(version>25) return;
            int top=levels[Tuning], rank=1;
            double had=SharedRow(top)*(1+.05*top);
            while(rank<MachineLevels && RowAt(top)*Math.Pow(1.2,rank-1)*(1+SetBonus*(AllMotors?Array.FindAll(SetLevels,n => rank>=n).Length:0))<had) rank++;
            for(int i=0;i<Machines;i++) extra[i]=owns[i]?rank-1:0;
            FitLoads();
        }
        // Rows and loads that were packed under older rules.
        void FitLoads()
        {
            if(hopper>HopperLimit) { cash=(int)Math.Min(MaxCash,cash+(long)(hopper-HopperLimit)); hopperGrades=(int)((long)hopperGrades*HopperLimit/hopper); hopper=HopperLimit; }
            for(int i=0;i<line.Count;i++) { var row=line[i]; row.count=Math.Min(row.count,RowSize); line[i]=row; }
            // The van carries less at a level than it did. What no longer fits has been sold.
            if(TruckCount<=TruckLoad) return;
            cash=(int)Math.Min(MaxCash,cash+truckValue);
            truckPacks=truckRaw=truckHalf=0;
            truckValue=0;
        }
        bool UpgradeCampaign()
        {
            // Up to format 13 the garage came with all six machines.
            if(version<14) steps=workshop?Machines:0;
            SettleLots();
            // Up to format 15 a motor started at the speed of the present fourth level.
            if(version<16) for(int i=0;i<Machines;i++) if(owns[i]) extra[i]+=3;
            if(version<15) StartChronicle();
            Withdraw();
            MergeMachines();
            JoinBundles();
            sown=Math.Max(sown,1000);
            if(!EmptyShelf()) return false;
            JoinFields();
            if(!Flatten(ref hand) || !Flatten(ref workerLoad) || !Flatten(ref rawStock)) return false;
            JoinLine();
            ShareBelts();
            SplitSpeed();
            version=SaveVersion;
            // New steps were added between the old ones, so find the first one still ahead.
            mission=0;
            SkipMissions();
            return Valid();
        }
        public bool Valid()
        {
            if(version!=SaveVersion || !BaseValid() || loose==null || nextId<=0 ||
                bins?.Length>0 || transferQueue?.Length>0 ||
                !rack.Empty || !crate.Empty || (shelves!=null && Array.Exists(shelves,b=>!b.Empty)) ||
                !EquipmentValid() || !FieldsValid()) return false;
            var ids=new HashSet<int>();
            // Nothing is ever numbered inside a load.
            bool Unique(Tuber t) => t.Valid && t.id<nextId && ids.Add(t.id);
            bool Inspect(Batch b)
            {
                if(b.done<0 || (b.done!=0 && b.done>=b.count) || (b.items?.Length??0)!=0) return false;
                return b.Empty || b.stage!=Stage.Raw?b.sum==0:b.sum>=b.count && b.sum<=100*b.count && b.quality==b.sum/b.count;
            }
            if(grip.id!=0 && !Unique(grip)) return false;
            foreach(var p in loose)
            {
                if(p==null || !Unique(p.item) || !(Map.Inside(p.x,p.z,4) &&
                    p.y>=-1 && p.y<=12 && Math.Abs(p.vx)+Math.Abs(p.vy)+Math.Abs(p.vz)<100 &&
                    Math.Abs(p.rx)+Math.Abs(p.ry)+Math.Abs(p.rz)<1200 &&
                    Math.Abs(p.wx)+Math.Abs(p.wy)+Math.Abs(p.wz)<200)) return false;
            }
            return CellarValid(Inspect) && Inspect(hand) && Inspect(workerLoad);
        }
    }

    public sealed partial class Business
    {
        // The player picks potatoes straight from a ripe patch, starting with the quarter under the tool. Returns
        // how many went into the hands, the bucket, the wheelbarrow, the vacuum or the tractor.
        public int Gather(int bed,int most,int quarter=0)
        {
            if(bed<0 || bed>=f.Area || f.plots[bed].soil!=Soil.Ripe || !f.carrying || f.grip.Present || !f.hand.Empty && f.hand.stage!=Stage.Raw) return 0;
            var p=f.plots[bed];
            int size=f.CropSize(bed), left=f.CropLeft(bed), count=Math.Min(Math.Min(most,left),f.PailLimit-f.hand.count);
            if(count<=0) return 0;
            var crop=RawBatch(count,count*Farm.CropGrade);
            Move(ref crop,ref f.hand,false);
            Harvested(count);
            f.dug=(int)Math.Min(Farm.MaxCash,(long)f.dug+count);
            p.picked+=count;
            if(count==left) { p.Clear(); return count; }
            // Once a quarter of the crop is gone, a quarter of the patch is bare.
            for(int bare=Bare(p.cut);bare<p.picked*Farm.Quarters/size && bare<Farm.Quarters-1;bare++,quarter=0)
            {
                while((p.cut>>quarter&1)!=0) quarter=(quarter+1)%Farm.Quarters;
                p.cut|=1<<quarter;
            }
            return count;
        }
        static int Bare(int cut) => (cut&1)+(cut>>1&1)+(cut>>2&1)+(cut>>3&1);
        // What still stands on one quarter of a ripe patch.
        public int QuarterLeft(int bed,int quarter)
        {
            var p=f.plots[bed];
            if(p.soil!=Soil.Ripe || (p.cut>>quarter&1)!=0) return 0;
            int standing=Farm.Quarters-Bare(p.cut);
            return standing<=1?f.CropLeft(bed):Math.Max(1,(f.CropLeft(bed)+standing-1)/standing);
        }
        public Loose Find(int id)
        {
            for(int i=0;i<f.loose.Count;i++) if(f.loose[i].item.id==id) return f.loose[i];
            return null;
        }
        public bool Fits(Tuber item) => Accepts(f.hand,item,f.PailLimit);

        // Every transfer checks the destination before releasing its source.
        public bool Pick(int id,bool toBucket)
        {
            var p=Find(id);
            if(p==null || f.grip.Present) return false;
            if(toBucket)
            {
                if(!f.carrying || !Fits(p.item)) return false;
                Append(ref f.hand,p.item);
            }
            else f.grip=p.item;
            f.loose.Remove(p);
            return true;
        }
        public bool Pocket(bool atBucket=false)
        {
            if((!f.carrying && !atBucket) || !Fits(f.grip)) return false;
            Append(ref f.hand,f.grip);
            f.grip=default;
            return true;
        }
        public bool Withdraw()
        {
            if(f.grip.Present || !f.carrying || !Intact(f.hand)) return false;
            f.grip=Extract(ref f.hand);
            return true;
        }
        public bool Release(Loose motion)
        {
            if(!f.grip.Present || motion==null || motion.item.Present) return false;
            motion.item=f.grip;
            f.loose.Add(motion);
            f.grip=default;
            return true;
        }
    }
}
