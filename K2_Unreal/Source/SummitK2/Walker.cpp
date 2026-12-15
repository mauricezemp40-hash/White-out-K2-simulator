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
void ASpurWalker::ClientAssist_Implementation(){if(Phase==EPhase::Hang||Phase==EPhase::Slide){Feet=Safe;Change(EPhase::Walk);Say(TEXT("Seilzug · wieder auf festem Stand"));}}
void ASpurWalker::Link(){
 if(RopeMate){ServerTie(nullptr);Say(TEXT("Seil gelöst"));return;}
 for(TActorIterator<ASpurWalker> It(GetWorld());It;++It){
   if(*It!=this&&V3::Dist(It->PeerFeet,Feet)<415){
     Linked=false;ServerTie(*It);Say(Invitation==*It?TEXT("Seil angenommen"):TEXT("Seilanfrage gesendet"));return;
   }
 }
 if(GetNetMode()!=NM_Standalone){Say(TEXT("Partner außerhalb der Reichweite"));return;}
 Linked=!Linked;PartnerWait=false;
 if(Linked)Nina=Land(Feet+Forward(Heading+142)*185);
 Say(Linked?TEXT("Nina   /   Trainingspartnerin am Seil     ·    T   warten"):TEXT("Solo    /    Seil gelöst"));Sound(6);
}
void ASpurWalker::BeginPlay(){
 Super::BeginPlay();
 GetCharacterMovement()->DisableMovement();GetCharacterMovement()->SetComponentTickEnabled(false);
 SetActorEnableCollision(false);SetReplicateMovement(false);
}
void ASpurWalker::Change(EPhase P){
 auto OldPhase=Phase;
 Phase=P;PhaseTime=0;
 if(P==EPhase::Walk){Tension=0;FallAge=0;Velocity3D=V3::ZeroVector;Arrest=0;}
 if(!OnWall())for(int I=0;I<2;I++){Hands[I].Held=Shoes[I].Held=false;}
 if(P==EPhase::Drop||P==EPhase::Slide){Slips++;StartDrop=Feet;FallSpeed=0;Sound(14);
   Velocity3D=OldPhase==EPhase::Climb?-Face*66:Dir*Speed*.87;
   if(P==EPhase::Slide)Velocity3D+=V3(Normal(Feet).X,Normal(Feet).Y,0)*114;
   Velocity3D.Z=-34;FallAge=0;Arrest=0;Tension=0;Speed=0;
   Snag=RopeMate?V3(RopeMate->PeerFeet):Nina;
   Tether=FMath::Clamp(float(V3::Dist(Snag,Feet)+61),160.f,920.f);}
 if(P==EPhase::Knockout){Sound(23);Speed=0;}
}
void ASpurWalker::Say(const FString& S,float Sec){Message=S;Toast=Sec;}
int32 ASpurWalker::Weight()const{int W=0;for(int I:Inventory)if(Loads.IsValidIndex(I))W+=Loads[I];return W;}
void ASpurWalker::Respawn(){
 Feet=Safe=Land(Stops[Home]);Nina=Land(Feet+V3(-163,174,0));Heat=Breath=Health=Reserve=100;Inside=false;PartnerWait=false;
 Entrapped=ClearSnow=Warn=Brace=0;Digging=Scope=false;Drift->ClearAllMeshSections();
 Heading=Look=0;Pitch=0;Speed=0;Linked=false;Recovery=0;LastPrint=Feet;
 for(auto& H:Hands)H=FGrip();
 Change(EPhase::Walk);Say(TEXT("Zurück am letzten Stand"));Landscape();
}
FString ASpurWalker::Slot()const{
 return (QA?TEXT("QA_"):FString())+FString(Long?TEXT("SW_Abruzzi03"):TEXT("SW_Iceyard03"));
}
UMountainRecord* ASpurWalker::Record()const{
 if(!UGameplayStatics::DoesSaveGameExist(Slot(),0))return nullptr;
 auto* D=Cast<UMountainRecord>(UGameplayStatics::LoadGameFromSlot(Slot(),0));
 if(!D||D->Format!=3||D->Values.Num()!=18)return nullptr;
 for(float X:D->Values)if(!FMath::IsFinite(X))return nullptr;
 auto& A=D->Values;
 if(A[0]<0||A[0]>(Long?4:1)||A[0]!=FMath::FloorToFloat(A[0])||A[6]<0||A[6]>1e7||A[7]<0||A[7]>24||A[13]<0||A[13]>3)return nullptr;
 for(int I:{1,2,3,4,15,16})if(A[I]<0||A[I]>100)return nullptr;
 int Total=0;TSet<int32> Ids;
 for(int Id:D->Inventory){if(Ids.Contains(Id)||!Loads.IsValidIndex(Id))return nullptr;Ids.Add(Id);Total+=Loads[Id];}
 if(Total>24)return nullptr;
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
   Home=int(A[0]);Respawn();Heat=A[1];Reserve=A[2];Breath=A[3];Health=A[4];Snacks=A[5];Age=A[6];Hour=A[7];Clock=A[8];LastLight=-1;NextNet=0;Slips=A[9];DidTurn=A[10]>0;Peak=A[11];Ladder=A[12]>0;Weather=A[13];Hiked=A[14]>0;
   Dressings=FMath::Clamp(D->Dressings,0,2);Drink=A[15];Oxygen=A[16];Breathing=A[17]>0;
   Way=D->Outward;Back=D->Homeward;Inventory=D->Inventory;Dress();Panel=0;Say(TEXT("Lagerstand geladen"));return;
 }
 auto* D=NewObject<UMountainRecord>();
 D->Values={float(Home),Heat,Reserve,Breath,Health,float(Snacks),Age,Hour,Clock,float(Slips),float(DidTurn),float(Peak),float(Ladder),float(Weather),float(Hiked)};
 D->Outward=Way;D->Homeward=Back;D->Inventory=Inventory;
 D->Values.Append({Drink,Oxygen,float(Breathing)});D->Dressings=Dressings;
 bool Ok=UGameplayStatics::SaveGameToSlot(D,Name,0);
 auto* Check=Cast<UMountainRecord>(UGameplayStatics::LoadGameFromSlot(Name,0));
 Say(Ok&&Check&&Check->Values==D->Values&&Check->Dressings==Dressings&&Check->Inventory==Inventory?TEXT("Expedition gespeichert und geprüft"):TEXT("Speichern fehlgeschlagen"));
}
float ASpurWalker::FloorAt(V3 P)const{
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
 if(Long&&DistanceXY(Feet,V3(39900,-8420,0))<1050&&!Ladder){Ladder=true;if(!FParse::Param(FCommandLine::Get(),TEXT("K2AllRoutes")))Dress();Say(TEXT("Leiter liegt über der Spalte"));return;}
 if(OnWall()){if(Feet.Z-FloorAt(Feet)<55){Feet.Z=FloorAt(Feet);Change(EPhase::Walk);}else Say(TEXT("S   absteigen oder G   stabilisieren"));return;}
 if(Phase!=EPhase::Walk)return;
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
 if(!OnWall())return;
 auto& H=Foot?Shoes[I]:Hands[I]; if(H.Timer>0)return;
 V3 S=Forward(Heading+90);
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
 H.Held=true;H.Contact=P;H.Endurance=FMath::Min(100.f,H.Endurance+6);
 Sound(Foot?3:1,.72);
 if(!Foot){Change(EPhase::Climb);HitIce=true;}
}
void ASpurWalker::Treat(){
 if(!Inventory.Contains(93)){Say(TEXT("G94   /   Erste-Hilfe-Tasche fehlt"));return;}
 if(Dressings<=0){Say(TEXT("Tasche aufgebraucht"));return;}
 if(Phase!=EPhase::Walk||Speed>14||Entrapped>0){Say(TEXT("Dafür erst sicher stehen bleiben"));return;}
 if(Health>=99.99){Say(TEXT("Keine Verletzung"));return;}
 Dressings--;Health=FMath::Min(100.f,Health+32);
 Say(FString::Printf(TEXT("Versorgt   /   Vitalität %.0f   /   Vorrat %d"),Health,Dressings));Sound(8);
}
void ASpurWalker::Help(){
 Brace=2.5;
 if(RopeMate)ServerAssist();
 if(Phase==EPhase::Slide||Phase==EPhase::Drop||Phase==EPhase::Hang){
   if(Phase==EPhase::Hang){
    Feet=Safe;Change(EPhase::Walk);Reserve=FMath::Max(10.f,Reserve-12);Say(TEXT("Sturz gehalten"));Sound(4);return;
   }
   Arrest=1.12;Say(TEXT("Bremsen   /   Bodenkontakt suchen"),1);return;
 }
 if(Linked&&PartnerWait){PartnerWait=false;Say(TEXT("Nina steigt nach"));return;}
 if(OnWall()){for(auto& H:Hands)H.Endurance=FMath::Min(100.f,H.Endurance+14);Speed=0;Say(TEXT("Last auf die Schuhe verteilt"),1);}
}
void ASpurWalker::Step(float Dt){
 Impact=FMath::Max(0.f,Impact-Dt*2.36f);
 PhaseTime+=Dt;
 for(auto& H:Shoes)H.Timer-=Dt;
 for(auto& H:Hands){H.Timer-=Dt;H.Endurance=FMath::Clamp(H.Endurance+Dt*(H.Held?-(Speed>0?3.5f:1.4f):10.f),0.f,100.f);if(H.Endurance<=0)H.Held=false;}
 float Alt=Sat(Feet.Z/346100);
 float Load=Weight();
 Reserve=FMath::Clamp(Reserve+Dt*(Inside?11:OnWall()?-1.1f:Running&&Speed>20?-7.f:Speed>50?1.6f:7.f),0.f,100.f);
 if(Breathing&&Inventory.Contains(75)&&Oxygen>0)Oxygen=FMath::Max(0.f,Oxygen-Dt*.19f);else Breathing=false;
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
   float U=Wish.X,Side=Wish.Y;V3 S=Forward(Heading+90);
   if(Phase==EPhase::Ready&&U<0){Change(EPhase::Walk);return;}
   if(Phase==EPhase::Ready)return;
   if(!Hands[0].Held&&!Hands[1].Held){Change(EPhase::Slide);return;}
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
 }else{
   float L=Wish.Size();
   float Target=(Running&&Reserve>3&&Breath>4?555:297)*FMath::Clamp(1.03f-.009f*Load-.16f*Alt,.51f,1.f);
   V3 Intent=Forward(Look)*Wish.X+Forward(Look+90)*Wish.Y;
   if(L>0){
     Dir=Intent.GetSafeNormal();
     Heading=FMath::FixedTurn(Heading,Dir.Rotation().Yaw,Dt*470);
   }
   Speed=FMath::FInterpConstantTo(Speed,L>0?Target:0,Dt,1450);
   V3 Q=Feet+Dir*Speed*Dt;
   Q.X=FMath::Clamp(Q.X,double(X0+200),double(X0+NX*Cell-200));Q.Y=FMath::Clamp(Q.Y,double(Y0+200),double(Y0+NY*Cell-200));
   if(NearDist<4000)PushCamp(Q,24);
   float Rise=FloorAt(Q)-Feet.Z;
   if(Speed>0){
    float Uphill=(FloorAt(Feet+Dir*46)-Feet.Z)/46.f;
    if(Uphill>1.01||(Rise>FMath::Max(3.f,Speed*Dt*1.12f)&&Rise>24)){
      Speed=0;if(Toast<=0)Say(TEXT("Steilstufe   /   F   Kletterstellung"),1);
    }else if(Uphill<-1.1&&!Running){
      Speed=0;if(Toast<=0)Say(TEXT("Kante   /   F   abklettern"),1);
    }else if(Uphill<-1.1||Rise<-45){Feet=Q+Dir*24;Feet.Z=Earlier.Z;Change(EPhase::Drop);}
    else {Q.Z=FloorAt(Q);Feet=Q;}
   }
   if(Normal(Feet).Z>.78&&Phase==EPhase::Walk&&FMath::Abs(FloorAt(Feet)-Z(Feet))<2)Safe=Feet;
 }
 if(HasRope()&&V3::Dist(FriendPosition,Feet)>920&&V3::Dist(FriendPosition,Feet)>V3::Dist(FriendPosition,Earlier)){
   Feet=Earlier;Speed=0;if(Toast<=0)Say(TEXT("Seil straff    /    G   nachholen"),1);
 }
 if(Linked&&!PartnerWait){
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
 if(!Long&&Feet.X>8000&&Feet.X<12100){
   auto& Side=DidTurn?Back:Way;Side=Feet.Y<0?TEXT("Eis"):TEXT("Fels");
 }
 if(!Long&&!DidTurn&&Near==1&&NearDist<360){DidTurn=true;Say(TEXT("Hochzelt erreicht   /   F   eintreten oder frei zurückkehren"),6);}
 if(Long&&!DidTurn&&DistanceXY(Feet,Stops.Last())<370){DidTurn=true;Peak=5;Say(TEXT("K2   ·   8.611 m     /     Der Rückweg beginnt"),8);Sound(15);}
 if(Hiked&&DistanceXY(Feet,Stops[0])<300&&Phase==EPhase::Walk){Change(EPhase::Finish);Sound(15);}
}
void ASpurWalker::Survey(){
 NearDist=1.e8;
 for(int K=0;K<Stops.Num();K++){
   float D=DistanceXY(Feet,Stops[K]);if(D<NearDist){NearDist=D;Near=K;}
 }
 if(NearDist<385){Peak=FMath::Max(Near,Peak);if(Long&&Near<5)Home=Near;}
 if(!Long){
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
 if(Inside){Hint=Long?TEXT("E  sichern     Z  schlafen     F  hinaus"):TEXT("E  Tagebuch speichern       F  hinaus");return;}
 if(Phase==EPhase::Hang||Phase==EPhase::Slide||Phase==EPhase::Drop){Hint=TEXT("G    Halt suchen");return;}
 if(Invitation){Hint=TEXT("R    Seilanfrage annehmen");return;}
 if(OnWall()){
   Hint=TEXT("LMT / RMT    Gerät setzen      Alt + Klick    Fuß      S    abwärts");
   if(Z(Feet+Face*135)-Feet.Z<123&&Phase==EPhase::Climb)Hint=TEXT("LEERTASTE    über die Kante");
   return;
 }
 if(NearDist<390&&(!Long||Near!=5))Hint=TEXT("F    Zelt betreten");
 if(Long&&!Ladder&&DistanceXY(Feet,V3(39900,-8420,0))<1050)Hint=TEXT("F    Leiter auslegen");
 if(FMath::Abs(Z(Feet+Forward(Heading)*98)-Feet.Z)>93)Hint=TEXT("F    Kletterstellung");
}
