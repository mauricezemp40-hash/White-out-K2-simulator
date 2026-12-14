using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    sealed class Schist {
        public Vector3[] points;
        public int[] faces;
    }
    static Schist[] schist;
    int stoneCount;
    static void LoadStoneLibrary(){
        using var data=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("FieldStones").bytes));
        if(data.ReadUInt32()!=0x31525753||data.ReadInt32()!=12)throw new InvalidDataException("Schiefer");
        var library=new Schist[24];
        for(int i=0;i<library.Length;i++){
            int n=data.ReadInt32(),m=data.ReadInt32();
            var asset=new Schist{points=new Vector3[n],faces=new int[m]};
            for(int j=0;j<n;j++)asset.points[j]=new Vector3(data.ReadSingle(),data.ReadSingle(),data.ReadSingle());
            for(int j=0;j<m;j++)asset.faces[j]=data.ReadInt32();
            library[i]=asset;
        }
        schist=library;
    }
    void Boulder(Vector3 center,float rx,float rz,float h,float slant,float cap){
        if(schist==null)LoadStoneLibrary();
        int kind=Random.Range(0,12);
        float spin=R(-PI,PI),c=Cos(spin),s=Sin(spin);
        float patina=R(.58f,.95f);
        float tilt=R(-.26f,.19f);
        bool high=h>1.67f||h>.56f&&Vector3.Distance(center,sites[0])<90;
        var asset=schist[kind*2+(high?0:1)];
        int start=rockVerts.Count;
        foreach(var v in asset.points){
            float u=v.x*c-v.z*s,w=v.x*s+v.z*c;
            float top=v.y+slant*u+tilt*w;
            float y=h*(top-.07f);
            if(top<0)y-=Max(rx,rz)*Clamp01(-top)*.93f;
            var q=center+new Vector3(rx*u,y,rz*w);
            float crystal=high?N(q.x+.21f*q.z,q.y,.93f):.1f*u;
            float layer=Ease(.54f,1,top+crystal*.2f)*cap;
            rockVerts.Add(q);
            rockColors.Add(new Color(Clamp01(patina+.2f*crystal-.44f*layer),0,layer,Clamp(.59f+.39f*Ease(-.16f,.73f,top)+.19f*crystal,.3f,1)));
        }
        foreach(var index in asset.faces)rockTris.Add(start+index);
        stoneCount++;
    }
}
