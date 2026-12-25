using UnityEngine;

namespace Potato
{
    // Keys at the two chests, and everything that works on its own while the player does something else.
    public sealed partial class Ranch
    {
        // One key moves everything at once: in when the tank holds potatoes, otherwise out.
        void CellarKey()
        {
            bool put=game.PreviewDeposit()>0;
            var before=put?f.hand:f.rawStock;
            int moved=put?game.ToCellar():game.FromCellar();
            if(moved<=0) { Complain(before.Empty?"Skrzynia jest pusta":f.CellarCount>=f.CellarLimit?"Skrzynia na plony jest pełna":"W zbiorniku jest inny towar"); return; }
            yard.PourEffect(before,moved);
            if(put) sound.Store(); else sound.Pop(8);
            intakeHold=.55f;
        }
        // E opens the list of goods. With something in the tank it goes in first.
        void DepotKey(bool put)
        {
            if(put && !f.hand.Empty) PutGoods();
            else Open(Panel.Goods);
        }
        float intakeHold;
        void AutomationTick(float dt)
        {
            intakeHold=Mathf.Max(0,intakeHold-dt);
            if(intakeHold<=0 && game.TickIntake(dt)>0 && (body.transform.position-yard.CellarMouth).sqrMagnitude<20) sound.Store();
            game.TickTrade(dt);
            int orders=f.order, income=game.TickCourier(dt,courierPickup);
            // The balance already shows each pickup. Announce only a finished order.
            if(income>0 && f.order>orders && f.order<12) Notify("Kurier zrealizował zamówienie    +"+Zl(income));
            DriverTick(dt);
            yard.UpdateCellar(aim && aim.kind==Kind.Cellar);
        }
        System.Action courierPickup;
    }
}
