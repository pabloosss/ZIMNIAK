using Potato;
using System;

static class HandlingTests
{
    public static void Run(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {workshop=true,steps=6,land=3};
        var g=new Business(f,rules);
        f.plots[0].soil=Soil.Ripe;
        g.Field(0);
        foreach(var p in f.loose.ToArray()) g.Pick(p.item.id,true);
        check(g.DepositDestination(0)==0 && g.Deposit(0),"Odłożenie w konkretnym miejscu");
        f.hand=new Batch(3,90,Stage.Packed);
        check(g.DepositDestination(0)==1 && g.Deposit(1) && f.Stock(0).count==4,
            "Przekierowanie do S2 zachowuje zawartość S1");
        f.hand=new Batch(5,90,Stage.Sliced);
        check(g.DepositDestination(0)==2 && g.Deposit(2) && f.Valid(),"Przekierowanie do ostatniej wolnej skrzyni S3");
        f.hand=new Batch(1,100,Stage.Packed) {flavor=1};
        check(g.DepositDestination(2)==-1 && g.DepositDestination(1)==-1 && f.hand.count==1 &&
            g.DepositDestination(3)==-1 && !g.Deposit(3),"Pełny magazyn pozostawia towar w wiadrze");
        f.hand=default;
        check(g.Retrieve(0) && g.DepositDestination(2)==0 && g.Deposit(0) && f.Valid(),
            "Po opróżnieniu S1 można do niej odłożyć z każdej skrzyni");
        check(Farm.StockCount==3 && Handling.X(0)>0 && Handling.X(1)>0 && Handling.X(2)>0 &&
            Handling.Crossing(-6.55f,1.3f,4.52f,-6.55f,.5f,4.52f)==-1,
            "Jedyny magazyn w garażu stoi po prawej. Rzut na lewo nie wpada do żadnej skrzyni");
        check(Handling.Crossing(0,0,0,0,2,0)==-1 &&
            Handling.Crossing(Handling.X(0),1.2f,Handling.Z(0)+.57f,Handling.X(0),.7f,Handling.Z(0)+.57f)==-1,
            "Brak trafienia pod skrzynią lub obok niej");
        // Run the same discrete damping and gravity that the assisted throw compensates for.
        int trials=0;
        foreach(float step in new[]{.01f,.02f,1f/30})
        for(int i=0;i<Farm.StockCount;i++)
        foreach(float dist in new[]{.45f,1.3f,2.4f,3.2f})
        foreach(float offset in new[]{-.45f,0f,.45f})
        {
            float x=Handling.X(i)-dist,y=1.38f,z=Handling.Z(i)+offset;
            int n=Handling.FlightSteps((float)Math.Sqrt(dist*dist+offset*offset+(y-Handling.Lip)*(y-Handling.Lip)),step);
            float vx=Handling.LaunchSpeed(Handling.X(i)-x,0,Handling.Drag,step,n);
            float vy=Handling.LaunchSpeed(Handling.Lip-y,-9.81f,Handling.Drag,step,n);
            float vz=Handling.LaunchSpeed(Handling.Z(i)-z,0,Handling.Drag,step,n);
            int landed=-1;
            for(int j=0;j<n+2 && landed<0;j++)
            {
                float damping=1-Handling.Drag*step;
                vx*=damping; vy=(vy-9.81f*step)*damping; vz*=damping;
                landed=Handling.Crossing(x,y,z,x+vx*step,y+vy*step,z+vz*step);
                x+=vx*step; y+=vy*step; z+=vz*step;
            }
            if(landed!=i) throw new Exception("Nieudany rzut do "+Handling.BinName(i));
            trials++;
        }
        check(trials==108,"108 trajektorii z oporem i grawitacją, trzy kroki czasowe");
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
}
