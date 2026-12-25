using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Potato
{
    // Three farms, each in its own file. A farm turns into text on the main thread. Files are written,
    // checked and swapped in the background, one save after another, because a disk may take a long moment.
    internal static class SaveGame
    {
        internal const int Slots=3;
        static string folder;
        static Task<bool> last=Task.FromResult(true);
        static int slot, failures;
        // The farm being played. Every save and load below uses it.
        internal static int Slot { get => slot; set => slot=Mathf.Clamp(value,0,Slots-1); }
        // The engine gives out this folder only on the main thread.
        // The first farm keeps the name from the time when there was only one.
        static string FileOf(int i) => Path.Combine(folder??=Application.persistentDataPath,i==0?"farma-v1.json":"farma-v1-"+(i+1)+".json");
        internal static bool Exists(int i) => File.Exists(FileOf(i))||File.Exists(FileOf(i)+".bak");
        internal static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        // True once after a save in the background has failed.
        internal static bool TakeFailure() => Interlocked.Exchange(ref failures,0)>0;

        // Without waiting, true means only that the farm is valid and its save is on the way.
        internal static bool Write(Farm f,bool wait)
        {
            if(!f.Valid()) return false;
            f.savedAt=Now;
            string file=FileOf(slot), text;
            try { text=JsonUtility.ToJson(f); }
            catch(Exception e) { Debug.LogWarning(e.Message); return false; }
            last=last.ContinueWith(_ =>
            {
                bool ok=Store(file,text);
                if(!ok && !wait) Interlocked.Increment(ref failures);
                return ok;
            },TaskScheduler.Default);
            return !wait || last.Result;
        }
        static bool Store(string file,string text)
        {
            try
            {
                File.WriteAllText(file+".tmp",text);
                if(File.ReadAllText(file+".tmp")!=text) return false;
                if(File.Exists(file))
                {
                    if(Read(file)!=null) File.Copy(file,file+".bak",true);
                    File.Replace(file+".tmp",file,null);
                }
                else File.Move(file+".tmp",file);
                return true;
            }
            catch(Exception e) { Debug.LogWarning(e.Message); return false; }
        }
        static Farm Read(string file)
        {
            try
            {
                if(!File.Exists(file)) return null;
                var data=JsonUtility.FromJson<Farm>(File.ReadAllText(file));
                return data!=null && data.Upgrade()?data:null;
            }
            catch(Exception e) { Debug.LogWarning(e.Message); return null; }
        }
        internal static Farm Load(int i)
        {
            // The newest save may still be on its way to the disk.
            last.Wait();
            return Read(FileOf(i))??Read(FileOf(i)+".bak");
        }
        internal static bool Delete(int i)
        {
            last.Wait();
            try
            {
                foreach(string end in new[]{"",".bak",".tmp"}) File.Delete(FileOf(i)+end);
                return true;
            }
            catch(Exception e) { Debug.LogWarning(e.Message); return false; }
        }
    }
}
