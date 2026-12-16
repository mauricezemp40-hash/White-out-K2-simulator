#include "Surface.h"
#include "Relief.h"

// At M02, three cuts cross a shallow alluvial fan. The same bed controls
// the wet boot sound, friction, visible waterline and the step response.
namespace {
 double ArmY(double x,int i){
    return (.34*x+99*FMath::Sin(.006*x+i*.54)+45*FMath::Sin(.013*x-.69*i))
        +(i-1)*(263+116*FMath::Sin(.0037*x));
 }
 double HalfWidth(double x,int i){return (i==1?99.:66.)*(.91+.26*FMath::Sin(.012*x+i)+.091*FMath::Cos(.054*x+i)+.041*FMath::Sin(.135*x));}
}
float ASpurWalker::FlowPulse()const{return .5+.5*FMath::Sin(Clock*.78);}
float ASpurWalker::River(V3 P)const{
 double dx=P.X-47000,dy=P.Y-51500;
 if(FMath::Abs(dx)>2600||FMath::Abs(dy)>2300)return 0;
 double depth=0;
 for(int k=0;k<3;k++)depth=FMath::Max(depth,1.-FMath::Abs(dy-ArmY(dx,k))/HalfWidth(dx,k));
 return depth*Sat((2550.-FMath::Abs(dx))/473.);
}
float ASpurWalker::RailSide()const{return Feet.Y-85098;}
float ASpurWalker::RailFloor(V3 P)const{
 if(FMath::Abs(P.X-88055)>35||FMath::Abs(P.Y-85098)>509)return -1.e7;
 // 9.8 m ladder across a genuine open slot beside the breakable snow lid.
 float d=P.Y-85098;
 return 24377+.09*d-9.5*(1-FMath::Square(d/510));
}
bool ASpurWalker::OnRail()const{return Veyra&&FMath::Abs(Feet.Z-RailFloor(Feet))<21;}
V3 ASpurWalker::BarPoint(float D)const{
 V3 P(88055,85098+D,0);P.Z=RailFloor(P)-3;return P;
}
void ASpurWalker::CanyonStep(float Dt){
 WetBoot=FMath::Max(0.f,WetBoot-Dt);
 if(!Veyra||Phase!=EPhase::Walk||Inside)return;
 if(Feet.X>600&&Feet.X<3800&&Feet.Y>-1800&&Feet.Y<600&&Feet.Z<-59){
    if(WetBoot<2.f)Spatial(32,Feet,.74);
    WetBoot=24;Heat=FMath::Max(0.f,Heat-Dt*2.6f);
    if(Feet.Z<-104){
       Speed=FMath::Min(Speed,74.f);
       if(Toast<=0)Say(TEXT("Eiswasser    /    Wärmeverlust"),1.8);
    }
 }
 if(River(Feet)>.08){
    if(WetBoot<2.f)Spatial(32,Feet,.72);
    WetBoot=15.f;Heat=FMath::Max(.0f,Heat-Dt*(.83f+FlowPulse()*.46f));
    if(FlowPulse()>.92f&&Speed>219&&!Careful&&Brace<=0&&!HasRope()){
       Reserve=FMath::Max(0.f,Reserve-2.7f*Dt);
    }
 }
 if(OnRail()){
    if(!Crossed.Contains(TEXT("entered-rail"))){
       Crossed.Add(TEXT("entered-rail"));Gust=3.5;
       Say(TEXT("Seitendruck    /    C langsam gehen    ·    G abstützen"),2.1);
    }
    if(Speed>15&&int(Clock*3)!=int((Clock-Dt)*3))Spatial(42,Feet,.58);
 }
 if(LocalMark==6&&Running&&SprintV&&Speed>370&&!RockMoving&&DistanceXY(Feet,Marks[6])<3700&&!Crossed.Contains(TEXT("scree-kick"))){
    Crossed.Add(TEXT("scree-kick"));Spatial(32,Feet,.45);
    ThrowStone(Feet+Forward(Heading+90)*65+Up(19),Forward(Heading)*196+Up(111));
 }
 if(LocalMark==9&&DistanceXY(Feet,Marks[9])<3300&&!Crossed.Contains(TEXT("ledge-wind"))){
    Crossed.Add(TEXT("ledge-wind"));Gust=4.24;Spatial(22,Feet,.32);
    Say(TEXT("Böe am Steg   /   C tief gehen"),1.9);
 }
}
void ASpurWalker::CanyonProps(FForm& G){
 if(!Veyra||Inside||Front)return;
 if(DistanceXY(Feet,V3(88055,85098,0))<14600){
    const FLinearColor Rung(.42,.51,.58),Oxide(.13,.20,.24),Jacket(.91,.126,.019);
    for(int i=0;i<35;++i){
       float d=i*29-493;
       V3 P=BarPoint(d),X(1,0,0);
       G.Rod(P-X*34,P+X*34,2.21,Rung,8);
       G.Rod(P-X*30+Up(1.6),P+X*30+Up(1.6),.79,Oxide,6);
       for(int s:{-1,1}){
          V3 A=P+X*(34*s),B=BarPoint(d+29)+X*(34*s);
          if(i<34){
             G.Rod(A-Up(4),B-Up(4),3.8,Rung,4);
             G.Rod(A+Up(1),B+Up(1),1.52,Oxide,6);
             double height=83.-18*(1.-d*d/243049.);
             V3 W=A+X*(9*s)+Up(height);
             G.Rod(W,B+X*(9*s)+Up(83.-18*(1.-FMath::Square((d+29)/493.))),.81,Jacket,6);
             if(i%11==0)G.Rod(A,W,.56,FLinearColor(.041,.12,.18),6);
          }
          if(i==0||i==34){
             V3 Foot=A+X*(9*s);
             G.Rod(Foot-Up(26),Foot+Up(93),1.98,Oxide,9);
             V3 Pin=Land(Foot+V3(s*49,(i?1.:-1.)*73.,0));
             G.Rod(Foot+Up(74),Pin+Up(9),.86,Jacket,6);
             G.Rod(Pin-Up(10),Pin+Up(13),2.9,Oxide,8);
             G.Rod(Pin+Up(12),Pin+Up(14),4,Rung,9);
             G.Rod(Pin+Up(6),Pin+Up(10),3.28,Jacket,7);
             for(int j=0;j<5;j++)G.Rod(Foot+Up(72+j*2),Foot+Up(73+j*2),3.,Jacket,8);
          }
       }
    }
 }
 if(DistanceXY(Feet,Marks[2])<8300){
    for(int k=0;k<3;k++)for(int j=0;j<45;j++){
       float x=FMath::Fmod(Clock*(183+24*k)+101*j+171*k,4720.f)-2360;
       double y=ArmY(x,k)+.61*HalfWidth(x,k)*FMath::Sin(j*3.7+.004*x);
       V3 A=Land(V3(47000+x,51500+y,0))+Up(11+6*FlowPulse());
       V3 B=Land(A+V3(18+j%13,5,0))+Up(11+6*FlowPulse());
       G.Rod(A,B,1.4,FLinearColor(.44,.73,.78),4);
    }
    for(int i:{-1,1}){
       V3 Base=Land(Marks[2]+V3(90,708*i,0));
       G.Rod(Base-Up(14),Base+Up(99),2.23,FLinearColor(.18,.19,.21),8);
       V3 Knot=Base+Up(89);
       G.Rod(Knot,Knot+Up(3),3.48,FLinearColor(.89,.28,.024),8);
       G.Rod(Knot,Marks[2]+V3(83,0,66),.93,FLinearColor(.9,.27,.02),8);
    }
 }
}

