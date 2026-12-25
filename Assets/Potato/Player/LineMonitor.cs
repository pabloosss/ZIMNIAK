using UnityEngine;

namespace Potato
{
    public sealed partial class Ranch
    {
        static readonly Color[] rowDots={Models.Hex("B66B32"),Models.Hex("E8AF59"),Models.Hex("FFE8A1"),Models.Hex("FFE39D"),
            Models.Hex("FFB52D"),Models.Hex("FFD772"),Models.Hex("D8452F")};
        // The whole line on one plan: a live picture of the belt with its machines.
        void LineMonitor()
        {
            const float x=20, y=18, w=660, first=74, span=(w-148)/Farm.Length;
            bool extended=f.owns[Farm.Drone] || f.owns[Farm.Digger] || f.owns[Farm.Kiosk] || f.owns[Farm.Surplus];
            Card(x,y,w,extended?328:284,dark);
            Text(x+17,y+7,260,30,"Linia chipsów",20,yellow,true);
            if(!f.workshop)
            {
                Text(x+17,y+44,w-34,34,LineAdvice(),17,cream,true);
                return;
            }
            float speed=game.LineThroughput;
            Text(x+w-317,y+7,300,30,speed>0?"do "+PerSecond(speed):"kręcisz korbami",18,speed>0?good:muted,true,TextAnchor.MiddleRight);
            int jam=game.Bottleneck();
            float belt=y+124;
            // The belt between the hopper and the crate.
            Paint.Box(x+first-14,belt-9,w-2*first+28,22,line,11);
            Paint.Box(x+first-11,belt-6,w-2*first+22,16,track,8);
            for(int i=0;i<Farm.Machines;i++)
            {
                float at=x+first+Farm.Gate(i)*span;
                bool on=f.owns[i];
                if(i==jam) Paint.Box(at-37,y+42,74,142,Fade(bad,.28f),12);
                Paint.Symbol(i,at-27,y+48,54,on || f.Waiting(i)?Color.white:new Color(1,1,1,.72f));
                Paint.Box(at-2,y+101,4,14,on?good:yellow,2);
                Text(at-38,belt+16,76,20,rules.recipes[i].station,12.5f,cream,true,TextAnchor.MiddleCenter);
                Text(at-38,belt+34,76,20,on?PerSecond(game.Throughput(i)):"korba",12.5f,on?good:muted,true,TextAnchor.MiddleCenter);
            }
            foreach(var row in f.line)
            {
                float at=x+first+row.at*span;
                var color=row.stage==Stage.Packed?Models.Hex(rules.flavors[row.flavor].color):rowDots[(int)row.stage];
                Paint.Box(at-5,belt-7,10,18,line,5);
                Paint.Box(at-3.5f,belt-5.5f,7,15,color,4);
                if(row.prize) Symbol(Icon.Star,at-13,belt-30,26);
            }
            Symbol(Icon.Raw,x+10,y+64,44);
            Text(x+4,belt+16,64,20,"Lej",12.5f,cream,true,TextAnchor.MiddleCenter);
            Text(x+4,belt+34,64,20,f.hopper+" / "+f.HopperLimit,12.5f,f.hopper==0?bad:muted,true,TextAnchor.MiddleCenter);
            Symbol(Icon.Packed,x+w-54,y+64,44);
            Text(x+w-66,belt+16,62,20,"Paczki",12.5f,cream,true,TextAnchor.MiddleCenter);
            Text(x+w-66,belt+34,62,20,f.outCount+" / "+Farm.Capacity,12.5f,f.outCount==Farm.Capacity?bad:muted,true,TextAnchor.MiddleCenter);

            Paint.Box(x+14,y+190,w-28,2,new Color(1,.88f,.66f,.22f),1);
            Symbol(Icon.Rise,x+14,y+198,30);
            Text(x+50,y+198,70,30,"Rozpęd",16,cream,true);
            Bar(x+124,y+206,186,15,f.momentum,f.momentum>=1?good:yellow);
            Text(x+316,y+198,60,30,"+"+Mathf.RoundToInt(30*f.momentum)+"%",16,f.momentum>0?good:muted,true);
            Text(x+384,y+198,w-400,30,"rośnie, gdy paczki spadają bez przerwy",13.5f,muted,true);
            int quote=game.DispatchQuote(out int count);
            Symbol(Icon.Goal,x+14,y+236,28);
            Text(x+50,y+234,360,32,LineAdvice(),15,yellow,true);
            Text(x+420,y+234,w-436,32,"Magazyn "+f.rawStock.count+"   •   Regał "+count+"   +"+Zl(quote),14,muted,true,TextAnchor.MiddleRight);
            if(!extended) return;
            Paint.Box(x+14,y+274,w-28,2,new Color(1,.88f,.66f,.22f),1);
            void Device(int n,int id,string name,bool running)
            {
                bool owned=f.owns[id], active=f.Active(id);
                float left=x+14+n*160, top=y+284;
                Paint.Symbol(id,left,top,32,owned?Color.white:new Color(1,1,1,.35f));
                Text(left+38,top-1,118,18,name,14,owned?cream:muted,true);
                Text(left+38,top+15,118,17,!owned?"brak":!active?"pauza":running?"pracuje":"czeka",13,active && running?good:muted,true);
            }
            Device(0,Farm.Digger,"Kopaczka",game.diggingBed>=0);
            Device(1,Farm.Drone,f.Collectors>1?"Drony × "+f.Collectors:"Dron",System.Array.Exists(f.droneTargets,id=>id>0));
            Device(2,Farm.Surplus,"Skup",f.surplusTimer>0);
            Device(3,Farm.Kiosk,"Automat",f.kioskTimer>0);
        }
        // One sentence about what holds the line back.
        string LineAdvice()
        {
            if(!f.workshop) return "Chipsownię otworzysz za "+Zl(rules.workshop);
            if(f.transferQueue.Length>0) return "Zwolnij skrzynię na regale dla starych zapasów";
            if(f.OutBlocked) return f.autoPack?"Regał pełny. Wyślij paczki.":f.DriverTakes(Farm.Goods.Packs)?"Kierowca zabierze paczki po powrocie":"Zabierz paczki, bo taśma stoi";
            int jam=game.Bottleneck();
            if(jam>=0) return f.owns[jam]?"Najwolniejszy: "+rules.machines[jam].label.ToLower():"Zakręć: "+rules.recipes[jam].station.ToLower();
            if(f.OnLine==f.outCount) return f.rawStock.Empty?"Brakuje ziemniaków":"Wsyp ziemniaki do leja";
            if(f.PacksCollected && f.owns[5] && !f.autoPack) return "Włącz odkładanie paczek na regał";
            if(f.CellarCount>=f.CellarLimit) return "Magazyn pełny. Linia jest za wolna na te pola.";
            if(f.owns[Farm.Intake] && !f.autoIntake) return "Podajnik do leja jest wyłączony";
            if(f.hopper==0) return "Lej jest pusty. Dosyp ziemniaków.";
            return "Taśma pracuje równo";
        }
    }
}
