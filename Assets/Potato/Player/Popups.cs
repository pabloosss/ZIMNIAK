using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Numbers that jump out of the place where something has just happened.
    public sealed partial class Ranch
    {
        struct Popup { public Vector3 at; public string text; public Color color; public float age, size; public int icon, tag; }
        readonly Popup[] popups=new Popup[20];
        int nextPopup;
        const float PopupLife=1.15f;
        // The same tag keeps one label and only changes its number.
        void Pop(Vector3 at,string text,Color color,float size,Icon icon=(Icon)(-1),int tag=0)
        {
            int i=-1;
            if(tag>0) i=System.Array.FindIndex(popups,p => p.tag==tag && p.text!=null && p.age<PopupLife);
            bool fresh=i<0;
            if(fresh) { i=nextPopup; nextPopup=(nextPopup+1)%popups.Length; }
            popups[i]=new Popup {at=at,text=text,color=color,size=size,icon=(int)icon,tag=tag,age=fresh?0:Mathf.Min(popups[i].age,.12f)};
        }
        void PopupsTick(float dt)
        {
            saleRest-=dt;
            for(int i=0;i<popups.Length;i++) if(popups[i].text!=null)
            {
                popups[i].age+=dt;
                if(popups[i].age>=PopupLife) popups[i].text=null;
            }
        }
        void PopupsHud()
        {
            foreach(var p in popups)
            {
                if(p.text==null) continue;
                float t=p.age/PopupLife;
                Vector3 screen=eye.WorldToViewportPoint(p.at+Vector3.up*(.5f*t));
                if(screen.z<=.2f) continue;
                float grow=t<.12f?.5f+t*5.4f:t<.24f?1.15f-(t-.12f)*1.25f:1, alpha=Mathf.Clamp01((1-t)*3.2f);
                float size=p.size*grow, wide=Paint.Width(p.text,size,true), mark=p.icon>=0?size*1.25f:0;
                float x=Mathf.Clamp(screen.x*width-(wide+mark)/2,8,width-wide-mark-8), y=Mathf.Clamp((1-screen.y)*height-size,70,height-150);
                if(mark>0) Paint.Symbol(p.icon,x,y-size*.04f,mark,new Color(1,1,1,alpha));
                for(int j=0;j<4;j++)
                    Paint.Label(x+mark+(j%2==0?-1.6f:1.6f),y+(j<2?-1.2f:2.4f),wide+6,size*1.2f,p.text,size,Fade(line,alpha),true,TextAnchor.MiddleLeft,false);
                Paint.Label(x+mark,y,wide+6,size*1.2f,p.text,size,Fade(p.color,alpha),true,TextAnchor.MiddleLeft,false);
            }
        }
    }
}
