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
        public Target sale;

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
            BuildHallPlot();
            BuildCellar();
            BuildExtras();
            BuildGate();
            BuildLandSign();
            BuildFieldSigns();
            BuildTractor();
            BuildVan();
            BuildLane();
            BuildBoosts();
            BuildHeirlooms();
            BuildChances();
            m.Merge();
            BuildPaths();
            MakeWorker();
            builtAt=Time.frameCount;
        }
        readonly int builtAt;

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
        void Wall(float x,float y,float z,float w,float h,float d) => Wall(root,x,y,z,w,h,d);
        void Wall(Transform parent,float x,float y,float z,float w,float h,float d)
        {
            var tr=m.Group(parent,"Kolizja",new Vector3(x,y,z));
            tr.gameObject.AddComponent<BoxCollider>().size=new Vector3(w,h,d);
        }
        void BuildPaths()
        {
            var settings=NavMesh.GetSettingsByIndex(0);
            settings.overrideVoxelSize=true;
            settings.voxelSize=.15f;
            navigation=NavMeshBuilder.BuildNavMeshData(settings,ground,
                new Bounds(new Vector3((Map.FarmWest+Map.FarmEast)*.5f,0,(Map.South+Map.FarmNorth)*.5f),new Vector3(Map.FarmEast-Map.FarmWest+4,6,Map.FarmNorth-Map.South+6)),Vector3.zero,Quaternion.identity);
            if(navigation) instance=NavMesh.AddNavMeshData(navigation);
        }
        public void Dispose()
        {
            if(instance.valid) instance.Remove();
            if(navigation) Object.Destroy(navigation);
            if(dirt) Object.Destroy(dirt);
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
        static readonly Color grassA=Hex("63A03A"), grassB=Hex("83BC45"), grassC=Hex("A3D054"), meadow=Hex("78B040"),
            earthA=Hex("BE8E57"), earthB=Hex("D6A96C"), earthC=Hex("E6BF83"), rut=Hex("9A6C40"), lip=Hex("447C31");
        const float Alleys=FieldLayout.First+FieldLayout.Step*.5f;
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
            path=Mathf.Max(path,Inside(3.25f,(Map.South+.8f)*.5f,2.3f,-Map.South-2));
            // Alleys between the lines of fields and between the columns.
            for(int row=0;row<=FieldLayout.Lines;row++)
                path=Mathf.Max(path,Inside(3.3f,FieldLayout.First+FieldLayout.Step*(.5f-row),124,1.7f));
            path=Mathf.Max(path,Inside(35.5f,(Map.South+Alleys)*.5f,1.9f,Alleys-Map.South-2));
            path=Mathf.Max(path,Inside(-28.9f,(Map.South+Alleys)*.5f,1.9f,Alleys-Map.South-2));
            path=Mathf.Max(path,Inside(-1.9f,-6.82f,9.4f,1.4f));
            path=Mathf.Max(path,Inside(12.4f,5.2f,7.6f,2.6f));
            // Around the hall, through the orchard, past the pond and into the forest.
            path=Mathf.Max(path,Inside(0,(4+HallNorth)*.5f+.6f,2*HallHalf+2.2f,HallNorth-2));
            path=Mathf.Max(path,Inside(-9.4f,4.4f,4.4f,8));
            path=Mathf.Max(path,Inside(-12.6f,20.5f,1.9f,34));
            path=Mathf.Max(path,Inside(1.8f,36.6f,31,3.4f));
            path=Mathf.Max(path,Inside(16.2f,20,1.9f,35));
            path=Mathf.Max(path,Inside(-17,-3.4f,14,1.7f));
            path=Mathf.Max(path,Inside(OrchardX-2.6f,17,1.8f,42));
            path=Mathf.Max(path,Inside(OrchardX-22,31.5f,40,1.7f));
            path=Mathf.Max(path,Inside(20,-5,12,2.1f));
            path=Mathf.Max(path,ForestPath(x,z));
            return Mathf.Max(path,TrackDepth(x,z));
        }
        // How deep a point lies in bare earth, in metres from the ragged edge of the turf.
        static float Bare(float x,float z) =>
            PathDepth(x,z)+(Noise(x*1.5f,z*1.5f)-.5f)*.62f+(Noise(x*4.3f,z*4.3f)-.5f)*.17f;
        // Grass and earth in a few clean shades, like cut-outs of coloured paper. World.shader
        // draws the edges between them out of these numbers.
        static Color GroundMap(float x,float z)
        {
            float fine=Noise(x*3.1f,z*3.1f), dust=.6f*Noise(x*.95f,z*.95f+4)+.4f*Noise(x*2.3f+7,z*2.3f);
            // Two worn tracks along the middle lane.
            if(z<-7) dust=Mathf.Lerp(dust,.2f,Ramp(.26f,.10f,Mathf.Abs(Mathf.Abs(x-3.25f)-.52f)+.08f*fine));
            return new Color(Mathf.Clamp01(.5f+Bare(x,z)/.8f),GrassTone(x,z),dust,Showing(x,z));
        }
        static float GrassTone(float x,float z) =>
            .5f*Noise(x*.62f+9,z*.62f)+.38f*Noise(x*.21f+2,z*.21f+6)+.12f*Noise(x*3.1f,z*3.1f);
        // The yard blends into the plain meadow well before the edge of its sheet.
        static float Showing(float x,float z) =>
            Mathf.Clamp01(Mathf.Max(Mathf.Min(SheetX*.5f-2-Mathf.Abs(x-Map.MidX),SheetZ*.5f-2-Mathf.Abs(z-Map.MidZ))/6,TrackDepth(x,z)*3));
        // The colour of the turf at one point, for the blades that grow out of it.
        static Color TurfColor(float x,float z)
        {
            float tone=GrassTone(x,z);
            return Color.Lerp(meadow,tone<.42f?grassA:tone<.615f?grassB:grassC,Showing(x,z));
        }
        void Garage()
        {
            m.Box(set,0,.015f,5.4f,14.8f,.05f,5.4f,"BAA080");
            BuildHallEnd();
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
        // A crate of samples beside the stall.
        void Trade(GameObject cratePrefab)
        {
            BuildStall();
            Object.Instantiate(cratePrefab,m.Group(set,"Skrzynka na pokaz",new Vector3(8.5f,0,3.3f))).transform.localScale=new Vector3(.8f,.7f,.8f);
        }
    }
}
