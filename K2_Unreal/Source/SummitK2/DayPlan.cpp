#include "Surface.h"

namespace {
// Stable across platforms and frame rates. No process-wide random state.
uint32 RouteDraw(int32 Seed,int32 Section,int32 Channel){
 uint32 N=uint32(Seed)*0x9e3779b9u+uint32(Section)*0x85ebca6bu+uint32(Channel)*0xc2b2ae35u;
 N^=N>>16;N*=0x7feb352du;N^=N>>15;N*=0x846ca68bu;
 return N^(N>>16);
}
}

void ASpurWalker::PlanDay(int32 Seed){
 // Veyra's networked terrain is common to all peers. Old saves keep
 // their unmodified terrain until the next new trip.
 Seed=GetNetMode()==NM_Standalone?FMath::Clamp(Seed,0,99999):3118;
 SpindriftTimer=0;Debris=FVeyraScree();for(float& T:GravelAge)T=1;
 if(Seed==MountainDay&&MountainDay!=0)return;
 MountainDay=Seed;
 DayPhase=Seed?.001f*(int(RouteDraw(Seed,0,0)%1499)-749):0.f;
 FMemory::Memzero(SlopesX);
 for(int i=1;i<=25;i++){
    auto& S=Slopes[i];S=FTraverse();
    if(!Seed)continue;
    S.Line=(Marks[i]-Marks[i-1]).GetSafeNormal2D();
    S.Side=V3::UpVector^S.Line;
    S.Right=(RouteDraw(Seed,i,1)&1)?1:-1;
    S.Shape=1+(RouteDraw(Seed,i,2)%4);
    if(i<=2&&S.Shape==2)S.Shape=1;
    if(i>=18&&S.Shape==1)S.Shape=2;
    const bool Hard=S.Shape==1||S.Shape==2;
    S.Across=Hard?461+RouteDraw(Seed,i,3)%453:1040;
    S.Length=Hard?322+RouteDraw(Seed,i,4)%191:831;
    S.Height=Hard?235.f+int(RouteDraw(Seed,i,5)%289):S.Shape==3?54.f:-17.f;
    S.Site=FMath::Lerp(Marks[i-1],Marks[i],.379+.0001*(RouteDraw(Seed,i,6)%2270));
    S.Site+=S.Side*S.Right*(Hard?S.Across+283.:397.);
    // Broad phase for the terrain sampler. Bins never span two scarps.
    int Start=FMath::Max(0,int((S.Site.X-1870)/4000));
    int End=FMath::Min(149,int((S.Site.X+1870)/4000));
    for(int j=Start;j<=End;j++)SlopesX[j]=i;
 }
 // Rebuild the existing near tiles that overlapped either day's sites.
 // Keep the expensive massif, camp and lake meshes between trips.
 for(const auto& Entry:Tiles){
    auto K=Entry.Key;if(K.X<0)continue;
    V3 Mid(X0+(K.X+.5)*6400,Y0+(K.Y+.5)*6400,0);
    for(int j=1;j<=25;j++){
       V3 A=Marks[j-1],B=Marks[j];
       if(Mid.X> A.X-6500&&Mid.X<B.X+6500&&
         Mid.Y>FMath::Min(A.Y,B.Y)-6500&&Mid.Y<FMath::Max(A.Y,B.Y)+6500){
         Tile(Entry.Value,K.X,K.Y,64,1,false);break;
       }
    }
 }
}

int32 ASpurWalker::BankType(double X,double Y,float& Weight)const{
 Weight=0;int B=int(X/4000);if(B<0||B>=150)return 0;
 int ID=SlopesX[B];if(!ID)return 0;
 auto& S=Slopes[ID];
 double Dx=X-S.Site.X,Dy=Y-S.Site.Y;
 if(FMath::Abs(Dy)>1600||FMath::Abs(Dx)>1600)return 0;
 double u=(Dx*S.Line.X+Dy*S.Line.Y)/S.Length;
 double v=(Dx*S.Side.X+Dy*S.Side.Y)/S.Across;
 if(FMath::Abs(u)>1.5||FMath::Abs(v)>1.2)return 0;
 if(S.Shape<=2){
    double slot=FMath::Abs(v+.27)-.112;
    double split=FMath::Max(0.,-slot)*5.8;
    double D=FMath::Max(FMath::Abs(u+.34*v+.115*FMath::Sin(v*12)),FMath::Abs(v));
    Weight=Sat((1.-D)*2.72-split*1.66)*Sat(.95-.16*v+.13*u+.07*FMath::Sin(u*12-v*9));
 }else{
    Weight=Sat(1.-u*u-v*v);
    Weight=Weight*Weight*(3-2*Weight);
 }
 return Weight>0?S.Shape:0;
}

float ASpurWalker::BankDelta(double X,double Y)const{
 float Amount=0;
 return BankType(X,Y,Amount)?Slopes[SlopesX[int(X/4000)]].Height*Amount:0;
}
float ASpurWalker::DayGround(double X,double Y)const{
 // Interpolate on exactly the two triangles drawn by Tile. Cliff edges
 // therefore stop both the camera and the player's boots at the mesh.
 int B=int(X/4000);if(B<0||B>=150||!SlopesX[B])return 0;
 const V3& Mid=Slopes[SlopesX[B]].Site;
 if(FMath::Abs(Mid.Y-Y)>1830||FMath::Abs(Mid.X-X)>1830)return 0;
 double a=FMath::FloorToDouble(X*.01)*100,b=FMath::FloorToDouble(Y*.01)*100;
 double u=(X-a)*.01,v=(Y-b)*.01;
 float H=BankDelta(a,b);if(u+v<.000001)return H;
 return H*(1-FMath::Max(u,v))+BankDelta(a+100,b+100)*FMath::Min(u,v)
    +(u>=v?BankDelta(a+100,b):BankDelta(a,b+100))*FMath::Abs(u-v);
}

int32 ASpurWalker::ChangeType(int32 Index,bool Descent)const{
 int Kind=int(RouteDraw(MountainDay,Index,9)%8);
 if(Descent)Kind=(Kind+1+RouteDraw(MountainDay,Index,10)%7)%8;
 return Kind;
}

void ASpurWalker::CrossingEvent(int A,int B,int Index){
 // Primary and secondary legs have distinct outbound and return windows.
 double Factor=.224+.0001*(RouteDraw(MountainDay,Index,DidTurn?13:12)%2173);
 const V3 Site=FMath::Lerp(Marks[A],Marks[B],DidTurn?1.-Factor:Factor);
 if(V3::DistSquared2D(Feet,Site)>1760.*1760.)return;
 FString Key=FString::Printf(TEXT("weather-%d-%d"),Index,int(DidTurn));
 if(Crossed.Contains(Key))return;
 Crossed.Add(Key);
 V3 Ahead=Dir.GetSafeNormal2D();
 if(Ahead.IsNearlyZero())Ahead=(Marks[B]-Marks[A]).GetSafeNormal2D()*(DidTurn?-1.:1.);
 const int Right=(RouteDraw(MountainDay,Index,14)&1)?1:-1;
 V3 Side=(V3::UpVector^Ahead)*Right;
 int Kind=ChangeType(Index,DidTurn);
 if(Index<3&&(Kind==0||Kind==5))Kind=6;
 switch(Kind){
 case 0:
    ReleaseSite=Land(Feet+Ahead*FMath::Clamp(Speed*3.7f,540.f,1170.f));
    Warn=7.2;Sound(9,.72);Say(TEXT("Schneebrett voraus    /    Abstand halten oder kurz vor dem Einschlag G"),4);break;
 case 1:
    Gust=6.5;Sound(22,.51);Say(TEXT("Seitenwind    /    C   tief gehen     ·     G   abstützen"),3.1);break;
 case 2:
    Chip(Land(Feet+Ahead*240+Side*57));Sound(28,.88);
    if(Running&&!Careful)Gust=3.2;
    Say(TEXT("Eis knackt unter der Last    /    C   langsam über die Platte"),3);break;
 case 3:case 4:
    if(RockMoving)break;
    Debris=FVeyraScree();
    Debris.Origin=Land(Feet+Ahead*708+Side*524)+Up(220);Debris.Velocity=-Side*358+Up(81);
    Debris.Pending=Kind==4?3:1;Debris.Delay=1.37;
    Spatial(9,Debris.Origin,.81);
    Say(Right>0?TEXT("Steinschlag von rechts    /    stehen bleiben oder ausweichen"):TEXT("Steinschlag von links    /    stehen bleiben oder ausweichen"),2.9);
    break;
 case 5:
    if(Weather==0){SpindriftTimer=10;Sound(22,.61);Say(TEXT("Schneefahne    /    die Sicht bricht kurz ein"),3);break;}
    Gust=2.7;Sound(22,.61);break;
 case 6:
    if(Index<26&&Slopes[Index].Shape){
       const TCHAR* Name[]={TEXT(""),TEXT("Blocksturz"),TEXT("Eisbruch"),TEXT("Triebschnee"),TEXT("Blankeis")};
       Say(FString::Printf(TEXT("Funk    /    %s %s"),Name[Slopes[Index].Shape],
         Slopes[Index].Right*(DidTurn?-1:1)>0?TEXT("rechts der Mulde"):TEXT("links der Mulde")),3.7);
       Sound(35,.44);
    }else Spatial(34,Land(Feet+Side*865),.65);
    break;
 case 7:
    // A quiet leg, with a distant fall audible across the valley.
    Spatial(34,Land(Feet+Side*1200)+Up(167),.69);break;
 }
}

void ASpurWalker::DayPulse(float Dt){
 SpindriftTimer=FMath::Max(0.f,SpindriftTimer-Dt);
 for(float& T:GravelAge)T=FMath::Min(1.f,T+Dt);
 if(Debris.Pending>0&&(Debris.Delay-=Dt)<=0){
    if(!Debris.Spin.Num()&&!RockMoving){
       ThrowStone(Debris.Origin,Debris.Velocity);
    }else if(Debris.Spin.Num()<2){
       int32 SlotIndex=Debris.Spin.Num();
       V3 Move=(V3::UpVector^Debris.Velocity.GetSafeNormal2D())*(SlotIndex==0?-116.:167.);
       V3 Start=Debris.Origin+Move+Up(32+SlotIndex*39);
       Debris.Positions.Add(Start);
       Debris.Speeds.Add(Debris.Velocity*(SlotIndex==0?1.12:.82)-Move*.23);
       Debris.Spin.Add(0);
       Spatial(9,Start,.51);
    }
    Debris.Delay=Debris.Pending==3?.29f:.48f;Debris.Pending--;
 }
 if(RockMoving){
    RollBlock(Stone,RollSpeed,RockSpin,0,Dt);
    RockMoving=!RollSpeed.IsNearlyZero();
    if(!RockMoving)UE_LOG(LogTemp,Display,TEXT("VEYRA stone resting %s"),*Stone.ToString());
 }
 for(int32 i=0;i<Debris.Spin.Num();++i){
    if(!Debris.Speeds[i].IsNearlyZero())RollBlock(Debris.Positions[i],Debris.Speeds[i],Debris.Spin[i],i+1,Dt);
 }
}

bool FVeyraScree::Valid()const{
 if(Origin.ContainsNaN()||Velocity.ContainsNaN()||Origin.Size()>1200000||Velocity.Size()>4000||
    !FMath::IsFinite(Delay)||Delay<-.1||Delay>3||Pending<0||Pending>3||
    Spin.Num()>2||Positions.Num()!=Spin.Num()||Speeds.Num()!=Spin.Num())return false;
 for(int32 i=0;i<Spin.Num();i++){
    if(!FMath::IsFinite(Spin[i])||Speeds[i].ContainsNaN()||Positions[i].ContainsNaN()||
       Positions[i].Size()>1200000||Speeds[i].Size()>8000)return false;
 }
 return true;
}

void ASpurWalker::RollBlock(V3& P,V3& V,float& Angle,int32 Index,float Dt){
 const float Radius=Index==0?12.f:Index==1?8.f:15.f;
 V.Z-=981*Dt;P+=V*Dt;Angle+=V.Size()*Dt/Radius;
 double Base=Z(P)+Radius;
 if(P.Z<Base){
    P.Z=Base;V3 N=Normal(P);
    double W=FMath::Max(0.,-(V|N));
    if(W>75)Spatial(12,P,Sat(W/650));
    if(W>164){GravelAge[Index]=0;GravelAt[Index]=P-Up(Radius*.65);}
    V=(V+N*W*1.31)*.936;
    if(N.Z>.80)V-=V.GetSafeNormal()*FMath::Min(V.Size(),Dt*514.);
    if(V.Size()<26)V=V3::ZeroVector;
 }
 // A stone can hit once on its way past. A later bounce cannot drain
 // health every physics tick while the rock overlaps the player's leg.
 if(!(Debris.Tags&(1<<Index))&&V3::Dist(Feet+Up(36),P)<38+Radius&&V.Size()>145){
    Debris.Tags|=1<<Index;
    Health=FMath::Max(1.f,Health-7);Impact=.52;V*=-.35;Say(TEXT("Treffer am Bein"));
 }
}
