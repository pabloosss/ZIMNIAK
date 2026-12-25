using Potato;
using System;
using System.Linq;
using System.Text.Json;

static class ExpansionTests
{
    public static void Run(Rules rules, Action<bool,string> check)
    {
        var options=new JsonSerializerOptions { IncludeFields=true, IgnoreReadOnlyProperties=true };
        Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,options),options);
        var old=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6,version=3,owns=new bool[9],cash=71};
        old.owns[0]=old.owns[5]=old.owns[7]=true;
        old.shelves[1]=new Batch(5,98,Stage.Peeled){done=3};
        old.Identify(ref old.shelves[1]);
        old.shelves[2]=new Batch(5,98,Stage.Packed);
        old.hand=new Batch(5,90);
        old.Identify(ref old.hand);
        old.grip=new Tuber{id=old.nextId++,grade=91};
        old.loose.Add(new Loose{item=new Tuber{id=old.nextId++,grade=98},y=.63f,wx=3});
        var doc=JsonSerializer.SerializeToNode(old,options).AsObject();
        foreach(string name in new[]{"rawStock","washedStock","intakeTimer","courierTimer"}) doc.Remove(name);
        var f=doc.Deserialize<Farm>(options);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.version==Farm.SaveVersion && f.owns.Length==Farm.EquipmentCount &&
            f.owns[7] && !f.disabled.Any(x=>x) && f.CellarLimit==Farm.CellarStep,
            "Migracja 0.1.2 zachowuje zakupy");
        check(f.cash==72 && f.rawStock.done==0 && f.rawStock.items[4].id==5 && f.Stored()==5 &&
            f.hand.items[4].id==10 && f.grip.id==11 && f.loose.Count==0 && f.nextId==13,
            "Migracja półek, pracy w toku, dłoni bez zmiany identyfikatorów, a ziemniak w locie zamienia się w złotówkę");
        var under=doc.Deserialize<Farm>(options);
        under.playerX=under.bucketX=under.loose[0].x=Handling.CellarX;
        under.playerZ=under.bucketZ=under.loose[0].z=Handling.CellarZ;
        under.carrying=false;
        check(under.Upgrade() && under.playerX> -6.9f && under.bucketX> -6.9f && under.loose.Count==0 && under.hand.count==5,"Usunięcie kolizji starego zapisu z nowym magazynem");
        var bad=Restore(f);
        bad.rawStock=bad.hand;
        check(!bad.Valid(),"Zapis nie może zawierać tej samej sztuki w wiadrze i magazynie");

        f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6,cash=200000}.Bucket();
        var b=new Business(f,rules);
        check(!b.Purchase(-1) && !b.Purchase(Farm.EquipmentCount) && !b.Purchase(16) && !b.Purchase(Farm.Squad) &&
            !b.Improve(Farm.Silo) && f.cash==200000,"Wymagania ulepszeń bez pobierania opłaty");
        check(b.Purchase(Farm.Silo) && b.Improve(Farm.Silo) && b.Improve(Farm.Silo) && !b.Purchase(Farm.Silo) &&
            f.CellarLimit==4*Farm.CellarStep && b.Purchase(Farm.Rake) && b.Purchase(Farm.Worker),"Kolejne poziomy silosu, zbierak i pracownica");
        f.plots[0].soil=Soil.Ripe;
        check(b.Purchase(Farm.Intake) && b.WorkerAction(0) && BarrowTests.Unloads(b,Farm.StoreJob) && f.CellarCount==40,"Z podajnikiem Maja wozi plon do magazynu");
        check(b.TickIntake(.1f)>0 && f.hopper+f.CellarCount==40 && f.hopper>0 && b.TickIntake(30)==20 && b.TickIntake(30)==0,"Podajnik przenosi zapas do leja");
        f.Put(new Batch(20,100,Stage.Packed));
        check(b.Purchase(Farm.Courier) && b.TickCourier(29)==0 && b.Dispatch()==158 && f.courierTimer==0 &&
            b.TickCourier(1)==0 && f.todaySold==20 && f.Valid(),"Ręczny odbiór przed kurierem anuluje licznik i drugą zapłatę");
        check(!b.ToggleBreak(Farm.Silo) && !b.ToggleBreak(-1) && !b.ToggleBreak(Farm.Courier) && !b.ToggleBreak(Farm.Olek) && f.Active(Farm.Courier),
            "Na przerwę idą tylko zatrudnieni ludzie, maszyny pracują zawsze");

        int hits=0;
        foreach(float along in new[]{-1f,1f})
        foreach(float step in new[]{.01f,.02f,1f/30})
        foreach(float distance in new[]{.45f,1.3f,2.4f,3.2f})
        foreach(float zOffset in new[]{-.45f,0f,.45f})
        {
            float x=Handling.CellarX+distance,z=Handling.CellarZ+along+zOffset,y=1.36f;
            int n=Handling.FlightSteps((float)Math.Sqrt(distance*distance+zOffset*zOffset+.28f*.28f),step);
            float vx=Handling.LaunchSpeed(-distance,0,Handling.Drag,step,n);
            float vy=Handling.LaunchSpeed(Handling.CellarLip-y,-9.81f,Handling.Drag,step,n);
            float vz=Handling.LaunchSpeed(-zOffset,0,Handling.Drag,step,n);
            for(int j=0;j<n+2;j++)
            {
                float damping=1-Handling.Drag*step;
                vx*=damping; vy=(vy-9.81f*step)*damping; vz*=damping;
                if(Handling.CellarCrossing(x,y,z,x+vx*step,y+vy*step,z+vz*step)){hits++;break;}
                x+=vx*step; y+=vy*step; z+=vz*step;
            }
        }
        check(hits==72 && Handling.CellarCrossing(-8,0,-2.75f,-8,2,-2.75f)==false,
            "72 trajektorie do skrzyni na plony i odrzucenie trafienia od spodu");
    }
}
