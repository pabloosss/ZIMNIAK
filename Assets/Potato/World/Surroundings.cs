using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Light, fence, meadow and everything that can be seen beyond the farm.
    public sealed partial class Yard
    {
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
            RenderSettings.fogStartDistance=28;
            RenderSettings.fogEndDistance=96;
            const float midX=(Map.West+Map.East)*.5f, midZ=(Map.South+Map.North)*.5f,
                width=Map.East-Map.West, depth=Map.North-Map.South;
            m.Box(set,midX,-.19f,midZ,220,.32f,220,"7FA046");
            Wall(midX,-.15f,midZ,width+6,.3f,depth+6);
            // The yard with the western fields, then the land south and east of the shop.
            Ground(new Vector3(-1,-.12f,-10.7f),new Vector3(16,.24f,31.4f),0);
            Ground(new Vector3(10.9f,-.12f,-17.45f),new Vector3(8.2f,.24f,17.9f),0);
            m.Ground(root,3,-10,60,64,1280,GroundColor);
            for(int j=0;j<90;j++)
            {
                float x=Random.Range(-8f,8f), z=Random.Range(-1f,3f);
                m.Round(set,x,.003f,z,.13f,.012f,.065f,j%2==0?"BD9053":"E6C387");
            }
            Fence();
            Tufts();
            Orchard();
            Pond(25,-15);
            Road();
            Windmill(-16,15);
            Farmhouse(24,13);
            Tractor(new Vector3(12.9f,0,4.9f));
            Scarecrow(new Vector3(14.6f,0,-9.2f));
            // Lamps along the middle lane show the way to the far fields.
            for(int j=0;j<3;j++) LaneLamp(4.5f,-9.1f-j*7.7f);
            Horizon();
        }

        void Fence()
        {
            void Run(Vector3 a,Vector3 b)
            {
                bool alongX=Mathf.Abs(b.x-a.x)>.1f;
                float length=(b-a).magnitude;
                var c=(a+b)*.5f;
                Wall(c.x,1,c.z,alongX?length:.2f,2,alongX?.2f:length);
                int posts=Mathf.RoundToInt(length/2);
                for(int j=0;j<=posts;j++)
                {
                    var p=Vector3.Lerp(a,b,(float)j/posts);
                    m.Box(set,p.x,.62f,p.z,.16f,1.24f,.16f,Wood);
                    m.Box(set,p.x,1.27f,p.z,.21f,.07f,.21f,Oak);
                }
                for(int h=0;h<2;h++)
                    m.Box(set,c.x,.4f+h*.48f,c.z,alongX?length:.09f,.14f,alongX?.09f:length,Oak);
            }
            Vector3 P(float x,float z) => new Vector3(x,0,z);
            Run(P(Map.West,Map.South),P(Map.East,Map.South));
            Run(P(Map.West,Map.North),P(Map.East,Map.North));
            Run(P(Map.West,Map.South),P(Map.West,Map.North));
            Run(P(Map.East,Map.South),P(Map.East,Map.North));
        }
        // Grass keeps clear of every bed and of the paths between them.
        void Tufts()
        {
            for(int j=0;j<420;j++)
            {
                float x=Random.Range(Map.West+.2f,Map.East-.2f), z=Random.Range(Map.South+.2f,Map.North-.2f);
                if(PathDepth(x,z)>-.25f || z>2.5f && Mathf.Abs(x)<8) continue;
                bool onField=false;
                for(int i=0;i<Farm.MaxBeds && !onField;i++)
                    onField=Mathf.Abs(x-FieldLayout.X(i))<1.35f && Mathf.Abs(z-FieldLayout.Z(i))<1.1f;
                if(onField) continue;
                m.Box(set,x,.105f,z,.042f,.22f,.04f,Leaf,18);
                m.Box(set,x+.04f,.084f,z,.042f,.18f,.04f,"678933",-29);
                if(j%3==0) m.Round(set,x-.03f,.23f,z,.11f,.07f,.11f,j%2==0?Milk:Gold);
            }
        }
        void Tree(float x,float z,float s,string crown)
        {
            m.Can(set,x,1.3f*s,z,.45f*s,2.6f*s,Wood);
            m.Round(set,x,3.8f*s,z,3.8f*s,4.5f*s,3.6f*s,crown);
            m.Round(set,x+.7f*s,4.5f*s,z-.3f,2.7f*s,2.8f*s,2.5f*s,Leaf);
        }
        void Horizon()
        {
            for(int j=0;j<96;j++)
            {
                float a=j*2.4f, r=Random.Range(24f,52f), s=Random.Range(.75f,1.6f);
                float x=3+Mathf.Cos(a)*r, z=-10+Mathf.Sin(a)*r;
                if(j%3==0)
                {
                    float far=1.7f+Random.Range(0f,.5f);
                    m.Round(set,3+Mathf.Cos(a)*52*far,0,-10+Mathf.Sin(a)*52*far,34,Random.Range(8f,25f),32,j%2==0?"658D65":"608377");
                    float cx=3+Mathf.Cos(a)*r*1.9f, cz=-10+Mathf.Sin(a)*r*1.9f, cy=Random.Range(21f,29f);
                    m.Soft(set,cx,cy,cz,13,3.4f,6,"FFFDF4");
                    m.Soft(set,cx+4.1f,cy+1.1f,cz+.7f,7,4.1f,5,"FFFDF4");
                    m.Soft(set,cx-3.8f,cy+.6f,cz-.4f,6,3.1f,4.6f,"F6F8F4");
                }
                // Leave the farm, the road, the pond and the buildings in the open.
                if(Map.Inside(x,z,3.4f) || Mathf.Abs(z+34)<4.6f || Near(x,z,25,-15,9.5f) || Near(x,z,24,13,8) || Near(x,z,-16,15,6)) continue;
                Tree(x,z,s,j%2==0?"39794C":"578C37");
            }
        }
        static bool Near(float x,float z,float px,float pz,float r) => (x-px)*(x-px)+(z-pz)*(z-pz)<r*r;

        void Orchard()
        {
            for(int j=0;j<14;j++)
            {
                float x=Map.West-3.4f-(j%2)*3.1f, z=1-(j/2)*4.1f;
                m.Can(set,x,.89f,z,.22f,1.78f,Wood);
                m.Round(set,x,2.1f,z,2.78f,2.41f,2.71f,"629449");
                m.Round(set,x+.27f,2.75f,z+.14f,2.33f,1.92f,2.42f,Leaf);
                for(int n=-1;n<=1;n++)
                    m.Round(set,x+1.21f,1.92f+.24f*n,z+.63f*n,.2f,.21f,.2f,n==0?Gold:Red);
            }
            for(int j=0;j<5;j++)
            {
                float x=-5+(j<3?j:j-2.5f)*1.41f, y=j<3?.69f:1.88f, z=Map.South-1.87f;
                m.Can(set,x,y,z,1.38f,1.35f,"DAA03A").localEulerAngles=Vector3.right*90;
                m.Can(set,x,y,z+.681f,1.22f,.035f,"F5CB70").localEulerAngles=Vector3.right*90;
                for(int s=-1;s<=1;s+=2)
                    m.Can(set,x,y,z+s*.36f,1.405f,.064f,Pine).localEulerAngles=Vector3.right*90;
            }
        }
        void Pond(float x,float z)
        {
            m.Can(set,x,-.005f,z,14.6f,.05f,"C6A06B");
            m.Can(set,x+.2f,.012f,z,13.2f,.05f,"4F9FB4");
            m.Can(set,x-.9f,.03f,z+.7f,8.6f,.05f,"6DBBCB");
            for(int j=0;j<16;j++)
            {
                float a=j*.41f+2.1f, px=x+Mathf.Cos(a)*6.7f, pz=z+Mathf.Sin(a)*6.7f;
                for(int n=-1;n<=1;n++)
                {
                    m.Box(set,px+n*.16f,.6f,pz+n*.1f,.05f,1.2f+n*.2f,.05f,"5E8A3B",n*7);
                    if(n!=0) m.Can(set,px+n*.24f,1.16f+n*.1f,pz+n*.1f,.12f,.3f,"7A4E2C");
                }
            }
            for(int j=0;j<5;j++) m.Can(set,x-2.6f+j*1.3f,.065f,z-2+(j%2)*3.4f,.62f,.02f,"5C9A45");
            // The ducks rest facing the farm.
            for(int j=0;j<3;j++)
            {
                float dx=x-3+j*1.1f, dz=z+.9f-j*.7f;
                m.Soft(set,dx,.17f,dz,.62f,.3f,.36f,j==0?"F6F8F4":"D9C39A");
                m.Soft(set,dx-.27f,.4f,dz,.24f,.25f,.22f,j==0?"F6F8F4":"3E7A4C");
                m.Box(set,dx-.42f,.38f,dz,.13f,.05f,.1f,"E89A33");
            }
        }
        void Road()
        {
            m.Box(set,3,-.012f,-34,110,.03f,5.2f,"6E6A63");
            for(int j=-14;j<=14;j++) m.Box(set,3+j*3.6f,.007f,-34,1.7f,.012f,.15f,Milk);
            for(int j=-3;j<=3;j++)
            {
                float x=3+j*11;
                m.Can(set,x,3.2f,-30.5f,.2f,6.4f,Wood);
                m.Box(set,x,5.9f,-30.5f,.12f,.14f,1.7f,Wood);
                for(int s=-1;s<=1;s+=2)
                {
                    m.Can(set,x,6.06f,-30.5f+s*.7f,.1f,.2f,Milk);
                    if(j<3) m.Box(set,x+5.5f,6.08f,-30.5f+s*.7f,11,.025f,.025f,Dark);
                }
            }
        }
        void Windmill(float x,float z)
        {
            m.Can(set,x,3,z,3.7f,6,Milk);
            m.Round(set,x,6.1f,z,4.4f,3,4.4f,Red);
            blades=m.Group(root,"Wiatrak",new Vector3(x,5.6f,z-2.1f));
            m.Round(blades,0,0,-.16f,.6f,.6f,.6f,Gold);
            for(int i=0;i<4;i++)
            {
                var arm=m.Group(blades,"Skrzydło",Vector3.zero);
                arm.localEulerAngles=Vector3.forward*i*90;
                m.Box(arm,0,1.9f,0,.13f,3.8f,.14f,Dark);
                m.Box(arm,.29f,2.7f,0,.5f,2.2f,.09f,Milk);
            }
        }
        void Farmhouse(float x,float z)
        {
            m.Box(set,x,1.7f,z,7.4f,3.4f,5.4f,"EFE2C6");
            m.Box(set,x,.2f,z,7.6f,.4f,5.6f,"8D8577");
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(set,x+s*2.05f,4.25f,z,4.75f,.2f,6.2f,"8C4133",-s*27);
                // The window side looks at the yard.
                m.Box(set,x-3.72f,1.9f,z+s*1.6f,.08f,1.25f,1.15f,"70ACBA");
                m.Box(set,x-3.77f,1.9f,z+s*1.6f,.08f,1.3f,.08f,Milk);
                m.Box(set,x-3.77f,1.9f,z+s*1.6f,.08f,.08f,1.2f,Milk);
            }
            for(int j=0;j<9;j++)
            {
                float peak=2.05f-j*.225f;
                for(int s=-1;s<=1;s+=2)
                for(int e=-1;e<=1;e+=2)
                    m.Box(set,x+s*(j+.5f)*.41f,3.3f+peak*.5f,z+e*2.62f,.42f,peak,.14f,"EFE2C6");
            }
            m.Box(set,x-3.74f,1.15f,z,.1f,2.1f,1.05f,Pine);
            m.Box(set,x+1.5f,5.3f,z+1.2f,.7f,1.8f,.7f,"974548");
        }
        void Tractor(Vector3 at)
        {
            var t=m.Group(set,"Traktor",at);
            t.localRotation=Quaternion.Euler(0,-152,0);
            m.Box(t,0,.95f,.75f,.86f,.62f,1.5f,Red);
            m.Box(t,0,1.29f,.75f,.74f,.08f,1.42f,"962F25");
            m.Box(t,0,.95f,1.52f,.7f,.5f,.06f,Dark);
            m.Box(t,0,.82f,-.45f,1.1f,.5f,1.1f,Red);
            m.Box(t,0,1.2f,-.62f,.6f,.12f,.52f,Dark);
            m.Box(t,0,1.52f,-.88f,.6f,.56f,.1f,Dark);
            m.Can(t,.3f,1.75f,1.05f,.09f,.9f,Dark);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,s*.24f,1.08f,1.56f,.16f,.16f,.05f,"FFFFBA");
                for(int e=0;e<2;e++) m.Box(t,s*.58f,1.95f,-.95f+e*.95f,.06f,1.5f,.06f,Dark);
                var rear=m.Can(t,s*.78f,.72f,-.5f,1.44f,.4f,Dark);
                rear.localEulerAngles=Vector3.forward*90;
                m.Can(t,s*.99f,.72f,-.5f,.72f,.04f,Gold).localEulerAngles=Vector3.forward*90;
                m.Can(t,s*.6f,.42f,1.2f,.84f,.27f,Dark).localEulerAngles=Vector3.forward*90;
                m.Can(t,s*.75f,.42f,1.2f,.42f,.04f,Gold).localEulerAngles=Vector3.forward*90;
            }
            m.Box(t,0,2.73f,-.47f,1.4f,.09f,1.3f,Red);
            Wall(at.x,1,at.z,2.5f,2,3);
        }
        void Scarecrow(Vector3 at)
        {
            var t=m.Group(set,"Strach na wróble",at);
            t.localRotation=Quaternion.Euler(0,62,0);
            m.Can(t,0,.95f,0,.09f,1.9f,Wood);
            m.Box(t,0,1.42f,0,1.7f,.08f,.08f,Wood);
            m.Box(t,0,1.2f,0,.52f,.74f,.28f,Blue);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,s*.48f,1.41f,0,.62f,.21f,.22f,Blue);
                m.Box(t,s*.86f,1.4f,0,.16f,.13f,.13f,Gold);
                m.Round(t,s*.08f,1.88f,-.165f,.05f,.06f,.04f,Dark);
            }
            m.Round(t,0,1.84f,0,.36f,.4f,.36f,"DAA03A");
            m.Can(t,0,2.03f,0,.68f,.05f,Pine);
            m.Can(t,0,2.15f,0,.36f,.24f,Pine);
        }
        void LaneLamp(float x,float z)
        {
            m.Can(set,x,1.25f,z,.1f,2.5f,Dark);
            m.Can(set,x,.08f,z,.28f,.16f,Dark);
            m.Box(set,x-.24f,2.46f,z,.56f,.07f,.07f,Dark);
            m.Can(set,x-.46f,2.33f,z,.34f,.09f,Pine);
            m.Round(set,x-.46f,2.22f,z,.2f,.2f,.2f,"FFFFBA");
        }
    }
}
