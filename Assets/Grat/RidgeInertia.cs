using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed partial class RidgeGame {
    public float sideWind,catchSpeed,catchTravel,landingLock;
    float springSpeed,springPull,stepShake,impactKick;
    Vector3 swingVelocity,catchOrigin;
    void Arrest(){
        // Keep tangential momentum. The first bend, not necessarily Nina,
        // is the pivot. Absorb the radial impulse in a damped spring.
        var radius=p+up*.91f-rope.points[1];
        var radial=radius.normalized;
        catchOrigin=p;catchSpeed=Velocity.magnitude;catchTravel=0;
        swingVelocity=ClampMagnitude(ProjectOnPlane(Velocity,radial)*.74f,5.7f);
        springSpeed=Max(0,Dot(radial,Velocity))*.68f;springPull=0;
        Velocity=swingVelocity;impactKick=Clamp01(catchSpeed*.076f);
    }
    void Pendulum(float dt){
        int ticks=Max(1,CeilToInt(dt/.008f));
        float sub=dt/ticks;
        var pivot=rope.points[1]-up*.91f;
        float room=Max(.04f,RidgeLink.Length-rope.distance+Distance(p,pivot));
        for(int j=0;j<ticks;j++){
            springSpeed+=(-134*springPull-14.3f*springSpeed)*sub;
            springPull=Clamp(springPull+springSpeed*sub,-.09f,.35f);
            var arm=p-pivot;float radius=Max(.05f,arm.magnitude);
            var unit=arm/radius;
            swingVelocity=ProjectOnPlane(swingVelocity+down*(9.81f*sub),unit);
            swingVelocity*=Exp(-sub*(1.14f+.09f*swingVelocity.magnitude));
            var step=arm+swingVelocity*sub;
            var goal=pivot+step.normalized*Min(room+.35f,radius+sub*springSpeed+Clamp(room+springPull-radius,-.09f,.09f)*sub*7);
            var delta=goal-p;
            if(delta.sqrMagnitude>1e-9f&&Physics.CapsuleCast(p+up*.32f,p+up*1.42f,.246f,delta.normalized,
                out var hit,delta.magnitude+.018f,RidgeWorld.CampMask)){
                swingVelocity=.43f*ProjectOnPlane(swingVelocity,hit.normal);
                delta=ClampMagnitude(delta,Max(0,hit.distance-.021f));
            }
            p+=delta;
            catchTravel=Max(catchTravel,Distance(p,catchOrigin));
            Velocity=swingVelocity+unit*springSpeed;
        }
        catchLoad=Clamp01(.67f+.29f*springPull+.022f*Velocity.sqrMagnitude);
    }
    float Crosswind(float dt){
        float open=world.real?RidgeWorld.Ease(1700,3490,p.y)*RidgeWorld.Ease(.89f,.56f,world.FloorNormal(p).y):0;
        float target=open*(.64f+stormAmount*.56f)*(.71f*Sin(seconds*.95f)+.64f*Sin(seconds*1.76f+.39f)+.24f*Sin(seconds*2.85f));
        if(world.real)target-=open*.61f*Sin(WindFrom*Deg2Rad);
        sideWind=Lerp(sideWind,target,1-Exp(-dt*2.4f));
        return sideWind;
    }
    void Absorb(float impulse){
        float compression=RidgeWorld.Ease(3.3f,11.4f,impulse);
        impactKick=Max(impactKick,compression);
        landingLock=.48f*compression;
        if(impulse>4.65f&&!reduceWind){
            for(int i=0;i<6;i++){
                float theta=i*PI/3;
                Stream(p+up*.056f,new Vector3(Sin(theta),.31f,Cos(theta))*(.54f+.98f*compression),
                    .28f+.55f*compression,.46f+.29f*compression,.21f);
            }
        }
    }
    float rush,runLens;
    void Response(float dt,bool snap){
        stepShake+=dt;
        impactKick=MoveTowards(impactKick,0,dt*1.67f);
        float roll=0;rush=0;
        if(!snap&&!reduceWind){
            float speed=Velocity.magnitude;
            float sway=phase==Phase.Hang?Dot(cam.transform.right,swingVelocity)*.86f:sideWind*1.59f;
            roll=sway+.44f*impactKick*Sin(stepShake*31);
            cam.transform.rotation*=Quaternion.Euler(impactKick*1.55f*Sin(stepShake*23),0,-roll);
            float running=world.real&&!climbing&&!view.panorama&&!Airborne?RidgeWorld.Ease(3,5.3f,speed):0;
            runLens=Lerp(runLens,running,1-Exp(-dt*6));
            if(!Airborne&&world.real){
                rush=runLens*4.1f;cam.fieldOfView+=rush;
                cam.transform.rotation*=Quaternion.Euler((hero.StrideLift-.016f)*runLens*3,0,hero.sway*runLens*.29f);
            }
            if(Airborne){rush=Clamp(speed-4,0,14)*.61f;cam.fieldOfView+=rush;}
        }
    }
}
