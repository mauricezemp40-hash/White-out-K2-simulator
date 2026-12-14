using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Route;

public partial class Expedition {
    AudioSource wind,fx;AudioClip[] sounds=new AudioClip[4];
    ParticleSystem flakes;
    readonly Transform[] prints=new Transform[192];
    int foot;float nextPrint;
    readonly string[] conditions={"Klar","Abendrot","Whiteout"};
    void InitEnvironment(){
        var go=new GameObject("Kamera",typeof(Camera),typeof(AudioListener));
        cam=go.GetComponent<Camera>();cam.tag="MainCamera";
        cam.fieldOfView=69;cam.nearClipPlane=.058f;cam.farClipPlane=10800;
        cam.clearFlags=CameraClearFlags.Skybox;
        RenderSettings.skybox=new Material(Resources.Load<Shader>("Sky"));
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=new Color(.67f,.78f,.93f);
        RenderSettings.ambientEquatorColor=new Color(.55f,.62f,.71f);
        RenderSettings.ambientGroundColor=new Color(.42f,.48f,.52f);
        sun=new GameObject("Morgensonne").AddComponent<Light>();
        sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;sun.shadowStrength=.88f;
        sun.transform.rotation=Quaternion.LookRotation(new Vector3(.81f,-.68f,.31f));RenderSettings.sun=sun;
        wind=go.AddComponent<AudioSource>();fx=go.AddComponent<AudioSource>();
        wind.clip=Clip(-1,6);wind.loop=true;wind.volume=.08f;wind.Play();
        for(int i=0;i<4;i++)sounds[i]=Clip(i,i==3?1.32f:.34f);
        flakes=new GameObject("Triebschnee").AddComponent<ParticleSystem>();
        flakes.Stop();var main=flakes.main;main.maxParticles=5400;main.startLifetime=2.4f;main.startSize=new ParticleSystem.MinMaxCurve(.012f,.042f);
        main.startSpeed=0;main.simulationSpace=ParticleSystemSimulationSpace.World;
        main.startColor=new Color(.87f,.95f,1,.9f);
        var shape=flakes.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(22,16,22);
        var velocity=flakes.velocityOverLifetime;velocity.enabled=true;velocity.x=3.6f;velocity.y=-2.3f;velocity.z=-1.4f;
        var mr=flakes.GetComponent<ParticleSystemRenderer>();mr.sharedMaterial=Resources.Load<Material>("Flake");
        mr.renderMode=ParticleSystemRenderMode.Stretch;mr.velocityScale=.012f;mr.lengthScale=1;
        var er=flakes.emission;er.rateOverTime=0;flakes.Play();
    }
    AudioClip Clip(int kind,float duration){
        const int rate=24000;
        var rnd=new System.Random(57);float prev=0,bass=0;
        var data=new float[(int)(rate*duration)];
        for(int i=0;i<data.Length;i++){
            float t=i/(float)rate, u=t/duration;
            float n=(float)rnd.NextDouble()*2-1;prev=Lerp(prev,n,.16f);bass=Lerp(bass,n,.042f);
            float y=kind switch {
                -1 => (bass*2+prev*.25f)*(.7f+.2f*Sin(t*PI)+.12f*Cos(PI*t*2/3)),
                0 => (prev*1.2f+n*.14f+bass*.65f)*Exp(-t*13),
                1 => (n*.49f+.27f*Sin(t*4310)+.22f*Sin(t*8217))*Exp(-t*19),
                2 => (n*.35f+.37f*Sin(t*10772)+.26f*Sin(t*8547))*Exp(-t*25),
                _ => (.28f*Sin(t*2071)+.22f*Sin(t*3108)+.16f*Sin(t*4142))*Exp(-t*2.5f)
            };
            data[i]=y*Min(1,u*130)*Min(1,(1-u)*85);
        }
        var clip=AudioClip.Create("Klang "+kind,data.Length,1,rate,false);
        clip.SetData(data,0);return clip;
    }
    void Sound(int id){
        if(qa||muted)return;
        fx.pitch=Random.Range(.91f,1.12f);fx.PlayOneShot(sounds[id],.44f);
    }
    void InitTracks(){
        for(int i=0;i<prints.Length;i++)prints[i]=Kit.Box(null,Vector3.zero,new(.155f,.014f,.31f),new(.45f,.55f,.65f));
    }
    void ResetTracks(){
        foreach(var t in prints)t.gameObject.SetActive(false);
        foot=0;nextPrint=walked=0;
    }
    void SetWeather(int w){
        weatherIndex=rec.weather=w;rec.weatherTime=0;
        Say("Wetterwechsel   ·   "+conditions[w],3);
    }
    void Present(float dt){
        if(player==null)return;
        if(walked>nextPrint){
            nextPrint=walked+(insideWall?.57f:.77f);
            Sound(insideWall||OnBridge?1:0);
            if(!insideWall&&!AtGap){
                var t=prints[foot%prints.Length];foot++;
                var p=pos+Quaternion.Euler(0,heading,0)*Vector3.right*(foot%2==0?.116f:-.116f);
                if(Physics.Raycast(p+Vector3.up*.35f,Vector3.down,out var hit,.7f)){
                    t.position=hit.point+hit.normal*.014f;
                    t.rotation=Quaternion.FromToRotation(Vector3.up,hit.normal)*Quaternion.Euler(0,heading,0);
                    t.gameObject.SetActive(true);
                }
            }
        }
        bool clipped=Has(Wall(pos.z,2),side)&&Abs(pos.x-Center(pos.z,side))<3.7f;
        tether.enabled=safeHang||clipped;
        if(tether.enabled){
            var hp=safeHang?hook:land.P(Center(pos.z,side)+1.17f,pos.z,.24f);
            if(!safeHang)hook=hp;
            tether.SetPosition(0,hp);tether.SetPosition(1,pos+Vector3.up*.92f);
        }
        player.root.gameObject.SetActive(!first);
        var draw=pos-Vector3.forward*(insideWall?.21f:0);
        player.Animate(draw,heading,Min(frameTravel,.15f),insideWall,rec.crampons,safeHang);
        Quaternion look=Quaternion.Euler(pitch,yaw,0);
        Vector3 pivot=draw+Vector3.up*(first?1.69f:1.47f);
        Vector3 arm=look*new Vector3(.53f,.42f,-viewDistance);
        if(!first&&Physics.SphereCast(pivot,.17f,arm.normalized,out var contact,arm.magnitude))
            arm=arm.normalized*Max(.23f,contact.distance-.13f);
        cam.transform.position=first?pivot:pivot+arm;
        cam.transform.rotation=look;
        if(!first&&arm.magnitude<1.05f)player.root.gameObject.SetActive(false);
        Shader.SetGlobalFloat("_Veil",mask);Shader.SetGlobalFloat("_Dusk",dusk);
        Shader.SetGlobalFloat("_Head",lamp?1:0);Shader.SetGlobalVector("_Beam",cam.transform.forward);
        sun.color=Color.Lerp(new Color(1,.89f,.75f),new Color(1,.46f,.23f),dusk);
        sun.intensity=1.35f-mask*.86f-dusk*.45f;
        RenderSettings.fog=mask>.01f||dusk>.01f;
        RenderSettings.fogMode=FogMode.Exponential;RenderSettings.fogDensity=mask*.053f+dusk*.0005f;
        RenderSettings.fogColor=Color.Lerp(new Color(.43f,.46f,.67f),new Color(.87f,.9f,.95f),mask);
        wind.volume=muted||qa?0:.15f+mask*.44f;wind.pitch=.85f+mask*.41f;
        flakes.transform.position=pos+cam.transform.forward*5+new Vector3(-3,4,0);
        var er=flakes.emission;er.rateOverTime=(lowSnow?220:1750)*mask;
    }
}
