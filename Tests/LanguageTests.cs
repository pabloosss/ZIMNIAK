using Potato;
using System;
using System.IO;
using System.Linq;

// Texts are exchanged for English just before they are drawn. Everything that the rules can show has to be on the list.
static class LanguageTests
{
    public static void Run(Rules rules,Action<bool,string> check)
    {
        var texts=Words.Read(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Texts.txt")));
        check(texts.Count>800 && texts.All(t => t.Value.Trim()!=""),"Lista tekstów bez pustych tłumaczeń");
        check(Words.L("Pole")=="Pole" && Words.Digits.NumberDecimalSeparator==",","Po polsku teksty się nie zmieniają");
        Words.Use("en",texts);
        Words.Unknown=new();
        check(Words.L("Pole ")=="Field " && Words.L("E   Otwórz      LPM   Wrzuć")=="E   Open      LMB   Throw","Odstępy zostają, a części tłumaczą się osobno");
        check(Words.L("Czegoś takiego nie ma")=="Czegoś takiego nie ma" && Words.Unknown.Remove("Czegoś takiego nie ma"),"Nieznany tekst zostaje po polsku");
        Words.Unknown.Clear();
        foreach(var m in rules.machines) { Words.L(m.label); Words.L(m.description); }
        foreach(var r in rules.recipes) { Words.L(r.station); Words.L(r.description); Words.L(r.station.ToUpperInvariant()); }
        foreach(var p in rules.products) Words.L(p.label);
        foreach(var l in rules.levels) { Words.L(l.label); Words.L(l.description); }
        foreach(var l in rules.flavors) Words.L(l.label);
        for(int i=0;i<Campaign.Count;i++) Words.L(Campaign.At(i).hint);
        foreach(string c in Campaign.Chapters) Words.L(c);
        foreach(string c in Farm.Clients) Words.L(c);
        for(int i=0;i<Feats.Count;i++) { Words.L(Feats.At(i).name); Words.L(Feats.At(i).hint); }
        for(int i=0;i<Keepsakes.Count;i++) { var k=Keepsakes.At(i); Words.L(k.name); Words.L(k.riddle); Words.L(k.note); }
        check(Words.Unknown.Count==0,"Brak tłumaczenia: "+string.Join(" | ",Words.Unknown.Take(5)));
        Words.Unknown=null;
        Words.Use("pl",null);
        check(Words.L("Pole")=="Pole","Powrót do polskiego");
    }
}
