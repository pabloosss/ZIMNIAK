using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // What flies out of the nozzle while the stream works on a bed, and how the bed answers.
    public sealed partial class Yard
    {
        readonly Transform[] seeds=new Transform[Pieces], drops=new Transform[Pieces], feed=new Transform[Pieces];
        const int Pieces=30;
        // One piece of seed, water or feed on its way from the nozzle to a bed.
        struct Morsel { public Vector3 from, to; public float age, time; }
        readonly Morsel[] seedWay=new Morsel[Pieces], dropWay=new Morsel[Pieces], feedWay=new Morsel[Pieces];
        int nextSeed, nextDrop, nextFeed;

        public void InitFieldwork()
        {
            for(int i=0;i<Pieces;i++)
            {
                seeds[i]=m.Soft(root,0,0,0,.155f,.106f,.123f,"CD8B42");
                drops[i]=m.Round(root,0,0,0,.05f,.085f,.05f,"6FDBF8");
                feed[i]=m.Round(root,0,0,0,.05f,.045f,.05f,i%2==0?Oak:Milk);
                foreach(var part in new[]{seeds[i],drops[i],feed[i]}) part.gameObject.SetActive(false);
            }
        }

        // The stream has just finished one stage of a bed.
        public void BedImpact(int i,Soil stage)
        {
            bedPulse[i]=1;
            Vector3 middle=beds[i].transform.position+Vector3.up*.13f, mouth=NozzleMouth;
            void Spread(Morsel[] ways,ref int next,int count,float slow)
            {
                for(int j=0;j<count;j++)
                {
                    float x=count==8?((j*7%20)%5-2)*Furrow:1.8f*Mathf.Sin(4.1f*j), z=count==8?((j*7%20)/5-1.5f)*FieldLayout.Depth/4:1.5f*Mathf.Cos(3.62f*j);
                    ways[next]=new Morsel {from=mouth,to=middle+new Vector3(x,0,z),age=-.011f*j,time=slow};
                    next=(next+1)%Pieces;
                }
            }
            if(stage==Soil.Dug) Spread(seedWay,ref nextSeed,8,.24f);
            else if(stage==Soil.Planted) Spread(dropWay,ref nextDrop,14,.26f);
            else if(stage==Soil.Wet) Spread(feedWay,ref nextFeed,14,.26f);
            else DirtBurst(middle,stage==Soil.Ripe?14:9,1);
        }
        void Scatter(Transform[] parts,Morsel[] ways,float arc,float dt)
        {
            for(int i=0;i<Pieces;i++)
            {
                ref var way=ref ways[i];
                if(way.time<=0) continue;
                way.age+=dt;
                float t=way.age/way.time;
                bool flies=t>0 && t<1;
                SetVisible(parts[i],flies);
                if(t>=1) way.time=0;
                if(!flies) continue;
                parts[i].position=Vector3.Lerp(way.from,way.to,t)+Vector3.up*(4*arc*t*(1-t));
                parts[i].rotation=Quaternion.Euler(t*280,51*i,29*i);
            }
        }

        public void FieldMotion(float dt)
        {
            Scatter(seeds,seedWay,.22f,dt);
            Scatter(drops,dropWay,.16f,dt);
            Scatter(feed,feedWay,.2f,dt);
            for(int i=0;i<f.Area;i++)
            {
                // A bed squeezes together for a moment under every stage of the work.
                if(bedPulse[i]>0)
                {
                    bedPulse[i]=Mathf.Max(0,bedPulse[i]-dt*5);
                    float pulse=Mathf.Sin(bedPulse[i]*Mathf.PI);
                    beds[i].transform.localScale=new Vector3(1,1+.3f*pulse,1);
                }
                var plot=f.plots[i];
                bool irrigation=f.owns[Farm.Sprinkler] && plot.soil==Soil.Wet && plot.growth<.08f;
                SetVisible(sprays[i],irrigation);
                if(irrigation) sprinklers[i].Rotate(0,dt*320,0);
            }
        }
    }
}
