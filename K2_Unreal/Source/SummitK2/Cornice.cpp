#include "Surface.h"

void ASpurWalker::SnowBank(){
 FForm Bank;
 V3 Last[5]{};
 for(int i=0;i<=32;i++){
    V3 Ray=Forward(i*11.25);
    V3 Ring[5];
    for(int k=0;k<=4;k++){
       float R=13+27*k+6*FMath::Sin(i*PI*.5);
       V3 Ground=Land(Feet+Ray*R);
       Ring[k]=Ground+Up(FMath::Max(-5.,(1.-ClearSnow*.88)*(116.-k*26.+11*FMath::Cos(i*PI*.3125+k))-6.));
       if(i&&k)Bank.Panel(Last[k-1],Last[k],Ring[k],Ring[k-1],FLinearColor(0,.15,.56+k*.1));

    }
    for(int k=0;k<=4;k++)Last[k]=Ring[k];
 }
 Bank.Finish(Drift);
}
void ASpurWalker::Hazard(float Dt){
 if(Entrapped>0){
   Entrapped-=Dt;
   float OldProgress=ClearSnow;
   if(Digging)ClearSnow+=Dt/3.2f;
   if(int(OldProgress*20)!=int(ClearSnow*20))SnowBank();
   if(ClearSnow>=1||Entrapped<=0){
     bool Self=ClearSnow>=1;
     ClearSnow=Entrapped=0;Digging=false;Drift->ClearAllMeshSections();
     if(Self){Say(TEXT("Wieder frei   /   kurz ausruhen"));Health=FMath::Max(1.f,Health-4);Sound(3);}
     else{Health=0;Change(EPhase::Knockout);}
   }
   return;
 }
 Brace-=Dt;
 if(Warn<=0)return;
 float Old=Warn;
 Warn-=Dt;
 if(Warn<=0){Drift->ClearAllMeshSections();return;}
 if(Old>=5&&Warn<5)Sound(23,.8);
 if(Old>=3&&Warn<3&&!Inside&&Phase!=EPhase::Finish&&Phase!=EPhase::Knockout&&DistanceXY(Feet,ReleaseSite)<600){
   if(Brace>0||HasRope()){
      Reserve=FMath::Max(0.f,Reserve-15);Say(TEXT("Schneeschwall gehalten"));Sound(5);
   }else{
      if(GetNetMode()==NM_Standalone&&Phase==EPhase::Walk&&Normal(Feet).Z>.79&&DistanceXY(Feet,ReleaseSite)<390){
        Speed=Warn=ClearSnow=0;Entrapped=18;Scope=false;Impact=1;Wish=V3::ZeroVector;
        Reserve=FMath::Max(0.f,Reserve-21);SnowBank();Sound(14);Say(TEXT("Schneebruch   /   teilweise verschüttet"),1.6);return;
      }
      Health-=13;Change(EPhase::Slide);Say(TEXT("Schneeschwall    /    G   abfangen"));Sound(14);
   }
 }
 if(Warn>5||int(Old*24)==int(Warn*24))return;
 FRandomStream Dice(3287);
 FForm DriftMesh;
 for(int I=0;I<190;I++){
   float Seed=Dice.FRand();
   float T=Sat((5.35-Warn-Seed*.71)*.31);
   V3 P=ReleaseSite+V3(Dice.FRandRange(-665,665),2820-6850*T*T+Dice.FRandRange(-181,181),0);
   float Radius=Dice.FRandRange(10,52)*FMath::Min(1.f,Warn);
   P=Land(P)+Up((1-T)*Dice.FRandRange(0,122));
   V3 A(Radius,0,0),B(0,Radius,0),C(0,0,1.3*Radius);
   DriftMesh.Panel(P-A,P-B,P+C,P+B,FLinearColor(.54,.77,.91));
   DriftMesh.Panel(P+B,P+C,P-B,P+A,FLinearColor(.78,.86,.91));
 }
 DriftMesh.Finish(Drift);
}
