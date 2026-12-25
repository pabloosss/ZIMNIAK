using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Things worth chasing: a golden potato on legs, a giant one, a mole and the rush at the stall.
    public sealed partial class Yard
    {
        Transform runner, runnerBody, runnerLegL, runnerLegR, runnerArmL, runnerArmR;
        Transform giant, giantBody, mole, moleBody, moleHeap, rush, rushSign;
        float runStride, moleRise, moleHurt, giantDust, bow;
        Vector3 runnerAt;

        void Face(Transform t,float y,float z,float gap,float size,string iris)
        {
            for(int s=-1;s<=1;s+=2)
            {
                m.Soft(t,s*gap,y,z,size,size*1.24f,size*.6f,"FFFFFF");
                m.Round(t,s*gap*.93f,y-size*.05f,z+size*.27f,size*.5f,size*.66f,size*.2f,iris);
                m.Round(t,s*gap*.93f+size*.09f,y+size*.16f,z+size*.36f,size*.17f,size*.19f,size*.09f,"FFFFFF");
            }
        }
        void BuildChances()
        {
            runner=m.Group(root,"Uciekinier",Vector3.zero);
            runnerBody=m.Group(runner,"Bulwa",new Vector3(0,.62f,0));
            m.Soft(runnerBody,0,0,0,.62f,.78f,.54f,"FFC93C");
            m.Soft(runnerBody,-.12f,.2f,-.03f,.4f,.42f,.44f,"FFD968");
            for(int i=0;i<6;i++)
            {
                float a=i*2.4f+1.9f, h=-.24f+.09f*i, r=Mathf.Sqrt(1-h*h*6.2f);
                m.Round(runnerBody,Mathf.Cos(a)*.3f*r,h,Mathf.Sin(a)*.26f*r,.055f,.04f,.05f,"C78A1E");
            }
            Face(runnerBody,.12f,.22f,.12f,.17f,Dark);
            m.Soft(runnerBody,0,-.08f,.245f,.15f,.1f,.06f,"7A2D1C");
            m.Soft(runnerBody,0,-.105f,.265f,.09f,.045f,.03f,"F08A7A");
            for(int j=0;j<3;j++) m.Soft(runnerBody,(j-1)*.07f,.43f,0,.05f,.2f-.04f*Mathf.Abs(j-1),.09f,Leaf).localRotation=Quaternion.Euler(0,0,-(j-1)*27);
            m.Weld(runnerBody);
            Transform Limb(Transform parent,Vector3 at,Vector3 end,string tip,float foot)
            {
                var t=m.Group(parent,"Kończyna",at);
                m.Limb(t,Vector3.zero,end,.055f,"E0A02A");
                m.Soft(t,end.x,end.y,end.z+foot*.25f,foot*.8f,foot*.55f,foot*1.25f,tip);
                return m.Weld(t);
            }
            runnerLegL=Limb(runner,new Vector3(-.14f,.32f,0),new Vector3(0,-.27f,0),Red,.17f);
            runnerLegR=Limb(runner,new Vector3(.14f,.32f,0),new Vector3(0,-.27f,0),Red,.17f);
            runnerArmL=Limb(runnerBody,new Vector3(-.29f,.02f,.03f),new Vector3(-.15f,-.17f,.06f),Milk,.1f);
            runnerArmR=Limb(runnerBody,new Vector3(.29f,.02f,.03f),new Vector3(.15f,-.17f,.06f),Milk,.1f);

            giant=m.Group(root,"Olbrzym",Vector3.zero);
            for(int i=0;i<16;i++)
            {
                float a=i*Mathf.PI/8, r=.86f+.07f*(i%3);
                m.Soft(giant,Mathf.Cos(a)*r,.07f,Mathf.Sin(a)*r,.4f,.24f+.05f*(i%2),.34f,i%2==0?"6B4329":"7A4E30");
            }
            m.Weld(giant);
            giantBody=m.Group(giant,"Bulwa",Vector3.zero);
            m.Soft(giantBody,0,0,0,1.5f,1.62f,1.32f,"C4803A");
            m.Soft(giantBody,.26f,.32f,.05f,.95f,.92f,.98f,"D39347");
            for(int i=0;i<11;i++)
            {
                float a=i*2.4f, h=.05f+.055f*i, r=Mathf.Sqrt(Mathf.Max(0,1-h*h*1.5f));
                m.Round(giantBody,Mathf.Cos(a)*.74f*r,h,Mathf.Sin(a)*.65f*r,.12f,.07f,.11f,"7A4A24");
            }
            Face(giantBody,.4f,.5f,.2f,.23f,Dark);
            m.Soft(giantBody,0,.16f,.63f,.2f,.13f,.07f,"6B2A1A");
            for(int j=0;j<7;j++)
            {
                float a=j*.9f;
                m.Soft(giantBody,.2f*Mathf.Cos(a),1.02f+.08f*(j%2),.2f*Mathf.Sin(a),.46f,.08f,.24f,j%2==0?Leaf:"5E8F2E").localRotation=Quaternion.Euler(0,-a*57,34);
            }
            m.Can(giantBody,0,.9f,0,.09f,.36f,"5E8F2E");
            m.Weld(giantBody);

            mole=m.Group(root,"Kret",Vector3.zero);
            moleHeap=m.Group(mole,"Kopiec",Vector3.zero);
            m.Soft(moleHeap,0,.03f,0,1.05f,.34f,.95f,"5E3A24");
            for(int i=0;i<9;i++) m.Round(moleHeap,Mathf.Cos(i*2.4f)*.46f,.05f,Mathf.Sin(i*2.4f)*.42f,.15f,.11f,.14f,i%2==0?"7A4E30":"4C2E1C");
            m.Weld(moleHeap);
            moleBody=m.Group(mole,"Zwierzak",Vector3.zero);
            m.Soft(moleBody,0,.1f,0,.52f,.86f,.48f,"4A3D4E");
            m.Soft(moleBody,0,.06f,.13f,.36f,.6f,.28f,"6D5C70");
            m.Soft(moleBody,0,.3f,.24f,.2f,.17f,.24f,"6D5C70");
            m.Soft(moleBody,0,.32f,.37f,.1f,.09f,.08f,"FF8E9A");
            for(int s=-1;s<=1;s+=2)
            {
                m.Limb(moleBody,new Vector3(s*.115f,.4f,.2f),new Vector3(s*.115f,.4f,.245f),.15f,Dark);
                m.Limb(moleBody,new Vector3(s*.115f,.4f,.24f),new Vector3(s*.115f,.4f,.253f),.115f,"BEE9F2");
                m.Round(moleBody,s*.105f,.395f,.255f,.04f,.055f,.02f,Dark);
                m.Soft(moleBody,s*.27f,.1f,.2f,.17f,.2f,.1f,"FF8E9A");
                for(int j=-1;j<=1;j++) m.Box(moleBody,s*.27f+j*.05f,.21f,.23f,.026f,.075f,.03f,Milk);
            }
            m.Box(moleBody,0,.4f,.23f,.09f,.024f,.03f,Dark);
            m.Box(moleBody,0,.225f,.35f,.07f,.055f,.02f,"FFFFFF");
            m.Can(moleBody,0,.55f,-.01f,.44f,.09f,Gold);
            m.Soft(moleBody,0,.58f,-.01f,.37f,.24f,.37f,Gold);
            m.Weld(moleBody);

            rush=m.Group(root,"Szał zakupów",new Vector3(8.2f,3.35f,1.7f));
            rush.localEulerAngles=Vector3.up*90;
            rushSign=m.Group(rush,"Tablica",Vector3.zero);
            m.Box(rushSign,0,0,0,2.5f,.78f,.1f,Red);
            m.Box(rushSign,0,0,-.045f,2.34f,.64f,.05f,"FFD24A");
            for(int i=0;i<9;i++) for(int s=-1;s<=1;s+=2) m.Round(rushSign,(i-4)*.29f,s*.39f,-.05f,.09f,.09f,.07f,i%2==0?"FFFFFF":"FFF0A3");
            m.Weld(rushSign);
            m.Sign(rushSign,"CENA  × 3",0,0,-.08f,.42f,"8E1F16");
            foreach(var t in new[]{runner,giant,mole,rush}) SetVisible(t,false);
        }

        public Vector3 ChancePoint => game.chance==Chance.Rush?sale.transform.position+Vector3.up*.5f:
            new Vector3(game.ChanceX,game.chance==Chance.Giant?.62f:game.chance==Chance.Mole?.45f:.6f,game.ChanceZ);
        // The mole can be hit only while his head is out.
        public bool MoleOut => game.chance==Chance.Mole && moleRise>.5f;
        public void MoleStruck() { moleHurt=.55f; }

        void ChancesView(float dt)
        {
            var kind=game.chance;
            var at=new Vector3(game.ChanceX,0,game.ChanceZ);
            var eye=new Vector3(f.playerX,1.5f,f.playerZ);
            SetVisible(runner,kind==Chance.Runner);
            if(kind==Chance.Runner)
            {
                bool held=game.Grabbed;
                float speed=(at-runnerAt).magnitude/Mathf.Max(.001f,dt);
                runnerAt=at;
                runStride+=dt*(held?31:7+3.2f*Mathf.Min(5,speed));
                float swing=Mathf.Sin(runStride)*(held?64:46), hop=Mathf.Abs(Mathf.Cos(runStride))*.09f;
                runner.position=at+(held?new Vector3(.03f*Mathf.Sin(Time.time*61),.1f*game.ChanceDone,.03f*Mathf.Cos(Time.time*53)):Vector3.zero);
                var ahead=new Vector3(Mathf.Sin(game.ChanceTurn),0,Mathf.Cos(game.ChanceTurn));
                // Caught, he turns round to see who it was.
                if(held) ahead=new Vector3(eye.x-at.x,0,eye.z-at.z)+Vector3.forward*.001f;
                runner.rotation=Quaternion.LookRotation(ahead);
                runnerLegL.localEulerAngles=Vector3.right*swing;
                runnerLegR.localEulerAngles=Vector3.right*-swing;
                runnerArmL.localEulerAngles=new Vector3(-swing,0,held?-95:-20);
                runnerArmR.localEulerAngles=new Vector3(swing,0,held?95:20);
                runnerBody.localPosition=new Vector3(0,.62f+hop,0);
                // In the stream he leans back towards the nozzle and gets longer.
                float pull=held?game.ChanceDone:0;
                runnerBody.localRotation=Quaternion.Euler(held?-24-20*pull:9,0,6*Mathf.Sin(runStride));
                runnerBody.localScale=new Vector3(1-.22f*pull,1+.34f*pull,1-.22f*pull);
            }
            SetVisible(giant,kind==Chance.Giant);
            if(kind==Chance.Giant)
            {
                float done=game.ChanceDone, shake=game.Grabbed?1:0;
                giant.position=at;
                giant.rotation=Quaternion.LookRotation(new Vector3(eye.x-at.x,0,eye.z-at.z)+Vector3.forward*.001f);
                giantBody.localPosition=new Vector3(.035f*shake*Mathf.Sin(Time.time*47),-.1f+.55f*done*done+.02f*Mathf.Sin(Time.time*2),.03f*shake*Mathf.Cos(Time.time*41));
                giantBody.localRotation=Quaternion.Euler(-24+shake*4*Mathf.Sin(Time.time*29),0,shake*5*Mathf.Sin(Time.time*23));
                giantBody.localScale=Vector3.one*(1+.03f*shake*Mathf.Sin(Time.time*37));
                giantDust-=dt;
                if(shake>0 && giantDust<=0) { giantDust=.13f; DirtBurst(at+Vector3.up*.15f,5,1.3f); }
            }
            SetVisible(mole,kind==Chance.Mole);
            if(kind==Chance.Mole)
            {
                moleHurt=Mathf.Max(0,moleHurt-dt);
                bool up=game.MoleUp || moleHurt>0;
                moleRise=Mathf.MoveTowards(moleRise,up?1:0,dt*6);
                if(moleRise<=0 || mole.position!=at && moleHurt<=0 && up && moleRise<.3f) { if(up) DirtBurst(at+Vector3.up*.1f,10,1.2f); mole.position=at; }
                mole.rotation=Quaternion.LookRotation(new Vector3(eye.x-mole.position.x,0,eye.z-mole.position.z)+Vector3.forward*.001f);
                float squash=moleHurt>0?Mathf.Sin(moleHurt*24)*.16f:0;
                moleBody.localPosition=Vector3.up*(-.72f+.86f*Mathf.SmoothStep(0,1,moleRise)+.025f*Mathf.Sin(Time.time*5));
                moleBody.localRotation=Quaternion.Euler(moleHurt>0?-16:0,(moleHurt>0?moleHurt*900:9*Mathf.Sin(Time.time*3)),0);
                moleBody.localScale=new Vector3(1+squash,1-squash,1+squash);
            }
            SetVisible(rush,kind==Chance.Rush);
            if(kind==Chance.Rush)
            {
                bow+=dt;
                rush.position=new Vector3(8.2f,3.35f+.06f*Mathf.Sin(bow*4),1.7f);
                rushSign.localScale=Vector3.one*(1+.05f*Mathf.Sin(bow*8));
                rushSign.localRotation=Quaternion.Euler(0,0,3*Mathf.Sin(bow*5));
            }
        }
    }
}
