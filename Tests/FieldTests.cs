using Potato;
using System;
using System.Linq;
using System.Text.Json;

// The huge fields of 0.18.0: their own levels, picking by quarters and strips, the tractor and the new save.
static class FieldTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);

    public static void Run(Rules rules,Action<bool,string> check)
    {
        Levels(rules,check);
        Quarters(rules,check);
        Gears(rules,check);
        Chests(rules,check);
        OldSave(rules,check);
    }

    static void Levels(Rules rules,Action<bool,string> check)
    {
        var f=new Farm {land=48}; var g=new Business(f,rules);
        int crop=f.FieldCrop(0,0), price=g.FieldPrice(0);
        f.cash=price-1;
        check(!g.RaiseField(0) && !g.RaiseField(-1) && !g.RaiseField(2) && f.fieldLevels.All(n => n==0),"Poziom pola wymaga kupionego pola i pieniędzy");
        f.cash=price;
        check(g.RaiseField(0) && f.cash==0 && f.fieldLevels[0]==1 && f.fieldLevels[1]==0 && f.CropSize(0)==21 && f.CropSize(24)==14 && f.FieldCrop(0,1)*2==crop*3,"Poziom daje polu połowę plonu więcej i nie rusza innych pól");
        bool rising=true;
        while(!g.FieldMaxed(0)) { int next=g.FieldPrice(0); rising&=next>price; f.cash=price=next; if(!g.RaiseField(0)) break; }
        f.cash=Farm.MaxCash;
        check(rising && f.fieldLevels[0]==Farm.FieldLevels && !g.RaiseField(0) && f.FieldCrop(0,Farm.FieldLevels)*2==crop*7 && Restore(f).Valid(),"Pięć coraz droższych poziomów, na końcu trzy i pół razy więcej ziemniaków");
        check(g.CheapestField==1 && g.BestField==1,"Plan wskazuje pole, które ma jeszcze coś do kupienia");
        for(int i=0;i<Farm.FieldLevels;i++) { f.cash=Farm.MaxCash; g.RaiseField(1); }
        check(g.CheapestField==-1 && g.BestField==-1,"Gdy wszystko kupione, plan nie wskazuje żadnego pola");
    }

    static void Quarters(Rules rules,Action<bool,string> check)
    {
        var f=new Farm {cash=100}; f.owns[Farm.Pail]=true; var g=new Business(f,rules);
        int crop=f.CropSize(0), quarter=g.QuarterLeft(0,2), got=0;
        while(g.QuarterLeft(0,2)>0 && got<99) got+=g.Gather(0,1,2);
        check(quarter>=crop/4 && got>=crop/4 && got<=crop/4+1 && f.plots[0].cut==1<<2 && f.Valid() && Restore(f).plots[0].cut==1<<2,"Zebrana ćwiartka jest pusta, a reszta kawałka pola stoi dalej");
        for(int q=0;q<Farm.Quarters;q++) for(int n=0;n<99 && g.QuarterLeft(0,q)>0;n++) got+=g.Gather(0,1,q);
        check(got==crop && f.hand.count==crop && f.plots[0].soil==Soil.Empty && f.plots[0].cut==0 && f.Valid(),"Cztery ćwiartki to cały kawałek pola, bez jednego ziemniaka mniej");
        bool inside=true;
        for(int q=0;q<Farm.Quarters;q++) inside&=FieldLayout.At(FieldLayout.QuarterX(40,q),FieldLayout.QuarterZ(40,q),0,2)==40;
        check(inside && FieldLayout.At(LaneLayout.X,-30,0,Farm.Rows)==-1,"Każda ćwiartka leży na swoim kawałku pola, a droga nie jest polem");
    }

    static void Gears(Rules rules,Action<bool,string> check)
    {
        var strips=Enumerable.Range(0,rules.machines[Farm.Pail].max+1).Select(Farm.StripAt).ToArray();
        check(strips.Zip(strips.Skip(1)).All(p => p.Second>=p.First) && strips[^1]>=6*strips[0],"Z lepszym sprzętem gracz zbiera coraz szerszy pas");
        var f=new Farm(); f.owns[Farm.Pail]=true; f.extra[Farm.Pail]=Farm.TractorGear-2;
        f.riding=true;
        check(!f.HasTractor && f.Gear==Gear.Vacuum,"Bez zakupu nie ma na czym jechać");
        f.extra[Farm.Pail]++;
        float ride=f.StripWidth;
        check(f.HasTractor && f.Gear==Gear.Tractor && typeof(Farm).GetField("riding").IsNotSerialized,"Na traktor się wsiada, a po wczytaniu gry stoi obok");
        f.riding=false;
        check(f.StripWidth<ride && f.Valid(),"Pieszo dalej działa odkurzacz");
    }

    static void Chests(Rules rules,Action<bool,string> check)
    {
        var f=new Farm {workshop=true,steps=6,land=Farm.MaxBeds};
        f.owns[Farm.Silo]=true; f.extra[Farm.Silo]=rules.machines[Farm.Silo].max-1;
        check(f.CellarLimit==40000 && Enumerable.Range(0,8).All(i => Farm.CellarAt(i+1)>Farm.CellarAt(i)),"Skrzynia na plony rośnie aż do czterdziestu tysięcy");
        f.rawStock=new Batch(f.CellarLimit,97);
        var g=new Business(f,rules);
        f.owns[Farm.Pail]=true;
        int got=g.FromCellar();
        check(got==20 && f.rawStock.sum==(40000-20)*97 && f.hand.sum==20*97 && f.Valid() && Restore(f).Valid(),"Pełna skrzynia przechodzi przez zapis, a jakość liczy się co do jednego ziemniaka");
        string text=JsonSerializer.Serialize(f,Options);
        check(text.Length<200000,"Zapis z pełną skrzynią jest mały");
    }

    static void OldSave(Rules rules,Action<bool,string> check)
    {
        // 0.17.0: small fields of six patches, numbered potatoes and up to twelve fields.
        var old=new Farm {plots=Array.ConvertAll(new int[72],_ => new Plot {soil=Soil.Ripe,growth=1}),version=26,workshop=true,steps=6,land=48,cash=4000,mission=40,playerX=10,playerZ=-12};
        old.owns[Farm.Pail]=old.owns[Farm.Silo]=old.owns[Farm.Lane]=true;
        old.extra[Farm.Pail]=3; old.extra[Farm.Lane]=5;
        old.baskets=new int[12]; old.basketGrades=new int[12]; old.baskets[3]=25; old.basketGrades[3]=2500;
        old.rawStock=old.Numbered(150,90); old.hand=old.Numbered(12,100); old.workerLoad=old.Numbered(9,80);
        old.loose.Add(new Loose {item=new Tuber {id=old.nextId++,grade=90},y=.2f,z=-20});
        var doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        doc.Remove("fieldLevels");
        var f=doc.Deserialize<Farm>(Options);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.version==Farm.SaveVersion && f.Fields==8 && f.baskets.Length==Farm.Rows && f.fieldLevels.Take(8).All(n => n==1) && f.fieldLevels.Skip(8).All(n => n==0),
            "Zapis 0.17.0: osiem pól zostaje, każde jest ogromne i od razu na pierwszym poziomie");
        check(f.rawStock.count==150 && f.rawStock.sum==150*90 && f.hand.count==12 && f.hand.sum==1200 && f.workerLoad.count==9 && f.cash==4000+25+1 && f.loose.Count==0,"Ziemniaki z 0.17.0 przechodzą co do sztuki, a rozsypane zamieniają się w złotówki");
        check(f.plots.Take(f.Area).All(p => p.soil==Soil.Ripe) && f.plots[6*24].golden && !f.plots[5*24].golden && FieldLayout.At(f.playerX,f.playerZ,0,f.Fields)<0,"Pola są pełne, złota ziemia zaczyna się za płotem, a gracz stoi na drodze");
        doc["rawStock"]["items"].AsArray().RemoveAt(0);
        check(!doc.Deserialize<Farm>(Options).Upgrade(),"Uszkodzona skrzynia ze starego zapisu nie przechodzi");
        doc["version"]=Farm.SaveVersion;
        check(!doc.Deserialize<Farm>(Options).Upgrade(),"Stary zapis z nowym numerem jest odrzucany");
    }
}
