using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The window of the shop: a bar on top with everything that can be opened, and below it
    // either the tree of upgrades or one of the pages for managing the farm.
    public sealed partial class Ranch
    {
        const int TreePage=0, FieldsPage=1, StaffPage=2, TownPage=3, TodayPage=4, FreshPage=5;
        static readonly string[] shopTabs={"Ulepszenia","Pola","Ludzie","Miasto","Dzisiaj","Od nowa"};
        static readonly int[] tabIcons={(int)Icon.Star,(int)Icon.Level+Farm.Compost,Farm.Worker,Farm.Fame,(int)Icon.Chart,(int)Icon.Golden};
        static readonly Color[] tabTints={Hex("FFC94F"),Hex("7CC04B"),Hex("F09A48"),Hex("D584B4"),Hex("7FA4EE"),Hex("EBC03A")};
        static readonly string[] tabHints={"","","Kto gdzie pracuje","Umowy na paczki i skup obierek","To da Ci najwięcej","Zacznij od nowa ze stałą premią"};
        const float LeftWidth=836, PageHeight=520, Gap=10;
        static readonly Color button=Hex("8A6A48"), green=Hex("3F7F24");
        int shopPage;
        bool starConfirm;

        void ShowPage(int page)
        {
            shopPage=page;
            starConfirm=false;
            if(page==TreePage) OpenTree();
        }
        bool PageOpen(int page) => page==TreePage || (page==FieldsPage?f.land>=3:page==StaffPage?shopChapter>=1 || AnyoneHired || f.stars>0:
            page==TownPage?f.FullLine:page==FreshPage?shopChapter>=5 || f.stars>0 || f.StarsAvailable>0:shopChapter>=1 || f.stars>0);
        // How many things on a page wait for the player.
        int Waiting(int page)
        {
            if(page==TreePage) return ReadyUpgrades();
            int n=0;
            if(page==TownPage) for(int i=0;i<Farm.ContractCount;i++) if(game.PacksFor(i)>0) n++;
            return n;
        }

        void Store()
        {
            if(shopPage==TreePage) TreeGui();
            ShopBar();
            if(panel!=Panel.Store || shopPage==TreePage) return;
            // The farm stays in view around a page.
            float x=width/2-603, y=TopBar+Mathf.Max(8,(height-TopBar-566)/2);
            var tint=tabTints[shopPage];
            Paint.Box(x-1,y+6,1208,562,new Color(0,0,0,.4f),20);
            Paint.Box(x,y,1206,558,line,18);
            Paint.Box(x+3,y+3,1200,552,Color.Lerp(tint,line,.16f),16);
            Paint.Box(x+8,y+8,1190,542,Color.Lerp(tint,cream,.62f),12);
            x+=32; y+=19;
            if(shopPage==StaffPage) { StaffItems(x,y); return; }
            float side=x+LeftWidth+16;
            switch(shopPage)
            {
                case TodayPage: TopItems(x,y); Side(side,y); Ledger(side+20,y+12); return;
                case TownPage: TownItems(x,y); Side(side,y); PeelPanel(side+20,y+12); return;
                case FieldsPage: SowingPlan(x,y); Side(side,y); FieldAdvice(side+20,y+12); return;
                case FreshPage:
                    FreshFarm(x,y);
                    // Buying a fresh farm rebuilds the world, so stop drawing the old one.
                    if(panel!=Panel.Store) return;
                    StarBoard(x,y+286);
                    Side(side,y);
                    Ledger(side+20,y+12);
                    return;
            }
        }
        static void Side(float x,float y) => Sheet(x,y,290,PageHeight,sheet,line,3);

        void ShopBar()
        {
            Paint.Box(0,0,width,TopBar,line,0);
            Paint.Box(0,0,width,TopBar-3,ink,0);
            float right=width-12;
            if(Button(right-52,9,52,46,"",true,brick,(int)Icon.Cross)) { sound.Click(); Open(Panel.Play); return; }
            PauseButton(right-110,9,52,46,"");
            string money=Zl(Mathf.Abs(shownCash-f.cash)<1?f.cash:Mathf.Round(shownCash));
            float wide=Mathf.Max(120,Paint.Width(money,27,true)+8), pace=game.Pace>.05?96:0, left=right-122-wide-44-pace;
            Card(left,9,wide+44+pace,46,dark);
            Symbol(Icon.Coin,left+5,12,40);
            Text(left+46,9,wide-4,45,money,27,yellow,true);
            if(pace>0) Text(left+40+wide,9,pace-4,45,"+"+(game.Pace<10?game.Pace.ToString("0.0",digits):Number(game.Pace))+" / s",14.5f,good,true,TextAnchor.MiddleRight);

            float x=12, room=(left-20)/shopTabs.Length;
            for(int i=0;i<shopTabs.Length;i++)
            {
                if(!PageOpen(i)) continue;
                bool on=shopPage==i;
                float tab=Mathf.Min(i==TreePage?158:126,room+(i==TreePage?14:-3));
                bool over=!on && Paint.Over(x,9,tab,46);
                Paint.Box(x,9,tab,46,line,13);
                Paint.Box(x+2.5f,11.5f,tab-5,41,on?tabTints[i]:over?Hex("7A5236"):Hex("5A3A25"),11);
                Symbol(tabIcons[i],x+6,14,35);
                Text(x+43,9,tab-50,45,shopTabs[i],16,on?bark:cream,true);
                int count=on?0:Waiting(i);
                if(count>0)
                {
                    Paint.Box(x+tab-20,4,25,25,line,12);
                    Paint.Box(x+tab-18,6,21,21,Hex("4E9A2B"),10);
                    Text(x+tab-20,4,25,24,count.ToString(),13.5f,Color.white,true,TextAnchor.MiddleCenter);
                }
                if(Paint.Click(x,9,tab,46) && !on) { ShowPage(i); sound.Click(); }
                x+=tab+5;
            }
            if(shopPage!=TreePage || noticeLeft>0) return;
            const string help="LPM   Kup, trzymaj: kupuj dalej    PPM   Przesuń widok    Spacja   Całe drzewko    Q   Wróć na farmę";
            float bar=PromptWidth(Pieces(help),14)+36;
            Card(width/2-bar/2,height-44,bar,36,dark);
            Prompt(width/2-bar/2+10,height-44,bar-20,35,help,14,cream,true);
        }
        static void PageTitle(float x,float y,int page,string title,string hint)
        {
            Symbol(tabIcons[page],x-2,y-3,38);
            Text(x+42,y,300,34,title,23,bark,true);
            float left=x+58+Paint.Width(title,23,true);
            Text(left,y+3,x+LeftWidth-left,32,hint,15,soft,true);
        }
        static void Strip(float x,float y,string label,Color color)
        {
            float wide=Mathf.Max(Paint.Width(label,12.5f,true),8.6f*label.Length)+18;
            Paint.Box(x,y,wide,24,line,7);
            Paint.Box(x+2,y+2,wide-4,20,color,5);
            Text(x,y,wide,23,label,12.5f,Color.white,true,TextAnchor.MiddleCenter);
        }
        static int TipBranch(Mission m) => m.goal==Goal.Workshop || m.goal==Goal.Station?Line:BranchOf(MissionKey(m));

        // The first page answers one question: what should I buy now?
        void TopItems(float x,float y)
        {
            PageTitle(x,y,TodayPage,"Co teraz kupić?",tabHints[TodayPage]);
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
            int key=TipKey(tip.buy), price=game.PriceOf(tip.buy), branch=TipBranch(tip.buy);
            bool afford=f.cash>=price;
            float h=big?200:102, art=big?176:78, pad=12;
            Sheet(x,y,w,h,sheet,big?yellow:line,big?5:3);
            Paint.Box(x+pad,y+pad,art,h-2*pad,Color.Lerp(branchTints[branch],cream,.3f),10);
            float size=big?160:70;
            Symbol(MissionIcon(tip.buy),x+pad+art/2-size/2,y+h/2-size/2,size);
            float left=x+pad+art+16, room=w-art-pad-30;
            if(big)
            {
                bool story=f.mission<Campaign.Count && tip.reason=="Cel kampanii";
                Strip(left,y+14,tip.reason.ToUpper(),story?brick:button);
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
        // What grows on every field, and whether the farmers may work there.
        void SowingPlan(float x,float y)
        {
            PageTitle(x,y,FieldsPage,"Co sadzić na polach","Od następnego sadzenia");
            if(f.Fields>1)
            {
                Text(x+LeftWidth-374,y,86,34,"Wszędzie",15,bark,true,TextAnchor.MiddleRight);
                for(int j=0;j<Farm.Varieties;j++)
                {
                    if(!Button(x+LeftWidth-280+j*94,y+1,90,34,Farm.Cultivar(j),true,button)) continue;
                    for(int r=0;r<f.Fields;r++) game.PlanCrop(r,j);
                    sound.Click();
                    Save(false);
                }
            }
            // More than twelve fields need smaller cards.
            int across=f.Fields>12?4:3;
            bool small=across==4;
            float w=(LeftWidth-(across-1)*Gap)/across, h=small?88:110;
            for(int r=0;r<f.Fields;r++)
            {
                float left=x+r%across*(w+Gap), top=y+46+r/across*(h+(small?6:Gap-1));
                Sheet(left,top,w,h,sheet,line);
                Text(left+12,top+5,90,30,"Pole "+(r+1),18,bark,true);
                int v=f.plantingPlan[r];
                if(!small) Text(left+98,top+5,w-172,30,f.manualField[r]?"tylko Ty":"rolnicy",14,f.manualField[r]?soft:green,true,TextAnchor.MiddleRight);
                if(Toggle(left+w-68,top+6,!f.manualField[r]) && game.ToggleField(r)) { sound.Click(); Save(false); }
                float each=(w-24)/Farm.Varieties;
                for(int j=0;j<Farm.Varieties;j++)
                    if(Button(left+12+each*j,top+(small?37:40),each-4,small?28:34,Farm.Cultivar(j),true,v==j?yellow:button) && game.PlanCrop(r,j))
                    { sound.Click(); Save(false); }
                int yield=Farm.BaseYield(v)+f.levels[Farm.Compost];
                Text(left+12,top+(small?65:78),w-24,small?20:24,(small?yield+1+" szt., ":yield+" szt., "+(yield+1)+" z nawozem, ")+
                    (Farm.BaseGrowth(v)/f.GrowthRate).ToString("0.#",digits)+" s",small?12.5f:14,soft,true);
            }
        }
        // The three kinds side by side, for choosing what to plant.
        void FieldAdvice(float x,float y)
        {
            Heading((int)Icon.Raw,x,y,"Odmiany");
            for(int j=0;j<Farm.Varieties;j++)
            {
                float top=y+50+j*112;
                float grow=Farm.BaseGrowth(j)/f.GrowthRate;
                int crop=Farm.BaseYield(j)+f.levels[Farm.Compost];
                Paint.Box(x,top,250,102,Hex("F0D9A8"),11);
                Text(x+14,top+5,222,28,Farm.Cultivar(j),19,bark,true);
                Text(x+14,top+34,120,24,"Plon",14.5f,soft,true);
                Text(x+100,top+34,136,24,crop+" szt.",16,bark,true,TextAnchor.MiddleRight);
                Text(x+14,top+56,120,24,"Rośnie",14.5f,soft,true);
                Text(x+100,top+56,136,24,grow.ToString("0.#",digits)+" s",16,bark,true,TextAnchor.MiddleRight);
                Text(x+14,top+77,120,22,"Na minutę",13.5f,soft,true);
                Text(x+100,top+77,136,22,(crop*60/grow).ToString("0.#",digits)+" szt.",14,green,true,TextAnchor.MiddleRight);
            }
            Paragraph(x,y+396,250,100,"Włącznik przy polu decyduje, czy mogą tam pracować rolnicy.",14,soft);
        }
    }
}
