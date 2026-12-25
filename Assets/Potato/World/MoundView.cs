using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Heaps of earth with wild potatoes. All of them share the meshes of the first one.
    public sealed partial class Yard
    {
        readonly Transform[] mounds=new Transform[Mounds.Count], moundCrop=new Transform[Mounds.Count];
        readonly float[] moundShake=new float[Mounds.Count];

        void BuildMounds()
        {
            for(int i=0;i<Mounds.Count;i++)
            {
                mounds[i]=m.Group(root,"Kopiec",new Vector3(Mounds.X(i),0,Mounds.Z(i)));
                mounds[i].localRotation=Quaternion.Euler(0,i*83,0);
                var heap=m.Group(mounds[i],"Ziemia",Vector3.zero);
                moundCrop[i]=m.Group(mounds[i],"Dzikie ziemniaki",Vector3.zero);
                if(i>0) { Copy(mounds[0].GetChild(0),heap); Copy(moundCrop[0],moundCrop[i]); continue; }
                m.Soft(heap,0,.05f,0,1.02f,.36f,.92f,"7A4E30");
                m.Soft(heap,.12f,.12f,.05f,.7f,.4f,.66f,"8A5A38");
                m.Soft(heap,-.2f,.09f,-.12f,.46f,.27f,.42f,"6B4329");
                for(int j=0;j<9;j++)
                {
                    float a=j*2.4f, r=.44f+.07f*(j%3);
                    m.Round(heap,Mathf.Cos(a)*r,.035f,Mathf.Sin(a)*r*.92f,.11f+.03f*(j%3),.08f,.1f+.02f*(j%2),j%2==0?"5E3A24":"8A5A38");
                }
                m.Fuse(heap);
                for(int j=0;j<5;j++)
                {
                    float a=j*2.4f+.5f, r=.12f+.075f*j;
                    m.Soft(moundCrop[0],Mathf.Cos(a)*r,.31f-.032f*j,Mathf.Sin(a)*r,.185f,.14f,.15f,j%2==0?"C4803A":"B66B32").localRotation=Quaternion.Euler(12*j,a*57,17);
                }
                for(int j=0;j<4;j++)
                    m.Soft(moundCrop[0],.07f*Mathf.Cos(j*1.57f),.44f,.07f*Mathf.Sin(j*1.57f),.15f,.035f,.08f,j%2==0?Leaf:"5E8F2E").localRotation=Quaternion.Euler(0,-j*90,24);
                m.Can(moundCrop[0],0,.37f,0,.028f,.16f,"5E8F2E");
                m.Fuse(moundCrop[0]);
            }
        }
        void Copy(Transform from,Transform to)
        {
            foreach(var part in from.GetComponentsInChildren<MeshFilter>())
                if(part.sharedMesh && part.GetComponent<MeshRenderer>().enabled)
                    m.Piece(to,part.sharedMesh,part.GetComponent<MeshRenderer>().sharedMaterial,Vector3.zero);
        }
        public Transform Mound(int i) => mounds[i];
        // The mound in the stream trembles before it opens.
        public void ShakeMound(int i) => moundShake[i]=1;
        void MoundsView(float dt)
        {
            for(int i=0;i<mounds.Length;i++)
            {
                bool here=i<f.MoundsHere;
                SetVisible(mounds[i],here);
                if(!here) continue;
                float grown=game.MoundGrowth(i);
                bool ready=grown>=1;
                SetVisible(moundCrop[i],grown>.55f);
                moundShake[i]=Mathf.Max(0,moundShake[i]-dt*4);
                float breath=ready?.02f*Mathf.Sin(Time.time*2.6f+i):0, shake=moundShake[i]*Mathf.Sin(Time.time*55)*.05f;
                float up=.24f+.76f*grown+breath+moundShake[i]*.14f;
                mounds[i].localScale=new Vector3(.8f+.2f*grown+shake,up,.8f+.2f*grown-shake);
                float sprout=Mathf.Clamp01((grown-.55f)/.45f);
                if(sprout>0) moundCrop[i].localScale=Vector3.one*Mathf.Max(.05f,sprout);
            }
        }
    }
}
