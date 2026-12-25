using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Potato
{
    // Every text in the code is Polish. Here it is exchanged for the chosen language just before it is drawn.
    // Without a word list, or without the word, the Polish text stays.
    public static class Words
    {
        static readonly NumberFormatInfo polish=new NumberFormatInfo {NumberGroupSeparator=" ",NumberDecimalSeparator=","},
            english=new NumberFormatInfo {NumberGroupSeparator=",",NumberDecimalSeparator="."};
        static readonly Dictionary<string,string> list=new Dictionary<string,string>(), seen=new Dictionary<string,string>();
        public static string Code {get; private set;}="pl";
        public static bool Polish => Code=="pl";
        // Goes up with every change, so signs know that they have to be written again.
        public static int Version {get; private set;}
        public static NumberFormatInfo Digits => Polish?polish:english;
        // Tests collect here what has no translation yet.
        public static HashSet<string> Unknown;

        public static void Use(string code,IEnumerable<KeyValuePair<string,string>> texts)
        {
            Code=code;
            list.Clear();
            seen.Clear();
            if(!Polish && texts!=null) foreach(var pair in texts) list[pair.Key]=pair.Value;
            Version++;
        }
        // One text in a line, Polish and translated, with a tab between them. A line break inside is written as \n.
        public static Dictionary<string,string> Read(string file)
        {
            var texts=new Dictionary<string,string>();
            foreach(string line in file.Split('\n'))
            {
                int tab=line.IndexOf('\t');
                if(tab<1 || line[0]=='#') continue;
                texts[line.Substring(0,tab).Replace("\\n","\n")]=line.Substring(tab+1).TrimEnd('\r').Replace("\\n","\n");
            }
            return texts;
        }
        public static string L(string text)
        {
            if(Polish || string.IsNullOrEmpty(text)) return text;
            if(seen.TryGetValue(text,out string ready)) return ready;
            // Texts with numbers keep changing, so the memory is emptied now and then.
            if(seen.Count>2000) seen.Clear();
            return seen[text]=Translate(text);
        }
        static string Translate(string text)
        {
            if(list.TryGetValue(text,out string whole)) return whole;
            int from=0, to=text.Length;
            while(from<to && text[from]==' ') from++;
            while(to>from && text[to-1]==' ') to--;
            string core=text.Substring(from,to-from);
            if(core=="") return text;
            // Spaces around a piece of a sentence belong to the sentence.
            if(list.TryGetValue(core,out string found)) return text.Substring(0,from)+found+text.Substring(to);
            if(core.IndexOf("  ",StringComparison.Ordinal)<0) { Miss(core); return text; }
            // "E   Otwórz      Esc   Wróć": wide gaps divide separate texts.
            var result=new StringBuilder(text.Substring(0,from));
            int at=0;
            while(at<core.Length)
            {
                int gap=core.IndexOf("  ",at,StringComparison.Ordinal);
                string part=gap<0?core.Substring(at):core.Substring(at,gap-at);
                if(list.TryGetValue(part,out string word)) result.Append(word);
                else { Miss(part); result.Append(part); }
                if(gap<0) break;
                at=gap;
                while(at<core.Length && core[at]==' ') { result.Append(' '); at++; }
            }
            return result.Append(text.Substring(to)).ToString();
        }
        static void Miss(string text)
        {
            if(Unknown==null) return;
            foreach(char c in text) if(char.IsLetter(c)) { Unknown.Add(text); return; }
        }
    }
}
