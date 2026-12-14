using UnityEngine;
using static UnityEngine.Mathf;

// Local, procedurally recorded one-shots. Each event starts at the point of contact.
sealed class RidgeSound {
    static readonly AudioClip[,] samples=new AudioClip[25,3];
    static readonly float[] lengths={.33f,.53f,.46f,.25f,.36f,.68f,.373f,.4f,1.17f,1.86f,.84f,1.08f,.34f,.48f,.69f,1.3f,.42f,.33f,.56f,.83f,1.46f,.62f,2.11f,3.24f,.67f};
    static readonly float[] gains={.27f,.54f,.6f,.16f,.37f,.54f,.33f,.22f,.11f,.18f,.16f,.26f,.34f,.22f,.63f,.34f,.29f,.24f,.25f,.24f,.106f,.22f,.18f,.21f,.146f};
    readonly AudioSource[] pool=new AudioSource[16];
    readonly AudioSource[] returns=new AudioSource[5];
    int reflected;
    int voice,pattern;
    public int count;
    public RidgeSound(Transform root){
        for(int j=0;j<pool.Length;j++){
            var speaker=Kit.Node(root,"Bergklang "+j,Vector3.zero).gameObject.AddComponent<AudioSource>();
            speaker.dopplerLevel=0;speaker.loop=false;speaker.playOnAwake=false;
            speaker.minDistance=4.35f;speaker.maxDistance=54;speaker.spatialBlend=.91f;
            speaker.rolloffMode=AudioRolloffMode.Logarithmic;speaker.spread=36;pool[j]=speaker;
        }
        for(int i=0;i<returns.Length;i++){
            var go=Kit.Node(root,"Felshall "+i,Vector3.zero).gameObject;
            var a=go.AddComponent<AudioSource>();
            a.playOnAwake=false;a.dopplerLevel=0;a.spatialBlend=.86f;a.spread=72;
            a.minDistance=8;a.maxDistance=70;a.priority=155;
            go.AddComponent<AudioLowPassFilter>().cutoffFrequency=1590;
            returns[i]=a;
        }
        if(samples[0,0]!=null)return;
        for(int type=0;type<lengths.Length;type++)for(int k=0;k<3;k++)samples[type,k]=Record(type,k);
    }
    public void Play(Vector3 p,int type,float power,bool muted){
        count++;if(muted)return;
        var speaker=pool[voice++%pool.Length];
        speaker.transform.position=p;
        speaker.pitch=1+.091f*Sin(pattern*2.39f)+.023f*Sin(pattern*.42f);
        speaker.panStereo=0;speaker.priority=type==1||type==2?62:type==7?131:100;
        speaker.volume=Clamp01(power)*gains[type];
        speaker.clip=samples[type,(++pattern+type)%3];speaker.Play();
        if(type==1||type==2||type==14||type==12&&pattern%4==2){
            var side=Quaternion.Euler(0,pattern*137,0)*Vector3.forward;
            if(Physics.Raycast(p+Vector3.up*.44f,side,out var bounce,55,RidgeWorld.Collision)&&bounce.distance>3.5f){
                var echo=returns[reflected++%returns.Length];
                echo.transform.position=bounce.point;echo.clip=speaker.clip;
                echo.pitch=speaker.pitch*.95f;
                echo.volume=speaker.volume*.27f;
                echo.PlayDelayed(.021f+2*bounce.distance/343);
            }
        }
    }
    static AudioClip Record(int type,int variation){
        int hz=24000;var duration=lengths[type];
        var data=new float[RoundToInt(hz*duration)];
        var rnd=new System.Random(5279*type+variation*7413);
        float Noise()=>2f*(float)rnd.NextDouble()-1;
        float lo=0,mid=0,hiss=0,swell=0,filter=0,peak=.04f;
        float pitch=.96f+variation*.045f;
        for(int i=0;i<data.Length;i++){
            float time=i/(float)hz,t=time*pitch,u=time/duration;
            float n=Noise();lo=Lerp(lo,n,.034f);mid=Lerp(mid,n,.17f);hiss=Lerp(hiss,n,.66f);
            float crack=Abs(n)>.972f?Noise():0;
            filter=filter*.855f+crack*.76f;
            swell=Lerp(swell,filter,.031f);
            float Echo(float start,float scale,float rate)=>t<start?0:scale*Exp((start-t)*rate);
            float ping=Sin(t*6921)+.7f*Sin(11031*t)+.53f*Sin(19320*t);
            float noise=mid*.84f+lo*1.64f;
            float res=Sin(t*1251)*.34f+Sin(t*2171)*.21f;
            float Strike(float start,float freq){
                float a=t-start;
                return a<=0?0:(Sin(a*freq)+.27f*Sin(a*freq*2.009f)+.081f*Sin(a*freq*3.12f))*Min(1,a*68)*Exp(-a*2.71f);
            }
            float s=type switch{
                0=>(noise+.42f*filter)*Echo(0,.72f,14)+hiss*Echo(.036f,.36f,23),
                1=>n*Echo(0,.88f,102)+ping*Echo(.004f,.36f,27)+res*Echo(.008f,.77f,16)+noise*Echo(.02f,.86f,9)+
                    (ping*.13f+mid)*Echo(.17f,.23f,15),
                2=>(hiss+filter*.67f)* (Echo(0,1,68)+Echo(.041f,.9f,53)+Echo(.065f,.63f,57)+Echo(.143f,.34f,22))+
                    .29f*Sin(8302*t+7950*t*t)*Echo(.003f,1,27)+noise*Echo(.106f,.39f,8),
                3=>noise*Echo(0,.56f,20)+ping*Echo(.008f,.18f,42)+filter*Echo(.043f,.48f,28),
                4=>ping*(Echo(0,.22f,28)+Echo(.071f,.16f,25))+hiss*Echo(.006f,.37f,16)+lo*Echo(.031f,1,8),
                5=>(noise+.53f*filter+.16f*hiss)*Sin(PI*u)*(1.1f+.33f*Sin(t*55)),
                6 or 7=>(lo*1.54f+.087f*Sin(376*t))*Echo(.019f,1,20)+(filter*.53f+hiss*.34f+noise)*(.16f+Abs(swell)*3.4f)*
                    (Echo(.012f,1,8)+Echo(.089f+.012f*variation,.71f,11))+hiss*Echo(.028f,.39f,18),
                8=>(mid-lo+.184f*n)*Pow(Sin(u*PI),1.36f)*(.9f-.2f*Sin(u*6.28f)),
                9=>(lo*2+swell+.17f*Sin(333*t+11*Sin(7*t)))*Min(1,t*9)*Exp(-t*1.98f),
                10=>(.7f*mid+lo+filter*.29f)*(Echo(.041f,1,19)+Echo(.14f,.64f,16)+Echo(.41f,1,10)),
                12=>(noise+Sin(781*t)*.22f)*Echo(.002f,1,22)+filter*(Echo(.03f,.78f,21)+Echo(.105f,.47f,16))+ping*Echo(.018f,.075f,24),
                13=>(noise*.36f+hiss*.63f+filter*.25f)*Pow(Sin(u*PI),1.6f)*(.82f+.18f*Sin(t*92+Sin(t*317))),
                14=>(lo*3+Sin(2*PI*t*(99-49*Min(t,.65f)))*.61f)*Echo(.01f,1,9)+noise*Echo(.026f,1,7)+ping*Echo(.11f,.14f,22),
                15=>(lo*2.17f+mid*.53f+hiss*.12f)*Sin(PI*u)*(.9f+.19f*Sin(t*27)),
                16=>(filter+noise*.43f)*(Echo(.007f,1,18)+Echo(.094f,.82f,21)+Echo(.173f,.63f,18))+lo*Echo(.03f,1,11),
                17=>(ping*.12f+res*.24f+hiss)*Echo(.009f,.8f,37)+filter*Echo(.036f,.49f,15)+lo*Echo(.012f,1,17),
                18=>(hiss*.3f+lo*2.1f+noise*.36f)*Sin(u*PI)*(.72f+.17f*Sin(t*68))+filter*Echo(.067f,.56f,9),
                19=>.43f*(hiss-mid)*(Echo(.014f,1,18)+Echo(.49f,.9f,14))+.32f*(Strike(.078f,4990)+Strike(.22f,6697))*Echo(.07f,1,3),
                20=>(.69f*hiss-mid*.46f+lo*.82f)*Pow(Max(0,Sin(u*PI)),1.82f)*(.47f+.53f*SmoothStep(0,1,Min(1,u*5)))+filter*Echo(.025f,.25f,27),
                21=>.7f*noise*Echo(.004f,1,21)+(.91f*Strike(.009f,2215)+.45f*Strike(.016f,6012)+.27f*Strike(.044f,9832))*Exp(-t*7),
                22=>(lo*3+noise*.48f)*Echo(.035f,1,2.6f)+(.33f*Sin(t*370-39*t*t)+.26f*Sin(t*598-122*t*t))*Echo(.121f,.57f,1.61f)+hiss*Echo(.23f,.77f,41),
                23=>Strike(.04f,1382)+.78f*Strike(.39f,2071)+.61f*Strike(.77f,2765)+.66f*Strike(1.12f,3483)+.53f*Strike(1.48f,4143),
                24=>.31f*Sin(t*2*PI*862)*(Echo(.052f,1,18)+Echo(.195f,1,18))+
                    .32f*Sin(t*2*PI*1293)*Echo(.342f,1,10)+.13f*hiss*Echo(0,1,6),
                _=>(lo*2.2f+.27f*hiss+filter*.96f)*Min(1,t*26)*Exp(-t*4.7f)
            };
            data[i]=s*Min(1,u*297)*Min(1,(1-u)*14);peak=Max(peak,Abs(data[i]));
        }
        for(int i=0;i<data.Length;i++)data[i]*=.88f/peak;
        var clip=AudioClip.Create("Grat "+type+"."+variation,data.Length,1,hz,false);clip.SetData(data,0);
        return clip;
    }
}
