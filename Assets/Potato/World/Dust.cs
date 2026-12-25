using UnityEngine;

namespace Potato
{
    // Clods thrown up from a bed.
    public sealed partial class Yard
    {
        readonly Transform[] groundBits=new Transform[16];
        readonly Vector3[] spray=new Vector3[16];
        Vector3 burstOrigin;
        float burstTime;
        public void DirtBurst(int i)
        {
            burstOrigin=beds[i].transform.position+Vector3.up*.16f;
            burstTime=.6f;
            for(int j=0;j<groundBits.Length;j++)
            {
                float angle=j*2.39f, speed=.55f+(j%4)*.36f;
                spray[j]=new Vector3(Mathf.Cos(angle)*speed,1.25f+(j%5)*.32f,Mathf.Sin(angle)*speed);
            }
        }
        void AnimateDirt(float dt)
        {
            if(burstTime<=0) return;
            burstTime-=dt;
            float t=.6f-burstTime;
            for(int i=0;i<groundBits.Length;i++)
            {
                var tr=groundBits[i];
                Vector3 p=burstOrigin+spray[i]*t-Vector3.up*(4.9f*t*t);
                tr.gameObject.SetActive(p.y>.2f && burstTime>0);
                tr.position=p;
                tr.Rotate(9,11,0);
            }
        }
        void BuildDirt()
        {
            for(int i=0;i<groundBits.Length;i++)
            {
                var tr=groundBits[i]=m.Round(root,0,0,0,.074f,.048f,.066f,i%2==0?"755135":"503122");
                tr.gameObject.SetActive(false);
            }
        }
    }
}
