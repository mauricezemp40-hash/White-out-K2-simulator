#include "Surface.h"
#include "EngineUtils.h"

int ASpurWalker::LastClip()const{
 for(int i=Pins.Num()-1;i>=0;i--)if(Pins[i].Clipped)return i;
 return -1;
}
int ASpurWalker::ReachPin()const{
 int Index=-1;double Range=Veyra?128:104;
 for(int i=0;i<Pins.Num();i++){
   double D=V3::Dist(Feet+Up(121),Pins[i].Position);
   if(D<Range){Index=i;Range=D;}
 }
 return Index;
}
int ASpurWalker::IceType(V3 P)const{
 // Stable material structure in the mountain frame, independent of camera and frame rate.
 if(Veyra&&FMath::Abs(P.X-229000)<360&&FMath::Abs(P.Y-42000)<870){
    if(P.Y<41860)return 0;
    if(P.Y<42145&&P.Z>108888&&P.Z<109010)return 1;
    return P.Y>42150?2:0;
 }
 if(Veyra){
    if(P.X>=205700&&P.X<=208700&&P.Y>=89500&&P.Y<=91400&&SeracHeight(P.X,P.Y)>.5)return 0;
    float InBank=0;
    int BankId=BankType(P.X,P.Y,InBank);
    if(InBank>.2&&BankId>0)return BankId==1?3:BankId==4?2:0;
    if(FMath::Abs(P.X-291000)<11000&&FMath::Abs(P.Y-5500)<11600)
       return FMath::Sin(P.Y*.00115+P.X*.00156)>.79?2:0;
    if(P.X>=226600&&P.X<=234700&&FMath::Abs(P.Y-42000)<16700){
       double seam=(P.Y-42000)*.01+.22*(P.X-229000)*.01+3.2*FMath::Sin(P.Z*.0012);
       if(seam<-112||seam>120||(seam<-21&&seam>-59&&FMath::Sin(P.Z*.0021+seam*.22)<.24))return 3;
       return seam>36||FMath::Sin(seam*.34+P.Z*.0029)>.85?2:0;
    }
    if(P.X<27500||(P.X>134000&&P.X<210000)||(P.X>242000&&P.X<398000)||P.X>499000)return 3;
    return Slick(P)?2:0;
 }
 if(Seam&&P.X>4000&&P.X<4490&&FMath::Abs(P.Y)<885){
    if(P.Y<-592)return 3;
    if((P.Z>284&&P.Z<399&&P.Y<150)||P.Y>524)return 1;
    return P.Z>663?2:0;
 }
 float G=FMath::PerlinNoise2D(FVector2D(P.X*.0017+8.9,P.Y*.0021+P.Z*.0037));
 if(Long&&P.X>284000&&P.X<560000&&G>-.15)return 3;
 return G>.29?1:G<-.26?2:0;
}
void ASpurWalker::ServerChip_Implementation(FVector_NetQuantize10 P){
 if(P.ContainsNaN()||V3::Dist(P,PeerFeet)>280)return;
 SharedChips.Add(P);if(SharedChips.Num()>44)SharedChips.RemoveAt(0);
}
void ASpurWalker::Chip(V3 P){
 ChipSpot=P;ShardAge=0;
 if(GetNetMode()!=NM_Standalone)ServerChip(P);
 Cuts.Add(P);
 if(Cuts.Num()>80)Cuts.RemoveAt(0);
}
void ASpurWalker::ServerRack_Implementation(FVector_NetQuantize10 P,FVector_NetQuantizeNormal Axis,int32 Op){
 if(P.ContainsNaN()||Axis.ContainsNaN()||V3::Dist(P,PeerFeet+Up(121))>130||Op<0||Op>2)return;
 if(!Op){
   if(!PeerWall||SharedPins.Num()>=6||Axis.Size()<.7)return;
   for(auto& I:SharedPins)if(V3::Dist(P,I.Position)<24)return;
   FIcePoint K;K.Position=P;K.Axis=Axis.GetSafeNormal();SharedPins.Add(K);
 }else{
   int i=SharedPins.IndexOfByPredicate([&](const FIcePoint& Pin){return V3::Dist(Pin.Position,P)<3;});
   if(i<0)return;
   if(Op==1&&RopeMate)SharedPins[i].Clipped=true;
   if(Op==2)SharedPins.RemoveAt(i);
 }
}
void ASpurWalker::ReadBack(){
 if(GetNetMode()==NM_Standalone)return;
 if(!HasAuthority()&&!Seam){
    for(TActorIterator<ASpurWalker> A(GetWorld());A;++A)if(A->SharedSeam){
       StartSeam();break;
    }
 }
 Pins=SharedPins;
}
void ASpurWalker::RackOp(V3 P,V3 Axis,int Op){
 if(GetNetMode()!=NM_Standalone){ServerRack(P,Axis,Op);return;}
 if(Op==0){
   FIcePoint Pin;Pin.Position=P;Pin.Axis=Axis;
   if(Veyra){
      Pin.Rock=IceType(P)==3;int& N=Pin.Rock?RockRack:IceRack;
      if(N<1)return;N--;
      Pin.Integrity=IceType(P)==1?.58f:IceType(P)==2?.82f:1.f;
   }
   Pins.Add(Pin);
 }
 else if(int n=ReachPin();n>=0){
   if(Op==1)Pins[n].Clipped=true;
   if(Op==2)CollectPin(n);
 }
}
void ASpurWalker::AnchorAction(){
 if(!OnWall()||Phase==EPhase::Ready){Say(TEXT("Erst an der Wand Halt suchen"));return;}
 int i=ReachPin();
 if(i>=0&&!Pins[i].Clipped){
   if(!HasRope()&&!Veyra){Say(TEXT("Ohne Seil bleibt die Schraube unbelastet   /   R"));return;}
   RackOp(Pins[i].Position,Pins[i].Axis,1);
   Drill=false;Bore=0;Sound(4);Say(TEXT("Seil eingehängt"));return;
 }
 if(!Veyra&&Pins.Num()>=6){Say(TEXT("Alle Schrauben gesetzt"));return;}
 if(!Hands[0].Held){Say(TEXT("Erst das linke Gerät setzen   /   LMT"));return;}
 V3 Spot;
 if(SurfaceClimb){
    Spot=Land(AlongFace(WallBase,Face,124)+Forward(Heading+90)*15);
    if(V3::Dist(Spot,Feet+Up(123))>124){Say(TEXT("Näher an die Wand steigen"));return;}
 }else if(!TraceIce(Feet+Forward(Heading+90)*16,Feet.Z+123,Spot)||V3::Dist(Spot,Feet+Up(123))>85){
    Say(TEXT("Wand außer Reichweite"));return;
 }
 if(Veyra&&(IceType(Spot)==3?RockRack:IceRack)<=0){
   Say(IceType(Spot)==3?TEXT("Felshaken leer    /    am Lager nachpacken"):TEXT("Eisschrauben leer    /    am Lager nachpacken"));return;
 }
 if(!Veyra&&IceType(Spot)==3){Say(TEXT("Fels    /    hier greift keine Schraube"));Sound(2);return;}
 for(auto& Pin:Pins)if(V3::Dist(Spot,Pin.Position)<32){Say(TEXT("Bereits belegt"));return;}
 if(Cuts.FilterByPredicate([&](V3 C){return V3::Dist(Spot,C)<12;}).Num()>=2){Say(TEXT("Ausgebrochenes Eis   /   seitlich versetzen"));return;}
 BoreSpot=Spot;BoreNormal=Normal(Spot);Bore=.001;Sound(6);
 if(Veyra){
   Drill=true;Hands[1].Held=false;
   Say(IceType(Spot)==3?TEXT("Felshaken   /   Mausrad aufwärts"):TEXT("Eisschraube   /   Mausrad aufwärts"),1.5);
 }
}
void ASpurWalker::TurnPin(float D){
 if(!Veyra||!Drill||!OnWall()||Bore<=0||!Hands[0].Held||D==0)return;
 Bore=FMath::Max(.001f,Bore+D*(IceType(BoreSpot)==3?.2f:.125f));
 Sound(29,.42);
 TickDrill(0);
}
void ASpurWalker::TickDrill(float Dt){
 if(!Drill||!OnWall()||(!Veyra&&!UsingF)||!Hands[0].Held){Bore=0;if(Veyra&&!Hands[0].Held)Drill=false;return;}
 if(Bore<=0)return;
 if(!Veyra)Bore+=Dt*(IceType(BoreSpot)==1?.54f:.84f);
 if(Bore>=1){
   RackOp(BoreSpot,BoreNormal,0);Chip(BoreSpot);Sound(10);Bore=0;
   Say(TEXT("Anker sitzt    /    F   Seil einhängen"),2);
 }
}
void ASpurWalker::ContactForces(float Dt){
 if(!OnWall())return;
 float Transfer=Veyra?(LegHurt(0)-LegHurt(1))*4.8f+(StepBlend[0]-StepBlend[1])*21.f:0.f;
 ShiftHip=FMath::FInterpTo(ShiftHip,Transfer+FootBias*11+(Shoes[0].Held==Shoes[1].Held?0.f:Shoes[0].Held?-6.f:6.f),Dt,6.f);
 PackSwing=FMath::FInterpTo(PackSwing,ShiftHip,Dt,3.7f);
 int Boots=int(Shoes[0].Held)+int(Shoes[1].Held);
 for(int i=0;i<2;i++){
   auto& A=Hands[i];auto& B=Shoes[i];
   float Side=.5f+ShiftHip*(i?1:-1)*.022;
   A.Load=A.Held?(Hands[1-i].Held?Side:1.f)*(1.16f-.28f*Boots)+(Bore>0?.44f:0.f):0;
   B.Load=B.Held?(Boots==2?Side:1.f)*(Wish.X>0?1.f:.65f):0;
   B.Endurance=FMath::Clamp(B.Endurance+Dt*(B.Held?(B.Load<.31f?6.f:-B.Load*(B.Crust==1?9:3)):15),0.f,100.f);
   if(B.Held&&(B.Endurance<.5f||(B.Crust==1&&B.Load>.83&&B.Endurance<82))){
      B.Held=false;B.Timer=.49;Impact=.45;Chip(B.Contact);Sound(2);Say(TEXT("Tritt weg    /    Alt + Klick"),.95);
   }
   if(Veyra&&B.Held&&LegHurt(i)>0){
      B.Endurance=FMath::Max(0.f,B.Endurance-Dt*B.Load*LegHurt(i)*3.75f);
      A.Load+=.22f*LegHurt(i);
   }
   if(Bore>0&&i==1)A.Load=0;
   if(A.Held){
      A.Endurance=FMath::Max(0.f,A.Endurance-Dt*(A.Load*4.35f+(A.Crust==1?1.4f:0.f)));
      if(A.Endurance<=0)A.Held=false;
   }
 }
}
void ASpurWalker::RopeNodes(TArray<V3>& Path)const{
 V3 A=(RopeMate?V3(RopeMate->PeerFeet):Nina)+Up(99);if(!Veyra||Linked||RopeMate)Path.Add(A);
 for(auto& P:Pins)if(P.Clipped)Path.Add(P.Position+P.Axis*(Veyra?12:6)-Up(Veyra?12:0));
 if(OnLip)Path.Add(Snag+Up(99));
 Path.Add(Feet+Up(99));
 // Insert contact points at intervening ridges; both renderer and payout use them.
 for(int pass=0;pass<4;pass++){
   bool Added=false;
   for(int i=0;i+1<Path.Num();i++){
     V3 X=Path[i],Y=Path[i+1],Hit;double Highest=4;
     for(int j=1;j<12;j++){
       V3 P=FMath::Lerp(X,Y,j/12.);double H=FloorAt(P)+4-P.Z;
       if(H>Highest){Hit=P+Up(H);Highest=H;}
     }
     if(Highest>4){Path.Insert(Hit,i+1);i++;Added=true;}
   }
   if(!Added)break;
 }
}

void ASpurWalker::FollowLead(float Dt){
 if(Trail.IsEmpty()){
   Belaying=PartnerWait=SecondClimbs=false;return;
 }
 V3 Delta=Trail[0]-Nina;
 double L=Delta.Size();
 SecondClimbs=FMath::Abs(Delta.Z)>Delta.Size2D()*.72;
 double D=(SecondClimbs?123.:335.)*Dt;
 if(L<=D+2){
   Nina=Trail[0];Trail.RemoveAt(0);
 }else Nina+=Delta*(D/L);
 for(int i=Pins.Num()-1;i>=0;i--){
    if(V3::Dist(Pins[i].Position,Nina+Up(121))<103){
       Chip(Pins[i].Position);CollectPin(i);Sound(10,.34);
    }
 }
 if(Trail.IsEmpty()){
    if(Belaying)Say(TEXT("Nina am Stand    /    Material wieder am Gurt"));
    Belaying=PartnerWait=SecondClimbs=false;LineUsed=0;
 }
}
