using System;

namespace Potato
{
    // Geometry common to targeting, physical deliveries and the scene.
    public static class Handling
    {
        public const float Lip=.94f, BucketLip=.37f, Drag=.21f, Radius=.079f;
        public const float CellarX=-7.93f, CellarLip=1.08f;
        public const float CellarZ=-1.91f, CellarW=1.26f, CellarD=2.9f;      // One wide crate for the whole crop.
        public static bool CellarCrossing(float x0,float y0,float z0,float x1,float y1,float z1)
        {
            if(y0<=CellarLip || y1>CellarLip) return false;
            float t=(CellarLip-y0)/(y1-y0);
            float x=x0+(x1-x0)*t,z=z0+(z1-z0)*t;
            return Math.Abs(x-CellarX)<CellarW/2-.06f && Math.Abs(z-CellarZ)<CellarD/2-.06f;
        }
        // The belt runs from left to right along the back of the garage.
        public const float BeltStart=-5.75f, HopperX=-6.38f, HopperLip=1.33f, OutboxX=6.36f, LineZ=5.9f;
        public static bool HopperCrossing(float x0,float y0,float z0,float x1,float y1,float z1)
        {
            if(y0<=HopperLip || y1>HopperLip) return false;
            float t=(y0-HopperLip)/(y0-y1);
            return Math.Abs(x0+(x1-x0)*t-HopperX)<.5f && Math.Abs(z0+(z1-z0)*t-LineZ)<.56f;
        }
        // The basket by the field into which a thrown potato has just fallen, or -1.
        public static int BasketCrossing(int linked,float x0,float y0,float z0,float x1,float y1,float z1)
        {
            const float lip=LaneLayout.BasketLip;
            if(y0<=lip || y1>lip) return -1;
            float t=(y0-lip)/(y0-y1), x=x0+(x1-x0)*t, z=z0+(z1-z0)*t;
            for(int i=0;i<linked;i++)
                if(Math.Abs(x-LaneLayout.BasketX(i))<.38f && Math.Abs(z-LaneLayout.BasketZ(i))<.38f) return i;
            return -1;
        }
        public static int FlightSteps(float distance,float step) =>
            (int)Math.Ceiling(Math.Max(.50f,Math.Min(.84f,distance/4.4f))/step);
        // The chest of goods stands under the end of the belt.
        // It grows towards the yard with every level.
        public const float DepotX=6.58f, DepotW=1.24f, DepotNorth=6.45f;
        public static float DepotLength(int rank) => 2f+.106f*rank;
        public static float DepotZ(int rank) => DepotNorth-DepotLength(rank)/2;
        public static bool DepotCrossing(int rank,float x0,float y0,float z0,float x1,float y1,float z1)
        {
            if(y0<=Lip || y1>Lip) return false;
            float t=(y0-Lip)/(y0-y1);
            float x=x0+(x1-x0)*t,z=z0+(z1-z0)*t;
            return Math.Abs(x-DepotX)<DepotW/2-.06f && Math.Abs(z-DepotZ(rank))<DepotLength(rank)/2-.06f;
        }

        // Semi-implicit Euler with linear damping, identical step count on all frame rates.
        public static float LaunchSpeed(float distance,float acceleration,float drag,float step,int steps)
        {
            float decay=Math.Max(0,1-step*drag);
            float displacement=0,gravitySpeed=0,multiplier=1,contribution=0;
            for(int i=0;i<steps;i++)
            {
                multiplier*=decay;
                contribution+=multiplier*step;
                gravitySpeed=(gravitySpeed+acceleration*step)*decay;
                displacement+=gravitySpeed*step;
            }
            return (distance-displacement)/Math.Max(.0001f,contribution);
        }
    }
}
