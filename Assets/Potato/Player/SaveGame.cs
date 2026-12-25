using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Potato
{
    // The farm turns into text on the main thread. Files are written, checked and swapped
    // in the background, one save after another, because a disk may take a long moment.
    internal static class SaveGame
    {
        static string path;
        static Task<bool> last=Task.FromResult(true);
        static int failures;
        // The engine gives out this folder only on the main thread.
        static string PathName => path??=Path.Combine(Application.persistentDataPath,"farma-v1.json");
        internal static bool Exists => File.Exists(PathName)||File.Exists(PathName+".bak");
        internal static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        // True once after a save in the background has failed.
        internal static bool TakeFailure() => Interlocked.Exchange(ref failures,0)>0;

        // Without waiting, true means only that the farm is valid and its save is on the way.
        internal static bool Write(Farm f,bool wait)
        {
            if(!f.Valid()) return false;
            f.savedAt=Now;
            string file=PathName, text;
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
        internal static Farm Load()
        {
            // The newest save may still be on its way to the disk.
            last.Wait();
            return Read(PathName)??Read(PathName+".bak");
        }
    }
}
