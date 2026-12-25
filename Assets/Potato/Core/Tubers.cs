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
        // Two columns of fields, one on each side of the lane. The first bed of a field
        // is the middle one, so signs and roofs stand by a bed that is always there.
        // The first two fields lie by the garage. Farther south come blocks of four: two west of the lane, two east of it.
        public const int Blocks=(Farm.Rows-2)/4;
        public static bool East(int field) => field>1 && (field-2)%4>1;
        public static float Middle(int field) => East(field)?8.9f:-2.4f;
        public static float X(int i) => Middle(i/3)+(i%3==0?0:i%3==1?-2.4f:2.4f);
        public static float Z(int i)
        {
            int field=i/3;
            return field==0?-3.65f:field==1?-.55f:-10.6f-10*((field-2)/4)-3.1f*(field%2);
        }
    }

    public sealed partial class Farm
    {
        public const int Capacity=20, Pail=69;
        // Crates and lots hold 20 potatoes. Each level makes the pail ten potatoes larger.
        public int PailLimit => Capacity+10*Rank(Pail);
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
            if(version>=1 && version<21) { WidenCatalog(); WidenStaff(); WidenLand(); }
            if(version>=11 && version<=20) return UpgradeCampaign();
            if(version==10) return UpgradeLine();
            if(version==9) return UpgradeLine();
            if(version==8) return UpgradeLand();
            if(version==7) return UpgradeWorkshop();
            if(version==6) return UpgradeOrders();
            if(version<1 || version>5 || owns==null || plots==null || slots==null) return false;
            int expected=version<4?9:version==4?18:EquipmentCount;
            if(owns.Length!=expected && owns.Length!=EquipmentCount) return false;
            if(plots.Length!=6 && plots.Length!=OldBeds && plots.Length!=MaxBeds) return false;
            plantingPlan=new[]{0,0,1,2};
            manualField=new bool[4];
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
            if(version<4 || !owns[0]) workerToCellar=true;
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
            Array.Resize(ref plantingPlan,Rows);
            Array.Resize(ref manualField,Rows);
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
            if(plantingPlan?.Length==fields) Array.Resize(ref plantingPlan,Rows);
            if(manualField?.Length==fields) Array.Resize(ref manualField,Rows);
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
        // formats 15 and 16 had 71, format 17 had 72 and formats 18 to 20 had 75.
        void WidenCatalog()
        {
            bool Old<T>(T[] list) => list?.Length==54 || list?.Length==61 || list?.Length==62 || list?.Length==65 || list?.Length==70 || list?.Length==71 || list?.Length==72 || list?.Length==75;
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
        bool UpgradeCampaign()
        {
            // Up to format 13 the garage came with all six machines.
            if(version<14) steps=workshop?Machines:0;
            SettleLots();
            // Up to format 15 a motor started at the speed of the present fourth level.
            if(version<16) for(int i=0;i<Machines;i++) if(owns[i]) extra[i]+=3;
            if(version<15) StartChronicle();
            MergeMachines();
            JoinBundles();
            if(!EmptyShelf()) return false;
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
        void Unearth(Batch crop,int plot)
        {
            f.dug=(int)Math.Min(Farm.MaxCash,(long)f.dug+crop.count);
            for(int i=0;i<crop.count;i++)
            {
                Tuber t=crop.items[i];
                float side=(i%2==0?-1:1);
                // Rich soil brings many potatoes, a golden bed even more. Each one needs a spot of its own.
                float dx=i<4?side*.39f:i<7?0:i<9?-side*.72f:(i%4<2?.76f:-.76f);
                float dz=i<4?(i<2?-.23f:.23f):i==5?-.39f:i==6?.39f:i<9?0:side*.4f;
                float dy=.33f+.027f*i;
                if(i>12)
                {
                    dx=((i-13)%7-3)*.25f;
                    dz=((i-13)/7%3-1)*.34f;
                    dy=.9f+.22f*((i-13)/21);
                }
                f.loose.Add(new Loose {
                    item=t, x=FieldLayout.X(plot)+dx,
                    z=FieldLayout.Z(plot)+dz,y=dy,
                    vx=side*.19f,vy=1.47f+(t.id%3)*.14f,vz=((t.id%5)-2)*.10f,
                    wx=side*4, wy=i, wz=side*2
                });
            }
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
        public bool Catch(int id)
        {
            var p=Find(id);
            if(f.carrying || p==null || !Fits(p.item)) return false;
            Append(ref f.hand,p.item);
            f.loose.Remove(p);
            return true;
        }
        // Segment-plane intersection catches even a fast throw between two physics steps.
        public static bool ThroughRim(float x0,float y0,float z0,float x1,float y1,float z1)
        {
            if(y0<=0 || y1>0) return false;
            float t=y0/(y0-y1);
            float x=x0+(x1-x0)*t, z=z0+(z1-z0)*t;
            return x*x+z*z<=.215f*.215f;
        }
    }
}
