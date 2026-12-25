using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // Settings, kept outside the save because they belong to the computer.
    public sealed partial class Ranch
    {
        const string SensitivityKey="mysz", InvertKey="odwrotnie", RunKey="bieg",
            VolumeKey="glosnosc", OwnKey="glosnosc-gracza", FarmKey="glosnosc-farmy", MenuKey="glosnosc-menu", QuietKey="cisza",
            ViewKey="widok", DetailKey="szczegoly", ShadowKey="cienie", GrassKey="trawa", LightKey="jasnosc", SyncKey="synchronizacja", LimitKey="klatki";
        static readonly string[] details={"Niska","Średnia","Wysoka"}, shades={"Brak","Proste","Miękkie"},
            screens={"Pełny ekran","Bez ramki","Okno"}, runs={"Trzymaj","Przełącz"};
        static readonly FullScreenMode[] screenModes={FullScreenMode.ExclusiveFullScreen,FullScreenMode.FullScreenWindow,FullScreenMode.Windowed};
        static readonly int[] limits={30,60,90,120,144,165,240,0};
        float sensitivity=1, volume=1, fieldOfView=71, brightness;
        int detail=2, shadows=2, limit=7;
        bool lawn=true, inverted, runSwitch, running, quietAway=true;

        void LoadSettings()
        {
            sensitivity=Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey,1),.25f,3);
            inverted=PlayerPrefs.GetFloat(InvertKey,0)>0;
            runSwitch=PlayerPrefs.GetFloat(RunKey,0)>0;
            volume=Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey,1));
            Foley.Own=Mathf.Clamp01(PlayerPrefs.GetFloat(OwnKey,1));
            Foley.Farm=Mathf.Clamp01(PlayerPrefs.GetFloat(FarmKey,1));
            Foley.Menu=Mathf.Clamp01(PlayerPrefs.GetFloat(MenuKey,1));
            quietAway=PlayerPrefs.GetFloat(QuietKey,1)>0;
            fieldOfView=Mathf.Clamp(PlayerPrefs.GetFloat(ViewKey,71),60,95);
            detail=Mathf.Clamp((int)PlayerPrefs.GetFloat(DetailKey,2),0,2);
            // Before 0.15.0 one setting ruled the shadows and the grass too.
            shadows=Mathf.Clamp((int)PlayerPrefs.GetFloat(ShadowKey,detail),0,2);
            lawn=PlayerPrefs.GetFloat(GrassKey,detail)>0;
            brightness=Mathf.Clamp(PlayerPrefs.GetFloat(LightKey,0),-1,1);
            limit=Mathf.Clamp((int)PlayerPrefs.GetFloat(LimitKey,limits.Length-1),0,limits.Length-1);
            QualitySettings.vSyncCount=PlayerPrefs.GetFloat(SyncKey,1)>0?1:0;
            LimitFrames();
            AudioListener.volume=volume;
            // The farm keeps earning when another window is on top.
            Application.runInBackground=true;
            Keys.Load();
            LoadLanguage();
        }
        void LimitFrames() => Application.targetFrameRate=limits[limit]==0?-1:limits[limit];
        void ShowPicture() => yard.Detail(detail,shadows,lawn,brightness);
        static void Keep(string key,float value)
        {
            PlayerPrefs.SetFloat(key,value);
            PlayerPrefs.Save();
        }

        const float OptionsWidth=760, OptionsHeight=640, Row=43;
        int optionsTab;
        // The action that waits for a new key, or -1.
        int catching=-1;
        float caughtAt=-1;

        void Options()
        {
            float x=width/2-OptionsWidth/2, y=Mathf.Max(4,height/2-OptionsHeight/2);
            Sheet(x,y,OptionsWidth,OptionsHeight,sheet,line);
            Card(x,y,OptionsWidth,62,dark);
            Symbol(Icon.Gear,x+16,y+9,44);
            Embossed(x+70,y+6,400,50,"Ustawienia",28,cream);
            string[] tabs={"Wideo","Audio","Sterowanie"};
            for(int i=0;i<tabs.Length;i++)
                if(Button(x+22+i*240,y+76,236,46,tabs[i],true,i==optionsTab?yellow:sprout) && i!=optionsTab)
                {
                    optionsTab=i;
                    catching=-1;
                    sound.Click();
                }
            float left=x+30, top=y+138;
            if(optionsTab==0) Video(left,top);
            else if(optionsTab==1) Audio(left,top);
            else Steering(left,top);

            float foot=y+OptionsHeight-62;
            Paint.Box(x+24,foot-10,OptionsWidth-48,2.4f,fold,1);
            LanguageButtons(x+24,foot);
            if(Button(x+OptionsWidth-440,foot,240,44,"Przywróć domyślne",true,sprout)) { Defaults(); sound.Click(); }
            if(Button(x+OptionsWidth-186,foot,162,44,"Wróć",true,true)) { catching=-1; sound.Click(); Open(atTitle?Panel.Title:Panel.Pause); }
        }
        const float Middle=300, Room=400;

        void Video(float x,float y)
        {
            ScreenSize(x,y);
            int mode=System.Array.IndexOf(screenModes,Screen.fullScreenMode);
            if(Choice(x,y+Row,"Tryb ekranu",screens,ref mode)) Screen.fullScreenMode=screenModes[mode];
            // Quality sets the shadows and the grass as well. Below, each can be changed on its own.
            if(Choice(x,y+Row*2,"Jakość obrazu",details,ref detail))
            {
                Keep(DetailKey,detail);
                shadows=detail; Keep(ShadowKey,shadows);
                lawn=detail>0; Keep(GrassKey,lawn?1:0);
                ShowPicture();
            }
            if(Choice(x,y+Row*3,"Cienie",shades,ref shadows)) { Keep(ShadowKey,shadows); ShowPicture(); }
            if(Switched(x,y+Row*4,"Trawa","",ref lawn)) { Keep(GrassKey,lawn?1:0); ShowPicture(); }
            bool sync=QualitySettings.vSyncCount>0;
            if(Switched(x,y+Row*5,"Synchronizacja obrazu (VSync)","Obraz się nie rwie",ref sync)) { QualitySettings.vSyncCount=sync?1:0; Keep(SyncKey,sync?1:0); }
            int step=Arrows(x,y+Row*6,"Limit klatek",sync?"jak w monitorze":limits[limit]==0?"bez limitu":limits[limit].ToString(),!sync && limit>0,!sync && limit<limits.Length-1);
            if(step!=0) { limit+=step; Keep(LimitKey,limit); LimitFrames(); }
            if(Slider(x,y+Row*7,"Pole widzenia",ViewKey,ref fieldOfView,60,95,35,Mathf.RoundToInt(fieldOfView)+"°")) eye.fieldOfView=fieldOfView;
            if(Slider(x,y+Row*8,"Jasność",LightKey,ref brightness,-1,1,20,Signed(brightness))) ShowPicture();
        }
        static string Signed(float value)
        {
            int part=Mathf.RoundToInt(value*100);
            return (part>0?"+":"")+part+"%";
        }
        void Audio(float x,float y)
        {
            if(Loudness(x,y,"Głośność całej gry",VolumeKey,ref volume)) AudioListener.volume=volume;
            Paint.Box(x,y+Row+4,OptionsWidth-60,2.4f,fold,1);
            y+=Row+16;
            Loudness(x,y,"Zbieranie i rzucanie",OwnKey,ref Foley.Own);
            Loudness(x,y+Row,"Maszyny i farma",FarmKey,ref Foley.Farm);
            Loudness(x,y+Row*2,"Przyciski i nagrody",MenuKey,ref Foley.Menu);
            y+=Row*3+10;
            Paint.Box(x,y,OptionsWidth-60,2.4f,fold,1);
            if(Switched(x,y+12,"Cisza, gdy gra jest w tle","Farma i tak pracuje dalej",ref quietAway)) Keep(QuietKey,quietAway?1:0);
        }
        void Steering(float x,float y)
        {
            Slider(x,y,"Czułość myszy",SensitivityKey,ref sensitivity,.25f,3,55,Mathf.RoundToInt(sensitivity*100)+"%");
            if(Switched(x,y+Row,"Odwrócona mysz","Ruch w górę patrzy w dół",ref inverted)) Keep(InvertKey,inverted?1:0);
            int way=runSwitch?1:0;
            if(Choice(x,y+Row*2,"Bieg",runs,ref way)) { runSwitch=way==1; running=false; Keep(RunKey,way); }
            y+=Row*3+6;
            Paint.Box(x,y-4,OptionsWidth-60,2.4f,fold,1);
            const int half=((int)Act.Count+1)/2;
            for(int i=0;i<(int)Act.Count;i++) KeyRow(x+i/half*358,y+4+i%half*36,i);
            Text(x,y+4+half*36,OptionsWidth-60,24,catching>=0?"Naciśnij nowy klawisz. Esc zostawia stary.":"Kliknij klawisz, żeby go zmienić. Zajęty klawisz zamieni się miejscami.",13.5f,catching>=0?green:soft,true,TextAnchor.MiddleCenter);
        }
        void KeyRow(float x,float y,int act)
        {
            const float w=342, tall=32, wide=126;
            Text(x,y,w-wide-6,tall,Keys.Names[act],15.5f,bark,true);
            bool waits=catching==act;
            float left=x+w-wide;
            Paint.Box(left,y+1,wide,tall-2,line,9);
            Paint.Box(left+2,y+3,wide-4,tall-6,waits?yellow:Paint.Over(left,y,wide,tall)?Color.white:cream,8);
            string name=Keys.Name((Act)act);
            if(!waits && (name=="LPM" || name=="PPM")) Symbol(name=="LPM"?Icon.LeftClick:Icon.RightClick,left+wide/2-15,y+1,30);
            else Text(left+4,y,wide-8,tall-1,waits?"…":name,15,bark,true,TextAnchor.MiddleCenter);
            // The click that has just been taken as the new key must not start another change.
            if(Paint.Click(left,y,wide,tall) && catching<0 && Time.unscaledTime-caughtAt>.35f) { catching=act; caughtAt=Time.unscaledTime; sound.Click(); }
        }
        // Takes the whole frame while a key is being chosen, so that key does nothing else.
        bool CatchKey()
        {
            if(catching<0) return false;
            if(panel!=Panel.Options) { catching=-1; return false; }
            if(Input.GetKeyDown(KeyCode.Escape)) { catching=-1; caughtAt=Time.unscaledTime; return true; }
            // The click on the button itself does not count.
            if(Time.unscaledTime-caughtAt<.12f) return true;
            var key=Keys.Any();
            if(key==KeyCode.None) return true;
            Keys.Set(catching,key);
            catching=-1;
            caughtAt=Time.unscaledTime;
            sound.Store();
            return true;
        }
        // Only the open page goes back.
        void Defaults()
        {
            catching=-1;
            if(optionsTab==0)
            {
                foreach(string key in new[]{DetailKey,ShadowKey}) Keep(key,2);
                Keep(GrassKey,1); Keep(SyncKey,1); Keep(LimitKey,limits.Length-1); Keep(ViewKey,71); Keep(LightKey,0);
                detail=shadows=2; lawn=true; limit=limits.Length-1; fieldOfView=71; brightness=0;
                QualitySettings.vSyncCount=1;
                LimitFrames();
                eye.fieldOfView=fieldOfView;
                ShowPicture();
            }
            else if(optionsTab==1)
            {
                foreach(string key in new[]{VolumeKey,OwnKey,FarmKey,MenuKey,QuietKey}) Keep(key,1);
                volume=Foley.Own=Foley.Farm=Foley.Menu=1;
                quietAway=true;
                AudioListener.volume=1;
            }
            else
            {
                Keep(SensitivityKey,1); Keep(InvertKey,0); Keep(RunKey,0);
                sensitivity=1; inverted=runSwitch=running=false;
                Keys.Reset();
            }
        }

        // Steps through the sizes the screen offers. The same size with another refresh rate counts once.
        void ScreenSize(float x,float y)
        {
            int step=Arrows(x,y,"Rozdzielczość",Screen.width+" × "+Screen.height,true,true);
            if(step==0) return;
            int now=Screen.width*Screen.height, best=0, bestWidth=0, bestHeight=0;
            foreach(var size in Screen.resolutions)
            {
                int area=size.width*size.height;
                if(step>0?area<=now || best>0 && area>=best:area>=now || area<=best || size.width<1024) continue;
                best=area; bestWidth=size.width; bestHeight=size.height;
            }
            if(best>0) Screen.SetResolution(bestWidth,bestHeight,Screen.fullScreenMode);
        }
        // Building blocks of a row: the name on the left, the control on the right.
        int Arrows(float x,float y,string title,string value,bool less,bool more)
        {
            Text(x,y,Middle-10,36,title,17,bark,true);
            int step=0;
            if(Button(x+Middle,y,44,36,"‹",less,true)) step=-1;
            if(Button(x+Middle+Room-44,y,44,36,"›",more,true)) step=1;
            Text(x+Middle+50,y,Room-100,36,value,17,bark,true,TextAnchor.MiddleCenter);
            if(step!=0) sound.Click();
            return step;
        }
        bool Choice(float x,float y,string title,string[] names,ref int chosen)
        {
            Text(x,y,Middle-10,36,title,17,bark,true);
            float each=(Room+6)/names.Length;
            for(int i=0;i<names.Length;i++)
                if(Button(x+Middle+i*each,y,each-6,36,names[i],true,i==chosen?yellow:sprout) && i!=chosen)
                {
                    chosen=i;
                    sound.Click();
                    return true;
                }
            return false;
        }
        bool Switched(float x,float y,string title,string hint,ref bool on)
        {
            Text(x,y,Middle-10,36,title,17,bark,true);
            Text(x+Middle+70,y,Room-70,36,hint,14,soft);
            if(!Toggle(x+Middle,y+3,on)) return false;
            on=!on;
            sound.Click();
            return true;
        }
        bool Loudness(float x,float y,string title,string key,ref float value) =>
            Slider(x,y,title,key,ref value,0,1,20,Mathf.RoundToInt(value*100)+"%");
        // The slider that is being dragged. Letting go keeps the value.
        string dragged="";
        bool Slider(float x,float y,string title,string key,ref float value,float min,float max,int steps,string shown)
        {
            Text(x,y,Middle-10,36,title,17,bark,true);
            const float room=Room-84;
            float at=x+Middle, part=Mathf.InverseLerp(min,max,value);
            bool over=Paint.Over(at-10,y,room+20,36);
            Bar(at,y+11,room,14,part,leaf);
            float knob=at+part*room;
            Paint.Box(knob-13,y+5,26,26,line,13);
            Paint.Box(knob-10.5f,y+7.5f,21,21,over || dragged==key?Color.white:cream,11);
            Text(at+room+14,y,70,36,shown,16,bark,true,TextAnchor.MiddleRight);
            if(!Paint.Repaint) return false;
            if(over && Input.GetMouseButtonDown(0)) dragged=key;
            if(dragged!=key) return false;
            float wanted=min+(max-min)*Mathf.Round(Mathf.Clamp01((Paint.MouseX-at)/room)*steps)/steps, before=value;
            value=wanted;
            if(!Paint.Held)
            {
                dragged="";
                Keep(key,value);
                sound.Tick();
            }
            return value!=before;
        }
    }
}
