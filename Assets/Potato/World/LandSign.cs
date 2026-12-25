using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // A board with the price stands on the next bed for sale, inside a roped outline.
    public sealed partial class Yard
    {
        public Target landSign;
        TextMesh landPrice;
        int shownLand=-1, shownFunds=-1;

        void BuildLandSign()
        {
            landSign=Hit(Kind.Land,0,Vector3.zero,new Vector3(1.5f,1.5f,.34f));
            var box=landSign.GetComponent<BoxCollider>();
            box.center=Vector3.up*.75f;
            box.isTrigger=true;
            var t=landSign.transform;
            for(int s=-1;s<=1;s+=2)
            {
                m.Can(t,s*.52f,.5f,.03f,.075f,1,Wood);
                m.Box(t,0,.2f,s*.72f,1.96f,.028f,.028f,Milk);
                m.Box(t,s*.98f,.2f,0,.028f,.028f,1.44f,Milk);
                for(int j=-1;j<=1;j+=2) m.Can(t,s*.98f,.16f,j*.72f,.07f,.34f,Oak);
            }
            m.Box(t,0,.98f,0,1.42f,.72f,.07f,Pine);
            m.Box(t,0,1.36f,0,1.5f,.07f,.12f,Gold);
            m.Sign(t,"NOWA GRZĄDKA",0,1.13f,-.05f,.135f);
            landPrice=m.Sign(t,"",0,.84f,-.05f,.22f,Gold);
            LandSignView();
        }
        void LandSignView()
        {
            if(shownLand!=f.land)
            {
                shownLand=f.land;
                shownFunds=-1;
                SetVisible(landSign.transform,f.land<Farm.MaxBeds);
                if(f.land<Farm.MaxBeds)
                    landSign.transform.position=new Vector3(FieldLayout.X(f.land),0,FieldLayout.Z(f.land));
            }
            int funds=f.cash>=game.LandCost?1:0;
            if(shownFunds==funds) return;
            shownFunds=funds;
            landPrice.text=game.LandCost.ToString("#,0",System.Globalization.CultureInfo.InvariantCulture).Replace(',',' ')+" zł";
            landPrice.color=Hex(funds==1?"B8FF7A":Gold);
        }
    }
}
