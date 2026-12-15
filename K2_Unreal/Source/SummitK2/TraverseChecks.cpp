#include "Surface.h"
#include "HAL/PlatformMisc.h"
#include "Camera/CameraTypes.h"
void ASpurWalker::MotionTests(){
 auto Check=[](bool ok,const TCHAR* name){UE_LOG(LogTemp,Display,TEXT("VEYRA %s %s"),name,ok?TEXT("PASS"):TEXT("FAIL"));};
 auto Advance=[&](int n){for(int k=0;k<n;k++){Step(1.f/90);Age+=1.f/90;}};
 GateStart();Interact();Strike(0,.12);Strike(1,.12);Grip(0,true);Grip(1,true);Advance(24);
 Wish=V3::ForwardVector;
 for(int j=0;j<260;j++){if(j%32==0){Strike(j/32%2,.12);Grip(j/32%2,true);}Advance(1);}
 Wish=V3::ZeroVector;Advance(24);Strike(0,.11);Strike(1,.11);Grip(0,true);Grip(1,true);Advance(21);
 V3 Origin=Feet;
 for(int dir:{1,-1}){
   V3 A=Feet;Wish=V3(0,dir,0);Advance(250);Wish=V3::ZeroVector;Advance(32);
   UE_LOG(LogTemp,Display,TEXT("CROSS %d %s phase %d offset %s"),dir,*A.ToString(),int(Phase),*(Feet-A).ToString());
   Check((Feet.Y-A.Y)*dir>121&&OnWall()&&FMath::Abs(Feet.Z-A.Z)<4,dir>0?TEXT("cross-right"):TEXT("cross-left"));
 }
 Check(V3::Dist(Feet,Origin)<12,TEXT("return-line"));
 Pitch=-68;Animate(.016,false);
 Check(Limbs[14]->IsVisible()&&Limbs[16]->IsVisible()&&Limbs[18]->IsVisible()&&Limbs[28]->IsVisible()&&Limbs[30]->IsVisible()&&Limbs[32]->IsVisible(),TEXT("visible-legs"));
 bool fixed=true;for(int j:{4,11}){
    V3 A=Limbs[j*2]->GetComponentLocation(),B=Limbs[j*2+2]->GetComponentLocation(),C=Limbs[j*2+4]->GetComponentLocation();
    fixed&=FMath::Abs(V3::Dist(A,B)-34)<.1&&FMath::Abs(V3::Dist(B,C)-31)<.1;
 }
 Check(fixed,TEXT("fixed-arms"));
 FMinimalViewInfo View;OrbitBlend=1;Orbit=48;
 auto P=Feet;float Dir1=Look;CalcCamera(.016,View);Animate(.016,false);
 Check(P==Feet&&Look==Dir1&&Limbs[4]->IsVisible()&&V3::Dist(View.Location,Feet)>189,TEXT("orbit"));
 OrbitBlend=0;Pitch=-9;FootBias=0;
 Grip(0);Advance(22);Retreat[0]=.235;Blow[0]=.37;Advance(14);
 Check(!Hands[0].Held&&Hands[1].Held,TEXT("unseat"));
 Advance(26);Check(Hands[0].Held&&OnWall(),TEXT("replace-tool"));
 GateStart();Interact();
 WallBase=AlongFace(WallBase,Face,359);
 Feet=WallBase-Face*41;
 Change(EPhase::Drop);Velocity3D=Face*695;
 Advance(6);Check(Velocity3D.X<0&&ArmPain>0&&Feet.Z<WallBase.Z+1,TEXT("wall-bounce"));
 for(int i=0;i<2;i++){
    SetTour(true,16);Feet+=Up(570);Change(EPhase::Drop);Velocity3D=V3(0,i?45:-45,-45);
    Advance(165);
    Check(Phase==EPhase::Walk&&BreakMask==(1<<i)&&LegHurt(i)>.9&&Health>0,i?TEXT("right-ankle"):TEXT("left-ankle"));
    Treat();Check(KneePain>.36&&KneePain<.4&&LegHurt(i)>.9,TEXT("splint"));
    if(i){Save(false);BreakMask=0;HurtSide=-1;Save(true);Check(BreakMask==2&&HurtSide==1,TEXT("ankle-load"));}
 }
 SetTour(true,16);
 Feet=Land(V3(404600,149075,0));Advance(132);
 UE_LOG(LogTemp,Display,TEXT("POWDER %.2f and coverage %.2f normal %.2f"),Powder,IceOnBoots,Normal(Feet).Z);
 Check(Powder>40&&IceOnBoots>.5,TEXT("powder-pocket"));
 Feet=Land(Stops[0]);Storm=0;Rime=.31f;Advance(2740);
 Check(IceOnBoots<.05&&Rime<.05&&Powder<1,TEXT("rime-thaw"));
 SetTour(true,16);PackAction(0);PackAction(2);PackAction(0);PackAction(1);Link();
 PackAction(2);int LoadAtHandoff=Weight();Save(false);Bottle=1;Nina=Feet;Save(true);
 Check(Bottle==3&&Linked&&Weight()==LoadAtHandoff&&Nina.Equals(BottlePos,1),TEXT("handoff-load-position"));
 Nina=Feet+Forward(Heading)*309;PackAction(2);
 Check(Bottle==3&&Weight()==LoadAtHandoff,TEXT("handoff-no-reach"));
 Nina=Feet+Forward(Heading)*166;PackAction(2);
 Check(Bottle==1&&Weight()==LoadAtHandoff+2,TEXT("handoff-return"));
 GateStart();Interact();WallBase=AlongFace(WallBase,Face,388);Feet=WallBase-Face*25;
 Strike(0,.12);Strike(1,.13);Grip(0,true);Grip(1,true);Advance(30);
 AnchorAction();TurnPin(8);AnchorAction();Change(EPhase::Drop);Advance(108);
 V3 Catch=Feet;Wish=V3(0,1,0);Advance(54);
 Check(Phase==EPhase::Hang&&Tension>0&&Feet.Y>Catch.Y+12,TEXT("swing-right"));
 Wish=V3(0,-1,0);Advance(81);Check(Phase==EPhase::Hang&&Feet.Y<Catch.Y+5,TEXT("swing-brake"));
 Wish=V3::ZeroVector;Advance(88);Interact();
 Check(OnWall()&&FirstPerson&&Hands[0].Held,TEXT("swing-regain"));
 GateStart();Interact();WallBase=AlongFace(WallBase,Face,388);Feet=WallBase-Face*25;
 Strike(0,.1);Strike(1,.1);Grip(0,true);Grip(1,true);Advance(31);
 Retreat[0]=.235;Blow[0]=.37;Advance(5);Animate(.016,false);
 Check(Hands[0].Held&&ToolPoint[0].Equals(Hands[0].Contact,.05),TEXT("tip-stays-until-unloaded"));
 Check(ClearSight(Feet+Up(132),Feet+Up(132)+Face*162).X<Feet.X+80,TEXT("camera-stop"));
 Retreat[0]=Blow[0]=0;BreakMask=1;HurtSide=0;
 Grip(0,true);Grip(1,true);
 Check(Shoes[0].Timer>Shoes[1].Timer&&LegHurt(0)>LegHurt(1),TEXT("ankle-delay"));
 SetTour(true,16);
}
void ASpurWalker::DetailProbe(){
 auto SurfaceCheck=[&](){
    int sectors=0;
    auto* Back=Massif->GetProcMeshSection(0);
    if(Back)for(auto& v:Back->ProcVertexBuffer){
       V3 Delta=v.Position-Feet;
       if(Delta.Size2D()<880000)continue;
       int index=FMath::Clamp(int((180.+Delta.Rotation().Yaw)/30.),0,11);
       sectors|=1<<index;
    }
    int overlap=0,close=0;
    for(auto& kv:Tiles){
       int X=kv.Key.X,Y=kv.Key.Y;
       if(X>=0||X<-NX/512||Y<-NY/512)continue;
       const auto* Section=kv.Value->GetProcMeshSection(0);
       if(!Section)continue;
       for(int j=0;j<Section->ProcIndexBuffer.Num();j+=3){
          int a=Section->ProcIndexBuffer[j],b=Section->ProcIndexBuffer[j+1],c=Section->ProcIndexBuffer[j+2];
          if(a>=4225||b>=4225||c>=4225)continue;
          int i=FMath::Min(a,FMath::Min(b,c));
          overlap+=Tiles.Contains(FIntPoint((-1-X)*8+(i%65)/8,(-1-Y)*8+(i/65)/8))?1:0;
       }
    }
    for(auto& kv:Tiles)if(kv.Key.X>=0)close++;
    UE_LOG(LogTemp,Display,TEXT("GEOMETRY panorama=%03x near=%d overlaps=%d %s"),sectors,close,overlap,sectors==4095&&close>=49&&!overlap?TEXT("PASS"):TEXT("FAIL"));
 };
 if(TestTime<1.2+Test*.66)return;
 switch(Test++){
 case 0:GateStart();Interact();WallBase=AlongFace(WallBase,Face,243);Feet=WallBase-Face*25;Strike(0,.1);Strike(1,.12);Grip(0,true);Grip(1,true);Quiet=true;break;
 case 1:Photo(TEXT("Pickel"));break;
 case 2:Pitch=-69;break;
 case 3:Photo(TEXT("Stiefel"));break;
 case 4:Pitch=-8;Observe=true;Orbit=46;OrbitPitch=-8;break;
 case 5:Photo(TEXT("Wand"));break;
 case 6:Orbit=-36;Wish=V3(0,1,0);break;
 case 7:Photo(TEXT("Quer"));break;
 case 8:Wish=V3::ZeroVector;Observe=false;break;
 case 9:Hands[0].Held=false;Pull[0]=.39;break;
 case 10:Photo(TEXT("Hieb"));break;
 case 11:SetTour(true,16);Feet=Land(V3(-610,-570,0));Look=Heading=7;Pitch=6;Quiet=true;break;
 case 12:Photo(TEXT("Morgenlager"));break;
 case 13:BagOn=true;Hour=9.65;Weather=1;LastLight=-1;Feet=Land(Marks[25]);Look=Heading=-162;Pitch=-15;break;
 case 14:SurfaceCheck();Photo(TEXT("Panorama"));break;
 case 15:Feet=Land(Marks[3]-Forward(58)*561);Look=Heading=58;Pitch=15;Hour=8.1;LastLight=-1;break;
 case 16:Photo(TEXT("Glasbogen"));break;
 case 17:Feet=Land(V3(404600,149075,0));Heading=Look=142;Pitch=-21;Hour=11;Weather=1;LastLight=-1;break;
 case 18:Photo(TEXT("Firn"));break;
 case 19:Feet=Land(Marks[20]-V3(1360,1020,0));Heading=Look=38;Pitch=-8;Hour=9.45;Weather=2;Rime=.92;LastLight=-1;break;
 case 20:Photo(TEXT("Sturm"));break;
 case 21:Feet=Land(Marks[24]);Heading=Look=-125;Pitch=-17;Hour=17.5;Weather=1;LastLight=-1;break;
 case 22:Photo(TEXT("Abend"));break;
 case 23:Feet=Land(Marks[5]);Heading=Look=-156;Pitch=-13;Hour=8.6;Rime=IceOnBoots=0;LastLight=-1;break;
 case 24:Photo(TEXT("Eisbruch"));break;
 case 25:Feet=Land(Marks[3]+V3(1350,1800,0));Heading=Look=8;Pitch=16;Hour=6.37;LastLight=-1;break;
 case 26:Photo(TEXT("Alpengluehen"));break;
 case 27:Feet=Land(Marks[25]);Look=Heading=171;Pitch=-8;Hour=6.46;Weather=1;LastLight=-1;break;
 case 28:Photo(TEXT("Westgrat"));break;
 case 29:Feet=Land(Marks[15]-V3(1680,800,0));Look=Heading=17;Pitch=-1;Hour=8.75;LastLight=-1;break;
 case 30:Photo(TEXT("Windhafen"));break;
 case 31:Feet=Land(Marks[0]+V3(-992,-21,0));Look=Heading=23;Pitch=10;Hour=8.7;LastLight=-1;break;
 case 32:SurfaceCheck();Photo(TEXT("Lager"));break;
 case 33:Feet=Land(Marks[25]);Look=Heading=-73;Pitch=-11;Hour=8.96;LastLight=-1;break;
 case 34:Photo(TEXT("Suedblick"));break;
 case 35:Feet=Land(Marks[25]);Look=Heading=32;Pitch=-9;Hour=17.41;LastLight=-1;break;
 case 36:Photo(TEXT("Nordblick"));break;
 case 37:Feet=Land(Marks[2]-V3(1340,850,0));Look=Heading=43;Pitch=-3;Hour=9.7;LastLight=-1;break;
 case 38:Photo(TEXT("Strom"));break;
 case 39:GateStart();Interact();WallBase=AlongFace(WallBase,Face,474);Feet=WallBase-Face*25;Strike(0,.13);Strike(1,.13);Grip(0,true);Grip(1,true);Quiet=true;break;
 case 40:AnchorAction();TurnPin(4);Pitch=-32;break;
 case 41:Photo(TEXT("Schraube"));break;
 case 42:TurnPin(4);AnchorAction();Observe=true;Orbit=61;OrbitPitch=-23;break;
 case 43:Photo(TEXT("Seil"));break;
 case 44:Change(EPhase::Drop);Look=54;Pitch=5;break;
 case 45:Photo(TEXT("Fang"));break;
 case 46:Wish=V3(0,1,0);break;
 case 47:Photo(TEXT("Pendel"));break;
 case 48:Wish=V3::ZeroVector;Look=0;Interact();Observe=true;Orbit=-61;OrbitPitch=-17;break;
 case 49:Photo(TEXT("Rueckkehr"));break;
 default:FPlatformMisc::RequestExit(false);
 }
}
