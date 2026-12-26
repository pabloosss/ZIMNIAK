using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Potato;

// Up to five belts in the hall, the loads that grow with them and saves from the time of a single belt.
static class BeltTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Ready(int level)
    {
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,cash=Farm.MaxCash}.Bucket();
        for(int i=0;i<Farm.Machines;i++) f.owns[i]=true;
        f.levels[Farm.Tuning]=level;
        return f;
    }

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var f=Ready(4);
        var g=new Business(f,rules);
        f.owns[5]=false;
        check(!g.Purchase(Farm.Belts) && g.MissingRequirement(Farm.Belts)!="","Druga taśma czeka, aż pierwsza pracuje sama");
        f.owns[5]=true;
        int row=f.RowSize, limit=f.HopperLimit;
        bool grows=g.Purchase(Farm.Belts) && f.BeltCount==2;
        for(int n=3;n<=Farm.MaxBelts;n++) grows&=g.Improve(Farm.Belts) && f.BeltCount==n && f.RowSize==n*row && f.HopperLimit==n*limit;
        check(grows && !g.Improve(Farm.Belts) && f.Valid(),"Każda taśma dokłada tyle samo, a po piątej hala jest pełna");

        double Made(int belts)
        {
            var farm=Ready(4);
            if(belts>1) { farm.owns[Farm.Belts]=true; farm.extra[Farm.Belts]=belts-2; }
            farm.extra[Farm.Depot]=11; farm.owns[Farm.Depot]=true;
            farm.hopper=farm.HopperLimit; farm.hopperGrades=95*farm.hopper;
            var b=new Business(farm,rules);
            int before=farm.OnLine;
            for(int i=0;i<900;i++) b.Tick(.05f);
            if(!farm.Valid() || farm.OnLine!=before) return -1;
            return farm.DepotCount;
        }
        double one=Made(1), five=Made(5);
        check(one>0 && Math.Abs(five-5*one)<=5 && five>0,"Pięć taśm robi pięć razy więcej z jednego leja do jednej skrzyni i nic nie ginie");

        // A save of version 0.15: one belt, a stronger line and a full van.
        foreach(int level in new[]{0,3,9,14,18})
        {
            var old=Ready(level);
            old.cash=500;
            int had=(int)Math.Round(2*Math.Pow(1.4,level));
            old.hopper=20*had; old.hopperGrades=90*old.hopper;
            old.owns[Farm.Driver]=true; old.extra[Farm.Driver]=10;
            old.truckPacks=1150; old.truckValue=7000;
            old.version=24;
            var doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
            foreach(string name in new[]{"owns","extra","disabled"}) doc[name]=new JsonArray(doc[name].AsArray().Take(79).Select(x=>x.DeepClone()).ToArray());
            var now=doc.Deserialize<Farm>(Options);
            check(now.Upgrade() && now.Upgrade() && now.Valid() && now.RowSize*now.MachineRate(0)>=had*Farm.MotorAt(1)*(1+.05*level)*.999 && now.levels[Farm.Tuning]>=level && now.hopper==Math.Min(20*had,now.HopperLimit) && now.cash>=500 &&
                (now.TruckCount==1150 || now.cash>=7500),"Zapis 0.15 z linią "+level+" nie traci tempa, a brakujące taśmy dostaje za darmo");
        }
        {
            var old=Ready(12);
            old.owns[3]=false;
            old.version=24;
            var now=JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(old,Options),Options);
            check(now.Upgrade() && now.Valid() && now.BeltCount==1 && now.RowSize*now.MachineRate(0)>=113*Farm.MotorAt(1)*1.6,"Bez wszystkich silników tempo oddają poziomy linii");
        }

        // Version 0.16: motors without levels and a line that also sped them up.
        foreach(int level in new[]{0,4,9,18})
        {
            var old=Ready(level);
            old.owns[Farm.Belts]=true; old.extra[Farm.Belts]=1;
            old.version=25;
            double had=2*Math.Pow(1.285,level)*3*Farm.FirstMotor*(1+.05*level);
            old.hopper=(int)(20*2*Math.Pow(1.285,level)*3); old.hopperGrades=90*old.hopper;
            var now=JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(old,Options),Options);
            check(now.Upgrade() && now.Upgrade() && now.Valid() && now.BeltCount==3 && now.RowSize*now.MachineRate(0)>=had*.97 && now.LowestMachine>=1,"Zapis 0.16 z linią "+level+" nie traci tempa: "+now.LowestMachine+" poziom maszyn");
        }

        f=Ready(18);
        f.owns[Farm.Belts]=true; f.extra[Farm.Belts]=3;
        f.owns[Farm.Courier]=true;
        f.autoRate=5e7f;
        check(f.Valid(),"Bardzo bogata farma dalej się zapisuje");
        f.earned=Farm.StarIncome*999.9;
        int nine=f.StarsAvailable;
        f.earned=Farm.StarIncome*1000;
        check(nine==9 && f.StarsAvailable==10,"Dziesiąty złoty ziemniak kosztuje tysiąc razy tyle co pierwszy");
        var small=Ready(0);
        check(small.TruckAt(1)==20 && small.CargoAt(1)==3 && f.TruckAt(1)>=600 && f.CargoAt(1)>=90 && new Business(f,rules).StaffLoad>=300,"Auto, dron i sprzedawczyni biorą tym więcej, im większa hala");

        // Golden soil: twice the crop, three times with luck. A farmer has room for it.
        f=Ready(0);
        f.land=Farm.MaxBeds;
        int bed=Farm.MaxBeds-1;
        f.owns[Farm.Golden]=true;
        f.plots[bed]=new Plot {soil=Soil.Ripe,growth=1,golden=true};
        int twice=f.CropSize(bed);
        f.plots[bed].lucky=true;
        check(twice==2*f.YieldOf(Farm.Rows-1) && f.CropSize(bed)==3*f.YieldOf(Farm.Rows-1) && f.BarrowSize>=3*f.CropSize(bed) && f.Valid(),"Podwójny plon działa też na złotej ziemi, a taczka mieści trzy takie zbiory");
    }
}
