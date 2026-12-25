using System;
using System.Collections.Generic;

namespace Potato
{
    // A few potatoes on their way from a basket by the field to the store.
    [Serializable] public struct Parcel
    {
        public int field, count, grades;
        public float left;              // Metres still to go.
    }

    // The belt runs above the lane, so nobody has to walk around it.
    public static class LaneLayout
    {
        public const float X=2.6f, Height=2.62f, TurnZ=-5.1f, EndX=-7.4f, StoreZ=-3.05f, Drop=.9f, BasketLip=.92f;
        public const float Run=X-EndX, Slope=2.22f;
        public static float BasketX(int field) => FieldLayout.East(field)?4.85f:1.75f;
        // Baskets stand on the outer side of each pair of fields and leave the way between them free.
        public static float BasketZ(int field) => FieldLayout.Z(field*3)+(field==0?-.95f:field==1?.95f:field%2==0?.95f:-.95f);
        public static float Rise => Height-BasketLip;
        public static float Spur(int field) => Math.Abs(BasketX(field)-X);
        public static float Length(int field) => Rise+Spur(field)+Math.Abs(BasketZ(field)-TurnZ)+Run+Slope;
    }

    public sealed partial class Farm
    {
        public const int Lane=70, BasketLimit=60, Portion=4;
        public const float LaneSpeed=2.4f, LaneGap=.6f;
        // What lies in each basket. Potatoes on the belt lose their numbers and get new ones in the store.
        public int[] baskets=new int[Rows], basketGrades=new int[Rows];
        public List<Parcel> parcels=new List<Parcel>();

        // The first purchase covers three fields, every next one adds the following field.
        public static int LaneFields(int rank) => rank<=0?0:Math.Min(Rows,2+rank);
        public int Linked => LaneFields(Rank(Lane));
        public bool OnLane(int bed) => bed>=0 && bed/3<Linked && Active(Lane);
        public int BasketRoom(int field) => BasketLimit-baskets[field];
        // Everything between the fields and the store: the baskets and the belt.
        public int InTransit
        {
            get
            {
                int sum=0;
                foreach(int n in baskets) sum+=n;
                foreach(var p in parcels) sum+=p.count;
                return sum;
            }
        }

        bool LaneValid()
        {
            if(baskets?.Length!=Rows || basketGrades?.Length!=Rows || parcels==null || parcels.Count>200) return false;
            bool Load(int count,int grades,int limit) => count>=0 && count<=limit && grades>=count && grades<=100*count;
            for(int i=0;i<Rows;i++) if(!Load(baskets[i],basketGrades[i],BasketLimit)) return false;
            foreach(var p in parcels)
                if(p.field<0 || p.field>=Rows || p.count<1 || !Load(p.count,p.grades,Portion) || !(p.left>=0 && p.left<=LaneLayout.Length(p.field)+.01f)) return false;
            return owns[Lane] || parcels.Count==0 && Array.TrueForAll(baskets,n=>n==0);
        }
    }

    public sealed partial class Business
    {
        // For the view: beds whose crop went straight into a basket, and potatoes that fell into the store.
        internal int laneArrived;
        internal readonly Queue<int> reaped=new Queue<int>();
        internal bool laneMoving;
        // The bed of the crop that Maja carries, so that she uses the nearest basket.
        int carriedFrom=-1;

        void Load(int field,int count,int grades)
        {
            f.baskets[field]+=count;
            f.basketGrades[field]+=grades;
        }
        static int GradesOf(Batch b)
        {
            if(b.items==null) return b.quality*b.count;
            int sum=0;
            foreach(var t in b.items) sum+=t.grade;
            return sum;
        }
        bool LoadCrop(int bed,Batch crop)
        {
            if(!f.OnLane(bed) || f.BasketRoom(bed/3)<crop.count) return false;
            Load(bed/3,crop.count,GradesOf(crop));
            if(reaped.Count<8) reaped.Enqueue(bed);
            return true;
        }

        public int PreviewLoad(int field)
        {
            if(field<0 || field>=f.Linked) return 0;
            if(f.grip.Present) return f.grip.Valid && f.BasketRoom(field)>0?1:0;
            if(!f.carrying || !Intact(f.hand) || f.hand.stage!=Stage.Raw) return 0;
            return Math.Min(f.hand.count,f.BasketRoom(field));
        }
        // Empties the pail, or a single potato in hand, into the basket by the field.
        public int LoadBasket(int field)
        {
            int count=PreviewLoad(field);
            if(count==0) return 0;
            if(f.grip.Present)
            {
                Load(field,1,f.grip.grade);
                f.grip=default;
                return 1;
            }
            Batch part=default;
            Pour(ref f.hand,ref part,count);
            Load(field,count,GradesOf(part));
            return count;
        }

        internal const float ShortFlight=1.5f;
        // The basket of the field on which the potato lies, or -1 when the store is the way to go.
        int BasketNear(Loose p)
        {
            if(!f.Active(Farm.Lane)) return -1;
            for(int i=0;i<f.Linked;i++)
                if(Math.Abs(p.x-FieldLayout.Middle(i))<4.6f && Math.Abs(p.z-FieldLayout.Z(i*3))<1.75f) return f.BasketRoom(i)>0?i:-1;
            return -1;
        }
        public bool CatchInBasket(int field,int id)
        {
            var p=Find(id);
            if(field<0 || field>=f.Linked || p==null || !p.item.Valid || f.BasketRoom(field)<1) return false;
            Load(field,1,p.item.grade);
            f.loose.Remove(p);
            return true;
        }

        // The whole belt waits when the store is full, like the one in the garage.
        void TickLane(float dt)
        {
            laneArrived=0;
            laneMoving=false;
            if(!f.Active(Farm.Lane)) return;
            var list=f.parcels;
            float step=Farm.LaneSpeed*dt;
            int room=f.CellarLimit-f.CellarCount;
            foreach(var p in list) if(p.left<=step && p.count>room) return;
            for(int i=list.Count-1;i>=0;i--)
            {
                var p=list[i];
                p.left-=step;
                if(p.left>0) { list[i]=p; continue; }
                if(!Store(p)) { p.left=0; list[i]=p; continue; }
                laneArrived+=p.count;
                list.RemoveAt(i);
            }
            for(int i=0;i<f.Linked;i++) Send(i);
            laneMoving=list.Count>0;
        }
        void Send(int field)
        {
            if(f.baskets[field]==0) return;
            float left=LaneLayout.Length(field);
            // Both branches and all lifts meet on one belt, so keep a gap measured from its end.
            foreach(var p in f.parcels) if(Math.Abs(p.left-left)<Farm.LaneGap) return;
            int count=Math.Min(Farm.Portion,f.baskets[field]);
            int grades=count==f.baskets[field]?f.basketGrades[field]:f.basketGrades[field]*count/f.baskets[field];
            f.baskets[field]-=count;
            f.basketGrades[field]-=grades;
            f.parcels.Add(new Parcel {field=field,count=count,grades=grades,left=left});
        }
        bool Store(Parcel p)
        {
            if(p.count>f.CellarLimit-f.CellarCount) return false;
            var items=new Tuber[p.count];
            for(int i=0;i<items.Length;i++)
                items[i]=new Tuber {id=f.nextId++,grade=p.grades/p.count+(i<p.grades%p.count?1:0),stage=Stage.Raw};
            var crop=StackOf(items);
            Move(ref crop,ref f.rawStock,false);
            return true;
        }
    }
}
