using UnityEngine;
using UnityEngine.AI;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        Barrow majaBarrow;
        Transform worker, unit;
        Figure maja;
        Walker majaWalk;
        int goal=-1;
        float task, stride;

        static readonly string[] rowColors={Pine,Blue,"974548","6F568F","B0702C","4E7A3A","2F6F8F","A04B6A","7A5B34","54608F",
            "3E8E7E","B5533C","8A7A2E","5B4F9E","C0703A","3B7D4F","9E5A86","4C6B7A","A8552E","3F6E5A"};
        void MakeWorker()
        {
            worker=m.Group(root,"Maja",new Vector3(f.workerX,0,f.workerZ));
            unit=m.Group(worker,"Rolniczka",Vector3.zero);
            maja=MakeFigure(unit,new Look {skin="E8A175",hair="7B4527",shirt="D8584A",cloth="2F7F9C",hat="F0BE55",woman=true});
            majaBarrow=MakeBarrow(worker);
            majaWalk=new Walker(worker,instance.valid);
            worker.gameObject.SetActive(f.owns[Farm.Worker]);
        }
        public void Work(float delta)
        {
            CrewView(delta);
            if(!f.owns[Farm.Worker] || delta<=0) return;
            if(!worker.gameObject.activeSelf) worker.gameObject.SetActive(true);
            int next=game.WorkerTarget();
            Vector3 dest=next>=0?FarmSpot(next).stand:f.workerPaused?worker.position:BySide(Round(Farm.Hires));
            float speed=(1+Mathf.Min(.6f,f.xp*.1f))*f.WorkerPace, metres=f.Tractors?game.FarmerSpeed(speed):2.35f*speed;
            if(next!=goal) { goal=next; task=0; }
            float part=Mathf.Clamp01(task/game.rules.machines[Farm.Worker].seconds);
            bool sweeps=f.Tractors && next>=0 && next<Farm.MaxBeds && task>0;
            if(sweeps) majaWalk.Glide(PassSpot(next,part),12,delta);
            bool walking=!sweeps && majaWalk.Go(dest,f.Tractors?.8f:.35f,metres,delta);
            if(walking) stride+=delta*10;
            else if(next>=0)
            {
                var point=FarmSpot(next).look;
                point.y=worker.position.y;
                if(!sweeps) worker.LookAt(point);
                task+=delta*speed;
                if(task>=game.rules.machines[Farm.Worker].seconds)
                {
                    int load=f.workerLoad.count;
                    if(game.WorkerAction(next) && next>=Farm.MaxBeds) PourOut(BarrowTop(majaBarrow),next,load-f.workerLoad.count);
                    task=0;
                }
            }
            bool drives=f.Tractors;
            unit.localEulerAngles=Vector3.right*(task>0 && !drives?18+Mathf.Sin(task*9)*13:0);
            if(drives) Sit(maja); else Step(maja,walking,task>0,true,stride,task*9,delta);
            BarrowView(majaBarrow,unit,true,f.workerLoad.count,f.BarrowSize,walking,next>=0 && next<Farm.MaxBeds,delta);
            f.workerX=worker.position.x; f.workerZ=worker.position.z;
        }
        public void Refresh(Camera cam,float delta)
        {
            AnimateDirt(delta);
            if(f.workshop || !lineShown) { lineShown=true; MachinesView(delta); LineView(delta); }
            viewer=cam.transform.position;
            HallView(delta);
            LaneMotion(delta);
            StallView(delta);
            BoostsView(delta);
            HeirloomView(delta);
            ChancesView(delta);
            DayCycle(cam);
            AmbienceView();
            blades.Rotate(0,0,delta*16);
            for(int row=0;row<RowCount;row++) { SetVisible(fieldFrames[row],row<f.Fields); }
            BedsView(delta);
            RainView(delta);
            ExtrasView(delta);
            GateView(delta);
            LandSignView();
            FieldSignsView();
            TractorView(delta);
        }
    }
}
