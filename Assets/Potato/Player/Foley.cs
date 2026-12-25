using UnityEngine;

namespace Potato
{
    // Short, pooled one-shots. Throttle contacts when several potatoes land together.
    public sealed class Foley
    {
        readonly AudioSource[] channels=new AudioSource[6];
        readonly AudioClip pail,chop,rustle,snap,wood,water;
        static AudioClip bell;
        readonly AudioSource oil;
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
            if(!bell) bell=Chime();
            for(int i=0;i<channels.Length;i++)
            {
                var source=listener.AddComponent<AudioSource>();
                source.playOnAwake=false;
                source.spatialBlend=0;
                channels[i]=source;
            }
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
        public void Bell() => Play(bell,.6f,1);
        void Play(AudioClip clip,float volume,float pitch)
        {
            if(!clip) return;
            AudioSource s=channels[next];
            next=(next+1)%channels.Length;
            s.pitch=pitch;
            s.PlayOneShot(clip,volume);
        }
        public void Sizzle(float intensity)
        {
            if(intensity>0 && !oil.isPlaying) oil.Play();
            oil.volume=Mathf.MoveTowards(oil.volume,.42f*intensity,Time.unscaledDeltaTime*3);
            if(intensity<=0 && oil.volume<=0 && oil.isPlaying) oil.Stop();
        }
        public void Store() => Play(wood,.63f,1+next*.018f);
        // Packets landing in the crate, quieter from afar.
        public void Packet(float near) => Play(rustle,.3f*near,1.5f+.04f*next);
        public void Water() => Play(water,.41f,1.18f);
        public void Impact(float speed)
        {
            if(speed<1.1f || Time.time-lastHit<.065f) return;
            lastHit=Time.time;
            Play(pail,Mathf.Min(.32f,.048f*speed),.79f+next*.06f);
        }
        public void Bucket(int count) => Play(pail,.58f,1+.065f*Mathf.Min(5,count)+.014f*Mathf.Max(0,count-5));
        public void Click() => Play(snap,.34f,1.08f);
        public void Soil()
        {
            if(Time.time-lastRustle<.36f) return;
            lastRustle=Time.time;
            Play(rustle,.24f,1.37f);
        }
        public void Work(int station)
        {
            if(station==0) Play(water,.21f,1.28f+next*.074f);
            else if(station==2) Play(chop,.54f,1+next*.028f);
            else if(station==1) Play(snap,.34f,1.28f);
            else if(station==5) { Soil(); Click(); }
            else Soil();
        }
    }
}
