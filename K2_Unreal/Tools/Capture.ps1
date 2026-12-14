$ErrorActionPreference='Stop'
$project = Split-Path $PSScriptRoot
$workspace = Split-Path $project
$src = Join-Path $workspace 'SUMMIT-K2-0.12.1'
$dir=Join-Path $workspace 'work\K2SourceExport'
[System.IO.Directory]::CreateDirectory($dir) | Out-Null
if(!(Test-Path -LiteralPath "$dir\SUMMIT WHITEOUT.exe")){
    Get-ChildItem -LiteralPath $src | Where-Object { $_.Name -in @('SUMMIT WHITEOUT_Data','MonoBleedingEdge','D3D12') -or $_.Extension -in @('.exe','.dll') } | Copy-Item -Destination $dir -Recurse
}
Push-Location -LiteralPath (Join-Path $workspace 'SummitWhiteout')
try {
    $start=Get-Content -Raw -LiteralPath 'Assets/Scripts/Expedition.cs'
    $start=$start.Replace('    void Start(){','    void Start(){ if(Array.IndexOf(Environment.GetCommandLineArgs(),"--export-k2")>=0){ enabled=false; SourceBridge.Run(); return; }')
    if(!$start.Contains('SourceBridge.Run()')){ throw 'No export hook' }
    $start|Set-Content -LiteralPath "$dir/Expedition.cs" -Encoding utf8
    $sound=Get-Content -Raw -LiteralPath 'Assets/Grat/RidgeSound.cs'
    $sound=$sound.Replace('    static AudioClip Record(int type,int variation){', '    static AudioClip Record(int type,int variation){var data=ExportSample(type,variation); int hz=24000; var clip=AudioClip.Create("Grat "+type+"."+variation,data.Length,1,hz,false);clip.SetData(data,0);return clip; }
    public static float[] ExportSample(int type,int variation){')
    $sound=$sound -replace '        var clip=AudioClip.Create\("Grat ".*?;clip.SetData\(data,0\);\s*return clip;', '        return data;'
    $sound|Set-Content -LiteralPath "$dir/RidgeSound.cs" -Encoding utf8
    $rsp=Get-Content -LiteralPath 'Library/Bee/artifacts/1900b0aP.dag/Assembly-CSharp.rsp' | Where-Object {$_ -notmatch '^-(out|refout):'}
    $rsp=$rsp.Replace('"Assets/Scripts/Expedition.cs"','"../work/K2SourceExport/Expedition.cs"').Replace('"Assets/Grat/RidgeSound.cs"','"../work/K2SourceExport/RidgeSound.cs"')
    Set-Content -LiteralPath "$dir/capture.rsp" -Value ($rsp + '"../K2_Unreal/Tools/SourceBridge.cs"' + '-out:"../work/K2SourceExport/Assembly-CSharp.dll"') -Encoding utf8
    $sdk='C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Data\DotNetSdk'
    & "$sdk\dotnet.exe" "$sdk\sdk\10.0.303\Roslyn\bincore\csc.dll" -noconfig "@$dir/capture.rsp"
    if($LASTEXITCODE -ne 0){throw 'Compile failed'}
    Copy-Item -LiteralPath "$dir/Assembly-CSharp.dll" -Destination "$dir/SUMMIT WHITEOUT_Data/Managed/Assembly-CSharp.dll" -Force
}finally{Pop-Location}
$log=Join-Path $dir 'Export.log'
$p=Start-Process -FilePath "$dir\SUMMIT WHITEOUT.exe" -WorkingDirectory $dir -ArgumentList ('--export-k2 -batchmode -nographics -logFile "'+$log+'"') -WindowStyle Hidden -Wait -PassThru
Get-Content $log -Tail 20
if($p.ExitCode -ne 0 -or !(Select-String -LiteralPath $log -Pattern 'BRIDGE_OK' -Quiet)){throw 'Export failed'}

