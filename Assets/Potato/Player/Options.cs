using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Settings, kept outside the save because they belong to the computer.
    public sealed partial class Ranch
    {
        const string SensitivityKey="mysz", VolumeKey="glosnosc", ViewKey="widok", DetailKey="szczegoly", SyncKey="synchronizacja";
        static readonly string[] details={"Niska","Średnia","Wysoka"};
        float sensitivity=1, volume=1, fieldOfView=71;
        int detail=2;

        void LoadSettings()
        {
            sensitivity=Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey,1),.25f,3);
            volume=Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey,1));
            fieldOfView=Mathf.Clamp(PlayerPrefs.GetFloat(ViewKey,71),60,95);
            detail=Mathf.Clamp((int)PlayerPrefs.GetFloat(DetailKey,2),0,2);
            QualitySettings.vSyncCount=PlayerPrefs.GetFloat(SyncKey,1)>0?1:0;
            AudioListener.volume=volume;
        }
        static void Keep(string key,float value)
        {
            PlayerPrefs.SetFloat(key,value);
            PlayerPrefs.Save();
        }
        void Options()
        {
            float x=width/2-230,y=Mathf.Max(0,height/2-330);
            Paint.Picture(Art.Menu,x,y,460,640);
            Embossed(x+30,y+44,400,66,"Ustawienia",40,cream,TextAnchor.MiddleCenter);
            x+=46; y+=134;
            Setting(x,y,"Czułość myszy",SensitivityKey,ref sensitivity,.25f,3);
            Setting(x,y+48,"Głośność",VolumeKey,ref volume,0,1);
            Setting(x,y+96,"Pole widzenia",ViewKey,ref fieldOfView,60,95);
            Paint.Box(x,y+144,368,2.4f,fold,1);

            Text(x,y+158,120,36,"Grafika",17,bark,true);
            for(int i=0;i<details.Length;i++)
                if(Button(x+92+i*93,y+158,90,36,details[i],true,i==detail?yellow:sprout) && i!=detail)
                {
                    detail=i;
                    Keep(DetailKey,i);
                    yard.Detail(i);
                    sound.Click();
                }
            Text(x,y+194,368,22,detail==0?"Bez trawy, cieni i poświaty. Najszybsza.":detail==1?"Prostsze cienie. Lżejsza dla karty graficznej.":"Miękkie cienie, trawa i poświata.",13,soft);
            Text(x,y+226,280,32,"Pełny ekran",17,bark,true);
            if(Toggle(x+310,y+227,Screen.fullScreen)) { Screen.fullScreen=!Screen.fullScreen; sound.Click(); }
            Text(x,y+268,280,32,"Synchronizacja obrazu (VSync)",17,bark,true);
            if(Toggle(x+310,y+269,QualitySettings.vSyncCount>0))
            {
                QualitySettings.vSyncCount=QualitySettings.vSyncCount>0?0:1;
                Keep(SyncKey,QualitySettings.vSyncCount);
                sound.Click();
            }
            ScreenSize(x,y+310);
            if(Button(x,y+392,368,52,"Wróć",true,true)) { sound.Click(); Open(atTitle?Panel.Title:Panel.Pause); }
        }
        // Steps through the sizes the screen offers. The same size with another refresh rate counts once.
        void ScreenSize(float x,float y)
        {
            Text(x,y,150,36,"Rozdzielczość",17,bark,true);
            int step=0;
            if(Button(x+152,y,40,36,"‹",true,true)) step=-1;
            if(Button(x+328,y,40,36,"›",true,true)) step=1;
            Text(x+194,y,132,36,Screen.width+" × "+Screen.height,16,bark,true,TextAnchor.MiddleCenter);
            if(step==0) return;
            sound.Click();
            int now=Screen.width*Screen.height, best=0, bestWidth=0, bestHeight=0;
            foreach(var size in Screen.resolutions)
            {
                int area=size.width*size.height;
                if(step>0?area<=now || best>0 && area>=best:area>=now || area<=best || size.width<1024) continue;
                best=area; bestWidth=size.width; bestHeight=size.height;
            }
            if(best>0) Screen.SetResolution(bestWidth,bestHeight,Screen.fullScreenMode);
        }
        void Setting(float x,float y,string title,string key,ref float value,float min,float max)
        {
            Text(x,y,150,36,title,17,bark,true);
            float step=(max-min)/(key==VolumeKey?10:key==ViewKey?7:11), before=value;
            if(Button(x+152,y,40,36,"−",value>min+.001f,true)) value-=step;
            if(Button(x+328,y,40,36,"+",value<max-.001f,true)) value+=step;
            Bar(x+202,y+10,116,16,Mathf.InverseLerp(min,max,value),leaf);
            if(value==before) return;
            value=Mathf.Clamp(value,min,max);
            Keep(key,value);
            AudioListener.volume=volume;
            eye.fieldOfView=fieldOfView;
        }
    }
}
