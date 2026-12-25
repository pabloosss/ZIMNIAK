using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Title screen, the three saved farms, credits and settings.
    public sealed partial class Ranch
    {
        readonly Farm[] saves=new Farm[SaveGame.Slots];
        readonly bool[] damaged=new bool[SaveGame.Slots];
        // Set while the title screen or one of its pages is open.
        bool atTitle;
        // The farm behind the title is only a picture of what the player can build.
        bool demo;
        int deleting=-1, latest=-1;
        float cut=1;
        // Loading blocks the game for a moment, so its message has to be drawn first.
        System.Action pending;
        int pendingFrames;

        void Later(System.Action work) { pending=work; pendingFrames=2; }

        // Opens the title over the farm from the newest save, or over a grown one before the first game.
        void ShowTitle()
        {
            ReadSaves();
            bool playing=scene && canSave;
            if(!playing)
            {
                demo=latest<0;
                if(!demo) SaveGame.Slot=latest;
                Enter(demo?Farm.Showcase(rules):saves[latest]);
            }
            canSave=false;
            atTitle=true;
            deleting=-1;
            view=0; viewTime=0;
            yard.ShowHands(false);
            Pause(false);
            Open(Panel.Title);
            FilmTitle(0);
        }
        void ReadSaves()
        {
            latest=-1;
            for(int i=0;i<saves.Length;i++)
            {
                saves[i]=SaveGame.Load(i);
                damaged[i]=saves[i]==null && SaveGame.Exists(i);
                if(saves[i]!=null && (latest<0 || saves[i].savedAt>saves[latest].savedAt)) latest=i;
            }
        }
        void TitleTick(float dt)
        {
            cut=FilmTitle(dt);
            if(demo)
            {
                // Nobody plays here, so the farm works without messages.
                float left=noticeLeft; string text=notice;
                game.Tick(dt);
                yard.Work(dt);
                game.TickFieldMachines(dt,-1);
                game.TickAgriculture(dt,-1);
                game.TickStaff(dt,-1);
                StockTick(dt);
                AutomationTick(dt);
                noticeLeft=left; notice=text;
            }
            ShowFarm(dt);
        }
        void Continue(int slot)
        {
            var data=saves[slot];
            if(data==null) return;
            if(demo || SaveGame.Slot!=slot)
            {
                SaveGame.Slot=slot;
                Enter(data);
            }
            atTitle=demo=false;
            canSave=true;
            CutToPlayer();
            Open(Panel.Play);
            PayAway();
        }
        void StartFarm(int slot)
        {
            SaveGame.Slot=slot;
            Enter(new Farm());
            atTitle=demo=false;
            Save(false);
            StartIntro();
        }
        // Pays for the time away only when a farm is opened from the title, never on F9.
        void PayAway()
        {
            long before=f.savedAt, now=SaveGame.Now;
            int money=f.CollectAway(now);
            if(money<=0) return;
            shownCash=-1;
            long minutes=System.Math.Min(now-before,f.AwayLimit)/60;
            Notify("Witaj z powrotem!   Farma zarobiła "+Zl(money)+"   ("+minutes/60+" h "+minutes%60+" min)");
            noticeLeft=9;
        }
        void TitleGui()
        {
            // The left side is darker, so the buttons read well over any view.
            for(int i=1;i<=32;i++) Paint.Box(0,0,i*20,height,new Color(.1f,.05f,.02f,.036f),0);
            Paint.Box(0,0,width,height,new Color(.06f,.03f,.01f,cut),0);
            if(panel==Panel.Farms) { Farms(); return; }
            if(panel==Panel.Credits) { Credits(); return; }
            float x=64, y=Mathf.Max(12,height/2-350);
            Paint.Picture(Art.Logo,x-26,y,470,220);
            y+=236;
            bool any=latest>=0;
            if(any)
            {
                if(Button(x,y,392,64,"Kontynuuj",true,true,(int)Icon.Next)) { sound.Click(); int slot=latest; Later(() => Continue(slot)); }
                Text(x,y+66,392,24,"Farma "+(latest+1)+"   •   dzień "+saves[latest].day+"   •   "+Zl(saves[latest].cash),15,cream,true,TextAnchor.MiddleCenter);
                y+=96;
            }
            if(Button(x,y,392,any?52:64,"Nowa gra",true,any?leaf:yellow,(int)Icon.Raw)) NewGame();
            y+=any?60:74;
            if(any || System.Array.IndexOf(damaged,true)>=0)
            {
                if(Button(x,y,392,52,"Zapisane farmy",true,leaf,(int)Icon.Save)) { sound.Click(); Open(Panel.Farms); }
                y+=60;
            }
            if(Button(x,y,192,48,"Ustawienia",true,sprout,(int)Icon.Gear)) { sound.Click(); Open(Panel.Options); }
            if(Button(x+200,y,192,48,"Autorzy",true,sprout,(int)Icon.Star)) { sound.Click(); Open(Panel.Credits); }
            y+=56;
#if !UNITY_EDITOR
            if(Button(x,y,392,48,"Wyjdź z gry",true,brick)) Application.Quit();
#endif
            Text(width-324,height-40,300,26,"wersja "+Farm.GameVersion,14,Fade(cream,.75f),true,TextAnchor.MiddleRight);
        }
        void NewGame()
        {
            sound.Click();
            int free=-1;
            for(int i=saves.Length-1;i>=0;i--) if(saves[i]==null && !damaged[i]) free=i;
            if(free>=0) { Later(() => StartFarm(free)); return; }
            Open(Panel.Farms);
            Notify("Wszystkie miejsca są zajęte. Usuń jedną farmę, żeby zacząć nową");
            noticeLeft=6;
        }
        void Farms()
        {
            const float w=344, h=440;
            float x=width/2-(w*3+44)/2, y=height/2-h/2+14;
            Embossed(x,y-84,700,60,"Zapisane farmy",38,cream);
            if(Button(x+w*3+44-150,y-74,150,46,"Wróć",true,true)) { sound.Click(); Open(Panel.Title); return; }
            for(int i=0;i<saves.Length;i++)
            {
                FarmCard(i,x+i*(w+22),y,w,h);
                if(panel!=Panel.Farms) return;
            }
            Text(x,y+h+12,w*3+44,26,"Gra zapisuje się sama co 45 sekund. Każda farma ma własny zapis i kopię zapasową.",14,Fade(cream,.8f),false,TextAnchor.MiddleCenter);
        }
        void FarmCard(int i,float x,float y,float w,float h)
        {
            var save=saves[i];
            bool newest=i==latest;
            Sheet(x,y,w,h,save==null?Hex("EAD9B4"):sheet,newest?yellow:line,newest?4:2.6f);
            Text(x+20,y+14,200,36,"Farma "+(i+1),25,save==null?soft:bark,true);
            if(newest) { Paint.Box(x+w-124,y+18,106,28,yellow,14); Text(x+w-124,y+18,106,27,"ostatnia",14,bark,true,TextAnchor.MiddleCenter); }
            if(save==null)
            {
                Paint.Symbol((int)(damaged[i]?Icon.Warning:Icon.Farm),x+w/2-62,y+104,124,new Color(1,1,1,damaged[i]?1:.45f));
                Paragraph(x+30,y+246,w-60,52,damaged[i]?"Tego zapisu nie da się odczytać. Kopia zapasowa też jest uszkodzona.":"Puste miejsce na nową farmę.",15,soft,TextAnchor.UpperCenter);
                if(!damaged[i])
                {
                    if(Button(x+20,y+h-74,w-40,54,"Nowa gra",true,leaf,(int)Icon.Raw)) { sound.Click(); Later(() => StartFarm(i)); }
                    return;
                }
            }
            else
            {
                // The best product shows at a glance how far the farm has come.
                Symbol((int)Icon.Raw+save.steps,x+18,y+60,92);
                bool done=save.mission>=Campaign.Count;
                Text(x+120,y+64,w-138,24,done?"Kampania ukończona":"Rozdział "+(save.Chapter+1)+" z "+Campaign.Chapters.Length,14,soft,true);
                Text(x+120,y+86,w-138,30,done?"Wolna gra":Campaign.Chapters[save.Chapter],19,bark,true);
                Bar(x+120,y+122,w-142,14,(float)save.mission/Campaign.Count,leaf);
                void Fact(int row,Icon icon,string name,string value)
                {
                    float top=y+164+row*33;
                    Symbol(icon,x+20,top,27);
                    Text(x+56,top,130,27,name,15,soft,true);
                    Text(x+150,top,w-172,27,value,16,bark,true,TextAnchor.MiddleRight);
                }
                Fact(0,Icon.Coin,"Pieniądze",Zl(save.cash));
                Fact(1,Icon.Raw,"Grządki",save.land+" z "+Farm.MaxBeds);
                Fact(2,Icon.Gear,"Maszyny",save.steps+" z "+Farm.Machines);
                Fact(3,Icon.Clock,"Czas gry",save.played<60?"Dzień "+save.day:Duration(save.played));
                Fact(4,Icon.Save,"Zapis",Moment(save.savedAt));
            }
            if(deleting==i)
            {
                Text(x+20,y+h-104,w-40,26,"Usunąć tę farmę na zawsze?",15,brick,true,TextAnchor.MiddleCenter);
                if(Button(x+20,y+h-74,(w-50)/2,54,"Zostaw",true,true)) { sound.Click(); deleting=-1; }
                if(!Button(x+30+(w-50)/2,y+h-74,(w-50)/2,54,"Usuń",true,brick)) return;
                sound.Click();
                deleting=-1;
                bool removed=SaveGame.Delete(i), shown=!demo && SaveGame.Slot==i;
                // The farm behind the title is gone too.
                if(removed && shown) { Later(ShowTitle); return; }
                ReadSaves();
                Notify(removed?"Usunięto farmę "+(i+1):"Nie udało się usunąć zapisu");
                return;
            }
            if(Button(x+20,y+h-74,w-108,54,"Graj",save!=null,newest?yellow:leaf,(int)Icon.Next)) { sound.Click(); Later(() => Continue(i)); }
            if(Button(x+w-78,y+h-74,58,54,"",true,brick,(int)Icon.Cross)) { sound.Click(); deleting=i; }
        }
        static string Duration(double seconds)
        {
            long minutes=(long)(seconds/60);
            return minutes<60?minutes+" min":minutes/60+" h "+minutes%60+" min";
        }
        static string Moment(long time) => time<=0?"—":System.DateTimeOffset.FromUnixTimeSeconds(time).ToLocalTime().ToString("dd.MM.yyyy  HH:mm",System.Globalization.CultureInfo.InvariantCulture);

        void Credits()
        {
            const float w=620, h=430;
            float x=width/2-w/2, y=height/2-h/2;
            Sheet(x,y,w,h,sheet,line);
            Symbol(Icon.Golden,x+w/2-44,y+14,88);
            Text(x,y+100,w,40,"Potato Empire",30,bark,true,TextAnchor.MiddleCenter);
            void Pair(int row,string role,string who)
            {
                Text(x+40,y+160+row*36,260,30,role,16,soft,true,TextAnchor.MiddleRight);
                Text(x+320,y+160+row*36,260,30,who,17,bark,true);
            }
            Pair(0,"Gra","pabloosss");
            Pair(1,"Silnik","Unity 6");
            Pair(2,"Czcionki","Baloo 2, Caveat (SIL OFL)");
            Text(x,y+318,w,26,"Dziękujemy, że grasz!",16,soft,true,TextAnchor.MiddleCenter);
            if(Button(x+w/2-110,y+h-68,220,48,"Wróć",true,true)) { sound.Click(); Open(Panel.Title); }
        }
    }
}
