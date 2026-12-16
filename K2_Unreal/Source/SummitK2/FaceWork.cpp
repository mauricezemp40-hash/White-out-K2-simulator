#include "Surface.h"

void ASpurWalker::LeaveIce(bool Push,float Side){
 if(!OnWall()||!Veyra)return;
 if(Push&&(!Shoes[0].Held||!Shoes[1].Held||Shoes[0].Timer>0||Shoes[1].Timer>0)){
    Say(TEXT("Zum Abstoßen beide Füße setzen    /    Alt + LMT und RMT"),1.6);return;
 }
 const V3 Out=-Face.GetSafeNormal2D(),Across=Forward(Heading+90);
 const float Power=FMath::Lerp(.54f,1.f,Sat(Reserve/32.))*(BreakMask?.58f:1.f);
 V3 Impulse=Push?(Out*212.+Across*FMath::Clamp(Side,-1.f,1.f)*259.+Up(164))*Power:Out*35.-Up(36);
 if(Push)Reserve=FMath::Max(0.f,Reserve-6.f);
 Wish=V3::ZeroVector;Down=false;Jumping=false;
 Change(EPhase::Drop);Velocity3D=Impulse;FallVector=Impulse.GetSafeNormal2D();
 // Use the normal fall integrator even for a deliberate jump. It still
 // collides with the wall and loads, stretches or rips the active clip.
 if(Push){Look=Heading;Sound(25,.56);if(LocalMark==8)Crossed.Add(TEXT("wall-kick"));}
 Say(HasRope()?TEXT("Seil    /    A D pendeln    F wieder greifen"):TEXT("Frei    /    G Halt suchen"),1.25);
}

void ASpurWalker::GateStart(){
 SetTour(true,18);
 Feet=Safe=Land(V3(228870,42000,0));Nina=Land(Feet+V3(-195,55,0));
 Look=Heading=0;Pitch=8;Hour=8.1;Survey();Landscape();
 Say(TEXT("BLAUES TOR    /    F   einsteigen     ·     W   steigen     ·     K   sichern"),5);
}
float ASpurWalker::SlopeLimit(V3 P)const{
 return Slick(P)?.58f:IceType(P)==3?.88f:.76f;
}
bool ASpurWalker::TooSteep(V3 P)const{
 // Check the complete contact plane, including the component across travel.
 const V3 N=Normal(P);
 return N.Z<1./FMath::Sqrt(1.+FMath::Square(double(SlopeLimit(P))));
}
V3 ASpurWalker::AlongFace(V3 P,V3 D,double Length)const{
 // Trace short chords over the same triangles as the terrain. Bound the
 // distance in 3D even at a change of grade or a near-vertical lip.
 for(int j=0;j<96&&Length>.0001;j++){
    double L=FMath::Min(10.,Length);
    V3 Q=Land(P+D*L);
    double Dist=V3::Dist(P,Q);
    if(Dist>L+.001){
       double Step=L*L/Dist;
       Q=Land(P+D*Step);
       if(V3::Dist(P,Q)>L+.01){
         double a=0,b=Step;
         for(int k=0;k<12;k++){
           double m=(a+b)*.5;
           if(V3::Dist(P,Land(P+D*m))>L)b=m;else a=m;
         }
         Q=Land(P+D*a);
       }
    }
    Length-=L;P=Q;
 }
 return P;
}
bool ASpurWalker::EnterFace(){
 if(Bottle==1){Say(TEXT("Zuerst die rechte Hand freimachen    /    X"));return false;}
 V3 D=Forward(Look);
 for(int i=0;i<=136;i+=4){
   V3 P=Land(Feet+D*i);
   double dh=Z(P+D*38)-P.Z;
   if(FMath::Abs(dh)<SlopeLimit(P)*38&&!TooSteep(P+D*12))continue;
   bool Desc=dh<0;
   Safe=Feet;Face=Desc?-D:D;
   Heading=Look=Face.Rotation().Yaw;
   WallBase=P;SurfaceClimb=true;
   Feet=P-Face*25;Speed=0;Wish=V3::ZeroVector;Down=Desc;
   Change(Desc?EPhase::Climb:EPhase::Ready);
   for(int k=0;k<2;k++){
      Hands[k]=FGrip();Shoes[k]=FGrip();
      if(Desc){
        Hands[k].Held=Shoes[k].Held=true;
        Hands[k].Contact=Land(P+Face*34+Forward(Heading+90)*(k?23:-23));
        Shoes[k].Contact=P;
      }
   }
   Say(Desc?TEXT("Abstieg    /    S   ablassen     ·     abwechselnd nachsetzen"):TEXT("LMT / RMT   einschlagen    ·    Alt + Klick   Tritt setzen"),2);
   return true;
 }
 Say(TEXT("Auf die Stufe schauen und näher herantreten"),1.2);return false;
}
void ASpurWalker::AdvanceFace(float Dt){
 float U=Wish.X,S=Wish.Y;
 if(FMath::Abs(U)+FMath::Abs(S)<.05f)return;
 // Each new placement buys one short movement. Repeated strikes with the
 // same arm cannot replace the supporting opposite arm and the footwork.
 bool Arm=false,Boot=false;
 for(auto& H:Hands)Arm|=H.Held&&H.Used<72&&H.Timer<=.09f;
 for(auto& B:Shoes)Boot|=B.Held&&B.Used<58;
 const bool Cross=FMath::Abs(S)>.28&&FMath::Abs(U)<.12;
 // A lateral shuffle needs one loaded pair. Step alternately, leaving the
 // other side fixed. Diagonal and upward travel still need manual placement.
 if(Cross){
    const int lead=S>0?1:0;
    FootBias=S;Down=false;
    for(int pass=0;pass<2;pass++){
       int i=lead^pass;
       auto& B=Shoes[i];auto& A=Hands[i];
       if(!B.Held&&Shoes[1-i].Held&&B.Timer<=0&&A.Held)Grip(i,true);
       if(B.Held&&B.Used>(pass?42:28)&&B.Timer<=0&&Shoes[1-i].Held&&Shoes[1-i].Timer<=0)Grip(i,true);
       if(A.Held&&A.Used>(pass?49:32)&&A.Timer<=0&&Hands[1-i].Held&&Hands[1-i].Timer<=0&&Pull[i]==0&&Blow[i]<=0&&Blow[1-i]<=0){
          Stroke[i]=.12;Retreat[i]=.18;Blow[i]=.315;
       }
    }
 }
 if(!Arm||!Boot){
    if(Toast<=0)Say(!Arm?TEXT("Höher greifen    /    andere Hand einsetzen"):TEXT("Tritt nachsetzen    /    Alt + linke oder rechte Maustaste"),.8);
    return;
 }
 const V3 D=(Face*U+Forward(Heading+90)*S).GetSafeNormal2D();
 const float Rate=FMath::Lerp(52.f,Cross?56.f:91.f,Sat(Reserve/23))*(BreakMask?(U<0?.72f:.51f):1.f);
 const double Delta=Dt*Rate*Wish.Size2D();
 V3 P=AlongFace(WallBase,D,Delta);
 if(Cross){
    // Solve the local constant-height contour instead of marching through
    // an almost vertical heightfield with a fixed world-space azimuth.
    V3 StepSide=Forward(Heading+90)*FMath::Sign(S);
    V3 Start=WallBase+StepSide*Delta;
    double a=-Delta*2.3,b=Delta*2.3;
    if(Z(Start+Face*a)<=WallBase.Z&&Z(Start+Face*b)>=WallBase.Z){
       for(int j=0;j<13;j++){
          double m=.5*(a+b);if(Z(Start+Face*m)<WallBase.Z)a=m;else b=m;
       }
       P=Land(Start+Face*((a+b)*.5));
    }else if(FMath::Abs(P.Z-WallBase.Z)>Delta*.47){
       if(Toast<=0)Say(TEXT("Wand knickt ab    /    schräg weitersteigen"),.9);
       return;
    }
 }
 const float Travel=V3::Dist(WallBase,P);
 for(auto& H:Hands)if(H.Held){H.Used+=Travel;if(H.Used>109)H.Held=false;}
 for(auto& B:Shoes)if(B.Held){B.Used+=Travel;if(B.Used>83)B.Held=false;}
 WallBase=P;Feet=P-Face*25;
 if(!TooSteep(P)&&!TooSteep(P+D*24)&&!TooSteep(P+D*53)
    &&FMath::Abs(Z(P+D*41)-P.Z)<27&&V3::Dist(P,Safe)>42){
    Feet=Safe=P;Change(EPhase::Walk);Speed=0;Sound(0);
    if(U<0){Heading=Look=FRotator::NormalizeAxis(Heading+180);Wish=V3::ZeroVector;}
 }
}
