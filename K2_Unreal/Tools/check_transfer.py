"""Final offline audit for an imported review map. Uses only Python's standard library."""
from pathlib import Path
import json,hashlib,struct
P=Path(__file__).resolve().parents[1]
def data(name):
    return json.loads((P/'Tests'/name).read_text(encoding='utf-8-sig'))
def digest(f):
    h=hashlib.sha256()
    with f.open('rb') as r:
        for block in iter(lambda:r.read(1048576),b''): h.update(block)
    return h.hexdigest()
def check():
    scene=P/'Content/Maps/K2_Transfer.umap'
    assert scene.stat().st_size>50000
    startup=(P/'Config/DefaultEngine.ini').read_text(encoding='utf-8-sig')
    assert 'EditorStartupMap=/Game/Maps/K2_Transfer.K2_Transfer' in startup
    proj=json.loads((P/'SummitK2.uproject').read_text(encoding='utf-8-sig'))
    assert proj['EngineAssociation']=='5.6'
    counts=data('Transfer.json')
    media=data('Media.json')
    models=data('UnrealImport.json')['meshes']
    check=data('UnrealReload.json')
    assert check['map']=='K2_Transfer'
    assert check['meshes']==len(models)==len(data('BlenderImport.json'))==counts['static_fbx']==67
    assert len(media)==83 and sum('/Audio/' in f for f in media)==counts['wav']==75
    paths=[m['asset'] for m in models]+media+['/Game/K2/Materials/M_Transfer']
    assert len(set(paths))==151
    for name in paths:
        assert name.startswith('/Game/K2/')
        file=(P/'Content'/name[6:].split('.')[0]).with_suffix('.uasset')
        assert file.stat().st_size>512, name
    probes=check['probes']
    assert len(probes)==counts['sites']==8 and all(v['trace'] and abs(v['dz_cm'])<1 and v['normal_z']>.6 for v in probes)
    assert all(v['capsule_surface']==v['surface'] and abs(v['capsule_dz_cm'])<35 for v in probes)
    for view in ['Basislager','Gipfelblick']:
        image=P/'Tests'/(view+'.png')
        assert image.stat().st_mtime>scene.stat().st_mtime
        with image.open('rb') as f:assert struct.unpack('>II',f.read(24)[16:])==(1440,810)
    print('OK',check['engine'],len(paths),'assets. Ground rays and capsule sweeps:',len(probes),'each.')
    print('Largest vertical deviation in cm:',max(abs(v['dz_cm']) for v in probes))
    print('Map SHA-256',digest(scene))
if __name__=='__main__':check()
