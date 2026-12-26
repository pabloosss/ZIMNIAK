using Potato;
using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

// The belt above the lane: baskets by the fields, parcels on their way and the store at the end.
static class LaneTests
{
    static readonly JsonSerializerOptions Options=new() { IncludeFields=true, IgnoreReadOnlyProperties=true };
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);

    public static void Run(Rules rules,Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare(),land=48,cash=100000,workshop=true,steps=6}.Bucket();
        var b=new Business(f,rules);
        f.hand=new Batch(12,90);
        check(b.LoadBasket(0)==0 && f.hand.count==12 && f.Linked==0 && b.Purchase(Farm.Lane) && f.Linked==2,"Pierwszy zakup taśmy podłącza dwa pola");
        check(!b.Improve(Farm.Lane) && b.MissingRequirement(Farm.Lane)=="Pole 3" && b.LoadBasket(2)==0,"Następny poziom czeka na następne pole");

        check(b.LoadBasket(1)==12 && f.hand.Empty && f.baskets[1]==12 && b.LoadBasket(1)==0 && f.Valid(),"Całe wiadro trafia do kosza przy polu");
        b.Tick(.02f);
        check(f.parcels.Count==1 && f.parcels[0].count==12 && f.baskets[1]==0 && f.InTransit==12,"Kosz wysyła porcję");
        float seconds=0;
        bool valid=true, saved=true;
        while(f.CellarCount<12 && seconds<60) { b.Tick(.02f); seconds+=.02f; valid&=f.Valid() && f.InTransit+f.CellarCount==12; }
        float walk=LaneLayout.Length(1)/Farm.LaneSpeed;
        check(valid && f.CellarCount==12 && f.rawStock.quality==90 && f.InTransit==0 && seconds>walk && seconds<walk+1.5f,"Plon dojeżdża do magazynu bez strat i bez zmiany jakości");

        // Mixed grades survive the trip as a sum, so the average cannot drift.
        f.hand=new Batch(7,81); b.LoadBasket(0);
        f.hand=new Batch(6,100); b.LoadBasket(0);
        int grades=f.basketGrades[0], before=f.rawStock.sum;
        for(int i=0;i<1500;i++) { b.Tick(.02f); if(i%50==0) saved&=Restore(f).Valid(); }
        check(saved && f.InTransit==0 && f.rawStock.sum-before==grades && f.rawStock.count==25,"Różna jakość przechodzi przez taśmę co do punktu");

        // A full store does not stop the belt: whatever finds no room is sold.
        f.hand=new Batch(20,90); b.LoadBasket(1);
        var filler=new Batch(f.CellarLimit-3,90);
        f.rawStock=default;
        f.rawStock=filler;
        int cash=f.cash, soldBefore=f.rawSold;
        for(int i=0;i<2000;i++) { b.Tick(.02f); valid&=f.Valid(); }
        check(valid && f.InTransit==0 && f.CellarCount==f.CellarLimit && f.rawSold-soldBefore==17 && f.cash>=cash+17,"Przy pełnej skrzyni taśma oddaje nadmiar do skupu");

        // Several fields at once keep their distance on the shared part.
        f=new Farm {plots=Goods.Bare(),land=Farm.MaxBeds,cash=2000000000,workshop=true,steps=6}.Bucket();
        b=new Business(f,rules);
        b.Purchase(Farm.Lane);
        while((f.cash=Farm.MaxCash)>0 && b.Improve(Farm.Lane)) {}
        check(f.Linked==Farm.Rows && b.Maxed(Farm.Lane),"Dziewiętnaście poziomów podłącza wszystkie pola");
        b.Improve(Farm.Silo); b.Purchase(Farm.Silo); while((f.cash=Farm.MaxCash)>0 && b.Improve(Farm.Silo)) {}
        bool apart=true;
        for(int i=0;i<Farm.Rows;i++) { f.hand=new Batch(20,90); b.LoadBasket(i); f.hand=new Batch(20,90); b.LoadBasket(i); }
        for(int i=0;i<4000;i++)
        {
            b.Tick(.02f);
            var at=f.parcels.Select(p=>p.left).OrderBy(n=>n).ToArray();
            for(int n=1;n<at.Length;n++) apart&=at[n]-at[n-1]>Farm.LaneGap-.06f || at[n-1]==0;
        }
        check(apart && f.CellarCount==40*Farm.Rows && f.InTransit==0 && f.Valid(),"Porcje z dwudziestu pól nie wpadają na siebie");

        // Heavy traffic from the far fields must not lock the near baskets out.
        f=new Farm {plots=Goods.Bare(),land=Farm.MaxBeds,cash=2000000000,workshop=true,steps=6}.Bucket();
        b=new Business(f,rules);
        b.Purchase(Farm.Lane);
        while((f.cash=Farm.MaxCash)>0 && b.Improve(Farm.Lane)) {}
        int poured=0, worst=0;
        valid=true;
        for(int i=0;i<12000;i++)
        {
            if(i%50==0) for(int n=0;n<Farm.Rows;n++) { f.hand=new Batch(8,90); poured+=b.LoadBasket(n); f.hand=default; }
            b.Tick(.02f);
            if(i>2000) worst=Math.Max(worst,f.baskets.Max());
            if(i%100==0) valid&=f.Valid();
        }
        check(valid && poured==240*Farm.Rows*8 && worst<Farm.BasketLimit/2,"Ciężki ruch z dwudziestu pól nie zapycha żadnego kosza");

        // Maja, the gardener and the drones use the closest basket.
        f=new Farm {plots=Goods.Bare(),land=48,cash=100000,workshop=true,steps=6}.Bucket();
        b=new Business(f,rules);
        b.Purchase(Farm.Lane); b.Purchase(Farm.Worker);
        foreach(var p in f.plots.Take(48)) p.soil=Soil.Growing;
        f.plots[31].soil=Soil.Ripe;
        check(b.WorkerTarget()==31 && b.WorkerAction(31) && BarrowTests.Unloads(b,Farm.BasketJob+1) &&
            f.baskets[1]==14 && f.workerLoad.Empty && f.xp==1 && f.Valid(),"Maja wsypuje plon do kosza przy polu");
        f.workerPaused=true;
        b.Purchase(Farm.Olek);
        f.plots[4].soil=Soil.Ripe;
        for(int i=0;i<8000 && f.baskets[0]==0;i++) b.TickStaff(.05f,-1);
        check(f.baskets[0]>=14 && f.staffLoad.Sum()==0 && f.Valid(),"Olek też korzysta z kosza");
        b.Purchase(Farm.Drone);
        int Flights(bool lane)
        {
            var g=new Farm {plots=Goods.Bare(),land=48,cash=100000,workshop=true,steps=6,workerPaused=true}.Bucket();
            var c=new Business(g,rules);
            if(lane) c.Purchase(Farm.Lane);
            c.Purchase(Farm.Drone);
            for(int i=0;i<4;i++) g.loose.Add(new Loose {item=new Tuber {id=g.nextId++,grade=90},x=FieldLayout.X(8)+.1f*i,y=.2f,z=FieldLayout.Z(8)});
            int ticks=0;
            while(g.CellarCount+g.InTransit<4 && ticks<2000) { c.TickAgriculture(.05f,-1); ticks++; }
            check(g.Valid() && (lane?g.InTransit:g.CellarCount)==4,lane?"Dron zrzuca plon do kosza":"Bez taśmy dron leci do magazynu");
            return ticks;
        }
        check(Flights(true)<Flights(false),"Z koszem przy polu dron zbiera szybciej");

        // A pause keeps everything in place.
        f.hand=new Batch(8,90); b.LoadBasket(0);
        b.Tick(.02f);
        int left=f.InTransit;
        f.disabled[Farm.Lane]=true;
        for(int i=0;i<500;i++) b.Tick(.02f);
        check(f.InTransit==left && f.CellarCount==0 && !f.OnLane(0) && f.Valid() && Restore(f).Valid(),"Wyłączona taśma stoi razem z ładunkiem");

        // A thrown potato counts only when it drops through the rim of a basket that is already linked.
        float x=LaneLayout.BasketX(1), z=LaneLayout.BasketZ(1), lip=LaneLayout.BasketLip;
        check(Handling.BasketCrossing(3,x-.2f,lip+.2f,z,x,lip-.1f,z)==1 && Handling.BasketCrossing(1,x-.2f,lip+.2f,z,x,lip-.1f,z)==-1 &&
            Handling.BasketCrossing(3,x,lip-.2f,z,x,lip+.1f,z)==-1 && Handling.BasketCrossing(3,x+.9f,lip+.2f,z,x+.9f,lip-.1f,z)==-1,"Rzut do kosza liczy się przez jego brzeg");

        // A save from 0.6.0 had a shorter catalog and no baskets.
        var node=JsonNode.Parse(JsonSerializer.Serialize(new Farm {plots=Goods.Bare(),land=48,cash=500,workshop=true,steps=4,mission=33,goodsSold=60}.Bucket(),Options)).AsObject();
        node["version"]=14;
        foreach(string list in new[]{"owns","extra","disabled"}) while(node[list].AsArray().Count>70) node[list].AsArray().RemoveAt(70);
        foreach(string added in new[]{"baskets","basketGrades","parcels"}) node.Remove(added);
        var old=node.Deserialize<Farm>(Options);
        check(!old.Valid() && old.Upgrade() && old.version==Farm.SaveVersion && old.steps==4 && old.owns.Length==Farm.EquipmentCount && old.Linked==0 && old.Valid(),
            "Zapis z wersji 0.6.0 otwiera się z tymi samymi maszynami");
        // Broken loads are refused.
        f.basketGrades[0]=-1;
        check(!f.Valid(),"Uszkodzony kosz nie przechodzi kontroli");
    }
}
