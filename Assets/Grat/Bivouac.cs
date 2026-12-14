using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static Kit;

sealed partial class RidgeGame {
    Transform bivouac;
    float outdoorWind;
    public void Interior(bool enter){
        if(!enter){
            if(bivouac)bivouac.gameObject.SetActive(false);
            wind.volume=outdoorWind;cam.farClipPlane=31000;cam.nearClipPlane=.052f;return;
        }
        if(!bivouac)BuildBivouac();
        bivouac.gameObject.SetActive(true);
        Shader.SetGlobalFloat("_Rime",0);Shader.SetGlobalFloat("_PolarNight",0);
        outdoorWind=wind.volume;wind.volume*=.14f;
        cam.fieldOfView=58;cam.nearClipPlane=.032f;cam.farClipPlane=6.5f;
        cam.transform.SetPositionAndRotation(bivouac.position+new Vector3(.59f,1.12f,-1.69f),Quaternion.Euler(9,-19,0));
        RenderSettings.fog=false;
        Shader.SetGlobalFloat("_Storm",0);Shader.SetGlobalFloat("_Gloom",.72f);
    }
    void BuildBivouac(){
        var t=bivouac=Node(world.root,"Biwak • Innenraum",new Vector3(0,4900,0));
        Color dark=new(.073f,.103f,.13f),floor=new(.14f,.18f,.21f),metal=new(.49f,.55f,.53f),red=new(.73f,.124f,.052f),
            ropeCol=new(.96f,.39f,.07f),wool=new(.16f,.26f,.31f),silver=new(.78f,.8f,.74f);
        Box(t,new(0,-.055f,0),new(3.9f,.11f,4.8f),floor);
        var skin=new Material(Resources.Load<Shader>("Ripstop"));
        Vector3 Arch(float a,float z,float scale=1){
            float r=scale*(1-.032f*Pow(Sin((z+2.4f)*PI/1.2f),2)+.0065f*Sin(71*a+4*z));
            return new(1.86f*r*Cos(a),2.06f*r*Sin(a),z);
        }
        void Fly(bool end){
            int w=97,h=49;
            var v=new Vector3[w*h];var c=new Color32[v.Length];var tris=new int[(w-1)*(h-1)*6];
            int count=0;
            for(int j=0;j<h;j++)for(int i=0;i<w;i++){
                int k=j*w+i;
                float a=i*PI/(w-1),b=j/(h-1f);
                v[k]=end?Arch(a,2.39f,b):Arch(a,-2.4f+b*4.8f);
                c[k]=i%24==0?new Color(.49f,.24f,.064f,.85f):new Color(.94f,.56f,.146f,.94f);
                if(i*j==0)continue;
                tris[count++]=k;tris[count++]=k-w;tris[count++]=k-1;
                tris[count++]=k-1;tris[count++]=k-w;tris[count++]=k-w-1;
            }
            var o=world.Install("Zeltbahn",v,c,tris,false,null,skin);o.transform.SetParent(t,false);
        }
        Fly(false);Fly(true);
        for(int j=-2;j<=2;j++)for(int i=0;i<32;i++){
            float a=i*PI/32;
            Rod(t,Arch(a,j*1.185f,.969f),Arch(a+PI/32,j*1.185f,.969f),.033f,dark);
        }
        for(int i=1;i<=3;i++)Rod(t,Arch(PI*i/4,-2.24f,.941f),Arch(PI*i/4,2.24f,.941f),.022f,dark);
        for(int side=-1;side<=1;side+=2){
            Box(t,new(side*1.23f,.07f,.37f),new(.78f,.14f,2.41f),wool);
            for(int j=0;j<14;j++){
                var q=Ball(t,new(side*1.23f,.22f,.18f+j*.126f),new(.71f-.08f*Sin(j*.45f),.217f,.258f),side>0?red:ropeCol);
                q.localRotation=Quaternion.Euler(0,j*1.3f,0);
            }
            Ball(t,new(side*1.23f,.32f,1.77f),new(.65f,.24f,.38f),dark);
        }
        // Instrument case and medical supplies.
        Box(t,new(-.31f,.245f,1.52f),new(1.21f,.49f,.72f),wool);
        Box(t,new(-.31f,.494f,1.52f),new(1.245f,.09f,.75f),floor);
        foreach(float x in new[]{-.85f,.23f}){
            Box(t,new(x,.233f,1.137f),new(.038f,.47f,.036f),metal);
            Box(t,new(x,.435f,1.112f),new(.102f,.155f,.061f),silver);
        }
        Box(t,new(-.29f,.32f,1.135f),new(.35f,.048f,.053f),dark);
        Box(t,new(.54f,.24f,1.86f),new(.43f,.48f,.32f),red);
        Box(t,new(.54f,.24f,1.696f),new(.23f,.067f,.015f),silver);
        Box(t,new(.54f,.24f,1.696f),new(.067f,.23f,.015f),silver);
        for(int j=0;j<3;j++){
            var a=new Vector3(.48f+.129f*j,0,1.13f-.166f*j);
            Rod(t,a+up*.07f,a+up*.77f,.194f,j==1?wool:red);
            Ball(t,a+up*.77f,new(.196f,.17f,.196f),metal);
            Rod(t,a+up*.79f,a+up*.9f,.068f,dark);
            Rod(t,a+up*.895f-right*.056f,a+up*.895f+right*.055f,.026f,silver);
            for(int k=0;k<3;k++)Rod(t,a+up*(.12f+.269f*k),a+up*(.156f+.269f*k),.198f,k==1?silver:dark);
        }
        // Transceiver, coils, mug and hanging lamp.
        var radio=Box(t,new(.056f,.68f,1.416f),new(.13f,.29f,.083f),dark);
        Box(t,new(.056f,.734f,1.372f),new(.095f,.067f,.01f),new Color(.47f,.86f,.54f));
        Rod(t,new(.017f,.821f,1.41f),new(.017f,1.087f,1.41f),.012f,dark);
        for(int i=0;i<5;i++)Box(t,new(.056f,.58f+i*.015f,1.372f),new(.1f,.007f,.01f),metal);
        for(int k=0;k<6;k++){
            var line=new Vector3[41];
            for(int i=0;i<=40;i++){
                float a=i*PI/20;line[i]=new(-.565f+.285f*Cos(a),.553f+.019f*k+.006f*Sin(3*a),1.54f+.189f*Sin(a+.03f*k));
            }
            Cord(t,line,.021f,ropeCol);
        }
        Rod(t,new(-.15f,.543f,1.276f),new(-.15f,.69f,1.276f),.132f,silver);
        Rod(t,new(-.15f,.688f,1.276f),new(-.15f,.694f,1.276f),.119f,dark);
        var hook=new Vector3(.11f,1.54f,.38f);
        Rod(t,hook,hook+up*.49f,.014f,dark);
        var lantern=Rod(t,hook-up*.161f,hook,.14f,Color.white);
        lantern.GetComponent<Renderer>().material.SetColor("_EmissionColor",new Color(5,2.87f,.84f));
        foreach(float y in new[]{-.157f,0})Rod(t,hook+up*y,hook+up*(y+.031f),.175f,dark);
        var light=Node(t,"Sturmlicht",hook+down*.25f).gameObject.AddComponent<Light>();
        light.type=LightType.Point;light.range=4;light.intensity=3.16f;light.color=new Color(1,.734f,.457f);
    }
}
