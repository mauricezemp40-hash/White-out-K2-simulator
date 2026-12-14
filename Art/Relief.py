"""Generate a shaded, sub-sampled relief for the backdrop from the local K2 elevation grid.
The smaller flutings, avalanches and erosion channels are artistic displacements.
Usage: python Art/Relief.py (numpy only).
"""
from pathlib import Path
import struct
import numpy as np
DATA=Path(__file__).resolve().parents[1]/'Assets'/'Resources'
origin=(DATA/'K2.bytes').read_bytes()
_,w,h,dx,dz,level=struct.unpack_from('<3i3f',origin)
elev=np.frombuffer(origin,dtype='<f4',offset=24).reshape(h,w)
rng=np.random.default_rng(1467)
def smooth(a,b,v):
    u=np.clip((v-a)/(b-a),0,1)
    return u*u*(3-2*u)
def interp(a,x,y,ease=False):
    ix=x.astype('int32');iy=y.astype('int32')
    fx=x-ix;fy=y-iy
    if ease:fx=smooth(0,1,fx);fy=smooth(0,1,fy)
    return (1-fy)*(a[iy,ix]*(1-fx)+a[iy,ix+1]*fx)+fy*(a[iy+1,ix]*(1-fx)+a[iy+1,ix+1]*fx)
U,V=992,736
i,j=np.meshgrid(np.linspace(.02,w-1.02,U),np.linspace(261.1,.02,V))
def noise(u,v,size):
    a=(u-u.min())/size
    b=(v-v.min())/size
    field=rng.uniform(-1,1,(int(b.max())+2,int(a.max())+2))
    return interp(field,a,b,True)
x=(i-91)*dx
z=(284-j)*dz
base=interp(elev,i,j)-level
gx,gz=np.gradient(base)
steep=smooth(2,16,np.hypot(gx,gz))
px=x+noise(x,z,123)*29+.23*z
pz=z+noise(x,z,217)*45
warp=np.zeros_like(x)
for k,size in enumerate([117,62,31,16,8]):
    a=noise(px+.1*base,pz*.72,size)
    b=noise(px*.52,pz+base*.19,size)
    warp+=(.42-abs(a-.15*b))*size**.79*.87+b*size*.061
warp*=.58+.89*steep
# Keep the near range low and grade out its rectangular boundaries.
active=smooth(610,2770,np.hypot(x,z))*smooth(0,39,i)*smooth(333,303,i)*smooth(0,26,j)*smooth(260,213,j)
y=(base+warp-128)*.426*active-217*(1-active)
# Horizon visibility in the key-light direction in original grid coordinates.
visibility=np.ones_like(y)
for shift in (2,4,8,12,18,25,38,51,65,81,101,132,156,190,250):
    # local light points toward the southwest after scene rotation
    tx=-int(.82*shift);tz=-int(.45*shift)
    test=np.roll(y,(-tz,-tx),(0,1))
    m=np.hypot(tx*dx*333/U,tz*dz*261/V)*.39
    vis=smooth(-m*.083-1,m*.083+2,y+.668*m-test)
    vis[:-tz,:]=1;vis[:,:-tx]=1
    visibility=np.minimum(visibility,vis)
rock=.13+.14*(noise(px,pz,62)+.61*noise(x,z,25))+.08*steep
snow=.49+.39*smooth(600,3100,base)+.13*noise(x,z,72)
rgba=np.stack([rock,0*snow,snow,.59+.41*visibility],axis=-1)
data=struct.pack('<2i4f',U,V,float(x.min()*.39),float(z.min()*.39),float(np.ptp(x)*.39/(U-1)),float(np.ptp(z)*.39/(V-1)))
dest=DATA/'Relief.bytes'
dest.write_bytes(data+y.astype('<f4').tobytes()+(np.clip(rgba,0,1)*255).astype('uint8').tobytes())
print(dest.name,dest.stat().st_size,round(y.max()),round(visibility.mean(),3))
