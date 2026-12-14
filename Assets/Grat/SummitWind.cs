using UnityEngine;
using System.Collections.Generic;

sealed partial class RidgeGame {
    // Feed the GPU real crest locations and initial phases. Each group of
    // particles follows one plume. No per-frame scene objects or raycasts.
    MeshRenderer mountainSnow;
    void SummitWind(){
        var random=new System.Random(317777);
        float Rand(float low,float high)=>Mathf.Lerp(low,high,(float)random.NextDouble());
        var anchors=new List<Vector3>();
        var coordinates=new List<Vector2>();
        var properties=new List<Vector4>();
        var faces=new List<int>();
        void Group(Vector3 source,int count,float radius,float trail,float density){
            for(int i=0;i<count;i++){
                int at=anchors.Count;
                var pos=source+radius*new Vector3(Rand(-.32f,.32f),Rand(-.23f,.13f),Rand(-.29f,.29f));
                Vector4 data=new(radius*Rand(.74f,1.19f),trail*Rand(.78f,1.19f),(i+Rand(0,.78f))/count,density*Rand(.63f,1.15f));
                for(int j=0;j<4;j++){
                    anchors.Add(pos);coordinates.Add(new Vector2((j%2)*2-1,(j/2)*2-1));properties.Add(data);
                }
                faces.Add(at);faces.Add(at+2);faces.Add(at+1);
                faces.Add(at+1);faces.Add(at+2);faces.Add(at+3);
            }
        }
        Group(world.sites[6]+new Vector3(-52,7,-31),28,73,540,.21f);
        Group(world.sites[6]+new Vector3(25,-3,-62),16,56,255,.27f);
        foreach(var peak in world.plumeSources){
            if(peak.y<2070||random.NextDouble()<.72)continue;
            Group(peak,9,Rand(21,63),Rand(83,288),Rand(.071f,.156f));
        }
        // Broken low clouds travel across the big walls behind base camp.
        for(int i=0;i<78;i++){
            var q=world.P(Rand(9375,11940),Rand(4360,6150));
            if(q.y<525||q.y>2600)continue;
            Group(q,5,Rand(101,219),Rand(151,562),Rand(.054f,.124f));
        }
        var mesh=new Mesh{name="Schneefahnen • Karakorum"};
        mesh.SetVertices(anchors);mesh.SetUVs(0,coordinates);mesh.SetUVs(1,properties);mesh.SetTriangles(faces,0);
        var bounds=mesh.bounds;bounds.Expand(2100);mesh.bounds=bounds;
        var obj=Kit.Node(world.root,"Höhenwind",Vector3.zero).gameObject;
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        var mat=new Material(Resources.Load<Shader>("SnowBanner"));mat.SetTexture("_Density",Field());
        mountainSnow=obj.AddComponent<MeshRenderer>();
        mountainSnow.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        mountainSnow.sharedMaterial=mat;mountainSnow.enabled=!reduceWind;
    }
}
