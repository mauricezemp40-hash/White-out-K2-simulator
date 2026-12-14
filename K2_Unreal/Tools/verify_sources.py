"""Offline consistency checks. Run with Python and NumPy from this folder."""
from read_k2 import *
import hashlib, wave, json
def sha(p):
    with p.open("rb") as f:
        h=hashlib.sha256()
        for b in iter(lambda:f.read(1024*1024),b""):h.update(b)
        return h.hexdigest()
f=ROOT/'SourceData/FBX'
world=json.loads((f/'World.json').read_text())
sites=json.loads((f/'Sites.json').read_text(encoding='utf8'))
assert len(sites)==8 and sites[0]['location']==[0,0,0] and sites[6]['altitude']==8611
assert len(world)==len(set(o['name'] for o in world))==65
for s in sites:
    raw=SITES[s['id']]
    p=np.array(s['location'])/100
    assert np.max(abs(ORIGIN+p[[1,2,0]]-np.array([float(raw[k]) for k in ['standX','standY','standZ']])))<.0001
for key in ['Hero','Nina']+[o['name'][3:] for o in world]:
    with (f/('SM_'+key+'.fbx')).open('rb') as a:assert a.read(18)==b'Kaydara FBX Binary'
for a in world:
    assert a['triangles']>0 and max(a['size'])>10 and np.isfinite(a['location']).all()
src=list((CAP/'Audio').glob('*.wav'));assert len(src)==75
for p in src:
    with wave.open(str(p)) as w:
        assert (w.getnchannels(),w.getframerate(),w.getsampwidth())==(1,24000,2)
        assert np.max(abs(np.frombuffer(w.readframes(w.getnframes()),dtype='<i2')))>1000
bykey=collections.Counter()
for row in csv.DictReader((CAP/'Motion.csv').read_text().splitlines()):
    bykey[row['clip']]+=1
    assert abs(sum(float(row[k])**2 for k in ('qx','qy','qz','qw'))-1)<.001
assert list(bykey.values())==[1638]*5
assert len({r['id'] for r in csv.DictReader((CAP/'Crevasses.csv').read_text().splitlines())})==173
assert sha(ROOT/'SourceData/Data/K2.bytes')=='7fbe569d283a9fd6d09c7c1653e7dadae618bada75ac5e9ba9cf53c16362f309'
t=nv=ng=0
for name,shader,coll,org,a,tri in meshes():
    t+=len(tri);nv+=len(a);ng+=1
assert t==sum(k['triangles'] for k in world)
assert nv==sum(k['vertices'] for k in world)
assert ng==sum(k['sources'] for k in world)
checks={'unity_groups':ng,'triangles':t,'vertices':nv,'static_fbx':len(world)+2,'sites':len(sites),'fractures':173,'wav':len(src),'motion':dict(bykey)}
print(checks)
(ROOT/'Tests/Transfer.json').write_text(json.dumps(checks,indent=2))
(ROOT/'Tests/SHA256.txt').write_text(''.join(f"{sha(p)}  {p.relative_to(ROOT).as_posix()}\n" for p in sorted((ROOT/'SourceData').rglob('*')) if p.is_file()),encoding='utf8')

