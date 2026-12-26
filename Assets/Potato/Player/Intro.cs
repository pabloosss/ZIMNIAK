using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // The first minute of a new farm: a letter from grandpa and a look at three places that matter.
    public sealed partial class Ranch
    {
        const float LineTime=.55f;
        int introStep;
        float introTime;
        static readonly string[] letter=
        {
            "Cześć!",
            "Jeśli to czytasz, gospodarstwo jest już Twoje. Zostało niewiele: jedno wielkie pole pełne ziemniaków i pięć złotych w słoiku po ogórkach.",
            "Zacznij tak jak ja kiedyś. Bierz ziemniaki w ręce i biegaj z nimi do skupu. Potem kup wiadro, później taczkę. A kiedyś odkupisz też mój odkurzacz do ziemniaków.",
            "Potem zajrzyj do garażu. Na tej taśmie robiłem najlepsze chipsy w powiecie. Maszyny musiałem sprzedać, ale odkupisz je jedną po drugiej.",
            "Wierzę w Ciebie. Ziemniak zawsze się odwdzięczy."
        };
        static readonly (string title,string text)[] stops=
        {
            ("Twoje pole","Jedno, ale wielkie. Miejsca wystarczy na dwadzieścia takich."),
            ("Skup","Tu sprzedasz surowe ziemniaki, a później coraz droższy towar z taśmy."),
            ("Garaż dziadka","Za bramą czeka pusta taśma. Kupisz myjkę, obieraczkę, krajalnicę… aż do paczek chipsów.")
        };

        void StartIntro()
        {
            introStep=0;
            introTime=0;
            yard.ShowHands(false);
            Open(Panel.Intro);
            viewTime=0;
            Film(tour[0],0);
        }
        void EndIntro()
        {
            CutToPlayer();
            Open(Panel.Play);
            Notify("WASD   Podejdź do pola      LPM   Zbieraj ziemniaki");
            noticeLeft=7;
        }
        void IntroTick(float dt)
        {
            introTime+=dt;
            Film(tour[introStep],dt);
            ShowFarm(dt);
            bool next=introTime>.35f && (Input.GetMouseButtonDown(0) || Keys.Down(Act.Use) || Input.GetKeyDown(KeyCode.Space));
            if(!next) return;
            // The first press shows the whole letter, the second one puts it away.
            float written=letter.Length*LineTime+.6f;
            if(introStep==0 && introTime<written) { introTime=written; return; }
            sound.Click();
            introTime=viewTime=0;
            if(++introStep>=tour.Length) EndIntro();
        }
        void IntroGui()
        {
            if(!Paint.Repaint) return;
            const float bar=78;
            Paint.Box(0,0,width,bar,Color.black,0);
            Paint.Box(0,height-bar,width,bar,Color.black,0);
            Prompt(width-420,height-bar+18,392,42,introStep==0?"LPM   Dalej      Esc   Pomiń":L("LPM   Dalej   (")+introStep+L(" z ")+stops.Length+L(")      Esc   Pomiń"),15,muted,true);
            // Each view starts from black.
            float dark=Mathf.Clamp01(1-introTime/.7f);
            if(introStep==0) { Letter(letter,"Dziadek Stefan",introTime,"PS Poszukaj moich dwunastu pamiątek. Otworzą Ci piwnicę."); if(viewTime<.7f) Paint.Box(0,0,width,height,new Color(0,0,0,1-viewTime/.7f),0); return; }
            Paint.Box(0,0,width,height,new Color(0,0,0,dark),0);
            // A soft shadow keeps the words readable over grass and sky.
            for(int i=1;i<=9;i++) Paint.Box(0,height-bar-i*20,width,i*20,new Color(.06f,.03f,.01f,.07f),0);
            var stop=stops[introStep-1];
            float show=Mathf.Clamp01((introTime-.5f)*2), rise=14*(1-show);
            Embossed(60,height-bar-118+rise,width-120,54,stop.title,38,Fade(yellow,show));
            Embossed(60,height-bar-62+rise,width-120,36,stop.text,21,Fade(cream,show));
        }
        void Letter(string[] letter,string signature,float time,string after)
        {
            const float w=640, h=580;
            float x=width/2-w/2, y=height/2-h/2;
            Paint.Picture(Art.Letter,x,y,w,h);
            float top=y+58;
            for(int i=0;i<letter.Length;i++)
            {
                float show=Mathf.Clamp01((time-.4f-i*LineTime)*1.8f), size=i==0?36:25.5f;
                float tall=Paint.Written(x+70,top,w-140,letter[i],size,Fade(Hex("2B3A67"),show));
                top+=tall+(i==0?4:11);
            }
            float last=Mathf.Clamp01((time-.4f-letter.Length*LineTime)*1.8f);
            Paint.Written(x+w-250,top+2,200,signature,34,Fade(Hex("2B3A67"),last));
            if(after!="") Paint.Written(x+144,top+4,246,after,20,Fade(Hex("2B3A67"),last));
        }
    }
}
