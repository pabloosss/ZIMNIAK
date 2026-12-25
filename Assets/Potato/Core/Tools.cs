using System;

namespace Potato
{
    // Farmers do all the work in the field. Their tools make each of them faster, and at two levels
    // one pass starts to do more: first the whole bed at once, then the whole field.
    public sealed partial class Farm
    {
        public const int Tools=9, OnePass=3, WholeField=6;
        public float ToolRate => 1+.2f*Rank(Tools);
        public bool SowsAtOnce => Rank(Tools)>=OnePass;
        public bool WorksFields => Rank(Tools)>=WholeField;
    }

    public sealed partial class Business
    {
        const int HarvestReserve=2;
        // Of this many potatoes a farmer leaves one in the soil. Only the drones find it.
        const int Overlooked=30;
        int overlooked;
        // The bed that a farmer has just worked on, for the view.
        internal readonly bool[] worked=new bool[Farm.MaxBeds];

        // One pass of a farmer. The first tools do a single job at a bed, the better ones everything it needs.
        bool Pass(int bed,int hire,Func<int,bool> step,Func<int> load)
        {
            int maja=hire<0?-1:WorkerTarget();
            int first=f.WorksFields?Farm.FieldOf(bed)*Farm.Patches:bed, end=f.WorksFields?Math.Min(first+Farm.Patches,f.Area):bed+1;
            bool any=false;
            for(int n=0;n<end-first;n++)
            {
                int i=first+(bed-first+n)%(end-first);
                if(i!=bed && !FreeBed(i,hire,maja)) continue;
                while(BedNeedsWork(i,out int rank) && (rank<Pickup || Fits(load(),i)) && step(i))
                {
                    any=worked[i]=true;
                    Sprinkle(i);
                    if(!f.SowsAtOnce) break;
                }
            }
            return any;
        }
        void Sprinkle(int i)
        {
            var p=f.plots[i];
            if(p.soil==Soil.Planted && f.owns[Farm.Sprinkler]) p.soil=Soil.Wet;
        }
        // What the farmer has missed comes to light beside the bed, on top of the harvest.
        void LeaveSome(int bed,int count,int grade)
        {
            if(!Drones) return;
            overlooked+=count;
            for(;overlooked>=Overlooked;overlooked-=Overlooked)
            {
                if(f.loose.Count>=f.LooseLimit/2) continue;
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
