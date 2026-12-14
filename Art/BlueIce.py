"""Periodic mechanical fracture field. Channels: pressure, microcracks, brine, silt."""
import numpy as np
from pathlib import Path
N=1024
rng=np.random.default_rng(71001)
y,x=np.indices((N,N),dtype=np.float32)/N
def smooth(size):
    a=rng.random((size,size),dtype=np.float32)
    u=x*size;v=y*size
    i=u.astype(int);j=v.astype(int)
    u-=i;v-=j
    u=u*u*(3-2*u);v=v*v*(3-2*v)
    return ((1-u)*a[j,i]+u*a[j,(i+1)%size])*(1-v)+((1-u)*a[(j+1)%size,i]+u*a[(j+1)%size,(i+1)%size])*v
silt=.46*smooth(4)+.28*smooth(9)+.15*smooth(26)+.07*smooth(71)+.04*smooth(180)
X=x+.061*(smooth(6)-.5)+.013*smooth(13)+.003*smooth(61)+.001*smooth(169)
Y=y+.035*(smooth(5)-.5)+.007*smooth(29)+.002*smooth(79)
def plates(nx,ny):
    u=X*nx;v=Y*ny
    sites=rng.uniform(.07,.93,(ny,nx,2)).astype('f')
    i=np.floor(u).astype('i');j=np.floor(v).astype('i')
    a=np.full_like(x,99);b=a.copy()
    for di in range(-1,2):
        for dj in range(-1,2):
            sample=sites[(j+dj)%ny,(i+di)%nx]
            dist=((u-i-di-sample[...,0])**2+(v-j-dj-sample[...,1])**2).astype('f')
            b=np.minimum(b,np.maximum(dist,a))
            a=np.minimum(a,dist)
    return np.sqrt(b)-np.sqrt(a)
f=plates(4,8)
g=plates(11,16)
core=np.exp(-f*54)
rim=np.exp(-f*11)*.59+np.exp(-f*221)*.41
seam=(.24*rim+.76*core)*np.clip(.21+1.33*smooth(6),0,1)
hair=np.exp(-g*47)*np.clip(3*smooth(13)-.84,0,1)
pockets=(smooth(156)*.64+.36*smooth(338))**9
data=np.stack([seam,hair,np.clip(pockets*2,0,1),silt],axis=-1)
np.uint8(np.clip(data*255,0,255)).tofile(Path(__file__).resolve().parents[1]/'Assets'/'Resources'/'BlueIce.bytes')
