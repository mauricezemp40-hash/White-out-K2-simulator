#include "Surface.h"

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
 for(int i=0;i<2;i++)if(Axes[i]){
   V3 Glove=Limbs[2*(6+7*i)]->GetComponentLocation();
   V3 F=Forward(OnWall()?Heading:Look),S=Forward((OnWall()?Heading:Look)+90)*(i?1:-1);
   double SwingA=FMath::Sin(Swing[i]*PI/.28);
   V3 Top=Glove+Up(34-21*SwingA)-F*(5+37*Pull[i]-24*SwingA)+S*3;
   V3 Tip=Top+F*17-Up(5);
   if(Hands[i].Held){Tip=Hands[i].Contact;Top=Tip-F*15+Up(4);}
   V3 Axis=(Top-Glove).GetSafeNormal();
   V3 Mid=FMath::Lerp(Glove,Top,.54)-F*3;
   G.Rod(Glove-Axis*11,Mid,1.92,Web,10);
   G.Rod(Glove-Axis*11,Glove-Axis*10,3,Trim,10);
   G.Rod(Mid,Top,1.57,Shell,10);
   for(int j=0;j<2-i;j++)G.Rod(Mid+Axis*(j*3),Mid+Axis*(j*3+2),1.95,Fire,10);
   G.Rod(Top-F*6,Top+F*4,2.53,Trim,9);
   G.Rod(Top-S*3,Top+S*3,1.18,Steel,8);
   for(int j=0;j<9;j++){
      auto Point=[&](double t){return FMath::Lerp(Top,Tip,t)+Up(1.86*FMath::Sin(t*PI));};
      V3 A=Point(j/9.),B=Point((j+1)/9.);
      G.Rod(A,B,1.44-.094*j,Steel*.61,7);
      G.Rod(B,B-Up(1.58)-F*.72,.42,Steel,5);
   }
 }
 if(RockMoving||RockSpin>0){
   V3 Axis=V3(1,.3,.2).GetSafeNormal();
   for(int j=0;j<8;j++){
     auto Edge=[&](int k){return Stone+(Forward(k*45)*(k%2?12:15)).RotateAngleAxis(RockSpin*57.29,Axis);};
     for(int k:{-1,1})G.Panel(Edge(j),Edge(j+1),Stone+Axis*k*13,Stone+Axis*k*13,Trim*(.6+.21*(j%3)));
   }
 }
}
