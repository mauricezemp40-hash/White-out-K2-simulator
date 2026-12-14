using UnityEngine;
using static UnityEngine.Mathf;

public partial class Expedition {
    partial void TeamHUD(){
        var r=ridge;
        if(r.inviting||r.linking){
            float x=W-382;
            RectF(x,29,350,120,slate);RectF(x,29,4,120,cyan);
            Text(x+20,37,303,30,"NINA    /    LOKALES TRAINING",19,cyan,true);
            Text(x+20,66,315,35,r.linking?"Gurt verbinden …":"Zusammen anseilen?",24,white,true);
            if(r.inviting)Text(x+20,101,320,33,"ENTER   Ja      N   Nein        "+CeilToInt(r.inviteEnds-r.seconds)+" s",18,pale);
        }else if(r.paired){
            float x=W-291;
            RectF(x,29,259,69,slate);
            Text(x+13,33,244,27,"NINA    /    TRAINING",16,cyan,true);
            Text(x+13,56,227,34,r.activity,21,white,true);
            Text(x+115,56,131,34,r.rope.distance.ToString("F1")+" / 8 m",19,r.rope.level>1?gold:white,false,TextAnchor.MiddleRight);
            RectF(x,95,259*Clamp01(r.rope.ratio),3,r.rope.level>1?gold:cyan);
            if(r.pendingRelease)Text(x+15,104,259,34,"Lösen vorgemerkt",18,ink,true);
        }
    }
}
