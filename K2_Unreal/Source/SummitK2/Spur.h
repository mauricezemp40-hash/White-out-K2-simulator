#pragma once
#include "CoreMinimal.h"
#include "GameFramework/Character.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "GameFramework/GameModeBase.h"
#include "GameFramework/HUD.h"
#include "GameFramework/SaveGame.h"
#include "ProceduralMeshComponent.h"
#include "Spur.generated.h"

class USpotLightComponent;
class UPointLightComponent;
class ADirectionalLight;
class AExponentialHeightFog;
class USoundWave;
using V3=FVector;
using PM=UProceduralMeshComponent;

UCLASS()
class UAlpineMotion : public UCharacterMovementComponent
{
 GENERATED_BODY()
public:
 UAlpineMotion();
 virtual void PhysCustom(float dt,int32 iterations) override {}
};

USTRUCT()
struct FIcePoint {
 GENERATED_BODY()
 UPROPERTY() FVector Position=FVector::ZeroVector;
 UPROPERTY() FVector Axis=FVector::ForwardVector;
 UPROPERTY() bool Clipped=false;
 UPROPERTY() bool Rock=false;
 UPROPERTY() float Integrity=1;
};
USTRUCT()
struct FVeyraScree {
 GENERATED_BODY()
 UPROPERTY() TArray<FVector> Positions;
 UPROPERTY() TArray<FVector> Speeds;
 UPROPERTY() TArray<float> Spin;
 UPROPERTY() FVector Origin=FVector::ZeroVector;
 UPROPERTY() FVector Velocity=FVector::ZeroVector;
 UPROPERTY() int32 Pending=0;
 UPROPERTY() float Delay=0;
 UPROPERTY() uint8 Tags=0;
 bool Valid()const;
};
UCLASS()
class UMountainRecord : public USaveGame
{
 GENERATED_BODY()
public:
 UPROPERTY() FString WorldId;
 UPROPERTY() TArray<int32> Stock;
 UPROPERTY() TArray<FString> Witnessed;
 UPROPERTY() TArray<FVector> Notebook;
 UPROPERTY() float SurveyDistance=0;
 UPROPERTY() float Damp=0;
 UPROPERTY() FVector DroppedMarker=FVector::ZeroVector;
 UPROPERTY() float ArmPain=0;
 UPROPERTY() float KneePain=0;
 UPROPERTY() int32 HurtSide=-1;
 UPROPERTY() int32 BreakMask=0;
 UPROPERTY() bool SummitBook=false;
 UPROPERTY() FVector SlabOrigin=FVector::ZeroVector;
 UPROPERTY() FVector BagLocation=FVector::ZeroVector;
 UPROPERTY() FVector BottleLocation=FVector::ZeroVector;
 UPROPERTY() FVector WalkerLocation=FVector::ZeroVector;
 UPROPERTY() int32 BagFlags=0;
 UPROPERTY() float IcefallTime=-1;
 UPROPERTY() bool RockReleased=false;
 UPROPERTY() FVeyraScree Debris;
 UPROPERTY() FVector RockPoint=FVector::ZeroVector;
 UPROPERTY() FVector RockSpeed=FVector::ZeroVector;
 UPROPERTY() float Bearing=0;
 UPROPERTY() int32 Format=3;
 UPROPERTY() int32 MountainDay=0;
 UPROPERTY() int32 AtlasBase=-1;
 UPROPERTY() int32 Dressings=2;
 UPROPERTY() TArray<FIcePoint> Screws;
 UPROPERTY() TArray<FVector> Scars;
 UPROPERTY() bool Broken=false;
 UPROPERTY() int32 PitDepth=15;
 UPROPERTY() TArray<float> Values;
 UPROPERTY() FString Outward;
 UPROPERTY() FString Homeward;
 UPROPERTY() TArray<int32> Inventory;
};

UCLASS()
class ASpurMode : public AGameModeBase
{
 GENERATED_BODY()
public:
 ASpurMode();
 virtual FString InitNewPlayer(APlayerController* PC,const FUniqueNetIdRepl& Id,const FString& Options,const FString& Portal=TEXT("")) override;
};

UCLASS()
class ASpurHUD : public AHUD
{
 GENERATED_BODY()
public:
 virtual void DrawHUD() override;
};

struct FGrip {
 bool Held=false;
 float Endurance=100,Timer=0,Load=0,Used=0;
 V3 Axis=V3::UpVector;
 uint8 Crust=0;
 V3 Contact=V3::ZeroVector;
};
struct FTraverse {
 V3 Site=V3::ZeroVector,Line=V3::ForwardVector,Side=V3::RightVector;
 float Across=1,Length=1,Height=0;
 int32 Shape=0,Right=1;
};
struct FRouteNote {FString Tag,Name,Description,Task;};
struct FRoutePage {
 FString Name,Caption,Path,Level,Question;
 TArray<FRouteNote> Notes;
};

struct FPass {
 FString Code,Label,Kind;
 TArray<V3> Points;
};
enum class EPhase : uint8 { Walk, Ready, Climb, Crest, Slide, Drop, Hang, Knockout, Finish };
UCLASS()
class ASpurWalker : public ACharacter
{
 GENERATED_BODY()
public:
 ASpurWalker(const FObjectInitializer& Init);
 virtual void BeginPlay() override;
 virtual void EndPlay(const EEndPlayReason::Type Reason) override;
 void Crest();
 virtual void Tick(float Dt) override;
 virtual void CalcCamera(float Dt,FMinimalViewInfo& Info) override;
 virtual void GetLifetimeReplicatedProps(TArray<FLifetimeProperty>& Out) const override;
 UFUNCTION(Server,Unreliable) void ServerPose(FVector_NetQuantize10 Where,float YawValue,float Gait,bool Wall);
 UFUNCTION(Server,Reliable) void ServerTie(ASpurWalker* Other);
 UFUNCTION(Server,Reliable) void ServerAssist();
 UFUNCTION(Client,Reliable) void ClientAssist();
 UPROPERTY(Replicated) FVector_NetQuantize10 PeerFeet;
 UPROPERTY(Replicated) float PeerHeading=0;
 UPROPERTY(Replicated) float PeerSpeed=0;
 UPROPERTY(Replicated) bool PeerWall=false;
 UPROPERTY(Replicated) TObjectPtr<ASpurWalker> RopeMate;
 UPROPERTY(Replicated) TObjectPtr<ASpurWalker> Invitation;
 UPROPERTY() TObjectPtr<UMaterialInstanceDynamic> Textile;
 UPROPERTY() TObjectPtr<UMaterialInterface> Paint;
 V3 Joint[8]{},JointVelocity[8]{};
 bool FreeLimbs=false;
 void LooseBody(float Dt,FTransform* Pose);
 PM* CoverSheet=nullptr;
 TArray<PM*> Party;
 V3 CampVisitor=V3::ZeroVector;
 bool Visitors=false,GuideLines=false;
 bool CanHelp()const;
 void GiveAid();
 void Crew(struct FForm& Mesh);
 bool ShowCrust=false;
 UPROPERTY() TObjectPtr<UMaterialInterface> Snow;
 UPROPERTY() TObjectPtr<USpotLightComponent> Lamp;
 UPROPERTY() TObjectPtr<UPointLightComponent> Beacon;
 UPROPERTY() TObjectPtr<ADirectionalLight> Sun;
 UPROPERTY() TObjectPtr<AExponentialHeightFog> Fog;
 UPROPERTY() TArray<TObjectPtr<UProceduralMeshComponent>> Limbs;
 UPROPERTY() TArray<TObjectPtr<USoundWave>> Audio;
 UPROPERTY() TObjectPtr<AActor> Stage;
 PM *Cord=nullptr,*Flakes=nullptr,*Prints=nullptr,*Scenery=nullptr;
 TMap<FIntPoint,PM*> Tiles;
 TArray<int32> Field;
 TArray<FTransform> Motion;
 TArray<V3> Stops,Trail,Tracks;
 TArray<FPass> Passes;
 TArray<FString> Gear,Events,EventCodes;
 TArray<int32> Loads,Inventory;
 int32 NX=0,NY=0,Near=0,Home=0,Slips=0,Panel=0,Pick=0,Snacks=4,Weather=0,StepCount=0,Test=0,Peak=0;
 float X0=0,Y0=0,Cell=50,Hour=7.2,Age=0,Clock=0,Heading=0,Look=0,Pitch=1,Speed=0,Stride=0;
 float Reserve=100,Heat=100,Breath=100,Health=100,Wind=0,Storm=0,GripTime=0,FallSpeed=0,PhaseTime=0;
 float Left=0,NearDist=0,Debt=0,Toast=0,TestTime=0,NextNet=0,SoundTimer=0,Warn=0,Recovery=0;
 float TalkTime=0,FootTime=0,TargetFov=78,Previous=0,LastLight=-1,Checkpoint=0,FootBias=0;
 bool Long=false,Linked=false,Inside=false,Light=false,Shoulder=false,Detail=false,Glasses=false,DidTurn=false;
 bool Hiked=false,Running=false,PartnerWait=false,Ladder=false,QA=false,Remote=false,Initialized=false,Paused=false;
 bool Hailed=false,Down=false,Busy=false,HitIce=false,FirstAid=false;
 FString Message,Place,Code,Way,Back,Hint,Story,RunName;
 V3 Feet=V3::ZeroVector,Nina=V3::ZeroVector,Safe=V3::ZeroVector,Face=V3::ForwardVector,From=V3::ZeroVector,To=V3::ZeroVector;
 V3 Wish=V3::ZeroVector,Dir=V3::ZeroVector,LastPrint=V3::ZeroVector,StartDrop=V3::ZeroVector;
 FGrip Hands[2],Shoes[2];
 EPhase Phase=EPhase::Walk;
 TArray<float> FrameTimes;
 // A local mountain is static. Store contacts in the mountain's centimetre frame.
 UPROPERTY(Replicated) TArray<FIcePoint> SharedPins;
 UPROPERTY(Replicated) bool SharedBreak=false;
 UPROPERTY(Replicated) bool SharedSeam=false;
 UPROPERTY(Replicated) TArray<FVector> SharedChips;
 UFUNCTION(Server,Reliable) void ServerRack(FVector_NetQuantize10 P,FVector_NetQuantizeNormal Axis,int32 Op);
 UFUNCTION(Server,Reliable) void ServerBreak();
 UFUNCTION(Server,Reliable) void ServerChip(FVector_NetQuantize10 P);
 bool Seam=false,Broken=false,LateCatch=false,Drill=false,UsingF=false,OnLip=false,Rescuing=false,Assist=false,Replay=false;
 int PitDepth=15;
 float Bore=0,Stress=0,Haul=0,PackSwing=0,ShiftHip=0,ShardAge=8,LastChip=-5;
 float RecordedDepth=0,PathLength=0,PayOut=0,AssistTime=0;
 V3 BoreSpot=V3::ZeroVector,BoreNormal=V3::UpVector,ChipSpot=V3::ZeroVector,HaulStart=V3::ZeroVector;
 TArray<FIcePoint> Pins;
 TArray<V3> Cuts;
 PM* Lid=nullptr;
 // Veyra is a separate world, never a remapping of K2 saves.
 bool Veyra=false,TrainingV=false,FirstPerson=false,Careful=false,Jumping=false;
 TArray<float> VProfile={165,75,350,493,38,22};
 bool SprintV=false;
 bool Axes[2]={},BagOn=false,BagOpen=false,RockMoving=false;
 int Bottle=0,LocalMark=0; // bottle: pack / right hand / ground / Nina
 float Pull[2]={},Swing[2]={},JumpBuffer=0,Grace=0,LastJump=0,BagBlend=0,RockSpin=0;
 V3 BagPos=V3::ZeroVector,BottlePos=V3::ZeroVector,Stone=V3::ZeroVector,RollSpeed=V3::ZeroVector;
 TArray<V3> Marks;
 TArray<FString> Names;
 TArray<FIntPoint> Forks;
 V3 WallBase=V3::ZeroVector;
 float Blow[2]{},Stroke[2]{},Gust=0;
 bool Observe=false,Portrait=false,WasQuiet=false;
 float Orbit=0,OrbitPitch=-14,OrbitBlend=0,ArmBack=320,Lens=58,ViewDay=0;
 float Retreat[2]{},StepBlend[2]{},IceOnBoots=0,HitDelay=0;
 V3 ToolHead[2]{},ToolPoint[2]{},AnkleStart[2]{};
 int HurtSide=-1,BreakMask=0;
 void DrawTools(struct FForm& G);
 void DrawBoots(struct FForm& G);
 void WallPose(FTransform* Pose,int I,V3& Aim,V3& Shoe);
 V3 ClearSight(V3 Origin,V3 Goal);
 bool Inspect()const{return Veyra&&OnWall()&&OrbitBlend>.34f;}
 float LegHurt(int I)const{return (BreakMask&(1<<I))?1.f:HurtSide==I?KneePain:0.f;}
 void MotionTests();
 void DetailProbe();
 bool SurfaceClimb=false,GatePractice=false;
 float SlopeLimit(V3 P)const;
 bool TooSteep(V3 P)const;
 bool EnterFace();
 V3 AlongFace(V3 P,V3 D,double Length)const;
 void AdvanceFace(float Dt);
 void TurnPin(float D);
 void GateStart();
 int IceRack=6,RockRack=4,Bottles=1;
 TArray<int32> Depot;
 V3 PlumeOrigin=V3::ZeroVector,PlumeDir=V3::ForwardVector;
 float PlumeDepth=0,PlumeStart=-1;
 float KneePain=0,ArmPain=0,Powder=0,Rime=0,Shock=0,RollPhase=0;
 float BreathTimer=0,PulseTimer=0,CrackTimer=0,LastReport=0;
 bool Rappel=false,SummitBook=false,Fragile=false;
 V3 FallVector=V3::ZeroVector;
 FString StoreNote;
 int StockCount(int Index)const;
 void MoveStock(int Index,int Delta);
 void CollectPin(int Index);
 bool RipPin(float Outward);
 void Reconnect();
 void WeatherLife(float Dt);
 float Deck(V3 P)const;
 float LipWidth(double V)const;
 void RenderLife(struct FForm& Mesh);
 UPROPERTY() TObjectPtr<class USoundAttenuation> MountainAttenuation;
 void Spatial(int Group,V3 Point,float Amp,int PickIndex=-1);
 float SnowDepth(V3 P)const;
 int FootSurface(V3 P)const;
 void WhiteTests();
 void LoadVeyra();
 void VeyraRange();
 void VeyraSurvey();
 int32 MountainDay=0;
 FTraverse Slopes[26];
 int8 SlopesX[150]{};
 float SpindriftTimer=0;
 float DayPhase=0;
 FVeyraScree Debris;
 void RollBlock(V3& P,V3& SpeedVector,float& Angle,int32 Index,float Dt);
 void DrawScree(FForm& G);
 float GravelAge[3]={1,1,1};
 V3 GravelAt[3]{};
 void PlanDay(int32 Seed);
 int32 ChangeType(int32 Index,bool Descent)const;
 int32 BankType(double X,double Y,float& InsideBank)const;
 float BankDelta(double X,double Y)const;
 float DayGround(double X,double Y)const;
 void DayPulse(float Dt);
 void CrossingEvent(int A,int B,int Index);
 void VeyraGear(struct FForm& G);
 void VeyraTests();
 void VeyraProbe(float Dt);
 void PlateProbe();
 bool Journey(float Dt,bool RecordImage);
 UPROPERTY() TObjectPtr<UTexture2D> PlateImage;
 TArray<FRoutePage> Atlas;
 TArray<bool> Completed;
 // XY track sample, Z stores 0 = up, 1 = return, negative = pen lift.
 TArray<V3> Notebook;
 float SurveyDistance=0;
 V3 DroppedMarker=V3::ZeroVector;
 bool TraceVisible=false,StartTrace=true;
 void RecordLine();
 void FieldMarker();
 int BookPage=0,BookRow=0,PhotoPage=-1,NotedCount=0,Pinned=-1,LastRegion=-1;
 V3 BasinFix=V3::ZeroVector;
 float WetBoot=0;
 void ReadAtlas();
 void RestoreNotes();
 void PinNote(int Index);
 void PageAt(int Leaf);
 int32 AtlasBase=-1;
 void StartChapter(int Leaf);
 V3 ChapterEntry(int Leaf,float& Bearing)const;
 int LocalPage()const;
 bool Meets(int Id)const;
 void LogBook();
 float FlowPulse()const;
 bool OnRail()const;
 float RailSide()const;
 float RailFloor(V3 P)const;
 float River(V3 P)const;
 V3 BarPoint(float Distance)const;
 void CanyonProps(FForm& G);
 void CanyonStep(float Dt);
 void PackAction(int Op);
 void ToolAction(int Side);
 void Strike(int Side,float Charge);
 void JumpRequest();
 void LeaveIce(bool Push,float Side);
 void LooseStone();
 void ThrowStone(V3 P,V3 Velocity);
 void VeyraStep(float Dt);
 bool Slick(V3 Point)const;
 float MicroHeight(double X,double Y,float Height)const;
 bool NearBag()const;
 void StartSeam(int Depth=15);
 void BuildSeam();
 void MakeBridge();
 void SeamPhysics(float Dt);
 void AnchorAction();
 void TickDrill(float Dt);
 void Chip(V3 P);
 void RackOp(V3 P,V3 Axis,int Op);
 int ReachPin()const;
 int LastClip()const;
 int IceType(V3 P)const;
 void ReadBack();
 void RenderGear(struct FForm& G);
 void RopeNodes(TArray<V3>& Path)const;
 void BeginArrest();
 void RecoverLine(float Dt);
 void IceTests();
 void SeamProbe(float Dt);
 void ContactForces(float Dt);
 void LoadBody();
 void LoadWorld();
 void SetTour(bool Full,int32 Start=0);
 void Dress();
 void Landscape();
 void Tile(PM* P,int32 I,int32 J,int32 N,int32 Skip,bool Far,struct FForm* Pending=nullptr);
 void Animate(float Dt,bool Second);
 void Effects(float Dt);
 void WeatherTick(float Dt);
 void Interact();
 void HighCamp();
 void Change(EPhase P);
 void Grip(int32 Side,bool Foot=false);
 bool TraceIce(V3 Origin,double Height,V3& Point)const;
 float FloorAt(V3 P)const;
 void Step(float Dt);
 void Help();
 void Link();
 void HintText();
 void Say(const FString& S,float Sec=3);
 void Sound(int32 Type,float Volume=.45f);
 void Input(float Dt);
 void Survey();
 void Respawn();
 void Save(bool Read);
 void Probe(float Dt);
 bool RunCircuit(int Route);
 UPROPERTY() TObjectPtr<UPointLightComponent> Bounce;
 PM* Drift=nullptr;
 UPROPERTY() TObjectPtr<UMaterialInstanceDynamic> Ridge;
 UPROPERTY() TObjectPtr<UMaterialInstanceDynamic> Overcast;
 PM *SkyShell=nullptr,*Massif=nullptr;
 void MakeMassif();
 void CreateSky();
 void ShowFront(bool Enable);
 void FrontInput(float Dt);
 void Choose(int32 Index);
 void Options(bool Write);
 void RenderFront(ASpurHUD* HUD,class UCanvas* Canvas);
 UPROPERTY() TObjectPtr<UFont> DesignFace;
 UPROPERTY() TObjectPtr<UFont> MenuFace;
 UPROPERTY() TObjectPtr<UTexture2D> Sheet;
 int32 SheetIndex=-1;
 void BakeMap(int32 Index,double Width);
 bool Front=false,MouseAim=false,Invert=false,NoShake=false,Quiet=false;
 int32 Selection=0,Page=0,Quality=1;
 float Sensitivity=1,MixLevel=.78,Intro=0,OldMX=-1,OldMY=-1;
 FString HostAddress,Description,RecordName;
 bool CanContinue=false;
 FString Slot()const;
 UMountainRecord* Record()const;
 float WindAt(float When)const;
 float BridgeZ=0;
 V3 Velocity3D=V3::ZeroVector,Snag=V3::ZeroVector;
 float FallAge=0,Tension=0,Tether=0,Impact=0,Arrest=0,Lean=0,GaitBlend=0,RunBlend=0;
 int32 NextStep=0;
 void FallMotion(float Dt);
 void TestDynamics();
 void RegisterCamps();
 bool PushCamp(V3& Point,double Radius)const;
 TArray<FVector4> CampBodies;
 void ClimbFeet(float Dt);
 V3 ReleaseSite=V3::ZeroVector;
 float Brace=0,Drink=100,Oxygen=100;
 int32 Dressings=2;
 float Entrapped=0,ClearSnow=0;
 bool Digging=false,Scope=false;
 bool Belaying=false,SecondClimbs=false;
 void FollowLead(float Dt);
 float LineUsed=0;
 void Treat();
 void SnowBank();
 V3 SlabOrigin=V3::ZeroVector;
 float CrownAge=-1;
 bool CrownSpent=false,CrownHit=false;
 PM* SlabCloud=nullptr;
 PM* PowderCloud=nullptr;
 PM* SpindriftCloud=nullptr;
 double BlownDistance=0;
 void Billow(FForm& G,V3 Center,float Size,float Alpha,float Seed)const;
 PM* BrokenIce=nullptr;
 bool DrawingRock=false,IceVisible=false;
 float IcefallTime=-1,IceFrame=-5,OrganWait=0;
 int32 RegisterIndex=0;
 TArray<float> FallPatch;
 void IcefallReset(float Seconds=-1);
 void IcefallStep(float Dt);
 void BuildIcefall();
 void SeeIcefall();
 float SeracHeight(double X,double Y)const;
 void ActionProbe();
 float Scour(V3 P)const;
 float WeakLayer(V3 P)const;
 float CrownDelta(double X,double Y)const;
 TMap<FIntPoint,TSharedPtr<struct FForm>> SettledTiles;
 void PrepareCrown();
 void RebuildCrown(bool Prepared=false);
 void SnowSlide(float Dt);
 void BreakSlope(V3 P,float Energy);
 bool Breathing=false;
 TArray<FString> GearUse;
 TSet<FString> Crossed;
 void Hazard(float Dt);
 void Photo(const FString& Label);
 PM* Piece(bool Terrain=false);
 float Z(double X,double Y) const;
 float Z(V3 P)const{return Z(P.X,P.Y);}
 V3 Land(V3 P)const{P.Z=Z(P);return P;}
 V3 Normal(V3 P)const;
 int32 Weight()const;
 bool OnWall()const{return Phase==EPhase::Ready||Phase==EPhase::Climb;}
 bool HasRope()const{return Linked||RopeMate!=nullptr||(Veyra&&LastClip()>=0);}
};
