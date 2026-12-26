using System;

namespace Potato
{
    // Farmers do all the work in the field. Their tools make each of them faster. From the third level on
    // they drive small tractors that take half a strip of a field at once, later large ones for the whole strip.
    public sealed partial class Farm
    {
        public const int Tools=9, SmallTractor=3, LargeTractor=6;
        public float ToolRate => 1+.2f*Rank(Tools);
        public static int SwathAt(int rank) => rank>=LargeTractor?FieldLayout.Across:rank>=SmallTractor?FieldLayout.Across/2:1;
        // Patches side by side that one pass takes.
        public int Swath => SwathAt(Rank(Tools));
        public bool Tractors => Rank(Tools)>=SmallTractor;
    }

    public sealed partial class Business
    {
        // Of this many potatoes a farmer leaves one in the soil. Only the drones find it.
        const int Overlooked=30;
        int overlooked;
        // The bed that a farmer has just worked on, for the view.
        internal readonly bool[] worked=new bool[Farm.MaxBeds];

        // One pass of a farmer: picks and plants everything on a part of the strip across the field.
        bool Pass(int bed,int hire,Func<int,bool> step,Func<int> load)
        {
            int maja=hire<0?-1:WorkerTarget(), wide=f.Swath, first=bed-bed%wide;
            bool any=false;
            for(int n=0;n<wide;n++)
            {
                int i=first+(bed-first+n)%wide;
                if(i!=bed && !FreeBed(i,hire,maja)) continue;
                while(BedNeedsWork(i,out int rank) && (rank<Pickup || Fits(load(),i)) && step(i)) any=worked[i]=true;
            }
            return any;
        }
        // The whole crop of a ripe patch.
        Batch Reap(int i)
        {
            int count=f.CropLeft(i);
            var crop=RawBatch(count,count*Farm.CropGrade);
            Harvested(count);
            LeaveSome(i,count,Farm.CropGrade);
            f.plots[i].Clear();
            return crop;
        }
        // What the farmer has missed comes to light beside the bed, on top of the harvest.
        void LeaveSome(int bed,int count,int grade)
        {
            if(!Drones) return;
            overlooked+=count;
            for(int n=0;overlooked>=Overlooked;n++)
            {
                overlooked-=Overlooked;
                if(n>3 || f.loose.Count>=f.LooseLimit/2) { overlooked%=Overlooked; break; }
                Harvested(1);
                int id=f.nextId++;
                float side=id%2==0?-1:1;
                f.loose.Add(new Loose {
                    item=new Tuber {id=id,grade=grade,stage=Stage.Raw},
                    x=FieldLayout.X(bed)+side*(.4f+.22f*(id%7)),z=FieldLayout.Z(bed)+.34f*(id%9-4),y=.3f,
                    vx=side*.2f,vy=1.3f,wx=side*4,wz=side*2
                });
            }
        }

        bool Cycle(ref float progress,float dt,int machine)
        {
            // Complete at most one action per frame, even after a long interruption.
            progress+=Math.Min(1,dt/rules.machines[machine].seconds);
            if(progress<.999999f) return false;
            progress=Math.Max(0,progress-1);
            return true;
        }
    }
}
