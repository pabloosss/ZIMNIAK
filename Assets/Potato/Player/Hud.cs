using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Ranch
    {
        readonly Color ink=Hex("162E2C"), cream=Hex("FFF3CD"), yellow=Hex("FFBD39"),
            muted=Hex("A8C6BA"), green=Hex("286858"), dark=Hex("0B211EED");
        GUIStyle style;
        float width,height;
        static void Fill(float x,float y,float w,float h,Color color)
        {
            // Thin strips are progress bars. Round their ends to match the panels.
            Shape(x,y,w,h,color,0,Mathf.Min(w,h)<=12 && Mathf.Max(w,h)<2000?Mathf.Min(w,h)*.5f:0);
        }
        static void Shape(float x,float y,float w,float h,Color color,float border,float radius)
        {
            if(w<=0 || h<=0) return;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,border,radius);
        }
        static readonly Color shade=new Color(0,0,0,.22f), rim=new Color(1,.95f,.8f,.09f);
        static void Card(float x,float y,float w,float h,Color color)
        {
            float radius=Mathf.Min(12,h*.3f);
            if(h>60) Shape(x+1,y+4,w,h,shade,0,radius);
            Shape(x,y,w,h,color,0,radius);
            if(h>28) Shape(x,y,w,h,rim,1,radius);
        }
        static void Stripe(float x,float y,float w,float h,Color color) => Shape(x+7,y+11,4,h-22,color,0,2);
        static readonly System.Globalization.NumberFormatInfo digits=new System.Globalization.NumberFormatInfo
            {NumberGroupSeparator=" ",NumberDecimalSeparator=","};
        static string Number(double n) => System.Math.Abs(n)>=1e7?(n/1e6).ToString("#,0.0",digits)+" mln":n.ToString("#,0",digits);
        static string Zl(double n) => Number(n)+" zł";

        // The balance counts up to its new value, and each change pops up beside it.
        float shownCash=-1, cashPop;
        int lastCash, cashChange;
        void WatchCash(float dt)
        {
            if(shownCash<0) { shownCash=lastCash=f.cash; cashPop=0; }
            if(f.cash!=lastCash)
            {
                int change=f.cash-lastCash;
                cashChange=cashPop>0 && change>0==cashChange>0?cashChange+change:change;
                cashPop=1.8f;
                lastCash=f.cash;
            }
            cashPop=Mathf.Max(0,cashPop-dt);
            shownCash=Mathf.MoveTowards(shownCash,f.cash,Mathf.Max(20,Mathf.Abs(f.cash-shownCash)*7)*dt);
        }
        void Text(float x,float y,float w,float h,string label,int size,Color color,bool bold=false,
            TextAnchor align=TextAnchor.MiddleLeft)
        {
            style.fontSize=size;
            style.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            style.normal.textColor=color;
            style.alignment=align;
            GUI.Label(new Rect(x,y,w,h),label,style);
        }
        bool Button(float x,float y,float w,float h,string label,bool active=true,bool accent=false)
        {
            Rect area=new Rect(x,y,w,h);
            var col=!active?ink:accent?yellow:green;
            if(active && area.Contains(Event.current.mousePosition)) col=Color.Lerp(col,Color.white,.18f);
            Shape(x,y,w,h,col,0,Mathf.Min(8,h*.3f));
            Text(x,y,w,h,label,label.Length*8.6f>w?13:15,!active?muted:accent?ink:cream,true,TextAnchor.MiddleCenter);
            return active && GUI.Button(area,GUIContent.none,GUIStyle.none);
        }
        void OnGUI()
        {
            if(!scene || !eye) return;
            if(style==null) style=new GUIStyle(GUI.skin.label) {wordWrap=false,clipping=TextClipping.Clip};
            float scale=Mathf.Min(Screen.width/1250f,Screen.height/760f);
            width=Screen.width/scale; height=Screen.height/scale;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            if(panel==Panel.Play)
            {
                if(Event.current.type==EventType.Repaint) Overlay();
            }
            else
            {
                Fill(0,0,width,height,new Color(.025f,.075f,.065f,.74f));
                if(panel==Panel.Store) Store();
                else PauseMenu();
            }
            if(noticeLeft>0)
            {
                // Below the shop window, so a message never covers its header.
                float top=panel==Panel.Store?height-47:18, wide=Mathf.Max(540,notice.Length*9.2f);
                Card(width/2-wide/2,top,wide,42,ink);
                Text(width/2-wide/2+5,top,wide-10,42,notice,16,cream,true,TextAnchor.MiddleCenter);
            }
            GUI.matrix=Matrix4x4.identity;
        }
        (Target focus,string title) Guide()
        {
            if(!f.carrying) return (yard.bucket,f.grip.Present?"Włóż do wiadra":"Podnieś wiadro");
            if(f.grip.Present) return (null,"Ziemniak w dłoni");
            if(aim && aim.kind==Kind.Cellar && !f.hand.Empty && game.PreviewDeposit()>0)
                return (aim,"Rozładuj wiadro   × "+game.PreviewDeposit());
            if(f.hand.Empty && !f.owns[3] && !f.slots[3].batch.Empty) return (yard.stations[3],f.basketRaised?"Odbierz złociste chipsy":"Pilnuj czasu smażenia");
            if(f.hand.Empty || f.hand.stage<=Stage.Peeled && f.hand.count<Farm.Capacity)
            {
                var potato=yard.Closest(body.transform.position);
                if(potato && (!f.Active(Farm.Drone) || aim && aim.kind==Kind.Potato || f.loose.Count>=16 || !f.hand.Empty)
                    && (f.hand.Empty || (potato.transform.position-body.transform.position).sqrMagnitude<9))
                    return (potato,"Zbierz ziemniaki   "+f.hand.count+" / "+Farm.Capacity);
            }
            if(!f.hand.Empty)
            {
                int i=(int)f.hand.stage;
                if(i==6) return (yard.sale,"Sprzedaj paczki w skupie");
                if(!f.slots[i].batch.Empty || game.Reserved(i))
                {
                    if(game.PreviewDeposit()>0) return (yard.cellarDoors[i],"Odłóż do magazynu przy polu");
                    int bin=game.DepositDestination(0);
                    return bin<0?(yard.stations[i],"Magazyn zajęty"):(yard.bins[bin],"Odłóż do "+Handling.BinName(bin));
                }
                return (yard.stations[i],(i+1)+" / 6    "+rules.recipes[i].station);
            }
            for(int i=5;i>=0;i--)
            {
                if(!f.slots[i].Ready(i) || f.slots[i].belt>0) continue;
                if(i<5 && f.owns[i+1]) continue;
                if(game.robotStation==i+1) continue;
                if(i==5 && f.autoPack)
                {
                    if(!game.PackBlocked) continue;
                    if(!f.autoCourier && game.DispatchQuote(out int queued)>0)
                        return (yard.sale,"Wyślij paczki   × "+queued);
                    if(f.autoCourier && f.courierTimer>0)
                        return (null,DeviceLabel(Farm.Courier));
                    return (yard.bins[0],"Zwolnij miejsce na regale");
                }
                return (yard.stations[i],"Odbierz  •  "+rules.recipes[i].station);
            }
            int stored=-1;
            for(int i=0;i<Farm.StockCount;i++)
            {
                Batch b=f.Stock(i);
                if(b.Empty || ((f.autoCourier || f.Active(Farm.Kiosk)) && b.stage==Stage.Packed)) continue;
                if(f.Active(Farm.ShelfLoader) && b.stage!=Stage.Packed && f.owns[(int)b.stage]) continue;
                if(stored<0 || b.stage>f.Stock(stored).stage) stored=i;
            }
            if(game.DispatchQuote(out int ready)>0 && !f.autoCourier && !f.Active(Farm.Kiosk)) return (yard.sale,"Wyślij paczki   × "+ready);
            for(int lane=1;lane>=0;lane--)
                if(!f.Cellar(lane).Empty && !(f.autoIntake && f.owns[lane]) && f.slots[lane].batch.Empty)
                    return (yard.cellarDoors[lane],"Odbierz z magazynu   × "+game.PreviewWithdrawal(lane));
            if(stored>=0) return (yard.bins[stored],"Odbierz partię z "+Handling.BinName(stored));
            if(f.autoIntake && game.PreviewWithdrawal(0)>0 && !f.owns[0])
                return (yard.cellarDoors[0],"Przenieś surowe do zlewu");
            if(f.sold>0 && !f.owns[6] && !f.owns[0] && f.cash>=rules.machines[6].cost &&
                System.Array.TrueForAll(f.plots,plot=>plot.soil==Soil.Grass))
                return (yard.shop,"Stać Cię na zraszacze");
            if(f.Active(Farm.Digger) && f.Active(Farm.Drone) && f.autoPlant && f.owns[Farm.Sprinkler] &&
                !System.Array.Exists(f.manualField,on=>on) && f.autoIntake && f.autoPack && (f.autoCourier || f.Active(Farm.Kiosk)) &&
                System.Array.IndexOf(f.owns,false,0,6)<0 && f.CellarCount<f.CellarLimit && game.PlanterReady)
                return (null,"Linia działa   •   Tab   Szczegóły");
            int best=0;
            for(int i=1;i<f.Area;i++)
                if(f.plots[i].soil>f.plots[best].soil ||
                   f.plots[i].soil==Soil.Wet && f.plots[best].soil==Soil.Wet &&
                   f.plots[i].growth>f.plots[best].growth) best=i;
            var p=f.plots[best];
            if(p.soil<=Soil.Dug && f.cash<f.SeedPrice) return (yard.sale,"Zlecenie ratunkowe w skupie");
            string label=p.soil==Soil.Grass?"Przekop grządkę":p.soil==Soil.Dug?"Posadź ziemniaki":
                p.soil==Soil.Planted?"Podlej pole":p.soil==Soil.Ripe?"Wykop ziemniaki":
                "Do zbioru   "+Mathf.CeilToInt((1-p.growth)*f.GrowthFor(best))+" s";
            return (yard.beds[best],label);
        }
        void Overlay()
        {
            if(panFocus)
            {
                if(!scoop) FryHud(width/2,height-137);
                return;
            }
            if(atBench) { WorkHud(); return; }
            float cx=width/2,cy=height/2;
            var guide=Guide();
            Vector3 destination=guide.focus?guide.focus.transform.position:body.transform.position;
            Vector3 screen=eye.WorldToViewportPoint(destination);
            float distance=Vector3.Distance(body.transform.position,destination);
            Card(24,22,336,76,dark);
            Stripe(24,22,5,76,yellow);
            Text(44,30,290,20,"POTATO  EMPIRE      /      CEL",12,yellow,true);
            Text(44,51,310,36,guide.title,20,cream,true);
            if(aim!=guide.focus && distance>1.3f)
            {
                bool behind=screen.z<0;
                float px=behind?(Vector3.Dot(destination-body.transform.position,body.transform.right)<0?61:width-61):
                    Mathf.Clamp(screen.x*width,61,width-61);
                float py=behind?cy:Mathf.Clamp((1-screen.y)*height,136,height-143);
                if(Mathf.Abs(px-cx)<72 && Mathf.Abs(py-cy)<100) py=cy-84;
                Fill(px-33,py-15,66,29,yellow);
                Text(px-33,py-15,66,29,(px<=61?"< ":"")+Mathf.RoundToInt(distance)+" m"+(px>=width-61?" >":""),14,ink,true,TextAnchor.MiddleCenter);
                Stripe(px-2,py+14,4,8,yellow);
            }
            if(Input.GetKey(KeyCode.Tab)) LineMonitor();
            Card(width-266,22,242,76,dark);
            int minutes=(420+(int)(f.time*1440/Farm.Day))%1440;
            Text(width-248,29,206,23,$"DZIEŃ {f.day}       {minutes/60:00}:{minutes%60:00}",14,muted,true);
            Text(width-248,48,212,42,Zl(Mathf.Abs(shownCash-f.cash)<1?f.cash:Mathf.Round(shownCash)),28,yellow,true);
            if(cashPop>0 && cashChange!=0)
            {
                bool gain=cashChange>0;
                var tint=gain?Models.Hex("8BE079"):Models.Hex("FF9C7A");
                tint.a=Mathf.Clamp01(cashPop*1.6f);
                Text(width-252,100+8*Mathf.Clamp01((1.8f-cashPop)*5),222,28,(gain?"+":"−")+Zl(Mathf.Abs(cashChange)),20,tint,true,TextAnchor.MiddleRight);
            }
            Card(24,height-96,319,72,dark);
            string hand=!f.carrying?"Wiadro na ziemi   "+f.hand.count+" / "+Farm.Capacity:f.hand.Empty?"Wiadro   0 / "+Farm.Capacity:
                rules.products[(int)f.hand.stage].label+"   "+f.hand.count+" / "+Farm.Capacity;
            Text(41,height-91,288,33,hand,19,cream,true);
            string detail=!f.carrying?"E   Podnieś wiadro":f.hand.Empty?"PPM   Odłóż wiadro":
                f.hand.done>0?"Wykonano   "+f.hand.done+" / "+f.hand.count:
                "Jakość   "+f.hand.quality+" / 100"+(f.hand.stage<=Stage.Peeled?"      Q   Wyjmij sztukę":"");
            Text(41,height-60,296,25,detail,14,muted);
            Card(24,height-139,319,38,dark);
            Text(41,height-138,285,32,"Magazyn przy polu   "+f.CellarCount+" / "+f.CellarLimit,16,
                f.CellarCount==f.CellarLimit?yellow:muted,true);
            Fill(24,height-104,319f*f.CellarCount/f.CellarLimit,3,yellow);
            PickFeedback();
            Card(width-311,height-96,287,72,dark);
            int size=Farm.OrderSize(f.order);
            Text(width-294,height-88,262,24,"Zamówienie "+(f.order+1)+"   •   nagroda "+Zl(f.OrderReward(f.order)),15,cream,true);
            Fill(width-293,height-49,184,6,green);
            Fill(width-293,height-49,184f*f.orderDone/size,6,yellow);
            Text(width-100,height-60,66,25,f.orderDone+" / "+size,14,cream,true);
            if(f.owns[Farm.Courier])
            {
                Card(width-311,height-139,287,38,dark);
                Text(width-294,height-137,265,30,"Kurier   •   "+DeviceLabel(Farm.Courier),15,muted,true);
            }
            var action=Describe(aim);
            Card(cx-4,cy-4,8,8,ink);
            Stripe(cx-2.5f,cy-2.5f,5,5,action.duration>0?yellow:cream);
            if(f.grip.Present && AimedThrow) AimArc();
            if(aim && aim.kind==Kind.Cellar) CellarHud(cx,cy);
            else if(aim && aim.kind==Kind.Stock) StockHud(cx,cy);
            else if(f.grip.Present || aim && aim.kind==Kind.Potato) GripHud(cx,cy);
            else if(aim && aim.kind==Kind.Plot) FieldHud(cx,cy);
            else if(aim && aim.kind==Kind.Bucket && bucketPick>0)
            {
                Card(cx-189,cy+54,378,46,dark);
                Text(cx-188,cy+54,376,46,action.label,17,yellow,true,TextAnchor.MiddleCenter);
            }
            else if(aim)
            {
                float y=cy+52;
                Card(cx-216,y,432,47,dark);
                if(action.duration>0)
                {
                    Fill(cx-205,y+8,78,31,yellow);
                    Text(cx-205,y+8,78,31,"E / LPM",14,ink,true,TextAnchor.MiddleCenter);
                }
                Text(cx+(action.duration>0?-115:-203),y,action.duration>0?323:406,47,action.label,16,cream,true,
                    action.duration>0?TextAnchor.MiddleLeft:TextAnchor.MiddleCenter);
                if(progress>0) Fill(cx-216,y+44,432*progress,4,yellow);
                if(game.ScanProgress>0)
                {
                    Card(cx-216,y+47,432,29,ink);
                    Fill(cx-216,y+47,432*game.ScanProgress,29,green);
                    Text(cx-216,y+47,432,29,game.Loading?"Skaner   •   załadunek":"Ramię   •   odbiór",
                        14,cream,true,TextAnchor.MiddleCenter);
                }
            }
            if(!f.owns[3] && !f.slots[3].batch.Empty) FryHud(cx,93);
            if(aim && aim.kind==Kind.Sale)
            {
                int revenue=game.DispatchQuote(out int n);
                Card(cx-216,cy+100,432,39,dark);
                Text(cx-208,cy+100,416,39,n>0?"F    Wyślij z regału   •   "+n+" szt.    +"+revenue+" zł":
                    "Wyślij też paczki odłożone na regał",15,n>0?yellow:muted,true,TextAnchor.MiddleCenter);
            }
            // Once the player knows the basics, keep the bottom of the view clear.
            if(f.sold>=24 || f.stars>0) return;
            Card(cx-268,height-64,536,32,dark);
            Text(cx-310,height-63,620,28,"WASD   Ruch      Shift   Bieg      E / LPM   Praca      Tab   Linia      Esc   Menu",14,cream,true,TextAnchor.MiddleCenter);
        }
        void Store()
        {
            float x=width/2-550,y=height/2-327;
            Card(x,y,1100,654,dark);
            Fill(x+26,y,1048,4,yellow);
            Text(x+30,y+14,650,55,"Wyposażenie    "+OwnedCount()+" / "+Farm.EquipmentCount,30,cream,true);
            Text(x+765,y+14,182,55,Zl(f.cash),26,yellow,true);
            if(Button(x+956,y+21,115,40,"Zamknij")) { Open(Panel.Play); return; }
            ShopItems(x+28,y+75);
            x+=766;
            if(shopPage==9) { FieldPlans(x,y+80); return; }
            if(shopPage==LevelPage) { StarPanel(x,y+80); return; }
            if(shopPage==FlavorPage) { MarketPanel(x,y+80); return; }
            Text(x,y+81,294,34,"Dzisiaj",23,cream,true);
            void Stat(int i,string title,string value)
            {
                Text(x,y+125+32*i,182,30,title,16,muted);
                Text(x+155,y+125+32*i,140,30,value,16,cream,true,TextAnchor.MiddleRight);
            }
            Stat(0,"Przychody",Zl(f.income));
            Stat(1,"Wydatki",Zl(f.expenses));
            Stat(2,"Wynik dnia",Zl(f.income-f.expenses));
            Stat(3,"Produkcja",f.produced+" pacz.");
            Stat(4,"Sprzedaż",f.todaySold+" pacz.");
            Stat(5,"Najlepsza paczka",f.PackPrice(rules,100,f.flavor).ToString("0.0",digits)+" zł");
            Stat(6,"Łącznie sprzedano",f.sold+" pacz.");
            Text(x,y+349,310,25,"W wydatkach   •   prąd "+Zl(f.powerBill),14,muted);
            Fill(x,y+376,296,2,green);
            Text(x,y+380,295,36,"Maja   /   rolniczka",21,cream,true);
            if(f.owns[7])
            {
                string state=f.workerPaused?"Wstrzymano":f.rest>0?"Przerwa":game.WorkerTarget()>=0?"Pracuje":
                    f.cash<4?"Za mało gotówki":!f.workerLoad.Empty?"Czeka na miejsce":
                    !game.CanStoreCrop(3)?"Magazyn pełny":"Czeka na plony";
                Text(x,y+423,300,30,state+"   •   dostawy "+f.xp,16,muted);
                if(Button(x,y+464,296,41,f.workerPaused?"Wznów pracę":"Wstrzymaj pracę"))
                {
                    f.workerPaused=!f.workerPaused;
                    Save(false);
                }
            }
            else Text(x,y+423,300,30,"Możesz zatrudnić ją w sklepie.",16,muted);
            int slots=0,units=0;
            for(int i=0;i<Farm.StockCount;i++) { var b=f.Stock(i); if(!b.Empty) slots++; units+=b.count; }
            Text(x,y+518,311,28,"Plony   "+f.CellarCount+" / "+f.CellarLimit+"   •   Wiadro "+f.hand.count+" / "+Farm.Capacity,16,yellow,true);
            Text(x,y+545,305,23,"Surowe   "+f.rawStock.count+"       Umyte   "+f.washedStock.count,14,cream);
            Text(x,y+570,305,23,f.transferQueue.Length>0?"Do przeniesienia   "+f.transferQueue.Length+" partii":"Regał   "+slots+" / 3 skrzynie   •   "+units+" szt.",14,muted);
            int quote=game.DispatchQuote(out int ready);
            Text(x,y+595,313,26,"Do wysyłki   "+ready+" szt.   •   "+quote+" zł",15,cream,true);
        }
        void PauseMenu()
        {
            float x=width/2-217,y=height/2-280;
            bool settings=panel!=Panel.New;
            Card(x,y,434,settings?560:320,dark);
            Fill(x+24,y,386,4,yellow);
            Text(x+34,y+19,365,60,panel==Panel.New?"Nowa gra":"Potato Empire",30,cream,true);
            if(panel==Panel.New)
            {
                Text(x+34,y+100,371,45,"Zastąpić bieżący zapis nową grą?",19,cream);
                if(Button(x+34,y+189,366,48,"Wróć",true,true)) Open(Panel.Pause);
                if(Button(x+34,y+247,366,48,"Rozpocznij od nowa")) { Enter(new Farm()); Save(true); }
                return;
            }
            if(Button(x+34,y+90,366,47,"Wróć do gry",true,true)) Open(Panel.Play);
            if(Button(x+34,y+148,366,47,"Zapisz   /   F5",canSave)) Save(true);
            if(Button(x+34,y+206,366,47,"Wczytaj   /   F9",SaveGame.Exists)) { Load(); return; }
            if(Button(x+34,y+264,366,47,"Nowa gra")) Open(Panel.New);
#if !UNITY_EDITOR
            if(Button(x+34,y+322,366,47,"Zapisz i wyjdź",canSave)) { Save(false); Application.Quit(); }
#endif
            Setting(x+34,y+386,"Czułość myszy",SensitivityKey,ref sensitivity,.25f,3);
            Setting(x+34,y+426,"Głośność",VolumeKey,ref volume,0,1);
            Setting(x+34,y+466,"Pole widzenia",ViewKey,ref fieldOfView,60,95);
            Text(x+34,y+514,370,28,"Autozapis co 45 sekund gry",15,muted);
        }

        const string SensitivityKey="mysz", VolumeKey="glosnosc", ViewKey="widok";
        float sensitivity=1, volume=1, fieldOfView=71;
        void LoadSettings()
        {
            sensitivity=Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey,1),.25f,3);
            volume=Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey,1));
            fieldOfView=Mathf.Clamp(PlayerPrefs.GetFloat(ViewKey,71),60,95);
            AudioListener.volume=volume;
        }
        void Setting(float x,float y,string title,string key,ref float value,float min,float max)
        {
            Text(x,y,170,34,title,16,cream,true);
            float step=(max-min)/(key==VolumeKey?10:key==ViewKey?7:11), before=value;
            if(Button(x+182,y,38,34,"−",value>min+.001f)) value-=step;
            if(Button(x+328,y,38,34,"+",value<max-.001f)) value+=step;
            Fill(x+230,y+14,88,6,green);
            Fill(x+230,y+14,Mathf.Max(6,88*Mathf.InverseLerp(min,max,value)),6,yellow);
            if(value==before) return;
            value=Mathf.Clamp(value,min,max);
            PlayerPrefs.SetFloat(key,value);
            PlayerPrefs.Save();
            AudioListener.volume=volume;
            if(!atBench && !panFocus) eye.fieldOfView=fieldOfView;
        }
    }
}
