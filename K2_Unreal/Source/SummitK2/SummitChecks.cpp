#include "Surface.h"
void ASpurWalker::WhiteTests(){
 auto Assert=[](bool b,const TCHAR* Label){UE_LOG(LogTemp,Display,TEXT("VEYRA %s %s"),Label,b?TEXT("PASS"):TEXT("FAIL"));};
 auto Time=[&](int n){for(int k=0;k<n;k++){Step(1.f/90);Age+=1.f/90;}};
 SetTour(true,16);
 Survey();int Supply=Depot[0];MoveStock(0,1);
 Assert(IceRack==7&&Depot[0]==Supply-1,TEXT("depot-to-harness"));
 MoveStock(0,-1);Assert(IceRack==6&&Depot[0]==Supply,TEXT("harness-to-depot"));
 for(int i=0;i<16;i++)MoveStock(1,1);
 Assert(RockRack==8&&Depot[1]==0,TEXT("finite-rock-stock"));
 Feet=Land(Marks[6]);Survey();MoveStock(1,-1);
 Assert(RockRack==8&&Depot[1]==0,TEXT("no-mid-route-restock"));
 GateStart();Interact();Strike(0,.11);Strike(1,.12);Grip(0,true);Grip(1,true);Time(22);
 Wish=V3::ForwardVector;
 for(int j=0;j<355&&Feet.Z<108888;j++){
    if(j%33==0){Strike((j/33)%2,.11);Grip((j/33)%2,true);}
    Time(1);
 }
 Wish=V3::ZeroVector;Time(20);Strike(0,.1);Time(25);
 AnchorAction();TurnPin(8);AnchorAction();
 Assert(IceRack==5&&LastClip()==0,TEXT("single-charge-ice"));
 Change(EPhase::Drop);Time(128);
 Assert(Phase==EPhase::Hang&&Tension>0,TEXT("elastic-hang"));
 auto H=Feet.Z;Rappel=true;Time(27);Rappel=false;
 Assert(Phase==EPhase::Hang&&Feet.Z<H-7,TEXT("controlled-rappel"));
 Interact();Assert(OnWall()&&FirstPerson&&Hands[0].Held,TEXT("reconnect-in-place"));
 Strike(1,.12);Grip(1,true);Wish=V3::ForwardVector;Time(46);
 Assert(OnWall()&&Feet.Z>H-20,TEXT("climb-after-catch"));
 Wish=V3::ZeroVector;
 GateStart();Interact();Strike(0,.1);IceRack=0;AnchorAction();TurnPin(8);
 Assert(Pins.IsEmpty()&&!Drill,TEXT("empty-rack"));
 GateStart();
 FIcePoint P;P.Position=Feet+Up(110);P.Axis=-V3::ForwardVector;P.Clipped=true;
 Pins.Add(P);P.Position+=Up(300);Pins.Add(P);
 Feet+=Up(5400);Change(EPhase::Drop);
 Feet.Z=StartDrop.Z-2850;
 bool First=RipPin(2300);bool Second=RipPin(2430);
 Assert(First&&Second&&Pins.IsEmpty()&&!HasRope(),TEXT("long-fall-chain"));
 SetTour(true,16);Feet+=Up(385);Change(EPhase::Drop);Time(150);
 Assert(KneePain>0&&Health<100,TEXT("injury-on-impact"));Treat();
 Assert(KneePain==0&&Dressings==1,TEXT("dressing-relief"));
 V3 IceHole(87600,85000,0);Feet=IceHole;Feet.Z=FloorAt(Feet);Careful=true;Time(73);
 Assert(!Fragile&&Feet.Z-Z(Feet)>470,TEXT("quiet-crossing"));Careful=false;Time(3);
 Assert(Fragile&&Phase==EPhase::Drop,TEXT("crust-failure"));
 SetTour(true,16);
 MoveStock(0,1);SummitBook=true;KneePain=.42;Fragile=true;Crossed.Add(TEXT("lid-failed"));
 Save(false);IceRack=0;KneePain=0;Fragile=SummitBook=false;Save(true);
 Assert(IceRack==7&&SummitBook&&KneePain>.4&&Fragile,TEXT("expedition-state"));
 SetTour(true,16);float Deep=0;
 for(int j=0;j<40;j++)for(int k=0;k<30;k++)Deep=FMath::Max(Deep,SnowDepth(Land(Marks[15]+V3(j*64,k*64,0))));
 Assert(Deep>6&&SnowDepth(Feet)==0,TEXT("variable-powder"));
 Assert(FootSurface(Marks[3])!=FootSurface(Marks[0]),TEXT("material-audio"));
 Feet=Land(Marks[17]);Survey();BagOn=true;Dressings=2;GiveAid();GiveAid();
 Assert(Dressings==1&&Crossed.Contains(TEXT("aid-17")),TEXT("rescue-once"));
 V3 Roof(86526,86351,0);Assert(Z(Roof+V3(-711,444,0))>Z(Roof)+620,TEXT("arch-buttress"));
 V3 Mound(307620,28300,0);auto Base=Z(Mound);DidTurn=true;
 Assert(Z(Mound)>Base+50,TEXT("return-debris"));
 SetTour(true,16);Bottles=1;Oxygen=0;Time(2);
 Assert(Bottles==0&&!Breathing,TEXT("empty-oxygen"));
 MoveStock(4,1);Assert(Bottles==1&&Oxygen>99,TEXT("replace-oxygen"));
 SetTour(true,16);Feet+=Up(12600);P.Position=Feet-Up(4870);Pins.Add(P);
 Change(EPhase::Drop);Time(441);
 Assert(Pins.IsEmpty()&&Phase!=EPhase::Hang,TEXT("fifty-metre-freefall"));
 MotionTests();
}
