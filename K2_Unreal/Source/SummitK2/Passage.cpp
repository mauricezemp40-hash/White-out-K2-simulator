#include "Surface.h"
#include "Materials/MaterialInstanceDynamic.h"

void ASpurWalker::Crew(FForm& G){
 bool Camp=Near<5&&NearDist<4800;
 int a=FMath::Clamp(LocalMark,0,24);
 bool Pair=!Camp&&LocalMark<=24&&a!=8&&a%5!=0&&a!=1&&DistanceXY(Feet,Marks[a])<7800;
 bool IceParty=!Camp&&a==8&&DistanceXY(Feet,Marks[8])<11400;
 bool Draw=(IceParty||Camp||Pair)&&!Inside&&!Front;
 if(Party.Num()==0&&Draw){
    for(int c=0;c<2;c++)for(int i=0;i<18;i++){
      PM* M=Piece();Party.Add(M);
      if(Textile)M->SetMaterial(0,Textile);
      FProcMeshSection* Section=Limbs[2*i]->GetProcMeshSection(0);
      if(Section){
        FProcMeshSection Copy=*Section;
        for(auto& Vertex:Copy.ProcVertexBuffer){
           FColor& Col=Vertex.Color;
           if(Col.R>Col.B*2&&Col.R>38){
              uint8 R=Col.R;
              Col=c?FColor(6,R*.55,R*.63):FColor(R,R*.067,6);
           }
        }
        M->SetProcMeshSection(0,Copy);
      }
    }
 }
 if(!Draw){if(Visitors)for(auto* Part:Party)Part->SetVisibility(false);Visitors=false;return;}
 Visitors=true;
 if(IceParty){
    // Two climbers on a neighbouring pitch. Reproject each contact onto
    // the same triangles as the player's tools, even as the wall curves.
    auto FaceAt=[&](double Y,double H,int Level){
       double x0=Level?229330.:228805.,x1=Level?230690.:229191.;
       for(int t=0;t<12;t++){
          double xm=(x0+x1)*.5;
          if(Z(xm,Y)<H)x0=xm;else x1=xm;
       }
       return V3((x0+x1)*.5,Y,H);
    };
    V3 X=V3::ForwardVector,Y=V3::RightVector;
    V3 Knots[2];
    for(int c=0;c<2;c++){
       double t=Clock*.21+c*.91;
       double Span=.5-.5*FMath::Cos(t);
       double Climb=(c?110130.:108660.)+(c?1130.:454.)*Span;
       double Across=c?41686:41625;
       V3 Base=FaceAt(Across,Climb+12,c)-X*48;
       Base.Z=Climb;
       FTransform P[18];
       int Row=(4*91+int(FMath::Fmod(Clock*21.+c*26.,90.)))*18;
       for(int j=0;j<18;j++){
          P[j]=Motion[Row+j];P[j].AddToTranslation(Base);
       }
       auto ReachJoint=[&](int i,V3 E,V3 Bend,double L,double R){
          V3 A=P[i].GetTranslation(),U=E-A,D=U.GetSafeNormal();
          double s=FMath::Clamp(U.Size(),FMath::Abs(L-R)+.3,L+R-.1);
          double q=(s*s+L*L-R*R)/(2*s);
          V3 J=A+D*q+V3::VectorPlaneProject(Bend,D).GetSafeNormal()*FMath::Sqrt(FMath::Max(0.,L*L-q*q));
          P[i+1].SetTranslation(J);P[i+2].SetTranslation(A+D*s);
          for(int k=i;k<=i+1;k++){
             V3 Axis=(P[k+1].GetTranslation()-P[k].GetTranslation()).GetSafeNormal();
             P[k].SetRotation(FQuat::FindBetweenNormals(-V3::UpVector,Axis));
          }
       };
       for(int i=0;i<2;i++){
          double side=i?1:-1;
          int j=4+i*7;
          double Step=Climb*.051+i*PI;
          // One moving tool, always a planted opposite foot.
          double GripArc=FMath::Max(0.,FMath::Cos(Step)),BootStep=FMath::Max(0.,FMath::Sin(Step));
          V3 Toe=FaceAt(Across+side*23,Climb+27-14*FMath::Sin(Step),c);
          V3 Hook=FaceAt(Across+side*34,Climb+192+17*FMath::Sin(Step),c);
          V3 Aim=Hook-X*(19+14*GripArc)-Up(32);
          ReachJoint(j,Aim,-X+Y*side*.76-Up(.51),34,31);
          ReachJoint(j+3,Toe-X*(25+9*BootStep)+Up(2),X+Y*side,41,41);
          P[j+5].SetRotation(FRotator(-6,side*9,0).Quaternion());
          V3 W=P[j+2].GetTranslation(),H=W+Up(32)+X*(4-11*GripArc);
          G.Rod(W-Up(7),H,1.54,i?FLinearColor(.94,.27,.04):FLinearColor(.081,.197,.26),6);
          G.Rod(H-X*4,H+X*16-Up(3),1.47,FLinearColor(.082,.09,.101),6);
       }
       for(int j=0;j<18;j++){
          PM* Part=Party[c*18+j];Part->SetVisibility(j!=10&&j!=17);
          Part->SetWorldTransform(P[j]);
       }
       Knots[c]=Base+Up(91)-X*7-Y*19;
    }
    const V3 LeftPost=FaceAt(41571,109273,0)-X*23;
    const V3 Right=FaceAt(41571,109561,1)-X*42;
    auto RunCord=[&](V3 A,V3 B,double Length){
       V3 Last=A;
       for(int b=1;b<=24;b++){
          double u=b/24.;
          V3 V=FMath::Lerp(A,B,u)-X*(4*u*(1-u)*Length)-Up(4*u*(1-u)*27);
          G.Rod(Last,V,1.45,FLinearColor(.91,.111,.013),6);
          Last=V;
       }
    };
    RunCord(Knots[0],LeftPost,29);RunCord(LeftPost,Right,54);RunCord(Right,Knots[1],36);
    CampVisitor=Knots[0];
    return;
 }
 const bool Waiting=a==17&&!Camp&&!Crossed.Contains(TEXT("aid-17"));
 V3 Start,End;
 for(int c=0;c<2;c++){
   // On the ice field the pair traverses together, waits at a lip, then
   // returns along the same band. Keep the follower on the same side.
   double Cycle=Clock*(Camp?.52:.136)+c*(Camp?.88:.19)+a*.34;
   V3 X=Camp?Forward(12):(Marks[a+1]-Marks[a]).GetSafeNormal2D(),Y=V3::UpVector^X;
   V3 Pos=Camp?Stops[Near]+X*(503+201*FMath::Sin(Cycle))+Y*(416+c*175):
      Marks[a]+X*(1480+1030*FMath::Clamp(FMath::Sin(Cycle)*1.16,-1.,1.)+c*366)-Y*(142+c*31);
   if(Camp){
      Pos=Land(Pos);
      PushCamp(Pos,44);
   }
   Pos=Land(Pos);
   double Walking=FMath::Cos(Cycle);
   if(!Camp)Walking*=Sat((.866-FMath::Abs(FMath::Sin(Cycle)))*13.);
   if(!Camp&&Normal(Pos).Z<.72){
      // Look for a shelf near the band and refuse a floating pose on a cliff.
      for(int j=1;j<=8;j++){
        V3 Q=Land(Pos+Y*((j%2?1:-1)*j*32));
        if(Normal(Q).Z>.78){Pos=Q;break;}
      }
   }
   double Yaw=X.Rotation().Yaw+(Walking<0?180:0);
   if(Camp&&c==1){Yaw=-124;Pos=Land(Stops[Near]+V3(469,327,0));Walking=0;}
   if(Waiting){
      Pos=Land(Marks[17]+(c?V3(200,133,0):V3(85,167,0)));
      Walking=0;Yaw=c?164:-111;
   }
   double Move=FMath::Abs(Walking);
   const double Reach=Camp&&c==1?.5+.5*FMath::Sin(Clock*.96):0.;
   if(!Camp&&!Waiting&&Move<.05)Yaw+=23*FMath::Sin(Clock*1.13+c);
   int Idle=(int(Clock*30.+31*c)%90)*18;
   int Pace=91*18+(int(Clock*39.+14*c)%90)*18;
   FQuat Q=FRotator(0,Yaw,0).Quaternion();
   for(int k=0;k<18;k++){
     FTransform T;T.Blend(Motion[Idle+k],Motion[Pace+k],Sat(Move*1.5));
     if(Camp&&c==1&&(k<7||(k>=10&&k<=13)||k==17)){
        // Bend from the hip to check the stove. Rotate upper body and pack
        // together, leaving the boots on the same ground throughout.
        V3 Pivot=Up(88);
        FQuat Bend(V3::RightVector,.20+.64*Reach);
        T.SetLocation(Pivot+Bend.RotateVector(T.GetLocation()-Pivot));
        T.SetRotation(Bend*T.GetRotation());
     }
     if(Waiting&&!c){
       V3 Pivot=Up(88);
       double Angle=FMath::Clamp((T.GetLocation().Z-68.)/21.,0.,1.);
       FQuat Hunch(V3::RightVector,(.64+.041*FMath::Sin(Clock*3))*Angle);
       T.SetLocation(Pivot+Hunch.RotateVector(T.GetLocation()-Pivot));
       T.SetRotation(Hunch*T.GetRotation());
     }
     PM* M=Party[c*18+k];M->SetVisibility(true);
     M->SetWorldLocationAndRotation(Pos+Q.RotateVector(T.GetLocation()),Q*T.GetRotation());
   }
   if(!Waiting&&(Hour<6.8||Hour>17.2||Storm>.56)){
      V3 LightBase=Party[c*18+2]->GetComponentLocation()+Forward(Yaw)*12+Up(7);
      G.Rod(LightBase,LightBase+Forward(Yaw)*5,4.25,FLinearColor(.98,.93,.664),10);
   }
   if(c)End=Pos+Up(97);else Start=Pos+Up(97);
 }
 CampVisitor=Start-Up(97);
 if(!Camp){
    V3 Last=Start;
    int Segments=FMath::Clamp(FMath::CeilToInt(V3::Dist(Start,End)/12.),16,86);
    for(int i=1;i<=Segments;i++){
       double u=i/double(Segments);
       V3 P=FMath::Lerp(Start,End,u)-Up(62*4*u*(1-u));
       P.Z=FMath::Max(P.Z,Z(P)+8.);
       G.Rod(Last,P,.91,FLinearColor(.89,.16,.019));Last=P;
    }
 }else{
    V3 O=Land(Stops[Near]+V3(412,237,0));
    G.Rod(O,O+Up(26),13,FLinearColor(.82,.10,.026),12);
    G.Rod(O+Up(26),O+Up(44),21,FLinearColor(.21,.26,.28),16);
    G.Rod(O+Up(44),O+Up(46),22,FLinearColor(.56,.62,.68),16);
    for(int j=0;j<17;j++){
       double u=FMath::Fmod(Clock*.62+j*.071,1.);
       V3 V=O+Up(49+82*u)+V3(7*FMath::Cos(5*u+j),u*u*(27+Wind),0);
       G.Rod(V,V+Up(3),2.5*(1-u),FLinearColor(.6,.66,.72),5);
    }
    // Chords are anchored to the same two poles as the camp geometry.
    const V3 FlagBase=Land(Stops[Near]+(Near?V3(-110,-181,0):V3(537,373,0)));
    const V3 Spacing(20,Near?-57.:64.,0);
    const FLinearColor Tints[]={{.97,.35,.025},{.72,.038,.011},{.013,.23,.37},{.73,.74,.64},{.052,.319,.237}};
    const float Lift=Sat((Wind-3)/31.);
    for(int b=0;b<11;b++){
       auto Cloth=[&](int j,bool tail){
          double u=b+j*.151;
          double Flux=FMath::Sin(u*4.1-Clock*(2.83+.09*Wind));
          V3 P=FlagBase+Spacing*u+Up(205-40*FMath::Sin(u*.31));
          if(tail)P+=V3(7+Lift*(12+5*Flux),Lift*26,(-32.+21*Lift)+6*Flux);
          return P;
       };
       for(int j=0;j<6;j++)G.Panel(Cloth(j,false),Cloth(j,true),Cloth(j+1,true),Cloth(j+1,false),Tints[b%5]);
    }
    V3 Mast=Land(O+V3(296,45,0));
    G.Rod(Mast,Mast+Up(295),2.4,FLinearColor(.34,.39,.45));
    for(int j=0;j<13;j++){
       auto Hem=[&](int k){return Mast+Up(284.-k*.69+5*FMath::Sin(Clock*(3.5+.118*Wind)-k*.7))+V3(k*3,k*(3+Lift*6),-k*(1-Lift)*4.);};
       G.Panel(Hem(j),Hem(j+1),Hem(j+1)-Up(37-j),Hem(j)-Up(38-j),j%4?FLinearColor(.97,.17,.017):FLinearColor(.71,.75,.67));
    }
 }
}
void ASpurWalker::RenderLife(FForm& G){
 Crew(G);
 bool Closed=!Fragile&&DistanceXY(Feet,V3(87600,85000,0))<14500;
 if(ShowCrust!=Closed){
    ShowCrust=Closed;
    FForm LidMesh;
    if(Closed){
       const FLinearColor Facet(.014,.77,.68),Frost(.012,.22,.87);
       V3 LastEdge[2]{},LastSliver[2]{},LastBase[2]{};
       int rows[2][25]{};
       for(int j=0;j<=54;j++)for(int k=0;k<=24;k++){
          double a=-309+j*(618./54),u=(k-12.)*LipWidth(a)/12.;
          V3 P(87600+u,85000+a+.22*u,0);P.Z=Deck(P);
          float lip=Sat((FMath::Abs(u)-117.)/61.);
          V3 N=V3(-.13+lip*u*.0018,-.09+.06*FMath::Cos(.09*a),1).GetSafeNormal();
          rows[j%2][k]=LidMesh.Vertex(P,N,FMath::Lerp(Frost,Facet,lip*.67f));
          if(j&&k)LidMesh.Quad(rows[1-j%2][k-1],rows[1-j%2][k],rows[j%2][k],rows[j%2][k-1]);
          if(k>0&&k<24)continue;
          int side=k?1:0;
          double thickness=49.+15*FMath::Cos(j*.35)+13*FMath::Sin(j*1.13);
          V3 Low=P-Up(thickness)+V3(3.4*FMath::Cos(double(j)),0,0);
          V3 Mid=FMath::Lerp(P,Low,.33)+V3(k?2.4:-2.4,0,0);
          if(j){
             LidMesh.Panel(LastEdge[side],P,Mid,LastSliver[side],Frost);
             LidMesh.Panel(LastSliver[side],Mid,Low,LastBase[side],Facet);
             if(j%4==1)LidMesh.Rod(Low,Low-Up(11+((j*7)%31)),1.83,Facet,5);
          }
          LastEdge[side]=P;LastSliver[side]=Mid;LastBase[side]=Low;
       }
    }
    LidMesh.Finish(CoverSheet);
 }
 if(Closed&&DistanceXY(Feet,V3(87600,85000,0))<2600){
    V3 Last=Feet;
    for(int k=0;k<21;k++){
       V3 P(87472+k*13,84895+7*FMath::Sin(2.*k)+k*3.,0);
       P.Z=Deck(P)+.82;
       if(k)G.Rod(Last,P,.57,FLinearColor(.044,.162,.21),4);
       Last=P;
    }
 }
 if(!Inside&&!FirstPerson&&Phase==EPhase::Walk&&BagOn){
    for(int i:{-1,1}){
       V3 A=Feet+Forward(Heading+90)*i*21-Forward(Heading)*8+Up(96-Powder*.8);
       V3 B=A-Up(12)+Forward(Heading)*(2.9*GaitBlend*FMath::Sin(Stride*PI*2+i));
       G.Rod(A,B,1.09,FLinearColor(.16,.21,.24));
       for(int j=0;j<12;j++){
          auto Hook=[&](int k){return B+Forward(Heading)*(3.84*FMath::Cos(PI*k/6))+Up(6*FMath::Sin(PI*k/6));};
          G.Rod(Hook(j),Hook(j+1),.74,j==4?FLinearColor(.78,.12,.017):FLinearColor(.36,.41,.46));
       }
    }
 }
 if(Inside||Front)return;
 // Stable ballistic spray at the last stance foot, drifting downwind.
 if(PlumeDepth>4&&Clock>=PlumeStart&&Clock-PlumeStart<.76f&&Phase==EPhase::Walk){
    V3 Side=V3::UpVector^PlumeDir;
    for(int j=0;j<int(8+1.31*PlumeDepth);j++){
       double t=Clock-PlumeStart-.085*FMath::Abs(FMath::Sin(7.63*j));
       if(t<0)continue;
       double lift=121.+3.1*PlumeDepth+73*FMath::Sin(4.83*j);
       V3 DriftV=Side*(124*FMath::Sin(2.7*j))+V3(0,Wind,0)-PlumeDir*(38.+51.*FMath::Sin(j*3.71));
       V3 P=PlumeOrigin+DriftV*t+Up(t*(lift-490.*t));
       if(P.Z<Z(P))continue;
       double size=(.46+.95*FMath::Abs(FMath::Cos(j*2.7)))*(1.-t);
       G.Panel(P-Side*size,P+Up(size),P+Side*size,P-Up(size),FLinearColor(.74,.84,.96));
    }
 }
 int Grains=FMath::RoundToInt(22+44*Storm+2*Powder+33*Sat(Gust));
 for(int k=0;k<Grains;k++){
    double T=FMath::Fmod(Clock*(.38+.021*Wind)+k*.618,1.);
    V3 P=Feet+V3(1700*FMath::Sin(k*37.1),-1180+2360*T,0);
    P.Z=Z(P)+9+22*FMath::Sin(PI*T)+5*FMath::Sin(double(k));
    if(P.Z>Feet.Z+240||P.Z<Feet.Z-350)continue;
    V3 A=V3(0,4+Wind*.57,2)*FMath::Sin(T*PI);
    G.Panel(P,P+A,P+A+Up(.9),P+Up(1.2),FLinearColor(.57,.68,.78));
 }
}
