using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

public partial class Expedition {
    IEnumerator CutStudy(){
        var r=ridge;var t=r.world;
        bool before=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--before-cut")>=0;
        folder=Path.Combine(Application.dataPath,"..","QA",before?"Ausgang":"Eisbruch");
        Directory.CreateDirectory(folder);
        r.clean=true;
        void Set(Vector3 q,float yaw,float pitch,int minutes=438,float zoom=0){
            t.NearMassif(q);r.facing=yaw;r.StandAt(q);r.previousPoint=r.safe=q;r.view.Set(yaw,pitch);
            r.view.zoom=zoom;r.logbook.minutes=minutes;r.UpdateSky();r.Present(.02f,true);
        }
        var h=t.sites[0];var f=t.fractures[0];
        var edge=f.Lip(f.cols/2,0);
        Debug.Log("FIRST_SLOT "+f.Lip(0,0)+" "+edge+" "+f.Lip(f.cols/2,RidgeWorld.Break.Rows)+" "+f.Lip(f.cols,0));
        for(int i=-6;i<=6;i++){
            int c=f.cols/2+i*5;
            int low=0;
            for(int j=1;j<=RidgeWorld.Break.Rows;j++)if(f.Lip(c,j).y<f.Lip(c,low).y)low=j;
            var m=f.Lip(c,low);
            Debug.Log("SLOT_FLOOR "+c+" "+low+" "+m+" "+t.Floor(m+up*19)+" south "+t.P(m.x,m.z-7)+" north "+t.P(m.x,m.z+7));
        }
        Set(h,0,15);yield return Snap("Lager");
        Set(t.P(h.x+27,h.z+54),38,8);yield return Snap("Eistal");
        Set(t.P(h.x,h.z+75),0,6);yield return Snap("Faecher");
        Set(t.P(edge.x,edge.z+3.2f),0,27);yield return Snap("Spalte");
        for(int attempt=0;attempt<15&&!r.LadderDown;attempt++){
            r.Tick(new RidgeGame.Control{deploy=true},.02f);
            for(int j=0;j<5&&!r.LadderDown;j++)r.Tick(new RidgeGame.Control{move=Vector2.up},.02f);
        }
        CheckGrat(r.LadderDown,"test ladder at centre");
        yield return Snap("Leiter");
        Set(t.P(edge.x-8,edge.z+1.7f),63,20,568);yield return Snap("Lippe");
        Set(t.P(edge.x+14,edge.z+14),-89,28,484,-1.42f);yield return Snap("Kante");
        Set(t.P(edge.x+1,edge.z+14),8,12);yield return Snap("Nordseite");
        Set(t.P(11441,2342),-10,15,751);yield return Snap("Zunge");
        Set(t.P(11742,2673),35,4,514);yield return Snap("Becken");
        Set(t.P(12253,1800+3860),-9,-14,650);yield return Snap("Flanke");
        Set(t.P(12291,5521),-37,-4,611);yield return Snap("Rinne");
        Set(t.P(11760,6370),-50,-6,605);yield return Snap("Wand");
        Set(t.P(h.x+27,h.z+54),38,6,498);
        for(int i=0;i<164;i++){r.Tick(default,.033f);if(i%3==0)yield return null;}
        yield return Snap("Boee");
        Set(t.P(11441,2342),-10,15,506);yield return Snap("Schneefall");
        Set(t.sites[6],141,22,592);yield return Snap("Gipfel");
    }
}
