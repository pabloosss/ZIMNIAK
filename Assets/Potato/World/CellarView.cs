using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        // One wide crate for the whole crop, under a roof by the first field.
        public Target cellar;
        MeshRenderer cellarRim;
        readonly Transform[] extensions=new Transform[2];
        TextMesh cellarCount;
        int previousRaw=-1,previousLimit=-1;
        Transform gauge;
        Heap cellarHeap;
        public Vector3 CellarMouth => new Vector3(Handling.CellarX,Handling.CellarLip,Handling.CellarZ);

        void BuildCellar()
        {
            const float x=Handling.CellarX;
            const float mid=Handling.CellarZ, wide=Handling.CellarD+.15f;
            var wall=m.Group(set,"Skrzynia na plony",new Vector3(x,0,mid));
            wall.localRotation=Quaternion.Euler(0,-90,0);
            Ground(new Vector3(x,.6f,mid),new Vector3(1.38f,1.2f,3.22f),1);
            m.Box(wall,0,.065f,0,3.32f,.13f,1.48f,Wood);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(wall,s*1.57f,1.2f,.636f,.133f,2.4f,.154f,Wood);
                m.Box(wall,s*1.57f,2.23f,.31f,.142f,.132f,.91f,Oak);
            }
            m.Box(wall,0,2.38f,.38f,3.51f,.126f,1.02f,Pine);
            m.Box(wall,0,2.33f,-.124f,3.55f,.109f,.062f,Gold);
            m.Box(wall,0,1.905f,.58f,3.14f,.647f,.128f,Pine);
            PotatoPicture(wall,-1.17f,1.905f,.5f,.56f);
            cellarCount=m.Sign(wall,"",.36f,1.905f,.505f,.36f,Milk);
            m.Box(wall,0,1.473f,.601f,2.97f,.105f,.07f,Tin);
            var indicator=m.Group(root,"Wypełnienie",wall.TransformPoint(-1.455f,1.473f,.55f));
            indicator.rotation=wall.rotation;
            gauge=m.Box(indicator,1.455f,0,0,2.91f,.079f,.036f,Gold);
            Vector3 foot=new Vector3(x,0,mid);
            cellar=Hit(Kind.Cellar,0,foot+Vector3.up*.63f,new Vector3(1.5f,1.26f,wide+.1f),true);
            void Side(float cx,float y,float z,float w,float h,float d)
            {
                var c=cellar.gameObject.AddComponent<BoxCollider>();
                c.size=new Vector3(w,h,d);
                c.center=new Vector3(cx,y-.63f,z);
            }
            Side(0,.35f,0,1.37f,.70f,wide);
            for(int s=-1;s<=1;s+=2)
            {
                Side(.655f*s,.845f,0,.069f,.31f,wide);
                Side(0,.845f,(wide*.5f-.03f)*s,1.33f,.31f,.075f);
            }
            var tub=m.Group(wall,"Skrzynia na plony",Vector3.zero);
            m.Box(tub,0,.38f,0,wide-.1f,.59f,1.31f,"684430");
            m.Box(tub,0,.697f,0,wide-.1f,.035f,1.29f,"714933");
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<4;j++)
                {
                    m.Box(tub,0,.238f+.216f*j,s*.654f,wide,.208f,.069f,j%2==0?Wood:"BB7546");
                    m.Box(tub,s*(wide*.5f-.02f),.238f+.216f*j,0,.066f,.208f,1.3f,Wood);
                }
                m.Box(tub,s*(wide*.5f-.02f),.986f,0,.099f,.064f,1.403f,Oak);
            }
            for(int n=0;n<4;n++)
            {
                float at=(wide-.14f)*(n/3f-.5f);
                m.Box(tub,at,.56f,-.707f,.085f,.86f,.061f,Tin);
                for(int j=0;j<4;j++) m.Round(tub,at,.238f+.216f*j,-.74f,.042f,.041f,.029f,Milk);
            }
            cellarRim=m.Box(root,foot.x+.658f,.987f,foot.z,.088f,.063f,wide,Oak).GetComponent<MeshRenderer>();
            // Two levels of extra room behind the wall.
            for(int i=0;i<2;i++)
            {
                var extra=extensions[i]=m.Group(root,"Nadstawka",new Vector3(x-1.11f,.07f+i*1.05f,mid));
                var hull=extra.gameObject.AddComponent<BoxCollider>();
                hull.center=Vector3.up*.51f;
                hull.size=new Vector3(.82f,1.02f,3.14f);
                m.Box(extra,0,.507f,0,.81f,1,3.13f,i==0?Pine:Blue);
                for(int n=-1;n<=1;n++)
                    m.Box(extra,0,.51f,n*1.436f,.824f,1.04f,.092f,Tin);
                m.Box(extra,0,1.005f,0,.842f,.094f,3.21f,Gold);
            }
            // A hill of potatoes, higher in the middle than at the walls.
            const float across=Handling.CellarW*.5f-.07f, along=Handling.CellarD*.5f-.06f;
            bool Hill(Vector3 p) => p.y<.09f+.40f*(1-Mathf.Pow(p.x/(across+.1f),2))*(1-Mathf.Pow(p.z/(along+.1f),4));
            cellarHeap=new Heap(m,root,new Vector3(x,.70f,mid),m.Tuber,Heap.Pack(new Vector3(-across,0,-along),new Vector3(across,.6f,along),.086f,Hill,4),.21f,m.Paint("C4803A"));
            // The back wall is solid even before buying an extension.
            Wall(x-.75f,1.15f,mid,.13f,2.3f,3.16f);
            UpdateCellar(false);
        }

        public void UpdateCellar(bool hover)
        {
            if(previousRaw!=f.rawStock.count || previousLimit!=f.CellarLimit)
            {
                previousRaw=f.rawStock.count;
                previousLimit=f.CellarLimit;
                Caption(cellarCount,Thousands(f.CellarCount)+" / "+Thousands(previousLimit),.36f,2.2f);
                for(int i=0;i<2;i++) extensions[i].gameObject.SetActive(f.Rank(Farm.Silo)>2*i);
                cellarHeap.Fill(f.CellarCount,previousLimit);
                float ratio=(float)f.CellarCount/previousLimit;
                gauge.localPosition=Vector3.right*(1.455f*ratio);
                gauge.localScale=new Vector3(2.91f*ratio,.079f,.036f);
            }
            cellarRim.sharedMaterial=m.Paint(hover?Gold:f.CellarCount==f.CellarLimit?Red:Milk);
        }

        bool CatchCellar(Loose p,Bulb v,ref Vector3 position)
        {
            if(!Handling.CellarCrossing(p.x,p.y,p.z,position.x,position.y,position.z)) return false;
            if(game.CatchInCellar(p.item.id))
            {
                Park(v);
                sound.Drop();
                return true;
            }
            position.y=Handling.CellarLip+.04f;
            v.body.position=position;
            v.body.linearVelocity=new Vector3(2.68f,1.77f,0);
            sound.Impact(3);
            return false;
        }
    }
}
