using System;

namespace Potato
{
    // Things that grandpa left on the farm. Eight lie hidden outside, four turn up on the way.
    public sealed class Keepsake
    {
        public readonly string name, riddle, note;
        public readonly Stat stat;
        public readonly int amount;     // Zero when the thing has to be found by the player.
        public Keepsake(string name,string riddle,string note,Stat stat=Stat.Grown,int amount=0)
        {
            this.name=name; this.riddle=riddle; this.note=note; this.stat=stat; this.amount=amount;
        }
        public bool Hidden => amount==0;
    }

    public static class Keepsakes
    {
        static readonly Keepsake[] all=
        {
            new Keepsake("Kaszkiet","Strach na wróble też marznie w głowę.",
                "Pożyczyłem go strachowi na jedną noc. Wyglądał w nim lepiej ode mnie, więc już tak zostało."),
            new Keepsake("Klucz trzynastka","Trzynastka ginie zawsze tam, gdzie ostatnio coś warczało.",
                "Tym jednym kluczem naprawiałem ciągnik, pralkę babci i raz zegar na wieży."),
            new Keepsake("Zegarek na łańcuszku","Kto za wcześnie wstaje, ten potem drzemie na słomie.",
                "Spóźniał się siedem minut na dobę. Mówiłem wszystkim, że to świat się spieszy."),
            new Keepsake("Harmonijka","Na samym końcu drogi między polami najdalej niesie się melodia.",
                "Ziemniaki rosną szybciej, kiedy im się gra. Nie mam dowodów, ale nikt nie udowodnił, że nie."),
            new Keepsake("Słoik nasion","Najdalszy kąt od garażu, po tej stronie, gdzie zachodzi słońce.",
                "Pierwsza odmiana, którą wyhodowałem. Miała smakować jak ziemniak i smakowała. Pełny sukces."),
            new Keepsake("Podkowa","Wisi przy bramie, przez którą wszystko odjeżdża do miasta.",
                "Po klaczy Kasztance. Szczęście przynosi temu, kto rano wstaje i zamyka za sobą bramę."),
            new Keepsake("Zdjęcie z babcią","Daleko na południu, za ostatnim polem po stronie stawu.",
                "Nasze pierwsze zbiory. Trzy worki i jeden odcisk. Babcia mówiła, że to ona kopała."),
            new Keepsake("Proca","Za skrzynią na plony, gdzie nikt nie zagląda.",
                "Zabrana sąsiadowi w 1961 roku. Oddam, jak przeprosi."),
            new Keepsake("Stary plan pola","Wyjdzie z ziemi, gdy przekopiesz dwanaście grządek.",
                "Narysowałem tu osiemnaście pól, kiedy miałem jedno. Teraz widzisz, że plan był dobry, tylko ja za wolny.",Stat.Beds,12),
            new Keepsake("Puchar z dożynek","Komisja przyzna go za trzy rekordowe bulwy złapane na taśmie.",
                "Za ziemniaka większego od buta. But był mój, rozmiar 45.",Stat.Records,3),
            new Keepsake("List od burmistrza","Przyjdzie z miasta po dziesięciu wykonanych umowach.",
                "Pisał, że miasto nie zapomni o moich ziemniakach. Zapomniało. Ale Tobie już nie zapomni.",Stat.Contracts,10),
            new Keepsake("Zeszyt z przepisami","Klient znajdzie go w starej szufladzie, gdy sprzedasz tysiąc paczek.",
                "Babcia zapisała tu, jak usmażyć najlepsze chipsy na świecie. Ostatnia strona jest w piwnicy.",Stat.Packs,1000)
        };
        public static int Count => all.Length;
        public static Keepsake At(int i) => all[i];
    }

    public sealed partial class Farm
    {
        // One bit for each keepsake. The cellar opens once, with all of them.
        public int keepsakes;
        public bool vault;
        public const double KeepsakeBonus=.02, VaultBonus=.2;
        public bool Has(int keepsake) => (keepsakes>>keepsake & 1)!=0;
        public int KeepsakeCount => Bits(keepsakes);
        public double Heritage => 1+KeepsakeBonus*KeepsakeCount+(vault?VaultBonus:0);
        static int Bits(int set)
        {
            int n=0;
            for(;set!=0;set&=set-1) n++;
            return n;
        }
    }

    public sealed partial class Business
    {
        // The player picks up a hidden keepsake.
        public bool PickKeepsake(int i)
        {
            if(i<0 || i>=Keepsakes.Count || !Keepsakes.At(i).Hidden || f.Has(i)) return false;
            f.keepsakes|=1<<i;
            return true;
        }
        // The next keepsake earned by work, or -1.
        public int EarnedKeepsake()
        {
            for(int i=0;i<Keepsakes.Count;i++)
            {
                var k=Keepsakes.At(i);
                if(k.Hidden || f.Has(i) || f.Total(k.stat)<k.amount) continue;
                f.keepsakes|=1<<i;
                return i;
            }
            return -1;
        }
        public bool CanOpenVault => !f.vault && f.KeepsakeCount==Keepsakes.Count;
        public bool OpenVault()
        {
            if(!CanOpenVault) return false;
            f.vault=true;
            return true;
        }
    }
}
