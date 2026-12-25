using Potato;
using System;
using System.Linq;

// Farmers harvest, plant again at once and go to the store only with a full wheelbarrow.
static class BarrowTests
{
    // Lets Maja finish her beds and then empty the barrow in the expected place.
    public static bool Unloads(Business b,int place)
    {
        for(int i=0;i<200;i++)
        {
            int job=b.WorkerTarget();
            if(job>=Farm.MaxBeds) return job==place && b.WorkerAction(job) && b.f.workerLoad.Empty;
            if(job<0 || !b.WorkerAction(job)) return false;
        }
        return false;
    }

    // A few potatoes that lie on a patch.
    static void Litter(Business g,int bed)
    {
        g.f.plots[bed].Clear();
        for(int i=0;i<4;i++) g.f.loose.Add(new Loose {item=new Tuber {id=g.f.nextId++,grade=90},x=FieldLayout.X(bed)+.2f*i,y=.25f,z=FieldLayout.Z(bed)});
        g.Tick(.05f);
    }

    public static void Run(Rules rules, Action<bool,string> check)
    {
        // The complaint: she harvests, does not plant, and walks to the store with 14 potatoes.
        var f=new Farm {plots=Goods.Bare(),land=12,cash=500}.Bucket();
        f.owns[Farm.Worker]=true;
        f.levels[Farm.Compost]=6;
        var g=new Business(f,rules);
        foreach(var p in f.plots.Take(9)) p.soil=Soil.Ripe;
        int bed=g.WorkerTarget(), crop=f.CropSize(bed);
        g.WorkerAction(bed);
        check(f.workerLoad.count==crop && g.WorkerTarget()==bed && g.WorkerAction(bed) && g.WorkerAction(bed) && f.plots[bed].soil==Soil.Planted,
            "Po zbiorze Maja od razu sieje na tej samej grządce");
        int harvests=1;
        for(int job;(job=g.WorkerTarget())<Farm.MaxBeds;)
        {
            if(f.plots[job].soil==Soil.Ripe) harvests++;
            if(!g.WorkerAction(job)) throw new Exception("Praca Mai");
        }
        check(harvests>=3 && f.workerLoad.count>=3*crop && f.plots.Take(9).Count(p=>p.soil==Soil.Wet)==harvests && f.Valid(),
            "Zbiera dalej, aż zapełni taczkę plonem z trzech kawałków pola, a każda zebrana jest znów obsiana");
        check(Unloads(g,Farm.StoreJob) && f.CellarCount==harvests*crop && f.Valid(),"Pełna taczka jedzie do magazynu i nic nie ginie");

        // A crop that is about to ripen is worth a short wait. A longer one is not.
        f=new Farm {plots=Goods.Bare(),land=6,cash=100}.Bucket();
        f.owns[Farm.Worker]=true;
        g=new Business(f,rules);
        f.plots[0].soil=Soil.Ripe;
        f.plots[1]=new Plot {soil=Soil.Wet,enriched=true,growth=.985f};
        for(int i=2;i<6;i++) f.plots[i]=new Plot {soil=Soil.Wet,enriched=true};
        for(int i=0;i<5 && g.WorkerTarget()==0;i++) g.WorkerAction(0);
        bool waits=g.WorkerTarget()<0;
        f.plots[1].growth=.4f;
        check(waits && g.WorkerTarget()==Farm.StoreJob,"Przed kursem czeka kilka sekund na dojrzewającą grządkę, ale nie dłużej");
        f.cash=0;
        f.plots[0].Clear(); f.plots[1].Clear();
        check(g.WorkerTarget()==Farm.StoreJob,"Bez pieniędzy na sadzeniaki od razu oddaje plon");

        // Nobody digs for the player's sake only: what lies on the ground gets picked up without a drone.
        f=new Farm {plots=Goods.Bare(),land=6,cash=100,playerX=5,playerZ=0}.Bucket();
        f.owns[Farm.Worker]=true;
        g=new Business(f,rules);
        f.plots[1].soil=Soil.Ripe;
        Litter(g,1);
        check(g.WorkerTarget()==1 && g.WorkerAction(1) && f.loose.Count==0 && f.workerLoad.count==4 && f.Valid(),"Bez drona Maja zbiera też ziemniaki leżące przy grządce");
        f.owns[Farm.Drone]=true;
        f.plots[1].soil=Soil.Ripe;
        Litter(g,1);
        for(int i=0;i<20 && g.WorkerTarget()>=0 && g.WorkerTarget()<Farm.MaxBeds;i++) g.WorkerAction(g.WorkerTarget());
        check(f.loose.Count==4 && f.workerLoad.count==4,"Z dronem rozsypane ziemniaki zostają dla drona");

        // The hired farmers follow the same rules, and a break does not strand their load.
        f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=12,cash=9000}.Bucket();
        f.owns[Farm.Olek]=f.owns[Farm.Intake]=true;
        g=new Business(f,rules);
        foreach(var p in f.plots.Take(9)) p.soil=Soil.Ripe;
        int least=9999, trips=0;
        for(int i=0;i<12000;i++)
        {
            g.TickStaff(.05f,-1);
            if(f.CellarCount>200) f.rawStock=default;
            foreach(var p in f.plots.Take(9)) if(p.soil==Soil.Wet && p.enriched) { p.growth=1; p.soil=Soil.Ripe; }
            if(g.staffDropped.Sum()>0) { trips++; least=Math.Min(least,g.staffDropped.Sum()); }
            if(!f.Valid()) throw new Exception("Taczka Olka");
        }
        check(trips>3 && least>=100,"Olek też wraca dopiero z pełną taczką");
        foreach(var p in f.plots.Take(9)) p.soil=Soil.Ripe;
        for(int i=0;i<4000 && f.staffLoad[1]==0;i++) g.TickStaff(.05f,-1);
        int load=f.staffLoad[1], stock=f.CellarCount;
        g.ToggleBreak(Farm.Olek);
        g.TickStaff(.05f,-1);
        check(load>0 && f.staffLoad[1]==0 && f.CellarCount==stock+load && f.Valid(),"Na przerwie ładunek trafia do magazynu");
        f.staffLoad[2]=3;
        check(!f.Valid(),"Ładunek bez jakości nie przechodzi kontroli");

        // Without a feeder the belt gets the crop first. With one, everything waits in the store.
        foreach(bool feeder in new[]{false,true})
        {
            f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6,cash=9000,playerX=5,playerZ=0}.Bucket();
            foreach(int id in new[]{Farm.Worker,Farm.Olek}) f.owns[id]=true;
            f.owns[Farm.Intake]=feeder;
            g=new Business(f,rules);
            foreach(var p in f.plots.Take(6)) p.soil=Soil.Ripe;
            for(int i=0;i<4000 && f.hopper+f.CellarCount<20;i++) { g.TickStaff(.05f,-1); if(i%40==0) g.WorkerAction(g.WorkerTarget()); }
            check((feeder?f.CellarCount:f.hopper)>=20 && (feeder?f.hopper:f.CellarCount)==0 && f.Valid(),
                feeder?"Z podajnikiem plon jedzie do magazynu":"Bez podajnika rolnicy sypią plon prosto do leja");
        }

        Hands(rules,check);
    }

    // Ten minutes in which the player touches nothing, with every mix of helpers on the field.
    static void Hands(Rules rules, Action<bool,string> check)
    {
        foreach(var (name,ids) in new[]{
            ("sama Maja",new[]{Farm.Worker}),("rolnicy",new[]{Farm.Worker,Farm.Olek,Farm.Franek}),
            ("Maja i dron",new[]{Farm.Worker,Farm.Drone}),("Maja, narzędzia i dron",new[]{Farm.Worker,Farm.Tools,Farm.Drone}),
            ("wszystko naraz",new[]{Farm.Worker,Farm.Olek,Farm.Zosia,Farm.Tools,Farm.Drone,Farm.Lane,Farm.Sprinkler})})
        {
            var f=new Farm {plots=Goods.Bare(),land=12,cash=9000,playerX=5,playerZ=0}.Bucket();
            foreach(int id in ids) f.owns[id]=true;
            if(f.owns[Farm.Tools]) f.extra[Farm.Tools]=ids.Length>4?5:2;
            var g=new Business(f,rules);
            int longest=0;
            long grown=0;
            var lies=new System.Collections.Generic.Dictionary<int,int>();
            for(int i=0;i<12000;i++)
            {
                foreach(var p in f.loose) { p.vx=p.vy=p.vz=0; p.y=.25f; }
                g.Tick(.05f);
                if(i%50==0) g.WorkerAction(g.WorkerTarget());
                g.TickAgriculture(.05f,-1); g.TickStaff(.05f,-1);
                foreach(var p in f.loose) { lies.TryGetValue(p.item.id,out int n); lies[p.item.id]=n+1; longest=Math.Max(longest,n+1); }
                if(f.CellarCount>200) { f.rawStock=default; }
                if(!f.Valid()) throw new Exception(name+" "+i);
                grown=g.Grown;
            }
            Console.WriteLine($"Pole bez gracza • {name}: zebrano {grown}, najdłużej na ziemi {longest*.05f:0} s");
            check(grown>200 && longest<20*45,"Bez pomocy gracza, "+name+": plon trafia do magazynu i nic nie zalega na ziemi");
        }
    }
}
