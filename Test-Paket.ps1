# Run the actual distribution with fresh output directories for every pass.
[CmdletBinding()]
param([string]$Archive=(Join-Path $PSScriptRoot '..\SUMMIT-WHITEOUT-0.12.1-Windows.zip'))
$ErrorActionPreference='Stop'
$zip=(Resolve-Path -LiteralPath $Archive).Path
$folder=Join-Path $PSScriptRoot ('QA\Paket12-'+[Guid]::NewGuid().ToString('N').Substring(0,10))
New-Item -ItemType Directory -Path $folder | Out-Null
Write-Output "Archive $((Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash)"
Write-Output "Output $folder"
Expand-Archive -LiteralPath $zip -DestinationPath $folder
$exe=Join-Path $folder 'SUMMIT-K2-0.12.1\SUMMIT WHITEOUT.exe'
foreach($test in @(
    @{id='Griffe';options='--cliff-lab';ok='CLIFF_RESULT PASS'},
    @{id='Eistor';options='--stride-lab';ok='STRIDE_RESULT PASS'},
    @{id='Wetter';options='--storm-check';ok='STORM_RESULT PASS'},
    @{id='Leiter';options='--rescue-check';ok='RESCUE_RESULT PASS'},
    @{id='West';options='--rescue-check --around';ok='RESCUE_RESULT PASS'}
)){
    $path=Join-Path $folder ($test.id+'.log')
    $cmd='-batchmode -screen-fullscreen 0 -screen-width 1440 -screen-height 810 --summit-ridge '+$test.options+' -logFile "'+$path+'"'
    $child=Start-Process -FilePath $exe -WindowStyle Hidden -ArgumentList $cmd -WorkingDirectory (Split-Path $exe) -PassThru
    if(!$child.WaitForExit(150000)){throw "Timeout in $path (PID $($child.Id))"}
    $result=Get-Content -LiteralPath $path -Raw
    if($child.ExitCode -ne 0 -or !$result.Contains($test.ok) -or
       $result -match 'GRAT_FAIL|Exception:|Shader error|AID independent|_RESULT FAIL'){
        throw "Failed $path"
    }
    if($test.id -in 'Leiter','West' -and !$result.Contains('GRAT_PASS route from start')){throw "No continuous approach in $path"}
    Write-Output ($test.id+' '+$test.ok)
}
Write-Output 'PACKAGE_RESULT PASS'
