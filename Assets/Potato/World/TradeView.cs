using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        readonly Transform[] tradeModels=new Transform[6];
        readonly MeshRenderer[] tradeLamps=new MeshRenderer[6];
        Transform sack, rotor, medal, priceTag, palletLoad, snack;
        float sackTime, liftTime, snackTime, tradeClock;
        int seenSacks, seenPallets, seenSnacks;

        Transform TradeModel(int id, Vector3 at, float yaw=90)
        {
            var parent=id==Farm.Express?dispatchCart:root;
            var model=m.Group(parent,game.rules.machines[id].label,at);
            model.localRotation=Quaternion.Euler(0,yaw,0);
            tradeModels[id-Farm.Surplus]=model;
            return model;
        }

        void TradeLamp(int id, Transform shape)
        {
            tradeLamps[id-Farm.Surplus]=shape.GetComponent<MeshRenderer>();
        }

        public void BuildTrade()
        {
            var chute=TradeModel(Farm.Surplus,new Vector3(Handling.CellarX,0,Handling.CellarZ(0)-1.21f),-90);
            var body=m.Box(chute,0,.54f,.19f,.73f,1.08f,.3f,Pine);
            body.gameObject.AddComponent<BoxCollider>();
            m.Box(chute,0,.07f,0,.76f,.14f,.72f,Wood);
            m.Box(chute,0,.92f,-.076f,.64f,.29f,.27f,Tin);
            m.Sign(chute,"SKUP > "+Farm.RawReserve,0,.92f,-.218f,.094f);
            TradeLamp(Farm.Surplus,m.Box(chute,0,1.09f,-.076f,.58f,.056f,.23f,Leaf));
            sack=m.Group(chute,"Worek",new Vector3(0,.14f,-.155f));
            m.Round(sack,0,.241f,0,.54f,.49f,.411f,Oak);
            m.Can(sack,0,.45f,0,.24f,.06f,Wood);
            for(int i=-1;i<=1;i++) m.Round(sack,.102f*i,.51f-.044f*i*i,0,.15f,.129f,.16f,Gold);

            var fast=TradeModel(Farm.Express,new Vector3(0,1.4f,.12f),0);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(fast,.52f*s,-.17f,0,.064f,.52f,.09f,Tin);
                for(int j=0;j<3;j++)
                    m.Box(fast,s*(.212f+.108f*j),.063f,0,.056f,.23f,.078f,Gold,-19*s);
            }
            m.Box(fast,0,.191f,0,1.17f,.08f,.112f,Dark);
            rotor=m.Group(fast,"Lampa",new Vector3(0,.325f,0));
            TradeLamp(Farm.Express,m.Box(rotor,0,0,0,.328f,.153f,.098f,Leaf));
            m.Box(rotor,0,0,0,.098f,.14f,.281f,Milk);

            var seal=TradeModel(Farm.Premium,new Vector3(7.797f,2.185f,.731f));
            for(int s=-1;s<=1;s+=2) m.Box(seal,.071f*s,-.112f,0,.086f,.26f,.035f,Blue,s*19);
            medal=m.Group(seal,"Rozeta",new Vector3(0,0,-.023f));
            for(int j=0;j<5;j++) m.Box(medal,0,0,0,.351f,.085f,.033f,Gold,j*36);
            TradeLamp(Farm.Premium,m.Round(seal,0,0,-.062f,.301f,.301f,.05f,Leaf));
            m.Sign(seal,"95+",0,0,-.093f,.105f);

            var price=TradeModel(Farm.Guarantee,new Vector3(7.79f,2.309f,2.694f));
            priceTag=m.Group(price,"Gwarancja",Vector3.zero);
            m.Box(priceTag,0,-.176f,0,.65f,.321f,.057f,Dark);
            TradeLamp(Farm.Guarantee,m.Round(priceTag,0,0,-.025f,.076f,.076f,.036f,Leaf));
            m.Sign(priceTag,"MIN. 8 zł",0,-.119f,-.035f,.098f,Gold);
            m.Sign(priceTag,"JAKOŚĆ 80+",0,-.24f,-.035f,.078f);

            var pallet=TradeModel(Farm.Pallet,new Vector3(8.552f,1.015f,2.691f));
            for(int i=-1;i<=1;i++) m.Box(pallet,i*.222f,.05f,0,.079f,.1f,.441f,Wood);
            for(int i=-1;i<=1;i++) m.Box(pallet,0,.12f,i*.15f,.563f,.042f,.132f,Oak);
            palletLoad=m.Group(pallet,"Ładunek",Vector3.zero);
            m.Box(palletLoad,0,.287f,0,.482f,.285f,.409f,Oak);
            for(int s=-1;s<=1;s+=2) m.Box(palletLoad,s*.17f,.29f,0,.049f,.302f,.427f,Milk);
            TradeLamp(Farm.Pallet,m.Box(palletLoad,0,.289f,-.211f,.275f,.184f,.034f,Leaf));
            m.Sign(palletLoad,"×"+Farm.PalletSize,0,.29f,-.234f,.113f);
            BuildKiosk();
            TradeView(0);
        }

        void BuildKiosk()
        {
            var kiosk=TradeModel(Farm.Kiosk,new Vector3(9.47f,0,-.439f));
            var body=m.Box(kiosk,0,.943f,0,1.09f,1.886f,.594f,Pine);
            body.gameObject.AddComponent<BoxCollider>();
            m.Box(kiosk,0,1.712f,-.309f,1.03f,.256f,.058f,Gold);
            m.Sign(kiosk,"CHIPSY",0,1.712f,-.344f,.177f,Dark);
            m.Box(kiosk,-.103f,1.114f,-.31f,.776f,.849f,.05f,Dark);
            for(int row=0;row<2;row++)
            {
                float y=.762f+row*.39f;
                m.Box(kiosk,-.103f,y,-.352f,.758f,.038f,.099f,Tin);
                for(int j=-1;j<=1;j++)
                {
                    float x=-.103f+j*.24f;
                    m.Box(kiosk,x,y+.18f,-.362f,.18f,.255f,.067f,j<0?Red:j==0?Gold:Blue);
                    m.Round(kiosk,x,y+.18f,-.405f,.116f,.087f,.024f,Milk);
                }
            }
            m.Box(kiosk,.411f,1.142f,-.301f,.159f,.433f,.051f,Dark);
            TradeLamp(Farm.Kiosk,m.Box(kiosk,.411f,1.263f,-.334f,.105f,.084f,.036f,Leaf));
            m.Box(kiosk,.411f,1.082f,-.333f,.021f,.118f,.013f,Gold);
            m.Box(kiosk,0,.408f,-.312f,.672f,.374f,.039f,Dark);
            m.Box(kiosk,0,.196f,-.387f,.731f,.064f,.224f,Tin);
            snack=m.Group(kiosk,"Wydanie",Vector3.zero);
            m.Box(snack,0,0,0,.268f,.212f,.09f,Gold);
            m.Sign(snack,"+2 zł",0,0,-.05f,.078f,Dark);
        }

        public void TradeView(float dt)
        {
            for(int i=0;i<tradeModels.Length;i++)
            {
                var obj=tradeModels[i].gameObject;
                int id=Farm.Surplus+i;
                if(obj.activeSelf!=f.owns[id]) obj.SetActive(f.owns[id]);
                if(!f.owns[id]) continue;
                var lamp=m.Paint(f.Active(id) && (id!=Farm.Express || f.autoCourier)?Leaf:Red);
                if(tradeLamps[i].sharedMaterial!=lamp) tradeLamps[i].sharedMaterial=lamp;
            }
            tradeClock+=dt;
            if(f.Active(Farm.Premium)) medal.Rotate(0,0,dt*22);
            if(f.Active(Farm.Express) && f.autoCourier && (f.courierTimer>0 || cartTime>0))
                rotor.Rotate(0,dt*425,0);
            priceTag.localRotation=Quaternion.Euler(0,0,f.Active(Farm.Guarantee)?Mathf.Sin(tradeClock*2)*5:0);
            float Pulse(int counter,ref int previous,ref float time)
            {
                time=counter!=previous?1:Mathf.Max(0,time-dt*1.35f);
                previous=counter;
                return Mathf.Sin(time*Mathf.PI);
            }
            float fill=Pulse(game.SurplusSales,ref seenSacks,ref sackTime);
            sack.localScale=new Vector3(1+fill*.18f,1-fill*.21f,1);
            float lift=Pulse(game.PalletsSent,ref seenPallets,ref liftTime);
            palletLoad.localPosition=Vector3.up*(lift*.24f);
            float eject=Pulse(game.KioskSales,ref seenSnacks,ref snackTime);
            snack.gameObject.SetActive(snackTime>0);
            snack.localPosition=new Vector3(0,.342f+snackTime*snackTime*.222f,-.388f-eject*.084f);
        }
    }
}
