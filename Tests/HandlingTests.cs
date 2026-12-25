using Potato;
using System;

static class HandlingTests
{
    public static void Run(Rules rules, Action<bool,string> check)
    {
        foreach(int rank in new[]{0,12}) Chest(rank,check);
        int buckets=0;
        foreach(float step in new[]{.01f,.02f,1f/30})
        foreach(float distance in new[]{.35f,.97f,1.53f,2.4f,3.2f})
        {
            float x=distance,y=1.34f-Handling.BucketLip;
            int n=Handling.FlightSteps((float)Math.Sqrt(x*x+y*y),step);
            float vx=Handling.LaunchSpeed(-x,0,Handling.Drag,step,n);
            float vy=Handling.LaunchSpeed(-y,-9.81f,Handling.Drag,step,n);
            for(int j=0;j<n+2;j++)
            {
                float damping=1-Handling.Drag*step;
                vx*=damping; vy=(vy-9.81f*step)*damping;
                if(Business.ThroughRim(x,y,0,x+vx*step,y+vy*step,0)) { buckets++; break; }
                x+=vx*step; y+=vy*step;
            }
        }
        check(buckets==15,"15 trajektorii do odstawionego wiadra z różnych odległości");
    }

    // The chest of goods grows with its level.
    static void Chest(int rank,Action<bool,string> check)
    {
        float middle=Handling.DepotZ(rank), length=Handling.DepotLength(rank);
        check(Handling.DepotCrossing(rank,Handling.DepotX,1.3f,middle,Handling.DepotX,.5f,middle) &&
            !Handling.DepotCrossing(rank,-Handling.DepotX,1.3f,middle,-Handling.DepotX,.5f,middle) &&
            !Handling.DepotCrossing(rank,Handling.DepotX,0,middle,Handling.DepotX,2,middle) &&
            !Handling.DepotCrossing(rank,Handling.DepotX,1.2f,middle+length/2,Handling.DepotX,.7f,middle+length/2),
            "Do skrzyni na towary wpada to, co leci z góry w jej otwór");
        // Run the same discrete damping and gravity that the assisted throw compensates for.
        int trials=0;
        foreach(float step in new[]{.01f,.02f,1f/30})
        foreach(float along in new[]{-.38f,0f,.38f})
        foreach(float dist in new[]{.45f,1.3f,2.4f,3.2f})
        foreach(float offset in new[]{-.45f,0f,.45f})
        {
            float x=Handling.DepotX-dist,y=1.38f,z=middle+along*length+offset;
            int n=Handling.FlightSteps((float)Math.Sqrt(dist*dist+offset*offset+(y-Handling.Lip)*(y-Handling.Lip)),step);
            float vx=Handling.LaunchSpeed(Handling.DepotX-x,0,Handling.Drag,step,n);
            float vy=Handling.LaunchSpeed(Handling.Lip-y,-9.81f,Handling.Drag,step,n);
            float vz=Handling.LaunchSpeed(middle+along*length-z,0,Handling.Drag,step,n);
            bool landed=false;
            for(int j=0;j<n+2 && !landed;j++)
            {
                float damping=1-Handling.Drag*step;
                vx*=damping; vy=(vy-9.81f*step)*damping; vz*=damping;
                landed=Handling.DepotCrossing(rank,x,y,z,x+vx*step,y+vy*step,z+vz*step);
                x+=vx*step; y+=vy*step; z+=vz*step;
            }
            if(!landed) throw new Exception("Nieudany rzut do skrzyni "+along);
            trials++;
        }
        check(trials==108,"108 trajektorii z oporem i grawitacją, trzy kroki czasowe, poziom skrzyni "+rank);
    }
}
