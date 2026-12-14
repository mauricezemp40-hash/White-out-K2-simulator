using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    readonly Skin[] skins=new Skin[3];
    // At the rock traverse make the snow edge round at boot scale.
    // Match the outer triangles of the 20 cm survey along all four seams.
    const float bandX=22,bandZ=84,bandStep=.05f;
    const int B=440;
    const float extent=B*bandStep;
    readonly float[] band=new float[(B+1)*(B+1)];
    static bool OnBand(float x,float z)=>x>=bandX&&x<bandX+extent&&z>=bandZ&&z<bandZ+extent;
    void BuildBand(){
        var v=new Vector3[band.Length];var colors=new Color32[band.Length];
        for(int j=0;j<=B;j++){
            Row(j,bandX,bandZ,bandStep,B,band,colors);
            for(int i=0;i<=B;i++){
                int k=j*(B+1)+i;
                float x=bandX+i*bandStep,z=bandZ+j*bandStep;
                int margin=Min(Min(i,B-i),Min(j,B-j));
                if(margin<12)band[k]=Lerp(LowHeight(x,z),band[k],Ease(0,12,margin));
                v[k]=new(x,band[k],z);
            }
        }
        Install("Felsband • Schneesaum",v,colors,Grid(B+1,B+1),true);
    }
    float BandHeight(float x,float z){
        float u=Clamp((x-bandX)/bandStep,0,B-.0001f),v=Clamp((z-bandZ)/bandStep,0,B-.0001f);
        int i=(int)u,j=(int)v,k=j*(B+1)+i;u-=i;v-=j;
        float a=band[k],b=band[k+1],c=band[k+B+1],d=band[k+B+2];
        return u+v<=1?a+(b-a)*u+(c-a)*v:d+(b-d)*(1-v)+(c-d)*(1-u);
    }
    // Higher-resolution terrain at the three climbable steps. The collision mesh,
    // inverse grip query and render mesh all read the same piecewise-linear field.
    sealed class Skin {
        public readonly int width,depth;
        readonly float x0,x1,z0,z1;
        const float dx=.04f,dz=.02f;
        readonly float[] altitude;
        public bool Inside(float x,float z)=>x>=x0&&x<x1&&z>=z0&&z<z1;
        public Skin(RidgeWorld world,Face f){
            float reach=Round(f.width/Step)*Step;
            x0=f.x-reach;x1=f.x+reach;z0=f.z-.6f;z1=f.Back+.6f;
            width=RoundToInt((x1-x0)/dx)+1;depth=RoundToInt((z1-z0)/dz)+1;
            altitude=new float[width*depth];
            var vertices=new Vector3[altitude.Length];var colors=new Color32[altitude.Length];
            for(int i=0;i<width;i++){
                float x=x0+dx*i;
                float ratio=Abs(x-f.x)/reach;
                float edge=Ease(.52f,.918f,ratio);
                float irregularity=Ease(1,.81f,ratio);
                float channel=N(x,.24f,.873f)+.28f*N(x,.46f,2.13f);
                float topOffset=Max(.02f,.114f+.223f*channel+.026f*Sin(x*5.03f+channel*2.11f)+edge*.173f*Cos(x*4.15f));
                for(int j=0;j<depth;j++){
                    int k=i+j*width;
                    float z=z0+dz*j;
                    float original=world.LowHeight(x,z);
                    float w=irregularity*Hut(z,f.z-.04f,f.Back+.04f,.56f);
                    float raw=Clamp01((z-f.z)/f.span);
                    float bottom=Ease(0,.16f,raw);
                    float t=raw;
                    float strata=Sin(x*1.47f+raw*14)+.24f*Sin(x*2.42f+raw*29.1f);
                    float scale=f.ice?1:.73f;
                    float lean=Sin(3.14f*raw);
                    float y0=f.baseY+(f.topY-f.baseY)*raw;
                    float rib=N(x+.164f*y0,y0,.95f);
                    float relief=N(x+.26f*y0,y0,2.88f);
                    float pocket=Abs(N(x-.31f*y0,y0,1.24f));
                    float furrow=Ease(.097f,.015f,pocket);
                    float reliefY=channel*.58f+rib*.58f+.109f*relief-.093f*furrow+.072f*strata;
                    float outcrop=edge*Sin(PI*t)*(.5f*Sin(4.46f*x-3.19f*t)+.21f*strata);
                    if(!f.ice){
                        // Tilted, broken beds seat the hands between narrow lips.
                        float ledge=Sin(y0*8.14f+x*2.3f+rib*1.4f);
                        reliefY+=.161f*Clamp(ledge*2.16f,-1,1);
                    }
                    float h=y0+scale*reliefY*lean+outcrop;
                    h+=.122f*Sin(raw*2*PI)*-1;
                    h+=topOffset*Ease(.55f,1,raw);
                    h+=.11f*Ease(.77f,.91f,raw)*Ease(1,.94f,raw);
                    if(j>0&&raw>.001f&&raw<.999f)h=Max(h,altitude[k-width]+.013f);
                    h=Lerp(original,h,w);
                    altitude[k]=h;vertices[k]=new(x,h,z);
                    float crust=Ease(.885f,.998f,raw+.061f*rib+.021f*relief)*Ease(f.Back+.34f,f.Back+.08f,z);
                    float bottomRim=Ease(.085f,.005f,raw);
                    float frost=Clamp01(.25f+crust+.73f*bottomRim);
                    float frostRock=(1-crust*.87f)*(.82f-.22f*relief);
                    float blue=f.ice?Clamp01(1-.86f*crust-.48f*bottomRim):0;
                    float gleam=Clamp01(.71f+.21f*raw+.24f*rib+.13f*relief+.12f*strata-.13f*furrow);
                    float ao=Lerp(1,gleam,Hut(z,f.z+.2f,f.Back-.17f,.27f));
                    var c=new Color(f.ice?.018f:frostRock,blue,frost,ao);
                    int ix=RoundToInt((x-West)/Step),iz=RoundToInt((z-South)/Step);
                    colors[k]=Color.Lerp(world.mask[ix+(NX+1)*iz],c,w);
                }
            }
            world.Install(f.name+" • Kontaktfläche",vertices,colors,Grid(width,depth),true);
        }
        public float Height(float x,float z){
            float u=Clamp((x-x0)/dx,0,width-1.001f),v=Clamp((z-z0)/dz,0,depth-1.001f);
            int i=(int)u,j=(int)v;u-=i;v-=j;
            int n=i+j*width;
            float a=altitude[n],b=altitude[n+1],c=altitude[n+width],d=altitude[n+width+1];
            return u+v<=1?a+(b-a)*u+(c-a)*v:d+(b-d)*(1-v)+(c-d)*(1-u);
        }
    }
    int[] Hollow(int[] triangles,Vector3[] v){
        bool near=v[0].x<bandX+extent&&v[^1].x>bandX&&v[0].z<bandZ+extent&&v[^1].z>bandZ;
        foreach(var f in walls){
            var min=v[0];var max=v[^1];
            if(min.x<=f.x+f.width&&max.x>=f.x-f.width&&min.z<=f.Back+.6f&&max.z>=f.z-.6f)near=true;
        }
        if(!near)return triangles;
        int n=0;
        for(int j=0;j<triangles.Length;j+=6){
            var p=v[triangles[j]]+new Vector3(.1f,0,.1f);
            bool skip=OnBand(p.x,p.z);
            foreach(var skin in skins)if(skin.Inside(p.x,p.z)){skip=true;break;}
            if(skip)continue;
            for(int k=0;k<6;k++)triangles[n++]=triangles[j+k];
        }
        System.Array.Resize(ref triangles,n);
        return triangles;
    }
}
