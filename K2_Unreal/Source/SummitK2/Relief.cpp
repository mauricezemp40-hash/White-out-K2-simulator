#include "Relief.h"
#include "Serialization/MemoryReader.h"

namespace VeyraMesh {
namespace {
 struct FVertex { FVector3f P,N;int32 M=0; };
 struct FModel { TArray<FVertex> V;TArray<int32> Indices; };
 struct FLibrary {
    FModel Mesh[Count];
    bool Ready=false;
    FLibrary(){
       TArray<uint8> File;
       if(!FFileHelper::LoadFileToArray(File,*(TourDir()/TEXT("Relief.bytes")))||File.Num()<8)return;
       FMemoryReader R(File);
       uint32 Signature=0,Number=0;R<<Signature<<Number;
       if(Signature!=0x32525956||Number!=Count)return;
       for(auto& Item:Mesh){
          int32 Num=0,Indices=0;
          R<<Num<<Indices;
          if(Num<3||Num>65535||Indices<3||Indices>500000||Indices%3||R.TotalSize()-R.Tell()<28*Num+4*Indices)return;
          Item.V.SetNum(Num);
          for(auto& V:Item.V){
             R<<V.P<<V.N<<V.M;
             if(V.M<0||V.M>=13||V.P.ContainsNaN()||V.N.ContainsNaN())return;
          }
          Item.Indices.SetNumUninitialized(Indices);
          for(int32& i:Item.Indices){R<<i;if(!Item.V.IsValidIndex(i))return;}
       }
       Ready=!R.IsError()&&R.AtEnd();
       UE_LOG(LogTemp,Display,TEXT("VEYRA Blender models=%u valid=%d"),Number,int(Ready));
    }
 };
}
bool Place(FForm& G,int Kind,V3 P,V3 X,V3 Y,V3 Z,FLinearColor Accent){
 static const FLibrary Library;
 if(!Library.Ready||Kind<0||Kind>=Count)return false;
 const auto& M=Library.Mesh[Kind];
 const int32 Start=G.P.Num();
 const FLinearColor Palette[]={{.012,.016,.021},{.041,.053,.064},Accent,{.331,.375,.403},
     {.07,.09,.104},{.68,.75,.81},{.87,.192,.011},{.96,.544,.019},
     {.03,.91,.87},{.02,.30,.97},{.94,.02,.82},{.93,.04,.42},{.07,.16,.79}};
 const V3 A=X/FMath::Max(1.e-9,X.SizeSquared()),B=Y/FMath::Max(1.e-9,Y.SizeSquared()),C=Z/FMath::Max(1.e-9,Z.SizeSquared());
 for(const auto& V:M.V){
    G.Vertex(P+X*V.P.X+Y*V.P.Y+Z*V.P.Z,(A*V.N.X+B*V.N.Y+C*V.N.Z).GetSafeNormal(),Palette[V.M]);
 }
 const int a=((X^Y)|Z)<0?1:2;
 const int32 j=G.Tri.AddUninitialized(M.Indices.Num());
 for(int k=0;k<M.Indices.Num();k+=3){
    G.Tri[j+k]=Start+M.Indices[k];
    G.Tri[j+k+1]=Start+M.Indices[k+a];
    G.Tri[j+k+2]=Start+M.Indices[k+3-a];
 }
 return true;
}
}

