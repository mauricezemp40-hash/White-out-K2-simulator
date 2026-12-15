#include "Surface.h"

void ASpurWalker::Hazard(float Dt){
 Brace-=Dt;
 if(Warn<=0)return;
 float Old=Warn;
 Warn-=Dt;
 if(Warn<=0){Drift->ClearAllMeshSections();return;}
 if(Old>=5&&Warn<5)Sound(23,.8);
 if(Old>=3&&Warn<3&&!Inside&&DistanceXY(Feet,ReleaseSite)<600){
   if(Brace>0||HasRope()){
      Reserve=FMath::Max(0.f,Reserve-15);Say(TEXT("Schneeschwall gehalten"));Sound(5);
   }else{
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
