using UnityEngine;
using static UnityEngine.Mathf;
using System.Collections.Generic;

// QA only. Check connectivity on the actual triangulation. No path is saved.
sealed partial class RidgeWorld {
    public bool TerrainLink(int start,int end){
        int Key(Vector3 pt)=>RoundToInt((pt.x-WestK)*Sub/dx)+MapW*RoundToInt((pt.z-SouthK)*Sub/dz);
        int a=Key(resting[start]),b=Key(resting[end]);
        var seen=new HashSet<int>{a};
        var queue=new Queue<int>();queue.Enqueue(a);
        var delta=new[]{1,-1,MapW,-MapW,MapW-1,1-MapW};
        int minX=Min(a%MapW,b%MapW)-125,maxX=Max(a%MapW,b%MapW)+125;
        int minZ=Min(a/MapW,b/MapW)-125,maxZ=Max(a/MapW,b/MapW)+125;
        while(queue.Count>0){
            int current=queue.Dequeue();
            if(current==b)return true;
            foreach(int d in delta){
                int k=current+d;
                if(k<0||k>=ground.Length||k%MapW<Max(2,minX)||k%MapW>Min(MapW-3,maxX)||
                    k/MapW<Max(2,minZ)||k/MapW>Min(MapH-3,maxZ)||seen.Contains(k))continue;
                var step=ground[k]-ground[current];
                if(Abs(step.y)>1.83f*Sqrt(step.x*step.x+step.z*step.z))continue;
                if(k!=b&&Abs(step.y)>1.04f*new Vector2(step.x,step.z).magnitude&&Normal(ground[k].x,ground[k].z,2).y<.43f)continue;
                seen.Add(k);queue.Enqueue(k);
            }
        }
        return false;
    }
}
