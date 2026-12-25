using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // Work at the belt: turning the cranks, buying motors, and the record potato on its way.
    public sealed partial class Ranch
    {
        const int CrankLabel=2;         // All turns of one go share a label that counts up.
        readonly Crank crank=new Crank();
        int cranking=-1, crankTurns, crankSum;
        bool InGarage => body.transform.position.z>2.6f && Mathf.Abs(body.transform.position.x)<7.4f;
        // The machine under the crosshair, or -1.
        int MachineHere => aim && near && aim.kind==Kind.Station && aim.index<f.steps?aim.index:-1;

        void StopCrank()
        {
            cranking=-1;
            crank.Stop();
        }
        // Turns for as long as the left button is held, faster and faster. Looking away lets go of the crank.
        void CrankTick(float dt)
        {
            int i=MachineHere;
            bool held=i>=0 && handsBusy && Keys.Held(Act.Take);
            if(cranking!=i && (cranking>=0 || held)) StopCrank();
            if(cranking<0)
            {
                if(!held) return;
                cranking=i;
                crankSum=0;
            }
            int turns=crank.Step(dt,held);
            if(!held && crank.speed<=0) { StopCrank(); return; }
            for(;turns>0;turns--)
            {
                crankTurns++;
                int rows=game.Turn(i,f.RowsPerTurn);
                if(rows==0) { sound.Click(); continue; }
                sound.Work(i);
                crankSum+=rows*f.RowSize;
                Pop(yard.CrankHandle(i)+Vector3.up*.3f,"+"+crankSum,crank.speed>=1?yellow:cream,24+10*crank.speed,(Icon)(-1),CrankLabel);
            }
            if(held) yard.CrankPose(i,360*(crankTurns%360+crank.phase));
        }

        // A machine first gets its motor. After that the next level of the whole line is sold at every machine.
        int MachineKey(int i) => f.owns[i]?FirstLevel+Farm.Tuning:i;
        // A motor, a bigger chest and their next levels are bought on the spot, without going to the tree.
        bool BuyHere(int key)
        {
            if(RankOf(key)>=MaxOf(key)) return false;
            string need=NeedOf(key);
            if(need!="") { Notify(L("Najpierw: ")+L(need)); sound.Deny(); return false; }
            if(f.cash<CostOf(key)) { Notify(L(TitleOf(key))+L("   •   brakuje ")+Zl(CostOf(key)-f.cash)); sound.Deny(); return false; }
            if(!BuyCard(key)) return false;
            Purchased(key);
            return true;
        }
        // The record potato rides inside the machines, so it wins over the machine around it.
        bool PrizeInSight(Ray ray)
        {
            if(!f.workshop || !yard.prize.isActiveAndEnabled) return false;
            Vector3 way=yard.prize.transform.position-ray.origin;
            return way.sqrMagnitude<Reach*Reach && Vector3.Dot(way,ray.direction)>0 && Vector3.Cross(way,ray.direction).magnitude<.24f;
        }
        // What the line needs from the player right now.
        (Target focus,string title) LineJob()
        {
            if(!f.workshop) return (null,"");
            bool idle=f.OnLine==f.DepotCount, load=f.DepotCount>=f.PailLimit;
            if(f.ChestWaits && (f.GoodsCollected || idle || load || f.OutBlocked)) return (yard.sale,"E   Sprzedaj całą skrzynię");
            // A jam holds everything behind it, so it goes first. Then the longest queue,
            // where rows still on their way count a little less.
            int best=game.Bottleneck();
            if(best>=0 && !f.owns[best]) return (yard.stations[best],"LPM   "+L(rules.recipes[best].station)+L(": kręć korbą"));
            best=-1;
            float queue=0;
            for(int i=f.steps-1;i>=0;i--)
            {
                float rows=f.owns[i]?0:f.Queue(i)-(f.Waiting(i)?0:.5f);
                if(rows>queue) { best=i; queue=rows; }
            }
            if(best>=0) return (yard.stations[best],"LPM   "+L(rules.recipes[best].station)+L(": kręć korbą"));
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

        // A motor shows how fast it works, a crank how much waits in front of it.
        void MachineHud(int i,float cx,float y)
        {
            int queue=f.Queue(i);
            bool jam=game.Bottleneck()==i, motor=f.owns[i];
            float at=motor?Plate(cx,y,i,rules.recipes[i].station,PerSecond(game.Throughput(i)),f.Waiting(i)?Mathf.Clamp01(f.work[i]):0,jam):
                Plate(cx,y,i,rules.recipes[i].station,queue*f.RowSize+L(" szt."),(float)queue/Farm.Pile,jam);
            at=Tag(MachineKey(i),cx,at);
            string trouble=f.Full(i)?i==f.steps-1?"Skrzynia na towary jest pełna":L("Dalej nie ma miejsca. Zakręć: ")+L(rules.recipes[i+1].station):
                queue>0?motor || cranking==i?"":"LPM   Trzymaj, żeby kręcić":i==0 && !motor?"Wrzuć ziemniaki do żółtego leja":"";
            Hint(cx,at,trouble);
        }
    }
}
