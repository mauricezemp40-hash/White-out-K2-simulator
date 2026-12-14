using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;

sealed partial class RidgeGame {
    // Periodic noise is sampled in 3D along the view ray, in world metres.
    static Texture3D volumeField;
    static Texture3D Field(){
        if(volumeField)return volumeField;
        const int n=64;
        var data=new byte[n*n*n];new System.Random(48522).NextBytes(data);
        volumeField=new Texture3D(n,n,n,TextureFormat.R8,false){name="Wolkenfeld",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear};
        volumeField.SetPixelData(data,0);volumeField.Apply(false,true);
        return volumeField;
    }
    void Atmosphere(){
        var extra=cam.GetUniversalAdditionalCameraData();
        extra.requiresDepthTexture=true;
        extra.renderPostProcessing=true;
        // Terrain and sky roll off highlights in the shader. Keep the final
        // target bounded, including lit props, particles and the sun.
        extra.stopNaN=true;
        cam.allowHDR=false;
        var vol=Kit.Node(world.root,"Alpenglühen",Vector3.zero).gameObject.AddComponent<Volume>();
        vol.priority=24;vol.isGlobal=true;vol.sharedProfile=ScriptableObject.CreateInstance<VolumeProfile>();
        var shade=vol.sharedProfile.Add<Vignette>();
        shade.intensity.Override(.13f);shade.smoothness.Override(.47f);shade.color.Override(new Color(.008f,.018f,.043f));
        var color=vol.sharedProfile.Add<ColorAdjustments>();
        color.contrast.Override(7);color.saturation.Override(3);
        var tone=vol.sharedProfile.Add<Tonemapping>();tone.mode.Override(TonemappingMode.Neutral);
        var old=cam.transform.Find("Föhn • Inversion");
        if(old)Object.Destroy(old.gameObject);
        var haze=Kit.Node(cam.transform,"Föhn • Inversion",Vector3.forward).gameObject;
        var quad=new Mesh{name="Wolkenschicht"};
        quad.vertices=new Vector3[]{new(-6,-4,0),new(6,-4,0),new(-6,4,0),new(6,4,0)};
        quad.triangles=new[]{0,2,1,1,2,3};
        haze.AddComponent<MeshFilter>().sharedMesh=quad;
        var mr=haze.AddComponent<MeshRenderer>();
        mr.shadowCastingMode=ShadowCastingMode.Off;
        var mat=new Material(Resources.Load<Shader>("Inversion"));
        mat.SetTexture("_Density",Field());mr.sharedMaterial=mat;
        if(world.real)SummitWind();
    }
}
