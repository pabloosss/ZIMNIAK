using System;

namespace Potato
{
    // Colorado beetles land on growing crops once the farm has two fields.
    // Every beetle eats one potato from the next harvest until somebody brushes it off.
    public sealed partial class Farm
    {
        public const int Swarm=3, PestLand=6;
        public const float PestTime=60;
        public float pestTimer;
        public int pestWave, brushed;

        public bool PestsAround => workshop && land>=PestLand;
        public bool Infested(int i) => plots[i].pests>0 && plots[i].soil==Soil.Wet;
        public int Swarms => Array.FindAll(plots,p => p.pests>0 && p.soil==Soil.Wet).Length;

        bool PestsValid() => pestTimer>=0 && pestTimer<3600 && pestWave>=0 && brushed>=0 &&
            Array.TrueForAll(plots,p => p.pests>=0 && p.pests<=Swarm && (p.pests==0 || p.soil==Soil.Wet || p.soil==Soil.Ripe));
    }

    public sealed partial class Business
    {
        // The bed attacked in the current tick, or -1.
        internal int attackedBed=-1;

        public void TickPests(float dt)
        {
            attackedBed=-1;
            if(!(dt>0) || float.IsInfinity(dt) || !f.PestsAround) return;
            // A larger farm is attacked more often, so the share of lost crops stays the same.
            f.pestTimer+=dt*(f.Fields-1);
            if(f.pestTimer<Farm.PestTime) return;
            f.pestTimer=0;
            int start=(int)((f.pestWave++*7919L+3)%f.Area);
            for(int n=0;n<f.Area;n++)
            {
                int i=(start+n)%f.Area;
                var p=f.plots[i];
                if(p.soil!=Soil.Wet || p.pests>0 || p.growth>.7f) continue;
                p.pests=Farm.Swarm;
                attackedBed=i;
                return;
            }
        }
        // The buying station pays one złoty for each beetle.
        public bool Brush(int i)
        {
            if(i<0 || i>=f.Area || !f.Infested(i)) return false;
            int count=f.plots[i].pests;
            f.plots[i].pests=0;
            f.brushed=(int)Math.Min(Farm.MaxCash,(long)f.brushed+count);
            Earn(count);
            return true;
        }
    }
}
