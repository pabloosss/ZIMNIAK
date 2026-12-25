using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The chest of goods: everything goes in with one key, and a list shows what can be taken out.
    public sealed partial class Ranch
    {
        bool Offering => f.grip.Present || (f.carrying && !f.hand.Empty);
        string ProductName(Batch batch) => batch.Empty?"Pusta":
            rules.products[(int)batch.stage].label+(batch.flavor>0?" • "+rules.flavors[batch.flavor].label:"");

        // E puts in whatever the player carries. With empty hands it opens the list.
        void DepotInput(bool tap,bool key)
        {
            progress=0;
            bool list=Input.GetKeyDown(KeyCode.R);
            if(!tap && !key && !list) return;
            waitRelease=true;
            if(list || !Offering) { Open(Panel.Goods); return; }
            if(tap && f.grip.Present) { Throw(true); return; }
            PutGoods();
        }
        void PutGoods()
        {
            bool held=f.grip.Present;
            var from=held?yard.GripPosition:yard.PailMouth;
            var moved=held?new Batch(1,f.grip.grade,f.grip.stage) {items=new[]{f.grip}}:f.hand;
            int count=game.PutGoods();
            if(count==0) { Notify("Skrzynia na towary jest pełna"); return; }
            moved.count=count;
            yard.PutEffect(from,moved);
            sound.Store();
            Notify("Do skrzyni   +"+count+"   "+ProductName(moved));
        }
        void TakeGoods(int kind)
        {
            int count=game.TakeGoods(kind);
            if(count==0) return;
            yard.TakeEffect(f.hand);
            sound.Bucket(count);
            Notify("Do wiadra   +"+count+"   "+ProductName(f.hand));
            Open(Panel.Play);
        }
        // Why a kind cannot be taken now.
        string TakeError() => !f.carrying?"Najpierw podnieś wiadro":f.grip.Present?"Zwolnij prawą dłoń":
            f.hand.count>=f.PailLimit?"Wiadro jest pełne":"W wiadrze jest już inny towar";

        void GoodsWindow()
        {
            const int most=12;
            int kinds=f.DepotKinds, shown=Mathf.Min(kinds,most), columns=kinds>5?2:1, rows=Mathf.Max(2,(shown+columns-1)/columns);
            float w=columns==2?1000:620, h=212+rows*66, x=width/2-w/2, y=height/2-h/2, fill=(float)f.DepotCount/f.DepotLimit;
            Paint.Box(x-8,y-6,w+16,h+18,new Color(0,0,0,.28f),20);
            Paint.Box(x-6,y-6,w+12,h+12,line,18);
            Paint.Box(x-2,y-2,w+4,h+4,Hex("8A5A30"),15);
            Paint.Box(x+8,y+74,w-16,h-82,Hex("F7E6C2"),12);
            Symbol(Farm.Depot,x+12,y+8,58);
            Embossed(x+80,y+6,300,34,"Skrzynia na towary",24,cream);
            Bar(x+82,y+45,w-330,15,fill,fill>=1?bad:good);
            Text(x+w-238,y+38,160,28,f.DepotCount+" / "+f.DepotLimit+" szt.",17,cream,true);
            if(Button(x+w-64,y+10,52,46,"",true,brick,(int)Icon.Cross)) { Open(Panel.Play); return; }

            if(kinds==0) Paragraph(x+40,y+96,w-80,100,f.steps==0?"Skrzynia jest pusta. Towar z taśmy wpadnie tu sam.":
                "Skrzynia jest pusta. Towar z taśmy wpada tu sam, a z wiadra wrzucisz go klawiszem E.",17,soft,TextAnchor.MiddleCenter);
            float wide=(w-32-(columns-1)*10)/columns;
            for(int i=0;i<shown;i++)
            {
                var lot=f.DepotLot(i);
                float left=x+16+i%columns*(wide+10), top=y+84+i/columns*66;
                Sheet(left,top,wide,59,sheet,line);
                Symbol(lot.stage==Stage.Packed?(int)Icon.Flavor+lot.flavor:(int)Icon.Raw+(int)lot.stage,left+8,top+5,48);
                Text(left+66,top+5,wide-286,27,ProductName(lot),17.5f,bark,true);
                Text(left+66,top+31,wide-286,21,"jakość "+lot.quality,13.5f,soft,true);
                Text(left+wide-216,top,76,58,lot.count+" szt.",18,bark,true,TextAnchor.MiddleRight);
                int take=game.PreviewTake(i);
                if(Button(left+wide-128,top+10,116,38,take>0?"Weź "+take:"Weź",take>0,leaf,(int)Icon.Bucket)) { TakeGoods(i); return; }
            }
            float foot=y+h-122;
            Paint.Box(x+16,foot,w-32,2.4f,fold,1);
            string hand=f.grip.Present?"W dłoni masz ziemniaka":!f.carrying?"Wiadro stoi na ziemi":f.hand.Empty?"Wiadro jest puste":
                "W wiadrze:  "+ProductName(f.hand)+" × "+f.hand.count;
            Symbol(Icon.Bucket,x+18,foot+10,40);
            Text(x+66,foot+8,w-330,24,hand,16,bark,true);
            Text(x+66,foot+30,w-330,22,kinds>most?"i jeszcze "+(kinds-most)+" rodzaje na dnie":Offering && f.DepotFree<=0?"Skrzynia jest pełna":kinds>0 && !System.Array.Exists(Kinds(shown),i=>game.PreviewTake(i)>0)?TakeError():
                "Wszystko ze skrzyni sprzedasz w SKUPIE klawiszem F",13.5f,soft,true);
            int put=game.PreviewPut();
            if(Button(x+w-254,foot+10,238,42,put>0?"Włóż wszystko × "+put:"Włóż wszystko",put>0,true)) PutGoods();
            if(game.Maxed(Farm.Depot)) Text(x+20,foot+64,w-40,38,"Największa skrzynia, jaką można mieć",15,green,true,TextAnchor.MiddleCenter);
            else
            {
                Text(x+22,foot+64,180,38,"Większa skrzynia",15,soft,true);
                Change(Farm.Depot,f.Rank(Farm.Depot),x+180,foot+68,w-360,17);
                BuyButton(Farm.Depot,x+w-164,foot+64,148,38);
            }
        }
        static int[] Kinds(int n)
        {
            var list=new int[n];
            for(int i=0;i<n;i++) list[i]=i;
            return list;
        }

        // What the player sees while looking at the chest.
        void DepotHud(float cx,float cy)
        {
            int kinds=f.DepotKinds, shown=Mathf.Min(kinds,6);
            float list=30*((shown+1)/2), h=148+list, x=cx-250, y=cy+52, fill=(float)f.DepotCount/f.DepotLimit;
            Card(x,y,500,h,dark);
            Symbol(Farm.Depot,x+9,y+8,54);
            Text(x+72,y+7,250,30,"Skrzynia na towary",19,cream,true);
            Text(x+306,y+7,180,30,f.DepotCount+" / "+f.DepotLimit,19,yellow,true,TextAnchor.MiddleRight);
            Bar(x+72,y+42,414,14,fill,fill>=1?bad:good);
            for(int i=0;i<shown;i++)
            {
                var lot=f.DepotLot(i);
                float left=x+16+i%2*238, top=y+68+i/2*30;
                Symbol(lot.stage==Stage.Packed?(int)Icon.Flavor+lot.flavor:(int)Icon.Raw+(int)lot.stage,left,top,26);
                Text(left+32,top,200,26,ProductName(lot)+"   × "+lot.count,14,cream,true);
            }
            int put=game.PreviewPut();
            string prompt=f.grip.Present?put>0?"E   Włóż ziemniaka      LPM   Rzuć":"Skrzynia jest pełna":
                Offering?put>0?"E   Włóż wszystko z wiadra   × "+put+"      R   Lista":"Skrzynia jest pełna      R   Lista":"E   Zobacz listę i wybierz towar";
            Prompt(x+12,y+h-74,476,30,prompt,17,cream,true);
            Offer(Farm.Depot,"Większa skrzynia",x+12,y+h-40,476);
        }
    }
}
