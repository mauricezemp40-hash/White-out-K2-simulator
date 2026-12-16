#include "Surface.h"
#include "Kismet/GameplayStatics.h"
#include "Sound/SoundWave.h"
#include "Sound/SoundAttenuation.h"
#include "Engine/World.h"

void ASpurWalker::Spatial(int Group,V3 Point,float Amp,int PickIndex){
 if(!Veyra||MixLevel<=0||!GetWorld()->AllowAudioPlayback())return;
 int Index=3*Group+(PickIndex<0?FMath::RandRange(0,2):PickIndex%3);
 if(!Audio.IsValidIndex(Index)||!Audio[Index])return;
 if(!MountainAttenuation){
   MountainAttenuation=NewObject<USoundAttenuation>(this);
   auto& A=MountainAttenuation->Attenuation;
   A.bAttenuate=true;A.bSpatialize=true;A.AttenuationShapeExtents=V3(510,0,0);
   A.FalloffDistance=6800;
 }
 UGameplayStatics::PlaySoundAtLocation(this,Audio[Index],Point,Amp*MixLevel,FMath::FRandRange(.89f,1.1f),0,MountainAttenuation);
}
float ASpurWalker::LipWidth(double V)const{
 return 165.+19.*FMath::Cos(.019*V+.2)+7.6*FMath::Sin(.077*V)+6.9*FMath::Cos(.124*V);
}
float ASpurWalker::Deck(V3 P)const{
 double u=P.X-87600,v=P.Y-85000;
 if(FMath::Abs(u)>200||FMath::Abs(v)>.355e3)return -1.e7;
 double a=v-.22*u;
 if(FMath::Abs(a)>310||FMath::Abs(u)>LipWidth(a)+.02)return -1.e7;
 double rim=Sat((FMath::Abs(u)-118.)/75.);
 return 24300+.13*u+.09*v-11*Sat(1.-FMath::Abs(a)/301.)+
   (6.+2.2*FMath::Sin(.095*a+.017*u))*(1.-rim)-rim*6.+1.6*FMath::Sin(.054*u)*FMath::Cos(.043*a);
}
float ASpurWalker::SnowDepth(V3 P)const{
 if(!Veyra||P.X<28600||Slick(P)||Normal(P).Z<.87)return 0;
 if(DistanceXY(P,V3(229000,42000,0))<2180)return 0;
 float Lee=FMath::PerlinNoise2D(FVector2D(P.X*.000177,P.Y*.00031));
 float Veil=FMath::PerlinNoise2D(FVector2D(P.X*.00073,P.Y*.00094));
 float DriftDepth=Sat((Lee+.39*Veil+.08)*2.2);
 float Band=Sat((P.X-27000)/39000.)*(1.-.55*Sat((P.Z-260000)/30000.));
 float Pocket=Sat((.5*Veil+Lee-.06)*3.4);
 float Bed=Sat((Normal(P).Z-.87)*13.);
 float Hollow=Sat(1.-DistanceXY(P,V3(404600,149075,0))/715.);
 float Depth=Band*FMath::Square(DriftDepth)*(16.+12.*Sat((P.Z-42000.)/83000.)+26*Pocket);
 float InBank=0;if(BankType(P.X,P.Y,InBank)==3)Depth=FMath::Max(Depth,InBank*62.f);
 return Bed*FMath::Max(Depth,52*Hollow*Hollow*(3-2*Hollow));
}
int ASpurWalker::FootSurface(V3 P)const{
 if(SnowDepth(P)>7)return 31;
 if(Slick(P))return 28;
 if(P.X<45000&&P.X>25000)return 32;
 if(IceType(P)==3&&(P.X<24000||Normal(P).Z<.88))return 26;
 return 25;
}
void ASpurWalker::WeatherLife(float Dt){
 Powder=FMath::FInterpTo(Powder,Phase==EPhase::Walk&&!Inside?SnowDepth(Feet):0.f,Dt,8.f);
 Shock=FMath::Max(0.f,Shock-Dt*.092f);
 float Accumulation=Inside?-.085f:Storm>.46?.011f+.021f*Storm:-.012f;
 Rime=Sat(Rime+Dt*Accumulation);
 float SnowOnFoot=Inside?0.f:FMath::Max(Rime,Sat(Powder/31.f));
 IceOnBoots=FMath::FInterpConstantTo(IceOnBoots,SnowOnFoot,Dt,SnowOnFoot>IceOnBoots?.61f:Inside?.35f:.064f);
 BreathTimer-=Dt;PulseTimer-=Dt;CrackTimer-=Dt;
 if(Phase==EPhase::Knockout||Phase==EPhase::Finish||Inside)return;
 if(BreathTimer<=0){
    float StressNow=Sat((100-Reserve)*.012+(100-Breath)*.006+.29*Running+.26*OnWall()+Shock*.47);
    if(StressNow>.08)Sound(35,.065+.32*StressNow);
    BreathTimer=3.55-2.27*StressNow;
 }
 if(Shock>.02&&PulseTimer<=0){Sound(36,.56*Shock);PulseTimer=1.05-.42*Shock;}
 if(CrackTimer<=0){
    const int n=FMath::FloorToInt(Age/21.);
    Spatial((n%3==1||Gust>0)?37:34,Feet+Forward(37+137*n)*2370+Up(530),.22+.44*Storm);
    CrackTimer=17+FMath::Abs(FMath::Sin(Age*.027))*17;
 }
 if(!Fragile&&Phase==EPhase::Walk&&Deck(Feet)>Z(Feet)+38){
   if(!Crossed.Contains(TEXT("lid-warn"))){
     Crossed.Add(TEXT("lid-warn"));LastReport=Age;
     Say(TEXT("Hohle Schneedecke   /   C halten oder zurück"),2);Spatial(28,Feet,.81);
   }
   if(!Careful&&Age-LastReport>.54){
     Fragile=true;Crossed.Add(TEXT("lid-failed"));Chip(Feet);Spatial(34,Feet,.91);
     Safe=Land(V3(87600,84530,0));Change(EPhase::Drop);
     if(Linked){Snag=Safe;Tether=505;}
     Say(TEXT("Schneebrücke gebrochen"),1.4);
   }
 }
}
