using UnityEngine;

namespace Potato
{
    public sealed partial class Ranch
    {
        static readonly string[] Advice={
            "LPM   Trzymaj i szoruj szczotką",
            "LPM   Trzymaj i prowadź obieraczkę w górę lub w dół",
            "LPM   Klikaj lub przytrzymaj, żeby kroić rytmicznie",
            "",
            "LPM   Trzymaj i potrząsaj solniczką na boki",
            "LPM   Przytrzymaj, aż zapali się zielona lampka"
        };

        void WorkHud()
        {
            int k=stroke.station;
            float x=width*.5f;
            bool complete=(int)f.hand.stage!=k;
            int done=complete?f.hand.count:f.hand.done;
            string hint=Advice[k];
            if(k==4 && stroke.saltDirection!=0)
                hint=stroke.saltDirection>0?"LPM   Przesuń solniczkę w prawo":"LPM   Przesuń solniczkę w lewo";
            if(stroke.hot) hint="LPM   Puść, żeby zamknąć paczkę";
            if(complete) hint=rules.products[(int)f.hand.stage].label+"   × "+f.hand.count;
            else if(exitTime>0) hint="Praca wstrzymana";
            Color accent=stroke.hot||complete?good:yellow;
            bool triple=f.StrokeSize>1;
            int strokeCount=Mathf.Min(f.StrokeSize,f.hand.count-done);
            Card(x-216,18,432,100,dark);
            Symbol(Icon.Raw+(int)f.hand.stage,x-207,28,68);
            Text(x-130,24,220,36,rules.recipes[k].station,24,cream,true);
            Text(x+92,24,110,36,done+" / "+f.hand.count,22,accent,true,TextAnchor.MiddleRight);
            int perRow=triple?f.StrokeSize:5;
            float step=332f/f.hand.count;
            for(int i=0;i<f.hand.count;i++)
            {
                float start=x-130+step*i;
                float gap=(i+1)%perRow==0?6:2;
                float amount=i<done?1:i<done+strokeCount?stroke.travel:0;
                Paint.Box(start,62,step-gap,12,track,4);
                Paint.Box(start,62,(step-gap)*amount,12,accent,4);
            }
            string status=complete?"Cała partia gotowa":triple?"Potrójna głowica × "+strokeCount:
                "Rząd "+(done/perRow+1)+" z "+((f.hand.count+perRow-1)/perRow);
            Text(x-130,80,190,27,status,15,muted,true);
            if(!complete) Text(x+52,80,150,27,"Zostało "+(f.hand.count-done)+" szt.",15,muted,true,TextAnchor.MiddleRight);
            Card(x-302,height-112,604,90,dark);
            Prompt(x-286,height-107,572,44,hint,21,accent,true);
            Prompt(x-286,height-65,572,34,complete?"Gotowe":exitTime>0?"Ukończone sztuki są zachowane":
                "E   Jeden ruch     Przytrzymaj   E   Seria     PPM / Esc   Przerwij",15,cream,true);
        }

        void GripHud(float cx,float cy)
        {
            bool holding=f.grip.Present;
            string first,second;
            if(holding)
            {
                bool near=aim && aim.kind==Kind.Bucket;
                first=f.carrying||near?game.Fits(f.grip)?"E    Włóż do wiadra":FitError():"Wyceluj w wiadro";
                second=near && !ClearToCatch?"Ziemniak odbije się od brzegu":
                    "LPM    Rzuć            PPM    Upuść";
            }
            else
            {
                Loose p=game.Find(aim.index);
                if(p==null) return;
                first="Ziemniak   •   jakość "+p.item.grade;
                second=!f.carrying?"LPM / E    Chwyć do ręki":game.Fits(p.item)?
                    "E    Do wiadra            LPM    Do ręki":FitError()+"   •   LPM    Do ręki";
            }
            Card(cx-216,cy+56,432,82,dark);
            Prompt(cx-204,cy+60,408,38,first,19,yellow,true);
            Prompt(cx-204,cy+97,408,34,second,16,cream,true);
        }
        void PickFeedback()
        {
            if(gainTime<=0) return;
            float x=gainX*width,y=gainY*height-76-39*(1-gainTime/.67f);
            Card(x-66,y,132,38,dark);
            Symbol(Icon.Raw,x-60,y+4,29);
            Text(x-26,y,86,37,"+"+collected+"   "+f.hand.count+" / "+Farm.Capacity,16,yellow,true,TextAnchor.MiddleCenter);
        }
    }
}
