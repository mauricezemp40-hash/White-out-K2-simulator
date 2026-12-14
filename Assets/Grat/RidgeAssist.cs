using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeGame {
    // Local role reversal on the short training patch. Once at the edge Nina
    // uses the same speed curve and assistance times as the controlled climber.
    public enum Drill { Idle, Approach, Slip, Caught, Rise }
    public Drill drill;
    public CatchMode ninaCatch;
    public float partnerSlide;
    float drillTime,drillSpeed,drillBend;
    bool readyDrill=>paired&&CanSeparate&&p.z>144.7f&&p.z<150.5f&&p.x>1.35f&&p.x<5.44f&&
        guest.x<5.73f&&guest.x> -2.58f&&guest.z>141.2f&&guest.z<153.8f;
    static float SlidingSpeed(float old,float dt)=>Min(3.51f,old+dt*2.12f);
    const float AutoTime=1.13f;
    void NinaDrill(Control cmd,float dt,ref bool used){
        if(drill==Drill.Idle){
            if(!cmd.four)return;
            if(!readyDrill){
                Say("Seilprobe   ·   Zu zweit vor die Eisfläche beim Hochlager",3);
                return;
            }
            drill=Drill.Approach;drillTime=0;Velocity=Vector3.zero;
            waiting=true;trace.Clear();guide.Clear();
            ninaCatch=CatchMode.None;partnerSlide=0;
            Say("Nina geht vor   ·   Wenn sie rutscht, G drücken",2.4f);
            facing=BearingOf(new Vector3(6.12f-p.x,0,147.57f-p.z));
        }
        used=true;drillTime+=dt;
        if(cmd.r){
            if(drill==Drill.Approach){drill=Drill.Idle;Separate();return;}
            pendingRelease=true;Say("Erst wieder auf festem Schnee lösen");
        }
        if(drill==Drill.Approach){
            var dest=world.P(6.16f,147.57f);
            if(guest.x<p.x+.61f&&Abs(guest.z-p.z)<.73f){
                float side=guest.z>=p.z?1:-1;
                dest=world.P(p.x+.77f,p.z+.94f*side);
            }
            partnerYaw=BearingOf(dest-guest);
            var next=Vector3.MoveTowards(guest,dest,dt*1.49f);
            next.y=world.Height(next.x,next.z);
            if(Vector3.Distance(p,next)<.68f){
                var avoid=(next-p).normalized;
                next+=new Vector3(-avoid.z,0,avoid.x)*dt*1.43f;
                next.y=world.Height(next.x,next.z);
            }
            if(Abs(next.y-guest.y)>.14f||drillTime>10||(world.Deflect(next,.22f)-next).magnitude>.05f){
                drill=Drill.Idle;Say("Zu wenig Platz   ·   Gemeinsam näher an den Rand");return;
            }
            guest=next;
            if(RidgeWorld.Slide(guest)){
                drill=Drill.Slip;drillTime=0;drillSpeed=.46f;Impact(guest,5);Impact(p,4);
                toastTime=0;RegisterSlip();
            }
        }
        if(drill==Drill.Slip){
            tip="Nina rutscht   ·   G  Halt geben";
            drillSpeed=SlidingSpeed(drillSpeed,dt);
            guest=world.P(Min(10.51f,guest.x+dt*drillSpeed),guest.z);
            partnerSlide=Max(0,guest.x-6.12f);
            drillBend=Min(1,drillBend+dt*5);
            bool manual=cmd.g||cmd.gHold;
            if(manual||drillTime>=AutoTime||rope.distance>7.82f){
                ninaCatch=manual?CatchMode.Early:CatchMode.Assisted;
                drillTime=0;drill=Drill.Caught;catchLoad=1;
                Say(manual?"Nina gehalten   ·   G halten und stabilisieren":"Automatischer Halt   ·   G halten und stabilisieren",1.12f);
                Impact(p,4);Impact(guest,2);
            }
        }else if(drill==Drill.Caught){
            tip="G halten   ·   Nina stabilisieren";
            if((cmd.g||cmd.gHold)&&drillTime>.42f||drillTime>3.4f){
                drill=Drill.Rise;Say("Nina findet einen Tritt",1.25f);
            }
        }else if(drill==Drill.Rise){
            var v=world.P(5.26f,guest.z);
            partnerYaw=-95;guest=Vector3.MoveTowards(guest,v,dt*1.17f);
            guest.y=world.Height(guest.x,guest.z);
            drillBend=MoveTowards(drillBend,.3f,dt*2.6f);
            if(guest.x<5.32f){
                drill=Drill.Idle;catchLoad=0;drillBend=0;
                MarkTrail();Say("Nina steht   ·   2  Folgen      R  Lösen",2.4f);
            }
        }
        load=MoveTowards(load,catchLoad,dt*4.7f);
        brace=drillBend;activity=drill==Drill.Slip?"Rutscht":drill==Drill.Caught?"Sucht Halt":drill==Drill.Rise?"Steigt zurück":"Geht vor";
    }
}
