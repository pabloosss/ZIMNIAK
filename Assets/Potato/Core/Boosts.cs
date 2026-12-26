using System;

namespace Potato
{
    // Three things that help the whole field, each in its own way: golden beds give one crop more,
    // bees make a field ripe at once, and the bell gets everybody and everything to hurry for a while.
    public sealed partial class Farm
    {
        public const int Golden=75, Hives=76, Bell=77, Slices=78;
        public const int GoldenStep=5;                 // Chance in percent for each level.
        public const float BellRest=60, Hurry=2;
        public float beeTimer, bellTime, bellRest;     // Seconds until the next flight, of the ringing and of the break after it.
        public int slicePart;                          // Tenths of a slice not yet dropped into the chest.

        public int GoldenChance => GoldenStep*Rank(Golden);
        public float BeeInterval(int rank) => BeeSeconds/(1+.2f*(rank-1));
        public const float BeeSeconds=200;
        public static int BellSeconds(int rank) => 10+5*rank;
        public bool Ringing => bellTime>0;
        // How fast the beds and the people on them work at the moment.
        public float FieldTempo => Ringing?Hurry:1;
        // Thinner slices: this many tenths are added to everything that has passed the slicer.
        public int SliceBonus(Stage stage) => stage>=Stage.Sliced?Rank(Slices):0;

        bool BoostsValid() =>
            beeTimer>=0 && beeTimer<=BeeSeconds && slicePart>=0 && slicePart<10 &&
            bellTime>=0 && bellTime<=600 && bellRest>=0 && bellRest<=BellRest;
    }

    public sealed partial class Business
    {
        // The field where the bees have just been, or -1, and how many times they have flown out.
        public int beeField { get; private set; }=-1;
        public int BeeFlights { get; private set; }
        int seeds;

        // Whether a bed is golden is decided when it is planted, so everybody can watch it grow.
        void PlantLuck(int bed)
        {
            seeds++;
            // Multiplying by an odd number mixes the counter well enough for a chance like this one.
            uint dice=(uint)(f.nextId+seeds)*2654435761u;
            f.plots[bed].lucky=(dice>>16)%100<f.GoldenChance;
            f.plots[bed].golden=Farm.GoldenSoil(bed) || f.plots[bed].lucky;
        }

        void TickBoosts(float dt)
        {
            if(f.bellTime>0)
            {
                f.bellTime=Math.Max(0,f.bellTime-dt);
                if(f.bellTime==0) f.bellRest=Farm.BellRest;
            }
            else f.bellRest=Math.Max(0,f.bellRest-dt);

            if(!f.Active(Farm.Hives)) return;
            f.beeTimer=Math.Min(Farm.BeeSeconds,f.beeTimer+dt);
            if(f.beeTimer<f.BeeInterval(f.Rank(Farm.Hives))) return;
            // The bees choose the field that still has the longest to wait.
            int best=-1;
            float most=1.6f;
            for(int field=0;field<f.Fields;field++)
            {
                float left=0;
                for(int i=field*Farm.Patches;i<(field+1)*Farm.Patches;i++) if(f.plots[i].soil==Soil.Growing) left+=1-f.plots[i].growth;
                if(left>most) { best=field; most=left; }
            }
            if(best<0) return;
            f.beeTimer=0;
            beeField=best;
            BeeFlights++;
            for(int i=best*Farm.Patches;i<(best+1)*Farm.Patches;i++)
            {
                var p=f.plots[i];
                if(p.soil!=Soil.Growing) continue;
                p.growth=1;
                p.soil=Soil.Ripe;
            }
        }

        public bool CanRing => f.owns[Farm.Bell] && f.bellTime<=0 && f.bellRest<=0;
        public bool Ring()
        {
            if(!CanRing) return false;
            f.bellTime=Farm.BellSeconds(f.Rank(Farm.Bell));
            return true;
        }

        // The same potato gives more pieces. They join the row when it drops into the chest.
        int ExtraSlices(Stage stage,int count,int room)
        {
            int tenths=f.slicePart+count*f.SliceBonus(stage), extra=Math.Min(tenths/10,room);
            f.slicePart=tenths%10;
            return extra;
        }
    }
}
