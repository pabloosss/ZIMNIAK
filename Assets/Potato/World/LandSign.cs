using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // A board with the price stands by the next field for sale, and a rope runs around the whole of it.
    public sealed partial class Yard
    {
        public Target landSign;
        TextMesh landPrice;
        Transform landRope;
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
            }
            m.Box(t,0,.98f,0,1.42f,.72f,.07f,Pine);
            m.Box(t,0,1.36f,0,1.5f,.07f,.12f,Gold);
            Plus(t,-.44f,.98f,-.06f,.4f,Milk);
            landPrice=m.Sign(t,"",.2f,.97f,-.05f,.3f,Gold);
            t.localScale=Vector3.one*1.25f;
            // Pegs every two metres with a slack rope between them.
            var rope=new Sculpt();
            Color wood=Tone(Oak), line=Tone(Milk);
            const float w=FieldLayout.FieldWidth/2, d=FieldLayout.FieldDepth/2;
            void Side(Vector3 a,Vector3 b,int parts)
            {
                for(int j=0;j<parts;j++)
                {
                    Vector3 one=Vector3.Lerp(a,b,(float)j/parts), two=Vector3.Lerp(a,b,(j+1f)/parts), mid=(one+two)*.5f+Vector3.up*.33f;
                    rope.Tube(one,one+Vector3.up*.5f,.05f,.045f,8,wood,wood);
                    rope.Tube(one+Vector3.up*.44f,mid,.018f,.018f,6,line,line);
                    rope.Tube(mid,two+Vector3.up*.44f,.018f,.018f,6,line,line);
                }
            }
            Vector3 P(float x,float z) => new Vector3(x,0,z);
            Side(P(-w,-d),P(w,-d),6); Side(P(w,-d),P(w,d),4); Side(P(w,d),P(-w,d),6); Side(P(-w,d),P(-w,-d),4);
            landRope=m.Piece(root,m.Own(rope.Build("Sznur wokół pola")),m.MeshPaint,Vector3.zero);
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
                {
                    // The board faces the lane.
                    bool east=FieldLayout.East(f.Fields);
                    landSign.transform.SetPositionAndRotation(new Vector3(east?5.15f:1.45f,0,FieldLayout.Centre(f.Fields)+2.6f),Quaternion.Euler(0,east?90:-90,0));
                    landRope.position=new Vector3(FieldLayout.Middle(f.Fields),0,FieldLayout.Centre(f.Fields));
                }
                SetVisible(landRope,f.land<Farm.MaxBeds);
            }
            int funds=f.cash>=game.LandCost?1:0;
            if(shownFunds==funds) return;
            shownFunds=funds;
            landPrice.text=game.LandCost.ToString("#,0",System.Globalization.CultureInfo.InvariantCulture).Replace(',',' ')+" zł";
            landPrice.color=Hex(funds==1?"B8FF7A":Gold);
        }
    }
}
