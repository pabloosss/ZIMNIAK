using UnityEngine;

namespace Potato
{
    public sealed partial class Ranch
    {
        void LineMonitor()
        {
            // Keep the crosshair and pan timer visible while inspecting the line.
            float x=24, y=112;
            Color ready=Models.Hex("ADFF99");
            bool extended=f.owns[Farm.Drone] || f.owns[Farm.Digger] || f.owns[Farm.Kiosk] || f.owns[Farm.Surplus];
            Fill(x,y,336,extended?472:392,dark);
            Text(x+17,y+6,302,29,"LINIA PRODUKCYJNA",14,yellow,true);
            for(int i=0;i<6;i++)
            {
                var slot=f.slots[i];
                float top=y+36+i*41;
                string status;
                float fraction=0;
                Color color=muted;
                if(game.Reserved(i)) status="W drodze";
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
                    color=blocked?yellow:ready;
                    fraction=1;
                }
                else if(!f.owns[i])
                {
                    fraction=Mathf.Clamp01(slot.elapsed/Farm.Perfect);
                    status=f.basketRaised?"Kosz podniesiony":slot.elapsed<Farm.Perfect?"Smażenie":slot.elapsed>Farm.Burn?"Przypalone":"Wyjmij teraz";
                    color=slot.elapsed>Farm.Burn?Models.Hex("F98765"):fraction>=1?ready:yellow;
                }
                else
                {
                    fraction=Mathf.Clamp01(slot.elapsed/rules.machines[i].seconds);
                    status=Mathf.CeilToInt(game.SecondsLeft(i))+" s";
                    color=cream;
                }
                Text(x+17,top,160,29,rules.recipes[i].station+(slot.batch.Empty?"":"  × "+slot.batch.count),15,cream,true);
                Text(x+165,top,153,29,status,14,color,true,TextAnchor.MiddleRight);
                Fill(x+17,top+30,302,3,green);
                Fill(x+17,top+30,302*fraction,3,color);
            }
            int quote=game.DispatchQuote(out int count);
            Text(x+17,y+285,305,28,"Surowe   "+f.rawStock.count+"       Umyte   "+f.washedStock.count,15,cream,true);
            Text(x+17,y+313,305,28,"Regał   •   "+count+" pacz.    +"+quote+" zł",15,yellow,true);
            Text(x+17,y+348,305,29,LineAdvice(),14,muted,true);
            if(!extended) return;
            Fill(x+17,y+387,302,2,green);
            string Status(int id,bool running) => !f.owns[id]?"brak":!f.Active(id)?"pauza":running?"praca":"czeka";
            Text(x+17,y+395,307,27,"Kopaczka   "+Status(Farm.Digger,game.diggingBed>=0)+
                "       Dron   "+Status(Farm.Drone,game.droneTarget!=null),14,cream,true);
            Text(x+17,y+425,307,27,"Skup   "+Status(Farm.Surplus,f.surplusTimer>0)+
                "       Automat   "+Status(Farm.Kiosk,f.kioskTimer>0),14,cream,true);
        }
        string LineAdvice()
        {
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
