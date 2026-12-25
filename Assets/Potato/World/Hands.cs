using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The hands in work gloves. What they carry before the vacuum is in GearView. With the vacuum the right one
    // holds it, and the left one only comes up to turn a crank or to press something.
    public sealed partial class Yard
    {
        const string Knit="FFF0D2", Rubber="F2742B", Shirt="C7402F", ShirtDark="8E2B2A", Cuff="FFE0A3";
        static readonly Quaternion hold=Quaternion.Euler(-11,-20,-24);
        Transform arms, right, left, fist, pointer;
        float pressing;

        public void Hands(Transform camera)
        {
            arms=m.Group(camera,"Ręce",Vector3.zero);
            right=m.Group(arms,"Prawa",Vector3.zero);
            right.localRotation=hold;
            right.localScale=Vector3.one*.92f;
            BuildGun(right);
            var glove=GripGlove(Quaternion.Inverse(hold)*new Vector3(.16f,-.70f,-.70f).normalized);
            m.Piece(right,m.Own(glove),m.ClayPaint,Vector3.zero,0,1,false);
            left=m.Group(arms,"Lewa",new Vector3(-.2f,-.3f,.45f));
            fist=m.Piece(left,m.Own(FreeGlove(false)),m.ClayPaint,Vector3.zero,0,1,false);
            pointer=m.Piece(left,m.Own(FreeGlove(true)),m.ClayPaint,Vector3.zero,0,1,false);
            SetVisible(left,false);
            BuildGear();
        }

        // Fingers around the upright handle of the vacuum, thumb along its left side.
        static Mesh GripGlove(Vector3 elbow)
        {
            Color knit=Tone(Knit), rubber=Tone(Rubber), seam=Tone("6B3A2C");
            Vector3 top=new Vector3(0,.040f,-.008f), down=new Vector3(0,-.9624f,-.2724f), ahead=new Vector3(0,-.2724f,.9624f);
            Vector3 Around(float angle,float along,float away)
            {
                float a=angle*Mathf.Deg2Rad;
                return top+down*along+(Vector3.right*Mathf.Cos(a)+ahead*Mathf.Sin(a))*away;
            }
            var wrist=top+down*.036f-ahead*.066f+Vector3.right*.016f;
            var c=new Clay();
            c.Blob(Around(-38,.044f,.026f),new Vector3(.026f,.049f,.03f),rubber,.016f,Quaternion.LookRotation(ahead,-down));
            for(int i=0;i<4;i++)
            {
                float along=.013f+.0238f*i, thick=i==3?.0122f:.0138f;
                Vector3 knuckle=Around(2,along,.040f), middle=Around(68,along,.044f), joint=Around(128,along,.041f), tip=Around(176,along+.002f,.033f);
                c.Bone(wrist+(knuckle-wrist)*.16f,knuckle,.0225f,thick+.0032f,knit,.014f);
                c.Bone(knuckle,middle,thick+.0022f,thick+.0012f,rubber,.006f);
                c.Bone(middle,joint,thick+.0012f,thick,rubber,.004f);
                c.Bone(joint,tip,thick,thick-.0008f,rubber,.004f);
            }
            Vector3 root=wrist+new Vector3(-.018f,.022f,.012f), one=new Vector3(-.036f,.042f,-.022f), two=new Vector3(-.049f,.052f,.018f), end=new Vector3(-.047f,.053f,.05f);
            c.Bone(root,one,.0225f,.0185f,knit,.016f);
            c.Bone(one,two,.0175f,.0155f,rubber,.008f);
            c.Bone(two,end,.0155f,.0138f,rubber,.004f);
            c.Bone(wrist,wrist+elbow*.018f,.029f,.032f,knit,.014f);
            // Three seams on the back, as drawn on every cartoon glove.
            for(int i=0;i<3;i++)
            {
                Vector3 far=Around(-6,.024f+.0238f*i,.056f), near=Vector3.Lerp(far,wrist+Vector3.right*.03f,.5f);
                c.Draw(far,near,.0014f,seam);
            }
            var s=new Sculpt();
            c.Into(s,.0031f);
            Sleeve(s,wrist+elbow*.008f,elbow,.40f);
            return s.Build("Rękawica");
        }
        // A knitted cuff, a turned-up edge and a checked shirt behind it.
        static void Sleeve(Sculpt s,Vector3 from,Vector3 along,float length)
        {
            Color knit=Tone(Knit), rubber=Tone(Rubber), light=Tone(Cuff), red=Tone(Shirt), dark=Tone(ShirtDark);
            var rings=new System.Collections.Generic.List<(float,float,Color)>
            {
                (0,.030f,knit),(.004f,.0355f,knit),(.010f,.0368f,knit),(.010f,.0368f,rubber),(.018f,.0374f,rubber),(.018f,.0374f,knit),(.026f,.038f,knit),
                (.0262f,.043f,light),(.028f,.0475f,light),(.033f,.0505f,light),(.052f,.052f,light),(.057f,.0515f,light),(.0595f,.0485f,light)
            };
            const float Band=.034f;
            int bands=Mathf.CeilToInt((length-.0595f)/Band);
            for(int i=0;i<bands;i++)
            {
                float at=.0595f+i*Band;
                Color paint=i%2==0?red:dark;
                rings.Add((at,.0485f+.0016f*i,paint));
                rings.Add((at+Band*.5f,.0515f+.0018f*i,paint));
                rings.Add((at+Band,.0485f+.0016f*(i+1),paint));
            }
            s.Lathe(from,along,26,rings.ToArray());
        }
        // A hand by itself, fingers towards +Z and the palm down: a fist for cranks and handles, a pointing finger
        // for buttons. Side is 1 for the left one and -1 for the right one.
        static Mesh FreeGlove(bool points,int side=1)
        {
            Color knit=Tone(Knit), rubber=Tone(Rubber), seam=Tone("6B3A2C");
            Vector3 V(float x,float y,float z) => new Vector3(x*side,y,z);
            var c=new Clay();
            var wrist=V(0,0,-.052f);
            c.Blob(V(0,-.006f,-.004f),new Vector3(.047f,.024f,.045f),knit,.014f);
            for(int i=0;i<4;i++)
            {
                // The first finger is next to the thumb, which is on the right side of a left hand.
                float x=.0345f-.0232f*i, thick=i==3?.0125f:.0142f, reach=.036f-.003f*Mathf.Abs(i-1.2f);
                var knuckle=V(x,.004f,reach);
                c.Bone(V(x*.55f,0,-.03f),knuckle,.019f,thick+.003f,knit,.012f);
                if(points && i==0)
                {
                    c.Bone(knuckle,knuckle+V(.001f,-.001f,.036f),thick+.001f,thick,rubber,.006f);
                    c.Bone(knuckle+V(.001f,-.001f,.036f),knuckle+V(-.001f,-.005f,.066f),thick,thick-.0014f,rubber,.004f);
                    continue;
                }
                Vector3 one=knuckle+V(0,-.010f,.021f), two=knuckle+V(0,-.036f,.014f), three=knuckle+V(0,-.038f,-.012f);
                c.Bone(knuckle,one,thick+.0018f,thick+.0008f,rubber,.006f);
                c.Bone(one,two,thick+.0008f,thick,rubber,.004f);
                c.Bone(two,three,thick,thick-.001f,rubber,.004f);
            }
            c.Bone(V(.022f,-.008f,-.03f),V(.046f,-.02f,.004f),.021f,.0175f,knit,.014f);
            c.Bone(V(.046f,-.02f,.004f),V(points?.03f:.034f,-.036f,.036f),.0168f,.0145f,rubber,.007f);
            c.Bone(V(points?.03f:.034f,-.036f,.036f),V(.008f,-.04f,.05f),.0145f,.013f,rubber,.004f);
            c.Bone(wrist+Vector3.forward*.02f,wrist-Vector3.forward*.012f,.029f,.032f,knit,.014f);
            for(int i=0;i<3;i++)
            {
                float x=.023f-.0232f*i;
                c.Draw(V(x,.021f,.028f),V(x*.8f,.02f,-.012f),.0014f,seam);
            }
            var s=new Sculpt();
            c.Into(s,.0033f);
            Sleeve(s,wrist-Vector3.forward*.004f,V(-.16f,-.34f,-.93f).normalized,.42f);
            return s.Build(points?"Rękawica z palcem":"Pięść");
        }

        public void ShowHands(bool on) => SetVisible(arms,on);
        // The left hand reaches out and presses whatever was just used.
        public void Press() => pressing=1;

        // The vacuum follows the crosshair, shakes in the stream and kicks back with every shot.
        public void Animate(bool moving,float dt)
        {
            float shake=suction*.0022f, push=kick*kick;
            arms.localPosition=new Vector3(moving?.004f*Mathf.Sin(Time.time*5.5f):0,moving?.009f*Mathf.Sin(Time.time*11):.0025f*Mathf.Sin(Time.time*1.7f),0);
            handTime=Mathf.Max(0,handTime-dt);
            pressing=Mathf.MoveTowards(pressing,0,dt*3.4f);
            // While the left hand works, the vacuum goes down and out of the way.
            aside=Mathf.MoveTowards(aside,handTime>0?1:pressing>0?.35f:0,dt*6);
            right.localPosition=new Vector3(.262f+shake*Mathf.Sin(Time.time*71)+.05f*aside,-.238f+shake*Mathf.Cos(Time.time*63)+.010f*push-.10f*aside,.47f+.02f*suction-.085f*push);
            right.localRotation=hold*Quaternion.Euler(-6*push+14*aside,0,suction*1.4f*Mathf.Sin(Time.time*47));
            bool cranks=handTime>0, busy=cranks || pressing>0;
            SetVisible(left,busy);
            if(busy)
            {
                SetVisible(fist,cranks);
                SetVisible(pointer,!cranks);
                if(cranks)
                {
                    // The fist covers the handle of the wheel and goes round with it. An arm has its length,
                    // so the hand stays on the line from the eye to the wheel, and never leaves the view.
                    var wheel=machines[handAt].crank;
                    Vector3 middle=arms.InverseTransformPoint(wheel.position), grip=arms.InverseTransformPoint(machines[handAt].handle.position)-middle;
                    float shrink=.62f/Mathf.Max(.62f,middle.z);
                    middle*=shrink;
                    middle.x=Mathf.Clamp(middle.x,-.34f,-.04f);
                    middle.y=Mathf.Clamp(middle.y,-.27f,.02f);
                    left.localPosition=middle+grip*shrink;
                    left.localRotation=Quaternion.Euler(-18,14,-16);
                }
                else
                {
                    float reach=Mathf.Sin(pressing*Mathf.PI);
                    left.localPosition=Vector3.Lerp(new Vector3(-.26f,-.34f,.34f),new Vector3(-.075f,-.115f,.6f),reach);
                    left.localRotation=Quaternion.Euler(-16,12,-14);
                }
            }
            VacuumView(dt);
            GearView(dt);
        }
        float aside;
    }
}
