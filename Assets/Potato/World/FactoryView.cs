using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        readonly Transform[] modules=new Transform[6], moduleParts=new Transform[6];
        readonly MeshRenderer[] moduleLights=new MeshRenderer[6];
        Transform jets;
        // A machine grows an extra mechanism once it has been improved twice.
        const int ShownRank=3;

        public void BuildFactory()
        {
            for(int i=0;i<6;i++)
            {
                var mount=modules[i]=m.Group(motors[i],"Dodatek "+game.rules.machines[i].label,
                    new Vector3(.59f,.627f,-.328f));
                m.Box(mount,0,.033f,0,.327f,.066f,.32f,Dark);
                moduleLights[i]=m.Box(mount,0,.033f,-.165f,.2f,.032f,.018f,Gold).GetComponent<MeshRenderer>();
                var part=moduleParts[i]=m.Group(mount,"Mechanizm",Vector3.up*.21f);
                switch(i)
                {
                    case 0:
                        m.Can(mount,.067f,.194f,0,.108f,.285f,Blue);
                        m.Box(mount,-.045f,.34f,0,.303f,.084f,.075f,Tin);
                        m.Box(part,-.181f,.09f,0,.089f,.072f,.237f,Blue);
                        jets=m.Group(part,"Strumienie wody",Vector3.zero);
                        for(int j=-1;j<=1;j++)
                        {
                            m.Can(part,-.18f,.04f,j*.084f,.055f,.051f,Milk);
                            m.Round(jets,-.18f,-.047f,j*.084f,.034f,.113f,.034f,"77DAF8");
                        }
                        break;
                    case 1:
                        m.Can(part,0,0,0,.144f,.286f,Wood);
                        for(int j=0;j<6;j++)
                            m.Box(part,0,0,0,.31f,.218f,.032f,j%2==0?Oak:Gold).localEulerAngles=Vector3.up*j*30;
                        m.Can(part,0,.146f,0,.205f,.046f,Pine);
                        break;
                    case 2:
                        for(int side=-1;side<=1;side+=2)
                        {
                            m.Box(mount,side*.138f,.211f,0,.032f,.305f,.067f,Dark);
                            m.Box(part,0,0,side*.068f,.257f,.178f,.031f,Milk);
                            m.Box(part,0,-.089f,side*.068f,.257f,.031f,.034f,Tin);
                        }
                        m.Box(part,0,.114f,0,.289f,.06f,.216f,Red);
                        break;
                    case 3:
                        m.Can(mount,0,.2f,0,.216f,.266f,Gold);
                        m.Can(mount,0,.35f,0,.278f,.048f,Dark);
                        m.Can(part,0,0,0,.235f,.045f,Milk);
                        for(int s=-1;s<=1;s+=2) m.Can(mount,s*.13f,.2f,0,.038f,.263f,Tin);
                        break;
                    case 4:
                        m.Can(mount,0,.114f,0,.25f,.095f,Red);
                        m.Can(mount,0,.182f,0,.147f,.09f,Wood);
                        m.Round(part,0,.089f,0,.237f,.21f,.237f,Oak);
                        m.Box(part,.063f,.218f,0,.184f,.036f,.043f,Tin);
                        m.Round(part,.149f,.251f,0,.065f,.072f,.065f,Red);
                        break;
                    case 5:
                        m.Can(part,0,0,0,.256f,.225f,Milk).localEulerAngles=Vector3.right*90;
                        for(int j=0;j<3;j++) m.Box(part,0,0,-.116f,.218f,.026f,.018f,Blue,j*60);
                        m.Box(mount,0,.385f,.097f,.275f,.101f,.045f,Dark);
                        m.Box(mount,0,.218f,.13f,.056f,.32f,.048f,Dark);
                        break;
                }
            }
        }

        public void FactoryView(float dt)
        {
            for(int i=0;i<6;i++)
            {
                bool shown=f.Rank(i)>=ShownRank;
                SetVisible(modules[i],shown);
                if(!shown) continue;
                var slot=f.slots[i];
                bool run=!slot.batch.Empty && !slot.Ready(i);
                moduleLights[i].sharedMaterial=m.Paint(run?"94F869":Gold);
                if(i==0) SetVisible(jets,run);
                if(!run) continue;
                var part=moduleParts[i];
                if(i==1 || i==4) part.Rotate(0,360*dt*f.MachineRate(i),0);
                else if(i==5) part.Rotate(0,0,240*dt*f.MachineRate(i));
                else part.localPosition=Vector3.up*(.21f+(i==0?.021f:i==2?.048f:.091f)*
                    Mathf.Sin(slot.elapsed*(i==3?6:15)));
            }
        }
    }
}
