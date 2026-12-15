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
   if(FirstPerson&&Drill&&i==1){
     if(Bore>0){
       V3 X,Y;BoreNormal.FindBestAxisVectors(X,Y);
       V3 A=BoreSpot+BoreNormal*(12+(1-Bore)*17)+(X*FMath::Cos(Bore*PI*10)+Y*FMath::Sin(Bore*PI*10))*6;
       V3 B=Feet-F*19+S*29+Up(86);
       V3 C=FMath::Lerp(A,B,.29);
       G.Rod(B,C,7.3,FLinearColor(.83,.31,.018),14);
       G.Rod(C,A,5.9,Web,14);
       for(int j=0;j<4;j++)G.Rod(A-S*4+Up(j*2.5-4),A+S*5+Up(j*2.5-4),1.5,Trim*.65,10);
     }
     continue;
   }
   double SwingA=FMath::Sin(Swing[i]*PI/.28);
   V3 Top=Glove+Up(34-21*SwingA)-F*(5+37*Pull[i]-24*SwingA)+S*3;
   V3 Tip=Top+F*17-Up(5);
   if(Hands[i].Held){Tip=Hands[i].Contact;Top=Tip-F*17+S*7+Up(5);}
   if(FirstPerson){
     // An arc from the wrist ends exactly at the sampled ice contact.
     double Windup=Blow[i]>0?Sat(Blow[i]/.135):Sat(Pull[i]*2.);
     Windup=Windup*Windup*(3.-2.*Windup);
     if(!Hands[i].Held){
       Top=Feet+F*16+S*30+Up(142+1.2*FMath::Sin(Clock*2.4+i));
       Tip=Top+F*17-Up(4);
     }
     V3 Rest=Feet+F*5+S*32+Up(138+8*Stroke[i]);
     Top=FMath::Lerp(Top,Rest,Windup);
     Tip=FMath::Lerp(Tip,Rest+F*14+Up(11),Windup);
     Glove=Top+S*4-Up(36-10*Windup)+F*(-4+21*Windup);
     V3 Arm=Feet-F*42+S*32+Up(64);
     V3 A=(Glove-Arm).GetSafeNormal();
     V3 Wrist=Glove-A*3;
     for(int j=0;j<4;j++){
        V3 C=FMath::Lerp(Arm,Wrist,j*.25);
        V3 D=FMath::Lerp(Arm,Wrist,(j+1)*.25);
        G.Rod(C,D,8.6-j*.5,j==3?Web:FLinearColor(.86,.36,.022),14);
        G.Rod(C,C+A*.7,8.7-j*.5,j==3?Trim:FLinearColor(.47,.18,.018),14);
     }
     V3 U,V;A.FindBestAxisVectors(U,V);
     auto Edge=[&](int j,int k){
       double T=(j-3.5)*PI/7;
       return Glove+A*(6.7*FMath::Sin(T)-1)+(U*FMath::Cos(k*PI/8.)+V*FMath::Sin(k*PI/8.))*FMath::Cos(T)*6.9;
     };
     for(int j=0;j<7;j++)for(int k=0;k<16;k++)
       G.Panel(Edge(j,k),Edge(j,k+1),Edge(j+1,k+1),Edge(j+1,k),j<3?Web:Shell);
     G.Rod(Glove-A*11,Glove-A*9.8,7.48,Trim,14);
     G.Rod(Glove-A*9.9,Glove-A*9.2,7.45,Fire,14);
     G.Rod(Glove-A*9.3,Glove-A*6,7.27,Web,14);
     G.Rod(Glove-S*4+F*2-Up(4),Glove-S*4+F*3+Up(4),2.7,Trim,11);
     for(int j=0;j<4;j++){
       V3 K=Glove+Up(2.66*j-4.2)+F*2;
       G.Rod(K-S*2,K+S*4,1.75,Web,9);
       G.Rod(K+S*4,K+S*4-F*6,1.79,Trim*.65,9);
     }
   }
   V3 Axis=(Top-Glove).GetSafeNormal();
   V3 Mid=FMath::Lerp(Glove,Top,.54)-F*3;
   V3 Shaft=(Top-Mid).GetSafeNormal();
   Axis=(Mid-Glove).GetSafeNormal();
   G.Rod(Glove-Axis*11,Mid,1.92,Web,12);
   G.Rod(Glove-Axis*11,Glove-Axis*10,3,Trim,10);
   G.Rod(Mid,Top,1.75,i?Fire:FLinearColor(.97,.32,.018),12);
   if(FirstPerson){
     V3 L=Glove-Axis*10+S*1.4,U=Glove-F*8-Up(7)+S*3;
     for(int t=0;t<12;t++){
        auto Loop=[&](double p){return FMath::Lerp(L,U,p)-Up((9.+1.6*FMath::Sin(Clock*3.6))*4*p*(1-p))+S*(4.7*FMath::Sin(PI*p));};
        G.Rod(Loop(t/12.),Loop((t+1)/12.),.45,t==10?Fire:Trim,6);
     }
     for(int j=-7;j<=11;j++){
       V3 A=Glove+Axis*(1.38*j);G.Rod(A,A+Axis*.52,2.2,j%5==0?Trim:Shell,12);
     }
     for(int k:{-1,1}){
       V3 A=Top+S*k*1.88;
       G.Panel(A-Axis*13,A-Axis*5+F*.41,A+F*3,A-F*2,Shell);
       for(int j=0;j<2;j++)G.Rod(A-Axis*(1+j*3),A-Axis*(1+j*3)+S*k*.69,.74,Steel,10);
     }
     G.Rod(Top-Axis*7,Top-Axis*6,1.96,Stitch,12);
     G.Rod(Glove-Axis*11,Glove-Axis*11+F*6,1.79,Fire,10);
   }
   for(int j=0;j<2-i;j++)G.Rod(Mid+Shaft*(j*3),Mid+Shaft*(j*3+2),1.95,Fire,10);
   G.Rod(Top-F*6,Top+F*4,2.53,Trim,9);
   G.Rod(Top-S*3,Top+S*3,1.18,Steel,8);
   if(FirstPerson){
      V3 Rear=Top-F*6.8;
      G.Rod(Top-F*4,Rear,2.78,Web,14);
      auto Rim=[&](int k){return S*FMath::Cos(k*PI/7.)+Up(FMath::Sin(k*PI/7.));};
      for(int k=0;k<14;k++){
        V3 A=Rim(k),B=Rim(k+1);
        G.Panel(Rear+A*2.78,Rear+B*2.78,Rear+B*2.37-F*.56,Rear+A*2.37-F*.56,Steel*.59);
        G.Panel(Rear+A*2.37-F*.56,Rear+B*2.37-F*.56,Rear+B*.67-F*.66,Rear+A*.67-F*.66,Trim);
        G.Panel(Rear+A*.67-F*.66,Rear+B*.67-F*.66,Rear-F*.68,Rear-F*.68,Web);
      }
      for(int j:{-1,1}){
         V3 A=Mid+S*j*.85-F*1.52;
         G.Rod(A,A+Shaft*10,.16,Stitch,5);
         G.Rod(Mid-F*1.73+S*j*.24,Mid-F*1.73+S*j*.24+Shaft*8,.18,Web,6);
      }
   }
   for(int j=0;j<9;j++){
      auto Point=[&](double t){return FMath::Lerp(Top,Tip,t)+Up(1.86*FMath::Sin(t*PI));};
      V3 A=Point(j/9.),B=Point((j+1)/9.);
      G.Rod(A,B,1.44-.094*j,Steel*.61,7);
      if(FirstPerson){
        for(int k:{-1,1}){
          V3 M=S*(k*.65);
          G.Panel(A+M,B+M,B+M+Up(3.9-.38*j),A+M+Up(4.28-.38*j),Steel*(.32+.047*j));
          G.Panel(A+M,B+M,B+M+Up(.87),A+M+Up(1.04),Steel*1.16);
          G.Rod(A+M+Up(4.28-.38*j),B+M+Up(3.9-.38*j),.21,Steel*.94);
        }
      }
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
