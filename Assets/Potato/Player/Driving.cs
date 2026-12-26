using UnityEngine;
using static Potato.Words;

namespace Potato
{
    // Riding the tractor. It turns after the eyes of the driver, picks and plants by itself and stays on the fields.
    public sealed partial class Ranch
    {
        const float SeatHigh=1.97f, StandHigh=1.63f, TractorWide=.95f;
        float driveYaw, driveSpeed, rideTime;
        bool fullTold;

        void Mount()
        {
            f.riding=true;
            rideTime=driveSpeed=0;
            fullTold=false;
            driveYaw=yard.TractorYaw;
            f.yaw=driveYaw;
            f.pitch=Mathf.Clamp(f.pitch,0,14);
            PutBody(yard.TractorSeat,TractorWide);
            yard.Drive(yard.TractorSeat,driveYaw,false);
            sound.Store();
        }
        void Dismount()
        {
            f.riding=false;
            driveSpeed=0;
            var side=Quaternion.Euler(0,driveYaw,0)*Vector3.left*1.75f;
            // Never over a fence.
            if(!Map.Inside(body.transform.position.x+side.x,body.transform.position.z+side.z,-.6f)) side=-side;
            PutBody(body.transform.position+side,.31f);
            sound.Hum(0);
            sound.Click();
        }
        void PutBody(Vector3 at,float wide)
        {
            body.enabled=false;
            at.y=Mathf.Max(.09f,at.y);
            body.transform.position=at;
            body.radius=wide;
            body.enabled=true;
            Look();
        }
        // The yard in front of the hall and everything north of it is too narrow for a tractor.
        static bool Drivable(Vector3 at) => Map.OnFarm(at.x,at.z,-1.3f) && at.z<5.6f && !(Mathf.Abs(at.x)<8.6f && at.z>-.2f);
        void DriveTick(float dt)
        {
            rideTime+=dt;
            float turn=Keys.Way(Act.Left,Act.Right), go=Keys.Way(Act.Back,Act.Forward);
            f.yaw+=turn*85*dt;
            Look();
            bool fast=Keys.Held(Act.Run);
            float top=go<0?-4.5f:go>0?(fast?11.5f:8.5f)*(1+.35f*(f.WalkRate-1)):0;
            driveSpeed=Mathf.MoveTowards(driveSpeed,top,(go==0 || driveSpeed*go<0?16:9)*dt);
            // The front follows the eyes as long as the wheels turn.
            driveYaw=Mathf.MoveTowardsAngle(driveYaw,f.yaw,135*Mathf.Clamp01(Mathf.Abs(driveSpeed)/3)*dt);
            var before=body.transform.position;
            body.Move((Quaternion.Euler(0,driveYaw,0)*Vector3.forward*driveSpeed-Vector3.up*6)*dt);
            if(!Drivable(body.transform.position) && Drivable(before)) { PutBody(before,TractorWide); driveSpeed=0; }
            var way=body.transform.position-before;
            way.y=0;
            // Against a fence the engine does not keep on pushing.
            if(dt>0 && way.magnitude<.25f*Mathf.Abs(driveSpeed)*dt) driveSpeed=Mathf.MoveTowards(driveSpeed,0,30*dt);
        }
        // Everything in front of the harvester is picked and planted without a button.
        void HarvestTick(float dt)
        {
            var at=yard.HarvestPoint;
            bool field=FieldLayout.At(at.x,at.z,.8f,f.Fields)>=0;
            bool full=f.hand.count>=f.PailLimit || !f.hand.Empty && f.hand.stage!=Stage.Raw;
            if(field && !handsBusy) WorkField(at,Quaternion.Euler(0,driveYaw,0)*Vector3.forward,dt);
            if(full && !fullTold) { fullTold=true; Notify(FullText); sound.Deny(); }
            else if(!full) fullTold=false;
            yard.Drive(new Vector3(body.transform.position.x,Mathf.Max(0,body.transform.position.y-.09f),body.transform.position.z),driveYaw,field);
            sound.Hum(.35f+.5f*Mathf.Abs(driveSpeed)/8.5f);
        }
    }
}
