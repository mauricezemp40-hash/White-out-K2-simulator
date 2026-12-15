#include "Surface.h"
#include "EngineUtils.h"

void ASpurWalker::RenderGear(FForm& G){
 FLinearColor Metal(.46,.57,.66),Ink(.019,.026,.04),Amber(.96,.18,.019),Frost(.62,.84,.93);
 auto Hook=[&](V3 A,V3 D,V3 S,float W,float H,FLinearColor C){
   V3 Prev=A+S*W;
   for(int i=1;i<=10;i++){V3 P=A+D*(H*FMath::Sin(i*PI*.2))+S*(W*FMath::Cos(i*PI*.2));G.Rod(Prev,P,.67,i==4||i==5?Metal:C,5);Prev=P;}
 };
 auto Draw=[&](V3 Base,V3 Axis,bool Clip,float Turn){
    V3 X,Y;Axis.FindBestAxisVectors(X,Y);
    V3 A=Base+Axis*(6+(1-Turn)*17);
    bool Piton=Veyra&&IceType(Base)==3;
    if(Piton){
       G.Panel(Base-X*2,Base+X*2,A+X*3,A-X*3,Ink);
       G.Rod(A-X*3,A+X*3,1.32,Metal,9);
    }else{
       G.Rod(Base-Axis*3,A,1.58,Metal,9);
       if(Turn<1)for(int j=0;j<8;j++){
          V3 Thread=A-Axis*(3+2*j);
          G.Rod(Thread,Thread-Axis*.45,1.85,Ink,9);
       }
    }
    G.Rod(A-Axis*3,A,1.94,Amber);
    Hook(A+Axis*3,Axis,Y,2,4,Metal);
    V3 End=A+(X*FMath::Cos(Turn*PI*10)+Y*FMath::Sin(Turn*PI*10))*6;
    G.Rod(A,End,.65,Ink);G.Rod(End,End+Axis*4,.99,Amber);
    if(Clip){
       G.Rod(A+Axis*3,A+Axis*6-Up(11),1.35,Ink);
       Hook(A+Axis*6-Up(12),V3::UpVector,Y,2.8,5,Amber);
    }
 };
 for(const auto& K:Pins)Draw(K.Position,K.Axis,K.Clipped,1);
 if(Bore>0)Draw(BoreSpot,BoreNormal,false,Bore);
 if(!Inside&&OnWall()){
   for(int i=0;i<2;i++){
     V3 Glove=Limbs[2*(6+7*i)]->GetComponentLocation(),Side=Forward(Heading+90)*(i?1:-1);
     if(!Veyra&&Hands[i].Held){
       V3 Tip=Hands[i].Contact,Top=Tip-Face*15+Up(4);
       V3 Mid=(Top+Glove)*.5-Face*4;
       if(Hands[i].Timer>.075)Top-=Face*FMath::Sin((Hands[i].Timer-.075)*PI/.115)*17.;
       G.Rod(Glove,Mid,1.85,Ink);G.Rod(Mid,Top,1.61,Metal);
       G.Rod(Top-Face*5,Top,2.4,Ink);G.Rod(Top,Tip,1.32,Metal);
       for(int j=0;j<2-i;j++)G.Rod(FMath::Lerp(Glove,Mid,.40+j*.25),FMath::Lerp(Glove,Mid,.52+j*.25),2.13,Amber);
     }
     if(Shoes[i].Held){
       V3 Toe=Shoes[i].Contact;
       for(int k:{-1,1})G.Rod(Toe-Face*12+Side*k*3,Toe+Side*k*3,.94,Metal);
     }
   }
   if(!FirstPerson)for(int i=0;i<6-Pins.Num();i++){
     V3 Belt=Feet-Forward(Heading)*8+Forward(Heading+90)*(i%2?24:-24)+Up(93-i/2*4);
     V3 Base=Belt-Forward(Heading)*(i/2*5.);
     G.Rod(Base,Base-Up(13),1.2,Metal);G.Rod(Base,Base-Up(3),1.65,Amber);
   }
 }
 auto Scar=[&](V3 K){
    if(V3::DistSquared(K,Feet)>2400*2400)return;
    V3 N=Normal(K),X,Y;N.FindBestAxisVectors(X,Y);
    if(Veyra){
      if(V3::DistSquared(K,Feet)>550*550)return;
      const bool StoneCut=IceType(K)==3;
      FRandomStream Split(FMath::FloorToInt(K.Z*7+K.Y));
      for(int i=0;i<7;i++){
         float W=i*.898+Split.FRandRange(-.29,.29);
         V3 D=X*FMath::Cos(W)+Y*FMath::Sin(W);
         V3 B=K+N*.54+D*Split.FRandRange(1.8,3.5);
         V3 C=K+N*.49+D*Split.FRandRange(3.8,6.8)+X*Split.FRandRange(-1.7,1.7);
         G.Rod(K+N*.58,B,.19,StoneCut?Ink:Metal,4);
         G.Rod(B,C,.085,StoneCut?Ink:Frost,3);
         G.Panel(K+N*.88,B,B+D*.36+X*.21,K+N*.49+Y*1.36,StoneCut?Ink:Frost*.61);
      }
      return;
    }
    for(int i=0;i<5;i++){
      V3 A=K+N*1.2;
      V3 Delta=X*FMath::Cos(i*1.26)+Y*FMath::Sin(i*1.26);
      V3 B=A+Delta*(i%2?5:8);G.Rod(A,B,.4,Frost,3);
      G.Rod(B,B+Delta*4+X*2,.23,Metal,3);
    }
 };
 for(V3 P:Cuts)Scar(P);
 if(GetNetMode()!=NM_Standalone)for(TActorIterator<ASpurWalker> It(GetWorld());It;++It)if(*It!=this){
    for(auto K:It->SharedChips)Scar(K);
    for(auto& K:It->SharedPins)Draw(K.Position,K.Axis,K.Clipped,1);
 }
 if(Seam&&!Broken&&DistanceXY(Feet,V3(1990,0,0))<2300){
    for(int i=0;i<2;i++){
      int n=Stress>0?17:7;
      V3 Prev=V3::ZeroVector;
      for(int k=0;k<=n;k++){
        double X=1820+226*i+18*FMath::Sin(1.27*k+4*i)+4*FMath::Sin(k*4.1);
        double Y=(k-8)*20;
        double Height=2+2*FMath::Sin((Y/23+8)*.7+(X-1640)*.0145)-Stress*20*Sat(1-FMath::Abs(X-2000)/345.);
        V3 Now(X,Y,Height+.58);
        if(k)G.Rod(Prev,Now,.79+1.44*Stress,FLinearColor(.021,.076,.112),5);
        Prev=Now;
      }
    }
 }
 if(ShardAge<1.24){
   for(int i=0;i<(OnLip?34:10);i++){
     double T=ShardAge-i*.004;if(T<0)break;
     V3 A=ChipSpot+Forward(87*i)*((55+i*3)*T)+Up((97-13*(i%7))*T-490*T*T);
     if(A.Z<Z(A))continue;
     double R=1.7+i%4;G.Panel(A+Up(R),A+Forward(i*27)*R,A-Up(R),A-Forward(i*27)*R*.7,Frost);
   }
 }
}
