using UnityEngine;
using UnityEngine.InputSystem;
using System;
using static UnityEngine.Mathf;

[Serializable]
sealed class RidgePreferences {
    public float snowFilter=.22f;
    public float onFoot=1,atWall=1,volume=.88f;
    public bool invert,oneHand,contrast,subtitles=true,lowWind,left,hideHints;
    public Key[] extra=new Key[16];
    public static readonly string[] labels={
        "Vorwärts","Rückwärts","Links","Rechts","Ansetzen / Speichern","Linke Hand","Rechte Hand","Ausstieg",
        "Anseilen / Lösen","Stabilisieren","Kletterblick","Schulter","Stirnlampe","Blick ausrichten","Schneller gehen","Hände im Wechsel"};
    const string store="Grat.Settings.v2";
    public static RidgePreferences Load(bool test){
        if(!test&&PlayerPrefs.HasKey(store))try{
            var s=JsonUtility.FromJson<RidgePreferences>(PlayerPrefs.GetString(store));
            if(s!=null&&s.extra!=null&&s.extra.Length==16)return s;
        }catch(Exception){Debug.LogWarning("Einstellungen auf Standard gesetzt");}
        return new RidgePreferences();
    }
    public void Save(bool test){
        if(test)return;
        PlayerPrefs.SetString(store,JsonUtility.ToJson(this));PlayerPrefs.Save();
    }
    public bool Bind(int index,Key key){
        switch(key){
            case Key.W:case Key.S:case Key.A:case Key.D:case Key.R:case Key.L:case Key.Q:case Key.F:case Key.G:
            case Key.LeftCtrl:case Key.Space:case Key.LeftShift:case Key.Escape:case Key.F1:case Key.F2:
            case Key.F6:case Key.F7:case Key.F8:case Key.U:case Key.F9:case Key.F10:case Key.F11:case Key.P:case Key.I:case Key.H:case Key.O:case Key.J:case Key.X:case Key.T:case Key.M:case Key.B:case Key.C:case Key.Y:case Key.Z:case Key.Enter:case Key.N:case Key.V:case Key.E:case Key.RightShift:
            case Key.Digit1:case Key.Digit2:case Key.Digit3:case Key.Digit4:
            case Key.LeftAlt:case Key.RightAlt:case Key.LeftMeta:case Key.RightMeta:case Key.PrintScreen:
                return false;
        }
        int old=Array.IndexOf(extra,key);
        if(old>=0)extra[old]=Key.None;
        extra[index]=key;return true;
    }
    public void Apply(ref RidgeGame.Control c,Keyboard board,int next){
        if(board==null)return;
        bool Held(int i)=>extra[i]!=Key.None&&board[extra[i]]!=null&&board[extra[i]].isPressed;
        bool Tap(int i)=>extra[i]!=Key.None&&board[extra[i]]!=null&&board[extra[i]].wasPressedThisFrame;
        c.move.x=Clamp(c.move.x+(Held(3)?1:0)-(Held(2)?1:0),-1,1);
        c.move.y=Clamp(c.move.y+(Held(0)?1:0)-(Held(1)?1:0),-1,1);
        c.f|=Tap(4);c.jump|=Tap(7);c.r|=Tap(8);c.g|=Tap(9);c.gHold|=Held(9);
        c.close|=Tap(10);c.switchSide|=Tap(11);c.light|=Tap(12);c.recenter|=Tap(13);c.run|=Held(14);
        if(oneHand&&c.lmb||Tap(15)){
            c.lmb=next==0;c.rmb=next==1;
        }
        c.lmb|=Tap(5);c.rmb|=Tap(6);
    }
}
sealed partial class RidgeGame {
    public RidgePreferences prefs;
    public int page,rebind=-1;
    public string keyNote="";
    public void ApplyOptions(bool changeCamera){
        reduceWind=prefs.lowWind;quiet=prefs.volume<.001f;
        if(changeCamera)view.shoulder=prefs.left?-1:1;
        if(!test)AudioListener.volume=prefs.volume;
    }
    public void CaptureKey(Keyboard kb){
        if(kb==null)return;
        foreach(var key in kb.allKeys){
            if(!key.wasPressedThisFrame)continue;
            if(key.keyCode==Key.Escape)keyNote="";
            else if(key.keyCode==Key.Delete||key.keyCode==Key.Backspace){prefs.extra[rebind]=Key.None;keyNote="Belegung entfernt";}
            else if(!prefs.Bind(rebind,key.keyCode)){
                keyNote="Diese Taste ist belegt   ·   Wähle eine andere Taste";return;
            }else keyNote="Zusätzliche Taste gespeichert";
            rebind=-1;prefs.Save(test);return;
        }
    }
    public void OptionsBack(){
        rebind=-1;keyNote="";page=Max(0,page-1);ApplyOptions(true);prefs.Save(test);
    }
}
public partial class Expedition {
    void SettingsPanel(){
        var r=ridge;var s=r.prefs;
        float x=(W-1220)*.5f,y=(H-810)*.5f;
        RectF(0,0,W,H,new Color(.012f,.029f,.058f,.89f));
        Text(x,y+45,600,34,"SUMMIT WHITEOUT    /    PAUSE",19,gold,true);
        Text(x,y+83,950,75,r.page==2?"ZUSATZTASTEN":"EINSTELLUNGEN",58,white,true);
        if(r.page==2){
            Text(x,y+170,1190,40,"Die Standardsteuerung bleibt aktiv. Wähle eine Aktion und drücke eine freie Taste. Entfernen löscht die Belegung.",20,pale);
            for(int i=0;i<16;i++){
                float a=x+i/8*627,b=y+226+i%8*49;
                Text(a,b,301,42,RidgePreferences.labels[i],21,white);
                string key=s.extra[i]==Key.None?"—":s.extra[i].ToString().ToUpperInvariant();
                if(Btn(a+320,b,221,41,r.rebind==i?"TASTE …":key,r.rebind==i)){
                    r.rebind=i;r.keyNote="Esc zum Abbrechen";
                }
            }
            Text(x,y+624,1020,36,r.keyNote,21,gold);
        }else{
            Text(x,y+171,820,36,"Deine Einstellungen für Expedition und Übungsgrat werden lokal gespeichert.",21,pale);
            float right=x+643;
            float Slide(string name,float b,float value,float min,float max){
                Text(x,b,258,36,name,22,white);
                Text(x+316,b,206,36,RoundToInt(value*100)+" %",22,gold,true,TextAnchor.MiddleRight);
                return GUI.HorizontalSlider(new Rect(x,b+40,530,22),value,min,max);
            }
            bool Option(float a,float b,string name,bool current){
                Text(a,b,360,41,name,21,white);
                RectF(a,b+47,530,1,new Color(.91f,.96f,1,.12f));
                if(Btn(a+403,b+3,127,36,current?"AN":"AUS",current))return !current;
                return current;
            }
            s.onFoot=Slide("Maus beim Gehen",y+236,s.onFoot,.24f,2.15f);
            s.atWall=Slide("Maus beim Klettern",y+319,s.atWall,.24f,2.15f);
            s.volume=Slide("Lautstärke",y+402,s.volume,0,1);
            s.snowFilter=Slide("Blendschutz",y+480,s.snowFilter,0,1);
            s.invert=Option(x,y+552,"Vertikalen Blick umkehren",s.invert);
            s.left=Option(x,y+607,"Linke Schulter bevorzugen",s.left);
            s.oneHand=Option(right,y+232,"Linksklick wechselt die Hand",s.oneHand);
            s.contrast=Option(right,y+291,"Deutliche Griffsymbole",s.contrast);
            s.lowWind=Option(right,y+350,"Weniger Flugschnee",s.lowWind);
            s.hideHints=Option(right,y+409,"Ruhige Anzeige beim Gehen",s.hideHints);
            s.subtitles=Option(right,y+468,"Geräuschhinweise",s.subtitles);
            if(Btn(right,y+556,530,54,"ZUSATZTASTEN BELEGEN"))r.page=2;
            r.ApplyOptions(false);
        }
        if(Btn(x,y+688,322,53,"ZURÜCK",true))r.OptionsBack();
        if(Btn(x+344,y+688,372,53,"STANDARD WIEDERHERSTELLEN")){
            if(r.page==2){s.extra=new Key[16];r.rebind=-1;}else r.prefs=new RidgePreferences();
            r.keyNote="";r.ApplyOptions(true);r.prefs.Save(r.test);
        }
    }
}
