using System;
using System.IO;
using UnityEngine;

sealed partial class RidgeGame {
    // Camera only, no desktop capture and no HUD. The shutter is user-triggered.
    public bool TakePicture(string testFolder=null){
        var prior=cam.targetTexture;var old=RenderTexture.active;
        RenderTexture frame=null;Texture2D pixels=null;
        try{
            string dir=test&&testFolder!=null?testFolder:Path.Combine(Application.persistentDataPath,"Fotos");
            Directory.CreateDirectory(dir);
            string file=test?"Ausblick.png":"K2-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+"-"+Mathf.RoundToInt(4900+p.y)+"m.png";
            frame=RenderTexture.GetTemporary(2560,1440,24,RenderTextureFormat.Default);
            cam.targetTexture=frame;cam.Render();RenderTexture.active=frame;
            pixels=new Texture2D(2560,1440,TextureFormat.RGB24,false);
            pixels.ReadPixels(new Rect(0,0,2560,1440),0,0,false);pixels.Apply(false);
            File.WriteAllBytes(Path.Combine(dir,file),pixels.EncodeToPNG());
            Say("Foto gespeichert   /   "+file,3);
            return true;
        }catch(Exception e){
            Debug.LogWarning("Foto "+e.Message);Say("Foto konnte nicht gespeichert werden");return false;
        }finally{
            cam.targetTexture=prior;RenderTexture.active=old;
            if(frame)RenderTexture.ReleaseTemporary(frame);
            if(pixels)UnityEngine.Object.Destroy(pixels);
        }
    }
}
