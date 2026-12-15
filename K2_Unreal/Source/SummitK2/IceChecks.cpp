#include "Surface.h"
#include "HAL/PlatformMisc.h"

void ASpurWalker::IceTests(){
 auto Check=[](bool Ok,const TCHAR* Title){UE_LOG(LogTemp,Display,TEXT("K2ICE %s %s"),Title,Ok?TEXT("PASS"):TEXT("FAIL"));};
 auto Sim=[&](int N){for(int j=0;j<N;j++){Step(1.f/90);Clock+=1.f/90;}};
 auto Bridge=[&](bool Attach,bool Late){
   Respawn();Broken=false;Stress=0;RecordedDepth=0;LateCatch=Late;
   Feet=V3(1985,0,0);Nina=V3(1390,0,0);Wish=V3::ZeroVector;Linked=Attach;PartnerWait=true;Dir=V3::ForwardVector;Speed=0;MakeBridge();
 };
 float Reference[2]={0,0};
 for(int Depth:{15,30}){
   StartSeam(Depth);
   for(int Late=0;Late<2;Late++)for(int Rate:{30,60,120}){
     Bridge(true,Late!=0);
     double Rest=0;
     for(int f=0;f<Rate*5;f++){
       Rest+=1./Rate;
       while(Rest+1e-9>=1./90){Sim(1);Rest-=1./90;}
     }
     if(!Reference[Late])Reference[Late]=RecordedDepth;
     bool Ok=Broken&&Phase==EPhase::Hang&&RecordedDepth>148&&FMath::Abs(Reference[Late]-RecordedDepth)<1.;
     UE_LOG(LogTemp,Display,TEXT("K2ICE shaft-%d %dHz late=%d deepest=%.2fcm %s"),Depth,Rate,Late,RecordedDepth,Ok?TEXT("PASS"):TEXT("FAIL"));
     Help();Sim(600);Check(Phase==EPhase::Walk&&Broken&&Feet.X<1640,TEXT("lip"));
   }
   Bridge(false,false);Sim(480);Check(Phase==EPhase::Knockout,TEXT("free-drop"));
 }
 Check(Reference[1]-Reference[0]>180,TEXT("distinct-slack"));
 Respawn();Feet=Land(V3(4120,0,0));Heading=Look=0;Pitch=1;Interact();Grip(0);Grip(1);Sim(28);
 Check(Hands[0].Held&&Hands[1].Held&&Shoes[0].Held&&Shoes[1].Held,TEXT("four-points"));
 Drill=true;UsingF=true;AnchorAction();Sim(27);UsingF=false;Sim(1);
 Check(Pins.IsEmpty()&&Bore==0,TEXT("cancel"));
 UsingF=true;AnchorAction();Sim(152);UsingF=false;
 UE_LOG(LogTemp,Display,TEXT("K2ICE note=%s feet=%s"),*Message,*Feet.ToString());
 Check(Pins.Num()==1&&LastClip()<0,TEXT("set-only"));
 AnchorAction();Check(LastClip()<0,TEXT("no-solo-clip"));
 Linked=true;PartnerWait=true;Nina=Feet-V3(120,0,0);AnchorAction();
 Check(LastClip()==0,TEXT("clip"));
 if(Pins.Num()){
    V3 P=Pins[0].Position;Change(EPhase::Drop);Check(Snag.Equals(P-Up(99),1.),TEXT("last-anchor"));
    RackOp(P,Pins[0].Axis,2);Check(Pins.IsEmpty(),TEXT("recover-screw"));
 }
 Respawn();Feet=V3(4200,0,181);Face=V3::ForwardVector;Change(EPhase::Climb);Cuts.Reset();
 Grip(0);Hands[0].Timer=0;Grip(0);Check(!Hands[0].Held&&Cuts.Num()==2,TEXT("brittle"));
 Hands[0].Timer=0;Grip(0);Check(Hands[0].Held,TEXT("crust-removed"));
 for(auto& B:Shoes){B.Held=false;B.Timer=.4;}
 V3 Old=Feet;Wish=V3(1,0,0);Sim(9);Check(FMath::Abs(Feet.Z-Old.Z)<.2,TEXT("no-leg-no-rise"));
 Wish=V3::ZeroVector;
 for(int k=0;k<3;k++){
   Respawn();Feet=V3(4100,65,572);Nina=V3(3900,0,0);Linked=true;PartnerWait=true;Pins.Reset();
   FIcePoint A;A.Position=V3(4290,k==2?95:-259,550);A.Clipped=k>0;Pins.Add(A);
   Face=V3::ForwardVector;Change(EPhase::Climb);Change(EPhase::Drop);Sim(135);
   UE_LOG(LogTemp,Display,TEXT("K2ICE swing-%d y=%.1f z=%.1f %s"),k,Feet.Y,Feet.Z,(k==0?Snag.Equals(Nina,.01):Phase==EPhase::Hang&&(k==1?Feet.Y<0:Feet.Y>65))?TEXT("PASS"):TEXT("FAIL"));
 }
 Pins.Reset();Respawn();Broken=true;FIcePoint R;R.Position=V3(4200,0,131);Pins.Add(R);Save(false);Pins.Reset();Broken=false;Save(true);
 Check(Broken&&Pins.Num()==1&&Cuts.Num()>0,TEXT("seam-save"));
 StartSeam();
 V3 ReferenceFeet=V3::ZeroVector;uint32 Sequence=0;
 for(int Rate:{30,60,120}){
   Respawn();Feet=Land(V3(4110,0,0));Pitch=0;Heading=Look=0;Interact();Wish=V3(1,0,0);
   double Rest=0;uint32 Visits=17;int k=0;
   for(int f=0;f<Rate*3;f++){
     Rest+=1./Rate;
     while(Rest+1.e-9>=1./90){
       if(k==0||k%36==0)Grip((k/36)%2);
       if(k==0)Grip(1);
       Sim(1);
       Visits=Visits*31u+Hands[0].Held+2*Hands[1].Held+4*Shoes[0].Held+8*Shoes[1].Held;
       Rest-=1./90;k++;
     }
   }
   if(Rate==30){Sequence=Visits;ReferenceFeet=Feet;}
   UE_LOG(LogTemp,Display,TEXT("K2ICE contact-%d hash=%u z=%.2f %s"),Rate,Visits,Feet.Z,Visits==Sequence&&Feet.Equals(ReferenceFeet,.1)&&Feet.Z>200?TEXT("PASS"):TEXT("FAIL"));
   Wish=V3::ZeroVector;Cuts.Reset();
 }
 StartSeam();
 int Moves=0;bool OK=true;
 auto Go=[&](V3 Goal){
   if(!OK)return;
   for(int j=0;j<3800&&DistanceXY(Goal,Feet)>35&&Phase!=EPhase::Finish;j++){
     if(Phase==EPhase::Walk){
       Wish=V3(1,0,0);Look=(Goal-Feet).Rotation().Yaw;
       if(j>4&&Speed<1){Heading=Look;Down=false;Interact();}
     }else if(OnWall()){
        Wish=V3(1,0,0);Look=Heading;Down=false;
        if(j%31==0||Phase==EPhase::Ready){Grip(j/31%2);Crest();}
     }else Wish=V3::ZeroVector;
     if(j%10==0)Survey();
     Sim(1);Moves++;
   }
   OK=DistanceXY(Goal,Feet)<50||Phase==EPhase::Finish;
   UE_LOG(LogTemp,Display,TEXT("K2ICE gate x=%.0f y=%.0f phase=%d at %s %s"),Goal.X,Goal.Y,int(Phase),*Feet.ToString(),OK?TEXT("PASS"):TEXT("FAIL"));
 };
 for(V3 G:{V3(775,-1970,0),V3(3160,-1970,0),V3(3500,503,0)})Go(G);
 Link();Go(V3(4800,503,0));Wish=V3::ZeroVector;Speed=0;Help();Sim(1250);
 Check(Linked&&!Belaying&&Feet.Z>740&&Nina.Z>730&&DistanceXY(Nina,Feet)<450,TEXT("belay-second"));
 Link();
 for(V3 G:{V3(5600,503,0),V3(7100,0,0),V3(6050,25,0),V3(6040,-2040,0),V3(3300,-2040,0),V3(730,-2040,0),V3(0,0,0)})Go(G);
 Check(OK&&Moves>3000&&DidTurn&&Phase==EPhase::Finish,TEXT("walk-climb-return"));
}
void ASpurWalker::SeamProbe(float Dt){
 if(Test==0){StartSeam();Link();Test++;return;}
 if(Test==1&&TestTime>2){Photo(TEXT("Naht"));Test++;return;}
 if(Test==2&&TestTime>3){Feet=V3(1985,0,0);PartnerWait=true;Nina=V3(1390,0,0);LateCatch=true;Look=130;Pitch=-17;Test++;return;}
 if(Test==3&&TestTime>6){Photo(TEXT("Spalte"));Test++;return;}
 if(Test==4&&TestTime>6.4&&!Rescuing&&Phase==EPhase::Hang)Help();
 if(Test==4&&TestTime>12){Feet=Land(V3(4100,0,0));Nina=Feet-V3(190,63,0);PartnerWait=true;Heading=Look=0;Pitch=7;Interact();Grip(0);Grip(1);Test++;return;}
 if(Test==5&&TestTime>12.7){Drill=true;UsingF=true;AnchorAction();Test++;return;}
 if(Test==6&&TestTime>14.5){UsingF=false;AnchorAction();Look=54;Pitch=-13;Test++;return;}
 if(Test==7&&TestTime>16){Photo(TEXT("Vorstieg"));Test++;return;}
 if(TestTime>17.2)FPlatformMisc::RequestExit(false);
}
