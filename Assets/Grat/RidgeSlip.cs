using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeGame {
    public enum CatchMode { None, Early, Assisted, Solo, Basin }
    public CatchMode catchMode;
    public float slideDistance;
    float slipAge,slipSpeed,caughtAt,slideImmunity;
    Vector3 slideOrigin;
    bool regaining;
    partial void SlideInput(Control cmd,float dt,ref bool used){
        if(phase!=Phase.Slide)return;
        used=true;
        if(catchMode==CatchMode.None){
            tip=paired?"G   ·   Halt anfordern":"G   ·   Tritt suchen";
            if(cmd.g||cmd.three){
                if(paired&&NinaStanding&&!rope.blocked&&rope.distance<8.02f)
                    Catch(CatchMode.Early,"Nina hält   ·   Mit A oder G zurück");
                else if(slideDistance<.97f&&world.Normal(p.x,p.z).y>.78f)
                    Catch(CatchMode.Solo,"Stand gefunden   ·   Mit A oder G zurück");
            }
        }else{
            tip=regaining?"Zum Stand zurück":"G   ·   Aufrichten      A   ·   Zurück";
            if(slipAge>caughtAt+.25f&&(cmd.g||cmd.gHold||cmd.move.x<-.3f||cmd.three))regaining=true;
        }
    }
    void Catch(CatchMode mode,string feedback){
        catchMode=mode;caughtAt=slipAge;
        if(paired&&mode!=CatchMode.Basin){catchLoad=1;Impact(guest,4);}
        slipSpeed=0;Impact(p,2);Say(feedback,1.55f);
        Debug.Log($"GRAT_CATCH {catchMode} {slideDistance:F2}m after {slipAge:F2}s");
    }
    partial void UpdateSlide(Control cmd,float dt){
        if(phase!=Phase.Slide){
            catchLoad=MoveTowards(catchLoad,0,dt*1.85f);
            load=MoveTowards(load,paired?rope.stress*.28f:0,dt*2.6f);
            if(phase!=Phase.Trail||seconds<slideImmunity)return;
            if(p.x>3.4f&&p.x<6.1f&&p.z>144&&p.z<151){
                tip="Glätte am Rand   ·   G zum Stabilisieren";
            }
            if(!RidgeWorld.Slide(p)||p.x>=6.95f)return;
            slideOrigin=world.P(5.64f,p.z);
            phase=Phase.Slide;slipAge=0;regaining=false;slipSpeed=.46f;
            slideDistance=0;catchMode=CatchMode.None;Velocity=Vector3.zero;
            RegisterSlip();Impact(p,5);Impact(guest,4);toastTime=0;
            if(paired&&helpTime>0&&NinaStanding)Catch(CatchMode.Early,"Nina hat dich   ·   A zum Zurücksteigen");
        }
        slipAge+=dt;
        if(catchMode==CatchMode.None){
            load=MoveTowards(load,1,dt*4.2f);
            facing=91;
            slipSpeed=SlidingSpeed(slipSpeed,dt);
            var next=world.P(Min(10.51f,p.x+slipSpeed*dt),p.z);
            if(paired)LimitRope(ref next,dt);
            p=next;slideDistance=Max(slideDistance,p.x-6.12f);
            if(paired&&NinaStanding&&!rope.blocked&&(slipAge>=AutoTime||rope.distance>7.88f))
                Catch(CatchMode.Assisted,"Nina bremst den Rutscher   ·   G zum Aufrichten");
            else if(p.x>=10.47f||slipAge>2.6f)Catch(CatchMode.Basin,"In der Mulde   ·   G zum Aufrichten");
        }else{
            load=MoveTowards(load,regaining?.35f:.9f,dt*2.3f);
            if(!regaining)return;
            facing=-90;
            var next=world.P(MoveTowards(p.x,slideOrigin.x,.93f*dt),p.z);
            if((world.Deflect(next,.23f)-next).sqrMagnitude>.0005f||Abs(next.y-p.y)>.12f){
                Say("Rückweg blockiert   ·   Letzter Stand über Esc");
                return;
            }
            p=next;
            if(Abs(p.x-slideOrigin.x)<.005f){
                phase=Phase.Trail;slideImmunity=seconds+1.6f;regaining=false;
                Say("Wieder auf festem Schnee",1.7f);
            }
        }
    }
}
