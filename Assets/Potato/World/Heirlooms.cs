using UnityEngine;
using static Potato.Words;
using static Potato.Models;

namespace Potato
{
    // Grandpa's keepsakes: hidden around the farm, then displayed above the door of his cellar.
    public sealed partial class Yard
    {
        static readonly Vector3 CellarAt=new Vector3(12.7f,0,-5.1f);
        // Where the hidden ones lie and how they are turned. The rest is earned and has no place.
        static readonly (Vector3 at,float turn)[] hiding=
        {
            (new Vector3(14.02f,.03f,-8.72f),30), (new Vector3(11.22f,.03f,4.45f),125), (new Vector3(2.7f,1.31f,31.2f),25), (new Vector3(Map.PondX-7.3f,.36f,Map.PondZ+.4f),15),
            (new Vector3(Map.West+.6f,.02f,Map.South+.65f),40), (new Vector3(GateWest-.5f,.86f,Map.North-.16f),180), (new Vector3(Map.ClearingX+1.9f,.47f,Map.ClearingZ+1.3f),-135), (new Vector3(-9.45f,.03f,.2f),60)
        };
        public readonly Target[] keepsakes=new Target[8];
        public Target cellarHatch;
        readonly Transform[] keepsakeModels=new Transform[8], shown=new Transform[12], glints=new Transform[24], hatchDoors=new Transform[2];
        Transform statue, statuePotato;
        TextMesh hatchText;
        int shownSet=-1;
        bool shownVault;
        float hatchOpen, unlockTime=-1;

        void BuildHeirlooms()
        {
            for(int i=0;i<keepsakes.Length;i++)
            {
                var spot=hiding[i];
                keepsakes[i]=Hit(Kind.Keepsake,i,spot.at+Vector3.up*.12f,new Vector3(.62f,.5f,.62f),true);
                var t=keepsakeModels[i]=m.Group(keepsakes[i].transform,"Pamiątka",Vector3.down*.12f);
                t.localRotation=Quaternion.Euler(0,spot.turn,0);
                Souvenir(t,i);
                m.Weld(t);
                for(int j=0;j<3;j++) glints[i*3+j]=m.Round(keepsakes[i].transform,0,0,0,.035f,.035f,.035f,Lamp);
            }
            // A low mound with a stone front, two slanted doors and shelves for twelve things.
            cellarHatch=Hit(Kind.Vault,0,CellarAt+new Vector3(-.2f,1.05f,0),new Vector3(2.1f,2.1f,2.7f));
            var c=m.Group(root,"Piwnica dziadka",CellarAt);
            c.localRotation=Quaternion.Euler(0,90,0);
            var hill=new Sculpt();
            Color low=Tone("6E8A3C"), high=Tone("A7C653"), stone=Tone("9B9284");
            hill.Lump(new Vector3(0,-.1f,.92f),new Vector3(1.9f,1.18f,1),14,24,Fade(low,.8f),high,.07f,3);
            for(int j=0;j<26;j++)
            {
                float a=j*2.399f, r=.4f+.05f*(j%7);
                bool side=j%2==0;
                hill.Lump(new Vector3((side?-1:1)*(1.22f+.13f*Mathf.Sin(a)),.1f+.17f*(j/2%7),-.35f+.12f*Mathf.Cos(a)),new Vector3(.17f,.11f,.14f),6,9,Fade(stone,.62f),Fade(stone,.95f+.1f*r),.14f,j);
            }
            m.Piece(c,m.Own(hill.Build("Ziemianka")),m.MeshPaint,Vector3.zero);
            m.Box(c,0,1.24f,-.33f,2.72f,.16f,.3f,Wood);
            // Behind the doors: three steps down, darkness and a lantern that grandpa left lit.
            m.Box(c,0,.6f,-.12f,2,1.18f,.1f,"1E1713");
            m.Box(c,0,.012f,-.45f,1.9f,.02f,.72f,"2A211B");
            for(int j=0;j<3;j++) m.Box(c,0,.03f+.02f*j,-.72f+.2f*j,1.8f-.12f*j,.03f,.1f,"8C8375");
            m.Can(c,.62f,1.02f,-.3f,.13f,.04f,Dark);
            m.Can(c,.62f,.9f,-.3f,.1f,.2f,Lamp);
            m.Can(c,.62f,.78f,-.3f,.13f,.04f,Dark);
            // Shelves with a gable above the lintel.
            m.Box(c,0,1.86f,-.2f,2.5f,1.12f,.06f,"5A4135");
            for(int j=0;j<3;j++) m.Box(c,0,1.34f+.53f*j,-.34f,2.56f,.045f,.34f,Oak);
            for(int j=0;j<=6;j++) m.Box(c,-1.25f+j*.4167f,1.87f,-.34f,.04f,1.08f,.33f,Oak);
            for(int s=-1;s<=1;s+=2) m.Box(c,s*.68f,2.62f,-.33f,1.48f,.07f,.62f,Red,-s*13);
            m.Box(c,0,2.56f,-.36f,1.5f,.22f,.06f,Dark);
            m.Sign(c,"PIWNICA DZIADKA",0,2.56f,-.4f,.135f);
            // Twelve empty places wait with a question mark carved in the back.
            m.Weld(c);
            for(int i=0;i<shown.Length;i++)
            {
                float x=-1.042f+i%6*.4167f, y=i<6?1.9f:1.37f;
                var t=shown[i]=m.Group(c,"Półka "+(i+1),new Vector3(x,y,-.36f));
                t.localScale=Vector3.one*.82f;
                Souvenir(t,i);
                m.Weld(t);
            }
            hatchText=m.Sign(c,"",0,1.24f,-.49f,.1f,Gold);
            for(int s=0;s<2;s++)
            {
                int side=s==0?-1:1;
                var hinge=hatchDoors[s]=m.Group(c,"Drzwi piwnicy",new Vector3(side*.98f,.05f,-.62f));
                hinge.localRotation=Quaternion.Euler(24,0,0);
                for(int j=0;j<4;j++) m.Box(hinge,-side*(.125f+j*.24f),.58f,0,.225f,1.2f,.06f,j%2==0?Pine:"2E8577");
                for(int j=0;j<2;j++) m.Box(hinge,-side*.48f,.24f+.68f*j,-.045f,.9f,.09f,.03f,Tin);
                m.Round(hinge,-side*.84f,.62f,-.07f,.09f,.09f,.06f,Gold);
                m.Weld(hinge);
            }
            for(int s=-1;s<=1;s+=2) m.Box(root,CellarAt.x-.42f,.3f,CellarAt.z+s*1.05f,1.05f,.6f,.1f,"9B9284");
            // The reward: a golden potato on a pedestal beside the door.
            statue=m.Group(root,"Pomnik ziemniaka",CellarAt+new Vector3(-.3f,0,-2.5f));
            m.Box(statue,0,.14f,0,1.15f,.28f,1.15f,"9B9284");
            m.Box(statue,0,.62f,0,.8f,.74f,.8f,"B8AE9C");
            m.Box(statue,0,1.02f,0,.95f,.09f,.95f,"9B9284");
            m.Weld(statue);
            var plate=m.Group(statue,"Tabliczka",new Vector3(-.41f,.62f,0));
            plate.localRotation=Quaternion.Euler(0,90,0);
            m.Box(plate,0,0,0,.62f,.36f,.03f,Dark);
            m.Sign(plate,"DLA DZIADKA",0,.07f,-.02f,.085f,Gold);
            m.Sign(plate,"od ziemniaka do chipsa",0,-.07f,-.02f,.041f);
            statuePotato=m.Group(statue,"Złoty ziemniak",new Vector3(0,1.52f,0));
            m.Soft(statuePotato,0,0,0,.86f,.64f,.7f,"FFCF5C");
            m.Soft(statuePotato,.2f,.1f,.05f,.46f,.5f,.54f,"FFCF5C");
            for(int j=0;j<7;j++)
            {
                float a=j*2.39f;
                m.Round(statuePotato,.36f*Mathf.Cos(a),.12f-.05f*j,.29f*Mathf.Sin(a),.07f,.05f,.07f,Gold);
            }
            m.Weld(statuePotato);
            var hull=statue.gameObject.AddComponent<BoxCollider>();
            hull.center=Vector3.up;
            hull.size=new Vector3(1.1f,2,1.1f);
            hatchOpen=f.vault?1:0;
            HeirloomView(0);
        }

        // Every keepsake is about thirty centimetres long, stands on the ground and faces the player.
        void Souvenir(Transform t,int i)
        {
            switch(i)
            {
                case 0:
                    m.Soft(t,0,.09f,0,.34f,.17f,.33f,"8A6F4E");
                    m.Soft(t,0,.05f,-.14f,.27f,.04f,.17f,"5E4A35");
                    m.Round(t,0,.18f,0,.05f,.03f,.05f,"5E4A35");
                    break;
                case 1:
                    m.Box(t,0,.03f,0,.055f,.03f,.24f,Tin,0);
                    for(int s=-1;s<=1;s+=2)
                    {
                        m.Can(t,0,.03f,s*.14f,.12f,.035f,Tin);
                        for(int e=-1;e<=1;e+=2) m.Box(t,e*.045f,.03f,s*.2f,.035f,.034f,.08f,Tin);
                    }
                    break;
                case 2:
                    m.Can(t,0,.14f,0,.2f,.045f,Gold).localEulerAngles=Vector3.right*90;
                    m.Can(t,0,.14f,-.02f,.16f,.02f,Milk).localEulerAngles=Vector3.right*90;
                    m.Box(t,0,.17f,-.036f,.012f,.065f,.008f,Dark);
                    m.Box(t,.02f,.14f,-.036f,.045f,.012f,.008f,Dark);
                    m.Can(t,0,.255f,0,.04f,.04f,Gold);
                    for(int j=0;j<5;j++) m.Round(t,.05f+.03f*j,.25f-.035f*j,.01f,.026f,.026f,.026f,Gold);
                    break;
                case 3:
                    m.Box(t,0,.06f,0,.3f,.045f,.08f,Red);
                    for(int s=-1;s<=1;s+=2) m.Box(t,0,.06f+s*.03f,0,.31f,.018f,.09f,Tin);
                    for(int j=0;j<8;j++) m.Box(t,-.12f+j*.034f,.06f,-.041f,.02f,.022f,.008f,Dark);
                    break;
                case 4:
                    m.Can(t,0,.13f,0,.19f,.24f,"BFE0DC");
                    m.Can(t,0,.1f,0,.165f,.16f,"C9A050");
                    m.Can(t,0,.265f,0,.2f,.035f,Red);
                    m.Box(t,0,.13f,-.096f,.11f,.09f,.008f,Milk);
                    break;
                case 5:
                    for(int j=0;j<9;j++)
                    {
                        float a=(-60+j*37.5f)*Mathf.Deg2Rad;
                        m.Box(t,.105f*Mathf.Cos(a),.15f+.12f*Mathf.Sin(a),0,.075f,.05f,.03f,"7A6A5E",a*Mathf.Rad2Deg+90);
                    }
                    for(int s=-1;s<=1;s+=2) m.Box(t,s*.06f,.055f,0,.06f,.03f,.035f,"7A6A5E");
                    break;
                case 6:
                    var photo=m.Group(t,"Ramka",new Vector3(0,.16f,0));
                    photo.localRotation=Quaternion.Euler(10,0,0);
                    m.Box(photo,0,0,0,.27f,.32f,.025f,Wood);
                    m.Box(photo,0,0,-.014f,.22f,.27f,.006f,"D9C49A");
                    for(int s=-1;s<=1;s+=2)
                    {
                        m.Round(photo,s*.045f,.05f,-.018f,.055f,.06f,.008f,"8C6A4E");
                        m.Box(photo,s*.045f,-.035f,-.018f,.07f,.1f,.008f,s<0?"5A4135":"B08A64");
                    }
                    m.Box(t,0,.08f,.07f,.03f,.17f,.03f,Wood).localRotation=Quaternion.Euler(-24,0,0);
                    break;
                case 7:
                    m.Limb(t,new Vector3(0,.0f,0),new Vector3(0,.15f,0),.035f,Wood);
                    for(int s=-1;s<=1;s+=2)
                    {
                        m.Limb(t,new Vector3(0,.14f,0),new Vector3(s*.085f,.28f,0),.03f,Wood);
                        m.Limb(t,new Vector3(s*.085f,.265f,0),new Vector3(s*.03f,.19f,-.09f),.012f,Red);
                    }
                    m.Box(t,0,.19f,-.09f,.06f,.03f,.012f,"5A4135");
                    break;
                case 8:
                    m.Box(t,0,.15f,0,.3f,.24f,.012f,"EFD9A6");
                    for(int s=-1;s<=1;s+=2) m.Can(t,s*.15f,.15f,0,.035f,.27f,"D9C49A");
                    for(int j=0;j<6;j++) m.Box(t,-.07f+j%3*.07f,.19f-j/3*.08f,-.009f,.05f,.05f,.004f,"8A5532");
                    break;
                case 9:
                    m.Box(t,0,.03f,0,.13f,.06f,.13f,Dark);
                    m.Can(t,0,.1f,0,.035f,.09f,Gold);
                    m.Soft(t,0,.2f,0,.17f,.16f,.17f,Gold);
                    m.Can(t,0,.265f,0,.18f,.025f,Gold);
                    for(int s=-1;s<=1;s+=2) m.Round(t,s*.105f,.215f,0,.06f,.09f,.03f,Gold);
                    break;
                case 10:
                    m.Box(t,0,.13f,0,.3f,.2f,.014f,Milk);
                    m.Box(t,-.07f,.17f,-.009f,.17f,.02f,.004f,Dark,-32);
                    m.Box(t,.07f,.17f,-.009f,.17f,.02f,.004f,Dark,32);
                    m.Can(t,0,.12f,-.012f,.07f,.014f,Red).localEulerAngles=Vector3.right*90;
                    break;
                default:
                    m.Box(t,0,.15f,0,.22f,.28f,.05f,"974548");
                    m.Box(t,.015f,.15f,0,.2f,.26f,.036f,Milk);
                    m.Box(t,0,.17f,-.028f,.13f,.09f,.006f,Milk);
                    m.Soft(t,0,.17f,-.033f,.07f,.05f,.01f,Gold);
                    break;
            }
        }

        // Runs the ceremony once after the player opens the cellar.
        public void OpenCellar() => unlockTime=0;
        public Vector3 HatchFront => CellarAt+new Vector3(-3.6f,0,0);

        int hatchTold=-1;
        void HeirloomView(float dt)
        {
            if(shownSet!=f.keepsakes || shownVault!=f.vault || hatchTold!=Version)
            {
                hatchTold=Version;
                shownSet=f.keepsakes;
                shownVault=f.vault;
                for(int i=0;i<shown.Length;i++) SetVisible(shown[i],f.Has(i));
                for(int i=0;i<keepsakes.Length;i++) SetVisible(keepsakes[i].transform,!f.Has(i));
                hatchText.text=f.vault?L("OTWARTA"):f.KeepsakeCount==Keepsakes.Count?L("OTWÓRZ"):L("pamiątki ")+f.KeepsakeCount+L(" z ")+Keepsakes.Count;
                SetVisible(statue,f.vault);
            }
            hatchOpen=Mathf.MoveTowards(hatchOpen,f.vault?1:0,dt*.7f);
            float swing=Mathf.SmoothStep(0,1,hatchOpen)*118;
            for(int s=0;s<2;s++) hatchDoors[s].localRotation=Quaternion.Euler(24,0,0)*Quaternion.Euler(0,s==0?swing:-swing,0);
            if(f.vault)
            {
                statuePotato.Rotate(0,dt*24,0);
                if(unlockTime>=0)
                {
                    unlockTime+=dt;
                    statuePotato.localPosition=new Vector3(0,1.52f+2.4f*Mathf.Pow(1-Mathf.Clamp01(unlockTime/1.4f),2),0);
                    if(unlockTime>1.4f) { unlockTime=-1; Sparkle(statuePotato.position,1.2f); }
                }
            }
            // A few glints give a hidden thing away, but only from nearby.
            for(int i=0;i<keepsakes.Length;i++)
            {
                if(f.Has(i)) continue;
                for(int j=0;j<3;j++)
                {
                    float t=Mathf.Repeat(Time.time*.45f+j/3f+i*.13f,1), a=j*2.1f+Time.time*.8f+i;
                    var g=glints[i*3+j];
                    g.localPosition=new Vector3(.19f*Mathf.Cos(a),-.02f+.5f*t,.19f*Mathf.Sin(a));
                    g.localScale=Vector3.one*(.034f*Mathf.Sin(Mathf.PI*t));
                }
            }
        }
    }
}
