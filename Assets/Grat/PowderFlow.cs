using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;
using System.Collections.Generic;

sealed partial class RidgeGame {
    // Two sources share a transparent mesh. Local smoke uses wind advection.
    // The distant slide follows gravity through samples of the survey surface.
    Mesh cloudsMesh;
    readonly List<Vector3> cards=new(448);
    readonly List<Color32> opacity=new(448);
    readonly List<Vector2> texels=new(448);
    readonly List<int> cardIndex=new(672);
    const int Nodes=61;
    readonly Vector3[] chute=new Vector3[Nodes];
    readonly float[] passage=new float[Nodes];
    float avalancheAt=2.8f;
    bool echoed;
    public int powderCount;
    void Chute(){
        var obj=Kit.Node(world.root,"Südwand · Pulverschnee",zero).gameObject;
        cloudsMesh=obj.AddComponent<MeshFilter>().sharedMesh=new Mesh{name="Pulverfront"};
        cloudsMesh.MarkDynamic();
        var rr=obj.AddComponent<MeshRenderer>();rr.sharedMaterial=new Material(Resources.Load<Shader>("PowderCloud"));
        rr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;rr.receiveShadows=false;
        Vector3 point=world.P(10662,6591);
        chute[0]=point;float speed=9;
        for(int i=1;i<Nodes;i++){
            var normal=world.Normal(point.x,point.z,21);
            var descent=ProjectOnPlane(down,normal);descent.y=0;
            var steer=(back*1.18f+descent.normalized+right*(.35f*Sin(i*.24f))).normalized;
            Vector3 target=point+steer*18;
            target.y=world.Height(target.x,target.z);
            float drop=Clamp(point.y-target.y,-3,22);
            speed=Clamp(Sqrt(Max(15,speed*speed+14*drop-42)),10,57);
            passage[i]=passage[i-1]+Distance(point,target)/speed;
            chute[i]=point=target;
        }
        if(test)Debug.Log("POWDER "+chute[0]+" to "+point+" seconds "+passage[Nodes-1]);
    }
    void CloudCard(Vector3 pos,float size,float width,float seed,float age,float power,bool red=false){
        if(power<.008f||size<.03f)return;
        var tr=cam.transform;
        var axis=tr.right*(size*width);var top=tr.up*size;
        var tone=(Color32)new Color(Repeat(seed,1),Clamp01(age),red?1:0,Clamp01(power));
        int n=cards.Count;
        cards.Add(pos-axis-top);cards.Add(pos-axis+top);cards.Add(pos+axis+top);cards.Add(pos+axis-top);
        texels.Add(new(-1,-1));texels.Add(new(-1,1));texels.Add(new(1,1));texels.Add(new(1,-1));
        for(int i=0;i<4;i++)opacity.Add(tone);
        cardIndex.Add(n);cardIndex.Add(n+1);cardIndex.Add(n+2);
        cardIndex.Add(n);cardIndex.Add(n+2);cardIndex.Add(n+3);
    }
    void PowderView(){
        if(!cloudsMesh)Chute();
        bool had=cards.Count>0;
        cards.Clear();texels.Clear();opacity.Clear();cardIndex.Clear();
        float t=seconds-avalancheAt;
        if(t>135){avalancheAt=seconds+21;echoed=false;}
        bool near=Distance(p,world.sites[0])<1170;
        if(!reduceWind&&near&&t>0&&t<passage[Nodes-1]+15&&!radioTrial){
            float visibility=(1-stormAmount)*(1-night)*RidgeWorld.Ease(1170,710,Distance(p,world.sites[0]));
            if(t>16.2f&&!echoed&&visibility>.41f){
                stageSound.Play(hero.Hood+forward*4,9,.85f,quiet||test&&!audition);
                caption="[Fernes Grollen an der Südwand]";captionEnd=seconds+2.2f;echoed=true;
            }
            if(Dot(cam.transform.forward,(chute[15]-p).normalized)>.4f){
                for(int i=0;i<Nodes;i++){
                    float elapsed=t-passage[i];
                    if(elapsed<=0||elapsed>14)continue;
                    float radius=Min(112,28+1.29f*i);
                    float fraction=elapsed/14;
                    float size=radius*(.26f+.64f*RidgeWorld.Ease(0,2,elapsed)+.58f*fraction);
                    float weight=visibility*RidgeWorld.Ease(0,.42f,elapsed)*RidgeWorld.Ease(13,1.5f,elapsed);
                    var push=Downwind*(elapsed*elapsed*.76f);
                    var pos=chute[i]+back*68+up*(size*.61f+fraction*54)+right*(Sin(i*.67f)*radius*.5f)+push;
                    CloudCard(pos,size,1.14f,i*.472f,fraction,weight*.72f);
                    if(i%2==0)CloudCard(pos+right*(Sin(i*2.33f)*radius)+up*size*.29f,size*.72f,1.13f,i*.783f,fraction,weight*.43f);
                }
            }
        }
        powderCount=cards.Count/4;
        if(radioTrial&&radio==Relay.Return){
            int parts=reduceWind?9:32;
            for(int i=parts-1;i>=0;i--){
                float age=Repeat(returnTime*.307f+i/(float)parts,1);
                float lift=age*6.1f;
                Vector3 smoke=flarePost+up*(1.63f+lift)+Downwind*(age*age*6.2f);
                smoke+=right*(.34f*Sin(4.2f*returnTime-8*age)*age);
                CloudCard(smoke,.21f+age*2.27f,1.26f,i*.473f,age,.65f*RidgeWorld.Ease(1,.12f,age),true);
            }
        }
        if(cards.Count==0&&!had)return;
        cloudsMesh.Clear();if(cards.Count==0)return;
        cloudsMesh.SetVertices(cards);cloudsMesh.SetUVs(0,texels);
        cloudsMesh.SetColors(opacity);cloudsMesh.SetTriangles(cardIndex,0);
    }
}
