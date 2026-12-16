#include "Surface.h"

// Integrate velocity in cm/s. The field and its triangles are shared by the
// player, hand probes and camera. Use substeps for fast contacts at ice lips.
void ASpurWalker::FallMotion(float Dt){
 if(Rescuing&&HasRope()){RecoverLine(Dt);return;}
 if(Phase==EPhase::Hang&&!HasRope()){Change(EPhase::Drop);return;}
 if(HasRope()&&!OnLip&&PayOut>0&&LastClip()>=0){
    TArray<V3> Line;RopeNodes(Line);
    double Used=0;for(int i=1;i+1<Line.Num();i++)Used+=V3::Dist(Line[i-1],Line[i]);
    Snag=Line[Line.Num()-2]-Up(99);
    Tether=FMath::Max(52.f,float(PayOut-Used));
 }
 if(Veyra&&Phase==EPhase::Hang){
   V3 Control=Forward(Look)*Wish.X+Forward(Look+90)*Wish.Y;
   Velocity3D+=V3::VectorPlaneProject(Control,(Feet-Snag).GetSafeNormal())*Dt*475;
   if(Rappel){Tether+=Dt*122;Velocity3D.Z=FMath::Max(-169.,Velocity3D.Z);}
 }
 if(Veyra)RollPhase+=Dt*FMath::Clamp(float(Velocity3D.Size()*.008),.48f,10.f);
 HitDelay=FMath::Max(0.f,HitDelay-Dt);
 FallAge+=Dt;Arrest=FMath::Max(0.f,Arrest-Dt);
 int Iter=FMath::Clamp(FMath::CeilToInt(Velocity3D.Size()*Dt/9.),1,10);
 double D=Dt/Iter;
 for(int K=0;K<Iter;K++){
   V3 Gravity(0,0,-981);
   if(Phase==EPhase::Hang)Velocity3D*=FMath::Exp(-2.35*D);
   Velocity3D+=(Gravity-Velocity3D*(Velocity3D.Size()*.000024))*D;
   V3 Next=Feet+Velocity3D*D;
   if(HasRope()){
     V3 Radius=Next-Snag;
     double Span=Radius.Size();
     Tension=Sat((Span-Tether+18)/53.);
     if(Span>Tether){
       V3 N=Radius/Span;
       double Out=FMath::Max(0.,Velocity3D|N);
       if(Veyra&&Phase!=EPhase::Hang&&StartDrop.Z-Next.Z>52&&RipPin(Out))continue;
       double Kinetic=Veyra?FMath::Clamp(82.-Tether*.019,34.,82.):81.;
       double Load=FMath::Clamp((Span-Tether)*Kinetic+Out*13.,0.,7800.);
       Velocity3D-=N*(Load*D);
       double Stretch=Veyra?FMath::Clamp(32.+.097*Tether,42.,201.):45.;
       if(Span>Tether+Stretch){Next=Snag+N*(Tether+Stretch);Velocity3D-=N*FMath::Max(0.,Velocity3D|N);}
       if(Phase!=EPhase::Hang&&StartDrop.Z-Next.Z>52){
         Change(EPhase::Hang);Shock=1;
         Say(Veyra&&LastClip()>=0?TEXT("Seil hält    /    F   zurück zur Wand"):TEXT("Seil hält    /    G   hochziehen"),2);Sound(4);
       }
     }
   }
   Next.X=FMath::Clamp(Next.X,double(X0+100),double(X0+NX*Cell-100));
   Next.Y=FMath::Clamp(Next.Y,double(Y0+100),double(Y0+NY*Cell-100));
   if(OnLip){
      Next.X=FMath::Clamp(Next.X,1725.,2275.);
      if((Next.X<=1725&&Velocity3D.X<0)||(Next.X>=2275&&Velocity3D.X>0))Velocity3D.X*=-.16;
   }
   if(Seam&&Broken&&Next.X>1650&&Next.X<2350){
      RecordedDepth=FMath::Max(RecordedDepth,float(-Next.Z-99));
      if(!HasRope()&&Next.Z<-850&&Next.Z<=FloorAt(Next)){Feet=Next;Health=0;Change(EPhase::Knockout);return;}
   }
   // Treat the torso as a swept column when drifting into a cliff.
   // A glancing blow retains its tangential speed, even under rope tension.
   if(Veyra&&Velocity3D.SizeSquared2D()>4){
      const V3 Move=Velocity3D.GetSafeNormal2D();
      for(double Height:{65.,122.}){
         V3 Probe=Next+Move*(Height>100?22.:16.);
         if(Z(Probe)<Next.Z+Height)continue;
         V3 Outward=Normal(Probe).GetSafeNormal2D();
         if((Outward|Move)>-.2)Outward=-Move;
         double Hit=-(Velocity3D|Outward);
         Next.X=Feet.X;Next.Y=Feet.Y;
         Velocity3D+=Outward*(1.19*Hit);
         if(Hit>205&&HitDelay<=0){
           HitDelay=.32;Impact=Sat(Hit/740.);Shock=FMath::Max(Shock,Impact*.64f);
           Spatial(5,Feet+Up(Height),.32+.5*Impact);
           if(Hit>470){
              ArmPain=FMath::Max(ArmPain,Sat((Hit-378)/615.));
              Health-=FMath::Min(33.,(Hit-470.)*.054);
              Say(TEXT("Wandaufprall    /    Arm verletzt"));
              if(Health<=0){Change(EPhase::Knockout);return;}
           }
         }
         break;
      }
   }
   float Floor=FloorAt(Next);
   if(Veyra&&Floor>Feet.Z+FMath::Max(3.,Velocity3D.Z*D+1.)){
      // Block the horizontal component at a lip. Never snap up onto a cliff.
      Next.X=Feet.X;Next.Y=Feet.Y;Floor=FloorAt(Next);
      Velocity3D.X=Velocity3D.Y=0;
   }
   if(Next.Z<=Floor+.5){
     V3 N=Normal(Next);
     if(Veyra&&Velocity3D.Z< -250&&Phase!=EPhase::Hang)BreakSlope(Next,-(Velocity3D|N));
     if(Veyra&&Phase==EPhase::Hang&&N.Z>.81&&Velocity3D.Z<0){
        Feet=Safe=Land(Next);Speed=0;Change(EPhase::Walk);Sound(25);return;
     }
     if(Jumping&&(!Veyra||!TooSteep(Next))&&Velocity3D.Z<=0&&Velocity3D.Z>-490&&N.Z>.68){
        Feet=Next;Feet.Z=Floor;Impact=.29;
        Speed=Velocity3D.Size2D();Dir=Velocity3D.GetSafeNormal2D();
        Change(EPhase::Walk);LastJump=.05;Sound(Slick(Feet)?3:12,.47);return;
     }
     Jumping=false;
     if(Floor-Z(Next)>1)N=V3::UpVector;
     double Collision=FMath::Max(0.,-(Velocity3D|N));
     double Across=Velocity3D|Forward(Heading+90);
     Velocity3D+=N*Collision;
     if(Collision>380){
        Impact=Sat(Collision/940.);
        float Cushion=Veyra?SnowDepth(Next)*4.6f:0;
        Health-=FMath::Max(0.,Collision-568.-Cushion)*.154;
        if(Veyra&&Collision>625+Cushion){
           Shock=1;float Injury=Sat((Collision-560.-Cushion)/440.);
           if(N.Z>.7){
              HurtSide=FMath::Abs(Across)>9?int(Across>0):StepCount%2;
              KneePain=FMath::Max(KneePain,Injury);
              if(Collision>945+Cushion){
                 BreakMask|=1<<HurtSide;
                 Say(HurtSide?TEXT("Rechter Fuß gebrochen    /    K   schienen"):TEXT("Linker Fuß gebrochen    /    K   schienen"),3);
              }else Say(TEXT("Knie verletzt   /   K im Stand"));
           }else{
              ArmPain=FMath::Max(ArmPain,Injury);
              Say(TEXT("Arm verletzt   /   K im Stand"));
           }
        }
        Sound(5,.36f+.48f*Impact);
     }
     Next.Z=Floor;
     if(Health<=0){Feet=Next;Change(EPhase::Knockout);return;}
     double Resistance=Arrest>0?2650.:N.Z>.84?795.:N.Z>.62?422.:148.;
     if(Veyra&&Slick(Next)&&Arrest<=0)Resistance=194.;else if(Veyra)Resistance+=SnowDepth(Next)*21;
     double SpeedNow=Velocity3D.Size();
     Velocity3D*=FMath::Max(0.,1.-Resistance*D/FMath::Max(1.,SpeedNow));
     if(Phase!=EPhase::Hang){
       if((N.Z>.7&&(!Veyra||!TooSteep(Next))&&Velocity3D.Size()<100.)||(Arrest>0&&N.Z>.39&&Velocity3D.Size()<130.)){
         bool Caught=Arrest>0;
         Feet=Safe=Next;Change(EPhase::Walk);Speed=0;
         if(Caught)Say(TEXT("Rutscher gestoppt"));return;
       }
       if(Phase==EPhase::Drop){Phase=EPhase::Slide;PhaseTime=0;}
     }
   }
   Feet=Next;FallSpeed=FMath::Max(0.f,float(-Velocity3D.Z));
 }
}
void ASpurWalker::ClimbFeet(float Dt){
 if(SurfaceClimb||Phase!=EPhase::Climb)return;
 for(int I=0;I<2;I++){
   auto& H=Shoes[I];
   if(H.Timer>0)continue;
   if(H.Held&&FMath::Abs(H.Contact.Z-Feet.Z-18)<25&&DistanceXY(H.Contact,Feet)<74)continue;
   H.Held=false;
   V3 ProbePos=Feet+Forward(Heading+90)*((I?1:-1)*17+FootBias*9);
   for(float Dz:{32.f,23.f,15.f,8.f}){
     V3 P;
     if(TraceIce(ProbePos,Feet.Z+Dz,P)&&DistanceXY(P,ProbePos)<65){
       H.Held=true;H.Contact=P;H.Crust=IceType(P);H.Axis=Normal(P);H.Timer=.16;break;
     }
   }
 }
}
void ASpurWalker::RegisterCamps(){
 CampBodies.Reset();
 auto Add=[&](V3 Center,float Radius){V3 P=Land(Center);CampBodies.Emplace(P.X,P.Y,P.Z,Radius);};
 // Measured centres and footprints of the tents imported with the original camp.
 if(Veyra){
   for(int i=0;i<5&&i<Stops.Num();i++)for(int k=0;k<DomeCount(i);k++)
     Add(Stops[i]+DomeOffset(i,k),158);
   Add(V3(-400,-300,0),167);
   for(int i=1;i<4;i++)Add(LakeTent(i),170);
 }else for(auto V:TArray<V3>{{3,-6,1.69},{10,-8,1.58},{14,-3,1.6},{-3,8,1.58},{-5,-7,1.59},{16,-17,1.48},{22,-17,1.5},{28,-15,1.49},{16,11,1.4},{22,12,1.51},{28,17,1.6},{9,10,2.8},{-4,-3,1.64}})Add(V3(V.X,V.Y,0)*100,V.Z*100);
 for(int I=1;I<Stops.Num()&&I<5;I++){
   auto P=Stops[I];
   Add(P+V3(165,-418,0),166); Add(P+V3(-350,635,0),166);
   for(int K=0;K<4;K++)Add(P+V3(-382+K*86,-457-15*K,0),41);
   for(int K=0;K<6;K++)Add(P+V3(-120+K*53,520+63*FMath::Sin(float(K)*4.1f),0),20);
 }
}
bool ASpurWalker::PushCamp(V3& Point,double Radius)const{
 bool Hit=false;
 for(const auto& O:CampBodies){
    if(FMath::Abs(O.X-Point.X)>O.W+Radius||FMath::Abs(O.Y-Point.Y)>O.W+Radius)continue;
    if(Point.Z>O.Z+(O.W<55?90:182)||Point.Z<O.Z-155)continue;
    V3 D(Point.X-O.X,Point.Y-O.Y,0);
    if(D.SizeSquared()>=FMath::Square(O.W+Radius))continue;
    if(D.SizeSquared()<.1)D=V3::RightVector;
    Point+=D.GetSafeNormal()*(O.W+Radius-D.Size());
    Hit=true;
 }
 return Hit;
}
void ASpurWalker::TestDynamics(){
 V3 InTent(320,-600,0);

 auto Result=[](bool Ok,const TCHAR* Label){UE_LOG(LogTemp,Display,TEXT("K2TEST %s %s"),Label,Ok?TEXT("PASS"):TEXT("FAIL"));};
 Result(PushCamp(InTent,26)&&DistanceXY(InTent,V3(300,-600,0))>190,TEXT("tent-contact"));
 auto Run=[&](int Steps){for(int J=0;J<Steps;++J)Step(1.f/90);};
 auto Begin=[&](double H,double V){
   Respawn();Dir=V3::ForwardVector;Wish=V3::ZeroVector;
   Feet+=Up(H);Speed=V;Change(EPhase::Drop);
 };
 Begin(86,160);Run(20);
 Result(Feet.X>23&&Velocity3D.Z<-200&&Feet.Z>40,TEXT("ballistic-momentum"));
 Run(100);Result(Phase==EPhase::Walk&&Health==100,TEXT("soft-landing"));
 Begin(390,0);Run(150);Result(Health<95&&Health>0&&Phase==EPhase::Walk,TEXT("impact"));
 Begin(1410,0);Run(240);Result(Phase==EPhase::Knockout,TEXT("fatal-impact"));
 Respawn();Nina=Feet;Linked=true;Safe=Feet;Feet+=Up(710);Change(EPhase::Drop);
 Snag=Feet+V3(-150,0,10);Tether=225;Run(145);
 Result(Phase==EPhase::Hang&&V3::Dist(Feet,Snag)<=270.1&&Feet.Z>420,TEXT("rope-catch"));
 Help();Result(Phase==EPhase::Walk&&Feet.Equals(Safe,1),TEXT("haul"));
 Begin(12,365);Help();Run(43);Result(Phase==EPhase::Walk&&Feet.X<130,TEXT("slide-brake"));
 Respawn();
 auto Avalanche=[&](){ReleaseSite=Feet;Warn=3.05;Hazard(.06);};
 Help();Avalanche();Result(Entrapped<=0&&Health==100&&Reserve<100,TEXT("brace"));
 Respawn();Avalanche();Result(Entrapped>17&&Phase==EPhase::Walk,TEXT("snowbank"));
 Digging=true;for(int i=0;i<69;i++)Hazard(.05);
 Result(Entrapped==0&&Health>0&&Drift->GetNumSections()==0,TEXT("dig-out"));
 Respawn();Avalanche();for(int i=0;i<370;i++)Hazard(.05);
 Result(Phase==EPhase::Knockout,TEXT("snow-timeout"));
 Respawn();Health=25;Inventory.AddUnique(93);Treat();Treat();Treat();
 Result(Health==89&&Dressings==0,TEXT("limited-first-aid"));
 Inventory.Remove(93);Dressings=2;Respawn();
}
