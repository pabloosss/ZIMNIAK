using System;

namespace Potato
{
    // The harder the player works, the more the whole farm earns. It cools down after a while without work.
    public sealed partial class Farm
    {
        public const int ZealSteps=5;
        public const float ZealBonus=.1f;
        public float zeal;                       // From 0 to 1. Each fifth of it raises all prices.
        public int ZealStep => Math.Min(ZealSteps,(int)(zeal*ZealSteps+.0001f));
        public double ZealFactor => 1+ZealBonus*ZealStep;
        bool ZealValid() => zeal>=0 && zeal<=1;
    }

    public sealed partial class Business
    {
        const float ZealHold=7, ZealFade=1f/60;
        float zealRest;
        public void Cheer(float amount)
        {
            if(!(amount>0)) return;
            zealRest=ZealHold;
            f.zeal=Math.Min(1,f.zeal+amount);
        }
        public bool ZealCools => zealRest<=0 && f.zeal>0;
        void TickZeal(float dt)
        {
            if(zealRest>0) { zealRest-=dt; return; }
            f.zeal=Math.Max(0,f.zeal-ZealFade*dt);
        }
    }
}
