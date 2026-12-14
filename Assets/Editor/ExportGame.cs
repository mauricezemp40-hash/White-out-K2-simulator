using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
public static class ExportGame {
    public static void Windows(){
        string path="Assets/Scenes/Etappe01.unity";
        foreach(string file in new[]{"FirnNormal","GneisNormal","CragColor","CragHeight","CragRelief","CragOcclusion"}){
            var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/Resources/"+file+".jpg");
            bool color=file=="CragColor";
            if(importer.sRGBTexture!=color||importer.anisoLevel!=6){
                importer.sRGBTexture=color;importer.anisoLevel=6;
                importer.filterMode=FilterMode.Trilinear;
                importer.textureCompression=TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }
        }
        var scene=EditorSceneManager.OpenScene(path);
        if(UnityEngine.Object.FindObjectsByType<Expedition>().Length!=1)
            throw new Exception("Expected exactly one Expedition in "+scene.path);
        var rp=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
        rp.msaaSampleCount=4;rp.shadowDistance=138;
        EditorUtility.SetDirty(rp);
        GraphicsSettings.defaultRenderPipeline=rp;
        for(int i=0;i<QualitySettings.names.Length;i++){
            QualitySettings.SetQualityLevel(i,false);QualitySettings.renderPipeline=rp;
        }
        foreach(string item in new[]{"Fabric","Flake"}){
            string file="Assets/Resources/"+item+".mat";
            if(!AssetDatabase.LoadAssetAtPath<Material>(file)){
                var mat=new Material(Shader.Find("Universal Render Pipeline/"+(item=="Fabric"?"Lit":"Unlit")));
                if(item=="Fabric")mat.EnableKeyword("_EMISSION");
                else mat.color=new Color(.85f,.9f,.95f);
                AssetDatabase.CreateAsset(mat,file);
            }
        }
        PlayerSettings.companyName="Summit Whiteout";
        PlayerSettings.productName="SUMMIT WHITEOUT";
        PlayerSettings.bundleVersion="0.12.1";
        PlayerSettings.defaultScreenWidth=1600;
        PlayerSettings.defaultScreenHeight=900;
        PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.runInBackground=false;
        PlayerSettings.SplashScreen.show=false;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        AssetDatabase.SaveAssets();
        string targetFolder="SUMMIT-K2-0.12.1";
        string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../"+targetFolder));
        Directory.CreateDirectory(dir);
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=new[]{path},locationPathName=Path.Combine(dir,"SUMMIT WHITEOUT.exe"),target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
        Debug.Log($"WHITEOUT_BUILD {report.summary.result} {report.summary.totalErrors} errors {report.summary.totalWarnings} warnings");
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Player build failed");
    }
}
