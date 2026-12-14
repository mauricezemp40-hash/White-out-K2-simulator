from pathlib import Path
import numpy as np, struct, collections, csv
ROOT=Path(__file__).resolve().parents[1]
CAP=ROOT/'SourceData/Capture'
SITES=list(csv.DictReader((CAP/'Sites.csv').read_text(encoding='utf-8-sig').splitlines()))
ORIGIN=np.array([float(SITES[0][k]) for k in 'xyz'])
def text(f):
    n=s=0
    while True:
        b=f.read(1)[0]; n+=(b&127)<<s;s+=7
        if b<128:break
    return f.read(n).decode('utf8')
def meshes(key='World'):
    with (CAP/(key+'.k2bin')).open('rb') as f:
        magic,count=struct.unpack('<ii',f.read(8));assert magic==0x324b5753
        for i in range(count):
            name,shader=text(f),text(f)
            coll,x,y,z,n,nt=struct.unpack('<?fffii',f.read(21))
            a=np.frombuffer(f.read(n*28),dtype=[('p',('f4',3)),('n',('f4',3)),('c','u1',4)])
            t=np.frombuffer(f.read(nt*4),dtype='<i4').reshape((-1,3))
            assert np.isfinite(a['p']).all() and np.isfinite(a['n']).all() and t.min()>=0 and t.max()<n
            yield name,shader,coll,(x,y,z),a,t
        assert not f.read(1)
if __name__=='__main__':
    stats=collections.Counter(); names=collections.Counter(); detail={}
    for name,shader,c,o,a,t in meshes():
        stats[shader]+=len(t)
        key=name.split('/')[0].split(' ')[0]
        names[key]+=len(t)
        if key not in detail:detail[key]=(shader,c,name[:36],a['c'].mean(0).astype(int).tolist())
    print(stats)
    for k,n in names.most_common(26):print(k,n,*detail[k])
    print([m[0] for m in meshes('Rig')])
