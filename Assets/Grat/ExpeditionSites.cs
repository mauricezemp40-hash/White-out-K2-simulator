using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed partial class RidgeWorld {
    Material canvas;
    readonly Vector4[] shadeFootprints=new Vector4[24];
    readonly Vector4[] levelAtTent=new Vector4[24],supplies=new Vector4[3];
    int supplyCount;
    public const int CampMask=Collision|(1<<14);
    static readonly Color Ember=new(.94f,.236f,.066f,.82f),Saffron=new(1,.64f,.062f,.79f),
        Ochre=new(.96f,.43f,.045f,.84f),StormBlue=new(.085f,.31f,.405f,.98f),
        Graphite=new(.091f,.127f,.151f),Tar=new(.046f,.065f,.078f),Tape=new(.84f,.87f,.84f);
    Transform Shelter(float x,float z,float angle,float size,bool hall){
        var floor=P(x,z,-.035f);
        float w=hall?2.16f:1.88f,d=hall?3.23f:2.04f;
        var t=Kit.Node(root,hall?"Messe • Mannschaftszelt":"Hochgebirgszelt",floor);
        t.localRotation=Quaternion.Euler(0,angle,0);t.localScale=one*size;
        float sin=Sin(angle*Deg2Rad),cos=Cos(angle*Deg2Rad);
        float rx=Sqrt(w*w*cos*cos+d*d*sin*sin)*size,rz=Sqrt(w*w*sin*sin+d*d*cos*cos)*size;
        shadeFootprints[camps.Count]=new(x,z,rx*1.1f,rz*1.1f);
        levelAtTent[camps.Count]=new(floor.y,0,0,0);
        // Camera probes see fabric. The climbing queries only see the rock layer.
        t.gameObject.layer=14;
        var cover=t.gameObject.AddComponent<CapsuleCollider>();
        cover.direction=2;cover.center=up*.15f;cover.radius=hall?1.98f:1.67f;cover.height=hall?5.96f:3.92f;
        camps.Add(floor);blocks.Add(new Vector4(x,z,rx,rz));
        return t;
    }
    void Cloth(Transform t,string name,int cols,int rows,System.Func<float,float,Vector3> shape,System.Func<float,float,Color> shade,bool cast=true){
        int u=cols+1,v=rows+1;
        var pts=new Vector3[u*v];var cs=new Color32[u*v];
        for(int j=0;j<v;j++)for(int k=0;k<u;k++){
            float a=k/(float)cols,b=j/(float)rows;
            pts[j*u+k]=shape(a,b);cs[j*u+k]=shade(a,b);
        }
        var go=Install(name,pts,cs,Grid(u,v),false,null,canvas);
        go.transform.SetParent(t,false);
        if(cast)go.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.TwoSided;
    }
    static void Pipe(Transform t,System.Func<float,Vector3> curve,float size,Color color,int steps=24){
        var pts=new Vector3[steps+1];
        for(int j=0;j<=steps;j++)pts[j]=curve(j/(float)steps);
        Kit.Cord(t,pts,size,color);
    }
    void Guy(Transform t,Vector3 shoulder,Vector3 basePt){
        var at=t.TransformPoint(basePt);
        at.y=Height(at.x,at.z);
        var foot=t.InverseTransformPoint(at);
        Pipe(t,u=>Lerp(shoulder,foot,u)-up*(.032f*Sin(u*PI)),.009f,Saffron,6);
        Kit.Rod(t,foot+up*.086f,foot+down*.072f+forward*.053f,.025f,Graphite);
        Kit.Rod(t,Lerp(shoulder,foot,.8f),Lerp(shoulder,foot,.855f),.019f,Ember);
    }
    void Dome(float x,float z,float size,float yaw,Color fly,Color side){
        var t=Shelter(x,z,yaw,size,false);
        Vector3 Fly(float a,float b){
            float angle=(a-.5f)*PI*2,rise=b*1.553f;
            float channel=Abs(Cos(angle*4));
            float s=Sin(rise),wave=Sin(19*angle+7*s)+.55f*Sin(31*angle-13*s);
            float r=Cos(rise)*(1-(.068f*channel-.009f*wave)*Sin(b*PI));
            return new(1.84f*r*Sin(angle),.14f+1.59f*s-.11f*channel*Sin(b*PI),-2.03f*r*Cos(angle)+.156f*s);
        }
        // Storm skirt buries the ground sheet in the actual snow surface.
        Cloth(t,"Schneeschürze",96,5,(a,b)=>{
            var v=Fly(a,0);var w=t.TransformPoint(v*1.11f);
            w.y=Min(t.position.y-.13f,Height(w.x,w.z)-.19f);
            return Lerp(t.InverseTransformPoint(w),v,b);
        },(a,b)=>Graphite);
        for(int k=0;k<8;k++){
            float edge=(k+.5f)/8;
            var tone=k==0||k==6||k==3?side:fly;
            Cloth(t,"Spannfeld",16,24,(a,b)=>Fly(edge+a/8,b),(a,b)=>b<.073f?Graphite:b>.84f?side:tone);
            Pipe(t,b=>Fly(edge,b)*1.009f,.036f,Graphite);
            Pipe(t,b=>Fly(edge,b)*1.015f,.011f,Tape);
            for(int j=0;j<4;j++){
                float f=.12f+.19f*j;
                Kit.Rod(t,Fly(edge,f)*1.009f,Fly(edge,f+.035f)*1.009f,.051f,Graphite);
            }
            Guy(t,Fly(edge,.39f),Fly(edge,0)*1.36f);
        }
        Pipe(t,a=>Fly(a,.075f)*1.006f,.019f,Tape,96);
        // Vestibule with curved zip, folded door and inset inner mesh.
        Vector3 Hood(float a,float b){
            float u=a*2-1;
            float y=.105f+b*(.72f+.602f*Sqrt(1-u*u));
            float r=Sqrt(Max(.01f,1-Pow((y-.14f)/1.59f,2)));
            return new(.694f*u*(1-.17f*b),y,-2.18f*r-.12f+.23f*u*u);
        }
        Cloth(t,"Eingang",36,24,Hood,(a,b)=>a<.073f||a>.927f||b<.071f||b>.92f?Graphite:
             a<.12f||a>.88f||b>.86f?side:a<.245f?fly:new Color(.154f,.117f,.089f,.76f));
        foreach(float a in new[]{0f,1f})Pipe(t,b=>Hood(a,b),.034f,Tar);
        Pipe(t,a=>Hood(a,1),.042f,Tar,36);
        Pipe(t,a=>Hood(a,.93f)-forward*.008f,.013f,Tape,36);
        for(int j=0;j<4;j++)Pipe(t,b=>Hood(.15f+j*.034f,b*.85f)-forward*.033f,.067f,fly);
        foreach(float b in new[]{.27f,.65f})Pipe(t,a=>Hood(.1f+a*.23f,b)-forward*.073f,.031f,Tar);
        Cloth(t,"Überwurf",40,6,(a,b)=>Hood(a,1)+new Vector3(0,.095f*Sin(b*PI),.425f*b-.16f),(a,b)=>fly);
        Cloth(t,"Firstlüfter",48,8,(a,b)=>Fly(a,.802f+b*.198f)+up*(.08f-.074f*b),(a,b)=>b<.14f?Tar:side);
        Pipe(t,a=>Fly(a,.802f)+up*.079f,.031f,Graphite,48);
        Kit.Ball(t,new(0,1.74f,.15f),new(.16f,.091f,.155f),Graphite);
        // Snow-peak insignia follows the panel rather than a floating decal.
        foreach(float center in new[]{.375f,.625f,.875f}){
            for(int k=0;k<2;k++){
                float start=center-.022f+.019f*k;
                Pipe(t,u=>Fly(start+.029f*u,.292f+(.096f-.027f*k)*(1-Abs(2*u-1)))*1.009f,.026f,Tape,10);
            }
        }
    }
    void Galley(float x,float z,float yaw,float scale){
        var t=Shelter(x,z,yaw,scale,true);
        Vector3 Roof(float a,float b){
            float phase=(a-.5f)*PI;
            float pinch=Abs(Sin(PI*4*b));
            return new(Sin(phase)*(1.91f-.074f*pinch),.13f+2.17f*Cos(phase)-.067f*pinch+.018f*Sin(49*a+32*b),6*b-3);
        }
        for(int k=0;k<4;k++){
            float slot=k*.25f;
            Cloth(t,"Messe • Dach",48,20,(a,b)=>Roof(a,slot+.25f*b),
                (a,b)=>a<.08f||a>.92f?Graphite:k==0||k==3?Ember:Ochre);
            for(int s=0;s<2;s++){
                int side=s;
                Cloth(t,"Messe • Fenster",10,10,(a,b)=>Roof(side==0?.138f+.116f*a:.862f-.116f*a,slot+.037f+.176f*b)+right*((side*2-1)*.037f),
                    (a,b)=>a<.09f||a>.91f||b<.08f||b>.92f||Abs(b-.5f)<.028f?Graphite:new Color(.52f,.38f,.227f,.58f));
                Cloth(t,"Bodensaum",8,2,(a,b)=>Roof(side,slot+.25f*a)-up*b*.8f,(a,b)=>Graphite);
            }
        }
        for(int k=0;k<=4;k++){
            float v=k*.25f;
            Pipe(t,u=>Roof(u,v)+up*.023f,.076f,Tar,40);
            Pipe(t,u=>Roof(u,v)*1.016f,.022f,Tape,40);
            foreach(float a in new[]{.21f,.79f})Guy(t,Roof(a,v),Roof(a<.5f?0:1,v)+right*Sign(a-.5f)*.9f);
        }
        foreach(float b in new[]{0f,1f}){
            Cloth(t,"Stirnwand",48,30,(a,u)=>Lerp(new Vector3(Roof(a,b).x,-.57f,Roof(a,b).z),Roof(a,b),u),
            (a,u)=>u<.26f?Tar:Abs(a-.5f)<.14f&&u<.87f?Graphite:Ochre);
            float sign=Sign(b-.5f);
            for(int i=-1;i<=1;i+=2){
                var end=new Vector3(.82f*i,1.94f,3*sign);
                Kit.Rod(t,end,end+forward*sign*.84f-up*.21f,.047f,Graphite);
                Kit.Rod(t,end+forward*sign*.84f-up*.21f,new Vector3(i*.82f,-.45f,3.84f*sign),.041f,Kit.steel);
            }
            Cloth(t,"Vordach",12,6,(a,u)=>new Vector3((a-.5f)*1.7f,1.95f-.21f*u+.08f*Sin(a*PI),sign*(3+u*.85f)),(a,u)=>Ember);
        }
    }
    void Pennants(Vector2 a,Vector2 b,float liftA,float liftB,int count){
        var start=P(a.x,a.y,liftA);var end=P(b.x,b.y,liftB);
        var palette=new[]{StormBlue,Tape,Ember,new Color(.129f,.57f,.39f),Saffron};
        foreach(var top in new[]{start,end}){
            var foot=P(top.x,top.z,-.11f);
            Kit.Rod(root,foot,top+up*.18f,.061f,Graphite);
            for(int j=0;j<4;j++)Kit.Rod(root,top-up*(j*.64f),top-up*(.095f+j*.64f),.068f,Ochre);
            Kit.Ball(root,top+up*.18f,one*.092f,Tape);
        }
        Vector3 Rope(float u)=>Lerp(start,end,u)-up*(.64f*Sin(u*PI));
        Pipe(root,Rope,.016f,Tar,40);
        for(int k=0;k<count;k++){
            float slot=(k+.19f)/count;
            var color=palette[k%5];
            Cloth(root,"Wimpel",4,5,(u,v)=>Rope(slot+.71f*u/count)+new Vector3(v*.092f,-v*(.436f+.024f*Sin(u*4+k)),v*.19f+.052f*Sin(u*PI*2+v+k)*v),
                (u,v)=>new Color(color.r,color.g,color.b,.47f*(1-v)),false);
        }
    }
    void Cargo(float x,float z,float yaw,bool power){
        var stand=Kit.Node(root,"Nachschub",P(x,z,.017f));
        stand.localRotation=Quaternion.Euler(0,yaw,0);
        var center=stand.TransformPoint(new Vector3(power?0:.59f,0,0));
        supplies[supplyCount++]=new Vector4(center.x,center.z,stand.right.x,stand.right.z);
        stand.gameObject.layer=14;
        var cargo=stand.gameObject.AddComponent<BoxCollider>();
        cargo.center=new Vector3(power?-.12f:.6f,.37f,0);
        cargo.size=new Vector3(power?4.51f:3.06f,.92f,.64f);
        for(int k=0;k<3;k++){
            bool second=k==2;
            var box=Kit.Node(stand,"Transportkiste",new Vector3(second?-.17f:k-.5f,second?.46f:0,0));
            box.localRotation=Quaternion.Euler(0,k*5-5,0);
            var paint=k==1?Ochre:StormBlue;
            Kit.Box(box,new(0,.198f,0),new(.91f,.42f,.556f),paint);
            Kit.Box(box,new(0,.33f,0),new(.94f,.033f,.592f),Tar);
            Kit.Box(box,new(0,.403f,0),new(.94f,.11f,.59f),paint);
            for(int s=-1;s<=1;s+=2){
                Kit.Box(box,new(.31f*s,.226f,0),new(.049f,.477f,.616f),Graphite);
                Kit.Box(box,new(.31f*s,.308f,-.315f),new(.081f,.076f,.017f),Kit.steel);
            }
            Kit.Box(box,new(0,.222f,-.284f),new(.24f,.089f,.019f),Graphite);
            Kit.Box(box,new(0,.225f,-.304f),new(.19f,.038f,.031f),Kit.steel);
            Kit.Box(box,new(.147f,.398f,-.302f),new(.149f,.06f,.008f),Tape);
        }
        for(int j=0;j<2;j++){
            float col=1.34f+.552f*j;
            Vector3 at=new(col,.027f,0);
            var cap=stand.TransformPoint(at);at.y+=Height(cap.x,cap.z)-cap.y;
            Kit.Rod(stand,at,at+up*.77f,.511f,j==0?Ember:StormBlue);
            foreach(float y in new[]{.014f,.254f,.542f,.77f})
                Kit.Rod(stand,at+up*(y-.016f),at+up*(y+.02f),.539f,y>.73f?Tar:Graphite);
            Kit.Rod(stand,at+up*.78f,at+up*.81f,.48f,Graphite);
            Kit.Rod(stand,at+up*.8f+right*.156f,at+up*.829f+right*.156f,.075f,Kit.steel);
        }
        if(!power)return;
        var panel=Kit.Node(stand,"Solarmodule",new(-1.88f,.524f,0));
        panel.localRotation=Quaternion.Euler(39,-7,0);
        Kit.Box(panel,zero,new(1.56f,1.05f,.073f),Kit.steel);
        for(int i=0;i<6;i++)for(int j=0;j<4;j++)
            Kit.Box(panel,new(.247f*(i-2.5f),.245f*(j-1.5f),-.041f),new(.236f,.234f,.034f),new Color(.068f,.143f,.234f));
        for(int s=-1;s<=1;s+=2)Kit.Rod(stand,new(-1.88f+s*.61f,.72f,.16f),new(-1.88f+s*.61f,-.24f,.48f),.046f,Graphite);
    }
    void Beacon(float x,float z){
        var t=Kit.Node(root,"Sturmlaterne",P(x,z));
        Kit.Rod(t,down*.12f,up*2.15f,.042f,Graphite);
        Kit.Rod(t,up*2.12f,up*2.12f+right*.32f,.03f,Graphite);
        var at=up*1.93f+right*.26f;
        Kit.Rod(t,at,at+up*.19f,.017f,Tar);
        var glass=Kit.Rod(t,at-up*.096f,at+up*.084f,.146f,Saffron);
        var lit=new Material(Resources.Load<Material>("Flake"));lit.color=new Color(1,.812f,.457f);
        glass.GetComponent<Renderer>().sharedMaterial=lit;
        foreach(int s in new[]{-1,1})Kit.Rod(t,at+up*(.088f*s),at+up*(.132f*s),.183f,Graphite);
    }
    void ExpeditionSites(){
        canvas=new Material(Resources.Load<Shader>("Ripstop"));
        Dome(-5.37f,3.91f,1.05f,-43,Ember,Ochre);
        Dome(-4.02f,10.42f,.928f,-17,Saffron,Ochre);
        Dome(-6.14f,15.16f,.86f,-63,Ember,StormBlue);
        Dome(8.54f,-3.66f,.961f,108,Saffron,Ember);
        Dome(-6.92f,-2.67f,.851f,216,StormBlue,Ochre);
        Galley(9.21f,12.94f,13,1.08f);
        Dome(-1.19f,17.84f,.88f,-31,Ochre,Saffron);
        Cargo(-3.66f,6.78f,-26,false);
        Cargo(6.73f,9.28f,27,true);
        Beacon(-2.25f,4.79f);Beacon(6.51f,10.14f);
        Pennants(new(-7.6f,2.16f),new(-1.89f,11.59f),4.21f,3.93f,21);
        Pennants(new(-1.89f,11.59f),new(-6.39f,18.3f),3.93f,3.25f,16);
        Pennants(new(5.31f,8.53f),new(11.18f,15.74f),3.38f,4.39f,17);
        Dome(-3.09f,156.3f,1.01f,-19,Ember,Ochre);
        Dome(4.47f,156.41f,.94f,39,Saffron,Ember);
        Dome(-6.13f,152.24f,.79f,-83,StormBlue,Ochre);
        Cargo(4.61f,153.11f,18,true);
        Beacon(-1.74f,153.83f);
        Pennants(new(-7.6f,154.13f),new(-1.56f,157.44f),3.15f,3.43f,14);
        surface.SetVectorArray("_Shelter",shadeFootprints);
        surface.SetVectorArray("_ShelterHeight",levelAtTent);
        surface.SetVectorArray("_Supplies",supplies);
        surface.SetInt("_ShelterCount",camps.Count);
    }
}
