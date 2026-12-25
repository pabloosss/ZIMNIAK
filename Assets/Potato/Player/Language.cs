using System.Collections.Generic;
using UnityEngine;
using static Potato.Words;

namespace Potato
{
    // Polish or English. The words come from the table of Unity Localization. Until it is loaded,
    // or when it is missing, the same words come from the text file that the table is made of.
    public sealed partial class Ranch
    {
        const string LanguageKey="jezyk";
        static readonly (string code,string name)[] languages={("pl","Polski"),("en","English")};
        static Dictionary<string,string> english;
        // The version of the words that the signs on the farm show.
        int signsTold;

        void LoadLanguage()
        {
            // The first start follows the language of the computer.
            float kept=PlayerPrefs.GetFloat(LanguageKey,-1);
            Speak(kept>=0?kept>0?"en":"pl":Application.systemLanguage==SystemLanguage.Polish?"pl":"en");
        }
        void ChooseLanguage(string code)
        {
            if(Code==code) return;
            Keep(LanguageKey,code=="en"?1:0);
            Speak(code);
            Settle();
            noticeLeft=0;
        }
        static void Speak(string code)
        {
            if(english==null)
            {
                var file=Resources.Load<TextAsset>("Language/Texts");
                english=file?Read(file.text):new Dictionary<string,string>();
            }
            Words.Use(code,english);
            // The answer may come a moment later, when the player has already chosen something else.
            Library.Fetch(code,texts => { if(Code==code && code!="pl") Words.Use(code,texts); });
        }
        void LanguageTick()
        {
            if(signsTold==Version) return;
            signsTold=Version;
            yard.Retell();
        }
        void LanguageButtons(float x,float y)
        {
            for(int i=0;i<languages.Length;i++)
            {
                bool on=Code==languages[i].code;
                if(Button(x+i*124,y,118,44,languages[i].name,true,on?yellow:sprout) && !on) { ChooseLanguage(languages[i].code); sound.Click(); }
            }
        }
    }
}
