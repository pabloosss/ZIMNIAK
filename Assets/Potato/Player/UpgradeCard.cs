using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // One upgrade on a sheet: a picture, what it does, now and after, and the price. The whole card is the button.
    public sealed partial class Ranch
    {
        void UpgradeCard(int key,float x,float y,float w,float h)
        {
            int rank=RankOf(key), max=MaxOf(key);
            bool open=Unlocked(key), full=rank>=max, hot=hotKey==key && open;
            string need=open && !full?NeedOf(key):"", gift=open && max>1?Milestone(key,out int level):Nothing(out level);
            bool buy=open && !full && need=="" && CanBuy(key), goal=IsGoal(key);
            if(Paint.Repaint) offers.Add(new Offer {at=new Rect(x,y,w,h),key=key});
            float jolt=Part(shake,key), jump=Part(bounce,key);
            x+=Mathf.Sin(jolt*40)*8*jolt;
            y-=(hot && buy?2:0)+8*jump*Mathf.Abs(Mathf.Sin(jump*8));

            if(goal) { float beat=3+2*Mathf.Sin(pageAge*5); Paint.Box(x-beat,y-beat,w+2*beat,h+2*beat,Fade(brick,.75f),16); }
            Sheet(x,y,w,h,!open?Hex("DCCBA4"):jump>0?Color.Lerp(sheet,Hex("FFE9A8"),jump):hot && buy?Color.white:sheet,buy?Hex("4E9A2B"):line,buy?3.6f:2.6f);
            // The picture inside a ring of levels.
            bool narrow=w<330;
            float disc=narrow?66:78, cx=x+12, cy=y+12;
            Paint.Box(cx-2,cy-2,disc+4,disc+4,line,disc);
            Paint.Box(cx,cy,disc,disc,full?Hex("FFE48A"):Color.Lerp(spotTints[spot],cream,open?.45f:.75f),disc);
            if(open && !full && max>1 && rank>0) Paint.Ring(cx-1,cy-1,disc+2,(float)rank/max,yellow);
            Paint.Symbol(PictureOf(key),cx+disc*.12f,cy+disc*.11f,disc*.77f,new Color(1,1,1,open?1:.4f));
            if(full) { Paint.Box(cx+disc-22,cy+disc-24,25,25,line,13); Paint.Box(cx+disc-20,cy+disc-22,21,21,Hex("4E9A2B"),11); Symbol(Icon.Check,cx+disc-18,cy+disc-20,17); }
            Text(x+4,cy+disc+2,disc+16,20,max<=1?"":rank+" / "+max,13.5f,soft,true,TextAnchor.MiddleCenter);

            float left=cx+disc+12, room=x+w-left-12;
            Text(left,y+7,room,26,TitleOf(key),narrow?17:18.5f,open?bark:soft,true);
            if(!open)
            {
                Paragraph(left,y+34,room,42,AboutOf(key),14,soft);
                Symbol(Icon.Lock,left-4,y+h-44,30);
                Text(left+30,y+h-44,room-30,30,L("Pojawi się w rozdziale ")+(unlocks[key]+1),15,soft,true);
                return;
            }
            string now=Effect(key,rank), then=full?"":Effect(key,rank+1);
            Paragraph(left,y+32,room,38,gift!=""?"":AboutOf(key),13.5f,soft);
            if(gift!="")
            {
                Text(left,y+31,room,19,AboutOf(key),13.5f,soft);
                Symbol(Icon.Star,left-3,y+49,20);
                Text(left+19,y+49,room-19,20,(level==1?"":L("Poziom ")+level+": ")+L(gift),13,bark,true);
            }
            // What it gives now and what it will give, in the largest letters of the card.
            float size=20;
            float mark=size*1.25f, wide=Paint.Width(now,size,true)+(then==""?0:Paint.Width(then,size,true)+mark+8), rest=room-wide;
            if(then=="") Text(left,y+68,room,30,now,size,green,true);
            else Change(key,rank,left,y+66,room,size);
            string measure=Measure(key);
            if(Paint.Width(measure,12.5f,true)*.86f<rest-12) Text(left+wide+9,y+68,rest-9,30,measure,12.5f,soft,true);

            float bx=left, by=y+h-43, bw=room;
            const float bh=34;
            if(full) { Text(bx,by,bw,bh,max==1?"Kupione":"Najwyższy poziom",15.5f,green,true); return; }
            if(need!="") { Paint.Box(bx,by,bw,bh,Hex("E6D3AC"),10); Text(bx+8,by,bw-16,bh-1,L("Najpierw: ")+L(need),14.5f,brick,true,TextAnchor.MiddleCenter); return; }
            PriceButton(key,bx,by,bw,bh,buy,hot);
        }
        // Green with a price, or a piggy bank that fills up and says how long it will take.
        void PriceButton(int key,float x,float y,float w,float h,bool buy,bool hot)
        {
            int cost=CostOf(key);
            if(!buy)
            {
                Savings(x,y,w,h,cost);
                return;
            }
            bool down=hot && Input.GetMouseButton(0);
            float push=down?3:0;
            Paint.Box(x,y+push,w,h-push,line,11);
            Paint.Box(x+2.5f,y+2.5f+push,w-5,h-5-push,Hex("3A7420"),9);
            Paint.Box(x+2.5f,y+2.5f+push,w-5,h-8-push*.4f,hot?Hex("6FC043"):Hex("57A332"),9);
            float text=Paint.Width(Zl(cost),18,true), mark=24, left=x+(w-text-mark-6)/2;
            Symbol(Icon.Coin,left,y+push+h/2-mark/2-2,mark);
            Embossed(left+mark+6,y+push-2,text+4,h,Zl(cost),18,Color.white);
        }
        static string Nothing(out int level) { level=0; return ""; }
        void Savings(float x,float y,float w,float h,int cost)
        {
            Paint.Box(x,y,w,h,Hex("B99763"),10);
            Paint.Box(x+2,y+2,w-4,h-4,fold,8);
            float part=Mathf.Clamp01((float)f.cash/cost)*(w-4);
            if(part>10) Paint.Box(x+2,y+2,part,h-4,Hex("F2CE77"),8);
            // How long that will take at the present income.
            double wait=game.Pace>.05?(cost-f.cash)/game.Pace:-1;
            string time=wait>0 && wait<3600 && w>170?"   •   "+(wait<90?Mathf.CeilToInt((float)wait)+" s":Mathf.CeilToInt((float)wait/60)+" min"):"";
            Text(x+6,y,w-12,h-1,Zl(cost)+time,15,bark,true,TextAnchor.MiddleCenter);
        }
        // The one number that a purchase changes: before, and in green after.
        void Change(int key,int level,float x,float y,float w,float size)
        {
            string now=Effect(key,level), then=Effect(key,level+1);
            float mark=size*1.25f, wide=Paint.Width(now,size,true)+Paint.Width(then,size,true)+mark+6;
            if(wide>w) { size*=w/wide*.98f; mark*=w/wide; }
            float left=Paint.Width(now,size,true);
            Text(x,y,left+3,size*1.7f,now,size,soft,true);
            Symbol(Icon.Next,x+left+3,y+size*.85f-mark/2,mark);
            Text(x+left+mark+7,y,w-left-mark-4,size*1.7f,then,size,green,true);
        }
        void BuyButton(int key,float x,float y,float w,float h)
        {
            if(!CanBuy(key)) { Savings(x,y,w,h-2,CostOf(key)); return; }
            if(Button(x,y,w,h,Zl(CostOf(key)),true,leaf) && BuyCard(key)) Purchased(key);
        }
    }
}
