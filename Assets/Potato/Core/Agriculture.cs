using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const int Greenhouse=18, Drone=25;
        public const int SeedPrice=1, FeedPrice=1;

        // Sprinklers and tunnels add up. Maja walks and works faster with every level.
        public float GrowthRate => 1+.05f*extra[Sprinkler]+.1f*Rank(Greenhouse);
        public float WorkerPace => (1+.2f*extra[Worker])*ToolRate*FieldTempo;
    }

    public sealed partial class Business
    {
        const float GarageDoor=2.4f;

        // Measure from the edge of the physical bed. Machines also reach one metre
        // around it, including the paths, without touching stock in the yard.
        static bool OnBed(Loose p,int bed,float margin)
        {
            float dx=Math.Max(0,Math.Abs(p.x-FieldLayout.X(bed))-FieldLayout.Width/2);
            float dz=Math.Max(0,Math.Abs(p.z-FieldLayout.Z(bed))-FieldLayout.Depth/2);
            return dx*dx+dz*dz<=margin*margin;
        }

        bool Collectible(Loose p,int workingBed)
        {
            // On the ground, on a heap or on top of a basket, but not in the air.
            if(p.item.stage!=Stage.Raw || p.y<0 || p.y>1.8f ||
                p.vx*p.vx+p.vy*p.vy+p.vz*p.vz>.09f) return false;
            if(workingBed>=0 && OnBed(p,workingBed,.1f)) return false;
            // The garage belongs to the player.
            return p.z<=GarageDoor || Math.Abs(p.x)>=7.5f;
        }

        public void TickAgriculture(float dt,int workingBed)
        {
            grabs.Clear();
            Array.Clear(droneDropped,0,droneDropped.Length);
            if(!(dt>0) || float.IsInfinity(dt)) return;
            Gather(dt,workingBed);
        }
    }
}
