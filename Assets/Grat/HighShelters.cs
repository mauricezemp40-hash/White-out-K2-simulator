using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    public readonly Vector3[] mess=new Vector3[6],hostFeet=new Vector3[6];
    void HighShelters(){
        var seed=Random.state;
        Random.InitState(78219);
        for(int id=0;id<=5;id++){
            var a=resting[id];
            Vector3 At(float x,float z)=>P(a.x+x,a.z+z);
            bool big=id==2;
            if(big){
                Dome(a.x-6.92f,a.z+.53f,.82f,-64,StormBlue,Saffron);
                Dome(a.x+1.46f,a.z+6.54f,.77f,17,Ember,Ochre);
            }
            if(id==4)Dome(a.x-6.48f,a.z+1.4f,.68f,-45,Saffron,Ember);
            if(id>=1){
                var left=At(big?-7.4f:-4.91f,big?-1.84f:-.22f);
                var rightPole=At(big?-.75f:-1.82f,big?5.61f:4.21f);
                Pennants(new(left.x,left.z),new(rightPole.x,rightPole.z),big?4.15f:3.32f,big?4.43f:3.16f,big?17:10);
            }
            // Lightweight camp stoves have no tall collision volumes to
            // interfere with a rope or take a foot off the natural slope.
            var spot=mess[id]=id==0?At(-2.93f,2.43f):At(.38f,2.57f);
            hostFeet[id]=id==0?At(-3.41f,3.39f):At(-.25f,3.47f);
            var kit=Kit.Node(root,"Teeküche · "+Stops[id],spot);
            Kit.Rod(kit,new(0,.01f,0),new(0,.21f,0),.29f,Ember);
            Kit.Rod(kit,new(0,.207f,0),new(0,.243f,0),.13f,Kit.brass);
            Kit.Rod(kit,new(0,.24f,0),new(0,.304f,0),.185f,new Color(.16f,.52f,.93f));
            Kit.Rod(kit,new(0,.302f,0),new(0,.543f,0),.392f,Graphite);
            Kit.Rod(kit,new(0,.54f,0),new(0,.56f,0),.42f,Kit.steel);
            Kit.Rod(kit,new(0,.56f,0),new(0,.617f,0),.086f,Tar);
            for(int i=-1;i<=1;i+=2){
                Kit.Box(kit,new(.217f*i,.454f,0),new(.103f,.046f,.147f),Graphite);
                Kit.Rod(kit,new(.11f*i,.09f,0),new(.239f*i,0,0),.025f,Kit.steel);
            }
            var box=At(id==0?-2.13f:1.16f,2.62f);
            var caseRoot=Kit.Node(root,"Expeditionskiste",box);
            caseRoot.rotation=Quaternion.Euler(0,-21,0);
            Kit.Box(caseRoot,new(0,.147f,0),new(.71f,.331f,.427f),StormBlue);
            Kit.Box(caseRoot,new(0,.321f,0),new(.736f,.071f,.448f),Graphite);
            for(int j=-1;j<=1;j+=2){
                Kit.Box(caseRoot,new(.24f*j,.186f,0),new(.042f,.358f,.462f),Ochre);
                Kit.Rod(caseRoot,new(.112f*j,.354f,0),new(.112f*j,.47f,0),.092f,j<0?Ember:Tape);
                Kit.Rod(caseRoot,new(.112f*j,.47f,0),new(.112f*j,.472f,0),.079f,Tar);
            }
            if(id==0)continue;
            // Windbreaks are stacked on the outer perimeter. Larger pieces use
            // their rendered triangles for walking, holds and line contact.
            for(int k=0;k<21;k++){
                float angle=Lerp(1.25f,3.1f,k/20f);
                var rock=At((big?8.82f:5.57f)*Cos(angle)-1.52f,(big?8.14f:5.54f)*Sin(angle));
                float size=R(.22f,.63f);
                Boulder(rock,size,size*R(.68f,1.3f),R(.24f,.62f),R(-.21f,.25f),R(.26f,.69f));
            }
            if(rockTris.Count>0)FlushRocks("Windschutz "+id,true);
            for(int group=0;group<9;group++){
                float radius=R(15,46);
                float turn=(group%2==0?1:-1)*R(.73f,1.27f);
                var upRoute=resting[id+1]-a;
                float ang=Atan2(upRoute.x,upRoute.z)+turn;
                var crag=At(radius*Sin(ang),radius*Cos(ang));
                if(ClosestSite(crag,9)>=0||AtLip(crag))continue;
                for(int block=0;block<4;block++){
                    var pt=P(crag.x+R(-2.4f,2.4f),crag.z+R(-2.3f,2.3f));
                    float s=(block==0?R(1.47f,3.6f):R(.34f,1.54f));
                    Boulder(pt,s,s*R(.61f,1.3f),s*R(.9f,2.37f),R(-.41f,.2f),R(.19f,.75f));
                }
                if(rockTris.Count>120000)FlushRocks("Schichtpfeiler "+id+" / "+group,true);
            }
            if(rockTris.Count>0)FlushRocks("Schichtpfeiler "+id,true);
            // Pebbles only influence the shading underfoot.
            for(int k=0;k<192;k++){
                float x=R(-7.5f,5.5f),z=R(-4.8f,8.6f);
                if(x*x+z*z<1.74f)continue;
                float scale=R(.028f,.164f);
                Block(a.x+x,a.z+z,scale,scale*.67f,scale*.41f,-.14f,.26f,false,false);
            }
            if(rockTris.Count>0)FlushRocks("Schiefersand "+id,false);
        }
        surface.SetVectorArray("_Shelter",shadeFootprints);
        surface.SetVectorArray("_ShelterHeight",levelAtTent);
        surface.SetInt("_ShelterCount",camps.Count);
        Random.state=seed;
    }
}

sealed partial class RidgeBody {
    public void Greet(float blend,float time){
        float wave=Sin(time*8.1f);
        Vector3 reach=Shoulder(1)+root.right*(.351f+.21f*wave)+up*(.398f-.082f*wave)+root.forward*.17f;
        Arm(1,Lerp(Hand(1),reach,blend),root.rotation*Quaternion.Euler(-162,-26,28*wave),false,true);
    }
    public void Pour(Vector3 target,float blend){
        head.rotation*=Quaternion.Euler(blend*23,0,0);
        var kettle=target+up*.64f;
        Arm(0,Lerp(Hand(0),kettle,blend),root.rotation*Quaternion.Euler(-32,16,4),false,true);
    }
}

sealed partial class RidgeGame {
    RidgeBody steward;
    int cooking=-1;
    float greeted,hostTurn,steamNext,teaEnd,serveClock;
    public bool AtTeaStove=>world.real&&!glacierTrial&&!Down&&!WorkingLine&&radio!=Relay.Tune&&
        cooking>=0&&(p-world.hostFeet[cooking]).sqrMagnitude<4.35f*4.35f&&Standing;
    static readonly string[] names={"Tariq","Lena","Amina","Dario","Mei","Karim"};
    public bool TeaActive=>world.real&&TeaLeft>0;
    public float TeaLeft=>Max(0,teaEnd-seconds);
    bool Served=>cooking>=0&&(logbook.teaStops&(1<<cooking))!=0;
    public string TeaPrompt=>"K   ·   "+(Served?"Mit "+names[cooking]+" sprechen":"Tee bei "+names[cooking]+" trinken")+"      T   Zelt";
    public void ShareTea(){
        if(!AtTeaStove)return;
        serveClock=seconds+2.2f;
        string remark=cooking switch{
            0=>"Über dem Eis hängt Nebel. B zeigt dir die Richtung.",
            1=>"Hinter den Zelten wird es steil. Halt W zum Klettern.",
            2=>"Links am Zelt vorbei. Weiter oben zieht der Wind an.",
            3=>"Wenn die Böe kommt, halt dich mit G fest.",
            4=>"Prüf die Flasche, bevor du zur Schulter gehst.",
            _=>"Die letzten Meter kosten Kraft. Denk an den Rückweg."};
        if(!Served){
            logbook.teaStops|=1<<cooking;
            logbook.heat=100;strength=100;exertion=0;teaEnd=seconds+120;
            stageSound.Play(world.mess[cooking],4,.56f,quiet||test&&!audition);
            Say(names[cooking]+"   /   Hier, heißer Tee.   +20 % Gehtempo für 2 min",4.1f);
        }else Say(names[cooking]+"   /   "+remark,4.3f);
    }
    void CampPeople(float dt,bool snap){
        int next=world.ClosestSite(p,96);
        if(next==6)next=-1;
        if(next!=cooking){
            cooking=next;greeted=serveClock=0;snap=true;
            if(steward!=null)steward.root.gameObject.SetActive(next>=0);
        }
        if(cooking<0)return;
        var foot=world.hostFeet[cooking];
        if(steward==null){
            steward=new RidgeBody(world,false);
            steward.root.name="Lagerdienst";
            snap=true;
        }
        if(snap){
            hostTurn=BearingOf(world.mess[cooking]-foot);
            steward.Suit(cooking%2==0?0:2);
            steward.Reset(foot,hostTurn);
        }
        float dist=(p-foot).sqrMagnitude;
        float greet=dist<13*13&&dist>1.91f&&!Down&&serveClock<seconds&&Repeat(seconds,16)<3.2f?1:0;
        greeted=MoveTowards(greeted,greet,dt*3.8f);
        bool pouring=serveClock>seconds||dist>15*15&&Repeat(seconds,14)<5.8f;
        float face=BearingOf(!pouring&&dist<15*15?p-foot:world.mess[cooking]-foot);
        hostTurn=MoveTowardsAngle(hostTurn,face,dt*142);
        steward.Walk(foot,hostTurn,face,pouring?.83f:.02f,dt,false);
        if(greeted>0)steward.Greet(greeted,seconds);
        if(pouring)steward.Pour(world.mess[cooking],1);
        if(steamNext<=seconds&&dist<68*68&&!reduceWind){
            steamNext=seconds+.103f;
            Stream(world.mess[cooking]+up*.612f,up*.83f+Downwind*(.25f+.7f*front),.21f,1.19f,.49f);
        }
        steward.Fade(RidgeWorld.Ease(1.05f,.46f,Distance(foot,p)),dt);
    }
}
