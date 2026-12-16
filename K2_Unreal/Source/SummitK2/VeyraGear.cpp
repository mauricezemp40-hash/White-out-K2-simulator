#include "Relief.h"

void ASpurWalker::VeyraGear(FForm& G){
 if(Inside)return;
 const FLinearColor Shell(.044,.061,.072),Trim(.103,.145,.166),Web(.012,.016,.026),Stitch(.48,.47,.38),Fire(.96,.156,.016),Steel(.38,.47,.53);
 auto Band=[&](V3 A,V3 B,double r,FLinearColor Col){
   G.Rod(A,B,r,Col,12);
   G.Rod(B,B+(B-A).GetSafeNormal()*.14,r*.89,Col*.76,12);
 };
 auto Flask=[&](V3 A){
   Band(A,A+Up(25),5.1,Steel);
   Band(A+Up(2),A+Up(3),5.3,Web);Band(A+Up(23),A+Up(24),5.4,Trim);
   Band(A+Up(25),A+Up(27),4.42,Steel);
   Band(A+Up(27),A+Up(31),4.9,FLinearColor(.61,.041,.014));
   for(int k=0;k<24;k++){
      V3 T=A+Forward(k*15)*4.9;
      G.Rod(T+Up(27),T+Up(31),.24,Fire*.65,4);
   }
   for(int j=0;j<16;j++)G.Panel(A+Up(31),A+Up(31)+Forward(22.5*j)*5,A+Up(31)+Forward(22.5*(j+1))*5,A+Up(31.1),Fire*.51);
 };
 if(!BagOn&&BagBlend>.01&&V3::Dist(Feet,BagPos)<5500){
   V3 X=Forward((BagPos-Feet).Rotation().Yaw),Y=V3::UpVector^X;
   auto Point=[&](int k,double H,double Width=1.){
      double t=k*PI/20;
      return BagPos+Up(H)+X*(Width*17*FMath::Cos(t))+Y*(Width*25*FMath::Sin(t));
   };
   for(int k=0;k<40;k++){
     V3 A=Point(k,47),B=Point(k+1,47);
     G.Panel(Point(k,2,.78),Point(k+1,2,.78),B,A,k%4?Shell:Trim*.6);
     G.Panel(A,B,Point(k+1,27,.85),Point(k,27,.85),Web);
     G.Rod(A,B,1.38,Trim);
     G.Rod(A+Up(1.25),B+Up(1.25),.32,k%2?Stitch:Web);
     G.Panel(Point(k,32),Point(k+1,32),BagPos+Up(32),BagPos+Up(32.1),Web);
     if(k%10==0)G.Rod(Point(k,2,.8),A,1.62,Web);
   }
   V3 Lip=BagPos+Up(47)+X*16;
   V3 Axis=Up(FMath::Sin(1.89*BagBlend)*32)-X*(FMath::Cos(1.89*BagBlend)*32);
   G.Panel(Lip-Y*22,Lip+Y*22,Lip+Y*22+Axis,Lip-Y*22+Axis,Shell);
   for(int k:{-1,1})G.Rod(Lip+Y*k*22,Lip+Y*k*22+Axis,1.7,Web);
   for(int i=0;i<9;i++)G.Rod(Lip+Axis*.26+Y*(i*4-16),Lip+Axis*.76+Y*(i*4-16),.31,Trim);
   G.Rod(Lip+Axis*.75-Y*21,Lip+Axis*.75+Y*21,.9,Web);
   for(int i=0;i<14;i++){
     V3 A=BagPos+Y*(i*1.35-15)+Up(39+2*FMath::Cos(i*.67));
     G.Rod(A-X*9,A+X*8,4.5,Fire*(.66+.11*FMath::Cos(i*.77)),9);
   }
   for(int j=0;j<5;j++)for(int k=0;k<20;k++){
      auto Coil=[&](float t){return BagPos-X*17+Y*(16*FMath::Cos(t))+Up(24+j*1.63+6*FMath::Sin(t))+X*(1.4*FMath::Cos(t*2));};
      G.Rod(Coil(k*PI*.1),Coil((k+1)*PI*.1),1.02,k%4?Fire:Fire*.53);
   }
   if(Bottle==0)Flask(BagPos+Up(28)+Y*13);
 }
 if(Bottle==1)Flask(Limbs[26]->GetComponentLocation()+Forward(Heading)*6-Up(13));
 if(Bottle==2)Flask(BottlePos);
 if(Bottle==3)Flask(Nina+Up(91)+Forward(Heading+90)*31);
 // The actual remaining rack hangs from the two gear loops.
 if(BagOn&&(!FirstPerson||Inspect()||Portrait)){
    // All the straps are in the live pack's local frame, including
    // when leaning over the lip. A coil never stays behind in the air.
    FTransform Harness=Limbs[6]->GetComponentTransform();
    auto Mount=[&](double x,double y,double z){return Harness.TransformPosition(V3(x,y,z));};
    V3 Lateral=Harness.GetUnitAxis(EAxis::Y),Rear=-Harness.GetUnitAxis(EAxis::X);
    V3 Vertical=Harness.GetUnitAxis(EAxis::Z);
    for(int SideIndex:{-1,1}){
       double y=SideIndex*12.5;
       V3 A=Mount(-18,y,6);
       G.Rod(A,A+Rear*15,.93,Web,6);
       A=Mount(-34.4,y,6);
       G.Panel(A-Lateral*1.55,A+Lateral*1.55,A+Lateral*1.55+Vertical*47,A-Lateral*1.55+Vertical*47,Web);
       G.Rod(A+Lateral*1.18,A+Lateral*1.18+Vertical*47,.16,Trim,5);
       for(int j:{11,36}){
          V3 B=A+Rear*.9+Vertical*j;
          for(int h:{-1,1}){
             Band(B+Vertical*(h*2)-Lateral*2.1,B+Vertical*(h*2)+Lateral*2.1,.45,Steel);
             Band(B+Lateral*(h*2)-Vertical*2.1,B+Lateral*(h*2)+Vertical*2.1,.45,Trim);
          }
          G.Rod(B-Lateral*1.9,B+Lateral*1.9,.72,Fire,6);
       }
       V3 D=Mount(-22,SideIndex*19.5,14);
       G.Rod(D,D+Vertical*26,4.7,SideIndex<0?Trim:Web,11);
       for(int k:{3,19})G.Rod(D+Vertical*k,D+Vertical*(k+2.5),5.03,Trim*.86,10);
       G.Rod(D+Vertical*26,D+Vertical*29,3.13,SideIndex<0?Fire:Steel,9);
    }
    // A weatherproof roll with a puckered cap under the head pocket.
    V3 RollA=Mount(-18.5,-21,65),RollB=RollA+Lateral*42;
    G.Rod(RollA,RollB,6.45,FLinearColor(.156,.21,.179),17);
    for(int b=0;b<2;b++){
       V3 E=RollA+Lateral*42*b;
       G.Rod(E-Lateral*.4,E+Lateral*.4,6.72,Trim,16);
       for(int j=0;j<16;j++){
          auto Cap=[&](int index){return E+Rear*(6.3*FMath::Cos(index*PI/8.))+Vertical*(6.3*FMath::Sin(index*PI/8.));};
          V3 Center=E+Lateral*(b?1.1:-1.1);
          G.Panel(Cap(j),Cap(j+1),Center,Center,Trim*(j%2?.9:1.11));
       }
    }
    for(int k:{7,33}){
       auto Belt=RollA+Lateral*k;
       G.Rod(Belt,Belt+Lateral*2.38,6.82,Web,15);
       G.Rod(Belt+Rear*6.94,Belt+Rear*6.94+Lateral*2.38,.81,Steel,6);
    }
    for(int s:{-1,1}){
       int n=FMath::Min(s==-1?IceRack:RockRack,4);
       V3 Hip=Limbs[s<0?14:28]->GetComponentLocation();
       V3 F=Forward(Heading),Side=Forward(Heading+90)*s;
       for(int j=0;j<n;j++){
          double a=20*FMath::Sin(Clock*3+j*.71)*GaitBlend+PackSwing*.68;
          V3 Hang=Up(1).RotateAngleAxis(a,Side);
          V3 Origin=Hip+Side*10+F*(j*4.8-10)-Hang*(3+j*.83);
          V3 U=(Side^Hang).GetSafeNormal();
          VeyraMesh::Place(G,VeyraMesh::Clip,Origin,U*.84,Side,Hang,s>0?Fire:Trim);
          G.Rod(Origin-Hang*4,Origin-Hang*(12+j),.77,s>0?Web:Steel,8);
       }
    }
 }
 if(SummitBook&&V3::DistSquared2D(Feet,Marks[25])<18000.*18000.){
    // The summit pennants are raised only after signing the summit book.
    const FLinearColor Tones[]={{.82,.04,.029},{.96,.45,.034},{.029,.34,.55},{.84,.89,.76},{.045,.396,.244}};
    V3 A=Land(Marks[25]+V3(120,208,0))+Up(201);
    V3 B=Land(Marks[25]+V3(-292,583,0))+Up(110);
    G.Rod(A-Up(216),A,1.9,Steel);G.Rod(B-Up(120),B,1.84,Trim);
    for(int q=0;q<13;q++){
       auto CordAt=[&](double h){return FMath::Lerp(A,B,h)-Up((237.+27*FMath::Sin(.64*Clock))*h*(1.-h));};
       G.Rod(CordAt(q/13.),CordAt((q+1)/13.),.62,Web,6);
       for(int f=0;f<5;f++)for(int v=0;v<4;v++){
          auto Fold=[&](int j,int k){
             double h=(q+.08+j*.162)/13.,z=k*.25;
             double flap=FMath::Sin(Clock*(5.+Wind*.058)+k*.69+q*.91+h*54);
             return CordAt(h)+(V3(22.,6,0)+V3(7.,3.,7.)*flap-Up(23.-Wind*.18))*z;
          };
          G.Panel(Fold(f,v),Fold(f+1,v),Fold(f+1,v+1),Fold(f,v+1),Tones[q%5]*(.92+f*.019));
       }
    }
 }
 DrawTools(G);DrawBoots(G);CanyonProps(G);
 DrawScree(G);
}

void ASpurWalker::DrawScree(FForm& G){
 auto Shale=[&](V3 P,float Angle,int32 i){
    if(V3::DistSquared(Feet,P)>7200.*7200.)return;
    float R=i==0?12.f:i==1?8.f:15.f;
    V3 Axis=V3(1,.3+i*.45,.2).GetSafeNormal();
    V3 B=(V3::UpVector^Axis).GetSafeNormal().RotateAngleAxis(Angle*57.29,Axis);
    V3 D=Axis^B;
    FLinearColor Rock(.096+i*.019,.115+i*.013,.129);
    for(int j=0;j<8;j++){
       auto Edge=[&](int n){
          double a=n*PI*.25;
          return P+(B*FMath::Cos(a)+D*FMath::Sin(a))*(n%2?.91:1.14)*R+Axis*(n%3-1)*R*.18;
       };
       for(int k:{-1,1}){
          V3 A=Edge(j),C=Edge((j+1)%8),H=P+Axis*k*R*.84+D*(R*.11);
          G.Panel(A,C,FMath::Lerp(C,H,.83),FMath::Lerp(A,H,.83),Rock*(.66+.17*(j%3)));
          G.Panel(FMath::Lerp(A,H,.83),FMath::Lerp(C,H,.83),H,H,Rock*.91);
       }
    }
 };
 if(RockMoving||RockSpin>0)Shale(Stone,RockSpin,0);
 for(int i=0;i<Debris.Spin.Num();i++)Shale(Debris.Positions[i],Debris.Spin[i],i+1);
 for(int i=0;i<3;++i){
    float t=GravelAge[i];if(t>.44||V3::DistSquared(Feet,GravelAt[i])>4300.*4300.)continue;
    for(int j=0;j<17;++j){
       V3 Out=Forward(j*137.5+i*43);
       V3 P=GravelAt[i]+Out*(4+t*(119+(j*43)%158))+Up(t*(97+(j*71)%154)-490*t*t);
       if(P.Z<Z(P))continue;
       G.Rod(P,P+Out*(2+j%5)+Up(1.4),.7+.43*(j%3),j%3?FLinearColor(.119,.122,.13):FLinearColor(.58,.62,.67),4);
    }
 }
}
