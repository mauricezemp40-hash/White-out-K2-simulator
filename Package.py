"""Create the local 0.6 archives after running all QA modes in Build.ps1's output."""
from pathlib import Path
import hashlib, zipfile, struct, sys, shutil
unity=Path(__file__).resolve().parent
home=unity.parent
player=home/'SUMMIT-K2-0.6'
qa=unity/'QA'/'Expedition06'
release='SUMMIT-WHITEOUT-0.6-'
def check(s,why):
    if not s:raise RuntimeError(why)
def gallery():
    for file in ('Spielstart.txt','Notices/Quellen.txt','Notices/OFL.txt','Notices/K2_DATEN.md'):
        (player/file).parent.mkdir(exist_ok=True)
        shutil.copy2(unity/file,player/file)
    media=('01-Start','02-Karte','03-Gletscher','06-Detail','07-Aufstieg','08-Seil','Lager-1','Lager-2','Lager-3','Lager-4','Lager-5','Lager-6','Schritt','Mittag','Schiefer','Biwak','Instrumente','Nacht','Leiter','ABC','Glacier-9500','Sturm','Riss','Firn','FirnDunkel','Spur','Rueckkehr','Ausblick')
    for stem in media:
        name=stem+'.png'
        shutil.copy2(player/'QA'/'Nord'/name,qa/name)
        with (qa/name).open('rb') as image:
            wh=struct.unpack('>II',image.read(24)[16:24])
            check(wh==((2560,1440) if stem=='Ausblick' else (1440,810)),(name,wh))
    print('Gallery',len(media),'images',flush=True)
def pack(root,tag,paths,required):
    dest=home/(release+tag+'.zip')
    files=sorted(p for p in paths if p.is_file())
    with zipfile.ZipFile(dest,'x',zipfile.ZIP_DEFLATED,compresslevel=5) as z:
        for file in files:
            check(file.resolve().is_relative_to(root),file)
            name=file.relative_to(root.parent).as_posix()
            if file.suffix.lower() in ('.png','.jpg','.zip','.mp3','.mp4'):
                z.write(file,name,zipfile.ZIP_STORED)
            else:z.write(file,name)
    with zipfile.ZipFile(dest) as z:
        check(z.testzip() is None,'CRC')
        for path in required:check(root.name+'/'+path in z.namelist(),path)
        print(tag,'CRC OK',len(z.infolist()),'files',dest.stat().st_size,flush=True)
    with dest.open('rb') as f:print(tag,'SHA256',hashlib.file_digest(f,'sha256').hexdigest(),flush=True)
gallery()
if '--check' in sys.argv:sys.exit()
for file,needle in [('Frei','FREI_RESULT PASS'),('GratPlayer','GRAT_RESULT PASS'),('Tritte','GRAT_STRESS PASS'),('Field','FIELD_RESULT PASS'),('Labor','LAB_RESULT PASS'),('Nord','K2_RESULT PASS'),('Tour','GRAT_PASS continuous K2'),('Abstieg','RETRACE_RESULT PASS'),('Dauerlauf','LAB_RESULT PASS'),('Echtzeit','GRAT_PASS wall clock trek'),('Gletscher','K2_WALK PASS')]:
    log=(qa/(file+'.log')).read_text('utf-8-sig',errors='replace')
    check(needle in log and 'GRAT_FAIL' not in log and 'Exception:' not in log and 'Shader error' not in log,file)
def unityFile(path):
    parts=path.relative_to(unity).parts
    if parts[0] in ('Assets','Packages','ProjectSettings','Notices'):return True
    if len(parts)==1:return path.suffix in ('.ps1','.py','.md','.txt') or path.name=='.gitignore'
    if parts[0]=='Art':return path.suffix in ('.blend','.py')
    if parts[0]=='QA':
        if parts[1]=='Testlauf.txt':return True
        return len(parts)==3 and parts[1] in ('Grat','Freiklettern','Expeditionslager','K2','Expedition06') and path.suffix in ('.txt','.md','.png','.html','.log')
    return False
def sources():
    for item in unity.iterdir():
        if item.is_file() and unityFile(item):yield item
    for top in ('Assets','Packages','ProjectSettings','Notices','Art'):
        yield from (p for p in (unity/top).rglob('*') if unityFile(p))
    yield unity/'QA'/'Testlauf.txt'
    yield from (p for p in (unity/'QA'/'Grat').iterdir() if unityFile(p))
    yield from (p for p in (unity/'QA'/'Freiklettern').iterdir() if unityFile(p))
    yield from (p for p in (unity/'QA'/'Expeditionslager').iterdir() if unityFile(p))
    yield from (p for p in qa.iterdir() if unityFile(p) and p.name not in ('K2Probe.log',))
def runtime():
    for item in player.iterdir():
        if item.is_file() and item.suffix in ('.dll','.exe','.txt'):yield item
    for top in ('D3D12','MonoBleedingEdge','SUMMIT WHITEOUT_Data','Notices'):
        yield from (player/top).rglob('*')
if '--project' not in sys.argv:
    pack(player,'Windows',runtime(),['SUMMIT WHITEOUT.exe','UnityPlayer.dll','SUMMIT WHITEOUT_Data/Managed/Assembly-CSharp.dll','SUMMIT WHITEOUT_Data/globalgamemanagers','Spielstart.txt','Notices/Quellen.txt'])
if '--player' not in sys.argv:
    pack(unity,'Unity',sources(),['Assets/Grat/K2Map.cs','Assets/Grat/NorthernTraverse.cs','Assets/Resources/K2.bytes','Assets/Resources/K2Range.bytes','QA/Expedition06/Testbericht.md','QA/Expedition06/02-Karte.png','Assets/Grat/FieldLife.cs','Assets/Grat/IceBreak.cs','Art/Schiefer.blend','Assets/Resources/FieldStones.bytes','Assets/Scenes/Etappe01.unity','Assets/Grat/RidgeGame.cs','Assets/Resources/GratRig.bytes','Art/Grat.blend','Packages/manifest.json','ProjectSettings/ProjectVersion.txt','Assets/Resources/CragColor.jpg','Assets/Resources/Ripstop.shader','Assets/Grat/ExpeditionSites.cs','QA/Expeditionslager/Testbericht.md','QA/Expeditionslager/Vergleich.html','QA/Expeditionslager/01-Lager.png','QA/Freiklettern/Testbericht.md','QA/Freiklettern/Vergleich.html','QA/Freiklettern/01-Lager.png','QA/Grat/01-Lager.png','QA/Grat/Testbericht.md','QA/Grat/Vergleich.html'])
