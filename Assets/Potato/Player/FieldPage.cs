using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // The fields on the page of upgrades, laid out like on the farm: the hall is on top, the lane in the middle.
    // A click on a field raises its level, and the next one for sale waits in its place.
    public sealed partial class Ranch
    {
        // An upgrade key of a single field.
        const int FirstField=1000;
        const float MapWide=404, MapTall=3*CardHeight+20;
        static bool IsField(int key) => key>=FirstField;
        static readonly Color soilTile=Hex("7FB545"), goldTile=Hex("E9B63C");

        void FieldMap(float x,float y)
        {
            Paint.Box(x,y,MapWide,MapTall,line,14);
            Paint.Box(x+3,y+3,MapWide-6,MapTall-6,Hex("4B2D1B"),11);
            int best=game.BestField;
            string words="Kliknij pole, a da o połowę więcej";
            if(IsField(hotKey))
            {
                int i=hotKey-FirstField, level=f.fieldLevels[i];
                words=L("Pole ")+(i+1)+":  "+Number(f.FieldCrop(i,level))+(game.FieldMaxed(i)?"":"  →  "+Number(f.FieldCrop(i,level+1)))+L(" szt. z całego pola");
            }
            else if(hotKey==LandCard && f.Fields<Farm.Rows) words=f.Fields<Farm.OldLand?"Nowe pole, od razu pełne ziemniaków":"Złota ziemia: dwa razy więcej ziemniaków";
            Text(x+14,y+7,MapWide-28,28,words,15.5f,yellow,true,TextAnchor.MiddleCenter);
            const float tile=86, tall=76;
            // The lane that everybody walks along.
            Paint.Box(x+MapWide/2-5,y+40,10,MapTall-52,Hex("7A5236"),5);
            for(int i=0;i<Farm.Rows;i++)
            {
                int column=FieldLayout.Column(i);
                FieldTile(i,x+12+column*(tile+6)+(column>1?18:0),y+40+FieldLayout.Line(i)*(tall+6),tile,tall,best);
            }
        }
        void FieldTile(int i,float x,float y,float w,float h,int best)
        {
            bool mine=i<f.Fields, next=i==f.Fields, gold=i>=Farm.OldLand;
            if(!mine && !next)
            {
                Paint.Box(x,y,w,h,Hex("5E3D28"),9);
                Symbol(Icon.Lock,x+w/2-11,y+h/2-11,22);
                return;
            }
            int key=mine?FirstField+i:LandCard, level=mine?f.fieldLevels[i]:0;
            bool full=mine && game.FieldMaxed(i), buy=!full && CanBuy(key), hot=hotKey==key;
            if(Paint.Repaint) offers.Add(new Offer {at=new Rect(x,y,w,h),key=key});
            float jolt=Part(shake,key), jump=Part(bounce,key);
            x+=Mathf.Sin(jolt*40)*6*jolt;
            y-=(hot && buy?2:0)+6*jump*Mathf.Abs(Mathf.Sin(jump*8));
            if(IsGoal(key)) { float beat=2+2*Mathf.Sin(pageAge*5); Paint.Box(x-beat,y-beat,w+2*beat,h+2*beat,Fade(brick,.8f),11); }
            var fill=next?Hex("DCCBA4"):gold?goldTile:soilTile;
            Paint.Box(x,y,w,h,buy?Hex("B8FF7A"):line,10);
            Paint.Box(x+3,y+3,w-6,h-6,jump>0?Color.Lerp(fill,Color.white,jump*.6f):hot?Color.Lerp(fill,Color.white,.28f):fill,7);
            // Rows of plants, denser with every level.
            if(mine) for(int j=0;j<=level;j++) Paint.Box(x+9+j*12,y+h-29,8,4,new Color(.13f,.3f,.08f,.4f),2);
            Text(x+8,y+2,34,24,(i+1).ToString(),17,bark,true);
            if(next)
            {
                Paint.Symbol(LandCard,x+w/2-15,y+17,34,Color.white);
                Text(x+w-26,y,22,26,"+",23,green,true,TextAnchor.MiddleCenter);
            }
            else
            {
                Text(x+28,y+2,w-36,24,Number(f.FieldCrop(i,level)),14,bark,true,TextAnchor.MiddleRight);
                for(int j=0;j<Farm.FieldLevels;j++)
                {
                    Paint.Box(x+8+j*14.4f,y+27,12,12,line,6);
                    Paint.Box(x+10+j*14.4f,y+29,8,8,j<level?yellow:Hex("7A5A3E"),4);
                }
            }
            float low=y+h-24;
            if(full) { Text(x+4,low-1,w-8,20,"MAX",14,bark,true,TextAnchor.MiddleCenter); return; }
            Paint.Box(x+5,low-1,w-10,20,buy?Hex("4E9A2B"):Hex("4B3527"),7);
            Text(x+6,low-1,w-12,19,Zl(CostOf(key)),12.5f,buy?Color.white:yellow,true,TextAnchor.MiddleCenter);
            // The one that gives the most potatoes for the money.
            if(mine && i==best) Symbol(Icon.Rise,x-7,low-6,27);
        }
    }
}
