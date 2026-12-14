using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

sealed partial class RidgeGame {
    RidgeBody climberInSlot;
    Transform station,drum,lampLens;
    LineRenderer tow;
    readonly Vector3[] winchCable=new Vector3[23];
    Vector3 pulley,lipGuide,releasePoint;
    float lensWeight;
    public Vector3 Survivor=>climberInSlot==null?zero:climberInSlot.root.position;
    void BuildWinch(){
        station=Kit.Node(world.root,"Nordkante · Rettungswinde",standPost);
        climberInSlot=new RidgeBody(world,false);climberInSlot.Suit(2);
        climberInSlot.root.name="Bergsteiger im Eisbruch";
        climberInSlot.Reset(standPost,0);
        var dye=new Color(.98f,.21f,.039f);
        var graphite=new Color(.113f,.143f,.169f);
        var metal=new Color(.62f,.73f,.77f);
        var trim=new Color(.995f,.815f,.22f);
        Vector3 low=standPost;
        for(int i=1;i<50;i++){
            var q=world.P(standPost.x,standPost.z-.095f*i);
            if(world.LipDepth(q)>.12f)break;
            low=q;
        }
        lipGuide=low+up*.28f;
        releasePoint=world.P(standPost.x+1.55f,standPost.z+.41f);
        releasePoint.y=world.Floor(releasePoint);
        // A braced, cantilevered lifting head spans the undercut snow lip.
        pulley=new Vector3(slotCentre.x,Max(standPost.y+.92f,lipGuide.y+1.17f),slotCentre.z+.055f);
        Vector3 cap=pulley-standPost;
        Vector3 mast=up*2.26f+back*.51f;
        for(int i=-1;i<=1;i+=2){
            Vector3 shoe=right*(.68f*i)+back*.61f;
            Vector3 pin=right*(.78f*i)+forward*.92f;
            Kit.Rod(station,shoe,mast,.041f,dye);
            Kit.Rod(station,pin,mast,.033f,metal);
            Kit.Rod(station,pin,right*(.41f*i)+up*.78f,.034f,graphite);
            Kit.Rod(station,shoe,pin,.037f,graphite);
            Kit.Rod(station,shoe,shoe+up*.18f,.058f,trim);
            Kit.Rod(station,pin,pin-up*.27f,.058f,metal);
            Kit.Rod(station,shoe,cap,.029f,dye);
            Kit.Rod(station,mast+right*i*.095f,cap,.014f,graphite);
        }
        Kit.Rod(station,mast,mast+up*.43f,.036f,metal);
        Kit.Rod(station,up*.78f+left*.62f,up*.78f+right*.62f,.06f,metal);
        Kit.Box(station,new Vector3(0,.62f,.072f),new Vector3(.71f,.38f,.46f),dye);
        Kit.Box(station,new Vector3(0,.65f,.31f),new Vector3(.42f,.201f,.03f),graphite);
        Kit.Box(station,new Vector3(.07f,.69f,.33f),new Vector3(.23f,.051f,.012f),trim);
        Kit.Rod(station,cap-left*.102f,cap+left*.102f,.107f,graphite);
        Kit.Rod(station,mast-left*.16f,mast+left*.16f,.096f,trim);
        lampLens=Kit.Ball(station,mast+up*.5f,new Vector3(.24f,.28f,.24f),dye);
        var beaconMaterial=new Material(Kit.Paint(dye));
        beaconMaterial.EnableKeyword("_EMISSION");
        beaconMaterial.SetColor("_EmissionColor",new Color(2.61f,.15f,.021f));
        lampLens.GetComponent<Renderer>().sharedMaterial=beaconMaterial;
        drum=Kit.Node(station,"Seiltrommel",up*.96f);
        for(int j=-7;j<=7;j++){
            Vector3 core=right*(j*.025f);
            Kit.Rod(drum,core,core+right*.026f,.113f,trim);
        }
        for(int j=-1;j<=1;j+=2){
            Kit.Rod(drum,right*(j*.18f),right*(j*.211f),.165f,graphite);
            Kit.Rod(drum,right*(j*.227f),right*(j*.227f)+up*.153f,.025f,dye);
        }
        tow=Kit.Cord(world.root,winchCable,.029f,trim);
        tow.useWorldSpace=true;
    }
    void RescueView(float dt,bool snap){
        if(!station)return;
        bool inRange=ToPost<234;
        if(station.gameObject.activeSelf!=inRange){
            station.gameObject.SetActive(inRange);climberInSlot.root.gameObject.SetActive(inRange);
        }
        float focus=WorkingLine?1:0;
        lensWeight=snap?focus:MoveTowards(lensWeight,focus,dt*1.8f);
        if(!inRange){tow.enabled=false;return;}
        bool safeNow=aidState==AidState.Safe;
        float time=seconds;
        float rock=Sin(time*1.69f)*(.113f+.076f*Remaining/LineDepth);
        float pulse=Repeat(time,1.42f);
        lampLens.localScale=one*(safeNow?.115f:pulse<.107f||pulse>.217f&&pulse<.313f?.325f:.13f);
        Vector3 suspended=new Vector3(slotCentre.x+rock,lipGuide.y-Remaining-.61f+.035f*Cos(time*2.85f),slotCentre.z);
        float u=aidState==AidState.Securing?SmoothStep(0,1,unhookTime/2.13f):safeNow?1:0;
        var reach=Lerp(suspended,releasePoint,u)+up*(Sin(u*PI)*1.44f);
        if(!safeNow){
            climberInSlot.Air(reach,7+rock*51,zero,time,true);
        }else{
            if(Distance(climberInSlot.root.position,releasePoint)>.045f)climberInSlot.Reset(releasePoint,165);
            climberInSlot.Walk(releasePoint,165,BearingOf(p-releasePoint),.27f,dt,false);
        }
        drum.localRotation=Quaternion.Euler(-metresRaised*312,0,0);
        Vector3 weight=climberInSlot.Harness;
        tow.enabled=!safeNow;
        winchCable[0]=drum.position+forward*.105f;
        winchCable[1]=standPost+up*2.36f+back*.51f;
        winchCable[2]=pulley+up*.098f;
        for(int i=3;i<winchCable.Length;i++){
            float a=(i-2f)/(winchCable.Length-3);
            winchCable[i]=Lerp(winchCable[2],weight,a)+right*(Sin(a*PI)*rock*.39f);
        }
        tow.SetPositions(winchCable);
        if(WorkingLine)hero.Haul(standPost+up*.93f,nextGlove,pullKick,Loaded);
        if(lensWeight<.001f)return;
        // View both the load and the operator from above the opening. It
        // stays on the same side of the cable as the survivor clears the lip.
        float w=SmoothStep(0,1,lensWeight);
        var target=Lerp(weight,Lerp(standPost,p,.4f)+up*.53f,.49f);
        Vector3 at=lipGuide+right*5.23f+back*3.72f+up*(4.52f+Remaining*.57f);
        var gaze=Quaternion.LookRotation(target-at);
        var rig=cam.transform;
        rig.SetPositionAndRotation(Lerp(rig.position,at,w),Quaternion.Slerp(rig.rotation,gaze,w));
    }
}
