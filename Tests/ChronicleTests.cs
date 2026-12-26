using Potato;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

// Grandpa's keepsakes, his cellar at the end of the game, achievements and numbers of all farms.
static class ChronicleTests
{
    static readonly JsonSerializerOptions Options=new() { IncludeFields=true, IgnoreReadOnlyProperties=true };
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);

    public static void Run(Rules rules,Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare()}.Bucket();
        var b=new Business(f,rules);
        double plain=f.PriceFactor;
        check(b.EarnedKeepsake()==-1 && b.NewFeat()==-1 && !b.CanOpenVault,"Na początku kronika jest pusta");
        check(b.PickKeepsake(3) && !b.PickKeepsake(3) && f.Has(3) && Math.Abs(f.PriceFactor-plain*1.02)<1e-9,"Znaleziona pamiątka podnosi ceny o dwa procent");
        int earned=Enumerable.Range(0,Keepsakes.Count).First(i => !Keepsakes.At(i).Hidden);
        check(!b.PickKeepsake(earned) && !b.PickKeepsake(-1) && !b.PickKeepsake(Keepsakes.Count) && f.KeepsakeCount==1,"Pamiątki z wyzwań nie da się podnieść z ziemi");

        // Every challenge gives its own keepsake exactly once.
        f.land=Farm.MaxBeds; f.workshop=true; f.steps=6; f.records=3; f.contractsDone=10; f.sold=1000;
        var got=new List<int>();
        for(int i=0;i<10;i++) { int k=b.EarnedKeepsake(); if(k>=0) got.Add(k); }
        check(got.Count==4 && got.Distinct().Count()==4 && got.All(k => !Keepsakes.At(k).Hidden),"Cztery wyzwania dają cztery pamiątki");
        check(!b.OpenVault(),"Piwnica czeka na komplet");
        for(int i=0;i<Keepsakes.Count;i++) b.PickKeepsake(i);
        double before=f.PriceFactor;
        check(f.KeepsakeCount==12 && b.OpenVault() && !b.OpenVault() && f.PriceFactor>before && Restore(f).Valid(),"Komplet otwiera piwnicę jeden raz");

        // Achievements are given once and survive a save.
        var feats=new List<int>();
        for(int i=0;i<60;i++) { int n=b.NewFeat(); if(n>=0) feats.Add(n); }
        check(feats.Count>4 && feats.Distinct().Count()==feats.Count && f.FeatCount==feats.Count && new Business(Restore(f),rules).NewFeat()==-1,
            "Osiągnięcie przychodzi raz, także po wczytaniu");

        // A farm for a golden potato keeps the chronicle and adds up the numbers.
        f.earned=1e9; f.harvested=700; f.trips=5;
        var next=f.Successor();
        check(next.KeepsakeCount==12 && next.vault && next.feats==f.feats && next.harvested==0 && next.land<f.land && next.Valid(),"Nowa farma zachowuje pamiątki i osiągnięcia");
        next.harvested=50;
        check(next.Total(Stat.Grown)==750 && next.Total(Stat.Packs)==1000 && next.Total(Stat.Trips)==5 && next.Total(Stat.Beds)==next.Fields,
            "Statystyki sumują wszystkie farmy");
        check(new Business(next,rules).NewFeat()>=0,"Druga farma zalicza osiągnięcie za złotego ziemniaka");

        // The counters grow with the work of the player.
        f=new Farm {plots=Goods.Bare(),cash=1000}.Bucket();
        b=new Business(f,rules);
        f.plots[0]=new Plot {soil=Soil.Ripe,growth=1};
        b.Dig(0);
        check(f.harvested>0 && f.Total(Stat.Grown)==f.harvested && b.NewFeat()==0,"Zbiór liczy ziemniaki do kroniki");

        // A save from 0.6.0 had no chronicle. Known sales give the harvest a sensible start.
        var node=JsonNode.Parse(JsonSerializer.Serialize(new Farm {plots=Goods.Bare(),land=48,cash=500,workshop=true,steps=6,mission=33,goodsSold=60,rawSold=300,sold=40}.Bucket(),Options)).AsObject();
        node["version"]=14;
        foreach(string list in new[]{"owns","extra","disabled"}) while(node[list].AsArray().Count>70) node[list].AsArray().RemoveAt(70);
        foreach(string added in new[]{"harvested","records","trips","feats","past","keepsakes","vault"}) node.Remove(added);
        var old=node.Deserialize<Farm>(Options);
        check(old.Upgrade() && old.Valid() && old.harvested==400 && old.KeepsakeCount==0 && old.past.All(n => n==0),"Zapis z wersji 0.6.0 zaczyna kronikę od znanych liczb");

        // Values that the game can never write are refused.
        bool Refused(Action<Farm> spoil) { var g=new Farm {plots=Goods.Bare()}.Bucket(); spoil(g); return !g.Valid(); }
        check(Refused(g => g.keepsakes=1<<Keepsakes.Count) && Refused(g => g.vault=true) && Refused(g => g.feats=-1) && Refused(g => g.feats=1<<Feats.Count) &&
            Refused(g => g.past=null) && Refused(g => g.past[2]=-1) && Refused(g => g.past[2]=double.NaN) && Refused(g => g.trips=-1),"Uszkodzona kronika nie przechodzi kontroli");
        check(Enumerable.Range(0,Feats.Count).Select(i => Feats.At(i).name).Distinct().Count()==Feats.Count &&
            Enumerable.Range(0,Keepsakes.Count).All(i => Keepsakes.At(i).riddle.Length>10 && Keepsakes.At(i).note.Length>10),"Każda pamiątka ma zagadkę i opis");
    }
}
