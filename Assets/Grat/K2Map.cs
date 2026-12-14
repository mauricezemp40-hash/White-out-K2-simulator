using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    public Texture2D DrawSurvey(){
        var tex=new Texture2D(MapW,MapH,TextureFormat.RGBA32,true);
        tex.wrapMode=TextureWrapMode.Clamp;
        var rgb=new Color32[ground.Length];
        Color floor=new(.58f,.70f,.70f), moraine=new(.80f,.79f,.69f), snow=new(.93f,.95f,.95f);
        for(int j=0;j<MapH;j++)for(int i=0;i<MapW;i++){
            int k=j*MapW+i;
            float h=ground[k].y;
            float east=(ground[Min(i+1,MapW-1)+j*MapW].y-ground[Max(i-1,0)+j*MapW].y)*.5f*Sub/dx;
            float north=(ground[i+Min(j+1,MapH-1)*MapW].y-ground[i+Max(j-1,0)*MapW].y)*.5f*Sub/dz;
            float grade=Sqrt(east*east+north*north);
            float lit=(.58f+.63f*east-.51f*north)/Sqrt(1+grade*grade);
            Color tone=Color.Lerp(Color.Lerp(floor,moraine,Ease(175,1270,h)),snow,Ease(1260,2830,h));
            float contour=Abs(h-100*Round(h*.01f)),major=Abs(h+4900-500*Round((h+4900)/500));
            float width=Clamp(grade*5,1,16);
            float line=.19f*Ease(width,0,contour)+.24f*Ease(width*1.9f,0,major);
            tone=Color.Lerp(new Color(.13f,.23f,.32f),tone,Clamp01(.65f+.59f*lit-line));
            float hi=Max(0,lit-.58f)*.26f;
            rgb[k]=new Color(tone.r+hi,tone.g+hi,tone.b+hi);
        }
        tex.SetPixels32(rgb);tex.Apply(true,true);return tex;
    }
}

public partial class Expedition {
    Texture2D reliefChart;
    Vector2 centreK,downK,originK;
    bool dragK;
    float extentK=6990;
    void SurveyMap(Event input=null,bool inputOnly=false){
        var r=ridge;var t=r.world;
        var size=t.EastNorth(new Vector3(t.EastK,0,t.NorthK));
        if(!reliefChart){reliefChart=t.DrawSurvey();centreK=new Vector2(4440,3350);}
        if(r.HasSignal&&!signalChart){
            centreK=t.EastNorth(Vector3.Lerp(r.p,r.standPost,.58f));
            extentK=Clamp(r.ToPost*1.94f,172,2450);signalChart=true;
        }else if(!r.HasSignal)signalChart=false;
        if(!inputOnly)Paper(0,0,W,H,ink);
        float w=W-390,mid=w/2,side=w+32,top=H*.5f;
        var ev=input??Event.current;var mouse=ev.mousePosition;
        Vector2 delta=new(mouse.x-mid,top-mouse.y);
        float m=extentK/H;
        if(mouse.x<w&&ev.type==EventType.ScrollWheel){
            extentK=Clamp(extentK*Pow(1.09f,ev.delta.y),112,9850);
            centreK+=delta*(m-extentK/H);m=extentK/H;ev.Use();
        }
        Vector3 World(Vector2 uv)=>new(uv.x+RidgeWorld.WestK,0,uv.y+RidgeWorld.SouthK);
        if(mouse.x<w&&ev.type==EventType.MouseDown){
            if(ev.button==0){dragK=true;downK=mouse;originK=centreK;}
            if(ev.button==1)r.marked=false;
            ev.Use();
        }
        if(dragK&&ev.type==EventType.MouseDrag){
            centreK=originK+new Vector2(downK.x-mouse.x,mouse.y-downK.y)*m;ev.Use();
        }
        if(dragK&&ev.type==EventType.MouseUp){
            dragK=false;
            var q=World(centreK+delta*m);
            if((mouse-downK).magnitude<5&&mouse.x<w&&t.ContainsSurvey(q)){
                r.mark=t.P(q.x,q.z);r.marked=true;
            }
            ev.Use();
        }
        centreK.x=Clamp(centreK.x,0,size.x);centreK.y=Clamp(centreK.y,0,size.y);
        if(inputOnly)return;
        Vector2 XY(Vector3 v){
            var d=(t.EastNorth(v)-centreK)/m;return new(mid+d.x,top-d.y);
        }
        var lo=XY(World(Vector2.zero));var hi=XY(World(size));
        if(!proof)GUI.BeginGroup(new Rect(0,0,w,H));
        Paper(lo.x,hi.y,hi.x-lo.x,lo.y-hi.y,Color.white,reliefChart);
        SlotChart(r,m,mid,top);
        var grid=new Color(.08f,.17f,.24f,.16f);
        for(int k=1000;k<10000;k+=1000){
            if(k<size.x)Paper(lo.x+k/m,hi.y,1,lo.y-hi.y,grid);
            if(k<size.y)Paper(lo.x,lo.y-k/m,hi.x-lo.x,1,grid);
        }
        if(r.showTrail){
            Vector2 prev=new(-100,-100);
            foreach(var q in r.track){
                var dot=XY(q);
                if(dot.x<4||dot.y<4||dot.x>w-4||dot.y>H-4||(dot-prev).sqrMagnitude<26)continue;
                Paper(dot.x-2.6f,dot.y-2.6f,5.2f,5.2f,ink);
                Paper(dot.x-1.4f,dot.y-1.4f,2.8f,2.8f,cyan);
                prev=dot;
            }
        }
        for(int i=0;i<7;i++){
            var u=XY(t.sites[i]);
            bool next=i==r.Destination;
            var col=next?gold:white;
            float sx=i==6||i==5||i==3?-1:1;
            float x=u.x+(sx>0?13:-58),y=u.y-13;
            Paper(u.x-6,u.y-6,12,12,ink);
            Paper(u.x-3,u.y-3,6,6,col);
            Paper(x,y,45,26,next?gold:ink);
            PrintK(x,y,45,26,RidgeWorld.SiteCodes[i],17,next?ink:white,true,TextAnchor.MiddleCenter);
        }
        if(r.marked){
            var u=XY(r.mark);
            Paper(u.x-2,u.y-24,4,25,ink);Paper(u.x,u.y-24,21,13,new Color(.91f,.21f,.075f));
        }
        if(r.HasSignal){
            var v=XY(r.standPost);
            Paper(v.x-12,v.y-12,24,24,ink);
            Paper(v.x-9,v.y-3,18,6,lampGold);
            Paper(v.x-3,v.y-9,6,18,lampGold);
            Paper(v.x+14,v.y-29,86,25,ink);PrintK(v.x+23,v.y-29,79,25,"WINDE",16,lampGold,true);
        }
        var player=XY(r.p);
        var old=proof?Matrix4x4.identity:GUI.matrix;
        if(proof){spin=r.view.yaw;pivotK=player;}else GUIUtility.RotateAroundPivot(r.view.yaw,player);
        Paper(player.x-9,player.y-9,18,18,ink);Paper(player.x-5,player.y-5,10,10,cyan);
        Paper(player.x-2,player.y-22,4,16,ink);Paper(player.x-2,player.y-19,4,12,cyan);
        if(proof)spin=0;else{GUI.matrix=old;GUI.EndGroup();}
        Paper(w,0,W-w,H,ink);
        Paper(24,84,298,36,slate);
        PrintK(42,84,270,36,r.showTrail?"P    /    EIGENE SPUR AUSBLENDEN":"P    /    EIGENE SPUR ANZEIGEN",17,r.showTrail?cyan:white,true);
        Paper(24,24,298,54,slate);PrintK(42,23,272,54,"NORDEN OBEN    /     KARAKORAM",22,white,true);
        float bar=m>5?1000:m>2?500:m>.7f?100:m>.36f?50:20;
        Paper(24,H-87,bar/m+40,61,slate);
        Paper(44,H-48,bar/m,3,white);
        PrintK(44,H-82,160,30,bar+" m",17,white,true);
        var inspect=World(centreK+delta*m);
        if(mouse.x<w&&t.ContainsSurvey(inspect)){
            var ll=t.LatLon(inspect);
            Paper(w-368,H-76,343,49,slate);
            PrintK(w-352,H-76,318,49,$"{ll.x:F5}° N     {ll.y:F5}° E     /     {4900+t.Height(inspect.x,inspect.z):F0} m",19,white);
        }
        Paper(w,0,2,H,gold);
        if(r.HasSignal)RescueKey(side);
        else {
        PrintK(side,24,330,28,"EXPEDITION    /    01",18,gold,true);
        PrintK(side-2,53,338,58,"K2   /   ABRUZZENGRAT",35,white,true);
        PrintK(side,112,331,28,extentK<290?"Detail   /   Höhenlinien 10 m":"Höhenlinien 100 m    ·    Raster 1 km",19,pale);
        for(int i=0;i<7;i++){
            float y=164+39*i;
            bool reached=(r.visited&(1<<i))!=0,goal=i==r.Destination;
            Color c=goal?gold:reached?cyan:white;
            Paper(side,y+37,326,1,new Color(.42f,.54f,.61f,.35f));
            PrintK(side,y,46,36,RidgeWorld.SiteCodes[i],19,c,true);
            PrintK(side+51,y,218,36,i==6?"Gipfel":RidgeWorld.Stops[i],20,c);
            PrintK(side+260,y,65,36,(4900+RoundToInt(t.sites[i].y))+" m",18,c,false,TextAnchor.MiddleRight);
        }
        }
        Paper(side,466,10,10,cyan);PrintK(side+21,455,317,30,"Standort    /    Blickrichtung",19,white);
        PrintK(side,488,330,29,r.marked?"Eigene Marke    /    "+RoundToInt(Vector3.Distance(r.mark,r.p))+" m Luftlinie":"Klick setzt eine eigene Marke",19,r.marked?accent:pale);
        PrintK(side,519,335,28,"Ziehen   Verschieben     /     Rad   Zoom",18,pale);
        PrintK(side,547,335,28,"Rechtsklick   Marke löschen",18,pale);
        if(ChartButton(side,H-210,326,49,extentK<460&&!r.HasSignal?"ÜBERSICHT":"MEIN STANDORT")){centreK=t.EastNorth(r.p);extentK=extentK<460&&!r.HasSignal?2550:226;}
        if(r.Standing&&!r.CrossingIce){
            if(ChartButton(side,H-152,326,49,r.glacierTrial?"TEST BEENDEN":"STAND SPEICHERN")){
                if(r.glacierTrial)r.Menu();else if(r.SaveSurvey())r.MapMode(false);
            }
        }else PrintK(side,H-152,329,48,"Speichern bei festem Stand möglich",18,pale);
        if(ChartButton(side,H-94,326,49,"M    /    ZURÜCK",true))r.MapMode(false);
        PrintK(side,H-39,344,26,"Copernicus DEM   /   Spielkarte, Höhen im Modell",16,pale);
    }
}
