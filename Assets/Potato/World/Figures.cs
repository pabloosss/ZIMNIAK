using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Everybody on the farm is modelled here: round heads, big gloves, heavy boots.
    // A figure looks towards +Z and stands on zero.
    public sealed partial class Yard
    {
        sealed class Look
        {
            public string skin="E8A175", hair="643723", shirt="C7792E", cloth="4B5B73", hat="DAA03A", glove=Milk;
            public bool woman, cap, apron, beard, moustache;
            public float stout=1;
        }
        struct Figure { public Transform body, legL, legR, armL, armR; }
        const float Hip=.66f, Shoulder=1.19f;

        Figure MakeFigure(Transform unit,Look look,bool legs=true)
        {
            Color skin=Tone(look.skin), hair=Tone(look.hair), shirt=Tone(look.shirt), cloth=Tone(look.cloth), hat=Tone(look.hat), glove=Tone(look.glove);
            Color boot=Tone("4A342A"), blush=Color.Lerp(skin,Tone("E2604A"),.38f), white=Tone("FFFDF6"), dark=Tone("2B2127");
            float w=look.stout;
            var figure=new Figure();

            // Every colour is a closed shape of its own, so the edges between them stay sharp.
            var shape=new Sculpt();
            new Clay().Blob(new Vector3(0,1.0f,0),new Vector3(.225f*w,.30f,.17f*w),shirt).Into(shape,.028f);
            var pants=new Clay();
            pants.Blob(new Vector3(0,.83f,.008f*w),new Vector3(.24f*w,.2f,.186f*w),cloth);
            pants.Blob(new Vector3(0,.70f,0),new Vector3(.205f*w,.12f,.155f*w),cloth,.05f);
            var straps=look.apron?new Clay():pants;
            var strap=look.apron?Tone(Milk):cloth;
            // An apron lies on the belly like cloth, a little in front of the trousers.
            if(look.apron) straps.Blob(new Vector3(0,.82f,.03f*w),new Vector3(.185f*w,.225f,.18f*w),strap);
            straps.Slab(new Vector3(0,1.01f,.142f*w),new Vector3(.118f*w,.12f,.04f),.03f,strap,.03f);
            for(int s=-1;s<=1;s+=2)
            {
                Vector3 On(float y,float z) => new Vector3(s*.1f*w,y,z*w);
                var path=new[]{On(1.1f,.158f),On(1.2f,.108f),On(1.268f,0),On(1.2f,-.108f),On(1.03f,-.162f),On(.9f,-.168f)};
                for(int j=0;j<path.Length-1;j++) straps.Bone(path[j],path[j+1],.021f,.021f,strap,.01f);
            }
            pants.Into(shape,.028f);
            if(look.apron) straps.Into(shape,.026f);
            for(int s=-1;s<=1;s+=2) shape.Lump(new Vector3(s*.1f*w,1.1f,.182f*w),new Vector3(.021f,.021f,.013f),6,10,Tone(Gold),Tone("FFE08A"));

            // The head is a little too large for the body, and the hat a little too large for the head.
            const float top=1.5f;
            var head=new Clay();
            head.Blob(new Vector3(0,top,0),new Vector3(.185f,.195f,.18f),skin);
            head.Bone(new Vector3(0,1.2f,0),new Vector3(0,1.36f,0),.075f,.07f,skin,.03f);
            for(int s=-1;s<=1;s+=2)
            {
                head.Blob(new Vector3(s*.085f,top-.062f,.09f),new Vector3(.085f,.075f,.08f),blush,.07f);
                head.Blob(new Vector3(s*.188f,top-.01f,-.005f),new Vector3(.03f,.05f,.036f),skin,.02f);
            }
            head.Blob(new Vector3(0,top-.028f,.19f),new Vector3(.046f,.042f,.05f),blush,.014f);
            head.Into(shape,.024f);
            var locks=new Clay();
            locks.Blob(new Vector3(0,top+.045f,-.05f),new Vector3(.2f,.187f,.17f),hair);
            if(look.woman)
                for(int s=-1;s<=1;s+=2)
                {
                    locks.Blob(new Vector3(s*.125f,top+.095f,.09f),new Vector3(.085f,.055f,.062f),hair,.02f);
                    locks.Bone(new Vector3(s*.175f,top-.05f,-.04f),new Vector3(s*.215f,top-.17f,.0f),.05f,.052f,hair,.015f);
                    locks.Bone(new Vector3(s*.215f,top-.17f,.0f),new Vector3(s*.21f,top-.29f,.05f),.05f,.034f,hair,.012f);
                    locks.Blob(new Vector3(s*.208f,top-.345f,.06f),new Vector3(.03f,.036f,.03f),hair,.006f);
                    shape.Lump(new Vector3(s*.209f,top-.305f,.055f),new Vector3(.04f,.022f,.04f),6,10,Tone(Red),Tone("E8604A"));
                }
            locks.Into(shape,.026f);
            var whiskers=new Clay();
            if(look.beard)
            {
                whiskers.Blob(new Vector3(0,top-.135f,.085f),new Vector3(.125f,.085f,.105f),hair);
                whiskers.Blob(new Vector3(0,top-.175f,.10f),new Vector3(.075f,.075f,.075f),hair,.03f);
            }
            if(look.moustache || look.beard)
                for(int s=-1;s<=1;s+=2)
                {
                    whiskers.Bone(new Vector3(s*.02f,top-.073f,.198f),new Vector3(s*.105f,top-.094f,.17f),.034f,.021f,hair,.012f);
                    if(look.moustache) whiskers.Bone(new Vector3(s*.105f,top-.094f,.17f),new Vector3(s*.155f,top-.058f,.14f),.021f,.009f,hair,.008f);
                }
            if(look.moustache || look.beard) whiskers.Into(shape,.019f);
            Color shade=Color.Lerp(hat,dark,.28f), glow=Color.Lerp(hat,Color.white,.22f);
            if(look.cap)
            {
                shape.Lathe(new Vector3(0,top+.055f,-.012f),new Vector3(0,1,-.06f),26,(0,.19f,shade),(.002f,.208f,shade),(.045f,.22f,shade),(.045f,.22f,hat),(.085f,.212f,hat),(.13f,.172f,hat),(.162f,.105f,glow),(.176f,.035f,glow),(.178f,0,glow));
                shape.Lump(new Vector3(0,top+.092f,.185f),new Vector3(.15f,.021f,.125f),8,22,shade,shade);
                shape.Lump(new Vector3(0,top+.232f,-.022f),new Vector3(.03f,.018f,.03f),6,10,Tone(Gold),Tone("FFE08A"));
            }
            else
                shape.Lathe(new Vector3(0,top+.098f,-.012f),new Vector3(0,1,-.09f),32,(.03f,.17f,shade),(.018f,.27f,shade),(.002f,.35f,shade),(.008f,.368f,hat),(.02f,.36f,hat),(.036f,.28f,hat),(.046f,.222f,hat),
                    (.046f,.216f,Tone(Red)),(.09f,.212f,Tone(Red)),(.09f,.206f,hat),(.14f,.2f,hat),(.19f,.165f,hat),(.222f,.1f,glow),(.234f,.035f,glow),(.235f,0,glow));
            for(int s=-1;s<=1;s+=2)
            {
                shape.Lump(new Vector3(s*.068f,top+.035f,.158f),new Vector3(.04f,.05f,.028f),7,12,white,white);
                shape.Lump(new Vector3(s*.063f,top+.03f,.178f),new Vector3(.021f,.029f,.015f),6,10,dark,dark);
                shape.Lump(new Vector3(s*.063f+.009f,top+.043f,.19f),new Vector3(.007f,.009f,.005f),4,6,white,white);
                var brow=look.beard?hair:Color.Lerp(hair,dark,.2f);
                shape.Tube(new Vector3(s*.034f,top+.103f,.176f),new Vector3(s*.075f,top+.108f,.168f),.009f,.0105f,6,brow,brow);
                shape.Tube(new Vector3(s*.075f,top+.108f,.168f),new Vector3(s*.108f,top+.092f,.152f),.0105f,.006f,6,brow,brow);
            }
            if(!look.moustache && !look.beard)
            {
                // A smile: the corners of the mouth sit higher than its middle.
                Vector3 Lip(int j) => new Vector3(j*.018f,top-.102f+.0038f*j*j,.178f-.0021f*j*j);
                for(int j=-3;j<3;j++) shape.Tube(Lip(j),Lip(j+1),.0085f-.0012f*Mathf.Abs(j),.0085f-.0012f*Mathf.Abs(j+1),6,Tone("7E2A24"),Tone("7E2A24"));
            }
            figure.body=m.Piece(unit,m.Own(shape.Build("Postać")),m.ClayPaint,Vector3.zero);

            for(int s=-1;s<=1;s+=2)
            {
                var arm=new Sculpt();
                var sleeve=new Clay();
                sleeve.Bone(Vector3.zero,new Vector3(s*.055f,-.19f,.02f),.074f,.06f,shirt);
                sleeve.Bone(new Vector3(s*.055f,-.19f,.02f),new Vector3(s*.06f,-.31f,.085f),.056f,.05f,shirt,.03f);
                sleeve.Into(arm,.025f);
                var hand=new Clay();
                hand.Bone(new Vector3(s*.06f,-.322f,.092f),new Vector3(s*.06f,-.342f,.103f),.062f,.064f,glove);
                hand.Blob(new Vector3(s*.06f,-.40f,.135f),new Vector3(.055f,.068f,.066f),glove,.012f);
                hand.Bone(new Vector3(s*.03f,-.385f,.17f),new Vector3(s*.012f,-.36f,.2f),.024f,.02f,glove,.014f);
                hand.Into(arm,.022f);
                var joint=m.Group(unit,s<0?"Ręka lewa":"Ręka prawa",new Vector3(s*.215f*w,Shoulder,0));
                m.Piece(joint,m.Own(arm.Build("Ręka")),m.ClayPaint,Vector3.zero);
                if(s<0) figure.armL=joint; else figure.armR=joint;
                if(!legs) continue;
                var leg=new Sculpt();
                new Clay().Bone(Vector3.zero,new Vector3(0,-.34f,.005f),.1f*Mathf.Sqrt(w),.086f,cloth).Into(leg,.028f);
                new Clay().Bone(new Vector3(0,-.385f,0),new Vector3(0,-.41f,0),.103f,.1f,Color.Lerp(boot,Tone(Oak),.35f)).Into(leg,.026f);
                var shoe=new Clay();
                shoe.Bone(new Vector3(0,-.42f,0),new Vector3(0,-.52f,.005f),.084f,.088f,boot);
                shoe.Blob(new Vector3(0,-.582f,.065f),new Vector3(.092f,.072f,.15f),boot,.04f);
                shoe.Into(leg,.028f);
                var hip=m.Group(unit,s<0?"Noga lewa":"Noga prawa",new Vector3(s*.112f*Mathf.Sqrt(w),Hip,0));
                m.Piece(hip,m.Own(leg.Build("Noga")),m.ClayPaint,Vector3.zero);
                if(s<0) figure.legL=hip; else figure.legR=hip;
            }
            return figure;
        }
    }
}
