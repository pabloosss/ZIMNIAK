using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The notice board with contracts, and the barrel of peels that a farmer from the village empties.
    public sealed partial class Yard
    {
        public Target board;
        readonly TextMesh[] offerSize=new TextMesh[Farm.ContractCount];
        readonly MeshRenderer[] offerBag=new MeshRenderer[Farm.ContractCount];
        readonly int[] shownOffer=new int[Farm.ContractCount];
        Transform boardModel, barrelModel, peelHeap;
        int seenPeels;
        float barrelHop;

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
                m.Round(boardModel,x,1.6f,-.07f,.07f,.07f,.05f,Dark);
                offerBag[i]=BagPicture(boardModel,x,1.32f,-.07f,.46f,i==0?Red:i==1?Gold:Blue).GetComponent<MeshRenderer>();
                offerSize[i]=m.Sign(boardModel,"",x,.92f,-.075f,.2f,Dark);
                shownOffer[i]=-1;
            }

            at=new Vector3(-6.84f,0,4.1f);
            barrelModel=m.Group(root,"Beczka na obierki",at);
            var side=barrelModel.gameObject.AddComponent<BoxCollider>();
            side.center=Vector3.up*.5f;
            side.size=new Vector3(.86f,1,.86f);
            m.Can(barrelModel,0,.42f,0,.74f,.84f,Wood);
            for(int i=0;i<3;i++) m.Can(barrelModel,0,.14f+.29f*i,0,.78f,.06f,Dark);
            m.Can(barrelModel,0,.846f,0,.64f,.02f,"4A2E1E");
            peelHeap=m.Group(barrelModel,"Obierki",Vector3.up*.8f);
            for(int i=0;i<9;i++)
            {
                float a=i*2.4f, r=.045f+.022f*i;
                m.Box(peelHeap,Mathf.Cos(a)*r,.08f-.006f*i,Mathf.Sin(a)*r,.2f,.03f,.08f,i%3==0?"D9A15A":i%3==1?"B77A3C":"8F5B2C",(i*47)%70-35).Rotate(0,i*63,0);
            }

            TownView(0);
        }

        public void TownView(float dt)
        {
            SetVisible(board.transform,f.FullLine);
            SetVisible(boardModel,f.FullLine);
            SetVisible(barrelModel,f.steps>1);
            for(int i=0;i<Farm.ContractCount && f.FullLine;i++)
            {
                var c=f.contracts[i];
                int key=c.Empty?0:c.size*1000+c.done;
                if(shownOffer[i]==key) continue;
                shownOffer[i]=key;
                offerBag[i].enabled=!c.Empty;
                Caption(offerSize[i],c.Empty?"":Thousands(c.done)+" / "+Thousands(c.size),.2f,.62f);
            }
            peelHeap.localScale=new Vector3(1,.35f+1.9f*Mathf.Clamp01(f.peels/120f),1);
            SetVisible(peelHeap,f.peels>0);
            // The barrel jumps when somebody takes the peels away.
            barrelHop=game.PeelSales!=seenPeels?1:Mathf.Max(0,barrelHop-dt*2.2f);
            seenPeels=game.PeelSales;
            float hop=Mathf.Sin(barrelHop*Mathf.PI);
            barrelModel.localScale=new Vector3(1+.07f*hop,1-.09f*hop,1+.07f*hop);
        }
    }
}
