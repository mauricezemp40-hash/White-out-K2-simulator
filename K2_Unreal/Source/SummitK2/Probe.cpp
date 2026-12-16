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
 if(Veyra&&FParse::Param(FCommandLine::Get(),TEXT("VJourney"))){
    if(!Journey(Dt,true))FPlatformMisc::RequestExit(false);
    return;
 }
 if(Veyra&&FParse::Param(FCommandLine::Get(),TEXT("VScout"))){
    float d=1.f/15;
    // Fast movement preflight. Match the 6 physics steps, weather,
    // hazard timer and survey cadence of the rendered journey.
    while(Journey(d,false)){
       Clock+=d;Age+=d;Toast-=d;WeatherTick(d);
       for(int b=0;b<6;b++)Step(1.f/90);
       if((TalkTime-=d)<=0){TalkTime=.15;Survey();LogBook();}
       Hazard(d);
    }
    FPlatformMisc::RequestExit(false);return;
 }
 if(FParse::Param(FCommandLine::Get(),TEXT("VKeys"))){
    auto* PC=Cast<APlayerController>(GetController());
    if(!PC)return;
    Input(Dt);
    if(TestTime<1.f+Test*.23f)return;
    auto Send=[&](FKey Key,bool Press){
       PC->InputKey(FInputKeyEventArgs(GetWorld()->GetGameViewport()->Viewport,FInputDeviceId::CreateFromInternalId(0),
          Key,Press?IE_Pressed:IE_Released,Press?1.f:0.f,false,FPlatformTime::Cycles64()));
    };
    auto Check=[&](bool OK,const TCHAR* Name){
       UE_LOG(LogTemp,Display,TEXT("VKEY %s %s phase=%d x=%.0f y=%.1f z=%.1f"),Name,OK?TEXT("PASS"):TEXT("FAIL"),int(Phase),Feet.X,Feet.Y,Feet.Z);
    };
    static V3 Hold,Base;
    static float OldHour;
    switch(Test++){
    case 0:Check(Front,TEXT("menu"));Send(EKeys::F3,true);break;
    case 1:Send(EKeys::F3,false);Check(GatePractice&&!OnWall()&&!FirstPerson,TEXT("open-gate"));Send(EKeys::F,true);break;
    case 2:Send(EKeys::F,false);Check(FirstPerson&&OnWall()&&Axes[0]&&Axes[1],TEXT("enter"));Send(EKeys::LeftMouseButton,true);break;
    case 3:Send(EKeys::LeftMouseButton,false);Send(EKeys::RightMouseButton,true);break;
    case 4:Send(EKeys::RightMouseButton,false);break;
    case 5:Check(Hands[0].Held&&Hands[1].Held,TEXT("both-tools"));Send(EKeys::LeftAlt,true);break;
    case 6:Send(EKeys::LeftMouseButton,true);break;
    case 7:Send(EKeys::LeftMouseButton,false);Send(EKeys::RightMouseButton,true);break;
    case 8:Send(EKeys::RightMouseButton,false);Send(EKeys::LeftAlt,false);Check(Shoes[0].Held&&Shoes[1].Held,TEXT("both-feet"));Base=Feet;Send(EKeys::W,true);break;
    case 11:Send(EKeys::W,false);Check(Feet.Z>Base.Z+10&&OnWall(),TEXT("rise"));break;
    case 12:Base=Feet;Send(EKeys::D,true);break;
    case 19:Send(EKeys::D,false);Check(Feet.Y>Base.Y+56&&OnWall(),TEXT("cross-right"));break;
    case 20:Hold=Feet;Send(EKeys::Q,true);break;
    case 23:Check(Observe&&OrbitBlend>.99&&Hold.Equals(Feet,1),TEXT("hold-q"));Send(EKeys::Q,false);break;
    case 26:Check(!Observe&&OrbitBlend<=.01&&FirstPerson,TEXT("release-q"));Send(EKeys::A,true);break;
    case 33:Send(EKeys::A,false);Check(Feet.Y<Hold.Y-56&&OnWall(),TEXT("cross-left"));break;
    case 35:OldHour=Hour;Hold=Feet;Send(EKeys::F9,true);break;
    case 36:Send(EKeys::F9,false);Check(Portrait,TEXT("photo"));Send(EKeys::T,true);break;
    case 37:Send(EKeys::T,false);Check(Portrait&&Hour>OldHour+1,TEXT("preview"));Send(EKeys::Escape,true);break;
    case 38:Send(EKeys::Escape,false);Check(!Portrait&&Panel==0&&FMath::Abs(Hour-OldHour)<.1&&Feet.Equals(Hold,1),TEXT("restore"));break;
    case 40:Send(EKeys::K,true);break;
    case 41:Send(EKeys::K,false);Check(Drill,TEXT("anchor-mode"));break;
    case 42:Send(EKeys::K,true);break;
    case 43:Send(EKeys::K,false);Check(!Drill,TEXT("cancel-drill"));break;
    case 44:Send(EKeys::BackSpace,true);break;
    case 45:Send(EKeys::BackSpace,false);Check(!OnWall(),TEXT("let-go"));break;
    case 50:ShowFront(true);Send(EKeys::F4,true);break;
    case 51:Send(EKeys::F4,false);Check(Panel==6&&BookPage==0&&GatePractice,TEXT("atlas-shortcut"));Send(EKeys::D,true);break;
    case 52:Send(EKeys::D,false);Check(BookPage==1,TEXT("atlas-right"));Send(EKeys::Enter,true);break;
    case 53:Send(EKeys::Enter,false);Check(Pinned>=10&&Pinned<20,TEXT("atlas-pin"));Send(EKeys::F3,true);break;
    case 54:Send(EKeys::F3,false);Check(GatePractice&&AtlasBase==1&&Panel==0&&Near==0,TEXT("atlas-start"));break;
    case 56:Send(EKeys::M,true);break;
    case 57:Send(EKeys::M,false);Check(Panel==1&&!TraceVisible,TEXT("map-open"));Send(EKeys::P,true);break;
    case 58:Send(EKeys::P,false);Check(Panel==1&&TraceVisible,TEXT("map-trace"));Send(EKeys::E,true);break;
    case 59:Send(EKeys::E,false);Check(Panel==1&&DroppedMarker.Z==1,TEXT("map-point"));Send(EKeys::E,true);break;
    case 60:Send(EKeys::E,false);Check(Panel==1&&DroppedMarker.IsNearlyZero(),TEXT("map-clear"));Send(EKeys::P,true);break;
    case 61:Send(EKeys::P,false);Check(Panel==1&&!TraceVisible,TEXT("map-hide"));Send(EKeys::M,true);break;
    case 62:Send(EKeys::M,false);Check(Panel==0,TEXT("map-close"));Send(EKeys::P,true);break;
    case 63:Send(EKeys::P,false);Check(Panel==5,TEXT("pause-after-map"));Send(EKeys::P,true);break;
    case 64:Send(EKeys::P,false);Check(Panel==0,TEXT("resume-after-map"));StartChapter(7);Send(EKeys::F,true);break;
    case 65:Send(EKeys::F,false);Check(OnWall(),TEXT("enter-again"));Send(EKeys::LeftMouseButton,true);break;
    case 66:Send(EKeys::LeftMouseButton,false);Send(EKeys::RightMouseButton,true);break;
    case 67:Send(EKeys::RightMouseButton,false);Send(EKeys::LeftAlt,true);break;
    case 68:Send(EKeys::LeftMouseButton,true);break;
    case 69:Send(EKeys::LeftMouseButton,false);Send(EKeys::RightMouseButton,true);break;
    case 70:Send(EKeys::RightMouseButton,false);Send(EKeys::LeftAlt,false);Send(EKeys::W,true);break;
    case 73:Send(EKeys::W,false);Check(OnWall()&&Shoes[0].Held&&Shoes[1].Held,TEXT("push-stance"));Hold=Feet;
       Send(EKeys::S,true);Send(EKeys::D,true);Send(EKeys::SpaceBar,true);break;
    case 74:Send(EKeys::S,false);Send(EKeys::D,false);Send(EKeys::SpaceBar,false);
       Check(!OnWall()&&Feet.X<Hold.X-6&&Feet.Y>Hold.Y+9,TEXT("push-diagonal"));break;
    case 77:FPlatformMisc::RequestExit(false);break;
    }
    return;
 }
 if(FParse::Param(FCommandLine::Get(),TEXT("K2VTest"))){if(!Test){Test++;VeyraTests();FPlatformMisc::RequestExit(false);}return;}
 if(FParse::Param(FCommandLine::Get(),TEXT("K2Veyra"))&&FParse::Param(FCommandLine::Get(),TEXT("VPerf"))){
   // Wall clock includes game, render and present waits. Collect only after
   // the forced location change, with the first frame of each scene separate.
   static double VPerfPrevious=0,SlowestLoad=0;
   static int Outliers=0;
   static V3 First;
   const double Now=FPlatformTime::Seconds();
   if(Test==0){
      Test=1;TestTime=0;VPerfPrevious=Now;Quiet=true;Weather=1;
      PackAction(1);Look=Heading=39;Pitch=7;First=Feet;return;
   }
   const double Delta=(Now-VPerfPrevious)*1000.;
   VPerfPrevious=Now;
   if(TestTime<=1.55)SlowestLoad=FMath::Max(SlowestLoad,Delta);
   else{FrameTimes.Add(Delta);Outliers+=Delta>1000./60.?1:0;}
   if(Test==1)Wish=V3(1,0,0);
   if(Test==2)Wish=V3(0,(TestTime<2.5||TestTime>=6.5)?1:-1,0);
   if(Test==3){Observe=true;Orbit=69*FMath::Sin(TestTime*1.36);OrbitPitch=-18;}
   if(Test==4)Look=-127+TestTime*32;
   if(Test==5)Look=160+TestTime*37;
   if(Test==6){Wish=V3(1,0,0);Running=SprintV=true;}
   if(TestTime>(Test==6?21.55:Test>=7?9.52:7.55)){
      int N=FrameTimes.Num();FrameTimes.Sort();
      double Duration=0;for(double M:FrameTimes)Duration+=M;
      auto Size=GetWorld()->GetGameViewport()->Viewport->GetSizeXY();
      if(N>0)UE_LOG(LogTemp,Display,TEXT("VPERF scene=%d %dx%d n=%d mean=%.3f fps=%.2f p50=%.3f p95=%.3f p99=%.3f max=%.3f slow=%d loadMax=%.3f travel=%.2f phase=%d"),
            Test,Size.X,Size.Y,N,Duration/N,1000*N/Duration,FrameTimes[N/2],FrameTimes[N*95/100],FrameTimes[N*99/100],FrameTimes.Last(),Outliers,SlowestLoad,V3::Dist(Feet,First)/100.,int(Phase));
      FrameTimes.Reset();Outliers=0;SlowestLoad=0;TestTime=0;Test++;Wish=V3::ZeroVector;
      if(Test==2){
        GateStart();Interact();WallBase=AlongFace(WallBase,Face,425);Feet=WallBase-Face*25;
        Strike(0,.1);Strike(1,.11);Grip(0,true);Grip(1,true);Weather=1;
      }
      if(Test==4){SetTour(true,16);Feet=Land(Marks[25]);Look=Heading=-127;Pitch=-12;Hour=10;Weather=1;BagOn=true;}
      if(Test==5){Feet=Land(Marks[15]);Look=Heading=160;Pitch=-5;Weather=2;Rime=.71;}
      if(Test==6){SetTour(true,16);PackAction(1);Look=Heading=39;Pitch=5;Weather=1;}
      if(Test==7){
         SetTour(true,16);Feet=Safe=Land(Marks[7]+V3(-780,1630,0));
         Look=Heading=-34;Pitch=13;Hour=9.3;Weather=1;BagOn=true;
      }
      if(Test==8){
         Feet=Safe=Land(Marks[16]+V3(-3930,-420,0));
         Look=Heading=68;Pitch=2;Hour=8.62;Weather=1;
         BreakSlope(Land(Marks[16]+V3(-1297,2265,0)),439);
      }
      if(Test>8)FPlatformMisc::RequestExit(false);
      First=Feet;LastLight=-1;Quiet=true;
   }
   return;
 }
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
