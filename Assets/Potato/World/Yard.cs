using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        readonly Models m;
        readonly Transform root, set;
        readonly Business game;
        readonly Farm f;
        readonly Cargo cargo;
        readonly List<NavMeshBuildSource> ground = new List<NavMeshBuildSource>();
        NavMeshData navigation;
        NavMeshDataInstance instance;
        Transform blades;
        Light sun;
        const int RowCount=Farm.Rows;
        internal const float SouthFence=-17f;
        public readonly Target[] beds=new Target[Farm.MaxBeds], stations=new Target[6];
        public Target shop,sale,bucket;

        public Yard(Transform parent,Business business,Material paint,GameObject cratePrefab)
        {
            root=parent; game=business; f=game.f;
            m=new Models(root,paint);
            set=m.scenery;
            cargo=new Cargo(m,root,game.rules);
            Landscape();
            Garage();
            Field();
            Trade(cratePrefab);
            Worktops();
            BuildCellar();
            BuildExtras();
            BuildGate();
            m.Merge();
            BuildPaths();
            MakeWorker();
        }

        Target Hit(Kind kind,int i,Vector3 position,Vector3 size,bool trigger=false)
        {
            var tr=m.Group(root,kind+" "+i,position);
            var col=tr.gameObject.AddComponent<BoxCollider>();
            col.size=size;
            col.isTrigger=trigger;
            var target=tr.gameObject.AddComponent<Target>();
            target.kind=kind; target.index=i;
            return target;
        }
        void Ground(Vector3 center,Vector3 size,int area)
        {
            ground.Add(new NavMeshBuildSource {shape=NavMeshBuildSourceShape.Box,
                transform=Matrix4x4.TRS(center,Quaternion.identity,Vector3.one),size=size,area=area});
        }
        void Wall(float x,float y,float z,float w,float h,float d)
        {
            var tr=m.Group(root,"Kolizja",new Vector3(x,y,z));
            tr.gameObject.AddComponent<BoxCollider>().size=new Vector3(w,h,d);
        }
        void BuildPaths()
        {
            var settings=NavMesh.GetSettingsByIndex(0);
            settings.overrideVoxelSize=true;
            settings.voxelSize=.08f;
            navigation=NavMeshBuilder.BuildNavMeshData(settings,ground,
                new Bounds(new Vector3(0,0,-4.5f),new Vector3(24,6,28)),Vector3.zero,Quaternion.identity);
            if(navigation) instance=NavMesh.AddNavMeshData(navigation);
        }
        public void Dispose()
        {
            if(instance.valid) instance.Remove();
            if(navigation) Object.Destroy(navigation);
            if(dirt) Object.Destroy(dirt);
            foreach(var mesh in clusters) if(mesh) Object.Destroy(mesh);
            m.Dispose();
        }
        void Landscape()
        {
            Random.InitState(385);
            var lamp=m.Group(root,"Słońce",Vector3.zero);
            sun=lamp.gameObject.AddComponent<Light>();
            sun.type=LightType.Directional;
            sun.shadows=LightShadows.Soft;
            sun.shadowStrength=.72f;
            RenderSettings.sun=sun;
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogStartDistance=20;
            RenderSettings.fogEndDistance=77;
            m.Box(set,0,-.19f,0,180,.32f,180,"7FA046");
            Wall(0,-.15f,-4.5f,26,.3f,28);
            Ground(new Vector3(-1,-.12f,-5.7f),new Vector3(16,.24f,21.4f),0);
            m.Ground(root,0,-4,46,52,1024,GroundColor);
            for(int j=0;j<90;j++)
            {
                float x=Random.Range(-8f,8f), z=Random.Range(-1f,3f);
                m.Round(set,x,.003f,z,.13f,.012f,.065f,j%2==0?"BD9053":"E6C387");
            }
            for(int side=-1;side<=1;side+=2)
            {
                const float north=8f, middle=(SouthFence+north)*.5f, length=north-SouthFence;
                float end=side<0?SouthFence:north;
                Wall(10*side,1,middle,.2f,2,length);
                Wall(0,1,end,20,2,.2f);
                for(int j=-10;j<=10;j+=2)
                    m.Box(set,j,.62f,end,.16f,1.24f,.16f,Wood);
                for(int j=1;j<13;j++)
                    m.Box(set,10*side,.62f,SouthFence+length*j/13,.16f,1.24f,.16f,Wood);
                for(int h=0;h<2;h++)
                {
                    m.Box(set,0,.4f+h*.48f,end,20,.14f,.09f,Oak);
                    m.Box(set,10*side,.4f+h*.48f,middle,.09f,.14f,length,Oak);
                }
            }
            for(int j=0;j<85;j++)
            {
                float a=j*2.4f,r=Random.Range(15f,40f);
                float x=Mathf.Cos(a)*r,z=Mathf.Sin(a)*r;
                if(z<0 && Mathf.Abs(x)<12) z=Mathf.Min(z,SouthFence-3.6f);
                if(j%3==0)
                {
                    m.Round(set,x*2,0,z*2,32,Random.Range(8f,25f),30,j%2==0?"658D65":"608377");
                    float cx=x*1.9f, cz=z*1.9f, cy=Random.Range(19f,27f);
                    m.Soft(set,cx,cy,cz,13,3.4f,6,"FFFDF4");
                    m.Soft(set,cx+4.1f,cy+1.1f,cz+.7f,7,4.1f,5,"FFFDF4");
                    m.Soft(set,cx-3.8f,cy+.6f,cz-.4f,6,3.1f,4.6f,"F6F8F4");
                }
                float s=Random.Range(.75f,1.6f);
                m.Can(set,x,1.3f*s,z,.45f*s,2.6f*s,Wood);
                m.Round(set,x,3.8f*s,z,3.8f*s,4.5f*s,3.6f*s,j%2==0?"39794C":"578C37");
                m.Round(set,x+.7f*s,4.5f*s,z-.3f,2.7f*s,2.8f*s,2.5f*s,Leaf);
            }
            for(int j=0;j<170;j++)
            {
                float x=Random.Range(-9.8f,9.8f),z=Random.Range(SouthFence+.2f,7.8f);
                if(x>-7.8f && x<4.2f && z>-15.65f || x>2.8f && x<7.2f && z>-9.55f) continue;
                m.Box(set,x,.105f,z,.042f,.22f,.04f,Leaf,18);
                m.Box(set,x+.04f,.084f,z,.042f,.18f,.04f,"678933",-29);
                if(j%3==0) m.Round(set,x-.03f,.23f,z,.11f,.07f,.11f,j%2==0?Milk:Gold);
            }
            // The orchard and tied hay bales beyond the southern fence mark the far end of the farm.
            for(int j=0;j<6;j++)
            {
                float x=5.56f+j*1.78f,z=SouthFence-2.23f-(j%2)*2.1f;
                m.Can(set,x,.89f,z,.22f,1.78f,Wood);
                m.Round(set,x,2.1f,z,2.78f,2.41f,2.71f,"629449");
                m.Round(set,x+.27f,2.75f,z+.14f,2.33f,1.92f,2.42f,Leaf);
                for(int n=-1;n<=1;n++)
                    m.Round(set,x+.63f*n,1.92f+.24f*n,z+1.16f,.2f,.21f,.2f,n==0?Gold:Red);
            }
            for(int j=0;j<5;j++)
            {
                float x=-5+(j<3?j:j-2.5f)*1.41f, y=j<3?.69f:1.88f, z=SouthFence-1.87f;
                m.Can(set,x,y,z,1.38f,1.35f,"DAA03A").localEulerAngles=Vector3.right*90;
                m.Can(set,x,y,z+.681f,1.22f,.035f,"F5CB70").localEulerAngles=Vector3.right*90;
                for(int s=-1;s<=1;s+=2)
                    m.Can(set,x,y,z+s*.36f,1.405f,.064f,Pine).localEulerAngles=Vector3.right*90;
            }
            m.Can(set,-13,3,14,3.7f,6,Milk);
            m.Round(set,-13,6.1f,14,4.4f,3,4.4f,Red);
            blades=m.Group(root,"Wiatrak",new Vector3(-13,5.6f,11.9f));
            m.Round(blades,0,0,-.16f,.6f,.6f,.6f,Gold);
            for(int i=0;i<4;i++)
            {
                var arm=m.Group(blades,"Skrzydło",Vector3.zero);
                arm.localEulerAngles=Vector3.forward*i*90;
                m.Box(arm,0,1.9f,0,.13f,3.8f,.14f,Dark);
                m.Box(arm,.29f,2.7f,0,.5f,2.2f,.09f,Milk);
            }
        }
        static float Hash(int x,int y)
        {
            unchecked
            {
                uint h=(uint)(x*374761393+y*668265263);
                h=(h^(h>>13))*1274126177;
                return ((h^(h>>16))&0xffff)/65535f;
            }
        }
        static float Noise(float x,float y)
        {
            int i=Mathf.FloorToInt(x), j=Mathf.FloorToInt(y);
            float u=x-i, v=y-j;
            u*=u*(3-2*u); v*=v*(3-2*v);
            return Mathf.Lerp(Mathf.Lerp(Hash(i,j),Hash(i+1,j),u),Mathf.Lerp(Hash(i,j+1),Hash(i+1,j+1),u),v);
        }
        static readonly Color grassA=Hex("6F9A3F"), grassB=Hex("93B552"), meadow=Hex("7FA046"),
            earthA=Hex("A9804F"), earthB=Hex("C6A06B");
        // Trodden paths with ragged edges. A central lane connects all four plots with
        // the shop, the chute and the garage.
        static Color GroundColor(float x,float z)
        {
            float Inside(float cx,float cz,float w,float d)
            {
                float dx=w*.5f-Mathf.Abs(x-cx), dz=d*.5f-Mathf.Abs(z-cz);
                return Mathf.Min(dx,dz);
            }
            float path=Inside(0,1,18.4f,4.6f);
            path=Mathf.Max(path,Inside(5.2f,-4,4.6f,11.2f));
            path=Mathf.Max(path,Inside(3.25f,-8.21f,1.9f,14.8f));
            path=Mathf.Max(path,Inside(-1.9f,-6.82f,9.4f,1.4f));
            for(int row=0;row<RowCount;row++)
                path=Mathf.Max(path,Inside(-1.95f,FieldLayout.Z(row*3)-1.49f,9.4f,1.4f));
            float fine=Noise(x*7.3f,z*7.3f), broad=Noise(x*.55f+9,z*.55f), grain=Hash(Mathf.FloorToInt(x*23),Mathf.FloorToInt(z*23));
            var grass=Color.Lerp(grassA,grassB,.55f*broad+.3f*fine+.15f*grain);
            var earth=Color.Lerp(earthA,earthB,.45f*Noise(x*1.4f,z*1.4f)+.35f*fine+.2f*grain);
            float ragged=path+(Noise(x*2.6f,z*2.6f)-.5f)*.42f+(fine-.5f)*.16f;
            var color=Color.Lerp(grass,earth,Mathf.SmoothStep(0,1,ragged/.16f+.5f));
            // Blend into the plain meadow well before the edge of the sheet.
            float edge=Mathf.Min(23-Mathf.Abs(x),26-Mathf.Abs(z+4));
            return Color.Lerp(meadow,color,Mathf.Clamp01(edge/5));
        }
        void Garage()
        {
            m.Box(set,0,.015f,5.3f,14.8f,.05f,5.2f,"BAA080");
            m.Box(set,0,1.85f,7.6f,14.8f,3.7f,.2f,Red);
            Wall(0,2,7.55f,15,4,.3f);
            for(int i=-18;i<=18;i++)
                m.Box(set,i*.4f,1.85f,7.47f,.055f,3.7f,.06f,"962F25");
            for(int side=-1;side<=1;side+=2)
            {
                m.Box(set,7.35f*side,1.85f,5.35f,.2f,3.7f,4.6f,Red);
                Wall(7.35f*side,2,5.35f,.23f,4,4.6f);
                m.Box(set,7.26f*side,1.89f,3,.32f,3.78f,.32f,Milk);
                m.Box(set,6.77f*side,3.12f,3,.18f,1.6f,.21f,Milk,-side*45);
                m.Box(set,3.93f*side,4.57f,5.26f,8.2f,.21f,5.92f,"354E59",-side*13);
                m.Box(set,3.93f*side,4.57f,2.26f,8.2f,.22f,.18f,Milk,-side*13);
                for(int j=0;j<18;j++)
                {
                    float peak=1.9f-j*.092f;
                    m.Box(set,side*(j+.5f)*.4f,3.42f+.5f*peak,2.82f,.41f,peak,.14f,Red);
                    // The rear gable used to be open to the sky.
                    m.Box(set,side*(j+.5f)*.4f,3.42f+.5f*peak,7.6f,.41f,peak,.16f,Red);
                }
                for(int j=0;j<3;j++)
                {
                    float x=side*(1+j*2);
                    m.Box(set,x,2.48f,7.3f,1.48f,1.09f,.08f,"70ACBA");
                    for(int t=-1;t<=1;t++)
                    {
                        m.Box(set,x+t*.73f,2.48f,7.21f,.065f,1.13f,.08f,Milk);
                        m.Box(set,x,2.48f+t*.54f,7.21f,1.5f,.07f,.08f,Milk);
                    }
                }
            }
            m.Box(set,0,3.51f,2.72f,14.9f,.22f,.36f,Milk);
            m.Box(set,0,4.14f,2.51f,5.62f,.98f,.18f,Pine);
            m.Box(set,0,4.64f,2.51f,5.66f,.07f,.21f,Gold);
            m.Sign(set,"POTATO  EMPIRE",0,4.14f,2.40f,.48f);
            for(int i=-1;i<=1;i++)
            {
                m.Can(set,i*4,3.4f,5.19f,.04f,1.4f,Dark);
                m.Can(set,i*4,2.74f,5.19f,.58f,.16f,Pine);
                m.Can(set,i*4,2.63f,5.19f,.4f,.1f,"FFFFBA");
                var light=m.Group(root,"Lampa",new Vector3(i*4,2.52f,5.1f)).gameObject.AddComponent<Light>();
                light.type=LightType.Point; light.color=Hex("FFEBC8"); light.range=5; light.intensity=3.5f;
            }
        }
        void Trade(GameObject cratePrefab)
        {
            shop=Hit(Kind.Shop,0,new Vector3(7.95f,.89f,-1.9f),new Vector3(2.1f,1.78f,1.38f));
            sale=Hit(Kind.Sale,0,new Vector3(8.67f,.83f,1.7f),new Vector3(1.7f,1.66f,2.7f));
            for(int i=0;i<2;i++)
            {
                var t=m.Group(set,"Stragan",i==0?new Vector3(7.95f,0,-1.9f):new Vector3(8.67f,0,1.7f));
                t.localRotation=Quaternion.Euler(0,90,0);
                string color=i==0?Blue:Red;
                m.Box(t,0,.46f,0,i==0?1.35f:2.6f,.92f,1.1f,color);
                m.Box(t,0,.95f,0,i==0?1.56f:2.79f,.12f,1.34f,Oak);
                for(int s=-1;s<=1;s+=2) m.Box(t,s*(i==0?.62f:1.2f),1.68f,.36f,.09f,1.4f,.12f,Wood);
                for(int j=-4;j<=4;j++) m.Box(t,j*.33f,2.46f,0,.331f,.16f,1.85f,j%2==0?color:Milk);
                m.Box(t,0,2.16f,-.79f,2.61f,.48f,.1f,color);
                m.Sign(t,i==0?"SPRZĘT":"SKUP",0,2.16f,-.86f,.36f);
                m.Sign(t,i==0?"SKLEP":"SPRZEDAŻ",0,.48f,-.56f,.23f);
                if(i==0)
                {
                    m.Box(t,0,1.29f,.19f,.85f,.57f,.14f,Dark);
                    m.Box(t,0,1.29f,.105f,.76f,.47f,.02f,"8BDBBC");
                    m.Box(t,0,1.04f,-.19f,.76f,.06f,.3f,Tin);
                }
                else
                {
                    m.Can(t,.66f,1.25f,0,.5f,.48f,Blue);
                    m.Round(t,.66f,1.55f,0,.42f,.44f,.42f,"F2B282");
                    m.Can(t,.66f,1.76f,0,.57f,.09f,Gold);
                    for(int s=-1;s<=1;s+=2) m.Round(t,.66f+s*.083f,1.56f,-.195f,.033f,.052f,.04f,Dark);
                    m.Box(t,-.46f,1.08f,0,.68f,.17f,.49f,Tin);
                    m.Can(t,-.46f,1.2f,0,.54f,.07f,Milk);
                }
            }
            Storage(cratePrefab);
            MarketDetails();
        }
    }
}
