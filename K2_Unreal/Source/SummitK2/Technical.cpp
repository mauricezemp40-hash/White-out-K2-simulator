#include "Relief.h"

namespace {
using Ink=FLinearColor;
const Ink Rubber(.013,.019,.024),Graphite(.035,.051,.061),Rib(.078,.099,.115),Silver(.47,.54,.59),Cut(.162,.201,.235),Ember(.96,.155,.011);
double Ease01(double x){x=Sat(x);return x*x*(3-2*x);}
void Cushion(FForm& G,V3 P,V3 X,V3 Y,V3 Z,Ink C,int n=12){
 // Elliptical volumes with continuous normals for the glove and boot panels.
 X=X.GetSafeNormal()*FMath::Max(0.08,X.Size());
 if(((X^Y)|Z)<0)Y=-Y;
 for(int i=0;i<=6;i++){
   double V=(i-3)*PI/6.;
   for(int j=0;j<=n;j++){
      double U=j*2*PI/n;
      V3 A=X*(FMath::Cos(U)*FMath::Cos(V)),B=Y*(FMath::Sin(U)*FMath::Cos(V)),D=Z*FMath::Sin(V);
      V3 N=(A/X.SizeSquared()+B/Y.SizeSquared()+D/Z.SizeSquared()).GetSafeNormal();
      int k=G.Vertex(P+A+B+D,N,C);
      if(i&&j)G.Quad(k-n-2,k-n-1,k,k-1);
   }
 }
}
}

void ASpurWalker::WallPose(FTransform* Pose,int I,V3& Aim,V3& Shoe){
 double Sign=I?1:-1;
 V3 X=Face.GetSafeNormal2D(),Y=Forward(Heading+90)*Sign;
 if(X.IsNearlyZero())X=Forward(Heading);
 int J=4+7*I;
 double Free=FMath::Sin(2.15*Clock+I)*1.5;
 V3 Start=Pose[J].GetLocation();
 if(Phase==EPhase::Hang){
    V3 Line=(Snag-Feet).GetSafeNormal();
    double Reach=25+12*FMath::Sin(FallAge*4+I);
    Shoe=Feet+X*Reach+Y*24+Up(16+I*11);
    for(int k=0;k<17&&Z(Shoe+X*26)>Shoe.Z-10;k++)Shoe-=X*4;
    Aim=Feet+Up(100)+Line*(I?43:24)+Y*(I?8:13);
    if(Line.Z<.3)Aim=Feet-X*7+Y*21+Up(119+12*I);
    return;
 }
 if(Phase==EPhase::Crest){
    double u=Sat(PhaseTime/.79);
    Shoe=FMath::Lerp(Feet-X*17+Y*21+Up(12+I*27),To+Y*13+Up(13),Ease01(u*1.55-.48*I));
    Aim=FMath::Lerp(To+Y*22+Up(8),Feet+Y*31+Up(85),Ease01(u));
    return;
 }
 if(Shoes[I].Held){
    double f=Ease01(1-StepBlend[I]/.245);
    V3 T=FMath::Lerp(AnkleStart[I],Shoes[I].Contact,f);
    Shoe=T-X*(26+13*FMath::Sin(f*PI))+Up(7+10*FMath::Sin(f*PI));
 }else Shoe=Feet-X*5+Y*18+Up(11+I*6+Free);
 // The tool geometry and limb solver share a single wrist. The buried tip
 // is the fixed end. Limit extension by turning the shaft toward the shoulder.
 V3 Tip=Hands[I].Contact;
 V3 Rest=Feet+X*13+Y*34+Up(148+Free);
 V3 Target=Rest+X*12-Y*10-Up(6);
 bool Loaded=Hands[I].Held||Retreat[I]>0;
 if(!Loaded)Rest+=Y*(Sat((36.-Hands[I].Endurance)/33.)*FMath::Sin(Clock*24+I)*1.4);
 if(!Loaded)Tip=Target;
 double Unseat=Retreat[I]>0?Ease01((.14-Retreat[I])/.14):0;
 double TipRoll=Retreat[I]>.14?Ease01((.235-Retreat[I])/.095):0;
 double Windup=Blow[I]>0?Ease01(Blow[I]/.135):Ease01(Pull[I]*4.2);
 if(Retreat[I]>0)Windup=0;
 V3 Head=Loaded?Tip-X*15+Y*(9+TipRoll*2)+Up(5-TipRoll*3):Rest;
 if(Retreat[I]>0){
   Tip=FMath::Lerp(Tip,Target-X*9-Up(9),Unseat);
   Head=FMath::Lerp(Head,Rest-X*9-Up(9),Unseat);
 }
 V3 Raised=Feet-X*(5+FMath::Min(.5f,Stroke[I])*7)+Y*21+Up(149+Free);
 if(Loaded&&Retreat[I]<=0&&Blow[I]<=0){
    // Keep the tip buried under tension until the player releases.
    Head+=Y*(2.1*Windup)-Up(2*Windup); Windup=0;
 }
 if(Blow[I]>.135f)Raised=Rest-X*9-Up(9);
 if(Blow[I]>0&&Blow[I]<=.135&& !Loaded){
    V3 Q;
    if(TraceIce(Feet+Y*24,Feet.Z+151,Q)){Tip=Q;Head=Tip-X*15+Y*9+Up(5);}
    double u=1-Blow[I]/.135;
    Raised=FMath::Lerp(Rest-X*9-Up(9),Raised,Ease01(u*3.))+Up(16*FMath::Sin(PI*u));
 }
 Head=FMath::Lerp(Head,Raised,Windup);
 Tip=FMath::Lerp(Tip,Raised+X*13-Y*12+Up(5),Windup);
 // Solve the point of the actual rigid Blender model about the wrist.
 // The tip is (18,0,32.0444) cm in local space. Clamp excessive reach
 // with a shoulder/hand sphere intersection before solving the elbow.
 constexpr double SpanTool=36.7539;
 V3 Arm=-Up(36)+X*(-5+14*Windup)+Y*4;
 V3 WristDir=(Head+Arm-Tip).GetSafeNormal();
 const V3 ToArm=Start-Tip;
 const double Span=ToArm.Size();
 if(Span>100.99){
    // On a roll-over no valid pose can reach the previous grip.
    // Lift the tool clear rather than enlarging it through the bank.
    Tip=Start-ToArm.GetSafeNormal()*100.99;
 }
 Aim=Tip+WristDir*SpanTool;
 if(V3::DistSquared(Start,Aim)>64.8*64.8){
    const double Length=V3::Dist(Start,Tip);
    const V3 n=(Start-Tip)/Length;
    const double proj=FMath::Clamp((SpanTool*SpanTool+Length*Length-64.8*64.8)/(2*Length),-SpanTool,SpanTool);
    V3 pole=V3::VectorPlaneProject(WristDir,n).GetSafeNormal();
    if(pole.IsNearlyZero())pole=V3::VectorPlaneProject(Y,n).GetSafeNormal();
    Aim=Tip+n*proj+pole*FMath::Sqrt(FMath::Max(0.,SpanTool*SpanTool-proj*proj));
 }
 if((I==1&&Drill)||!Axes[I]){
    Aim=Feet-X*3+Y*31+Up(94);
    if(Drill&&I==1&&Bore>0){
       V3 A,B;BoreNormal.FindBestAxisVectors(A,B);
       Aim=BoreSpot+BoreNormal*(12+(1-Bore)*17)+(A*FMath::Cos(Bore*PI*10)+B*FMath::Sin(Bore*PI*10))*6;
    }
 }
 ToolHead[I]=Head;ToolPoint[I]=Tip;
}
void ASpurWalker::DrawTools(FForm& G){
 if(Front)return;
 for(int i=0;i<2;i++){
   if(!Axes[i])continue;
   V3 W=Limbs[2*(6+7*i)]->GetComponentLocation();
   V3 Y=Forward(Heading+90)*(i?1:-1),X=Forward(Heading);
   V3 Head=OnWall()?ToolHead[i]:W+Up(31)+X*(6+21*FMath::Sin(PI*Swing[i]/.28))+Y*4;
   V3 Tip=OnWall()?ToolPoint[i]:Head+X*16-Y*5-Up(4);
   V3 Z=(Head-W).GetSafeNormal();
   if(Z.IsNearlyZero())continue;
   V3 U=V3::VectorPlaneProject(Tip-Head,Z).GetSafeNormal();
   V3 V=(Z^U)*(i?1:-1);
   Ink Body=i?Ink(.022,.236,.27):Ink(.97,.205,.018);
   if(OnWall()){
      V3 Elbow=Limbs[2*(5+7*i)]->GetComponentLocation();
      V3 B=(W-Elbow).GetSafeNormal(),C,D;B.FindBestAxisVectors(C,D);
      if(FirstPerson&&!Inspect()&&!Portrait){
          Cushion(G,Elbow,B*10,C*9,D*9,Graphite);
          // Only close the viewmodel sleeve here. Both solved joint positions
          // stay in world space. A fixed length cap can enter the frame when
          // turning towards the loaded hand, so end it behind the lens.
          const float Tilt=Sat((-Pitch-28)/39.);
          const V3 Eye=Feet+Up(145-Impact*5)-Face*(36-47*Tilt)+Forward(Heading+90)*ShiftHip*.5;
          const FRotator LensFrame(Pitch-11-2*Tilt-(NoShake?0:Impact*5),Look,0);
          const V3 Sleeve=Eye+LensFrame.RotateVector(V3(-13,i?34:-34,-29));
          const V3 T=(Sleeve-Elbow).GetSafeNormal();
          G.Rod(Elbow,Sleeve,9.53,Graphite,18);
          G.Rod(Elbow+T*5,Sleeve,9.72,Ink(.74,.328,.013),18);
          G.Rod(Elbow+T*12,Elbow+T*12.88,9.94,Rib,18);
       }
       G.Rod(W-B*12,W-B*3.1,7.68,Rubber,16);
      G.Rod(W-B*11.2,W-B*9.7,7.83,Rib,16);
      G.Rod(W-B*9.8,W-B*9.4,7.91,Ember,16);
      Cushion(G,W-X*2.7,Y*6.1,X*5.8,Up(7.25),Graphite);
      Cushion(G,W-X*6.6,Y*5.5,X*2.9,Up(5.9),Rubber);
      for(int j=0;j<4;j++){
         double Flex=.43*Ease01(Retreat[i]/.235)+.61*Ease01(Pull[i]*3.);
         if(Drill&&i==1)Flex=.54+.38*FMath::Cos(Bore*PI*10);
         double d=(j-1.5)*(2.81+.19*Flex);
         V3 Base=W+Up(d)+Y*(3.65-.14*d);
         Cushion(G,Base-X*1.7,Y*2.7,X*5.5,Up(1.86),j==3?Rib:Graphite);
         Cushion(G,Base-Y*2.1+X*(2.6+Flex*(1.41-.25*j))+Y*Flex,Y*4.7,X*2.2,Up(1.77),Rubber);
         G.Rod(Base-X*5.6,Base-X*5.5+Y*1.8,.22,Rib);
      }
      Cushion(G,W-Y*4+Up(2.6),Y*2.7,X*2.92,(Up(1)+X*.45)*4.9,Rib);
      for(int k=0;k<3;k++){
         V3 A=W-X*8.31+Up(1.42*k);
         G.Rod(A-Y*3,A+Y*3,.29,Rib);
      }
      if(Drill&&i==1)continue;
   }
   // Construct an orthonormal frame with a fixed local tip vector. Both
   // the photo camera and the climbing view use exactly the same mesh.
   V3 Along=(Tip-W).GetSafeNormal();
   V3 Attack=V3::VectorPlaneProject(Tip-Head,Along).GetSafeNormal();
   if(Attack.IsNearlyZero())Attack=V3::VectorPlaneProject(X,Along).GetSafeNormal();
   if(Attack.IsNearlyZero())Attack=V3::VectorPlaneProject(Y,Along).GetSafeNormal();
   double Angle=FMath::Atan2(18.,32.0444);
   V3 PickAxis=Along*FMath::Sin(Angle)+Attack*FMath::Cos(Angle);
   V3 Handle=Along*FMath::Cos(Angle)-Attack*FMath::Sin(Angle);
   if(Veyra&&VeyraMesh::Place(G,VeyraMesh::Axe,W,PickAxis,Handle^PickAxis,Handle,Body)){
      auto Leash=[&](double u){
         return FMath::Lerp(W-Handle*10+PickAxis*.5,W-X*9-Y*5,u)-Up((12+2*FMath::Cos(Clock*3+i))*4*u*(1.-u))+Y*(3*FMath::Sin(u*5));
      };
      for(int k=0;k<12;k++)G.Rod(Leash(k/12.),Leash((k+1)/12.),.33,k%5?Graphite:Body);
      continue;
   }
   Head=W+Z*37.;Tip=Head+U*18.-Z*4.9556;
   auto Curve=[&](double t){
      return FMath::Lerp(W,Head,t)+U*(3.8*FMath::Sin(PI*t)*(.28-1.12*t))-V*(1.45*FMath::Sin(t*PI));
   };
   for(int j=-5;j<=19;j++){
      double t=j*.05;V3 A=Curve(t),B=Curve(t+.05);
      G.Rod(A,B,1.77+.34*FMath::Abs(t-.6),j<=5?Rubber:Body,12);
      if(j<=5)for(int k=0;k<2;k++){
         V3 R=FMath::Lerp(A,B,k*.5);
         G.Rod(R,R+Z*.38,2.08,j==4?Body:Graphite,12);
      }
      if(j>5&&j<19){
         for(double s:{-1.,1.}){
            V3 M=V*1.21*s-U*1.28;
            G.Rod(A+M,B+M,.16,j==8?Silver:Rubber,5);
         }
      }
   }
   for(int j:{-5,5}){
      V3 P=Curve(j*.05);
      G.Rod(P-U*1.9,P+U*4.7+Z*(j<0?1:-1),1.5,Rubber,10);
      G.Rod(P-U*1.85,P-U*1.85+Z*.6,1.69,Body);
   }
   V3 Rear=Head-U*5;
   G.Rod(Rear,Head+U*3,2.52,Graphite,12);
   Cushion(G,Rear,U*1.36,V*2.68,Z*2.66,Cut);
   for(int sign:{-1,1}){
      V3 Q=Head+V*sign*1.87;
      G.Panel(Q-Z*5-U*1.6,Q-Z*6+U*1.51,Q+Z*1.5+U*5,Q+Z*2.25-U*3,Cut);
      for(int k=0;k<2;k++){
         V3 P=Q+Z*(.21-3.4*k)+U*(1.2-k);
         G.Rod(P,P+V*sign*.92,.88,Silver,8);
         G.Rod(P+V*sign*.85,P+V*sign*.99,.4,Rubber,6);
      }
   }
   auto Edge=[&](double u){return FMath::Lerp(Head,Tip,u)+Z*(2.3*FMath::Sin(u*PI));};
   for(int k=0;k<15;k++){
      double t=k/15.,v=(k+1)/15.;
      V3 A=Edge(t),B=Edge(v),H=Z*(2.21*(1-t)+.12),J=Z*(2.21*(1-v)+.12);
      V3 L=V*(.54-.41*t),R=V*(.54-.41*v);
      G.Panel(A+L+H,A-L+H,B-R+J,B+R+J,Silver);
      G.Panel(A+L-H,A-L-H,B-R-J,B+R-J,Graphite);
      for(double s:{-1.,1.}){
         G.Panel(A+L*s-H,B+R*s-J,B+R*s+J,A+L*s+H,k<4?Cut:Rubber);
         if(k>2&&k<14){
            V3 Tooth=B+R*s-J-U*.91-Z*(1.34-.48*t);
            G.Panel(A+L*s-H,B+R*s-J,Tooth,Tooth,Cut);
            G.Rod(Tooth,B+R*s-J,.08,Silver,4);
         }
      }
   }
   auto Loop=[&](double u){return FMath::Lerp(Curve(-.24),W-X*9-Y*5,u)-Up((14+2*FMath::Cos(Clock*3+i))*4*u*(1.-u))+Y*(3*FMath::Sin(u*5));};
   for(int k=0;k<14;k++)G.Rod(Loop(k/14.),Loop((k+1)/14.),.44,k%6?Graphite:Body);
 }
}
void ASpurWalker::DrawBoots(FForm& G){
 for(int i=0;i<2;i++){
   if(FirstPerson&&!Inspect()&&!Portrait&&OnWall()){
       V3 Hip=Limbs[i?28:14]->GetComponentLocation();
       Cushion(G,Hip,Forward(Heading)*11,Forward(Heading+90)*10,Up(10),Graphite);
    }
    PM* B=Limbs[i?32:18];V3 O=B->GetComponentLocation();
   FQuat Q=B->GetComponentQuat();
   V3 X=Q.GetForwardVector(),Y=Q.GetRightVector(),Z=Q.GetUpVector();
   auto P=[&](double x,double y,double z){return O+X*x+Y*y+Z*z;};
   Ink Gold=FLinearColor::LerpUsingHSV(Ink(.92,.365,.012),Ink(.64,.69,.73),IceOnBoots);
   Cushion(G,P(13,0,-1),X*13.2,Y*9.1,Z*6.5,Gold);
   G.Rod(P(0,0,3),P(0,0,11),8.51,Graphite,14);
   G.Rod(P(0,0,9),P(0,0,10.7),8.77,Gold,14);
   if(Veyra&&VeyraMesh::Place(G,VeyraMesh::Crampon,O,X,Y,Z))continue;
   for(int k:{-1,1}){
      V3 A=P(-9,7*k,-9),End=P(21,7*k,-9);
      G.Rod(A,End,.93,Cut);G.Rod(A+Z*2,End+Z*2,.72,Ember);
      G.Rod(P(-6,7*k,-8),P(-6,8*k,6),.7,Rubber);
      G.Rod(P(-6,8*k,6),P(13,7*k,-7),.81,Ember);
      G.Rod(End,P(29,6*k,-10),.94,Silver,5);
      for(int t=0;t<5;t++){
         V3 V=P(-8+t*6.6,7*k,-9);
         G.Panel(V,V+X*3,V+X*1.4-Z*5,V+X*.82-Z*5,Silver);
      }
   }
   G.Rod(P(18,8,-8),P(18,-8,-8),.94,Silver);
 }
}
