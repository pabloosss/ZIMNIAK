using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // What a bed looks like, and what flies out of the nozzle while the stream works on it.
    public sealed partial class Yard
    {
        readonly MeshRenderer[,] fieldRows=new MeshRenderer[Farm.MaxBeds,3];
        readonly Transform[] readyBlooms=new Transform[Farm.MaxBeds], soilSpecks=new Transform[Farm.MaxBeds];
        readonly Transform[] seeds=new Transform[Pieces], drops=new Transform[Pieces], feed=new Transform[Pieces];
        readonly Transform[,] mist=new Transform[Farm.MaxBeds,9];
        readonly Material[,] rowPaint=new Material[Farm.MaxBeds,3];
        readonly float[] bedPulse=new float[Farm.MaxBeds];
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
            for(int i=0;i<beds.Length;i++)
            {
                var t=beds[i].transform;
                readyBlooms[i]=m.Group(t,"Dojrzałe kwiaty",Vector3.zero);
                soilSpecks[i]=m.Group(t,"Nawożona ziemia",Vector3.zero);
                Bloom(readyBlooms[i],Cluster.Petals,.6f,.072f,Milk);
                PlantLayer(soilSpecks[i],Cluster.GrainA,-.102f,.122f,.187f,.039f,.028f,.037f,"E5C982");
                PlantLayer(soilSpecks[i],Cluster.GrainB,.106f,.129f,-.153f,.031f,.029f,.034f,"E5C982");
                for(int j=0;j<9;j++)
                {
                    var drop=mist[i,j]=m.Round(t,0,0,0,.026f,.044f,.026f,"83DBF4");
                    drop.gameObject.SetActive(false);
                }
                readyBlooms[i].gameObject.SetActive(false);
                soilSpecks[i].gameObject.SetActive(false);
            }
        }

        void PaintRow(int i,int j,string paint)
        {
            var row=fieldRows[i,j];
            if(!row) return;
            var next=m.Paint(paint);
            if(rowPaint[i,j]==next) return;
            row.sharedMaterial=next;
            rowPaint[i,j]=next;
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
                    float x=count==6?(j%3-1)*.61f:.84f*Mathf.Sin(4.1f*j), z=count==6?(j<3?-.3f:.3f):.5f*Mathf.Cos(3.62f*j);
                    ways[next]=new Morsel {from=mouth,to=middle+new Vector3(x,0,z),age=-.011f*j,time=slow};
                    next=(next+1)%Pieces;
                }
            }
            if(stage==Soil.Dug) Spread(seedWay,ref nextSeed,6,.24f);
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
                var plot=f.plots[i];
                bool ripe=plot.soil==Soil.Ripe;
                SetVisible(readyBlooms[i],ripe);
                SetVisible(soilSpecks[i],plot.enriched);
                if(ripe)
                {
                    float wobble=Time.time*3f+i;
                    readyBlooms[i].localPosition=Vector3.up*(Mathf.Sin(wobble)*.018f);
                    readyBlooms[i].localScale=Vector3.one*(1+.024f*Mathf.Cos(wobble));
                }
                // A bed squeezes together for a moment under every stage of the work.
                if(bedPulse[i]>0)
                {
                    bedPulse[i]=Mathf.Max(0,bedPulse[i]-dt*5);
                    float pulse=Mathf.Sin(bedPulse[i]*Mathf.PI);
                    beds[i].transform.localScale=new Vector3(1-.035f*pulse,1+.3f*pulse,1-.035f*pulse);
                }
                for(int j=0;j<3;j++) PaintRow(i,j,plot.soil==Soil.Grass?"8D9A4C":plot.soil>=Soil.Wet?"493029":"966141");
                bool irrigation=f.Automated(i) && f.owns[Farm.Sprinkler] && plot.soil==Soil.Wet && plot.growth<.08f;
                if(irrigation) sprinklers[i].Rotate(0,dt*320,0);
                for(int j=0;j<9;j++)
                {
                    var drop=mist[i,j];
                    if(drop.gameObject.activeSelf!=irrigation) drop.gameObject.SetActive(irrigation);
                    if(!irrigation) continue;
                    float t=Mathf.Repeat(Time.time*1.72f+j*.225f,1);
                    var destination=new Vector3((j%3-1)*.612f,.136f,(j/3-1)*.454f);
                    drop.localPosition=Vector3.Lerp(new Vector3(.9f,.594f,.6f),destination,t)+Vector3.up*(1.41f*t*(1-t));
                }
            }
        }
    }
}
