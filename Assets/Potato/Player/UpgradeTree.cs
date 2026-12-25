using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Everything that can be bought, as one tree that grows out of the first bed.
    // Drag to move, scroll to come closer, click to buy, hold to keep buying.
    public sealed partial class Ranch
    {
        sealed class Node
        {
            public readonly int key, parent, branch;
            public readonly float x, y;
            public Node(int id,int from,int group,float column,float row) { key=id; parent=from; branch=group; x=column*138; y=row*132; }
        }
        const int Field=0, Mine=1, People=2, Line=3, Sales=4, Air=5, Tastes=6;
        static readonly Color[] branchTints={Hex("63AD3C"),Hex("2E9E92"),Hex("E8912D"),Hex("D8452F"),Hex("DDA21B"),Hex("5B7BD5"),Hex("A6489B")};
        // Large faint words behind the nodes.
        static readonly (string name,float x,float y)[] branchNames={("POLE",.1f,-1.72f),("TY",-1.95f,.02f),("LUDZIE",-2.9f,2.06f),("MASZYNY",4.1f,-.62f),
            ("SPRZEDAŻ",2.5f,1.98f),("DRONY",-4.1f,-.7f),("SMAKI",6.0f,1.8f)};
        // Order matters: a parent stands before its children.
        static readonly Node[] nodes={
            new Node(LandCard,-1,Field,0,0),
            new Node(Farm.Sprinkler,LandCard,Field,0,-1.12f),
            new Node(FirstLevel+Farm.Compost,Farm.Sprinkler,Field,.12f,-2.2f),
            new Node(Farm.Golden,FirstLevel+Farm.Compost,Field,-.98f,-2.2f),
            new Node(Farm.Hives,FirstLevel+Farm.Compost,Field,1.2f,-2.3f),
            new Node(Farm.Bell,Farm.Sprinkler,Field,-1.05f,-1.2f),
            new Node(Farm.Silo,LandCard,Field,1.05f,-1.2f),
            new Node(Farm.Lane,Farm.Silo,Field,2.1f,-1.5f),

            new Node(Farm.Rake,LandCard,Mine,-1.3f,-.12f),
            new Node(Farm.Pail,Farm.Rake,Mine,-2.4f,-.5f),
            new Node(Farm.Boots,Farm.Rake,Mine,-2.4f,.52f),

            new Node(Farm.Drone,Farm.Pail,Air,-3.5f,-.7f),
            new Node(Farm.Guard,Farm.Drone,Air,-4.55f,-1.2f),
            new Node(Farm.Cargo,Farm.Drone,Air,-4.6f,-.16f),

            new Node(Farm.Worker,LandCard,People,-.95f,1.12f),
            new Node(Farm.Tools,Farm.Worker,People,-.5f,2.2f),
            new Node(Farm.Olek,Farm.Worker,People,-1.95f,1.5f),
            new Node(Farm.Franek,Farm.Olek,People,-2.95f,1.42f),
            new Node(Farm.Zosia,Farm.Franek,People,-3.95f,1.5f),
            new Node(Farm.Staszek,Farm.Zosia,People,-4.95f,1.42f),
            new Node(Farm.Bartek,Farm.Olek,People,-1.6f,2.58f),
            new Node(Farm.Kasia,Farm.Bartek,People,-2.65f,2.5f),
            new Node(Farm.Hania,Farm.Kasia,People,-3.7f,2.58f),

            new Node(0,LandCard,Line,1.35f,.06f),
            new Node(1,0,Line,2.4f,-.16f),
            new Node(2,1,Line,3.45f,.06f),
            new Node(3,2,Line,4.5f,-.16f),
            new Node(4,3,Line,5.55f,.06f),
            new Node(5,4,Line,6.6f,-.16f),
            new Node(Farm.Triple,0,Line,3.05f,-1.18f),
            new Node(FirstLevel+Farm.Tuning,1,Line,3.05f,-2.2f),
            new Node(Farm.Width,2,Line,4.05f,-1.18f),
            new Node(Farm.Slices,Farm.Width,Line,4.05f,-2.2f),
            new Node(Farm.Thermostat,3,Line,5.05f,-1.18f),
            new Node(Farm.Intake,FirstLevel+Farm.Tuning,Line,2.05f,-2.52f),
            new Node(Farm.Depot,5,Line,6.15f,-1.18f),

            new Node(Farm.Surplus,LandCard,Sales,.75f,1.12f),
            new Node(Farm.Driver,Farm.Surplus,Sales,1.85f,1.3f),
            new Node(Farm.Courier,Farm.Driver,Sales,2.95f,1.42f),
            new Node(Farm.Kiosk,Farm.Courier,Sales,4.02f,1.36f),
            new Node(Farm.Starch,Farm.Surplus,Sales,.62f,2.24f),
            new Node(FirstLevel+Farm.Brand,Farm.Driver,Sales,1.72f,2.42f),
            new Node(FirstLevel+Farm.Orders,FirstLevel+Farm.Brand,Sales,2.8f,2.52f),
            new Node(FirstLevel+Farm.NightShift,FirstLevel+Farm.Orders,Sales,3.88f,2.46f),

            new Node(FirstFlavor,5,Tastes,6.6f,1.02f),
            new Node(FirstFlavor+1,FirstFlavor,Tastes,5.55f,1.3f),
            new Node(FirstFlavor+2,FirstFlavor+1,Tastes,5.0f,2.32f),
            new Node(FirstFlavor+3,FirstFlavor,Tastes,6.6f,2.2f),
            new Node(FirstFlavor+4,FirstFlavor+3,Tastes,5.85f,2.6f)
        };
        static readonly int[] parentOf=System.Array.ConvertAll(nodes,n => System.Array.FindIndex(nodes,p => p.key==n.parent));

        const float TopBar=66, Disc=43;
        struct Fleck { public float x, y, vx, vy, age, life; public Color color; }
        readonly Fleck[] flecks=new Fleck[90];
        readonly bool[] shown=new bool[nodes.Length];
        readonly float[] born=new float[nodes.Length], bounce=new float[nodes.Length], swell=new float[nodes.Length], shake=new float[nodes.Length];
        float camX, camY, zoom=1, aimX, aimY, aimZoom=1, treeAge, away, holdTime, holdRest;
        int hot=-1, held=-1, nextFleck, boughtRun, cardFor=-1, cardSide;
        bool dragging, boughtAny, stirred;
        Vector2 lastMouse;
        Rect card;

        // Shown: what is on sale, what comes next to it, and every step on the way there.
        void GrowTree(bool fresh)
        {
            for(int i=0;i<nodes.Length;i++)
            {
                int key=nodes[i].key, p=parentOf[i];
                bool was=shown[i] && !fresh, next=p>=0 && RankOf(nodes[p].key)>0;
                // A machine further down the belt or a recipe nobody can use yet would only be noise.
                shown[i]=IsFlavor(key)?f.steps>=Farm.SaltStep-1:IsStation(key)?key<=f.steps+1:Listed(key) || next && !Unlocked(key);
                if(shown[i] && !was) born[i]=fresh?.12f+.05f*Mathf.Sqrt(nodes[i].x*nodes[i].x+nodes[i].y*nodes[i].y)/138:0;
                if(fresh) bounce[i]=swell[i]=shake[i]=0;
            }
            for(int i=nodes.Length-1;i>0;i--) if(shown[i] && parentOf[i]>=0) shown[parentOf[i]]=true;
        }
        void OpenTree()
        {
            treeAge=away=0;
            hot=held=cardFor=-1;
            dragging=boughtAny=stirred=false;
            lastMouse=MouseAt;
            System.Array.Clear(flecks,0,flecks.Length);
            GrowTree(true);
            FitTree();
            camX=aimX; camY=aimY; zoom=aimZoom*.82f;
        }
        // The whole tree in view.
        void FitTree()
        {
            float left=-150, right=150, top=-150, bottom=150;
            for(int i=0;i<nodes.Length;i++)
            {
                if(!shown[i]) continue;
                left=Mathf.Min(left,nodes[i].x-80); right=Mathf.Max(right,nodes[i].x+80);
                top=Mathf.Min(top,nodes[i].y-66); bottom=Mathf.Max(bottom,nodes[i].y+96);
            }
            aimX=(left+right)/2; aimY=(top+bottom)/2;
            aimZoom=Mathf.Clamp(Mathf.Min((Wide-40)/(right-left),(Tall-TopBar-62)/(bottom-top)),.6f,1.3f);
        }
        // The size of the view, also before the first frame has been drawn.
        float Wide => width>0?width:1250;
        float Tall => height>0?height:760;
        Vector2 MouseAt => new Vector2(Input.mousePosition.x/Paint.Scale,Tall-Input.mousePosition.y/Paint.Scale);
        float ScreenX(float x) => Wide/2+(x-camX)*zoom;
        float ScreenY(float y) => (TopBar+Tall-42)/2+(y-camY)*zoom;
        static int NodeOf(int key) => System.Array.FindIndex(nodes,n => n.key==key);
        static int BranchOf(int key) { int i=NodeOf(key); return i<0?Field:nodes[i].branch; }

        void TreeTick(float dt)
        {
            treeAge+=dt;
            var mouse=MouseAt;
            // The mouse rests in the middle when the tree opens. Nothing opens under it until it moves.
            if(!stirred) stirred=(mouse-lastMouse).sqrMagnitude>9 || Input.GetMouseButtonDown(0);
            bool inCard=hot>=0 && card.width>0 && card.Contains(mouse);
            bool overTree=mouse.y>TopBar && !inCard;

            // Which node lies under the mouse. The card stays open while the mouse is on it.
            int over=-1;
            if(overTree && !dragging && stirred)
                for(int i=0;i<nodes.Length;i++)
                {
                    if(!shown[i]) continue;
                    float dx=mouse.x-ScreenX(nodes[i].x), dy=mouse.y-ScreenY(nodes[i].y), reach=(Disc+8)*zoom;
                    if(dx*dx+dy*dy<reach*reach || Mathf.Abs(dx)<48*zoom && dy>0 && dy<76*zoom) over=i;
                }
            if(over>=0) { if(over!=hot) sound.Tick(); hot=over; away=0; }
            else if(!inCard && (away+=dt)>.22f) hot=-1;

            // Buying, once or for as long as the button is held.
            if(Input.GetMouseButtonDown(0) && over>=0) { held=over; holdTime=0; holdRest=.42f; boughtRun=0; Press(over,true); }
            if(!Input.GetMouseButton(0)) Settle();
            else if(held>=0)
            {
                holdTime+=dt;
                holdRest-=dt;
                if(over!=held) Settle();
                else if(holdRest<=0) { holdRest=Mathf.Max(.045f,.16f-.03f*holdTime); if(MaxOf(nodes[held].key)>1) Press(held,false); }
            }

            // Moving about.
            bool grab=Input.GetMouseButton(0) && held<0 || Input.GetMouseButton(1) || Input.GetMouseButton(2);
            if((Input.GetMouseButtonDown(0) && over<0 || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2)) && overTree) { dragging=true; lastMouse=mouse; }
            if(!grab) dragging=false;
            if(dragging)
            {
                camX=aimX=aimX-(mouse.x-lastMouse.x)/zoom;
                camY=aimY=aimY-(mouse.y-lastMouse.y)/zoom;
                lastMouse=mouse;
            }
            float slide=560*dt/zoom;
            aimX+=((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0))*slide;
            aimY+=((Input.GetKey(KeyCode.S)?1:0)-(Input.GetKey(KeyCode.W)?1:0))*slide;
            aimX=Mathf.Clamp(aimX,-720,960); aimY=Mathf.Clamp(aimY,-380,400);
            if(Input.GetKeyDown(KeyCode.Space)) FitTree();
            float wheel=Input.mouseScrollDelta.y;
            if(wheel!=0 && overTree)
            {
                // The point under the mouse stays where it is.
                float next=Mathf.Clamp(aimZoom*Mathf.Pow(1.14f,Mathf.Clamp(wheel,-3,3)),.55f,1.7f);
                float fromX=mouse.x-Wide/2, fromY=mouse.y-(TopBar+Tall-42)/2;
                aimX+=fromX/aimZoom-fromX/next;
                aimY+=fromY/aimZoom-fromY/next;
                aimZoom=next;
            }
            float ease=1-Mathf.Exp(-dt*13);
            zoom=Mathf.Lerp(zoom,aimZoom,ease);
            camX=Mathf.Lerp(camX,aimX,ease);
            camY=Mathf.Lerp(camY,aimY,ease);

            for(int i=0;i<nodes.Length;i++)
            {
                bounce[i]=Mathf.Max(0,bounce[i]-dt*2.6f);
                shake[i]=Mathf.Max(0,shake[i]-dt*3);
                swell[i]=Mathf.MoveTowards(swell[i],i==hot?1:0,dt*8);
                if(shown[i]) born[i]-=dt;
            }
            for(int i=0;i<flecks.Length;i++)
            {
                ref var c=ref flecks[i];
                if(c.life<=0) continue;
                c.age+=dt;
                if(c.age>=c.life) { c.life=0; continue; }
                c.x+=c.vx*dt; c.y+=c.vy*dt;
                c.vy+=520*dt;
            }
        }
        // Writes the farm to the disk once, after the last purchase of a series.
        void Settle()
        {
            held=-1;
            if(!boughtAny) return;
            boughtAny=false;
            Save(false);
        }
        void Press(int i,bool first)
        {
            int key=nodes[i].key;
            if(IsFlavor(key) && f.recipes[key-FirstFlavor])
            {
                if(!first || f.flavor==key-FirstFlavor || !game.ChooseFlavor(key-FirstFlavor)) return;
                bounce[i]=1;
                boughtAny=true;
                sound.Store();
                return;
            }
            if(RankOf(key)>=MaxOf(key)) { if(first) sound.Click(); return; }
            string need=Unlocked(key)?NeedOf(key):"";
            if(need!="" && first) { shake[i]=1; sound.Deny(); Jump(need); return; }
            if(!Unlocked(key) || !CanBuy(key))
            {
                if(first) { shake[i]=1; sound.Deny(); }
                return;
            }
            bool station=IsStation(key), once=station || RankOf(key)==0;
            if(!(station?BuyStation():BuyCard(key))) return;
            boughtRun++;
            Celebrate(i,once);
            RefreshFarm();
            if(MaxOf(key)<=RankOf(key) || once) sound.Fanfare();
            else sound.Coin(boughtRun);
            boughtAny=true;
            GrowTree(false);
        }
        void RefreshFarm()
        {
            yard.Refresh(eye,0);
            yard.UpdateCellar(false);
            UpdateEquipment(0);
            RefreshTips();
            goalNow=game.Advice();
        }
        void Celebrate(int i,bool big)
        {
            bounce[i]=1;
            var tint=branchTints[nodes[i].branch];
            for(int n=0;n<(big?26:10);n++)
            {
                float a=n*2.39996f+treeAge*7, speed=(big?300:210)*(.55f+.45f*((n*7)%10)/10f);
                flecks[nextFleck]=new Fleck {x=nodes[i].x+Mathf.Cos(a)*Disc*.8f,y=nodes[i].y+Mathf.Sin(a)*Disc*.8f,vx=Mathf.Cos(a)*speed,vy=Mathf.Sin(a)*speed-150,
                    life=big?.9f:.6f,color=n%3==0?yellow:n%3==1?cream:Color.Lerp(tint,Color.white,.25f)};
                nextFleck=(nextFleck+1)%flecks.Length;
            }
        }
        // Takes the view to the thing that has to be bought first.
        void Jump(string need)
        {
            for(int i=0;i<nodes.Length;i++)
            {
                int key=nodes[i].key;
                if(!shown[i] || TitleOf(key)!=need && !(key<Farm.Machines && rules.recipes[key].station==need) && !(key==Farm.Worker && need=="Rolnik")) continue;
                aimX=Mathf.Lerp(aimX,nodes[i].x,.7f);
                aimY=Mathf.Lerp(aimY,nodes[i].y,.7f);
                bounce[i]=1;
                return;
            }
        }

        void TreeGui()
        {
            if(Paint.Repaint)
            {
                // Dots on the board move with it, so the eye follows the drag.
                float step=69*zoom, shiftX=Mathf.Repeat(ScreenX(0),step), shiftY=Mathf.Repeat(ScreenY(0),step), dot=Mathf.Max(3,3.4f*zoom);
                for(float x=shiftX;x<width;x+=step) for(float y=shiftY;y<height;y+=step) if(y>TopBar) Paint.Box(x-dot/2,y-dot/2,dot,dot,new Color(1,.9f,.7f,.07f),dot);
                foreach(var name in branchNames) BranchName(name.name,name.x*138,name.y*132,System.Array.IndexOf(branchNames,name));
                for(int i=1;i<nodes.Length;i++) if(shown[i]) Branch(i);
                for(int i=0;i<nodes.Length;i++) if(shown[i] && i!=hot) DrawNode(i);
                if(hot>=0) DrawNode(hot);
                foreach(var c in flecks)
                {
                    if(c.life<=0) continue;
                    float size=11*zoom*(1-c.age/c.life);
                    Paint.Box(ScreenX(c.x)-size/2,ScreenY(c.y)-size/2,size,size,c.color,3*zoom);
                }
            }
            if(hot>=0) TreeCard(hot);
            else card=default;
        }
        void BranchName(string label,float x,float y,int branch)
        {
            int n=0;
            for(int i=1;i<nodes.Length;i++) if(shown[i] && nodes[i].branch==branch) n++;
            if(n<3) return;
            float size=Mathf.Round(66*zoom);
            Text(ScreenX(x)-300,ScreenY(y)-size,600,2*size,label,size,Fade(Color.Lerp(branchTints[branch],Color.white,.2f),.17f*Mathf.Clamp01(treeAge*2)),true,TextAnchor.MiddleCenter);
        }
        float Grown(int i)
        {
            float t=-born[i]*4.2f;
            // Jumps out a little too far and settles.
            return t<=0?0:t>=1?1:1+Mathf.Sin(t*Mathf.PI)*.28f*(1-t)-Mathf.Pow(1-t,3);
        }
        void Branch(int i)
        {
            int p=parentOf[i];
            if(p<0) return;
            float grown=Mathf.Clamp01(Grown(i));
            if(grown<=0) return;
            float x0=ScreenX(nodes[p].x), y0=ScreenY(nodes[p].y), x1=Mathf.Lerp(x0,ScreenX(nodes[i].x),grown), y1=Mathf.Lerp(y0,ScreenY(nodes[i].y),grown);
            bool owned=RankOf(nodes[i].key)>0;
            var tint=branchTints[nodes[i].branch];
            Paint.Line(x0,y0,x1,y1,15*zoom,Hex("1D120B"));
            Paint.Line(x0,y0,x1,y1,7.5f*zoom,owned?tint:Color.Lerp(tint,Hex("4B3A2D"),.72f));
            if(!owned || paused) return;
            // Something runs along every branch that already works.
            for(int n=0;n<2;n++)
            {
                float t=Mathf.Repeat(treeAge*.32f+n*.5f+i*.37f,1), size=6*zoom;
                Paint.Box(Mathf.Lerp(x0,x1,t)-size/2,Mathf.Lerp(y0,y1,t)-size/2,size,size,Color.Lerp(tint,Color.white,.6f),size);
            }
        }
        void DrawNode(int i)
        {
            float grown=Grown(i);
            if(grown<=.02f) return;
            var node=nodes[i];
            int key=node.key, rank=RankOf(key), max=MaxOf(key);
            bool open=Unlocked(key), flavor=IsFlavor(key), station=IsStation(key), full=rank>=max;
            bool locked=!open || NeedOf(key)!="", buy=open && CanBuy(key), root=key==LandCard, making=flavor && f.recipes[key-FirstFlavor] && f.flavor==key-FirstFlavor;
            float pop=1+.1f*swell[i]+.3f*bounce[i]*bounce[i]*Mathf.Abs(Mathf.Sin(bounce[i]*8));
            float r=(root?55:Disc)*zoom*grown*pop, x=ScreenX(node.x)+(shake[i]>0?Mathf.Sin(shake[i]*40)*9*shake[i]*zoom:0), y=ScreenY(node.y);
            if(x<-r-70 || x>width+r+70 || y<-r || y>height+r+60) return;
            var tint=branchTints[node.branch];

            if(buy)
            {
                float beat=(9+3*Mathf.Sin(treeAge*4+i))*zoom;
                Paint.Box(x-r-beat,y-r-beat,2*(r+beat),2*(r+beat),new Color(.72f,1,.38f,.26f),r+beat);
            }
            if(bounce[i]>0)
            {
                float wave=r+(1-bounce[i])*62*zoom;
                Paint.Ring(x-wave,y-wave,wave*2,1,Fade(yellow,bounce[i]));
            }
            Paint.Box(x-r-3*zoom,y-r+2*zoom,2*r+6*zoom,2*r+7*zoom,new Color(0,0,0,.35f),r+4*zoom);
            Paint.Box(x-r-3*zoom,y-r-3*zoom,2*r+6*zoom,2*r+6*zoom,i==hot?cream:Hex("1D120B"),r+3*zoom);
            Paint.Box(x-r,y-r,2*r,2*r,locked?Hex("4B3A2D"):Color.Lerp(tint,Hex("2A1A10"),buy || rank>0?.12f:.45f),r);
            float inner=r-9*zoom*grown;
            Paint.Box(x-inner,y-inner,2*inner,2*inner,locked?Hex("6A5646"):buy || rank>0?cream:Hex("CDBB9A"),inner);
            // How many of the levels the player has.
            if(rank>0 && max>1) Paint.Ring(x-r,y-r,2*r,Mathf.Max(.04f,(float)rank/max),full?Hex("FFE48A"):yellow);
            else if(full) Paint.Ring(x-r,y-r,2*r,1,Hex("FFE48A"));
            float art=inner*1.62f;
            Paint.Symbol(key,x-art/2,y-art/2,art,new Color(1,1,1,locked?.42f:buy || rank>0?1:.72f));

            if(grown<.9f) return;
            float mark=30*zoom, under=y+r+5*zoom;
            if(!open) { Symbol((int)Icon.Lock,x-mark*.62f,y-mark*.62f,mark*1.24f); }
            else if(full && !flavor) Badge(x+r*.72f,y-r*.72f,(int)Icon.Check,Hex("4E9A2B"));
            else if(flavor && f.Trend==key-FirstFlavor && key>FirstFlavor) Badge(x+r*.72f,y-r*.72f,(int)Icon.Star,brick);
            string name=station?rules.recipes[key].station:TitleOf(key);
            float size=Mathf.Max(11,Mathf.Round(15.5f*zoom)), wide=138*zoom;
            Embossed(x-wide/2,under-1,wide,20*zoom,name,size,open?cream:muted,TextAnchor.MiddleCenter);
            float pill=under+21*zoom, tall=25*zoom;
            string price=!open?"rozdział "+(unlocks[key]+1):making?"w produkcji":full?flavor?"kliknij i rób":"max":NeedOf(key)!=""?"później":Zl(CostOf(key));
            float text=Mathf.Max(11,Mathf.Round(16*zoom)), room=Mathf.Clamp(Paint.Width(price,text,true)+20*zoom,64*zoom,wide+8*zoom);
            if(full && !flavor) { Text(x-wide/2,pill-2*zoom,wide,tall,max>1?rank+" / "+max:"kupione",text-1,Hex("FFE48A"),true,TextAnchor.MiddleCenter); }
            else
            {
                Paint.Box(x-room/2-2,pill-2,room+4,tall+4,Hex("1D120B"),tall);
                Paint.Box(x-room/2,pill,room,tall,making?Hex("A6489B"):buy?Hex("4E9A2B"):Hex("3B2A1E"),tall);
                // The pill of something too expensive fills up like a piggy bank.
                if(!buy && !locked && !full) { float part=Mathf.Clamp01((float)f.cash/CostOf(key))*room; if(part>tall) Paint.Box(x-room/2,pill,part,tall,Hex("7A5A22"),tall); }
                Text(x-room/2,pill,room,tall-1,price,text,buy || making?Color.white:locked?muted:yellow,true,TextAnchor.MiddleCenter);
            }
            string ribbon=game.Bottleneck()==key && key<Farm.Machines && !station?"TU ZATOR":rank==0 && buy && !flavor?station?"MASZYNA":"NOWE":"";
            if(ribbon!="") Ribbon(x,y-r-2*zoom,ribbon,ribbon=="TU ZATOR"?brick:Hex("3E8F2A"));
            if(!IsGoal(key)) return;
            float hop=Mathf.Abs(Mathf.Sin(treeAge*3.4f))*9*zoom, flag=40*zoom;
            Symbol((int)Icon.Goal,x-flag/2,y-r-flag-hop-(ribbon!=""?14*zoom:0),flag);
            float around=r+(6+3*Mathf.Sin(treeAge*5))*zoom;
            Paint.Ring(x-around,y-around,2*around,1,brick);
        }
        void Badge(float x,float y,int icon,Color color)
        {
            float size=26*zoom;
            Paint.Box(x-size/2-2,y-size/2-2,size+4,size+4,Hex("1D120B"),size);
            Paint.Box(x-size/2,y-size/2,size,size,color,size);
            Symbol(icon,x-size*.36f,y-size*.36f,size*.72f);
        }
        void Ribbon(float x,float y,string label,Color color)
        {
            float size=Mathf.Max(9.5f,Mathf.Round(11.5f*zoom)), wide=Paint.Width(label,size,true)+16*zoom, tall=20*zoom;
            Paint.Box(x-wide/2-2,y-tall/2-2,wide+4,tall+4,Hex("1D120B"),7*zoom);
            Paint.Box(x-wide/2,y-tall/2,wide,tall,color,5*zoom);
            Text(x-wide/2,y-tall/2,wide,tall-1,label,size,Color.white,true,TextAnchor.MiddleCenter);
        }
    }
}
