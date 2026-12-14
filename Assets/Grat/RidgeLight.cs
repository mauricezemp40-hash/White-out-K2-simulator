using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeGame {
    public enum Sky { Klar, Abendlicht, Whiteout }
    public Sky sky;
    public float duskAmount,stormAmount;
    float snowLoad;
    Vector3 beam,snowFlow;
    float windSurge;
    Vector3 Downwind=>world.real?-Horiz(WindFrom):new Vector3(.97f,0,-.24f);
    public void SetSky(Sky mode,bool immediate=false){
        sky=mode;
        if(immediate){
            duskAmount=mode==Sky.Abendlicht?1:0;
            stormAmount=mode==Sky.Whiteout?1:0;
        }else Say(mode==Sky.Klar?"Sicht wird klar":mode==Sky.Abendlicht?"Abendlicht   ·   L für die Stirnlampe":"Whiteout   ·   V für klare Sicht",2.3f);
    }
    static Texture3D densityField;
    void CloudDeck(float storm){
        if(!world.real){Shader.SetGlobalVector("_CloudShelf",Vector4.zero);return;}
        if(!densityField){
            var asset=Resources.Load<TextAsset>("Cirrus");
            densityField=new Texture3D(96,96,96,TextureFormat.RG16,false){
                name="Karakorum · Wolkenbank",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear
            };
            densityField.SetPixelData(asset.bytes,0);densityField.Apply(false,true);
        }
        Shader.SetGlobalTexture("_CirrusField",densityField);
        float height=1190+158*Sin(logbook.minutes*.009f)-storm*640;
        var bank=new Vector4(height,542+storm*309,.772f-.11f*storm,.00247f+.001f*storm);
        Shader.SetGlobalVector("_CloudShelf",bank);
        Shader.SetGlobalVector("_ShelfAdvection",snowFlow*2.36f);
    }
    void LightView(float dt){
        if(!world.real)duskAmount=MoveTowards(duskAmount,sky==Sky.Abendlicht?1:0,dt*.31f);
        if(!world.real)stormAmount=MoveTowards(stormAmount,sky==Sky.Whiteout?1:0,dt*.27f);
        var twilight=SmoothStep(0,1,duskAmount);var storm=SmoothStep(0,1,stormAmount);
        var dir=Vector3.Slerp((world.real?new Vector3(-.906f,-.63f,.39f):new Vector3(-.119f,-.605f,-1)).normalized,new Vector3(.79f,-.236f,-.6f).normalized,twilight);
        if(world.real){
            float angle=(hour-6)*PI/12;
            dir=new Vector3(-Cos(angle),-Max(.18f,.77f*Sin(angle)),.36f).normalized;
        }
        // Integrate the wind instead of rotating the entire sky whenever
        // the bearing shifts. The same flow advects cloud shadows and spray.
        windSurge=reduceWind?.44f:Clamp01(.49f+.24f*Sin(.69f*seconds)+.31f*Sin(.231f*seconds+.58f)+.11f*Cos(1.79f*seconds));
        snowFlow+=Downwind*(dt*(1.64f+gust*3.71f+storm*(5.8f+windSurge*5.4f)));
        CloudDeck(storm);Shader.SetGlobalVector("_SnowFlow",snowFlow);
        Shader.SetGlobalFloat("_SpindriftPulse",Clamp01(windSurge+blast*.46f));
        Shader.SetGlobalFloat("_PolarNight",night);
        Shader.SetGlobalFloat("_GlacierFilter",Clamp01(prefs.snowFilter)*(1-night));
        Shader.SetGlobalFloat("_Rime",world.real?visor:0);
        sun.transform.rotation=Quaternion.LookRotation(dir);
        sun.color=Color.Lerp(Color.Lerp(new Color(1,.873f,.719f),new Color(1,.51f,.29f),twilight),new Color(.83f,.91f,.98f),storm);
        sun.intensity=(2.19f-.31f*twilight)*(1-.86f*storm);
        if(world.real){
            sun.intensity*=Lerp(1,.126f,night);
            sun.color=Color.Lerp(sun.color,new Color(.33f,.53f,1),night);
            RenderSettings.ambientIntensity=Lerp(1,.16f,night);
            RenderSettings.ambientSkyColor=Color.Lerp(new Color(.68f,.79f,.91f),new Color(.04f,.08f,.18f),night);
        }
        Shader.SetGlobalVector("_WinterSun",-dir);
        Shader.SetGlobalFloat("_Gloom",twilight);
        Shader.SetGlobalFloat("_Storm",storm);
        if(beam.sqrMagnitude<.01f)beam=cam.transform.forward;
        beam=Vector3.Slerp(beam,cam.transform.forward,1-Exp(-dt*13));
        Shader.SetGlobalVector("_LampDir",beam);
        var origin=hero.Hood+Vector3.down*.113f;
        Shader.SetGlobalVector("_LampAt",origin);
        // Props use URP Lit and need the same environmental fog as the custom terrain.
        RenderSettings.fog=storm>.005f;
        RenderSettings.fogMode=FogMode.Exponential;
        RenderSettings.fogDensity=storm*(world.real?.027f:.047f);RenderSettings.fogColor=Color.Lerp(new Color(.626f,.676f,.737f),new Color(.148f,.199f,.269f),night);
        if(reduceWind||storm<.01f)return;
        snowLoad+=dt*storm*(world.real?354+198*windSurge:326);
        var airflow=Downwind;
        while(snowLoad>=1){
            snowLoad--;
            var originSnow=cam.transform.position+cam.transform.forward*Range(2.6f,19)+cam.transform.right*Range(-11,11)+Vector3.up*Range(-1.3f,10)-airflow*3;
            powder.Emit(new ParticleSystem.EmitParams{position=originSnow,velocity=airflow*(3.76f+2*gust+windSurge*4.52f)+Vector3.up*Range(-1.54f,-.42f),
                startSize=Range(.008f,.024f),startColor=new Color(.92f,.95f,1,.71f),startLifetime=Range(.95f,1.62f)},1);
        }
    }
}
