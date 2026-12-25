using System;

namespace Potato
{
    // The hand crank shared by all machines. A pointer sweeps once per turn. A press in the
    // green zone finishes the turn early and builds a combo that passes more rows at once.
    // Holding the button also works, one turn after another, only without the combo.
    public sealed class Crank
    {
        public enum Beat { None, Start, Good, Miss, Slow }
        public const float Turn=.8f, From=.56f, To=.86f;
        public const int ComboStep=3, MostExtra=3;
        public float phase { get; private set; }
        public int combo { get; private set; }
        public bool running { get; private set; }
        public Beat beat { get; private set; }
        public bool Green => running && phase>=From && phase<=To;
        // Extra rows for each three good turns in a row.
        public int Extra => Math.Min(MostExtra,combo/ComboStep);

        public void Stop() { running=false; phase=combo=0; beat=Beat.None; }

        // Returns how many rows this moment passes: zero, or the base plus the combo.
        public int Step(float dt,bool tap,bool held,int rows)
        {
            beat=Beat.None;
            if(!running)
            {
                if(!tap && !held) return 0;
                running=true;
                phase=0;
                beat=Beat.Start;
                return rows;
            }
            phase+=dt/Turn;
            if(tap)
            {
                bool good=Green;
                phase=0;
                combo=good?combo+1:0;
                beat=good?Beat.Good:Beat.Miss;
                return good?rows+Extra:0;
            }
            if(phase<1) return 0;
            phase=0;
            combo=0;
            if(!held) { running=false; return 0; }
            beat=Beat.Slow;
            return rows;
        }
    }
}
