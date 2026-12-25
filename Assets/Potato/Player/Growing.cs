using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // The page for the long game: a fresh farm with a lasting bonus.
    public sealed partial class Ranch
    {
        void FreshFarm(float x,float y)
        {
            int gain=f.StarsAvailable;
            PageTitle(x,y,FreshPage,"Zacznij od nowa, ale bogaciej");
            y+=46;
            const float left=700, h=PageHeight-46, side=PageWidth-left-Gap;
            // The big picture: how many golden potatoes wait and what they give.
            Sheet(x,y,left,h,sheet,line,3);
            float glow=1+.02f*Mathf.Sin(Time.unscaledTime*3);
            Paint.Box(x+left/2-104,y+20,208,208,Hex("FFE9A8"),104);
            Paint.Symbol((int)Icon.Golden,x+left/2-92*glow,y+124-92*glow,184*glow,gain>0?Color.white:new Color(1,1,1,.55f));
            Outlined(x+left/2+36,y+150,200,70,"+"+gain,54,gain>0?yellow:muted);
            Text(x+20,y+234,left-40,34,"Każdy złoty ziemniak to na zawsze +10% do cen",20,bark,true,TextAnchor.MiddleCenter);
            Text(x+20,y+264,left-40,26,"Zaczynasz od jednego pola. Pamiątki i osiągnięcia zostają.",15.5f,soft,true,TextAnchor.MiddleCenter);
            double from=Farm.StarIncome*gain*gain, to=Farm.StarIncome*(gain+1)*(gain+1);
            Bar(x+90,y+306,left-180,22,(float)((f.earned-from)/(to-from)),yellow);
            Text(x+20,y+330,left-40,26,L("Następny, gdy zarobisz jeszcze ")+Zl(System.Math.Max(0,to-f.earned)),15,soft,true,TextAnchor.MiddleCenter);
            bool start=Button(x+left/2-190,y+376,380,64,gain==0?"Jeszcze za wcześnie":starConfirm?"Na pewno? Kliknij jeszcze raz":"Załóż nową farmę",gain>0,
                starConfirm?brick:yellow,(int)(gain>0?Icon.Golden:Icon.Lock));

            float at=x+left+Gap;
            Sheet(at,y,side,(h-Gap)/2,sheet,line);
            Symbol(Icon.Golden,at+20,y+34,140);
            Text(at+170,y+42,side-186,66,f.stars.ToString(),56,bark,true);
            Text(at+170,y+108,side-186,30,L("ceny +")+10*f.stars+"%",19,green,true);
            Text(at+170,y+136,side-186,26,"masz już teraz",15,soft,true);
            float low=y+(h+Gap)/2;
            Sheet(at,low,side,(h-Gap)/2,sheet,line);
            Symbol(FirstLevel+Farm.NightShift,at+20,low+34,140);
            Text(at+170,low+34,side-186,40,f.SellsAlone?"+"+Zl(f.autoRate*f.AwayShare*60)+L(" / min"):"0 zł / min",25,bark,true);
            Paragraph(at+170,low+78,side-186,90,f.SellsAlone?L("gdy nie grasz, najwyżej ")+f.AwayLimit/3600+" h":"Zatrudnij kierowcę lub kup kuriera, a farma zarobi bez Ciebie",15.5f,soft);

            if(!start) return;
            if(!starConfirm) { starConfirm=true; sound.Click(); return; }
            Enter(f.Successor());
            Save(false);
            Notify(L("Nowa farma!   Złote ziemniaki: ")+f.stars+L("   •   ceny +")+10*f.stars+"%");
        }
    }
}
