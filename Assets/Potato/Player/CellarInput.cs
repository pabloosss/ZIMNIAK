using UnityEngine;
using static Potato.Words;

namespace Potato
{
    // Everything that works on its own while the player does something else.
    public sealed partial class Ranch
    {
        void AutomationTick(float dt)
        {
            if(game.TickIntake(dt)>0 && (body.transform.position-yard.CellarMouth).sqrMagnitude<20) sound.Store();
            game.TickTrade(dt);
            int orders=f.order, income=game.TickCourier(dt,courierPickup);
            // The balance already shows each pickup. Announce only a finished order.
            if(income>0 && f.order>orders && f.order<12) Notify(L("Kurier zrealizował zamówienie    +")+Zl(income));
            DriverTick(dt);
            yard.UpdateCellar(aim && aim.kind==Kind.Cellar);
        }
        System.Action courierPickup;
    }
}
