using System;
using System.Collections.Generic;
#if UNITY_LOCALIZATION
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
#endif

namespace Potato
{
    // The only place that talks to the Unity Localization package. It has its own assembly,
    // so the game still builds while the package is missing.
    public static class Library
    {
        public const string Table="Gra";
#if UNITY_LOCALIZATION
        // Switches the package to a language and hands over all of its texts. Says nothing when there is no table yet.
        public static void Fetch(string code,Action<Dictionary<string,string>> done)
        {
            if(!LocalizationSettings.HasSettings) return;
            var start=LocalizationSettings.InitializationOperation;
            if(start.IsDone) Open(code,done);
            else start.Completed+=_ => Open(code,done);
        }
        static void Open(string code,Action<Dictionary<string,string>> done)
        {
            var locales=LocalizationSettings.AvailableLocales;
            Locale locale=locales==null?null:locales.GetLocale(new LocaleIdentifier(code));
            if(!locale) return;
            LocalizationSettings.SelectedLocale=locale;
            var loading=LocalizationSettings.StringDatabase.GetTableAsync(Table,locale);
            if(loading.IsDone) Copy(loading.Result,done);
            else loading.Completed+=ready => Copy(ready.Result,done);
        }
        static void Copy(StringTable table,Action<Dictionary<string,string>> done)
        {
            if(!table) return;
            var texts=new Dictionary<string,string>();
            foreach(var entry in table.Values)
                if(!string.IsNullOrEmpty(entry.Key) && entry.LocalizedValue!=null) texts[entry.Key]=entry.LocalizedValue;
            if(texts.Count>0) done(texts);
        }
#else
        public static void Fetch(string code,Action<Dictionary<string,string>> done) { }
#endif
    }
}
