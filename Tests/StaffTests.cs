using Potato;
using System;
using System.Linq;
using System.Text.Json;

// Employees, the larger pail, potatoes lying around the yard, and the advice on the farm plan.
static class StaffTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);
    static void Work(Business g,float seconds,int bed=-1) { for(float t=0;t<seconds;t+=.05f) g.TickStaff(.05f,bed); }
    static int Hire(Post talent) => Enumerable.Range(0,Farm.Hires).First(i=>Farm.Talent(i)==talent);
    static (Farm,Business) With(Rules rules,Post post,int land=3)
    {
        var f=new Farm {workshop=true,steps=6,land=land,cash=1000};
        f.owns[Farm.FirstHire+Hire(post)]=true;
        return (f,new Business(f,rules));
    }

    public static void Run(Rules rules, Action<bool,string> check)
    {
        Posts(rules,check);
        Field(rules,check);
        Store(rules,check);
        Belt(rules,check);
        Stall(rules,check);
        Pail(rules,check);
        Yard(rules,check);
        Advice(rules,check);
        OldSave(check);
    }

    static void Posts(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {workshop=true,steps=6,cash=100000};
        var g=new Business(f,rules);
        check(!g.Assign(0,Post.Field) && f.PeopleAt(Post.Store)==0,"Niezatrudnionej osoby nie da się przydzielić");
        for(int i=0;i<Farm.Hires;i++) if(!g.Purchase(Farm.FirstHire+i)) throw new Exception("Zatrudnienie "+i);
        check(Enum.GetValues<Post>().All(p=>f.PeopleAt(p)==1) && f.Valid(),"Każda nowa osoba zaczyna od swojej ulubionej pracy");
        float best=f.StaffPace(0);
        check(g.Assign(0,Post.Field) && !g.Assign(0,Post.Field) && f.PeopleAt(Post.Field)==2 && Math.Abs(best/f.StaffPace(0)-1.5f)<.001f,
            "Zmiana stanowiska działa od razu, a ulubiona praca idzie o połowę szybciej");
        float before=f.StaffPace(1);
        check(g.Improve(Farm.FirstHire+1) && f.StaffPace(1)>before,"Szkolenie przyspiesza pracownika");
        check(g.ToggleDevice(Farm.FirstHire+1) && !f.Working(1) && f.PeopleAt(Post.Field)==1 && Restore(f).Valid(),"Przerwa wstrzymuje jedną osobę i zapisuje się");
        f.posts[2]=9;
        check(!f.Valid(),"Nieznane stanowisko w zapisie nie przechodzi kontroli");
    }
    static void Field(Rules rules, Action<bool,string> check)
    {
        var (f,g)=With(rules,Post.Field);
        Work(g,60);
        check(f.plots.Take(3).All(p=>p.soil==Soil.Wet) && f.wagesToday==f.tasksDone[Hire(Post.Field)] && f.wagesToday>=6,
            "Ogrodnik sam sadzi i podlewa wszystkie grządki, a za każdą pracę dostaje 1 zł");
        foreach(var p in f.plots.Take(3)) p.soil=Soil.Ripe;
        int crop=Enumerable.Range(0,3).Sum(f.CropSize);
        // The player is standing at the first bed.
        g.TickStaff(.05f,0);
        check(g.staffJob[Hire(Post.Field)]>0,"Ogrodnik nie wchodzi na grządkę, przy której pracuje gracz");
        for(int i=0;i<2000 && f.plots.Take(3).Any(p=>p.soil==Soil.Ripe);i++) g.TickStaff(.05f,-1);
        check(f.rawStock.count==crop && g.Grown==crop && f.Valid(),"Cały wykopany plon trafia do magazynu");
        f.manualField[0]=true;
        foreach(var p in f.plots.Take(3)) p.soil=Soil.Ripe;
        Work(g,60);
        check(f.plots.Take(3).All(p=>p.soil==Soil.Ripe),"Pole w trybie ręcznym zostaje dla gracza");
        f.manualField[0]=false;
        f.cash=0;
        Work(g,60);
        check(f.plots.Take(3).All(p=>p.soil==Soil.Ripe) && f.cash==0,"Bez pieniędzy na wypłatę nikt nie pracuje i nie ma długów");
    }
    static void Store(Rules rules, Action<bool,string> check)
    {
        var (f,g)=With(rules,Post.Store);
        f.rawStock=new Batch(25,90);
        f.Identify(ref f.rawStock);
        Work(g,40);
        check(f.hopper==25 && f.rawStock.Empty && f.Valid(),"Magazynier przesypuje cały zapas do leja i nic nie gubi");
        f.hopper=f.hopperGrades=0;
        f.outCount=12; f.outGrades=12*95; f.outFlavor=0;
        Work(g,40);
        check(f.outCount==0 && f.GoodsStored==12 && f.Valid(),"Magazynier odnosi paczki z taśmy na regał");
    }
    static void Belt(Rules rules, Action<bool,string> check)
    {
        int Steps(bool helper)
        {
            var (f,g)=With(rules,Post.Belt);
            f.owns[Farm.FirstHire+Hire(Post.Belt)]=helper;
            for(int i=0;i<Farm.Machines;i++) f.owns[i]=true;
            f.hopper=40; f.hopperGrades=40*90;
            int steps=0;
            for(;steps<5000 && f.outCount<Farm.Capacity;steps++) { g.TickStaff(.05f,-1); g.Tick(.05f); }
            if(!f.Valid()) throw new Exception("Taśma z pomocą");
            return steps;
        }
        int alone=Steps(false), helped=Steps(true);
        check(helped<alone && alone<5000,"Operatorka przyspiesza taśmę z silnikami");
        var (hands,h)=With(rules,Post.Belt);
        hands.hopper=6; hands.hopperGrades=540;
        for(int i=0;i<6000 && hands.outCount<6;i++) { h.TickStaff(.05f,-1); h.Tick(.05f); }
        check(hands.outCount==6 && hands.Valid(),"Bez silników operatorka sama przekręca wszystkie korby");
    }
    static void Stall(Rules rules, Action<bool,string> check)
    {
        var (f,g)=With(rules,Post.Stall);
        f.Bin(0)=new Batch(15,95,Stage.Packed);
        int cash=f.cash;
        Work(g,60);
        check(f.GoodsStored==0 && f.sold==15 && f.cash>cash && f.Valid(),"Sprzedawczyni sprzedaje paczki z regału");
        f.rawStock=new Batch(Farm.RawReserve+10,90);
        f.Identify(ref f.rawStock);
        Work(g,60);
        check(f.rawStock.count==Farm.RawReserve,"Zapas ziemniaków dla taśmy nie idzie na sprzedaż");
    }
    static void Pail(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {workshop=true,steps=6,cash=100000};
        var g=new Business(f,rules);
        check(f.PailLimit==20 && g.Purchase(Farm.Pail) && f.PailLimit==30 && g.Improve(Farm.Pail) && f.PailLimit==40,"Każdy poziom wiadra to 10 sztuk więcej");
        for(int i=0;i<45;i++) f.loose.Add(new Loose {item=new Tuber {id=f.nextId++,grade=90},x=0,y=.24f,z=-5});
        foreach(var p in f.loose.ToArray()) g.Pick(p.item.id,true);
        check(f.hand.count==40 && f.loose.Count==5 && f.Valid() && Restore(f).Valid(),"Do powiększonego wiadra wchodzi 40 ziemniaków i ani jeden więcej");
        g.PourIn();
        check(f.hopper+f.hand.count==40 && f.Valid(),"Pełne duże wiadro wsypuje się do leja bez strat");
        while(!g.Maxed(Farm.Pail)) if(!g.Improve(Farm.Pail)) throw new Exception("Wiadro");
        check(f.PailLimit==100 && f.Valid(),"Największe wiadro mieści 100 sztuk");
    }
    static void Yard(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {land=3,cash=100};
        f.owns[Farm.Drone]=true;
        var g=new Business(f,rules);
        // One by the path to the stall, one on a bed that the player keeps for themselves, one inside the garage.
        f.loose.Add(new Loose {item=new Tuber {id=f.nextId++,grade=90},x=5,y=.24f,z=-1});
        for(int i=0;i<200;i++) g.TickAgriculture(.05f,-1);
        check(f.loose.Count==0 && f.rawStock.count==1 && f.Valid(),"Dron zbiera też ziemniaki leżące daleko od grządek");
        f.manualField[0]=true;
        f.loose.Add(new Loose {item=new Tuber {id=f.nextId++,grade=90},x=FieldLayout.X(0),y=.24f,z=FieldLayout.Z(0)});
        f.loose.Add(new Loose {item=new Tuber {id=f.nextId++,grade=90},x=0,y=.24f,z=4.5f});
        for(int i=0;i<200;i++) g.TickAgriculture(.05f,-1);
        check(f.loose.Count==2,"Dron omija ręczne pole i wnętrze garażu");
    }
    static void Advice(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {workshop=true,steps=6,land=6,cash=5000,mission=Campaign.Count};
        for(int i=0;i<Farm.Machines;i++) f.owns[i]=true;
        var g=new Business(f,rules);
        var tips=g.Tips();
        check(tips.Count==3 && tips.All(t=>g.PriceOf(t.buy)>0) && tips.Select(t=>(t.buy.goal,t.buy.id)).Distinct().Count()==3,"Plan podaje trzy różne zakupy");
        int cash=f.cash, price=g.PriceOf(tips[0].buy);
        check(g.Buy(tips[0].buy) && f.cash==cash-price && f.Valid(),"Zakup z planu kosztuje tyle, ile widać na karcie");
        check(g.Tips(m=>m.goal==Goal.Land).All(t=>t.buy.goal==Goal.Land),"Plan nie poleca rzeczy, których sklep jeszcze nie pokazuje");
        FillStore(f);
        for(int i=0;i<200;i++) g.Tick(.05f);
        check(g.Weakest!=Choke.Field && g.Weakest!=Choke.None,"Pełny magazyn przy polu nie jest problemem pola");
        check(g.Outdated(Farm.Triple),"Sprawne ręce znikają ze sklepu, gdy każda maszyna ma silnik");
    }
    static void FillStore(Farm f)
    {
        f.rawStock=new Batch(f.CellarLimit,90);
        f.Identify(ref f.rawStock);
    }

    static void OldSave(Action<bool,string> check)
    {
        // Format 12 did not know employees or the pail.
        var old=new Farm {version=12,workshop=true,steps=6,cash=321,land=9,sold=80,order=2,mission=30};
        old.owns[0]=old.owns[Farm.Driver]=old.owns[Farm.Rack]=true;
        old.hand=new Batch(20,80);
        old.Identify(ref old.hand);
        var doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        foreach(string name in new[]{"posts","shifts","tasksDone","wagesToday"}) doc.Remove(name);
        foreach(string name in new[]{"owns","extra","disabled"}) while(doc[name].AsArray().Count>65) doc[name].AsArray().RemoveAt(65);
        var f=doc.Deserialize<Farm>(Options);
        check(f.owns.Length==65 && f.Upgrade() && f.Upgrade() && f.Valid() && f.version==Farm.SaveVersion && f.cash==321 && f.hand.count==20 && f.land==9 &&
            f.owns[Farm.Driver] && f.owns.Length==Farm.EquipmentCount && !f.owns[Farm.Pail] && f.PailLimit==20,"Zapis 0.4 zachowuje farmę, a nowe pozycje są puste");
        check(Restore(f).Valid(),"Przeniesiony zapis przechodzi kontrolę po ponownym wczytaniu");
    }
}
