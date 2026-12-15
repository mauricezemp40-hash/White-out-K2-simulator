#include "Surface.h"
#include "EngineUtils.h"

void ASpurWalker::StartSeam(int Depth){
 if(HasAuthority())SharedSeam=true;
 SetTour(false,Depth==30?-30:-15);
}
void ASpurWalker::BuildSeam(){
 // Match the imported base-camp floor, including the raised platform under the tents.
 TArray<float> Camp;
 for(int j=0;j<=448;j++)for(int i=0;i<=160;i++)Camp.Add(Z(-1600.+20*i,-4480.+20*j));
 NX=576;NY=448;X0=-1600;Y0=-4480;Cell=20;
 Field.SetNumUninitialized((NX+1)*(NY+1));
 for(int j=0;j<=NY;j++)for(int i=0;i<=NX;i++){
   double x=X0+i*Cell,y=Y0+j*Cell,ay=FMath::Abs(y);
   auto Noise=[&](double K){return FMath::PerlinNoise2D(FVector2D(x*K+7.21,y*K-1.38));};
   double H=Noise(.003)*22+Noise(.009)*6;
   double Flank=Sat((ay-2210)/1940.);
   H+=Flank*(1670+Noise(.0012)*1270+Noise(.0035)*516+Noise(.009)*124);
   // Sloped apron on the left, a rib with a shoulder-width shelf on the right.
   double Ramp=Sat((-y-780)/870.);
   double Lip=4190+47*FMath::Sin(y*.004)+26*Noise(.003);
   double Grade=Sat((x-Lip+Ramp*1040)/(184+Ramp*1800));
   double Step=800*Grade;
   double Buttress=Sat((420-y)/250.)*Sat((y+1170)/390.);
   double RidgeHeight=Buttress*Sat((x-4450)/85.)*Sat((5260-x)/380.)*(527+Noise(.004)*210);
   H+=Step+RidgeHeight;
   if(x>4080&&x<4460)H=FMath::Lerp(Step,H,double(Sat((ay-640)/300)));
   if(x>1000&&x<2850){
     double Bank=Sat((ay-330.)/170.);
     double Center=2000+Bank*(139*FMath::Sin(y*.004)+Noise(.0025)*117);
     double Half=350*(1-Sat((ay-670.)/1010.))+Bank*Noise(.008)*64;
     double Edge=Half-FMath::Abs(x-Center);
     H*=Bank;
     if(Edge>0&&ay<1680){
       double R=Sat(Edge/90.);
       double D=R*.71+.29*Sat(Edge/280.);
       H-=PitDepth*100.*D*(1.-Sat((ay-1200)/490.)*.86);
     }
   }
   if(i<=160&&ay<1740){
      double Coverage=Sat((1540-x)/470.)*Sat((1740.-ay)/450.)*Sat((x+1580)/450.);
      H=FMath::Lerp(H,double(Camp[j*161+i]),Coverage);
   }
   if(ay>1680&&ay<2220&&x>750&&x<6550)H=Step+Noise(.002)*18;
   if(x>3250&&x<3850&&y<0)H=Noise(.002)*13+Step;
   if(x>5690&&x<6240&&y<0)H=Noise(.002)*13+Step;
   if(FMath::Abs(x-7100)<780&&ay<970)H=800;
   Field[j*(NX+1)+i]=FMath::RoundToInt(H);
 }
}
void ASpurWalker::MakeBridge(){
 FForm SnowCap;
 if(Seam&&!Broken){
  for(int i=0;i<=36;i++){
    double X=1640+20*i;
    for(int j=0;j<=16;j++){
      double Y=(j-8)*(23+2*FMath::Sin(X*.018)+.9*FMath::Cos(X*.043));
      double Top=2+2*FMath::Sin(j*.7+i*.29)-Stress*20*Sat(1-FMath::Abs(X-2000)/345.);
      int k=SnowCap.Vertex(V3(X,Y,Top),V3::UpVector,FLinearColor(.01,.14,.84+.06*FMath::Sin(i*.28)));
      if(i&&j)SnowCap.Quad(k-18,k-1,k,k-17);
    }
  }
  for(int Side:{-1,1})for(int i=0;i<36;i++){
    V3 A=SnowCap.P[17*i+(Side<0?0:16)],B=SnowCap.P[17*(i+1)+(Side<0?0:16)];
    SnowCap.Panel(A,B,B-Up(36+9*FMath::Cos(i*.86)),A-Up(36+9*FMath::Cos((i-1)*.86)),FLinearColor(.03,.71,.52));
  }
 }
 SnowCap.Finish(Lid);
}
void ASpurWalker::ServerBreak_Implementation(){
 if(PeerFeet.X<1550||PeerFeet.X>2460||FMath::Abs(PeerFeet.Y)>310)return;
 for(TActorIterator<ASpurWalker> A(GetWorld());A;++A)A->SharedBreak=true;
}
void ASpurWalker::SeamPhysics(float Dt){
 if(!Seam||Broken||Inside)return;
 bool Crossing=Feet.X>1780&&Feet.X<2220&&FMath::Abs(Feet.Y)<195&&Phase==EPhase::Walk;
 float Old=Stress;
 if(Crossing){
    Stress+=Dt*(Running?2.4f:1.78f);
    if(Old==0){Chip(Feet);Sound(9);Say(TEXT("Der Schnee reißt auf"),1);}
    if(int(Old*12)!=int(Stress*12))MakeBridge();
 }
 if(Stress<1&&!SharedBreak)return;
 Broken=true;MakeBridge();
 if(GetNetMode()!=NM_Standalone&&!SharedBreak)ServerBreak();
 if(Feet.X>1650&&Feet.X<2350&&FMath::Abs(Feet.Y)<212&&Phase==EPhase::Walk){
   Chip(Feet);Sound(23);Light=true;
   Safe=V3(Feet.X<2130?1510:2490,Feet.Y,0);
   if(Linked){Safe=V3(Nina.X<2000?1510:2490,Feet.Y,0);Nina=Safe+V3(Safe.X<2000?-170:170,65,0);PartnerWait=true;}
   Change(EPhase::Drop);Say(TEXT("Schneebrücke gebrochen"),1.4);
 }
}
void ASpurWalker::BeginArrest(){
 OnLip=false;Rescuing=false;Haul=0;
 if(!HasRope())return;
 int K=LastClip();
 if(Seam&&Broken&&Feet.X>1640&&Feet.X<2360&&FMath::Abs(Feet.Y)<220&&Feet.Z>-50){
    OnLip=true;
    Snag=V3(Snag.X<2000?1640:2360,Feet.Y,-94);
    Safe=V3(Snag.X<2000?1510:2490,Feet.Y,0);
    Tether=LateCatch?612:286;
    Velocity3D.X=FMath::Clamp(Velocity3D.X,-60.,60.);return;
 }
 if(K>=0&&(Veyra||V3::Dist(Pins[K].Position,Feet+Up(99))<1440)){
   Snag=Pins[K].Position-Up(99);
   Tether=FMath::Max(84.f,float(V3::Dist(Feet,Snag))+(LateCatch?155:43));
   if(Veyra){PayOut=0;return;}
   TArray<V3> Line;RopeNodes(Line);
   PayOut=Tether;
   for(int j=1;j+1<Line.Num();j++)PayOut+=V3::Dist(Line[j-1],Line[j]);
 }
}
void ASpurWalker::RecoverLine(float Dt){
 Haul+=Dt;
 float U=Sat(Haul/(1.15+V3::Dist(HaulStart,Safe)/195.));
 V3 Goal=Safe+Up(9);
 if(OnLip){
   V3 Top=Snag+Up(134)+V3(Snag.X<2000?73:-73,0,0);
   if(U<.78)Feet=FMath::Lerp(HaulStart,Top,double(U/.78));
   else{double k=(U-.78)/.22;Feet=FMath::Lerp(Top,Goal,k)+Up(47*FMath::Sin(k*PI));}
 }else Feet=FMath::Lerp(HaulStart,Goal,double(U))+Up(72*FMath::Sin(PI*U));
 Feet.Z=FMath::Max(Feet.Z,double(FloorAt(Feet)));
 if(U>=1){Feet=Safe;Change(EPhase::Walk);PartnerWait=false;Trail.Reset();Belaying=SecondClimbs=false;Reserve=FMath::Max(10.f,Reserve-12);Sound(4);Say(TEXT("Wieder am Stand"));}
}
