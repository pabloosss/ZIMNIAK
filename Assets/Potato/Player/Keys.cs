using System.Text.RegularExpressions;
using UnityEngine;
using static Potato.Words;

namespace Potato
{
    enum Act { Forward, Back, Left, Right, Run, Take, Throw, Use, Shop, Plan, Pause, Tip1, Tip2, Tip3, Count }

    // Which key does what. The player can change every one of them in the options.
    static class Keys
    {
        static readonly KeyCode[] first={KeyCode.W,KeyCode.S,KeyCode.A,KeyCode.D,KeyCode.LeftShift,KeyCode.Mouse0,KeyCode.Mouse1,
            KeyCode.E,KeyCode.Q,KeyCode.Tab,KeyCode.P,KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.Alpha3};
        public static readonly string[] Names={"Do przodu","Do tyłu","W lewo","W prawo","Bieg","Zbieraj i kręć korbą","Wrzucaj",
            "Kup i użyj","Ulepszenia","Droga ziemniaka","Pauza","Podpowiedź 1","Podpowiedź 2","Podpowiedź 3"};
        // How the prompts in the code call them.
        static readonly string[] signs={"W","S","A","D","Shift","LPM","PPM","E","Q","Tab","P","1","2","3"};
        static readonly KeyCode[] now=(KeyCode[])first.Clone();
        static readonly KeyCode[] all=(KeyCode[])System.Enum.GetValues(typeof(KeyCode));
        public static int Version {get; private set;}

        static string Pref(int i) => "klawisz"+i;
        public static void Load()
        {
            for(int i=0;i<now.Length;i++)
            {
                now[i]=(KeyCode)(int)PlayerPrefs.GetFloat(Pref(i),(int)first[i]);
                if(now[i]==KeyCode.None || !System.Enum.IsDefined(typeof(KeyCode),now[i])) now[i]=first[i];
            }
            Version++;
        }
        static bool Mouse(KeyCode key) => key>=KeyCode.Mouse0 && key<=KeyCode.Mouse6;
        static bool Pressed(KeyCode key) => Mouse(key)?Input.GetMouseButtonDown(key-KeyCode.Mouse0):Input.GetKeyDown(key);
        public static bool Down(Act act) => Pressed(now[(int)act]);
        public static bool Held(Act act)
        {
            var key=now[(int)act];
            return Mouse(key)?Input.GetMouseButton(key-KeyCode.Mouse0):Input.GetKey(key);
        }
        public static float Way(Act less,Act more) => (Held(more)?1:0)-(Held(less)?1:0);

        // The key that has just gone down, for the options. Escape always opens the menu, so it cannot be chosen.
        public static KeyCode Any()
        {
            foreach(var key in all) if(key!=KeyCode.None && key!=KeyCode.Escape && key<=KeyCode.Mouse6 && Pressed(key)) return key;
            return KeyCode.None;
        }
        // Two actions never share a key: the other one takes over the old key.
        public static void Set(int act,KeyCode key)
        {
            int other=System.Array.IndexOf(now,key);
            if(other>=0) Keep(other,now[act]);
            Keep(act,key);
            PlayerPrefs.Save();
            Version++;
        }
        static void Keep(int act,KeyCode key)
        {
            now[act]=key;
            PlayerPrefs.SetFloat(Pref(act),(int)key);
        }
        public static void Reset()
        {
            for(int i=0;i<now.Length;i++) Keep(i,first[i]);
            PlayerPrefs.Save();
            Version++;
        }

        public static bool Known(string sign) => sign=="Esc" || sign=="Spacja" || sign=="WASD" || System.Array.IndexOf(signs,sign)>=0;
        // The real key behind the name used in a prompt.
        public static string Show(string sign)
        {
            if(sign=="WASD")
            {
                string row=Name(now[0])+Name(now[2])+Name(now[1])+Name(now[3]);
                return row.Length==4?row:Name(now[0])+" "+Name(now[2])+" "+Name(now[1])+" "+Name(now[3]);
            }
            int act=System.Array.IndexOf(signs,sign);
            return act<0?L(sign):Name(now[act]);
        }
        public static string Name(Act act) => Name(now[(int)act]);
        static string Name(KeyCode key)
        {
            if(key>=KeyCode.Alpha0 && key<=KeyCode.Alpha9) return (key-KeyCode.Alpha0).ToString();
            if(key>=KeyCode.Keypad0 && key<=KeyCode.Keypad9) return "Num "+(key-KeyCode.Keypad0);
            switch(key)
            {
                case KeyCode.Mouse0: return "LPM";
                case KeyCode.Mouse1: return "PPM";
                case KeyCode.Mouse2: return L("Kółko");
                case KeyCode.LeftShift: return "Shift";
                case KeyCode.LeftControl: return "Ctrl";
                case KeyCode.LeftAlt: return "Alt";
                case KeyCode.RightShift: return "Shift 2";
                case KeyCode.RightControl: return "Ctrl 2";
                case KeyCode.RightAlt: case KeyCode.AltGr: return "Alt 2";
                case KeyCode.Space: return L("Spacja");
                case KeyCode.Return: return "Enter";
                case KeyCode.UpArrow: return L("Góra");
                case KeyCode.DownArrow: return L("Dół");
                case KeyCode.LeftArrow: return L("Lewo");
                case KeyCode.RightArrow: return L("Prawo");
                case KeyCode.BackQuote: return "`";
                case KeyCode.Minus: return "-";
                case KeyCode.Equals: return "=";
                case KeyCode.Comma: return ",";
                case KeyCode.Period: return ".";
                case KeyCode.Slash: return "/";
                case KeyCode.Backslash: return "\\";
                case KeyCode.Semicolon: return ";";
                case KeyCode.Quote: return "'";
                case KeyCode.LeftBracket: return "[";
                case KeyCode.RightBracket: return "]";
                default: return Mouse(key)?L("Mysz ")+(key-KeyCode.Mouse0+1):key.ToString();
            }
        }
        static readonly Regex sentence=new Regex(@"\b(LPM|PPM|LMB|RMB|Tab|E|Q)\b");
        // Whole sentences name keys too: "trzymaj LPM", "naciśnij E".
        public static string Prose(string text)
        {
            text=L(text);
            return sentence.Replace(text,found =>
            {
                string sign=found.Value=="LMB"?"LPM":found.Value=="RMB"?"PPM":found.Value, shown=Show(sign);
                return shown=="LPM"?L("LPM"):shown=="PPM"?L("PPM"):shown;
            });
        }
    }
}
