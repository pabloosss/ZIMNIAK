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

    public static class FieldLayout
    {
        // Two columns of large fields, one on each side of the lane. The first one lies to the east, next to
        // the buying station. A field is three patches wide and two deep, and they touch each other.
        public const float Width=4.3f, Depth=3.9f, FieldWidth=3*Width, FieldDepth=2*Depth, Step=FieldDepth+2.2f, First=-13.5f;
        public const int Lines=Farm.Rows/2;
        public static bool East(int field) => field%2==0;
        public static float Middle(int field) => East(field)?12.15f:-5.55f;
        public static float Centre(int field) => First-Step*(field/2);
        public static float X(int i) => Middle(Farm.FieldOf(i))+(i%3-1)*Width;
        public static float Z(int i) => Centre(Farm.FieldOf(i))+(i%Farm.Patches<3?.5f:-.5f)*Depth;
        // How deep a point lies inside a field, in metres from its edge. Negative outside.
        public static float Inside(int field,float x,float z) =>
            Math.Min(FieldWidth/2-Math.Abs(x-Middle(field)),FieldDepth/2-Math.Abs(z-Centre(field)));
    }

    public sealed partial class Farm
    {
        public const int Capacity=20, Pail=69;
        // Crates and lots hold 20 potatoes. So does the first bucket.
        public int nextId=1;
        public Tuber grip;
        public List<Loose> loose=new List<Loose>();

        internal void Identify(ref Batch b)
        {
            // Up to format 10 washed and peeled potatoes were counted one by one as well.
            if(b.Empty || b.stage>(version<11?Stage.Peeled:Stage.Raw) || b.items?.Length==b.count) return;
            b.items=new Tuber[b.count];
            for(int i=0;i<b.count;i++)
                b.items[i]=new Tuber { id=nextId++,grade=b.quality,stage=b.stage };
        }

        public bool Upgrade()
        {
            if(version==SaveVersion) return Valid();
            if(version>=1) WidenCatalog();
            if(version>=1 && version<21) { WidenStaff(); WidenLand(); }
            if(version>=11 && version<SaveVersion) return UpgradeCampaign();
            if(version==10) return UpgradeLine();
            if(version==9) return UpgradeLine();
            if(version==8) return UpgradeLand();
            if(version==7) return UpgradeWorkshop();
            if(version==6) return UpgradeOrders();
            if(version<1 || version>5 || owns==null || plots==null || slots==null) return false;
            int expected=version<4?9:version==4?18:EquipmentCount;
            if(owns.Length!=expected && owns.Length!=EquipmentCount) return false;
            if(plots.Length!=6 && plots.Length!=OldBeds && plots.Length!=SmallBeds && plots.Length!=MaxBeds) return false;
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
            OpenLand();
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
                Identify(ref hand); Identify(ref rack); Identify(ref crate); Identify(ref workerLoad);
                foreach(var s in slots) if(s!=null) Identify(ref s.batch);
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
        // Up to format 8 whole fields were bought from the catalog, twelve beds at most.
        const int OldBeds=12, OldSilo3=12, OldField2=8, OldField3=36, OldField4=37;
        void OpenLand()
        {
            if(plots==null || plots.Length==MaxBeds) return;
            var wide=new Plot[MaxBeds];
            // Beds used to be counted from the left. Now the middle one comes first.
            for(int i=0;i<MaxBeds;i++)
            {
                int from=i%3==0?i+1:i%3==1?i-1:i;
                wide[i]=from<plots.Length && plots[from]!=null?plots[from]:new Plot();
            }
            plots=wide;
            land=owns[OldField4]?12:owns[OldField3]?9:owns[OldField2]?6:3;
        }
        // Up to format 20 the farm ended after ten fields.
        void WidenLand()
        {
            const int beds=30, fields=10;
            if(plots?.Length==beds)
            {
                Array.Resize(ref plots,MaxBeds);
                for(int i=beds;i<MaxBeds;i++) plots[i]=new Plot();
            }
            if(baskets?.Length==fields) Array.Resize(ref baskets,Rows);
            if(basketGrades?.Length==fields) Array.Resize(ref basketGrades,Rows);
        }
        bool UpgradeLand()
        {
            if(owns?.Length!=EquipmentCount || disabled?.Length!=EquipmentCount) return false;
            OpenLand();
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
            dug=rawSold=fed=1000;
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
            if(rawStock.Empty) rawStock=washedStock;
            else if(!washedStock.Empty)
            {
                if(rawStock.items==null || washedStock.items==null) return false;
                rawStock=Joined(rawStock,washedStock.items);
            }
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
        const int SmallBeds=54;
        void JoinFields()
        {
            if(version>22 || plots==null) return;
            land=Math.Min(Rows,(Math.Max(1,land)+5)/6)*Patches;
            plots=Array.ConvertAll(new int[MaxBeds],_ => new Plot());
            for(int i=0;i<land;i++) { plots[i].soil=Soil.Ripe; plots[i].growth=1; }
            if(baskets!=null) foreach(int n in baskets) cash=(int)Math.Min(MaxCash,(long)cash+Math.Max(0,n));
            if(parcels!=null) foreach(var p in parcels) cash=(int)Math.Min(MaxCash,(long)cash+Math.Max(0,p.count));
            baskets=new int[Rows];
            basketGrades=new int[Rows];
            parcels=new List<Parcel>();
            if(extra?.Length==EquipmentCount) extra[Lane]=Math.Min(extra[Lane],Rows-2);
            // The tank of the vacuum used to hold this much at each level. Now the bucket comes first.
            int[] old={20,30,45,65,90,120,160,220,300};
            int held=old[Math.Min(Rank(Pail),old.Length-1)], gear=1;
            while(TankAt(gear)<held) gear++;
            owns[Pail]=true;
            extra[Pail]=gear-1;
            // Loose potatoes might lie where a field is now. The player walks out of the way too.
            if(loose!=null) foreach(var p in loose) if(p!=null) cash=Math.Min(MaxCash,cash+1);
            loose=new List<Loose>();
            playerX=3.25f; playerZ=-7; workerX=-6; workerZ=-1;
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
            for(int i=OldLand*Patches;i<land;i++) if(plots[i].soil>=Soil.Planted) plots[i].golden=true;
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
            if(hopper>HopperLimit) { hopperGrades=(int)((long)hopperGrades*HopperLimit/hopper); hopper=HopperLimit; }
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
            if(!EmptyShelf()) return false;
            JoinFields();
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
            bool Unique(Tuber t) => t.Valid && t.id<nextId && ids.Add(t.id);
            bool Inspect(Batch b)
            {
                if(b.done<0 || (b.done!=0 && b.done>=b.count)) return false;
                if(b.Empty || b.stage!=Stage.Raw) return (b.items?.Length??0)==0;
                if(b.items?.Length!=b.count) return false;
                int total=0;
                foreach(var t in b.items)
                {
                    if(!Unique(t) || t.stage!=b.stage) return false;
                    total+=t.grade;
                }
                return b.quality==total/b.count;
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
        // The player picks potatoes straight from a ripe patch. Returns how many went into the hands,
        // the bucket, the wheelbarrow or the vacuum.
        public int Gather(int bed,int most)
        {
            if(bed<0 || bed>=f.Area || f.plots[bed].soil!=Soil.Ripe || !f.carrying || f.grip.Present || !f.hand.Empty && f.hand.stage!=Stage.Raw) return 0;
            var p=f.plots[bed];
            int left=f.CropLeft(bed), count=Math.Min(Math.Min(most,left),f.PailLimit-f.hand.count);
            if(count<=0) return 0;
            var crop=new Batch(count,Farm.GradeFor(p.enriched));
            f.Identify(ref crop);
            Move(ref crop,ref f.hand,false);
            Harvested(count);
            f.dug=(int)Math.Min(Farm.MaxCash,(long)f.dug+count);
            p.picked+=count;
            if(count==left) p.Clear();
            return count;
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
        public bool Withdraw(int selectedId=0)
        {
            Batch b=f.hand;
            if(f.grip.Present || b.Empty || b.stage>Stage.Peeled || b.done!=0) return false;
            int index=b.count-1;
            if(selectedId==0 && !f.carrying) return false;
            if(selectedId!=0)
            {
                index=Array.FindIndex(b.items,t=>t.id==selectedId);
                if(index<0) return false;
            }
            f.grip=Extract(ref f.hand,index);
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
