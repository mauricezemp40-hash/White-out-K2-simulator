#include "Surface.h"
#include "Engine/Canvas.h"
#include "Engine/Engine.h"
#include "Engine/Font.h"
#include "GameFramework/PlayerController.h"

void ASpurHUD::DrawHUD(){
 Super::DrawHUD();
 auto* P=Cast<ASpurWalker>(GetOwningPawn());if(!P||!P->Initialized||P->Remote||!Canvas)return;
 float W=Canvas->ClipX,H=Canvas->ClipY,S=FMath::Min(W/1440,H/810);
 float X=W/S,Y=H/S;
 FLinearColor Ink(.009,.022,.037,.91),White(.96,.982,1),Frost(.6,.76,.82),Orange(1,.38,.085),Sky(.12,.84,.81),Dim(.1,.21,.27,.78);
 auto Box=[&](float A,float B,float C,float D,FLinearColor Color){DrawRect(Color,A*S,B*S,C*S,D*S);};
 auto Txt=[&](FString T,float A,float B,float Size,FLinearColor Color){
   UFont* Font=GEngine->GetLargeFont();float TW,TH;GetTextSize(TEXT("MW"),TW,TH,Font,1);
   DrawText(T,Color,A*S,B*S,Font,Size*S/FMath::Max(1.f,TH),false);
 };
 auto Line=[&](float A,float B,float C,float D,FLinearColor Color,float R=1.5){DrawLine(A*S,B*S,C*S,D*S,Color,R*S);};
 auto Timer=[](float T){return FString::Printf(TEXT("%02d:%02d:%02d"),int(T)/3600,int(T/60)%60,int(T)%60);};
 int Alt=P->Long?5150+FMath::RoundToInt(P->Feet.Z/30.):4963+FMath::RoundToInt(P->Feet.Z/100.);
 FString Time=FString::Printf(TEXT("%02d:%02d"),int(P->Hour),int(P->Hour*60)%60);
 if(P->Inside){Box(0,0,X,Y,FLinearColor(.19,.06,.01,.14));}
 Box(32,29,326,76,Ink);Box(32,29,4,76,Orange);
 Txt(FString::Printf(TEXT("%d m"),Alt),51,41,28,White);Txt(P->Long?TEXT("ABRUZZENGRAT"):TEXT("TRAINING"),190,45,15,Orange);
 Txt(P->Place.Left(32),52,76,16,Frost);
 Box(X-286,29,254,49,Ink);Txt(Time,X-267,43,19,White);
 Txt(FString::Printf(TEXT("NW   %.0f km/h"),P->Wind),X-169,43,17,P->Wind>40?Orange:Frost);
 float Y0=Y-134;
 Box(32,Y0,223,107,Ink);
 auto Meter=[&](const TCHAR* Name,float V,float B,FLinearColor Col){
  Txt(Name,47,B,14,Frost);Box(119,B+6,95,4,Dim);Box(119,B+6,.95*FMath::Clamp(V,0.f,100.f),4,V<22?Orange:Col);
  Txt(FString::FromInt(int(V)),221,B,13,White);
 };
 Meter(TEXT("Kraft"),P->Reserve,Y0+11,Sky);Meter(TEXT("Wärme"),P->Heat,Y0+34,Orange);
 Meter(TEXT("Atem"),P->Breath,Y0+57,White);Meter(TEXT("Vitalität"),P->Health,Y0+80,Sky);
 Box(X-341,Y-92,309,65,Ink);Txt(P->HasRope()?(P->Linked?TEXT("Nina   /   Trainingspartnerin"):TEXT("Seilschaft   /   verbunden")):TEXT("Solo    /    R   Seilschaft"),X-325,Y-81,16,Sky);
 Txt(TEXT("M   Karte      I   Gepäck      H   Hilfe"),X-325,Y-54,15,Frost);
 if(P->OnWall()){
   float A=X*.5;Box(A-118,Y-119,236,37,Ink);
   for(int J=0;J<2;J++){
    float U=A-104+J*117;auto& Grip=P->Hands[J];Txt(J?TEXT("R"):TEXT("L"),U,Y-110,15,White);
    Box(U+20,Y-104,66,5,Dim);Box(U+20,Y-104,Grip.Endurance*.66,5,Grip.Held?Sky:Orange);
    Box(A+(J?22:-26),Y*.5,5,5,Grip.Held?Sky:White);
   }
 }
 auto Banner=[&](const FString& Title,float At,float Size,FLinearColor C){
   float Width,Height;GetTextSize(Title,Width,Height,GEngine->GetLargeFont(),1);Width=FMath::Min(X-92,Width*Size/FMath::Max(1.f,Height)+42);
   Box((X-Width)*.5,At,Width,Size+22,Ink);Txt(Title,(X-Width)*.5+21,At+10,Size,C);
 };
 if(P->Toast>0&&!P->Panel)Banner(P->Message.Left(92),Y*.17,17,White);
 if(!P->Hint.IsEmpty()&&!P->Panel)Banner(P->Hint,Y-73,16,White);
 if(P->Phase==EPhase::Knockout||P->Phase==EPhase::Finish||P->Panel){
  Box(0,0,X,Y,FLinearColor(.005,.013,.027,.51));
  float A=X*.5-430,B=Y*.5-300; Box(A,B,860,600,Ink);Box(A,B,860,4,Orange);
  auto Row=[&](FString T,int K){Txt(T,A+43,B+108+K*36,18,White);};
  auto Title=[&](FString T){Txt(T,A+40,B+32,35,White);Box(A+40,B+88,780,1,Dim);};
  Txt(TEXT("SUMMIT   /   WHITEOUT       +      K2"),A+42,B+550,14,Orange);
  if(P->Phase==EPhase::Finish||P->Phase==EPhase::Knockout){
   bool Alive=P->Phase==EPhase::Finish;
   Title(Alive?(P->DidTurn?TEXT("Zurück im Basislager"):TEXT("Sichere Umkehr")):TEXT("Expedition unterbrochen"));
   Row(TEXT("Zeit unterwegs      ")+Timer(P->Age),1);Row(TEXT("Hinweg     ")+P->Way,3);Row(TEXT("Rückweg    ")+P->Back,4);
   Row(FString::Printf(TEXT("Rutscher    %d       Proviant    %d"),P->Slips,P->Snacks),6);
   Row(Alive?TEXT("Enter    Neue Runde"):TEXT("Enter    Letzter Stand"),10);return;
  }
  Txt(TEXT("Erneut drücken zum Schließen"),A+544,B+550,14,Frost);
  if(P->Panel==1){
   Title(P->Long?TEXT("Abruzzengrat    /    Übersicht"):TEXT("Gletscher    /    Übungsgebiet"));
   int N=P->Long?FMath::Clamp(P->Near+(P->Feet.X>=P->Stops[P->Near].X?1:0),1,5):1;
   V3 Low=P->Stops[N-1],Hi=P->Stops[N];float Span=Hi.X-Low.X;
   auto MX=[&](V3 Q){return A+78+690*Sat((Q.X-Low.X)/Span);};
   auto MY=[&](V3 Q){return B+301+169*FMath::Clamp(Q.Y/(P->Long?26500.:6600.),-1.,1.);};
   for(int J=0;J<38;J++){
     V3 Prev;for(int K=0;K<=114;K++){
       float T=K/114.f;double XX=Low.X+Span*T,YY=(J-19)*(P->Long?1310.:332.);
       float Off=P->Z(XX,YY)-FMath::Lerp(Low.Z,Hi.Z,double(T));
       V3 Q(A+78+690*T,FMath::Clamp(MY(V3(0,YY,0))-Off*(P->Long?.0035:.026),B+122.,B+478.),0);
       if(K)Line(Prev.X,Prev.Y,Q.X,Q.Y,J%5?Dim:Frost,J%5?.78:1.25);Prev=Q;
     }
   }
   Box(MX(Low)-4,MY(Low)-4,9,9,White);Box(MX(Hi)-5,MY(Hi)-5,11,11,Orange);
   Txt(N==1?TEXT("Basis"):FString::Printf(TEXT("C%d"),N-1),A+47,B+264,16,White);
   Txt(P->Long?(N==5?TEXT("K2"):FString::Printf(TEXT("C%d"),N)):TEXT("Zelt"),A+741,B+264,16,Orange);
   float U=MX(P->Feet),V=MY(P->Feet);V3 D=Forward(P->Look);Box(U-6,V-6,12,12,Sky);Line(U,V,U+D.X*21,V+D.Y*21,Sky,3);
   Txt(FString::Printf(TEXT("Du  •  türkis             Bergwärts →     /     Etappe %d     /     %.0f m Luftlinie"),N,DistanceXY(P->Feet,Hi)/100),A+50,B+499,16,Frost);
  }else if(P->Panel==2){
   Title(FString::Printf(TEXT("Rucksack    /    %d von 24 Lastpunkten"),P->Weight()));
   for(int I=0;I<10;I++){
     int D=(P->Pick/10)*10+I;if(!P->Gear.IsValidIndex(D))break;
     if(P->Pick==D)Box(A+34,B+105+I*36,790,31,Dim);
     Row(FString::Printf(TEXT("%s   G%02d     %s"),P->Inventory.Contains(D)?TEXT("+"):TEXT(" "),D+1,*P->Gear[D].Left(55)),I);
     Txt(FString::FromInt(P->Loads[D]),A+757,B+110+I*36,17,Orange);
   }
   Txt(P->GearUse[P->Pick].Left(78),A+45,B+473,15,Sky);
   Row(TEXT("W / S   wählen     Enter   einpacken / ablegen     V   Proviant im Spiel"),11);
  }else if(P->Panel==3){
   Title(TEXT("Wetterfenster"));Row(Time+TEXT("      Wind aus Nordwest"),1);
   Row(P->Storm>.71?TEXT("Schneetreiben · wenig Sicht"):P->Storm>.32?TEXT("Wolkenfront"):TEXT("Klares Fenster"),3);
   Row(FString::Printf(TEXT("Kraft %.0f    Wärme %.0f    Proviant %d"),P->Reserve,P->Heat,P->Snacks),5);
   Row(FString::Printf(TEXT("Wasser %.0f %%      Zusatzvorrat %.0f %%    %s"),P->Drink,P->Oxygen,P->Breathing?TEXT("aktiv"):TEXT("geschlossen")),6);
   if(!P->Long)Row(TEXT("Leertaste    Wechsel zwischen Automatik, Sonne, Sturm und Nacht"),8);
   Row(P->Story.Left(69),10);
  }else if(P->Panel==4){
   Title(TEXT("Feldbuch    /    Bedienung"));
   Row(TEXT("WASD   gehen     Shift   sprinten     Maus   schauen     Q   Schulter"),0);
   Row(TEXT("F   Zelt oder Wand     Strg   Nahsicht     L   Lampe     C   Brille"),1);
   Row(TEXT("Links und rechts klicken, dann W belasten. Abwechselnd neu greifen."),3);
   Row(TEXT("A / D   seitlich     S   hinab     Alt + Klick   Fuß     Leertaste   Ausstieg"),4);
   Row(TEXT("R   Seilschaft     T   Nina wartet     G   stabilisieren oder helfen"),5);
   Row(TEXT("E   im Zelt sichern     F6   laden     Z   im Hochlager schlafen"),7);
   Row(TEXT("F2   Übung / Expedition neu     F7   Lager IV     P   Pause"),8);
   Row(TEXT("B  Wetter    V  essen    M  Karte    I  Inventar    J  trinken    O  Sauerstoff"),9);
   Row(TEXT("Spielsimulation. Keine Anleitung für eine reale Besteigung."),11);
  }else{
   Title(TEXT("Expeditionspause"));Row(TEXT("P    Fortsetzen"),1);Row(TEXT("R    Zurück zum Lager"),3);Row(TEXT("Enter    Spiel schließen"),5);
  }
 }
}
