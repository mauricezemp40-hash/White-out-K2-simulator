using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;
public partial class Expedition {
    void TryGlacier(){
        StartRidge(false,false,true);
        var r=ridge;var t=r.world;
        var home=t.sites[0];
        r.glacierTrial=true;r.seconds=15;r.activeSeconds=15;
        r.logbook.started=true;r.logbook.ascentClock=15;r.logbook.minutes=433;
        r.facing=38;r.UpdateSky();
        var q=t.P(home.x+27,home.z+54);
        t.NearMassif(q);q.y=t.Floor(q);
        r.StandAt(q);r.previousPoint=r.safe=q;r.view.Set(38,4);r.track.Clear();
        r.regionTime=0;r.Say("Gletschertest   ·   Ohne Speichern",3.5f);
        r.Present(.02f,true);r.Pause(false);
    }
    IEnumerator GlacierLook(){
        var r=ridge;var t=r.world;
        folder=Path.Combine(Application.dataPath,"..","QA","Look-"+System.DateTime.UtcNow.ToString("HHmmss"));
        Directory.CreateDirectory(folder);
        var lens=cam.GetUniversalAdditionalCameraData();
        var home=t.sites[0];
        r.logbook.started=true;r.logbook.ascentClock=15;r.seconds=15;r.toastTime=0;r.regionTime=0;
        void Shot(float x,float z,float angle,float pitch=4,float m=433){
            r.logbook.minutes=m;r.UpdateSky();
            var pos=t.P(x,z);t.NearMassif(pos);
            if(Physics.Raycast(pos+Vector3.up*290,Vector3.down,out var hit,289.68f,RidgeWorld.Collision)){
                r.facing=angle;r.StandAt(hit.point);r.view.Set(angle,pitch);r.Present(.02f,true);
            }else PlaceGrat(x,z,angle,pitch,angle);
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--massif")>=0){
            r.clean=true;
            for(int j=0;j<=6;j++){
                var a=t.resting[j];
                var dest=t.sites[6]-a;
                float heading=j==6?145:Atan2(dest.x,dest.z)*Rad2Deg;
                float pitch=j==0?-13.5f:j==6?12:-22;
                Shot(a.x,a.z,heading,pitch,j==0?430:476);yield return Snap("Grat"+j);
            }
            Shot(10802,1967,-4,-20,450);yield return Snap("Suedwand");
            Shot(11441,2342,-10,-19,751);yield return Snap("Wand");
            Shot(12817,4000,-38,-17,449);yield return Snap("Ostgrat");
            Shot(12544.51f,3566.85f,43,8,585);yield return Snap("Engpass");
            Shot(11418,6550,-49,-28,454);yield return Snap("Schulter");
            Shot(12374,5380,-39,-16,563);yield return Snap("Kamin");
            Shot(11108,6654,-42,-29,451);yield return Snap("Traverse");
            Shot(10838,6744,154,13,452);yield return Snap("Tiefblick");
            Shot(home.x,home.z,4,-13.5f,430);yield return Snap("Basis");
            float original=r.view.yaw;
            r.view.SummitView(r.p);r.Present(.02f,true);yield return Snap("Gipfelblick");
            var peak=cam.WorldToViewportPoint(t.sites[6]);
            var boot=cam.WorldToViewportPoint(r.p);
            CheckGrat(r.view.panorama&&Abs(cam.fieldOfView-45)<.1f&&peak.y<.93f&&peak.y>.6f&&boot.y>.01f,"focus K2 "+peak+" boot "+boot);
            r.view.SummitView(r.p);r.Present(.02f,true);
            CheckGrat(!r.view.panorama&&Abs(DeltaAngle(original,r.view.yaw))<.01f,"focus restore");
            var summit=t.sites[6];
            Shot(summit.x,summit.z,141,16.5f,579);
            CheckGrat(Abs(t.Floor(summit)-3711)<.04f,"crown collision at 8611");
            r.view.SummitView(r.p);r.Present(.02f,true);yield return Snap("Gipfel");
            r.view.SummitView(r.p);
            yield break;
        }
        Shot(home.x+27,home.z+54,38);
        Debug.Log($"LOOK {r.p} screen {Screen.width}x{Screen.height} hdr={cam.allowHDR} msaa={cam.allowMSAA} post={lens.renderPostProcessing} format={SystemInfo.graphicsDeviceType}");
        yield return Snap("Nordost");
        lens.renderPostProcessing=false;yield return Snap("Roh");
        lens.renderPostProcessing=true;
        r.clean=true;
        Shot(home.x+34,home.z+66,38,1);yield return Snap("Gletscher");
        Shot(home.x+40,home.z+60,92,-8);yield return Snap("Sonne");
        Shot(home.x,home.z,5,-13.5f,430);yield return Snap("Camp");
        Shot(home.x+15,home.z+40,26,-3,751);yield return Snap("Mittag");
        Shot(home.x+5,home.z+115,12,11);yield return Snap("Bruch");
        Shot(10615,1905,58,1,446);yield return Snap("Ost");
        Shot(11312,2260,47,3,590);yield return Snap("Tal");
        Shot(11937,2747,46,1,736);yield return Snap("Mitte");
        Shot(12891,4054,45,0,810);yield return Snap("Oben");
    }
}
