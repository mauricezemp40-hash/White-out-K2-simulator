#include "Surface.h"
#include "Engine/Texture2D.h"

void ASpurWalker::BakeMap(int32 Index,double Width){
 int Key=Index+(Veyra?30:Seam?20:Long?10:0);
 if(Sheet&&SheetIndex==Key)return;
 SheetIndex=Key;
 constexpr int W=1000,H=460;
 auto Low=Stops[Index-1],High=Stops[Index];
 double DX=(High.X-Low.X)/(W-1),DY=2*Width/(H-1),Contour=Long?4000.:300.;
 TArray<FColor> Pixels; Pixels.SetNumUninitialized(W*H);
 for(int Row=0;Row<H;Row++)for(int Col=0;Col<W;Col++){
    double X=Low.X+DX*Col,Y=Row*DY-Width;
    if(Veyra){X=-17000+Col*601.;Y=-65000+Row*601.;Contour=10000;DX=DY=601;High.Z=336600;Low.Z=0;}
    double E=Z(X,Y);
    V3 N=Normal(V3(X,Y,E));
    float Hill=Sat(.46+(N|V3(.32,-.76,.48))*.62);
    float Level=Sat((E-Low.Z)/FMath::Max(10.,High.Z-Low.Z));
    auto C=FMath::Lerp(FLinearColor(.055,.145,.176),FLinearColor(.66,.785,.802),Level*.8+.1);
    C*=.21+.98*Hill;
    if(N.Z<.52)C=FMath::Lerp(C,FLinearColor(.128,.103,.09),.45f);
    int M=FMath::FloorToInt(E/Contour);
    if(M!=FMath::FloorToInt(Z(X-DX*.65,Y)/Contour)||M!=FMath::FloorToInt(Z(X,Y-DY*.82)/Contour))C*=M%5?.59f:.29f;
    if(Col%125==0||Row%92==0)C=FMath::Lerp(C,FLinearColor(.85,.87,.83),.18f);
    Pixels[Col+W*Row]=C.ToFColorSRGB();
 }
 Sheet=UTexture2D::CreateTransient(W,H,PF_B8G8R8A8,NAME_None,TConstArrayView64<uint8>((const uint8*)Pixels.GetData(),Pixels.Num()*sizeof(FColor)));
 Sheet->SRGB=true;Sheet->NeverStream=true;Sheet->UpdateResource();
}
#include "Engine/Canvas.h"
#include "Engine/Engine.h"
#include "Engine/Font.h"
#include "GameFramework/PlayerController.h"

void ASpurHUD::DrawHUD(){
 Super::DrawHUD();
 auto* P=Cast<ASpurWalker>(GetOwningPawn());if(!P||!P->Initialized||P->Remote||!Canvas)return;
 if(P->Front){P->RenderFront(this,Canvas);return;}
 if(P->Quiet&&!P->Panel&&P->Entrapped<=0&&P->Phase!=EPhase::Knockout&&P->Phase!=EPhase::Finish)return;
 float W=Canvas->ClipX,H=Canvas->ClipY,S=FMath::Min(W/1440,H/810);
 float X=W/S,Y=H/S;
 FLinearColor Ink(.009,.022,.037,.91),White(.96,.982,1),Frost(.6,.76,.82),Orange(1,.38,.085),Sky(.12,.84,.81),Dim(.1,.21,.27,.78);
 auto Box=[&](float A,float B,float C,float D,FLinearColor Color){DrawRect(Color,A*S,B*S,C*S,D*S);};
 auto Txt=[&](FString T,float A,float B,float Size,FLinearColor Color){
   UFont* Font=P->MenuFace?P->MenuFace.Get():GEngine->GetLargeFont();float TW,TH;GetTextSize(TEXT("MW"),TW,TH,Font,1);
   DrawText(T,Color,A*S,B*S,Font,Size*S/FMath::Max(1.f,TH),false);
 };
 auto Line=[&](float A,float B,float C,float D,FLinearColor Color,float R=1.5){DrawLine(A*S,B*S,C*S,D*S,Color,R*S);};
 auto Timer=[](float T){return FString::Printf(TEXT("%02d:%02d:%02d"),int(T)/3600,int(T/60)%60,int(T)%60);};
 int Alt=P->Veyra?4120+FMath::RoundToInt(P->Feet.Z/100.):P->Long?5150+FMath::RoundToInt(P->Feet.Z/100.):4963+FMath::RoundToInt(P->Feet.Z/100.);
 FString Time=FString::Printf(TEXT("%02d:%02d"),int(P->Hour),int(P->Hour*60)%60);
 if(P->Veyra&&P->Panel==6&&P->Atlas.IsValidIndex(P->BookPage)){
   const auto& Card=P->Atlas[P->BookPage];
   const int Index=P->BookPage*10+P->BookRow;
   bool Region=P->BookPage<20;
   float L=(X-1354)*.5f,T=(Y-734)*.5f;
   Box(0,0,X,Y,FLinearColor(.004,.009,.015,.74));
   Box(L,T,1354,734,FLinearColor(.008,.018,.028,.99));
   Box(L,T,1354,3,Orange);
   auto Label=[&](FString Value,int dx,int dy,int Size,FLinearColor Tint){Txt(Value,L+dx,T+dy,Size,Tint);};
   auto Wrap=[&](FString Value,int dx,int dy,float Width,int Size,FLinearColor Tint){
      TArray<FString> Words;Value.ParseIntoArrayWS(Words);
      FString Row;
      UFont* Font=P->MenuFace?P->MenuFace.Get():GEngine->GetLargeFont();
      float MW,MH;GetTextSize(TEXT("MW"),MW,MH,Font,1);
      for(auto& Word:Words){
         FString Candidate=Row.IsEmpty()?Word:Row+TEXT(" ")+Word;
         float rw,rh;GetTextSize(Candidate,rw,rh,Font,1);
         if(!Row.IsEmpty()&&rw*Size>Width*MH){Label(Row,dx,dy,Size,Tint);dy+=Size+4;Row=Word;}
         else Row=Candidate;
      }
      Label(Row,dx,dy,Size,Tint);
   };
   Label(FString::Printf(TEXT("VEYRA    /    TOURENATLAS                                          %02d    /    24"),P->BookPage+1),33,22,17,Sky);
   Label(Card.Name,32,53,37,White);Label(Card.Level,617,63,22,Frost);
   Label(FString::Printf(TEXT("%03d   /   200     ERLEBT"),P->NotedCount),1120,25,17,Orange);
   const auto* Tex=P->PlateImage.Get();
   if(Tex){
      float w=Tex->GetSizeX(),h=Tex->GetSizeY();
      const float Fit=FMath::Min(790.f/w,436.f/h);
      DrawTexture(P->PlateImage,(L+32+(790-w*Fit)*.5f)*S,(T+104+(436-h*Fit)*.5f)*S,w*Fit*S,h*Fit*S,0,0,1,1);
   }
   Label(TEXT("BILDENTWURF"),33,553,14,Orange);
   Wrap(Card.Caption,33,580,773,20,White);
   if(Region){
      const auto& Entry=Card.Notes[P->BookRow];
      for(int j=0;j<10;++j){
         int k=P->BookPage*10+j;
         int y=68+j*33;
         bool Selected=P->BookRow==j;
         if(Selected){Box(L+849,T+y,474,31,Dim);Box(L+849,T+y,3,31,Orange);}
         Label(FString::Printf(TEXT("%03d"),k+1),864,y+4,16,Selected?Orange:Frost);
         Label(Card.Notes[j].Name,917,y+4,18,Selected?White:Frost);
         if(P->Completed[k])Label(TEXT("OK"),1274,y+5,14,Sky);
         else if(P->Pinned==k)Label(TEXT("ZIEL"),1271,y+5,14,Orange);
      }
      Label(Entry.Tag.ToUpper()+TEXT("    /    IDEE"),851,415,14,Frost);
      Wrap(Entry.Description,851,441,465,18,White);
      Label(P->Completed[Index]?TEXT("IM SPIEL    /    ERLEBT"):P->Pinned==Index?TEXT("IM SPIEL    /    ANGEHEFTET"):TEXT("IM SPIEL    /    AUFGABE"),851,562,14,Sky);
      Wrap(Entry.Task,851,591,459,20,White);
   }else{
      Label(TEXT("AUSRÜSTUNGSSTUDIE"),851,156,16,Orange);
      Wrap(Card.Question,851,193,450,25,White);
      for(int j=20;j<24;j++)Label(P->Atlas[j].Name,854,417+(j-20)*40,21,j==P->BookPage?Sky:Frost);
   }
   Box(L+32,T+675,1290,1,Dim);
   Label(TEXT("A / D    Seite       W / S    Aufgabe       Enter    anheften       Tab    Ausrüstung       M    Karte       F4    schließen"),33,694,17,Frost);
   if(P->GatePractice&&P->BookPage<20)Label(TEXT("F3    Hier üben"),1120,692,18,Orange);
   else Label(FString::Printf(TEXT("Bergtag    %05d"),P->MountainDay),1120,692,16,Orange);
   return;
 }
 if(P->Veyra&&!P->Panel&&P->Pinned>=0&&P->Pinned<200&&P->Atlas.Num()==24){
    const auto& C=P->Atlas[P->Pinned/10].Notes[P->Pinned%10];
    float TopPin=(P->OnWall()||P->Phase==EPhase::Hang)?170.f:110.f;
    Box(32,TopPin,326,51,Ink);Box(32,TopPin,4,51,Sky);
    Txt(TEXT("F4    /    ")+C.Name.Left(40),51,TopPin+13,17,White);
 }
 if(P->Inside){Box(0,0,X,Y,FLinearColor(.19,.06,.01,.14));}
 Box(32,29,326,76,Ink);Box(32,29,4,76,Orange);
 Txt(FString::Printf(TEXT("%d m"),Alt),51,41,28,White);Txt(P->Veyra?(P->TrainingV?TEXT("VEYRA  /  ÜBUNG"):TEXT("VEYRA")):P->Long?TEXT("ABRUZZENGRAT"):P->Seam?TEXT("BLAUE NAHT"):TEXT("TRAINING"),190,45,15,Orange);
 Txt(P->Place.Left(32),52,76,16,Frost);
 Box(X-286,29,254,49,Ink);Txt(Time,X-267,43,19,White);
 Txt(FString::Printf(TEXT("NW   %.0f km/h"),P->Wind),X-169,43,17,P->Wind>40?Orange:Frost);
 if(P->Veyra&&!P->Panel){
   Box(X-286,79,254,28,Ink);
   Txt(FString::Printf(TEXT("Kurs   %03d°    /    %s"),int(FRotator::ClampAxis(P->Look)),P->Careful?TEXT("Vorsichtig"):P->BagOn?TEXT("Gepäck dabei"):TEXT("Ohne Gepäck")),X-267,84,15,Sky);
 }
 float Y0=Y-134;
 Box(32,Y0,223,107,Ink);
 auto Meter=[&](const TCHAR* Name,float V,float B,FLinearColor Col){
  Txt(Name,47,B,14,Frost);Box(119,B+6,95,4,Dim);Box(119,B+6,.95*FMath::Clamp(V,0.f,100.f),4,V<22?Orange:Col);
  Txt(FString::FromInt(int(V)),221,B,13,White);
 };
 Meter(TEXT("Kraft"),P->Reserve,Y0+11,Sky);Meter(TEXT("Wärme"),P->Heat,Y0+34,Orange);
 Meter(TEXT("Atem"),P->Breath,Y0+57,White);Meter(TEXT("Vitalität"),P->Health,Y0+80,Sky);
 Box(X-341,Y-92,309,65,Ink);Txt(P->HasRope()?(P->Linked?TEXT("Nina   /   Trainingspartnerin"):TEXT("Seilschaft   /   verbunden")):TEXT("Solo    /    R   Seilschaft"),X-325,Y-81,16,Sky);
 Txt(TEXT("M  Karte    I  Gepäck    F4  Atlas    H  Hilfe"),X-325,Y-54,15,Frost);
 if((P->Seam||P->OnWall()||P->Phase==EPhase::Hang)&&!P->Panel){
   Box(32,111,326,57,Ink);
   Txt(P->Veyra?FString::Printf(TEXT("Eis %d    Fels %d    /    %s"),P->IceRack,P->RockRack,P->LastClip()<0?TEXT("frei"):TEXT("gesichert")):FString::Printf(TEXT("%d / 6   Anker      %s"),6-P->Pins.Num(),P->LastClip()<0?TEXT("kein Clip"):TEXT("eingehängt")),50,116,15,Sky);
   FString Info=P->Seam?FString::Printf(TEXT("Spalte   %d m     /     %s"),P->PitDepth,P->LateCatch?TEXT("später Fang"):TEXT("früher Fang")):P->Veyra?TEXT("K   setzen     F   Clip     X   lösen"):TEXT("Tab   Material      X   entnehmen");
   if(P->HasRope())Info+=FString::Printf(TEXT("     %.1f m"),P->PathLength*.01);
   Txt(Info,50,140,15,Frost);
   if(P->Bore>0){Box(X/2-110,Y/2+53,220,5,Ink);Box(X/2-110,Y/2+53,220*P->Bore,5,Orange);}
 }
 if(P->OnWall()){
   float A=X*.5;Box(A-118,Y-136,236,57,Ink);
   for(int J=0;J<2;J++){
    float U=A-104+J*117;auto& Grip=P->Hands[J];Txt(J?TEXT("R"):TEXT("L"),U,Y-134,15,White);
    auto& Boot=P->Shoes[J];
    Box(U+20,Y-128,66,5,Dim);Box(U+20,Y-128,P->Veyra?66*Sat(1.-Grip.Used/72.):Grip.Endurance*.66,5,Grip.Held?Sky:Orange);
    Txt(J?TEXT("R"):TEXT("L"),U,Y-110,15,White);
    Box(U+20,Y-104,66,5,Dim);Box(U+20,Y-104,P->Veyra?66*Sat(1.-Boot.Used/58.):Boot.Endurance*.66,5,Boot.Held?Sky:Orange);
    Box(A+(J?22:-26),Y*.5,5,5,Grip.Held?Sky:White);
   }
 }
 auto Banner=[&](const FString& Title,float At,float Size,FLinearColor C){
   float Width,Height;GetTextSize(Title,Width,Height,P->MenuFace?P->MenuFace.Get():GEngine->GetLargeFont(),1);Width=FMath::Min(X-92,Width*Size/FMath::Max(1.f,Height)+42);
   Box((X-Width)*.5,At,Width,Size+22,Ink);Txt(Title,(X-Width)*.5+21,At+10,Size,C);
 };
 if(P->Entrapped>0&&!P->Panel){
    Banner(FString::Printf(TEXT("G halten    /    Freikämpfen   %.0f %%      ·      %.0f s"),100*P->ClearSnow,FMath::CeilToFloat(P->Entrapped)),Y-228,21,Orange);
    Box(X*.5-150,Y-190,300,6,Ink);Box(X*.5-150,Y-190,300*P->ClearSnow,6,Sky);
 }else if(P->Warn>3&&!P->Panel){
    Banner(FString::Printf(TEXT("Schneebruch    /    zurück oder G    ·    %.1f s"),P->Warn-3),Y-231,20,Orange);
 }else if(P->Scope&&!P->Panel){
    Line(X/2-15,Y/2,X/2+15,Y/2,Frost);Line(X/2,Y/2-15,X/2,Y/2+15,Frost);
    Banner(TEXT("Fernglas     /     N loslassen"),Y-120,16,White);
 }
 if(P->Toast>0&&!P->Panel)Banner(P->Message.Left(92),Y-184,17,White);
 if(!P->Hint.IsEmpty()&&!P->Panel)Banner(P->Hint,Y-73,16,White);
 if(P->Veyra&&P->Phase==EPhase::Knockout&&P->PhaseTime<2.6)return;
 if(P->Phase==EPhase::Knockout||P->Phase==EPhase::Finish||P->Panel){
  Box(0,0,X,Y,FLinearColor(.005,.013,.027,.51));
  float A=X*.5-430,B=Y*.5-300; Box(A,B,860,600,Ink);Box(A,B,860,4,Orange);
  auto Row=[&](FString T,int K){Txt(T,A+43,B+108+K*36,18,White);};
  auto Title=[&](FString T){Txt(T,A+40,B+32,35,White);Box(A+40,B+88,780,1,Dim);};
  Txt(P->Veyra?TEXT("SUMMIT WHITEOUT    /    VEYRA"):TEXT("SUMMIT   /   WHITEOUT       +      K2"),A+42,B+550,14,Orange);
  if(P->Phase==EPhase::Finish||P->Phase==EPhase::Knockout){
   bool Alive=P->Phase==EPhase::Finish;
   Title(Alive?(P->DidTurn?TEXT("Zurück im Basislager"):TEXT("Sichere Umkehr")):TEXT("Expedition unterbrochen"));
   Row(TEXT("Zeit unterwegs      ")+Timer(P->Age),1);Row(TEXT("Hinweg     ")+P->Way,3);Row(TEXT("Rückweg    ")+P->Back,4);
   Row(FString::Printf(TEXT("Rutscher    %d       Proviant    %d"),P->Slips,P->Snacks),6);
   if(P->Veyra&&P->SummitBook)Row(TEXT("Gipfelbuch der Veyra   /   Eintrag auf 7.486 m"),8);
   if(P->Seam)Row(FString::Printf(TEXT("Tiefster Gurt   %.2f m    /    Brücke %s"),P->RecordedDepth*.01,P->Broken?TEXT("offen"):TEXT("intakt")),7);
   Row(Alive?TEXT("Enter    Neue Runde"):TEXT("Enter    Letzter Stand"),10);return;
  }
  Txt(TEXT("Erneut drücken zum Schließen"),A+544,B+550,14,Frost);
  if(P->Veyra&&P->Panel==1){
   Title(TEXT("Veyra    /    Südwand"));
   P->BakeMap(1,0);
   float U=A+42,V=B+119;
   DrawTexture(P->Sheet,U*S,V*S,776*S,357*S,0,0,1,1);
   auto XY=[&](V3 Q){return FVector2D(U+776*Sat((Q.X+17000)/601000.),V+357*Sat((Q.Y+65000)/276460.));};
   // A rough corridor connects camps, never the exact contact points or
   // intermediate bends recorded for the simulation.
   if(P->GuideLines){
      for(int i=0;i<25;i+=5){
         auto Start=XY(P->Marks[i]),End=XY(P->Marks[i+5]);
         for(int j=1;j<9;j++){
           auto L=FMath::Lerp(Start,End,(j-.26)/9.),R=FMath::Lerp(Start,End,(j+.26)/9.);
           Line(L.X,L.Y,R.X,R.Y,FLinearColor(.91,.62,.28,.28),13);
         }
      }
   }
   if(P->TraceVisible){
      for(int j=1;j<P->Notebook.Num();j++){
         V3 Pt=P->Notebook[j];if(Pt.Z<0)continue;
         auto L=XY(P->Notebook[j-1]),R=XY(Pt);
         Line(L.X,L.Y,R.X,R.Y,Pt.Z>.5?FLinearColor(.95,.88,.41):FLinearColor(.06,.88,.93),2.35);
      }
   }
   if(!P->DroppedMarker.IsNearlyZero()){
      auto XMark=XY(P->DroppedMarker);
      Box(XMark.X-8,XMark.Y-8,16,16,Ink);
      Line(XMark.X-5,XMark.Y-5,XMark.X+5,XMark.Y+5,Orange,2.8);
      Line(XMark.X-5,XMark.Y+5,XMark.X+5,XMark.Y-5,Orange,2.8);
   }
   if(P->CrownSpent){
      auto K=XY(P->SlabOrigin);Box(K.X-9,K.Y-8,18,17,Ink);Txt(TEXT("!"),K.X-3,K.Y-9,16,Orange);
   }
   for(int i=0;i<26;i++){
     auto Q=XY(P->Marks[i]);bool Camp=i%5==0;
     if(!Camp&&!P->Crossed.Contains(FString::Printf(TEXT("visit-%d"),i)))continue;
     int r=Camp?6:2;Box(Q.X-r-1,Q.Y-r-1,r*2+2,r*2+2,Ink);Box(Q.X-r,Q.Y-r,r*2,r*2,Camp?Orange:White);
     if(Camp){
       float a=FMath::Clamp(float(Q.X-49),U,U+659),b=Q.Y+(Q.Y<V+60||i==25||i==5?14:-35);
       Box(a,b,117,22,Ink);Txt(P->Names[i],a+6,b+2,14,White);
     }
   }
   auto Pos=XY(P->Feet);
   V3 D=Forward(P->Look)*23;
   for(int i:{3,4,8,12,18,23}){
      if(!P->Crossed.Contains(FString::Printf(TEXT("visit-%d"),i)))continue;
      V3 Danger=i==3?V3(87600,85000,0):P->Marks[i];
      auto M=XY(Danger);Txt(TEXT("!"),M.X+6,M.Y-16,19,Orange);
   }
   if(!P->BagOn){auto Q=XY(P->BagPos);Box(Q.X-6,Q.Y-6,12,12,FLinearColor(1,.14,.12));}
   Line(Pos.X,Pos.Y,Pos.X+D.X,Pos.Y+D.Y,Ink,6);Line(Pos.X,Pos.Y,Pos.X+D.X,Pos.Y+D.Y,Sky,3);
   Box(Pos.X-7,Pos.Y-7,14,14,Ink);Box(Pos.X-4,Pos.Y-4,8,8,Sky);
   Txt(TEXT("NORD    >      /      100 m Höhenlinien"),A+540,B+48,16,Frost);
   Txt(P->GuideLines?TEXT("Tab   Korridore aus     /     P   Eigene Spur     /     E   Ort merken oder löschen     /     Rot   Gepäck"):TEXT("Tab   Grobe Richtung     /     P   Eigene Spur     /     E   Ort merken oder löschen     /     Rot   Gepäck"),U,B+483,16,Frost);
   if(P->TraceVisible)Txt(FString::Printf(TEXT("Aufgezeichnet    %.2f km     /     Türkis   Aufstieg     /     Gelb   Rückweg"),P->SurveyDistance*.001),U,B+510,17,Sky);
   else if(P->Atlas.Num()==24)Txt(P->Atlas[P->LocalPage()].Question,U,B+510,17,Sky);
   return;
  }
  if(P->Veyra&&P->Panel==2){
    Title(TEXT("Expeditionsrucksack"));
    const bool Camp=P->Near<5&&P->NearDist<540&&(P->BagOn||P->NearBag());
    Txt(Camp?FString::Printf(TEXT("DEPOT    /    %s"),*P->Names[P->Near]):TEXT("UNTERWEGS"),A+545,B+47,16,Sky);
    const TCHAR* Labels[]={TEXT("Eisschrauben"),TEXT("Felshaken"),TEXT("Proviant"),TEXT("Verbände"),TEXT("Sauerstoff"),TEXT("Fernglas")};
    const TCHAR* Notes[]={TEXT("K an der Eiswand   ·   8 Drehungen"),TEXT("K am Fels   ·   5 Drehungen"),TEXT("V   Kraft zurückgewinnen"),TEXT("K im Stand   ·   Verletzung versorgen"),TEXT("O   Atemreserve öffnen"),TEXT("N halten   ·   Gelände prüfen")};
    Txt(TEXT("AUSRÜSTUNG"),A+52,B+113,14,Frost);
    Txt(TEXT("DABEI"),A+310,B+113,14,Frost);
    Txt(TEXT("DEPOT"),A+410,B+113,14,Frost);
    for(int i=0;i<6;i++){
       float H0=B+143+i*45;bool Sel=P->Pick==i;
       if(Sel){Box(A+40,H0,461,39,Dim);Box(A+40,H0,4,39,Orange);}
       Txt(Labels[i],A+55,H0+8,19,Sel?White:Frost);
       Txt(FString::FromInt(P->StockCount(i)),A+322,H0+8,20,P->StockCount(i)?Sky:Orange);
       Txt(Camp?FString::FromInt(P->Depot[P->Near*6+i]):TEXT("–"),A+425,H0+8,20,Frost);
    }
    Box(A+523,B+110,1,300,Dim);
    Txt(TEXT("AM KÖRPER"),A+554,B+113,14,Frost);
    Txt(P->BagOn?TEXT("Rucksack angelegt"):P->NearBag()?TEXT("U   Rucksack schultern"):TEXT("Rucksack abgelegt"),A+554,B+150,19,White);
    Txt(FString::Printf(TEXT("%d   Lastpunkte"),P->Weight()),A+554,B+187,21,Orange);
    Box(A+554,B+222,240,5,Dim);Box(A+554,B+222,240*Sat(P->Weight()/24.),5,Orange);
    Txt(TEXT("2 Eisgeräte    /    Seil   ∞"),A+554,B+250,17,White);
    Txt(FString::Printf(TEXT("Wasser   %.0f %%     O₂   %.0f %%"),P->Drink,P->Bottles?P->Oxygen:0.f),A+554,B+281,17,White);
    Txt(FString::Printf(TEXT("%d Anker in der Wand"),P->Pins.Num()),A+554,B+312,17,Frost);
    Txt(P->BreakMask==3?TEXT("Beide Füße verletzt"):P->BreakMask==1?TEXT("Linker Fuß gebrochen"):P->BreakMask==2?TEXT("Rechter Fuß gebrochen"):P->ArmPain>0?TEXT("Arm verletzt"):P->KneePain>0?TEXT("Knie verletzt"):TEXT("Keine Verletzung"),A+554,B+353,17,P->ArmPain+P->KneePain>0?Orange:Sky);
    Box(A+41,B+427,775,1,Dim);
    Txt(Notes[P->Pick],A+43,B+442,17,Sky);
    Txt(P->StoreNote,A+435,B+442,14,Orange);
    Txt(Camp?TEXT("W / S   wählen       D   einpacken       A   zurücklegen       I   schließen"):TEXT("Umpacken am Lager      ·      Y   Sack abstellen      ·      I   schließen"),A+43,B+490,18,White);
    return;
  }
    if(P->Veyra&&P->Panel==4){
    Title(TEXT("Veyra    /    Bedienung"));
    Row(TEXT("WASD   gehen    Shift   laufen    + Strg   Sprint    C   vorsichtig    Q   Schulter"),0);
    Row(TEXT("Leertaste    springen oder aussteigen      F    Zelt oder Kletterstellung"),1);
    Row(TEXT("1 / 2    Geräte ziehen     Maustasten    kurzer Schlag oder halten und lösen"),2);
    Row(TEXT("W / S    klettern     A / D    queren     Alt + Klick    Fuß     Q halten   Rundblick"),3);
    Row(TEXT("K    Anker     Mausrad ↑    setzen     F    einhängen     G    bergen     X    lösen"),4);
    Row(TEXT("R    Nina     T    warten     Rücktaste   loslassen     S + Leertaste   abstoßen"),5);
    Row(TEXT("I    Rucksack     A / D    umpacken     Y    absetzen oder öffnen     U    aufsetzen"),6);
    Row(TEXT("E    Flasche nehmen oder übergeben     J    trinken     X    abstellen"),7);
    Row(TEXT("M    Karte     B    Wetter     L    Lampe     V    essen     F10    HUD"),8);
    Row(TEXT("F5    im Stand sichern     F6    laden     Z    im Zelt ruhen"),9);
    Row(TEXT("F9   Foto    ·   T   Licht    Rad   Zoom    Enter   Bild     P   Pause    Pos1   Menü"),10);
    Row(TEXT("Fiktives Gelände. Keine Anleitung für reale Touren."),11);
    return;
  }
  if(P->Panel==1){
   Title(P->Long?TEXT("Abruzzengrat    /    Übersicht"):TEXT("Gletscher    /    Übungsgebiet"));
   int N=P->Long?FMath::Clamp(P->Near+(P->Feet.X>=P->Stops[P->Near].X?1:0),1,5):1;
   V3 Low=P->Stops[N-1],Hi=P->Stops[N];float Span=Hi.X-Low.X;
   auto MX=[&](V3 Q){return A+78+690*Sat((Q.X-Low.X)/Span);};
   double Width=P->Long?FMath::Clamp(Span*.16,24300.,49300.):P->Seam?4400.:9500.;
   auto MY=[&](V3 Q){return B+302+165*FMath::Clamp(Q.Y/Width,-1.,1.);};
   P->BakeMap(N,Width);
   DrawTexture(P->Sheet,(A+78)*S,(B+137)*S,690*S,330*S,0,0,1,1);
   auto Flag=[&](V3 Pt,FString Name,FLinearColor Col){
      float U=MX(Pt),V=MY(Pt);
      Box(U-5,V-5,10,10,Col);Line(U,V-5,U,V-28,Col,2);
      Box(U-35,V-54,70,26,Ink);Txt(Name,U-24,V-50,15,Col);
   };
   Flag(Low,N==1?TEXT("Basis"):FString::Printf(TEXT("C%d"),N-1),White);
   Flag(Hi,P->Long?(N==5?TEXT("K2"):FString::Printf(TEXT("C%d"),N)):TEXT("Zelt"),Orange);
   float U=MX(P->Feet),V=MY(P->Feet);
   V3 D=V3(Forward(P->Look).X*690/Span,Forward(P->Look).Y*165/Width,0).GetSafeNormal();
   Line(U,V,U+D.X*25,V+D.Y*25,Ink,6);Line(U,V,U+D.X*25,V+D.Y*25,Sky,3);
   Box(U-7,V-7,14,14,Ink);Box(U-4,V-4,8,8,Sky);
   Txt(FString::Printf(TEXT("Etappe %d      /      Höhenlinien alle %d m      /      Querachse vergrößert"),N,P->Long?40:3),A+78,B+103,16,Frost);
   Txt(FString::Printf(TEXT("Dein Standort   /   %.0f m zum oberen Lager"),DistanceXY(P->Feet,Hi)/100),A+78,B+488,16,Sky);
   Txt(TEXT("Bergwärts    >"),A+658,B+488,16,White);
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
   if(P->Long){
     Row(TEXT("Windvorschau     jetzt                                     + 5 min"),7);
     for(int I=0;I<60;I++){
       float Q=Sat((P->WindAt(P->Clock+I*5)-.48)*1.7);
       Box(A+44+I*8,B+447-Q*47,6,5+Q*47,Q>.73?Orange:Sky);
     }
   }
   Row(P->Story.Left(69),10);
  }else if(P->Panel==4){
   Title(TEXT("Feldbuch    /    Bedienung"));
   Row(TEXT("WASD   gehen     Shift   sprinten     Maus   schauen     Q   Schulter"),0);
   Row(TEXT("F   Zelt oder Wand     Strg   Nahsicht     L   Lampe     C   Brille"),1);
   Row(TEXT("F8   Blaue Naht     Tab an der Wand   Schraube     F halten, dann F     X   bergen"),2);
   Row(TEXT("Links und rechts klicken, dann W belasten. Abwechselnd neu greifen."),3);
   Row(TEXT("A / D   seitlich     S   hinab     Alt + Klick   Fuß     Leertaste   Ausstieg"),4);
   Row(TEXT("R   Seilschaft     T   Nina wartet     G   stabilisieren oder helfen"),5);
   Row(TEXT("K   G94 verwenden      N halten   Fernglas G93      G halten   freikämpfen"),6);
   Row(TEXT("E   im Zelt sichern     F6   laden     Z   im Hochlager schlafen"),7);
   Row(TEXT("F2   Übung / Expedition neu     F7   Lager IV     P   Pause"),8);
   Row(TEXT("B  Wetter    V  essen    M  Karte    I  Inventar    J  trinken    O  Sauerstoff"),9);
   Row(TEXT("F10   HUD aus / ein     Pos1 im Pausenmenü   Hauptmenü"),10);
   Row(TEXT("Spielsimulation. Keine Anleitung für eine reale Besteigung."),11);
  }else{
   Title(TEXT("Expeditionspause"));Row(TEXT("P    Fortsetzen"),1);Row(TEXT("R    Zurück zum Lager"),3);if(P->GetNetMode()==NM_Standalone)Row(TEXT("Pos1   Hauptmenü     /     ungesicherter Fortschritt geht verloren"),5);Row(TEXT("Enter   Spiel schließen"),7);
  }
 }
}
