using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed partial class RidgeGame {
    // Each slide has a single impact area, fixed at the first crack. Turning
    // or slowing down must take the player out of danger, with no homing.
    const float FallTime=2.78f,FinishTime=5.6f;
    struct Slab {
        public Transform model;
        public Vector3 velocity,spin,scale;
        public float delay,radius;
        public int rebounds;
    }
    Slab[] slabs;
    Vector3 breakPoint,runout;
    float burstAge=FinishTime,braceWeight,guardTime;
    float surveyTime,nextFall,approach,scanDelay,iceDust;
    public void ResetApproach(){approach=0;}
    public int iceGuarded,iceAvoided,iceHits;
    public float IceWarning=>Max(0,FallTime-burstAge);
    public float WarningFraction=>IceWarning/FallTime;
    public bool Covered=>guardTime>=.24f;
    public string IceSide {
        get {
            var v=cam.transform.InverseTransformDirection(Flat(breakPoint-p));
            return v.z<-.57f?"HINTEN":v.x<-.36f?"LINKS":v.x>.36f?"RECHTS":"VORN";
        }
    }
    readonly System.Random breakRng=new(718);
    float Vary(float a,float b)=>Lerp(a,b,(float)breakRng.NextDouble());
    void BuildSlabs(){
        slabs=new Slab[26];
        Material glaze=new(world.surface){name="Bruchkante"};
        glaze.SetFloat("_Serac",1);
        // Unequal crown, chipped shoulder and cut base. Split edges give each
        // piece separate faces that catch the sun as the block tumbles.
        for(int k=0;k<slabs.Length;k++){
            const int sides=6;
            var ring=new Vector3[3*sides];
            for(int j=0;j<sides;j++){
                float a=2*PI*j/sides+Vary(-.12f,.12f);
                Vector3 r=new(Cos(a),0,Sin(a));
                ring[j]=r*Vary(.54f,.87f)-up*Vary(.63f,.9f);
                ring[j+sides]=r*Vary(.8f,1.15f)+up*Vary(.15f,.55f);
                ring[j+2*sides]=r*Vary(.49f,.8f)+up*(.82f+.21f*r.z)+right*.14f;
            }
            int n=0;
            var vert=new Vector3[sides*18];var col=new Color32[vert.Length];var tri=new int[vert.Length];
            void Vertex(Vector3 q){
                float t=InverseLerp(-.83f,1,q.y);
                vert[n]=q;col[n]=new Color(t*t*.85f,.86f,t,.66f+t*.34f);tri[n]=n;n++;
            }
            void Face(Vector3 a,Vector3 b,Vector3 c){Vertex(a);Vertex(b);Vertex(c);}
            for(int j=0;j<sides;j++){
                int m=(j+1)%sides;
                Face(-up*.84f,ring[j],ring[m]);
                Face(up*.85f,ring[m+2*sides],ring[j+2*sides]);
                for(int z=0;z<2;z++){
                    int a=j+z*sides,b=m+z*sides;
                    Face(ring[a],ring[a+sides],ring[b]);Face(ring[b],ring[a+sides],ring[b+sides]);
                }
            }
            var obj=world.Install("Eisschlag "+k,vert,col,tri,false,null,glaze);
            obj.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
            slabs[k].model=obj.transform;obj.SetActive(false);
        }
    }
    void BurstNoise(int sample,float volume){
        stageSound.Play(hero.Hood+Flat(breakPoint-p)*2.1f,sample,volume,quiet||test&&!audition);
    }
    internal void BeginBreak(Vector3 start,Vector3 end){
        if(slabs==null)BuildSlabs();
        burstAge=guardTime=iceDust=0;breakPoint=start;runout=end;
        var across=Cross(up,Flat(end-start));
        for(int i=0;i<slabs.Length;i++){
            ref var b=ref slabs[i];
            b.delay=i==0?0:Vary(0,.51f);
            b.radius=i<5?Vary(.58f,.98f):Vary(.13f,.55f);b.rebounds=0;
            b.scale=b.radius*new Vector3(Vary(.62f,1.17f),Vary(.67f,1.14f),Vary(.7f,1.24f));
            b.model.localScale=b.scale;
            var q=start+across*Vary(-2.5f,2.5f)+up*Vary(-1.4f,.3f);
            b.model.SetPositionAndRotation(q,Quaternion.Euler(Vary(0,360),Vary(0,360),Vary(0,360)));
            b.spin=new Vector3(Vary(95,326),Vary(-190,130),Vary(-160,160));
            var hit=end+(i==0?zero:across*Vary(-4,4)+Flat(end-start)*Vary(-3,3));
            float t=FallTime-b.delay+(i==0?0:Vary(-.32f,.24f));
            // The slab makes first contact up-glacier, then skips and slides
            // through the runout. Keep the approach low in the player's view.
            float flight=Min(t*.71f,Sqrt(Max(2,q.y-hit.y)*2/9.81f));
            var flatRun=ProjectOnPlane(hit-q,up);
            b.velocity=flatRun/(flight+.69f*(t-flight))+
                up*((hit.y+b.radius-q.y)/flight+4.905f*flight);
        }
        BurstNoise(22,1);caption="[Lautes Knacken im Eis]";captionEnd=seconds+1.1f;
        Debug.Log($"K2_BREAK from {start} to {end} at {p}");
    }
    void ScoutIce(float dt){
        if(!Standing||CrossingIce||p.y>790||world.cornices.Count==0||Velocity.sqrMagnitude<2.25f)return;
        approach+=Min(6,Velocity.magnitude)*dt;
        if(approach<8||Vector3.Distance(p,world.sites[0])<49||seconds<surveyTime||odometer<nextFall)return;
        scanDelay-=dt;if(scanDelay>0)return;scanDelay=.57f;
        if(world.AtLip(p)||CampNearby()>=0||Abs(world.Height(p.x,p.z)-p.y)>.37f)return;
        var path=new Vector3(Velocity.x,0,Velocity.z);
        var q=p+path*FallTime+path.normalized*1.9f;
        if(!world.ContainsSurvey(q))return;
        q.y=world.Height(q.x,q.z);
        if(world.AtLip(q)||Abs(q.y-p.y)>5||world.Normal(q.x,q.z).y<.8f)return;
        float best=100;Vector3 source=zero;
        foreach(var v in world.cornices){
            var delta=v-q;
            if(delta.y<6||delta.y>42||delta.sqrMagnitude>56*56||delta.sqrMagnitude<10*10)continue;
            float front=Dot(Flat(path),Flat(v-p));
            float cost=delta.magnitude-29*front+delta.y*.35f;
            if(cost<best&&front>-.22f){source=v;best=cost;}
        }
        if(best==100)return;
        BeginBreak(source,q);
        surveyTime=seconds+48;nextFall=odometer+Vary(265,476);
    }
    void Strike(){
        BurstNoise(9,.94f);
        if(!reduceWind){
            var flow=Flat(runout-breakPoint);
            var across=Cross(up,flow);
            for(int k=0;k<78;k++){
                float spread=Vary(-4.4f,4.4f);
                powder.Emit(new ParticleSystem.EmitParams{
                    position=runout+across*spread+up*.22f+flow*Vary(-2,1),
                    velocity=flow*Vary(2,9)+across*spread*.58f+up*Vary(.64f,4.7f),
                    startSize=Vary(.018f,.098f),startLifetime=Vary(.33f,.94f),
                    startColor=new Color(.77f,.94f,1,.86f)},1);
                if(k%7==0)Stream(runout+across*spread+up*.41f,flow*3.21f+up*1.12f,3.26f,1.32f,.23f);
            }
        }
        bool nearby=Distance(p,runout)<5.55f;
        if(!nearby||!Standing||CrossingIce||world.AtLip(p)){
            iceAvoided++;Say("Eisabbruch   /   Aus der Falllinie",1.8f);
            impactKick=Max(impactKick,.14f);return;
        }
        if(Covered){
            iceGuarded++;Say("Eisabbruch   /   Stand gehalten",1.8f);
            impactKick=Max(impactKick,.26f);return;
        }
        iceHits++;Velocity*=.18f;landingLock=Max(landingLock,.68f);landingBend=1;
        impactKick=Max(impactKick,.77f);exertion=Clamp01(exertion+.22f);
        logbook.heat=Max(0,logbook.heat-6);
        Say("Vom Eisschwall getroffen   /   −6 Wärme",2.4f);
    }
    void IceRush(Control c,float dt){
        braceWeight=MoveTowards(braceWeight,IceWarning>0&&Standing&&c.gHold?1:0,dt*4.7f);
        if(burstAge>=FinishTime){ScoutIce(dt);return;}
        float before=burstAge;
        burstAge+=dt;
        if(Distance(runout,p)>75){burstAge=FinishTime;braceWeight=0;}
        if(burstAge>=FinishTime){
            foreach(var b in slabs)b.model.gameObject.SetActive(false);
            return;
        }
        if(before<FallTime)guardTime=c.gHold&&Standing?guardTime+dt:0;
        if(before<1.05f&&burstAge>=1.05f)BurstNoise(2,.85f);
        if(before<FallTime&&burstAge>=FallTime)Strike();
        iceDust+=dt;
        bool plume=iceDust>=(reduceWind?.17f:.067f);if(plume)iceDust=0;
        for(int i=0;i<slabs.Length;i++){
            ref var b=ref slabs[i];
            if(burstAge<b.delay)continue;
            var tr=b.model;
            if(before<=b.delay)tr.gameObject.SetActive(true);
            float step=Min(dt,burstAge-b.delay);
            if(b.rebounds<6){
                var q=tr.position+(b.velocity+Physics.gravity*(.5f*step))*step;
                b.velocity+=Physics.gravity*step;
                float ground=world.Height(q.x,q.z)+b.radius*.72f;
                if(q.y<ground&&b.velocity.y<0){
                    q.y=ground;
                    var contact=world.Normal(q.x,q.z);
                    var tangent=ProjectOnPlane(b.velocity,contact);
                    float speed=Max(0,-Dot(b.velocity,contact));
                    b.velocity=tangent*(b.rebounds==0?.77f:.58f)+contact*Min(3.16f,speed*.236f);
                    b.spin*=.69f;b.rebounds++;
                    if(b.rebounds<=2&&(!reduceWind||i<6))Stream(q,up*1.65f+right*.55f,b.radius*4.6f+1.25f,1.54f,.29f);
                }
                tr.position=q;tr.Rotate(b.spin*step);
                if(plume&&i<6&&burstAge<FallTime+.39f)
                    Stream(q,b.velocity*.21f+right*.56f,b.radius*3.2f,.93f,.18f);
            }
            if(burstAge>4.45f)tr.localScale=b.scale*(1-SmoothStep(0,1,(burstAge-4.45f)/1.15f));
        }
    }
}

public partial class Expedition {
    void IceAlert(RidgeGame r){
        if(r.IceWarning<=0)return;
        float x=W*.5f-204,y=108;
        var signal=r.Covered?glacial:lampGold;
        Paper(x,y,408,63,bunker);
        PrintK(x+14,y+1,321,30,"EISABBRUCH   /   "+r.IceSide,20,signal,true);
        PrintK(x+295,y+1,100,30,r.IceWarning.ToString("F1")+" s",20,chalk,true,TextAnchor.MiddleRight);
        PrintK(x+14,y+28,386,28,r.Covered?"G weiter halten   ·   In Deckung":"Seitlich ausweichen oder G halten",18,chalk);
        Paper(x,y+60,408*r.WarningFraction,3,signal);
    }
}
