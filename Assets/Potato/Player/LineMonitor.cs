using UnityEngine;

namespace Potato
{
    public sealed partial class Ranch
    {
        static readonly Color[] rowDots={Models.Hex("B66B32"),Models.Hex("E8AF59"),Models.Hex("FFE8A1"),Models.Hex("FFE39D"),
            Models.Hex("FFB52D"),Models.Hex("FFD772"),Models.Hex("D8452F")};
        // The line on the plan under Tab: a live picture of the belt with its machines.
        void BeltPlan(float x,float y,float w)
        {
            const float first=74;
            float span=(w-148)/Farm.Length, belt=y+92;
            Rule(x+14,y,w-28);
            int jam=game.Bottleneck();
            // The belt between the hopper and the crate.
            Paint.Box(x+first-14,belt-9,w-2*first+28,22,line,11);
            Paint.Box(x+first-11,belt-6,w-2*first+22,16,track,8);
            for(int i=0;i<Farm.Machines;i++)
            {
                float at=x+first+Farm.Gate(i)*span;
                bool on=f.owns[i];
                if(i>=f.steps)
                {
                    // The next machine shows its price. Those behind it are only marked.
                    bool next=i==f.steps;
                    Paint.Symbol(i,at-(next?25:19),y+(next?12:22),next?50:38,new Color(1,1,1,next?.5f:.22f));
                    Text(at-44,belt+16,88,20,rules.recipes[i].station,12.5f,Fade(cream,next?.8f:.4f),true,TextAnchor.MiddleCenter);
                    if(next) Text(at-44,belt+34,88,20,Zl(game.StationCost),12.5f,yellow,true,TextAnchor.MiddleCenter);
                    continue;
                }
                if(i==jam) Paint.Box(at-46,y+7,92,142,Fade(bad,.28f),12);
                Paint.Symbol(i,at-29,y+9,58,on || f.Waiting(i)?Color.white:new Color(1,1,1,.72f));
                Paint.Box(at-2,y+69,4,14,on?good:yellow,2);
                Text(at-44,belt+16,88,20,rules.recipes[i].station+(on?"  "+f.Rank(i):""),12.5f,cream,true,TextAnchor.MiddleCenter);
                Text(at-44,belt+34,88,20,on?PerSecond(game.Throughput(i)):"korba",12.5f,on?good:muted,true,TextAnchor.MiddleCenter);
            }
            foreach(var row in f.line)
            {
                float at=x+first+row.at*span;
                var color=row.stage==Stage.Packed?Models.Hex(rules.flavors[row.flavor].color):rowDots[(int)row.stage];
                Paint.Box(at-5,belt-7,10,18,line,5);
                Paint.Box(at-3.5f,belt-5.5f,7,15,color,4);
                if(row.prize) Symbol(Icon.Star,at-13,belt-30,26);
            }
            Symbol(Icon.Raw,x+10,y+32,44);
            Text(x+4,belt+16,64,20,"Lej",12.5f,cream,true,TextAnchor.MiddleCenter);
            Text(x+4,belt+34,64,20,f.hopper+" / "+f.HopperLimit,12.5f,f.hopper==0?bad:muted,true,TextAnchor.MiddleCenter);
            Symbol(Icon.Raw+(int)f.Made,x+w-54,y+32,44);
            Text(x+w-66,belt+16,62,20,"Towar",12.5f,cream,true,TextAnchor.MiddleCenter);
            Text(x+w-66,belt+34,62,20,f.DepotCount+" / "+f.DepotLimit,12.5f,f.DepotCount>=f.DepotLimit?bad:muted,true,TextAnchor.MiddleCenter);

            Symbol(Icon.Rise,x+14,y+152,28);
            Text(x+48,y+151,60,30,"Rozpęd",15,cream,true);
            Bar(x+112,y+159,170,14,f.momentum,f.momentum>=1?good:yellow);
            Text(x+290,y+151,56,30,"+"+Mathf.RoundToInt(30*f.momentum)+"%",15,f.momentum>0?good:muted,true);
            Symbol(Icon.Goal,x+366,y+152,28);
            Text(x+400,y+151,w-416,30,LineAdvice(),15,yellow,true);
        }
        // One sentence about what holds the line back.
        string LineAdvice()
        {
            if(!f.workshop) return "Garaż z myjką otworzysz za "+Zl(rules.workshop);
            if(f.transferQueue.Length>0) return "Zwolnij skrzynię na regale dla starych zapasów";
            if(f.OutBlocked) return f.autoPack?"Regał pełny. Wyślij towar.":f.DriverTakes(Farm.Goods.Products)?"Kierowca zabierze towar po powrocie":"Zabierz towar, bo taśma stoi";
            int jam=game.Bottleneck();
            if(jam>=0) return f.owns[jam]?"Najwolniejszy: "+rules.machines[jam].label.ToLower():"Zakręć: "+rules.recipes[jam].station.ToLower();
            if(f.OnLine==f.DepotCount) return f.rawStock.Empty?"Brakuje ziemniaków":"Wsyp ziemniaki do leja";
            if(f.GoodsCollected && f.owns[5] && !f.autoPack) return "Włącz odkładanie na regał";
            if(f.CellarCount>=f.CellarLimit) return "Magazyn pełny. Linia jest za wolna na te pola.";
            if(f.owns[Farm.Intake] && !f.autoIntake) return "Podajnik do leja jest wyłączony";
            if(f.hopper==0) return "Lej jest pusty. Dosyp ziemniaków.";
            return "Taśma pracuje równo";
        }
    }
}
