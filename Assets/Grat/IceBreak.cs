using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    // Replace individual pairs of DEM subcells with densely tessellated fractures.
    // The boundary still uses the straight edges of the surrounding triangles.
    public sealed class Break {
        public int x,z,cells,cols;
        public const int Rows=32;
        public Vector3[] vertices;
        public Vector3 Lip(int col,int row)=>vertices[col+(cols+1)*row];
        public Vector3 Middle=>Lip(cols/2,Rows/2);
        public float Height(float a,float b){
            a=Clamp((a-x)*6,0,cols-.0001f);b=Clamp((b-z)*Rows*.5f,0,Rows-.0001f);
            int i=(int)a,j=(int)b;a-=i;b-=j;
            float l=Lip(i,j).y,r=Lip(i+1,j).y,u=Lip(i,j+1).y,v=Lip(i+1,j+1).y;
            return a+b<=1?l+(r-l)*a+(u-l)*b:v+(r-v)*(1-b)+(u-v)*(1-a);
        }
    }
    public readonly List<Break> fractures=new();
    readonly Dictionary<int,Break> broken=new();
    public int[] CutGrid(int w,int h,int first){
        var grid=Grid(w,h);
        int write=0;
        for(int j=0;j<h-1;j++)for(int i=0;i<w-1;i++){
            if(broken.ContainsKey(first+j*MapW+i))continue;
            int at=6*(j*(w-1)+i);
            if(write!=at)System.Array.Copy(grid,at,grid,write,6);
            write+=6;
        }
        if(write!=grid.Length)System.Array.Resize(ref grid,write);
        return grid;
    }
    public bool AtLip(Vector3 v){
        float x=(v.x-WestK)*Sub/dx,z=(v.z-SouthK)*Sub/dz;
        if(!broken.TryGetValue((int)z*MapW+(int)x,out var f))return false;
        return x>f.x+1&&x<f.x+f.cells-1;
    }
    void Icefall(){
        var rng=new System.Random(6477);
        void Split(int x,int z,int cells){
            if((z+1)%Sub==0)z++;
            if(z<=2||z>MapH-5||x<=2||x+cells>=MapW-3)return;
            var start=ground[(z+1)*MapW+x+cells/2];
            foreach(var s in sites)if((new Vector2(s.x-start.x,s.z-start.z)).magnitude<cells*dx/8+47)return;
            for(int i=-1;i<=cells;i++)for(int k=-2;k<4;k++)if(broken.ContainsKey((z+k)*MapW+x+i))return;
            var f=new Break{x=x,z=z,cells=cells,cols=cells*6};
            int w=f.cols+1,h=Break.Rows+1;
            f.vertices=new Vector3[w*h];var col=new Color32[w*h];
            float length=cells*dx/Sub,phase=(float)rng.NextDouble()*27;
            for(int i=0;i<w;i++){
                float a=i/6f,dist=a*dx/Sub;
                float middle=1+.32f*Sin(dist*.119f+phase)+.074f*Sin(dist*.59f+phase)+.032f*Sin(dist*1.8f);
                float end=Ease(0,7,Min(dist,length-dist));
                float radius=(1.66f+.39f*Sin(dist*.28f+phase)+.21f*Sin(dist*.69f))*end;
                for(int j=0;j<h;j++){
                    float b=2f*j/(h-1);
                    float px=WestK+(x+a)*dx/Sub,pz=SouthK+(z+b)*dz/Sub;
                    float side=(b-middle)*dz/Sub;
                    float top=AlpineHeight(px,pz);
                    float width=Abs(side);
                    float cut=Ease(radius+.34f,radius-.71f,width);
                    float foot=Ease(radius+.15f,.04f,width);
                    float depth=(cut*8.3f+foot*8.2f)*end*(1+.16f*Sin(dist*.3f+phase));
                    float rim=Ease(1.98f,.01f,Abs(width-radius))*.47f*end;
                    float ice=Ease(.1f,1.35f,depth);
                    int n=j*w+i;
                    f.vertices[n]=new Vector3(px,top-depth+rim,pz);
                    col[n]=new Color(.16f+.68f*ice,ice,.7f-.59f*ice,Lerp(.94f,.041f,Ease(.1f,11,depth)));
                }
            }
            for(int i=0;i<cells;i++)for(int k=0;k<2;k++)broken.Add((z+k)*MapW+x+i,f);
            fractures.Add(f);
            var shell=Install("Spaltenzone "+fractures.Count,f.vertices,col,Grid(w,h),true);
            var iceFace=new MaterialPropertyBlock();iceFace.SetFloat("_Rift",1);
            shell.GetComponent<MeshRenderer>().SetPropertyBlock(iceFace);
            FlutedLip(f,iceFace);
        }
        int bx=RoundToInt((sites[0].x-WestK)*Sub/dx),bz=RoundToInt((sites[0].z-SouthK)*Sub/dz);
        Split(bx-9,bz+16,18);
        Split(bx+9,bz+23,22);
        for(int j=0;j<2400&&fractures.Count<156;j++){
            int x=rng.Next(19,MapW-34),z=rng.Next(10,MapH-9);
            var pt=ground[(z+1)*MapW+x];
            if(pt.y<205||pt.y>1340||Normal(pt.x,pt.z,6).y<.935f)continue;
            int cells=rng.Next(8,28);
            Split(x,z,cells);
            if(j%2==0)Split(x-5,z+5,cells);
        }
        // Short transverse faults cut into the lower tongue too. Offset pairs
        // stop at different points, leaving a choice of detour or ladder.
        void LowBreak(float east,float north,int spans){
            int col=RoundToInt((east-WestK)*Sub/dx)-spans/2;
            int row=RoundToInt((north-SouthK)*Sub/dz)-1;
            Split(col,row,spans);
        }
        LowBreak(10430,1752,21);LowBreak(10458,1770,17);
        LowBreak(10662,1960,19);LowBreak(10703,1986,24);
        LowBreak(10856,1920,16);LowBreak(10930,1958,19);
        LowBreak(11088,2144,23);LowBreak(11142,2173,14);
        LowBreak(11388,2245,21);LowBreak(11418,2271,14);
        LowBreak(11480,2450,17);LowBreak(11621,2435,22);
        LowBreak(11782,2670,14);LowBreak(11730,2688,17);
        LowBreak(12081,2815,16);LowBreak(12146,2847,18);
        LowBreak(12219,3152,17);LowBreak(12307,3239,16);
        LowBreak(12486,3386,18);LowBreak(12603,3632,17);
        Debug.Log("K2_FRACTURES "+fractures.Count+" first "+fractures[0].Middle);
    }
    public float LipDepth(Vector3 at){
        float u=(at.x-WestK)*Sub/dx,v=(at.z-SouthK)*Sub/dz;
        if(!broken.TryGetValue((int)u+(int)v*MapW,out var f))return 0;
        return PaddedHeight(u,v)-f.Height(u,v);
    }
    float PaddedHeight(float u,float v){
        int i=(int)u,j=(int)v;u-=i;v-=j;
        int k=j*MapW+i;
        float a=ground[k].y,b=ground[k+1].y,c=ground[k+MapW].y,d=ground[k+MapW+1].y;
        return u+v<=1?a+(b-a)*u+(c-a)*v:d+(b-d)*(1-v)+(c-d)*(1-u);
    }
}
