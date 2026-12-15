#include "Surface.h"
#include "HAL/PlatformMisc.h"
#include "Sound/SoundWave.h"
void ASpurWalker::VeyraTests(){
 auto Check=[](bool b,const TCHAR* Label){UE_LOG(LogTemp,Display,TEXT("VEYRA %s %s"),Label,b?TEXT("PASS"):TEXT("FAIL"));};
 auto Run=[&](int n){for(int i=0;i<n;i++)Step(1.f/90);};
 Check(Veyra&&Marks.Num()==36&&Stops.Num()==6&&Feet.IsNearlyZero(.1)&&!FirstPerson,TEXT("lake-entry"));
 bool dry=true;
 for(int n=1;n<=3;n++)for(int x=-205;x<=205;x+=10)for(int y=-144;y<=144;y+=12)
   if(Z(LakeTent(n)+V3(x,y,0))<=-57)dry=false;
 Check(dry,TEXT("dry-tents"));
 int valid=0;
 for(V3 P:Marks)if(FMath::Abs(P.Z-Z(P))<10.1)valid++;
 Check(valid==36,TEXT("coordinates"));
 JumpRequest();Run(25);
 UE_LOG(LogTemp,Display,TEXT("VEYRA jump apex %.2f cm"),Feet.Z);
 Check(Jumping&&Feet.Z>36&&Feet.Z<39,TEXT("jump"));
 double Apex=Feet.Z;JumpRequest();Run(7);Check(Feet.Z<Apex,TEXT("no-double-jump"));
 Run(40);Check(Phase==EPhase::Walk&&Slips==0,TEXT("land"));
 ToolAction(0);ToolAction(1);Strike(0,.3);Check(Axes[0]&&Axes[1]&&!OnWall(),TEXT("draw-in-field"));
 ToolAction(0);ToolAction(1);
 PackAction(0);PackAction(2);PackAction(3);
 V3 Spot=BottlePos;Save(false);BagPos=Up(50);Bottle=0;BagOpen=false;Save(true);
 Check(NearBag()&&BagOpen&&Bottle==2&&BottlePos.Equals(Spot,.1),TEXT("reload-open-bag"));
 PackAction(2);PackAction(0);PackAction(1);int Before=Weight();Link();PackAction(2);
 Check(Bottle==3&&Weight()==Before-2&&BagOn,TEXT("handoff-load"));
 PackAction(2);Link();PackAction(0);PackAction(0);PackAction(2);PackAction(0);PackAction(1);
 Check(BagOn&&Bottle==0&&!BagOpen,TEXT("repack"));
 Look=Heading=39;Wish=V3::ForwardVector;Running=SprintV=true;
 for(int i=0;i<20000&&Feet.X<23900;i++){
    Running=Feet.X<3600||Feet.X>22000;
    if(OnWall()){
       Wish=V3::ForwardVector;
       if(i%34==0||Phase==EPhase::Ready){Strike((i/34)%2,.1);Grip((i/34)%2,true);}
    }else if(Phase==EPhase::Walk&&Speed==0&&i>40&&Feet.X<20000){
       Interact();
    }else if(Feet.X<23466)Look=(Marks[1]-Feet).Rotation().Yaw;
    if(Phase==EPhase::Walk)Wish=V3::ForwardVector;
    if(Feet.X>23466&&Feet.X<23486&&Phase==EPhase::Walk){
       UE_LOG(LogTemp,Display,TEXT("VEYRA takeoff %.1f speed %.1f reserve %.1f"),Feet.X,Speed,Reserve);
       JumpRequest();
    }
    if(i%12==0)Survey();
    Step(1.f/90);
 }
 UE_LOG(LogTemp,Display,TEXT("VEYRA plate %s phase=%d"),*Feet.ToString(),int(Phase));
 Check(Feet.X>23850&&Slips==0&&Phase==EPhase::Walk,TEXT("walk-lake-jump-plate"));
 Wish=V3::ZeroVector;Running=false;Run(100);
 for(double Lane:{-310.,0.,320.}){
   Feet=Land(V3(228870,42000+Lane,0));Safe=Feet;Look=Heading=Pitch=0;Survey();
   Change(EPhase::Walk);Interact();Check(Phase==EPhase::Ready&&FirstPerson&&Axes[0]&&Axes[1],TEXT("stance"));
   for(auto& H:Hands)H=FGrip();
   for(auto& B:Shoes)B=FGrip();
   Axes[0]=Axes[1]=true;
   Strike(0,.1);Strike(1,.1);Run(23);
   Check(OnWall()&&Hands[0].Held&&Hands[1].Held,TEXT("bilateral"));
   Wish=V3::ForwardVector;
   for(int i=0;i<1700&&OnWall();i++){
     if(i%38==0){Strike((i/38)%2,.1);Grip((i/38)%2,true);}
     if(i==380){Wish=V3::ZeroVector;auto Last=Feet;Run(90);Check(Feet.Equals(Last,1)&&OnWall(),TEXT("pause"));Wish=V3::ForwardVector;}
     if(Feet.Z>=109286)Crest();
     Run(1);
   }
   Wish=V3::ZeroVector;Run(92);
   UE_LOG(LogTemp,Display,TEXT("VEYRA gate %.0f %s phase=%d"),Lane,*Feet.ToString(),int(Phase));
   Check(Feet.Z>109380&&Phase==EPhase::Walk,TEXT("gate-up"));
   Look=Heading=180;Interact();Down=true;Wish=-V3::ForwardVector;
   for(int j=0;j<1300&&OnWall();j++){
      if(j%31==0){Strike((j/31)%2,.1);Grip((j/31)%2,true);}
      Step(1.f/90);
   }
   Wish=V3::ZeroVector;Down=false;
   UE_LOG(LogTemp,Display,TEXT("VEYRA descent %.0f %s phase=%d"),Lane,*Feet.ToString(),int(Phase));
   Check(Phase==EPhase::Walk&&Feet.Z<108630,TEXT("gate-down"));
 }
 Feet=Land(V3(228870,42000,0));Look=Heading=Pitch=0;Survey();Speed=0;
 for(auto& Hand:Hands)Hand=FGrip();for(auto& Foot:Shoes)Foot=FGrip();
 Interact();Strike(0,.1);Strike(1,.1);Wish=V3::ForwardVector;
 for(int j=0;j<460&&Feet.Z<108801;j++){if(j%38==0){Strike((j/38)%2,.11);Grip((j/38)%2,true);}Run(1);}
 Wish=V3::ZeroVector;Run(25);
 Strike(1,.1);Run(23);
 Check(Feet.Z>108720&&Feet.Z<109030,TEXT("reach-bulge"));
 auto Start=Feet;Strike(0,.5);
 UE_LOG(LogTemp,Display,TEXT("VEYRA compare long at %s L%d R%d %s"),*Feet.ToString(),int(Hands[0].Held),int(Hands[1].Held),*Message);
 Check(!Hands[0].Held&&Hands[1].Held&&Feet.Equals(Start,.1),TEXT("bulge-blocks-long-swing"));
 Strike(0,.1);Check(Hands[0].Held&&Feet.Equals(Start,.1),TEXT("short-swing-holds"));
 Run(25);AnchorAction();float Initial=Bore;Run(38);
 Check(Drill&&Bore>0&&Bore==Initial,TEXT("no-passive-drill"));
 TurnPin(4);TurnPin(-1);Check(Bore>.36&&Bore<.39,TEXT("reverse-wheel"));
 TurnPin(5);Check(Pins.Num()==1&&LastClip()<0,TEXT("pin-needs-clip"));
 AnchorAction();Check(HasRope()&&!Linked&&LastClip()==0,TEXT("solo-clip"));
 Change(EPhase::Drop);Run(98);
 Check(Phase==EPhase::Hang&&Tension>0,TEXT("solo-catch"));
 Help();Run(410);Check(Phase==EPhase::Walk&&!FirstPerson,TEXT("recover-shoulder"));Help();
 GateStart();Wish=V3::ForwardVector;Running=SprintV=true;Run(140);
 Check(Feet.Z<108632&&Speed==0&&!OnWall(),TEXT("no-wall-sprint"));
 Wish=V3(.5,.82,0);Run(90);
 Check(Feet.Z<108632&&!OnWall(),TEXT("no-diagonal-bypass"));
 GateStart();Interact();Stroke[0]=.12;Blow[0]=.135;Run(6);
 Check(!Hands[0].Held&&FirstPerson,TEXT("swing-before-impact"));Run(19);
 Check(Hands[0].Held,TEXT("impact-contact"));Wish=V3::ForwardVector;auto BeforeStep=Feet;Run(68);
 Check(Feet.Equals(BeforeStep,1),TEXT("no-auto-boots"));
 Grip(0,true);Run(110);
 Check(V3::Dist(BeforeStep,Feet)>40&&V3::Dist(BeforeStep,Feet)<65,TEXT("single-step-limit"));
 Wish=V3::ZeroVector;SetTour(true,16);
 // Reach the first basalt step from the lake side and secure it.
 Look=Heading=39;Feet=Land(Marks[1]*.42-Forward(39)*350);Survey();Wish=V3::ForwardVector;
 Run(330);Wish=V3::ZeroVector;Interact();Strike(0,.1);Strike(1,.1);Grip(0,true);Run(22);
 AnchorAction();TurnPin(5);
 Check(Drill&&Pins.Num()==1&&IceType(Pins[0].Position)==3,TEXT("rock-anchor"));
 AnchorAction();Check(HasRope()&&LastClip()==0,TEXT("rock-clip"));
 SetTour(true,16);
 bool ReadyMedia=Audio.Num()>=114;
 for(int i=75;i<Audio.Num();i++)ReadyMedia&=Audio[i]!=nullptr;
 Check(ReadyMedia,TEXT("contact-clips"));
 SetTour(true,16);
 auto Slot1=Slot();
 SetTour(true,17);Save(false);Check(TrainingV&&Slot()!=Slot1&&Record()&&Feet.Equals(Land(Marks[14]),1),TEXT("training-independent"));
 SetTour(true,16);Save(true);Check(!TrainingV&&Feet.IsNearlyZero(.1)&&BagOpen&&Bottle==2,TEXT("return-lake-save"));
 Feet=Land(Marks[6]-V3(480,460,0));LooseStone();Run(525);Check(!RockMoving&&RockSpin>0,TEXT("stone-rest"));
 WhiteTests();
 // Directional acceptance test. Move the player with the same step kernel as input.
 // Report blocked segments individually instead of silently warping past them.
 auto Leg=[&](int a,int b,bool Reset){
   V3 A=Marks[a],B=Marks[b];bool Desc=b<a;
   if(Reset){Feet=Safe=Land(A);Speed=0;Health=Heat=Reserve=Breath=100;Change(EPhase::Walk);Survey();}
   TArray<V3> Via;
   if(a==29&&b==10)Via.Add(B+V3(-940,0,0));
   if((a==5||a==15)&&b==a-1)Via.Add(A+V3(-920,0,0));
   if((b==5||b==15)&&a==b-1)Via.Add(B+V3(-920,0,0));
   if(a==8||b==8){
     if(a==7)Via.Add(V3(225100,42000,0));
     if(a==9)Via.Add(V3(232000,42000,0));
     if(b==8)B.X+=Desc?-270:270;
     if(a==8)Via.Add(V3(Desc?225100:232000,42000,0));
   }
   if(a==1||b==1){
     if(b==1)B+=Forward(39)*(Desc?-260:260);
   }
   Via.Add(B);
   double Length=0;int steps=0,stale=0;
   for(auto Goal:Via){
     double radius=DistanceXY(Goal,Stops[0])<1?290:DistanceXY(Goal,Stops.Last())<1?130:105;
     while(DistanceXY(Feet,Goal)>radius&&Phase!=EPhase::Finish){
       if(++steps>102000||stale>325||Phase==EPhase::Knockout)break;
       if(steps%20==1){
          Survey();Toast-=.22;
          if(Breath<19&&Phase==EPhase::Walk){
             Wish=V3::ZeroVector;Running=false;Run(90*22);
          }
       }
       if(Phase==EPhase::Walk){
         Look=(Goal-Feet).Rotation().Yaw;Pitch=0;Wish=V3::ForwardVector;
         double Gap=DistanceXY(Feet,Marks[1]);
         Running=SprintV=Gap<980;
         if(Gap<194&&Gap>160&&Speed>360&&((Goal-Feet)|(Marks[1]-Feet))>0)JumpRequest();
         if(stale>9&&Speed<=1&&NearDist>420){
           Heading=Look;
           Down=Z(Feet+Forward(Look)*103)<Feet.Z-70||Z(Feet+Forward(Look)*46)<Feet.Z-44;
           Interact();
         }
       }else if(OnWall()){
         Look=Heading;Wish=V3(Down?-1:1,0,0);
         if(steps%33==0||Phase==EPhase::Ready){Strike((steps/33)%2,.11);Grip((steps/33)%2,true);if(!Down)Crest();}
       }else Wish=V3::ZeroVector;
       V3 Old=Feet;Step(1.f/90);Age+=1.f/90;
       Length+=V3::Dist(Feet,Old);stale=Feet.Equals(Old,.001)?stale+1:0;
     }
     if(DistanceXY(Feet,Goal)>radius&&Phase!=EPhase::Finish)break;
   }
   Survey();
   if(b>0&&b<25&&b%5==0&&NearDist<370&&Phase==EPhase::Walk){
     Wish=V3::ZeroVector;
     Interact();
     if(Inside){Run(90*29);Interact();}
   }
   bool Ok=DistanceXY(Feet,B)<310&&Phase!=EPhase::Knockout;
   UE_LOG(LogTemp,Display,TEXT("VLEG %02d-%02d %s %.1fm %d %s phase=%d"),a,b,Ok?TEXT("PASS"):TEXT("FAIL"),Length/100,steps,*Feet.ToString(),int(Phase));
   if(!Ok)UE_LOG(LogTemp,Display,TEXT("VEYRA vitals %.1f %.1f %.1f %.1f slips %d"),Health,Heat,Breath,Reserve,Slips);
   return Ok;
 };
 SetTour(true,16);Axes[0]=Axes[1]=true;
 bool reset=false;int legs=0;
 for(int i=0;i<50;i++){
   int a=i<25?i:50-i,b=i<25?a+1:a-1;
   reset=!Leg(a,b,reset);legs+=!reset;
 }
 UE_LOG(LogTemp,Display,TEXT("VEYRA main legs=%d/50 didTurn=%d finish=%d"),legs,int(DidTurn),int(Phase==EPhase::Finish));
 for(int n=0;n<Forks.Num();n++){
   for(int dir=0;dir<2;dir++){
     int a=dir?Forks[n].Y:Forks[n].X,b=dir?Forks[n].X:Forks[n].Y;
     Leg(a,n+26,true);Leg(n+26,b,true);
   }
 }
}
void ASpurWalker::VeyraProbe(float Dt){
 if(FParse::Param(FCommandLine::Get(),TEXT("VDetail"))){DetailProbe();return;}
 if(FParse::Param(FCommandLine::Get(),TEXT("VFilm"))){
   // One viewport frame for each simulated 50 ms. The live movement, strike,
   // object and animation systems run between requests, with no interpolation in post.
   int k=Test++-25;
   if(k==-25){PackAction(1);FirstPerson=false;Look=0;Pitch=-17;}
   if(k==10)PackAction(0);
   if(k==24){FirstPerson=true;PackAction(0);}
   if(k==43){PackAction(2);Pitch=-18;}
   if(k==58){Drink-=20;Sound(8);}
   if(k==70){Pitch=-54;PackAction(2);}
   if(k==85)PackAction(0);
   if(k==97){FirstPerson=false;Pitch=-15;}
   if(k==106)PackAction(1);
   if(k>=0&&k<123)Photo(FString::Printf(TEXT("Pack_%03d"),k));
   if(k==126){
     Feet=Land(V3(228870,42000,0));Look=Heading=Pitch=0;Survey();FirstPerson=false;
     ToolAction(0);ToolAction(1);Interact();Strike(0,.09);Strike(1,.09);Wish=V3::ForwardVector;
   }
   if(k==136)Strike(0,.12);
   if(k==145)Strike(1,.12);
   if(k==154)Strike(0,.12);
   if(k==163)Strike(1,.12);
   if(k==170){Wish=V3::ZeroVector;Pitch=-9;Strike(1,.1);Look=32;}
   if(k>=183&&k<193)Pull[0]+=.05;
   if(k==193){Strike(0,Pull[0]);Pull[0]=0;UE_LOG(LogTemp,Display,TEXT("VEYRA film long held=%d at %s"),Hands[0].Held,*Feet.ToString());}
   if(k==221){Strike(0,.08);UE_LOG(LogTemp,Display,TEXT("VEYRA film short held=%d at %s"),Hands[0].Held,*Feet.ToString());}
   if(k>=173&&k<246)Photo(FString::Printf(TEXT("Tor_%03d"),k-173));
   if(k==249){
     Change(EPhase::Walk);Axes[0]=Axes[1]=false;FirstPerson=true;
     Feet=Land(Marks[6]+V3(92,-297,0));Look=Heading=23;Pitch=-7;Scope=true;
     Crossed.Add(TEXT("M06"));Survey();
   }
   if(k==278)LooseStone();
   if(k>=249){
     V3 P=k>=278?Stone:Land(Marks[6]+V3(588,-138,0))+Up(13);
     FRotator Aim=(P-Feet-Up(174)).Rotation();Look=Aim.Yaw;Pitch=Aim.Pitch;
   }
   if(k>=265&&k<336)Photo(FString::Printf(TEXT("Stein_%03d"),k-265));
   if(k==340){UE_LOG(LogTemp,Display,TEXT("VEYRA film rock moving=%d"),int(RockMoving));FPlatformMisc::RequestExit(false);}
   return;
 }
 if(TestTime<1.15+Test*.92)return;
 switch(Test++){
 case 0:Photo(TEXT("VeyraSee"));break;
 case 1:Panel=1;break;
 case 2:Photo(TEXT("VeyraKarte"));break;
 case 3:Panel=2;Pick=0;break;
 case 4:Photo(TEXT("VeyraPack"));break;
 case 5:Panel=0;PackAction(1);Look=10;Pitch=6;ToolAction(0);ToolAction(1);break;
 case 6:Photo(TEXT("VeyraTools"));break;
 case 7:Feet=Land(V3(228360,42000,0));Look=Heading=0;Pitch=17;break;
 case 8:Photo(TEXT("VeyraTor"));break;
 case 9:ToolAction(0);ToolAction(1);Feet=Land(Marks[25]);Look=Heading=-163;Pitch=-22;break;
 case 10:Photo(TEXT("VeyraTop"));break;
 case 11:Toast=0;Feet=Land(Marks[5]);Look=Heading=-139;Pitch=-14;FirstPerson=false;break;
 case 12:Photo(TEXT("VeyraKanzel"));break;
 case 13:Feet=Land(Marks[3]);Look=Heading=-19;Pitch=13;break;
 case 14:Photo(TEXT("VeyraGlas"));break;
 case 15:Feet=Land(Marks[1]-Forward(39)*330);Look=Heading=39;Pitch=-24;FirstPerson=false;break;
 case 16:Photo(TEXT("VeyraPlatte"));break;
 case 17:Feet=Land(V3(-610,-570,0));Look=Heading=7;Pitch=6;FirstPerson=false;Quiet=true;break;
 case 18:Photo(TEXT("VeyraCamp"));break;
 case 19:Quiet=false;GateStart();Interact();Strike(0,.11);Strike(1,.12);Grip(0,true);Grip(1,true);break;
 case 20:Toast=0;Photo(TEXT("Gerate"));break;
 case 21:AnchorAction();TurnPin(4);break;
 case 22:Photo(TEXT("Drehen"));break;
 case 23:TurnPin(4);AnchorAction();Pitch=-24;break;
 case 24:Photo(TEXT("Gesichert"));break;
 case 25:GateStart();Interact();Pull[0]=.33;break;
 case 26:Photo(TEXT("Ausholen"));break;
 case 27:SetTour(true,16);Look=Heading=39;Feet=Land(Marks[1]*.42-Forward(39)*620);Pitch=6;Quiet=true;break;
 case 28:Photo(TEXT("Felsstufe"));break;
 case 29:Feet=Land(Marks[15]);Look=Heading=-105;Pitch=2;Hour=6.15;LastLight=-1;break;
 case 30:Photo(TEXT("Windhafen"));break;
 case 31:Feet=Land(V3(86300,84300,0));Look=Heading=29;Pitch=-10;Hour=9;LastLight=-1;break;
 case 32:Photo(TEXT("Eisbruch"));break;
 case 33:Feet=Land(Marks[3]-Forward(58)*561);Look=Heading=58;Pitch=15;Hour=8.1;LastLight=-1;break;
 case 34:Photo(TEXT("Eisbogen"));break;
 case 35:Feet=Land(Marks[17]-V3(455,41,0));Look=Heading=20;Pitch=-6;break;
 case 36:Photo(TEXT("Seilschaft"));break;
 case 37:Feet=Land(Marks[18]);Look=Heading=51;Pitch=-2;Hour=17.9;LastLight=-1;break;
 case 38:Photo(TEXT("Abend"));break;
 case 39:Feet=Land(Marks[3]-Forward(58)*561);Look=Heading=58;Pitch=9;Hour=10;LastLight=-1;Feet+=Up(2060);Change(EPhase::Drop);break;
 case 40:Photo(TEXT("Sturz"));break;
 case 41:Photo(TEXT("Aufprall"));break;
 default:FPlatformMisc::RequestExit(false);
 }
}
