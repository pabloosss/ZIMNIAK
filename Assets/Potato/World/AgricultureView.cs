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
            // Each row of equipment inherits visibility from its central bed.
            for(int row=0;row<RowCount;row++) BuildTunnel(row,beds[row*3].transform);
            BuildFleet();
            BuildTown();
            BuildThermos();
            AgricultureView(0);
        }

        void BuildTunnel(int row,Transform at)
        {
            var roof=tunnels[row]=m.Group(at,"Tunel szklarniowy",Vector3.zero);
            var light=lamps[row]=m.Group(at,"Lampy nocne",Vector3.zero);
            var flag=qualityFlags[row]=m.Group(at,"Selekcja odmian",new Vector3(3.48f,0,-.66f));
            // The first field is built from pieces, the others share its meshes.
            if(row>0) { Copy(tunnels[0],roof); Copy(lamps[0],light); Copy(qualityFlags[0],flag); }
            else BuildCover(roof,light,flag);
            var glow=growLights[row]=m.Group(light,"Światło",new Vector3(0,1.83f,.38f)).gameObject.AddComponent<Light>();
            glow.type=LightType.Point;
            glow.color=Hex("FFF0A3");
            glow.intensity=2.7f;
            glow.range=4.8f;
            glow.shadows=LightShadows.None;
        }
        void BuildCover(Transform roof,Transform light,Transform flag)
        {
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(roof,s*3.51f,2.1f,0,.08f,.1f,1.84f,Pine);
                m.Box(roof,s*1.76f,2.52f,0,3.63f,.048f,1.85f,"8DB8AC",-s*13);
                for(int j=-1;j<=1;j+=2)
                {
                    m.Can(roof,s*3.51f,1.025f,j*.84f,.064f,2.2f,Tin);
                    m.Can(roof,s*3.51f,.18f,j*.84f,.108f,.49f,Pine);
                    m.Box(roof,s*1.76f,2.526f,j*.9f,3.69f,.099f,.08f,Milk,-s*13);
                }
                m.Box(light,s*3.36f,1.03f,.795f,.046f,2.06f,.045f,Dark);
                m.Box(light,s*2.88f,2.06f,.795f,1,.082f,.16f,Tin);
                m.Box(light,s*2.88f,2.006f,.795f,.87f,.035f,.138f,Milk);
            }
            m.Box(roof,0,2.927f,0,.119f,.102f,1.94f,Pine);
            m.Box(light,0,2.062f,.795f,5.08f,.032f,.037f,Dark);
            m.Box(light,0,2.006f,.795f,.96f,.075f,.146f,Milk);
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
            for(int row=0;row<f.Fields;row++)
            {
                SetVisible(tunnels[row],f.Active(Farm.Greenhouse));
                SetVisible(qualityFlags[row],f.levels[Farm.Compost]>0);
                SetVisible(lamps[row],lit);
                growLights[row].enabled=lit && f.time>=Farm.Day*.5f;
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
