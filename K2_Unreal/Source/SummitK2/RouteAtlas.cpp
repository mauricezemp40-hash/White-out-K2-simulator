#include "Surface.h"
#include "Engine/Texture2D.h"
#include "ImageUtils.h"
#include "Serialization/JsonReader.h"
#include "Serialization/JsonSerializer.h"

namespace {
 FString BookFile(){return FPaths::ProjectDir()/TEXT("SourceData/Atlas");}
 FString Stamp(int Index){return FString::Printf(TEXT("atlas-%03d"),Index);}
}
void ASpurWalker::ReadAtlas(){
 if(Atlas.Num()==24)return;
 Atlas.Reset();
 FString Data;TSharedPtr<FJsonObject> Root;
 if(!FFileHelper::LoadFileToString(Data,*(BookFile()/TEXT("Book.json")))||
    !FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Data),Root)||!Root.IsValid())return;
 int Number=0;
 for(const auto& Value:Root->GetArrayField(TEXT("pages"))){
    const auto& RecordPage=Value->AsObject();
    FRoutePage Leaf;
    Leaf.Name=RecordPage->GetStringField(TEXT("name"));
    Leaf.Caption=RecordPage->GetStringField(TEXT("d"));
    Leaf.Path=RecordPage->GetStringField(TEXT("img"));
    if(!Leaf.Path.StartsWith(TEXT("Bilder/"))||Leaf.Path.Contains(TEXT(".."))||!Leaf.Path.EndsWith(TEXT(".png")))return;
    if(Atlas.Num()<20){
       Leaf.Level=RecordPage->GetStringField(TEXT("alt"))+TEXT(" m");
       Leaf.Question=RecordPage->GetStringField(TEXT("q"));
       for(const auto& Idea:RecordPage->GetArrayField(TEXT("ideas"))){
          const auto& A=Idea->AsArray();
          if(A.Num()!=4)return;
          Leaf.Notes.Add({A[0]->AsString(),A[1]->AsString(),A[2]->AsString(),A[3]->AsString()});
          Number++;
       }
       if(Leaf.Notes.Num()!=10)return;
    }else{
       Leaf.Level=TEXT("Ausrüstung");
       Leaf.Question=RecordPage->GetStringField(TEXT("usage"));
    }
    Atlas.Add(MoveTemp(Leaf));
 }
 UE_LOG(LogTemp,Display,TEXT("VEYRA atlas pages=%d objectives=%d"),Atlas.Num(),Number);
}
int ASpurWalker::LocalPage()const{
 constexpr int Indices[]={1,1,2,3,4,4,5,6,7,8,9,10,10,11,12,12,13,14,14,15,16,17,17,18,18,19,2,4,6,7,10,11,14,14,16,17};
 return Indices[FMath::Clamp(LocalMark,0,35)];
}
void ASpurWalker::PageAt(int Leaf){
 if(Atlas.Num()!=24)return;
 BookPage=(Leaf+24)%24;BookRow=0;
 if(BookPage<20){
    for(int i=0;i<10;++i)if(!Completed[BookPage*10+i]){BookRow=i;break;}
 }
 if(BookPage==PhotoPage&&PlateImage)return;
 TArray<uint8> Raw;
 PlateImage=nullptr;
 if(FFileHelper::LoadFileToArray(Raw,*(BookFile()/Atlas[BookPage].Path))){
    PlateImage=FImageUtils::ImportBufferAsTexture2D(Raw);
    PhotoPage=BookPage;
 }
}
void ASpurWalker::RestoreNotes(){
 Completed.Init(false,200);NotedCount=0;Pinned=-1;BasinFix=V3::ZeroVector;
 for(int i=0;i<200;i++)if(Crossed.Contains(Stamp(i))){Completed[i]=true;NotedCount++;}
 for(const FString& Key:Crossed){
    if(Key.StartsWith(TEXT("pin-")))Pinned=FMath::Clamp(FCString::Atoi(*Key.Mid(4)),-1,199);
 }
 // Fix points use runtime world positions. Ask for another reading on reload.
 Crossed.Remove(TEXT("basin-fix"));
}
void ASpurWalker::PinNote(int Index){
 if(Pinned>=0)Crossed.Remove(FString::Printf(TEXT("pin-%d"),Pinned));
 Pinned=Index;
 if(Pinned>=0)Crossed.Add(FString::Printf(TEXT("pin-%d"),Pinned));
}
bool ASpurWalker::Meets(int Id)const{
 auto At=[&](int i,double Metres){return DistanceXY(Feet,Marks[i])<Metres*100;};
 auto In=[&](int a,int b){return LocalMark>=a&&LocalMark<=b;};
 auto Faces=[&](float Az,float Limit){return FMath::Abs(FMath::FindDeltaAngleDegrees(Az,Look))<Limit;};
 auto Seen=[&](const TCHAR* Note){return Crossed.Contains(Note);};
 auto Visited=[&](int i){return Crossed.Contains(FString::Printf(TEXT("visit-%d"),i));};
 bool Both=Axes[0]&&Axes[1],LeftHand=Hands[0].Held,RightHand=Hands[1].Held,TwoFeet=Shoes[0].Held&&Shoes[1].Held;
 bool StoneGrip=(LeftHand&&Hands[0].Crust==3)||(RightHand&&Hands[1].Crust==3);
 switch(Id){
 case 0:return At(0,45)&&Panel==1&&!GuideLines;
 case 1:return At(0,55)&&Scope&&Faces(-21,16)&&Pitch>6;
 case 2:return Portrait&&Feet.Z<30000&&Storm<.22&&Faces(11,32);
 case 3:return At(0,85)&&Panel==3;
 case 4:return Visited(1)&&At(0,30)&&!DidTurn;
 case 5:return Seen(TEXT("storm-chart"))&&Panel==3&&Storm<.2;
 case 6:return Portrait&&Lens<43&&OrbitPitch>4;
 case 7:return At(5,47)&&Rime>.24;
 case 8:return DidTurn&&At(10,72)&&Panel==1;
 case 9:return LocalMark>=26&&!GuideLines&&At(LocalMark,45);
 case 10:return At(0,100)&&Hour>=4&&Hour<7&&BagOn&&Speed>25;
 case 11:return At(1,4)&&Jumping&&Feet.Z>4018;
 case 12:return At(0,45)&&Careful&&Feet.Y< -520&&Feet.X>910&&Pitch<0;
 case 13:return At(0,120)&&Linked&&StepCount>=8&&Speed>0;
 case 14:return At(0,40)&&BagPos.X< -364&&!BagOn;
 case 15:return At(0,56)&&Bottle==3;
 case 16:return At(0,52)&&Feet.X>3240&&Feet.Y<200&&Speed>20;
 case 17:return At(0,34)&&Seen(TEXT("food-at-lake"));
 case 18:return At(0,70)&&Axes[0]&&!Axes[1];
 case 19:return At(0,38)&&Portrait&&Hour>=17&&Hour<=19;
 case 20:return At(2,36)&&Feet.Y>52200&&Feet.X<47100;
 case 21:return At(2,9)&&Jumping&&Bottle==0&&BagOn;
 case 22:return At(2,30)&&Feet.Y<50650&&Careful&&Pitch< -14;
 case 23:return At(2,5)&&Linked&&Speed>26;
 case 24:return At(2,14)&&Speed<2&&FlowPulse()>.76;
 case 25:return At(26,32);
 case 26:return At(2,9)&&Bottle==2&&DistanceXY(BottlePos,Marks[2])<400;
 case 27:return At(2,22)&&Slick(Feet)&&Hour<11&&Speed>5&&Careful;
 case 28:return In(2,3)&&OnWall();
 case 29:return At(2,23)&&WetBoot>0&&DistanceXY(Feet,Marks[2])>690;
 case 30:return DistanceXY(Feet,V3(87600,85000,0))<1120&&Pitch< -38;
 case 31:return RailSide()>380&&At(3,59)&&OnRail();
 case 32:return At(3,30)&&Visitors&&Faces(-130,51)&&Speed>20;
 case 33:return OnRail()&&Careful&&Speed>2;
 case 34:return OnRail()&&Speed<5&&Gust>0;
 case 35:return At(3,43)&&Feet.Z<23600&&Fragile;
 case 36:return At(3,45)&&Fragile;
 case 37:return OnRail()&&RailSide()< -271&&Seen(TEXT("rail-end"));
 case 38:return At(3,50)&&!BagOn&&NearBag();
 case 39:return At(3,27)&&Portrait&&OrbitPitch>4;
 case 40:return At(4,65)&&Feet.Y<124100&&Scope;
 case 41:return At(4,33)&&Feet.X>110370&&!Running&&Speed>10;
 case 42:return At(4,42)&&Brace>0;
 case 43:return At(4,58)&&Feet.Y<124800&&Faces(-116,35);
 case 44:return At(4,23)&&!BagOn;
 case 45:return At(4,44)&&Light&&Pitch< -51;
 case 46:return At(4,92)&&DidTurn&&Speed>11;
 case 47:return At(27,55);
 case 48:return At(4,21)&&Careful&&Pitch< -27;
 case 49:return At(5,78)&&Both;
 case 50:return At(6,45)&&RockMoving&&Speed<3;
 case 51:return At(6,45)&&RockMoving&&RollSpeed.Z>30&&RockSpin>3;
 case 52:return At(6,68)&&Scope&&Pitch>12;
 case 53:return At(6,43)&&SprintV&&Speed>370;
 case 54:return At(6,65)&&!RockMoving&&RockSpin>4&&DistanceXY(Stone,Feet)<270;
 case 55:return At(6,169)&&OnWall()&&StoneGrip;
 case 56:return At(6,38)&&Hour>=11&&Hour<14;
 case 57:return At(6,90)&&Feet.Z>85430&&FMath::Abs(Wish.Y)>.4;
 case 58:return At(6,24)&&RockMoving&&BagOn&&FMath::Abs(Wish.Y)>.5;
 case 59:return At(6,70)&&Portrait&&RockSpin>0;
 case 60:return At(7,120)&&Scope&&Faces(-61,41);
 case 61:return At(7,124)&&Feet.Y<86600&&Feet.Z>94400;
 case 62:return At(7,84)&&Jumping&&Feet.Z>93800;
 case 63:return At(7,46)&&Visitors&&Scope;
 case 64:return At(7,154)&&Powder>9&&Careful;
 case 65:return At(28,47);
 case 66:return At(7,110)&&Both&&Speed>92;
 case 67:return At(7,177)&&Feet.Z>95000;
 case 68:return At(7,92)&&!BagOn&&DistanceXY(Feet,BagPos)>415;
 case 69:return At(8,155)&&DistanceXY(Feet,Marks[8])>3970&&Faces(0,38)&&Pitch>4;
 case 70:return At(8,145)&&Feet.Z>=117450&&Feet.X>=231600&&Visited(8);
 case 71:return At(8,143)&&Feet.Y<40100&&LastClip()>=0&&Pins[LastClip()].Rock;
 case 72:return At(8,51)&&OnWall()&&Feet.Z>113000&&FMath::Abs(Feet.Y-42000)<610;
 case 73:return At(8,136)&&Feet.Y>46100&&OnWall()&&Feet.Z>109600;
 case 74:return OnWall()&&Feet.X>223700&&Feet.X<239500&&FMath::Abs(Feet.Y-42000)>14500;
 case 75:return At(8,147)&&OnWall()&&ShardAge<.35&&IceType(ChipSpot)==1;
 case 76:return At(8,141)&&OnWall()&&TwoFeet&&FMath::Abs(Wish.Y)>.4;
 case 77:return At(8,151)&&Phase==EPhase::Hang&&HasRope();
 case 78:return At(8,158)&&Seen(TEXT("wall-kick"));
 case 79:return At(8,147)&&Inspect()&&Feet.Z>113400;
 case 80:return At(9,28)&&Careful&&FMath::Abs(Wish.Y)>.24;
 case 81:return At(9,63)&&Pitch>32&&Speed>11;
 case 82:return At(9,196)&&OnWall()&&StoneGrip;
 case 83:return At(9,25)&&Visitors&&Speed>76;
 case 84:return At(9,63)&&Gust>0&&Brace>0;
 case 85:return At(9,128)&&Feet.Z<125000;
 case 86:return At(9,71)&&Feet.X>249420&&Hour<10&&Speed>32;
 case 87:return At(9,89)&&Scope&&Faces(-42,26);
 case 88:return At(9,135)&&Linked&&Belaying;
 case 89:return At(9,80)&&Panel==1&&Storm>.4;
 case 90:return At(10,25)&&Light&&(Hour>18||Hour<6);
 case 91:return At(10,29)&&Wind>31&&Speed<10;
 case 92:return At(10,15)&&Inside&&Rime>.14;
 case 93:return At(10,35)&&Portrait&&(Hour>18.5||Hour<5.8);
 case 94:return At(10,17)&&Hour>=16&&Hour<=23;
 case 95:return At(10,6)&&Panel==2&&Seen(TEXT("supply-one"));
 case 96:return At(10,36)&&Hour>16&&Hour<19&&Faces(-89,28);
 case 97:return At(10,23)&&Feet.Y> -14320;
 case 98:return At(10,10)&&Inside&&Heat>95;
 case 99:return At(10,28)&&Scope&&Faces(177,26);
 case 100:return At(11,29)&&Speed<1&&Clock>8;
 case 101:return At(11,109)&&OnWall()&&FMath::Abs(Wish.Y)>.32&&LeftHand&&RightHand;
 case 102:return At(11,130)&&OnWall()&&LeftHand&&!RightHand;
 case 103:return At(11,55)&&Light&&Feet.Y<5300;
 case 104:return At(11,109)&&ShardAge<.28&&OnWall();
 case 105:return In(11,12)&&OnWall()&&Feet.Z>154600;
 case 106:return At(30,46);
 case 107:return At(11,130)&&OnWall()&&RightHand&&!LeftHand;
 case 108:return At(12,149)&&HasRope()&&OnWall();
 case 109:return At(12,169)&&Inspect()&&OrbitPitch>13;
 case 110:return In(12,13)&&Storm>.61&&Scope;
 case 111:return At(13,78)&&Feet.X<324770&&Speed<1&&Careful;
 case 112:return At(13,142)&&OnWall()&&Feet.Z>182310;
 case 113:return At(13,84)&&Axes[1]&&Swing[1]>.03;
 case 114:return At(13,195)&&LastClip()>=0&&OnWall();
 case 115:return Visited(13)&&At(14,24)&&Slips==0;
 case 116:return At(13,90)&&Portrait&&Hour>16.5&&Hour<19;
 case 117:return At(31,42);
 case 118:return At(13,112)&&Storm>.4&&Panel==3;
 case 119:return At(13,154)&&OnWall()&&Wish.X<-.3&&TwoFeet;
 case 120:return At(14,46)&&Scope&&Pitch>12;
 case 121:return At(14,163)&&OnWall()&&LeftHand&&Blow[1]>0;
 case 122:return At(14,161)&&OnWall()&&Inspect()&&Rime>.13;
 case 123:return At(14,144)&&TwoFeet&&Shoes[1].Contact.Z>Shoes[0].Contact.Z+14;
 case 124:return At(14,53)&&KneePain>.01;
 case 125:return In(14,15)&&StoneGrip&&LastClip()>=0;
 case 126:return At(15,12)&&Panel==2&&IceRack>=3&&RockRack>=1;
 case 127:return At(15,40)&&Wind<21&&Speed<3;
 case 128:return At(15,31)&&Linked&&!PartnerWait&&Speed>14;
 case 129:return At(14,84)&&Hour>5.5&&Hour<7.5;
 case 130:return At(16,105)&&FMath::Abs(Feet.Y-149000)>4000&&Speed>24;
 case 131:return At(16,81)&&Powder>33;
 case 132:return TrainingV&&CrownAge>=0;
 case 133:return CrownAge>.32&&CrownAge<1.56&&Pitch< -5;
 case 134:return TrainingV&&CrownHit&&Phase==EPhase::Slide;
 case 135:return CrownAge>3.5&&Faces(150,63);
 case 136:return CrownSpent&&Health>0&&Entrapped<=0&&At(16,196);
 case 137:return CrownSpent&&Linked&&DistanceXY(Feet,SlabOrigin)<6300&&DistanceXY(Feet,SlabOrigin)>1990;
 case 138:return Scour(Feet)>.5&&Careful&&Speed>4;
 case 139:return CrownSpent&&DidTurn&&DistanceXY(Feet,SlabOrigin)<5400;
 case 140:return At(32,43);
 case 141:return At(17,49)&&BagOpen&&!BagOn&&Panel==2;
 case 142:return At(17,145)&&Powder>20;
 case 143:return Seen(TEXT("aid-17"));
 case 144:return CrownSpent&&Seen(TEXT("lost-sack"))&&NearBag();
 case 145:return At(33,48);
 case 146:return At(17,25)&&Visitors&&Storm>.5;
 case 147:return Visited(32)&&!Visited(18)&&At(19,34);
 case 148:return At(18,44)&&Light&&Pitch< -18;
 case 149:return At(18,59)&&Faces(142,23)&&Scope;
 case 150:return At(19,70)&&Storm>.72;
 case 151:return At(19,72)&&Panel==1&&Seen(TEXT("basin-fix"))&&DistanceXY(Feet,BasinFix)>710;
 case 152:return At(19,64)&&Storm>.51&&Linked&&PartnerWait;
 case 153:return At(19,172)&&Feet.Z<262900&&Light;
 case 154:return At(19,156)&&Powder>15&&Speed>6;
 case 155:return At(19,84)&&Glasses&&Storm>.43;
 case 156:return At(19,178)&&OnWall()&&FMath::Abs(Wish.Y)>.31;
 case 157:return In(19,20)&&Hour>=17.3&&Hour<18.8&&Speed<2;
 case 158:return At(19,60)&&Visitors&&Scope&&Storm>.3;
 case 159:return At(20,31)&&Pitch< -15&&Storm<.18;
 case 160:return At(20,43)&&Scope&&Faces(36,21);
 case 161:return At(20,36)&&Light&&Hour>17;
 case 162:return At(34,45);
 case 163:return At(20,73)&&Wind>30&&Careful&&Speed>6;
 case 164:return At(20,18)&&Storm>.58&&Rime>.21;
 case 165:return At(20,11)&&Rime>.26&&Panel==2;
 case 166:return At(20,21)&&Panel==3&&BagOn;
 case 167:return At(20,30)&&Portrait&&Faces(178,50);
 case 168:return At(20,95)&&Feet.Y<42700&&Speed>16;
 case 169:return At(20,32)&&Linked&&PartnerWait;
 case 170:return At(21,102)&&Feet.Y>59600&&Speed>12;
 case 171:return At(21,91)&&Normal(Feet).Z<.91&&Speed<4;
 case 172:return At(21,147)&&LastClip()>=0&&OnWall();
 case 173:return At(21,81)&&Pitch< -24&&Seen(TEXT("left-ridge"))&&Faces(127,39);
 case 174:return At(22,151)&&OnWall()&&LeftHand&&RightHand;
 case 175:return At(21,87)&&Rime>.35;
 case 176:return At(21,68)&&Visitors&&Scope;
 case 177:return At(22,123)&&ShardAge<.25&&OnWall();
 case 178:return At(22,44)&&Both&&Careful&&Speed>4;
 case 179:return At(35,49);
 case 180:return At(23,30)&&Speed>8&&Careful;
 case 181:return At(23,29)&&Hour>16.8&&Hour<18.5&&Speed<3;
 case 182:return At(23,98)&&Feet.Z<311900&&Careful;
 case 183:return At(23,25)&&Visitors&&Speed<2;
 case 184:return In(23,24)&&Phase==EPhase::Hang&&FMath::Abs(Wish.Y)>.2;
 case 185:return At(24,42)&&Heat>=50;
 case 186:return At(23,70)&&Portrait&&OrbitPitch>13;
 case 187:return At(23,154)&&OnWall()&&HasRope()&&Shoes[1].Held&&FMath::Abs(Wish.Y)>.27;
 case 188:return At(24,43)&&Scope&&Faces(38,30);
 case 189:return At(24,52)&&Linked&&Visitors&&Speed>92;
 case 190:return At(25,107)&&Feet.Z<334600&&Panel==1;
 case 191:return At(25,15)&&Hour>16.7&&Hour<19&&Faces(83,40);
 case 192:return At(25,15)&&SummitBook&&Seen(TEXT("summit-shot"));
 case 193:return At(25,10)&&Panel==1&&SummitBook;
 case 194:return At(25,18)&&Storm>.58;
 case 195:return At(8,75)&&DidTurn&&Feet.Z>112300&&Feet.Z<113300;
 case 196:return DidTurn&&At(5,45)&&(KneePain>.1||ArmPain>.1);
 case 197:return At(2,18)&&DidTurn&&Visited(2);
 case 198:return At(0,48)&&DidTurn&&Light;
 case 199:return Phase==EPhase::Finish&&DidTurn&&(!Way.IsEmpty()||!Back.IsEmpty());
 default:return false;
 }
}
void ASpurWalker::LogBook(){
 if(!Veyra||Front||Atlas.Num()!=24||Completed.Num()!=200||Panel==6)return;
 if(!Panel&&!Portrait&&!Inside)RecordLine();
 if(Panel==3&&Storm>.42)Crossed.Add(TEXT("storm-chart"));
 if(Panel==2&&Near==1&&NearDist<550)Crossed.Add(TEXT("supply-one"));
 if(Panel==1&&LocalMark==19&&!Crossed.Contains(TEXT("basin-fix"))){
    BasinFix=Feet;Crossed.Add(TEXT("basin-fix"));
 }
 if(LocalMark==21&&Pitch< -24&&FMath::Abs(FMath::FindDeltaAngleDegrees(Look,-53.f))<39)Crossed.Add(TEXT("left-ridge"));
 if(OnRail()&&RailSide()>341)Crossed.Add(TEXT("rail-end"));
 if(LastRegion!=LocalMark||DistanceXY(Feet,Marks[LocalMark])<1600){
    LastRegion=LocalMark;
    if(DistanceXY(Feet,Marks[LocalMark])<3300)Crossed.Add(FString::Printf(TEXT("visit-%d"),LocalMark));
 }
 // Stamp only when a real state, input or crossing satisfies the field note.
 for(int Id=0;Id<200;++Id){
    if(Completed[Id]||!Meets(Id))continue;
    Completed[Id]=true;NotedCount++;Crossed.Add(Stamp(Id));
    if(Pinned==Id){
       PinNote(-1);
       Say(FString::Printf(TEXT("Im Tourbuch    /    %s"),*Atlas[Id/10].Notes[Id%10].Name),3.5);
       Sound(30,.28);
    }
 }
}

// Practice has its own slot. The normal expedition never teleports.
V3 ASpurWalker::ChapterEntry(int Leaf,float& Bearing)const{
 static const int Site[]={0,0,2,3,4,6,7,8,9,10,11,13,14,16,17,19,20,21,23,25};
 int m=Site[FMath::Clamp(Leaf,0,19)];
 V3 P=Marks[m];
 Bearing=m==25?-162.f:(Marks[m+1]-P).Rotation().Yaw;
 switch(Leaf){
   case 0:P+=V3(-910,-294,0);Bearing=-19;break;
   case 1:Bearing=-23;break;
   case 2:P+=V3(-750,229,0);Bearing=12;break;
   case 3:P+=V3(2055,-995,0);Bearing=90;break;
   case 6:P+=V3(-1610,1930,0);Bearing=-17;break;
   case 7:P=V3(228870,42000,0);Bearing=0;break;
   case 10:Bearing=54;break;
   case 13:Bearing=117;break;
   case 16:Bearing=-71;break;
 }
 return Land(P);
}

void ASpurWalker::StartChapter(int Leaf){
 if(!Veyra||!GatePractice||Leaf<0||Leaf>=20||GetNetMode()!=NM_Standalone)return;
 Notebook.Reset();SurveyDistance=0;TraceVisible=false;StartTrace=true;DroppedMarker=V3::ZeroVector;
 int Carry=Pinned;
 if(Carry>=0&&Carry/10!=Leaf)PinNote(-1);
 Panel=0;AtlasBase=Leaf;Wish=V3::ZeroVector;
 Jumping=FirstPerson=BagOpen=Observe=Careful=Running=SprintV=Down=false;
 Rappel=Linked=Belaying=Drill=UsingF=false;
 BagOn=true;BagBlend=Speed=Bore=Swing[0]=Swing[1]=Blow[0]=Blow[1]=0;
 LastJump=JumpBuffer=Grace=OrbitBlend=SpindriftTimer=0;Debris=FVeyraScree();for(float& T:GravelAge)T=1;
 if(Leaf==6){IcefallReset();Crossed.Remove(TEXT("tower-hit"));}
 if(CrownSpent&&Leaf==13){
    CrownSpent=false;Crossed.Remove(TEXT("slab-settled"));RebuildCrown();
 }
 DidTurn=false;SummitBook=false;Toast=0;
 Respawn();IceRack=6;RockRack=4;Dressings=2;Bottles=1;
 Axes[0]=Axes[1]=false;Retreat[0]=Retreat[1]=0;
 Drink=Oxygen=100;Breathing=false;Clock=0;LastLight=-1;
 Hour=Leaf==18?17.55f:Leaf==19?9.41f:8.42f;
 Weather=Leaf==15?2:0;Pitch=Leaf==3?-14:Leaf==19?-12:Leaf==7?8:10;
 Tracks.Reset();Prints->ClearAllMeshSections();Survey();Dress();
 Say(FString::Printf(TEXT("Übung    /    %s     ·     F4    anderen Abschnitt wählen"),*Atlas[Leaf].Name),4);
}


void ASpurWalker::RecordLine(){
 if(Phase!=EPhase::Walk&&!OnWall()&&Phase!=EPhase::Finish)return;
 float Segment=Notebook.Num()?DistanceXY(Feet,Notebook.Last()):0;
 if(Segment>13500)StartTrace=true;
 if(!StartTrace&&Segment<1420&&Phase!=EPhase::Finish)return;
 if(!StartTrace&&Segment<1)return;
 if(Notebook.Num()>=2048){
    // Keep the oldest part of a long tour at half resolution. Teleports
    // and respawns remain disconnected even if their sample gets dropped.
    bool Lift=false;
    int w=0;
    for(int r=0;r<Notebook.Num();r++){
       if(Notebook[r].Z<0)Lift=true;
       if(r<1024&&r%2==0)continue;
       V3 V=Notebook[r];
       if(Lift)V.Z=-1;
       Notebook[w++]=V;Lift=false;
    }
    Notebook.SetNum(w);
 }
 if(!StartTrace)SurveyDistance+=Segment*.01f;
 Notebook.Emplace(Feet.X,Feet.Y,StartTrace?-1.:DidTurn?1.:0.);
 StartTrace=false;
}
void ASpurWalker::FieldMarker(){
 if(!DroppedMarker.IsNearlyZero()&&DistanceXY(DroppedMarker,Feet)<600)DroppedMarker=V3::ZeroVector;
 else DroppedMarker=V3(Feet.X,Feet.Y,1);
 Sound(6,.34);
}
