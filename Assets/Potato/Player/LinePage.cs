using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // The belt on the page of upgrades: six machines side by side, each with its own speed and levels.
    // The lowest number decides about everything, so finding it and lifting it is the game here.
    public sealed partial class Ranch
    {
        const float BeltHeight=294;

        void BeltBoard(float x,float y,float w)
        {
            Paint.Box(x,y,w,BeltHeight,line,14);
            Paint.Box(x+3,y+3,w-6,BeltHeight-6,Hex("4B2D1B"),11);
            int slow=game.Slowest;
            float whole=f.workshop && slow>=0?game.SteadyLine:0;

            // What to do, in one line, and beside it the set of machines.
            Symbol(slow>=0?Icon.Goal:Icon.Rise,x+12,y+7,30);
            Text(x+48,y+6,w-440,32,BeltAdvice(slow,whole),17,yellow,true);
            SetBar(x+w-372,y+6,360);

            const float side=92;
            float each=(w-2*side-12)/Farm.Machines, first=x+6+side, belt=y+120;
            float best=1;
            for(int i=0;i<f.steps;i++) if(f.owns[i]) best=Mathf.Max(best,game.Steady(i));
            // The belt itself, with everything that rides on it.
            Paint.Box(x+20,belt-9,w-40,24,line,12);
            Paint.Box(x+23,belt-6,w-46,18,track,9);
            if(Paint.Repaint)
            {
                float run=Mathf.Repeat(yard.BeltTravel*96,24);
                for(float dash=x+28+run;dash<x+w-30;dash+=24) Paint.Box(dash,belt-4,3,14,new Color(1,1,1,.07f),2);
                foreach(var row in f.line)
                {
                    // Machines stand further apart here than on the farm, the ends are shorter.
                    float at=BeltAt(row.at,x+40,first,each,x+w-40);
                    var color=row.stage==Stage.Packed?Hex(rules.flavors[row.flavor].color):rowDots[(int)row.stage];
                    Paint.Box(at-6,belt-8,12,21,line,6);
                    Paint.Box(at-4.5f,belt-6.5f,9,18,color,5);
                }
            }
            Symbol(Icon.Raw,x+22,y+52,56);
            Text(x+6,belt+20,side-4,22,"Lej",15,cream,true,TextAnchor.MiddleCenter);
            Text(x+6,belt+40,side-4,22,Number(f.hopper),14,f.workshop && f.hopper==0?bad:muted,true,TextAnchor.MiddleCenter);
            Symbol(Icon.Raw+(int)f.Made,x+w-78,y+52,56);
            Text(x+w-side-2,belt+20,side-4,22,"Towary",15,cream,true,TextAnchor.MiddleCenter);
            Text(x+w-side-2,belt+40,side-4,22,Number(f.DepotCount),14,f.workshop && f.DepotCount>=f.DepotLimit?bad:muted,true,TextAnchor.MiddleCenter);
            for(int i=0;i<Farm.Machines;i++) MachineColumn(i,first+i*each+3,y+44,each-6,BeltHeight-54,belt,slow,best,whole);
        }
        static float BeltAt(float at,float start,float first,float each,float end)
        {
            float Column(int i) => first+(i+.5f)*each;
            if(at<=Farm.FirstGate) return Mathf.Lerp(start,Column(0),at/Farm.FirstGate);
            float k=(at-Farm.FirstGate)/Farm.Pitch;
            int n=Mathf.FloorToInt(k);
            return n<Farm.Machines-1?Mathf.Lerp(Column(n),Column(n+1),k-n):Mathf.Lerp(Column(Farm.Machines-1),end,(at-Farm.Gate(Farm.Machines-1))/(Farm.Length-Farm.Gate(Farm.Machines-1)));
        }
        string BeltAdvice(int slow,float whole)
        {
            if(!f.workshop) return "Pierwsza maszyna otwiera garaż";
            if(!f.FullLine && f.cash>=game.StationCost) return L("Postaw następną maszynę: ")+L(rules.recipes[f.steps].station);
            if(slow<0) return "Kup silniki, a maszyny będą kręcić same";
            if(f.Rank(slow)>=MaxOf(slow) || game.Steady(slow)>whole*1.01f) return L("Hala robi ")+PerMinute(whole)+L(". Więcej dadzą Linia i nowa taśma.");
            float after=game.SteadyAfter(slow);
            if(after<whole*1.005f) return "Czerwone maszyny hamują tak samo. Ulepsz każdą z nich.";
            return L("Najwolniejsza: ")+L(rules.recipes[slow].station)+L(". Ulepsz ją: hala ")+Number(whole)+" → "+PerMinute(after);
        }
        // How far the six machines are from the next set.
        void SetBar(float x,float y,float w)
        {
            if(!f.FullLine) return;
            int sets=f.Sets;
            if(sets==Farm.SetLevels.Length) { Text(x,y,w,32,"Wszystkie komplety zebrane!",15,good,true,TextAnchor.MiddleRight); return; }
            int level=Farm.SetLevels[sets], done=0;
            for(int i=0;i<Farm.Machines;i++) if(f.Rank(i)>=level) done++;
            string name=L("Komplet: wszystkie na ")+level;
            Text(x,y,170,32,name,14,cream,true,TextAnchor.MiddleRight);
            for(int i=0;i<Farm.Machines;i++)
            {
                Paint.Box(x+180+i*17,y+9,14,14,line,7);
                Paint.Box(x+182+i*17,y+11,10,10,i<done?yellow:Hex("7A5A3E"),5);
            }
            Text(x+288,y,w-288,32,L("hala +")+Mathf.RoundToInt(100*Farm.SetBonus)+"%",14,yellow,true);
        }

        void MachineColumn(int i,float x,float y,float w,float h,float belt,int slow,float best,float whole)
        {
            bool stands=i<f.steps, next=i==f.steps, motor=f.owns[i], worst=slow>=0 && stands && game.Steady(i)<=game.Steady(slow)*1.005f, goal=IsGoal(i);
            int rank=f.Rank(i), max=MaxOf(i);
            bool full=stands && rank>=max, offered=stands || next, buy=offered && !full && CanBuy(i), hot=hotKey==i && offered;
            float jolt=Part(shake,i), jump=Part(bounce,i);
            x+=Mathf.Sin(jolt*40)*8*jolt;
            if(worst) Paint.Box(x,y-2,w,h,Fade(brick,.55f+.1f*Mathf.Sin(pageAge*4)),12);
            else if(hot || jump>0) Paint.Box(x,y-2,w,h,new Color(1,.9f,.7f,.1f+.25f*jump),12);
            if(offered && Paint.Repaint) offers.Add(new Offer {at=new Rect(x,y,w,h),key=i});
            float middle=x+w/2, art=next?56:70;
            Paint.Symbol(i,middle-art/2,y+4+(70-art)/2-6*jump,art,new Color(1,1,1,stands?1:next?.6f:.2f));
            if(goal) Symbol(Icon.Goal,x+2,y+2-3*Mathf.Abs(Mathf.Sin(pageAge*3.4f)),30);
            float at=belt+18;
            Text(x+4,at,w-8,22,rules.recipes[i].station,15.5f,Fade(cream,stands?1:next?.85f:.4f),true,TextAnchor.MiddleCenter);
            at+=21;
            if(!offered) return;
            if(!stands)
            {
                Text(x+4,at+2,w-8,22,L("cena sztuki +")+Money(game.StationGain),13.5f,good,true,TextAnchor.MiddleCenter);
                PriceTile(i,x+8,y+h-46,w-16,38,buy,hot);
                return;
            }
            if(!motor)
            {
                Text(x+4,at,w-8,26,"kręcisz korbą",14.5f,muted,true,TextAnchor.MiddleCenter);
                Text(x+4,at+44,w-8,22,"Silnik",15,cream,true,TextAnchor.MiddleCenter);
                PriceTile(i,x+8,y+h-46,w-16,38,buy,hot);
                return;
            }
            float speed=game.Steady(i);
            Text(x+4,at-1,w-8,28,PerMinute(speed),19,worst?Color.white:yellow,true,TextAnchor.MiddleCenter);
            // The bars can be compared at a glance. The mark on each shows what the hall does at present.
            Bar(x+10,at+27,w-20,13,speed/best,worst?bad:good);
            if(whole>0) Paint.Box(x+12+(w-24)*Mathf.Clamp01(whole/best)-1.5f,at+24,3,19,cream,1);
            // Levels, with the marks where a set can be made.
            float step=(w-20)/max;
            for(int k=0;k<max;k++)
            {
                bool mark=System.Array.IndexOf(Farm.SetLevels,k+1)>=0;
                Paint.Box(x+10+k*step,at+(mark?46:48),step-2,mark?12:8,k<rank?yellow:mark?Hex("8A6A48"):Hex("6A4A33"),3);
            }
            Text(x+4,at+58,w-8,19,full?"najwyższy poziom":L("poziom ")+rank+(worst?"":"   →   "+PerMinute(SpeedAfter(i))),13,worst?cream:muted,true,TextAnchor.MiddleCenter);
            if(full) { Symbol(Icon.Check,middle-17,y+h-44,34); return; }
            PriceTile(i,x+8,y+h-46,w-16,38,buy,hot);
        }
        // The next level of one machine alone.
        float SpeedAfter(int i) => game.Steady(i)*Farm.MotorAt(f.Rank(i)+1)/Farm.MotorAt(f.Rank(i));
        void PriceTile(int key,float x,float y,float w,float h,bool buy,bool hot) => PriceButton(key,x,y,w,h,buy,hot);
    }
}
