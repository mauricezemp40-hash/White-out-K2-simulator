#include "Surface.h"
#include "HAL/PlatformMisc.h"
#include "Sound/SoundWave.h"
void ASpurWalker::VeyraTests(){
 auto Check=[](bool b,const TCHAR* Label){UE_LOG(LogTemp,Display,TEXT("VEYRA %s %s"),Label,b?TEXT("PASS"):TEXT("FAIL"));};
 auto Run=[&](int n){for(int i=0;i<n;i++)Step(1.f/90);};
 {
    int32 OldDay=MountainDay;
    bool Span=true,Anchors=true,Varied=true,Repeat=true;
    int Total[5]{};
    for(int i=1;i<=64;i++){
       int32 Seed=1+(int64(i)*1889%99971);PlanDay(Seed);
       for(int id=1;id<=25;id++){
          auto S=Slopes[id];Total[S.Shape]++;
          float HeightOffset=DayGround(S.Site.X,S.Site.Y);
          Span&=HeightOffset>=-17.03&&HeightOffset<525.1&&((HeightOffset<0)==(S.Shape==4));
          Anchors&=DayGround(Marks[id].X,Marks[id].Y)==0;
          Varied&=ChangeType(id,true)!=ChangeType(id,false);
          if(id==25){PlanDay(0);PlanDay(Seed);Repeat&=Slopes[id].Site.Equals(S.Site,.02)&&Slopes[id].Shape==S.Shape;}
       }
    }
    for(int i=1;i<=4;i++)Varied&=Total[i]>0;
    PlanDay(OldDay);
    Check(Span,TEXT("day-bounds-1600"));
    Check(Anchors,TEXT("day-landmarks-1600"));
    Check(Varied,TEXT("day-change"));
    Check(Repeat,TEXT("day-replay"));
 }
 Check(Atlas.Num()==24&&Completed.Num()==200,TEXT("atlas-contents"));
 if(Atlas.Num()==24&&Completed.Num()==200){
   Panel=1;GuideLines=false;LogBook();
   Check(Completed[0]&&NotedCount>=1,TEXT("atlas-map"));
   PinNote(13);Linked=BagOn=true;StepCount=9;Speed=68;Panel=0;LogBook();
   Check(Completed[13]&&Pinned<0,TEXT("atlas-pin"));
   RecordLine();Feet=Land(Feet+V3(1786,1330,0));RecordLine();FieldMarker();WetBoot=11;
   float TestDistance=SurveyDistance;V3 TestMarker=DroppedMarker;
   Check(Notebook.Num()==2&&TestDistance>21,TEXT("journey-record"));
   PinNote(81);int32 KeepSeed=MountainDay;Save(false);RestoreNotes();PlanDay(91);Save(true);
   Check(MountainDay==KeepSeed,TEXT("day-save"));
   Check(FMath::Abs(SurveyDistance-TestDistance)<.01&&Notebook.Num()==2&&TestMarker==DroppedMarker&&WetBoot==11,TEXT("journey-save"));
   FieldMarker();Check(DroppedMarker.IsNearlyZero(),TEXT("journey-clear"));
   Feet=Land(Feet+V3(18000,0,0));RecordLine();
   Check(Notebook.Num()==3&&Notebook.Last().Z<0&&SurveyDistance==TestDistance,TEXT("journey-gap"));
   for(int j=0;j<3600;++j){Feet=Land(Marks[2]+V3(j%180*1732,0,0));RecordLine();}
   Check(Notebook.Num()<=2048&&Notebook[0].Z<0,TEXT("journey-cap"));
   Check(Completed[13]&&Pinned==81,TEXT("atlas-save"));
   SetTour(true,16);
   Check(NotedCount==0&&Pinned<0,TEXT("atlas-clean"));
 }
 Check(Veyra&&Marks.Num()==36&&Stops.Num()==6&&Feet.IsNearlyZero(.1)&&!FirstPerson,TEXT("lake-entry"));
 bool EntryOK=true;
 GateStart();
 for(int k=0;k<20;k++){
    float Bearing=0;V3 Pad=ChapterEntry(k,Bearing);
    EntryOK&=FMath::IsFinite(Pad.Z)&&Normal(Pad).Z>.67&&FMath::Abs(Z(Pad)-Pad.Z)<.5&&!PushCamp(Pad,29);
    if(Normal(Pad).Z<=.67)UE_LOG(LogTemp,Display,TEXT("ENTRY %d incline %.2f"),k,Normal(Pad).Z);
 }
 Check(EntryOK,TEXT("atlas-entries"));
 StartChapter(3);V3 Entry=Feet;Respawn();Check(Feet.Equals(Entry,.02)&&AtlasBase==3,TEXT("chapter-respawn"));
 StartChapter(13);Check(AtlasBase==13&&DistanceXY(Feet,Marks[16])<15&&BagOn&&!Inside,TEXT("chapter-bowl"));
 StartChapter(7);Check(AtlasBase==7&&DistanceXY(Feet,Marks[8])<151,TEXT("chapter-gate"));
 SetTour(true,16);Entry=Feet;StartChapter(19);
 Check(Feet.Equals(Entry,.02)&&AtlasBase<0,TEXT("no-expedition-skip"));
 bool dry=true;
 for(int n=1;n<=3;n++)for(int x=-205;x<=205;x+=10)for(int y=-144;y<=144;y+=12)
   if(Z(LakeTent(n)+V3(x,y,0))<=-57)dry=false;
 Check(dry,TEXT("dry-tents"));
 int valid=0;
 for(V3 P:Marks)if(FMath::Abs(P.Z-Z(P))<10.1)valid++;
 Check(valid==36,TEXT("coordinates"));
 JumpRequest();Run(25);
 UE_LOG(LogTemp,Display,TEXT("VEYRA jump apex %.2f cm"),Feet.Z);
 Check(Jumping&&Feet.Z>36&&Feet.Z<39,TEXT("jump"));
 double Apex=Feet.Z;JumpRequest();Run(7);Check(Feet.Z<Apex,TEXT("no-double-jump"));
 Run(40);Check(Phase==EPhase::Walk&&Slips==0,TEXT("land"));
 ToolAction(0);ToolAction(1);Strike(0,.3);Check(Axes[0]&&Axes[1]&&!OnWall(),TEXT("draw-in-field"));
 ToolAction(0);ToolAction(1);
 PackAction(0);PackAction(2);PackAction(3);
 V3 Spot=BottlePos;Save(false);BagPos=Up(50);Bottle=0;BagOpen=false;Save(true);
 Check(NearBag()&&BagOpen&&Bottle==2&&BottlePos.Equals(Spot,.1),TEXT("reload-open-bag"));
 PackAction(2);PackAction(0);PackAction(1);int Before=Weight();Link();PackAction(2);
 Check(Bottle==3&&Weight()==Before-2&&BagOn,TEXT("handoff-load"));
 PackAction(2);Link();PackAction(0);PackAction(0);PackAction(2);PackAction(0);PackAction(1);
 Check(BagOn&&Bottle==0&&!BagOpen,TEXT("repack"));
 Look=Heading=39;Wish=V3::ForwardVector;Running=SprintV=true;
 for(int i=0;i<20000&&Feet.X<23900;i++){
    Running=Feet.X<3600||Feet.X>22000;
    if(OnWall()){
       Wish=V3::ForwardVector;
       if(i%34==0||Phase==EPhase::Ready){Strike((i/34)%2,.1);Grip((i/34)%2,true);}
    }else if(Phase==EPhase::Walk&&Speed==0&&i>40&&Feet.X<20000){
       Interact();
    }else if(Feet.X<23466)Look=(Marks[1]-Feet).Rotation().Yaw;
    if(Phase==EPhase::Walk)Wish=V3::ForwardVector;
    if(Feet.X>23466&&Feet.X<23486&&Phase==EPhase::Walk){
       UE_LOG(LogTemp,Display,TEXT("VEYRA takeoff %.1f speed %.1f reserve %.1f"),Feet.X,Speed,Reserve);
       JumpRequest();
    }
    if(i%12==0)Survey();
    Step(1.f/90);
 }
 UE_LOG(LogTemp,Display,TEXT("VEYRA plate %s phase=%d"),*Feet.ToString(),int(Phase));
 Check(Feet.X>23850&&Slips==0&&Phase==EPhase::Walk,TEXT("walk-lake-jump-plate"));
 Wish=V3::ZeroVector;Running=false;Run(100);
 for(double Lane:{-310.,0.,320.}){
   Feet=Land(V3(228870,42000+Lane,0));Safe=Feet;Look=Heading=Pitch=0;Survey();
   Change(EPhase::Walk);Interact();Check(Phase==EPhase::Ready&&FirstPerson&&Axes[0]&&Axes[1],TEXT("stance"));
   for(auto& H:Hands)H=FGrip();
   for(auto& B:Shoes)B=FGrip();
   Axes[0]=Axes[1]=true;
   Strike(0,.1);Strike(1,.1);Run(23);
   Check(OnWall()&&Hands[0].Held&&Hands[1].Held,TEXT("bilateral"));
   Wish=V3::ForwardVector;
   for(int i=0;i<1700&&OnWall();i++){
     if(i%38==0){Strike((i/38)%2,.1);Grip((i/38)%2,true);}
     if(i==380){Wish=V3::ZeroVector;auto Last=Feet;Run(90);Check(Feet.Equals(Last,1)&&OnWall(),TEXT("pause"));Wish=V3::ForwardVector;}
     if(Feet.Z>=109286)Crest();
     Run(1);
   }
   Wish=V3::ZeroVector;Run(92);
   UE_LOG(LogTemp,Display,TEXT("VEYRA gate %.0f %s phase=%d"),Lane,*Feet.ToString(),int(Phase));
   Check(Feet.Z>109380&&Phase==EPhase::Walk,TEXT("gate-up"));
   Look=Heading=180;Interact();Down=true;Wish=-V3::ForwardVector;
   for(int j=0;j<1300&&OnWall();j++){
      if(j%31==0){Strike((j/31)%2,.1);Grip((j/31)%2,true);}
      Step(1.f/90);
   }
   Wish=V3::ZeroVector;Down=false;
   UE_LOG(LogTemp,Display,TEXT("VEYRA descent %.0f %s phase=%d"),Lane,*Feet.ToString(),int(Phase));
   Check(Phase==EPhase::Walk&&Feet.Z<108630,TEXT("gate-down"));
 }
 Feet=Land(V3(228870,42000,0));Look=Heading=Pitch=0;Survey();Speed=0;
 for(auto& Hand:Hands)Hand=FGrip();for(auto& Foot:Shoes)Foot=FGrip();
 Interact();Strike(0,.1);Strike(1,.1);Wish=V3::ForwardVector;
 for(int j=0;j<460&&Feet.Z<108801;j++){if(j%38==0){Strike((j/38)%2,.11);Grip((j/38)%2,true);}Run(1);}
 Wish=V3::ZeroVector;Run(25);
 Strike(1,.1);Run(23);
 Check(Feet.Z>108720&&Feet.Z<109030,TEXT("reach-bulge"));
 auto Start=Feet;Strike(0,.5);
 UE_LOG(LogTemp,Display,TEXT("VEYRA compare long at %s L%d R%d %s"),*Feet.ToString(),int(Hands[0].Held),int(Hands[1].Held),*Message);
 Check(!Hands[0].Held&&Hands[1].Held&&Feet.Equals(Start,.1),TEXT("bulge-blocks-long-swing"));
 Strike(0,.1);Check(Hands[0].Held&&Feet.Equals(Start,.1),TEXT("short-swing-holds"));
 Run(25);AnchorAction();float Initial=Bore;Run(38);
 Check(Drill&&Bore>0&&Bore==Initial,TEXT("no-passive-drill"));
 TurnPin(4);TurnPin(-1);Check(Bore>.36&&Bore<.39,TEXT("reverse-wheel"));
 TurnPin(5);Check(Pins.Num()==1&&LastClip()<0,TEXT("pin-needs-clip"));
 AnchorAction();Check(HasRope()&&!Linked&&LastClip()==0,TEXT("solo-clip"));
 LeaveIce(false,0);Check(Phase==EPhase::Drop&&!OnWall()&&HasRope()&&Velocity3D.Z<0,TEXT("release-on-belay"));Run(98);
 Check(Phase==EPhase::Hang&&Tension>0,TEXT("solo-catch"));
 Help();Run(410);Check(Phase==EPhase::Walk&&!FirstPerson,TEXT("recover-shoulder"));Help();
 GateStart();Wish=V3::ForwardVector;Running=SprintV=true;Run(140);
 Check(Feet.Z<108632&&Speed==0&&!OnWall(),TEXT("no-wall-sprint"));
 Wish=V3(.5,.82,0);Run(90);
 Check(Feet.Z<108632&&!OnWall(),TEXT("no-diagonal-bypass"));
 GateStart();Interact();Stroke[0]=.12;Blow[0]=.135;Run(6);
 Check(!Hands[0].Held&&FirstPerson,TEXT("swing-before-impact"));Run(19);
 Check(Hands[0].Held,TEXT("impact-contact"));Wish=V3::ForwardVector;auto BeforeStep=Feet;Run(68);
 Check(Feet.Equals(BeforeStep,1),TEXT("no-auto-boots"));
 Grip(0,true);Run(110);
 Check(V3::Dist(BeforeStep,Feet)>40&&V3::Dist(BeforeStep,Feet)<65,TEXT("single-step-limit"));
 Wish=V3::ZeroVector;
 LeaveIce(true,-1);Check(OnWall(),TEXT("push-needs-both-feet"));
 Grip(1,true);Run(19);LeaveIce(true,-1);
 Check(!OnWall()&&Phase==EPhase::Drop&&Velocity3D.Y< -115&&Velocity3D.X< -100&&Velocity3D.Z>65,TEXT("push-left"));
 Run(12);Check(Feet.Y<41984&&Feet.Z>Z(Feet),TEXT("push-trajectory"));
 GateStart();Interact();Strike(0,.1);Strike(1,.1);Run(20);
 Grip(0,true);Grip(1,true);Run(30);
 LeaveIce(true,1);
 Check(Velocity3D.Y>115&&Phase==EPhase::Drop,TEXT("push-right"));
 Run(240);Check(Phase==EPhase::Walk&&!OnWall()&&!FirstPerson,TEXT("release-return-to-ground"));
 bool closed=true;
 for(int y=-600;y<=600;y++){
   float maxRise=0;
   for(int x=-106;x<132;x++)maxRise=FMath::Max(maxRise,Z(229000+100*(x+1),42000+100*y)-Z(229000+100*x,42000+100*y));
   closed&=maxRise>204;
 }
 Check(closed&&Z(232000,42000)-Z(228620,42000)>8800,TEXT("gate-span-1201-transects"));
 SetTour(true,16);
 // Reach the first basalt step from the lake side and secure it.
 Look=Heading=39;Feet=Land(Marks[1]*.42-Forward(39)*350);Survey();Wish=V3::ForwardVector;
 Run(330);Wish=V3::ZeroVector;Interact();Strike(0,.1);Strike(1,.1);Grip(0,true);Run(22);
 AnchorAction();TurnPin(5);
 Check(Drill&&Pins.Num()==1&&IceType(Pins[0].Position)==3,TEXT("rock-anchor"));
 AnchorAction();Check(HasRope()&&LastClip()==0,TEXT("rock-clip"));
 SetTour(true,16);
 bool ReadyMedia=Audio.Num()>=129;
 for(int i=75;i<Audio.Num();i++)ReadyMedia&=Audio[i]!=nullptr;
 Check(ReadyMedia,TEXT("contact-clips"));
 SetTour(true,16);
 auto Slot1=Slot();
 SetTour(true,17);Save(false);Check(TrainingV&&Slot()!=Slot1&&Record()&&Feet.Equals(Land(Marks[14]),1),TEXT("training-independent"));
 SetTour(true,16);Save(true);Check(!TrainingV&&Feet.IsNearlyZero(.1)&&BagOpen&&Bottle==2,TEXT("return-lake-save"));
 Feet=Land(Marks[6]-V3(480,460,0));LooseStone();Run(525);Check(!RockMoving&&RockSpin>0,TEXT("stone-rest"));
 {
   SetTour(true,16);Feet=Land(Marks[6]);
   Debris.Pending=3;Debris.Origin=Feet+V3(425,-294,625);Debris.Velocity=V3(5,235,101);
   for(int i=0;i<41;i++)DayPulse(1.f/90);
   Check(RockMoving&&Debris.Spin.Num()==1&&Debris.Pending==1,TEXT("rock-interval"));
   Save(false);FVeyraScree PriorFan=Debris;Debris=FVeyraScree();Save(true);
   Check(Debris.Pending==1&&Debris.Valid()&&Debris.Positions==PriorFan.Positions&&
      Debris.Speeds==PriorFan.Speeds&&Debris.Delay==PriorFan.Delay,TEXT("rock-reload"));
   for(int i=0;i<36;i++)DayPulse(1.f/90);
   Check(Debris.Pending==0&&Debris.Spin.Num()==2&&Debris.Positions[1]!=Debris.Positions[0],TEXT("rock-triple"));
   V3 TestPoint=Feet+Up(36),V=V3(202,0,0);float RotationAngle=0,BeforeHit=Health;Debris.Tags=0;
   RollBlock(TestPoint,V,RotationAngle,2,.01f);
   V=V3(231,0,0);RollBlock(TestPoint,V,RotationAngle,2,.01f);
   Check(Health==BeforeHit-7,TEXT("rock-hit-once"));
   Debris.Positions.Pop();Check(!Debris.Valid(),TEXT("rock-sanity"));
   SetTour(true,16);
 }
 {
    SetTour(true,16);Feet=Land(Marks[7]+V3(-1810,1850,0));Wish=V3::ZeroVector;
    V3 CrestPoint=Land(V3(207910,90375,0)),FlowPoint=Land(V3(206920,90412,0));
    Check(SeracHeight(CrestPoint.X,CrestPoint.Y)>1160,TEXT("tower-high"));
    IcefallStep(.01);Check(IcefallTime>0&&IcefallTime<1,TEXT("tower-warn"));
    for(int i=0;i<474;++i)IcefallStep(1.f/90);
    UE_LOG(LogTemp,Display,TEXT("Icefall high=%.1f in motion=%.1f flow=%.1f"),CrestPoint.Z,Z(CrestPoint),Z(FlowPoint)-FlowPoint.Z);
    Check(Z(CrestPoint)<CrestPoint.Z-260&&IcefallTime<5.5f,TEXT("tower-move"));
    for(int i=0;i<320;++i)IcefallStep(1.f/90);
    Check(IcefallTime>=8&&Z(FlowPoint)>FlowPoint.Z+72&&Health>99,TEXT("tower-rest"));
    double FinalZ=Z(FlowPoint);Save(false);IcefallReset();Save(true);
    Check(IcefallTime>=8&&FMath::Abs(FinalZ-Z(FlowPoint))<.01,TEXT("tower-save"));
    IcefallReset();Feet=Land(FlowPoint);
    for(int i=0;i<775;++i)IcefallStep(1.f/90);
    Check(Crossed.Contains(TEXT("tower-hit"))&&Health==86&&Feet.Z>=Z(Feet)-.05,TEXT("tower-hit"));
    SetTour(true,16);Check(IcefallTime<0&&CrestPoint.Equals(Land(CrestPoint),.01),TEXT("tower-fresh"));
 }
 WhiteTests();
 SetTour(true,16);Feet=Land(Marks[2]+V3(0,20,0));CanyonStep(1.f/90);
 Check(WetBoot>12&&River(Feet)>.4f,TEXT("wet-crossing"));
 Feet=Land(Marks[2]+V3(0,-1250,0));CanyonStep(16.f);
 Check(WetBoot==0,TEXT("wet-dry"));
 SetTour(true,16);Feet=Safe=Land(V3(88055,84587,0));Wish=V3::ForwardVector;
 Look=Heading=90;Careful=true;Speed=0;Change(EPhase::Walk);
 bool Walked=false,GapBelow=false;
 for(int j=0;j<1700&&Feet.Y<85620;j++){
    Step(1.f/90);Walked|=OnRail();GapBelow|=OnRail()&&Feet.Z-Z(Feet)>800;
 }
 Check(Walked&&GapBelow&&Feet.Y>=85590&&Phase==EPhase::Walk,TEXT("ladder-crossing"));
 Wish=V3::ZeroVector;
 Feet=BarPoint(0)+Up(3);Save(false);Feet=V3::ZeroVector;Save(true);
 Check(OnRail()&&Feet.Z>Z(Feet)+800,TEXT("ladder-reload"));
 Feet=V3(87600,85000,0);Feet.Z=Deck(Feet);Save(false);Feet=V3::ZeroVector;Save(true);
 Check(FMath::Abs(Deck(Feet)-Feet.Z)<1&&Feet.Z>Z(Feet)+800,TEXT("bridge-reload"));
 UE_LOG(LogTemp,Display,TEXT("Ladder end %s"),*Feet.ToString());Careful=false;

 SetTour(true,16);
 V3 SnowSpot=Land(Marks[16]+V3(-1297,2265,0));
 Feet=Safe=SnowSpot;Nina=Land(Feet+V3(-100,0,0));BagOn=true;Wish=V3::ZeroVector;
 BreakSlope(SnowSpot,72);Check(CrownAge<0,TEXT("slab-no-trigger-walking"));
 Feet+=Up(115);Change(EPhase::Drop);Run(73);Check(CrownAge>=0,TEXT("slab-impact"));
 Run(237);Check(CrownHit&&Entrapped>0&&!BagOn,TEXT("slab-burial"));
 Digging=true;for(int k=0;k<422;k++){Step(1.f/90);Hazard(1.f/90);}
 Check(CrownSpent&&Entrapped<=0&&Z(SnowSpot)<SnowSpot.Z-31&&Slick(SnowSpot),TEXT("slab-scour-and-rescue"));
 const auto DebrisPoint=Land(SnowSpot+V3(-2500,1950,0));
 Save(false);CrownSpent=false;Save(true);
 Check(CrownSpent&&Slick(SnowSpot)&&Land(DebrisPoint).Equals(DebrisPoint,.03),TEXT("slab-save"));
 SetTour(true,16);Check(!CrownSpent&&FMath::Abs(Z(SnowSpot)-SnowSpot.Z)<.02,TEXT("slab-new-tour"));
 // Directional acceptance test. Move the player with the same step kernel as input.
 // Report blocked segments individually instead of silently warping past them.
 auto Leg=[&](int a,int b,bool Reset){
   V3 A=Marks[a],B=Marks[b];bool Desc=b<a;
   if(Reset){Feet=Safe=Land(A);Speed=0;Health=Heat=Reserve=Breath=100;Change(EPhase::Walk);Survey();}
   TArray<V3> Via;
   if(a==29&&b==10)Via.Add(B+V3(-940,0,0));
   if((a==5||a==15)&&b==a-1)Via.Add(A+V3(-920,0,0));
   if((b==5||b==15)&&a==b-1)Via.Add(B+V3(-920,0,0));
   if(a==8||b==8){
     if(a==7)Via.Add(V3(225100,42000,0));
     if(a==9)Via.Add(V3(232000,42000,0));
     if(b==8)B.X+=Desc?-270:270;
     if(a==8)Via.Add(V3(Desc?225100:232000,42000,0));
   }
   if(a==1||b==1){
     if(b==1)B+=Forward(39)*(Desc?-260:260);
   }
   Via.Add(B);
   double Length=0;int steps=0,stale=0;
   for(auto Goal:Via){
     double radius=DistanceXY(Goal,Stops[0])<1?290:DistanceXY(Goal,Stops.Last())<1?130:105;
     while(DistanceXY(Feet,Goal)>radius&&Phase!=EPhase::Finish){
       if(++steps>102000||stale>325||Phase==EPhase::Knockout)break;
       if(steps%20==1){
          Survey();Toast-=.22;
          if(Breath<19&&Phase==EPhase::Walk){
             Wish=V3::ZeroVector;Running=false;Run(90*22);
          }
       }
       if(Phase==EPhase::Walk){
         Look=(Goal-Feet).Rotation().Yaw;Pitch=0;Wish=V3::ForwardVector;
         double Gap=DistanceXY(Feet,Marks[1]);
         Running=SprintV=Gap<980;
         if(Gap<194&&Gap>160&&Speed>360&&((Goal-Feet)|(Marks[1]-Feet))>0)JumpRequest();
         if(stale>9&&Speed<=1&&NearDist>420){
           Heading=Look;
           Down=Z(Feet+Forward(Look)*103)<Feet.Z-70||Z(Feet+Forward(Look)*46)<Feet.Z-44;
           Interact();
         }
       }else if(OnWall()){
         Look=Heading;Wish=V3(Down?-1:1,0,0);
         if(steps%33==0||Phase==EPhase::Ready){Strike((steps/33)%2,.11);Grip((steps/33)%2,true);if(!Down)Crest();}
       }else Wish=V3::ZeroVector;
       V3 Old=Feet;Step(1.f/90);Age+=1.f/90;
       Length+=V3::Dist(Feet,Old);stale=Feet.Equals(Old,.001)?stale+1:0;
     }
     if(DistanceXY(Feet,Goal)>radius&&Phase!=EPhase::Finish)break;
   }
   Survey();
   if(b>0&&b<25&&b%5==0&&NearDist<370&&Phase==EPhase::Walk){
     Wish=V3::ZeroVector;
     Interact();
     if(Inside){Run(90*29);Interact();}
   }
   bool Ok=DistanceXY(Feet,B)<310&&Phase!=EPhase::Knockout;
   UE_LOG(LogTemp,Display,TEXT("VLEG %02d-%02d %s %.1fm %d %s phase=%d"),a,b,Ok?TEXT("PASS"):TEXT("FAIL"),Length/100,steps,*Feet.ToString(),int(Phase));
   if(!Ok)UE_LOG(LogTemp,Display,TEXT("VEYRA vitals %.1f %.1f %.1f %.1f slips %d"),Health,Heat,Breath,Reserve,Slips);
   return Ok;
 };
 int32 Sweep=1;FParse::Value(FCommandLine::Get(),TEXT("VDaySweep="),Sweep);
 for(int DayIndex=0;DayIndex<FMath::Clamp(Sweep,1,160);DayIndex++){
 SetTour(true,16);Axes[0]=Axes[1]=true;
 if(DayIndex)PlanDay(1+(DayIndex*1889%99971));
 UE_LOG(LogTemp,Display,TEXT("VTOUR %d day=%d"),DayIndex,MountainDay);
 bool reset=false;int legs=0;
 for(int i=0;i<50;i++){
   int a=i<25?i:50-i,b=i<25?a+1:a-1;
   reset=!Leg(a,b,reset);legs+=!reset;
 }
 UE_LOG(LogTemp,Display,TEXT("VEYRA main legs=%d/50 didTurn=%d finish=%d"),legs,int(DidTurn),int(Phase==EPhase::Finish));
 for(int n=0;n<Forks.Num();n++){
   for(int dir=0;dir<2;dir++){
     int a=dir?Forks[n].Y:Forks[n].X,b=dir?Forks[n].X:Forks[n].Y;
     Leg(a,n+26,true);Leg(n+26,b,true);
   }
 }
 }
}
// Reproducible views of the running game. No reference artwork is used as the camera.
void ASpurWalker::ActionProbe(){
 if(TestTime<1.2)return;
 static float Start=0;
 if(Test==0){
    SetTour(true,16);Quiet=true;BagOn=true;Look=Heading=-34;Pitch=13;Weather=1;Hour=9.3;LastLight=-1;
    Feet=Land(Marks[7]+V3(-780,1630,0));Safe=Feet;Nina=Land(Feet-V3(246,33,0));
    Survey();Landscape();Start=Clock;++Test;return;
 }
 float AgeAt=Clock-Start;
 if(Test==1&&AgeAt>1.5){Photo(TEXT("Turm"));++Test;return;}
 if(Test==2&&AgeAt>4.96){Photo(TEXT("Turmfall"));++Test;return;}
 if(Test==3&&AgeAt>5.93){Photo(TEXT("Eissturz"));++Test;return;}
 if(Test==4&&AgeAt>8.76){Photo(TEXT("Faecher"));++Test;return;}
 if(Test==5&&AgeAt>9.35){
    Feet=Safe=Land(Marks[16]+V3(-3930,-420,0));Look=Heading=68;Pitch=2;
    Nina=Land(Feet-V3(76,180,0));LastLight=-1;Hour=8.62;Survey();Landscape();Start=Clock;++Test;return;
 }
 if(Test==6&&AgeAt>2){
    BreakSlope(Land(Marks[16]+V3(-1297,2265,0)),439);
    ++Test;return;
 }
 if(Test==7&&AgeAt>3.35){Photo(TEXT("Riss"));++Test;return;}
 if(Test==8&&AgeAt>5.05){Photo(TEXT("Brett"));++Test;return;}
 if(Test==9&&AgeAt>6.81){Photo(TEXT("Gabel"));++Test;return;}
 if(Test==10&&AgeAt>10.5){Photo(TEXT("Rinne"));++Test;return;}
 if(Test==11&&AgeAt>11.3){
    Feet=Safe=Land(Marks[3]+V3(-1470,-1605,0));Look=Heading=39;Hour=7.17;Weather=1;LastLight=-1;Pitch=-13;Running=SprintV=true;
    Wish=V3(1,0,0);Survey();Landscape();Start=Clock;++Test;return;
 }
 if(Test==12&&AgeAt>1.91){Photo(TEXT("Schritte"));++Test;return;}
 if(Test==13&&AgeAt>2.64){
    Wish=V3::ZeroVector;Running=SprintV=false;
    Feet=Safe=Land(Marks[10]+V3(-1270,-1150,0));Look=Heading=34;Hour=8.1;Weather=2;LastLight=-1;Pitch=-4;Survey();Landscape();Start=Clock;++Test;return;
 }
 if(Test==14&&AgeAt>2.54){Photo(TEXT("Zeltsturm"));++Test;return;}
 if(Test==15&&AgeAt>3.1){
    Weather=1;Hour=17.53;LastLight=-1;Look=Heading=-30;Pitch=7;
    Feet=Safe=Land(Marks[8]+V3(-5590,3060,0));Nina=Land(Feet-Forward(48)*473);Survey();Landscape();Start=Clock;++Test;return;
 }
 if(Test==16&&AgeAt>1.62){Photo(TEXT("Torabend"));++Test;return;}
 if(Test==17&&AgeAt>2.3){FPlatformMisc::RequestExit(false);Test++;}
}

void ASpurWalker::PlateProbe(){
 struct FStop { int Mark; double X,Y;float Yaw,Pitch,Time;int Sky; };
 static const FStop Plates[]={
   {0,-910,-294,-19,14,8.2,1}, {0,845,-506,-7,5,7.81,1},
   {2,-750,229,12,-12,8.17,1},{3,-355,-641,58,14,9.4,1},
   {3,2055,-453,79,-28,9.9,1},{6,-1300,-1330,38,4,8,1},
   {7,-1650,2160,-43,11,7.8,1},{8,-8280,1910,-13,19,8.41,1},
   {9,-920,770,-29,17,11.5,1},{10,-1530,-870,30,-7,7.52,1},
   {11,-525,-580,54,14,8.66,1},{13,1410,860,-147,-12,8,1},
   {14,-770,-475,31,9,6.9,1},{16,605,72,137,-14,10,1},
   {17,-1350,290,19,-4,10.6,1},{19,-210,-110,-129,-6,12,2},
   {20,-358,1080,-71,-8,9.6,1},{21,710,755,155,-11,17.44,1},
   {23,0,0,-101,-16,10.7,1},{25,0,0,-162,-12,9.41,1},
   {25,0,0,62,-13,17.66,1},{8,-2950,130,9,23,10.39,1},
   {8,-130,0,0,8,10,1},{8,-130,0,0,8,10,1},{8,-130,0,0,8,10,1}
 };
 if(TestTime<1.18+Test*.70)return;
 int i=Test/2;
 if(i>=int(UE_ARRAY_COUNT(Plates))){FPlatformMisc::RequestExit(false);return;}
 if(Test++%2==1){
    Photo(FString::Printf(TEXT("Veyra-%02d"),i+1));
    return;
 }
 const auto& T=Plates[i];
 Observe=false;OrbitBlend=0;Quiet=true;Change(EPhase::Walk);Speed=0;Wish=V3::ZeroVector;BagOn=true;
 Feet=Land(Marks[T.Mark]+V3(T.X,T.Y,0));Feet.Z=FloorAt(Feet);Nina=Land(Feet-Forward(T.Yaw-43)*305);
 Heading=Look=T.Yaw;Pitch=T.Pitch;Hour=T.Time;Weather=T.Sky;LastLight=-1;
 if(i==20){SummitBook=true;Dress();}
 if(i>=22){
    Interact();WallBase=AlongFace(WallBase,Face,284);Feet=WallBase-Face*25;
    Strike(0,.10);Strike(1,.11);Grip(0,true);Grip(1,true);
    if(i==23){Observe=true;Orbit=-67;OrbitPitch=-12;}
    if(i==24){Pitch=-71;}
 }
 Survey();Landscape();
}
void ASpurWalker::VeyraProbe(float Dt){
 if(FParse::Param(FCommandLine::Get(),TEXT("VAction"))){ActionProbe();return;}
 if(FParse::Param(FCommandLine::Get(),TEXT("VBook"))){
    if(TestTime<1.1+Test*.52)return;
    int idx=Test/2;
    if(idx>=24){
       if(Test==48){Panel=1;Test++;return;}
       if(Test==49){Photo(TEXT("Sektoren"));Test++;return;}
       FPlatformMisc::RequestExit(false);return;
    }
    if(Test++%2==0){
       Panel=6;PageAt(idx);BookRow=idx%10;
       UE_LOG(LogTemp,Display,TEXT("VEYRA atlas-png-%02d %s"),idx+1,PlateImage?TEXT("PASS"):TEXT("FAIL"));
    }else if(idx==0||idx==7||idx>=19)Photo(FString::Printf(TEXT("Buch%02d"),idx+1));
    return;
 }
 if(FParse::Param(FCommandLine::Get(),TEXT("VPlates"))){PlateProbe();return;}
 if(FParse::Param(FCommandLine::Get(),TEXT("VDetail"))){DetailProbe();return;}
 if(FParse::Param(FCommandLine::Get(),TEXT("VFilm"))){
   // One viewport frame for each simulated 50 ms. The live movement, strike,
   // object and animation systems run between requests, with no interpolation in post.
   int k=Test++-25;
   if(k==-25){PackAction(1);FirstPerson=false;Look=0;Pitch=-17;}
   if(k==10)PackAction(0);
   if(k==24){FirstPerson=true;PackAction(0);}
   if(k==43){PackAction(2);Pitch=-18;}
   if(k==58){Drink-=20;Sound(8);}
   if(k==70){Pitch=-54;PackAction(2);}
   if(k==85)PackAction(0);
   if(k==97){FirstPerson=false;Pitch=-15;}
   if(k==106)PackAction(1);
   if(k>=0&&k<123)Photo(FString::Printf(TEXT("Pack_%03d"),k));
   if(k==126){
     Feet=Land(V3(228870,42000,0));Look=Heading=Pitch=0;Survey();FirstPerson=false;
     ToolAction(0);ToolAction(1);Interact();Strike(0,.09);Strike(1,.09);Wish=V3::ForwardVector;
   }
   if(k==136)Strike(0,.12);
   if(k==145)Strike(1,.12);
   if(k==154)Strike(0,.12);
   if(k==163)Strike(1,.12);
   if(k==170){Wish=V3::ZeroVector;Pitch=-9;Strike(1,.1);Look=32;}
   if(k>=183&&k<193)Pull[0]+=.05;
   if(k==193){Strike(0,Pull[0]);Pull[0]=0;UE_LOG(LogTemp,Display,TEXT("VEYRA film long held=%d at %s"),Hands[0].Held,*Feet.ToString());}
   if(k==221){Strike(0,.08);UE_LOG(LogTemp,Display,TEXT("VEYRA film short held=%d at %s"),Hands[0].Held,*Feet.ToString());}
   if(k>=173&&k<246)Photo(FString::Printf(TEXT("Tor_%03d"),k-173));
   if(k==249){
     Change(EPhase::Walk);Axes[0]=Axes[1]=false;FirstPerson=true;
     Feet=Land(Marks[6]+V3(92,-297,0));Look=Heading=23;Pitch=-7;Scope=true;
     Crossed.Add(TEXT("M06"));Survey();
   }
   if(k==278)LooseStone();
   if(k>=249){
     V3 P=k>=278?Stone:Land(Marks[6]+V3(588,-138,0))+Up(13);
     FRotator Aim=(P-Feet-Up(174)).Rotation();Look=Aim.Yaw;Pitch=Aim.Pitch;
   }
   if(k>=265&&k<336)Photo(FString::Printf(TEXT("Stein_%03d"),k-265));
   if(k==340){UE_LOG(LogTemp,Display,TEXT("VEYRA film rock moving=%d"),int(RockMoving));FPlatformMisc::RequestExit(false);}
   return;
 }
 if(TestTime<1.15+Test*.92)return;
 switch(Test++){
 case 0:Photo(TEXT("VeyraSee"));break;
 case 1:Panel=1;break;
 case 2:Photo(TEXT("VeyraKarte"));break;
 case 3:Panel=2;Pick=0;break;
 case 4:Photo(TEXT("VeyraPack"));break;
 case 5:Panel=0;PackAction(1);Look=10;Pitch=6;ToolAction(0);ToolAction(1);break;
 case 6:Photo(TEXT("VeyraTools"));break;
 case 7:Feet=Land(V3(228360,42000,0));Look=Heading=0;Pitch=17;break;
 case 8:Photo(TEXT("VeyraTor"));break;
 case 9:ToolAction(0);ToolAction(1);Feet=Land(Marks[25]);Look=Heading=-163;Pitch=-22;break;
 case 10:Photo(TEXT("VeyraTop"));break;
 case 11:Toast=0;Feet=Land(Marks[5]);Look=Heading=-139;Pitch=-14;FirstPerson=false;break;
 case 12:Photo(TEXT("VeyraKanzel"));break;
 case 13:Feet=Land(Marks[3]);Look=Heading=-19;Pitch=13;break;
 case 14:Photo(TEXT("VeyraGlas"));break;
 case 15:Feet=Land(Marks[1]-Forward(39)*330);Look=Heading=39;Pitch=-24;FirstPerson=false;break;
 case 16:Photo(TEXT("VeyraPlatte"));break;
 case 17:Feet=Land(V3(-610,-570,0));Look=Heading=7;Pitch=6;FirstPerson=false;Quiet=true;break;
 case 18:Photo(TEXT("VeyraCamp"));break;
 case 19:Quiet=false;GateStart();Interact();Strike(0,.11);Strike(1,.12);Grip(0,true);Grip(1,true);break;
 case 20:Toast=0;Photo(TEXT("Gerate"));break;
 case 21:AnchorAction();TurnPin(4);break;
 case 22:Photo(TEXT("Drehen"));break;
 case 23:TurnPin(4);AnchorAction();Pitch=-24;break;
 case 24:Photo(TEXT("Gesichert"));break;
 case 25:GateStart();Interact();Pull[0]=.33;break;
 case 26:Photo(TEXT("Ausholen"));break;
 case 27:SetTour(true,16);Look=Heading=39;Feet=Land(Marks[1]*.42-Forward(39)*620);Pitch=6;Quiet=true;break;
 case 28:Photo(TEXT("Felsstufe"));break;
 case 29:Feet=Land(Marks[15]);Look=Heading=-105;Pitch=2;Hour=6.15;LastLight=-1;break;
 case 30:Photo(TEXT("Windhafen"));break;
 case 31:Feet=Land(V3(86300,84300,0));Look=Heading=29;Pitch=-10;Hour=9;LastLight=-1;break;
 case 32:Photo(TEXT("Eisbruch"));break;
 case 33:Feet=Land(Marks[3]-Forward(58)*561);Look=Heading=58;Pitch=15;Hour=8.1;LastLight=-1;break;
 case 34:Photo(TEXT("Eisbogen"));break;
 case 35:Feet=Land(Marks[17]-V3(455,41,0));Look=Heading=20;Pitch=-6;break;
 case 36:Photo(TEXT("Seilschaft"));break;
 case 37:Feet=Land(Marks[18]);Look=Heading=51;Pitch=-2;Hour=17.9;LastLight=-1;break;
 case 38:Photo(TEXT("Abend"));break;
 case 39:Feet=Land(Marks[3]-Forward(58)*561);Look=Heading=58;Pitch=9;Hour=10;LastLight=-1;Feet+=Up(2060);Change(EPhase::Drop);break;
 case 40:Photo(TEXT("Sturz"));break;
 case 41:Photo(TEXT("Aufprall"));break;
 default:FPlatformMisc::RequestExit(false);
 }
}
// Endurance test. The driver chooses a bearing and a small set of natural
// features. No direct writes to the character position, vitals or progress.
bool ASpurWalker::Journey(float Dt,bool RecordImage){
 static int LegIndex=0,Point=0,Strikes=0,TickId=0;
 static V3 Prior;
 static float Stuck=0,Since=0,RecoveryLeft=0,LastStrike=0;
 static double Began=0;
 static TArray<V3> Goals;
 if(!TickId){
    Began=FPlatformTime::Seconds();PackAction(1);
    Prior=Feet;Quiet=true;
    UE_LOG(LogTemp,Display,TEXT("JOURNEY day=%d load=%d equipped=%d"),MountainDay,Weight(),int(BagOn));
 }
 TickId++;
 if(TickId%900==0)UE_LOG(LogTemp,Display,TEXT("HIKE leg=%02d frames=%d sim=%.1f wall=%.1f hp=%.1f heat=%.1f breath=%.1f state=%d %s"),
      LegIndex,TickId,Clock,FPlatformTime::Seconds()-Began,Health,Heat,Breath,int(Phase),*Feet.ToString());
 if(Feet.ContainsNaN()||Health<.01||Phase==EPhase::Knockout||Since>1120||Stuck>13||Phase==EPhase::Finish||TickId>310000){
    bool Ok=DidTurn&&Phase==EPhase::Finish&&LegIndex>=49&&Health>0;
    UE_LOG(LogTemp,Display,TEXT("JOURNEY %s leg=%d phase=%d frames=%d strikes=%d hp=%.2f time=%.1f wall=%.1f %s"),
      Ok?TEXT("PASS"):TEXT("FAIL"),LegIndex,int(Phase),TickId,Strikes,Health,Clock,FPlatformTime::Seconds()-Began,*Feet.ToString());
    return false;
 }
 int a=LegIndex<25?LegIndex:50-LegIndex,b=LegIndex<25?a+1:a-1;
 if(Inside){
    Wish=V3::ZeroVector;Stuck=0;
    if((RecoveryLeft-=Dt)<=0)Interact();
    return true;
 }
 if(!Goals.Num()){
    Point=0;Since=0;
    V3 End=Marks[b];
    if((a==5||a==15)&&b==a-1)Goals.Add(Marks[a]+V3(-920,0,0));
    if((b==5||b==15)&&a==b-1)Goals.Add(Marks[b]+V3(-920,0,0));
    if(a==8||b==8){
       if(a==7)Goals.Add(V3(225100,42000,0));
       if(a==9)Goals.Add(V3(232000,42000,0));
       if(b==8)End.X+=b<a?-270:270;
       if(a==8)Goals.Add(V3(b<a?225100:232000,42000,0));
    }
    if(b==1)End+=Forward(39)*(b<a?-260:260);
    Goals.Add(End);
 }
 Since+=Dt;
 V3 Goal=Goals[Point];
 double ToGo=DistanceXY(Feet,Goal);
 if(ToGo<(b==25?130:105)){
    if(++Point>=Goals.Num()){
       if(b==0){Point--;return true;}
       UE_LOG(LogTemp,Display,TEXT("JOURNEY reached %02d %02d->%02d %.1f s heat=%.1f hp=%.1f"),LegIndex,a,b,Since,Heat,Health);
       if(RecordImage)Photo(FString::Printf(TEXT("Tour-%02d"),LegIndex+1));
       LegIndex++;Goals.Reset();Point=0;Since=Stuck=0;
       if(b>0&&b<25&&b%5==0&&Phase==EPhase::Walk){
          Wish=V3::ZeroVector;Interact();RecoveryLeft=29;
       }
    }
    return true;
 }
 if(Entrapped>0){Digging=true;Stuck=0;return true;}
 if(Warn>3&&Warn<4.35&&Brace<.1)Help();
 if(Phase==EPhase::Hang&&!Rescuing)Help();
 if(Phase==EPhase::Slide&&Arrest<=0)Help();
 if(Phase==EPhase::Walk&&Breath<18)RecoveryLeft=19;
 if(RecoveryLeft>0&&!OnWall()){
    RecoveryLeft-=Dt;Wish=V3::ZeroVector;Stuck=0;return true;
 }
 if(Heat<16&&Snacks>0){Snacks--;Heat=FMath::Min(100.f,Heat+20);Reserve=100;}
 Light=Hour<6.2||Hour>18.3;
 Stuck=Feet.Equals(Prior,.006)?Stuck+Dt:0;Prior=Feet;
 if(Phase==EPhase::Walk){
    Look=(Goal-Feet).Rotation().Yaw;Pitch=FMath::Clamp(float((Goal-Feet).Rotation().Pitch)*.42f,-14.f,12.f);
    Wish=V3::ForwardVector;
    double Gap=DistanceXY(Feet,Marks[1]);
    Running=SprintV=Gap<980;
    if(Gap<205&&Gap>150&&Speed>345&&((Goal-Feet)|(Marks[1]-Feet))>0)JumpRequest();
    if(Stuck>.16&&Speed<=1&&NearDist>420){
       Heading=Look;Pitch=0;
       Down=Z(Feet+Forward(Look)*103)<Feet.Z-70||Z(Feet+Forward(Look)*46)<Feet.Z-44;
       Interact();
    }
 }else if(OnWall()){
    Look=Heading;Wish=V3(Down?-1:1,0,0);
    if((LastStrike-=Dt)<0||Phase==EPhase::Ready){
       Strike(Strikes%2,.11);Grip(Strikes%2,true);if(!Down)Crest();
       LastStrike=.34;Strikes++;
    }
 }else Wish=V3::ZeroVector;
 return true;
}

