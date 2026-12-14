using UnityEngine;
using System.Collections.Generic;
using System.IO;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

// In metres. The lower end of each relaxed arm or leg points down the local Y axis.
sealed partial class RidgeBody {
    sealed class Part {
        public string name;
        public Vector3 origin;
        public Mesh mesh;
    }
    static List<Part> library;
    readonly Dictionary<string,Transform> bones=new();
    readonly Transform[] thighs=new Transform[2],calves=new Transform[2],boots=new Transform[2],
        uppers=new Transform[2],elbows=new Transform[2],mitts=new Transform[2],tools=new Transform[2];
    readonly Vector3[] planted=new Vector3[2],fromFoot=new Vector3[2],toFoot=new Vector3[2],lastHand=new Vector3[2];
    readonly Quaternion[] ankle=new Quaternion[2];
    readonly Transform torso,head,belt,pack;
    readonly Material cloth;
    public bool equipped;
    public float chop,restSwing;
    public int pickSide;
    int lastShell=-1;
    public void Suit(int index){
        if(index==lastShell)return;
        lastShell=index;
        cloth.SetFloat("_Shell",index);
    }
    readonly RidgeWorld terrain;
    public readonly Transform root;
    public Vector3 Harness=>belt.TransformPoint(.04f,.035f,-.158f);
    public Vector3 Attach(Vector3 target){
        var v=belt.InverseTransformPoint(target);v.y=0;
        var dir=v.normalized;
        return belt.TransformPoint(dir.x*.224f,.03f,dir.z*.17f);
    }
    public void Fasten(float amount){
        var target=Vector3.Lerp(Hand(1),belt.TransformPoint(.127f,.033f,.166f),amount);
        Arm(1,target,root.rotation*Quaternion.Euler(-45,0,0),false,true);
    }
    public void Steady(float bend,bool sliding){
        for(int j=0;j<2;j++){
            float s=j*2-1;
            var reach=sliding?new Vector3(.37f*s,-.34f+.145f*s,.21f):new Vector3(-s*.162f,-.39f,.41f);
            var dest=Vector3.Lerp(Hand(j),Shoulder(j)+root.rotation*reach,bend);
            Arm(j,dest,root.rotation*Quaternion.Euler(-54,82*s,0),false,true);
            if(sliding){
                var target=TerrainFoot(root.position+root.right*(s*.18f)+root.forward*(s*.33f),out var q);
                Leg(j,Vector3.Lerp(Shoe(j),target,bend),q*Quaternion.Euler(8,7*s,0));
            }
        }
    }
    public Vector3 Hood=>head.TransformPoint(0,.22f,0);
    public Vector3 Shoulder(int hand)=>torso.TransformPoint((hand*2-1)*.254f,.451f,0);
    public Vector3 Tip(int i)=>tools[i].TransformPoint(TipOffset);
    public Vector3 Shoe(int i)=>boots[i].position;
    public static Quaternion BootRotation(int j)=>Quaternion.Euler(-7,(2*j-1)*7,0);
    public static readonly Vector3 Crampon=new Vector3(0,-.111f,.253f);
    public Vector3 Toe(int i)=>boots[i].TransformPoint(Crampon);
    public Vector3 Hand(int i)=>mitts[i].position;
    public static readonly Vector3 TipOffset=new(0,.346f,.19f);
    public const float Upper=.335f,Lower=.332f,Thigh=.409f,Calf=.411f;
    public const float ChestHeight=1.387f;
    public const float Reach=.658f;
    public float yaw,lean;
    public int movingFoot=-1;
    public int footfalls,lastBoot;
    public float sway,packLean;
    public float obscuring;
    float bundle;
    public void UseLine(bool linked,float dt){
        bundle=MoveTowards(bundle,linked?1:0,dt*2.81f);
        cloth.SetFloat("_Linked",bundle);
    }
    public void Fade(float mask,float dt){
        obscuring=MoveTowards(obscuring,mask,dt*9);
        cloth.SetFloat("_Occlusion",obscuring);
    }
    float step,weight,breathe,clock,stepSeconds=.36f;
    float turnLean,runBlend,carriedPhase,bob;
    public float StrideLift=>bob;
    public Vector3 Mouth=>head.TransformPoint(0,.067f,.147f);
    public Vector3 Look=>head.forward;
    public float fatigue,windLean,cold;
    public Transform bridge;
    public float bridgeLength;
    public float railPose;
    float bodySpeed,braking,gradeSmooth,idleShift,stepGrade,loadSpring;
    float breathPhase,headTurn,ruckRoll;
    public int rungSteps;
    public float maxRungError;
    Vector3 ProjectBoot(Vector3 goal,out Quaternion sole){
        if(bridge&&bridgeLength>.1f){
            var local=bridge.InverseTransformPoint(goal);
            if(local.z>=-.08f&&local.z<=bridgeLength+.08f&&Abs(local.x)<.48f){
                float gap=bridgeLength/Ceil(bridgeLength/.276f);
                float front=Sign(Dot(root.forward,bridge.forward));
                float rung=(Floor((local.z+.062f*front)/gap)+.5f)*gap;
                local.z=Clamp(rung,.5f*gap,bridgeLength-.5f*gap)-.062f*front;
                local.x=Clamp(local.x,-.163f,.163f);
                local.y=.117f;
                sole=Quaternion.FromToRotation(up,bridge.up)*root.rotation;
                return bridge.TransformPoint(local);
            }
        }
        return TerrainFoot(goal,out sole);
    }
    float support,hipLevel=.9f,shoulderTurn,packSwing;
    Quaternion liftFrom;
    Vector3 lastPos;
    public bool isGuest;
    public RidgeBody(RidgeWorld land,bool partner){
        terrain=land;isGuest=partner;clock=partner?2.2f:0;
        root=Kit.Node(land.root,partner?"Nina · Training":"Bergsteiger",zero);
        if(library==null||!library[0].mesh)LoadParts();
        cloth=new Material(Resources.Load<Shader>("Sewn"));
        cloth.SetFloat("_Guest",partner?1:0);
        foreach(var node in library){
            var t=Kit.Node(root,node.name,node.origin);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=node.mesh;
            var r=t.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=cloth;
            bones.Add(node.name,t);
        }
        head=bones["Hood"];torso=bones["Chest"];belt=bones["Belt"];pack=bones["Pack"];
        for(int j=0;j<2;j++){
            string s=j==0?"L":"R";
            thighs[j]=bones["Thigh"+s];calves[j]=bones["Calf"+s];boots[j]=bones["Boot"+s];
            uppers[j]=bones["Upper"+s];elbows[j]=bones["Fore"+s];mitts[j]=bones["Glove"+s];tools[j]=bones["Axe"+s];
        }
    }
    static void LoadParts(){
        library=new();
        using var stream=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("GratRig").bytes));
        Vector3 Read()=>new(stream.ReadSingle(),stream.ReadSingle(),stream.ReadSingle());
        int version=stream.ReadInt32(),count=stream.ReadInt32();
        if(version!=2||count!=18)throw new InvalidDataException("GratRig");
        for(int j=0;j<count;j++){
            string name=stream.ReadString();Vector3 pivot=Read();
            int nv=stream.ReadInt32(),nf=stream.ReadInt32();
            Vector3[] v=new Vector3[nv];Color32[] c=new Color32[nv];int[] tri=new int[nf*3];
            for(int i=0;i<nv;i++){
                v[i]=Read();
                c[i]=new Color32(stream.ReadByte(),stream.ReadByte(),stream.ReadByte(),stream.ReadByte());
            }
            for(int i=0;i<tri.Length;i++)tri[i]=stream.ReadInt32();
            var mesh=new Mesh{name=name,vertices=v,colors32=c,triangles=tri};
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            library.Add(new Part{name=name,origin=pivot,mesh=mesh});
        }
    }
    // Exact two-link solution with an anatomical pole, a small extension reserve,
    // and a stable plane if target and pole coincide.
    static Vector3 Solve(Transform a,Transform b,Vector3 socket,Vector3 target,Vector3 pole,
                         Quaternion basis,float len1,float len2){
        Vector3 d=target-socket;float length=Clamp(d.magnitude,.041f,len1+len2-.002f);
        d=d.sqrMagnitude>.0001f?d.normalized:down;
        Vector3 side=ProjectOnPlane(pole,d);
        if(side.sqrMagnitude<.0001f)side=ProjectOnPlane(basis*right,d);
        float span=(length*length+len1*len1-len2*len2)/(2*length);
        Vector3 joint=socket+span*d+Sqrt(Max(0,len1*len1-span*span))*side.normalized;
        Vector3 end=socket+length*d;
        a.SetPositionAndRotation(socket,Quaternion.FromToRotation(basis*down,joint-socket)*basis);
        b.SetPositionAndRotation(joint,Quaternion.FromToRotation(basis*down,end-joint)*basis);
        return end;
    }
    void Leg(int j,Vector3 foot,Quaternion q){
        int s=j*2-1;
        Vector3 start=belt.TransformPoint(s*.113f,.004f,0);
        Vector3 end=Solve(thighs[j],calves[j],start,foot,root.forward+root.right*(s*.23f),root.rotation,Thigh,Calf);
        boots[j].SetPositionAndRotation(end,q);
    }
    void Arm(int j,Vector3 grip,Quaternion orient,bool holding,bool working){
        int s=j*2-1;
        var pole=torso.right*s*.66f-torso.forward*(working?.44f:1f)-up*(working?1.05f:.25f);
        var wrist=Solve(uppers[j],elbows[j],Shoulder(j),grip,pole,torso.rotation,Upper,Lower);
        mitts[j].SetPositionAndRotation(wrist,orient);
        if(holding)tools[j].SetPositionAndRotation(wrist,orient);
        else tools[j].SetPositionAndRotation(pack.TransformPoint(.189f*s,.169f,-.135f),pack.rotation*Quaternion.Euler(0,s*78,-s*4));
    }
    public void Reset(Vector3 p,float angle){
        root.position=lastPos=p; yaw=angle;root.rotation=Quaternion.Euler(0,yaw,0);
        braking=bodySpeed=gradeSmooth=idleShift=stepGrade=railPose=loadSpring=headTurn=ruckRoll=0;
        movingFoot=-1;weight=step=support=shoulderTurn=packSwing=turnLean=runBlend=carriedPhase=bob=0;hipLevel=.90f;
        for(int i=0;i<2;i++){
            planted[i]=TerrainFoot(p+root.right*((i*2-1)*.133f)+root.forward*(i==0?.084f:-.09f),out ankle[i]);
        }
        Walk(p,angle,angle,0,.01f,false);
    }
    Vector3 TerrainFoot(Vector3 p,out Quaternion q){
        var n=terrain.FloorNormal(p);
        float y=terrain.Floor(p);
        q=Quaternion.RotateTowards(Quaternion.identity,Quaternion.FromToRotation(up,n),29)*root.rotation;
        return new Vector3(p.x,Clamp(y,root.position.y-.25f,root.position.y+.26f)+.116f,p.z);
    }
    public void Walk(Vector3 p,float angle,float gaze,float brace,float dt,bool band){
        clock+=dt;
        var velocity=(p-lastPos)/Max(.0001f,dt);
        lastPos=root.position=p;
        float speed=Min(7,ProjectOnPlane(velocity,up).magnitude);
        // Delayed pack acceleration and a short rearward counter lean on braking.
        braking=Lerp(braking,Clamp((speed-bodySpeed)*3.2f,-5,3.7f),1-Exp(-dt*11));
        bodySpeed=Lerp(bodySpeed,speed,1-Exp(-dt*7));
        railPose=MoveTowards(railPose,bridge?1:0,dt*3.5f);
        weight=MoveTowards(weight,Clamp01(speed*.8f),dt*4.2f);
        float turn=Clamp(DeltaAngle(yaw,angle)*.34f,-11,11)*Clamp01(speed/2.48f);
        turnLean=Lerp(turnLean,turn,1-Exp(-dt*9));
        yaw=MoveTowardsAngle(yaw,angle,dt*335);
        root.rotation=Quaternion.Euler(0,yaw,0);
        var f=root.forward;var r=root.right;
        float incline=bridge?Dot(f,bridge.forward)*bridge.forward.y*.32f:Clamp(terrain.Floor(p+.32f*f)-p.y,-.19f,.21f);
        gradeSmooth=Lerp(gradeSmooth,incline,1-Exp(-dt*11));
        float grade=gradeSmooth;
        runBlend=MoveTowards(runBlend,RidgeWorld.Ease(2.72f,4.85f,speed),dt*5.65f);
        float sprint=runBlend;
        float travel=Clamp01(speed/2.7f);
        lean=MoveTowards(lean,4+grade*49+weight*5+brace*20+8.9f*sprint+braking+fatigue*4.4f+cold*2.8f,dt*73);
        packLean=Lerp(packLean,lean,1-Exp(-dt*8));
        breathPhase+=dt*(2.08f+1.66f*weight+1.26f*fatigue);
        breathe=Sin(breathPhase);
        float idle=(1-weight)*(1-brace)*(1-railPose);
        idleShift=Lerp(idleShift,idle*(Sin(clock*.91f)+.41f*Sin(clock*1.83f))*.72f,1-Exp(-dt*3.1f));
        headTurn=Lerp(headTurn,Clamp(DeltaAngle(yaw,gaze),-51,51),1-Exp(-dt*9));
        Vector3 forwardIntent=ClampMagnitude(ProjectOnPlane(velocity,up),5.76f);
        float time=Lerp(Lerp(.428f,.298f,Clamp01((speed-1.05f)/1.63f)),.227f,sprint);
        time*=1-.13f*Abs(grade)/.21f;
        if(bridge&&speed>.47f){
            var gap=bridgeLength/Ceil(bridgeLength/.276f);
            time=Clamp(gap*(speed>1.48f?2:1)/speed,.19f,.45f);
        }else if(speed>3.35f) time=Min(time,1.177f/speed);
        time=Max(.187f,time);
        float lead=Min(.32f,speed*time*Lerp(.406f,.267f,sprint))*(1-.34f*brace);
        float track=Lerp(.134f,.091f,travel)-.013f*sprint+.025f*brace;
        Vector3 Ahead(int j,float t){
            int sign=j*2-1;
            Vector3 goal=p+sign*r*track+forwardIntent*t+f*(lead-sign*.047f*(1-weight));
            var y=terrain.Floor(goal);
            if(!bridge&&(Abs(y-p.y)>.36f||terrain.FloorNormal(goal).y<.69f))goal=p+sign*r*.127f+f*lead*.66f;
            var placement=ProjectBoot(goal,out var targetAngle);
            ankle[j]=Quaternion.Slerp(liftFrom,targetAngle,SmoothStep(0,1,step));
            return placement;
        }
        if(movingFoot<0){
            float largest=speed<.24f?.143f:.184f;
            for(int j=0;j<2;j++){
                int sign=j*2-1;
                var refPoint=p+sign*r*.135f+forwardIntent*.071f-f*(sign*.049f*(1-weight));
                refPoint=ProjectBoot(refPoint,out var q);
                float err=Distance(planted[j],refPoint);
                if(speed>.86f&&j==lastBoot&&footfalls>0)continue;
                  if(err>largest){
                    largest=err;movingFoot=j;step=0;
                    stepSeconds=speed<.35f?.244f:time;
                    liftFrom=ankle[j];fromFoot[j]=boots[j].position;toFoot[j]=Ahead(j,stepSeconds);
                }
            }
        }
        if(movingFoot>=0){
            int j=movingFoot;
            float advance=step+(dt+carriedPhase)/stepSeconds;
            carriedPhase=Clamp((advance-1)*stepSeconds,0,dt);
            step=Min(1,advance);
            var destination=Ahead(j,stepSeconds*(1-step));
            toFoot[j]=MoveTowards(toFoot[j],destination,dt*5.2f);
            float arch=Sin(step*PI);
            float swing=Lerp(step,SmoothStep(0,1,step),.84f);
            float pickup=Sin(PI*Pow(step,.81f+.19f*sprint));
            float heightChange=toFoot[j].y-fromFoot[j].y;
            float clearance=.099f+.113f*sprint+.27f*Max(0,heightChange)+.083f*Abs(heightChange)+.021f*railPose;
            stepGrade=Lerp(stepGrade,Clamp(heightChange,-.19f,.19f),1-Exp(-dt*12));
            var swingArc=up*(pickup*clearance)-f*(arch*(1-step)*.59f*sprint)+r*((j*2-1)*.027f*arch);
            planted[j]=Vector3.Lerp(fromFoot[j],toFoot[j],swing)+swingArc;
            if(step>=1){
                if(bridge)toFoot[j]=planted[j]=ProjectBoot(destination,out ankle[j]);
                lastBoot=j;movingFoot=-1;footfalls++;
            }
        }else{
            carriedPhase=0;
        }
        float phase=movingFoot<0?1:step;
        float supportTarget=(movingFoot==0?1:movingFoot==1?-1:0)*Sin(phase*PI)*weight;
        support=Lerp(support,supportTarget,1-Exp(-dt*24));
        // The load passes from the planted heel over the toe. At running
        // speed toe-off occurs before the next boot touches down.
        float toeOff=sprint*RidgeWorld.Ease(.43f,.83f,phase);
        float flight=toeOff*(1-RidgeWorld.Ease(.87f,1,phase));
        float bounce=weight*(.036f*Sin(phase*PI)+.065f*flight-.032f*sprint*Sin(phase*PI));
        bob=Lerp(bob,bounce,1-Exp(-dt*29));
        float loadStep=Pow(Max(0,Cos(phase*PI)),5)*weight;
        loadSpring=Lerp(loadSpring,loadStep*(.024f+.021f*sprint)+weight*.12f*Max(0,-stepGrade),1-Exp(-dt*37));
        float height=.872f-brace*.159f+bob+.018f*(1-weight)-loadSpring-.05f*railPose;
        for(int j=0;j<2;j++){
            Vector3 d=planted[j]-(p+r*((j*2-1)*.113f));
            float floor=d.y+Sqrt(Max(.37f,.813f*.813f-d.x*d.x-d.z*d.z));
            if(movingFoot!=j)floor+=toeOff*.29f;
            height=Min(height,floor);
        }
        hipLevel=Lerp(hipLevel,Max(.674f,height),1-Exp(-dt*26));
        height=hipLevel;
        float stride=Dot(planted[0]-planted[1],f);
        sway=Lerp(sway,Clamp(stride*1.45f,-1,1)*weight,1-Exp(-dt*21));
        shoulderTurn=Lerp(shoulderTurn,sway*(7.6f+5*sprint),1-Exp(-dt*24));
        packSwing=Lerp(packSwing,shoulderTurn,1-Exp(-dt*10));
        float balance=railPose*(5.2f*Sin(phase*PI)*Sign(support)+1.85f*Sin(clock*4.45f));
        float sideTilt=windLean*5.6f+idleShift*2.4f+balance;
        ruckRoll=Lerp(ruckRoll,-support*5.7f-brace*5-.69f*turnLean-sideTilt,1-Exp(-dt*10.6f));
        var pelvis=p+up*height+r*(.048f*support+.0024f*turnLean+.038f*idleShift+.0017f*balance)-f*(.025f*weight);
        belt.SetPositionAndRotation(pelvis,root.rotation*Quaternion.Euler(-grade*12,sway*9+2.7f*idleShift,-support*4.5f-.27f*turnLean-idleShift*2));
        torso.SetPositionAndRotation(pelvis+up*(.03f+(.005f+.004f*fatigue)*breathe),root.rotation*Quaternion.Euler(lean+1.12f*breathe-35*bob,-shoulderTurn+(band?16:0)+idleShift*3.2f,-support*4-brace*8-turnLean-sideTilt));
        pack.SetPositionAndRotation(torso.TransformPoint(0,.062f,-.163f),root.rotation*Quaternion.Euler(packLean-bob*23+loadSpring*26,-packSwing+idleShift*2,ruckRoll));
        head.SetPositionAndRotation(torso.TransformPoint(0,.641f,.027f),root.rotation*Quaternion.Euler(lean*.28f+breathe*.86f+railPose*25+cold*9+idle*1.62f*Sin(clock*.67f)+Max(0,-grade)*28,headTurn+3.6f*idleShift,-turnLean*.41f-.5f*sideTilt));
        for(int j=0;j<2;j++){
            int s=j*2-1;
            bool released=j!=movingFoot&&(movingFoot>=0||j!=lastBoot);
            float heel=released?RidgeWorld.Ease(.41f,.9f,phase):0;
            float roll=j==movingFoot?
                (21+27*sprint)*Sin(PI*Pow(step,.67f))*(1-RidgeWorld.Ease(.42f,.88f,step))-12*Sin(PI*RidgeWorld.Ease(.55f,1,step)):
                (16+25*sprint)*heel*travel*(1-.84f*railPose);
            float liftHeel=Sin(Abs(roll)*Deg2Rad)*(roll<0?.106f:.163f);
            var boot=planted[j]+up*liftHeel;
            if(released&&roll>0){
                // Keep the toe in contact while the heel rotates about it.
                var toePivot=new Vector3(0,-.111f,.201f);
                boot=planted[j]+ankle[j]*(toePivot-Quaternion.Euler(roll,0,0)*toePivot);
            }
            if(released&&sprint>.02f){
                // Fold the calf behind the hip as load leaves the trailing foot.
                float back=Max(0,Dot(p-boot,f)-.42f);
                boot+=up*(.19f*toeOff)+f*back*toeOff;
            }
            Leg(j,boot,ankle[j]*Quaternion.Euler(roll,s*(6-3*sprint),0));
            if(bridge&&step>=1&&lastBoot==j&&movingFoot<0&&speed>.4f){
                float z=bridge.InverseTransformPoint(boots[j].TransformPoint(0,-.116f,.062f)).z;
                float pitch=bridgeLength/Ceil(bridgeLength/.276f);
                if(z>.25f&&z<bridgeLength-.25f){
                    maxRungError=Max(maxRungError,Abs(Repeat(z,pitch)-.5f*pitch));rungSteps++;
                }
            }
            float swingArm=s*sway;
            float reach=.312f*weight+.105f*sprint;
            float liftArm=.043f*Abs(swingArm)+.15f*sprint+.095f*Max(0,swingArm)*sprint;
            var dest=Shoulder(j)-up*(.608f-.11f*brace-.023f*weight-liftArm)+r*s*(.069f+brace*.22f+.035f*sprint)+
                f*(swingArm*reach+.047f+brace*.21f+.118f*sprint);
            dest+=r*(.017f*idleShift)+f*(idle*.019f*Sin(clock*1.78f+s));
            dest=Lerp(dest,Shoulder(j)+r*(s*.555f)+up*(.074f*s*balance-.154f)+f*(.172f+.091f*s*sway),railPose);
            if(equipped){
                float lift=j==pickSide?Sin(PI*chop):0;
                var aim=Shoulder(j)+f*(.245f+.27f*lift+.17f*s*sway)+r*(s*.079f)-up*(.375f-.095f*s*sway-.47f*lift);
                aim=Lerp(aim,dest,railPose);
                Arm(j,aim,root.rotation*Quaternion.Euler(16-52*lift,26*s,-7*s),true,true);
            }else Arm(j,dest,root.rotation*Quaternion.Euler(-9-sprint*38-17*swingArm,s*(85-21*sprint),s*8),false,false);
        }
    }
    public void Pose(Vector3 p,Vector3[] hands,Vector3[] feet,bool ice,float stretch,float dt,float face=0,float lean=0){
        yaw=MoveTowardsAngle(yaw,face,dt*420);root.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0));
        var q=root.rotation;
        Vector3 hips=p+up*(.884f-stretch*.068f)-root.forward*.032f+root.right*(sway*.011f);
        belt.SetPositionAndRotation(hips,root.rotation);
        torso.SetPositionAndRotation(hips+up*.034f,q*Quaternion.Euler(6+stretch*7+lean,sway*1.4f,-1.4f*sway));
        pack.SetPositionAndRotation(torso.TransformPoint(0,.063f,-.151f),torso.rotation*Quaternion.Euler(1,0,-sway*2));
        head.SetPositionAndRotation(torso.TransformPoint(0,.634f,.027f),q*Quaternion.Euler(-14,0,0));
        for(int j=0;j<2;j++){
            int s=j*2-1;
            Leg(j,feet[j],q*BootRotation(j));
            Arm(j,hands[j],q,ice,true);
        }
        lastPos=p;
    }
    // Keep one forearm over the visor, use the other as a counterweight.
    public void Haul(Vector3 point,int hand,float stroke,bool loaded){
        float effort=loaded?1:stroke;
        head.rotation*=Quaternion.Euler(15+effort*8,0,0);
        for(int j=0;j<2;j++){
            float sign=j==0?-1:1;
            var shoulder=Shoulder(j);
            var hold=shoulder+root.forward*.43f-up*.32f;
            var dir=ProjectOnPlane(point-shoulder,up).normalized;
            if(dir.sqrMagnitude>.1f)hold=shoulder+dir*.39f-up*.34f;
            hold+=root.right*(sign*.05f);
            hold+=root.forward*(j==hand?.08f:-.19f*stroke)+up*(j!=hand?.15f*stroke:-.09f*stroke);
            Arm(j,hold,root.rotation*Quaternion.Euler(-55,sign*71,0),false,true);
        }
    }
    public void Duck(float strength){
        if(strength<.001f)return;
        head.rotation*=Quaternion.Euler(strength*23,0,-strength*6);
        if(equipped)return;
        var cover=head.TransformPoint(-.047f,.087f,.211f);
        Arm(0,Lerp(Hand(0),cover,strength),
            Quaternion.Slerp(mitts[0].rotation,torso.rotation*Quaternion.Euler(-83,-47,55),strength),false,true);
    }
    public void RadioHands(float dial,float drive){
        var target=torso.TransformPoint(-.095f,.385f,.324f);
        var kit=root.rotation*Quaternion.Euler(-61,5,12);
        Arm(0,target,kit,false,true);
        Arm(1,target+root.right*.152f+up*(.112f+.021f*drive)+root.forward*(.014f+.047f*dial),
            root.rotation*Quaternion.Euler(-61-dial*21,51,17-drive*32),false,true);
        head.rotation=Quaternion.Slerp(head.rotation,root.rotation*Quaternion.Euler(32,-13,3),.86f);
    }
    public void HidePack(bool hide){
        pack.gameObject.SetActive(!hide);
    }
    public void Air(Vector3 position,float face,Vector3 speed,float time,bool held){
        yaw=face;lastPos=position;
        var q=Quaternion.Euler(0,face,0);root.SetPositionAndRotation(position,q);
        float drop=Clamp01(-speed.y/10);
        float launch=held?0:Clamp01(speed.y/3.5f);
        float airborne=held?0:RidgeWorld.Ease(-3.1f,-.52f,speed.y);
        float stretch=held?0:Clamp01(-speed.y*.27f);
        float wave=Sin(time*8.13f+1.1f);
        float lead=lastBoot==0?1:-1;
        Vector3 hips=position+up*(.879f-.061f*airborne);
        belt.SetPositionAndRotation(hips,q*Quaternion.Euler(0,0,Sin(time*6)*7));
        torso.SetPositionAndRotation(hips+up*.035f,q*Quaternion.Euler(held?-26:6+drop*20+11*launch,lead*(12*launch-6*stretch),Sin(time*5)*(3+drop*7)));
        pack.SetPositionAndRotation(torso.TransformPoint(0,.062f,-.163f),torso.rotation);
        head.SetPositionAndRotation(torso.TransformPoint(0,.63f,.03f),torso.rotation*Quaternion.Euler(held?-9:8*stretch-9*drop,0,0));
        for(int j=0;j<2;j++){
            int s=2*j-1;
            float stepSide=s*lead;
            var tuck=held?new Vector3(.18f*s,-.62f+s*.08f,.35f):
                new Vector3(s*(.129f+.075f*drop),-.736f+.193f*airborne+.077f*drop+.062f*stepSide*(airborne+wave*drop),
                    stepSide*(.255f*airborne+.151f*stretch+.093f*wave*drop)-.087f*launch+.064f*stretch);
            Leg(j,hips+q*tuck,q*Quaternion.Euler(held?18:6+airborne*(21-stepSide*19)+11*wave*drop,9*s,0));
            var offset=held?new Vector3(-s*.18f,.38f,.23f):new Vector3(s*(.51f-.211f*launch),.036f+.11f*s+drop*.22f+wave*drop*s*.105f,.11f-.337f*stepSide*airborne+.11f*stretch);
            Arm(j,Shoulder(j)+q*offset,q,false,true);
        }
    }
}
