using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    // The GLO-30 raster rounds off the last ridge. Preserve the underlying
    // survey and overlay a modelled summit, narrowing into a short crest.
    // The contact surface, altimeter and point inspection share one mesh.
    const int CrownCells=188;
    const float CrownStep=2, SummitLevel=8611-4900;
    Vector3[] crown;
    Vector2 crownCorner;
    void SummitCrown(){
        var tip=sites[6];
        int pitch=CrownCells+1;
        crownCorner=new Vector2(tip.x,tip.z)-Vector2.one*(CrownCells*CrownStep*.5f);
        var pts=new Vector3[pitch*pitch];var shade=new Color32[pts.Length];
        float diff=SummitLevel-tip.y;
        for(int j=0;j<pitch;j++)for(int i=0;i<pitch;i++){
            float x=crownCorner.x+i*CrownStep,z=crownCorner.y+j*CrownStep;
            float east=x-tip.x,north=z-tip.z;
            float along=.922f*east-.387f*north,across=.387f*east+.922f*north;
            float bend=6.3f*Sin(along*.041f)*Ease(4,47,Abs(along));
            float radius=new Vector2(along*.89f,(across+bend)*1.24f).magnitude;
            float bed=AlpineHeight(x,z);
            float wave=N(along,across*.68f,.058f);
            float crease=.61f*N(x,z,.17f)+.37f*N(x,z,.39f);
            float rise=diff*Pow(Clamp01(1-radius/149),1.33f);
            float ripple=(.78f*wave+.43f*crease)*Ease(2,9,radius);
            float ridge=bed+rise+ripple;
            float height=Lerp(SummitLevel-.055f*radius,ridge,Ease(3,15,radius));
            height=Min(height,SummitLevel-clampCrest(radius));
            float fade=Ease(113,154,radius);
            height=Lerp(height,bed-1.8f,fade);
            int k=j*pitch+i;pts[k]=new(x,height,z);
            shade[k]=new Color(.08f+.16f*wave,.05f,.87f+.16f*wave,.92f+.13f*crease);
        }
        static float clampCrest(float radius)=>Min(radius*.07f,4f);
        crown=pts;
        sites[6]=new Vector3(tip.x,SummitLevel,tip.z);
        Install("Gipfelschneide",pts,shade,Grid(pitch,pitch),true);
        Debug.Log($"K2_CROWN datum {tip.y+4900:F2} surface {Height(tip.x,tip.z)+4900:F2}");
    }
    float CrownHeight(float x,float z,float bed){
        if(crown==null)return bed;
        float a=(x-crownCorner.x)/CrownStep,b=(z-crownCorner.y)/CrownStep;
        if(a<0||b<0||a>=CrownCells||b>=CrownCells)return bed;
        int i=(int)a,j=(int)b;a-=i;b-=j;
        int k=j*(CrownCells+1)+i;
        float l=crown[k].y,r=crown[k+1].y,t=crown[k+CrownCells+1].y,w=crown[k+CrownCells+2].y;
        return Max(bed,a+b<=1?l+(r-l)*a+(t-l)*b:w+(r-w)*(1-b)+(t-w)*(1-a));
    }
}
