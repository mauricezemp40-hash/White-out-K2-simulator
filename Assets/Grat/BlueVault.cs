using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    public Vector3 vault;
    public readonly Quaternion vaultFrame=Quaternion.Euler(0,38,0);
    public Vector3 UnderVault(float across,float along){
        var point=vault+vaultFrame*new Vector3(across,0,along);
        return P(point.x,point.z);
    }
    static Texture2D fracturesTex;
    void InstallVault(Material glacier){
        if(!fracturesTex){
            fracturesTex=new Texture2D(1024,1024,TextureFormat.RGBA32,true,true){
                name="Blankeis",anisoLevel=8,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Repeat
            };
            fracturesTex.SetPixelData(Resources.Load<TextAsset>("BlueIce").bytes,0);
            fracturesTex.Apply(true,true);
        }
        Shader.SetGlobalTexture("_BlueIce",fracturesTex);
        vault=P(10216.5f,1786.7f);
        var mat=new Material(glacier){name="Schmelzkanal"};
        mat.SetFloat("_Vault",1);
        using var stream=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Eistor").bytes));
        if(stream.ReadInt32()!=0x31524f54)throw new InvalidDataException("Eistor");
        for(int part=0;part<3;part++){
            var v=new Vector3[stream.ReadInt32()];var t=new int[stream.ReadInt32()*3];var a=new Color32[v.Length];
            for(int i=0;i<v.Length;i++){
                var local=new Vector3(stream.ReadSingle(),stream.ReadSingle(),stream.ReadSingle());
                var pt=vault+vaultFrame*local;
                float delta=Clamp(Height(pt.x,pt.z)-vault.y,-4,4);
                pt.y+=delta*(part==2?1:1-Ease(-.2f,5f,local.y));
                v[i]=pt;
                a[i]=new Color32(stream.ReadByte(),stream.ReadByte(),stream.ReadByte(),stream.ReadByte());
            }
            for(int j=0;j<t.Length;j++)t[j]=stream.ReadInt32();
            Install("Eistor "+part,v,a,t,part!=1,null,mat);
        }
        foreach(int sign in new[]{-1,1}){
            var basePt=UnderVault(sign*14,0);
            chartIce.Add(new Vector4(basePt.x,basePt.z,5,14));
            cornices.Add(basePt+Vector3.up*13);
        }
        Shader.SetGlobalVector("_VaultCenter",vault);
    }
}
