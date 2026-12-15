#include "Surface.h"

void ASpurWalker::LoadVeyra(){
 TArray<FString> Profile,Fields;
 if(FFileHelper::LoadFileToStringArray(Profile,*(TourDir()/TEXT("VeyraMovement.csv")))&&Profile.Num()==2){
    Profile[1].ParseIntoArray(Fields,TEXT(","),false);
    if(Fields.Num()==6)for(int i=0;i<6;i++){
       float Val=FCString::Atof(*Fields[i]);
       if(Val>10&&Val<=(i>=4?60:600))VProfile[i]=Val;
    }
 }
 Marks.Reset();Names.Reset();Forks.Reset();
 TArray<FString> Rows;
 FFileHelper::LoadFileToStringArray(Rows,*(TourDir()/TEXT("Veyra.csv")));
 for(int i=1;i<Rows.Num();i++){
   TArray<FString> F;Rows[i].ParseIntoArray(F,TEXT(","),false);
   if(F.Num()<14)continue;
   Marks.Emplace(FCString::Atoi(*F[5]),FCString::Atoi(*F[6]),FCString::Atoi(*F[7]));
   Names.Add(F[1]);
   if(i>26)Forks.Emplace(FCString::Atoi(*F[9].Mid(1)),FCString::Atoi(*F[10].Mid(1)));
 }
 if(Marks.Num()!=36||Marks[25]!=V3(562000,98000,336600)){
   UE_LOG(LogTemp,Fatal,TEXT("Veyra.csv invalid route"));return;
 }
 for(int i=5;i<=25;i+=5)Stops.Add(Marks[i]);
 BagPos=Land(V3(78,55,0));BottlePos=BagPos;
}
void ASpurWalker::VeyraRange(){
 // Extend the perimeter with progressively wider strips down to remote valleys.
 FForm G;
 auto Position=[&](int i,double D){
    double sx=NX*Cell,sy=NY*Cell;
    int a=i%256,b=i/256;
    double t=a/256.;
    double x=b==0?t:b==1?1:b==2?1-t:0,y=b==0?0:b==1?t:b==2?1:1-t;
    V3 P(X0+x*sx+(2*x-1)*D,Y0+y*sy+(2*y-1)*D,0);
    auto N=[&](double s){return FMath::Abs(FMath::PerlinNoise2D(FVector2D(P.X*s,P.Y*s)));};
    double Crest=Sat((D-65000)/221000.)*(1-.46*Sat((D-910000.)/410000.));
    double Far=-80000+Crest*(133000+98000*FMath::Sin(.0000029*P.X+.0000032*P.Y)+83100*FMath::Cos(.000005*P.Y)
             +128000*N(.0000026)+108000*N(.000006)-53300*N(.000019)-14700*N(.000049));
    // Angular, intersecting ridges in the remote range.
    double Skyline=-130000;
    for(int p=0;p<21;p++){
      double angle=6.2831853*p/21.+.078*FMath::Sin(p*11.2);
      double r=903000+212000*FMath::Sin(p*4.17);
      double dx=P.X-290000-r*FMath::Cos(angle),dy=P.Y-49000-r*FMath::Sin(angle);
      double u=FMath::Abs(.94*dx+.37*dy),v=FMath::Abs(.43*dx-.97*dy);
      double top=267000+91000*FMath::Sin(p*2.4)+47000*FMath::Cos(p*5.1);
      Skyline=FMath::Max(Skyline,top-1.29*FMath::Max(u,v)-.41*FMath::Min(u,v));
    }
    Far=FMath::Max(Far*.78,Skyline+43000*N(.000009)-19600*N(.000027)-5900*N(.000064));
    P.Z=FMath::Lerp(double(Z(P)-290),Far,double(Sat((D+4200)/123000.)));
    return P;
 };
 for(int j=0;j<=154;j++){
   double d=j<1?-3300:1700.+j*j*68.;
   for(int i=0;i<=1024;i++){
     V3 P=Position(i%1024,d);
     V3 T=Position((i+1)%1024,d)-Position((i+1023)%1024,d);
     V3 N=((Position(i%1024,d+1700)-P)^T).GetSafeNormal();
     int k=G.Vertex(P,N,FLinearColor(Sat((.76-N.Z)*3.6),.08,.83));
     if(i&&j)G.Quad(k-1026,k-1,k,k-1025);
   }
 }
 G.Finish(Massif);
}

float ASpurWalker::MicroHeight(double X,double Y,float H)const{
 double x=X-23500,y=Y-19000;
 if(FMath::Abs(x)<800&&FMath::Abs(y)<800){
    double s=.77*x+.638*y,t=-.638*x+.77*y;
    double half=FMath::Clamp(48.+.094*t,9.,79.);
    double Edge=FMath::Abs(s-6*FMath::Sin(.041*t)-65);
    double Cut=Sat((half-Edge)/7)*Sat((698-FMath::Abs(t))/77.);
    return H-Cut*(45+94*Sat((t-100)/490.));
 }
 x=X-229000;y=Y-42000;
 if(FMath::Abs(x)<390&&FMath::Abs(y)<880){
    // Continuous, monotone face for the heightfield. A small bulge below the channel
    // blocks a straight tool shaft without creating a false floor behind the crest.
    double z=Sat((x+50)/100);
    double Tooth=FMath::Square(FMath::Sin(y*.027+z*11));
    double LeftFace=z+.028*FMath::Sin(z*PI*10+.6*Tooth);
    double Middle=z+.12*FMath::Exp(-FMath::Square((z-.61)/.127))-.039*Tooth;
    double Right=z+.136*FMath::Exp(-FMath::Square((z-.72)/.152));
    Middle-=(.12*FMath::Exp(-FMath::Square(.11/.127))-.039*FMath::Square(FMath::Sin(5.5)))*4*z*(1-z);
    double Step=FMath::Lerp(FMath::Lerp(LeftFace,Middle,double(Sat((y+236)/95))),Right,double(Sat((y-153)/113)));
    double Wall=108600+800*Sat(z+(Step-z)*Sat(z*10)*Sat((1-z)*9));
    double u=FMath::Abs(y);
    // Fractured shoulders, an asymmetric cornice and an ablation notch.
    double Tower=(205+114*FMath::Sin(y*.024)+69*FMath::Cos(.038*x+.018*y)
        +47*FMath::Sin(.013*x-.063*y))*Sat((u-400)/183)*Sat((310-FMath::Abs(x))/198);
    Tower+=Sat((u-27)/117)*Sat(z*3)*Sat((244.-x)/193.)*
        (41*FMath::Sin(y*.017)+22*FMath::Sin(y*.039+z*2)+13*FMath::Cos(y*.061));
    Tower+=Sat((u-390)/121)*Sat((308-FMath::Abs(x))/76)*74*FMath::Sin(x*.021+y*.046);
    Tower+=Sat(z*6)*Sat((1-z)*5)*Sat((u-55)/77)*13*FMath::Sin(y*.084+z*6);
    return FMath::Lerp(double(H),Wall+Tower,double(Sat((793-FMath::Abs(y))/92)*Sat((345-FMath::Abs(x))/95)));
 }
 if(FMath::Abs(X-86526)<1720&&FMath::Abs(Y-86351)<1560){
    const double a=(X-86526)*.526+(Y-86351)*.851,b=(Y-86351)*.526-(X-86526)*.851;
    double r=FMath::Abs(FMath::Abs(b)-844+.17*a+41*FMath::Sin(.024*a+.009*b));
    double lip=Sat((477.-r-.2*FMath::Abs(a))/251.)*Sat((581.-FMath::Abs(a))/342.);
    H+=lip*(1010+56*FMath::Sin(.017*a+.008*b)+36*FMath::Cos(.048*b-.022*a)+b*.126);
 }
 if(DidTurn&&FMath::Abs(X-307620)<1200&&FMath::Abs(Y-28300)<1200){
    const double a=(X-307620),b=(Y-28300);
    H+=Sat(1.-(a*a+b*b)/960000.)*Sat(1.-(a*a+b*b)/960000.)*
       (67+14*FMath::Cos(.008*a+.009*b)+6*FMath::Sin(.013*b));
 }
 return H;
}
void ASpurWalker::VeyraSurvey(){
 double best=1.e20;
 for(int i=0;i<Marks.Num();i++){
   double D=V3::DistSquared(Feet,Marks[i]);
   if(D<best){best=D;LocalMark=i;}
 }
 if(Phase==EPhase::Walk&&!Inside&&Speed>35&&Warn<=0&&Gust<=0&&NearDist>2150){
   // Check both route directions, including the ten side traverses.
   auto Crossing=[&](int a,int b,int id){
      const V3 Site=FMath::Lerp(Marks[a],Marks[b],.247+.073*(id%3));
      if(V3::DistSquared2D(Feet,Site)>1760.*1760.)return;
      FString Key=FString::Printf(TEXT("weather-%d-%d"),id,int(DidTurn));
      if(Crossed.Contains(Key))return;
      Crossed.Add(Key);
      V3 Ahead=Dir.GetSafeNormal2D(),Side=V3::UpVector^Ahead;
      switch((id+(DidTurn?2:0))%4){
        case 0:case 3:{
          if(id%4==3&&!RockMoving){
             V3 Origin=Land(Feet+Ahead*438+Side*378)+Up(165);
             ThrowStone(Origin,-Side*279+Up(47));
             Say(TEXT("Steinschlag von rechts    /    stehen bleiben oder ausweichen"),2.4);break;
          }
          ReleaseSite=Land(Feet+Ahead*FMath::Clamp(Speed*3.7f,540.f,1170.f));
          Warn=7.2;Sound(9,.72);Say(TEXT("Schneebrett voraus    /    Abstand halten oder kurz vor dem Einschlag G"),4);break;
        }
        case 1: Gust=6.5;Sound(22,.51);Say(TEXT("Seitenwind    /    C   tief gehen     ·     G   abstützen"),3.1);break;
        case 2:
          Gust=4.2;Chip(Land(Feet+Ahead*240+Side*57));Sound(28,.88);
          Say(TEXT("Eis knackt unter der Last    /    C   langsam über die Platte"),3);break;
      }
   };
   if(LocalMark<26){
      if(LocalMark>0)Crossing(LocalMark-1,LocalMark,LocalMark);
      if(LocalMark<25)Crossing(LocalMark,LocalMark+1,LocalMark+1);
   }
   for(int i=0;i<Forks.Num();i++)Crossing(Forks[i].X,i+26,26+i);
 }
 Place=Names[LocalMark];
 Code=FString::Printf(TEXT("%c%02d"),LocalMark<26?'M':'V',LocalMark<26?LocalMark:LocalMark-25);
 if(best<1600.*1600.){
   FString& History=DidTurn?Back:Way;
   if(LocalMark>=26&&!History.Contains(Code))History+=Code+TEXT(" ");
   if(LocalMark==6&&!Crossed.Contains(Code)){LooseStone();}
   if(LocalMark==17&&!Crossed.Contains(TEXT("help-seen"))&&!Crossed.Contains(TEXT("aid-17"))){
      Crossed.Add(TEXT("help-seen"));Sound(35,.47);Say(TEXT("Scherbengrund    /    Seilschaft braucht einen Verband"),4);
   }
   if(LocalMark==12&&DidTurn&&!Crossed.Contains(TEXT("debris-12"))){
      Crossed.Add(TEXT("debris-12"));Spatial(34,Marks[12],.99);
      Say(TEXT("Glockenschacht    /    Frischer Schutt am oberen Rand"),4);
   }
 }
}
bool ASpurWalker::Slick(V3 P)const{
 V3 D=P-V3(23500,19000,0);
 if(D.SizeSquared2D()<900*900)return D.Y*.77-D.X*.638>110;
 if(DistanceXY(P,V3(47000,51500,0))<1200)return FMath::Abs(FMath::Abs(.77*(P.X-47000)+.64*(P.Y-51500))-300)<140;
 return DistanceXY(P,V3(86000,85500,0))<13200&&FMath::Abs(P.Y-85500-.85*(P.X-86000))<1920;
}
void ASpurWalker::JumpRequest(){
 if(Inside||Entrapped>0||Belaying)return;
 if(Phase==EPhase::Drop&&Grace<=0){if(Velocity3D.Z<0&&Feet.Z-FloorAt(Feet)<32)JumpBuffer=.099;return;}
 if(Phase!=EPhase::Walk&&!(Phase==EPhase::Drop&&Grace>0))return;
 if(LastJump>0||TooSteep(Feet)||Normal(Feet).Z<.66||Health<6){Say(TEXT("Kein stabiler Absprung"),.8);return;}
 const bool Grounded=Phase==EPhase::Walk;
 V3 Launch=Grounded?Dir*Speed:Velocity3D;
 if(Grounded){Jumping=true;Change(EPhase::Drop);Slips--;Sound(12,.22);}
 else Slips=FMath::Max(0,Slips-1);
 Jumping=true;Grace=JumpBuffer=0;
 float H=FMath::Lerp(VProfile[4],VProfile[5],Sat(Weight()/24.))*(.64+.36*Sat(Reserve/35));
 Velocity3D=Launch;Velocity3D.Z=FMath::Sqrt(1962.f*H)+981.f/180;
 Reserve=FMath::Max(0.f,Reserve-3.5f);
}
void ASpurWalker::LooseStone(){
 Crossed.Add(TEXT("M06"));
 ThrowStone(Land(Marks[6]+V3(588,-138,0))+Up(13),V3(-331,92,106));
 Say(TEXT("Geröllbalkon    /    Stein löst sich oberhalb"),2);
}
void ASpurWalker::ThrowStone(V3 P,V3 Velocity){
 Stone=P;RollSpeed=Velocity;RockMoving=true;RockSpin=0;Sound(9,.48);
}
void ASpurWalker::VeyraStep(float Dt){
 LastJump=FMath::Max(0.f,LastJump-Dt);
 Grace=FMath::Max(0.f,Grace-Dt);
 for(int i=0;i<2;i++){
   Swing[i]=FMath::Max(0.f,Swing[i]-Dt);
   if(Blow[i]>0&&(Blow[i]-=Dt)<=0){Strike(i,Stroke[i]);Swing[i]=.135f;}
 }
 Gust=FMath::Max(0.f,Gust-Dt);
 BagBlend=FMath::FInterpConstantTo(BagBlend,BagOpen?1.f:0.f,Dt,2.7f);
 if(JumpBuffer>0){JumpBuffer-=Dt;if(Phase==EPhase::Walk&&LastJump==0)JumpRequest();}
 if(Jumping&&Wish.Size2D()>.2){
    V3 S=V3::UpVector^Velocity3D.GetSafeNormal2D();
    V3 Intent=Forward(Look)*Wish.X+Forward(Look+90)*Wish.Y;
    Velocity3D+=S*(Intent|S)*Dt*87;
 }
 if(RockMoving){
   RollSpeed.Z-=981*Dt;Stone+=RollSpeed*Dt;RockSpin+=RollSpeed.Size()*Dt/12;
   double Base=Z(Stone)+12;
   if(Stone.Z<Base){
     Stone.Z=Base;V3 N=Normal(Stone);
     double W=FMath::Max(0.,-(RollSpeed|N));
     if(W>75)Sound(12,Sat(W/650));
     RollSpeed=(RollSpeed+N*W*1.31)*.936;
     if(N.Z>.80)RollSpeed-=RollSpeed.GetSafeNormal()*FMath::Min(RollSpeed.Size(),Dt*514.);
     if(RollSpeed.Size()<26){RockMoving=false;RollSpeed=V3::ZeroVector;UE_LOG(LogTemp,Display,TEXT("VEYRA stone resting %s"),*Stone.ToString());}
   }
   if(V3::Dist(Feet+Up(36),Stone)<50&&RollSpeed.Size()>145){
     Health=FMath::Max(1.f,Health-7);Impact=.52;RollSpeed*=-.35;Say(TEXT("Treffer am Bein"));
   }
 }
}
bool ASpurWalker::NearBag()const{return !BagOn&&V3::Dist(Feet,BagPos)<172;}
void ASpurWalker::PackAction(int Op){
 if(Phase!=EPhase::Walk||Speed>28||Inside||Entrapped>0){Say(TEXT("Erst draußen sicher stehen bleiben"));return;}
 V3 Spot=Land(Feet+Forward(Look)*88+Forward(Look+90)*11);
 bool SafeDrop=FMath::Abs(Spot.Z-Feet.Z)<42&&Normal(Spot).Z>.78&&!PushCamp(Spot,18);
 if(Op==0){
   if(Axes[0]||Axes[1]){Say(TEXT("1 / 2    Geräte zuerst verstauen"));return;}
   if(BagOn){
     if(!SafeDrop){Say(TEXT("Hier kippt der Sack. Flachere Stelle suchen."));return;}
     BagPos=Spot;BagOn=false;BagOpen=false;Pitch=-46;Say(TEXT("Abgesetzt    /    I   öffnen"));
   }else if(NearBag()){
     BagOpen=!BagOpen;
     Look=Heading=(BagPos-Feet).Rotation().Yaw;Pitch=BagOpen?-56:-28;
     Say(BagOpen?TEXT("Hauptfach    /    E   Flasche herausnehmen"):TEXT("Geschlossen    /    U   schultern"));
   }else{Say(FString::Printf(TEXT("Gepäck    /    %.0f m entfernt    ·    M   Karte"),V3::Dist(Feet,BagPos)/100));return;}
 }else if(Op==1){
   if(!NearBag()||BagOpen||Axes[0]||Axes[1]){Say(TEXT("Am geschlossenen Sack beide Geräte verstauen"));return;}
   BagOn=true;Pitch=6;Say(FString::Printf(TEXT("Geschultert    /    Last %d"),Weight()));
 }else if(Op==2){
   if(Axes[1]){Say(TEXT("2    rechte Hand freimachen"));return;}
   if(Bottle==2&&V3::Dist(Feet,BottlePos)<174)Bottle=1;
   else if(Bottle==3&&Linked&&V3::Dist(Feet,Nina)<235)Bottle=1;
   else if(Bottle==1&&Linked&&V3::Dist(Feet,Nina)<235){Bottle=3;BottlePos=Nina;Say(TEXT("Nina trägt die Flasche"));Sound(6);return;}
   else if(NearBag()&&BagOpen&&Bottle<2)Bottle=1-Bottle;
   else{Say(TEXT("Flasche oder offenes Hauptfach außer Reichweite"));return;}
   Say(Bottle==1?TEXT("J   trinken     X   abstellen     E   zurück oder an Nina"):TEXT("Flasche verstaut"));
 }else{
   if(Bottle!=1||!SafeDrop)return;
   BottlePos=Spot;Bottle=2;Say(TEXT("Flasche abgestellt    /    E   aufnehmen"));
 }
 Sound(6);
}
void ASpurWalker::ToolAction(int Side){
 if(Hands[Side].Held||Drill||(Side==1&&Bottle==1)){Say(TEXT("Hand belegt"));return;}
 Axes[Side]=!Axes[Side];Pull[Side]=0;Swing[Side]=0;Sound(6);
 Say(FString(Side?TEXT("Rechts"):TEXT("Links"))+(Axes[Side]?TEXT("    /    Gerät gezogen"):TEXT("    /    verstaut")),.8);
}
void ASpurWalker::Strike(int I,float Charge){
 if(!Axes[I]){Say(I?TEXT("2    rechtes Eisgerät ziehen"):TEXT("1    linkes Eisgerät ziehen"),.9);return;}
 if(Drill||Hands[I].Timer>0)return;
 Swing[I]=.28;
 if(!OnWall()){
   V3 Tip=Feet+Up(145)+Forward(Look+90)*(I?23:-23);
   for(int k=0;k<100;k+=3){
     V3 P=Tip+FRotator(Pitch,Look,0).Vector()*k;
     if(Z(P)>P.Z){Chip(P);Sound(2);return;}
   }
   Sound(6,.17);return;
 }
 Stroke[I]=Charge;
 if(Charge>.36&&LocalMark==8&&FMath::Abs(Feet.Y-42000)<155&&Feet.Z>108720&&Feet.Z<109030){
    Hands[I].Held=false;Impact=.18;Sound(2);Say(TEXT("Schaft an der Wulst    /    kürzer schlagen"),1);return;
 }
 Grip(I);
}
