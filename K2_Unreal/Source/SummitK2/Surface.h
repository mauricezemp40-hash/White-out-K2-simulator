#pragma once
#include "Spur.h"
struct FForm
{
 TArray<V3> P,N;
 TArray<int32> Tri;
 TArray<FVector2D> UV;
 TArray<FLinearColor> C;
 TArray<FProcMeshTangent> Tangents;
 int32 Vertex(V3 A,V3 Normal,FLinearColor Color){
   N.Add(Normal); C.Add(Color); UV.Add({(A.X+.29*A.Z)/320.,(A.Y+.45*A.Z)/320.});
   V3 T=V3::VectorPlaneProject(V3::ForwardVector,Normal).GetSafeNormal();
   Tangents.Emplace(T.IsNearlyZero()?V3::RightVector:T,false);
   return P.Add(A);
 }
 void Quad(int32 A,int32 B,int32 D,int32 E){Tri.Append({A,D,B,A,E,D});}
 void Panel(V3 A,V3 B,V3 D,V3 E,FLinearColor Col){
    V3 Norm=((B-A)^(E-A)).GetSafeNormal();
    int32 I=Vertex(A,Norm,Col); Vertex(B,Norm,Col); Vertex(D,Norm,Col);Vertex(E,Norm,Col);Quad(I,I+1,I+2,I+3);
 }
 void Rod(V3 A,V3 B,double Radius,FLinearColor Col,int32 Sides=6){
   V3 X,Y;(B-A).GetSafeNormal().FindBestAxisVectors(X,Y);
   int32 I=P.Num();
   for(int32 J=0;J<=Sides;J++){
     float W=2*PI*J/Sides; V3 D=X*FMath::Cos(W)+Y*FMath::Sin(W);
     Vertex(A+Radius*D,D,Col);Vertex(B+Radius*D,D,Col);
     if(J){int K=I+2*J;Quad(K-2,K-1,K+1,K);}
   }
 }
 void Finish(PM* Mesh,bool Collision=false){
   if(P.IsEmpty()){Mesh->ClearAllMeshSections();return;}
   Mesh->CreateMeshSection_LinearColor(0,P,Tri,N,UV,C,Tangents,Collision,false);
 }
};
// Outer tents on the dry, windward bank. Share positions between cloth and contact.
inline V3 LakeTent(int Index){
  return Index==1?V3(840,-930,0):Index==2?V3(1370,-1560,0):V3(1910,-1810,0);
}
// Closed domes share positions with the obstacle list.
inline V3 DomeOffset(int Camp,int Index){
  static const V3 Lake[]={V3(836,875,0),V3(1654,400,0),V3(2010,1086,0),
     V3(2470,1650,0),V3(1270,1735,0),V3(59,1495,0),V3(-640,1100,0),V3(-1360,-980,0)};
  static const V3 High[]={V3(730,-693,0),V3(-799,-290,0),V3(257,833,0)};
  return Camp?High[Index]:Lake[Index];
}
inline int DomeCount(int Camp){return Camp?(Camp>=3?2:3):8;}
inline V3 Forward(float Yaw){return FRotator(0,Yaw,0).Vector();}
inline V3 Up(double Z){return V3(0,0,Z);}
inline float DistanceXY(V3 A,V3 B){return V3::Dist2D(A,B);}
inline float Sat(double X){return FMath::Clamp(X,0.,1.);}
inline FString TourDir(){return FPaths::ProjectDir()/TEXT("SourceData/Tour");}
