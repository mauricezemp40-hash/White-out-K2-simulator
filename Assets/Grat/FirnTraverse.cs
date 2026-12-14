using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed partial class RidgeGame {
    // At 45-70 degrees a climber stands on the slope. A vertical-wall
    // shoulder ray would miss the rock by a metre and lock the next move.
    public bool onSlope;
    float sincePick;
    bool SnowFace(Control cmd){
        var n=world.FloorNormal(p);
        bool stone=Abs(world.Height(p.x,p.z)-p.y)>.18f;
        var axis=Horiz(view.yaw);
        var check=p+axis*.55f;
        if(stone&&n.y>.804f)return false;
        if(n.y>.804f&&world.Height(check.x,check.z)-p.y<.49f)return false;
        if(n.y>.804f)n=world.Normal(check.x,check.z,.17f);
        if(n.y>.81f||n.y<.07f)return false;
        tip="F   ·   Im Steilhang einsteigen";
        if(!cmd.f&&(cmd.move.y<.35f||n.y>.703f||Dot(axis,-n)<.41f||world.AtLip(p)))return false;
        EnterSlope(n);return true;
    }
    void EnterSlope(Vector3 n){
        ResetReach();rockAge=0;goingDown=false;
        into=Flat(-n);onSlope=climbing=true;phase=Phase.Rock;
        facing=BearingOf(into);view.ToWall(facing,-13);
        rockStart=p;Velocity=zero;sincePick=handClock=holdAge=0;
        rockHand=limb=0;nextHold=p.y+2.5f;shelf=false;
        for(int i=0;i<2;i++){handTargets[i]=hero.Hand(i);footTargets[i]=hero.Shoe(i);}
        Say("W halten   ·   Steigen      A / D   Queren      G   Rasten",1.3f);
    }
    void SlopeMotion(Control cmd,float dt){
        var n=world.FloorNormal(p);
        if(cmd.f&&seconds>=blockRelease){
            if(n.y>.67f)StandAt(p);else Launch(-into*.36f);
            return;
        }
        if(cmd.abseil){
            var point=p+into*.8f;
            point.y=world.Height(point.x,point.z);
            if(point.y>p.y+.35f){
                onTop=onSlope=false;anchorStand=edgeOut=p;anchor=point+up*.09f;BeginLine();
            }else Say("Über dir fehlt ein Ankerpunkt");
            return;
        }
        if(n.y>.742f&&Distance(p,rockStart)>.62f){StandAt(p);return;}
        if(n.y<.84f)into=RotateTowards(into,Flat(-n),dt*3.1f,0);
        facing=BearingOf(into);goingDown=cmd.move.y<-.1f;
        hardness=RidgeWorld.Ease(.82f,.35f,n.y);
        if(RestOrReach(cmd,dt,true))return;
        if(cmd.move.sqrMagnitude<.01f){
            strength=MoveTowards(strength,100,dt*6);
            tip="WASD   Steigen      G   Rasten      E   Abseilen      F   Lösen";
            return;
        }
        var travel=(into*cmd.move.y+Cross(up,into)*cmd.move.x).normalized;
        float pace=Lerp(1.77f,.91f,hardness)*(cmd.run?1.21f:1)*(QuickGrip?1.19f:1);
        float rise=-Dot(n,travel)/Max(.1f,n.y);
        var q=p+travel*(pace*dt/Sqrt(1+rise*rise));
        if(!world.ContainsSurvey(q))return;
        q.y=world.Height(q.x,q.z);
        // Detect a separate wall before the torso can enter a boulder or serac.
        if(Physics.SphereCast(p+up*1.1f,.162f,travel,out var wall,.37f,RidgeWorld.Collision)
           &&wall.normal.y<.57f&&Dot(wall.normal,travel)<-.37f
           &&wall.point.y-world.Height(wall.point.x,wall.point.z)>.24f){
            var inward=Flat(-wall.normal);
            if(ContactBand(MountPoint(wall,inward),inward,out _,out _,out _)){
                Grab(wall);Say("Am Fels   ·   W steigen, A / D queren");return;
            }
        }
        // Survey slope and a boot's local support are different surfaces.
        // SnowFace accepts a low stone of up to .18 m. A stricter exit
        // threshold can strand the player on that very stone in all directions.
        float surface=world.Floor(q);
        // Keep the body on the continuous survey surface where the ankle
        // solver alone compensates for pebbles. Only raise it for an actual step.
        bool continuous=Distance(q,p)<=dt*pace*2.6f;
        float offset=surface-q.y;
        bool stepable=Abs(offset)<=.09f&&continuous;
        if(!stepable&&offset>=-.09f&&offset<=.208f&&Abs(surface-p.y)<=.24f){
            stepable=Distance(q,world.P(p.x,p.z))<=dt*pace*2.6f;
            if(stepable&&offset>.09f)q.y=surface;
        }
        if(!stepable){
            // Follow the top of a tilted boulder rather than the snow under it.
            var here=new Vector3(q.x,p.y+.32f,q.z);
            if(Ray(here,down,.65f,out var toe)&&toe.normal.y>.17f&&
               Abs(toe.point.y-p.y)<=dt*pace*1.95f+.017f){
                q=toe.point;stepable=true;
            }
        }
        if(!stepable||Physics.CheckCapsule(q+up*.65f,q+up*1.37f,.15f,RidgeWorld.CampMask)){
            if(cmd.move.y>.12f&&CatchUphill(travel))return;
            tip="Felsvorsprung   ·   Seitlich ausweichen";return;
        }
        if(paired)q=p+rope.Restrict(q-p);
        float step=Distance(q,p);p=q;
        climbMetres+=step;handClock+=step;sincePick+=step;
        strength=Max(0,strength-step*(1.39f+hardness*3.79f)*(cmd.run?1.55f:1));
        if(handClock>.42f){handClock-=.42f;limb=1-limb;freeSteps++;Impact(p,world.Icy(p)?17:12);}
        if(strength<.01f){autoRest=true;return;}
        tip=strength<24?"G halten   ·   Kraft sammeln":"G   Rasten      E   Abseilen      F   Lösen";
    }
}
