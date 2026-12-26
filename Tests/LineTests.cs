using Potato;
using System;
using System.Linq;
using System.Text.Json;

// The belt, its six machines, the crank and the hopper.
static class LineTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Reload(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);
    static bool Near(float a,float b,float gap=.0001f) => Math.Abs(a-b)<gap;

    public static void Run(Rules rules, Action<bool,string> check)
    {
        Cranking(check);
        Farm f=null;
        Business g=null;
        void Reset(params int[] devices)
        {
            f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6,cash=100000}.Bucket();
            g=new Business(f,rules);
            foreach(int id in devices) if(!g.Purchase(id)) throw new Exception("Nie można kupić "+id);
            // The rhythm below is counted for motors of the fourth level, which run at the base speed.
            foreach(int id in devices) if(id<Farm.Machines) f.extra[id]=3;
        }
        void Fill(int count,int grade=90)
        {
            f.hand=new Batch(count,grade);
            if(g.PourIn()!=count) throw new Exception("Lej nie przyjął "+count);
        }
        void Run(float seconds,float dt=.05f) { for(float t=0;t<seconds;t+=dt) g.Tick(dt); }

        Reset();
        for(int i=0;i<2;i++) Fill(20);
        f.hand=new Batch(7,80);
        f.Identify(ref f.hand);
        check(f.HopperLimit==40 && g.PourIn()==0 && f.hand.count==7 && f.hopper==40,"Lej mieści 20 rzędów, nadmiar zostaje w wiadrze");
        Run(30);
        check(f.Queue(0)==f.line.Count && f.line[0].at==Farm.Gate(0) && f.work[0]==0 && f.line.Count==4 && f.Valid(),
            "Bez silnika i korby ziemniaki stoją w kolejce przed myjką");
        check(g.Turn(1,1)==0 && g.Turn(-1,1)==0 && g.Turn(0,3)==3 && g.Turn(0,9)==1,"Korba działa tylko tam, gdzie czekają rzędy, i nie na zapas");
        Run(3);
        check(f.Queue(1)==4 && f.work[0]==0 && g.processed[0]==4,"Każdy obrót przepuszcza dokładnie jeden rząd");

        Reset(3);
        f.line.Add(new Row {stage=Stage.Sliced,count=2,quality=90,at=Farm.Gate(3)});
        f.line.Add(new Row {stage=Stage.Sliced,count=2,quality=90,at=Farm.Gate(3)-Farm.Gap});
        check(g.Turn(3,1)==1 && f.Valid(),"Korba działa także przy maszynie z silnikiem");

        Reset(0,1,2,3,4,5);
        bool grows=true;
        for(int level=1;level<=rules.levels[Farm.Tuning].max;level++)
        {
            f.cash=Farm.MaxCash;
            float had=g.LineThroughput;
            int row=f.RowSize;
            grows&=g.Raise(Farm.Tuning) && f.RowSize==Farm.RowAt(level) && g.LineThroughput>=had*f.RowSize/row*.999f && Near(f.BeltSpeed,1.3f*f.LineRate) && f.Pieces(f.RowSize)<=Farm.MaxRow && f.Pieces(1)==1;
        }
        check(grows && f.Pieces(f.RowSize)==Farm.MaxRow && f.Valid(),"Każdy poziom linii dokłada ziemniaki do każdego rzędu, a taśma jedzie tak samo szybko");
        Machines(rules,check);

        // One machine can work through a whole hopper before the next crank is touched.
        Reset();
        for(int i=0;i<2;i++) Fill(20);
        int washed=0;
        for(int i=0;i<400 && washed<20;i++) { washed+=g.Turn(0,1); Run(.4f); if(!f.Valid() || !Reload(f).Valid()) throw new Exception("Stos przed obieraczką "+i); }
        Run(4);
        check(washed==20 && f.Queue(1)==20 && f.hopper==0 && f.OnLine==40 && f.Full(0) && g.Bottleneck()==1,"Cały lej da się umyć, zanim ktoś zakręci obieraczką");
        for(int m=1;m<6;m++) for(int i=0;i<400 && g.processed[m]<20;i++) { g.Turn(m,4); Run(.3f); if(f.outCount==20) f.outCount=f.outGrades=0; }
        check(g.processed.All(n => n==20) && f.Valid(),"Stos schodzi przez wszystkie maszyny bez strat");
        Fill(20); Fill(20);
        for(int i=0;i<400;i++) { g.Turn(0,4); Run(.1f); }
        int stood=g.processed[0];
        for(int i=0;i<40;i++) { g.Turn(0,4); Run(.1f); }
        check(f.Full(0)==(g.processed[0]==stood) && f.Valid(),"Pełne miejsce za maszyną jest zgłaszane");

        // The first motor is cheap and slow. The crank still helps it.
        f=new Farm {plots=Goods.Bare(),workshop=true,steps=1,cash=rules.machines[0].cost}.Bucket();
        g=new Business(f,rules);
        check(g.Purchase(0) && f.cash==0 && Near(f.MachineRate(0),Farm.FirstMotor),"Pierwszy silnik jest tani i pracuje powoli");
        Fill(20);
        Run(12);
        int alone=g.processed[0];
        for(int i=0;i<4;i++) { g.Turn(0,1); Run(.8f); }
        check(alone>=3 && alone<=5 && g.processed[0]>=alone+4,"Korba przyspiesza tani silnik");
        f.cash=1000;
        f.extra[0]=3;
        var aged=Reload(f);
        aged.version=15; Array.Resize(ref aged.owns,71); Array.Resize(ref aged.disabled,71); Array.Resize(ref aged.extra,71); aged.outCount=7; aged.outGrades=630; aged.outStage=1; aged.extra[0]=2; aged.harvested=77; aged.keepsakes=1; aged.mission=20;
        check(aged.Upgrade() && aged.Rank(0)==1 && aged.RowSize*aged.MachineRate(0)>=2*1.4f*aged.Boost && aged.harvested==77 && aged.keepsakes==1 && aged.DepotLimit==250 && aged.DepotCount==7 && aged.DepotKinds==1,"Silnik z wersji 0.7.0 zachowuje szybkość, a kronika postęp");

        aged=Reload(f);
        aged.version=16; Array.Resize(ref aged.owns,71); Array.Resize(ref aged.disabled,71); Array.Resize(ref aged.extra,71); aged.cash=321;
        check(aged.Upgrade() && aged.Rank(0)==1 && aged.RowSize*aged.MachineRate(0)>=2*aged.Boost && aged.cash==321 && !aged.owns[Farm.Depot] && aged.DepotLimit==250 && aged.Valid(),"Zapis 0.7.1 zachowuje silniki, a nowy magazyn towarów zaczyna od 250 miejsc");

        // The measured output has to match the number shown in the shop.
        foreach(int level in new[]{0,4,18})
        {
            Reset(0,1,2,3,4,5);
            f.levels[Farm.Tuning]=level;
            float dt=1f/60;
            int made=0;
            for(int i=0;i<90*60;i++)
            {
                if(f.hopper<=f.HopperLimit/2) { int n=f.HopperLimit/2; f.hopper+=n; f.hopperGrades+=90*n; }
                f.momentum=0;
                g.Tick(dt);
                if(i==30*60) made=g.Delivered;
                f.outCount=f.outGrades=0;
            }
            float rate=(g.Delivered-made)/60f, shown=g.LineThroughput;
            if(!(rate>shown*.93f && rate<shown*1.03f)) throw new Exception($"Poziom {level}: linia daje {rate:0.00}, a zapowiada {shown:0.00}");
        }
        check(true,"Zmierzona wydajność linii zgadza się z zapowiadaną na niskich i najwyższych poziomach");

        Reset(0,1,2,3,4,5);
        f.levels[Farm.Tuning]=1;
        check(f.RowSize==3 && f.HopperLimit==60 && Math.Abs(g.PieceCost-1.6)<1e-9,"Szersza taśma niesie trzy sztuki, a jedna paczka kosztuje 1,60 zł materiałów");
        int start=f.cash;
        Fill(20);
        for(int i=0;i<30;i++) { Run(1); if(i%7==0) { f=Reload(f); if(!f.Upgrade()) throw new Exception("Odczyt w ruchu"); g=new Business(f,rules); } }
        check(f.outCount==20 && f.produced==20 && f.cash==start-32-12 && f.groszy==0 && f.powerBill==12 && f.energyRemainder==0 && f.peels==20 && f.Valid(),
            "Dwadzieścia paczek kosztuje 32 zł materiałów i 12 zł prądu także po wczytaniu w ruchu");

        // An unbroken stream speeds the line up, a pause slows it down.
        Reset(0,1,2,3,4,5);
        for(int i=0;i<1400;i++)
        {
            if(f.hopper<=f.HopperLimit/2) { int n=f.HopperLimit/2; f.hopper+=n; f.hopperGrades+=90*n; }
            g.Tick(.05f);
            f.outCount=f.outGrades=0;
        }
        float fast=f.BeltSpeed;
        check(f.momentum==1 && Near(fast,1.3f*1.3f) && f.Valid(),"Rozpęd po minucie bez przerwy dodaje linii 30% szybkości");
        f.hopper=f.hopperGrades=0; f.line.Clear();
        Run(20);
        check(f.momentum==0 && Near(f.BeltSpeed,1.3f),"Pusta taśma traci rozpęd");

        // A full crate stops the belt from its end and nothing is lost.
        Reset(0,1,2,3,4,5);
        f.outCount=230; f.outGrades=230*90;
        for(int i=0;i<2;i++) Fill(20);
        Run(60);
        check(f.DepotCount==250 && f.OnLine==270 && f.line[0].at==Farm.Length && g.PreviewPacks()==20 && f.produced>20 && f.Valid(),"Pełna skrzynia na towary zatrzymuje paczki na taśmie");
        f.recipes[1]=true;
        g.TakePacks();
        f.hand=default;
        Fill(6);
        Run(60);
        check(f.DepotCount==250 && f.OnLine==256 && f.outFlavor==0 && f.DepotKinds==1 && f.Valid(),"Zwolnione miejsce od razu się zapełnia");
        g.TakePacks();
        f.hand=default;
        Run(20);
        check(f.OnLine==236 && f.DepotCount==236 && f.outFlavor==0 && f.outCount>230 && f.DepotKinds==2 && f.DepotLot(1).flavor==1 && f.Valid(),"Nowy smak wjeżdża obok starego i nie zatrzymuje taśmy");

        // Packs of every flavour go into the tank together. Anything else waits its turn.
        f.hand=new Batch(3,90,Stage.Packed) {flavor=1};
        check(g.TakePacks()==17 && f.hand.count==20 && f.DepotCount==219 && f.Valid(),"Do zbiornika wchodzą razem paczki każdego smaku");
        f.hand=new Batch(3,90,Stage.Washed);
        check(g.PreviewPacks()==0 && g.TakePacks()==0,"Innego towaru nie da się domieszać");
        f.hand=default;
        f.outMore.Clear(); f.outCount=230; f.outGrades=230*90;
        f.outMore.Add(new Lot {stage=5,flavor=1,count=4,grades=320}); f.outMore.Add(new Lot {stage=2,flavor=0,count=2,grades=180});
        check(f.Valid() && Reload(f).DepotCount==236 && Reload(f).Valid(),"Zapis pamięta każdy rodzaj towaru");
        f.outCount=5; f.outGrades=450;
        g.TakePacks();
        check(f.hand.count==5 && (Stage)f.outStage==Stage.Salted && f.outFlavor==1 && f.outCount==4 && f.outGrades==320 && f.DepotKinds==2 && f.Valid(),"Gdy skończy się pierwszy rodzaj, z przodu staje następny");
        f.hand=default; g.TakePacks(); f.hand=default; g.TakePacks(); f.hand=default;
        check(f.DepotCount==0 && f.DepotKinds==0 && f.Valid(),"Magazyn towarów da się opróżnić do zera");
        Func<Farm,bool>[] spoiled={x => { x.outMore.Add(new Lot {stage=6,count=1,grades=90}); return true; },
            x => { x.Store(6,0,5,450); x.outMore.Add(new Lot {stage=6,count=1,grades=90}); return true; },x => { x.Store(6,0,251,251*90); return true; },
            x => { x.Store(6,0,5,450); x.outMore.Add(new Lot {stage=3,flavor=2,count=1,grades=90}); return true; },
            x => { x.Store(6,0,5,450); x.outMore.Add(new Lot {stage=3,count=0,grades=0}); return true; },x => { x.outMore=null; return true; }};
        bool rejected=true;
        for(int i=0;i<spoiled.Length;i++) { var x=Reload(f); spoiled[i](x); rejected&=!x.Valid(); }
        check(rejected,"Uszkodzony magazyn towarów nie przechodzi walidacji");

        int paid=f.cash, price=g.PriceOf(Farm.Depot);
        check(price==rules.machines[Farm.Depot].cost && g.Purchase(Farm.Depot) && f.cash==paid-price && f.DepotLimit==625,"Pierwsze powiększenie kosztuje tyle, ile w danych, i ponad dwa razy zwiększa miejsce");
        f.cash=Farm.MaxCash;
        while(g.Improve(Farm.Depot)) {}
        check(f.DepotLimit==13000 && g.Maxed(Farm.Depot) && f.Valid(),"Ostatni poziom mieści trzynaście tysięcy sztuk");
        f.Store(6,0,700,63000);
        check(f.Valid() && g.PreviewPacks()==20 && Reload(f).Valid(),"Pełny zbiornik nie zależy od wielkości magazynu");
        // A jam grows back from the slow machine.
        Reset(0,1,2);
        for(int i=0;i<2;i++) Fill(20);
        Run(40);
        check(g.Bottleneck()==0 || g.Bottleneck()==3,"Wskaźnik pokazuje maszynę, przed którą stoi kolejka");
        check(f.Queue(3)>=5 && g.LineThroughput==0,"Linia bez silnika frytkownicy nie działa sama");

        Reset();
        f.sincePrize=Farm.PrizeEvery-1;
        Fill(4);
        g.Tick(.1f);
        f=Reload(f); g=new Business(f,rules);
        int cash=f.cash;
        check(f.Prize==0 && g.PrizeValue==56 && g.CatchPrize()==56 && g.CatchPrize()==0 && f.cash==cash+56 && f.Valid(),"Rekordową bulwę z taśmy można złapać tylko raz");

        f=new Farm {plots=Goods.Bare(),hand=new Batch(5)}.Bucket();
        g=new Business(f,rules);
        f.Identify(ref f.hand);
        g.Withdraw();
        check(g.PourIn()==0 && f.grip.Present && f.hand.count==4,"Zamknięta chipsownia nie przyjmuje ziemniaków do leja");
        f.workshop=true; f.steps=6;
        check(g.PourIn()==1 && !f.grip.Present && f.hopper==1 && g.PourIn(true)==1 && g.PourIn()==3 && f.hopper==5 && f.Valid(),"Do leja trafia sztuka z dłoni, jedna z wiadra albo całe wiadro");
        f.loose.Add(new Loose {item=new Tuber {id=f.nextId++,grade=80}});
        int id=f.loose[0].item.id;
        check(g.CatchInHopper(id) && !g.CatchInHopper(id) && f.hopper==6 && f.hopperGrades==5*90+80,"Rzucony ziemniak wpada do leja raz");

        // Random hands, pauses and reloads never lose or copy a piece.
        // Grades between the values that a row can carry must not pile up in the hopper.
        Reset(0,1,2,3,4,5);
        f.levels[Farm.Tuning]=1;
        for(int n=0;n<40;n++)
        {
            f.hand=new Batch(20,99+n%2); f.Identify(ref f.hand); g.PourIn(); f.hand=default;
            for(int k=0;k<40;k++) g.Tick(.05f);
            f.outCount=f.outGrades=0;
            if(f.hopperGrades>100*f.hopper || !f.Valid()) throw new Exception("Jakość w leju w kroku "+n);
        }
        Reset(0,1,2,3,4,5);
        f.outCount=250; f.outGrades=250*90; Fill(20);
        for(int k=0;k<400;k++) g.Tick(.1f);
        check(f.OutBlocked && g.Bottleneck()==-1 && f.OnLine==270,"Pełna skrzynia na towary zatrzymuje taśmę i nie obwinia pakowarki");

        var random=new Random(11);
        Reset(0,2,5,Farm.Triple);
        f.levels[Farm.Tuning]=1;
        int poured=0, sold=0;
        for(int n=0;n<20000;n++)
        {
            g.Tick((float)random.NextDouble()*.12f);
            if(n%150==0 && f.hand.Empty) { f.hand=new Batch(random.Next(1,21),random.Next(60,101)); f.Identify(ref f.hand); poured+=f.hand.count; }
            if(n%9==0) { g.PourIn(random.Next(3)==0); g.Turn(random.Next(6),random.Next(1,5)); }
            if(n%2000==0) sold+=Clear(f);
            if(n%311==0) { f=Reload(f); if(!f.Upgrade()) throw new Exception("Odczyt "+n); g=new Business(f,rules); }
            int total=f.hand.count+f.OnLine+sold;
            if(total!=poured || !f.Valid()) throw new Exception("Bilans taśmy w kroku "+n);
        }
        check(sold>200,"20 000 losowych ruchów przy taśmie bez utraty i powielenia sztuk");
    }
    // Every machine is upgraded by itself, the slowest one sets the pace, and sets speed everything up.
    static void Machines(Rules rules,Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,cash=Farm.MaxCash}.Bucket();
        var g=new Business(f,rules);
        check(g.Slowest==-1 && g.SteadyLine==0,"Bez silników nie ma najwolniejszej maszyny");
        for(int i=0;i<Farm.Machines;i++) g.Purchase(i);
        bool told=true, slower=false;
        while(f.LowestMachine<Farm.MachineLevels)
        {
            f.cash=Farm.MaxCash;
            int slow=g.Slowest;
            float had=g.SteadyLine, promised=g.SteadyAfter(slow);
            told&=slow>=0 && g.Steady(slow)<=had*1.001f && g.Improve(slow) && Near(g.SteadyLine,promised,.01f) && promised>=had && f.Valid();
            slower|=promised<=had;
        }
        check(told && f.Sets==Farm.SetLevels.Length && Near(f.LineRate,1+Farm.SetBonus*3) && !g.Improve(0),"Ulepszenie najwolniejszej maszyny daje dokładnie tyle, ile zapowiada, a trzy komplety przyspieszają halę");
        float all=g.SteadyLine;
        f.extra[3]=0;
        check(g.Slowest==3 && f.Sets==0 && g.SteadyLine<all*.3f && f.Valid(),"Jedna słaba maszyna hamuje całą halę");
    }
    static int Clear(Farm f)
    {
        int n=f.DepotCount;
        f.Clear();
        return n;
    }

    static void Cranking(Action<bool,string> check)
    {
        const float dt=.02f;
        var c=new Crank();
        int Turns(float seconds,bool held) { int n=0; for(float t=0;t<seconds;t+=dt) n+=c.Step(dt,held); return n; }
        check(c.Step(dt,false)==0 && !c.running && Turns(.32f,true)==1 && c.running,"Korba rusza od razu po naciśnięciu");
        int slow=Turns(1.4f,true);
        Turns(3,true);
        int fast=Turns(1.4f,true);
        check(slow>=1 && slow<=3 && fast>=5 && c.speed==1,"Trzymana korba kręci się coraz szybciej");
        check(Turns(1,false)==0 && !c.running && c.speed==0,"Puszczona korba zatrzymuje się i traci rozpęd");
        Turns(4.5f,true);
        Turns(.1f,false);
        check(c.speed>.7f && Turns(.6f,true)>=2,"Krótka przerwa nie zabiera całego rozpędu");
        c.Stop();
        check(!c.running && c.phase==0 && c.speed==0 && c.Step(float.NaN,true)==0 && c.Step(-1,true)==0,"Odejście od maszyny zatrzymuje korbę");
    }
}
