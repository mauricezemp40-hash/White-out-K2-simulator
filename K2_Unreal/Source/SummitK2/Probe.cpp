#include "Surface.h"
#include "InputKeyEventArgs.h"
#include "GameFramework/PlayerController.h"
#include "UnrealClient.h"
#include "Misc/Paths.h"
#include "HAL/PlatformMisc.h"
#include "EngineUtils.h"
#include "Kismet/GameplayStatics.h"
#include "Engine/GameViewportClient.h"

void ASpurWalker::Photo(const FString& Label){
 FString File=FPaths::ConvertRelativePathToFull(FPaths::ProjectSavedDir()/TEXT("K2Checks")/(Label+TEXT(".png")));
 IFileManager::Get().MakeDirectory(*FPaths::GetPath(File),true);
 FScreenshotRequest::RequestScreenshot(File,false,false);
 UE_LOG(LogTemp,Display,TEXT("K2TEST %s Feet=%s phase=%d pitch=%.1f"),*Label,*Feet.ToString(),int(Phase),Pitch);
}
void ASpurWalker::Probe(float Dt){
 TestTime+=Dt;
 if(FParse::Param(FCommandLine::Get(),TEXT("K2VTest"))){if(!Test){Test++;VeyraTests();FPlatformMisc::RequestExit(false);}return;}
 if(FParse::Param(FCommandLine::Get(),TEXT("K2Veyra"))){VeyraProbe(Dt);return;}
 if(FParse::Param(FCommandLine::Get(),TEXT("K2Retreat"))){
   if(!Test){Test++;RunCircuit(34);RunCircuit(130);FPlatformMisc::RequestExit(false);}return;
 }
 if(FParse::Param(FCommandLine::Get(),TEXT("K2IceTest"))){
    if(!Test){Test++;IceTests();FPlatformMisc::RequestExit(false);}return;
 }
 if(FParse::Param(FCommandLine::Get(),TEXT("K2Seam"))){SeamProbe(Dt);return;}
 if(FParse::Param(FCommandLine::Get(),TEXT("K2Keys"))){
    auto* PC=Cast<APlayerController>(GetController());
    if(!PC||!GetWorld()->GetGameViewport())return;
    Input(Dt);
    auto Send=[&](FKey Key,bool Press){
      PC->InputKey(FInputKeyEventArgs(GetWorld()->GetGameViewport()->Viewport,FInputDeviceId::CreateFromInternalId(0),Key,Press?IE_Pressed:IE_Released,Press?1.f:0.f,false,FPlatformTime::Cycles64()));
    };
    auto Check=[](bool Value,const TCHAR* Label){UE_LOG(LogTemp,Display,TEXT("K2TEST input-%s %s"),Label,Value?TEXT("PASS"):TEXT("FAIL"));};
    if(TestTime>34){FPlatformMisc::RequestExit(false);return;}
    if(TestTime<1.f+.33f*Test)return;
    switch(Test++){
     case 0:Send(EKeys::F2,true);break;
     case 1:Send(EKeys::F2,false);Check(Long,TEXT("tour"));Send(EKeys::W,true);Send(EKeys::LeftShift,true);break;
     case 3:Check(Running&&Feet.X>200&&Speed>340,TEXT("sprint"));Send(EKeys::W,false);Send(EKeys::LeftShift,false);break;
     case 4:Send(EKeys::M,true);break;
     case 5:Send(EKeys::M,false);Check(Panel==1,TEXT("map"));Send(EKeys::I,true);break;
     case 6:Send(EKeys::I,false);Check(Panel==2,TEXT("inventory"));Send(EKeys::Enter,true);break;
     case 7:Send(EKeys::Enter,false);Check(Inventory.Contains(0),TEXT("pack"));Send(EKeys::P,true);break;
     case 8:Send(EKeys::P,false);Send(EKeys::R,true);break;
     case 9:Send(EKeys::R,false);Check(HasRope(),TEXT("rope"));Send(EKeys::F7,true);break;
     case 10:Send(EKeys::F7,false);Check(Inside&&Home==4,TEXT("camp"));Send(EKeys::E,true);break;
     case 11:Send(EKeys::E,false);Check(Record()!=nullptr,TEXT("save"));Send(EKeys::Z,true);break;
     case 12:Send(EKeys::Z,false);Check(Hour>8,TEXT("sleep"));Send(EKeys::F,true);break;
     case 13:Send(EKeys::F,false);Check(!Inside,TEXT("exit"));Send(EKeys::F6,true);break;
     case 14:Send(EKeys::F6,false);Check(Home==4&&Hour<5,TEXT("reload"));Inventory.AddUnique(92);Inventory.AddUnique(93);Health=49;Send(EKeys::K,true);break;
     case 15:Send(EKeys::K,false);Check(Health>80&&Dressings==1,TEXT("bandage"));Send(EKeys::N,true);break;
     case 16:Check(Scope&&TargetFov<40,TEXT("binocular"));break;
     case 17:Send(EKeys::N,false);break;
     case 18:Check(!Scope,TEXT("lower-scope"));Save(false);Dressings=2;Save(true);Check(Dressings==1,TEXT("kit-save"));ReleaseSite=Feet;Warn=3.1;break;
     case 20:Check(Entrapped>15,TEXT("trapped"));Photo(TEXT("Schneebruch"));Send(EKeys::G,true);break;
     case 32:Send(EKeys::G,false);Check(Entrapped==0&&Health>0,TEXT("self-rescue"));Send(EKeys::F8,true);break;
     case 33:Send(EKeys::F8,false);Check(Seam&&PitDepth==15,TEXT("seam"));Send(EKeys::F9,true);break;
     case 34:Send(EKeys::F9,false);Check(Seam&&PitDepth==30,TEXT("depth"));Feet=Land(V3(4120,0,0));Send(EKeys::R,true);break;
     case 35:Send(EKeys::R,false);Send(EKeys::F,true);break;
     case 36:Send(EKeys::F,false);Check(Phase==EPhase::Ready,TEXT("stance"));Send(EKeys::LeftMouseButton,true);break;
     case 37:Send(EKeys::LeftMouseButton,false);Send(EKeys::RightMouseButton,true);break;
     case 38:Send(EKeys::RightMouseButton,false);Send(EKeys::Tab,true);break;
     case 39:Send(EKeys::Tab,false);Check(Drill&&Hands[0].Held&&Hands[1].Held,TEXT("rack-hands"));Send(EKeys::F,true);break;
     case 44:Send(EKeys::F,false);Check(Pins.Num()==1&&LastClip()==-1,TEXT("rack-set"));break;
     case 45:Send(EKeys::F,true);break;
     case 46:Send(EKeys::F,false);Check(LastClip()==0,TEXT("rack-clip"));Send(EKeys::X,true);break;
     case 47:Send(EKeys::X,false);Check(Pins.Num()==0,TEXT("rack-take"));FPlatformMisc::RequestExit(false);break;
    }
    return;
 }
 if(FParse::Param(FCommandLine::Get(),TEXT("K2Front"))){
   if(Test==0&&TestTime>2){Photo(TEXT("Titel"));Test++;}
   if(Test==1&&TestTime>3){Choose(5);Test++;}
   if(Test==2&&TestTime>3.6){Photo(TEXT("Optionen"));Test++;}
   if(Test==3&&TestTime>4.4){Choose(5);Choose(0);Test++;}
   if(Test==4&&TestTime>6){Photo(TEXT("Morgen"));UE_LOG(LogTemp,Display,TEXT("K2TEST menu %s"),!Front&&Long&&Home==0?TEXT("PASS"):TEXT("FAIL"));Test++;}
   if(Test==5&&TestTime>7){Panel=1;Test++;}
   if(Test==6&&TestTime>7.5){Photo(TEXT("Reliefkarte"));Test++;}
   if(TestTime>8.5)FPlatformMisc::RequestExit(false);
   return;
 }
 if(FParse::Param(FCommandLine::Get(),TEXT("K2Gallery"))){
   if(Test==0){SetTour(true,0);Pitch=7;Test++;TestTime=0;}
   if(TestTime<1.65f)return;
   TestTime=0;
   const TCHAR* Label[]={TEXT("Start"),TEXT("Einstieg"),TEXT("Spaltenfeld"),TEXT("Kamin"),TEXT("Wand"),TEXT("Schulter"),TEXT("Bottleneck"),TEXT("Panorama"),TEXT("Nebel"),TEXT("Uebung")};
   if(Test<=10&&Left==0){Photo(Label[Test-1]);Left=1;TestTime=1.05f;return;}
   Left=0;
   if(Test==1||Test==2||Test==3||Test==5||Test==6){
      FString Id=Test==1?TEXT("E1-Z2"):Test==2?TEXT("E1-A3"):Test==3?TEXT("E2-A6"):Test==5?TEXT("E4-B2"):TEXT("E5-A5");
      for(auto& P:Passes)if(P.Code==Id){
       Feet=Safe=Land(Test==2?P.Points[0]-V3(215,-100,0):P.Points[1]);Look=Heading=(P.Points[5]-Feet).Rotation().Yaw;Pitch=Test==2?-18:Test==3?4:11;
       Landscape();Survey();break;
      }
   }
   if(Test==4){SetTour(true,2);Pitch=7;Look=-12;}
   if(Test==7){SetTour(true,5);Look=177;Pitch=-14;}
   if(Test==8){SetTour(true,3);Weather=2;}
   if(Test==9){SetTour(false);Pitch=6;}
   if(Test>=10)FPlatformMisc::RequestExit(false);
   Test++;return;
 }
 if(FParse::Param(FCommandLine::Get(),TEXT("K2Perf"))){
   static double PreviousFrame=0;
   double Now=FPlatformTime::Seconds();
   if(PreviousFrame&&TestTime>1.2)FrameTimes.Add(1000*(Now-PreviousFrame));
   PreviousFrame=Now;
   if(TestTime>5.2){
     int N=FrameTimes.Num();FrameTimes.Sort();
     FIntPoint Size=GetWorld()->GetGameViewport()->Viewport->GetSizeXY();
     if(N>0)UE_LOG(LogTemp,Display,TEXT("K2TEST bench%d %dx%d n=%d ms median=%.2f p95=%.2f p99=%.2f max=%.2f"),Test,Size.X,Size.Y,N,FrameTimes[N/2],FrameTimes[N*95/100],FrameTimes[N*99/100],FrameTimes.Last());
     FrameTimes.Reset();TestTime=0;Test++;
     if(Test==1){Link();Wish=V3(1,0,0);}
     else if(Test==2){SetTour(true,4);Weather=2;Wish=V3(1,0,0);}
     else FPlatformMisc::RequestExit(false);
   }
   return;
 }
 if(FParse::Param(FCommandLine::Get(),TEXT("K2AllRoutes"))){
   if(Test==0){
    Test++;int Ok=0;
    for(int I=5;I<=260;I++){if(RunCircuit(I))Ok++;if(I%8==4)GLog->Flush();}
    UE_LOG(LogTemp,Display,TEXT("K2TEST Combinations %d/256"),Ok);FPlatformMisc::RequestExit(false);
   }
   return;
 }
 if(FParse::Param(FCommandLine::Get(),TEXT("K2RouteTest"))){
   if(Test==0){Test++;TestDynamics();for(int I=0;I<5;I++)RunCircuit(I);UE_LOG(LogTemp,Display,TEXT("K2TEST Routes done"));FPlatformMisc::RequestExit(false);}
   return;
 }
 if(TestTime>95){FPlatformMisc::RequestExit(false);return;}
 auto Report=[&](bool Ok,const TCHAR* Name){UE_LOG(LogTemp,Display,TEXT("K2TEST %s %s"),Name,Ok?TEXT("PASS"):TEXT("FAIL"));};
 if(FParse::Param(FCommandLine::Get(),TEXT("K2Camp"))){
   if(Test==0){HighCamp();Report(Inside&&Home==4&&Light,TEXT("night-entry"));Test++;}
   if(Test==1&&TestTime>3){Photo(TEXT("Biwak"));Test++;}
   if(Test==2&&TestTime>4){Interact();Report(!Inside&&Home==4&&Phase==EPhase::Walk,TEXT("night-exit"));Test++;}
   if(Test==3&&TestTime>6){Photo(TEXT("Aufbruch"));Test++;}
   if(TestTime>7)FPlatformMisc::RequestExit(false);
   return;
 }
 if(FParse::Param(FCommandLine::Get(),TEXT("K2Resume"))){
   if(Test==0){Test++;Save(true);Report(!Long&&Home==1&&Snacks==2&&(Feet-Land(Stops[1])).Size()<50,TEXT("fresh-process-load"));FPlatformMisc::RequestExit(false);}
   return;
 }
 if(GetNetMode()!=NM_Standalone){
  if(TestTime>2&&Test==0){
   for(TActorIterator<ASpurWalker> It(GetWorld());It;++It)if(*It!=this&&It->Initialized){
     if(!HasAuthority()||Invitation){Link();Test=1;}break;
   }
  }
  if(RopeMate&&Test==1){Report(true,TEXT("peer-tie"));Test=2;if(HasAuthority()){
    if(Seam){Feet=V3(1950,0,0);Nina=V3(1400,0,0);TestTime=0;}
    else {Safe=Feet;Change(EPhase::Hang);}
  }} 
  if(RopeMate&&Test==2&&!HasAuthority()&&TestTime>6){
    if(Seam){Feet=V3(1390,0,0);if(TestTime<7)return;Report(Broken,TEXT("shared-break"));}
    Help();Test=3;
  }
  if(RopeMate&&Test==2&&HasAuthority()&&Phase==EPhase::Walk&&(!Seam||(Broken&&RecordedDepth>120&&Feet.X<1640))){Test=3;Report(true,TEXT("net-rescue"));}
  if(TestTime>(HasAuthority()?32:15)){Report(Test==3,TEXT("multiplayer"));FPlatformMisc::RequestExit(false);}return;
 }
 if(Test==0&&TestTime>2.5){Photo(TEXT("Start"));Test++;Wish=V3(1,0,0);}
 if(Test==1&&TestTime>4){
  Report(Feet.X>230,TEXT("walk"));Wish=V3::ZeroVector;Speed=0;Link();PartnerWait=true;Photo(TEXT("Seilschaft"));Test++;
 }
 if(Test==2&&TestTime>5.5){
   Report(HasRope(),TEXT("rope"));Change(EPhase::Hang);Help();Report(Phase==EPhase::Walk,TEXT("rescue"));Link();
   Feet=Safe=Land(V3(8910,-2700,0));Heading=Look=0;Pitch=0;Interact();
   Report(Phase==EPhase::Ready,TEXT("wall-ready"));Pitch=58;Grip(0);Report(!Hands[0].Held,TEXT("intentional-miss"));
   Pitch=2;Grip(1);Report(!Hands[0].Held&&Hands[1].Held,TEXT("independent"));Test++;
 }
 if(Test==3&&TestTime>6.3){Grip(0);Wish=V3(1,.28,0);Test++;}
 if(Test==4){
   if(TestTime>7.15&&Left==0){Left=1;Photo(TEXT("Eis"));Report(Feet.Y>-2695,TEXT("traverse"));}
   if(TestTime>7.15)Wish=V3(1,0,0);
   if((Checkpoint-=Dt)<0){Checkpoint=.45f;Down=false;Grip(int(TestTime*2.21)%2);Crest();}
   if(Phase==EPhase::Crest){Wish=V3::ZeroVector;Test++;}
   else if(TestTime>14){Report(false,TEXT("crest"));Test++;}
 }
 if(Test==5&&TestTime>15){
   Report(Phase==EPhase::Walk&&Feet.Z>1530,TEXT("ledge"));Photo(TEXT("Ausstieg"));
   Wish=V3::ZeroVector;Test++;
 }
 if(Test==6&&TestTime>16){
   Feet=Land(Stops[1]);Survey();Change(EPhase::Walk);Interact();Report(Inside,TEXT("shelter"));
   Snacks=2;Save(false);Snacks=0;Save(true);Report(Home==1&&Snacks==2,TEXT("load"));Hour=2;LastLight=-1;Light=true;Look=172;Pitch=-9;Test++;
 }
 if(Test==7&&TestTime>17){Photo(TEXT("Nacht"));Test++;}
 if(Test==8&&TestTime>18){
    SetTour(true,2);Survey();Report(Passes.Num()==138&&Stops.Num()==6,TEXT("atlas"));
    Pitch=7;Look=-12;Test++;
 }
 if(Test==9&&TestTime>20){Photo(TEXT("Pyramide"));Test++;}
 if(Test==10&&TestTime>20.5)Panel=1;
 if(Test==10&&TestTime>21){Photo(TEXT("Karte"));Test++;}
 if(Test==11&&TestTime>22){Panel=0;SetTour(true,4);Wind=50;Weather=2;Test++;}
 if(Test==12&&TestTime>24){Photo(TEXT("Schulter"));Test++;}
 if(Test==13&&TestTime>24.5&&Home!=5){SetTour(true,5);Look=177;Pitch=-14;}
 if(Test==13&&TestTime>26){Photo(TEXT("Gipfel"));Report(DidTurn,TEXT("summit"));Test++;}
 if(Test==14&&TestTime>26.45){Feet=Land(Stops[0]);Hiked=true;}
 if(Test==14&&TestTime>27){Report(Phase==EPhase::Finish,TEXT("return-trigger"));UE_LOG(LogTemp,Display,TEXT("K2TEST DONE"));FPlatformMisc::RequestExit(false);Test++;}
}
