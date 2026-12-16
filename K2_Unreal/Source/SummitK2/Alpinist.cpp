#include "Surface.h"
#include "Materials/MaterialInstanceDynamic.h"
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
 bool Wall=Second?SecondClimbs:(Remote?PeerWall:OnWall()||Phase==EPhase::Crest||Phase==EPhase::Hang);
 bool Tumble=!Jumping&&!Remote&&!Second&&(Phase==EPhase::Drop||Phase==EPhase::Slide||Phase==EPhase::Knockout);
 bool Own=Veyra&&!Second&&!Remote;
 float S=Remote?PeerSpeed:Second?(Belaying?148:Linked&&!PartnerWait?Speed:0):Speed;
 // Use the clean idle and wall poses as bind references. Walking/running
 // samples from the transfer contain discontinuities; solve the travel cycle in world space.
 int Clip=Wall?4:0;
 bool Ground=!Wall&&!Tumble;
 if(!Second){
   GaitBlend=FMath::FInterpTo(GaitBlend,Ground?Sat(S/107):0.f,Dt,12.f);
   RunBlend=FMath::FInterpTo(RunBlend,Ground?Sat((S-296)/169):0.f,Dt,7.f);
 }
 float Blend=Second?Sat(S/115):GaitBlend;
 float Run=Second?Sat((S-296)/169):RunBlend;
 float Cycle=FMath::Frac(Stride+(Second?.41f:0.f));float Theta=Cycle*2*PI;
 double Frame=FMath::Fmod((Clip==0?Clock:Stride)*30.+(Second?13.:0.),90.);
 int Id=(Clip*91+int(Frame))*18;
 V3 Base=Second?Nina:Feet;
 float H=Second?(Feet-Nina).Rotation().Yaw:Heading;
 float Roll=FMath::Sin(Theta)*Blend*2.3;
 float BendAngle=-(5*Blend+8*Run+FMath::Max(0.f,Lean)*12+Impact*16);
 FQuat Root=FRotator(0,H,0).Quaternion();
 if(Tumble){
   bool Out=Phase==EPhase::Knockout;
   float T=Sat(PhaseTime*(Out?1.66:2.25));
   if(Own){
      const float Turn=Out?Sat((PhaseTime+.05)*1.62):Sat(FallAge*2.64);
      float RollNow=Out?23.f+13*FMath::Sin(RollPhase):Phase==EPhase::Slide?87*FMath::Sin(RollPhase):32*FMath::Sin(RollPhase);
      float Downhill=FallVector.IsNearlyZero()?H:FallVector.Rotation().Yaw;
      Root=FRotator(-Turn*(Out?89:Phase==EPhase::Slide?68:42),H+FMath::FindDeltaAngleDegrees(H,Downhill)*Turn,Turn*RollNow).Quaternion();
      Base+=Up(91.-64*Turn)-Root.RotateVector(Up(91));
   }else Root=FRotator(Out?-86*T:-(22+44*Sat(FallSpeed/1100))*T,H,Out?T*26:42*FMath::Sin(FallAge*7.3)).Quaternion();
   if(!Own)Base+=Up(Out?25*T:18*T);
 }else if(Ground){
   Base+=Up(Blend*(-5-2.9*FMath::Cos(Theta*2))+Run*2.5-Impact*12)+Forward(H+90)*FMath::Sin(Theta)*Blend*2.6;
   Root=FRotator(BendAngle,H+Blend*5*FMath::Cos(Theta),Roll).Quaternion();
   Base+=Up(90)-Root.RotateVector(Up(90));
 }else Base+=Forward(H+90)*(Remote?0:ShiftHip);
 if(Own&&Wall){
    Base-=Face*9;
    if(Phase==EPhase::Hang){
       Root=FRotator(14+FMath::Sin(FallAge*5)*7,Heading,8*FMath::Sin(RollPhase)).Quaternion();
       Base+=Up(92)-Root.RotateVector(Up(92));
    }
 }
 if(Own&&Ground){
    float Fatigue=Sat(1.-Reserve/42.);
    if(Careful)Base-=Up(19);
    Base-=Up(Powder*.82+Fatigue*3.5+KneePain*6*Sat(FMath::Sin(Theta)*(HurtSide==1?-1:1)));
    Base+=Forward(H+90)*KneePain*(HurtSide==1?-4:4);
    Root=Root*FRotator(-Fatigue*11-Powder*.23,0,KneePain*(HurtSide==1?-6:6)).Quaternion();
 }
 FTransform Pose[18];
 for(int I=0;I<18;I++){
   Pose[I].Blend(Motion[Id+I],Motion[Id+I+18],Frame-int(Frame));
   Pose[I].SetTranslation(Base+Root.RotateVector(Pose[I].GetTranslation()));
   Pose[I].SetRotation(Root*Pose[I].GetRotation());
 }
 if(Own&&Ground){
    Pose[3].AddToTranslation(Forward(H+90)*FMath::Sin(Theta-.45)*(.8+Run)*Blend+Up(.92*FMath::Sin(2*Theta-.38)*Blend));
    Pose[1].AddToTranslation(Up(.67*FMath::Sin(Clock*(2.9+Run*2.6))));
 }
 if(Wall&&!Remote&&!Second){
    Pose[3].AddToTranslation(Forward(H+90)*(PackSwing-ShiftHip)*.68);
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
  if(Wall&&Second)continue;
  if(Wall&&!Remote){
    V3 Side=Forward(H+90)*Sign;
    V3 Aim=Hands[I].Held?Hands[I].Contact-Face*12-Up(19):Base+Face*26+Side*34+Up(134+19*FMath::Sin(Clock*4+I));
    if(Bore>0&&I==1)Aim=BoreSpot+BoreNormal*(13+10*(1-Bore))+Up(3*FMath::Sin(Bore*PI*10));
    if(Hands[I].Endurance<35)Aim+=Side*FMath::Sin(Clock*27.)*(35-Hands[I].Endurance)*.052;
    if(Hands[I].Timer>0)Aim-=Face*FMath::Min(19.f,Hands[I].Timer*112.f);
    V3 Shoe=Shoes[I].Held?Shoes[I].Contact-Face*11+Up(8):Base+Face*26+Side*18+Up(21+12*FMath::Sin(Stride*7+I*PI));
    if(Own)WallPose(Pose,I,Aim,Shoe);
    Solve(J,Aim,Side*.89-Face*.63-Up(.74),34,31);
    Pose[J+6].SetTranslation(Pose[J+2].GetLocation());Pose[J+6].SetRotation(Root);
    Solve(J+3,Shoe,Face*.31+Side*.91,41,41);
    if(Own)Pose[J+5].SetRotation(FRotator(Shoes[I].Held?3:-18,H+Sign*6,0).Quaternion());
  }else if(Ground){
    float T=FMath::Frac(Cycle+I*.5f),Stance=.53-.16*Run;
    float U=Sat((T-Stance)/(1-Stance));
    float Progress=T<Stance?T/Stance:1-U*U*(3-2*U);
    float X=(.5-Progress)*Stance*(150+80*Run);
    float Lift=U>0?FMath::Sin(U*PI)*(1.28f-.56f*U)*(12+Run*18+FMath::Max(0.f,Lean)*14):0;
    if(Own){
       if(Careful)Lift*=.68;
       Lift+=Powder*.69*FMath::Sin(U*PI);
       Lift*=1.-.48*LegHurt(I);X*=1.-.46*LegHurt(I);
    }
    auto Origin=Second?Nina:Feet;
    V3 Travel=Forward(H),Side=Forward(H+90)*Sign;
    V3 Plant=Origin+Travel*FMath::Lerp(float(-Sign*8),X,Blend)+Side*(13-3*Blend);
    float Floor=Remote?float(Origin.Z):FloorAt(Plant);
    Plant.Z=Origin.Z+FMath::Clamp(Floor-float(Origin.Z),-35.f,36.f)+11.5+Lift*Blend-(Own?Powder:0);
    if(Own&&Jumping)Plant=Origin+Travel*(I?21:-13)+Side*13+Up(21+Sat((Feet.Z-StartDrop.Z)/38.)*(I?13:8));
    Solve(J+3,Plant,Travel+Side*.09,41,41);
    V3 Surface=Remote||Floor-Z(Plant)>8?V3::UpVector:Normal(Plant);
    FQuat ShoeQ=FQuat::FindBetweenNormals(V3::UpVector,(Surface+Up(.29)).GetSafeNormal())*FRotator(Blend*Lift*(-.71+.84*U),H+Sign*4,0).Quaternion();
    Pose[J+5].SetRotation(ShoeQ);
    float Arm=FMath::Cos(2*PI*T-.21)*(1.-(Own?ArmPain*.64:0));
    V3 Glove=Pose[J].GetLocation()+Side*(6+Run*3+Arm*2)+Travel*(9-Arm*(19+8*Run)+Run*14)-Up(54-Run*13-(1-Arm)*(4+Run*6));
    Solve(J,FMath::Lerp(Pose[J+2].GetLocation(),Glove,double(Blend)),-Travel+Side*.35,34,31);
    if(Own&&((Axes[I]&&Swing[I]>0)||(I==1&&Bottle==1))){
       V3 F=Forward(Look),Across=Forward(Look+90)*Sign;
       float Arc=FMath::Sin(PI*Swing[I]/.28);
       V3 Reach=F*(54+6*Arc-18*Pull[I])+Across*(21+10*Pull[I])+Up(135+9*Arc+28*Pull[I]+4*FMath::Sin(Theta+PI*I)*Blend);
       if(!Axes[I])Reach+=Up(4);
       Solve(J,Base+Reach,-F+Across*.52-Up(.78),34,31);
    }
  }else if(Tumble){
    float Flail=FMath::Sin(FallAge*9+I*PI)*Sat(FallSpeed/350.);
    V3 Arm=Root.RotateVector(V3(21,Sign*(43+9*Flail),-28+33*Flail));
    Solve(J,Pose[J].GetLocation()+Arm,Root.RotateVector(V3(-1,Sign,.1)),34,31);
    Solve(J+3,Pose[J+3].GetLocation()+Root.RotateVector(V3(-15*Flail,Sign*12,-62+12*Flail)),Root.RotateVector(V3(1,Sign*.13,0)),41,41);
  }
 }
 if(Own){
    if(Tumble)LooseBody(Dt,Pose);else FreeLimbs=false;
 }
 for(int I=0;I<18;I++){
   PM* L=Limbs[Remote?I:2*I+int(Second)];
   if(!Remote)L->SetVisibility(!Inside&&(!Second||Linked)&&(Second||!OnWall()||(I!=10&&I!=17)));
   if(Own){
     if((FirstPerson&&!Inspect()&&!Portrait&&(I<4||(Veyra&&(I==4||I==11))))||(OnWall()&&Axes[0]&&I==6)||(OnWall()&&Axes[1]&&I==13)||((I==10||I==17)&&(Axes[I==10?0:1]||!BagOn)))L->SetVisibility(false);
     if(I==3&&!BagOn){
        L->SetVisibility(!Inside&&!Front&&BagBlend<.05);
        Pose[I].SetLocation(BagPos+Up(14));Pose[I].SetRotation(FRotator(0,180,0).Quaternion());
     }
   }
   if(!Second||Linked)L->SetWorldTransform(Pose[I]);
 }
}
void ASpurWalker::Sound(int Type,float Volume){
 if(Veyra){
    if(Type==0||Type==3)Type=25;
    else if(Type==12)Type=26;
    else if(Type==1)Type=27;
    else if(Type==2||Type==9)Type=28;
    else if(Type==4||Type==6||Type==10)Type=30;
 }
 int K=Type*3+FMath::RandRange(0,2);
 if(Audio.IsValidIndex(K)&&Audio[K])UGameplayStatics::PlaySound2D(this,Audio[K],Volume*MixLevel*(Entrapped>0?.47:1.),FMath::FRandRange(.92,1.08)*(Entrapped>0?.76:1.));
}
void ASpurWalker::Effects(float Dt){
 FForm Rope;
 if(Veyra&&!Front){VeyraGear(Rope);RenderLife(Rope);}
 RenderGear(Rope);PathLength=0;
 if(HasRope()){
   TArray<V3> Path;RopeNodes(Path);
   for(int k=1;k<Path.Num();k++){
     V3 A=Path[k-1],B=Path[k];PathLength+=V3::Dist(A,B);
     if(FirstPerson&&!Inspect()&&!Portrait&&k==Path.Num()-1){
       B-=Face*10+Up(5);
       B+=Forward(Heading+90)*8;
     }
     V3 Last=A;float Slack=(1-Tension)*FMath::Clamp(float((LateCatch?.21:.105)*V3::Dist(A,B)),1.f,60.f);
     for(int J=1;J<=14;J++){
       double T=J/14.;V3 Next=FMath::Lerp(A,B,T)-Up(Slack*4*T*(1-T));Next.Z=FMath::Max(Next.Z,FloorAt(Next)+3.);
       Rope.Rod(Last,Next,1.39,FLinearColor(.98,.137,.018));Last=Next;
     }
   }
 }
 Rope.Finish(Cord);
 if(!Inside&&Phase==EPhase::Walk&&Speed>20&&int(Stride*2)!=NextStep&&DistanceXY(Feet,LastPrint)>32){
   NextStep=int(Stride*2);
   if(Veyra){PlumeStart=Clock;PlumeOrigin=Feet+Forward(Heading+90)*(StepCount%2?-12:12);PlumeDepth=Powder;PlumeDir=Forward(Heading);}
   LastPrint=Feet;StepCount++;Tracks.Add(Feet+Forward(Heading+90)*(StepCount%2?12:-12));Tracks.Add(Forward(Heading));
   if(Tracks.Num()>152)Tracks.RemoveAt(0,2);
   FForm Tread;
   for(int I=0;I<Tracks.Num();I+=2){
     auto X=Tracks[I+1]*15,Y=(Tracks[I+1]^V3::UpVector)*5;
     auto Pt=[&](V3 D){return Land(Tracks[I]+D)+Up(Veyra?.69:1.7);};
     // Alternating lugs, waist, heel and crampon punctures. Don't
     // paste a snow tread across a metal ladder or moving meltwater.
     if(Veyra&&(RailFloor(Tracks[I])>-1.e6||River(Tracks[I])>.17))continue;
     if(Veyra&&(!Fragile&&Deck(Tracks[I])>Z(Tracks[I])))continue;
     bool Glass=Veyra&&Slick(Tracks[I]);
     FLinearColor Toe=Glass?FLinearColor(.42,.58,.62):FLinearColor(.169,.238,.306);
     if(Veyra)Toe=Glass?FLinearColor(.013,.82,.61):FLinearColor(.011,.11,.37);
     for(int J=0;J<7;++J){
       V3 T=X*(-.99+.289*J);
       double Width=J<2?.85:J==2?.60:J==6?.81:1.;
       for(int S:{-1,1}){
          V3 In=T+Y*S*.04,Out=T+Y*Width*S-X*.079;
          if(!Glass)Tread.Panel(Pt(In),Pt(In+X*.16),Pt(Out+X*.176),Pt(Out),Toe);
          if(J%2==0){
             V3 P=Out+Y*(S*.18)+X*.097;
             Tread.Panel(Pt(P-X*.088),Pt(P+Y*.12),Pt(P+X*.088),Pt(P-Y*.12),Toe*.63);
          }
       }
     }
      float Depth=Veyra?SnowDepth(Tracks[I]):0;
      if(Depth>2){
         float Bowl=Sat((Depth-3)/40);
         for(int J=0;J<16;J++){
           auto Rim=[&](int Index,double Scale){
             double Arc=Index*PI/8;
             double offset=I*12.16+Arc*5.;
             double stagger=1.+.135*FMath::Sin(offset)+.089*FMath::Cos(Arc*3+I);
             return Pt((X*(1.16*FMath::Cos(Arc))+Y*((1.36+.17*FMath::Cos(Arc))*FMath::Sin(Arc)))*Scale*stagger);
           };
           V3 A=Rim(J,1),B=Rim(J+1,1);
           V3 U=Rim(J,1.12+.3*Bowl)+Up(1.2+Bowl*(4+1.7*FMath::Cos(J*2.14)));
           V3 V=Rim(J+1,1.12+.3*Bowl)+Up(1.2+Bowl*(4+1.7*FMath::Cos((J+1)*2.14)));
           if((J+I*3)%9==3)continue;
           Tread.Panel(A,B,V,U,FLinearColor(.009,.07,.55));
           Tread.Panel(U,V,Rim(J+1,1.73),Rim(J,1.73),FLinearColor(.01,.04,.87));
         }
         for(int J:{-1,1})for(int K=0;K<5;K++){
            V3 O=X*(-.98+K*.38),D=X*.38;
            V3 A=Pt(O+Y*J),B=Pt(O+D+Y*J);
            V3 CrestLine=Y*J*.39+Up(1.3+FMath::Sin(K*.87));
            Tread.Panel(A,B,B+CrestLine,A+CrestLine,FLinearColor(.008,.04,.53));
            Tread.Panel(A+CrestLine,B+CrestLine,B+Y*J*.89,A+Y*J*.89,FLinearColor(.006,.02,.78));
         }
       }
   }
   if(Veyra)for(auto& NormalV:Tread.N){
      if(NormalV.Z<0)NormalV=-NormalV;
      NormalV=(NormalV+Up(.52)).GetSafeNormal();
   }
   Tread.Finish(Prints);
   if(Veyra){
      int Layer=FootSurface(Feet);
      Spatial(Layer,Feet,(Running?.63:.42)*(1.-.21*LegHurt(StepCount%2)));
      if(Powder>22)Spatial(31,PlumeOrigin,.17+.17*PlumeDepth/51.);
      if(Layer==28||Layer==26||Layer==31)Spatial(25,Feet,.16);
      if(BagOn&&StepCount%3==1)Sound(33,Running?.21:.12);
   }else Sound(Normal(Feet).Z<.88?12:(Long&&Feet.Y>0?3:0),Running?.52:.33);
 }
 Lamp->SetVisibility(Light); Lamp->SetIntensity(Inside?785:28500);Lamp->SetWorldLocationAndRotation(Inside?Feet+Up(92):Feet+Up(166)+Forward(Heading)*34,FRotator(Pitch-(Inside?5:14),Look,0));
 Beacon->SetWorldLocation(Inside?Feet+V3(-132,79,89):Stops[Near]+(Near==0?V3(-370,-305,90):V3(165,-418,90)));
 Beacon->SetIntensity(Inside?1100.f+50.f*FMath::Sin(Clock*2):460.f);
 Bounce->SetWorldLocation(Inside?Feet+V3(-47,-26,96):Feet+Up(234)-Forward(Look+26)*173);
 Bounce->SetIntensity(Inside?450.f:((Hour>5&&Hour<19)?(Veyra?9160.f:29300.f):8200.f));
 if(SoundTimer<=0){Sound(22,(Inside?.35:1)*(.045+Wind/430));SoundTimer=2.15;}
 SoundTimer-=Dt;
 // Wind is a speed. Integrating it keeps each suspended crystal
 // continuous through a gust, including during long expeditions.
 BlownDistance+=Dt*(23+Wind*7);
 if((FootTime-=Dt)>0)return;
 FootTime=.034;
 FForm Dust,Haze;
 auto Wrap=[](double A,double Range){return A-Range*FMath::FloorToDouble(.5+A/Range);};
 if(!Inside)for(int I=0;I<int(3+830*Storm);I++){
    double A=Wrap(I*341.11+BlownDistance*(.76+(I%41)*.012)-Feet.Y,1740.);
    double B=Wrap(I*677.23+Clock*42.-Feet.X+16*FMath::Sin(Clock*2.+I),1630.);
    double C=Wrap(I*237.551-Clock*(89.+I%71)-Feet.Z,860.)+220;
    V3 P=Feet+V3(B,A,C);if(C<-15)continue;
    double W=.63+I%3*.35;
    Dust.Panel(P,P+Up(W),P+V3(0,W+Storm*6,-W*2),P+V3(.3,Storm*6,-W*2),FLinearColor(.93,.97,1));
 }
 if(Veyra&&!Inside&&!Front&&Wind>15){
    float BlowNow=Sat((Wind-15)/28.);
    V3 F=Forward(Look),Side=V3::UpVector^F;
    for(int i=0;i<36;++i){
       double A=Wrap(i*451.11+BlownDistance*(.97+(i%11)*.031)-Feet.Y,4280.);
       double B=Wrap(i*677.23+.16*BlownDistance-Feet.X,3960.);
       V3 P=Feet+V3(B,A,0);
       if(((P-Feet)|F)<164||FMath::Abs((P-Feet)|Side)>2310)continue;
       P=Land(P);
       if(FMath::Abs(P.Z-Feet.Z)>1300||Normal(P).Z<.64||P.Z<0)continue;
       double radius=98.+i*13%174;
       float alpha=BlowNow*Sat(1.-FMath::Max(FMath::Abs(A),FMath::Abs(B))/2010.)*(.41+.24*FMath::Sin(Clock*1.8+i));
       Billow(Haze,P+Up(14+32*FMath::Sin(Clock*1.9+i)),radius,alpha,(i*31%101)*.01);
    }
 }
 if(SpindriftCloud&&(Haze.P.Num()||SpindriftCloud->GetNumSections()))Haze.Finish(SpindriftCloud);
 Dust.Finish(Flakes);
}
float ASpurWalker::WindAt(float When)const{
 float W=When/(Long?81.f:39.f)+(Veyra?DayPhase:0.f);
 return Sat(.48-.43*FMath::Cos(W)+.136*FMath::Sin(W*.51)+.072*FMath::Sin(W*2.73f));
}
void ASpurWalker::WeatherTick(float Dt){
 Hour=FMath::Fmod(Hour+Dt*(Long?.0035f:.013f),24.f);
 float Wave=WindAt(Clock);
 Storm=Weather==1?0:Weather==2?.92:Weather==3?.28:Sat((Wave-.48)*1.7);
 if(Veyra&&SpindriftTimer>0&&Weather==0)
    Storm=FMath::Max(Storm,Sat(SpindriftTimer*.42)*Sat((10-SpindriftTimer)*.54)*.93f);
 float Cover=Sat((Z(Feet+V3(520,-720,0))-Feet.Z-90)/510.);
 Wind=(11+30*Storm+6*FMath::Sin(Clock*.43)+12*Sat(Feet.Z/346100.)+23*FMath::Exp(-FMath::Square((Feet.X-11200)/1500.)))*(Inside?.06:1-Cover*.54f);
 if(LastLight>=0&&Clock-LastLight<.28)return;
 LastLight=Clock;
 float Day=Front?.91:Sat(.24+FMath::Sin((Hour-6)*PI/12)*1.25);
 if(SkyShell)SkyShell->SetWorldLocation(Feet);
 for(auto* M:{Ridge.Get(),Overcast.Get()})if(M){
   M->SetScalarParameterValue(TEXT("Sunlight"),Day);
   M->SetScalarParameterValue(TEXT("Squall"),Storm);
 }
 if(Textile)Textile->SetScalarParameterValue(TEXT("Rime"),Rime);
 if(Overcast)Overcast->SetScalarParameterValue(TEXT("HourAngle"),Hour);
 if(Sun){
  auto* L=Sun->GetComponentByClass<UDirectionalLightComponent>();
  Sun->SetActorRotation(FRotator(Veyra?7-Day*48:Front?-32:-19-Day*27,Veyra?54+(Hour-8)*8:Front?154:-76+(Hour-7)*8,0));
  L->SetIntensity((.67+Day*6.22)*(1-.66*Storm));
  FLinearColor Key=FMath::Lerp(FLinearColor(.47,.66,1),FLinearColor(1,.885,.756),Day);
  if(Veyra){
     Key=FMath::Lerp(FLinearColor(.52,.68,1.),FLinearColor(1.,.942,.908),Day);
     Key=FMath::Lerp(Key,FLinearColor(1.,.512,.247),Sat(1.-FMath::Abs(Day-.41)/.34)*(1.-Storm)*.78f);
  }
  L->SetLightColor(Key);
 }
 if(Fog){
  auto* F=Fog->GetComponent();
  F->SetFogCutoffDistance(Veyra?3100000.f:0.f);
  Fog->SetActorLocation(Feet-Up(1700));F->SetFogDensity((Veyra?.00073:Front?.00038:.00058)+Storm*.037);
  F->SetFogHeightFalloff(.005+Storm*.10);F->SetStartDistance(350+1100*(1-Storm));
  F->SetFogInscatteringColor(FLinearColor(.46,.59,.76)*(.145f+Day*.58f));
  if(Veyra){
     float White=Sat((Storm-.36f)/.57f);
     F->SetFogDensity(.00035f+Storm*Storm*.016f+White*White*.142f);
     F->SetFogHeightFalloff(.003+Storm*.012);
     F->SetStartDistance(172+640*(1-Storm));
     F->SetFogInscatteringColor(FMath::Lerp(FLinearColor(.316,.472,.711),FLinearColor(.64,.71,.79),White)*(.11f+Day*.62f));
  }
 }
}
