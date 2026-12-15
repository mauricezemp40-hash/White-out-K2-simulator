#include "Surface.h"

// Four chains with a driven root at each hip/shoulder. Seed the first
// free frame from the last displayed pose so loss of contact has momentum.
void ASpurWalker::LooseBody(float Dt,FTransform* Pose){
 int Count=FMath::Clamp(FMath::CeilToInt(Dt*120),1,12);
 double StepSize=Dt/Count;
 bool Rest=Phase==EPhase::Knockout;
 for(int limb=0;limb<4;limb++){
   int B=4+(limb/2)*7+(limb%2)*3;
   int K=2*limb;
   double L=limb%2?41:34,L2=limb%2?41:31;
   V3 Root=Pose[B].GetLocation();
   if(!FreeLimbs){
      for(int k=0;k<2;k++){
        V3 Prev=Limbs[2*(B+k+1)]->GetComponentLocation();
        Joint[K+k]=DistanceXY(Prev,Root)<135&&FMath::Abs(Prev.Z-Root.Z)<135?Prev:Pose[B+k+1].GetLocation();
        JointVelocity[K+k]=Velocity3D*.52+Forward(Heading+(limb>1?70:-70))*44;
      }
   }
   auto& A=Joint[K];auto& C=Joint[K+1];
   V3 Bend=Pose[B+1].GetLocation(),Hand=Pose[B+2].GetLocation();
   for(int j=0;j<Count;j++){
     V3 X=A,Y=C;
     for(int m=0;m<2;m++){
        V3& Point=Joint[K+m];V3& SpeedNow=JointVelocity[K+m];
        V3 Motor=((m?Hand:Bend)-Point)*(Rest?5.:24.);
        SpeedNow+=(Motor-Up(820))*StepSize;
        Point+=SpeedNow*StepSize;
     }
     for(int loop=0;loop<5;loop++){
        A=Root+(A-Root).GetSafeNormal()*L;
        V3 Delta=C-A;
        V3 Push=Delta.GetSafeNormal()*(Delta.Size()-L2);
        A+=Push*.32;C-=Push*.68;
        for(int k=0;k<2;k++){
           V3& Point=Joint[K+k];
           double Floor=FloorAt(Point)+8;
           if(Floor>Point.Z)Point+=Normal(Point)*FMath::Min(11.,Floor-Point.Z);
        }
     }
     double Damping=FMath::Exp(-StepSize*(Rest?12.:3.7));
     double Rate=Damping/FMath::Max(.0001,StepSize);
     JointVelocity[K]=((A-X)*Rate).GetClampedToMaxSize(1250.);
     JointVelocity[K+1]=((C-Y)*Rate).GetClampedToMaxSize(1250.);
   }
   for(int k=0;k<2;k++){
      V3 Old=Pose[B+k+1].GetLocation()-Pose[B+k].GetLocation();
      V3 Axis=k?C-A:A-Root;
      if(!Old.IsNearlyZero()&&!Axis.IsNearlyZero()){
        FQuat Turn=FQuat::FindBetweenNormals(Old.GetSafeNormal(),Axis.GetSafeNormal());
        Pose[B+k].SetRotation(Turn*Pose[B+k].GetRotation());
        if(k)Pose[B+2].SetRotation(Turn*Pose[B+2].GetRotation());
      }
   }
   Pose[B+1].SetLocation(A);Pose[B+2].SetLocation(C);
 }
 FreeLimbs=true;
}
