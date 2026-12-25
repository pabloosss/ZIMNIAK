using UnityEngine;

namespace Potato
{
    public sealed partial class Ranch
    {
        void GripHud(float cx,float cy)
        {
            bool holding=f.grip.Present;
            string first,second;
            if(holding)
            {
                bool near=aim && aim.kind==Kind.Bucket;
                first=aim && aim.kind==Kind.Hopper?game.PreviewPour()>0?"E    Włóż do leja":"Lej jest pełny":
                    aim && aim.kind==Kind.Basket?game.PreviewLoad(aim.index)>0?"E    Włóż do kosza":"Kosz jest pełny":f.carrying||near?game.Fits(f.grip)?"E    Włóż do wiadra":FitError():"Wyceluj w wiadro";
                second=(near || aim && (aim.kind==Kind.Hopper || aim.kind==Kind.Basket)) && !ClearToCatch?"Ziemniak odbije się od brzegu":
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
            Text(x-26,y,86,37,"+"+collected+"   "+f.hand.count+" / "+f.PailLimit,16,yellow,true,TextAnchor.MiddleCenter);
        }
    }
}
