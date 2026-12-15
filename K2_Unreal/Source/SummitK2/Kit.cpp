#include "Surface.h"

int ASpurWalker::StockCount(int I)const{
 switch(I){
   case 0:return IceRack;
   case 1:return RockRack;
   case 2:return Snacks;
   case 3:return Dressings;
   case 4:return Bottles;
   case 5:return Inventory.Contains(92)?1:0;
   default:return 0;
 }
}
void ASpurWalker::MoveStock(int I,int Delta){
 if(!Veyra||I<0||I>5||FMath::Abs(Delta)!=1)return;
 if(Near>=5||NearDist>540||(!BagOn&&!NearBag())||Phase!=EPhase::Walk){
   StoreNote=TEXT("Umpacken geht mit dem Rucksack am Lager.");return;
 }
 int Limit[]={12,8,8,3,2,1};
 int& Supply=Depot[6*Near+I];
 int Count=StockCount(I);
 if((Delta>0&&(Supply<=0||Count>=Limit[I]))||(Delta<0&&Count==0)){
    StoreNote=TEXT("Vorrat leer oder Fach voll.");return;
 }
 if(I==4&&Delta<0&&Oxygen<100){
    StoreNote=TEXT("Angebrochene Flaschen bleiben bei dir.");return;
 }
 if(I==0)IceRack+=Delta;
 if(I==1)RockRack+=Delta;
 if(I==2)Snacks+=Delta;
 if(I==3)Dressings+=Delta;
 if(I==4){
    if(Delta>0&&Bottles==0)Oxygen=100;
    Bottles+=Delta;
    if(Bottles==0){Breathing=false;Inventory.Remove(75);}
    else Inventory.AddUnique(75);
 }
 if(I==5){if(Delta>0)Inventory.AddUnique(92);else Inventory.Remove(92);}
 Supply-=Delta;Sound(30,.41);
 StoreNote=Delta>0?TEXT("Eingepackt"):TEXT("Im Lager hinterlegt");
}
void ASpurWalker::CollectPin(int I){
 if(!Pins.IsValidIndex(I))return;
 if(Veyra){
    int& Count=Pins[I].Rock?RockRack:IceRack;
    if(Count>=(Pins[I].Rock?8:12)){Say(TEXT("Kein Platz am Gurt"));return;}
    ++Count;
 }
 Pins.RemoveAt(I);LineUsed=0;
}
bool ASpurWalker::RipPin(float Outward){
 int Index=LastClip();if(Index<0||!Veyra||Phase==EPhase::Hang)return false;
 FIcePoint& Pin=Pins[Index];
 // Gameplay stress, not real anchor load ratings. Integrate both long free falls
 // and high radial impact speed. Only the last loaded placement takes this shock.
 float Fall=FMath::Max(0.f,float(StartDrop.Z-Feet.Z));
 float Force=(.64f*Fall+.36f*Outward*Outward/1962.f)*(1+.012f*Weight());
 float Capacity=Pin.Integrity*(Pin.Rock?1430.f:1150.f);
 if(Force<Capacity){
    Pin.Integrity=FMath::Max(.24f,Pin.Integrity-.16f*Force/Capacity);
    return false;
 }
 V3 Spot=Pin.Position;Chip(Spot);Spatial(28,Spot,.95);
 Pins.RemoveAt(Index);Impact=.77;LineUsed=PayOut=Tension=0;
 // The previous clip, if present, gets the slack from the lost section.
 int Prior=LastClip();
 if(Prior>=0){
    Snag=Pins[Prior].Position-Up(99);
    Tether=FMath::Max(float(V3::Dist(Feet,Snag)+24),Tether+float(V3::Dist(Spot,Pins[Prior].Position)));
    Say(TEXT("Anker ausgerissen    /    nächster Punkt unter Last"),1.6);
 }else{
    Snag=Linked?Nina:Feet;Tether=FMath::Max(184.f,float(V3::Dist(Feet,Snag)+80));
    Say(TEXT("Letzter Anker ausgerissen"),2);
 }
 return true;
}
void ASpurWalker::Reconnect(){
 if(Phase!=EPhase::Hang||!Veyra||LastClip()<0||Rescuing)return;
 V3 Target;int K=LastClip();
 Face=-Pins[K].Axis.GetSafeNormal2D();
 if(Face.IsNearlyZero())Face=Forward(Heading);
 if(!TraceIce(Feet,Feet.Z+20,Target)||V3::Dist2D(Target,Feet)>134){
    Say(TEXT("Zur Wand pendeln   /   W   oder G zur Bergung"));return;
 }
 Heading=Look=Face.Rotation().Yaw;WallBase=Land(Target);
 Feet=WallBase-Face*25;SurfaceClimb=true;Rappel=false;
 Velocity3D=Wish=V3::ZeroVector;Tension=PayOut=0;Speed=0;Change(EPhase::Ready);
 for(int i=0;i<2;i++){Hands[i]=FGrip();Shoes[i]=FGrip();}
 Grip(0);Grip(0,true);
 Say(TEXT("Wieder an der Wand    /    rechte Seite nachsetzen"),1.6);
}
bool ASpurWalker::CanHelp()const{
 return Veyra&&LocalMark==17&&Phase==EPhase::Walk&&!Inside&&
    !Crossed.Contains(TEXT("aid-17"))&&DistanceXY(Feet,Marks[17]+V3(85,167,0))<252;
}
void ASpurWalker::GiveAid(){
 if(!CanHelp())return;
 if(!BagOn||Dressings<=0){Say(TEXT("Verband im Rucksack nötig    /    Hilfe ist freiwillig"));return;}
 --Dressings;Crossed.Add(TEXT("aid-17"));Sound(30,.7);
 Say(TEXT("Danke! Hinter der Sichelkante kannst du im Blinden Becken Schutz suchen."),6);
}
