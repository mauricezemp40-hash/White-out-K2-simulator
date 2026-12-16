#include "Surface.h"
#include "Camera/CameraTypes.h"
#include "GameFramework/PlayerController.h"
#include "Engine/Engine.h"
#include "GameFramework/GameStateBase.h"
#include "Kismet/GameplayStatics.h"
#include "Engine/World.h"
#include "EngineUtils.h"
#include "Misc/CommandLine.h"

void ASpurWalker::EndPlay(const EEndPlayReason::Type Reason){
 if(Stage&&Reason==EEndPlayReason::Destroyed)Stage->Destroy();
 if(HasAuthority()&&RopeMate)RopeMate->RopeMate=nullptr;
 Super::EndPlay(Reason);
}
void ASpurWalker::Crest(){
 if(SurfaceClimb){
    if(Phase==EPhase::Climb&&Hands[0].Held&&Hands[1].Held&&(Shoes[0].Held||Shoes[1].Held)){
       for(int i=34;i<=112;i+=6){
         V3 P=Land(WallBase+Face*i);
         if(P.Z<Feet.Z-9||P.Z>Feet.Z+96||TooSteep(P)||TooSteep(P+Face*25))continue;
         From=Feet;To=P;Change(EPhase::Crest);Sound(6);return;
       }
    }
    Say(TEXT("Beide Geräte setzen und näher an die Kante steigen"),.76);return;
 }
 if(Phase!=EPhase::Climb||(!Hands[0].Held&&!Hands[1].Held))return;
 for(int I=48;I<=178;I+=6){
   V3 A=Land(Feet+Face*I);
   if(A.Z-Feet.Z<125&&A.Z-Feet.Z>-14&&Normal(A).Z>.75&&FMath::Abs(Z(A+Face*40)-A.Z)<37){
      From=Feet;To=A;Change(EPhase::Crest);Sound(6);return;
   }
 }
 Say(TEXT("Noch zu tief   /   nächsten Griff belasten"),1.3);
}
void ASpurWalker::Input(float Dt){
 auto* PC=Cast<APlayerController>(GetController());if(!PC)return;
 Scope=Digging=false;
 if(Front){FrontInput(Dt);return;}
 auto Tap=[&](FKey Key){return PC->WasInputKeyJustPressed(Key);};
 auto Held=[&](FKey Key){return PC->IsInputKeyDown(Key);};
 auto Toggle=[&](int Id){Panel=Panel==Id?0:Id;};
 if(Veyra&&!Panel&&!Inside&&(OnWall()||Phase==EPhase::Walk)&&Tap(EKeys::F9)){
    if(GetNetMode()!=NM_Standalone){Say(TEXT("Fotomodus nur in der Solo-Tour"));return;}
    Portrait=!Portrait;
    if(Portrait){WasQuiet=Quiet;Quiet=true;ViewDay=Hour;Orbit=OnWall()?0:Look-Heading;OrbitPitch=-12;ArmBack=360;Lens=59;Wish=V3::ZeroVector;}
    else{Quiet=WasQuiet;Hour=ViewDay;LastLight=-1;Observe=false;OrbitBlend=0;}
    return;
 }
 if(Portrait){
    if(Tap(EKeys::Escape)){Portrait=Observe=false;Quiet=WasQuiet;Hour=ViewDay;LastLight=-1;OrbitBlend=0;return;}
    float X,Y;PC->GetInputMouseDelta(X,Y);
    Orbit+=X*.24;OrbitPitch=FMath::Clamp(OrbitPitch+Y*.21f,-77.f,66.f);
    Lens=FMath::Clamp(Lens-4.f*PC->GetInputAnalogKeyState(EKeys::MouseWheelAxis),24.f,96.f);
    ArmBack=FMath::Clamp(ArmBack+Dt*198*(int(Held(EKeys::S))-int(Held(EKeys::W))),142.f,760.f);
    if(Tap(EKeys::T)){Hour=FMath::Fmod(Hour+1.5f,24.f);LastLight=-1;}
    if(Tap(EKeys::Enter)){
       if(SummitBook&&NearDist<1500&&Near==5)Crossed.Add(TEXT("summit-shot"));
       PC->ConsoleCommand(TEXT("Shot"));
    }
    return;
 }
 if(Tap(EKeys::Escape)||(!(Veyra&&Panel==1)&&Tap(EKeys::P))||Tap(EKeys::Gamepad_Special_Right)){Panel=Panel?0:5;return;}
 if(Veyra&&Tap(EKeys::F4)&&(Panel==0||Panel==1||Panel==6)&&Phase!=EPhase::Knockout&&Entrapped<=0){
    if(Panel==6){Panel=0;return;}
    if(Atlas.Num()!=24){Say(TEXT("Atlas konnte nicht geladen werden"));return;}
    Panel=6;Wish=V3::ZeroVector;PageAt(Pinned>=0?Pinned/10:LocalPage());
    if(Pinned>=0)BookRow=Pinned%10;
    return;
 }
 if(Veyra&&Panel==6){
    if(Tap(EKeys::A)||Tap(EKeys::Left))PageAt(BookPage-1);
    if(Tap(EKeys::D)||Tap(EKeys::Right))PageAt(BookPage+1);
    if(Tap(EKeys::Tab))PageAt(BookPage<20?20:LocalPage());
    if(Tap(EKeys::M)){Panel=1;return;}
    if(BookPage<20){
       if(Tap(EKeys::F3)&&GatePractice){StartChapter(BookPage);return;}
       if(Tap(EKeys::W)||Tap(EKeys::Up)||Tap(EKeys::MouseScrollUp))BookRow=(BookRow+9)%10;
       if(Tap(EKeys::S)||Tap(EKeys::Down)||Tap(EKeys::MouseScrollDown))BookRow=(BookRow+1)%10;
       if(Tap(EKeys::Enter)){
          int Id=BookPage*10+BookRow;
          PinNote(Pinned==Id||Completed[Id]?-1:Id);
       }
    }
    return;
 }
 if(Tap(EKeys::F10))Quiet=!Quiet;
 if(Veyra&&Tap(EKeys::I)&&!OnWall()&&Phase==EPhase::Walk){
   StoreNote.Empty();Pick=0;Toggle(2);Wish=V3::ZeroVector;return;
 }
 if(Veyra&&Panel==2){
   if(Tap(EKeys::Tab)){Panel=0;return;}
   if(Tap(EKeys::S)||Tap(EKeys::Down)||Tap(EKeys::MouseScrollDown))Pick=(Pick+1)%6;
   if(Tap(EKeys::W)||Tap(EKeys::Up)||Tap(EKeys::MouseScrollUp))Pick=(Pick+5)%6;
   if(Tap(EKeys::A)||Tap(EKeys::Left))MoveStock(Pick,-1);
   if(Tap(EKeys::D)||Tap(EKeys::Right)||Tap(EKeys::Enter))MoveStock(Pick,1);
   if(Tap(EKeys::U)&&!Inside){Panel=0;PackAction(1);}
   return;
 }
 if(Tap(EKeys::M))Toggle(1);
 if(Veyra&&Panel==1&&Tap(EKeys::P)){TraceVisible=!TraceVisible;return;}
 if(Veyra&&Panel==1&&Tap(EKeys::E)){FieldMarker();return;}
 if(Veyra&&Panel==1&&Tap(EKeys::Tab)){GuideLines=!GuideLines;return;}
 if(!Veyra&&!Panel&&Tap(EKeys::Tab)&&OnWall()){Drill=!Drill;Bore=0;Sound(6);return;}
 if(Veyra&&!Panel){
   if(Tap(EKeys::Y)&&!OnWall()&&!Inside&&Phase==EPhase::Walk){PackAction(0);return;}
   if(Tap(EKeys::E)&&CanHelp()){GiveAid();return;}
   if(Tap(EKeys::E)&&DidTurn&&Near==5&&NearDist<460&&Phase==EPhase::Walk){
     SummitBook=true;Dress();Sound(15);Say(TEXT("Gipfelbuch signiert    /    F10   freie Sicht     ·     Rückweg zum See"),5);return;
   }
   if(Tap(EKeys::U)){PackAction(1);return;}
   if(Tap(EKeys::E)&&!Inside){PackAction(2);return;}
   if(Tap(EKeys::X)&&!OnWall()){PackAction(3);return;}
   if(Tap(EKeys::One))ToolAction(0);
   if(Tap(EKeys::Two))ToolAction(1);
   if(OnWall()&&(Tap(EKeys::K)||Tap(EKeys::Tab)||Tap(EKeys::Three))){
      if(Drill){Bore=0;Drill=false;Say(TEXT("Geräte bereit"),.65);}
      else AnchorAction();
      return;
   }
   if(Drill){
     float Wheel=PC->GetInputAnalogKeyState(EKeys::MouseWheelAxis);
     if(Wheel==0)Wheel=int(Tap(EKeys::MouseScrollUp))-int(Tap(EKeys::MouseScrollDown));
     TurnPin(Wheel);
   }
   if(Tap(EKeys::F5)&&!Inside&&GetNetMode()==NM_Standalone&&Phase==EPhase::Walk&&Speed<20){Save(false);return;}
 }
 if((!Veyra&&Tap(EKeys::I))||Tap(EKeys::Tab))Toggle(2);
 if(Tap(EKeys::B))Toggle(3);
 if(Tap(EKeys::H)||Tap(EKeys::F1))Toggle(4);
 if(Panel){
   if(Panel==5&&Tap(EKeys::Home)&&GetNetMode()==NM_Standalone){Panel=0;ShowFront(true);return;}
   if(Panel==5&&Tap(EKeys::Enter)){PC->ConsoleCommand(TEXT("quit"));return;}
   if(Panel==5&&Tap(EKeys::R)){Respawn();Panel=0;}
   if(Panel==2&&!Veyra&&Gear.Num()){
     if(Tap(EKeys::Down)||Tap(EKeys::S)||Tap(EKeys::MouseScrollDown))Pick=(Pick+1)%Gear.Num();
     if(Tap(EKeys::Up)||Tap(EKeys::W)||Tap(EKeys::MouseScrollUp))Pick=(Pick+Gear.Num()-1)%Gear.Num();
     if(Tap(EKeys::Enter)){
       if(Inventory.Contains(Pick))Inventory.Remove(Pick);
       else if(Weight()+Loads[Pick]<=24)Inventory.Add(Pick);
       else Say(TEXT("Traglast erreicht"));
       Sound(6);
     }
   }
   if(Panel==3&&Tap(EKeys::SpaceBar)&&!Long){Weather=(Weather+1)%4;if(Weather==3)Hour=1;else Hour=8;}
   return;
 }
 if(Phase==EPhase::Finish||Phase==EPhase::Knockout){
   if(Tap(EKeys::Enter)){if(Phase==EPhase::Finish){if(Seam)StartSeam(PitDepth);else SetTour(Long,Veyra?(TrainingV?17:16):0);}else Respawn();}return;
 }
 if(GetNetMode()==NM_Standalone){
   if(Tap(EKeys::F3)){GateStart();return;}
   if(Tap(EKeys::F8)){StartSeam();return;}
   if(Seam&&Tap(EKeys::F9)&&Feet.X<1550&&Phase==EPhase::Walk){StartSeam(PitDepth==15?30:15);return;}
   if(Tap(EKeys::F2)){SetTour(!Long);return;}
   if(Tap(EKeys::F6)){Save(true);return;}
   if(Tap(EKeys::F7)){HighCamp();return;}
 }
 if(Belaying){Wish=V3::ZeroVector;Running=false;return;}
 if(Entrapped>0){
   Digging=Held(EKeys::G)||Held(EKeys::Gamepad_FaceButton_Top);
   Wish=V3::ZeroVector;Running=false;return;
 }
 if(Tap(EKeys::K)){Treat();return;}
 if(Tap(EKeys::L))Light=!Light;
 Careful=Veyra&&Held(EKeys::C);
 if(Veyra&&LastClip()>=0&&Careful&&Phase==EPhase::Climb&&!Drill){
    int K=LastClip();Snag=Pins[K].Position-Up(99);
    if(Snag.Z>=Feet.Z-20){
       Tether=V3::Dist(Snag,Feet);Tension=1;Rappel=true;Velocity3D=V3::ZeroVector;
       Change(EPhase::Hang);Say(TEXT("Abseilen   /   C halten    F   greifen"));return;
    }
 }
 Rappel=Veyra&&Phase==EPhase::Hang&&Careful&&LastClip()>=0;
 if(Tap(Veyra?EKeys::Zero:EKeys::C))Glasses=!Glasses;
 if(Tap(EKeys::Q)&&!OnWall())Shoulder=!Shoulder;
 if(Veyra&&OnWall()){
    if(Held(EKeys::Q)){
       if(!Observe){Orbit=0;OrbitPitch=-13;}
       Observe=true;Wish=V3::ZeroVector;FootBias=0;
       float X,Y;PC->GetInputMouseDelta(X,Y);
       Orbit=FMath::Clamp(Orbit+X*.29f,-108.f,108.f);OrbitPitch=FMath::Clamp(OrbitPitch+Y*.22f,-76.f,52.f);
       Pull[0]=Pull[1]=0;return;
    }
    Observe=false;
 }
 SprintV=Veyra&&Held(EKeys::LeftControl);
 if(!Veyra&&Tap(EKeys::LeftControl))Detail=!Detail;
 float DX,DY;PC->GetInputMouseDelta(DX,DY);
 if(Held(EKeys::N)&&Phase==EPhase::Walk&&!Inside&&Inventory.Contains(92)){
    Scope=true;DX*=.22f;DY*=.22f;Wish=V3::ZeroVector;Running=false;
 }else if(Tap(EKeys::N)&&!Inventory.Contains(92))Say(TEXT("G93   /   Fernglas fehlt"));
 Look=FRotator::NormalizeAxis(Look+DX*.138*Sensitivity+PC->GetInputAnalogKeyState(EKeys::Gamepad_RightX)*120*Dt);
 Pitch=FMath::Clamp(Pitch+DY*.124f*Sensitivity*(Invert?-1:1)+PC->GetInputAnalogKeyState(EKeys::Gamepad_RightY)*80*Dt,-72.f,65.f);
 if(Scope)return;
 UsingF=Held(EKeys::F)||Held(EKeys::Gamepad_FaceButton_Right);
 if((!Veyra||OnWall())&&Tap(EKeys::Y)&&Phase!=EPhase::Hang&&Phase!=EPhase::Drop){LateCatch=!LateCatch;Say(LateCatch?TEXT("Mehr Seil    /    späterer Fang"):TEXT("Weniger Seil    /    früherer Fang"));}
 if(Tap(EKeys::X)&&OnWall()&&Bore==0){
    int k=ReachPin();if(k>=0){auto Point=Pins[k];RackOp(Point.Position,Point.Axis,2);Chip(Point.Position);Sound(4);Say(TEXT("Schraube zurück am Gurt"));}
    else Say(TEXT("Keine Schraube in Reichweite"));return;
 }
 if(Tap(EKeys::BackSpace)&&OnWall()){
   if(Veyra)LeaveIce(false,0);
   else if(Phase==EPhase::Climb)Change(EPhase::Drop);
   return;
 }
 if(Tap(EKeys::F)||Tap(EKeys::Gamepad_FaceButton_Right)){if(Drill&&OnWall()){if(Bore<=0||!Veyra)AnchorAction();}else if(Veyra&&OnWall()&&ReachPin()>=0&&!Pins[ReachPin()].Clipped)AnchorAction();else Interact();return;}
 if(Inside){
   if(Tap(EKeys::E))Save(false);
   if(Tap(EKeys::Z)&&Long){if(GetNetMode()==NM_Standalone)Hour=FMath::Fmod(Hour+5.f,24.f);
    if(Veyra){KneePain=ArmPain=0;BreakMask=0;HurtSide=-1;}Drink=Heat=Breath=Reserve=100;Health=FMath::Min(100.f,Health+25);LastLight=-1;Say(GetNetMode()==NM_Standalone?TEXT("Fünf Stunden geruht"):TEXT("Im Lager erholt"));}
   return;
 }
 if(Tap(EKeys::R)||Tap(EKeys::Gamepad_DPad_Up))Link();
 if(Tap(EKeys::T)&&Linked&&!Belaying){PartnerWait=!PartnerWait;Say(PartnerWait?TEXT("Nina wartet"):TEXT("Nina folgt"));}
 if(Tap(EKeys::G)||Tap(EKeys::Gamepad_FaceButton_Top))Help();
 if(Tap(EKeys::O)){
   if(Inventory.Contains(75)&&Oxygen>0&&(!Veyra||BagOn)){Breathing=!Breathing;Sound(10);Say(Breathing?TEXT("Atemreserve geöffnet"):TEXT("Atemreserve geschlossen"));}
   else Say(TEXT("Kein gefüllter Zusatzvorrat im Rucksack"));
 }
 if(Tap(EKeys::J)){
   if((Veyra?Bottle==1:Inventory.Contains(67)||Inventory.Contains(69))&&Drink>=20){
      Drink-=20;Reserve=FMath::Min(100.f,Reserve+31);if(Inventory.Contains(69))Heat=FMath::Min(100.f,Heat+9);
      Say(FString::Printf(TEXT("Getrunken    /    %.0f %% verbleiben"),Drink));Sound(8);
   }else Say(TEXT("Keine gefüllte Flasche"));
 }
 if(Tap(EKeys::V)&&Snacks>0){if(Veyra&&Near==0&&NearDist<3400)Crossed.Add(TEXT("food-at-lake"));Snacks--;Reserve=100;Heat=FMath::Min(100.f,Heat+20);Sound(8);Say(TEXT("Pause   /   Proviant verwendet"));}
 Running=(!Veyra||!BreakMask)&&!Careful&&(Held(EKeys::LeftShift)||Held(EKeys::Gamepad_LeftThumbstick));
 Wish=V3(int(Held(EKeys::W))-int(Held(EKeys::S))+PC->GetInputAnalogKeyState(EKeys::Gamepad_LeftY),int(Held(EKeys::D))-int(Held(EKeys::A))+PC->GetInputAnalogKeyState(EKeys::Gamepad_LeftX),0).GetClampedToMaxSize(1);
 if(Wish.Size()<.15)Wish=V3::ZeroVector;
 FootBias=Wish.Y;Down=Wish.X<0;
 bool Foot=Held(EKeys::LeftAlt)||Held(EKeys::Gamepad_LeftShoulder);
 if(Veyra&&Foot)Pull[0]=Pull[1]=0;
 if(Veyra&&!Foot){
   for(int i=0;i<2;i++){
     FKey Button=i?EKeys::RightMouseButton:EKeys::LeftMouseButton;
     FKey Pad=i?EKeys::Gamepad_RightTrigger:EKeys::Gamepad_LeftTrigger;
     if(!Drill&&Blow[i]<=0&&(Tap(Button)||Tap(Pad)))Pull[i]=.001;
     if(Pull[i]>0){
       if(Tap(EKeys::BackSpace)){Pull[i]=0;continue;}
       if(Held(Button)||Held(Pad))Pull[i]=FMath::Min(.5f,Pull[i]+Dt);
       else{
          if(OnWall()){Stroke[i]=Pull[i];Retreat[i]=Hands[i].Held?.235f:0.f;Blow[i]=.135f+Retreat[i];Swing[i]=.27;}
          else Strike(i,Pull[i]);
          Pull[i]=0;
       }
     }
   }
 }else{
 if(Tap(EKeys::LeftMouseButton)||Tap(EKeys::Gamepad_LeftTrigger))Grip(0,Foot);
 if(Tap(EKeys::RightMouseButton)||Tap(EKeys::Gamepad_RightTrigger))Grip(1,Foot);
 }
 if(Tap(EKeys::SpaceBar)||Tap(EKeys::Gamepad_FaceButton_Bottom)){
   if(Veyra&&OnWall()&&Wish.X<-.32f)LeaveIce(true,Wish.Y);
   else if(Veyra&&!OnWall())JumpRequest();else Crest();
 }
}
void ASpurWalker::Tick(float Dt){
 Super::Tick(Dt);
 if(!Initialized){
   if(!GetWorld()->GetFirstPlayerController()||!GetWorld()->GetFirstPlayerController()->GetPawn())return;
   Remote=!IsLocallyControlled();
   if(GetWorld()->GetFirstPlayerController()->GetPawn()==this)Remote=false;
   Stage=GetWorld()->SpawnActor<AActor>();
   Paint=LoadObject<UMaterialInterface>(nullptr,TEXT("/Game/K2/Materials/M_Transfer"));
   Snow=LoadObject<UMaterialInterface>(nullptr,TEXT("/Game/K2/Materials/M_Ridge"));
   LoadBody();
   if(!Remote){
     auto* PC=Cast<APlayerController>(GetController());
     if(PC){PC->SetInputMode(FInputModeGameOnly());PC->bShowMouseCursor=false;PC->SetViewTarget(this);}
     QA=FParse::Param(FCommandLine::Get(),TEXT("K2Probe"));
     LoadWorld();
     bool MainTour=GetNetMode()==NM_Standalone&&!FParse::Param(FCommandLine::Get(),TEXT("Training"))&&!FParse::Param(FCommandLine::Get(),TEXT("Expedition"))&&!FParse::Param(FCommandLine::Get(),TEXT("Seam"));
     if(MainTour&&(!QA||FParse::Param(FCommandLine::Get(),TEXT("K2Front"))||FParse::Param(FCommandLine::Get(),TEXT("K2VTest"))||FParse::Param(FCommandLine::Get(),TEXT("K2Veyra"))))SetTour(true,16);
     else SetTour(FParse::Param(FCommandLine::Get(),TEXT("Expedition"))||(!QA&&!FParse::Param(FCommandLine::Get(),TEXT("Training"))));
     if(GetWorld()->URL.HasOption(TEXT("seam"))||FParse::Param(FCommandLine::Get(),TEXT("Seam")))StartSeam();
     if(!QA)Options(false);
     if(!Seam&&GetNetMode()==NM_Standalone&&((!QA&&!FParse::Param(FCommandLine::Get(),TEXT("Training"))&&!FParse::Param(FCommandLine::Get(),TEXT("Expedition")))||FParse::Param(FCommandLine::Get(),TEXT("K2Front"))))ShowFront(true);
     UE_LOG(LogTemp,Display,TEXT("K2TEST startup poses=%d routes=%d gear=%d events=%d limbs=%d mode=%d"),Motion.Num(),Passes.Num(),Gear.Num(),Events.Num(),Limbs.Num(),int(GetNetMode()));
   }
   Initialized=true;
 }
 Dt=FMath::Min(.075f,Dt);
 if(Remote){
   Feet=FMath::VInterpTo(Feet,PeerFeet,Dt,17);Heading=PeerHeading;Stride+=Dt*PeerSpeed/230;Clock+=Dt;Animate(Dt,false);return;
 }
 if(QA&&FParse::Param(FCommandLine::Get(),TEXT("VFilm")))Dt=1.f/20;
 if(QA&&FParse::Param(FCommandLine::Get(),TEXT("VJourney")))Dt=1.f/15;
 if(QA){Probe(Dt);}else Input(Dt);
 if(Veyra){
    if(Panel||Portrait)LogBook();
    OrbitBlend=FMath::FInterpConstantTo(OrbitBlend,Observe&&OnWall()?1.f:0.f,Dt,2.8f);
    if(Portrait){if(LastLight<0)WeatherTick(0);Animate(0,false);Effects(0);return;}
 }
 if(Front){
   Intro+=Dt;
   if(Intro<=Dt*1.1){WeatherTick(.01);Effects(.01);}
   return;
 }
 if(Panel&&GetNetMode()==NM_Standalone)return;
 if(Panel)Wish=V3::ZeroVector;
 Age+=Dt;Clock+=Dt;Toast-=Dt;
 if(GetNetMode()!=NM_Standalone && GetWorld()->GetGameState())
 {
   const float SharedClock=GetWorld()->GetGameState()->GetServerWorldTimeSeconds();
   if(SharedClock<Clock-.3f){NextNet=0;LastLight=-1;}
   Clock=SharedClock;
   Hour=FMath::Fmod(7.45f+Clock*(Long?.0035f:.013f),24.f);
 }
 if(GetNetMode()!=NM_Standalone)ReadBack();
 WeatherTick(Dt);
 Debt+=Dt;
 while(Debt>=1.f/90){Step(1.f/90);Debt-=1.f/90;}
 if((TalkTime-=Dt)<=0){TalkTime=.15;Survey();Landscape();HintText();if(Veyra)LogBook();}
 Hazard(Dt);
 if(GetNetMode()!=NM_Standalone&&Clock>=NextNet){NextNet=Clock+.05;ServerPose(Feet,Heading,Speed,OnWall());}
 SetActorLocation(Feet+Up(92),false,nullptr,ETeleportType::TeleportPhysics);
 Animate(Dt,false);Animate(Dt,true);Effects(Dt);
}
void ASpurWalker::CalcCamera(float Dt,FMinimalViewInfo& Info){
 if(!Initialized||Remote){Super::CalcCamera(Dt,Info);return;}
 if(Front){
   float Arc=FMath::Sin(Intro*.046);
   if(Veyra){Info.Location=V3(-46000,-18000+Arc*5200,26500+Arc*6800);Info.Rotation=FRotator(16,2+Arc*1.8,0);Info.FOV=52;return;}
   Info.Location=V3(1040000+Arc*12600,-393000,211000+Arc*5400);
   Info.Rotation=FRotator(11.4,101.+Arc*.84,0);Info.FOV=55;
   return;
 }
 float Zoom=Detail?253:OnWall()?396:Running?539:487;
 float Angle=Pitch-(Down&&OnWall()?14:0)-(NoShake?0:Impact*3.5f);
 FRotator Rot(Angle,Look,0);
 V3 Aim=Feet+Up(OnWall()?113:138)+Forward(Look+90)*(Shoulder?-48:48);
 auto Eye=Aim-Rot.Vector()*Zoom;
 if(!Inside){
   for(int I=1;I<=32;I++){V3 P=FMath::Lerp(Aim,Eye,I/32.);if(P.Z<Z(P)+19||(NearDist<4000&&PushCamp(P,6))){Eye=FMath::Lerp(Aim,Eye,(I-1)/32.);break;}}
   if(Veyra&&NearDist<3200&&V3::Dist(Eye,Aim)<235&&Phase==EPhase::Walk){
      // The pitched fly of a long tunnel tent overhangs its footprint.
      // Lift the camera instead of backing through the rear arch.
      V3 High=Aim-Forward(Look)*198+Up(143);
      High.Z=FMath::Max(Z(High)+32.,High.Z);
      Eye=High;Rot=(Aim-High).Rotation();
   }else if((Eye-Aim).Size()<157){
      // Raise the shoulder in a confined slot before letting the lens reach the body.
      V3 High=Aim-Forward(Look)*169+Up(105);
      High.Z=FMath::Max(Z(High)+32.,High.Z);
      Eye=High;Rot=(Aim-High).Rotation();
   }
   Eye.Z=FMath::Max(Eye.Z,Z(Eye)+26.);
 }else{Eye=Feet+Up(87);Rot.Pitch=FMath::Clamp(Pitch,-55.f,33.f);}
 if(Seam&&Feet.Z<-90&&Feet.X>1640&&Feet.X<2360){
    V3 Focus=Feet+Up(115);
    Eye=Focus-Rot.Vector()*205+Up(38);
    Eye.X=FMath::Clamp(Eye.X,1750.,2250.);
    if(DistanceXY(Eye,Focus)<111)Eye.Y=Focus.Y-154;
    Eye.Z=FMath::Max(double(FloorAt(Eye)+25),Eye.Z);
    Rot=(Focus-Eye).Rotation();
 }
 if(Veyra&&Phase==EPhase::Knockout){
   float End=Sat(PhaseTime*.34);
   V3 Focus=Feet+Up(34);
   Eye=Feet-Forward(Look)*256+Up(127+End*190);
   Eye.Z=FMath::Max(Eye.Z,double(Z(Eye)+26));
   Rot=(Focus-Eye).Rotation();
 }
 if(FirstPerson&&!Inside&&Phase!=EPhase::Knockout){
    Eye=Feet+Up((Careful?138:165)-Impact*10+(NoShake?0:1.45*GaitBlend*FMath::Sin(Stride*4*PI)))+Forward(Look)*(OnWall()?3:11);
    if(Veyra&&OnWall()){
       const float Tilt=Sat((-Pitch-28)/39.);
       Eye=Feet+Up(145-Impact*5)-Face*(36-47*Tilt)+Forward(Heading+90)*ShiftHip*.5;
       Angle=Pitch-11-2*Tilt-(NoShake?0:Impact*5);
    }
    Eye.Z=FMath::Max(Eye.Z,double(Feet.Z+80));
    Rot=FRotator(Angle,Look,0);
 }
 if(Scope){Eye=Feet+Up(174)+Forward(Look)*48;Eye.Z=FMath::Max(Eye.Z,Z(Eye)+18.);Rot=FRotator(Pitch,Look,0);}
 Info.Location=Eye;Info.Rotation=Rot;TargetFov=FMath::FInterpTo(TargetFov,Scope?16.f:FirstPerson&&!Inside?(OnWall()?94.f:Axes[0]||Axes[1]?87.f:76.f):Entrapped>0?56.f:Detail?59.f:Running?85.f:78.f,Dt,5.f);Info.FOV=TargetFov;
 if(Veyra&&(Portrait||OrbitBlend>0)){
   V3 Focus=Feet+Up(OnWall()?96:110);
   const double t=Portrait?1.:OrbitBlend*OrbitBlend*(3.-2.*OrbitBlend);
   const double Az=Heading+Orbit;
   FRotator A(OrbitPitch,Az,0);
   V3 Proposed=Focus-A.Vector()*(Portrait?ArmBack:332.f);
   V3 Limit=ClearSight(Focus,Proposed);
   if(OnWall()&&DistanceXY(Limit,Focus)<95&&V3::Dist(Limit,Focus)<156){
      A.Yaw=Heading+FMath::Clamp(Orbit,-72.f,72.f);
      Limit=ClearSight(Focus,Focus-A.Vector()*(Portrait?ArmBack:332.f));
   }
   Eye=FMath::Lerp(Eye,Limit,t);
   Rot=FQuat::Slerp(Rot.Quaternion(),(Focus-Limit).Rotation().Quaternion(),t).Rotator();
   Info.Location=Eye;Info.Rotation=Rot;
   Info.FOV=FMath::Lerp(Info.FOV,Portrait?Lens:68.f,float(t));
 }
 Info.PostProcessBlendWeight=1;Info.PostProcessSettings.bOverride_VignetteIntensity=true;
 Info.PostProcessSettings.VignetteIntensity=Entrapped>0||Scope?.92f:Glasses?.67f:.33f;
 Info.PostProcessSettings.bOverride_AutoExposureBias=true;Info.PostProcessSettings.AutoExposureBias=Veyra&&Phase==EPhase::Knockout?-4.f*Sat(PhaseTime*.32):Glasses?-.85f:Veyra?-.15f:0;
}
V3 ASpurWalker::ClearSight(V3 Origin,V3 Goal){
 V3 Prior=Origin;
 const int Count=FMath::Clamp(FMath::CeilToInt(V3::Dist(Origin,Goal)/7.),4,148);
 for(int i=1;i<=Count;i++){
    V3 V=FMath::Lerp(Origin,Goal,double(i)/Count);
    if(FloorAt(V)+16>V.Z)return Prior;
    if(NearDist<3500&&PushCamp(V,11))return Prior;
    if(FMath::Abs(V.X-86526)<1200&&FMath::Abs(V.Y-86351)<1200){
       double u=(V.X-86526)*.526+(V.Y-86351)*.851,v=(V.Y-86351)*.526-(V.X-86526)*.851;
       if(FMath::Abs(v)<840&&FMath::Abs(u-.17*v)<287&&V.Z>24710-.00065*v*v&&V.Z<25360)return Prior;
    }
    Prior=V;
 }
 return Prior;
}
