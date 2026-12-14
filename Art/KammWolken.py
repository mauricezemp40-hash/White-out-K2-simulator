"""Bake periodic 3D density and erosion fields. Axis order in memory is z,y,x."""
from pathlib import Path
import numpy as np
size=96
random=np.random.default_rng(41921)
def lattice(layers):
    result=0.
    for n,weight in layers:
        a=random.standard_normal((n,n,n)).astype('f')
        t=np.arange(size,dtype='f')*(n/size)
        i=t.astype(int)
        t=t-i
        t=(t*t*(3-2*t)).astype('f')
        for k in range(3):
            b=t.reshape([size if j==k else 1 for j in range(3)])
            a=np.take(a,i,axis=k)*(1-b)+np.take(a,(i+1)%n,axis=k)*b
        result+=a*weight
    return (result-result.mean())/result.std()
density=lattice([(4,1),(8,.64),(16,.40),(32,.23),(48,.12)])
billows=lattice([(7,1),(14,.53),(28,.32),(48,.18)])
raw=np.stack([density,billows],axis=-1)
path=Path(__file__).resolve().parents[1]/'Assets/Resources/Cirrus.bytes'
np.clip(np.rint(127.5+raw*47),0,255).astype('uint8').tofile(path)
print(path.name,path.stat().st_size)
