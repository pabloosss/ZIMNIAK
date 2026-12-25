#if UNITY_LOCALIZATION
using System.IO;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace Potato.Editor
{
    // Builds the assets of Unity Localization from Texts.txt: the settings, two languages and the table "Gra".
    // They are made on every computer, so the text file is the only place to edit.
    public static class LanguageSetup
    {
        const string Folder="Assets/Localization", Source="Assets/Potato/Resources/Language/Texts.txt", Stamp=Folder+"/Texts.hash";

        [InitializeOnLoadMethod]
        static void OnLoad() => EditorApplication.delayCall+=() => Build(false);
        [MenuItem("Potato Empire/Odśwież teksty")]
        static void Again() => Build(true);

        static void Build(bool force)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if(!File.Exists(Source)) return;
            string text=File.ReadAllText(Source), hash=Hash128.Compute(text).ToString();
            bool ready=LocalizationEditorSettings.ActiveLocalizationSettings && File.Exists(Stamp) && File.ReadAllText(Stamp)==hash;
            if(ready && !force) return;
            Directory.CreateDirectory(Folder);
            AssetDatabase.Refresh();
            if(!LocalizationEditorSettings.ActiveLocalizationSettings)
            {
                string path=Folder+"/Settings.asset";
                var settings=AssetDatabase.LoadAssetAtPath<LocalizationSettings>(path);
                if(!settings)
                {
                    settings=ScriptableObject.CreateInstance<LocalizationSettings>();
                    AssetDatabase.CreateAsset(settings,path);
                }
                LocalizationEditorSettings.ActiveLocalizationSettings=settings;
            }
            var polish=Language("pl"); var english=Language("en");
            var collection=LocalizationEditorSettings.GetStringTableCollection(Library.Table);
            if(!collection) collection=LocalizationEditorSettings.CreateStringTableCollection(Library.Table,Folder);
            StringTable left=Column(collection,polish), right=Column(collection,english);
            left.Clear();
            right.Clear();
            int count=0;
            foreach(string line in text.Split('\n'))
            {
                int tab=line.IndexOf('\t');
                if(tab<1 || line[0]=='#') continue;
                string from=line.Substring(0,tab).Replace("\\n","\n"), to=line.Substring(tab+1).TrimEnd('\r').Replace("\\n","\n");
                left.AddEntry(from,from);
                right.AddEntry(from,to);
                count++;
            }
            EditorUtility.SetDirty(left);
            EditorUtility.SetDirty(right);
            EditorUtility.SetDirty(collection.SharedData);
            AssetDatabase.SaveAssets();
            File.WriteAllText(Stamp,hash);
            Debug.Log("Unity Localization: "+count+" tekstów po polsku i angielsku.");
        }
        static StringTable Column(StringTableCollection collection,Locale locale)
        {
            var table=collection.GetTable(locale.Identifier);
            return (StringTable)(table?table:collection.AddNewTable(locale.Identifier));
        }
        static Locale Language(string code)
        {
            var locale=LocalizationEditorSettings.GetLocale(new LocaleIdentifier(code));
            if(locale) return locale;
            string path=Folder+"/"+code+".asset";
            locale=AssetDatabase.LoadAssetAtPath<Locale>(path);
            if(!locale)
            {
                locale=Locale.CreateLocale(code);
                AssetDatabase.CreateAsset(locale,path);
            }
            LocalizationEditorSettings.AddLocale(locale);
            return locale;
        }
    }
}
#endif
