using System;

namespace Potato
{
    // The farm starts by selling raw potatoes. The garage and everything that
    // serves the chip line stay closed until the player buys the workshop.
    public sealed partial class Farm
    {
        public bool workshop;

        public static bool NeedsWorkshop(int id) => id>=0 && id<6 || id==Triple || id==Intake || id==Thermostat ||
            id==Courier || id==Premium || id==Pallet || id==Kiosk ||
            id==Guard || id==Cargo || id==Fame || id==Starch;
        public static bool LevelNeedsWorkshop(int i) => i==Brand || i==Tuning || i==Grid || i==Orders;
        // Without a chip line there is nothing to keep raw potatoes for.
        public int RawKept => workshop?RawReserve:0;

        bool WorkshopValid()
        {
            if(workshop) return true;
            for(int i=0;i<EquipmentCount;i++) if(owns[i] && NeedsWorkshop(i)) return false;
            for(int i=0;i<LevelCount;i++) if(levels[i]>0 && LevelNeedsWorkshop(i)) return false;
            return flavor==0 && Array.TrueForAll(slots,s=>s.batch.Empty) && sold==0;
        }

        // Fertilized potatoes bring half as much again. Golden potatoes raise this price too.
        public double RawPrice(Rules rules,int quality) =>
            rules.products[0].price*(quality>=95?1.5:1)*(1+.1*stars);
        // Rounded down, so that selling one by one never pays more than a full pail.
        internal int RawValue(Rules rules,Batch crop) =>
            (int)Math.Floor(RawPrice(rules,crop.quality)*crop.count+1e-6);
    }

    public sealed partial class Business
    {
        public bool OpenWorkshop()
        {
            if(f.workshop || f.cash<rules.workshop) return false;
            Invest(rules.workshop);
            f.workshop=true;
            return true;
        }
        // Materials for one step: oil, seasoning or film. Other steps are free.
        public int StepCost(int station,int count) =>
            count>0?SupplyCost(new Batch(count,90,(Stage)station)):0;
        // Materials for one packet when a full lot of five goes through the line.
        public double PacketCost
        {
            get
            {
                int sum=0;
                for(int i=0;i<6;i++) sum+=StepCost(i,5);
                return sum/5.0;
            }
        }
    }
}
