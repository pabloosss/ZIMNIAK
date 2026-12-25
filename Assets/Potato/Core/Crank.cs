using System;

namespace Potato
{
    // The hand crank shared by all machines. It turns for as long as the button is held, slowly at
    // first and then faster and faster. Let go, and it soon loses its speed.
    public sealed class Crank
    {
        // Seconds for one turn at the start and at full speed, and how long it takes to get there.
        public const float Slow=.7f, Fast=.26f, Warmup=4;
        public float phase { get; private set; }
        public float speed { get; private set; }     // From 0 to 1.
        public bool running { get; private set; }

        public void Stop() { running=false; phase=speed=0; }

        // Returns how many turns have just been finished.
        public int Step(float dt,bool held)
        {
            if(!(dt>0)) return 0;
            if(!held)
            {
                running=false;
                speed=Math.Max(0,speed-dt*2);
                return 0;
            }
            // The first turn is a short one, so that something happens at once.
            if(!running && speed==0) phase=.6f;
            running=true;
            speed=Math.Min(1,speed+dt/Warmup);
            phase+=dt/(Slow+(Fast-Slow)*speed);
            int turns=(int)phase;
            phase-=turns;
            return turns;
        }
    }
}
