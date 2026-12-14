using UnityEngine;
using static UnityEngine.Mathf;

// One longitudinal metre per row. Both alternatives share terraces, but no
// surveyed section between the fork and the upper terrace crosses the divide.
public static class Route
{
    public const int End=1520, Split=92, Join=1210, Lip=168, FarLip=175;
    public struct Step {
        public int lo,hi; public float grade;
        public Step(int z,int length,float rise){lo=z;hi=z+length;grade=rise/length;}
    }
    public static readonly Step[] steps={
        new(38,3,5), new(257,6,15), new(276,7,19), new(431,5,11),
        new(592,8,22), new(615,6,15), new(814,8,24), new(936,7,17),
        new(1080,9,24), new(1103,6,17), new(1328,4,9), new(1440,5,10)
    };
    public static float S(float a,float b,float z)=>SmoothStep(0,1,InverseLerp(a,b,z));
    public static float Shift(float z)=>18*Sin(z*.019f)+26*Sin(z*.009f)-26*Sin(z*.009f)*S(1220,1490,z);
    public static float Fork(float z)=>S(Split,152,z)*S(Join,1110,z);
    public static float X(float z,int side) {
        float mid=Shift(z)*S(8,110,z);
        float f=Fork(z);
        float offset=side<0 ? -39-15*Sin(z*.021f)-8*Cos(z*.044f) : 55+22*Cos(z*.023f)+18*Sin(z*.038f);
        float x=mid+f*offset+S(1210,1290,z)*14*Sin(z*.046f);
        if(side<0 && z>151 && z<192) x=Lerp(x,-24,S(151,164,z)*S(192,179,z));
        return x;
    }
    public static float Center(float z,int side) {
        foreach(var s in steps) if(z>=s.lo-5 && z<=s.hi+5)
            return Lerp(X(z,side),X((s.lo+s.hi)*.5f,side),S(s.lo-5,s.lo,z)*S(s.hi+5,s.hi,z));
        return X(z,side);
    }
    public static int Lane(float x,float z)=>x>(Center(z,-1)+Center(z,1))*.5f ? 1 : -1;
    public static bool Dual(float z)=>z>Split && z<Join;
    public static float Width(float z,int side) {
        if(z<15||z>1500)return 12;
        float w=4.4f+1.4f*Sin(z*.057f)+.9f*Cos(z*.023f);
        if(Dual(z)&&side>0)w*=.75f;
        return Max(1.85f,w)+4*S(65,92,z)*S(140,103,z)+5*S(1150,1200,z)*S(1270,1220,z);
    }
    public static float Alt(float z) {
        float h=0;
        float t=Clamp(z-12,0,1484);
        h+=.345f*t-.235f*Min(t,177)+.055f*Min(Max(t-177,0),1090)+3*Sin(t*.035f)+1.6f*Sin(t*.071f);
        h-= 14*S(1250,1280,z);
        foreach(var s in steps)h+=Clamp(z-s.lo,0,s.hi-s.lo)*s.grade;
        return h;
    }
    public static float Lift(float z,int side) => Alt(z)+(side>0 ? 14*Sin(z*.018f)*S(113,232,z)*S(1180,1090,z) : 0);
    public static bool Gap(float x,float z)=>z>Lip&&z<FarLip&&x<Center(z,-1)+17;
    public static int Wall(float z,float reach=0) {
        for(int i=0;i<steps.Length;i++)if(z>=steps[i].lo-reach&&z<=steps[i].hi+reach)return i;
        return -1;
    }
    public static bool Ice(float z,int side)=>z<70 || (side<0 && z<Join) || z>1400;
    public static float Drift(float z)=>S(300,340,z)*S(407,376,z)+S(654,683,z)*S(747,720,z)+S(1150,1200,z)*S(1300,1250,z);
    public static string Sector(float z,int side) {
        if(z<13)return "Basislager";
        if(z<62)return "Übungsstufe";
        if(z<116)return "Moränenbogen";
        if(z<232)return side<0?"Spaltenfeld":"Gletscherumweg";
        if(z<380)return side<0?"Untere Eisrampe":"Felsrippe";
        if(z<535)return side<0?"Gletscherzunge":"Schuttband";
        if(z<650)return side<0?"Doppelstufe":"Dunkler Kamin";
        if(z<792)return side<0?"Schneebecken":"Steinige Kehre";
        if(z<925)return side<0?"Blauer Bruch":"Felstreppe";
        if(z<1040)return side<0?"Eiskante":"Felsfenster";
        if(z<Join)return side<0?"Obere Eisrampe":"Durchschlupf";
        if(z<1350)return "Eisterrasse";
        if(z<1495)return "Schneerücken";
        return "Lager 1";
    }
}
