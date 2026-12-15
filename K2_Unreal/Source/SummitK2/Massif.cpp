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
