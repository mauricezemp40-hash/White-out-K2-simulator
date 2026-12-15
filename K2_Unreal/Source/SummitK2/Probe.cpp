#include "Surface.h"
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
 if(FParse::Param(FCommandLine::Get(),TEXT("K2RouteTest"))){
   if(Test==0){Test++;for(int I=0;I<5;I++)RunCircuit(I);UE_LOG(LogTemp,Display,TEXT("K2TEST Routes done"));FPlatformMisc::RequestExit(false);}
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
  if(RopeMate&&Test==1){Report(true,TEXT("peer-tie"));Test=2;if(HasAuthority()){Safe=Feet;Change(EPhase::Hang);}}
  if(RopeMate&&Test==2&&!HasAuthority()&&TestTime>6){Help();Test=3;}
  if(RopeMate&&Test==2&&HasAuthority()&&Phase==EPhase::Walk){Test=3;Report(true,TEXT("net-rescue"));}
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
