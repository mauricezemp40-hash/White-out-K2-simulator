using UnityEngine;
using static UnityEngine.Mathf;

sealed class RidgeCamera {
    public float yaw,pitch=2,zoom,shoulder=1,obstructed;
    public bool close,panorama;
    float returnAngle,returnPitch,framing;
    public void SummitView(Vector3 p){
        if(panorama){
            ToWall(returnAngle,returnPitch);
            return;
        }
        returnAngle=yaw;returnPitch=pitch;
        var difference=land.sites[6]-p;
        float flat=new Vector2(difference.x,difference.z).magnitude;
        if(flat<135)ToWall(141,16.5f);
        else ToWall(Atan2(difference.x,difference.z)*Rad2Deg,Clamp(12-Atan2(difference.y,flat)*Rad2Deg,-48,5));
        panorama=true;
    }
    float range=9.6f,height=2.95f,distance=9.6f,side=.75f,manual;
    public float oblique;
    float turnTime,turnDuration,turnDelta,tiltDelta;
    float TurnWeight=>turnTime>0?SmoothStep(0,1,turnTime/turnDuration):0;
    public float anchorTime=>manual;
    readonly Camera cam;
    readonly RidgeWorld land;
    public RidgeCamera(Camera c, RidgeWorld w){
        cam=c;land=w;
        c.fieldOfView=56;c.nearClipPlane=.052f;
        c.farClipPlane=w.real?31000:13400;
    }
    public void Set(float angle,float elevation){
        panorama=false;yaw=angle;pitch=elevation;manual=.93f;turnTime=0;
    }
    public void ToWall(float angle,float elevation){
        // Steering remains independent of the short cinematic arc. A new
        // transition starts at the actual rendered orientation, even on abort.
        panorama=false;
        float weight=TurnWeight;
        turnDelta=DeltaAngle(angle,yaw+turnDelta*weight);
        tiltDelta=pitch+tiltDelta*weight-elevation;
        turnTime=turnDuration=.28f+.66f*Abs(turnDelta)/180;
        yaw=angle;pitch=elevation;manual=.93f;
    }
    public void Rotate(Vector2 motion,float dt){
        manual-=dt;
        if(motion.sqrMagnitude>.001f){
            panorama=false;
            yaw+=motion.x;pitch=Clamp(pitch-motion.y,-55,73);manual=1.12f;
        }
    }
    public void Look(Vector3 p,bool climbing,bool descend,float dt,bool snap=false){
        bool band=p.x>19&&p.x<47&&p.z>83&&p.z<115;
        bool wide=p.z<22||p.z>132&&(!land.real||Vector3.Distance(p,land.sites[0])<19);
        float fov=close?47:climbing?50:band?54:wide?56:53;
        float desired=close?4.12f:climbing?5.22f:band?5.77f:wide?9.63f:7.62f;
        float focus=close?1.26f:climbing?(descend?.85f:1.25f):band?1.72f:wide?(land.real?3.33f:2.97f):2.13f;
        if(land.real&&!climbing){
            desired=close?3.28f:5.36f;focus=close?1.31f:1.81f;
            // Maintain character height when looking up, with less wide-angle
            // distortion at the sides of the valley.
            float vista=close?0:RidgeWorld.Ease(0,-12,pitch)*RidgeWorld.Ease(93,14,Vector3.Distance(p,land.sites[0]));
            fov=close?53:Lerp(60,51.5f,vista);
            desired+=1.23f*vista;focus+=.07f*vista;
        }
        if(panorama&&!climbing){desired=8.1f;focus=2.08f;fov=45;}
        if(!close&&!climbing)desired=Clamp(desired+zoom,land.real?3.33f:4.7f,11);
        float blend=snap?1:1-Exp(-dt*10);
        range=Lerp(range,desired,blend);
        height=Lerp(height,focus,blend);
        side=Lerp(side,shoulder*(climbing?.67f:land.real?(close?.52f:.26f):band?.46f:.82f),blend);
        cam.fieldOfView=Lerp(cam.fieldOfView,fov,blend);
        oblique=Lerp(oblique,climbing?-shoulder*(descend?16:7):0,blend);
        turnTime=snap?0:Max(0,turnTime-dt);
        float w=TurnWeight;
        float overhead=Clamp01(Abs(turnDelta)/152)*4*w*(1-w);
        Quaternion q=Quaternion.Euler(Clamp(pitch+tiltDelta*w+overhead*24,-55,76),yaw+oblique+turnDelta*w,0);
        Vector3 target=p+Vector3.up*height;
        Vector3 pivot=p+Vector3.up*1.42f;
        Vector3 wanted=target+q*new Vector3(side,0,-range*(1-.24f*overhead));
        Vector3 offset=wanted-pivot;
        float free=Clearance(pivot,offset,q);
        if(free<offset.magnitude-.6f){
            Vector3 initial=offset;
            for(int i=1;i<=4;i++){
                Vector3 shifted=initial-q*Vector3.right*side*.85f+Vector3.up*(i*.44f);
                if(band)shifted.x-=i*.78f;
                shifted=shifted.normalized*initial.magnitude;
                float alt=Clearance(pivot,shifted,q);
                if(alt>free+.35f){offset=shifted;free=alt;}
                if(free>=offset.magnitude-.1f)break;
            }
        }
        if(!snap){
            Vector3 prev=cam.transform.position-pivot;
            // Damp sudden jumps between the lateral clearance probes.
            if(Vector3.Angle(prev,offset)>dt*320){
                Vector3 limited=Vector3.RotateTowards(prev.normalized,offset.normalized,dt*320*Deg2Rad,0)*offset.magnitude;
                float space=Clearance(pivot,limited,q);
                if(space>=Min(free*.61f,2.4f)){offset=limited;free=space;}
            }
        }
        obstructed=free<offset.magnitude*.68f?obstructed+dt:0;
        if(snap||free<distance)distance=free;
        else distance=Lerp(distance,free,1-Exp(-dt*4.7f));
        Vector3 placed=pivot+offset.normalized*Max(.12f,distance);
        float floor=land.Floor(placed);
        if(floor<target.y+1.1f&&placed.y<floor+.28f)placed.y=floor+.28f;
        var aim=Vector3.Lerp(p+Vector3.up*1.06f,target,Clamp01((distance-1.4f)/(range-1.4f)))+q*Vector3.right*side*Min(1,distance/range);
        var rotation=Quaternion.LookRotation(aim-placed,Vector3.up);
        // A slope or tent can push the camera upward, changing the pitch.
        // Compose against the actual lens position after resolving collision.
        bool facingPeak=panorama&&(land.sites[6]-p).sqrMagnitude>135*135;
        framing=Lerp(framing,facingPeak?1:0,blend);
        if(framing>.001f){
            Vector3 toPeak=land.sites[6]-placed;
            float altitude=Atan2(toPeak.y,new Vector2(toPeak.x,toPeak.z).magnitude)*Rad2Deg;
            float correction=Clamp(altitude-cam.fieldOfView*.322f-Asin(Clamp((rotation*Vector3.forward).y,-1,1))*Rad2Deg,0,15);
            rotation*=Quaternion.Euler(-correction*framing*(1-w),0,0);
        }
        cam.transform.SetPositionAndRotation(placed,rotation);
    }
    float Clearance(Vector3 origin,Vector3 delta,Quaternion rot){
        float len=delta.magnitude;
        if(Physics.SphereCast(origin,.21f,delta.normalized,out var hit,len,RidgeWorld.CampMask))len=Max(.18f,hit.distance-.09f);
        for(int j=0;j<4;j++){
            Vector3 start=origin+rot*new Vector3((j%2-.5f)*.2f,(j/2-.5f)*.126f,0);
            if(Physics.Raycast(start,delta.normalized,out hit,len,RidgeWorld.CampMask))len=Max(.16f,hit.distance-.1f);
        }
        return len;
    }
    public float FrameHeight(RidgeBody b){
        return Abs(cam.WorldToViewportPoint(b.Hood).y-cam.WorldToViewportPoint(b.root.position).y);
    }
}
