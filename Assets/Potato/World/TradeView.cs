using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        const int FastCart=43, FastRank=3;
        readonly Transform[] tradeModels=new Transform[2];
        Transform sack, rotor;
        float sackTime;
        int seenSacks;

        Transform TradeModel(int id, Vector3 at, float yaw=90)
        {
            var parent=id==FastCart?dispatchCart:root;
            var model=m.Group(parent,game.rules.machines[id].label,at);
            model.localRotation=Quaternion.Euler(0,yaw,0);
            tradeModels[id-Farm.Surplus]=model;
            return model;
        }

        public void BuildTrade()
        {
            var chute=TradeModel(Farm.Surplus,new Vector3(Handling.CellarX,0,Handling.CellarZ-2.02f),-90);
            var body=m.Box(chute,0,.54f,.19f,.73f,1.08f,.3f,Pine);
            body.gameObject.AddComponent<BoxCollider>();
            m.Box(chute,0,.07f,0,.76f,.14f,.72f,Wood);
            m.Box(chute,0,.92f,-.076f,.64f,.29f,.27f,Tin);
            m.Box(chute,0,1.09f,-.076f,.58f,.056f,.23f,Leaf);
            sack=m.Group(chute,"Worek",new Vector3(0,.14f,-.155f));
            m.Round(sack,0,.241f,0,.54f,.49f,.411f,Oak);
            m.Can(sack,0,.45f,0,.24f,.06f,Wood);
            for(int i=-1;i<=1;i++) m.Round(sack,.102f*i,.51f-.044f*i*i,0,.15f,.129f,.16f,Gold);

            var fast=TradeModel(FastCart,new Vector3(0,1.4f,.12f),0);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(fast,.52f*s,-.17f,0,.064f,.52f,.09f,Tin);
                for(int j=0;j<3;j++)
                    m.Box(fast,s*(.212f+.108f*j),.063f,0,.056f,.23f,.078f,Gold,-19*s);
            }
            m.Box(fast,0,.191f,0,1.17f,.08f,.112f,Dark);
            rotor=m.Group(fast,"Lampa",new Vector3(0,.325f,0));
            m.Box(rotor,0,0,0,.328f,.153f,.098f,Leaf);
            m.Box(rotor,0,0,0,.098f,.14f,.281f,Milk);

            TradeView(0);
        }

        public void TradeView(float dt)
        {
            SetVisible(tradeModels[0],f.owns[Farm.Surplus]);
            bool fast=f.Rank(Farm.Courier)>=FastRank;
            SetVisible(tradeModels[1],fast);
            if(fast && (f.courierTimer>0 || cartTime>0)) rotor.Rotate(0,dt*425,0);
            sackTime=game.SurplusSales!=seenSacks?1:Mathf.Max(0,sackTime-dt*1.35f);
            seenSacks=game.SurplusSales;
            float fill=Mathf.Sin(sackTime*Mathf.PI);
            sack.localScale=new Vector3(1+fill*.18f,1-fill*.21f,1);
        }
    }
}
