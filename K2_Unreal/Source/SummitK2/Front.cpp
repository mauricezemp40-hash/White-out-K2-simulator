#include "Surface.h"
#include "Engine/Canvas.h"
#include "GameFramework/PlayerController.h"
#include "Kismet/GameplayStatics.h"
#include "Misc/ConfigCacheIni.h"
#include "Engine/Engine.h"
#include "CanvasItem.h"
#include "Engine/Font.h"
#include "Fonts/SlateFontInfo.h"

void ASpurWalker::Options(bool Write){
 const TCHAR* Group=TEXT("Whiteout.Controls");
 if(Write){
    GConfig->SetFloat(Group,TEXT("Aim"),Sensitivity,GGameUserSettingsIni);
    GConfig->SetFloat(Group,TEXT("Volume"),MixLevel,GGameUserSettingsIni);
    GConfig->SetBool(Group,TEXT("InvertY"),Invert,GGameUserSettingsIni);
    GConfig->SetBool(Group,TEXT("Stable"),NoShake,GGameUserSettingsIni);
    GConfig->SetInt(Group,TEXT("Detail"),Quality,GGameUserSettingsIni);
    GConfig->Flush(false,GGameUserSettingsIni);
 }else{
    GConfig->GetFloat(Group,TEXT("Aim"),Sensitivity,GGameUserSettingsIni);
    GConfig->GetFloat(Group,TEXT("Volume"),MixLevel,GGameUserSettingsIni);
    GConfig->GetBool(Group,TEXT("InvertY"),Invert,GGameUserSettingsIni);
    GConfig->GetBool(Group,TEXT("Stable"),NoShake,GGameUserSettingsIni);
    GConfig->GetInt(Group,TEXT("Detail"),Quality,GGameUserSettingsIni);
 }
 Quality=FMath::Clamp(Quality,0,2);MixLevel=FMath::Clamp(MixLevel,0.f,1.f);Sensitivity=FMath::Clamp(Sensitivity,.35f,2.2f);
 if(auto* PC=Cast<APlayerController>(GetController())){
    PC->ConsoleCommand(Quality==0?TEXT("r.ScreenPercentage 78"):Quality==1?TEXT("r.ScreenPercentage 100"):TEXT("r.ScreenPercentage 120"));
 }
}
void ASpurWalker::ShowFront(bool Enable){
 Front=Enable;Page=Selection=0;Intro=0;Description.Empty();Panel=0;Wish=V3::ZeroVector;Running=false;
 if(Front){
   if(!Veyra||TrainingV||Age>0)SetTour(true,16);
   for(auto& L:Limbs)L->SetVisibility(false);
   UMountainRecord* D=Record();CanContinue=D!=nullptr;
   if(D)RecordName=FString::Printf(TEXT("Lager %d    /    %02d h %02d min    /    Solo"),int(D->Values[0]),int(D->Values[6])/3600,int(D->Values[6]/60)%60);
   else RecordName=TEXT("Kein Expeditionsstand in dieser Installation");
 }

 if(auto* PC=Cast<APlayerController>(GetController())){
   PC->bShowMouseCursor=Enable&&!QA;
   if(Enable)PC->SetInputMode(FInputModeGameAndUI().SetHideCursorDuringCapture(false).SetLockMouseToViewportBehavior(EMouseLockMode::DoNotLock));
   else PC->SetInputMode(FInputModeGameOnly());
 }
}
static bool PrivateHost(const FString& Address){
 TArray<FString> Fields;Address.ParseIntoArray(Fields,TEXT("."),false);
 if(Fields.Num()!=4)return false;
 for(auto& S:Fields)if(S.IsEmpty()||S.Len()>3||!S.IsNumeric()||FCString::Atoi(*S)>255)return false;
 int A=FCString::Atoi(*Fields[0]),B=FCString::Atoi(*Fields[1]);
 return A==10||A==127||(A==192&&B==168)||(A==172&&B>=16&&B<=31);
}
void ASpurWalker::Choose(int Index){
 auto* PC=Cast<APlayerController>(GetController());if(!PC)return;
 if(Page==1){
   if(Index==5){Page=Selection=0;return;}
   if(Index==0)Sensitivity=Sensitivity>=2.f?.4f:Sensitivity+.1f;
   if(Index==1)MixLevel=MixLevel>=.98f?0:MixLevel+.1f;
   if(Index==2)Invert=!Invert;
   if(Index==3)NoShake=!NoShake;
   if(Index==4)Quality=(Quality+1)%3;
   Options(true);Sound(6,.27);return;
 }
 if(Page==2){
   if(Index==3){UGameplayStatics::OpenLevel(this,TEXT("/Game/Maps/K2_Transfer"),true,TEXT("listen?seam"));return;}
   if(Index==2){Description.Empty();Page=Selection=0;return;}
   if(Index==0){UGameplayStatics::OpenLevel(this,TEXT("/Game/Maps/K2_Transfer"),true,TEXT("listen"));return;}
   if(!PrivateHost(HostAddress)){Description=TEXT("Private IPv4-Adresse des Hosts eingeben");return;}
   PC->ClientTravel(HostAddress+TEXT(":7777"),TRAVEL_Absolute);return;
 }
 if(Index==7){PC->ConsoleCommand(TEXT("quit"));return;}
 if(Index==6){ShowFront(false);Quiet=false;StartSeam();return;}
 if(Index==5||Index==4){Page=Index==5?1:2;Selection=0;return;}
 if(Index==1&&!CanContinue){Description=RecordName;return;}
 ShowFront(false);Quiet=false;Sound(6);
 if(Index==3){SetTour(true,17);return;}
 if(Index==2){SetTour(true);return;}
 SetTour(true,16);
 if(Index==1)Save(true);
}
void ASpurWalker::FrontInput(float Dt){
 auto* PC=Cast<APlayerController>(GetController());if(!PC)return;
 auto Tap=[&](FKey K){return PC->WasInputKeyJustPressed(K);};
 if(Tap(EKeys::Escape)){Description.Empty();Selection=Page?0:7;Page=0;return;}
 if(Tap(EKeys::F4)&&GetNetMode()==NM_Standalone){
    ShowFront(false);Quiet=false;GateStart();Panel=6;PageAt(0);return;
 }
 if(Tap(EKeys::F3)){ShowFront(false);GateStart();return;}
 if(Tap(EKeys::F8)){ShowFront(false);StartSeam();return;}
 if(Tap(EKeys::F7)){ShowFront(false);HighCamp();return;}
 if(Tap(EKeys::F2)){ShowFront(false);SetTour(false);return;}
 int N=Page==0?8:Page==1?6:4;
 if(Page==2){
    const FKey Num[]={EKeys::Zero,EKeys::One,EKeys::Two,EKeys::Three,EKeys::Four,EKeys::Five,EKeys::Six,EKeys::Seven,EKeys::Eight,EKeys::Nine};
    for(int I=0;I<10;I++)if(Tap(Num[I])&&HostAddress.Len()<15){HostAddress+=FString::FromInt(I);Selection=1;}
    if(Tap(EKeys::Period)&&HostAddress.Len()<15){HostAddress+=TEXT(".");Selection=1;}
    if(Tap(EKeys::BackSpace)&&!HostAddress.IsEmpty())HostAddress.LeftChopInline(1);
 }
 if(Tap(EKeys::Down)||Tap(EKeys::S)||Tap(EKeys::Gamepad_DPad_Down))Selection=(Selection+1)%N;
 if(Tap(EKeys::Up)||Tap(EKeys::W)||Tap(EKeys::Gamepad_DPad_Up))Selection=(Selection+N-1)%N;
 bool Select=Tap(EKeys::Enter)||Tap(EKeys::Gamepad_FaceButton_Bottom);
 if(Page==1&&Tap(EKeys::Left)&&Selection<5){
    if(Selection==0)Sensitivity=FMath::Max(.4f,Sensitivity-.1f);
    if(Selection==1)MixLevel=FMath::Max(0.f,MixLevel-.1f);
    if(Selection==4)Quality=(Quality+2)%3;
    if(Selection==2||Selection==3)Choose(Selection);
    Options(true);
 }
 if(Page==1&&Tap(EKeys::Right)&&Selection<5)Select=true;
 float U,V;
 if(PC->GetMousePosition(U,V)){
    int W,H;PC->GetViewportSize(W,H);float Scale=FMath::Max(.1f,FMath::Min(W/1440.f,H/810.f));
    U/=Scale;V/=Scale;
    bool Click=Tap(EKeys::LeftMouseButton);
    if((FMath::Abs(U-OldMX)+FMath::Abs(V-OldMY)>1||Click)&&U>=85&&U<488&&V>=321&&V<321+N*48){
       Selection=int((V-321)/48);Select|=Click;
    }
    OldMX=U;OldMY=V;
 }
 if(Select)Choose(Selection);
}
void ASpurWalker::RenderFront(ASpurHUD* HUD,UCanvas* Canvas){
 float S=FMath::Min(Canvas->ClipX/1440.f,Canvas->ClipY/810.f);
 float X=Canvas->ClipX/S,Y=Canvas->ClipY/S;
 FLinearColor SunColor(1,.37,.042),Pale(.79,.865,.925),White(1,1,1),Ink(.008,.017,.035),Aqua(.14,.69,.78);
 auto Box=[&](float A,float B,float C,float D,FLinearColor Col){HUD->DrawRect(Col,A*S,B*S,C*S,D*S);};
 auto MakeFace=[&](const TCHAR* Name,int Size){
    UFont* F=NewObject<UFont>(this);
    F->FontCacheType=EFontCacheType::Runtime;F->LegacyFontSize=Size;
    F->CompositeFont=FCompositeFont(TEXT("Regular"),FPaths::ConvertRelativePathToFull(FPaths::ProjectDir()/TEXT("SourceData/Fonts")/Name),EFontHinting::Default,EFontLoadingPolicy::LazyLoad);
    return F;
 };
 if(!DesignFace)DesignFace=MakeFace(TEXT("BarlowCondensed-Bold.ttf"),80);
 if(!MenuFace)MenuFace=MakeFace(TEXT("BarlowCondensed-SemiBold.ttf"),24);
 auto Font=[&](const FString& Text,float A,float B,float Size,FLinearColor Col,bool Bold=false){
   UFont* Face=Bold&&Size>=50?DesignFace.Get():MenuFace.Get();
   HUD->DrawText(Text,Col,A*S,B*S,Face,S*Size*.75f/Face->LegacyFontSize,false);
 };
 for(int I=0;I<192;++I){
    float T=I/192.f;Box(FMath::RoundToFloat(X*S*T)/S,0,(FMath::RoundToFloat(X*S*(I+1)/192)-FMath::RoundToFloat(X*S*T))/S,Y,FLinearColor(.004,.012,.024,.92*(1-FMath::SmoothStep(.12f,.73f,T))));
 }
 Box(91,81,43,4,SunColor);Font(TEXT("S Ü D W A N D     /     7 4 8 6  M"),151,70,19,Pale);
 Font(TEXT("SUMMIT"),85,106,82,White,true);
 Font(TEXT("WHITEOUT"),85,180,89,White,true);
 Font(TEXT("VEYRA     /     SPIEGELSEE"),92,275,22,SunColor,true);
 TArray<FString> Rows={TEXT("Veyra    /    Neue Expedition"),TEXT("Fortsetzen"),TEXT("K2    /    Abruzzengrat"),TEXT("Übung    /    Quarzstufe    ·    F3 Eiswand"),TEXT("Seilschaft im LAN"),TEXT("Einstellungen"),TEXT("Die blaue Naht     /     F8"),TEXT("Spiel beenden")};
 if(Page==1)Rows={FString::Printf(TEXT("Mausgeschwindigkeit     %.1f"),Sensitivity),FString::Printf(TEXT("Lautstärke     %.0f %%"),MixLevel*100),Invert?TEXT("Blickachse    Invertiert"):TEXT("Blickachse    Normal"),NoShake?TEXT("Aufprallkamera    Aus"):TEXT("Aufprallkamera    Ein"),Quality==0?TEXT("Leistung   78 %   ·   weniger Pixel"):Quality==1?TEXT("Nativ   100 %   ·   volle Auflösung"):TEXT("Feindetail    120 %   ·   hohe Last"),TEXT("Zurück")};
 if(Page==2)Rows={TEXT("K2 im LAN hosten"),HostAddress.IsEmpty()?TEXT("Beitreten    /    IP eintippen"):TEXT("Beitreten    ")+HostAddress,TEXT("Zurück"),TEXT("Die blaue Naht hosten")};
 for(int I=0;I<Rows.Num();I++){
    bool Active=I==Selection;float Top=321+48*I;
    if(Active){Box(86,Top,402,44,SunColor);Font(TEXT(">"),452,Top+4,25,Ink,true);}
    Font(Rows[I],106,Top+6,23,Active?Ink:!Page&&I==1&&!CanContinue?FLinearColor(.29,.36,.44):White,Active);
 }
 FString Note=Page==1?TEXT("Links / rechts    Wert ändern"):Page==2?TEXT("Privates Netz    /    Port 7777    /    Testbetrieb"):Selection==1?RecordName:TEXT("W / S    Wählen          Enter    Bestätigen");
 Font(Description.IsEmpty()?Note:Description,91,Y-91,18,Pale);
 Font(TEXT("0.20       /       F4   Tourenatlas & freies Üben"),91,Y-55,15,Aqua);
}
