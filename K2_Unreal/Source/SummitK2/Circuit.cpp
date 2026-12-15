#include "Surface.h"
#include "Misc/CommandLine.h"

// Drive the actual movement kernel. No writes to the player's saved game.
bool ASpurWalker::RunCircuit(int Route){
 SetTour(Route>0);
 struct FGate {V3 P; FString Name;};
 TArray<FGate> Gates;
 if(!Route){
   int Id=0;
   for(auto Pt:TArray<V3>{{21,-5,0},{35,-9,0},{52,-5,0},{69,2,0},{87,-27,0},{97,-27,0},{105,-32,0},{116,-22,0},{129,-15,0},{137,3,0},{155,0,0},{137,3,0},{122,23,0},{112,36,0},{99,39,0},{85,38,0},{80,25,0},{69,2,0},{36,10,0},{22,7,0},{0,0,0}}){
    Gates.Add({Land(Pt*100.),FString::FromInt(Id++)});
   }
 }else{
   auto Path=[&](bool Descend){
    TArray<FGate> List;
    for(auto& Seg:Passes){
      if(Seg.Code.EndsWith(TEXT("-X")))continue;
      int StageIndex=FCString::Atoi(*Seg.Code.Mid(1,1));
      bool Inner=StageIndex>=2&&StageIndex<=4;
      bool Cross=Route>2&&Inner;
      bool LeftBranch=((Route%2)==1)!=Descend;
      if(Route>=5){
       int Flags=Route-5;
       int Offset=StageIndex==1?0:StageIndex==5?7:1+2*(StageIndex-2);
       int Variant=(Flags>>Offset)&(Inner?3:1);
       LeftBranch=(Variant&1)==0;
       Cross=Inner&&Variant>=2;
      }
      // Append each half in route order below, including the actual traverse.
      if(Cross&&(Seg.Code[3]=='A'||Seg.Code[3]=='B')){
       if(!Seg.Code.EndsWith(TEXT("A1")))continue;
       auto Put=[&](FString Part,bool Rev=false){
         FString ID=Seg.Code.Left(3)+Part;
         for(auto& Item:Passes)if(Item.Code==ID){
           for(int K=0;K<8;K++)List.Add({Item.Points[Rev?8-K:K],ID});
         }
       };
       for(int I=1;I<5;I++)Put(FString(LeftBranch?TEXT("A"):TEXT("B"))+FString::FromInt(I));
       Put(TEXT("X"),!LeftBranch);
       for(int I=5;I<10;I++)Put(FString(LeftBranch?TEXT("B"):TEXT("A"))+FString::FromInt(I));
       continue;
      }
      if(Seg.Code.Contains(LeftBranch?TEXT("-B"):TEXT("-A")))continue;
      for(int K=0;K<8;K++)List.Add({Seg.Points[K],Seg.Code});
    }
    List.Add({Stops.Last(),TEXT("Top")});
    if(Descend)Algo::Reverse(List);
    Gates.Append(List);
   };
   Path(false);Path(true);
 }
 int Count=0,Climbs=0,Descents=0;double Total=0;
 const float Dt=1.f/90;
 for(auto& Gate:Gates){
   auto Goal=Gate.P;
   int Hold=0;
   double Prev=DistanceXY(Feet,Goal);
   int K=0;
   while(DistanceXY(Feet,Goal)>68&&Phase!=EPhase::Finish){
    if(Route&&Count!=0&&FMath::Abs(Feet.X-Goal.X)<230&&DistanceXY(Feet,Goal)<330&&Phase==EPhase::Walk&&((Feet.X-Goal.X)*(DidTurn?-1:1)>0))break;
    if(K>18000||Hold>600||Phase==EPhase::Knockout||Phase==EPhase::Slide||Phase==EPhase::Drop){
      UE_LOG(LogTemp,Display,TEXT("K2TEST Circuit%d FAIL %s count=%d phase=%d here=%s target=%s height=%.1f climb=%d down=%d hp=%.0f K=%d hold=%d yaw=%.1f dzL=%.1f dzR=%.1f"),Route,*Gate.Name,Count,int(Phase),*Feet.ToString(),*Goal.ToString(),Z(Feet),Climbs,Descents,Health,K,Hold,Heading,Hands[0].Contact.Z-Feet.Z,Hands[1].Contact.Z-Feet.Z);return false;
    }
    if(K%25==0){Survey();Toast-=.28;}
    if(Route&&!Ladder&&DistanceXY(Feet,V3(39900,-8420,0))<920)Interact();
    if(Breath<18&&Phase==EPhase::Walk){Wish=V3::ZeroVector;Speed=0;for(int J=0;J<2050;J++){Step(Dt);Age+=Dt;}continue;}
    if(Phase==EPhase::Walk){
      Wish=V3(1,0,0);Look=(Goal-Feet).Rotation().Yaw;Pitch=0;
      if(K>1&&Speed<1){
       Heading=Look;Down=Z(Feet+Forward(Look)*103)<Feet.Z-70||Z(Feet+Forward(Look)*46)<Feet.Z-44;
       Interact();
       if(Inside){Interact();return false;}
       if(OnWall()){if(Down)Descents++;else Climbs++;}
      }
    }else if(OnWall()){
      Wish=V3(Down?-1.:1.,0,0);Look=Heading;
      if(K%29==0||Phase==EPhase::Ready){Grip((K/29)%2);if(!Down)Crest();}
    }else Wish=V3::ZeroVector;
    auto Old=Feet;Step(Dt);Total+=V3::Dist(Old,Feet);Age+=Dt;Clock+=Dt;
    auto D=DistanceXY(Feet,Goal);
    if(V3::Dist(Old,Feet)<.01&&FMath::Abs(D-Prev)<.005)Hold++;else Hold=0;
    Prev=D;K++;
   }
   Survey();
   if(!Route&&Count==10){Interact();if(!Inside)return false;Interact();Look=180;}
   Count++;
 }
 bool Result=DidTurn&&Phase==EPhase::Finish&&Count==Gates.Num()&&DistanceXY(Feet,Stops[0])<300;
 UE_LOG(LogTemp,Display,TEXT("K2TEST Circuit%d %s gates=%d distance=%.1fm sim=%.1fs climbs=%d downs=%d slips=%d"),Route,Result?TEXT("PASS"):TEXT("FAIL"),Count,Total/100,Age,Climbs,Descents,Slips);
 return Result;
}
