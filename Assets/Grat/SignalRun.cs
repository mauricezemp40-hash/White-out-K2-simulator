using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed partial class RidgeGame {
    public enum Relay { Off, Search, Tune, Return, Clear, Lost }
    public Relay radio;
    public bool radioTrial;
    public bool RadioOver=>radioTrial&&(radio==Relay.Clear||radio==Relay.Lost);
    public float radioTime,tuner,lockTime,returnTime;
    public int bandLocks;
    public const float Limit=95f;
    public Vector3 aerial,flarePost;
    public float Channel=>Clamp((bandLocks==0?.24f:.74f)+.053f*Sin(seconds*1.83f)+.023f*Sin(seconds*3.17f),.1f,.9f);
    public bool Locked=>Abs(Channel-tuner)<.091f;
    public float SignalRange=>Distance(p,(radio==Relay.Return||radioTrial&&radio==Relay.Clear)?flarePost:aerial);
    public bool AtTuner=>SignalRange<3.1f&&Standing&&!CrossingIce;
    public bool RelayNearby=>!glacierTrial&&!HasSignal&&!logbook.relay&&Distance(p,aerial)<8;
    float buzzTime,dialSpeed;
    Transform dish,warningLight,smokeCan,receiver;
    void ReceiverView(){
        if(radio!=Relay.Tune){if(receiver&&receiver.gameObject.activeSelf)receiver.gameObject.SetActive(false);return;}
        if(!receiver){
            receiver=Kit.Node(world.root,"Peilgerät",zero);
            var black=Kit.black;
            Kit.Box(receiver,zero,new(.10f,.205f,.057f),black);
            Kit.Box(receiver,new(0,.041f,-.031f),new(.081f,.067f,.011f),new(.23f,.93f,.89f));
            Kit.Rod(receiver,new(-.028f,.084f,0),new(-.028f,.214f,0),.012f,black);
            Kit.Rod(receiver,new(.028f,.092f,0),new(.028f,.123f,0),.033f,Kit.orange);
        }
        receiver.gameObject.SetActive(true);
        hero.RadioHands(tuner,dialSpeed);
        receiver.SetPositionAndRotation(hero.Hand(0)+hero.root.right*.048f+up*.05f,hero.root.rotation*Quaternion.Euler(13,1,-4));
    }
    Material lampRed;
    void InstallAerial(){
        aerial=world.UnderVault(1.36f,1.8f);
        flarePost=world.UnderVault(-2.2f,-42);
        var steel=new Color(.34f,.43f,.48f);
        var amber=new Color(.98f,.265f,.032f);
        var black=new Color(.042f,.085f,.121f);
        var beacon=Kit.Node(world.root,"Relais 7",aerial);
        beacon.rotation=world.vaultFrame;
        for(int i=0;i<3;i++){
            var foot=Quaternion.Euler(0,i*120+14,0)*forward*.58f;
            Kit.Rod(beacon,foot+down*.24f,up*.93f,.036f,steel);
            Kit.Rod(beacon,foot*.48f+up*.39f,up*.51f,.024f,black);
            Kit.Rod(beacon,foot*.26f+up*.66f,up*.91f,.052f,amber);
        }
        Kit.Rod(beacon,up*.48f,up*2.58f,.052f,steel);
        Kit.Box(beacon,new(0,1.03f,-.066f),new(.59f,.372f,.26f),amber);
        Kit.Box(beacon,new(0,1.03f,-.21f),new(.48f,.225f,.034f),black);
        Kit.Box(beacon,new(-.093f,1.053f,-.234f),new(.19f,.091f,.015f),new(.19f,.79f,.83f));
        for(int i=0;i<2;i++)Kit.Rod(beacon,new(.079f+.09f*i,1.04f,-.214f),new(.079f+.09f*i,1.04f,-.264f),.057f,steel);
        dish=Kit.Node(beacon,"Richtantenne",up*1.82f);
        Kit.Rod(dish,back*.46f,forward*.59f,.041f,black);
        for(int i=0;i<6;i++){
            Vector3 v=forward*(-.4f+.187f*i);float size=.48f-.044f*i;
            Kit.Rod(dish,v-right*size,v+right*size,.026f,steel);
        }
        warningLight=Kit.Ball(beacon,up*2.61f,one*.146f,amber);
        lampRed=warningLight.GetComponent<Renderer>().material;
        lampRed.EnableKeyword("_EMISSION");
    }
    public void RadioStart(){
        if(!dish)InstallAerial();
        if(!smokeCan){
            smokeCan=Kit.Node(world.root,"Bergfunk · Depot",flarePost);
            Kit.Box(smokeCan,up*.206f,new(.98f,.43f,.57f),new(.97f,.24f,.03f));
            for(int j=-1;j<=1;j+=2)Kit.Box(smokeCan,up*.206f+right*(j*.279f),new(.066f,.455f,.59f),new(.041f,.061f,.079f));
            Kit.Rod(smokeCan,up*.41f,up*2.7f,.048f,new(.43f,.47f,.49f));
            Kit.Ball(smokeCan,up*2.7f,one*.21f,new(1,.15f,.015f)).GetComponent<Renderer>().sharedMaterial=lampRed;
        }
        radioTrial=glacierTrial=true;radio=Relay.Search;previewSky=0;lamp=false;
        logbook=new FieldLog{minutes=1028,started=true};bandLocks=0;
        radioTime=returnTime=lockTime=buzzTime=dialSpeed=0;visor=0;exertion=0;tuner=.5f;
        nextFall=surveyTime=approach=guardTime=braceWeight=iceDust=landingLock=landingBend=0;
        burstAge=FinishTime;odometer=0;view.panorama=view.close=false;
        if(slabs!=null)foreach(var b in slabs)if(b.model)b.model.gameObject.SetActive(false);
        if(ladder){ladder.gameObject.SetActive(false);Object.Destroy(ladder.gameObject);ladder=null;}
        var pt=world.UnderVault(0,-42);world.NearMassif(pt);
        facing=38;view.Set(facing,1);safe=previousPoint=pt;StandAt(pt);
        track.Clear();showTrail=true;marked=false;regionTime=0;
        ResetApproach();UpdateSky();Pause(false);Present(.02f,true);
        Say("Funkausfall   ·   Finde den Sender unter dem Eis",3.8f);
    }
    float RadioSky=>radio==Relay.Return||radio==Relay.Clear?
        Lerp(.51f,.957f,RidgeWorld.Ease(0,8,returnTime)):Lerp(0,.55f,RidgeWorld.Ease(6,44,radioTime));
    void FlashRelay(float dt){
        if(!warningLight)return;
        bool returnTrip=radioTrial&&(radio==Relay.Return||radio==Relay.Clear);
        var point=returnTrip?flarePost:aerial;
        float factor=Pow(Max(0,Cos(seconds*5.8f)),7);
        var tint=radio==Relay.Clear?new Color(.04f,1,.69f):new Color(1,.088f,.007f);
        lampRed.SetColor("_EmissionColor",tint*(.87f+factor*5));
        dish.localRotation=Quaternion.Euler(0,(-.5f+tuner)*171,0);
        Shader.SetGlobalVector("_RadioAt",new Vector4(point.x,point.y+.47f,point.z,radio==Relay.Clear?0:.55f+factor));

    }
    bool RadioControl(ref Control c,float dt){
        if(RadioOver){
            if(c.y&&!test){Menu();return true;}
            if(c.aid){RadioStart();return true;}
            return true;
        }
        if(!radioTrial&&!RelayNearby&&radio!=Relay.Tune)return false;
        if(radioTrial){
            radioTime+=dt;
            if(radioTime>=Limit){
                radio=Relay.Lost;Velocity=zero;Say("Funkfenster geschlossen");return true;
            }
        }
        if(radio==Relay.Return){
            returnTime+=dt;
            if(SignalRange<3.8f&&Standing){
                radio=Relay.Clear;Velocity=zero;Impact(p,23);toastTime=0;return true;
            }
        }else if(radio!=Relay.Tune&&AtTuner&&c.aid){
            if(IceWarning>0){Say("Erst den Eisabbruch abwarten");c.aid=false;return false;}
            c.aid=false;radio=Relay.Tune;tuner=.5f;dialSpeed=lockTime=0;Velocity=zero;
            facing=BearingOf(aerial-p);toastTime=0;Impact(aerial,4);
        }
        if(radio==Relay.Tune){
            if(c.aid){
                c.aid=false;radio=radioTrial?Relay.Search:Relay.Off;lockTime=0;
                Say("Sender verlassen");return false;
            }
            tip="";Velocity=zero;toastTime=0;
            view.Rotate(c.look*.085f,dt);
            logbook.minutes+=dt*.124f;
            if(logbook.started&&!summited)logbook.ascentClock+=dt;
            UpdateSky();
            dialSpeed=MoveTowards(dialSpeed,c.move.x*.525f,dt*4.8f);
            tuner=Clamp01(tuner+dialSpeed*dt);
            lockTime=Clamp(lockTime+dt*(Locked?1:-2.45f),0,1.04f);
            if(lockTime>=1.03f){
                lockTime=0;bandLocks++;Impact(aerial,19);
                if(bandLocks>=2){
                    radio=radioTrial?Relay.Return:Relay.Clear;
                    if(radioTrial){lamp=true;view.panorama=false;Say("Kontakt hergestellt   ·   Zurück zum roten Rauch",4);}
                    else {logbook.relay=true;logbook.meals=Min(MealLimit,logbook.meals+1);Say("Bergfunk online   ·   Proviant ergänzt",3);}
                }
            }
            return true;
        }
        if(seconds>=buzzTime&&SignalRange<99){
            var target=radio==Relay.Return?flarePost:aerial;
            stageSound.Play(hero.Hood+ClampMagnitude(target-p,4.2f),24,.91f,quiet||test&&!audition);
            buzzTime=seconds+Lerp(.88f,3.25f,Clamp01(SignalRange/50));
            caption=radio==Relay.Return?"[Signal vom Depot]":"[Peilsignal]";captionEnd=seconds+.8f;
        }
        return false;
    }
}
