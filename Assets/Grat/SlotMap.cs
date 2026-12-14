using UnityEngine;
using static UnityEngine.Mathf;
sealed partial class RidgeWorld {
    readonly System.Collections.Generic.List<Vector4> chartIce=new();
    public const int ReliefPixels=512;
    public const float ReliefSide=512;
    // Local plan, 1 m per texel. Sample the playable fracture height, then
    // add a cartographic symbol at the foot of the larger ice towers.
    public Texture2D NearChart(Vector2 mid,Texture2D tex){
        int size=ReliefPixels;
        float step=ReliefSide/size;
        var origin=mid-Vector2.one*(ReliefSide*.5f);
        if(!tex)tex=new Texture2D(size,size,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
        var heights=new float[size*size];var ink=new Color32[size*size];
        for(int z=0;z<size;z++)for(int x=0;x<size;x++){
            heights[x+z*size]=Height(WestK+origin.x+(x+.5f)*step,SouthK+origin.y+(z+.5f)*step);
        }
        for(int z=0;z<size;z++)for(int x=0;x<size;x++){
            int i=x+z*size;
            float h=heights[i],a=(heights[Min(size-1,x+1)+z*size]-heights[Max(0,x-1)+z*size])*.5f;
            float b=(heights[x+size*Min(size-1,z+1)]-heights[x+size*Max(0,z-1)])*.5f;
            float shade=Clamp01(.72f+(.38f*a-.16f*b)/Sqrt(1+a*a+b*b));
            float edges=Abs(h-10*Round(h*.1f));
            shade-=.17f*(1-SmoothStep(0,1,Clamp01(edges/(.15f+Min(.91f,Sqrt(a*a+b*b))))));
            var color=Color.Lerp(new Color(.22f,.34f,.41f),new Color(.95f,.96f,.91f),shade);
            Vector3 pt=new(WestK+origin.x+x+.5f,h,SouthK+origin.y+z+.5f);
            if(ContainsSurvey(pt)&&LipDepth(pt)>.38f)color=Color.Lerp(new Color(.09f,.53f,.64f),new Color(.027f,.189f,.285f),Clamp01(LipDepth(pt)/7));
            ink[i]=color;
        }
        foreach(var v in chartIce){
            float cx=v.x-WestK-origin.x,cz=v.y-SouthK-origin.y,r=Max(1.34f,v.z);
            if(cx< -r||cx>size+r||cz< -r||cz>size+r||v.w<1.84f)continue;
            for(int j=Max(0,(int)(cz-r));j<=Min(size-1,(int)(cz+r));j++)
            for(int i=Max(0,(int)(cx-r));i<=Min(size-1,(int)(cx+r));i++){
                float dx=(i-cx)/r,dz=(j-cz)/r;
                if(Abs(dx)+.68f*Abs(dz)<.87f)
                    ink[i+j*size]=Color.Lerp(new Color(.22f,.44f,.55f),new Color(.54f,.78f,.84f),Clamp01(.41f+dz*.5f-dx*.7f));
            }
        }
        tex.SetPixels32(ink);tex.Apply(true,false);return tex;
    }
}

public partial class Expedition {
    Texture2D localChart;
    Vector2 localCentre;
    bool signalChart;
    void SlotChart(RidgeGame r,float step,float mid,float top){
        var t=r.world;
        float size=RidgeWorld.ReliefSide;
        if(extentK>450)return;
        if(!localChart||(localCentre-centreK).sqrMagnitude>68*68&&!dragK){
            localCentre=centreK;localChart=t.NearChart(localCentre,localChart);
        }
        var delta=(localCentre-centreK)/step;
        float width=size/step;
        float fade=Clamp01((450-extentK)*.006f);
        Paper(mid+delta.x-width*.5f,top-delta.y-width*.5f,width,width,new Color(1,1,1,fade),localChart);
    }
    void RescueKey(float left){
        var r=ridge;
        PrintK(left,24,320,30,"K2    /    FUNKNOTRUF",19,lampGold,true);
        PrintK(left-2,53,325,57,"NORDKANTE",38,white,true);
        PrintK(left,120,320,29,"Seilwinde    /    "+RoundToInt(r.ToPost)+" m",20,chalk,true);
        Paper(left,166,329,1,rule);
        string[] clues={"Die Winde steht am Nordrand.","Die Spalte endet weiter westlich.","Du kannst das Ende umrunden","oder die Leiter mit J auflegen.","Auf der Leiter G halten.","Am Posten U drücken."};
        for(int i=0;i<clues.Length;i++)PrintK(left,183+i*29,335,28,clues[i],19,i==0?lampGold:chalk);
        Paper(left,377,19,10,new Color(.027f,.189f,.285f));PrintK(left+30,366,284,31,"Gletscherspalte",18,pale);
        Paper(left,407,19,10,new Color(.41f,.63f,.77f));PrintK(left+30,396,284,31,"Eistürme",18,pale);
        Paper(left,440,329,1,rule);
    }
}
