using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeGame {
    RidgeSound stageSound;
    ParticleSystem powder,haze;
    float iceVoice,breathCloud,puffTime,rimeLoad;
    void Exhale(float dt){
        // Use air relative to the face so fast runners leave a broken wake.
        if(breathCloud<=0||reduceWind||Indoors||Down)return;
        breathCloud-=dt;puffTime-=dt;
        if(puffTime>0)return;
        puffTime=.028f;
        float life=Clamp01(breathCloud/.46f);
        var velocity=hero.Look*(.45f+.63f*life)+Velocity*.26f+Downwind*(.47f+.79f*front+.41f*gust)+Vector3.up*.29f;
        float alpha=(.14f+.17f*Clamp01((-Outside-5)/18))*(MaskOn?.39f:1);
        Stream(hero.Mouth+hero.Look*.048f,velocity,Range(.18f,.33f),.36f+.34f*life,alpha*.94f);
    }
    float gust,breathAt=2.7f,rumbleAt=19.3f,clothAt=3.1f,emission,flurry,runningBreath;
    public bool quiet,reduceWind;
    public bool audition;
    public int soundEvents=>stageSound.count;
    public string caption="";
    public float captionEnd;
    readonly System.Random airRng=new(5311);
    float Range(float min,float max)=>Lerp(min,max,(float)airRng.NextDouble());
    partial void InitializeWeather(){
        stageSound=new RidgeSound(world.root);
        var mat=new Material(Resources.Load<Shader>("Spindrift"));
        ParticleSystem Emitter(string name,bool mist){
            var system=Kit.Node(world.root,name,Vector3.zero).gameObject.AddComponent<ParticleSystem>();
            system.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=system.main;
            main.simulationSpace=ParticleSystemSimulationSpace.World;
            main.playOnAwake=false;main.startSpeed=0;main.loop=true;main.maxParticles=mist?540:1050;
            main.gravityModifier=mist?0:.86f;main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;
            var emit=system.emission;emit.enabled=false;
            var shape=system.shape;shape.enabled=false;
            var fade=system.colorOverLifetime;fade.enabled=true;
            var grad=new Gradient();
            grad.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(new(.83f,.91f,1),1)},
                new[]{new GradientAlphaKey(mist?0:1,0),new GradientAlphaKey(1,.19f),new GradientAlphaKey(.87f,.54f),new GradientAlphaKey(0,1)});
            fade.color=grad;
            var view=system.GetComponent<ParticleSystemRenderer>();view.sharedMaterial=mat;
            view.renderMode=mist?ParticleSystemRenderMode.Billboard:ParticleSystemRenderMode.Stretch;
            view.velocityScale=mist?0:.008f;view.lengthScale=1;
            system.Play();return system;
        }
        powder=Emitter("Kristalle",false);haze=Emitter("Flugschnee",true);
    }
    void Stream(Vector3 point,Vector3 speed,float size,float duration,float opacity){
        haze.Emit(new ParticleSystem.EmitParams{position=point,velocity=speed,startSize=size,startLifetime=duration,
            startColor=new Color(.805f,.891f,1,opacity),rotation=Range(-24,24)},1);
    }
    partial void Impact(Vector3 location,int kind){
        if(stageSound==null)return;
        if(kind==1||kind==2||kind==4||kind==5){
            caption=kind==1?"[Eisgerät sitzt]":kind==2?"[Eis splittert]":kind==4?"[Gurt klickt]":"[Schnee rutscht]";
            captionEnd=seconds+.87f;
        }
        float force=kind==6?Lerp(.49f,.93f,Velocity.magnitude*.5f):kind==7?.69f:.91f;
        bool footprint=kind==6||kind==7;
        if(footprint){
            float variant=Range(0,1);
            if(world.real)kind=CrossingIce?21:Vector3.Distance(location,world.sites[0])<63?variant>.52f?12:16:world.Icy(location)?17:variant<.51f?18:6;
            else if(world.Crag(location)||location.x>20&&location.z>92&&location.z<114)kind=variant>.49f?12:16;
            else if(location.x< -14&&location.z>82&&location.z<121||RidgeWorld.Slide(location))kind=17;
            else if(variant<.33f)kind=18;
            else if(variant<.52f)kind=16;
        }
        if(kind==14||kind==15||kind==13){
            caption=kind==14?"[Aufprall]":kind==15?"[Fahrtwind]":LineActive?"[Seil läuft]":"[Geröll rutscht]";
            captionEnd=seconds+.72f;
        }
        stageSound.Play(location,kind,force,quiet||test&&!audition);
        if(footprint){
            if(world.real&&!CrossingIce&&!reduceWind){
                bool debris=kind==12||kind==16;
                float amount=Clamp01(Velocity.magnitude*.2f);
                var strike=location-Vector3.up*.082f;
                for(int k=0;k<(debris?4:7)+(int)(9*amount);k++){
                    powder.Emit(new ParticleSystem.EmitParams{
                        position=strike+new Vector3(Range(-.072f,.072f),0,Range(-.111f,.112f)),
                        velocity=new Vector3(Range(-.87f,.87f),Range(.41f,1.48f),Range(-.86f,.86f))-Velocity*.194f,
                        startLifetime=Range(.088f,.221f),startSize=Range(.008f,.027f),
                        startColor=debris?new Color(.39f,.35f,.33f,.79f):new Color(.85f,.93f,1,.8f)},1);
                }
                if(!debris&&amount>.32f)Stream(strike,Vector3.up*.23f-Velocity*.092f,
                    Range(.22f,.46f),.42f,.19f*amount);
            }
            return;
        }
        if(kind==0||kind==4||kind>7)return;
        int count=kind==1?17:kind==2?39:kind==5?54:kind==3?5:7;
        bool ice=kind==1||kind==2;
        for(int j=0;j<count;j++){
            var settings=new ParticleSystem.EmitParams{
                position=location+(ice?Vector3.back*.025f:Vector3.down*.053f),
                velocity=new Vector3(Range(-.92f,.92f),Range(.32f,1.19f),Range(-1.18f,ice?-.33f:.47f)),
                startSize=Range(.007f,ice?.036f:.023f),
                startColor=Color.Lerp(new Color(.46f,.68f,.87f),Color.white,Range(.13f,1)),
                startLifetime=Range(.14f,ice?.56f:.37f)
            };
            powder.Emit(settings,1);
        }
        if(kind!=3)Stream(location,Vector3.up*.17f+Vector3.right*.43f,kind==5?.87f:kind==2?.56f:kind==1?.34f:.245f,.61f,.24f);
    }
    // Drift is shed by the real high edges of nearby ice. A gust breaks off
    // a smaller snow curtain below one of the crests, with a spatial crack.
    readonly System.Collections.Generic.List<Vector3> spindriftAt=new();
    float nextScan,plumeBudget,sloughAt=12.4f,curtain;
    Vector3 slough;
    void BlowingIce(float dt){
        if(seconds>=nextScan){
            nextScan=seconds+1.9f;spindriftAt.Clear();
            foreach(var q in world.cornices)
                if((p-q).sqrMagnitude<193*193)spindriftAt.Add(q);
        }
        if(spindriftAt.Count==0)return;
        plumeBudget+=dt*(5.5f+gust*15.5f)*Min(5,spindriftAt.Count);
        while(plumeBudget>=1){
            plumeBudget--;
            var pt=spindriftAt[airRng.Next(spindriftAt.Count)];
            if(Sin(seconds*.76f+pt.x+.84f*pt.z)>.47f)continue;
            Stream(pt+new Vector3(Range(-1.3f,1.3f),-.23f,Range(-1.6f,1.6f)),
                Downwind*(4.3f+4.1f*gust)+Vector3.up*Range(-.01f,1.27f),Range(3f,8f),
                Range(1.6f,4.1f),(.088f+.144f*gust)*(1-night*.84f));
        }
        if(seconds>sloughAt){
            sloughAt=seconds+Range(24,51);
            float best=-2;
            foreach(var q in spindriftAt){
                var diff=q-p;
                float score=Vector3.Dot(cam.transform.forward,diff.normalized)-diff.magnitude*.003f;
                if(score>best){slough=q;best=score;}
            }
            if(best>.12f){
                curtain=1.7f;
                stageSound.Play(slough,22,.94f,test&&!audition||quiet);
                caption="[Schnee bricht von der Eiskante]";captionEnd=seconds+1.4f;
            }
        }
        if(curtain>0){
            curtain-=dt;
            float f=1.7f-curtain;
            for(int j=0;j<3;j++){
                var speed=new Vector3(Range(.1f,2.6f),Range(-5,-2)-4.7f*f,Range(-1.3f,1));
                var source=slough+new Vector3(Range(-1,2),-.17f-2.6f*f*f,Range(-2,1));
                Stream(source,speed,Range(2,6),1.37f,.24f*(1-night*.88f));
            }
        }
    }
    partial void WeatherView(float dt){
        if(stageSound==null)return;
        float shelter=RidgeWorld.Camp(p)||RidgeWorld.Base(p)?.36f:p.z>=93&&p.z<106?.63f:1;
        gust=Lerp(gust,Clamp01(.47f+.287f*Sin(.47f*seconds)+.219f*Cos(.81f*seconds)+.187f*Sin(1.338f*seconds))*shelter,1-Exp(-dt*2));
        wind.volume=test&&!audition||quiet?0:.082f+gust*.19f+stormAmount*.13f+blast*.19f+Min(.23f,Velocity.magnitude*.012f);
        wind.pitch=.78f+gust*.34f;
        if(climbing||Velocity.magnitude>1.6f)runningBreath=MoveTowards(runningBreath,1,dt*.22f);
        else runningBreath=MoveTowards(runningBreath,0,dt*.09f);
        if(world.real){
            float wet=Clamp01(front*1.24f+gust*ThinAir*.1f);
            rimeLoad=MoveTowards(rimeLoad,wet,dt*(wet>rimeLoad?.096f:.025f+.007f*Velocity.magnitude));
            Shader.SetGlobalFloat("_ShellSnow",rimeLoad);
            Exhale(dt);
        }else Shader.SetGlobalFloat("_ShellSnow",0);
        if(!Down&&seconds>breathAt){
            breathCloud=.41f+.1f*runningBreath;puffTime=0;
            if(world.real&&MaskOn)stageSound.Play(hero.Hood,20,.77f,test&&!audition||quiet);
            stageSound.Play(hero.Hood,8,.31f+.66f*runningBreath,test&&!audition||quiet);
            breathAt=seconds+Lerp(4.7f,2.25f,Max(exertion,runningBreath))*(1-.32f*ThinAir)+Range(-.14f,.21f);
        }
        if(world.real&&seconds>iceVoice&&world.AtLip(p)){
            iceVoice=seconds+Range(17,38);
            stageSound.Play(p+Vector3.down*4.5f,22,.82f,test&&!audition||quiet);
            caption="[Eis knackt unter dir]";captionEnd=seconds+1.24f;
        }
        if(seconds>rumbleAt){
            stageSound.Play(p+new Vector3(-7,14,13),9,.98f,test&&!audition||quiet);rumbleAt=seconds+Range(32,74);
        }
        if(seconds>clothAt){
            if(RidgeWorld.Camp(p)||RidgeWorld.Base(p)||world.real&&world.ClosestSite(p,14)>=0)stageSound.Play(p+Vector3.left*2.7f,10,.86f,test&&!audition||quiet);
            else if(Velocity.magnitude>.3f)stageSound.Play(hero.Harness,10,.37f,test&&!audition||quiet);
            clothAt=seconds+Range(2.6f,5.3f);
        }
        if(mountainSnow)mountainSnow.enabled=!reduceWind;
        if(reduceWind)return;
        if(world.real&&p.y<854)BlowingIce(Min(dt,.06f));
        // A windward streamer and a second, slower cloud layer in the hollow.
        emission+=dt*(1.11f+gust*10);
        while(emission>1){
            emission-=1;
            float x=p.x+Range(-12,4),z=p.z+Range(-8,10);
            float y=world.Floor(new Vector3(x,p.y+6,z));
            if(Abs(y-p.y)>6)continue;
            Stream(new(x,y+.17f,z),new(1.8f+gust*3,Range(.02f,.29f),-.86f),Range(.7f,1.87f),Range(.69f,2.52f),.04f+.124f*gust);
        }
        if(world.real){
            WindSheets(dt);return;
        }
        flurry+=dt*1.52f;
        while(flurry>1){
            flurry-=1;
            float altitude=Range(-18,-3);
            Stream(new(Range(-31,12),altitude,Range(83,112)),new(.73f-altitude*.133f,.13f,.47f),Range(12,29),Range(9,19),Range(.21f,.39f));
        }
    }
    // Packets of low drifting snow spawn upwind, not at the lens.
    float nextSheet;
    void WindSheets(float dt){
        nextSheet-=dt;
        if(nextSheet>0)return;
        float weight=Clamp01(stormAmount*.66f+windSurge*.59f+ThinAir*.31f);
        nextSheet=Lerp(2.45f,.35f,weight);
        if(weight<.28f||CampNearby()>=0)return;
        Vector3 windDir=Downwind,side=Vector3.Cross(Vector3.up,windDir);
        var center=p+Flat(cam.transform.forward)*Range(9,27)-windDir*Range(5,16);
        for(int i=-4;i<5;i++){
            Vector3 v=center+side*(i*1.35f)+windDir*Range(-1.4f,1.4f);
            if(!world.ContainsSurvey(v))continue;
            v.y=world.Height(v.x,v.z)+.23f;
            if(Abs(v.y-p.y)>14||world.AtLip(v))continue;
            var n=world.Normal(v.x,v.z,1.25f);
            var flow=Vector3.ProjectOnPlane(windDir,n).normalized;
            Stream(v,flow*Range(3,7)*(.81f+weight*.49f)+Vector3.up*Range(.03f,.51f),Range(1.7f,4.2f),Range(1.1f,2.71f),(.054f+.146f*weight)*(1-night*.86f));
        }
    }
}
