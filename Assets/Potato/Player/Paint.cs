using UnityEngine;
using static Potato.Words;

namespace Potato
{
    // Cells of Resources/Ui/Icons.png. Equipment ids come first, one cell each.
    enum Icon
    {
        Level=Potato.Farm.EquipmentCount, Flavor=Level+Potato.Farm.LevelCount,
        Coin=Flavor+Potato.Farm.FlavorCount, Sun, Moon, Bucket, Raw, Washed, Peeled, Sliced, Fried, Salted, Packed, Golden,
        Lock, Check, Goal, Crate, Clock, LeftClick, RightClick, Gear, Star, Switch, Warning,
        Shop, Chart, Cross, Next, Rise, Order, Save, Farm, Beetle, Peels, Pause, Key, Book, Medal, Unknown, Keepsake, Runner=Keepsake+12, Giant, Mole, Rush, Flame, Hands, Pail, Cart, Count
    }
    enum Art { Icons, Shop, Menu, Logo, Letter, Rings }

    // The only place that talks to IMGUI. Positions are in interface units, 1250 × 760 or more.
    // They are scaled here instead of through GUI.matrix, so text stays sharp at every resolution.
    static class Paint
    {
        const int Columns=10, Rows=15, RingSteps=24;
        static readonly Texture2D[] art=new Texture2D[6];
        static readonly GUIContent content=new GUIContent();
        static GUIStyle regular,bold,hand;
        static Texture2D shade;
        public static float Scale=1;
        public static bool Repaint => Event.current.type==EventType.Repaint;

        public static void Begin(float scale)
        {
            Scale=scale;
            if(regular!=null && art[0]) return;
            for(int i=0;i<art.Length;i++) art[i]=Resources.Load<Texture2D>("Ui/"+(Art)i);
            regular=new GUIStyle {font=Resources.Load<Font>("Ui/Baloo2-Regular"),richText=false};
            bold=new GUIStyle {font=Resources.Load<Font>("Ui/Baloo2-Bold"),richText=false};
            hand=new GUIStyle {font=Resources.Load<Font>("Ui/Caveat"),richText=false,wordWrap=true};
        }
        static Rect Pixels(float x,float y,float w,float h) => new Rect(x*Scale,y*Scale,w*Scale,h*Scale);

        public static void Box(float x,float y,float w,float h,Color color,float radius,float border=0)
        {
            if(w<=0 || h<=0 || !Repaint) return;
            GUI.DrawTexture(Pixels(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,
                border*Scale,Mathf.Min(radius,Mathf.Min(w,h)*.5f)*Scale);
        }
        // A smooth shadow that fades out towards the right edge.
        public static void Shade(float x,float y,float w,float h,Color color)
        {
            if(!Repaint) return;
            if(!shade)
            {
                shade=new Texture2D(256,1,TextureFormat.RGBA32,false) {wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
                for(int i=0;i<256;i++) shade.SetPixel(i,0,new Color(1,1,1,1-Mathf.Pow(.3f,1-i/255f)));
                shade.Apply(false,true);
            }
            var before=GUI.color;
            GUI.color=color;
            GUI.DrawTexture(Pixels(x,y,w,h),shade);
            GUI.color=before;
        }
        public static void Picture(Art name,float x,float y,float w,float h)
        {
            if(Repaint && art[(int)name]) GUI.DrawTexture(Pixels(x,y,w,h),art[(int)name]);
        }
        public static void Symbol(int id,float x,float y,float size,Color tint)
        {
            if(!Repaint || id<0 || id>=(int)Icon.Count || !art[0]) return;
            var before=GUI.color;
            GUI.color=tint;
            GUI.DrawTextureWithTexCoords(Pixels(x,y,size,size),art[0],
                new Rect((id%Columns)/(float)Columns,1-(id/Columns+1)/(float)Rows,1f/Columns,1f/Rows));
            GUI.color=before;
        }
        // Part of a circle, from the top clockwise. The picture has 25 of them, from empty to full.
        public static void Ring(float x,float y,float size,float part,Color tint)
        {
            if(!Repaint || !art[(int)Art.Rings]) return;
            int i=part<=0?0:part>=1?RingSteps:Mathf.Clamp(Mathf.RoundToInt(part*RingSteps),1,RingSteps-1);
            if(i==0) return;
            var before=GUI.color;
            GUI.color=tint;
            GUI.DrawTextureWithTexCoords(Pixels(x,y,size,size),art[(int)Art.Rings],new Rect(i%5*.2f,1-(i/5+1)*.2f,.2f,.2f));
            GUI.color=before;
        }
        // A straight line at any angle.
        public static void Line(float x0,float y0,float x1,float y1,float w,Color color)
        {
            if(!Repaint) return;
            float dx=(x1-x0)*Scale, dy=(y1-y0)*Scale, length=Mathf.Sqrt(dx*dx+dy*dy);
            if(length<1) return;
            var before=GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(dy,dx)*Mathf.Rad2Deg,new Vector2(x0*Scale,y0*Scale));
            GUI.DrawTexture(new Rect(x0*Scale,(y0-w/2)*Scale,length,w*Scale),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,0);
            GUI.matrix=before;
        }
        static GUIStyle Style(float size,bool heavy)
        {
            var style=heavy?bold:regular;
            style.fontSize=Mathf.Max(1,Mathf.RoundToInt(size*Scale));
            return style;
        }
        public static float Width(string text,float size,bool heavy)
        {
            content.text=L(text);
            var style=Style(size,heavy);
            style.wordWrap=false;
            return style.CalcSize(content).x/Scale;
        }
        public static void Label(float x,float y,float w,float h,string text,float size,Color color,bool heavy,
            TextAnchor align,bool wrap)
        {
            if(!Repaint) return;
            var style=Style(size,heavy);
            style.wordWrap=wrap;
            // One line is never cut in the middle of a letter.
            style.clipping=wrap?TextClipping.Clip:TextClipping.Overflow;
            style.alignment=align;
            style.normal.textColor=color;
            GUI.Label(Pixels(x,y,w,h),L(text),style);
        }
        // Handwriting that wraps. Returns the height it takes.
        public static float Written(float x,float y,float w,string text,float size,Color color)
        {
            text=L(text);
            hand.fontSize=Mathf.Max(1,Mathf.RoundToInt(size*Scale));
            hand.normal.textColor=color;
            content.text=text;
            float tall=hand.CalcHeight(content,w*Scale)/Scale;
            if(Repaint && color.a>0) GUI.Label(Pixels(x,y,w,tall),text,hand);
            return tall;
        }
        public static bool Over(float x,float y,float w,float h) =>
            Cursor.visible && Pixels(x,y,w,h).Contains(Event.current.mousePosition);
        public static float MouseX => Event.current.mousePosition.x/Scale;
        public static bool Held => Input.GetMouseButton(0);
        public static bool Click(float x,float y,float w,float h) =>
            GUI.Button(Pixels(x,y,w,h),GUIContent.none,GUIStyle.none);
    }
}
