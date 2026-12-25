using UnityEngine;

namespace Potato
{
    // Cells of Resources/Ui/Icons.png. Equipment ids come first, one cell each.
    enum Icon
    {
        Level=Potato.Farm.EquipmentCount, Flavor=Level+Potato.Farm.LevelCount,
        Coin=Flavor+Potato.Farm.FlavorCount, Sun, Moon, Bucket, Raw, Washed, Peeled, Sliced, Fried, Salted, Packed, Golden,
        Lock, Check, Goal, Crate, Clock, LeftClick, RightClick, Gear, Star, Switch, Warning,
        Shop, Chart, Cross, Next, Rise, Order, Save, Farm, Beetle, Peels, Pause, Key, Book, Medal, Unknown, Keepsake, Count=Keepsake+12
    }
    enum Art { Icons, Shop, Menu, Logo, Letter }

    // The only place that talks to IMGUI. Positions are in interface units, 1250 × 760 or more.
    // They are scaled here instead of through GUI.matrix, so text stays sharp at every resolution.
    static class Paint
    {
        const int Columns=10, Rows=14;
        static readonly Texture2D[] art=new Texture2D[5];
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
        static GUIStyle Style(float size,bool heavy)
        {
            var style=heavy?bold:regular;
            style.fontSize=Mathf.Max(1,Mathf.RoundToInt(size*Scale));
            return style;
        }
        public static float Width(string text,float size,bool heavy)
        {
            content.text=text;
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
            style.alignment=align;
            style.normal.textColor=color;
            GUI.Label(Pixels(x,y,w,h),text,style);
        }
        // Handwriting that wraps. Returns the height it takes.
        public static float Written(float x,float y,float w,string text,float size,Color color)
        {
            hand.fontSize=Mathf.Max(1,Mathf.RoundToInt(size*Scale));
            hand.normal.textColor=color;
            content.text=text;
            float tall=hand.CalcHeight(content,w*Scale)/Scale;
            if(Repaint && color.a>0) GUI.Label(Pixels(x,y,w,tall),text,hand);
            return tall;
        }
        public static bool Over(float x,float y,float w,float h) =>
            Cursor.visible && Pixels(x,y,w,h).Contains(Event.current.mousePosition);
        public static bool Held => Input.GetMouseButton(0);
        public static bool Click(float x,float y,float w,float h) =>
            GUI.Button(Pixels(x,y,w,h),GUIContent.none,GUIStyle.none);
    }
}
