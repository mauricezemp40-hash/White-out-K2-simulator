using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public static class Kit {
    public static readonly Color black=new(.068f,.091f,.118f), orange=new(.96f,.335f,.065f), navy=new(.097f,.232f,.26f), brass=new(.98f,.61f,.12f), steel=new(.58f,.64f,.69f);
    static Dictionary<Color,Material> paint=new();
    public static Material Paint(Color c){
        if(paint.TryGetValue(c,out var m)&&m)return m;
        m=new Material(Resources.Load<Material>("Fabric"));
        m.color=c;m.SetFloat("_Smoothness",.23f);paint[c]=m;return m;
    }
    public static Transform Node(Transform parent,string name,Vector3 at){
        var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=at;return t;
    }
    public static Transform Part(Transform parent,PrimitiveType type,Vector3 at,Vector3 size,Color c){
        var go=GameObject.CreatePrimitive(type);
        var col=go.GetComponent<Collider>();col.enabled=false;Object.Destroy(col);
        var t=go.transform;t.SetParent(parent,false);t.localPosition=at;t.localScale=size;
        go.GetComponent<Renderer>().sharedMaterial=Paint(c);return t;
    }
    public static Transform Ball(Transform p,Vector3 v,Vector3 scale,Color c)=>Part(p,PrimitiveType.Sphere,v,scale,c);
    public static Transform Box(Transform p,Vector3 v,Vector3 scale,Color c)=>Part(p,PrimitiveType.Cube,v,scale,c);
    public static Transform Rod(Transform p,Vector3 a,Vector3 b,float r,Color c){
        var t=Part(p,PrimitiveType.Cylinder,(a+b)/2,new Vector3(r,(a-b).magnitude/2,r),c);
        t.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);return t;
    }
    public static Transform Gear(Transform parent,string id,Vector3 v){
        var t=Object.Instantiate(Resources.Load<GameObject>(id),parent).transform;
        t.localPosition=v;
        foreach(var r in t.GetComponentsInChildren<Renderer>()){
            var list=r.sharedMaterials;
            for(int i=0;i<list.Length;i++){
                string n=list[i].name.ToLowerInvariant();
                list[i]=Paint(n.Contains("amber")||n.Contains("red")||n.Contains("orange")?orange:
                    n.Contains("steel")||n.Contains("buckles")||n.Contains("hardware")?steel:
                    n.Contains("seams")?new Color(.23f,.36f,.38f):n.Contains("blue")||n.Contains("graphite")?navy:black);
            }
            r.sharedMaterials=list;
        }return t;
    }
    public static LineRenderer Cord(Transform p,Vector3[] points,float width,Color c){
        var l=Node(p,"Reepschnur",Vector3.zero).gameObject.AddComponent<LineRenderer>();
        l.useWorldSpace=false;l.sharedMaterial=Paint(c);l.widthMultiplier=width;l.positionCount=points.Length;
        l.numCapVertices=3;l.SetPositions(points);return l;
    }
    public static void Tent(Vector3 point,float angle){
        var t=Node(null,"Expeditionszelt",point);
        t.localRotation=Quaternion.Euler(0,angle,0);
        Color fabric=new(1,.405f,.038f);
        Ball(t,new(0,.13f,0),new(3.67f,3.37f,3.85f),fabric);
        var door=Ball(t,new(0,.34f,-1.45f),new(1.51f,1.98f,1.05f),black);
        var glow=Ball(t,new(0,.38f,-1.50f),new(1.24f,1.72f,1.06f),new(.42f,.15f,.032f));
        var m=glow.GetComponent<Renderer>().material;
        m.shader=Resources.Load<Material>("Flake").shader;
        m.color=new Color(1,.59f,.073f);
        Rod(t,new(0,0,-2.045f),new(0,1.23f,-1.743f),.038f,black);
        for(int j=0;j<5;j++){
            var arc=new Vector3[25];float a=j*PI/5;
            for(int i=0;i<arc.Length;i++){
                float b=i*PI/(arc.Length-1);
                arc[i]=new Vector3(Cos(b)*Cos(a)*1.86f,.13f+1.71f*Sin(b),Cos(b)*Sin(a)*1.955f);
            }
            Cord(t,arc,.031f,black);
        }
        for(int s=-1;s<=1;s+=2){
            Cord(t,new[]{new Vector3(s*1.39f,1.22f,0),new Vector3(s*2.72f,0,.8f)},.015f,brass);
            Rod(t,new(s*2.72f,-.2f,.8f),new(s*2.72f,.24f,.8f),.06f,steel);
        }
        var light=Node(t,"Laterne",new(0,.82f,-2.22f)).gameObject.AddComponent<Light>();
        light.type=LightType.Point;light.color=new Color(1,.44f,.09f);light.intensity=.45f;light.range=4;
        Box(t,new(1.4f,.22f,-1.98f),new(1,.45f,.63f),navy);
        Box(t,new(1.4f,.47f,-1.98f),new(1.05f,.1f,.67f),black);
        for(int i=0;i<2;i++)Box(t,new(1.15f+.51f*i,.35f,-2.318f),new(.081f,.18f,.035f),steel);
    }
    public static Transform Flag(Vector3 p,bool custom=false){
        var t=Node(null,"Stand",p);
        Rod(t,new(0,-.2f,0),new(0,1.32f,0),.037f,black);
        Box(t,new(.18f,1.18f,0),new(.385f,.228f,.027f),custom?brass:new Color(.88f,.045f,.035f));
        Rod(t,new(0,.83f,0),new(0,.88f,0),.054f,Color.white);
        return t;
    }
}

public class Alpinist {
    public Transform root,body;
    readonly Transform[] thigh=new Transform[2],shin=new Transform[2],arm=new Transform[2],fore=new Transform[2],axe=new Transform[2],boot=new Transform[2],spikes=new Transform[2];
    float phase,weight;
    public Alpinist(){
        root=Kit.Node(null,"Seilschaft 01",Vector3.zero);
        body=Kit.Node(root,"Parka",new(0,.91f,0));
        for(int i=0;i<6;i++)Kit.Ball(body,new(0,.035f+i*.097f,0),new(.516f+.013f*i,.243f,.388f+.01f*i),Kit.orange);
        Kit.Ball(body,new(0,.66f,-.033f),new(.55f,.322f,.49f),Kit.orange);
        Kit.Ball(body,new(0,.739f,.06f),new(.35f,.43f,.368f),Kit.black);
        Kit.Ball(body,new(0,.84f,.068f),new(.405f,.32f,.43f),new(.12f,.21f,.25f));
        Kit.Ball(body,new(0,.735f,.188f),new(.369f,.174f,.215f),Kit.black);
        Kit.Ball(body,new(0,.743f,.205f),new(.345f,.127f,.2f),Kit.brass);
        Kit.Box(body,new(0,.86f,.276f),new(.145f,.086f,.084f),Kit.black);
        Kit.Box(body,new(0,.86f,.322f),new(.091f,.05f,.023f),Color.white);
        Kit.Ball(body,new(0,-.028f,0),new(.58f,.174f,.466f),Kit.black);
        var pack=Kit.Gear(body,"Pack",new(0,.34f,-.325f));
        pack.localScale=Vector3.one*1.12f;
        pack.localRotation=Quaternion.Euler(0,180,0);
        for(int j=0;j<6;j++){
            var coil=new Vector3[25];
            for(int i=0;i<=24;i++)coil[i]=new Vector3(.209f+.053f*Cos(i*PI/12)+.007f*j,.35f+.165f*Sin(i*PI/12),-.51f-.006f*j);
            Kit.Cord(body,coil,.014f,j%2==0?new(.79f,.155f,.047f):new(.95f,.32f,.063f));
        }
        Kit.Rod(body,new(.17f,.455f,-.54f),new(.28f,.455f,-.54f),.041f,Kit.black);
        Kit.Rod(body,new(-.29f,.005f,-.363f),new(.29f,.005f,-.363f),.184f,Kit.steel);
        for(int j=0;j<2;j++){
            int s=j*2-1;
            Kit.Rod(body,new(s*.17f-.019f,.005f,-.363f),new(s*.17f+.019f,.005f,-.363f),.19f,Kit.black);
            Kit.Rod(body,new(s*.19f,.61f,.08f),new(s*.20f,.09f,.161f),.051f,Kit.black);
            for(int k=0;k<3;k++){
                var loop=new Vector3[21];
                for(int i=0;i<=20;i++)loop[i]=new Vector3(s*(.258f+.011f*k)+Cos(i*PI/10)*.055f,.06f+.124f*Sin(i*PI/10)-k*.024f,-.118f-k*.042f);
                Kit.Cord(body,loop,.015f,k==1?Kit.brass:Kit.steel);
            }
            thigh[j]=Kit.Node(root,"Hüfte",new(s*.139f,.895f,0));
            shin[j]=Kit.Node(thigh[j],"Knie",new(0,-.399f,0));
            arm[j]=Kit.Node(body,"Schulter",new(.292f*s,.51f,0));
            fore[j]=Kit.Node(arm[j],"Ellbogen",new(0,-.327f,0));
            for(int k=0;k<4;k++){
                Kit.Ball(thigh[j],new(0,-.048f-.096f*k,0),new(.263f,.246f,.283f),Kit.navy);
                Kit.Ball(arm[j],new(0,-.078f*k,0),new(.221f,.201f,.247f),Kit.orange);
                Kit.Ball(fore[j],new(0,-.073f*k,0),new(.20f,.181f,.213f),Kit.orange);
            }
            Kit.Ball(fore[j],new(0,-.326f,.025f),new(.186f,.254f,.20f),Kit.black);
            axe[j]=Kit.Gear(fore[j],"Pick",new(0,-.452f,.052f));
            Kit.Ball(shin[j],new(0,-.071f,0),new(.256f,.3f,.272f),Kit.navy);
            Kit.Rod(shin[j],new(0,-.13f,0),new(0,-.345f,0),.201f,Kit.brass);
            Kit.Box(shin[j],new(0,-.225f,-.103f),new(.046f,.225f,.017f),Kit.black);
            boot[j]=Kit.Node(shin[j],"Bergschuh",new(0,-.361f,0));
            Kit.Ball(boot[j],new(0,-.02f,.046f),new(.23f,.206f,.369f),Kit.black);
            Kit.Box(boot[j],new(0,-.08f,.053f),new(.217f,.067f,.34f),Kit.black);
            spikes[j]=Kit.Node(boot[j],"Steigeisen",Vector3.zero);
            Kit.Box(spikes[j],new(0,-.096f,.06f),new(.218f,.029f,.393f),Kit.brass);
            for(int k=0;k<4;k++)Kit.Box(spikes[j],new(0,-.12f,k*.094f-.08f),new(.221f,.048f,.021f),Kit.steel);
        }
    }
    public void Animate(Vector3 p,float heading,float stride,bool climb,bool crampons,bool hanging){
        phase+=stride*4.8f;
        weight=MoveTowards(weight,stride>.0001f||climb?1:0,Time.unscaledDeltaTime*6);
        float sway=Sin(phase)*weight;
        root.position=p+Vector3.up*(.024f*Abs(sway));
        root.rotation=Quaternion.Euler(0,heading,0);
        body.localRotation=Quaternion.Euler(hanging?-18:climb?12:7,4*sway,-2*sway);
        for(int j=0;j<2;j++){
            float s=j*2-1,w=sway*s,d=Max(0,s*Cos(phase))*weight;
            float knee=hanging?56:climb?54+w*34:8+38*d;
            float hip=hanging?-65:climb?-57-w*40:-w*29-19*d;
            thigh[j].localRotation=Quaternion.Euler(hip,0,s*4);
            shin[j].localRotation=Quaternion.Euler(knee,0,0);
            boot[j].localRotation=Quaternion.Euler(-hip-knee,0,0);
            arm[j].localRotation=Quaternion.Euler(hanging?-137:climb?-106+w*38:12+w*22,0,s*(climb?24:9));
            fore[j].localRotation=Quaternion.Euler(climb?-24:-22,0,0);
            axe[j].rotation=Quaternion.Euler(climb?-14:9,heading-90,climb?3:155);
            axe[j].position=fore[j].TransformPoint(new Vector3(0,-.326f,.025f))+axe[j].up*.17f;
            axe[j].gameObject.SetActive(j==1||climb);spikes[j].gameObject.SetActive(crampons);
        }
    }
}
