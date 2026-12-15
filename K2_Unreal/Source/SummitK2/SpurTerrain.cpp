#include "Surface.h"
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
 return Field[K]*(1-FMath::Max(U,W))+Field[K+1]*FMath::Max(U-W,0.)+Field[K+NX+1]*FMath::Max(W-U,0.)+Field[K+NX+2]*FMath::Min(U,W);
}
V3 ASpurWalker::Normal(V3 P)const{
 double R=Cell*.55;
 return V3(Z(P.X-R,P.Y)-Z(P.X+R,P.Y),Z(P.X,P.Y-R)-Z(P.X,P.Y+R),R*2).GetSafeNormal();
}
void ASpurWalker::LoadWorld(){
 for(TActorIterator<ADirectionalLight> It(GetWorld());It;++It){Sun=*It; Sun->GetRootComponent()->SetMobility(EComponentMobility::Movable);}
 for(TActorIterator<AExponentialHeightFog> It(GetWorld());It;++It){Fog=*It; Fog->GetRootComponent()->SetMobility(EComponentMobility::Movable);}
 for(TActorIterator<AStaticMeshActor> It(GetWorld());It;++It){
  auto* M=It->GetStaticMeshComponent();if(!M->GetStaticMesh())continue;
  auto S=M->GetStaticMesh()->GetName();
  It->SetActorEnableCollision(false);M->SetCanEverAffectNavigation(false);
  if(S.StartsWith(TEXT("SM_Ground"))||S.StartsWith(TEXT("SM_Crown"))||S.StartsWith(TEXT("SM_Gneiss"))||S.StartsWith(TEXT("SM_HangingIce"))||S.StartsWith(TEXT("SM_Serac"))){
   M->SetMobility(EComponentMobility::Movable);
   if(!It->Tags.Contains(TEXT("AlpineBackground"))){It->Tags.Add(TEXT("AlpineBackground"));M->SetWorldLocation(M->GetComponentLocation()*V3(1.,1.,1.)+V3(45000,52000,-30000));M->SetWorldScale3D(V3(1.,1.,1.));}
  }else if(S!=TEXT("SM_Camp_00_00")) It->SetActorHiddenInGame(true);
 }
 Lamp=NewObject<USpotLightComponent>(Stage);Lamp->SetMobility(EComponentMobility::Movable);
 Lamp->SetInnerConeAngle(13);Lamp->SetOuterConeAngle(34);Lamp->SetAttenuationRadius(2300);Lamp->SetCastShadows(false);Lamp->SetLightColor({.86f,.91f,1});Lamp->RegisterComponent();
 Beacon=NewObject<UPointLightComponent>(Stage);Beacon->SetMobility(EComponentMobility::Movable);Beacon->SetLightColor({1,.39f,.08f});Beacon->SetAttenuationRadius(590);Beacon->SetIntensity(460);Beacon->SetCastShadows(false);Beacon->RegisterComponent();
 for(int I=0;I<75;I++){FString N=FString::Printf(TEXT("/Game/K2/Audio/SW_%02d_%d"),I/3,I%3);Audio.Add(LoadObject<USoundWave>(nullptr,*N));}
 Bounce=NewObject<UPointLightComponent>(Stage);Bounce->SetMobility(EComponentMobility::Movable);Bounce->SetLightColor({.88f,.94f,1});Bounce->SetCastShadows(false);Bounce->SetAttenuationRadius(560);Bounce->RegisterComponent();
 FString Json;FFileHelper::LoadFileToString(Json,*(TourDir()/TEXT("Atlas.json")));
 TSharedPtr<FJsonObject> Data;if(!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Data)){UE_LOG(LogTemp,Fatal,TEXT("Missing Atlas.json"));return;}
 for(auto S:Data->GetArrayField(TEXT("routes"))){
   auto D=S->AsObject();FPass Pass;Pass.Code=D->GetStringField(TEXT("id"));Pass.Label=D->GetStringField(TEXT("name"));Pass.Kind=D->GetStringField(TEXT("kind"));
   for(auto T:D->GetArrayField(TEXT("pts"))){auto& P=T->AsArray();Pass.Points.Add(V3(P[0]->AsNumber(),P[1]->AsNumber(),P[2]->AsNumber()));}
   Passes.Add(Pass);
 }
 for(auto S:Data->GetArrayField(TEXT("gear"))){auto D=S->AsObject();Gear.Add(D->GetStringField(TEXT("Label")));Loads.Add(FCString::Atoi(*D->GetStringField(TEXT("LoadPoints"))));}
 for(auto S:Data->GetArrayField(TEXT("events"))){auto D=S->AsObject();Events.Add(D->GetStringField(TEXT("Cue")));EventCodes.Add(D->GetStringField(TEXT("Segment")));}
 for(auto S:Data->GetArrayField(TEXT("gear")))GearUse.Add(S->AsObject()->GetStringField(TEXT("Task")));
 Cord=Piece();Prints=Piece();Flakes=Piece();Flakes->SetCastShadow(false);Scenery=Piece();Drift=Piece(true);
}
void ASpurWalker::SetTour(bool Full,int32 Start){
 for(auto& Entry:Tiles)Entry.Value->DestroyComponent();
 Tiles.Reset();
 if(Long!=Full){
   for(TActorIterator<AStaticMeshActor> It(GetWorld());It;++It)if(It->Tags.Contains(TEXT("AlpineBackground"))){
    auto* M=It->GetStaticMeshComponent();M->SetWorldLocation(M->GetComponentLocation()+V3(430000,190000,-142000)*(Full?1:-1));
   }
 }
 Long=Full;
 TArray<uint8> Raw;
 if(!FFileHelper::LoadFileToArray(Raw,*(TourDir()/(Long?TEXT("Spur.bytes"):TEXT("Courtyard.bytes"))))){UE_LOG(LogTemp,Fatal,TEXT("Missing surface"));return;}
 FMemoryReader R(Raw);R<<NX<<NY<<X0<<Y0<<Cell;
 check(Raw.Num()==20+4*(NX+1)*(NY+1));
 Field.SetNumUninitialized((NX+1)*(NY+1));R.Serialize(Field.GetData(),Field.Num()*4);
 Stops.Reset();Stops.Add(V3::ZeroVector);
 if(Long){for(auto& P:Passes)if(P.Code.EndsWith(TEXT("-G6")))Stops.Add(P.Points.Last());}
 else Stops.Add(Land(V3(15500,0,0)));
 Home=FMath::Clamp(Start,0,Stops.Num()-1);Peak=Home;Feet=Land(Stops[Home]);Safe=Feet;Nina=Land(Feet+V3(-180,174,0));
 for(int I=0;I<2;I++){Hands[I]=FGrip();Shoes[I]=FGrip();}
 NextNet=0; Tracks.Reset();Prints->ClearAllMeshSections();
 Linked=PartnerWait=Glasses=DidTurn=Hiked=Ladder=Inside=Light=Down=Detail=false;
 Age=Clock=Speed=FallSpeed=Stride=Wind=Storm=Warn=Recovery=0;Heading=Look=0;Pitch=3;Hour=7.2;Slips=Weather=Panel=0;LastLight=-1;
 Heat=Breath=Health=Reserve=100;Snacks=4;Way.Empty();Back.Empty();Story.Empty();Code.Empty();
 Drink=Oxygen=100;Breathing=false;Brace=0;Crossed.Empty();Drift->ClearAllMeshSections();
 Inventory={3,17,30,41,67};Tracks.Reset();Trail.Reset();LastPrint=Feet;Change(EPhase::Walk);
 Dress();Landscape();Survey();Say(Long?TEXT("ABRUZZENGRAT    /    M   Karte und Etappen"):TEXT("EINSTIEG    /    Zum Hochzelt und zurück      ·      F2   Expedition"),6);
}
void ASpurWalker::Tile(PM* P,int32 I,int32 J,int32 N,int32 Skip,bool Far){
 FForm Shape;
 FRandomStream RNG(I*9811+J*187+95);
 for(int Y=0;Y<=N;Y++)for(int X=0;X<=N;X++){
  V3 A(X0+(I*N+X)*Skip*Cell,Y0+(J*N+Y)*Skip*Cell,0);A.Z=Z(A);
  V3 Norm=Normal(A);float Smoke=FMath::PerlinNoise2D(FVector2D(A.X*.002,A.Y*.002));
  float Dirt=Sat((.72-Norm.Z+Smoke*.32)*3.2);
  float Ice=Sat((FMath::Sin(A.X*.00053)+Smoke*.9)*.63+.18);
  bool Cliff=Long?(A.Y>0&&A.X<548000):(A.Y>0&&A.X>6000);
  FLinearColor Crust=FMath::Lerp(FLinearColor(.062,.055,.055),FLinearColor(.122,.39,.53),Cliff?.06f:Ice*.55f+.42f);
  float V=.80f+.14f*Smoke+RNG.FRandRange(-.033f,.033f);
  auto Tint=FMath::Lerp(FLinearColor(.69,.795,.915),Crust,Dirt)*V;
  Tint.A=1;
  if(Far)A.Z-=450.;
  int K=Shape.Vertex(A,Norm,Tint);
  Shape.UV[K]-=FVector2D(FMath::FloorToDouble((X0+I*N*Skip*Cell)/320.),FMath::FloorToDouble((Y0+J*N*Skip*Cell)/320.));if(X&&Y)Shape.Quad(K-N-2,K-N-1,K,K-1);
 }
 if(!Far){
   for(int i=0;i<32;i++){
    V3 A(X0+(I+RNG.FRand())*N*Cell,Y0+(J+RNG.FRand())*N*Cell,0);A=Land(A);
    float Pattern=FMath::PerlinNoise2D(FVector2D(A.X*.00052,A.Y*.00052));
    bool Tower=(Long?A.Y<-3600:A.Y<-1850)&&Pattern>.14&&i<10;
    float Size=Tower?RNG.FRandRange(80,285):RNG.FRandRange(5,36)*(Pattern>.24?2.1:1);
    if(Normal(A).Z<.83||A.Size2D()<420)continue;
    if(Tower){
      float Gap=1e7;
      if(Long){for(auto& Pass:Passes)for(auto Pt:Pass.Points)Gap=FMath::Min(Gap,double(DistanceXY(A,Pt)));}
      else Gap=FMath::Abs(A.Y+2700.f);
      if(Gap<1090||A.X<900)continue;
    }
    V3 S(Size,Size*RNG.FRandRange(.38,1.2),Size*(Tower?RNG.FRandRange(1.5,3.4):RNG.FRandRange(.26,.79)));
    FLinearColor Base=Tower?FLinearColor(.09,.35,.47):FLinearColor(.078,.065,.056);
    V3 Old[8];float Twist=RNG.FRandRange(0,360);
    for(int L=0;L<=3;L++){
     V3 Ring[8];
     for(int K=0;K<8;K++)Ring[K]=A+S*(Forward(Twist+K*45)*RNG.FRandRange(.72,1.14)*(L==3?.05:1.-L*.144)+V3(.12*L,0,L*.47-.38+RNG.FRandRange(-.11,.11)));
     if(L)for(int K=0;K<8;K++){int Q=(K+1)%8;Shape.Panel(Old[K],Old[Q],Ring[Q],Ring[K],FMath::Lerp(Base,FLinearColor(.68,.78,.91),L==3?.83f:(Tower?.22f*L:.05f)));}
     for(int K=0;K<8;K++)Old[K]=Ring[K];
    }
   }
 }
 Shape.Finish(P);
}
void ASpurWalker::Landscape(){
 if(Tiles.IsEmpty()&&Long){
  for(int I=0;I<15;I++)for(int J=0;J<2;J++){auto* P=Piece(true);Tile(P,I,J,64,8,true);Tiles.Add(FIntPoint(-I-1,-J-1),P);}
 }
 int N=Long?64:32; int I=int((Feet.X-X0)/(Cell*N)),J=int((Feet.Y-Y0)/(Cell*N));
 int R=Long?3:7;
 for(auto It=Tiles.CreateIterator();It;++It){auto K=It.Key();if(K.X>=0&&(FMath::Abs(K.X-I)>R+1||FMath::Abs(K.Y-J)>R+1)){It.Value()->DestroyComponent();It.RemoveCurrent();}}
 for(int Y=FMath::Max(0,J-R);Y<=FMath::Min(NY/N-1,J+R);Y++)
 for(int X=FMath::Max(0,I-R);X<=FMath::Min(NX/N-1,I+R);X++){
  FIntPoint K(X,Y);if(Tiles.Contains(K))continue;
  auto* P=Piece(true);Tile(P,X,Y,N,1,false);Tiles.Add(K,P);
 }
}
void ASpurWalker::Dress(){
 FForm G; FLinearColor Dark(.022,.032,.046),Gold(.91,.25,.026),Red(.67,.043,.009),Steel(.31,.36,.44);
 for(int I=0;I<Stops.Num();I++){
   V3 O=Stops[I];
   if(Long&&I==5){G.Rod(O,O+Up(193),2,Steel);G.Panel(O+Up(190),O+Up(150),O+V3(-56,12,152),O+V3(-62,0,187),Red);continue;}
   for(int J=0;J<(I==0?1:2);J++){
     V3 B=Land(O+V3(J?((J-1)/2)*680-350:245,J?((J%2?1:-1)*(530+105*J)):-287,0));
     if(I==0&&J==0)B=Land(O+V3(-400,-300,0));
     auto Arch=[&](float X,int K){float T=K*PI/16;double R=FMath::Sqrt(1.-.18*X*X);
       return B+V3(205*X,154*R*FMath::Cos(T),181*R*FMath::Sin(T)-12);};
     for(int A=0;A<6;A++)for(int K=0;K<16;K++){
       auto P=Arch(A/3.f-1,K),Q=Arch(A/3.f-1,K+1),U=Arch((A+1)/3.f-1,K),W=Arch((A+1)/3.f-1,K+1);
       auto Mat=K<2||K>=14?Dark:(J%2?Red:Gold)*(A%2?.83:1.);
       G.Panel(P,Q,W,U,Mat);
       if(A%3==0||A==1||A==5)G.Rod(P,Q,2.7,Dark);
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
     for(int K:{-1,1})for(int T:{-1,1})G.Rod(B+V3(T*180,K*108,95),Land(B+V3(T*245,K*226,0)),1.1,Gold);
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
   if(I==0)continue;
   V3 Stake=Land(O+V3(-110,-181,0));G.Rod(Stake,Stake+Up(200),2.1,Steel);
   for(int J=0;J<11;J++){
     V3 A=Stake+V3(20*J,-57*J,205-40*FMath::Sin(J*.31));
     V3 B=A+V3(20,-57,-12*FMath::Cos(J*.31));G.Rod(A,B,1,Dark);
     G.Panel(A,A+V3(-6,0,-37),B+V3(-10,9,-34),B+V3(0,8,0),J%3==0?Gold:J%3==1?Red:FLinearColor(.01,.26,.36));
   }
 }
 if(!Long){V3 A=Land(V3(6900,200,0));G.Rod(A,A+Up(26),6,Red);}
 if(Long&&Ladder){
  V3 A(39379,-8180,9316),B(40478,-8661,9316),D=(B-A).GetSafeNormal(),S=(D^V3::UpVector)*34;
  for(int J:{-1,1})G.Rod(A+S*J,B+S*J,4,Steel);
  for(int J=0;J<40;J++){auto P=A+(B-A)*(J/40.);G.Rod(P-S,P+S,3,Steel);}
 }
 // Distant Karakoram. Real DEM grid, feathered beneath the local playable strip.
 TArray<uint8> Heights;
 if(FFileHelper::LoadFileToArray(Heights,*(FPaths::ProjectDir()/TEXT("SourceData/Data/K2Range.bytes")))){
   FMemoryReader Reader(Heights);int W,H,SW,SH,StrideDEM; Reader<<W<<H<<SW<<SH<<StrideDEM;
   if(W>3&&H>3&&Heights.Num()==20+W*H*4){
     TArray<float> DEM;DEM.SetNumUninitialized(W*H);Reader.Serialize(DEM.GetData(),DEM.Num()*4);
     auto Point=[&](int A,int B){
       int U=FMath::Clamp(A,0,H-1),V=FMath::Clamp(B,0,W-1);
       double East=(V-W*.5)*75.261*100,North=(U-H*.5)*92.463*100+360000.;
       double Distance=FMath::Sqrt(FMath::Square(East)+FMath::Square(North-FMath::Clamp(North,0.,726433.)));
       double T=Sat((Distance-52000)/201000);
       double Elev=(DEM[U*W+V]-4900)*62.-36200;
       return V3(North,East,FMath::Lerp(-81000.,Elev,T*T*(3-2*T)));
     };
     for(int V=0;V<W;V++)for(int U=0;U<H;U++){
       V3 A=Point(U,V);
       V3 Norm=((Point(U+1,V)-Point(U-1,V))^(Point(U,V+1)-Point(U,V-1))).GetSafeNormal();
       float Snowfall=Sat((Norm.Z-.63)*3.52+(A.Z+11000)/180000.);
       int I=G.Vertex(A,Norm,FMath::Lerp(FLinearColor(.068,.075,.097),FLinearColor(.67,.765,.89),Snowfall));
       if(U&&V)G.Quad(I-H-1,I-H,I,I-1);
     }
   }
 }
 // Sewn gear bags, oxygen bottles and marker poles near each camp.
 for(int I=1;I<Stops.Num()&&I<5;I++){
  V3 Hub=Stops[I];
  for(int K=0;K<6;K++){
   V3 O=Land(Hub+V3(147+K*53,298+97*FMath::Sin(float(K)*4.1f),0));V3 E=Up(K%2?61:78);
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
 G.Finish(Scenery);
}
