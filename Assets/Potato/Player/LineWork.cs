using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Work at the belt: pouring potatoes in, turning the cranks and taking the packets out.
    public sealed partial class Ranch
    {
        readonly Crank crank=new Crank();
        int cranking=-1, crankTurns, crankRows;
        float crankPop;
        Crank.Beat lastBeat;
        bool InGarage => body.transform.position.z>2.6f && Mathf.Abs(body.transform.position.x)<7.4f;

        void StopCrank()
        {
            cranking=-1;
            crank.Stop();
        }
        // Looking away from the machine lets go of the crank.
        void WatchCrank()
        {
            crankPop=Mathf.Max(0,crankPop-Time.deltaTime);
            if(cranking>=0 && (!aim || aim.kind!=Kind.Station || aim.index!=cranking)) StopCrank();
        }
        void CrankInput(float dt,bool tap,bool held)
        {
            int i=aim.index;
            if(!f.workshop || cranking!=i && !tap && !held) return;
            if(cranking!=i) { StopCrank(); cranking=i; }
            bool good=crank.Green;
            int rows=crank.Step(dt,tap,held,f.RowsPerTurn);
            if(crank.beat!=Crank.Beat.None)
            {
                lastBeat=crank.beat;
                crankPop=.55f;
                if(crank.beat!=Crank.Beat.Start) crankTurns++;
                crankRows=rows>0?game.Turn(i,rows,crank.beat==Crank.Beat.Good && good):0;
                if(crankRows>0) sound.Work(i);
                else if(crank.beat!=Crank.Beat.Miss) sound.Click();
                if(crank.beat==Crank.Beat.Good && crank.combo%Crank.ComboStep==0 && crank.combo<=Crank.ComboStep*Crank.MostExtra)
                    yard.Sparkle(yard.CrankHandle(i),.55f);
            }
            if(crank.running) yard.CrankPose(i,360*(crankTurns%360+crank.phase));
        }

        // A motor, a bigger store and their next levels can be bought without going to the shop.
        void BuyHere(int i)
        {
            if(game.Maxed(i)) { Notify(TitleOf(i)+"   •   najwyższy poziom"); return; }
            int cost=CostOf(i);
            if(f.cash<cost) { Notify(TitleOf(i)+" "+Zl(cost)+"   •   brakuje "+Zl(cost-f.cash)); return; }
            if(!BuyCard(i)) return;
            Purchased(i);
        }
        // Everything that lies at the end of the belt, and the price of more room.
        void DepotHud((string label,float duration) action,float cx,float cy)
        {
            int kinds=f.DepotKinds, shown=Mathf.Min(kinds,4);
            float h=142+(kinds>1?30*((shown+1)/2):0), x=cx-240, y=cy+52, fill=(float)f.DepotCount/f.DepotLimit;
            Card(x,y,480,h,dark);
            Symbol(Icon.Crate,x+9,y+8,54);
            Text(x+72,y+7,250,30,"Magazyn towarów",19,cream,true);
            Text(x+286,y+7,180,30,f.DepotCount+" / "+f.DepotLimit,19,yellow,true,TextAnchor.MiddleRight);
            Bar(x+72,y+42,394,14,fill,fill>=1?bad:good);
            float top=y+70;
            if(kinds>1)
                for(int i=0;i<shown;i++)
                {
                    var lot=f.DepotLot(i);
                    float left=x+16+i%2*228, row=top+i/2*30;
                    Symbol(Icon.Raw+(int)lot.stage,left,row,26);
                    Text(left+32,row,190,26,ProductName(lot)+"   × "+lot.count,14,i==0?cream:muted,true);
                }
            Prompt(x+12,y+h-72,456,30,(action.duration>0?"E / LPM   ":"")+action.label,17,action.duration>0?cream:muted,true);
            Offer(Farm.Depot,"Powiększ",x+12,y+h-40,456);
        }
        void Offer(int key,string verb,float x,float y,float w)
        {
            if(game.Maxed(key)) { Text(x,y,w,28,"Najwyższy poziom",15,muted,true,TextAnchor.MiddleCenter); return; }
            int cost=CostOf(key);
            Prompt(x,y,w,28,"F   "+verb+"   "+Zl(cost)+"   •   do "+Effect(key,f.Rank(key)+1),15,f.cash>=cost?yellow:muted,true);
        }
        void MotorOffer(int i,float x,float y,float w)
        {
            if(game.Maxed(i)) { Text(x,y,w,28,"Najszybszy silnik",15,muted,true,TextAnchor.MiddleCenter); return; }
            int cost=CostOf(i), level=f.Rank(i);
            Prompt(x,y,w,28,"F   "+(level==0?"Kup silnik":"Szybszy silnik")+"   "+Zl(cost)+"   •   "+(level==0?"kręci sam, ":"do ")+Effect(i,level+1),15,f.cash>=cost?yellow:muted,true);
        }

        // The record potato rides inside the machines, so it wins over the machine around it.
        bool PrizeInSight(Ray ray)
        {
            if(!f.workshop || !yard.prize.isActiveAndEnabled) return false;
            Vector3 way=yard.prize.transform.position-ray.origin;
            return way.sqrMagnitude<Reach*Reach && Vector3.Dot(way,ray.direction)>0 && Vector3.Cross(way,ray.direction).magnitude<.24f;
        }
        void PourIn()
        {
            bool held=f.grip.Present;
            var from=held?yard.GripPosition:yard.PailMouth;
            int count=game.PourIn();
            if(count==0) { Notify(f.HopperFree<=0?"Lej jest pełny":"Do leja wsypujesz surowe ziemniaki"); return; }
            yard.PourIntoHopper(from,count);
            sound.Bucket(count);
        }
        void FillBasket(int field)
        {
            bool held=f.grip.Present;
            var from=held?yard.GripPosition:yard.PailMouth;
            int count=game.LoadBasket(field);
            if(count==0) { Notify(f.BasketRoom(field)==0?"Kosz jest pełny":"Do kosza wsypujesz surowe ziemniaki"); return; }
            yard.PourIntoBasket(from,field,count);
            sound.Bucket(count);
        }
        (string label,float duration) BasketLabel(int field)
        {
            int put=game.PreviewLoad(field);
            if(put>0) return ("Wsyp do kosza   × "+put+"   •   taśma zawiezie je do magazynu",.01f);
            return (f.BasketRoom(field)==0?"Kosz jest pełny   •   "+Farm.BasketLimit+" szt.":
                "Kosz pola "+(field+1)+"   "+f.baskets[field]+" / "+Farm.BasketLimit+"   •   przynieś ziemniaki",0);
        }
        void TakePacks()
        {
            int count=game.TakePacks();
            if(count==0) return;
            yard.CollectPacks();
            sound.Bucket(count);
        }
        (string label,float duration) LineEnd(Kind kind)
        {
            if(kind==Kind.Hopper)
            {
                int put=game.PreviewPour();
                if(put>0) return ("Wsyp ziemniaki do leja   × "+put,.01f);
                return (f.HopperFree<=0?"Lej jest pełny   •   "+f.hopper+" szt.":
                    !f.hand.Empty && f.hand.stage!=Stage.Raw?"Do leja trafiają tylko surowe ziemniaki":
                    "Lej   "+f.hopper+" / "+f.HopperLimit+"   •   przynieś surowe ziemniaki",0);
            }
            var take=game.PreviewGoods();
            if(!take.Empty) return ("Zabierz   "+ProductName(take)+"   × "+take.count,.01f);
            return (f.outCount==0?"Tutaj trafia gotowy towar":!f.carrying?"Podnieś wiadro, żeby zabrać towar":f.hand.count>=f.PailLimit?"Wiadro jest pełne":"Najpierw opróżnij wiadro",0);
        }

        // What the line needs from the player right now.
        (Target focus,string title) LineJob()
        {
            if(!f.workshop) return (null,"");
            bool idle=f.OnLine==f.DepotCount, load=f.DepotCount>=f.PailLimit;
            if(f.outCount>0 && !f.autoPack && !f.DriverTakes(Farm.Goods.Products) && (idle || load || f.OutBlocked)) return (yard.outbox,"Zabierz gotowy towar   × "+Mathf.Min(f.outCount,f.PailLimit));
            // A jam holds everything behind it, so it goes first. Then the longest queue,
            // where rows still on their way count a little less.
            int best=game.Bottleneck();
            if(best>=0 && !f.owns[best]) return (yard.stations[best],"Kręć korbą   •   "+rules.recipes[best].station);
            best=-1;
            float queue=0;
            for(int i=f.steps-1;i>=0;i--)
            {
                float rows=f.owns[i]?0:f.Queue(i)-(f.Waiting(i)?0:.5f);
                if(rows>queue) { best=i; queue=rows; }
            }
            if(best>=0) return (yard.stations[best],"Kręć korbą   •   "+rules.recipes[best].station);
            return (null,"");
        }

        int heardPackets;
        void LineSounds()
        {
            float Near(Vector3 at,float reach) => Mathf.Clamp01(1-Vector3.Distance(eye.transform.position,at)/reach);
            if(f.steps>3) sound.Sizzle(yard.Frying*Near(yard.stations[3].transform.position,7));
            if(game.Delivered==heardPackets) return;
            heardPackets=game.Delivered;
            float near=Near(yard.outbox.transform.position,8);
            if(near>0) sound.Packet(near);
        }

        // The card under the crosshair: a rhythm bar for a crank, a short report for a motor.
        void MachineHud(int i,float cx,float cy)
        {
            int queue=f.Queue(i);
            bool jam=game.Bottleneck()==i;
            string waiting=queue==0?"taśma pusta":queue+(queue==1?" rząd czeka":queue<5?" rzędy czekają":" rzędów czeka");
            if(f.owns[i] && cranking!=i)
            {
                Card(cx-216,cy+52,432,144,dark);
                Symbol(i,cx-207,cy+60,66);
                Text(cx-132,cy+57,230,30,rules.recipes[i].station,19,cream,true);
                Text(cx+80,cy+57,124,30,PerSecond(game.Throughput(i)),18,yellow,true,TextAnchor.MiddleRight);
                Bar(cx-132,cy+89,336,12,f.Waiting(i)?Mathf.Clamp01(f.work[i]):0,jam?bad:good);
                Text(cx-132,cy+104,336,26,jam?"Wąskie gardło   •   "+waiting:"Silnik poziom "+f.Rank(i)+"   •   "+waiting,14,jam?bad:muted,true);
                Prompt(cx-206,cy+130,412,28,"LPM   Pomóż korbą",15,muted,true);
                MotorOffer(i,cx-206,cy+158,412);
                return;
            }
            float x=cx-240, y=cy+52;
            int now=f.RowsPerTurn+crank.Extra;
            bool ours=cranking==i;
            if(!ours) now=f.RowsPerTurn;
            Card(x,y,480,166,dark);
            Symbol(i,x+9,y+8,60);
            Text(x+78,y+6,220,30,rules.recipes[i].station,20,cream,true);
            Text(x+286,y+6,180,30,waiting,15,queue==0?muted:jam?bad:good,true,TextAnchor.MiddleRight);
            // The pointer runs along the bar once per turn. Green is the moment to press.
            const float left=78, wide=388;
            Paint.Box(x+left-3,y+38,wide+6,28,line,14);
            Paint.Box(x+left,y+41,wide,22,track,11);
            float from=wide*Crank.From, to=wide*Crank.To;
            Paint.Box(x+left+from,y+41,to-from,22,ours && crank.Green?good:leaf,8);
            float at=x+left+wide*(ours?crank.phase:0);
            Paint.Box(at-6,y+34,12,36,line,6);
            Paint.Box(at-3.5f,y+36.5f,7,31,ours && crank.Green?Color.white:yellow,4);
            // Three good turns fill one star, and each star adds a row.
            int combo=ours?crank.combo:0;
            for(int n=0;n<Crank.MostExtra;n++)
            {
                float part=Mathf.Clamp01((combo-n*Crank.ComboStep)/(float)Crank.ComboStep);
                Paint.Symbol((int)Icon.Star,x+12+n*20,y+72,part>=1?26:21,new Color(1,1,1,part>=1?1:.25f+.45f*part));
            }
            string turn=now==1?"1 rząd na obrót":now<5?now+" rzędy na obrót":now+" rzędów na obrót";
            Text(x+left+4,y+70,230,28,turn+"   •   "+now*f.RowSize+" szt.",16,now>f.RowsPerTurn?good:cream,true);
            if(ours && crankPop>0)
            {
                string word=lastBeat==Crank.Beat.Good?i==3?"Złociste! +5 jakości":combo>=Crank.ComboStep*Crank.MostExtra?"Mistrzowsko!":"Świetnie! "+combo+" z rzędu":
                    lastBeat==Crank.Beat.Miss?"Za wcześnie":crankRows==0 && lastBeat!=Crank.Beat.None?f.Full(i)?"Dalej jest pełno":"Pusto":"";
                Text(x+286,y+70,180,28,word,17,Fade(lastBeat==Crank.Beat.Good?good:yellow,Mathf.Clamp01(crankPop*3)),true,TextAnchor.MiddleRight);
            }
            MotorOffer(i,x+12,y+130,456);
            int ahead=game.Bottleneck();
            bool full=f.Full(i);
            Prompt(x+12,y+100,456,30,full && i==f.steps-1?"Magazyn towarów jest pełny. Zabierz towar":
                full?"Nie ma miejsca. Zakręć teraz: "+rules.recipes[i+1].station:ahead>i && !f.owns[ahead]?"Dalej jest zator. Zakręć: "+rules.recipes[ahead].station:queue==0 && !crank.running?i==0?"Wsyp surowe ziemniaki do leja po lewej":"Poprzednia maszyna musi najpierw coś podać":
                "LPM   Klikaj w zielonym polu      albo przytrzymaj",15,muted,true);
        }
    }
}
