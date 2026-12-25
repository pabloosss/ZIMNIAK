using UnityEngine;

namespace Potato
{
    // Camera moves behind the title screen and in the introduction. The player stands still meanwhile.
    public sealed partial class Ranch
    {
        readonly struct Shot
        {
            public readonly Vector3 from,to,look,lookTo;
            public readonly float time;
            public Shot(float seconds,Vector3 start,Vector3 end,Vector3 aim,Vector3 aimEnd)
            { time=seconds; from=start; to=end; look=aim; lookTo=aimEnd; }
        }
        // The farm from a few sides. The belt is worth showing only when the garage is open.
        static readonly Shot[] views=
        {
            new Shot(17,new Vector3(.9f,3.9f,-19.4f),new Vector3(1.3f,3.6f,-11.4f),new Vector3(.9f,1.9f,-3),new Vector3(-1.1f,1.7f,3)),
            new Shot(15,new Vector3(3.2f,1.5f,-18.6f),new Vector3(.6f,1.9f,-18.6f),new Vector3(-5.4f,.35f,-13.6f),new Vector3(-8.6f,.5f,-13.2f)),
            new Shot(16,new Vector3(-6.2f,1.95f,2.5f),new Vector3(2.3f,1.85f,2.7f),new Vector3(-3.6f,1.05f,6),new Vector3(-.9f,1.1f,6)),
            new Shot(18,new Vector3(19.5f,7.6f,-31),new Vector3(13,9.6f,-34),new Vector3(-2,0,-9),new Vector3(-4,0,-5))
        };
        const int BeltView=2;
        // The three stops of the introduction: the first field, the buyer and the closed garage.
        static readonly Shot[] tour=
        {
            new Shot(26,new Vector3(1.5f,5.4f,-22),new Vector3(2.4f,4.2f,-17),new Vector3(8,.5f,-6),new Vector3(6,1,0)),
            new Shot(9,new Vector3(4.4f,2.4f,-8.4f),new Vector3(6.2f,2,-8.8f),new Vector3(12,.2f,-13.5f),new Vector3(13,.2f,-14)),
            new Shot(9,new Vector3(5.2f,2.1f,-1.3f),new Vector3(6,1.8f,-.4f),new Vector3(8.9f,1.35f,2),new Vector3(8.9f,1.35f,2)),
            new Shot(11,new Vector3(-.2f,2.3f,-6.6f),new Vector3(.1f,2,-4.8f),new Vector3(-.8f,1.8f,3),new Vector3(-.8f,1.8f,3))
        };
        int view;
        float viewTime;

        void Film(in Shot s,float dt)
        {
            viewTime+=dt;
            float t=Mathf.Clamp01(viewTime/s.time);
            var at=Vector3.Lerp(s.from,s.to,t);
            var look=Vector3.Lerp(s.look,s.lookTo,t);
            eye.transform.position=at;
            eye.transform.rotation=Quaternion.LookRotation(look-at);
        }
        // Goes round all the views with a short dark cut between them.
        float FilmTitle(float dt)
        {
            if(viewTime>=views[view].time)
            {
                view=(view+1)%views.Length;
                if(view==BeltView && !f.workshop) view++;
                viewTime=0;
            }
            Film(views[view],dt);
            return Mathf.Clamp01(1-Mathf.Min(viewTime,views[view].time-viewTime)/.8f);
        }
        // Draws the farm when nobody walks on it.
        void ShowFarm(float dt)
        {
            yard.Animate(false,dt);
            yard.FieldMotion(dt);
            yard.Refresh(eye,dt);
            UpdateEquipment(dt);
            yard.DrawTubers();
        }
        // Gives the camera back to the player.
        void CutToPlayer()
        {
            eye.transform.localPosition=Vector3.up*1.63f;
            Look();
            yard.ShowHands(true);
        }
    }
}
