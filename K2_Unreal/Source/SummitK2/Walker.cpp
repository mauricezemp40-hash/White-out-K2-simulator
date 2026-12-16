#include "Surface.h"
#include "Components/CapsuleComponent.h"
#include "GameFramework/PlayerController.h"
#include "EngineUtils.h"
#include "Kismet/GameplayStatics.h"
#include "Net/UnrealNetwork.h"
#include "GameFramework/GameStateBase.h"
#include "Camera/CameraTypes.h"

UAlpineMotion::UAlpineMotion(){DefaultLandMovementMode=MOVE_Custom;GravityScale=0;SetIsReplicatedByDefault(false);}
ASpurMode::ASpurMode(){DefaultPawnClass=ASpurWalker::StaticClass();HUDClass=ASpurHUD::StaticClass();}
FString ASpurMode::InitNewPlayer(APlayerController* PC,const FUniqueNetIdRepl& Id,const FString& Options,const FString& Portal){
 if(GetNumPlayers()>=4)return TEXT("Seilschaft voll");
 return Super::InitNewPlayer(PC,Id,Options,Portal);
}
ASpurWalker::ASpurWalker(const FObjectInitializer& Init):Super(Init.SetDefaultSubobjectClass<UAlpineMotion>(ACharacter::CharacterMovementComponentName)){
 PrimaryActorTick.bCanEverTick=true;bReplicates=true;bAlwaysRelevant=true;SetReplicateMovement(false);
 GetCapsuleComponent()->InitCapsuleSize(33,92);GetCapsuleComponent()->SetCollisionEnabled(ECollisionEnabled::NoCollision);
 SpawnCollisionHandlingMethod=ESpawnActorCollisionHandlingMethod::AlwaysSpawn;
 GetCharacterMovement()->SetComponentTickEnabled(false);
}
void ASpurWalker::GetLifetimeReplicatedProps(TArray<FLifetimeProperty>& OutLifetimeProps)const {
 Super::GetLifetimeReplicatedProps(OutLifetimeProps);
 DOREPLIFETIME(ASpurWalker,PeerFeet);DOREPLIFETIME(ASpurWalker,PeerHeading);DOREPLIFETIME(ASpurWalker,PeerSpeed);
 DOREPLIFETIME(ASpurWalker,SharedChips);DOREPLIFETIME(ASpurWalker,SharedPins);DOREPLIFETIME(ASpurWalker,SharedBreak);DOREPLIFETIME(ASpurWalker,SharedSeam);
 DOREPLIFETIME(ASpurWalker,PeerWall);DOREPLIFETIME(ASpurWalker,RopeMate);DOREPLIFETIME(ASpurWalker,Invitation);
}
void ASpurWalker::ServerPose_Implementation(FVector_NetQuantize10 Where,float YawValue,float Gait,bool Wall){
 if(Where.ContainsNaN()||Where.Size()>1110000||!FMath::IsFinite(YawValue)||!FMath::IsFinite(Gait))return;
 PeerFeet=Where;PeerHeading=YawValue;PeerSpeed=FMath::Clamp(Gait,0.f,610.f);PeerWall=Wall;
}
void ASpurWalker::ServerTie_Implementation(ASpurWalker* Other){
 if(RopeMate){RopeMate->RopeMate=nullptr;RopeMate=nullptr;return;}
 if(!Other||Other==this||Other->RopeMate||V3::Dist(PeerFeet,Other->PeerFeet)>450)return;
 if(Invitation==Other){RopeMate=Other;Other->RopeMate=this;Invitation=nullptr;Other->Invitation=nullptr;}
 else Other->Invitation=this;
}
void ASpurWalker::ServerAssist_Implementation(){if(RopeMate&&V3::Dist(PeerFeet,RopeMate->PeerFeet)<1400)RopeMate->ClientAssist();}
void ASpurWalker::ClientAssist_Implementation(){if(Phase==EPhase::Hang&&Seam){Rescuing=true;HaulStart=Feet;Haul=0;return;}if(Phase==EPhase::Hang||Phase==EPhase::Slide){Feet=Safe;Change(EPhase::Walk);Say(TEXT("Seilzug · wieder auf festem Stand"));}}
void ASpurWalker::Link(){
 if(Veyra&&LastClip()>=0){Say(TEXT("Zuerst das Sicherungsseil am Stand einholen    /    G"));return;}
 if(Phase==EPhase::Hang||Phase==EPhase::Drop){Say(TEXT("Seil unter Last"));return;}
 if(RopeMate){ServerTie(nullptr);Say(TEXT("Seil gelöst"));return;}
 for(TActorIterator<ASpurWalker> It(GetWorld());It;++It){
   if(*It!=this&&V3::Dist(It->PeerFeet,Feet)<415){
     Linked=false;ServerTie(*It);Say(Invitation==*It?TEXT("Seil angenommen"):TEXT("Seilanfrage gesendet"));return;
   }
 }
 if(GetNetMode()!=NM_Standalone){Say(TEXT("Partner außerhalb der Reichweite"));return;}
 if(Veyra&&Linked&&Bottle==3){Bottle=2;BottlePos=Land(Nina);}
 Linked=!Linked;PartnerWait=Belaying=SecondClimbs=false;Trail.Reset();
 if(Linked){
   if(Veyra&&Bottle==3&&DistanceXY(Nina,Feet)>350){Linked=false;Say(TEXT("Nina wartet bei der Flasche"));return;}
   Nina=Land(Feet+Forward(Heading+142)*185);
 }
 else for(auto& P:Pins)P.Clipped=false;
 Say(Linked?TEXT("Nina   /   Trainingspartnerin am Seil     ·    T   warten"):TEXT("Solo    /    Seil gelöst"));Sound(6);
}
void ASpurWalker::BeginPlay(){
 Super::BeginPlay();
 GetCharacterMovement()->DisableMovement();GetCharacterMovement()->SetComponentTickEnabled(false);
 SetActorEnableCollision(false);SetReplicateMovement(false);
}
void ASpurWalker::Change(EPhase P){
 auto OldPhase=Phase;
 if(Veyra&&P!=EPhase::Hang)Rappel=false;
 if(P!=EPhase::Climb&&P!=EPhase::Ready){
   Observe=false;OrbitBlend=0;for(int t=0;t<2;t++)StepBlend[t]=Retreat[t]=0;
 }
 if(Veyra&&(P==EPhase::Drop||P==EPhase::Slide)){
    FallVector=OnWall()?-Face+Forward(Heading+90)*(Hands[0].Held?.48:-.48):Dir;
    RollPhase=0;
 }
 Phase=P;PhaseTime=0;
 if(Veyra){
   const bool Enter=OnWall()&&!FirstPerson;
   if(Enter){Axes[0]=Axes[1]=true;Pitch=-11;Scope=false;}
   if(!OnWall()){
      SurfaceClimb=false;
      if(FirstPerson){Pitch=-9;Axes[0]=Axes[1]=false;}
      for(int i=0;i<2;i++)Blow[i]=Pull[i]=Swing[i]=0;
   }
   FirstPerson=OnWall();
 }
 if(P!=EPhase::Drop)Jumping=false;
 if(!OnWall()){Bore=GripTime=0;Drill=false;}
 if(P==EPhase::Walk){Grace=0;PayOut=LineUsed=0;Rescuing=OnLip=false;ShiftHip=PackSwing=0;Tension=0;FallAge=0;Velocity3D=V3::ZeroVector;Arrest=0;}
 if(!OnWall())for(int I=0;I<2;I++){Hands[I].Held=Shoes[I].Held=false;}
 if(P==EPhase::Drop||P==EPhase::Slide){Slips++;StartDrop=Feet;FallSpeed=0;if(!Jumping)Sound(14);
   Velocity3D=OldPhase==EPhase::Climb?(Veyra?FallVector:-Face)*66:Dir*Speed*.87;
   if(P==EPhase::Slide)Velocity3D+=V3(Normal(Feet).X,Normal(Feet).Y,0)*114;
   Velocity3D.Z=-34;FallAge=0;Arrest=0;Tension=0;Speed=0;
   Snag=RopeMate?V3(RopeMate->PeerFeet):Nina;
   Tether=FMath::Clamp(float(V3::Dist(Snag,Feet)+61),160.f,920.f);BeginArrest();}
 if(P==EPhase::Knockout){if(Veyra){Rappel=false;Breathing=false;Shock=1;}Sound(23);Speed=0;}
}
void ASpurWalker::Say(const FString& S,float Sec){Message=S;Toast=Sec;}
int32 ASpurWalker::Weight()const{
 int W=0;
 for(int I:Inventory)if(Loads.IsValidIndex(I)&&(!Veyra||I!=67))W+=Loads[I];
 if(Veyra){
   W=BagOn?4+Bottles*3+(Snacks+1)/2+Dressings+(Inventory.Contains(92)?1:0):0;
   if(Bottle==1||(BagOn&&Bottle==0))W+=2;
   if(BagOn||Hiked||TrainingV)W+=(RockRack+IceRack+3)/4;
 }
 return W;
}
void ASpurWalker::Respawn(){
 if(Veyra)StartTrace=true;
 if(Veyra&&Bottle==3){Bottle=2;BottlePos=Land(Nina);}
 if(Veyra){
    for(int i=Pins.Num()-1;i>=0;--i)CollectPin(i);
    CrownAge=-1;CrownHit=false;if(SlabCloud)SlabCloud->ClearAllMeshSections();if(PowderCloud)PowderCloud->ClearAllMeshSections();
    Pins.Reset();RockMoving=false;Debris=FVeyraScree();BreakMask=0;HurtSide=-1;Gust=KneePain=ArmPain=Shock=Powder=0;
    Rappel=false;
 }
 Feet=Safe=GatePractice?Land(V3(228870,42000,0)):TrainingV&&Home==2?Land(Marks[14]):Land(Stops[Home]);Nina=Land(Feet+V3(-163,174,0));Heat=Breath=Health=Reserve=100;Inside=false;PartnerWait=false;
 Entrapped=ClearSnow=Warn=Brace=0;Digging=Scope=false;Drift->ClearAllMeshSections();
 Heading=Look=0;Pitch=0;Speed=0;Linked=false;Recovery=0;
 if(GatePractice&&AtlasBase>=0){
   Feet=Safe=ChapterEntry(AtlasBase,Look);Heading=Look;Nina=Land(Feet-Forward(Heading)*220);
 }
 LastPrint=Feet;Trail.Reset();Belaying=SecondClimbs=false;
 for(auto& H:Hands)H=FGrip();for(auto& H:Shoes)H=FGrip();
 Change(EPhase::Walk);Say(TEXT("Zurück am letzten Stand"));Landscape();
}
FString ASpurWalker::Slot()const{
 return (QA?TEXT("QA_"):FString())+FString(Veyra?(GatePractice?TEXT("SW_Veyra_Gate17"):TrainingV?TEXT("SW_Veyra_Training16"):TEXT("SW_Veyra16")):Seam?TEXT("SW_Seam15"):Long?TEXT("SW_Abruzzi03"):TEXT("SW_Iceyard03"));
}
UMountainRecord* ASpurWalker::Record()const{
 if(!UGameplayStatics::DoesSaveGameExist(Slot(),0))return nullptr;
 auto* D=Cast<UMountainRecord>(UGameplayStatics::LoadGameFromSlot(Slot(),0));
 if(!D||D->Format!=3||D->Values.Num()!=18)return nullptr;
 if(Veyra&&(D->BreakMask<0||D->BreakMask>3||D->HurtSide<-1||D->HurtSide>1
     ||!FMath::IsFinite(D->KneePain)||!FMath::IsFinite(D->ArmPain)
     ||D->KneePain<0||D->KneePain>1||D->ArmPain<0||D->ArmPain>1))return nullptr;
 for(float X:D->Values)if(!FMath::IsFinite(X))return nullptr;
 if(Veyra){
   if(D->WorldId!=(TrainingV?TEXT("Veyra.Quartz"):TEXT("Veyra.South"))||!FMath::IsFinite(D->Bearing)||D->BagFlags<0||D->BagFlags>63||(D->BagFlags&3)==3)return nullptr;
   for(V3 P:{D->BagLocation,D->WalkerLocation,D->BottleLocation})if(P.ContainsNaN()||P.Size()>900000||P.X<X0||P.X>X0+NX*Cell||P.Y<Y0||P.Y>Y0+NY*Cell)return nullptr;
 }
 auto& A=D->Values;
 if(A[0]<0||A[0]>(Long?4:1)||A[0]!=FMath::FloorToFloat(A[0])||A[6]<0||A[6]>1e7||A[7]<0||A[7]>24||A[13]<0||A[13]>3)return nullptr;
 for(int I:{1,2,3,4,15,16})if(A[I]<0||A[I]>100)return nullptr;
 int Total=0;TSet<int32> Ids;
 for(int Id:D->Inventory){if(Ids.Contains(Id)||!Loads.IsValidIndex(Id))return nullptr;Ids.Add(Id);Total+=Loads[Id];}
 if(Veyra){
    if(!D->Debris.Valid())return nullptr;
    if(D->Notebook.Num()>2048||!FMath::IsFinite(D->SurveyDistance)||D->SurveyDistance<0||D->DroppedMarker.ContainsNaN()||!FMath::IsFinite(D->Damp))return nullptr;
    for(auto& Q:D->Notebook)if(Q.ContainsNaN()||Q.Size2D()>1120000||FMath::Abs(Q.Z)>1.1)return nullptr;
 }
 if(Veyra&&D->Stock.Num()){
   if(D->Stock.Num()!=33||D->Stock[0]>12||D->Stock[1]>8||D->Stock[2]>2)return nullptr;
   for(int32 V:D->Stock)if(V<0||V>24)return nullptr;
 }
 if((!Veyra&&Total>24)||D->Screws.Num()>(Veyra?72:6)||D->Scars.Num()>80)return nullptr;
 for(auto& P:D->Screws)if(P.Position.ContainsNaN()||P.Axis.ContainsNaN()||P.Position.Size()>1120000)return nullptr;
 for(auto P:D->Scars)if(P.ContainsNaN()||P.Size()>1120000)return nullptr;
 return D;
}
void ASpurWalker::Save(bool Read){
 const FString Name=Slot();
 if(Read){
   auto* D=Record();
   if(!D||D->Format!=3||D->Values.Num()!=18){Say(TEXT("Kein gültiger Lagerstand"));return;}
   auto& A=D->Values;
   for(float X:A)if(!FMath::IsFinite(X))return;
   if(!Stops.IsValidIndex(int(A[0])))return;
   if(Seam&&PitDepth!=D->PitDepth)StartSeam(D->PitDepth);
   Cuts=D->Scars;Broken=D->Broken;Stress=0;if(Seam)MakeBridge();
   Home=int(A[0]);Respawn();Pins=D->Screws;Heat=A[1];Reserve=A[2];Breath=A[3];Health=A[4];Snacks=A[5];Age=A[6];Hour=A[7];Clock=A[8];LastLight=-1;NextNet=0;Slips=A[9];DidTurn=A[10]>0;Peak=A[11];Ladder=A[12]>0;Weather=A[13];Hiked=A[14]>0;
   Dressings=FMath::Clamp(D->Dressings,0,2);Drink=A[15];Oxygen=A[16];Breathing=A[17]>0;
   if(Veyra){
     Crossed.Reset();
     Notebook=D->Notebook;SurveyDistance=D->SurveyDistance;
     StartTrace=Notebook.IsEmpty();TraceVisible=false;
     DroppedMarker=D->DroppedMarker;WetBoot=FMath::Clamp(D->Damp,0.f,24.f);
     PlanDay(D->MountainDay);AtlasBase=GatePractice?FMath::Clamp(D->AtlasBase,-1,19):-1;RockMoving=false;RockSpin=0;
     if(D->Stock.Num()==33){
        IceRack=D->Stock[0];RockRack=D->Stock[1];Bottles=D->Stock[2];
        Depot=D->Stock;Depot.RemoveAt(0,3);
        for(auto& Key:D->Witnessed)Crossed.Add(Key);
        RestoreNotes();
        Fragile=Crossed.Contains(TEXT("lid-failed"));
        if(CrownSpent){CrownSpent=false;RebuildCrown();}
        if(Crossed.Contains(TEXT("slab-settled"))&&!D->SlabOrigin.ContainsNaN()&&DistanceXY(D->SlabOrigin,Marks[16])<16500){
           SlabOrigin=D->SlabOrigin;CrownSpent=true;RebuildCrown();
        }
        BreakMask=D->BreakMask&3;HurtSide=FMath::Clamp(D->HurtSide,-1,1);
        SummitBook=D->SummitBook;KneePain=D->KneePain;ArmPain=D->ArmPain;Dressings=FMath::Clamp(D->Dressings,0,3);
     }
     IcefallReset(D->IcefallTime);Debris=D->Debris;
     if(D->RockReleased&&!D->RockPoint.ContainsNaN()&&!D->RockSpeed.ContainsNaN()){
       Stone=D->RockPoint;RollSpeed=D->RockSpeed;RockSpin=1;RockMoving=!RollSpeed.IsNearlyZero();
     }
     Feet=D->WalkerLocation;Feet.Z=FloorAt(Feet);Safe=Feet;Look=Heading=D->Bearing;
     BagPos=D->BagLocation;BottlePos=D->BottleLocation;
     BagOn=D->BagFlags&1;BagOpen=D->BagFlags&2;Axes[0]=D->BagFlags&4;Axes[1]=D->BagFlags&8;
     Bottle=(D->BagFlags>>4)&3;BagBlend=BagOpen?1:0;
     Nina=Land(Feet+Forward(Look+145)*166);if(Bottle==3){Nina=BottlePos;Linked=true;PartnerWait=true;}
     Survey();Landscape();
   }
   Way=D->Outward;Back=D->Homeward;Inventory=D->Inventory;Dress();Panel=0;Say(TEXT("Lagerstand geladen"));return;
 }
 auto* D=NewObject<UMountainRecord>();
 D->Values={float(Home),Heat,Reserve,Breath,Health,float(Snacks),Age,Hour,Clock,float(Slips),float(DidTurn),float(Peak),float(Ladder),float(Weather),float(Hiked)};
 if(Veyra){
   D->WorldId=TrainingV?TEXT("Veyra.Quartz"):TEXT("Veyra.South");
   D->Stock={IceRack,RockRack,Bottles};D->Stock.Append(Depot);
   D->Notebook=Notebook;D->SurveyDistance=SurveyDistance;D->DroppedMarker=DroppedMarker;D->Damp=WetBoot;
   D->MountainDay=MountainDay;D->AtlasBase=AtlasBase;D->Witnessed=Crossed.Array();D->SlabOrigin=SlabOrigin;D->HurtSide=HurtSide;D->BreakMask=BreakMask;D->KneePain=KneePain;D->ArmPain=ArmPain;D->SummitBook=SummitBook;
   D->IcefallTime=IcefallTime;D->Debris=Debris;D->RockReleased=RockMoving||RockSpin>0;D->RockPoint=Stone;D->RockSpeed=RollSpeed;
   D->BagLocation=BagPos;D->BottleLocation=Bottle==3?Nina:BottlePos;
   D->WalkerLocation=Inside?Stops[Home]:Feet;D->Bearing=Look;
   D->BagFlags=int(BagOn)+2*BagOpen+4*Axes[0]+8*Axes[1]+16*Bottle;
 }
 D->Screws=Pins;D->Scars=Cuts;D->Broken=Broken;D->PitDepth=PitDepth;
 D->Outward=Way;D->Homeward=Back;D->Inventory=Inventory;
 D->Values.Append({Drink,Oxygen,float(Breathing)});D->Dressings=Dressings;
 bool Ok=UGameplayStatics::SaveGameToSlot(D,Name,0);
 auto* Check=Cast<UMountainRecord>(UGameplayStatics::LoadGameFromSlot(Name,0));
 Say(Ok&&Check&&Check->Values==D->Values&&Check->Dressings==Dressings&&Check->Inventory==Inventory?TEXT("Expedition gespeichert und geprüft"):TEXT("Speichern fehlgeschlagen"));
}
float ASpurWalker::FloorAt(V3 P)const{
 if(Veyra&&RailFloor(P)>Z(P))return RailFloor(P);
 if(Veyra&&!Fragile&&FMath::Abs(P.X-87600)<210&&FMath::Abs(P.Y-85000)<350)return FMath::Max(Z(P),Deck(P));
 if(Seam&&!Broken&&P.X>=1640&&P.X<=2360&&FMath::Abs(P.Y)<8*(23+2*FMath::Sin(P.X*.018)+.9*FMath::Cos(P.X*.043)))return 0;
 if(Long&&Ladder&&P.X>39079&&P.X<40778&&FMath::Abs(P.Y+8180+(P.X-39379)*.4377)<58){
   float T=Sat(FMath::Min(P.X-39079.,40778.-P.X)/300.);
   return FMath::Lerp(Z(P),FMath::Max(BridgeZ+2,Z(P)),T);
 }
 return Z(P);
}
bool ASpurWalker::TraceIce(V3 Origin,double Height,V3& Point)const{
 for(int I=-45;I<=162;I+=3){
   auto Q=Origin+Face*I;
   if(Z(Q)>=Height){
     if(I==-45)return false;
     V3 A=Q-Face*3;double H=Z(A);double D=Z(Q)-H;
     Point=A+Face*(3*Sat((Height-H)/FMath::Max(.001,D)));Point.Z=Height;return true;
   }
 }
 return false;
}
void ASpurWalker::HighCamp(){
 SetTour(true,4);Hour=3.92;Light=true;Survey();Interact();
 Say(TEXT("Lager IV   /   Vor dem Aufbruch     ·     L   Stirnlampe     F   hinaus"),7);
}
void ASpurWalker::Interact(){
 Survey();
 if(Inside){Inside=false;Feet=Safe=Land(Stops[Home]-V3(102,0,0));Look=Heading=DidTurn?180.f:0.f;Pitch=1;LastPrint=Feet;Say(TEXT("Zelt verlassen"));Sound(7);return;}
 if(NearDist<390&&Phase==EPhase::Walk&&(!Long||Near<5)){
   Inside=true;Home=Near;Speed=0;
   Feet=Land(Stops[Home]+(Home==0?V3(-400,-300,0):V3(165,-418,0)))+V3(72,0,0);
   LastPrint=Feet;Change(EPhase::Walk);Look=180;Pitch=-19;
   if(!Long&&Near==1)DidTurn=true;
   Sound(7);Say(TEXT("Lager    /    E   Tagebuch speichern     ·     F   hinaus"),5);return;
 }
 if(Long&&!Veyra&&DistanceXY(Feet,V3(39900,-8420,0))<1050&&!Ladder){Ladder=true;if(!FParse::Param(FCommandLine::Get(),TEXT("K2AllRoutes")))Dress();Say(TEXT("Leiter liegt über der Spalte"));return;}
 if(Veyra&&Phase==EPhase::Hang){Reconnect();return;}
 if(Veyra&&OnWall()){
   if(Phase==EPhase::Ready){Feet=Safe;Change(EPhase::Walk);}
   else Say(TEXT("S   absteigen   ·   K   sichern"));return;
 }
 if(OnWall()){if(Feet.Z-FloorAt(Feet)<55){Feet.Z=FloorAt(Feet);Change(EPhase::Walk);}else Say(TEXT("S   absteigen oder G   stabilisieren"));return;}
 if(Phase!=EPhase::Walk)return;
 if(Veyra){EnterFace();return;}
 Face=Forward(Heading);
 if(FloorAt(Feet+Face*103)<Feet.Z-70||FloorAt(Feet+Face*46)<Feet.Z-44){
   V3 Old=Feet;V3 Out=Face;Face=-Face;
   for(int I=5;I<170;I+=5){
    V3 Q=Old+Out*I;
    if(FloorAt(Q)<Old.Z-42){
     Safe=Old;Feet=Q;Feet.Z=Old.Z-54;Heading=Face.Rotation().Yaw;Look=Heading;Change(EPhase::Climb);
     for(int K=0;K<2;K++){Hands[K].Held=true;Hands[K].Contact=Old+Up(45)+Forward(Heading+90)*(K?21:-21);}
     Say(TEXT("Abstieg    /    S und abwechselnd greifen"));return;
    }
   }
 }
 V3 Best=Feet;
 for(int I=0;I<=158;I+=4){
   V3 A=Land(Feet+Face*I);
   if(Z(A+Face*48)-A.Z>41){
     Safe=Feet;Feet=Land(Feet+Face*FMath::Max(0,I-14));Change(EPhase::Ready);Speed=0;
     Say(TEXT("Geräte setzen   /   linke und rechte Maustaste"),3);return;
   }
   Best=A;
 }
 Say(TEXT("Blick zur Stufe richten und näher herantreten"),2);
}
void ASpurWalker::Grip(int I,bool Foot){
 if(!OnWall()||Bore>0||Drill)return;
 auto& H=Foot?Shoes[I]:Hands[I]; if(H.Timer>0)return;
 V3 S=Forward(Heading+90);
 if(SurfaceClimb){
    if(H.Held&&H.Used>6&&!(Foot?Shoes[1-I]:Hands[1-I]).Held&&H.Used<108){
       Say(TEXT("Erst die andere Seite belasten"),.85);return;
    }
    const double Aim=FMath::FindDeltaAngleDegrees(Heading,Look);
    if(FMath::Abs(Aim)>56||Pitch>49||H.Endurance<6){
       Say(TEXT("Frontal ansetzen und kurz entlasten"),1);Sound(2);return;
    }
    double L=Foot?(Down?-29:32):FMath::Clamp((Down?99.:153.)-ArmPain*21+.43*Pitch+Stroke[I]*18,83.,175.);
    V3 A=AlongFace(WallBase,L<0?-Face:Face,FMath::Abs(L));
    V3 B=S*((I?1:-1)*(Foot?15:24)+FMath::Clamp(Aim*.42+FootBias*(Foot?19.:28.),-34.,34.));
    // Follow the cross slope of the same contour. Keep the tip on the wall.
    V3 P=Land(A+B);
    if(FMath::Abs(P.Z-A.Z)>13){
       V3 Q;
       if(TraceIce(A+B,A.Z,Q)&&DistanceXY(Q,A)<69)P=Q;
       else P=AlongFace(A,B.GetSafeNormal(),B.Size());
    }
    if(!Foot&&L>0&&P.Z-WallBase.Z<L*.87){
       V3 Point;
       if(TraceIce(A+B,WallBase.Z+L*.95,Point)&&DistanceXY(Point,WallBase)<77)P=Point;
    }
    // The support arm must actually reach the contact on low-angled
    // shoulders. Roll the grip down the slope until within the reach cone.
    if(!Foot&&Veyra){
       const V3 ShoulderJoint=Feet-Face*7+Up(135)+S*((I?18:-18)+ShiftHip);
       if(V3::DistSquared(P,ShoulderJoint)>98.*98.){
          V3 C=P;
          double Best=V3::DistSquared(P,ShoulderJoint);
          for(int j=-4;j<=4;j++){
             V3 Q=AlongFace(WallBase,Face,FMath::Max(30.,L+j*9.));
             Q=AlongFace(Q,B.GetSafeNormal(),B.Size()*.78);
             const double r=V3::DistSquared(Q,ShoulderJoint);
             if(r<Best){Best=r;C=Q;}
          }
          P=C;
       }
    }
    if(Foot){
       AnkleStart[I]=H.Held?H.Contact:Feet+Face*21+S*(I?16:-16)+Up(4);
       StepBlend[I]=.245f;
    }
    H.Contact=P;H.Held=true;H.Axis=Normal(P);H.Used=0;
    H.Crust=IceType(P);H.Timer=Foot?.14+.13*LegHurt(I):.19;
    H.Endurance=FMath::Min(100.f,H.Endurance+(Foot?4:6));
    if(!Foot){
       Chip(P);Change(EPhase::Climb);HitIce=true;Impact=.12;
       Sound(H.Crust==3?26:27,.79);
    }else Sound(H.Crust==3?26:25,.45);
    return;
 }
 float Reach=Foot?31:Down?99:156;
 V3 A=Feet+S*((I?1:-1)*(Foot?17:25)+FMath::Clamp(FMath::FindDeltaAngleDegrees(Heading,Look),-38.f,38.f)*.75+FootBias*17);
 V3 P;bool Good=TraceIce(A,A.Z+Reach,P);
 if((!Good||V3::Dist2D(A,P)>122)&&!Foot){
   Good=false;
   for(int Ht=Down?107:146;Ht>=64&&!Good;Ht-=8)Good=TraceIce(A,A.Z+Ht,P)&&V3::Dist2D(A,P)<138;
 }
 H.Timer=.19;
 if(!Good||V3::Dist2D(A,P)>148||FMath::Abs(FMath::FindDeltaAngleDegrees(Heading,Look))>65||Pitch>48||H.Endurance<7){
   Sound(2);Say(Foot?TEXT("Tritt zu weit"):TEXT("Gerät prallt ab · Griff tiefer ansetzen"),1.4);return;
 }
 H.Crust=IceType(P);H.Axis=Normal(P);
 if(H.Crust==1&&!Foot){
    int Hits=0;for(auto& C:Cuts)if(V3::Dist(P,C)<14)Hits++;
    if(Hits==1){H.Held=false;H.Timer=.24;Impact=.35;Chip(P);Sound(2);Say(TEXT("Schale bricht   /   Mulde freigelegt"),1.15);return;}
 }
 if(!Foot&&Phase==EPhase::Ready&&(Seam||Veyra)){
    V3 Root;
    if(TraceIce(Feet,Feet.Z+18,Root)){
       Feet.X=Root.X-Face.X*29;Feet.Y=Root.Y-Face.Y*29;
    }
 }
 if(!Foot)Chip(P);
 H.Held=true;H.Contact=P;H.Endurance=FMath::Min(100.f,H.Endurance+(Foot?4:6));
 Sound(Foot?3:H.Crust==3?12:H.Crust==2?0:1,.72);
 if(!Foot){Change(EPhase::Climb);HitIce=true;}
}
void ASpurWalker::Treat(){
 if(!Inventory.Contains(93)){Say(TEXT("G94   /   Erste-Hilfe-Tasche fehlt"));return;}
 if(Dressings<=0){Say(TEXT("Tasche aufgebraucht"));return;}
 if(Phase!=EPhase::Walk||Speed>14||Entrapped>0){Say(TEXT("Dafür erst sicher stehen bleiben"));return;}
 if(BreakMask&&Health>=99.99&&KneePain<=.39f&&ArmPain<=0){Say(TEXT("Fuß geschient    /    im Lager ausruhen"));return;}
 if(Health>=99.99&&KneePain<=(BreakMask?.39f:0.f)&&ArmPain<=0){Say(TEXT("Keine Verletzung"));return;}
 Dressings--;if(Veyra){KneePain=BreakMask?.39f:0.f;ArmPain=0;}Health=FMath::Min(100.f,Health+32);
 Say(FString::Printf(TEXT("Versorgt   /   Vitalität %.0f   /   Vorrat %d"),Health,Dressings));Sound(8);
}
void ASpurWalker::Help(){
 Brace=2.5;
 if(RopeMate)ServerAssist();
 if(Phase==EPhase::Slide||Phase==EPhase::Drop||Phase==EPhase::Hang){
   if(Phase==EPhase::Hang){
    if(Seam||Veyra||LastClip()>=0){if(!Rescuing){Rescuing=true;HaulStart=Feet;Haul=0;Say(TEXT("Bergung    /    Zug am Gurt"));}return;}
    Feet=Safe;Change(EPhase::Walk);Reserve=FMath::Max(10.f,Reserve-12);Say(TEXT("Sturz gehalten"));Sound(4);return;
   }
   Arrest=1.12;Say(TEXT("Bremsen   /   Bodenkontakt suchen"),1);return;
 }
 if(Veyra&&Phase==EPhase::Walk&&LastClip()>=0&&!Linked&&!RopeMate&&!TooSteep(Feet)){
    for(auto& Pin:Pins)Pin.Clipped=false;
    LineUsed=0;Sound(30);Say(TEXT("Seil abgezogen   /   Anker bleiben an der Wand"));return;
 }
 if(Linked&&PartnerWait&&(Seam||Veyra)&&!Trail.IsEmpty()&&Phase==EPhase::Walk){
   Belaying=true;PartnerWait=false;Sound(4);Say(TEXT("Du sicherst   /   Nina steigt nach"));return;
 }
 if(Linked&&PartnerWait){PartnerWait=false;Say(TEXT("Nina steigt nach"));return;}
 if(OnWall()){for(auto& H:Hands)H.Endurance=FMath::Min(100.f,H.Endurance+14);Speed=0;Say(TEXT("Last auf die Schuhe verteilt"),1);}
}
void ASpurWalker::Step(float Dt){
 if(Veyra){VeyraStep(Dt);WeatherLife(Dt);}
 ShardAge+=Dt;
 if(Seam)SeamPhysics(Dt);
 if(Belaying&&Linked&&Phase==EPhase::Walk){FollowLead(Dt);Speed=0;return;}
 if(OnWall()){TickDrill(Dt);ContactForces(Dt);}
 Impact=FMath::Max(0.f,Impact-Dt*2.36f);
 PhaseTime+=Dt;
 for(auto& H:Shoes){
   H.Timer-=Dt;
   if(!OnWall())H.Endurance=FMath::Min(100.f,H.Endurance+Dt*(Speed<10?12:5));
 }
 for(auto& H:Hands){H.Timer-=Dt;H.Endurance=FMath::Clamp(H.Endurance+Dt*(H.Held?-(Speed>0?3.5f:1.4f):10.f),0.f,100.f);if(H.Endurance<=0)H.Held=false;}
 float Alt=Sat(Feet.Z/346100);
 float Load=Weight();
 Reserve=FMath::Clamp(Reserve+Dt*(Inside?11:OnWall()?-1.1f:Running&&Speed>20?(Veyra&&!SprintV?-2.6f:-7.f):Speed>50?1.6f:7.f),0.f,100.f);
 if(Veyra&&Oxygen<=0&&Bottles>0){
   if(--Bottles>0){Oxygen=100;Say(TEXT("Reserveflasche geöffnet"));}
   else{Inventory.Remove(75);Breathing=false;Say(TEXT("Letzte Flasche leer"));}
 }
 if(Breathing&&Inventory.Contains(75)&&Oxygen>0&&(!Veyra||BagOn))Oxygen=FMath::Max(0.f,Oxygen-Dt*.19f);else Breathing=false;
 Breath=FMath::Clamp(Breath+Dt*((Breathing?1.3f:0)+(Inside?9.f:Speed>316?-.4f-Alt*3:Speed>50?.4f-.56f*Alt:3.f)),0.f,100.f);
 float Clothing=Inventory.Contains(19)?.49f:Inventory.Contains(17)?.72f:1.27f;
 if(Inventory.Contains(23))Clothing*=.9;
 Heat=FMath::Clamp(Heat+Dt*(Inside?4.f:.02f-Clothing*(.0011f*Wind+.017f*Alt+(Storm>.8?.06f:0))),0.f,100.f);
 if(Phase==EPhase::Finish||Phase==EPhase::Knockout||Inside){Speed=0;return;}
 if(Entrapped>0){Speed=0;return;}
 if(Heat<2||Breath<1)Health-=Dt*.65;
 if(Health<=0){Change(EPhase::Knockout);return;}
 if(Phase==EPhase::Crest){
   float T=Sat(PhaseTime/.79f);Feet=FMath::Lerp(From,To,double(T*T*(3-2*T)))+Up(17*FMath::Sin(PI*T));
   if(T>=1){Feet=Safe=To;Change(EPhase::Walk);Sound(0);}return;
 }
 if(Phase==EPhase::Drop||Phase==EPhase::Slide||Phase==EPhase::Hang){FallMotion(Dt);return;}
 V3 Earlier=Feet;
 V3 FriendPosition=RopeMate?V3(RopeMate->PeerFeet):Nina;
 if(OnWall()){
   ClimbFeet(Dt);
   if(Bore>0){Speed=0;return;}
   float U=Wish.X,Side=Wish.Y;
   if((Seam||Veyra)&&U>0&&!Shoes[0].Held&&!Shoes[1].Held&&Feet.Z>FloorAt(Feet)+32){
      if(Toast<=0)Say(TEXT("Stütze fehlt    /    Alt + Klick   Fuß setzen"),1);U=0;
   }V3 S=Forward(Heading+90);
   if(Phase==EPhase::Ready&&U<0){if(Veyra)Feet=Safe;Change(EPhase::Walk);return;}
   if(Phase==EPhase::Ready)return;
   if(!Hands[0].Held&&!Hands[1].Held){
     // A broken crust unloads the tool first. Let the feet carry the stance
     // briefly while the player reaches again, without gaining any height.
     float Support=0;
     for(auto& Foot:Shoes)if(Foot.Held&&Foot.Endurance>2)Support+=.42f*Sat(Foot.Endurance/24.f);
     GripTime+=Dt;Speed=0;
     if(GripTime>Support+.15f){Change(EPhase::Slide);return;}
     Reserve=FMath::Max(0.f,Reserve-Dt*14);
     return;
   }
   GripTime=0;
   if(SurfaceClimb){AdvanceFace(Dt);}else{
   if((Seam||Veyra)&&U>0&&Feet.Z-FloorAt(Feet)>18){
      float Support=0;
      for(auto& B:Shoes)if(B.Held)Support=FMath::Max(Support,Sat((B.Contact.Z-Feet.Z+28)/23.));
      U*=Support;
   }
   V3 Next=Feet+Up(U*Dt*89)+S*(Side*Dt*67);
   V3 P;
   if(TraceIce(Next,Next.Z+18,P)){
     Next.X=P.X-Face.X*29;Next.Y=P.Y-Face.Y*29;
   }else if(U<0){
     Next-=Face*Dt*56;
   }
   bool Active=false;
   for(auto& H:Hands)if(H.Held&&H.Timer<=.075){
     double Dz=H.Contact.Z-Next.Z;
     if((U>0?Dz>=79:Dz<174)&&V3::Dist2D(H.Contact,Next)<153)Active=true;
   }
   if(Active&&(U!=0||Side!=0)){
     Feet=Next;
     for(auto& H:Hands)if(H.Held&&(H.Contact.Z-Feet.Z<75||H.Contact.Z-Feet.Z>183||V3::Dist2D(H.Contact,Feet)>164))H.Held=false;
     for(int I=0;I<2;I++)if(Shoes[I].Held&&FMath::Abs(Shoes[I].Contact.Z-Feet.Z)>46)Shoes[I].Held=false;
     if(U<0&&Feet.Z<=FloorAt(Feet)+20){
       Feet.Z=FloorAt(Feet);
       if(Normal(Feet).Z>.64||Z(Feet-Face*44)>Feet.Z-40)Change(EPhase::Walk);
     }
   }
   }
 }else{
   float L=Wish.Size();
   float Target=(Running&&Reserve>3&&Breath>4?555:297)*FMath::Clamp(1.03f-.009f*Load-.16f*Alt,.51f,1.f);
   if(Veyra)Target=VProfile[Careful?1:Running&&Reserve>3&&Breath>4?(SprintV?3:2):0]*FMath::Clamp(1.f-.006f*Load-.12f*Alt,.55f,1.f)*FMath::Clamp(L,.18f,1.f);
   if(Veyra){
      if(BreakMask)Target=FMath::Min(Target,192.f);
      Target*=FMath::Max(.37f,1.f-.009f*Powder-.38f*KneePain);
      if(WetBoot>0)Target*=1.f-.22*River(Feet);
      if(OnRail())Target=FMath::Min(Target,Running?213.f:132.f);
   }
   V3 Intent=Forward(Look)*Wish.X+Forward(Look+90)*Wish.Y;
   if(L>0){
     V3 Wanted=Intent.GetSafeNormal();
     Dir=Veyra&&Slick(Feet)&&Speed>30?FMath::Lerp(Dir,Wanted,double(Dt*3.4)).GetSafeNormal():Wanted;
     Heading=FMath::FixedTurn(Heading,Dir.Rotation().Yaw,Dt*470);
   }
   Speed=FMath::FInterpConstantTo(Speed,L>0?Target:0,Dt,Veyra&&Slick(Feet)?(Careful?820:Brace>0?1370:218):1450);
   V3 Q=Feet+Dir*Speed*Dt;
   if(Veyra&&Gust>0&&Speed>0&&!Careful&&Brace<=0){
     Q+=(OnRail()?V3(1,0,0):V3(0,1,0))*Dt*(OnRail()?34.:Running?98.:53.)*Sat(Gust)*FMath::Sin(Gust*2.5);
     Reserve=FMath::Max(0.f,Reserve-Dt*(Running?4:1));
   }
   Q.X=FMath::Clamp(Q.X,double(X0+200),double(X0+NX*Cell-200));Q.Y=FMath::Clamp(Q.Y,double(Y0+200),double(Y0+NY*Cell-200));
   if(NearDist<4000)PushCamp(Q,24);
   float Rise=FloorAt(Q)-Feet.Z;
   if(Speed>0){
    float Uphill=(FloorAt(Feet+Dir*46)-Feet.Z)/46.f;
    bool Limit=Veyra&&(Uphill>SlopeLimit(Q)||(Rise>.001&&TooSteep(Q+Dir*12)));
    if(Veyra&&((!Fragile&&Deck(Q)>Z(Q))||RailFloor(Q)>Z(Q)))Limit=false;
    if(Limit||Uphill>1.01||(Rise>FMath::Max(3.f,Speed*Dt*1.12f)&&Rise>24)){
      Speed=0;if(Toast<=0)Say(TEXT("Steilstufe   /   F   Kletterstellung"),1);
    }else if((Uphill<-1.1||(Veyra&&Uphill<-SlopeLimit(Q)))&&!Running){
      Speed=0;if(Toast<=0)Say(TEXT("Kante   /   F   abklettern"),1);
    }else if(Uphill<-1.1||Rise<-45||(Veyra&&Uphill<-SlopeLimit(Q))){
      Feet=Q+Dir*24;Feet.Z=Earlier.Z;Change(EPhase::Drop);
      if(Veyra)Grace=.07;
    }
    else {Q.Z=FloorAt(Q);Feet=Q;}
   }
   if(Normal(Feet).Z>.78&&Phase==EPhase::Walk&&FMath::Abs(FloorAt(Feet)-Z(Feet))<2)Safe=Feet;
 }
 if(Linked&&(Seam||Veyra)&&(OnWall()||!Trail.IsEmpty())&&(Trail.IsEmpty()||V3::Dist(Trail.Last(),Feet)>20)){
   if(Trail.IsEmpty()){Trail.Add(Safe);PartnerWait=true;}
   if(Trail.Num()<240)Trail.Add(Feet);
 }
 bool Tight=false;
 if(HasRope()&&(LastClip()>=0||Seam)){
   TArray<V3> Nodes;RopeNodes(Nodes);
   float Used=0;
   for(int i=1;i<Nodes.Num();i++)Used+=V3::Dist(Nodes[i-1],Nodes[i]);
   Tight=!Veyra&&Used>(Seam?1680:2300)&&Used>LineUsed+.01f&&LineUsed>0;
   if(!Tight)LineUsed=Used;
 }else if(HasRope())Tight=V3::Dist(FriendPosition,Feet)>920&&V3::Dist(FriendPosition,Feet)>V3::Dist(FriendPosition,Earlier);
 if(Tight){
   Feet=Earlier;Speed=0;if(Toast<=0)Say(TEXT("Seil straff    /    G   nachholen"),1);
 }
 if(Linked&&!PartnerWait){
   if(Seam&&!Broken&&Feet.X>1540&&Feet.X<2450&&FMath::Abs(Feet.Y)<205){PartnerWait=true;Nina=V3(1390,73,0);}
 }
 if(Linked&&!PartnerWait&&(Seam||Veyra)&&!Trail.IsEmpty())FollowLead(Dt);
 else if(Linked&&!PartnerWait){
   V3 Delta=Feet-Nina;
   if(Delta.Size()>247)Nina+=Delta.GetSafeNormal()*FMath::Min(Delta.Size()-246,Dt*546.);
   if(NearDist<4000)PushCamp(Nina,20);
   Nina.Z=FMath::FInterpTo(Nina.Z,double(FloorAt(Nina)),double(Dt),12.);
 }
 if(OnWall())Speed=V3::Dist(Feet,Earlier)/Dt;
  float Run=Sat((Speed-284)/160);
 Stride+=Dt*(OnWall()?.84f:Speed>12?Speed/(150.f+80*Run):0.f);
 if(Phase==EPhase::Walk){
    float Grade=FMath::Clamp(float((Feet.Z-Earlier.Z)/FMath::Max(1.,DistanceXY(Feet,Earlier))),-.98f,.98f);
    Lean=FMath::FInterpTo(Lean,Grade,Dt,8.f);
 }
 if((Feet-Stops[0]).Size2D()>5600)Hiked=true;
 if(Seam&&Feet.X>1500&&Feet.X<2500){
   auto& Line=DidTurn?Back:Way;Line=FMath::Abs(Feet.Y)>1400?TEXT("Moräne"):TEXT("Schneebrücke");
 }
 if(!Long&&Feet.X>8000&&Feet.X<12100){
   auto& Side=DidTurn?Back:Way;Side=Feet.Y<0?TEXT("Eis"):TEXT("Fels");
 }
 if(!Long&&!DidTurn&&Near==1&&NearDist<360){DidTurn=true;Say(TEXT("Hochzelt erreicht   /   F   eintreten oder frei zurückkehren"),6);}
 if(Long&&!DidTurn&&DistanceXY(Feet,Stops.Last())<370&&(!Veyra||(Phase==EPhase::Walk&&Feet.Z>=336575))){DidTurn=true;Peak=5;Say(Veyra?TEXT("VEYRA    /    7.486 m     ·     Zurück zum See"):TEXT("K2   ·   8.611 m     /     Der Rückweg beginnt"),8);Sound(15);}
 if(Hiked&&DistanceXY(Feet,Stops[0])<300&&Phase==EPhase::Walk){Change(EPhase::Finish);Sound(15);}
}
void ASpurWalker::Survey(){
 NearDist=1.e8;
 for(int K=0;K<Stops.Num();K++){
   float D=DistanceXY(Feet,Stops[K]);if(D<NearDist){NearDist=D;Near=K;}
 }
 if(NearDist<385){Peak=FMath::Max(Near,Peak);if(Long&&Near<5)Home=Near;}
 if(Veyra){VeyraSurvey();return;}
 if(!Long){
   if(Seam){Place=Feet.X<1090?TEXT("Einstieg"):Feet.X<2680?TEXT("Spaltenfeld"):Feet.X<4120?TEXT("Eisfuß"):Feet.X<5280?TEXT("Die blaue Naht"):TEXT("Oberer Stand");return;}
   Place=Feet.X<1500?TEXT("Basislager"):Feet.X<7300?TEXT("Moräne"):Feet.X>13200?TEXT("Hochzelt"):Feet.Y<0?TEXT("Blauer Knick"):TEXT("Felsnase");
   return;
 }
 float Best=1e10;int Number=0;
 for(int I=0;I<Passes.Num();I++){
   auto& S=Passes[I];if(Feet.X<S.Points[0].X-30000||Feet.X>S.Points.Last().X+30000)continue;
   for(int J=1;J<S.Points.Num();J++){
     double D=FMath::PointDistToSegmentSquared(Feet,S.Points[J-1],S.Points[J]);
     if(D<Best){Best=D;Number=I;}
   }
 }
 auto& P=Passes[Number];
 if(Code!=P.Code){
   Code=P.Code;Place=P.Label;
   if(Code.Contains(TEXT("-A"))||Code.Contains(TEXT("-B"))){
    auto& History=DidTurn?Back:Way;FString Mark=Code.Mid(1,1)+Code.Mid(3,1);if(!History.Contains(Mark))History+=Mark+TEXT(" ");
   }
   FString Key=Code+(DidTurn?TEXT("down"):TEXT("up"));
   if(!Crossed.Contains(Key)){
     Crossed.Add(Key);
     TArray<int> Choices;
     for(int I=0;I<EventCodes.Num();I++)if(EventCodes[I]==Code)Choices.Add(I);
     if(!Choices.IsEmpty()){int K=Choices[(DidTurn?1:0)%Choices.Num()];Story=Events[K];Say(Story,6);Sound(10);}
     if(Warn<=0&&Entrapped<=0&&(P.Kind==TEXT("Lokale Gefahr")||P.Kind==TEXT("Spaltenrand"))){
       Warn=8;ReleaseSite=Feet+Forward(Heading)*1100;Sound(9);Say(TEXT("Schneebruch voraus    /    zurück oder mit G abstützen"),5);
     }
   }
 }
}
void ASpurWalker::HintText(){
 Hint.Empty();
 if(Veyra&&BreakMask&&Phase==EPhase::Walk&&!Inside&&!Belaying){
   if(NearDist<390&&Near<5){Hint=TEXT("F   Zelt betreten     Z   ausruhen und Fuß erholen");return;}
   if(KneePain>.4&&Dressings>0){Hint=TEXT("K   Verletzung versorgen     M   Rückweg zum Lager");return;}
 }
 if(Veyra&&!Inside&&Phase==EPhase::Walk&&!Belaying&&!PartnerWait){
   if(!BagOn&&NearBag()){
     Hint=BagOpen?TEXT("E   Flasche     I   schließen     X   ablegen"):TEXT("I   packen     U   schultern");return;
   }
   if(LocalMark==1&&DistanceXY(Feet,Marks[1])<1230){Hint=TEXT("Leertaste    springen     ·     C halten    vorsichtig gehen");return;}
   if(LocalMark==8&&DistanceXY(Feet,Marks[8])<1100){Hint=TEXT("F   in die Wand    ·    Geräte werden gezogen");return;}
 }
 if((Veyra||Seam)&&Belaying){Hint=TEXT("Du sicherst    /    Nina holt die Schrauben ein");return;}
 if(Rescuing){Hint=TEXT("Bergung   /   zurück über die Kante");return;}
 if(Phase==EPhase::Hang){Hint=Veyra&&LastClip()>=0?TEXT("F   wieder greifen     WASD   pendeln     C   abseilen     G   bergen"):TEXT("G   Bergung einleiten");return;}
 if(Veyra&&OnWall()){
   if(Drill){Hint=Bore>0?TEXT("Mausrad ↑   setzen     ↓   lösen     K   abbrechen"):TEXT("F   Seil einhängen     X   entnehmen");return;}
   if(!Observe&&Z(Feet+Face*135)-Feet.Z<123&&Phase==EPhase::Climb){Hint=TEXT("Leertaste   über die Kante    Q halten   Überblick");return;}
   Hint=Observe?TEXT("Q loslassen    /    zurück zum Griff"):TEXT("A/D   queren    Alt + Klick   Tritt    K   sichern    Q halten   Überblick");return;
 }
 if(CanHelp()){Hint=TEXT("E   Gestürzter Seilpartner    /    Verband abgeben");return;}
 if(Veyra&&DidTurn&&Near==5&&NearDist<460&&!SummitBook){Hint=TEXT("E   Gipfelbuch signieren und Fahne setzen");return;}
 if(Veyra&&Phase==EPhase::Walk&&LastClip()>=0&&!Linked){Hint=TEXT("G   Seil abziehen   ·   Anker bleiben zurück");return;}
 if(OnWall()&&Drill){int n=ReachPin();Hint=n>=0&&!Pins[n].Clipped?TEXT("F    Seil einhängen      X    entnehmen"):TEXT("F halten   Schraube setzen     Tab   zurück     X   entnehmen");return;}
 if(Seam&&Phase==EPhase::Walk&&!Inside&&Feet.X>450&&Feet.X<1530){
   Hint=Broken?TEXT("Brücke offen   /   am Spaltenende vorbei"):TEXT("R    Seil     ·     Y    Fangweg     ·     F9    Tiefe");return;
 }
 if(Inside){Hint=Long?TEXT("E  sichern     Z  schlafen     F  hinaus"):TEXT("E  Tagebuch speichern       F  hinaus");return;}
 if(Phase==EPhase::Hang||Phase==EPhase::Slide||Phase==EPhase::Drop){Hint=TEXT("G    Halt suchen");return;}
 if(Invitation){Hint=TEXT("R    Seilanfrage annehmen");return;}
 if(OnWall()){
   Hint=TEXT("LMT / RMT    Gerät setzen      Alt + Klick    Fuß      S    abwärts");
   if(Z(Feet+Face*135)-Feet.Z<123&&Phase==EPhase::Climb)Hint=TEXT("LEERTASTE    über die Kante");
   return;
 }
 if((Seam||Veyra)&&Linked&&PartnerWait&&!Trail.IsEmpty()&&Phase==EPhase::Walk){Hint=TEXT("G   Stand übernehmen und Nina nachholen");return;}
 if(NearDist<390&&(!Long||Near!=5))Hint=TEXT("F    Zelt betreten");
 if(Long&&!Veyra&&!Ladder&&DistanceXY(Feet,V3(39900,-8420,0))<1050)Hint=TEXT("F    Leiter auslegen");
 if(FMath::Abs(Z(Feet+Forward(Heading)*98)-Feet.Z)>93)Hint=TEXT("F    Kletterstellung");
}
