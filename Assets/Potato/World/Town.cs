using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The notice board with contracts, the barrel of peels with the starch works,
    // and the beetles on the beds.
    public sealed partial class Yard
    {
        public Target board, barrel;
        readonly TextMesh[] offerSize=new TextMesh[Farm.ContractCount];
        readonly MeshRenderer[] offerBag=new MeshRenderer[Farm.ContractCount];
        readonly int[] shownOffer=new int[Farm.ContractCount];
        readonly Transform[] swarms=new Transform[Farm.MaxBeds], alarms=new Transform[Farm.MaxBeds];
        Transform boardModel, barrelModel, peelHeap, starch, starchDrum, starchBag;
        int seenStarch;
        float bagTime;

        void BuildTown()
        {
            var at=new Vector3(8.35f,0,-5.2f);
            board=Hit(Kind.Board,0,at+Vector3.up*1.15f,new Vector3(.3f,1.6f,2.5f));
            boardModel=m.Group(root,"Tablica miasta",at);
            boardModel.localRotation=Quaternion.Euler(0,90,0);
            for(int s=-1;s<=1;s+=2) m.Can(boardModel,s*1.18f,1.05f,.06f,.12f,2.1f,Wood);
            m.Box(boardModel,0,1.2f,0,2.5f,1.24f,.08f,Oak);
            m.Box(boardModel,0,1.2f,.05f,2.62f,1.36f,.05f,Wood);
            for(int s=-1;s<=1;s+=2) m.Box(boardModel,s*.68f,2.23f,0,1.45f,.08f,.62f,Red,-s*13);
            m.Box(boardModel,0,2.0f,-.02f,1.3f,.27f,.08f,Blue);
            m.Sign(boardModel,"MIASTO",0,2.0f,-.08f,.26f);
            for(int i=0;i<Farm.ContractCount;i++)
            {
                float x=(i-1)*.8f, tilt=(i-1)*-2.5f;
                m.Box(boardModel,x,1.2f,-.05f,.7f,.94f,.02f,Milk,tilt);
                m.Round(boardModel,x,1.6f,-.07f,.07f,.07f,.05f,i==0?Red:i==1?Gold:Blue);
                offerBag[i]=BagPicture(boardModel,x,1.32f,-.07f,.46f,Red).GetComponent<MeshRenderer>();
                offerSize[i]=m.Sign(boardModel,"",x,.92f,-.075f,.2f,Dark);
                shownOffer[i]=-1;
            }

            at=new Vector3(-6.84f,0,4.1f);
            barrel=Hit(Kind.Peels,0,at+Vector3.up*.5f,new Vector3(.86f,1,.86f));
            barrelModel=m.Group(root,"Beczka na obierki",at);
            m.Can(barrelModel,0,.42f,0,.74f,.84f,Wood);
            for(int i=0;i<3;i++) m.Can(barrelModel,0,.14f+.29f*i,0,.78f,.06f,Dark);
            m.Can(barrelModel,0,.846f,0,.64f,.02f,"4A2E1E");
            peelHeap=m.Group(barrelModel,"Obierki",Vector3.up*.8f);
            for(int i=0;i<9;i++)
            {
                float a=i*2.4f, r=.045f+.022f*i;
                m.Box(peelHeap,Mathf.Cos(a)*r,.08f-.006f*i,Mathf.Sin(a)*r,.2f,.03f,.08f,i%3==0?"D9A15A":i%3==1?"B77A3C":"8F5B2C",(i*47)%70-35).Rotate(0,i*63,0);
            }

            starch=m.Group(barrelModel,"Skrobiarnia",Vector3.zero);
            m.Box(starch,-.42f,1.75f,.2f,.1f,1.1f,.3f,Pine);
            m.Can(starch,0,1.75f,.1f,.6f,.62f,Tin);
            m.Can(starch,0,1.35f,.1f,.3f,.2f,Dark);
            m.Can(starch,0,2.1f,.1f,.66f,.07f,Pine);
            starchDrum=m.Group(starch,"Wirnik",new Vector3(0,1.75f,-.22f));
            m.Can(starchDrum,0,0,0,.36f,.04f,Milk).localEulerAngles=Vector3.right*90;
            for(int i=0;i<3;i++) m.Box(starchDrum,0,0,-.03f,.3f,.05f,.03f,Gold,i*60);
            starchBag=m.Group(starch,"Worek skrobi",new Vector3(.02f,0,-.78f));
            m.Round(starchBag,0,.2f,0,.42f,.42f,.32f,Milk);
            m.Can(starchBag,0,.4f,0,.16f,.07f,Red);
            TownView(0);
        }

        Transform BuildSwarm(int bed)
        {
            var group=m.Group(beds[bed].transform,"Stonka",Vector3.zero);
            for(int i=0;i<Farm.Swarm;i++)
            {
                var bug=m.Group(group,"Chrząszcz",new Vector3((i-1)*.6f,0,i==1?-.3f:.26f));
                m.Round(bug,0,0,0,.2f,.17f,.29f,Gold);
                for(int s=-1;s<=1;s++) m.Box(bug,s*.052f,.072f,.01f,.022f,.034f,.2f,Dark);
                m.Round(bug,0,-.005f,-.155f,.13f,.11f,.1f,"D8622F");
                for(int s=-1;s<=1;s+=2) m.Box(bug,s*.1f,-.05f,0,.12f,.018f,.2f,Dark);
            }
            var alarm=alarms[bed]=m.Group(group,"Alarm",Vector3.zero);
            m.Box(alarm,0,.2f,0,.11f,.3f,.11f,Red);
            m.Round(alarm,0,-.06f,0,.13f,.13f,.13f,Red);
            return group;
        }

        public void TownView(float dt)
        {
            SetVisible(board.transform,f.FullLine);
            SetVisible(boardModel,f.FullLine);
            SetVisible(barrel.transform,f.steps>1);
            SetVisible(barrelModel,f.steps>1);
            for(int i=0;i<Farm.ContractCount && f.FullLine;i++)
            {
                var c=f.contracts[i];
                int key=c.Empty?0:c.size*1000+c.done+c.flavor*10000000;
                if(shownOffer[i]==key) continue;
                shownOffer[i]=key;
                offerBag[i].enabled=!c.Empty;
                offerBag[i].sharedMaterial=m.Paint(game.rules.flavors[c.flavor].color);
                offerSize[i].text=c.Empty?"":c.done+" / "+c.size;
            }
            peelHeap.localScale=new Vector3(1,.3f+2.2f*f.peels/Farm.PeelLimit,1);
            SetVisible(peelHeap,f.peels>0);
            SetVisible(starch,f.owns[Farm.Starch]);
            if(f.Active(Farm.Starch) && f.peels>=Farm.PeelBag) starchDrum.Rotate(0,0,dt*240);
            bagTime=game.StarchSales!=seenStarch?1:Mathf.Max(0,bagTime-dt*1.6f);
            seenStarch=game.StarchSales;
            starchBag.localScale=Vector3.one*(1+.25f*Mathf.Sin(bagTime*Mathf.PI));

            for(int i=0;i<f.Area;i++)
            {
                bool shown=f.plots[i].pests>0;
                if(!shown) { if(swarms[i]) SetVisible(swarms[i],false); continue; }
                // Built on the first attack, then kept for the next ones.
                if(!swarms[i]) swarms[i]=BuildSwarm(i);
                SetVisible(swarms[i],true);
                float top=.22f+.34f*f.plots[i].growth;
                for(int j=0;j<Farm.Swarm;j++)
                {
                    var bug=swarms[i].GetChild(j);
                    float a=Time.time*1.4f+j*2+i;
                    bug.localPosition=new Vector3((j-1)*.6f+Mathf.Sin(a)*.12f,top+.02f*Mathf.Sin(a*7),(j==1?-.3f:.26f)+Mathf.Cos(a*.8f)*.08f);
                    bug.localEulerAngles=Vector3.up*(a*57);
                }
                SetVisible(alarms[i],f.Infested(i));
                alarms[i].localPosition=Vector3.up*(1.25f+.08f*Mathf.Sin(Time.time*4));
            }
        }
        public void BrushEffect(int bed) => DirtBurst(bed);
    }
}
