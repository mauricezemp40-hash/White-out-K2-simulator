using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeGame {
    // Other climbers work lateral traverses. Their tracks are deliberately short
    // and independent of both the expedition objectives and the player's trail.
    sealed class Traverse {
        public readonly Vector3 center;
        public Vector3[] steps;
        public bool surveyed;
        public float start;
        public Traverse(Vector3 location){center=location;}
    }
    Traverse[] crossings;
    Traverse inSight;
    RidgeBody firstScout,secondScout;
    LineRenderer cord;
    readonly Vector3[] slack=new Vector3[13];
    float nextLook,scoutDuck;
    void SurveyCrossing(Traverse visit){
        visit.surveyed=true;
        float best=-100;
        var scratch=new Vector3[97];
        for(int n=0;n<18;n++){
            float yaw=Deg2Rad*(n%3==0?84:n%3==1?60:111);
            var side=new Vector3(Sin(yaw),0,Cos(yaw));
            var along=new Vector3(-side.z,0,side.x);
            float offset=((n/3+1)/2)*(n/3%2==0?4:-4);
            int stretch=0;
            for(int k=0;k<scratch.Length;k++){
                float d=(k-48)*.58f;
                var q=visit.center+side*d+along*(offset+Sin(d*.16f)*1.15f);
                q.y=world.Height(q.x,q.z);
                if(world.AtLip(q)||Physics.CheckCapsule(q+Vector3.up*.47f,q+Vector3.up*1.61f,.375f,RidgeWorld.CampMask)){
                    stretch=0;continue;
                }
                float ground=world.Floor(q);
                if(Abs(ground-q.y)>.16f){stretch=0;continue;}
                q.y=ground;
                if(stretch>0&&Abs(scratch[k-1].y-q.y)>.24f)stretch=0;
                scratch[k]=q;stretch++;
                float weight=stretch-.81f*Abs(offset)-.55f*Abs(k-stretch*.5f-48);
                if(stretch<33||weight<=best)continue;
                best=weight;
                visit.steps=new Vector3[stretch];System.Array.Copy(scratch,k+1-stretch,visit.steps,0,stretch);
            }
            if(best>78)break;
        }
        if(test)Debug.Log("K2_CROSSING "+visit.center+" steps "+(visit.steps?.Length??0));
    }
    void OtherClimbers(float dt,bool snap){
        if(!world.real)return;
        if(crossings==null){
            crossings=new Traverse[]{
                new(world.P(world.sites[0].x+43,world.sites[0].z+78)),
                new(world.P(10860,2026)),new(world.P(11870,2733)),
                new(world.P(12702,3633)),new(world.P(13148,4360)),
                new(world.P(10446,1810)),new(world.P(11394,2310)),new(world.P(12263,3127)),
                new(world.P(12947,4076)),new(world.P(12674,5040)),
                new(world.P(12548,5208)),new(world.P(12262,5560)),new(world.P(12033,6181))};
        }
        if(snap||seconds>=nextLook){
            nextLook=seconds+1;
            Traverse next=null;
            float range=213*213;
            foreach(var site in crossings){
                float distance=(p-site.center).sqrMagnitude;
                if(distance>range)continue;
                if(!site.surveyed)SurveyCrossing(site);
                if(site.steps!=null){next=site;range=distance;}
            }
            if(next!=inSight){
                inSight=next;
                if(next!=null){
                    if(firstScout==null){
                        firstScout=new RidgeBody(world,false);secondScout=new RidgeBody(world,false);
                        firstScout.Suit(2);secondScout.Suit(0);
                        firstScout.root.name="Vorstieg · Erkundung";secondScout.root.name="Nachstieg · Erkundung";
                        cord=Kit.Cord(world.root,slack,.024f,new Color(.94f,.24f,.042f));
                    }
                    next.start=seconds;
                }
                if(firstScout!=null){
                    firstScout.root.gameObject.SetActive(next!=null);
                    secondScout.root.gameObject.SetActive(next!=null);
                    cord.enabled=next!=null;
                }
                snap=true;
            }
        }
        if(inSight==null)return;
        var trail=inSight.steps;
        float span=trail.Length-1-9;
        bool warned=burstAge> .21f&&burstAge<FallTime+.52f&&
            (runout-inSight.center).sqrMagnitude<60*60;
        scoutDuck=MoveTowards(scoutDuck,warned?1:0,dt*3.67f);
        inSight.start+=scoutDuck*dt;
        float elapsed=seconds-inSight.start;
        float period=span*.51f+15;
        float pass=Repeat(elapsed,2*period);
        bool ahead=pass<period;
        float shift=Min(span,(ahead?pass:pass-period)/.51f);
        float offset=ahead?shift:span-shift;
        void March(RidgeBody climber,float at){
            int a=Min(FloorToInt(at),trail.Length-2);
            var boot=Vector3.Lerp(trail[a],trail[a+1],at-a);
            var direction=(trail[a+1]-trail[a])*(ahead?1:-1);
            float yaw=Atan2(direction.x,direction.z)*Rad2Deg;
            if(shift>=span)yaw+=42*Sin(elapsed*.38f);
            if(snap)climber.Reset(boot,yaw);
            float gaze=LerpAngle(yaw+11*Sin(.84f*elapsed),BearingOf(breakPoint-boot),scoutDuck);
            int last=climber.footfalls;
            climber.Walk(boot,yaw,gaze,scoutDuck,dt,false);
            climber.Duck(scoutDuck);
            if(!snap&&last!=climber.footfalls&&tracks!=null&&(boot-p).sqrMagnitude<36*36){
                stageSound.Play(boot,7,.55f,quiet||test&&!audition);
                var contact=climber.Shoe(climber.lastBoot);
                tracks.Stamp(contact,yaw+(climber.lastBoot*2-1)*6,.66f);
            }
            climber.UseLine(true,dt);
            if(!warned&&climber==firstScout&&(boot-p).sqrMagnitude<13*13)
                climber.Greet(1,elapsed);
        }
        March(firstScout,offset+9);March(secondScout,offset);
        var start=firstScout.Attach(secondScout.Harness);
        var end=secondScout.Attach(start);
        for(int j=0;j<slack.Length;j++){
            float u=j/(slack.Length-1f);
            var point=Vector3.Lerp(start,end,u);
            point.y=Max(world.Height(point.x,point.z)+.052f,point.y-Sin(PI*u)*(.63f+.068f*Cos(seconds*2.9f)));
            slack[j]=point;
        }
        cord.SetPositions(slack);
    }
}
