using Potato;
using System.Text.Json;


// Read the flat definitions from the same YAML assets as the Unity scene.
var json = new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true };
T[] Read<T>(string file, string list = "items")
{
    string text = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, file+".asset"))
        .Replace("\r","").Split("  "+list+":\n")[1];
    // One asset may hold several lists. Stop where the next one begins.
    var rows = System.Text.RegularExpressions.Regex.Split(text, "\n  \\w+:\n")[0]
        .Split("  - ", StringSplitOptions.RemoveEmptyEntries);
    return rows.Select(row =>
    {
        var fields = row.Trim().Split('\n').Select(line => line.Trim().Split(": ", 2));
        return JsonSerializer.Deserialize<T>("{"+string.Join(",", fields.Select(x => "\""+x[0]+"\":"+x[1]))+"}", json);
    }).ToArray();
}
double Setting(string name) => double.Parse(File.ReadAllLines(Path.Combine(AppContext.BaseDirectory,"Progress.asset"))
    .First(x=>x.StartsWith("  "+name+": ")).Split(": ")[1],System.Globalization.CultureInfo.InvariantCulture);
var rules = new Rules(Read<Product>("Products"), Read<Machine>("Machines"), Read<Recipe>("Recipes"),
    Read<Level>("Progress","levels"), Read<Flavor>("Progress","flavors"),
    (int)Setting("land"), Setting("landGrowth"));
int checks=0;
void Check(bool valid, string name)
{
    if (!valid) throw new Exception(name);
    Console.WriteLine($"OK {++checks}  {name}");
}
Farm f = new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=18}.Bucket();
Business b = new(f,rules);
Check(!b.Sell() && !b.Purchase(0) && !b.Sow(Farm.Patches), "Blokady startowe");
Check(b.Sow(0) && !b.Sow(0) && !b.Sow(-1) && f.cash==18-Farm.SeedPrice, "Sadzenie to jeden ruch i jedna opłata");
b.Tick(Farm.BaseGrowth*.7f);
Check(f.plots[0].soil==Soil.Growing,"Wzrost");
b.Tick(Farm.BaseGrowth*.35f);
f.time=0;
Check(!b.Sow(0) && b.Dig(0) && f.hand.Empty && f.loose.Count==Farm.BaseYield && f.plots[0].soil==Soil.Empty,"Osobne ziemniaki z całego kawałka pola");
f.loose.RemoveRange(5,9);
int original=f.loose[0].item.id;
Check(b.Pick(original,false) && f.grip.id==original && !b.Pick(original,false),"Osobny chwyt i ochrona przed duplikatem");
Check(b.Pocket() && f.hand.count==1 && !b.Pocket(),"Jedna sztuka do wiadra");
foreach(var p in f.loose.ToArray()) if(!b.Pick(p.item.id,true)) throw new Exception("Pick");
Check(f.hand.count==5 && f.hand.quality==100 && f.loose.Count==0 && f.Valid(), "Zbiór do wiadra");
// The whole way of one harvest, with every machine turned by hand.
Check(b.PourIn()==5 && f.hand.Empty && f.hopper==5 && b.Turn(0,1)==0,"Lej przyjmuje surowe ziemniaki, a korba czeka na pierwszy rząd");
int turns=0;
for(int i=0;i<4000 && f.outCount<5;i++)
{
    b.Tick(.02f);
    for(int j=0;j<Farm.Machines;j++) if(f.Waiting(j) && f.work[j]<1) turns+=b.Turn(j,1);
}
Check(f.outCount==5 && turns==18 && f.Outbox.quality==100 && f.line.Count==0 && f.produced==5 && f.Valid(),"Trzy rzędy przez sześć maszyn to osiemnaście obrotów korby");
Check(b.TakePacks()==5 && b.TakePacks()==0 && f.hand.stage==Stage.Packed && f.hand.quality==100,"Odbiór paczek ze skrzyni na końcu taśmy");
Check(b.Sell() && !b.Sell() && f.cash==44 && f.sold==5 && f.expenses==9 && f.groszy==0, "Bilans i pojedyncza sprzedaż");
f.cash=rules.machines[0].cost+7;
Check(b.Purchase(0) && !b.Purchase(0) && f.cash==7, "Zakup i blokada duplikatu");
f.cash=0;
f.hand=default;
f.hand=new Batch(4);
Check(b.Sell() && f.cash==4,"Skup ziemniaków");
f.cash=20000;
f.land=24;
for(int i=1;i<8;i++) Check(b.Purchase(i), "Zakup "+i);
Check(f.Area==24 && b.WorkerAction(b.WorkerTarget()),"Pracownik obsiewa pole");
b.Tick(230);
f.time=0;
Check(f.plots[0].soil==Soil.Ripe && b.WorkerAction(b.WorkerTarget()) && f.workerLoad.count==Farm.BaseYield,"Zraszacze i zbiór pracownika");
f.workerLoad=new Batch(4);
Check(BarrowTests.Unloads(b,Farm.WashJob) && f.xp==1 && f.hopper==4,"Maja wsypuje plon prosto do leja");
b.Tick(3.2f);
var copy=JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,json),json);
Check(copy.Valid() && copy.OnLine==4 && copy.line.Count>0 && copy.line[0].at==f.line[0].at && copy.xp==1,"Odtworzenie stanu linii");
f=copy;
b=new(f,rules);
f.hand=new Batch(20);
Check(b.PourIn()==20,"Druga partia");
for(int i=0;i<800;i++) b.Tick(.1f);
Check(f.outCount==24 && f.line.Count==0 && f.produced==29,"Cała partia mieści się w magazynie towarów");
Check(b.TakePacks()==20 && f.BonusAt(20)==18 && b.Sell(),"Odbiór paczek i premia za zamówienie");
for(int i=0;i<60;i++) b.Tick(.1f);
Check(b.TakePacks()==4 && b.Sell() && f.OnLine==0,"Drugi kurs zabiera resztę paczek");
b.Tick(Farm.Day-f.time+.1f);
Check(f.day==2 && f.income==0 && f.expenses==0 && f.todaySold==0 && f.sold==29,"Rozliczenie doby");
f.version=0;
Check(!f.Valid(),"Odrzucenie złej wersji");

f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=900}.Bucket();
b=new Business(f,rules);
b.Purchase(Farm.Worker);
f.owns[Farm.Intake]=true;
f.workerPaused=true;
Check(b.WorkerTarget()<0 && !b.WorkerAction(0),"Wstrzymanie pracy");
f.workerPaused=false;
f.plots[2].soil=Soil.Ripe;
Check(b.WorkerAction(2) && BarrowTests.Unloads(b,Farm.StoreJob) && f.CellarCount==14,"Dostawa do magazynu przy polu");
f.owns[Farm.Pail]=true; f.extra[Farm.Pail]=1;
Check(b.FromCellar()==14 && b.FromCellar()==0 && b.Sell(),"Odbiór tylko raz");
f.hand=default;
f.cash=0;
f.plots[1].soil=Soil.Ripe;
Check(b.WorkerTarget()==1 && b.Dig(1) && b.Pick(f.loose[0].item.id,true) && b.Sell(),"Samodzielny zbiór bez gotówki");
f.carrying=false;
Check(!b.Sell() && b.PourIn()==0,"Obowiązkowe wiadro");

// Exercise backpressure, interrupted transfers and resuming after serialization.
f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=30000}.Bucket();
b=new Business(f,rules);
for(int i=0;i<8;i++) b.Purchase(i);
int start=f.cash;
int harvested=0, paid=0;
for(int n=0;n<48000;n++)
{
    b.Tick(.1f);
    if(n%22==0)
    {
        int job=b.WorkerTarget();
        if(job>=0)
        {
            int crop=job<f.Area?f.CropSize(job):0;
            bool harvest=job<f.Area && f.plots[job].soil==Soil.Ripe;
            if(!b.WorkerAction(job)) throw new Exception("Worker lost target");
            if(harvest) harvested+=crop;
        }
    }
    if(n%79==0 && f.outCount>0)
    {
        if(b.TakePacks()==0) throw new Exception("Cannot collect");
        paid+=f.Quote(rules);
        if(!b.Sell()) throw new Exception("Cannot sell");
    }
    if(n%31==0 && !f.rawStock.Empty) { b.FromCellar(); b.PourIn(); b.ToCellar(); }
    if(n%557==0)
    {
        f=JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,json),json);
        b=new Business(f,rules);
    }
    if(!f.Valid() || harvested!=f.sold+f.OnLine+f.workerLoad.count+f.hand.count+f.CellarCount+f.rawSold)
        throw new Exception("Lost lot at tick "+n);
}
Check(f.sold>400 && f.xp>20 && f.cash>start && paid+2*f.rawSold>=f.cash-start,"80 minut symulacji bez utraty ani powielenia towaru");
Console.WriteLine($"Dostawy {f.xp}, sprzedane paczki {f.sold}, saldo początkowe {start} zł, końcowe {f.cash} zł.");

Farm Restore(Farm data) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(data,json),json);
f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6,version=1,crate=new Batch(4),workerLoad=new Batch(5)};
f.hand=f.Numbered(3,90,Stage.Washed);
f.owns[0]=true;
f.land=3;
f.slots=Enumerable.Range(0,6).Select(_=>new Slot()).ToArray();
f.slots[0].batch=new Batch(4);
f=Restore(f);
Check(f.Upgrade() && f.hand.items==null && f.hand.count==3 && f.hand.stage==Stage.Raw && f.hand.sum==270 && f.cash==Farm.StartCash+4 && f.slots.Length==0,"Migracja zapisu 0.1 z wiadrem, maszyną, pracownikiem i skrzynią");
int numbers=f.nextId;
Check(f.Upgrade() && f.nextId==numbers && f.hand.count==3,"Ponowny odczyt niczego nie zmienia");
f.hand.sum=301;
Check(!f.Valid(),"Odrzucenie niemożliwej jakości w zapisie");
f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24}.Bucket();
b=new Business(f,rules);
f.plots[0].soil=f.plots[1].soil=Soil.Ripe;
Check(b.Dig(0) && b.Dig(1) && f.loose.Count==28 && f.Valid(),"Dwa zbiory");
f.loose.RemoveRange(9,19);
for(int i=0;i<4;i++) f.loose[i].item.grade=90;
for(int i=0;i<5;i++) b.Pick(f.loose[0].item.id,true);
Check(f.hand.quality==92 && f.hand.count==5 && f.loose.Count==4,"Mieszanie jakości z dwóch grządek");
Check(b.Withdraw() && f.grip.grade==92 && f.hand.sum==368 && f.hand.count==4,"Wyjęcie dokładnie jednej sztuki, suma jakości zostaje");
int selected=f.grip.id;
var toss=new Loose {x=2,y=1,z=3,vx=3,vy=1,vz=4,rx=12,wy=4};
Check(b.Release(toss) && !b.Release(toss) && f.loose.Count==5,"Pojedynczy rzut");
f=Restore(f); b=new Business(f,rules);
Check(f.Valid() && b.Find(selected).vz==4 && b.Find(selected).rx==12 && b.Find(selected).wy==4,"Zapis lotu i obrotu");
Check(b.Pick(selected,true) && !b.Pick(selected,true) && f.hand.quality==92,"Wciągnięcie rzuconej sztuki z powrotem");
var capacityFarm=Restore(f);
var full=new Business(capacityFarm,rules);
capacityFarm.owns[Farm.Pail]=true;
capacityFarm.plots[0].soil=capacityFarm.plots[1].soil=Soil.Ripe; full.Dig(0); full.Dig(1); capacityFarm.loose.RemoveRange(20,capacityFarm.loose.Count-20);
while(capacityFarm.hand.count<Farm.Capacity)
    if(!full.Pick(capacityFarm.loose[0].item.id,true)) throw new Exception("Zbiornik nie przyjmuje plonu");
int spare=capacityFarm.loose[0].item.id;
Check(capacityFarm.hand.count==20 && !full.Pick(spare,true) && full.Find(spare)!=null && capacityFarm.loose.Count==5 &&
    capacityFarm.Valid(),"Pełny zbiornik zostawia 21. sztukę na ziemi");
int grab=f.loose[0].item.id;
Check(b.Pick(grab,false) && Restore(f).grip.id==grab && Restore(f).Valid(),"Zapis ziemniaka trzymanego w prawej dłoni");
f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24}.Bucket();
b=new Business(f,rules);
f.plots[0].soil=Soil.Ripe;
b.Dig(0); f.loose.RemoveRange(4,10);
foreach(var p in f.loose.ToArray()) b.Pick(p.item.id,true);
f.carrying=false;
Check(!b.Withdraw() && f.hand.count==4,"Z odłożonego wiadra nic nie wyjdzie");
f.carrying=true;
Check(b.Withdraw() && f.grip.Present && f.hand.count==3 && f.Valid(),"Wyjęcie jednej sztuki z wiadra");
f.carrying=false;
Check(!b.Pocket() && b.Pocket(true) && f.hand.count==4 && f.Valid(),"Odłożenie do wiadra po wycelowaniu");
f.carrying=true;
WarehouseTests.Run(rules,Check);
HandlingTests.Run(rules,Check);
DispatchTests.Run(rules,Check);
FlowTests.Run(rules,Check);
CellarTests.Run(rules,Check);
ToolsTests.Run(rules,Check);
FieldTests.Run(rules,Check);
EmpireTests.Run(rules,Check);
ExpansionTests.Run(rules,Check);
TradeTests.Run(rules,Check);
BundleTests.Run(rules,Check);
DriverTests.Run(rules,Check);
AgricultureTests.Run(rules,Check);
MigrationTests.Run(rules,Check);
LevelTests.Run(rules,Check);
DroneTests.Run(rules,Check);
CampaignTests.Run(rules,Check);
LineTests.Run(rules,Check);
FarmExpansionTests.Run(rules,Check);
GrowthTests.Run(rules,Check);
WorkshopTests.Run(rules,Check);
StaffTests.Run(rules,Check);
BarrowTests.Run(rules,Check);
LaneTests.Run(rules,Check);
BoostTests.Run(rules,Check);
BeltTests.Run(rules,Check);
ChronicleTests.Run(rules,Check);
StationTests.Run(rules,Check);
VacuumTests.Run(rules,Check);
LanguageTests.Run(rules,Check);
