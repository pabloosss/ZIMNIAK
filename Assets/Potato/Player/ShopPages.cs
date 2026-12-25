using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // The window under Q: a bar on top with everything that can be opened, and below it
    // either the tree of upgrades or a page about people, the town or a fresh farm.
    public sealed partial class Ranch
    {
        const int TreePage=0, StaffPage=1, TownPage=2, FreshPage=3;
        static readonly string[] shopTabs={"Ulepszenia","Ludzie","Miasto","Od nowa"};
        static readonly int[] tabIcons={(int)Icon.Rise,Farm.Worker,Farm.Fame,(int)Icon.Golden};
        static readonly Color[] tabTints={Hex("FFC94F"),Hex("F09A48"),Hex("D584B4"),Hex("EBC03A")};
        const float PageWidth=1142, PageHeight=520, Gap=11;
        static readonly Color button=Hex("8A6A48"), green=Hex("3F7F24");
        int shopPage;
        bool starConfirm;

        void ShowPage(int page)
        {
            shopPage=page;
            starConfirm=false;
            if(page==TreePage) OpenTree();
        }
        bool PageOpen(int page) => page==TreePage || (page==StaffPage?shopChapter>=1 || AnyoneHired || f.stars>0:
            page==TownPage?f.FullLine:shopChapter>=5 || f.stars>0 || f.StarsAvailable>0);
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
            Paint.Box(x-1,y+6,1208,562,new Color(0,0,0,.4f),24);
            Paint.Box(x,y,1206,558,line,22);
            Paint.Box(x+4,y+4,1198,550,tint,19);
            Paint.Box(x+12,y+12,1182,534,Color.Lerp(tint,cream,.7f),13);
            x+=32; y+=19;
            if(shopPage==StaffPage) StaffItems(x,y);
            else if(shopPage==TownPage) TownItems(x,y);
            else FreshFarm(x,y);
        }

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
            if(pace>0) Text(left+40+wide,9,pace-4,45,"+"+(game.Pace<10?game.Pace.ToString("0.0",digits):Number(game.Pace))+L(" / s"),14.5f,good,true,TextAnchor.MiddleRight);

            float x=12;
            for(int i=0;i<shopTabs.Length;i++)
            {
                if(!PageOpen(i)) continue;
                bool on=shopPage==i;
                float tab=i==TreePage?172:138;
                bool over=!on && Paint.Over(x,9,tab,46);
                Paint.Box(x,9,tab,46,line,15);
                Paint.Box(x+2.5f,11.5f,tab-5,41,on?tabTints[i]:over?Hex("7A5236"):Hex("5A3A25"),13);
                Symbol(tabIcons[i],x+8,13,37);
                Text(x+49,9,tab-56,45,shopTabs[i],17.5f,on?bark:cream,true);
                int count=on?0:Waiting(i);
                if(count>0)
                {
                    Paint.Box(x+tab-20,4,25,25,line,12);
                    Paint.Box(x+tab-18,6,21,21,brick,10);
                    Text(x+tab-20,4,25,24,count.ToString(),13.5f,Color.white,true,TextAnchor.MiddleCenter);
                }
                if(Paint.Click(x,9,tab,46) && !on) { ShowPage(i); sound.Click(); }
                x+=tab+6;
            }
            if(shopPage!=TreePage || noticeLeft>0) return;
            const string help="LPM   Kup, trzymaj: kupuj dalej     PPM   Przesuń     Q   Wróć";
            float bar=PromptWidth(Pieces(help),14)+36;
            Pill(width/2-bar/2,height-42,bar,34);
            Prompt(width/2-bar/2+18,height-42,bar-30,33,help,14,cream);
        }
        static void PageTitle(float x,float y,int page,string title)
        {
            Symbol(tabIcons[page],x-4,y-6,44);
            Text(x+46,y,500,34,title,25,bark,true);
        }
    }
}
