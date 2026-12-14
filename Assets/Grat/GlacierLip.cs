using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed partial class RidgeWorld {
    // The physical opening remains the sampled 32-row slot. Ice hangs below
    // its rim, with the root of every shard embedded in a real wall triangle.
    void FlutedLip(Break f,MaterialPropertyBlock block){
        var rng=new System.Random((f.x*3193+f.z*137)^16243);
        float V(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
        var points=new List<Vector3>();var color=new List<Color32>();var tris=new List<int>();
        void Add(Vector3 pt,float cold,float depth){
            points.Add(pt);color.Add(new Color(.19f+.65f*cold,cold,.72f-.61f*cold,1-.61f*depth));
        }
        for(int side=-1;side<=1;side+=2){
            int edge=side>0?0:Break.Rows;
            for(int c=4;c<f.cols-4;c++){
                int j=edge;
                while(j> -1&&j<=Break.Rows&&Abs(j-edge)<Break.Rows-2){
                    var v=f.Lip(c,j);
                    if(PaddedHeight(f.x+c/6f,f.z+2f*j/Break.Rows)-v.y>.45f)break;
                    j+=side;
                }
                if(Abs(j-edge)>=Break.Rows-2)continue;
                var a=f.Lip(c,j-side);var b=f.Lip(c,j);
                var axis=b-a;
                if(axis.y>-.32f)continue;
                float band=Sin(c*.37f+f.x*1.53f)+Cos(c*.145f+side*1.74f);
                if(band<-.58f)continue;
                int count=band>.35f?3:1;
                for(int k=0;k<count;k++){
                    float off=V(.02f,.97f);
                    var across=f.Lip(c+1,j-side);
                    // interpolate just inside the same triangle as the visible wall
                    float sink=Clamp(.21f/(-axis.y),.04f,.46f);
                    var root=a+(across-a)*off*(1-sink)+axis*sink;
                    if(Abs(root.y-a.y)>1.16f)continue;
                    float width=V(.027f,.103f)*(k==0?1.73f:.91f);
                    float drop=V(.18f,1.3f)*(1+Max(0,band)*.58f);
                    var tip=root+down*drop+forward*(.26f*side)+right*V(-.11f,.11f);
                    int start=points.Count;
                    float phase=V(0,PI);
                    for(int ring=0;ring<3;ring++){
                        float u=ring==0?0:ring==1?.29f:1;
                        var spine=Vector3.Lerp(root,tip,u)+forward*(ring==1?.12f*side:0);
                        for(int i=0;i<5;i++){
                            float th=phase+2*PI*i/5;
                            float r=width*(ring==0?1.23f:ring==1?.69f:.063f)*V(.7f,1.21f);
                            Add(spine+r*new Vector3(Cos(th),0,Sin(th)),.45f+.48f*u,.12f+.29f*u);
                            if(ring==0)continue;
                            int m=start+5*ring+i,n=start+5*ring+(i+1)%5;
                            tris.Add(m-5);tris.Add(n-5);tris.Add(m);
                            tris.Add(m);tris.Add(n-5);tris.Add(n);
                        }
                    }
                }
            }
        }
        if(points.Count==0)return;
        var trim=Install("Bruchsaum "+fractures.Count,points.ToArray(),color.ToArray(),tris.ToArray(),false);
        trim.GetComponent<MeshRenderer>().SetPropertyBlock(block);
    }
}
