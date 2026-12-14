using System;
using System.IO;
using System.Globalization;
using System.Text;
using UnityEngine;

// Runs only in the local export copy, never in the actual expedition.
public static class SourceBridge {
    static string folder;
    static void Vec(BinaryWriter b, Vector3 v) {b.Write(v.x);b.Write(v.y);b.Write(v.z);}
    static int count;
    static long verts, faces;
    static void MeshOut(BinaryWriter b, MeshFilter mf,Transform parent,bool rig=false){
        var m=mf.sharedMesh;
        if(!m || !mf.TryGetComponent<MeshRenderer>(out var r) || (!rig && !r.enabled))return;
        if(!m.isReadable)throw new Exception("Unreadable "+m.name);
        var v=m.vertices;var n=m.normals;var c=m.colors32;var idx=m.triangles;
        if(idx.Length==0)return;
        var mat=r.sharedMaterial;
        var path=mf.name;
        for(var t=mf.transform.parent;t && t!=parent;t=t.parent)path=t.name+"/"+path;
        var map=rig?Matrix4x4.identity:parent.worldToLocalMatrix*mf.transform.localToWorldMatrix;
        var norm=map.inverse.transpose;
        b.Write(path);b.Write(mat?mat.shader.name:"");
        b.Write(mf.GetComponent<Collider>()!=null || mf.name.StartsWith("K2 • "));
        Vec(b,mf.transform.localPosition);
        b.Write(v.Length);b.Write(idx.Length);
        var single=(Color32)(mat&&mat.HasProperty("_BaseColor")?mat.GetColor("_BaseColor"):Color.white);
        for(int i=0;i<v.Length;i++){
            Vec(b,map.MultiplyPoint3x4(v[i]));
            Vec(b,n.Length==v.Length?norm.MultiplyVector(n[i]).normalized:Vector3.up);
            var a=c.Length==v.Length?c[i]:single;
            b.Write(a.r);b.Write(a.g);b.Write(a.b);b.Write(a.a);
        }
        if(map.determinant<0)Array.Reverse(idx);
        byte[] data=new byte[idx.Length*4];Buffer.BlockCopy(idx,0,data,0,data.Length);b.Write(data);
        count++;verts+=v.Length;faces+=idx.Length/3;
    }
    static void Dump(Transform root,string key,bool rig=false) {
        count=0;verts=faces=0;
        using var f=new BinaryWriter(new BufferedStream(File.Create(Path.Combine(folder,key+".k2bin")),1048576));
        f.Write(0x324b5753);f.Write(0);
        foreach(var filter in root.GetComponentsInChildren<MeshFilter>(rig))MeshOut(f,filter,root,rig);
        f.Seek(4,SeekOrigin.Begin);f.Write(count);
        Debug.Log($"BRIDGE_MESH {key} groups={count} vertices={verts} triangles={faces}");
    }
    static void Sound(){
        string dir=Path.Combine(folder,"Audio");Directory.CreateDirectory(dir);
        for(int type=0;type<25;type++)for(int variant=0;variant<3;variant++){
            float[] data=RidgeSound.ExportSample(type,variant);
            using var b=new BinaryWriter(File.Create(Path.Combine(dir,$"SW_{type:D2}_{variant}.wav")));
            b.Write(Encoding.ASCII.GetBytes("RIFF"));b.Write(36+data.Length*2);
            b.Write(Encoding.ASCII.GetBytes("WAVEfmt "));b.Write(16);b.Write((short)1);b.Write((short)1);
            b.Write(24000);b.Write(48000);b.Write((short)2);b.Write((short)16);
            b.Write(Encoding.ASCII.GetBytes("data"));b.Write(data.Length*2);
            foreach(var s in data)b.Write((short)Mathf.RoundToInt(Mathf.Clamp(s,-1,1)*32767));
        }
        Debug.Log("BRIDGE_AUDIO 75");
    }
    public static void Run(){
        try{
            CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
            folder=Path.GetFullPath(Path.Combine(Application.dataPath,"..","..","..","K2_Unreal","SourceData","Capture"));
            Directory.CreateDirectory(folder);
            var w=new RidgeWorld(true);
            Dump(w.root,"World");
            using(var s=new StreamWriter(Path.Combine(folder,"Sites.csv"))){
                s.WriteLine("id,name,x,y,z,standX,standY,standZ,lat,lon");
                for(int i=0;i<7;i++){
                    var p=w.sites[i];var a=w.resting[i];var ll=w.LatLon(p);
                    s.WriteLine($"{i},{RidgeWorld.Stops[i]},{p.x:R},{p.y:R},{p.z:R},{a.x:R},{a.y:R},{a.z:R},{ll.x:R},{ll.y:R}");
                }
                var h=w.P(10935,6757);w.NearMassif(h);h.y=w.Floor(h);var l=w.LatLon(h);
                s.WriteLine($"7,Bottleneck,{h.x:R},{h.y:R},{h.z:R},{h.x:R},{h.y:R},{h.z:R},{l.x:R},{l.y:R}");
            }
            using(var s=new StreamWriter(Path.Combine(folder,"Crevasses.csv"))){
                s.WriteLine("id,column,edge,x,y,z");int j=0;
                foreach(var a in w.fractures){
                    for(int k=0;k<=a.cols;k++)foreach(var side in new[]{0,RidgeWorld.Break.Rows}){
                        var v=a.Lip(k,side);s.WriteLine($"{j},{k},{side},{v.x:R},{v.y:R},{v.z:R}");
                    }j++;
                }
            }
            var hero=new RidgeBody(w,false);
            Dump(hero.root,"Rig",true);
            using(var s=new StreamWriter(Path.Combine(folder,"Motion.csv"))){
                s.WriteLine("clip,frame,part,x,y,z,qx,qy,qz,qw");
                foreach(var key in new[]{"Idle","Walk","Run","Air","Climb"}){
                    Vector3 start=w.resting[0];hero.Reset(start,0);
                    for(int f=0;f<=90;f++){
                        float time=f/30f;
                        var q=start+Vector3.forward*time*(key=="Walk"?2.1f:key=="Run"?4.6f:0f);
                        q.y=w.Floor(q);
                        if(key=="Air") hero.Air(q,0,new Vector3(0,-5,2),time,false);
                        else if(key=="Climb"){
                            float wave=Mathf.Sin(time*Mathf.PI*2);
                            var hand=new[]{q+new Vector3(-.3f,1.58f+.19f*wave,.32f),q+new Vector3(.3f,1.58f-.19f*wave,.32f)};
                            var shoe=new[]{q+new Vector3(-.2f,.3f-.14f*wave,.18f),q+new Vector3(.2f,.3f+.14f*wave,.18f)};
                            hero.Pose(q,hand,shoe,true,.35f,1f/30);
                        }else hero.Walk(q,0,0,0,1f/30,false);
                        foreach(Transform child in hero.root){
                            var v=child.localPosition;var r=child.localRotation;
                            s.WriteLine($"{key},{f},{child.name},{v.x:R},{v.y:R},{v.z:R},{r.x:R},{r.y:R},{r.z:R},{r.w:R}");
                        }
                    }
                }
            }
            Sound();Debug.Log("BRIDGE_OK "+folder);Application.Quit(0);
        }catch(Exception ex){Debug.LogError("BRIDGE_FAILED "+ex);Application.Quit(2);}
    }
}
