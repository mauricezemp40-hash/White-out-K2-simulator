using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed partial class RidgeWorld {
    public Vector3 mast;
    public void MoraineCamp(){
        var origin=sites[0];float x=origin.x,z=origin.z;
        var seed=Random.state;Random.InitState(406);
        for(int k=0;k<6;k++){
            float a=k<3?-1:1;
            var pt=P(x+a*(13+R(-1.7f,4.2f)),z+16+(k%3)*6);
            Dome(pt.x,pt.z,k%3==0?.84f:.95f,a*56,k%2==0?Saffron:Ember,k==5?StormBlue:Ochre);
        }
        Cargo(x-4,z+7,-41,false);
        Cargo(x+12,z+18,12,true);
        Pennants(new(x+5.4f,z+3),new(x+12,z+15),3.23f,3.97f,27);
        Pennants(new(x-12,z+15),new(x-10,z+26),3.17f,3.34f,22);
        surface.SetVectorArray("_Shelter",shadeFootprints);
        surface.SetVectorArray("_ShelterHeight",levelAtTent);
        surface.SetVectorArray("_Supplies",supplies);
        surface.SetInt("_ShelterCount",camps.Count);
        // Loose slate, scree fans and low stacked windbreaks at the moraine camp.
        for(int j=0;j<4600;j++){
            float px=x+R(-60,68),pz=z+R(-27,74);
            float envelope=N(px,pz,.154f)+.68f*N(px,pz,.049f);
            if(envelope<-.065f||ClosestSite(P(px,pz),1.8f)>=0)continue;
            float r=.029f+Pow(Random.value,3)*(.148f+.24f*envelope);
            Block(px,pz,r,r*R(.44f,1.24f),r*R(.18f,.61f),R(-.42f,.31f),.04f,false,false);
            if(rockTris.Count>135000)FlushRocks("Schiefer • "+j,false);
        }
        if(rockTris.Count>0)FlushRocks("Kies",false);
        // Small splinters gather in streaks of debris. No tiny colliders under the boots.
        var resume=Random.state;
        for(int j=0;j<274;j++){
            var nest=new Vector2(x+R(-14,15),z+R(-6,32));
            float weight=R(.038f,.119f);
            for(int k=0;k<8;k++){
                var offset=Random.insideUnitCircle;
                float radius=R(.22f,1)*weight;
                float px=nest.x+offset.x*1.29f,pz=nest.y+offset.y*.63f-.41f*offset.x;
                Block(px,pz,radius,radius*R(.34f,.86f),radius*R(.23f,.61f),R(-.58f,.58f),.015f,false,false);
            }
            if(rockTris.Count>130000)FlushRocks("Moränensplitter "+j,false);
        }
        if(rockTris.Count>0)FlushRocks("Schiefersplitter",false);
        Random.state=resume;
        for(int side=-1;side<=1;side+=2){
            for(int j=0;j<62;j++){
                float a=R(-.52f,.76f);
                float px=x+side*(8.41f+R(-.45f,.45f)+3.29f*Cos(a));
                float pz=z+2.3f+Sin(a)*9.8f;
                float radius=R(.22f,.74f);
                Block(px,pz,radius,radius*R(.6f,1.41f),R(.21f,.93f),R(-.45f,.28f),.13f,false,false);
            }
        }
        FlushRocks("Windschutz",true);
        mast=P(x-2.45f,z+9.5f);
        var post=Kit.Node(root,"Windmessung",mast);
        Color alloy=new(.39f,.43f,.46f),paint=new(.97f,.34f,.047f),light=new(.93f,.94f,.91f);
        Kit.Rod(post,zero,up*4.3f,.069f,alloy);
        for(int i=0;i<3;i++){
            var d=Quaternion.Euler(0,120*i,0)*forward;
            Kit.Rod(post,up*1.55f,d*.69f-down*(-.01f),.047f,alloy);
            Kit.Rod(post,up*4.22f,up*4.22f+d*.26f,.021f,light);
            Kit.Ball(post,up*4.22f+d*.26f,new(.13f,.14f,.135f),paint);
        }
        for(int i=0;i<6;i++)Kit.Rod(post,up*(2.14f+.31f*i),up*(2.39f+.31f*i),.078f,i%2==0?light:paint);
        Kit.Box(post,new(0,1.23f,-.071f),new(.49f,.36f,.148f),alloy);
        Kit.Box(post,new(0,1.26f,-.15f),new(.371f,.184f,.014f),new Color(.05f,.18f,.24f));
        for(int j=0;j<3;j++)Kit.Ball(post,new(-.125f+.11f*j,1.104f,-.15f),new(.044f,.044f,.02f),j==0?paint:light);
        // Wind-scoured serac groups away from the moraine, with a leeward apron.
        for(int side=-1;side<=1;side+=2){
            for(int j=0;j<14;j++){
                float cx=x+side*R(28,135),cz=z+R(71,277),w=R(2.2f,6.1f);
                for(int k=0;k<5;k++){
                    float px=cx+(k-2)*w*.79f, pz=cz+(k-2)*w*.31f+R(-1,1);
                    float radius=w*R(.68f,1.23f);
                    Block(px,pz,radius,radius*R(.57f,1.29f),radius*R(.52f,1.68f),R(-.41f,.31f),R(.3f,.79f),true,false);
                }
                if(rockTris.Count>155000)FlushRocks("Bruch "+side+"-"+j,true);
            }
        }
        if(rockTris.Count>0)FlushRocks("Séracs",true);
        Random.state=seed;
    }
}
