using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // What flies onto a patch while the player works on it, and how the patch answers.
    public sealed partial class Yard
    {
        const int Pieces=64;
        readonly Transform[] seeds=new Transform[Pieces];
        // One piece of seed on its way to a patch.
        struct Morsel { public Vector3 from, to; public float age, time; }
        readonly Morsel[] seedWay=new Morsel[Pieces];
        int nextSeed;

        public void InitFieldwork()
        {
            for(int i=0;i<Pieces;i++)
            {
                seeds[i]=m.Soft(root,0,0,0,.155f,.106f,.123f,"CD8B42");
                seeds[i].gameObject.SetActive(false);
            }
            BuildSwath();
        }

        // New potatoes fall on a bare patch.
        public void BedImpact(int i)
        {
            bedPulse[i]=1;
            Vector3 middle=beds[i].transform.position+Vector3.up*.13f, mouth=NozzleMouth;
            for(int j=0;j<8;j++)
            {
                seedWay[nextSeed]=new Morsel {from=mouth,to=middle+PlantAt(j*3),age=-.011f*j,time=.24f};
                nextSeed=(nextSeed+1)%Pieces;
            }
            DirtBurst(middle,9,1);
        }

        // Dashes on the ground show how wide a strip the player clears.
        Transform swath;
        void BuildSwath()
        {
            swath=m.Group(root,"Szerokość pasa",Vector3.zero);
            for(int j=0;j<9;j++) m.Box(swath,(j-4)/9f,0,0,.055f,.02f,.075f,Gold);
            for(int s=-1;s<=1;s+=2) m.Box(swath,s*.5f,0,.12f,.012f,.03f,.36f,Milk);
            m.Weld(swath);
            swath.gameObject.SetActive(false);
        }
        public void ShowSwath(bool shown,Vector3 at,float yaw,float wide)
        {
            SetVisible(swath,shown);
            if(!shown) return;
            swath.SetPositionAndRotation(new Vector3(at.x,.27f,at.z),Quaternion.Euler(0,yaw,0));
            swath.localScale=new Vector3(wide,1,1);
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
            for(int i=0;i<f.Area;i++)
            {
                // A bed squeezes together for a moment under the seeds.
                if(bedPulse[i]>0)
                {
                    bedPulse[i]=Mathf.Max(0,bedPulse[i]-dt*5);
                    float pulse=Mathf.Sin(bedPulse[i]*Mathf.PI);
                    beds[i].transform.localScale=new Vector3(1,1+.3f*pulse,1);
                }
            }
        }
    }
}
