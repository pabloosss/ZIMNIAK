using UnityEngine;

namespace Potato
{
    public sealed partial class Ranch
    {
        void LineMonitor()
        {
            // Keep the crosshair and pan timer visible while inspecting the line.
            float x=20, y=18;
            bool extended=f.owns[Farm.Drone] || f.owns[Farm.Digger] || f.owns[Farm.Kiosk] || f.owns[Farm.Surplus];
            Card(x,y,352,extended?476:396,dark);
            Text(x+17,y+7,318,30,"Linia produkcyjna",18,yellow,true);
            for(int i=0;i<6;i++)
            {
                var slot=f.slots[i];
                float top=y+40+i*41;
                string status;
                float fraction=0;
                Color color=muted;
                if(!f.workshop) status="Zamknięte";
                else if(game.Reserved(i)) status="W drodze";
                else if(slot.batch.Empty) status=f.owns[i]?"Wolne":"Ręcznie";
                else if(slot.belt>0)
                {
                    status="Transport";
                    color=yellow;
                    fraction=slot.belt;
                }
                else if(slot.Ready(i))
                {
                    bool blocked=i<5?f.owns[i+1] && !f.slots[i+1].batch.Empty:
                        game.PackBlocked;
                    status=blocked?(i==5?"Regał pełny":"Czeka na odbiór"):"Gotowe";
                    color=blocked?yellow:good;
                    fraction=1;
                }
                else if(!f.owns[i])
                {
                    fraction=Mathf.Clamp01(slot.elapsed/Farm.Perfect);
                    status=f.basketRaised?"Kosz podniesiony":slot.elapsed<Farm.Perfect?"Smażenie":slot.elapsed>Farm.Burn?"Przypalone":"Wyjmij teraz";
                    color=slot.elapsed>Farm.Burn?bad:fraction>=1?good:yellow;
                }
                else
                {
                    fraction=Mathf.Clamp01(slot.elapsed/rules.machines[i].seconds);
                    status=Mathf.CeilToInt(game.SecondsLeft(i))+" s";
                    color=cream;
                }
                Symbol(slot.batch.Empty?i:(int)Icon.Raw+(int)slot.batch.stage,x+12,top+1,36);
                Text(x+55,top,160,26,rules.recipes[i].station+(slot.batch.Empty?"":"  × "+slot.batch.count),16,cream,true);
                Text(x+196,top,140,26,status,15,color,true,TextAnchor.MiddleRight);
                Bar(x+55,top+26,281,9,fraction,color);
            }
            int quote=game.DispatchQuote(out int count);
            Symbol(Icon.Raw,x+14,y+290,28);
            Text(x+48,y+290,90,28,f.rawStock.count.ToString(),16,cream,true);
            Symbol(Icon.Washed,x+98,y+290,28);
            Text(x+132,y+290,60,28,f.washedStock.count.ToString(),16,cream,true);
            Symbol(Icon.Packed,x+178,y+290,28);
            Text(x+210,y+290,40,28,count.ToString(),16,cream,true);
            Text(x+236,y+290,100,28,"+"+Zl(quote),16,yellow,true,TextAnchor.MiddleRight);
            Paint.Box(x+14,y+326,324,2,new Color(1,.88f,.66f,.22f),1);
            Symbol(Icon.Star,x+14,y+338,28);
            Text(x+48,y+332,290,40,LineAdvice(),15,muted,true);
            if(!extended) return;
            Paint.Box(x+14,y+384,324,2,new Color(1,.88f,.66f,.22f),1);
            void Device(int id,float left,float top,string name,bool running)
            {
                bool owned=f.owns[id], active=f.Active(id);
                Paint.Symbol(id,left,top,32,owned?Color.white:new Color(1,1,1,.35f));
                Text(left+38,top-1,118,18,name,14,owned?cream:muted,true);
                Text(left+38,top+15,118,17,!owned?"brak":!active?"pauza":running?"pracuje":"czeka",13,active && running?good:muted,true);
            }
            Device(Farm.Digger,x+14,y+394,"Kopaczka",game.diggingBed>=0);
            Device(Farm.Drone,x+180,y+394,f.Collectors>1?"Drony × "+f.Collectors:"Dron",System.Array.Exists(f.droneTargets,id=>id>0));
            Device(Farm.Surplus,x+14,y+434,"Skup",f.surplusTimer>0);
            Device(Farm.Kiosk,x+180,y+434,"Automat",f.kioskTimer>0);
        }
        string LineAdvice()
        {
            if(!f.workshop) return "Chipsownię otworzysz za "+Zl(rules.workshop);
            if(f.transferQueue.Length>0) return "Odblokuj skrzynię dla starych zapasów";
            if(f.Active(Farm.Digger) && f.loose.Count>=16 && !f.Active(Farm.Drone)) return "Zbierz bulwy lub uruchom drona";
            if((f.autoCourier || f.Active(Farm.Kiosk)) && f.owns[5] && !f.autoPack) return "Włącz odbiór z pakowarki";
            if(f.CellarCount>=f.CellarLimit) return "Zwolnij miejsce w magazynie";
            if(f.autoIntake && f.washedStock.count>0 && !f.owns[1]) return "Umyte bulwy czekają na obieranie";
            if(f.owns[Farm.Intake] && !f.autoIntake) return "Podajnik z magazynu wstrzymany";
            if(f.owns[Farm.Worker]) return f.workerPaused?"Maja odpoczywa na Twoje polecenie":
                f.rest>0?"Maja   •   przerwa "+Mathf.CeilToInt(f.rest)+" s":
                "Maja   •   dostawy "+f.xp;
            return "Ustawienia automatów są w sklepie";
        }
    }
}
