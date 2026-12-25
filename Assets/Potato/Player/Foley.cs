using UnityEngine;

namespace Potato
{
    // Short, pooled one-shots. Throttle contacts when several potatoes land together.
    public sealed class Foley
    {
        readonly AudioSource[] channels=new AudioSource[8];
        readonly AudioClip pail,chop,rustle,snap,wood,water;
        static AudioClip bell,pop,shot,coin,fanfare,bonk,wind;
        readonly AudioSource oil,hum;
        // Volumes from the options: what the player does, what the farm does, buttons and messages.
        public static float Own=1, Farm=1, Menu=1;
        float lastHit=-1,lastRustle=-1;
        int next;
        public Foley(GameObject listener)
        {
            listener.AddComponent<AudioListener>();
            wood=Resources.Load<AudioClip>("Foley/Wood");
            water=Resources.Load<AudioClip>("Foley/Water");
            oil=listener.AddComponent<AudioSource>();
            oil.playOnAwake=false;
            oil.volume=0;
            oil.loop=true;
            oil.clip=Resources.Load<AudioClip>("Foley/Oil");
            pail=Resources.Load<AudioClip>("Foley/Pail");
            chop=Resources.Load<AudioClip>("Foley/Chop");
            rustle=Resources.Load<AudioClip>("Foley/Rustle");
            snap=Resources.Load<AudioClip>("Foley/Snap");
            if(!bell) Compose();
            hum=listener.AddComponent<AudioSource>();
            hum.playOnAwake=false;
            hum.volume=0;
            hum.loop=true;
            hum.clip=wind;
            for(int i=0;i<channels.Length;i++)
            {
                var source=listener.AddComponent<AudioSource>();
                source.playOnAwake=false;
                source.spatialBlend=0;
                channels[i]=source;
            }
        }
        const int Rate=22050;
        static AudioClip Clip(string name,float seconds,System.Func<float,float> wave)
        {
            var data=new float[(int)(Rate*seconds)];
            for(int i=0;i<data.Length;i++) data[i]=Mathf.Clamp(wave((float)i/Rate),-1,1);
            var clip=AudioClip.Create(name,data.Length,1,Rate,false);
            clip.SetData(data,0);
            return clip;
        }
        // Short effects made of plain waves. Drawn once for the whole program.
        static void Compose()
        {
            float Tone(float hz,float t) => Mathf.Sin(2*Mathf.PI*hz*t);
            bell=Chime();
            // A potato that pops into the tank: a quick slide upwards.
            pop=Clip("Hop",.11f,t => .8f*Mathf.Sin(2*Mathf.PI*(300*t+2400*t*t))*Mathf.Min(1,t*500)*Mathf.Exp(-t*34));
            shot=Clip("Strzał",.12f,t => (.75f*Mathf.Sin(2*Mathf.PI*(330*t-900*t*t))+.25f*Mathf.Sin(t*t*91000)*Mathf.Exp(-t*90))*Mathf.Min(1,t*900)*Mathf.Exp(-t*30));
            coin=Clip("Moneta",.3f,t => .42f*(t<.05f?Tone(1318,t):Tone(1976,t)+.3f*Tone(3951,t))*Mathf.Min(1,t*900)*Mathf.Exp(-t*13));
            bonk=Clip("Stuk",.22f,t => .9f*Mathf.Sin(2*Mathf.PI*(210*t-190*t*t))*Mathf.Min(1,t*900)*Mathf.Exp(-t*18));
            float[] notes={523,659,784,1047};
            fanfare=Clip("Fanfara",1,t =>
            {
                float sum=0;
                for(int j=0;j<notes.Length;j++)
                {
                    float at=t-j*.085f;
                    if(at>0) sum+=(Tone(notes[j],at)+.35f*Tone(notes[j]*2,at)+.15f*Tone(notes[j]*3,at))*Mathf.Min(1,at*300)*Mathf.Exp(-at*4.2f);
                }
                return .3f*sum*Mathf.Min(1,(1-t)*8);
            });
            // The wind of the vacuum. The ends meet, so it can run in a loop.
            var noise=new float[Rate*2];
            uint seed=77;
            float low=0, soft=0;
            for(int pass=0;pass<2;pass++) for(int i=0;i<noise.Length;i++)
            {
                seed=seed*1664525+1013904223;
                low+=((seed>>16)/32768f-1-low)*.16f;
                soft+=(low-soft)*.4f;
                float t=(float)i/Rate;
                noise[i]=.75f*soft+.09f*Tone(118,t)+.05f*Tone(236,t);
            }
            for(int i=0;i<400;i++) noise[i]=Mathf.Lerp(noise[noise.Length-400+i],noise[i],i/400f);
            wind=AudioClip.Create("Wiatr",noise.Length-400,1,Rate,false);
            var loop=new float[noise.Length-400];
            System.Array.Copy(noise,loop,loop.Length);
            wind.SetData(loop,0);
        }
        // A field bell: a few tones that die away one after another.
        static AudioClip Chime()
        {
            const int rate=22050;
            float[] tone={440,880,1056,1318,1760,2349}, power={.5f,.42f,.3f,.2f,.13f,.07f};
            var data=new float[rate*2];
            for(int i=0;i<data.Length;i++)
            {
                float t=(float)i/rate, sum=0;
                for(int j=0;j<tone.Length;j++) sum+=power[j]*Mathf.Sin(2*Mathf.PI*tone[j]*t)*Mathf.Exp(-t*(1.4f+j*.9f));
                data[i]=.55f*sum*Mathf.Min(1,t*300)*Mathf.Min(1,(2-t)*4);
            }
            var clip=AudioClip.Create("Dzwon",data.Length,1,rate,false);
            clip.SetData(data,0);
            return clip;
        }
        public void Bell() => Play(bell,.6f,1,Farm);
        void Play(AudioClip clip,float volume,float pitch,float group)
        {
            if(!clip || group<=0) return;
            AudioSource s=channels[next];
            next=(next+1)%channels.Length;
            s.pitch=pitch;
            s.PlayOneShot(clip,volume*group);
        }
        public void Sizzle(float intensity)
        {
            if(intensity>0 && !oil.isPlaying) oil.Play();
            oil.volume=Mathf.MoveTowards(oil.volume,.42f*intensity*Farm,Time.unscaledDeltaTime*3);
            if(intensity<=0 && oil.volume<=0 && oil.isPlaying) oil.Stop();
        }
        // The motor of the vacuum speeds up when the button goes down.
        public void Hum(float power)
        {
            if(power>0 && !hum.isPlaying) hum.Play();
            hum.volume=Mathf.MoveTowards(hum.volume,.34f*power*Own,Time.unscaledDeltaTime*2.6f);
            hum.pitch=Mathf.MoveTowards(hum.pitch,power>0?1.12f:.6f,Time.unscaledDeltaTime*2.2f);
            if(power<=0 && hum.volume<=0 && hum.isPlaying) hum.Stop();
        }
        float lastPop=-1, lastCoin=-1;
        // Every next one in a row is a little higher, up to two octaves.
        static float Step(int run) => Mathf.Pow(2,Mathf.Min(24,run*.5f)/12);
        public void Pop(int run)
        {
            if(Time.time-lastPop<.035f) return;
            lastPop=Time.time;
            Play(pop,.42f,.85f*Step(run),Own);
        }
        public void Shot(int run)
        {
            if(Time.time-lastPop<.045f) return;
            lastPop=Time.time;
            Play(shot,.4f,.9f*Step(run/2),Own);
        }
        public void Coin(int run)
        {
            if(Time.time-lastCoin<.09f) return;
            lastCoin=Time.time;
            Play(coin,.3f,.8f*Step(run/2),Own);
        }
        public void Fanfare() => Play(fanfare,.6f,1,Menu);
        public void Bonk() => Play(bonk,.7f,1+.05f*(next%3),Own);
        public void Deny() => Play(bonk,.3f,.7f,Menu);
        public void Dig() => Play(rustle,.3f,1.2f+.06f*next,Own);
        public void Store() => Play(wood,.63f,1+next*.018f,Menu);
        // The same thud when the farm puts something into a crate by itself.
        public void Drop() => Play(wood,.63f,1+next*.018f,Farm);
        // Packets landing in the crate, quieter from afar.
        public void Packet(float near) => Play(rustle,.3f*near,1.5f+.04f*next,Farm);
        public void Water() => Play(water,.41f,1.18f,Own);
        public void Impact(float speed)
        {
            if(speed<1.1f || Time.time-lastHit<.065f) return;
            lastHit=Time.time;
            Play(pail,Mathf.Min(.32f,.048f*speed),.79f+next*.06f,Own);
        }
        public void Bucket(int count) => Play(pail,.58f,1+.065f*Mathf.Min(5,count)+.014f*Mathf.Max(0,count-5),Own);
        public void Click() => Play(snap,.34f,1.08f,Menu);
        public void Tick() => Play(snap,.12f,1.5f,Menu);
        public void Soil()
        {
            if(Time.time-lastRustle<.36f) return;
            lastRustle=Time.time;
            Play(rustle,.24f,1.37f,Own);
        }
        public void Work(int station)
        {
            if(station==0) Play(water,.21f,1.28f+next*.074f,Farm);
            else if(station==2) Play(chop,.54f,1+next*.028f,Farm);
            else if(station==1) Play(snap,.34f,1.28f,Farm);
            else
            {
                if(station==5) Play(snap,.34f,1.08f,Farm);
                if(Time.time-lastRustle<.36f) return;
                lastRustle=Time.time;
                Play(rustle,.24f,1.37f,Farm);
            }
        }
    }
}
