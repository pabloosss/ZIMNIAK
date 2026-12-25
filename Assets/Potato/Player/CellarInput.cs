using UnityEngine;

namespace Potato
{
    public sealed partial class Ranch
    {
        string CellarBlocked()
        {
            if(f.CellarCount>=f.CellarLimit) return "Magazyn pełny";
            return "Tutaj trafiają surowe ziemniaki";
        }
        void CellarInput(bool tap,bool key)
        {
            progress=0;
            if(Input.GetKeyDown(KeyCode.F))
            {
                if(game.ToggleDevice(Farm.Intake))
                {
                    sound.Click();
                    Notify(f.autoIntake?"Włączono podajnik z magazynu":"Wstrzymano podajnik z magazynu");
                }
                else Notify("Podajnik kupisz w sklepie w zakładce Przetwórnia");
                return;
            }
            bool one=Input.GetKeyDown(KeyCode.Q), take=Input.GetKeyDown(KeyCode.R);
            if(!tap && !key && !one && !take) return;
            waitRelease=true;
            if(tap && f.grip.Present) { Throw(true); return; }
            if(Offering && !take)
            {
                if(game.PreviewDeposit(one)==0) { Notify(CellarBlocked()); return; }
                bool held=f.grip.Present;
                Tuber grip=f.grip;
                Batch before=f.hand;
                int moved=game.ToCellar(one);
                if(held) yard.MoveOne(grip);
                else yard.PourEffect(before,moved);
                sound.Store();
                Notify("Odłożono "+moved+" szt.    •    Magazyn "+f.CellarCount+" / "+f.CellarLimit);
            }
            else
            {
                Batch before=f.rawStock;
                int moved=game.FromCellar(one);
                if(moved<=0)
                {
                    Notify(before.Empty?"Magazyn jest pusty":f.grip.Present?"Zwolnij prawą dłoń":
                        !f.carrying?"Podnieś wiadro lub wyjmij jedną sztukę klawiszem Q":FitError());
                    return;
                }
                yard.PourEffect(before,moved);
                sound.Bucket(moved);
                Notify("Odebrano "+moved+" szt.    •    Magazyn "+f.CellarCount+" / "+f.CellarLimit);
            }
            intakeHold=.55f;
        }
        float intakeHold;
        void AutomationTick(float dt)
        {
            intakeHold=Mathf.Max(0,intakeHold-dt);
            if(intakeHold<=0 && game.TickIntake(dt)>0 && (body.transform.position-yard.CellarMouth(0)).sqrMagnitude<20) sound.Store();
            game.TickTrade(dt);
            int orders=f.order, income=game.TickCourier(dt,courierPickup);
            if(income>0)
            {
                sound.Click();
                // The balance already shows each pickup. Announce only a finished order.
                if(f.order>orders) Notify("Kurier zrealizował zamówienie    +"+Zl(income));
            }
            DriverTick(dt);
            int hover=aim && aim.kind==Kind.Cellar?aim.index:-1;
            yard.UpdateCellar(hover);
        }
        System.Action courierPickup;

        void CellarHud(float cx,float cy)
        {
            int put=game.PreviewDeposit(), take=game.PreviewWithdrawal();
            float x=cx-245,y=cy+46;
            float amount=(float)f.CellarCount/f.CellarLimit;
            Card(x,y,490,190,dark);
            Symbol(Icon.Crate,x+10,y+8,46);
            Text(x+64,y+7,240,30,"Magazyn ziemniaków",19,cream,true);
            Text(x+300,y+7,174,30,f.CellarCount+" / "+f.CellarLimit,19,amount>=1?bad:yellow,true,TextAnchor.MiddleRight);
            Bar(x+64,y+38,410,14,amount,amount>=1?bad:yellow);
            Text(x+64,y+58,410,34,f.rawStock.Empty?"Pusto":"Jakość "+f.rawStock.quality+(f.rawStock.count<=f.RawKept || !f.Active(Farm.Surplus)?"":"   •   nadmiar odbiera skup"),15,muted,true);
            string prompt=Offering?put>0?"E   Odłóż "+put+" szt.":CellarBlocked():
                take>0?"E   Nabierz "+take+" do wiadra":f.rawStock.Empty?"Magazyn jest pusty":"Podnieś wiadro";
            Prompt(x+16,y+101,458,32,prompt,18,yellow,true);
            string other=f.grip.Present?ClearToCatch?"LPM   Rzuć do komory":"LPM   Ziemniak się odbije":
                put>0?"Q   Odłóż jedną sztukę":game.PreviewWithdrawal(true)>0 && !Offering?"Q   Wyjmij jedną sztukę":"";
            if(take>0 && Offering) other+="      R   Dobierz "+take;
            if(!f.grip.Present && put>0 && put<f.hand.count) other+="      W wiadrze zostanie "+(f.hand.count-put);
            Prompt(x+16,y+131,458,28,other,15,cream,true);
            string info=!f.owns[Farm.Intake]?f.workshop?"Podajnik do leja kupisz w sklepie":"Sprzedasz je w skupie albo później zrobisz z nich chipsy":
                f.autoIntake?"F   Wyłącz podajnik do leja":"F   Włącz podajnik do leja";
            Prompt(x+16,y+158,458,26,info,14,muted,true);
        }
    }
}
