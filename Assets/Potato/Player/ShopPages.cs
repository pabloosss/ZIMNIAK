using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The window of the shop. A row of coloured departments on top, big tiles on labelled shelves
    // on the left, and one panel on the right that explains the chosen tile and sells it.
    public sealed partial class Ranch
    {
        const float LeftWidth=836, PageHeight=520, Gap=10;
        static readonly Color button=Hex("8A6A48"), green=Hex("3F7F24");
        readonly int[] chosen=new int[shopTabs.Length];
        bool sowing, starConfirm;

        void ShowPage(int page)
        {
            shopPage=page;
            sowing=starConfirm=false;
            chosen[page]=-1;
        }
        // The goal of the campaign first, then what can be bought, then the first tile.
        int Chosen()
        {
            var keys=catalog[shopPage];
            int now=chosen[shopPage];
            if(System.Array.IndexOf(keys,now)>=0 && Listed(now)) return now;
            now=System.Array.Find(keys,key=>IsGoal(key) && Listed(key));
            if(!IsGoal(now) || !Listed(now)) now=-1;
            if(now<0 && shopPage==FlavorPage) now=FirstFlavor+f.flavor;
            foreach(int key in keys) if(now<0 && Listed(key) && CanBuy(key)) now=key;
            foreach(int key in keys) if(now<0 && Listed(key)) now=key;
            return chosen[shopPage]=now;
        }

        void Store()
        {
            float x=width/2-603,y=height/2-368;
            Paint.Picture(Art.Shop,x,y,1206,736);
            // The picture has sheets for another window. Here the wood shows instead.
            Paint.Box(x+17,y+116,1172,604,Hex("6B4122"),14);
            Symbol(Icon.Shop,x+34,y+61,52);
            Embossed(x+94,y+60,330,52,"Sklep",32,cream);
            Bar(x+446,y+79,200,17,(float)f.mission/Campaign.Count,good);
            Embossed(x+656,y+66,180,42,"Kampania "+f.mission+" / "+Campaign.Count,17,cream);
            Card(x+836,y+62,200,50,ink);
            Symbol(Icon.Coin,x+842,y+65,43);
            Text(x+890,y+62,142,49,Zl(f.cash),25,yellow,true);
            PauseButton(x+1045,y+62,62,48,"");
            if(Button(x+1114,y+62,62,48,"",true,brick,(int)Icon.Cross)) { Open(Panel.Play); return; }
            ShopTabs(x+24,y+122);
            var tint=tabTints[shopPage];
            Paint.Box(x+22,y+172,1162,544,line,14);
            Paint.Box(x+25,y+175,1156,538,Color.Lerp(tint,line,.16f),12);
            Paint.Box(x+29,y+179,1148,530,Color.Lerp(tint,cream,.62f),10);
            x+=38; y+=184;
            if(shopPage==StaffPage) { StaffItems(x,y); return; }
            float side=x+LeftWidth+16;
            if(f.steps<StepFor(shopPage)) { StationOffer(x,y); Side(side,y); Ledger(side+20,y+12); return; }
            switch(shopPage)
            {
                case TopPage: TopItems(x,y); Side(side,y); Ledger(side+20,y+12); return;
                case TownPage: TownItems(x,y); Side(side,y); PeelPanel(side+20,y+12); return;
                case FreshPage:
                    FreshFarm(x,y);
                    // Buying a fresh farm rebuilds the world, so stop drawing the old one.
                    if(panel!=Panel.Store) return;
                    StarBoard(x,y+286);
                    break;
                default:
                    if(shopPage==FieldPage && sowing) SowingPlan(x,y);
                    else Shelves(x,y);
                    if(shopPage==FlavorPage) MarketBoards(x,y+300);
                    if(shopPage==DronePage) FleetBoard(x,y+300);
                    break;
            }
            Side(side,y);
            Detail(Chosen(),side,y);
        }
        static void Side(float x,float y) => Sheet(x,y,290,PageHeight,sheet,line,3);

        void ShopTabs(float x,float y)
        {
            int goal=MissionPage(goalNow), next=-1;
            const float wide=126;
            for(int i=0;i<shopTabs.Length;i++)
            {
                if(!PageOpen(i))
                {
                    if(next<0 || opensWith[i]<next) next=opensWith[i];
                    continue;
                }
                bool open=shopPage==i, over=!open && Paint.Over(x,y,wide,50);
                float top=open?y-3:y+4;
                var tint=tabTints[i];
                // The open tab reaches the page below.
                Paint.Box(x,top,wide,open?66:52,line,12);
                Paint.Box(x+3,top+3,wide-6,open?66:52,Color.Lerp(tint,line,open?.0f:over?.1f:.28f),10);
                Symbol(tabIcons[i],x+5,top+7,open?38:35);
                int count=Affordable(i);
                float room=wide-(open?50:51)-(count>0 && !open?10:0);
                if(open) Text(x+44,top+1,room,48,shopTabs[i],16,bark,true);
                else Embossed(x+41,top+1,room,48,shopTabs[i],15,cream);
                if(count>0 && !open)
                {
                    Paint.Box(x+wide-25,top-5,27,27,line,13);
                    Paint.Box(x+wide-22.5f,top-2.5f,22,22,i==goal?brick:leaf,11);
                    Text(x+wide-25,top-5,27,26,count.ToString(),14.5f,Color.white,true,TextAnchor.MiddleCenter);
                }
                if(Paint.Click(x,top,wide,50) && !open) { ShowPage(i); sound.Click(); }
                x+=wide+3;
            }
            if(next<0) return;
            Symbol(Icon.Lock,x+6,y+12,28);
            Paragraph(x+38,y+9,112,38,"Nowy dział\nw rozdziale "+(next+1),13,muted);
        }
        static void PageTitle(float x,float y,int page,string title,string hint)
        {
            Symbol(tabIcons[page],x-2,y-3,38);
            Text(x+42,y,300,34,title,23,bark,true);
            float left=x+58+Paint.Width(title,23,true);
            Text(left,y+3,x+LeftWidth-left,32,hint,15,soft,true);
        }

        // Shelves of one row stand side by side. All tiles on a page have the same size.
        void Shelves(float x,float y)
        {
            PageTitle(x,y,shopPage,shopTabs[shopPage],tabHints[shopPage]);
            var page=shelves[shopPage];
            int rows=page[page.Length-1].row+1, most=4;
            for(int row=0;row<rows;row++)
            {
                int n=0;
                foreach(var shelf in page) if(shelf.row==row) n+=shelf.keys.Length;
                most=Mathf.Max(most,n);
            }
            float wide=Mathf.Min(196,(LeftWidth-Gap*(most-1))/most), tall=rows==1?224:204;
            int now=Chosen();
            for(int row=0;row<rows;row++)
            {
                float left=x, top=y+42+row*(tall+36);
                foreach(var shelf in page)
                {
                    if(shelf.row!=row) continue;
                    int shown=0, later=-1;
                    float from=left;
                    foreach(int key in shelf.keys)
                    {
                        if(!Listed(key))
                        {
                            if(!Unlocked(key) && (later<0 || unlocks[key]<later)) later=unlocks[key];
                            continue;
                        }
                        ShopTile(key,left,top+26,wide,tall,key==now);
                        left+=wide+Gap;
                        shown++;
                    }
                    if(later>=0)
                    {
                        // One empty place promises more, the rest stays out of sight.
                        Paint.Box(left,top+26,wide,tall,new Color(.35f,.2f,.08f,.13f),12);
                        Symbol(Icon.Lock,left+wide/2-20,top+26+tall/2-44,40);
                        Text(left+6,top+30+tall/2,wide-12,24,"rozdział "+(later+1),14.5f,soft,true,TextAnchor.MiddleCenter);
                        left+=wide+Gap;
                    }
                    Text(from+4,top,left-from-12,25,shelf.name,16,bark,true);
                    Paint.Box(from,top+26+tall+3,left-from-Gap,5,Hex("8B5A2E"),3);
                    left+=12;
                }
            }
        }
        // The picture, the name, the level and the price. Everything else is in the panel.
        void ShopTile(int key,float x,float y,float w,float h,bool on)
        {
            int rank=RankOf(key), max=MaxOf(key);
            bool full=rank>=max, station=IsStation(key), locked=NeedOf(key)!="", buy=CanBuy(key), wanted=IsGoal(key);
            bool over=Paint.Over(x,y,w,h), slow=!station && key<Farm.Machines && game.Bottleneck()==key;
            var tint=tabTints[shopPage];
            if(on) Paint.Box(x-5,y-5,w+10,h+11,yellow,16);
            Sheet(x,y,w,h,over || on?Color.white:sheet,line,3);
            float art=h-104;
            Paint.Box(x+7,y+7,w-14,art,locked || full?Hex("D8CBB2"):Color.Lerp(tint,cream,.3f),9);
            float size=Mathf.Min(w-34,art-(over?4:12));
            Paint.Symbol(key,x+w/2-size/2,y+7+art/2-size/2,size,new Color(1,1,1,locked?.4f:full?.75f:1));
            if(rank==0 && !locked && !IsFlavor(key)) Ribbon(x-4,y+12,station?"MASZYNA":"NOWE",leaf);
            if(slow) Ribbon(x-4,y+12,"TU SIĘ KORKUJE",brick);
            if(wanted) Symbol(Icon.Goal,x+w-37,y+4,34);
            float text=y+art+11;
            Text(x+6,text,w-12,25,TitleOf(key),16,bark,true,TextAnchor.MiddleCenter);
            if(IsFlavor(key))
            {
                int i=key-FirstFlavor;
                Text(x+6,text+24,w-12,22,i>0 && f.Trend==i?"moda dnia +50%":Money(f.PackPrice(rules,100,i))+" za paczkę",13.5f,i>0 && f.Trend==i?brick:green,true,TextAnchor.MiddleCenter);
            }
            else if(key==LandCard) Text(x+6,text+24,w-12,22,"masz "+rank+" z "+max,13.5f,soft,true,TextAnchor.MiddleCenter);
            else if(station) Text(x+6,text+24,w-12,22,locked?"później":"do kupienia",13.5f,soft,true,TextAnchor.MiddleCenter);
            else if(max>1)
            {
                Bar(x+14,text+29,w-68,12,(float)rank/max,full?leaf:tint);
                Text(x+w-52,text+24,44,22,rank+" / "+max,13,soft,true,TextAnchor.MiddleRight);
            }
            else Text(x+6,text+24,w-12,22,rank>0?"kupione":"jeden raz",13.5f,soft,true,TextAnchor.MiddleCenter);
            float foot=y+h-41;
            if(IsFlavor(key) && f.flavor==key-FirstFlavor) Tag(x+10,foot,w-20,"Produkujesz",tint,bark);
            else if(full) Tag(x+10,foot,w-20,IsFlavor(key)?"Masz przepis":"Najwyższy poziom",Hex("CFE3AF"),green);
            else if(locked) Tag(x+10,foot,w-20,"zamknięte",Hex("D8CBB2"),soft);
            else Tag(x+10,foot,w-20,Zl(CostOf(key)),buy?leaf:Hex("E6D3AC"),buy?Color.white:soft);
            if(Paint.Click(x,y,w,h) && !on) { chosen[shopPage]=key; sound.Click(); }
        }
        static void Tag(float x,float y,float w,string label,Color color,Color text)
        {
            Paint.Box(x,y,w,33,color,9);
            Text(x+6,y,w-12,32,label,16.5f,text,true,TextAnchor.MiddleCenter);
        }
        static void Ribbon(float x,float y,string label,Color color)
        {
            float wide=Mathf.Max(Paint.Width(label,12.5f,true),8.6f*label.Length)+18;
            Paint.Box(x,y,wide,24,line,7);
            Paint.Box(x+2,y+2,wide-4,20,color,5);
            Text(x,y,wide,23,label,12.5f,Color.white,true,TextAnchor.MiddleCenter);
        }

        // The first page answers one question: what should I buy now?
        void TopItems(float x,float y)
        {
            PageTitle(x,y,TopPage,"Co teraz kupić?",tabHints[TopPage]);
            if(tips.Count==0) Text(x+8,y+60,LeftWidth-16,60,"Na razie nic więcej nie trzeba kupować.",20,soft,true,TextAnchor.MiddleCenter);
            for(int i=0;i<tips.Count;i++) if(TipCard(i,i==0?x:x+(i-1)*(LeftWidth/2+Gap/2),i==0?y+44:y+254,i==0?LeftWidth:LeftWidth/2-Gap/2,i==0)) return;
            Card(x,y+366,LeftWidth,154,dark);
            Text(x+16,y+369,400,24,"Tak działa teraz Twoja farma",15.5f,yellow,true);
            Text(x+LeftWidth-264,y+369,248,24,"Tab pokaże więcej",13.5f,muted,true,TextAnchor.MiddleRight);
            FarmFlow(x+12,y+393,LeftWidth-24);
        }
        // One big offer and two smaller ones. True when the click has bought it.
        bool TipCard(int i,float x,float y,float w,bool big)
        {
            var tip=tips[i];
            int key=TipKey(tip.buy), price=game.PriceOf(tip.buy), page=Mathf.Max(0,MissionPage(tip.buy));
            bool afford=f.cash>=price;
            float h=big?200:102, art=big?176:78, pad=12;
            Sheet(x,y,w,h,sheet,big?yellow:line,big?5:3);
            Paint.Box(x+pad,y+pad,art,h-2*pad,Color.Lerp(tabTints[page],cream,.3f),10);
            float size=big?160:70;
            Symbol(MissionIcon(tip.buy),x+pad+art/2-size/2,y+h/2-size/2,size);
            float left=x+pad+art+16, room=w-art-pad-30;
            if(big)
            {
                bool story=f.mission<Campaign.Count && tip.reason=="Cel kampanii";
                Ribbon(left,y+14,tip.reason.ToUpper(),story?brick:button);
                Text(left,y+42,room,38,TipTitle(tip.buy),27,bark,true);
                Text(left,y+80,room,26,TipHint(tip.buy),16,soft,true);
                if(key>=0) Change(key,RankOf(key),left,y+130,room-240,26);
                if(afford) return Button(x+w-232,y+122,214,62,"Kup za "+Zl(price),true,leaf,(int)Icon.Coin) && BuyTip(i);
                Savings(x+w-232,y+122,214,60,price);
                return false;
            }
            Text(left,y+9,room,20,tip.reason,13,soft,true);
            Text(left,y+28,room,27,TipTitle(tip.buy),17.5f,bark,true);
            if(key>=0) Change(key,RankOf(key),left,y+59,room-128,15);
            if(afford) return Button(x+w-132,y+57,120,35,Zl(price),true,leaf) && BuyTip(i);
            Savings(x+w-132,y+57,120,33,price);
            return false;
        }
        // Fills up like a piggy bank until the player can afford it.
        void Savings(float x,float y,float w,float h,int cost)
        {
            Paint.Box(x,y,w,h,Hex("B99763"),10);
            Paint.Box(x+2,y+2,w-4,h-4,fold,8);
            float part=Mathf.Clamp01((float)f.cash/cost)*(w-4);
            if(part>10) Paint.Box(x+2,y+2,part,h-4,Hex("F2CE77"),8);
            bool two=h>45;
            Text(x+6,y+(two?4:0),w-12,two?h/2:h-1,Zl(cost),two?20:15,bark,true,TextAnchor.MiddleCenter);
            if(two) Text(x+6,y+h/2+2,w-12,h/2-6,"brakuje "+Zl(cost-f.cash),14,soft,true,TextAnchor.MiddleCenter);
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
