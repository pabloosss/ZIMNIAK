using System.Collections.Generic;
using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // The family chronicle: grandpa's keepsakes, achievements and statistics, plus the ending in his cellar.
    public sealed partial class Ranch
    {
        static readonly string[] chapters={"Pamiątki","Osiągnięcia","Statystyki"};
        static readonly Icon[] chapterIcons={Icon.Key,Icon.Medal,Icon.Chart};
        int chronicle, pickedUp=-1, chosenKeepsake, endingStep;
        float chronicleClock, medalTime, endingIn, endingTime;
        readonly Queue<(int icon,string title,string text)> medals=new Queue<(int,string,string)>();
        static readonly Color handInk=Hex("2B3A67");
        static readonly string[] farewell=
        {
            "No i znalazło się wszystko.",
            "Dwanaście drobiazgów i jedno porządne gospodarstwo. Wiedziałem, że kto pozbiera moje graty z całego podwórka, ten zadba też o ziemniaki.",
            "Na półce leży ostatnia strona przepisu babci. Sekret jest prosty: dobry ziemniak, gorący olej i ani trochę pośpiechu.",
            "Przepis jest teraz Twój. Możesz mi za to postawić pomnik, byle nieduży.",
            "A pole dalej czeka. Ono zawsze czeka."
        };

        void WatchChronicle(float dt)
        {
            // Cards wait until every window is closed.
            if(panel==Panel.Play) medalTime=Mathf.Max(0,medalTime-dt);
            if(panel==Panel.Play && medalTime<=0 && medals.Count>0)
            {
                medal=medals.Dequeue();
                medalTime=MedalLength;
                sound.Store();
            }
            if(endingIn>0 && (endingIn-=dt)<=0) StartEnding();
            chronicleClock-=dt;
            if(chronicleClock>0) return;
            chronicleClock=.8f;
            int found=game.EarnedKeepsake();
            if(found>=0)
            {
                medals.Enqueue(((int)Icon.Keepsake+found,L("Pamiątka: ")+L(Keepsakes.At(found).name),L("Ceny towaru +")+L(Percent(Farm.KeepsakeBonus))+L(". Kronika czeka w menu pod Esc.")));
                chosenKeepsake=found;
                Save(false);
            }
            // An older save may complete many at once. They come one after another.
            int feat=game.NewFeat();
            if(feat>=0) medals.Enqueue(((int)Icon.Medal,Feats.At(feat).name,Feats.At(feat).hint));
        }
        const float MedalLength=4.6f;
        (int icon,string title,string text) medal;
        static string Percent(double part) => System.Math.Round(part*100)+"%";

        // Slides in from the right, below the wallet.
        void MedalCard()
        {
            if(medalTime<=0) return;
            float slide=Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min(medalTime,MedalLength-medalTime)*3.2f));
            const float w=344;
            float x=width-16-w*slide+(1-slide)*30, y=232;
            Pill(x+30,y+3,w-30,62);
            Token(medal.icon,x,y,68,yellow);
            Text(x+80,y+6,w-98,30,medal.title,18,yellow,true);
            Text(x+80,y+34,w-98,24,medal.text,13.5f,cream);
        }

        void PickUp(int i)
        {
            if(!game.PickKeepsake(i)) return;
            pickedUp=chosenKeepsake=i;
            yard.Sparkle(yard.keepsakes[i].transform.position,.8f);
            sound.Store();
            Save(false);
            Open(Panel.Found);
        }
        void UseVault()
        {
            if(game.OpenVault())
            {
                yard.OpenCellar();
                sound.Store();
                endingIn=2.6f;
                Save(false);
                return;
            }
            if(f.vault) { StartEnding(); return; }
            chronicle=0;
            Open(Panel.Chronicle);
        }
        void StartEnding()
        {
            endingIn=0;
            endingStep=0;
            endingTime=0;
            Open(Panel.Ending);
        }

        void Found()
        {
            const float w=640, h=580;
            float x=width/2-w/2, y=height/2-h/2;
            var item=Keepsakes.At(pickedUp);
            Paint.Picture(Art.Letter,x,y,w,h);
            Symbol((int)Icon.Keepsake+pickedUp,x+w/2-80,y+48,160);
            Text(x+60,y+214,w-120,48,item.name,32,bark,true,TextAnchor.MiddleCenter);
            Paint.Written(x+82,y+276,w-164,"„"+L(item.note)+"”",29,handInk);
            Text(x+60,y+h-142,w-120,28,L("Pamiątka ")+f.KeepsakeCount+L(" z ")+Keepsakes.Count+L("   •   ceny towaru z taśmy +")+L(Percent(Farm.KeepsakeBonus)),17,soft,true,TextAnchor.MiddleCenter);
            if(Button(x+w/2-230,y+h-98,220,50,"Zachowaj",true,true,(int)Icon.Check)) { sound.Click(); Open(Panel.Play); return; }
            if(Button(x+w/2+10,y+h-98,220,50,"Kronika",true,sprout,(int)Icon.Book)) { sound.Click(); chronicle=0; Open(Panel.Chronicle); }
        }

        void ChronicleWindow()
        {
            // The boxes match the shop in Tools/ui/build.js.
            float x=width/2-603,y=height/2-368;
            Paint.Picture(Art.Shop,x,y,1206,736);
            Symbol(Icon.Book,x+34,y+61,52);
            Embossed(x+94,y+60,500,52,"Kronika rodzinna",30,cream);
            PauseButton(x+1045,y+62,62,48,"");
            if(Button(x+1114,y+62,62,48,"",true,brick,(int)Icon.Cross)) { Open(Panel.Play); return; }
            var page=Hex("F7E6C2");
            for(int i=0;i<chapters.Length;i++)
            {
                float left=x+28, top=y+128+i*60;
                bool open=chronicle==i, over=!open && Paint.Over(left,top,164,54);
                Paint.Box(left,top,open?184:164,54,line,12);
                Paint.Box(left+2.5f,top+2.5f,open?179:159,49,open?page:over?Hex("9A6536"):Hex("74451F"),10);
                if(open) Paint.Box(left+168,top+2.5f,19,49,page,0);
                Symbol(chapterIcons[i],left+7,top+6,42);
                Text(left+54,top,106,54,chapters[i],15.5f,open?bark:cream,true);
                if(Paint.Click(left,top,164,54) && !open) { chronicle=i; sound.Click(); }
            }
            if(chronicle==0) KeepsakePage(x+218,y+130,x+918);
            else if(chronicle==1) FeatPage(x+218,y+130,x+918);
            else StatPage(x+218,y+130,x+918);
        }

        void KeepsakePage(float x,float y,float side)
        {
            const float w=160, h=184;
            for(int i=0;i<Keepsakes.Count;i++)
            {
                bool has=f.Has(i), chosen=i==chosenKeepsake;
                float left=x+4+i%4*(w+8), top=y+4+i/4*(h+9);
                bool over=Paint.Over(left,top,w,h);
                Sheet(left,top,w,h,has?over?Color.white:sheet:over?Hex("F1E2BE"):Hex("EAD9B4"),chosen?yellow:has?line:fold,chosen?4:2.6f);
                Paint.Symbol((int)(has?Icon.Keepsake+i:Icon.Unknown),left+w/2-48,top+18,96,new Color(1,1,1,has?1:.55f));
                Text(left+8,top+124,w-16,26,has?Keepsakes.At(i).name:"Nieznana",16,has?bark:soft,true,TextAnchor.MiddleCenter);
                Text(left+8,top+150,w-16,22,has?"+"+L(Percent(Farm.KeepsakeBonus))+L(" do cen"):Keepsakes.At(i).Hidden?"ukryta na farmie":"trzeba zapracować",13,soft,true,TextAnchor.MiddleCenter);
                if(Paint.Click(left,top,w,h) && !chosen) { chosenKeepsake=i; sound.Click(); }
            }
            var item=Keepsakes.At(chosenKeepsake);
            bool mine=f.Has(chosenKeepsake);
            Paint.Symbol((int)(mine?Icon.Keepsake+chosenKeepsake:Icon.Unknown),side+69,y+6,112,Color.white);
            Text(side,y+122,250,34,mine?item.name:"Nieznana pamiątka",20,bark,true,TextAnchor.MiddleCenter);
            if(mine) Paint.Written(side+6,y+164,238,"„"+L(item.note)+"”",23,handInk);
            else
            {
                Paint.Written(side+6,y+164,238,item.riddle,24,handInk);
                if(!item.Hidden)
                {
                    double done=System.Math.Min(item.amount,f.Total(item.stat));
                    Bar(side+20,y+292,210,14,(float)(done/item.amount),leaf);
                    Text(side,y+308,250,24,Number(done)+L(" z ")+Number(item.amount),14,soft,true,TextAnchor.MiddleCenter);
                }
            }
            Divider(side,y+376);
            Heading((int)Icon.Key,side,y+386,"Piwnica dziadka");
            int count=f.KeepsakeCount;
            Bar(side,y+430,250,16,(float)count/Keepsakes.Count,leaf);
            Text(side,y+448,250,24,L("Pamiątki ")+count+L(" z ")+Keepsakes.Count,15,soft,true,TextAnchor.MiddleCenter);
            Text(side,y+476,250,26,L("Ceny towaru +")+L(Percent(f.Heritage-1)),17,bark,true,TextAnchor.MiddleCenter);
            Paragraph(side,y+506,250,64,f.vault?"Piwnica jest otwarta. Przepis babci podnosi ceny na zawsze.":
                count==Keepsakes.Count?"Masz wszystkie. Drzwi piwnicy stoją na wschód od garażu.":"Z kompletem otworzysz piwnicę na wschód od garażu.",14,soft,TextAnchor.UpperCenter);
        }

        void FeatPage(float x,float y,float side)
        {
            const float w=218, h=66;
            for(int i=0;i<Feats.Count;i++)
            {
                var feat=Feats.At(i);
                bool done=f.Achieved(i);
                float left=x+4+i%3*(w+8), top=y+3+i/3*(h+6);
                Sheet(left,top,w,h,done?sheet:Hex("EAD9B4"),done?Hex("D9A53A"):fold);
                Paint.Symbol((int)(done?Icon.Medal:Icon.Unknown),left+7,top+11,44,new Color(1,1,1,done?1:.5f));
                Text(left+57,top+6,w-64,22,feat.name,15,done?bark:soft,true);
                Text(left+57,top+26,w-64,18,feat.hint,12,soft,true);
                double now=System.Math.Min(feat.amount,f.Total(feat.stat));
                if(done) Text(left+57,top+43,w-64,18,"zdobyte",12,Hex("4E8F2C"),true);
                else
                {
                    Bar(left+57,top+48,86,11,(float)(now/feat.amount),leaf);
                    Text(left+146,top+43,w-152,20,Number(now)+" / "+Number(feat.amount),11,soft,true,TextAnchor.MiddleRight);
                }
            }
            int count=f.FeatCount;
            Symbol(Icon.Medal,side+69,y+10,112);
            Text(side,y+130,250,40,count+L(" z ")+Feats.Count,30,bark,true,TextAnchor.MiddleCenter);
            Bar(side,y+178,250,16,(float)count/Feats.Count,leaf);
            Paragraph(side,y+208,250,90,"Osiągnięcia liczą się ze wszystkich Twoich farm w tym zapisie. Nie dają premii, zostają na pamiątkę.",14.5f,soft,TextAnchor.UpperCenter);
        }

        void StatPage(float x,float y,float side)
        {
            void Row(int row,int icon,string name,string value)
            {
                float top=y+6+row*48;
                if(row%2==0) Paint.Box(x+4,top,660,46,new Color(1,.97f,.88f,.75f),10);
                Symbol(icon,x+14,top+5,36);
                Text(x+62,top,360,46,name,17,bark,true);
                Text(x+400,top,250,46,value,19,bark,true,TextAnchor.MiddleRight);
            }
            string All(Stat stat) => Number(f.Total(stat));
            Row(0,(int)Icon.Raw,"Zebrane ziemniaki",All(Stat.Grown));
            Row(1,(int)Icon.Crate,"Sprzedane surowe ziemniaki",All(Stat.RawSold));
            Row(2,(int)Icon.Packed,"Sprzedane paczki chipsów",All(Stat.Packs));
            Row(3,(int)Icon.Coin,"Zarobione pieniądze",Zl(f.Total(Stat.Money)));
            Row(4,(int)Icon.Order,"Zrealizowane zamówienia",All(Stat.Orders));
            Row(5,Farm.Fame,"Umowy z miastem",All(Stat.Contracts));
            Row(6,Farm.Driver,"Kursy kierowcy",All(Stat.Trips));
            Row(7,(int)Icon.Runner,"Złapane okazje",All(Stat.Chances));
            Row(8,(int)Icon.Peels,"Sprzedane obierki",All(Stat.Peels));
            Row(9,(int)Icon.Golden,"Rekordowe bulwy",All(Stat.Records));
            Row(10,(int)Icon.Key,"Pamiątki dziadka",f.KeepsakeCount+L(" z ")+Keepsakes.Count);
            Row(11,(int)Icon.Clock,"Czas gry",Duration(f.played));
            Heading((int)Icon.Farm,side,y+2,"Ta farma");
            void Fact(int row,string name,string value)
            {
                Text(side,y+52+row*32,140,28,name,15,soft,true);
                Text(side+120,y+52+row*32,130,28,value,16,bark,true,TextAnchor.MiddleRight);
            }
            Fact(0,"Dzień",f.day.ToString());
            Fact(1,"Pola",f.Fields+L(" z ")+Farm.Rows);
            Fact(2,"Pola na taśmie",Mathf.Min(f.Linked,f.Fields)+L(" z ")+f.Fields);
            Fact(3,"Maszyny",f.steps+L(" z ")+Farm.Machines);
            Fact(4,"Zarobione",Zl(f.earned));
            Fact(5,"Kampania",f.mission+L(" z ")+Campaign.Count);
            Fact(6,"Złote ziemniaki",f.stars.ToString());
            Divider(side,y+290);
            Paragraph(side,y+302,250,80,"Liczby po lewej sumują wszystkie farmy w tym zapisie, także te sprzed złotego ziemniaka.",14,soft,TextAnchor.UpperCenter);
        }

        void EndingTick(float dt)
        {
            endingTime+=dt;
            if(endingStep>0 || !(Input.GetMouseButtonDown(0) || Keys.Down(Act.Use) || Input.GetKeyDown(KeyCode.Space)) || endingTime<.35f) return;
            float written=farewell.Length*LineTime+.6f;
            if(endingTime<written) { endingTime=written; return; }
            sound.Click();
            endingStep=1;
            endingTime=0;
        }
        void Ending()
        {
            if(endingStep==0)
            {
                Letter(farewell,"Dziadek Stefan",endingTime,"");
                Prompt(width/2-200,height-44,400,34,"LPM   Dalej",15,cream,true);
                return;
            }
            const float w=700, h=560;
            float x=width/2-w/2, y=height/2-h/2;
            Sheet(x,y,w,h,sheet,line);
            Symbol(Icon.Golden,x+w/2-60,y+16,120);
            Text(x,y+138,w,46,"Dziękujemy za grę!",34,bark,true,TextAnchor.MiddleCenter);
            Text(x,y+182,w,28,"Od jednego pola do ziemniaczanego imperium",18,soft,true,TextAnchor.MiddleCenter);
            void Fact(int i,Icon icon,string name,string value)
            {
                float left=x+40+i%2*316, top=y+228+i/2*58;
                Paint.Box(left,top,304,50,Hex("F7E6C2"),11);
                Symbol(icon,left+8,top+6,38);
                Text(left+54,top+3,240,22,name,13.5f,soft,true);
                Text(left+54,top+21,240,26,value,18,bark,true);
            }
            Fact(0,Icon.Clock,"Czas gry",Duration(f.played));
            Fact(1,Icon.Coin,"Zarobione",Zl(f.Total(Stat.Money)));
            Fact(2,Icon.Raw,"Zebrane ziemniaki",Number(f.Total(Stat.Grown)));
            Fact(3,Icon.Packed,"Sprzedane paczki",Number(f.Total(Stat.Packs)));
            Fact(4,Icon.Medal,"Osiągnięcia",f.FeatCount+L(" z ")+Feats.Count);
            Fact(5,Icon.Key,"Nagroda z piwnicy",L("ceny towaru +")+L(Percent(Farm.VaultBonus))+L(" na zawsze"));
            Text(x,y+412,w,26,"Pomnik stoi obok piwnicy. Farma działa dalej, możesz grać bez końca.",15,soft,true,TextAnchor.MiddleCenter);
            if(Button(x+w/2-240,y+h-84,234,56,"Graj dalej",true,true,(int)Icon.Next)) { sound.Click(); Open(Panel.Play); return; }
            if(Button(x+w/2+6,y+h-84,234,56,"Statystyki",true,sprout,(int)Icon.Chart)) { sound.Click(); chronicle=2; Open(Panel.Chronicle); }
        }
    }
}
