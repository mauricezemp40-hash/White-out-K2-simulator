#include "Surface.h"

// All distances are centimetres. This is an authored game hazard with a
// finite path and runout. No random timer can fire it at another location.
namespace {
 V3 FallLine(V3 P){
    return (V3(-.87,.493,0)+V3(0,.16*FMath::Sin(.00048*P.X),0)).GetSafeNormal2D();
 }
 V3 ScatterLane(V3 P){return V3::UpVector^FallLine(P);}
 double Feather(double x){double t=Sat(x);return t*t*(3-2*t);}
 double Divide(double d){return 716*Feather((d-370)/1460);}
}
float ASpurWalker::WeakLayer(V3 P)const{
 if(!Veyra||CrownSpent||FMath::Abs(P.X-404000)>10900||FMath::Abs(P.Y-149000)>11900)return 0;
 const V3 D=P-V3(404000,149000,0);
 const double u=D.X*.868+D.Y*.497;
 const double v=-D.X*.497+D.Y*.868;
 double scale=Feather((10400.-FMath::Abs(u))/2640.)*Feather((8950.-FMath::Abs(v))/3120.);
 double patch=Feather((2010.-FMath::Abs(v-2610.-573*FMath::Sin(u*.00095)))/860.);
 double bed=Feather((1550.-FMath::Abs(v+2980.+384*FMath::Cos(u*.0015)))/820.);
 return scale*FMath::Max(patch,bed);
}
float ASpurWalker::Scour(V3 P)const{
 if(!CrownSpent||FMath::Abs(P.X-SlabOrigin.X)>6300||FMath::Abs(P.Y-SlabOrigin.Y)>5300)return 0;
 V3 A=P-SlabOrigin;
 double d=A|FallLine(SlabOrigin),q=A|ScatterLane(SlabOrigin);
 return Feather((d+1060+96*FMath::Sin(q*.006))/128.)*Feather((1570-d)/640.)*
       Feather((1620-FMath::Abs(q-172*FMath::Cos(.004*d)))/385.);
}
float ASpurWalker::CrownDelta(double X,double Y)const{
 V3 P(X,Y,0);
 if(!CrownSpent||FMath::Abs(X-SlabOrigin.X)>6300||FMath::Abs(Y-SlabOrigin.Y)>5300)return 0;
 V3 A=P-SlabOrigin;
 double d=A|FallLine(SlabOrigin),q=A|ScatterLane(SlabOrigin);
 double loose=(.76+.134*FMath::Sin(.017*q+.008*d)+.091*FMath::Sin(.032*d-.021*q));
 double b=q-Divide(d)*(q<0?-1:1);
 double tail=Feather((d-1410)/1360.)*Feather((4680+461*FMath::Cos(.0023*q)-d)/910.);
 double debris=Feather((980-FMath::Abs(b+94*FMath::Sin(.004*d)))/550.)*tail;
 return -42.*Scour(P)+debris*loose*(q<0?79.:124.);
}
// Generate CPU data only, one resident tile at a time. A scoped preview
// of the settled height field never changes live collision or renders an
// intermediate seam. Every mesh is committed together at the end of the run.
void ASpurWalker::PrepareCrown(){
 for(const auto& Entry:Tiles){
    const FIntPoint K=Entry.Key;
    if(K.X<0||SettledTiles.Contains(K))continue;
    V3 Center(X0+(K.X+.5)*6400,Y0+(K.Y+.5)*6400,0);
    if(FMath::Abs(SlabOrigin.X-Center.X)>=9750||FMath::Abs(SlabOrigin.Y-Center.Y)>=8710)continue;
    TGuardValue<bool> Preview(CrownSpent,true);
    TSharedPtr<FForm> PendingForm=MakeShared<FForm>();
    Tile(Entry.Value,K.X,K.Y,64,1,false,PendingForm.Get());
    SettledTiles.Add(K,PendingForm);
    return;
 }
}
void ASpurWalker::RebuildCrown(bool Prepared){
 int32 Cached=0,Cold=0;
 for(const auto& Entry:Tiles){
    const FIntPoint K=Entry.Key;
    if(K.X<0)continue;
    V3 Center(X0+(K.X+.5)*6400,Y0+(K.Y+.5)*6400,0);
    if(FMath::Abs(SlabOrigin.X-Center.X)>=9750||FMath::Abs(SlabOrigin.Y-Center.Y)>=8710)continue;
    // Reloads and tiles streamed in at the last moment must still work.
    if(Prepared&&SettledTiles.Contains(K)){SettledTiles[K]->Finish(Entry.Value);Cached++;}
    else{Tile(Entry.Value,K.X,K.Y,64,1,false);Cold++;}
 }
 if(Prepared&&QA)UE_LOG(LogTemp,Display,TEXT("SLAB cached=%d fallback=%d"),Cached,Cold);
 SettledTiles.Reset();
}
void ASpurWalker::BreakSlope(V3 P,float Energy){
 if(CrownAge>=0||Energy<265||WeakLayer(P)<.48f||Inside||Phase==EPhase::Knockout||Entrapped>0||Warn>0)return;
 SettledTiles.Reset();SlabOrigin=Land(P);CrownAge=0;CrownHit=false;
 Spatial(34,SlabOrigin,.97);Spatial(28,SlabOrigin+ScatterLane(SlabOrigin)*866,.72);
 Say(TEXT("Anriss im Fahnenfeld   /   seitlich ausweichen oder mit G abstützen"),2.4);
}
void ASpurWalker::SnowSlide(float Dt){
 if(!Veyra)return;
 if(CrownAge<0){
    if(!CrownSpent&&Phase==EPhase::Walk&&WeakLayer(Feet)>.36f&&Brace<=0&&Speed>68){
       if(!Crossed.Contains(TEXT("bowl-voice"))){
          Crossed.Add(TEXT("bowl-voice"));Spatial(34,Feet,.42);
          Say(TEXT("Hohl unter dem Schuh    /    C vorsichtig gehen"),2.4);
       }
       if(SprintV&&Running&&Speed>389&&!Careful&&WeakLayer(Feet)>.84f){
          Change(EPhase::Slide);Velocity3D=FallLine(Feet)*348-Up(38);BreakSlope(Feet,382);
       }
    }
    return;
 }
 const float Old=CrownAge;CrownAge+=Dt;
 const double t=CrownAge;
 if(t<7.25&&int(Old*4)!=int(t*4))PrepareCrown();
 V3 D=FallLine(SlabOrigin),Side=ScatterLane(SlabOrigin);
 const double advance=Feather((t-.56)/6.27);
 const double front=-474+advance*5214;
 V3 Delta=Feet-SlabOrigin;
 const double q=Delta|Side,d=Delta|D;
 if(Old<.63&&t>=.63){Sound(23,.9);Spatial(34,Land(SlabOrigin-D*393),.8);}
 if(!CrownHit&&t>.71&&d<front+460&&d>front-1440&&FMath::Abs(q)<1660&&Phase!=EPhase::Knockout&&Phase!=EPhase::Finish){
    CrownHit=true;
    if(Brace>0||HasRope()||FMath::Abs(q)>1040){
       Reserve=FMath::Max(0.f,Reserve-21);Impact=.52;
       Say(TEXT("Rand des Schneebretts    /    Halt gefunden"),2.4);
    }else{
       Impact=.82;Shock=.6;
       if(Phase==EPhase::Walk||Phase==EPhase::Slide)Change(EPhase::Slide);
       Velocity3D=D*486+Side*(q<0?-104:104)-Up(96);
       if(BagOn&&FMath::Abs(q)<444){
          BagOn=BagOpen=false;Crossed.Add(TEXT("lost-sack"));BagPos=Land(Feet+Side*231+D*853);
          if(Bottle==1){Bottle=0;BottlePos=BagPos;}
          Say(TEXT("Rucksack abgerissen    /    talwärts im Schutt"),3);
       }
    }
 }
 if(CrownHit&&Phase==EPhase::Slide&&t<2.61&&!HasRope()&&Arrest<=0&&Brace<=0){
    V3 Carry=D*540.+Side*(q<0?-154:154.);
    Velocity3D=V3::VectorPlaneProject(Carry,Normal(Feet));
 }
 if(Old<2.68&&t>=2.68&&CrownHit&&!HasRope()&&Arrest<=0&&Brace<=0&&
    FMath::Abs(q)<734&&d<2080&&(Phase==EPhase::Slide||Phase==EPhase::Walk)){
    Change(EPhase::Walk);Feet=Safe=Land(Feet);Speed=ClearSnow=0;Entrapped=18;
    Wish=V3::ZeroVector;Reserve=FMath::Max(0.f,Reserve-29);SnowBank();
    Say(TEXT("Teilweise verschüttet    /    G halten"),3);
 }
 if(t>=7.25){
    CrownAge=-1;CrownSpent=true;Crossed.Add(TEXT("slab-settled"));
    if(SlabCloud)SlabCloud->ClearAllMeshSections();
    if(PowderCloud)PowderCloud->ClearAllMeshSections();
    RebuildCrown(true);
    if(Phase==EPhase::Walk){Feet=Land(Feet);if(Entrapped>0)SnowBank();}
    if(!BagOn)BagPos=Land(BagPos);
    Spatial(34,Land(SlabOrigin+D*2850),.35);
    return;
 }
 if(!SlabCloud||int(Old*30)==int(t*30))return;
 FForm G,Puffs;
 const double crack=Feather(t/.72);
 for(int s:{-1,1}){
    auto Scar=[&](double k){
       double a=crack*s*k*1760;
       return Land(SlabOrigin-D*(660+134*FMath::Cos(a*.011)+35*FMath::Sin(a*.039))+Side*a)+Up(6);
    };
    for(int j=0;j<64;j++)G.Rod(Scar(j/64.),Scar((j+1)/64.),3.+16*advance,FLinearColor(.02,.87,.31),4);
 }
 FRandomStream Draw(13035);
 for(int j=0;j<518;j++){
    double v=Draw.FRandRange(-1597,1597);
    double progress=Feather((t-Draw.FRandRange(.38,1.19))/Draw.FRandRange(4.49,6.33));
    double run=Draw.FRandRange(-751,84)+progress*Draw.FRandRange(2910,5120);
    double split=Divide(run)*(v<0?-1:1);
    double wobble=FMath::Sin(progress*PI)*Draw.FRandRange(-135,135);
    double r=Draw.FRandRange(8,54);
    double dust=j%4?0:Draw.FRandRange(27,99);
    double h=(13+r*.41+FMath::Sin(progress*PI)*(dust+FMath::Abs(wobble)))*Feather((7.25-t)/.91);
    V3 P=Land(SlabOrigin+D*run+Side*(v+wobble+split))+Up(h);
    V3 B=Forward(Draw.FRandRange(-180,180)+progress*261)*r;
    V3 C=(V3::UpVector^B)*Draw.FRandRange(.56,1.07);
    const FLinearColor Frost(0,j%5==0?.53:.07,.74+.24*Draw.FRand());
    if(crack*1750<FMath::Abs(v))continue;
    // Six unequal fracture planes. The bright face turns downhill,
    // then disappears into the debris where the snow comes to rest.
    const double decay=Feather((7.25-t)/.84);
    if((j%3==0)&&PowderCloud){
       float fraction=Feather((t-.53)/1.6);
       float Radius=(85+2.6*r+1.34*dust)*(.53+.69*fraction);
       V3 Center=P+Up((19.+.38*Radius)*fraction)+D*(51+progress*70);
       Billow(Puffs,Center,Radius,decay*(.21+.61*fraction),float(j%101)/101);
    }
    V3 B0=(B+Up(.46*C.Size()*FMath::Cos(j+11.*progress)))*decay;
    V3 C0=(C-Up(.27*r))*decay;
    V3 Knuckle=P+Up(.7*r*decay)-B0*.25;
    V3 Base=P-Up(.72*r*decay);
    V3 Ring[]={P+B0,P+B0*.86+C0*.68,P-B0*.29+C0,P-B0*.92+C0*.21,P-B0*.72-C0*.69,P+B0*.36-C0};
    for(int k=0;k<6;k++){
       V3 L=Ring[k],R=Ring[(k+1)%6];
       G.Panel(L,R,Knuckle,Knuckle,Frost);
       G.Panel(R,L,Base,Base,Frost*.89);
    }
 }
 G.Finish(SlabCloud);
 if(PowderCloud)Puffs.Finish(PowderCloud);
}

void ASpurWalker::Billow(FForm& G,V3 Center,float Size,float Alpha,float Seed)const{
 V3 Eye=Feet+Up(133)-FRotator(Pitch,Look,0).Vector()*(FirstPerson?0:ArmBack);
 V3 N=(Eye-Center).GetSafeNormal();
 V3 X=(N^V3::UpVector).GetSafeNormal();
 if(X.IsNearlyZero())X=V3::ForwardVector;
 V3 Y=(X^N).GetSafeNormal();
 X*=Size*(1.13+.33*Seed);Y*=Size;
 float Day=Sat(.24+FMath::Sin((Hour-6)*PI/12)*1.25);
 float Bright=(.043+.847*Day)*(1-.59*Storm)*(.81+.17*Seed);
 FLinearColor Mask(Seed,Sat(Alpha),Bright);
 int I=G.Vertex(Center-X+Y,N,Mask);G.UV[I]=FVector2D(0,0);
 G.Vertex(Center+X+Y,N,Mask);G.UV[I+1]=FVector2D(1,0);
 G.Vertex(Center+X-Y,N,Mask);G.UV[I+2]=FVector2D(1,1);
 G.Vertex(Center-X-Y,N,Mask);G.UV[I+3]=FVector2D(0,1);
 G.Quad(I,I+1,I+2,I+3);
}
