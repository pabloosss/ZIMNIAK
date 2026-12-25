using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The buying station: a crate that swallows whatever is shot into it, a man who pays for it
    // and a gold coin on the roof that turns with every sale. Not far away stands the potato king.
    public sealed partial class Yard
    {
        Transform buyer, coin;
        Figure buyerBody;
        Heap stallHeap;
        float stallFill, coinPace, coinTurn, cheer;

        void BuildStall()
        {
            var place=new Vector3(8.67f,0,1.7f);
            sale=Hit(Kind.Sale,0,place+Vector3.up*.83f,new Vector3(1.7f,1.66f,2.7f));
            // The front looks at the yard, which is -Z here.
            var t=m.Group(set,"Skup",place);
            t.localRotation=Quaternion.Euler(0,90,0);
            const float wide=1.17f, front=-.82f, back=.2f, mid=(front+back)*.5f;
            m.Box(t,0,.06f,-.02f,3.02f,.12f,1.86f,Wood);
            m.Box(t,0,.24f,mid,2*wide-.06f,.3f,back-front-.06f,"684430");
            for(int j=0;j<4;j++)
            {
                string plank=j%2==0?Oak:"BB7546";
                float y=.225f+.205f*j;
                m.Box(t,0,y,front,2*wide,.196f,.075f,plank);
                m.Box(t,0,y,back,2*wide,.196f,.075f,plank);
                for(int s=-1;s<=1;s+=2) m.Box(t,s*wide,y,mid,.075f,.196f,back-front,plank);
            }
            m.Box(t,0,.965f,front,2*wide+.2f,.075f,.15f,Red);
            m.Box(t,0,.965f,back,2*wide+.2f,.075f,.13f,Red);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,s*wide,.965f,mid,.14f,.075f,back-front,Red);
                m.Box(t,s*(wide+.02f),.54f,front-.03f,.17f,.88f,.09f,Red);
                for(int j=0;j<3;j++) m.Round(t,s*(wide+.02f),.24f+.28f*j,front-.085f,.055f,.055f,.035f,Gold);
                // The posts at the back are taller, because the cloth climbs that way.
                foreach(var (z,tall) in new[]{(front-.02f,2.4f),(.78f,2.68f)}) m.Can(t,s*1.41f,.04f+tall*.5f,z,.1f,tall,Milk);
                m.Can(t,s*1.41f,.2f,front-.02f,.17f,.2f,Red);
            }
            // A round shield with a potato on the front of the crate.
            m.Can(t,0,.56f,front-.045f,.6f,.05f,Red).localEulerAngles=Vector3.right*90;
            m.Can(t,0,.56f,front-.06f,.5f,.05f,Milk).localEulerAngles=Vector3.right*90;
            var emblem=m.Piece(t,m.Tuber,m.Paint("C4803A"),new Vector3(0,.555f,front-.1f),0,.34f);
            emblem.localRotation=Quaternion.Euler(0,0,24);
            m.Box(t,0,2.97f,-.52f,1.62f,.5f,.09f,Pine);
            m.Box(t,0,2.97f,-.49f,1.74f,.62f,.06f,Gold);
            for(int s=-1;s<=1;s+=2) m.Can(t,s*.6f,2.66f,-.5f,.07f,.3f,Milk);
            m.Sign(t,"SKUP",0,2.965f,-.585f,.5f);

            // Everything that moves or has its own colours stands beside the merged scenery.
            var live=m.Group(root,"Skup",place);
            live.localRotation=t.localRotation;
            m.Piece(live,m.Own(Awning(1.62f,2.80f,2.36f,.98f,-1.24f,9)),m.ClayPaint,Vector3.zero);
            bool Hill(Vector3 p) => p.y<.16f+.42f*(1-Mathf.Pow(p.x/1.25f,2))*(1-Mathf.Pow(p.z/.62f,4));
            stallHeap=new Heap(m,live,new Vector3(0,.6f,mid),m.Tuber,Heap.Pack(new Vector3(-1.03f,0,-.38f),new Vector3(1.03f,.62f,.38f),.088f,Hill,9),.215f,m.Paint("C4803A"));
            buyer=m.Group(live,"Sprzedawca",new Vector3(0,.12f,.5f));
            buyer.localRotation=Quaternion.Euler(0,180,0);
            buyerBody=MakeFigure(buyer,new Look {skin="F0B78C",hair="7A4A2A",shirt=Milk,cloth=Pine,hat=Pine,cap=true,moustache=true,apron=false,stout=1.28f});
            coin=m.Group(live,"Moneta",new Vector3(0,3.64f,-.5f));
            var gold=Tone("FFC53A"); var edge=Tone("D98F1C"); var shine=Tone("FFE07E");
            var shape=new Sculpt();
            shape.Lathe(new Vector3(0,0,-.055f),Vector3.forward,30,(0,0,gold),(0,.29f,gold),(0,.29f,edge),(-.012f,.31f,shine),(-.012f,.35f,shine),(.012f,.375f,edge),(.098f,.375f,edge),(.122f,.35f,shine),(.122f,.31f,shine),(.11f,.29f,edge),(.11f,.29f,gold),(.11f,0,gold));
            m.Piece(coin,m.Own(shape.Build("Moneta")),m.ClayPaint,Vector3.zero);
            for(int s=0;s<2;s++)
            {
                var face=m.Group(coin,"Awers",Vector3.zero);
                face.localRotation=Quaternion.Euler(0,180*s,0);
                m.Sign(face,"zł",0,.02f,-.066f,.36f,"7A3C06");
            }
            BuildKing(new Vector3(9.35f,0,-2.75f));
        }

        // Striped cloth over a stall, with a round flap at the end of every stripe.
        Mesh Awning(float half,float high,float low,float behind,float ahead,int stripes)
        {
            var s=new Sculpt();
            const int Steps=7;
            float step=2*half/stripes, flap=step*.5f;
            Vector3 On(float t) => new Vector3(0,Mathf.Lerp(high,low,t)-.09f*Mathf.Sin(t*Mathf.PI),Mathf.Lerp(behind,ahead,t));
            for(int i=0;i<stripes;i++)
            {
                var color=Tone(i%2==0?"D2432F":"FFF3D8");
                var under=color*.72f;
                under.a=color.a=0;
                float x0=-half+i*step, x1=x0+step;
                for(int side=0;side<2;side++)
                {
                    int first=s.Count;
                    for(int j=0;j<=Steps;j++)
                    {
                        float t=j/(float)Steps;
                        var p=On(t);
                        var along=(On(t+.02f)-On(t-.02f)).normalized;
                        var normal=new Vector3(0,-along.z,along.y);
                        if(normal.y<0) normal=-normal;
                        for(int k=0;k<2;k++)
                        {
                            float x=k==0?x0:x1;
                            var at=p+Vector3.right*x-normal*(side*.04f);
                            // The outer edges look sideways as well, so that they get an outline.
                            var tilt=(k==0 && i==0?Vector3.left:k==1 && i==stripes-1?Vector3.right:Vector3.zero)+(j==0?Vector3.forward:Vector3.zero);
                            s.Add(at,((side==0?normal:-normal)+tilt*.8f).normalized,side==0?color:under,new Vector2(x,t));
                        }
                    }
                    for(int j=0;j<Steps;j++) s.Quad(first+2*j,first+2*j+1,first+2*j+2,first+2*j+3);
                    // The flap: a square and half a circle below it.
                    var hang=On(1)+Vector3.right*((x0+x1)*.5f)+Vector3.forward*(side==0?-.012f:.03f);
                    var face=side==0?Vector3.back:Vector3.forward;
                    int middle=s.Add(hang+Vector3.down*.1f,face,side==0?color:under);
                    const int Arc=10;
                    int ring=s.Count;
                    for(int j=0;j<=Arc+1;j++)
                    {
                        Vector3 off;
                        if(j==0) off=new Vector3(-flap,.03f,0);
                        else if(j==Arc+1) off=new Vector3(flap,.03f,0);
                        else
                        {
                            float a=Mathf.PI+(j-1)*Mathf.PI/(Arc-1);
                            off=new Vector3(Mathf.Cos(a)*flap,-.12f+Mathf.Sin(a)*flap*.92f,0);
                        }
                        var round=j==0 || j==Arc+1?face:(face*.55f+new Vector3(off.x*.4f,-1,0).normalized).normalized;
                        s.Add(hang+off,round,side==0?color:under);
                    }
                    for(int j=0;j<=Arc;j++) s.Face(middle,ring+j,ring+j+1);
                    s.Face(middle,ring,ring+Arc+1);
                }
            }
            // Smaller flaps along both sides. Without them the cloth looks like a blade from the side.
            const int Flaps=5, Bends=8;
            for(int e=-1;e<=1;e+=2) for(int i=0;i<Flaps;i++) for(int side=0;side<2;side++)
            {
                var color=Tone(i%2==0?"FFF3D8":"D2432F")*(side==0?1:.72f);
                color.a=0;
                var face=Vector3.right*(side==0?e:-e);
                int first=s.Count;
                for(int j=0;j<=Bends;j++)
                {
                    float u=j/(float)Bends, bow=2*u-1;
                    var top=On((i+u)/Flaps)+Vector3.right*(e*(half+(side==0?.014f:-.014f)));
                    float drop=.06f+.13f*Mathf.Sqrt(Mathf.Max(0,1-bow*bow));
                    s.Add(top+Vector3.up*.016f,(face+Vector3.up*.7f).normalized,color);
                    s.Add(top+Vector3.down*drop,(face+new Vector3(0,-.8f,bow*.5f)).normalized,color);
                    if(j>0) s.Quad(first+2*j-2,first+2*j-1,first+2*j,first+2*j+1);
                }
            }
            return s.Build("Markiza");
        }

        // The founder of the empire, on a stone beside the way to the stall.
        void BuildKing(Vector3 at)
        {
            Wall(at.x,1,at.z,1.3f,2,1.3f);
            var stone=m.Group(set,"Cokół",at);
            m.Can(stone,0,.11f,0,1.66f,.22f,"9B9284");
            m.Can(stone,0,.4f,0,1.24f,.42f,"B3A998");
            m.Can(stone,0,.64f,0,1.4f,.1f,"9B9284");
            var king=m.Group(root,"Król Ziemniak",at+Vector3.up*.68f);
            king.localRotation=Quaternion.Euler(0,-68,0);
            Color skin=Tone("F0B23C"), light=Tone("FFD36B"), dark=Tone("2B2127"), white=Tone("FFFDF6"), red=Tone("C93A2C"), gold=Tone("FFC93A");
            var shape=new Sculpt();
            var body=new Clay();
            body.Blob(new Vector3(0,.66f,0),new Vector3(.47f,.62f,.41f),skin);
            body.Blob(new Vector3(.03f,1.0f,.0f),new Vector3(.36f,.30f,.33f),skin,.1f);
            for(int s=-1;s<=1;s+=2)
            {
                body.Bone(new Vector3(s*.44f,.78f,.06f),new Vector3(s*.66f,.62f,.12f),.065f,.055f,skin,.04f);
                body.Bone(new Vector3(s*.66f,.62f,.12f),new Vector3(s*.47f,.47f,.235f),.055f,.05f,skin,.03f);
            }
            body.Into(shape,.04f);
            // Eyes of a potato, some lighter and some darker.
            for(int i=0;i<9;i++)
            {
                float a=.9f+i*2.4f, h=.26f+.09f*i, r=Mathf.Sqrt(Mathf.Max(0,1-Mathf.Pow((h-.66f)/.62f,2)));
                if(Mathf.Sin(a)>.35f && h>.68f) continue;
                shape.Lump(new Vector3(Mathf.Cos(a)*.465f*r,h,Mathf.Sin(a)*.405f*r),new Vector3(.05f,.028f,.05f),6,10,Tone("B97818"),Tone("C98A22"));
            }
            // A cloak over the shoulders with a white collar, gloves and two sturdy feet.
            new Clay().Blob(new Vector3(0,.62f,-.17f),new Vector3(.53f,.60f,.31f),red).Into(shape,.045f);
            var collar=new Clay(); var gloves=new Clay(); var feet=new Clay(); var whiskers=new Clay();
            for(int s=-1;s<=1;s+=2)
            {
                collar.Bone(new Vector3(0,.95f,-.42f),new Vector3(s*.36f,1.02f,-.24f),.06f,.065f,white,.03f);
                collar.Bone(new Vector3(s*.36f,1.02f,-.24f),new Vector3(s*.47f,.92f,.05f),.065f,.05f,white,.03f);
                gloves.Blob(new Vector3(s*.44f,.47f,.265f),new Vector3(.09f,.085f,.085f),white);
                feet.Blob(new Vector3(s*.19f,.07f,.12f),new Vector3(.15f,.095f,.23f),dark);
                whiskers.Bone(new Vector3(s*.02f,.78f,.43f),new Vector3(s*.17f,.735f,.385f),.055f,.04f,Tone("7A4A2A"),.02f);
                whiskers.Bone(new Vector3(s*.17f,.735f,.385f),new Vector3(s*.28f,.815f,.33f),.04f,.013f,Tone("7A4A2A"),.014f);
            }
            collar.Into(shape,.038f); gloves.Into(shape,.036f); feet.Into(shape,.04f); whiskers.Into(shape,.028f);
            new Clay().Blob(new Vector3(0,1.2f,0),new Vector3(.275f,.085f,.255f),red).Into(shape,.04f);
            for(int s=-1;s<=1;s+=2)
            {
                shape.Lump(new Vector3(s*.135f,.96f,.335f),new Vector3(.085f,.105f,.055f),8,14,white,white);
                shape.Lump(new Vector3(s*.125f,.95f,.375f),new Vector3(.043f,.058f,.03f),7,12,dark,dark);
                shape.Lump(new Vector3(s*.125f+.018f,.975f,.4f),new Vector3(.015f,.018f,.01f),5,8,white,white);
            }
            shape.Lathe(new Vector3(0,1.16f,0),Vector3.up,24,(0,.27f,gold),(-.015f,.3f,gold),(.03f,.325f,light),(.075f,.31f,gold),(.17f,.315f,gold),(.17f,.275f,gold),(.03f,.265f,Tone("B97818")));
            for(int i=0;i<7;i++)
            {
                float a=i*2*Mathf.PI/7;
                var out1=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                shape.Tube(new Vector3(0,1.31f,0)+out1*.295f,new Vector3(0,1.49f,0)+out1*.335f,.085f,.012f,8,gold,light);
                shape.Lump(new Vector3(0,1.505f,0)+out1*.338f,Vector3.one*.04f,6,10,gold,Tone("FFF0B0"));
                shape.Lump(new Vector3(0,1.255f,0)+out1*.325f,new Vector3(.034f,.04f,.034f),6,8,i%2==0?red:Tone("2C8FB0"),i%2==0?Tone("FF8A6C"):Tone("8FE0F2"));
            }
            m.Piece(king,m.Own(shape.Build("Król Ziemniak")),m.ClayPaint,Vector3.zero);
        }

        // More potatoes in the crate, a turn of the coin and a wave of the hand.
        void Bought(int count)
        {
            stallFill=Mathf.Min(1,stallFill+.02f*Mathf.Min(count,12));
            coinPace=Mathf.Min(900,coinPace+170);
            cheer=.6f;
        }
        void StallView(float dt)
        {
            // Somebody inside carries the potatoes away all the time.
            stallFill=Mathf.MoveTowards(stallFill,0,dt*.035f);
            stallHeap.Show(Mathf.RoundToInt(stallHeap.Size*Mathf.Lerp(.76f,1,Mathf.Sqrt(stallFill))));
            coinPace=Mathf.MoveTowards(coinPace,38,dt*420);
            coinTurn=Mathf.Repeat(coinTurn+coinPace*dt,360);
            coin.localRotation=Quaternion.Euler(0,coinTurn,0);
            cheer=Mathf.Max(0,cheer-dt);
            bool rushing=game.chance==Chance.Rush;
            float joy=rushing?1:Mathf.Clamp01(cheer*4), beat=Time.time*(rushing?11:15);
            buyer.localPosition=new Vector3(0,.12f+.05f*joy*Mathf.Abs(Mathf.Sin(beat*.5f)),.5f);
            // He keeps an eye on the player, but never turns his back to the crate.
            var way=new Vector3(f.playerX-8.67f,0,f.playerZ-1.7f);
            float turn=Mathf.Clamp(Mathf.Atan2(way.z,-way.x)*Mathf.Rad2Deg,-38,38);
            buyer.localRotation=Quaternion.Slerp(buyer.localRotation,Quaternion.Euler(1.5f*Mathf.Sin(Time.time*1.7f),180+turn,0),Mathf.Clamp01(dt*5));
            float rest=-46+3*Mathf.Sin(Time.time*1.9f);
            buyerBody.armL.localRotation=Quaternion.Euler(Mathf.Lerp(rest,-128+16*Mathf.Sin(beat),joy),0,-8*joy);
            buyerBody.armR.localRotation=Quaternion.Euler(Mathf.Lerp(rest,-128-16*Mathf.Sin(beat),joy),0,8*joy);
        }
    }
}
