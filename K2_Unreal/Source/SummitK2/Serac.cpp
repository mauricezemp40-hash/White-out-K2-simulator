#include "Surface.h"

// One isolated 30 x 19 m patch at M07. A low-cost surface model turns a stack
// of vertical blocks into a walkable fan. All contacts sample its triangles.
namespace {
 constexpr double WestEdge=205700, SouthEdge=89500;
 constexpr int Cx=120,Cy=76;
 constexpr double CellSize=25.;
 constexpr float Touchdown=5.6f, Settled=8.1f;
 const V3 Foot(207810,90440,0);
 constexpr int Offset(int X,int Y){return X+(Cx+1)*Y;}
 float Ease(float X){float F=Sat(X);return F*F*(3.f-2.f*F);}
 struct FSpire{float X,Y,Width,Depth,Height,Slip,Delay;};
 constexpr FSpire Spires[]={
   {150,-273,155,108,1170,879,.44},{-61,-192,158,91,1331,1138,.31},
   {96,-61,234,150,1588,1509,.26},{-129,37,127,91,1267,1132,.05},
   {34,161,212,118,1504,1656,0},{216,220,113,173,1244,798,.46},
   {-80,307,110,114,829,608,.19},{295,-157,103,216,968,664,.64}
 };
}

float ASpurWalker::SeracHeight(double X,double Y)const{
 if(FallPatch.IsEmpty())return 0;
 double x=(X-WestEdge)/CellSize,y=(Y-SouthEdge)/CellSize;
 if(x<0||x>=Cx||y<0||y>=Cy)return 0;
 int k=Offset(int(x),int(y));double a=x-int(x),b=y-int(y);
 return FallPatch[k]*(1.-FMath::Max(a,b))+FallPatch[k+Cx+2]*FMath::Min(a,b)
    +FallPatch[k+(a>=b?1:Cx+1)]*FMath::Abs(a-b);
}

void ASpurWalker::IcefallReset(float Seconds){
 if(BrokenIce)BrokenIce->ClearAllMeshSections();
 if(PowderCloud)PowderCloud->ClearAllMeshSections();
 IceVisible=false;IceFrame=-5;FallPatch.Reset();OrganWait=0;RegisterIndex=0;
 IcefallTime=(FMath::IsFinite(Seconds)&&Seconds>=0&&GetNetMode()==NM_Standalone)?FMath::Min(Seconds,Settled):-1.f;
 if(Veyra)BuildIcefall();
}

void ASpurWalker::BuildIcefall(){
 IceFrame=IcefallTime;
 FallPatch.SetNumUninitialized((Cx+1)*(Cy+1));
 FMemory::Memzero(FallPatch.GetData(),FallPatch.Num()*sizeof(float));
 // Offset the starts and let the outer pinnacles fall first. Each chunk
 // lengthens along the impact direction while losing height.
 for(int i=0;i<int(UE_ARRAY_COUNT(Spires));++i){
    const FSpire& S=Spires[i];
    float t=Sat((IceFrame-3.21-S.Delay)/2.16);
    double a=FMath::Square(t)*PI*.5,b=FMath::Sin(a),c=FMath::Cos(a);
    double impact=Ease((IceFrame-5.17-S.Delay)*1.3);
    double run=S.Slip*b;
    double w=S.Width*(.63+.37*c)+run*.48,h=S.Height*c+S.Width*1.38*b;
    double dx=Foot.X-WestEdge+S.X-run*.47;
    double dy=Foot.Y-SouthEdge+S.Y+impact*(S.Y*.48+FMath::Sin(i*44.)*49.);
    double d=S.Depth*(1.+impact*.33);
    int l=FMath::Max(1,int((dx-w-140)/CellSize)),r=FMath::Min(Cx-1,int((dx+w+140)/CellSize));
    int p=FMath::Max(1,int((dy-d-60)/CellSize)),q=FMath::Min(Cy-1,int((dy+d+60)/CellSize));
    for(int j=p;j<=q;j++){
       double v=(CellSize*j-dy)/d;
       double bend=27*FMath::Sin(v*3.1+i*19.3)+14*FMath::Sin(v*12+i);
       for(int k=l;k<=r;k++){
          double u=(CellSize*k-dx+bend+.16*v*d)/w;
          double dist=FMath::Pow(FMath::Pow(FMath::Abs(u),5.)+FMath::Pow(FMath::Abs(v),5.),.2);
          double edge=Ease((1.-dist)*FMath::Lerp(4.8,2.57,impact));
          if(edge==0)continue;
          double fracture=FMath::Abs(FMath::Sin(u*6.1+v*.73+i*.51));
          double ridge=1.-.071*v+.04*u-.089*dist-.052*FMath::Cos(u*4+v*3.4+i);
          ridge-=impact*(.59*Ease((.38-fracture)*3)+.18*FMath::Sin(15*u+i+v));
          float& H=FallPatch[Offset(k,j)];
          H=FMath::Max(H,float(h*edge*ridge));
       }
    }
 }
 if(IceFrame>Touchdown){
    for(int i=0;i<53;i++){
       float t=Ease((IceFrame-Touchdown-i*.009)/(.82+.43*FMath::Sin(37.f*i)));
       int x=83-int(t*(13+(31*i)%65)),y=38+int(t*((41*i)%62-31));
       for(int k=-3;k<=3;k++)for(int j=-2;j<=2;j++){
          float w=Sat(1.-FMath::Abs(k)*.26-FMath::Abs(j)*.39);
          float& H=FallPatch[Offset(x+k,y+j)];
          H=FMath::Max(H,t*(27+(i*47)%95)*w);
       }
    }
 }
 IceVisible=false;
}

void ASpurWalker::SeeIcefall(){
 if(!BrokenIce)return;
 if(DistanceXY(Feet,Foot)>17600){
    if(IceVisible){BrokenIce->ClearAllMeshSections();IceVisible=false;}return;
 }
 if(IceVisible||FallPatch.IsEmpty())return;
 FForm G,Puffs;
 G.P.Reserve(FallPatch.Num());G.Tri.Reserve(Cx*Cy*6);
 for(int j=0;j<=Cy;j++)for(int i=0;i<=Cx;i++){
    V3 P=Land(V3(WestEdge+i*CellSize,SouthEdge+j*CellSize,0));
    float H=FallPatch[Offset(i,j)];
    if(!H)P.Z-=3;
    V3 N=H?V3(Z(P.X-16,P.Y)-Z(P.X+16,P.Y),Z(P.X,P.Y-16)-Z(P.X,P.Y+16),32).GetSafeNormal():V3::UpVector;
    float Cloud=FMath::PerlinNoise2D(FVector2D(.073*i,.109*j))*.2;
    int K=G.Vertex(P,N,FLinearColor(.016,.94+Cloud-.61*Ease((N.Z-.64)*3),.65+.28*N.Z+Cloud));
    if(!i||!j)continue;
    if(H>0||FallPatch[K-1]>0||FallPatch[K-Cx-1]>0||FallPatch[K-Cx-2]>0)G.Quad(K-Cx-2,K-Cx-1,K,K-1);
 }
 // Small ejecta with individual ballistic arcs and ground contact.
 if(IceFrame>=5.02&&IceFrame<Settled){
    FRandomStream R(3694);
    for(int i=0;i<92;i++){
       double t=IceFrame-R.FRandRange(5.05,6.17);
       V3 A=Foot+V3(R.FRandRange(-1260,-190),R.FRandRange(-396,376),0);
       V3 V(-R.FRandRange(80,588),R.FRandRange(-337,363),R.FRandRange(45,168));
       float Radius=R.FRandRange(84,327);
       if(t<0)continue;
       A+=V*t;A=Land(A)+Up(41+V.Z*t);
       float Fade=Ease(t/.41)*Ease((Settled-IceFrame)/1.43);
       Billow(Puffs,A,Radius*(.62+.53*t),.72*Fade,i/92.f);
    }
    for(int i=0;i<290;++i){
       double t=IceFrame-R.FRandRange(5.02,6.21);
       V3 A=Foot+V3(R.FRandRange(-1320,-130),R.FRandRange(-390,390),0);
       V3 V(R.FRandRange(-840,196),R.FRandRange(-570,570),R.FRandRange(28,581));
       double R0=R.FRandRange(1,19);
       if(t<0||t>1.91)continue;
       A=Land(A)+Up(18)+V*t-Up(490.5*t*t);
       if(A.Z<Z(A))continue;
       V3 D=V.GetSafeNormal().RotateAngleAxis(t*490,V3::UpVector);
       G.Rod(A-D*R0,A+D*R0,R0*.72,FLinearColor(.017,.73,.78),4);
    }
 }
 G.Finish(BrokenIce);if(IceFrame>=5&&PowderCloud)Puffs.Finish(PowderCloud);IceVisible=true;
}

void ASpurWalker::IcefallStep(float Dt){
 if(Inside||Front||!Veyra)return;
 if(FMath::Abs(Feet.X-291000)<6200&&DistanceXY(Feet,Marks[11])<5480){
    if((OrganWait-=Dt)<=0){
       int slot=RegisterIndex++%3;
       V3 Source=Land(Marks[11]+V3(1280+slot*313,(slot-1)*1420,0))+Up(339);
       Spatial(40,Source,.27+.19*Storm,slot);OrganWait=2.76f+.36f*slot;
       if(slot==2)Spatial(41,Source,.28);
    }
 }
 if(GetNetMode()!=NM_Standalone||IcefallTime>=Settled)return;
 if(IcefallTime<0){
    if(FMath::Abs(Feet.X-Foot.X)>5350||DistanceXY(Feet,Foot)>5210)return;
    IcefallTime=0;Spatial(38,Land(Foot)+Up(91),.99);
    Say(TEXT("Untere Walze    /    Risse im Eisturm"),3.1);
 }
 float Prior=IcefallTime;
 IcefallTime=FMath::Min(IcefallTime+Dt,Settled);
 if(Prior<3.32f&&IcefallTime>=3.32f)Spatial(41,Land(Foot),.92);
 if(Prior<Touchdown&&IcefallTime>=Touchdown){
    Spatial(39,Land(Foot-V3(900,0,0)),1.12);
    if(DistanceXY(Feet,Foot)<3370)Gust=FMath::Max(Gust,1.83f);
 }
 if(IcefallTime<3.2f||(IcefallTime-IceFrame<1.f/30&&IcefallTime<Settled))return;
 const float OldFloor=Z(Feet);
 BuildIcefall();
 if(FMath::Abs(Feet.X-207100)<1650&&Feet.Y>89500&&Feet.Y<91400){
    float FloorNow=Z(Feet);
    if(FloorNow>OldFloor+13&&Feet.Z<FloorNow+32&&!Crossed.Contains(TEXT("tower-hit"))){
       Crossed.Add(TEXT("tower-hit"));Health=FMath::Max(1.f,Health-(Brace>0?3:14));
       Impact=.72;Shock=.65;Say(TEXT("Vom Eis erfasst"),2);
    }
    if(OnWall()&&FMath::Abs(OldFloor-FloorNow)>6)LeaveIce(false,0);
    if(Feet.Z<FloorNow)Feet.Z=FloorNow;
 }
 if(!FParse::Param(FCommandLine::Get(),TEXT("K2VTest")))SeeIcefall();
}

