using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Small signs of life: smoke, birds, butterflies, falling leaves, fireflies and ducks.
    public sealed partial class Yard
    {
        readonly Transform[] smoke=new Transform[20], butterflies=new Transform[9], birds=new Transform[7],
            fireflies=new Transform[28], drifting=new Transform[12], ducks=new Transform[4];
        static readonly Vector3 Chimney=new Vector3(HouseX+1.5f,6.35f,HouseZ+1.2f), PondAt=new Vector3(Map.PondX,0,Map.PondZ);

        void BuildAmbience()
        {
            for(int i=0;i<smoke.Length;i++)
                smoke[i]=m.Soft(root,0,0,0,1,1,1,"EDE8DF");
            string[] wings={"E9A23B","F6F1E2","7FB2DE"};
            for(int i=0;i<butterflies.Length;i++)
            {
                butterflies[i]=m.Group(root,"Motyl",Vector3.zero);
                Wings(butterflies[i],.055f,.075f,wings[i%3]);
                m.Box(butterflies[i],0,0,0,.012f,.012f,.07f,Dark);
            }
            for(int i=0;i<birds.Length;i++)
            {
                birds[i]=m.Group(root,"Ptak",Vector3.zero);
                Wings(birds[i],.72f,.26f,"3C4250");
                m.Soft(birds[i],0,0,0,.2f,.17f,.72f,"3C4250");
            }
            for(int i=0;i<fireflies.Length;i++)
                fireflies[i]=m.Round(root,0,0,0,.035f,.035f,.035f,"FFE9A8");
            for(int i=0;i<drifting.Length;i++)
                drifting[i]=m.Box(root,0,0,0,.07f,.006f,.045f,i%3==0?"C9A23C":Leaf);
            for(int i=0;i<ducks.Length;i++)
            {
                var duck=ducks[i]=m.Group(root,"Kaczka",Vector3.zero);
                string body=i==0?"F6F8F4":"C9AE84", head=i==0?"F6F8F4":"2F6B47";
                m.Soft(duck,0,.1f,0,.3f,.25f,.52f,body);
                m.Soft(duck,0,.17f,-.24f,.16f,.13f,.2f,body);
                for(int s=-1;s<=1;s+=2) m.Soft(duck,s*.14f,.15f,-.03f,.07f,.16f,.34f,i==0?"E6E8E2":"8F7650");
                m.Soft(duck,0,.25f,.19f,.12f,.24f,.13f,head);
                m.Soft(duck,0,.37f,.23f,.17f,.17f,.19f,head);
                m.Soft(duck,0,.35f,.35f,.09f,.045f,.13f,"E89A33");
                for(int s=-1;s<=1;s+=2) m.Round(duck,s*.07f,.4f,.28f,.025f,.03f,.025f,Dark);
            }
        }
        void Wings(Transform body,float span,float depth,string color)
        {
            for(int s=-1;s<=1;s+=2)
            {
                var hinge=m.Group(body,"Skrzydło",Vector3.zero);
                m.Box(hinge,s*span*.5f,0,0,span,.006f+span*.02f,depth,color);
            }
        }
        static void Flap(Transform body,float angle)
        {
            body.GetChild(0).localRotation=Quaternion.Euler(0,0,-angle);
            body.GetChild(1).localRotation=Quaternion.Euler(0,0,angle);
        }

        void AmbienceView()
        {
            float t=Time.time;
            for(int i=0;i<smoke.Length;i++)
            {
                float k=Mathf.Repeat(t*.075f+i/(float)smoke.Length,1);
                smoke[i].position=Chimney+new Vector3(k*k*3.2f+.13f*Mathf.Sin(i*2.1f+t*.5f),k*4.2f,k*1.1f+.14f*Mathf.Cos(i*1.7f));
                smoke[i].localScale=Vector3.one*(Mathf.Sin(Mathf.PI*Mathf.Pow(k,.6f))*(.42f+1.15f*k));
            }
            bool day=night<.5f;
            for(int i=0;i<butterflies.Length;i++)
            {
                SetVisible(butterflies[i],day);
                if(!day) continue;
                float a=t*(.22f+.03f*(i%4))+i*2.3f;
                float homeX=i%3==0?-6.5f+i:i%3==1?13.2f:6.2f-i, homeZ=-8.3f-i*4.2f;
                var at=new Vector3(homeX+1.6f*Mathf.Sin(a)+.5f*Mathf.Sin(a*2.7f),.75f+.3f*Mathf.Sin(a*3.1f)+.06f*Mathf.Sin(t*9+i),homeZ+1.5f*Mathf.Cos(a*.8f));
                var step=at-butterflies[i].position;
                butterflies[i].position=at;
                step.y=0;
                if(step.sqrMagnitude>.0000001f) butterflies[i].rotation=Quaternion.LookRotation(step);
                Flap(butterflies[i],18+52*Mathf.Sin(t*17+i));
            }
            float turn=t*.045f;
            for(int i=0;i<birds.Length;i++)
            {
                SetVisible(birds[i],day);
                if(!day) continue;
                // A wedge that circles high over the farm.
                int rank=(i+1)/2;
                float a=turn-rank*.034f, r=56+(i%2==0?1:-1)*rank*1.7f;
                birds[i].position=new Vector3(Map.MidX+Mathf.Cos(a)*r,21+Mathf.Sin(t*.6f+i)*.5f,Map.MidZ+Mathf.Sin(a)*r);
                birds[i].rotation=Quaternion.LookRotation(new Vector3(-Mathf.Sin(a),0,Mathf.Cos(a)));
                Flap(birds[i],10+26*Mathf.Sin(t*5.5f+i*.8f));
            }
            bool dark=night>.35f;
            for(int i=0;i<fireflies.Length;i++)
            {
                SetVisible(fireflies[i],dark);
                if(!dark) continue;
                float a=t*.21f+i*1.37f;
                fireflies[i].position=new Vector3(Map.West+2+(i*37.31f)%(Map.East-Map.West-4)+Mathf.Sin(a*1.9f)*.8f,.65f+.5f*Mathf.Sin(a*2.3f+i),Map.South+1+(i*29.17f)%(Map.North-Map.South-4)+Mathf.Cos(a*1.4f)*.8f);
                fireflies[i].localScale=Vector3.one*(.045f*Mathf.Max(0,Mathf.Sin(t*1.7f+i*2.4f)));
            }
            for(int i=0;i<drifting.Length;i++)
            {
                float k=Mathf.Repeat(t*.085f+i*.391f,1);
                drifting[i].position=new Vector3(OrchardX-3-(i%4)*5.1f+k*2.6f+.3f*Mathf.Sin(k*9+i),2.6f*(1-k)+.02f,2.5f+i*3.2f+.25f*Mathf.Cos(k*8));
                drifting[i].rotation=Quaternion.Euler(200*k+i*40,310*k,130*k);
                drifting[i].localScale=new Vector3(.07f,.006f,.045f)*Mathf.Min(1,(1-k)*8);
            }
            for(int i=0;i<ducks.Length;i++)
            {
                float a=t*.055f+i*(i==0?0:.42f)+(i==0?0:.55f), r=3.1f+(i%2)*.7f;
                ducks[i].position=PondAt+new Vector3(Mathf.Cos(a)*r,.055f+.012f*Mathf.Sin(t*1.8f+i),Mathf.Sin(a)*r);
                ducks[i].rotation=Quaternion.LookRotation(new Vector3(-Mathf.Sin(a),0,Mathf.Cos(a)));
            }
        }
    }
}
