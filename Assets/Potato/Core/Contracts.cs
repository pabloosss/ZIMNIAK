using System;

namespace Potato
{
    [Serializable] public class Contract
    {
        public int client, size, done;
        public bool Empty => size==0;
    }

    // Three clients from the town wait for packs. They pay more than the buying station,
    // but only for the whole delivery. Any flavour will do.
    public sealed partial class Farm
    {
        public const int Fame=59, ContractCount=3;
        public static readonly string[] Clients={"Szkoła","Kino","Stadion","Hotel","Dworzec","Basen","Festyn","Piekarnia"};
        public Contract[] contracts=Array.ConvertAll(new int[ContractCount],_ => new Contract());
        public int contractSeed, contractsDone;

        // Deliveries stop growing after 27 of them. From then on only the line makes them larger.
        internal int ContractSize(int slot) => Scaled((6+2*Math.Min(contractsDone,27))*(2+slot)/2);
        // Larger offers and every level of the town's trust add a tenth to the price.
        public double ContractFactor(int slot) => 1.4+.1*slot+.1*Rank(Fame);

        bool ContractsValid()
        {
            if(contracts?.Length!=ContractCount || contractSeed<0 || contractsDone<0) return false;
            return Array.TrueForAll(contracts,c => c!=null && (c.size==0?c.done==0:
                FullLine && c.size>0 && c.size<=1000000 && c.done>=0 && c.done<c.size && c.client>=0 && c.client<Clients.Length));
        }
    }

    public sealed partial class Business
    {
        public int ContractReward(int slot) =>
            (int)Math.Round((rules.products[6].price+1+f.RecipePrice(rules))*f.PriceFactor*f.contracts[slot].size*f.ContractFactor(slot),MidpointRounding.AwayFromZero);
        public void TickContracts()
        {
            if(!f.FullLine) return;
            for(int i=0;i<Farm.ContractCount;i++) if(f.contracts[i].Empty) Offer(i);
        }
        void Offer(int slot)
        {
            int n=f.contractSeed=(f.contractSeed+1)%1000000, client=(n*5+slot)%Farm.Clients.Length;
            while(Array.Exists(f.contracts,c => !c.Empty && c.client==client)) client=(client+1)%Farm.Clients.Length;
            f.contracts[slot]=new Contract {client=client,size=f.ContractSize(slot)};
        }

        // The first kind of packs in the chest, or -1.
        int PacksLot
        {
            get
            {
                for(int i=0;i<f.DepotKinds;i++) if(IsPacks(f.DepotLot(i))) return i;
                return -1;
            }
        }
        // Packs in the chest and in the tank that could go to a client now.
        public int PacksFor(int slot)
        {
            var c=f.contracts[slot];
            return c.Empty?0:Math.Min((f.carrying && IsPacks(f.hand)?f.hand.count:0)+PacksStored,c.size-c.done);
        }
        // The client who gets the packs from the tank, or -1.
        public int HandOffer => f.carrying && IsPacks(f.hand)?Array.FindIndex(f.contracts,c => !c.Empty):-1;
        public bool ShipContract(int slot)
        {
            if(slot<0 || slot>=Farm.ContractCount || PacksFor(slot)==0) return false;
            // A finished offer is replaced at once, so watch the counter.
            int done=f.contractsDone;
            if(f.carrying && IsPacks(f.hand)) Deliver(slot,ref f.hand,f.hand.count);
            while(f.contractsDone==done && PacksLot>=0) DeliverLot(slot,PacksLot,int.MaxValue);
            return true;
        }
        int DeliverLot(int slot,int lot,int limit)
        {
            var c=f.contracts[slot];
            var packs=f.TakeLot(lot,Math.Min(limit,c.size-c.done));
            if(f.DepotCount==0) f.courierTimer=0;
            return Deliver(slot,ref packs,packs.count);
        }
        int Deliver(int slot,ref Batch packs,int limit)
        {
            var c=f.contracts[slot];
            int count=Math.Min(limit,Math.Min(packs.count,c.size-c.done));
            // Packs for the town also count towards the regular order.
            int money=f.BonusAt(count);
            packs.count-=count;
            if(packs.count==0) packs=default;
            c.done+=count;
            bool complete=c.done==c.size;
            if(complete) money+=ContractReward(slot);
            RecordSale(money,count);
            if(!complete) return money;
            f.contractsDone++;
            f.contracts[slot]=new Contract();
            Offer(slot);
            return money;
        }
    }
}
