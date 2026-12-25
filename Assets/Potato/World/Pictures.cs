using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Boards on the farm show a picture and a number instead of words.
    public sealed partial class Yard
    {
        // The front of a board is -Z.
        void PotatoPicture(Transform t,float x,float y,float z,float size)
        {
            for(int i=0;i<3;i++)
                m.Piece(t,m.Tuber,m.Paint(i==0?"C4803A":i==1?"B66B32":"CB8537"),new Vector3(x+size*(i==0?0:i==1?-.3f:.28f),y+size*(i==0?.2f:-.16f),z-size*(i==0?.05f:.11f)),0,size*.72f)
                    .localRotation=Quaternion.Euler(0,0,i==0?14:i==1?38:-24);
        }
        Transform BagPicture(Transform t,float x,float y,float z,float size,string color)
        {
            var bag=m.Piece(t,m.Bag,m.Paint(color),new Vector3(x,y,z-size*.1f),0,size);
            bag.localRotation=Quaternion.Euler(0,0,-6);
            return bag;
        }
        void Plus(Transform t,float x,float y,float z,float size,string color)
        {
            m.Box(t,x,y,z,size,size*.32f,size*.16f,color);
            m.Box(t,x,y,z,size*.32f,size,size*.16f,color);
        }
        void Arrow(Transform t,float x,float y,float z,float size,string color)
        {
            m.Box(t,x-size*.12f,y,z,size*.6f,size*.2f,size*.14f,color);
            for(int s=-1;s<=1;s+=2) m.Box(t,x+size*.22f,y+s*size*.13f,z,size*.46f,size*.2f,size*.14f,color,-s*45);
        }
        void Padlock(Transform t,float x,float y,float z,float size)
        {
            Vector3 On(int j)
            {
                float a=j*Mathf.PI/8;
                return new Vector3(x+Mathf.Cos(a)*size*.29f,y+size*(.36f+.3f*Mathf.Sin(a)),z);
            }
            for(int j=0;j<8;j++) m.Limb(t,On(j),On(j+1),size*.13f,Tin);
            for(int s=-1;s<=1;s+=2) m.Limb(t,new Vector3(x+s*size*.29f,y+size*.1f,z),new Vector3(x+s*size*.29f,y+size*.38f,z),size*.13f,Tin);
            m.Box(t,x,y-size*.06f,z-size*.02f,size*.86f,size*.66f,size*.3f,Gold);
            m.Box(t,x,y-size*.35f,z-size*.02f,size*.9f,size*.1f,size*.34f,"E08A22");
            m.Round(t,x,y,z-size*.17f,size*.2f,size*.2f,size*.06f,Dark);
            m.Box(t,x,y-size*.13f,z-size*.17f,size*.09f,size*.2f,size*.05f,Dark);
        }
    }
}
