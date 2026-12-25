using System.Collections.Generic;
using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Building blocks shared by the HUD, the shop and the menu.
    public sealed partial class Ranch
    {
        // On wooden boards text is cream, on paper it is bark or soft.
        static readonly Color line=Hex("2C1810"), dark=Hex("5A351FF2"), ink=Hex("3F2415"), track=Hex("331C10"),
            cream=Hex("FFF3D6"), yellow=Hex("FFC23C"), muted=Hex("E0C7A0"), good=Hex("A5E06C"), bad=Hex("FF9470"),
            bark=Hex("4A2C19"), soft=Hex("7A5836"), sheet=Hex("FFF6E0"), fold=Hex("E3C893"),
            leaf=Hex("63AD3C"), brick=Hex("D8452F"), sky=Hex("6BDEF2"), glass=Hex("24160FC4"),
            shade=new Color(0,0,0,.24f), shine=new Color(1,1,1,.2f);
        float width,height;

        static Color Fade(Color c,float a) => new Color(c.r,c.g,c.b,c.a*a);
        static void Fill(float x,float y,float w,float h,Color color) => Paint.Box(x,y,w,h,color,Mathf.Min(w,h)<=14?20:0);

        // A dark plank with a light upper edge, for everything drawn over the world.
        static void Card(float x,float y,float w,float h,Color color)
        {
            float radius=Mathf.Min(13,h*.34f);
            Paint.Box(x,y+3,w,h+1,shade,radius);
            Paint.Box(x,y,w,h,line,radius);
            Paint.Box(x+3,y+3,w-6,h-6,color,radius-3);
            Paint.Box(x+radius,y+4,w-radius*2,2,new Color(1,.88f,.66f,.28f),1);
        }
        // A dark glass pill with an ink outline. Everything in the corners of the view lies on one of these.
        static void Pill(float x,float y,float w,float h,float alpha=1)
        {
            float radius=Mathf.Min(h*.5f,20);
            Paint.Box(x,y,w,h,Fade(glass,alpha),radius);
            Paint.Box(x,y,w,h,Fade(line,alpha),radius,2.6f);
        }
        // A coloured coin with a picture on it.
        static void Token(int icon,float x,float y,float size,Color color)
        {
            Paint.Box(x,y+size*.06f,size,size,shade,size);
            Paint.Box(x,y,size,size,line,size);
            float rim=Mathf.Max(2.4f,size*.05f), inner=size-2*rim;
            Paint.Box(x+rim,y+rim,inner,inner,Color.Lerp(color,line,.28f),size);
            Paint.Box(x+rim,y+rim,inner,inner*.93f,color,size);
            Paint.Symbol(icon,x+size*.13f,y+size*.12f,size*.74f,Color.white);
        }
        // Thick cartoon letters for what lies straight on the world: a dark copy on every side.
        static void Outlined(float x,float y,float w,float h,string label,float size,Color color,TextAnchor align=TextAnchor.MiddleLeft)
        {
            if(!Paint.Repaint || string.IsNullOrEmpty(label) || color.a<=0) return;
            float wide=Paint.Width(label,size,true);
            if(wide>w) size*=Mathf.Max(.6f,w/wide*.985f);
            float edge=Mathf.Max(1.5f,size*.08f);
            var rim=Fade(line,color.a);
            for(int i=0;i<6;i++)
            {
                float a=(i+.5f)*Mathf.PI/3;
                Paint.Label(x+edge*Mathf.Cos(a),y+edge*(Mathf.Sin(a)+.35f),w,h,label,size,rim,true,align,false);
            }
            Paint.Label(x,y,w,h,label,size,color,true,align,false);
        }
        // A sheet of paper with a brown outline, for shop cards.
        static void Sheet(float x,float y,float w,float h,Color fill,Color edge,float border=2.6f)
        {
            Paint.Box(x,y+3,w,h+1,new Color(.3f,.16f,.05f,.28f),12);
            Paint.Box(x,y,w,h,edge,12);
            Paint.Box(x+border,y+border,w-border*2,h-border*2,fill,12-border);
        }
        static void Symbol(Icon icon,float x,float y,float size) => Paint.Symbol((int)icon,x,y,size,Color.white);
        // The picture of the carrying upgrade shows what comes next: a bucket, a wheelbarrow or the vacuum.
        static int gearIcon=(int)Icon.Pail;
        static void Symbol(int icon,float x,float y,float size) => Paint.Symbol(PictureOf(icon),x,y,size,Color.white);
        static int PictureOf(int key) => key==Farm.Pail?gearIcon:key==Farm.Rake?(int)Icon.Hands:key;
        static void Bar(float x,float y,float w,float h,float part,Color color)
        {
            Paint.Box(x,y,w,h,line,h);
            Paint.Box(x+2,y+2,w-4,h-4,track,h);
            float full=(w-4)*Mathf.Clamp01(part);
            if(full<1) return;
            Paint.Box(x+2,y+2,Mathf.Max(h-4,full),h-4,color,h);
            if(h>=10) Paint.Box(x+5,y+3.4f,Mathf.Max(h-10,full-6),(h-4)*.3f,shine,h);
        }

        static readonly System.Globalization.NumberFormatInfo digits=new System.Globalization.NumberFormatInfo
            {NumberGroupSeparator=" ",NumberDecimalSeparator=","};
        static string Number(double n) => System.Math.Abs(n)>=1e7?(n/1e6).ToString("#,0.0",digits)+" mln":n.ToString("#,0",digits);
        static string Zl(double n) => Number(n)+" zł";

        // Shrinks a line that would not fit. Nothing is cut off when a number grows.
        static void Text(float x,float y,float w,float h,string label,float size,Color color,bool bold=false,
            TextAnchor align=TextAnchor.MiddleLeft)
        {
            if(!Paint.Repaint || string.IsNullOrEmpty(label)) return;
            float wide=Paint.Width(label,size,bold);
            if(wide>w) size*=Mathf.Max(.6f,w/wide*.985f);
            Paint.Label(x,y,w,h,label,size,color,bold,align,false);
        }
        static void Embossed(float x,float y,float w,float h,string label,float size,Color color,TextAnchor align=TextAnchor.MiddleLeft)
        {
            Text(x,y+Mathf.Max(1.4f,size*.075f),w,h,label,size,Fade(line,color.a),true,align);
            Text(x,y,w,h,label,size,color,true,align);
        }
        static void Paragraph(float x,float y,float w,float h,string label,float size,Color color,TextAnchor align=TextAnchor.UpperLeft) =>
            Paint.Label(x,y,w,h,label,size,color,false,align,true);

        bool Button(float x,float y,float w,float h,string label,bool active=true,bool accent=false,int icon=-1) =>
            Button(x,y,w,h,label,active,accent?yellow:leaf,icon);
        bool Button(float x,float y,float w,float h,string label,bool active,Color color,int icon=-1)
        {
            bool over=active && Paint.Over(x,y,w,h), down=over && Paint.Held;
            var fill=!active?fold:over?Color.Lerp(color,Color.white,.2f):color;
            float radius=Mathf.Min(10,h*.32f), lip=active?4:2, push=down?3:0;
            Paint.Box(x,y+push,w,h-push,active?line:Hex("B99763"),radius);
            Paint.Box(x+2.5f,y+2.5f+push,w-5,h-5-push,Color.Lerp(fill,line,.3f),radius-2);
            Paint.Box(x+2.5f,y+2.5f+push,w-5,h-5-lip,fill,radius-2);
            if(active) Paint.Box(x+7,y+4.5f+push,w-14,2.4f,new Color(1,1,1,.38f),2);
            float size=Mathf.Min(17,h*.46f), mark=icon<0?0:Mathf.Min(h-10,26), gap=mark>0 && label!=""?5:0;
            float room=w-14-mark-gap, wide=Mathf.Min(room,label==""?0:Paint.Width(label,size,true));
            float left=x+(w-wide-mark-gap)/2, top=y+push-lip*.4f;
            if(mark>0) Paint.Symbol(icon,left,top+(h-mark)/2,mark,active?Color.white:new Color(1,1,1,.6f));
            // Green and red carry light text, gold carries dark text.
            bool light=active && color!=yellow;
            float text=left+mark+gap-1;
            if(light) Embossed(text,top,wide+3,h,label,size,Color.white,TextAnchor.MiddleCenter);
            else Text(text,top,wide+3,h,label,size,active?bark:soft,true,TextAnchor.MiddleCenter);
            return active && Paint.Click(x,y,w,h);
        }
        bool Toggle(float x,float y,bool on)
        {
            bool over=Paint.Over(x,y,58,30);
            Paint.Box(x,y,58,30,line,15);
            Paint.Box(x+2.5f,y+2.5f,53,25,on?over?good:leaf:over?soft:Hex("A58A66"),13);
            Paint.Box(x+(on?30:3),y+3,25,24,line,12);
            Paint.Box(x+(on?32:5),y+4.5f,21,20,cream,10);
            return Paint.Click(x,y,58,30);
        }

        // Prompts are written as "E   Odłóż      LPM   Rzuć". Key names become drawn keys.
        static readonly HashSet<string> keyNames=new HashSet<string>
            {"E","Q","P","LPM","PPM","Esc","1","2","3","Tab","Spacja","Shift","WASD"};
        static readonly Dictionary<string,List<string>> prompts=new Dictionary<string,List<string>>();
        static List<string> Pieces(string text)
        {
            if(prompts.TryGetValue(text,out var list)) return list;
            if(prompts.Count>300) prompts.Clear();
            list=new List<string>();
            foreach(string part in text.Split(new[]{"  "},System.StringSplitOptions.RemoveEmptyEntries))
            {
                string piece=part.Trim();
                if(piece=="") continue;
                var names=piece.Split(new[]{" / "},System.StringSplitOptions.None);
                if(System.Array.TrueForAll(names,n=>keyNames.Contains(n))) foreach(string name in names) list.Add("#"+name);
                else list.Add(piece);
            }
            prompts[text]=list;
            return list;
        }
        static bool Mouse(string piece) => piece=="#LPM" || piece=="#PPM";
        static float KeyWidth(string piece,float size) => Mouse(piece)?size*1.5f:
            Mathf.Max(size*1.55f,Paint.Width(piece.Substring(1),size*.86f,true)+size*.8f);
        static float PieceGap(string piece,string next,float size) => piece[0]=='#'?next[0]=='#'?size*.2f:size*.45f:
            piece=="•" || next=="•"?size*.55f:size*1.15f;
        static float PromptWidth(List<string> pieces,float size)
        {
            float sum=0;
            for(int i=0;i<pieces.Count;i++)
            {
                sum+=pieces[i][0]=='#'?KeyWidth(pieces[i],size):Paint.Width(pieces[i],size,true);
                if(i+1<pieces.Count) sum+=PieceGap(pieces[i],pieces[i+1],size);
            }
            return sum;
        }
        static void Prompt(float x,float y,float w,float h,string text,float size,Color color,bool centered=false)
        {
            if(!Paint.Repaint || string.IsNullOrEmpty(text)) return;
            var pieces=Pieces(text);
            float wide=PromptWidth(pieces,size);
            if(wide>w) { size*=Mathf.Max(.6f,w/wide*.985f); wide=PromptWidth(pieces,size); }
            if(centered) x+=(w-wide)/2;
            for(int i=0;i<pieces.Count;i++)
            {
                string piece=pieces[i];
                float span;
                if(piece[0]!='#')
                {
                    span=Paint.Width(piece,size,true);
                    Paint.Label(x,y,span+size,h,piece,size,color,true,TextAnchor.MiddleLeft,false);
                }
                else
                {
                    span=KeyWidth(piece,size);
                    float tall=size*1.6f, top=y+(h-tall)/2;
                    if(Mouse(piece)) Symbol(piece=="#LPM"?Icon.LeftClick:Icon.RightClick,x-size*.22f,top-size*.17f,size*1.94f);
                    else
                    {
                        Paint.Box(x,top,span,tall,line,size*.36f);
                        Paint.Box(x+2,top+2,span-4,tall-4,Hex("C9A56C"),size*.28f);
                        Paint.Box(x+2,top+2,span-4,tall-4-size*.17f,cream,size*.28f);
                        Paint.Label(x,top-size*.06f,span,tall,piece.Substring(1),size*.86f,bark,true,TextAnchor.MiddleCenter,false);
                    }
                }
                x+=span+(i+1<pieces.Count?PieceGap(piece,pieces[i+1],size):0);
            }
        }
    }
}
