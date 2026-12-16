#include "Relief.h"
#include "Misc/Compression.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "Engine/StaticMeshActor.h"
#include "Components/StaticMeshComponent.h"
#include "Engine/DirectionalLight.h"
#include "Components/DirectionalLightComponent.h"
#include "Components/PointLightComponent.h"
#include "Components/SpotLightComponent.h"
#include "Components/ExponentialHeightFogComponent.h"
#include "Engine/ExponentialHeightFog.h"
#include "EngineUtils.h"
#include "Sound/SoundWave.h"
#include "Serialization/MemoryReader.h"
#include "Serialization/JsonReader.h"
#include "Serialization/JsonSerializer.h"

PM* ASpurWalker::Piece(bool Terrain){
 auto* M=NewObject<PM>(Stage);Stage->AddInstanceComponent(M);
 M->SetCollisionEnabled(ECollisionEnabled::NoCollision);
 M->SetCanEverAffectNavigation(false);M->SetMaterial(0,Terrain&&Snow?Snow.Get():Paint.Get());
 M->RegisterComponent();return M;
}
float ASpurWalker::Z(double X,double Y)const{
 if(Field.IsEmpty())return 0;
 double Xp=FMath::Clamp((X-X0)/Cell,0.,double(NX)-.001),Yp=FMath::Clamp((Y-Y0)/Cell,0.,double(NY)-.001);
 int I=int(Xp),J=int(Yp),K=J*(NX+1)+I; double U=Xp-I,W=Yp-J;
 float H=Field[K]*(1-FMath::Max(U,W))+Field[K+1]*FMath::Max(U-W,0.)+Field[K+NX+1]*FMath::Max(W-U,0.)+Field[K+NX+2]*FMath::Min(U,W);
 return Veyra?MicroHeight(X,Y,H):H;
}
V3 ASpurWalker::Normal(V3 P)const{
 double R=Veyra&&((FMath::Abs(P.X-229000)<1050&&FMath::Abs(P.Y-42000)<900)||(FMath::Abs(P.X-23500)<1200&&FMath::Abs(P.Y-19000)<1200))?6:Cell*.55;
 return V3(Z(P.X-R,P.Y)-Z(P.X+R,P.Y),Z(P.X,P.Y-R)-Z(P.X,P.Y+R),R*2).GetSafeNormal();
}
void ASpurWalker::LoadWorld(){
 for(TActorIterator<ADirectionalLight> It(GetWorld());It;++It){Sun=*It; Sun->GetRootComponent()->SetMobility(EComponentMobility::Movable);
   // Dynamic ice and snow tiles are procedural meshes. Cascades concentrate
   // the shadow budget at the player without VSM page marking for the DEM.
   if(auto* D=Cast<UDirectionalLightComponent>(Sun->GetLightComponent())){
      D->SetDynamicShadowDistanceMovableLight(14800.f);
      D->SetDynamicShadowCascades(4);
      D->SetCascadeDistributionExponent(3.85f);
      D->SetCascadeTransitionFraction(.17f);
      D->SetShadowDistanceFadeoutFraction(.16f);
   }
 }
 for(TActorIterator<AExponentialHeightFog> It(GetWorld());It;++It){Fog=*It; Fog->GetRootComponent()->SetMobility(EComponentMobility::Movable);}
 for(TActorIterator<AStaticMeshActor> It(GetWorld());It;++It){
  auto* M=It->GetStaticMeshComponent();if(!M->GetStaticMesh())continue;
  auto S=M->GetStaticMesh()->GetName();
  It->SetActorEnableCollision(false);M->SetCanEverAffectNavigation(false);
  if(S!=TEXT("SM_Camp_00_00")) It->SetActorHiddenInGame(true);
 }
 Lamp=NewObject<USpotLightComponent>(Stage);Lamp->SetMobility(EComponentMobility::Movable);
 Lamp->SetInnerConeAngle(13);Lamp->SetOuterConeAngle(34);Lamp->SetAttenuationRadius(2300);Lamp->SetCastShadows(false);Lamp->SetLightColor({.86f,.91f,1});Lamp->RegisterComponent();
 Beacon=NewObject<UPointLightComponent>(Stage);Beacon->SetMobility(EComponentMobility::Movable);Beacon->SetLightColor({1,.39f,.08f});Beacon->SetAttenuationRadius(590);Beacon->SetIntensity(460);Beacon->SetCastShadows(false);Beacon->RegisterComponent();
 for(int I=0;I<75;I++){FString N=FString::Printf(TEXT("/Game/K2/Audio/SW_%02d_%d"),I/3,I%3);Audio.Add(LoadObject<USoundWave>(nullptr,*N));}
 for(int I=0;I<18;I++){
   FString Name=FString::Printf(TEXT("/Game/K2/Audio/Contact_%02d"),I);
   Audio.Add(LoadObject<USoundWave>(nullptr,*Name));
 }
 for(int i=0;i<36;i++){
    const FString Path=FString::Printf(TEXT("/Game/K2/Audio/Alpine_%02d"),i);
    Audio.Add(LoadObject<USoundWave>(nullptr,*Path));
 }
 Bounce=NewObject<UPointLightComponent>(Stage);Bounce->SetMobility(EComponentMobility::Movable);Bounce->SetLightColor({.88f,.94f,1});Bounce->SetCastShadows(false);Bounce->SetAttenuationRadius(560);Bounce->RegisterComponent();
 FString Json;FFileHelper::LoadFileToString(Json,*(TourDir()/TEXT("Atlas.json")));
 TSharedPtr<FJsonObject> Data;if(!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Data)){UE_LOG(LogTemp,Fatal,TEXT("Missing Atlas.json"));return;}
 for(auto S:Data->GetArrayField(TEXT("routes"))){
   auto D=S->AsObject();FPass Pass;Pass.Code=D->GetStringField(TEXT("id"));Pass.Label=D->GetStringField(TEXT("name"));Pass.Kind=D->GetStringField(TEXT("kind"));
   for(auto T:D->GetArrayField(TEXT("world"))){auto& P=T->AsArray();Pass.Points.Add(V3(P[0]->AsNumber(),P[1]->AsNumber(),P[2]->AsNumber()));}
   Passes.Add(Pass);
 }
 for(auto S:Data->GetArrayField(TEXT("gear"))){auto D=S->AsObject();Gear.Add(D->GetStringField(TEXT("Label")));Loads.Add(FCString::Atoi(*D->GetStringField(TEXT("LoadPoints"))));}
 for(auto S:Data->GetArrayField(TEXT("events"))){auto D=S->AsObject();Events.Add(D->GetStringField(TEXT("Cue")));EventCodes.Add(D->GetStringField(TEXT("Segment")));}
 for(auto S:Data->GetArrayField(TEXT("gear")))GearUse.Add(S->AsObject()->GetStringField(TEXT("Task")));
 Ridge=UMaterialInstanceDynamic::Create(Snow,this); Snow=Ridge;
 CreateSky();Massif=Piece(true);Massif->SetCastShadow(false);
 Lid=Piece(true);CoverSheet=Piece(true);Cord=Piece();Prints=Piece();Flakes=Piece();Flakes->SetCastShadow(false);Scenery=Piece();Drift=Piece(true);SlabCloud=Piece(true);BrokenIce=Piece(true);
 PowderCloud=Piece();PowderCloud->SetCastShadow(false);
 SpindriftCloud=Piece();SpindriftCloud->SetCastShadow(false);
 if(auto* Mist=LoadObject<UMaterialInterface>(nullptr,TEXT("/Game/K2/Materials/M_VeyraPowder"))){
    PowderCloud->SetMaterial(0,Mist);SpindriftCloud->SetMaterial(0,Mist);
 }SlabCloud->SetCastShadow(false);
}
void ASpurWalker::SetTour(bool Full,int32 Start){
 for(auto* Item:Party)Item->DestroyComponent();
 Party.Reset();Visitors=false;FreeLimbs=false;
 Observe=Portrait=false;Orbit=OrbitBlend=HitDelay=IceOnBoots=Rime=0;OrbitPitch=-14;HurtSide=-1;BreakMask=0;
 for(int t=0;t<2;t++){Retreat[t]=StepBlend[t]=Blow[t]=Pull[t]=0;}
 const bool NextVeyra=Full&&(Start==16||Start==17||Start==18);
 const bool KeepVeyra=NextVeyra&&Veyra&&Long&&!Field.IsEmpty();
 if(!KeepVeyra){
    for(auto& Entry:Tiles)Entry.Value->DestroyComponent();
    Tiles.Reset();
 }
 Seam=!Full&&Start<0;if(HasAuthority())SharedSeam=Seam;PitDepth=Start==-30?30:15;
 LineUsed=0;Belaying=SecondClimbs=false;Trail.Reset();
 Broken=Drill=UsingF=OnLip=Rescuing=Assist=LateCatch=false;Bore=Stress=Haul=PackSwing=ShiftHip=RecordedDepth=0;ShardAge=8;
 Pins.Reset();Cuts.Reset();Lid->ClearAllMeshSections();CoverSheet->ClearAllMeshSections();ShowCrust=false;SheetIndex=-1;
 bool PreviousWorld=Veyra;GatePractice=false;Gust=0;SurfaceClimb=false;
 for(int i=0;i<2;i++)Blow[i]=Stroke[i]=0;
 Veyra=NextVeyra;TrainingV=Veyra&&Start!=16;GatePractice=Veyra&&Start==18;AtlasBase=-1;
 FirstPerson=false;Careful=Jumping=BagOpen=RockMoving=false;BagOn=TrainingV;
 Bottle=0;PlumeStart=-1;PlumeDepth=0;LastJump=RockSpin=JumpBuffer=Grace=BagBlend=0;Wish=Dir=V3::ZeroVector;TargetFov=Veyra?92:78;
 for(int i=0;i<2;i++){Axes[i]=false;Swing[i]=Pull[i]=0;}
 if(PreviousWorld!=Veyra){
    auto* Cloth=Veyra?LoadObject<UMaterialInterface>(nullptr,TEXT("/Game/K2/Materials/M_StormShell")):nullptr;
    Textile=Cloth?UMaterialInstanceDynamic::Create(Cloth,this):nullptr;
    auto* Surface=Textile?static_cast<UMaterialInterface*>(Textile.Get()):Paint.Get();
    for(auto* Item:{Scenery,Cord})Item->SetMaterial(0,Surface);
    for(auto& Item:Limbs)Item->SetMaterial(0,Surface);
    auto* SkyMat=LoadObject<UMaterialInterface>(nullptr,Veyra?TEXT("/Game/K2/Materials/M_VeyraSky"):TEXT("/Game/K2/Materials/M_AnvilSky"));
    Overcast=UMaterialInstanceDynamic::Create(SkyMat,this);SkyShell->SetMaterial(0,Overcast);
    Snow=LoadObject<UMaterialInterface>(nullptr,Veyra?TEXT("/Game/K2/Materials/M_Veyra"):TEXT("/Game/K2/Materials/M_Ridge"));
    Ridge=UMaterialInstanceDynamic::Create(Snow,this);Snow=Ridge;
    Prints->SetMaterial(0,Veyra?Snow.Get():Paint.Get());
    Prints->SetCastShadow(false);
    for(auto* M:{Lid,Massif,Drift,CoverSheet,SlabCloud,BrokenIce})M->SetMaterial(0,Snow);
 }
 if(Veyra)Start=TrainingV?2:0;
 for(TActorIterator<AStaticMeshActor> It(GetWorld());It;++It){
    auto SM=It->GetStaticMeshComponent()->GetStaticMesh();
    if(SM&&SM->GetName()==TEXT("SM_Camp_00_00"))It->SetActorHiddenInGame(Veyra);
 }
 bool Refresh=PreviousWorld!=Veyra||Long!=Full||Massif->GetNumSections()==0;
 Long=Full;
 if(!KeepVeyra){
    TArray<uint8> Raw;
    if(!FFileHelper::LoadFileToArray(Raw,*(TourDir()/(Veyra?TEXT("Veyra.bytes"):Long?TEXT("Spur.bytes"):TEXT("Courtyard.bytes"))))){UE_LOG(LogTemp,Fatal,TEXT("Missing surface"));return;}
    FMemoryReader R(Raw);R<<NX<<NY<<X0<<Y0<<Cell;
    check(NX>0&&NX<=16384&&NY>0&&NY<=8192);
    Field.SetNumUninitialized((NX+1)*(NY+1));
    if(Veyra){
      if(!FCompression::UncompressMemory(NAME_Zlib,Field.GetData(),Field.Num()*4,Raw.GetData()+20,Raw.Num()-20)){
         UE_LOG(LogTemp,Fatal,TEXT("Veyra terrain corrupt"));return;
      }
      for(int j=0;j<=NY;j++){
        int32* Row=Field.GetData()+j*(NX+1);
        for(int i=1;i<=NX;i++)Row[i]+=Row[i-1];
      }
    }else{check(Raw.Num()==20+4*Field.Num());R.Serialize(Field.GetData(),Field.Num()*4);}
 }
 if(Seam)BuildSeam();
 Stops.Reset();Stops.Add(V3::ZeroVector);
 if(Veyra){
    LoadVeyra();
    int32 Seed=0;
    if(!FParse::Value(FCommandLine::Get(),TEXT("VDay="),Seed))
       Seed=FParse::Param(FCommandLine::Get(),TEXT("K2Probe"))?2731:int32(FPlatformTime::Cycles64()%99989)+1;
    PlanDay(Seed);
    StepCount=0;
 }
 else if(Long){for(auto& P:Passes)if(P.Code.EndsWith(TEXT("-G6")))Stops.Add(P.Points.Last());}
 else Stops.Add(Land(V3(Seam?7100:15500,0,0)));
 RegisterCamps();
 Home=FMath::Clamp(Start,0,Stops.Num()-1);Peak=Home;Feet=Land(Stops[Home]);Safe=Feet;Nina=Land(Feet+V3(-180,174,0));
 for(int I=0;I<2;I++){Hands[I]=FGrip();Shoes[I]=FGrip();}
 GaitBlend=RunBlend=Lean=Impact=0; NextNet=0; Tracks.Reset();Prints->ClearAllMeshSections();
 Linked=PartnerWait=Glasses=DidTurn=Hiked=Ladder=Inside=Light=Down=Detail=false;
 Age=Clock=Speed=FallSpeed=Stride=Wind=Storm=Warn=Recovery=0;Heading=Look=0;Pitch=Long?9:7;Hour=7.45;Slips=Weather=Panel=0;LastLight=-1;
 Heat=Breath=Health=Reserve=100;Snacks=4;Way.Empty();Back.Empty();Story.Empty();Code.Empty();
 Drink=Oxygen=100;Dressings=2;Entrapped=ClearSnow=0;Digging=Scope=false;Breathing=false;Brace=0;Crossed.Empty();Drift->ClearAllMeshSections();
 BlownDistance=0;SpindriftCloud->ClearAllMeshSections();
 IcefallReset();
 SettledTiles.Reset();
 bool Refill=CrownSpent;
 CrownAge=-1;CrownHit=CrownSpent=false;SlabCloud->ClearAllMeshSections();PowderCloud->ClearAllMeshSections();
 if(Refill&&Veyra&&PreviousWorld)RebuildCrown();
 Inventory={3,17,30,41,67};
 if(Veyra){
    ReadAtlas();RestoreNotes();WetBoot=0;
    Notebook.Reset();SurveyDistance=0;TraceVisible=false;StartTrace=true;DroppedMarker=V3::ZeroVector;LastRegion=-1;
    IceRack=6;RockRack=4;Bottles=1;Depot.Reset();Pick=0;
    for(int c=0;c<5;c++)Depot.Append({c?3:6,c?2:4,c?2:4,1,1,1});
    KneePain=ArmPain=Powder=Rime=Shock=RollPhase=BreathTimer=PulseTimer=CrackTimer=LastReport=0;
    Rappel=SummitBook=Fragile=GuideLines=false;StoreNote.Empty();
    Inventory.AddUnique(75);Inventory.AddUnique(93);
 }Tracks.Reset();Trail.Reset();LastPrint=Feet;Change(EPhase::Walk);
 if(Veyra){
   Look=Heading=-13;Pitch=14;Hour=8.2;
   if(TrainingV){Feet=Safe=Land(GatePractice?V3(228870,42000,0):Marks[14]);Nina=Land(Feet+V3(-210,40,0));Clock=134;Look=Heading=54;}
   if(Refresh)VeyraRange();
 }else if(Refresh)MakeMassif();
 for(auto& P:Passes)if(P.Kind==TEXT("Leiter"))BridgeZ=P.Points[4].Z+16;
 if(!FParse::Param(FCommandLine::Get(),TEXT("K2AllRoutes"))){Dress();Landscape();}
 if(Veyra){
   Survey();Say(TrainingV?TEXT("ÜBUNG    /    Quarzstufe    ·    eigener Spielstand"):TEXT("SPIEGELSEE    /    I   Rucksack    ·    M   Karte    ·    F3   Eiswand"),6);return;
 }
 if(Seam){
   MakeBridge();Survey();Pitch=4;Look=Heading=0;
   Say(TEXT("DIE BLAUE NAHT     /     R   Seil     ·     links um die Spalte oder über den Schnee"),7);return;
 }
 Survey();Say(Long?TEXT("K2    /    M   Karte      H   Hilfe      F2   Training"):TEXT("EINSTIEG    /    Zum Hochzelt und zurück      ·      F2   Expedition"),6);
}
void ASpurWalker::Tile(PM* P,int32 I,int32 J,int32 N,int32 Skip,bool Far,FForm* Pending){
 TGuardValue<bool> BaseTile(DrawingRock,true);
 if(Far)P->SetCastShadow(false);
 FForm Shape;
 FRandomStream RNG(I*9811+J*187+95);
 for(int Y=0;Y<=N;Y++)for(int X=0;X<=N;X++){
  V3 A(X0+(I*N+X)*Skip*Cell,Y0+(J*N+Y)*Skip*Cell,0);A.Z=Z(A);
  V3 Norm=Normal(A);
  if(Veyra&&Far){
     double R=Cell*Skip*.59;
     Norm=V3(Z(A.X-R,A.Y)-Z(A.X+R,A.Y),Z(A.X,A.Y-R)-Z(A.X,A.Y+R),R*2).GetSafeNormal();
  }
  auto Noise=[&](double K){return FMath::PerlinNoise2D(FVector2D(A.X*K+7.25,A.Y*K-36.11));};
  float Smoke=Noise(.00084)*.56f+Noise(.0033)*.29f+Noise(.000177)*.48f;
  float Curvature=Z(A.X-190,A.Y)+Z(A.X+190,A.Y)+Z(A.X,A.Y-190)+Z(A.X,A.Y+190)-4*A.Z;
  double H=A.X*.01; H-=1536.*Sat((H-440.)/2471.);
  auto Ramp=[](double X){float K=Sat(X);return K*K*(3-2*K);};
  float Black=Long?Ramp((H-1130)/420)*(1-Ramp((H-4040)/270)):Ramp((A.Y+1580)/3200);
  float Marine=Long?1-Ramp((H-390)/720):.95f;
  float StoneCover=Marine*Sat(.5f+Smoke*1.55f+Noise(.00022)*1.28f);
  float Cliff=Sat((.865-Norm.Z)*2.85+Smoke*.52);
  float IceFlow=Long?Sat(.86-Black+.23*Noise(.000084)):1-Black;
  float Rock=Sat(StoneCover*.61+Cliff*(1-IceFlow)*.80+Black*(.17+Smoke*.42));
  float Ice=Sat(IceFlow*(.23+Cliff*.76+Smoke*.86+Sat(Curvature*.014)*.37));
  float AO=Sat(.89+Smoke*.17-FMath::Clamp(Curvature*.0018,-.08,.62));
  if(Seam){
     float Rib=Sat((FMath::Abs(A.Y)-600)/820.+Smoke*.52);
     Rock=Sat(Rib*(.34+.95*Cliff)+Smoke*.3+Sat((FMath::Abs(A.Y)-2440.)*.003));
     Ice=Sat((.17+Cliff*.83+Smoke*.53)*(1-Rock));
     if(A.Z<-40){Rock=0;Ice=1;AO=.91-.78*Sat((-A.Z)/1190.);}
     if(A.X>4130&&A.X<4450&&A.Z>21&&A.Z<790&&FMath::Abs(A.Y)<900){Ice=.91+Smoke*.12;Rock=.04;}
  }
  if(Veyra){
    float Basin=1-Ramp((A.X-10000)/34000.);
    float Stream=Ramp((A.X-7000)/32000.)*(1-Ramp((A.X-108000)/55000.))*(1-Ramp((A.Y-125000)/24000.));
    float Sickle=Ramp((A.X-407000)/31000.)*(1-Ramp((A.X-468000)/20000.))*(1-Ramp((A.Y-97000)/32000.));
    float Gate=1-Ramp((DistanceXY(A,V3(229000,42000,0))-1350)/4900.);
    float Flow=FMath::Max(Gate,FMath::Max(Stream*(.72+.28*Noise(.000084)),Sickle));
    if(A.Z>234000)Cliff*=.82;
    if(DistanceXY(A,V3(138000,165000,0))<1280)Cliff=Sat(.74+Smoke*1.3);
    Rock=Sat((Basin*.81+Cliff*.99+Smoke*.44+.07)*(1-.94*Flow));
    Ice=Sat(Flow*(.58+.58*Smoke+.57*Cliff)+.12*Smoke);
    if(SnowDepth(A)>10){Ice*=.33;Rock*=.22;}
    if(DistanceXY(A,V3(87600,85000,0))<1190&&A.Z<24225){Rock=.01;Ice=.98;AO*=.22+.78*Sat((A.Z-23000)/1290.);}
    if(FMath::Abs(A.X-86526)<1720&&FMath::Abs(A.Y-86351)<1560){
       Ice=Sat(.81+.19*Smoke-.32*Sat((A.Z-24800)/290.));Rock=.01;
    }
    if(DistanceXY(A,V3(600,700,0))<225){Rock=.0;Ice=.94;}
    if(Norm.Z<.79&&(!Far||Gate>.5)){
       if(IceType(A)==3){Rock=.98;Ice=.03;}
       else{Rock=.04;Ice=FMath::Max(Ice,.83f);}
    }
    if(Far){
       float RibMask=Sat((.78-Norm.Z)*3.4+Noise(.000034)*.48+Smoke*.45);
       float IceBasin=Stream*Sat(.52+Noise(.000042)*.48)+Sickle*.68;
       Rock=Sat(RibMask*(1.-IceBasin*.91)+.48*Basin);
       Ice=Sat(IceBasin*(.41+.31*RibMask+Smoke*.51));
       AO=Sat(.94-FMath::Clamp(Curvature*.00084,-.045,.29)+Smoke*.11);
    }
    float Cap=Ramp((A.Z-186000)/87000.)*Ramp((Norm.Z-.56)/.35);
    if(Cap>0){Rock*=1.f-Cap*.91f;Ice*=1.f-Cap*.48f;AO=FMath::Max(AO,.67f*Cap);}
    if(FMath::Abs(A.X-230200)<6000&&FMath::Abs(A.Y-42000)<17300){
       bool Fels=IceType(A)==3;
       float CrestSnow=Ramp((Norm.Z-.35)/.64)*Sat(.87+Smoke*.87);
       Ice=Fels?.01:Sat(.94+.16*Smoke-.67*CrestSnow);
       Rock=Fels?.94*(1-.68*CrestSnow):.03;
       AO=Sat(.83+.12*Norm.Z-.24*Sat(Curvature*.00052)+.13*Smoke);
    }
    float InBank=0;
    int BankId=BankType(A.X,A.Y,InBank);
    if(BankId&&InBank>.05){
       float Mix=Ramp(InBank*2.2f);
       Rock=FMath::Lerp(Rock,BankId==1?.97f:.016f,Mix);
       Ice=FMath::Lerp(Ice,BankId==2||BankId==4?.98f:.02f,Mix);
    }
    if(CrownSpent&&Scour(A)>0){Ice=FMath::Max(Ice,.91f*Scour(A));Rock*=1-Scour(A);}
    if(FMath::Abs(A.X-23500)<1200&&FMath::Abs(A.Y-19000)<1200){Rock=.93;AO*=.38+.62*Sat((A.Z-3950)/50.);}
    if(FMath::Abs(A.X-111200)<1900&&FMath::Abs(A.Y-123000)<1900)AO*=.15+.85*Sat((A.Z-36000)/2750.);
  }
  FLinearColor Tint(Rock,Ice,AO);
  if(Far){
     // Keep the coarse 8 m triangles under the fine ice and the deep slots.
     A.Z-=Veyra?130.:Long?550.:250.;
     if(Veyra){
       double gap=FMath::Min(DistanceXY(A,V3(86526,86351,0)),DistanceXY(A,V3(87600,85000,0)));
       A.Z-=1600*Sat((4900-gap)/1760.);
       A.Z-=3100*Sat((4700-DistanceXY(A,V3(111200,123000,0)))/1580.);
     }
  }
  int K=Shape.Vertex(A,Norm,Tint);
  Shape.UV[K]-=FVector2D(FMath::FloorToDouble((X0+I*N*Skip*Cell)/320.),FMath::FloorToDouble((Y0+J*N*Skip*Cell)/320.));if(X&&Y){
    bool DetailPatch=Veyra&&!Far&&((FMath::Abs(A.X-229050)<400&&FMath::Abs(A.Y-42050)<900)||(FMath::Abs(A.X-23550)<900&&FMath::Abs(A.Y-19050)<900));
    if(!DetailPatch)Shape.Quad(K-N-2,K-N-1,K,K-1);
  }
 }
 if(!Far&&Veyra){
   for(int Y=1;Y<=N;Y++)for(int X=1;X<=N;X++){
     V3 A=Shape.P[Y*(N+1)+X];
     bool Gate=FMath::Abs(A.X-229050)<400&&FMath::Abs(A.Y-42050)<900;
     if(!Gate&&!(FMath::Abs(A.X-23550)<900&&FMath::Abs(A.Y-19050)<900))continue;
     for(int b=0;b<=16;b++)for(int a=0;a<=16;a++){
       V3 Sample=Land(A+V3((a-16)*6.25,(b-16)*6.25,0));V3 D=Normal(Sample);
       float Vein=FMath::PerlinNoise2D(FVector2D(.018*Sample.Y,.024*Sample.Z));
       FLinearColor Mask=Gate?FLinearColor(0,.89+.10*Vein,.72+.18*D.Z+.16*Vein):FLinearColor(.96,0,.75-.52*Sat((3997-Sample.Z)/40));
       if(Gate){
          Mask.G=.89+.15*Vein;
          float FrostLine=Sat((Sample.Z-109246+Vein*66)/164.);
          Mask.G-=FrostLine*.38;
          if(IceType(Sample)==1)Mask.G-=.15+.08*Vein;
       }
       int K=Shape.Vertex(Sample,D,Mask);if(a&&b)Shape.Quad(K-18,K-17,K,K-1);
     }
   }
 }
 if(!Far){
   if(Veyra){
      // Fine edge relief hugs actual 1 m faces. Place small hanging icicles
      // pointing down from an existing lip. The playable face is the field.
      FRandomStream SurfaceSeeds(I*2447+J*381+422);
      const double CX=X0+(I+.5)*N*Cell,CY=Y0+(J+.5)*N*Cell;
      bool InGate=FMath::Abs(CX-230200)<7400&&FMath::Abs(CY-42000)<18800;
      int Budget=InGate?46:5;
      for(int k=0;k<(InGate?420:49)&&Budget>0;k++){
         V3 A=Land(V3(CX+SurfaceSeeds.FRandRange(-3190,3190),CY+SurfaceSeeds.FRandRange(-3190,3190),0));
         V3 D=Normal(A),X=D.GetSafeNormal2D();
         if(D.Z>.53||X.IsNearlyZero()||(FMath::Abs(A.Y-42000)<486&&InGate))continue;
         bool Slab=IceType(A)==3;
         const V3 Side=V3::UpVector^X;
         if(Slab){
           int Item=VeyraMesh::Gneiss+SurfaceSeeds.RandRange(0,3);
           V3 Along=(-X*D.Z+Up(1.)*D.Size2D()).GetSafeNormal();
           VeyraMesh::Place(Shape,Item,A-D*11,D*32.,Side*SurfaceSeeds.FRandRange(48,123),Along*SurfaceSeeds.FRandRange(61,177));
         }else{
           if(D.Z>.36)continue;
           double Height=FMath::Min(double(SurfaceSeeds.FRandRange(41,574)),double(A.Z-Z(A+X*87)));
           if(Height<40)continue;
           V3 Axis=Up(Height)-X*(D.Z*Height);
           VeyraMesh::Place(Shape,VeyraMesh::Flutes+SurfaceSeeds.RandRange(0,5),A-Axis*.89-X*8,X*23.,Side*SurfaceSeeds.FRandRange(29,87),Axis);
         }
         Budget--;
      }
   }
   for(int i=0;i<(Long?168:46);i++){
    V3 A(X0+(I+RNG.FRand())*N*Cell,Y0+(J+RNG.FRand())*N*Cell,0);A=Land(A);
    float Pattern=FMath::PerlinNoise2D(FVector2D(A.X*.00052,A.Y*.00052));
    if(Veyra&&((DistanceXY(A,V3(86526,86351,0))<1740&&Normal(A).Z<.81)||(A.Z<0&&A.Size2D()<3700)||DistanceXY(A,V3(229000,42000,0))<1000||DistanceXY(A,V3(23500,19000,0))<950))continue;
    if(Normal(A).Z<.79||A.Size2D()<400||Pattern<-.28||(Long&&A.X>589000&&Pattern<.26))continue;
    // A talus fan leaves slabs and a tail of chips downhill, with open snow between fans.
    if(Pattern>.035&&RNG.FRand()<.31f&&A.X<590000){
      const V3 NormalA=Normal(A);
      V3 Axis(NormalA.X,NormalA.Y,0);
      if(!Axis.Normalize())Axis=Forward(RNG.FRandRange(0,360));
      const V3 Across=V3::UpVector^Axis;
      const float Dip=RNG.FRandRange(-19,19);
      int Shards=RNG.RandRange(4,10);
      for(int Chip=0;Chip<Shards;Chip++){
        double Radius=RNG.FRandRange(4,16)*(1.-.62*Chip/Shards);
        V3 Center=Land(A+Axis*(Chip*17.+RNG.FRandRange(-40,40))+Across*RNG.FRandRange(-52,52));
        V3 X=Axis.RotateAngleAxis(Dip+RNG.FRandRange(-14,14),V3::UpVector)*Radius;
        V3 Y=(V3::UpVector^X)*RNG.FRandRange(.46,.82);
        V3 Edge[5],Top[5];
        for(int V=0;V<5;V++){
          double Phi=V*1.2566+RNG.FRandRange(-.24,.24);
          V3 Offset=X*FMath::Cos(Phi)+Y*FMath::Sin(Phi);
          Edge[V]=Center+Offset-Up(Radius*.48);
          Top[V]=Center+Offset*.77+Up(Radius*(.32+.21*FMath::Cos(Phi)));
        }
        for(int V=0;V<5;V++){
          int W=(V+1)%5;
          Shape.Panel(Edge[V],Edge[W],Top[W],Top[V],FLinearColor(1,0,.40));
          Shape.Panel(Top[V],Top[W],Center+Up(Radius*.44),Center+Up(Radius*.44),FLinearColor(.91,0,.73));
        }
      }
    }
    // Angular scree. All larger shapes are built into the walkable field itself.
    float Size=RNG.FRandRange(3,19)*(Pattern>.19?1.65:1);
    V3 S(Size,Size*RNG.FRandRange(.49,1.21),Size*RNG.FRandRange(.34,.92));
    V3 Old[8];float Twist=RNG.FRandRange(0,360);
    if(Veyra&&Size>=14&&i%6==0){
       V3 D=Normal(A);
       V3 X=V3::VectorPlaneProject(Forward(Twist),D).GetSafeNormal();
       if(VeyraMesh::Place(Shape,VeyraMesh::Gneiss+i%4,A-D*S.Z*.19,X*S.X,(D^X)*S.Y,D*FMath::Min(15.,S.Z)))continue;
    }
    for(int L=0;L<=3;L++){
     V3 Ring[8];
     for(int K=0;K<8;K++)Ring[K]=A+S*(Forward(Twist+K*45)*RNG.FRandRange(.72,1.14)*(L==3?.05:1.-L*.144)+V3(.12*L,0,L*.47-.38+RNG.FRandRange(-.11,.11)));
     if(L)for(int K=0;K<8;K++){int Q=(K+1)%8;Shape.Panel(Old[K],Old[Q],Ring[Q],Ring[K],FLinearColor(L==3?.76:1.,0.,.32+L*.16));}
     for(int K=0;K<8;K++)Old[K]=Ring[K];
    }
   }
 }
 if(Pending)*Pending=MoveTemp(Shape);
 else Shape.Finish(P);
}
// A 512 m overview tile spans eight-by-eight of the close tiles. Cut its
// index buffer where the 1 m surface is loaded, then stitch the perimeter
// at each metre. Otherwise a coarse face could cover a slot or a foothold.
namespace {
void StitchOverview(const TMap<FIntPoint,PM*>& Map,FIntPoint Key){
 PM* Mesh=Map.FindRef(FIntPoint(-1-Key.X,-1-Key.Y));
 if(!Mesh)return;
 const auto* Source=Mesh->GetProcMeshSection(0);
 constexpr int Edge=65;
 if(!Source||Source->ProcVertexBuffer.Num()<Edge*Edge)return;
 FProcMeshSection S=*Source;
 auto& V=S.ProcVertexBuffer;
 V.SetNum(Edge*Edge,EAllowShrinking::No);auto& T=S.ProcIndexBuffer;
 T.Reset();
 auto Quad=[&](int A,int B,int C,int D){
    T.Add(A);T.Add(C);T.Add(B);T.Add(A);T.Add(D);T.Add(C);
 };
 auto Join=[&](int lo,int hi,PM* Near,int First,int Step){
    if(!Near)return;
    const auto* Other=Near->GetProcMeshSection(0);
    if(!Other||Other->ProcVertexBuffer.Num()<Edge*Edge)return;
    for(int t=0;t<=8;t++){
       FProcMeshVertex Bottom=V[lo];
       Bottom.Position=FMath::Lerp(V[lo].Position,V[hi].Position,t*.125);
       auto Top=Other->ProcVertexBuffer[First+t*Step];
       S.SectionLocalBox+=Top.Position;
       int k=V.Add(Bottom);V.Add(Top);
       if(t)Quad(k-2,k,k+1,k-1);
    }
 };
 for(int y=0;y<8;y++)for(int x=0;x<8;x++){
    FIntPoint Cell(Key.X*8+x,Key.Y*8+y);
    if(Map.Contains(Cell))continue;
    auto Neighbour=[&](int A,int B)->PM*{
       FIntPoint K(Cell.X+A,Cell.Y+B);return K.X<0||K.Y<0?nullptr:Map.FindRef(K);
    };
    PM *West=Neighbour(-1,0),*East=Neighbour(1,0),*South=Neighbour(0,-1),*North=Neighbour(0,1);
    int Origin=8*y*Edge+8*x;
    for(int b=0;b<8;b++){
       int Start=Origin+b*Edge;
       for(int a=Start;a<Start+8;a++)Quad(a,a+1,a+1+Edge,a+Edge);
       Join(Start,Start+Edge,West,b*8*Edge+64,Edge);
       Join(Start+8,Start+8+Edge,East,b*8*Edge,Edge);
       Join(Origin+b,Origin+b+1,South,64*Edge+b*8,1);
       Join(Origin+8*Edge+b,Origin+8*Edge+b+1,North,b*8,1);
    }
 }
 Mesh->SetProcMeshSection(0,S);
 Mesh->SetVisibility(!T.IsEmpty());
}
}
void ASpurWalker::Landscape(){
 if(Veyra&&FParse::Param(FCommandLine::Get(),TEXT("K2VTest")))return;
 if(Veyra)SeeIcefall();
 if(!Long&&!Seam&&Tiles.IsEmpty()){for(int I=0;I<9;I++)for(int J=0;J<7;J++){auto* P=Piece(true);Tile(P,I,J,32,2,true);Tiles.Add(FIntPoint(-I-1,-J-1),P);}}
 if((Tiles.IsEmpty()||(Veyra&&!Tiles.Contains(FIntPoint(-1,-1))))&&Long){
  for(int I=0;I<NX/512;I++)for(int J=0;J<NY/512;J++){auto* P=Piece(true);Tile(P,I,J,64,8,true);Tiles.Add(FIntPoint(-I-1,-J-1),P);}
 }
 int N=Long||Seam?64:32; int I=int((Feet.X-X0)/(Cell*N)),J=int((Feet.Y-Y0)/(Cell*N));
 int R=Seam?10:Long?3:7;
 TSet<FIntPoint> Dirty;
 auto Mark=[&](FIntPoint K){
   if(!Veyra)return;
   Dirty.Add(FIntPoint(K.X/8,K.Y/8));
   if(K.X%8==0&&K.X)Dirty.Add(FIntPoint(K.X/8-1,K.Y/8));
   if(K.X%8==7)Dirty.Add(FIntPoint(K.X/8+1,K.Y/8));
   if(K.Y%8==0&&K.Y)Dirty.Add(FIntPoint(K.X/8,K.Y/8-1));
   if(K.Y%8==7)Dirty.Add(FIntPoint(K.X/8,K.Y/8+1));
 };
 for(auto It=Tiles.CreateIterator();It;++It){auto K=It.Key();if(K.X>=0&&(FMath::Abs(K.X-I)>R+1||FMath::Abs(K.Y-J)>R+1)){Mark(K);It.Value()->DestroyComponent();It.RemoveCurrent();}}
 // On a normal boundary crossing the previous ring is still present.
 // Build one outlying tile per survey tick, never leave a hole near the feet.
 // A spawn, load or fast relocation still fills the entire local neighbourhood.
 int Budget=(Veyra&&Tiles.Contains(FIntPoint(I,J))&&Tiles.Contains(FIntPoint(I+2,J+2))&&
               Tiles.Contains(FIntPoint(I-2,J-2))&&Tiles.Contains(FIntPoint(I-2,J+2))&&
               Tiles.Contains(FIntPoint(I+2,J-2)))?1:128;
 for(int Y=FMath::Max(0,J-R);Y<=FMath::Min(NY/N-1,J+R);Y++)
 for(int X=FMath::Max(0,I-R);X<=FMath::Min(NX/N-1,I+R);X++){
  FIntPoint K(X,Y);if(Tiles.Contains(K))continue;
  if(Veyra&&Budget--<=0)continue;
  auto* P=Piece(true);Tile(P,X,Y,N,1,false);Tiles.Add(K,P);Mark(K);
 }
 for(auto K:Dirty)StitchOverview(Tiles,K);
}
void ASpurWalker::Dress(){
 FForm G; FLinearColor Dark(.022,.032,.046),Gold(.91,.25,.026),Red(.67,.043,.009),Steel(.31,.36,.44);
 for(int I=0;I<Stops.Num();I++){
   V3 O=Stops[I];
   if(Long&&I==5){if(Veyra)continue;G.Rod(O,O+Up(193),2,Steel);G.Panel(O+Up(190),O+Up(150),O+V3(-56,12,152),O+V3(-62,0,187),Red);continue;}
   if(Veyra)for(int j=0;j<DomeCount(I);j++){
      const V3 Base=Land(O+DomeOffset(I,j));
      const double Size=.94+.085*FMath::Sin(19.*j+I);
      const V3 X=Forward(171+31*FMath::Sin(2.3*j+I)),Y=V3::UpVector^X;
      const FLinearColor Fly=j%5==2?FLinearColor(.71,.036,.009):
          j%5==3?FLinearColor(.747,.568,.225):FLinearColor(.99,.406,.009);
      // Four continuous bowed poles and a faceted fly with tension folds.
      auto Shell=[&](double a,double u){
         double r=FMath::Cos(u*PI*.5)*Size;
         double fold=.955+.045*FMath::Cos(a*8)+.012*FMath::Sin(24*a+u*3);
         return Base+X*(178*r*fold*FMath::Cos(a))+Y*(147*r*fold*FMath::Sin(a))+Up(-21+167*Size*FMath::Sin(u*PI*.5));
      };
      for(int k=0;k<40;k++){
         double a=k*PI/20,b=(k+1)*PI/20;
         for(int m=0;m<9;m++){
            V3 P=Shell(a,m/9.),Q=Shell(b,m/9.),U=Shell(a,(m+1)/9.),W=Shell(b,(m+1)/9.);
            bool Door=(k<5||k>=35)&&m<6;
            FLinearColor Tint=m<2?Dark:Door?Fly*.57:Fly*(.83+.16*FMath::Sin(k*.73+m*.3));
            if(I>=3&&m>=7)Tint=FMath::Lerp(Tint,FLinearColor(.56,.69,.8),float(.22*(m-6)));
            G.Panel(P,Q,W,U,Tint);
            if(k%5==0)G.Rod(P,U,1.87,Dark,6);
            if(m==2||(Door&&m==5))G.Rod(Q,P,1.05,Dark,5);
            if(m==3&&k%10==5){
              V3 Stake=Land(Base+(P-Base)*1.88);
              G.Rod(P,Stake+Up(9),.63,Gold,5);
              G.Rod(Stake-Up(6),Stake+Up(13),1.4,Steel,6);
            }
         }
      }
      V3 Crown=Shell(0,1);
      G.Rod(Crown-Up(5),Crown+Up(2),22,Dark,12);
      G.Rod(Crown+Up(2),Crown+Up(6),23,Fly,12);
   }
   for(int J=0;J<(I==0?(Veyra?4:1):2);J++){
     V3 B=Land(O+V3(J?((J-1)/2)*680-350:165,J?((J%2?1:-1)*(530+105*J)):-418,0));
     if(I==0&&J==0)B=Land(O+V3(-400,-300,0));
     if(Veyra&&I==0&&J)B=Land(LakeTent(J));
     auto Arch=[&](float X,double K){double T=K*PI/16;double R=FMath::Sqrt(1.-.18*X*X);
       double Span=FMath::Square(FMath::Sin(3.*PI*X));
       R-=Span*(.032+.009*FMath::Cos(11*T+X*7)+.007*FMath::Sin(29*T-X*11));
       return B+V3(205*X,154*R*FMath::Cos(T),181*R*FMath::Sin(T)-12);};
     for(int A=0;A<6;A++)for(int K=0;K<16;K++){
       auto P=Arch(A/3.f-1,K),Q=Arch(A/3.f-1,K+1),U=Arch((A+1)/3.f-1,K),W=Arch((A+1)/3.f-1,K+1);
       auto Mat=K<2||K>=14?Dark:(J%2?Red:Gold)*(A%2?.83:1.);
       // Ripstop panels under tension between the hoops, seam tape, and reflective tabs.
       for(int Slice=0;Slice<4;Slice++){
         float L=(A+Slice*.25f)/3.f-1,R=L+1.f/12.f;
         double Gain=.96+.045*FMath::Sin(K*1.27+Slice*.84+A);
         G.Panel(Arch(L,K),Arch(L,K+1),Arch(R,K+1),Arch(R,K),Mat*Gain);
       }
       G.Rod(P,Q,1.52,Dark,7);
       if(K==2||K==13)G.Rod(P,Q,1.64,Steel,7);
       if(K==3||K==12||K==8){
         G.Rod(P,U,.64,Dark,5);
         if(K!=8)G.Rod(P,P+(U-P)*.28,.92,FLinearColor(.83,.80,.66),5);
       }
       if(A==5)G.Panel(U,W,B+V3(205,0,4),B+V3(205,0,-2),Mat);
       if(A==0&&J)G.Panel(P,Q,B+V3(-205,0,0),B+V3(-205,0,-1),Mat);
       if(!J){
         // Inward-facing lining, sewn ribs and a split entrance.
         V3 In(0,0,-.9);G.Panel(U+In,W+In,Q+In,P+In,Mat*.82);
         if(A==0&&(K<=4||K>=11)){
           V3 E(P.X,P.Y,B.Z-9),D(Q.X,Q.Y,B.Z-9);
           G.Panel(P,Q,D,E,Mat);G.Panel(E,D,Q,P,Mat);
           if(K==4||K==11){
              V3 ZP=K==4?Q:P, ZD=K==4?D:E;
              G.Rod(ZD,ZP,2.3,Dark,8);G.Rod(ZD+Up(93),ZD+Up(102),2.6,Steel);
           }
         }
       }
     }
     for(int K:{-1,1})for(int T:{-1,1}){
       V3 Peg=Land(B+V3(T*245,K*226,0));
       V3 Tie=Arch(T,K==1?3:13);
       G.Rod(Tie,Peg+Up(6),.68,Gold);G.Rod(Tie,Tie+(Peg-Tie)*.11,1.36,Dark);
       G.Rod(Peg-Up(7),Peg+Up(11),1.46,Steel);G.Rod(Peg+Up(9),Peg+Up(12),1.68,Red);
     }
     G.Panel(B+V3(-193,-102,5),B+V3(173,-102,5),B+V3(173,102,5),B+V3(-193,102,5),Dark);
     G.Rod(B+V3(110,50,15),B+V3(110,50,54),20,Red,12);
     G.Rod(B+V3(110,50,54),B+V3(110,50,61),22,Steel);
     if(!J){
        // A ribbed bivouac mat, notebook, flask, gloves and a hanging lamp.
        auto Pad=[&](float X,float Y,float H,float DX,float DY,float R,FLinearColor Col){
           for(float D=-DX;D<=DX;D+=R*1.55f)G.Rod(B+V3(X+D,Y-DY,H),B+V3(X+D,Y+DY,H),R,Col,10);
        };
        Pad(-5,4,10,101,49,4,FLinearColor(.027,.15,.157));
        Pad(-21,-76,21,76,26,14,FLinearColor(.13,.22,.32));
        for(int Sign:{-1,1}){
          V3 C=B+V3(-65+Sign*10,10,18);
          G.Panel(C+V3(-10,-14,-1),C+V3(10,-14,1),C+V3(10,14,1),C+V3(-10,14,-1),FLinearColor(.9,.86,.72));
          for(int Line=0;Line<7;Line++)G.Rod(C+V3(-7,Line*3-10,.1),C+V3(6,Line*3-10,1.45),.26,Dark);
          V3 Palm=B+V3(-30+Sign*14,Sign*30,21);
          G.Rod(Palm,Palm+V3(13,0,0),6,Dark,10);
          G.Rod(Palm+V3(10,0,0),Palm+V3(15,0,0),6.4,Gold,10);
          for(int Finger=0;Finger<4;Finger++)G.Rod(Palm+V3(2,Finger*3-4,0),Palm+V3(-7-Finger%3,Finger*3-4,0),1.8,Dark);
          G.Rod(Palm+V3(8,Sign*3,1),Palm+V3(-1,Sign*9,0),2.2,Dark);
        }
        V3 Flask=B+V3(-78,64,5);G.Rod(Flask,Flask+Up(34),7,Steel,12);G.Rod(Flask+Up(34),Flask+Up(41),6,Dark,12);
        G.Rod(Flask+Up(11),Flask+Up(24),7.2,Red,12);
        V3 Bulb=B+V3(-60,83,88);G.Rod(Bulb,Bulb+Up(53),.8,Dark);G.Rod(Bulb-Up(6),Bulb+Up(5),5,FLinearColor(1,.8,.4),10);
        for(int End:{-1,1})G.Rod(Bulb+Up(End*6),Bulb+Up(End*9),6,Dark,10);
     }
   }
   if(I==0&&!Veyra)continue;
   V3 Stake=Land(O+(I?V3(-110,-181,0):V3(537,373,0)));G.Rod(Stake,Stake+Up(200),2.1,Steel);
   for(int J=0;J<11;J++){
     V3 A=Stake+V3(20*J,(I?-57:64)*J,205-40*FMath::Sin(J*.31));
     V3 B=A+V3(20,I?-57:64,-12*FMath::Cos(J*.31));G.Rod(A,B,1,Dark);
     if(J==10&&Veyra)G.Rod(Land(B)-Up(8),B+Up(7),2.2,Steel);
     if(Veyra)continue;
     V3 LastTop=A,LastHem=A+V3(-6,0,-37);
     for(int Fold=1;Fold<=6;Fold++){
       float U=Fold/6.f;
       V3 Top=A+(B-A)*(.9*U);
       V3 Hem=Top+V3(-13-9*FMath::Sin(8*U+J),6,-31+3*FMath::Cos(9*U+J));
       G.Panel(LastTop,LastHem,Hem,Top,J%3==0?Gold:J%3==1?Red:FLinearColor(.01,.26,.36));
       LastTop=Top;LastHem=Hem;
     }
   }
 }
 if(!Long&&!Seam){V3 A=Land(V3(6900,200,0));G.Rod(A,A+Up(26),6,Red);}
 if(Long&&Ladder){
  V3 A(39379,-8180,BridgeZ),B(40478,-8661,BridgeZ),D=(B-A).GetSafeNormal(),S=(D^V3::UpVector)*34;
  for(int J:{-1,1})G.Rod(A+S*J,B+S*J,4,Steel);
  for(int J=0;J<40;J++){auto P=A+(B-A)*(J/40.);G.Rod(P-S,P+S,3,Steel);}
 }
 // Sewn gear bags, oxygen bottles and marker poles near each camp.
 for(int I=1;I<Stops.Num()&&I<5;I++){
  V3 Hub=Stops[I];
  for(int K=0;K<6;K++){
   V3 O=Land(Hub+V3(-120+K*53,520+63*FMath::Sin(float(K)*4.1f),0));V3 E=Up(K%2?61:78);
   G.Rod(O,O+E,19,K%2?Red:Steel,12);G.Rod(O+E,O+E+Up(4),20,Dark,12);G.Rod(O+E+Up(4),O+E+Up(5),19,Steel,12);
   G.Rod(O+E+Up(4),O+E+Up(14),5,Gold);
   for(int L=0;L<2;L++)G.Rod(O+E*(.22+.43*L),O+E*(.22+.43*L)+Up(4),20,Dark,12);
  }
  for(int K=0;K<4;K++){
   V3 A=Land(Hub+V3(-423+K*86,-488-15*K,0));
   V3 P[4]={A,A+V3(83,0,0),A+V3(83,62,0),A+V3(0,62,0)};
   float D=43+(K%2)*24;
   for(int L=0;L<4;L++){
    auto U=P[L],V=P[(L+1)%4];G.Panel(U,V,V+Up(D),U+Up(D),K%2?FLinearColor(.03,.185,.21):Gold);
    G.Rod(U+Up(D),V+Up(D),3,Dark);G.Rod(U,V,2,Dark);G.Rod(U,U+Up(D),2.3,Steel);
   }
   G.Panel(P[0]+Up(D),P[1]+Up(D),P[2]+Up(D),P[3]+Up(D),Steel);
  }
 }
 if(Veyra){
   // The water plane ends under the raised perimeter of the basin.
   FForm Lake;
   for(int y=0;y<=60;y++)for(int x=0;x<=80;x++){
      int i=Lake.Vertex(V3(600+40*x,-1800+40*y,-57),V3::UpVector,FLinearColor(.0,1,.01));
      if(x&&y)Lake.Quad(i-82,i-81,i,i-1);
   }
   // Small water patches follow the undulating floor of the melt channels.
   for(int k=0;k<3;k++){
      for(int ix=-125;ix<=125;ix++){
         double x=ix*20.;
         double center=.34*x+99*FMath::Sin(.006*x+k*.54)+45*FMath::Sin(.013*x-.69*k)
             +(k-1)*(263+116*FMath::Sin(.0037*x));
         double width=(k==1?99.:66.)*(.91+.26*FMath::Sin(.012*x+k)+.091*FMath::Cos(.054*x+k)+.041*FMath::Sin(.135*x));
         for(int t=-4;t<=4;t++){
            double u=t/4.;
            V3 P=Land(V3(47000+x,51500+center+u*width,0));
            P.Z+=11-11*FMath::Square(u)-12*Sat((FMath::Abs(x)-2130)/310.);
            int id=Lake.Vertex(P,V3::UpVector,FLinearColor(.06+.88*FMath::Abs(u),1,.012));
            if(ix>-125&&t>-4)Lake.Quad(id-10,id-9,id,id-1);
         }
      }
   }
   Lake.Finish(Lid);Lid->SetCastShadow(false);
   // Shingle banks around the tarn. Keep the central line to the plate clear.
   FRandomStream Gravel(7416);
   FForm Bank;
   // Broken banks share the same sample space as River. Keep the large
   // blocks off the walking line and bury their roots in the river bed.
   for(int j=0;j<1430;j++){
      double x=Gravel.FRandRange(-2470,2470),k=j%3;
      double c=.34*x+99*FMath::Sin(.006*x+k*.54)+45*FMath::Sin(.013*x-.69*k)
               +(k-1)*(263+116*FMath::Sin(.0037*x));
      double w=(j%3==1?99.:66.)*(.95+.26*FMath::Sin(.012*x+k));
      double side=(j%2?1:-1)*(w+Gravel.FRandRange(-16,41)+FMath::Square(Gravel.FRand())*147);
      V3 P=Land(V3(47000+x,51500+c+side,0));
      double r=Gravel.FRandRange(4.,18.)*(j%9?.57:1.23);
      V3 Axis=Forward(Gravel.FRandRange(-31.,64.)),Cross=V3::UpVector^Axis;
      auto Ring=[&](int l){
         double phi=l*PI*.4;
         return P+Axis*(r*1.31*FMath::Sin(phi))+Cross*(r*.77*FMath::Cos(phi))-Up(r*.24);
      };
      for(int t=0;t<5;t++){
         V3 Tip=P+Up(r*.66)+Axis*(r*.22);
         Bank.Panel(Ring(t+1),Ring(t),Tip,Tip,FLinearColor(.97,.02,.71+.06*(t%3)));
      }
   }
   for(int j=0;j<920;j++){
      double t=Gravel.FRandRange(-PI,PI),r=Gravel.FRandRange(.72,1.15);
      V3 A=Land(V3(2200+1400*r*FMath::Cos(t),-600+900*r*FMath::Sin(t),0));
      if(A.Z<-98||A.Y>230||A.Size2D()<430)continue;
      float Size=6+FMath::Square(Gravel.FRand())*(j%11?24:83);
      V3 D=Forward(Gravel.FRandRange(-32,53))*Size,E=(V3::UpVector^D)*Gravel.FRandRange(.37,.89);
      V3 Base[6],Cap[6];
      for(int k=0;k<6;k++){
         V3 V=(D*FMath::Cos(PI*k/3)+E*FMath::Sin(PI*k/3))*Gravel.FRandRange(.72,1.27);
         Base[k]=A+V-Up(Size*.36);
         Cap[k]=A+V*.71+D*.15+Up(Size*(.41+.14*FMath::Cos(k+.6)));
      }
      for(int k=0;k<6;k++){
         int n=(k+1)%6;
         Bank.Panel(Base[k],Base[n],Cap[n],Cap[k],FLinearColor(.95,0,.49));
         Bank.Panel(Cap[k],Cap[n],A+Up(Size*.57),A+Up(Size*.57),FLinearColor(.83,.05,.74));
      }
   }
   auto* Shore=Tiles.FindRef(FIntPoint(-110,-110));
   if(!Shore){Shore=Piece(true);Tiles.Add(FIntPoint(-110,-110),Shore);}
   // A fractured roof between two collision-heightfield buttresses. Keep
   // the central passage above the full jump and over-shoulder camera height.
   V3 Bridge(86526,86351,24170),L(.526,.851,0),W(-.851,.526,0);
   auto Vault=[&](double t,double k){
      double x=t*48.-816.;
      double phase=k*PI/7.;
      double sag=284*x*x/666000.;
      double a=FMath::Cos(phase),b=FMath::Sin(phase);
      double slab=(a>0?1.1:.87)*(223+93*x*x/659000.+24*FMath::Cos(.017*x+phase*4.));
      double split=FMath::Abs(FMath::Sin(.012*x+.51*phase))*(31.+28*FMath::Cos(.014*x+phase));
      return Bridge+W*x+L*(a*slab+.17*x)+Up(849.-sag+slab*b+split+41*FMath::Sin(x*.009)+x*.074);
   };
   for(int i=0;i<=102;i++)for(int j=0;j<=42;j++){
      double t=i/3.,k=j/3.;
      V3 A=Vault(t,k);
      V3 Nt=((Vault(t+.48,k)-Vault(t-.48,k))^(Vault(t,k+.49)-Vault(t,k-.49))).GetSafeNormal();
      double powder=Sat((Nt.Z-.29)*1.56);
      int Node=Bank.Vertex(A,Nt,FLinearColor(.004,.994-.65*powder,.58+.32*Sat(.51+.67*Nt.Z)));
      if(i&&j)Bank.Quad(Node-44,Node-1,Node,Node-43);
   }
   for(int t=0;t<34;t++)for(int k=0;k<14;k++){
      FLinearColor Tint(.009,k<7?.76:.996,k<7?.94:.58);
      if(k==9){
         // Thin clustered pendants, each with its own tapered, faceted tip.
         FRandomStream Drips(91021+t*391);
         int Count=Drips.RandRange(0,5);
         for(int j=0;j<Count;j++){
           double Width=Drips.FRandRange(2.8,8.1);
           double Drop=Drips.FRandRange(19,111)*(1.-.65*Sat(FMath::Abs(t-17.)/16.));
           V3 A=Vault(t+Drips.FRand(),8.8+Drips.FRandRange(-.58,.36))+Up(12);
           V3 DripOffset=W*Drips.FRandRange(-3,3)+L*Drips.FRandRange(-2,2);
           for(int h=0;h<=4;h++)for(int b=0;b<=7;b++){
             double Cut=h*.25;
             V3 Axis=Forward(b*360./7.+j*31);
             V3 V=A+DripOffset*Cut+Axis*(Width*(1.12-Cut)*(1.+.076*FMath::Sin(b*6.37+h)))-Up(Drop*Cut);
             int Id=Bank.Vertex(V,(Axis-Up(.08)).GetSafeNormal(),FLinearColor(.004,.91,.66+.23*Cut));
             if(h&&b)Bank.Quad(Id-9,Id-1,Id,Id-8);
           }
         }
       }
   }
   Bank.Finish(Shore);
 }
 G.Finish(Scenery);
}
