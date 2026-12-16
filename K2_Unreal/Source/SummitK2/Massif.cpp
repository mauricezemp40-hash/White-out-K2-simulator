#include "Surface.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "Serialization/MemoryReader.h"

void ASpurWalker::CreateSky(){
 auto* M=LoadObject<UMaterialInterface>(nullptr,TEXT("/Game/K2/Materials/M_AnvilSky"));
 Overcast=UMaterialInstanceDynamic::Create(M,this);
 SkyShell=Piece();SkyShell->SetMaterial(0,Overcast);SkyShell->SetCastShadow(false);
 FForm Shell;
 for(int I=0;I<=24;++I)for(int J=0;J<=48;++J){
   V3 Ray=FRotator(-90+I*7.5,J*7.5,0).Vector();
   int K=Shell.Vertex(Ray*4200000.,-Ray,FLinearColor::White);
   if(I&&J)Shell.Quad(K-50,K-49,K,K-1);
 }
 Shell.Finish(SkyShell);
}

namespace {
struct FHeightPage {
 int W=0,H=0;
 TArray<float> Pixels;
 bool Read(const TCHAR* Name,bool Wide){
   TArray<uint8> Data;
   if(!FFileHelper::LoadFileToArray(Data,*(FPaths::ProjectDir()/TEXT("SourceData/Data")/Name)))return false;
   FMemoryReader R(Data);int Magic;
   if(!Wide)R<<Magic;
   R<<W<<H;
   int Skip=Wide?20:24;
   if(W<2||H<2||W>4096||H>4096||Data.Num()!=Skip+4*W*H)return false;
   R.Seek(Skip);Pixels.SetNumUninitialized(W*H);R.Serialize(Pixels.GetData(),Pixels.Num()*4);return true;
 }
 float Sample(double X,double Y)const{
   X=FMath::Clamp(X,0.,W-1.001);Y=FMath::Clamp(Y,0.,H-1.001);int I=int(X)+W*int(Y);
   float U=X-int(X),V=Y-int(Y);
   return FMath::Lerp(FMath::Lerp(Pixels[I],Pixels[I+1],U),FMath::Lerp(Pixels[I+W],Pixels[I+1+W],U),V);
 }
};
float Smooth(double T){float F=Sat(T);return F*F*(3-2*F);}
}
void ASpurWalker::MakeMassif(){
 FHeightPage Local,Range;
 if(!Local.Read(TEXT("K2.bytes"),false)||!Range.Read(TEXT("K2Range.bytes"),true)){
    UE_LOG(LogTemp,Error,TEXT("K2 missing DEM"));return;
 }
 FForm RidgeMesh;
 // North is +X, east is +Y. The source GeoTIFF starts at the north-west corner.
 // Centre high resolution page on the measured maximum at pixel (177,109).
 const double Top=Long?8800.33:5160.,Offset=Long?0.:354.;
 const double NXScale=Long?1.70:1.;
 auto Point=[&](double North,double East){
   double U=(North-Top)/NXScale,V=East-Offset;
   double Col=177+V/25.08655,Row=109-U/30.82127;
   double Edge=FMath::Min(FMath::Min(Col,Local.W-1-Col),FMath::Min(Row,Local.H-1-Row));
   double Broad=Range.Sample(236+V/75.261,185-U/92.463);
   double H=FMath::Lerp(Broad, double(Local.Sample(Col,Row)),double(Smooth(Edge/23.)));
   double Dx=North-FMath::Clamp(North,0.,Long?8800.:160.);
   double D=FMath::Sqrt(Dx*Dx+East*East);
   double Cut=Long?498.:89.;
   auto Noise=[&](double K){return FMath::PerlinNoise2D(FVector2D(North*K,East*K));};
   double Cracks=FMath::Abs(Noise(.0033))*.45+FMath::Abs(Noise(.009))*.36+FMath::Abs(Noise(.025))*.19;
   double Relief=(H-(Long?5150.:4963.))+(Cracks-.23)*78;
   // Join the foreground under the edge of the physical terrain, avoiding a second summit.
   double Under=Z(North*100,East*100)*.01-25.-FMath::Max(0.,D-Cut)*.46;
   double EdgeX=FMath::Max(FMath::Max(X0*.01-North,North-(X0+NX*Cell)*.01),FMath::Abs(East)-(NY*Cell*.005));
   double Far=FMath::Lerp(Under,Relief,double(Smooth((EdgeX+6)/(Long?340.:340.))));
   if(Front){
      Far=(H-5150.)*1.045+(Cracks-.21)*115;
      Far-=FMath::Abs(Noise(.0172)-Noise(.0082))*(48.+Sat((H-6200)/1200.)*44.);
   }
   return V3(North*100,East*100,Far*100);
 };
 TArray<double> X,Y;
 auto Grid=[](TArray<double>& G,double L,double R,double Fine){
    for(double V=L;V<R;V+=Fine)G.Add(V);
    for(double D=0;D<15500;D+=Fine*1.5+D*.019){G.Insert(L-D-Fine,0);G.Add(R+D);}
 };
 Grid(X,-650,10050,14); Grid(Y,-2700,2700,14);
 int Width=X.Num(),Height=Y.Num();
 TArray<V3> Points; Points.Reserve(Width*Height);
 for(auto East:Y)for(auto North:X)Points.Add(Point(North,East));
 for(int B=0;B<Height;B++)for(int A=0;A<Width;A++){
    int K=A+B*Width;V3 P=Points[K];
    V3 N=((Points[K+(A<Width-1)]-Points[K-(A>0)])^(Points[K+(B<Height-1)*Width]-Points[K-(B>0)*Width])).GetSafeNormal();
    double Cut=FMath::PerlinNoise2D(FVector2D(P.X*.000064,P.Y*.000084));
    float Exposed=Sat((.728-N.Z+Cut*.33)*3.22-Sat(P.Z/310000.)*.17);
    float Ao=Sat(.74+N.Z*.16+Cut*.3);
    int J=RidgeMesh.Vertex(P,N,FLinearColor(Exposed,.095,Ao));
    if(A&&B)RidgeMesh.Quad(J-Width-1,J-Width,J,J-1);
 }
 RidgeMesh.Finish(Massif);
 UE_LOG(LogTemp,Display,TEXT("K2CHECK relief %dx%d summit=%.0f"),Width,Height,Local.Sample(177,109));
}

void ASpurWalker::VeyraRange(){
 // Extend the perimeter with progressively wider strips down to remote valleys.
 FForm G;
 FHeightPage Range,Crags;
 if(!Range.Read(TEXT("K2Range.bytes"),true)||!Crags.Read(TEXT("K2.bytes"),false)){
    UE_LOG(LogTemp,Error,TEXT("Veyra panorama DEM missing"));return;
 }
 // The outer massif is visual scenery. The playable south face always
 // uses Veyra.bytes. See SourceData/Notices/K2_DATEN.md for attribution.
 constexpr int Side=416,Cols=Side*4,Rows=174;
 auto Position=[&](int i,double D){
    double t=(i%Side)/double(Side);
    int b=i/Side;
    // Walk all four edges once with identical winding at the seams.
    const FVector2D Corners[]={{0,0},{1,0},{1,1},{0,1},{0,0}};
    const FVector2D XY=FMath::Lerp(Corners[b],Corners[b+1],t);
    double x=XY.X,y=XY.Y;
    V3 P(X0+x*NX*Cell+(2*x-1)*D,Y0+y*NY*Cell+(2*y-1)*D,0);
    auto N=[&](double s){return double(FMath::PerlinNoise2D(FVector2D(P.X*s,P.Y*s)));};
    double wx=(P.X-331000)*.0114,wy=(P.Y-55000)*.0114;
    // Flanks of the western group resolve to the finer 30 m crop. Match
    // both data sets at the sampled summit, not at the centre of the file.
    double North=.96891*wx+.24740*wy,East=-.24740*wx+.96891*wy;
    double U=236+East/75.261,V=185-North/92.463;
    double H=Range.Sample(U,V);
    double xh=177+(U-240)*3.,yh=109+(V-243)*3.;
    double margin=FMath::Min(FMath::Min(xh,Crags.W-1.-xh),FMath::Min(yh,Crags.H-1.-yh));
    if(margin>0)H=FMath::Lerp(H,double(Crags.Sample(xh,yh)),double(Smooth(margin/30.)));
    double Folds=N(.000023),Broken=N(.000061);
    double Ridge=(H-4250.)*1.06;
    double Rock=Sat((H-5030.)/1670.);
    double Relief=Ridge+Rock*(88*Folds-94*FMath::Abs(Broken)-36*FMath::Abs(N(.000144)));
    // Use a different cut of the same relief on the horizon. A bend in
    // this strip prevents the telltale square silhouette of a raster edge.
    double Radius=FMath::Sqrt(North*North+East*East);
    if(Radius>11200){
       double Rim=FMath::Clamp(17000.-.97*(Radius-11200.),4800.,12420.)/Radius;
       double U2=227+(-.84*East+.54*North)*Rim/75.261;
       double V2=184+(.54*East+.84*North)*Rim/92.463;
       double Back=(Range.Sample(U2,V2)-4130.)*1.14+105+110*Folds+63*Broken;
       Relief=FMath::Lerp(Relief,Back,double(Smooth((Radius-11200.)/5350.)));
    }
    double Ground=Z(P)-365;
    double Edge=Smooth((D+1560)/226000.);
    // The nearer massifs move with the camera. Leave saddles and
    // sightlines to the much higher range on the celestial sphere.
    double Saddle=.60+.148*sin(3.0*atan2(East,North)+.54)+.055*Folds;
    double Blend=Smooth((D-15000.)/149000.);
    double Middle=Relief*Saddle-160.-Smooth((D-410000.)/540000.)*1390.;
    P.Z=FMath::Lerp(Ground,FMath::Lerp(Relief,Middle,Blend)*100.,Edge);
    return P;
 };
 TArray<V3> Grid;Grid.Reserve((Rows+1)*Cols);
 for(int j=0;j<=Rows;j++){
    double d=j==0?-3300:1700.+j*j*38.;
    for(int i=0;i<Cols;i++)Grid.Add(Position(i,d));
 }
 for(int j=0;j<=Rows;j++){
    for(int i=0;i<=Cols;i++){
       int c=i%Cols;
       V3 P=Grid[j*Cols+c];
       V3 T=Grid[j*Cols+(c+1)%Cols]-Grid[j*Cols+(c+Cols-1)%Cols];
       V3 R=Grid[FMath::Min(Rows,j+1)*Cols+c]-Grid[FMath::Max(0,j-1)*Cols+c];
       V3 N=(R^T).GetSafeNormal();
       float Rib=Sat((.78-N.Z)*3.55+.26*N.Y-.11*N.X);
       float SnowLine=Sat((P.Z-103000)/191000.);
       float Shelter=0;
       for(int s:{3,11}){
          V3 L=Grid[j*Cols+(c+Cols-s)%Cols],H=Grid[j*Cols+(c+s)%Cols];
          V3 A=Grid[FMath::Max(0,j-s)*Cols+c],B=Grid[FMath::Min(Rows,j+s)*Cols+c];
          Shelter+=Sat(((L.Z+H.Z+A.Z+B.Z)*.25-P.Z)/(15500.*s*.36))*.53;
       }
       int k=G.Vertex(P,N,FLinearColor(Rib*(1-.41*SnowLine),.065,.73+.25*Sat(N.Z)-.48*Shelter));
       if(i&&j)G.Quad(k-Cols-2,k-1,k,k-Cols-1);
    }
 }
 G.Finish(Massif);
}
