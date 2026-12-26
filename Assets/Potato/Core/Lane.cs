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
        public const float X=2.6f, Height=2.62f, TurnZ=-5.1f, EndX=-7.4f, StoreZ=-3.05f, Drop=1.25f, BasketLip=.92f;
        public const float Run=X-EndX, Slope=2.4f;
        // Baskets of the inner fields stand by the lane, halfway along the side. Those of the outer ones stand at
        // the corner of the field, and their belt runs to the lane between the inner fields.
        public static float BasketX(int field) => FieldLayout.Outer(field)?FieldLayout.Middle(field)+(FieldLayout.East(field)?-1:1)*(FieldLayout.FieldWidth/2+1.8f):FieldLayout.East(field)?4.85f:1.75f;
        public static float BasketZ(int field) => FieldLayout.Centre(field)-(FieldLayout.Outer(field)?FieldLayout.FieldDepth/2+1.3f:0);
        public static float Rise => Height-BasketLip;
        public static float Spur(int field) => Math.Abs(BasketX(field)-X);
        public static float Length(int field) => Rise+Spur(field)+Math.Abs(BasketZ(field)-TurnZ)+Run+Slope;
    }

    public sealed partial class Farm
    {
        public const int Lane=70, BasketLimit=8000, Portion=20, FullPortion=2500;
        public const float LaneSpeed=2.4f, LaneGap=.6f;
        // What lies in each basket. Potatoes on the belt lose their numbers and get new ones in the store.
        public int[] baskets=new int[Rows], basketGrades=new int[Rows];
        public List<Parcel> parcels=new List<Parcel>();

        // The first purchase covers two fields, every next one adds the following field.
        public static int LaneFields(int rank) => rank<=0?0:Math.Min(Rows,1+rank);
        public int Linked => LaneFields(Rank(Lane));
        public bool OnLane(int bed) => bed>=0 && FieldOf(bed)<Linked && Active(Lane);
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
                if(p.field<0 || p.field>=Rows || p.count<1 || !Load(p.count,p.grades,FullPortion) || !(p.left>=0 && p.left<=LaneLayout.Length(p.field)+.01f)) return false;
            return owns[Lane] || parcels.Count==0 && Array.TrueForAll(baskets,n=>n==0);
        }
    }

    public sealed partial class Business
    {
        // For the view: potatoes that fell into the store.
        internal int laneArrived, laneSold;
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
            return b.stage==Stage.Raw?b.sum:b.quality*b.count;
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

        public bool CatchInBasket(int field,int id)
        {
            var p=Find(id);
            if(field<0 || field>=f.Linked || p==null || !p.item.Valid || f.BasketRoom(field)<1) return false;
            Load(field,1,p.item.grade);
            f.loose.Remove(p);
            return true;
        }

        // The belt never waits. What finds no room in the store goes to the buying station,
        // the same way as the crop of the farmers and the drones.
        void TickLane(float dt)
        {
            laneArrived=laneSold=0;
            laneMoving=false;
            if(!f.Active(Farm.Lane)) return;
            var list=f.parcels;
            float step=Farm.LaneSpeed*dt;
            for(int i=list.Count-1;i>=0;i--)
            {
                var p=list[i];
                p.left-=step;
                if(p.left>0) { list[i]=p; continue; }
                Arrive(p);
                list.RemoveAt(i);
            }
            for(int i=0;i<f.Linked;i++) Send(i,step);
            laneMoving=list.Count>0;
        }
        // Takes a share of the basket, so a full one empties faster. A portion that passes by is filled up,
        // because portions from the far fields leave no gap on the belt.
        void Send(int field,float step)
        {
            int waiting=f.baskets[field];
            if(waiting==0) return;
            int share=Math.Min(waiting,Math.Max(Farm.Portion,waiting/4));
            float left=LaneLayout.Length(field);
            bool free=true;
            for(int i=0;i<f.parcels.Count;i++)
            {
                var p=f.parcels[i];
                if(Math.Abs(p.left-left)>=Farm.LaneGap) continue;
                free=false;
                bool passes=p.left<=left && p.left+step>left+.0001f;
                int more=Math.Min(share,Farm.FullPortion-p.count);
                if(!passes || more<=0) continue;
                p.grades+=TakeOut(field,more);
                p.count+=more;
                f.parcels[i]=p;
                return;
            }
            if(free) f.parcels.Add(new Parcel {field=field,count=share,grades=TakeOut(field,share),left=left});
        }
        // Lowers a basket and returns the grades of what was taken.
        int TakeOut(int field,int count)
        {
            int grades=count==f.baskets[field]?f.basketGrades[field]:f.basketGrades[field]*count/f.baskets[field];
            f.baskets[field]-=count;
            f.basketGrades[field]-=grades;
            return grades;
        }
        void Arrive(Parcel p)
        {
            var crop=Numbered(p.count,p.grades);
            int fits=Math.Min(p.count,f.CellarLimit-f.CellarCount);
            if(fits>0) Pour(ref crop,ref f.rawStock,fits);
            laneArrived+=fits;
            if(fits==p.count) return;
            laneSold+=p.count-fits;
            SellCrop(ref crop);
        }
    }
}
