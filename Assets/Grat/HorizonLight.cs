using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    // Store horizons facing the morning sun, south and the evening sun as
    // tangents in a linear texture. Keep diffuse light in the shadow of a ridge.
    void HorizonLight(){
        var data=new Color32[survey.Length];
        for(int j=0;j<WgsH;j++)for(int i=0;i<WgsW;i++){
            float h=Dem(i,j),a=0,b=0,c=0,concavity=0;
            for(int d=1;d<173;d+=1+d/4){
                int e=RoundToInt(.33f*d);float k=1/(d*26.99f);
                a=Max(a,(Dem(i+d,j-e)-h)*k);
                b=Max(b,(Dem(i,j-d)-h)/(d*dz));
                c=Max(c,(Dem(i-d,j-e)-h)*k);
                if(d==2||d==5||d==11)concavity+=k*(Dem(i+d,j)+Dem(i-d,j)+Dem(i,j+d)+Dem(i,j-d)-4*h)*.13f;
            }
            data[j*WgsW+i]=new Color(a*.5f,b*.5f,c*.5f,Clamp(.84f-concavity,.3f,1));
        }
        var tex=new Texture2D(WgsW,WgsH,TextureFormat.RGBA32,false,true){wrapMode=TextureWrapMode.Clamp};
        tex.SetPixels32(data);tex.Apply(false,true);
        surface.SetTexture("_Ridgelines",tex);
        surface.SetVector("_SurveyBounds",new Vector4(WestK-dx*.5f,SouthK-dz*.5f,dx*WgsW,dz*WgsH));
    }
}
