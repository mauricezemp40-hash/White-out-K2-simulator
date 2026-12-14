from pathlib import Path
import hashlib,zipfile,sys
game=Path(__file__).resolve().parent
base=game.parent
player=base/'SUMMIT-K2-0.12.1'
if not sys.argv[1:] or not set(sys.argv[1:]) <= {'player','project'}:
    raise SystemExit('Usage: python Package12.py player project')
def release(root,target,files,check):
    dest=base/('SUMMIT-WHITEOUT-0.12.1-'+target+'.zip')
    files=sorted(set(f for f in files if f.is_file()))
    if not all(f.resolve().is_relative_to(root) for f in files): raise ValueError("File outside release tree")
    missing=set(check)-{f.relative_to(root).as_posix() for f in files}
    if missing: raise FileNotFoundError(sorted(missing))
    mode='x'
    with zipfile.ZipFile(dest,mode,zipfile.ZIP_DEFLATED,compresslevel=5) as z:
        for file in files:
            mode=zipfile.ZIP_STORED if file.suffix.lower() in ('.png','.mp3','.mp4','.jpg','.zip') else zipfile.ZIP_DEFLATED
            z.write(file,file.relative_to(base).as_posix(),compress_type=mode)
    with zipfile.ZipFile(dest) as z:
        if z.testzip() is not None: raise IOError('CRC error')
        print(dest.name, 'CRC OK',len(z.infolist()),dest.stat().st_size)
    with dest.open('rb') as f:print(hashlib.file_digest(f,'sha256').hexdigest(),flush=True)
def windows():
    yield from (f for f in player.iterdir() if f.suffix.lower() in ['.dll','.exe','.txt','.cmd'])
    for sub in ['D3D12','MonoBleedingEdge','SUMMIT WHITEOUT_Data','Notices']:
        yield from (player/sub).rglob('*')
def project():
    yield from (f for f in game.iterdir() if f.suffix.lower() in ['.txt','.md','.ps1','.py'] or f.name=='.gitignore')
    for sub in ['Assets','Packages','ProjectSettings','Notices']:
        yield from (game/sub).rglob('*')
    yield from (f for f in (game/'Art').iterdir() if f.suffix in ('.blend','.py'))
    for folder in ('Grat','Freiklettern','Expeditionslager','Expedition06','K2Massiv08','Firn09','Bruch10','Kamm11','Flanke12'):
        yield from (f for f in (game/'QA'/folder).iterdir() if f.name!='thumb.jpg' and f.suffix in ('.md','.png','.jpg','.html','.txt'))
    yield game/'QA'/'Testlauf.txt'
if 'player' in sys.argv:
    import shutil
    if not (player/'SUMMIT WHITEOUT.exe').is_file(): raise FileNotFoundError(player)
    shutil.copy2(game/'Spielstart.txt',player/'Spielstart.txt')
    shutil.copytree(game/'Notices',player/'Notices',dirs_exist_ok=True)
    release(player,'Windows',windows(),['SUMMIT WHITEOUT.exe','UnityPlayer.dll','SUMMIT WHITEOUT_Data/Managed/Assembly-CSharp.dll','SUMMIT WHITEOUT_Data/globalgamemanagers','Spielstart.txt','Notices/Quellen.txt','Notices/K2_DATEN.md'])
if 'project' in sys.argv:
    release(game,'Unity',project(),['Package12.py','QA/Flanke12/Testbericht.md','Assets/Grat/CliffLab.cs','Assets/Grat/HighShelters.cs','Assets/Grat/LastBreath.cs','Assets/Grat/HandTraverse.cs','Art/Eistor.blend','Art/Eistor.py','Art/EistorFilm.py','Art/KammWolken.py','Art/BlueIce.py','Assets/Resources/Eistor.bytes','Assets/Resources/Cirrus.bytes','Assets/Resources/BlueIce.bytes','Assets/Resources/PowderCloud.shader','Assets/Resources/Kamm.hlsl','Assets/Grat/RadioFilm.cs','Assets/Grat/SignalPanel.cs','Assets/Grat/SignalRun.cs','QA/Kamm11/Testbericht.md','QA/Kamm11/Gletscher.html','QA/Kamm11/Ergebnisse.txt','Test-Paket.ps1','QA/Bruch10/Testbericht.md','QA/Bruch10/Wetter.html','QA/Bruch10/Ergebnisse.txt','Assets/Grat/Rescue.cs','Assets/Grat/RidgeFront.cs','Assets/Grat/WindShapes.cs','Assets/Grat/GlacierLip.cs','Art/RettungFilm.py','QA/Firn09/Testbericht.md','QA/Firn09/Vergleich.html','QA/Firn09/Schritt.png','QA/Firn09/Deckung.jpg','Assets/Grat/IceRush.cs','Art/Snowfields.py','Assets/Resources/WindCrust.bytes','Assets/Resources/Moraine.bytes','Assets/Grat/SummitCrown.cs','Assets/Resources/Scree.shader','Assets/Resources/SnowBanner.shader','QA/K2Massiv08/Vergleich.html','QA/K2Massiv08/Testbericht.md','QA/K2Massiv08/Gipfelblick.png','Assets/Resources/K2.bytes','Assets/Grat/K2Buttresses.cs','Assets/Grat/HangingGlacier.cs','Art/Schiefer.blend','Assets/Resources/FieldStones.bytes','Assets/Scenes/Etappe01.unity','ProjectSettings/ProjectVersion.txt'])
