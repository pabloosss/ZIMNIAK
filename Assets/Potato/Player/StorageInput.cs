using UnityEngine;

namespace Potato
{
    public sealed partial class Ranch
    {
        bool Offering => f.grip.Present || (f.carrying && !f.hand.Empty);
        int stockHighlight=-1;
        int BinRoom(Batch lot) => lot.Empty || lot.stage==Stage.Packed?f.RackLimit:Farm.Capacity;
        string ProductName(Batch batch) => batch.Empty?"Pusta":
            rules.products[(int)batch.stage].label+(batch.flavor>0?" • "+rules.flavors[batch.flavor].label:"");

        void StockInput(bool tap,bool key)
        {
            int bin=aim.index;
            progress=0;
            if(Input.GetKeyDown(KeyCode.F))
            {
                if(game.ToggleDock(0))
                {
                    sound.Click();
                    Notify(f.autoPack?"Paczki same trafiają na regał":"Paczki zostają w skrzyni przy taśmie");
                }
                else Notify("Najpierw kup silnik pakowarki");
                return;
            }
            bool one=Input.GetKeyDown(KeyCode.Q), take=Input.GetKeyDown(KeyCode.R);
            if(!tap && !key && !one && !take) return;
            waitRelease=true;
            if(tap && f.grip.Present) { Throw(true); return; }
            bool send=Offering && !take;
            if(send)
            {
                int target=game.DepositDestination(bin,one);
                if(target<0)
                {
                    if(one && !f.grip.Present && (f.hand.stage>Stage.Peeled || f.hand.done>0))
                        Notify("Ten produkt odłóż w całości klawiszem E");
                    else Notify("Brak miejsca na tę partię. Opróżnij skrzynię.");
                    return;
                }
                var before=f.hand;
                if(f.grip.Present)
                    before=new Batch(1,f.grip.grade,f.grip.stage){items=new[]{f.grip}};
                else if(one) before=new Batch(1, before.items[before.count-1].grade,before.stage)
                    {items=new[]{before.items[before.count-1]}};
                if(game.Deposit(target,one))
                {
                    showDelivery=.42f;
                    yard.Handoff(target,before,true);
                    sound.Store();
                    Notify(Handling.BinName(target)+"   +"+before.count+"   "+ProductName(before));
                }
            }
            else
            {
                Batch before=f.Stock(bin);
                int held=f.hand.count;
                if(!game.Retrieve(bin,one))
                {
                    Notify(before.Empty?"Skrzynia jest pusta":f.grip.Present?"Zwolnij prawą dłoń":
                        one?"Tę partię odbierz w całości":"Potrzebujesz wolnego miejsca w wiadrze");
                    return;
                }
                if(one) before=new Batch(1,f.grip.grade,f.grip.stage){items=new[]{f.grip}};
                else if(before.stage==Stage.Packed) before.count=f.hand.count-held;
                showDelivery=.42f;
                yard.Handoff(bin,before,false);
                sound.Bucket(before.count);
                Notify(Handling.BinName(bin)+"   Odebrano "+before.count+" szt.");
            }
        }

        float showDelivery;
        void StockTick(float dt)
        {
            showDelivery=Mathf.Max(0,showDelivery-dt);
            int moved=showDelivery>0?-1:game.TickDocks(dt);
            if(moved>=0)
            {
                yard.ReceivePacks(moved,game.PacksMoved);
                if((body.transform.position-yard.Mouth(moved)).sqrMagnitude<25) sound.Store();
            }
            int bin=aim && aim.kind==Kind.Stock?aim.index:-1;
            stockHighlight=bin>=0 && Offering?game.DepositDestination(bin):bin;
            yard.ShowStock(bin,stockHighlight);
        }

        void StockHud(float cx,float cy)
        {
            int i=aim.index;
            Batch b=f.Stock(i);
            float x=cx-240, y=cy+48;
            int waiting=f.transferQueue.Length;
            string prompt;
            if(Offering)
                prompt=stockHighlight>=0?"E   Odłóż "+(f.grip.Present?"ziemniaka":"partię")+" do "+Handling.BinName(stockHighlight):
                    "Brak miejsca na tę partię";
            else prompt=b.Empty?"Przynieś ziemniaki lub gotową partię":game.CanRetrieve(i)?
                "E   Zabierz do wiadra":"Podnieś wiadro, żeby zabrać partię";
            int one=game.DepositDestination(i,true);
            string next=f.grip.Present?ClearToCatch?"LPM   Rzuć do "+Handling.BinName(i):
                "LPM   Odbije się od "+Handling.BinName(i):
                Offering && one>=0?"Q   Odłóż 1 do "+Handling.BinName(one):
                !Offering && game.CanRetrieve(i,true)?"Q   Weź jedną do ręki":"";
            if(Offering && game.CanRetrieve(i)) next+="      R   Dobierz z "+Handling.BinName(i);
            if(!b.Empty) next+="      Jakość "+b.quality;
            float below=next==""?y+103:y+130;
            Card(x,y,480,below-y+(waiting>0?62:34),dark);
            Symbol(b.Empty?Icon.Crate:b.stage==Stage.Packed?Icon.Flavor+b.flavor:Icon.Raw+(int)b.stage,x+9,y+8,58);
            Text(x+76,y+7,310,32,Handling.BinName(i)+"   "+ProductName(b),19,cream,true);
            Text(x+376,y+7,90,32,b.count+" / "+(b.Empty && Offering && f.hand.stage!=Stage.Packed?Farm.Capacity:BinRoom(b)),18,stockHighlight>=0?yellow:bad,true,TextAnchor.MiddleRight);
            Bar(x+76,y+41,388,15,(float)b.count/BinRoom(b),b.count>=BinRoom(b)?bad:yellow);
            Prompt(x+16,y+68,448,34,prompt,18,yellow,true);
            Prompt(x+16,y+101,448,30,next,14,cream,true);
            string detail=f.owns[5]?"F   "+(f.autoPack?"Wstrzymaj":"Włącz")+" odkładanie paczek na regał":
                "Po zakupie silnika pakowarki paczki same trafią na regał";
            if(!b.Empty && b.count>=f.RackLimit && !game.Maxed(Farm.Rack)) detail="Skrzynia pełna. Większy regał kupisz w sklepie, zakładka Chipsownia";
            Prompt(x+16,below,448,28,detail,14,muted,true);
            if(waiting>0)
                Text(x+16,below+28,448,25,"Partie ze starej farmy: "+waiting+". Zwolnij skrzynię.",14,yellow,true,TextAnchor.MiddleCenter);
        }
    }
}
