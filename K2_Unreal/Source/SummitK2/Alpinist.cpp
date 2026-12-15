#include "Surface.h"
#include "Serialization/MemoryReader.h"
#include "Components/SpotLightComponent.h"
#include "Components/PointLightComponent.h"
#include "Engine/DirectionalLight.h"
#include "Engine/ExponentialHeightFog.h"
#include "Components/DirectionalLightComponent.h"
#include "Components/ExponentialHeightFogComponent.h"
#include "Kismet/GameplayStatics.h"
#include "Sound/SoundWave.h"

void ASpurWalker::LoadBody(){
 TArray<uint8> Raw;
 if(!FFileHelper::LoadFileToArray(Raw,*(TourDir()/TEXT("Alpinist.bytes")))){UE_LOG(LogTemp,Fatal,TEXT("Body missing"));return;}
 FMemoryReader R(Raw);
 for(int I=0;I<18;I++){
  int N,T;R<<N<<T;check(N>0&&N<20000&&T<160000);
  FForm B;TArray<bool> Shell;
  for(int K=0;K<N;K++){
   float A[10];R.Serialize(A,40);
   B.Vertex({A[0],A[1],A[2]},{A[3],A[4],A[5]},FLinearColor::FromSRGBColor(FColor(A[6]*255,A[7]*255,A[8]*255)));
   Shell.Add(A[9]>.88);
   B.C.Last()=FMath::Lerp(B.C.Last(),FLinearColor(A[6],A[7],A[8]),.28f);
  }
  B.Tri.SetNumUninitialized(T);R.Serialize(B.Tri.GetData(),T*4);
  auto* One=Piece();B.Finish(One);Limbs.Add(One);
  if(!Remote){
   for(int K=0;K<N;K++)if(Shell[K]){float Q=B.C[K].R;B.C[K]=FLinearColor(.025*Q,.25*Q,.68*Q);}
   auto* Two=Piece();B.Finish(Two);Limbs.Add(Two);
  }
 }
 for(int I=0;I<5*91*18;I++){float A[7];R.Serialize(A,28);Motion.Emplace(FQuat(A[3],A[4],A[5],A[6]).GetNormalized(),V3(A[0],A[1],A[2]));}
 check(R.AtEnd());
}
void ASpurWalker::Animate(float Dt,bool Second){
 bool Wall=Second?false:(Remote?PeerWall:OnWall()||Phase==EPhase::Crest||Phase==EPhase::Hang);
 bool Tumble=!Remote&&!Second&&(Phase==EPhase::Drop||Phase==EPhase::Slide||Phase==EPhase::Knockout);
 float S=Remote?PeerSpeed:Second?(Linked&&!PartnerWait?Speed:0):Speed;
 int Clip=Wall?4:Tumble?3:S>332?2:S>12?1:0;
 double Frame=FMath::Fmod((Clip==0?Clock:Stride)*30.+(Second?13.:0.),90.);
 int Id=(Clip*91+int(Frame))*18;
 V3 Base=Second?Nina:Feet;
 float H=Second?(Feet-Nina).Rotation().Yaw:Heading;
 FQuat Root=FRotator(Tumble?-FMath::Min(83.f,PhaseTime*167):0,H,Tumble?FMath::Min(72.f,PhaseTime*130):0).Quaternion();
 if(Tumble) Base+=Up(FMath::Min(34.f,PhaseTime*70));
 FTransform Pose[18];
 for(int I=0;I<18;I++){
   Pose[I].Blend(Motion[Id+I],Motion[Id+I+18],Frame-int(Frame));
   Pose[I].SetTranslation(Base+Root.RotateVector(Pose[I].GetTranslation()));
   Pose[I].SetRotation(Root*Pose[I].GetRotation());
 }
 auto Solve=[&](int I,V3 Target,V3 Bend,float A,float B){
   V3 Anchor=Pose[I].GetLocation(),D=Target-Anchor;double L=FMath::Clamp(D.Size(),double(FMath::Abs(A-B)+1),double(A+B-.01));
   D=D.GetSafeNormal();double M=(L*L+A*A-B*B)/(2*L);
   V3 Mid=Anchor+D*M+V3::VectorPlaneProject(Bend,D).GetSafeNormal()*FMath::Sqrt(FMath::Max(0.,A*A-M*M));
   V3 End=Anchor+D*L;
   auto Orient=[&](int Bone,V3 Axis){FQuat Q=Pose[Bone].GetRotation();Pose[Bone].SetRotation(FQuat::FindBetweenNormals(Q.RotateVector(-V3::UpVector),Axis.GetSafeNormal())*Q);};
   Orient(I,Mid-Anchor);Orient(I+1,End-Mid);Pose[I+1].SetTranslation(Mid);Pose[I+2].SetTranslation(End);
 };
 for(int I=0;I<2;I++){
  int J=4+7*I; double Sign=I==0?-1.:1.;
  if(Wall&&!Remote){
    V3 Side=Forward(H+90)*Sign;
    V3 Aim=Hands[I].Held?Hands[I].Contact-Face*9:Base+Face*26+Side*34+Up(134+19*FMath::Sin(Clock*4+I));
    if(Hands[I].Timer>0)Aim-=Face*FMath::Min(19.f,Hands[I].Timer*112.f);
    Solve(J,Aim,Side-Face*.55-Up(.7),34,31);
    Pose[J+6].SetTranslation(Pose[J+2].GetLocation());Pose[J+6].SetRotation(Root);
    Solve(J+3,Shoes[I].Held?Shoes[I].Contact:Base+Face*26+Side*18+Up(21+12*FMath::Sin(Stride*7+I*PI)),Face+Side*.32,41,41);
  }else if(!Tumble&&!Wall&&!Remote){
    auto Shoe=Pose[J+5].GetLocation();
    float Delta=FMath::Clamp(Z(Shoe)-float(Base.Z),-16.f,22.f);
    Solve(J+3,Shoe+Up(Delta),Forward(H),41,41);
    if(S<12)Pose[J+5].SetRotation(FQuat::FindBetweenNormals(V3::UpVector,Normal(Shoe))*Root);
  }
 }
 for(int I=0;I<18;I++){
   PM* L=Limbs[Remote?I:2*I+int(Second)];
   if(!Remote)L->SetVisibility(!Inside&&(!Second||Linked));
   if(!Second||Linked)L->SetWorldTransform(Pose[I]);
 }
}
void ASpurWalker::Sound(int Type,float Volume){
 int K=Type*3+FMath::RandRange(0,2);
 if(Audio.IsValidIndex(K)&&Audio[K])UGameplayStatics::PlaySound2D(this,Audio[K],Volume,FMath::FRandRange(.92,1.08));
}
void ASpurWalker::Effects(float Dt){
 FForm Rope;
 if(HasRope()){
   V3 A=Feet+Up(99),B=(RopeMate?V3(RopeMate->PeerFeet):Nina)+Up(99);
   V3 Last=A; float Slack=FMath::Clamp(float((700-(A-B).Size())*.21),1.f,70.f);
   for(int J=1;J<=18;J++){
     double T=J/18.;V3 Next=FMath::Lerp(A,B,T)-Up(Slack*4*T*(1-T));Next.Z=FMath::Max(Next.Z,Z(Next)+6.);
     Rope.Rod(Last,Next,1.45,FLinearColor(.9,.12,.018));Last=Next;
   }
 }
 Rope.Finish(Cord);
 if(Phase==EPhase::Walk&&DistanceXY(Feet,LastPrint)>FMath::Clamp(Speed*.19f,44.f,89.f)){
   LastPrint=Feet;StepCount++;Tracks.Add(Feet+Forward(Heading+90)*(StepCount%2?12:-12));Tracks.Add(Forward(Heading));
   if(Tracks.Num()>152)Tracks.RemoveAt(0,2);
   FForm Marks;
   for(int I=0;I<Tracks.Num();I+=2){
     auto X=Tracks[I+1]*15,Y=(Tracks[I+1]^V3::UpVector)*5;
     auto Pt=[&](V3 D){return Land(Tracks[I]+D)+Up(1.7);};
     Marks.Panel(Pt(-X-Y),Pt(X-Y),Pt(X+Y),Pt(-X+Y),FLinearColor(.25,.36,.47));
   }
   Marks.Finish(Prints);Sound(Normal(Feet).Z<.88?12:(Long&&Feet.Y>0?3:0),Running?.52:.33);
 }
 Lamp->SetVisibility(Light); Lamp->SetIntensity(Inside?785:28500);Lamp->SetWorldLocationAndRotation(Inside?Feet+Up(92):Feet+Up(166)+Forward(Heading)*34,FRotator(Pitch-(Inside?5:14),Look,0));
 Beacon->SetWorldLocation(Inside?Feet+V3(-132,79,89):Stops[Near]+(Near==0?V3(-370,-305,90):V3(190,-287,90)));
 Beacon->SetIntensity(Inside?1100.f+50.f*FMath::Sin(Clock*2):460.f);
 Bounce->SetWorldLocation(Inside?Feet+V3(-47,-26,96):Feet+Up(234)-Forward(Look+26)*173);
 Bounce->SetIntensity(Inside?450.f:((Hour>5&&Hour<19)?16200.f:7200.f));
 if(SoundTimer<=0){Sound(22,(Inside?.35:1)*(.045+Wind/430));SoundTimer=2.15;}
 SoundTimer-=Dt;
 if((FootTime-=Dt)>0)return;
 FootTime=.034;
 FForm Dust;
 for(int I=0;I<int(44+520*Storm);I++){
  double A=FMath::Fmod(I*341.11+Clock*(23+Wind*7),1740.)-870;
  double B=FMath::Fmod(I*677.23+Clock*42,1630.)-815;
  double C=650-FMath::Fmod(I*237.551+Clock*(89+I%71),860.);
  V3 P=Feet+V3(B,A,C);if(C<-15)continue;
  double W=1.1+I%3*.36;
  Dust.Panel(P,P+Up(W),P+V3(0,W+Storm*6,-W*2),P+V3(.3,Storm*6,-W*2),FLinearColor(.93,.97,1));
 }
 Dust.Finish(Flakes);
}
void ASpurWalker::WeatherTick(float Dt){
 Hour=FMath::Fmod(Hour+Dt*(Long?.0035f:.013f),24.f);
 float Wave=.5-.5*FMath::Cos(Clock*.027);
 Storm=Weather==1?0:Weather==2?.92:Weather==3?.28:Sat((Wave-.48)*1.7);
 Wind=(11+30*Storm+6*FMath::Sin(Clock*.43)+12*Sat(Feet.Z/100000.)+23*FMath::Exp(-FMath::Square((Feet.X-11200)/1500.)))*(Inside?.06:1);
 if(LastLight>=0&&Clock-LastLight<.28)return;
 LastLight=Clock;
 float Day=Sat(.24+FMath::Sin((Hour-6)*PI/12)*1.25);
 if(Sun){
  auto* L=Sun->GetComponentByClass<UDirectionalLightComponent>();
  Sun->SetActorRotation(FRotator(-16-Day*29,-44+(Hour-7)*8,0));
  L->SetIntensity((.73+Day*6.94)*(1-.66*Storm));
  L->SetLightColor(FMath::Lerp(FLinearColor(.47,.66,1),FLinearColor(1,.94,.88),Day));
 }
 if(Fog){
  auto* F=Fog->GetComponent();
  Fog->SetActorLocation(Feet-Up(1700));F->SetFogDensity(.00062+Storm*.053);
  F->SetFogHeightFalloff(.012+Storm*.10);F->SetStartDistance(350+1100*(1-Storm));
  F->SetFogInscatteringColor(FLinearColor(.46,.59,.76)*(.145f+Day*.58f));
 }
}
