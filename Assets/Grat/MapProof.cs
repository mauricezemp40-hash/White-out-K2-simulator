using UnityEngine;
using UnityEngine.UI;

// Only for off-screen tests. Batch players have no IMGUI repaint event.
// Replay the chart draw calls to a temporary camera canvas at the same scale.
public partial class Expedition {
    Canvas proof;
    float spin;
    Vector2 pivotK;
    RectTransform ProofRect(float x,float y,float w,float h){
        var node=new GameObject("Proof",typeof(RectTransform));
        node.layer=5;
        var r=node.GetComponent<RectTransform>();
        r.SetParent(proof.transform,false);r.anchorMin=r.anchorMax=new Vector2(0,1);
        Vector2 pt=new(x+w*.5f,y+h*.5f);
        if(spin!=0){
            pt=pivotK+(Vector2)(Quaternion.Euler(0,0,spin)*(pt-pivotK));
            r.localRotation=Quaternion.Euler(0,0,-spin);
        }
        r.anchoredPosition=new(pt.x,-pt.y);r.sizeDelta=new(w,h);return r;
    }
    void Paper(float x,float y,float w,float h,Color c,Texture tex=null){
        if(!proof){RectF(x,y,w,h,c,tex);return;}
        var u=ProofRect(x,y,w,h).gameObject.AddComponent<RawImage>();u.color=c.linear;u.texture=tex?tex:Texture2D.whiteTexture;
    }
    void PrintK(float x,float y,float w,float h,string value,int size,Color c,bool bold=false,TextAnchor align=TextAnchor.MiddleLeft){
        if(!proof){Text(x,y,w,h,value,size,c,bold,align);return;}
        var u=ProofRect(x,y,w,h).gameObject.AddComponent<UnityEngine.UI.Text>();
        u.font=bold?title:regular;u.fontSize=size;u.color=c.linear;u.alignment=align;
        u.horizontalOverflow=HorizontalWrapMode.Overflow;u.verticalOverflow=VerticalWrapMode.Overflow;u.text=value;
    }
    bool ChartButton(float x,float y,float w,float h,string value,bool primary=false){
        if(!proof)return Btn(x,y,w,h,value,primary);
        Paper(x,y,w,h,primary?accent:new Color(.082f,.14f,.19f,.95f));
        PrintK(x+20,y,w-42,h,value,22,primary?ink:white,true);
        PrintK(x+w-34,y,28,h,"›",29,primary?ink:white,true);return false;
    }
    void MapProof(RenderTexture target){
        var view=new GameObject("K2 Print").AddComponent<Camera>();
        view.targetTexture=target;view.clearFlags=CameraClearFlags.SolidColor;view.cullingMask=~0;
        view.transform.position=new Vector3(0,65000,-15);view.orthographicSize=target.height*.5f;view.farClipPlane=40;
        view.orthographic=true;view.enabled=false;
        proof=new GameObject("Chart export").AddComponent<Canvas>();
        proof.gameObject.layer=5;proof.renderMode=RenderMode.WorldSpace;proof.worldCamera=view;
        var root=proof.GetComponent<RectTransform>();root.sizeDelta=new(target.width,target.height);
        root.position=new Vector3(0,65000,0);
        W=target.width;H=target.height;
        RenderTexture backing=null;
        if(!ridge.mapOpen){
            backing=RenderTexture.GetTemporary(target.width,target.height,0);
            Graphics.Blit(target,backing);
            Paper(0,0,W,H,Color.white,backing);
        }
        if(ridge.Indoors){view.clearFlags=CameraClearFlags.Depth;CampPanel();}
        else if(ridge.Down){view.clearFlags=CameraClearFlags.Depth;FallScreen(ridge);}
        else if(!ridge.mapOpen){view.clearFlags=CameraClearFlags.Depth;Readout(ridge);TrailPanel();if(ridge.Free||ridge.Airborne)GripPanel();}
        else SurveyMap(new Event{type=EventType.Repaint,mousePosition=new Vector2(335,485)});
        Canvas.ForceUpdateCanvases();
        int count=0;
        foreach(var g in proof.GetComponentsInChildren<Graphic>()){
            var renderer=g.canvasRenderer;
            var source=renderer.GetMesh();
            if(!source||source.vertexCount==0)continue;
            var mesh=Instantiate(source);
            var go=g.gameObject;
            var mat=g is UnityEngine.UI.Text?new Material(Resources.Load<Shader>("ChartInk")):new Material(g.materialForRendering);
            mat.mainTexture=g.mainTexture;
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var mr=go.AddComponent<MeshRenderer>();
            mr.sharedMaterial=mat;mr.sortingOrder=count++;
            renderer.Clear();
        }
        if(frames==0)Debug.Log("K2_PAPER "+count);
        view.Render();view.targetTexture=null;
        foreach(var mf in proof.GetComponentsInChildren<MeshFilter>()){
            Destroy(mf.sharedMesh);Destroy(mf.GetComponent<MeshRenderer>().sharedMaterial);
        }
        if(backing)RenderTexture.ReleaseTemporary(backing);
        Destroy(proof.gameObject);Destroy(view.gameObject);proof=null;
    }
}
