using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The card beside the chosen node: what it is, what the next level changes, the price,
    // and the switches of a thing that works on its own.
    public sealed partial class Ranch
    {
        static readonly string[] goodsNames={"Wszystko","Towar","Ziemniaki"};
        // Things that can be paused.
        static readonly int[] switched={Farm.Lane,Farm.Intake,Farm.Courier,Farm.Surplus,Farm.Kiosk,Farm.Starch,Farm.Drone,Farm.Guard,Farm.Cargo,Farm.Hives};
        const float CardWidth=336;

        // Right, left, below or above the node.
        Rect CardAt(int i,int side,float h)
        {
            float reach=(Disc+24)*zoom, nx=ScreenX(nodes[i].x), ny=ScreenY(nodes[i].y);
            float x=side==0?nx+reach:side==1?nx-reach-CardWidth:nx-CardWidth/2, y=side<2?ny-h*.42f:side==2?ny+110*zoom:ny-reach-h;
            return new Rect(Mathf.Clamp(x,8,width-CardWidth-8),Mathf.Clamp(y,TopBar+8,Mathf.Max(TopBar+8,height-h-50)),CardWidth,h);
        }
        // The side where the card hides the least, above all nothing that could be bought right now.
        int BestSide(int i,float h)
        {
            int best=0;
            float least=float.MaxValue;
            for(int side=0;side<4;side++)
            {
                var at=CardAt(i,side,h);
                float cost=side*.1f;
                for(int n=0;n<nodes.Length;n++)
                {
                    if(!shown[n]) continue;
                    // The node itself counts with its name and price.
                    float r=Disc*(n==i?1.15f:.8f)*zoom, below=n==i?86*zoom:r, nx=ScreenX(nodes[n].x), ny=ScreenY(nodes[n].y);
                    if(nx<at.x-r || nx>at.xMax+r || ny<at.y-below || ny>at.yMax+r) continue;
                    int key=nodes[n].key;
                    cost+=n==i?40:IsGoal(key)?6:!Unlocked(key)?.4f:CanBuy(key)?3:1;
                }
                if(cost<least) { least=cost; best=side; }
            }
            return best;
        }
        void TreeCard(int i)
        {
            var node=nodes[i];
            int key=node.key, rank=RankOf(key), max=MaxOf(key);
            bool open=Unlocked(key), full=rank>=max, station=IsStation(key), flavor=IsFlavor(key), mine=flavor && f.recipes[key-FirstFlavor];
            string need=open?NeedOf(key):"", gift=open && !station && max>1?Milestone(key,out int level):Nothing(out level);
            var tint=branchTints[node.branch];
            float more=open?ExtraHeight(key):0, about=Mathf.CeilToInt(Paint.Width(AboutOf(key),15,false)/(CardWidth-44))*20;
            float h=72+about+14+(open?92:0)+(gift!=""?28:0)+62+more;

            if(cardFor!=i) { cardFor=i; cardSide=BestSide(i,h); }
            card=CardAt(i,cardSide,h);
            float x=card.x, y=card.y;

            const float inner=CardWidth-32;
            Paint.Box(x-1,y+5,CardWidth+2,h+3,new Color(0,0,0,.4f),18);
            Paint.Box(x,y,CardWidth,h,line,17);
            Paint.Box(x+3,y+3,CardWidth-6,h-6,sheet,14);
            Paint.Box(x+3,y+3,CardWidth-6,60,Color.Lerp(tint,line,.12f),14);
            Paint.Box(x+3,y+36,CardWidth-6,27,Color.Lerp(tint,line,.12f),0);
            Paint.Box(x+12,y+9,48,48,cream,12);
            Symbol(key,x+13,y+10,46);
            Embossed(x+70,y+6,CardWidth-84,30,TitleOf(key),20,cream);
            Text(x+70,y+33,CardWidth-84,22,!open?"zamknięte":station?"nowa maszyna przy taśmie":flavor?mine?"masz ten przepis":"przepis":
                key==LandCard?"masz "+rank+" z "+max:max==1?rank>0?"kupione":"kupujesz raz":rank==0?"jeszcze nie masz":"poziom "+rank+" z "+max,14.5f,new Color(1,.96f,.86f,.86f),true);
            float left=x+16, at=y+72;
            Paragraph(left,at,inner,about+6,AboutOf(key),15,soft);
            at+=about+14;

            if(open)
            {
                // Now and after, in the biggest letters of the card.
                string now=station?Money(f.MadePrice(rules,95)):flavor?Effect(key,1):Effect(key,rank), then=station?key==f.steps?Money(f.MadePrice(rules,95)+game.StationGain):"":flavor || full?"":Effect(key,rank+1);
                Paint.Box(left,at,inner,84,Hex("F4E2B8"),12);
                if(then=="") Text(left+8,at+12,inner-16,38,now,26,green,true,TextAnchor.MiddleCenter);
                else
                {
                    const float half=inner/2-20;
                    Text(left+6,at+4,half,18,"teraz",12.5f,soft,true,TextAnchor.MiddleCenter);
                    Text(left+inner/2+14,at+4,half,18,"po zakupie",12.5f,green,true,TextAnchor.MiddleCenter);
                    Text(left+6,at+19,half,36,now,22,soft,true,TextAnchor.MiddleCenter);
                    Symbol(Icon.Next,left+inner/2-15+2*Mathf.Sin(treeAge*6),at+22,30);
                    Text(left+inner/2+14,at+19,half,36,then,25,green,true,TextAnchor.MiddleCenter);
                }
                Text(left+8,at+57,inner-16,22,Measure(key),13.5f,soft,true,TextAnchor.MiddleCenter);
                at+=92;
            }
            if(gift!="")
            {
                Symbol(Icon.Star,left-2,at-2,24);
                Text(left+26,at-1,inner-26,22,(level==1?"":"Poziom "+level+": ")+gift,13.5f,bark,true);
                at+=28;
            }

            // The bottom row says what a click does.
            if(!open) Tag(left,at,inner,"Otworzy się w rozdziale "+(unlocks[key]+1),fold,soft);
            else if(mine) { if(f.flavor==key-FirstFlavor) Tag(left,at,inner,"Ten smak teraz robisz",Hex("F6DC93"),bark); else Tag(left,at,inner,"Kliknij, żeby go produkować",yellow,bark); }
            else if(full) Tag(left,at,inner,max==1?"Kupione":"Najwyższy poziom",Hex("CFE3AF"),green);
            else if(need!="") Tag(left,at,inner,"Najpierw: "+need,Hex("E6D3AC"),brick);
            else if(CanBuy(key)) Tag(left,at,inner,"Kup za "+Zl(CostOf(key))+(max-rank>1 && rank>0?"   •   trzymaj, by kupować dalej":""),leaf,Color.white);
            else Savings(left,at,inner,50,CostOf(key));
            if(open) Extras(key,left,at+60,inner);
        }
        static string Nothing(out int level) { level=0; return ""; }
        static void Tag(float x,float y,float w,string label,Color color,Color text)
        {
            Paint.Box(x,y,w,50,color,12);
            Text(x+8,y,w-16,49,label,18,text,true,TextAnchor.MiddleCenter);
        }
        // Fills up like a piggy bank until the player can afford it.
        void Savings(float x,float y,float w,float h,int cost)
        {
            Paint.Box(x,y,w,h,Hex("B99763"),10);
            Paint.Box(x+2,y+2,w-4,h-4,fold,8);
            float part=Mathf.Clamp01((float)f.cash/cost)*(w-4);
            if(part>10) Paint.Box(x+2,y+2,part,h-4,Hex("F2CE77"),8);
            bool two=h>45;
            Text(x+6,y+(two?3:0),w-12,two?h/2:h-1,Zl(cost),two?19:15,bark,true,TextAnchor.MiddleCenter);
            if(!two) return;
            // How long that will take at the present income.
            double wait=game.Pace>.05?(cost-f.cash)/game.Pace:-1;
            Text(x+6,y+h/2+1,w-12,h/2-5,"brakuje "+Zl(cost-f.cash)+(wait>0 && wait<3600?"   •   około "+(wait<90?Mathf.CeilToInt((float)wait)+" s":Mathf.CeilToInt((float)wait/60)+" min"):""),14,soft,true,TextAnchor.MiddleCenter);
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

        bool Switched(int key) => System.Array.IndexOf(switched,key)>=0;
        float ExtraHeight(int key)
        {
            if(key==LandCard) return f.land>=3?54:0;
            if(key<0 || key>=FirstLevel || !f.owns[key]) return 0;
            return key==Farm.Driver?112:key==Farm.Worker || Farm.IsHire(key)?54:Switched(key)?54:0;
        }
        void Extras(int key,float x,float y,float w)
        {
            if(ExtraHeight(key)<=0) return;
            if(key==LandCard)
            {
                if(Button(x,y,w,44,"Co sadzić na polach",true,button,(int)Icon.Level+Farm.Compost)) { ShowPage(FieldsPage); sound.Click(); }
                return;
            }
            if(key==Farm.Driver)
            {
                Text(x,y-3,w,20,"Co wozi do miasta",13,soft,true,TextAnchor.MiddleCenter);
                for(int i=0;i<goodsNames.Length;i++)
                    if(Button(x+i*(w+4)/3,y+18,(w-8)/3,36,goodsNames[i],true,f.truckGoods==i?yellow:button) && game.ChooseGoods(i))
                    { sound.Click(); Save(false); }
                y+=60;
            }
            if(!Switched(key))
            {
                if(Button(x,y,w,44,"Praca i przerwy   (K)",true,button,Farm.Worker)) { ShowPage(StaffPage); sound.Click(); }
                return;
            }
            bool on=key==Farm.Courier?f.autoCourier:key==Farm.Intake?f.autoIntake:f.Active(key);
            Paint.Box(x,y,w,46,Hex("F4E2B8"),10);
            Text(x+12,y,w-86,45,on?DeviceLabel(key):"Pauza",14.5f,on?green:soft,true);
            if(Toggle(x+w-68,y+8,on) && game.ToggleDevice(key)) { sound.Click(); Save(false); }
        }
    }
}
