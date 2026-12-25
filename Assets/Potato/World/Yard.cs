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
        public readonly Target[] beds=new Target[Farm.MaxBeds], stations=new Target[6];
        public Target shop,sale;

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
            // The pail, a delivery on its way and the parcels.
            cargo.Reserve(f.workshop?f.Made:Stage.Washed,5);
            BuildConveyor();
            BuildMachines();
            BuildCellar();
            BuildExtras();
            BuildGate();
            BuildLandSign();
            BuildVan();
            BuildLane();
            BuildBoosts();
            BuildHeirlooms();
            BuildMounds();
            BuildChances();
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
            settings.voxelSize=.09f;
            navigation=NavMeshBuilder.BuildNavMeshData(settings,ground,
                new Bounds(new Vector3(3,0,Map.MidZ),new Vector3(30,6,Map.North-Map.South+6)),Vector3.zero,Quaternion.identity);
            if(navigation) instance=NavMesh.AddNavMeshData(navigation);
        }
        public void Dispose()
        {
            if(instance.valid) instance.Remove();
            if(navigation) Object.Destroy(navigation);
            if(dirt) Object.Destroy(dirt);
            foreach(var mesh in clusters) if(mesh) Object.Destroy(mesh);
            ClearAtmosphere();
            m.Dispose();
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
        static readonly Color grassA=Hex("5F8A38"), grassB=Hex("8FB04C"), meadow=Hex("7A9C43"),
            earthA=Hex("A5835A"), earthB=Hex("CBAE80"), rut=Hex("84643F");
        // Trodden paths with ragged edges. The lane between both columns of fields leads
        // to the shop, the chute and the garage.
        static float PathDepth(float x,float z)
        {
            float Inside(float cx,float cz,float w,float d)
            {
                float dx=w*.5f-Mathf.Abs(x-cx), dz=d*.5f-Mathf.Abs(z-cz);
                return Mathf.Min(dx,dz);
            }
            float path=Inside(0,1,18.4f,4.6f);
            path=Mathf.Max(path,Inside(5.2f,-4,4.6f,11.2f));
            path=Mathf.Max(path,Inside(3.25f,(Map.South+.8f)*.5f,1.9f,-Map.South-2));
            for(int block=1;block<FieldLayout.Blocks;block++)
                path=Mathf.Max(path,Inside(3.25f,-7.1f-10*block,17.4f,2.2f));
            path=Mathf.Max(path,Inside(-1.9f,-6.82f,9.4f,1.4f));
            path=Mathf.Max(path,Inside(12.4f,5.2f,7.6f,2.6f));
            path=Mathf.Max(path,TrackDepth(x,z));
            if(z<0)
                for(int field=0;field<RowCount;field++)
                    path=Mathf.Max(path,Inside(FieldLayout.Middle(field)+.45f,FieldLayout.Z(field*3)-1.49f,9.4f,1.4f));
            return path;
        }
        static Color GroundColor(float x,float z)
        {
            float path=PathDepth(x,z);
            float fine=Noise(x*7.3f,z*7.3f), broad=Noise(x*.55f+9,z*.55f), patch=Noise(x*.19f+2,z*.19f+6);
            var grass=Color.Lerp(grassA,grassB,.5f*broad+.25f*fine+.25f*patch);
            var earth=Color.Lerp(earthA,earthB,.5f*Noise(x*1.4f,z*1.4f)+.35f*fine+.15f*patch);
            // Two worn tracks along the middle lane.
            if(z<-7) earth=Color.Lerp(earth,rut,.5f*Ramp(.26f,.05f,Mathf.Abs(Mathf.Abs(x-3.25f)-.52f))*(.5f+.5f*broad));
            float ragged=path+(Noise(x*2.6f,z*2.6f)-.5f)*.5f+(fine-.5f)*.2f;
            // Damp, darker soil where the path meets the grass.
            var color=Color.Lerp(grass,Color.Lerp(earth,rut,.45f),Ramp(-.13f,.02f,ragged));
            color=Color.Lerp(color,earth,Ramp(.02f,.3f,ragged));
            // Blend into the plain meadow well before the edge of the sheet.
            float edge=Mathf.Min(30-Mathf.Abs(x-3),42-Mathf.Abs(z-Map.MidZ));
            return Color.Lerp(meadow,color,Mathf.Clamp01(Mathf.Max(edge/6,TrackDepth(x,z)*3)));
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
                var slope=m.Group(set,"Połać",new Vector3(3.93f*side,4.57f,5.26f));
                slope.localRotation=Quaternion.Euler(0,0,-side*13);
                m.Box(slope,0,0,0,8.2f,.19f,5.92f,"5A4135");
                Tiles(slope,8.2f,5.92f,.1f,17,14,side,"3F5A66");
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
                m.Sign(t,i==0?"SKLEP":"SKUP",0,2.16f,-.86f,.36f);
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
            // A crate of samples beside the stall.
            Object.Instantiate(cratePrefab,m.Group(set,"Skrzynka na pokaz",new Vector3(8.5f,0,3.3f))).transform.localScale=new Vector3(.8f,.7f,.8f);
            MarketDetails();
        }
    }
}
