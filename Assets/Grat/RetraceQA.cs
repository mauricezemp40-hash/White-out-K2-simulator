using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using Cmd=RidgeGame.Control;

public partial class Expedition {
    // Navigate home with the track a player can reveal on the map, using the normal controls.
    IEnumerator Retrace(){
        var r=ridge;var t=r.world;
        var way=r.track.ToArray();
        int j=way.Length-1,lastCamp=6,stuck=0,missed=0;
        float heading=0;
        const float dt=.04f;
        int end=r.recoveries;
        var last=r.p;
        bool rest=false;
        Debug.Log("RETURN_START "+r.p+" samples "+way.Length+" summited "+r.summited);
        if(!r.summited||j<375){CheckGrat(false,"summit archive");yield break;}
        for(int i=0;i<212000;i++){
            var camp=r.CampNearby();
            if(camp>=0&&camp<lastCamp){
                Debug.Log("RETURN_CAMP "+camp+" at "+r.p+" time "+r.activeSeconds);
                if(camp==0)break;
                lastCamp=camp;
                r.CampMode(true);r.Rest(60);r.CampMode(false);
            }
            bool approach=lastCamp==2&&Distance(t.resting[1],r.p)<22;
            var direction=(approach?t.resting[1]:way[j])-r.p;
            if(!approach&&direction.magnitude<5.3f&&j>0){j--;continue;}
            if(i%40==0){
                if(Distance(r.p,last)<.21f&&!rest)stuck++;else stuck=0;
                last=r.p;
                if(i%2000==0||stuck==6){
                    Debug.Log($"RETURN {i} at {r.p} target {j} {way[j]} {r.phase} slope {r.onSlope} life {r.logbook.health:F1} heat {r.logbook.heat:F0} air {r.logbook.air:F0} {r.tip} {r.toast} reset {r.recoveries}");
                    yield return null;
                }
                if(stuck>9||r.recoveries>end)break;
                if(stuck>4&&j>0&&missed<10){j--;missed++;stuck=0;}
            }
            direction.y=0;
            float bearing=Atan2(direction.x,direction.z)*Rad2Deg;
            if(r.strength<18)rest=true;
            if(r.strength>92)rest=false;
            bool cold=r.logbook.heat<39&&r.logbook.meals>0;
            Cmd c=new Cmd{meal=cold&&(r.Standing||r.AnchoredRest),wipe=r.visor>.6f,light=!r.lamp&&r.night>.4f,
              bottle=r.logbook.air<68&&!r.MaskOn&&r.logbook.reserve>0||r.MaskOn&&r.logbook.air>97};
            if(r.climbing){
                var v=Quaternion.Euler(0,bearing-r.facing,0)*forward;
                c.move=r.onSlope?new Vector2(v.x,v.z):Vector2.down;
                if(stuck>0)c.move=new Vector2(stuck>2?-1:1,-.12f);
                if(cold||rest){c.gHold=true;c.move=Vector2.zero;}
                if(r.NeedsHand){c.lmb=r.rockHand==0;c.rmb=!c.lmb;}
                c.run=true;
            }else{
                heading=bearing;
                if(stuck>0)heading+=stuck>2?-62:62;
                r.view.Set(heading,26);
                var n=t.FloorNormal(r.p);
                float drop=r.p.y-t.Height(r.p.x+Sin(heading*Deg2Rad)*.55f,r.p.z+Cos(heading*Deg2Rad)*.55f);
                c.move=Vector2.up;c.run=n.y>.859f&&drop<.21f;
                c.f=n.y<.781f||drop>.438f||stuck==3;
                c.gHold=n.y<.848f||drop>.322f;
            }
            r.Tick(c,dt);
        }
        CheckGrat(r.CampNearby()==0&&r.summited&&r.recoveries==end,"K2 return "+r.p+" track "+j+" missed "+missed+" falls "+r.slips+" accidents "+r.recoveries+" time "+r.activeSeconds);
        yield return Snap("Rueckkehr");
    }
}
