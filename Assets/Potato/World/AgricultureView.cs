using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        readonly Transform[] tunnels=new Transform[RowCount], lamps=new Transform[RowCount],
            qualityFlags=new Transform[RowCount];
        readonly Light[] growLights=new Light[RowCount];
        Transform thermos;

        static void SetVisible(Transform part,bool shown)
        {
            if(part.gameObject.activeSelf!=shown) part.gameObject.SetActive(shown);
        }

        public void BuildAgriculture()
        {
            for(int row=0;row<RowCount;row++)
                BuildTunnel(row,m.Group(root,"Osprzęt pola "+(row+1),new Vector3(FieldLayout.Middle(row),0,FieldLayout.Centre(row))));
            BuildFleet();
            BuildTown();
            BuildThermos();
            AgricultureView(0);
        }

        void BuildTunnel(int row,Transform at)
        {
            var roof=tunnels[row]=m.Group(at,"Tunel szklarniowy",Vector3.zero);
            var light=lamps[row]=m.Group(at,"Lampy nocne",Vector3.zero);
            var flag=qualityFlags[row]=m.Group(at,"Selekcja odmian",FieldSide(row,-4.6f)-new Vector3(FieldLayout.Middle(row),0,FieldLayout.Centre(row)));
            // The first field is built from pieces, the others share its meshes.
            if(row>0) { Copy(tunnels[0],roof); Copy(lamps[0],light); Copy(qualityFlags[0],flag); }
            else BuildCover(roof,light,flag);
            var glow=growLights[row]=m.Group(light,"Światło",new Vector3(0,2.5f,0)).gameObject.AddComponent<Light>();
            glow.type=LightType.Point;
            glow.color=Hex("FFF0A3");
            glow.intensity=4;
            glow.range=17;
            glow.shadows=LightShadows.None;
        }
        void BuildCover(Transform roof,Transform light,Transform flag)
        {
            // Nine gables over the whole field. Glass covers only the strip under the ridge, so the crop stays in view.
            const float w=FieldLayout.FieldWidth/2+.2f, d=FieldLayout.FieldDepth/2+.2f, eave=2.3f, top=4.1f;
            const int bays=8;
            const float bay=2*w/bays;
            for(int j=0;j<=bays;j++)
            {
                float x=-w+j*bay;
                for(int s=-1;s<=1;s+=2)
                {
                    m.Can(roof,x,eave*.5f,s*d,.1f,eave,Tin);
                    m.Can(roof,x,.2f,s*d,.17f,.5f,Pine);
                    m.Limb(roof,new Vector3(x,eave,s*d),new Vector3(x,(eave+top)*.5f,s*d*.5f),.09f,Milk);
                    m.Limb(roof,new Vector3(x,(eave+top)*.5f,s*d*.5f),new Vector3(x,top,0),.09f,Milk);
                    if(j==bays) continue;
                    m.Box(roof,x+bay/2,eave,s*d,bay,.1f,.09f,Pine);
                    var pane=m.Box(roof,x+bay/2,top-.24f,s*1.2f,bay-.06f,.04f,2.3f,"8DB8AC");
                    pane.localRotation=Quaternion.Euler(s*Mathf.Atan2(top-eave,d)*Mathf.Rad2Deg,0,0);
                }
                if(j==bays) continue;
                m.Box(roof,x+bay/2,top,0,bay,.12f,.14f,Pine);
                m.Box(light,x+bay/2,top-.5f,0,bay-.5f,.08f,.2f,Tin);
                m.Box(light,x+bay/2,top-.56f,0,bay-.7f,.05f,.16f,Milk);
                for(int s=-1;s<=1;s+=2) m.Box(light,x+bay/2+s*(bay/2-.5f),top-.25f,0,.03f,.5f,.03f,Dark);
            }
            m.Weld(roof);
            m.Weld(light);
            m.Can(flag,0,.33f,0,.042f,.71f,Wood);
            m.Box(flag,-.14f,.614f,0,.352f,.2f,.033f,Pine);
            m.Round(flag,-.14f,.614f,-.013f,.151f,.151f,.035f,Gold);
            m.Box(flag,-.15f,.613f,-.03f,.058f,.021f,.02f,Milk,-43);
            m.Box(flag,-.11f,.626f,-.03f,.084f,.021f,.02f,Milk,51);
            m.Fuse(flag);
        }

        void BuildThermos()
        {
            thermos=m.Group(unit,"Termos",new Vector3(-.263f,.803f,-.094f));
            m.Can(thermos,0,0,0,.107f,.253f,Red);
            m.Can(thermos,0,.13f,0,.113f,.059f,Milk);
            m.Can(thermos,0,-.112f,0,.113f,.038f,Tin);
        }

        public void AgricultureView(float dt)
        {
            bool lit=f.Rank(Farm.Greenhouse)>=ShownRank;
            for(int row=0;row<RowCount;row++)
            {
                bool mine=row<f.Fields;
                SetVisible(tunnels[row],mine && f.Active(Farm.Greenhouse));
                SetVisible(qualityFlags[row],mine && f.levels[Farm.Compost]>0);
                SetVisible(lamps[row],mine && lit);
                // Only the lamps around the player shine, the far ones are just bright.
                growLights[row].enabled=mine && lit && f.time>=Farm.Day*.5f && Mathf.Abs(viewer.x-FieldLayout.Middle(row))<34 && Mathf.Abs(viewer.z-FieldLayout.Centre(row))<30;
            }
            for(int i=0;dt>0 && i<f.Area;i++)
            {
                if(!game.worked[i]) continue;
                game.worked[i]=false;
                DirtBurst(i);
            }
            FleetView(dt);
            TownView(dt);
            SetVisible(thermos,f.Rank(Farm.Worker)>1);
        }
    }
}
