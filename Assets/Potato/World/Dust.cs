using UnityEngine;

namespace Potato
{
    // Clods thrown up from the ground. A ring of them, so several places can burst at once.
    public sealed partial class Yard
    {
        const int Clods=72;
        readonly Transform[] clods=new Transform[Clods];
        readonly Vector3[] clodWay=new Vector3[Clods];
        readonly float[] clodLife=new float[Clods];
        int nextClod;
        public void DirtBurst(int bed) => DirtBurst(beds[bed].transform.position+Vector3.up*.16f,12,1);
        public void DirtBurst(Vector3 at,int count,float force)
        {
            for(int j=0;j<count;j++)
            {
                int i=nextClod;
                nextClod=(nextClod+1)%Clods;
                float angle=i*2.39996f, speed=(.55f+(i%4)*.36f)*force;
                clodWay[i]=new Vector3(Mathf.Cos(angle)*speed,(1.35f+(i%5)*.36f)*Mathf.Sqrt(force),Mathf.Sin(angle)*speed);
                clodLife[i]=.95f;
                clods[i].position=at+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*(.1f+.05f*(i%4));
                SetVisible(clods[i],true);
            }
        }
        void AnimateDirt(float dt)
        {
            for(int i=0;i<Clods;i++)
            {
                if(clodLife[i]<=0) continue;
                clodLife[i]-=dt;
                var tr=clods[i];
                clodWay[i].y-=9.8f*dt;
                tr.position+=clodWay[i]*dt;
                tr.Rotate(540*dt,660*dt,0);
                if(tr.position.y>.03f && clodLife[i]>0) continue;
                clodLife[i]=0;
                SetVisible(tr,false);
            }
        }
        void BuildDirt()
        {
            for(int i=0;i<Clods;i++)
            {
                float size=.7f+.2f*(i%4);
                clods[i]=m.Round(root,0,0,0,.074f*size,.05f*size,.066f*size,i%3==0?"503122":i%3==1?"755135":"8A6240");
                clods[i].gameObject.SetActive(false);
            }
        }
    }
}
