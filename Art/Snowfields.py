"""Bake periodic surface slopes and crease masks for Summit/Scree. No image inputs."""
from pathlib import Path
import numpy as np
N = 1024
out = Path(__file__).resolve().parents[1]/'Assets'/'Resources'
rng = np.random.default_rng(82151)
y, x = np.mgrid[:N, :N].astype('f')/N

def ease(t):
    v = np.clip(t,0.,1.)
    return v*v*(3-2*v)

def noise(nx,ny,u=x,v=y):
    src=rng.uniform(-1,1,(ny,nx)).astype('f')
    uu,vv=u*nx,v*ny
    a,b=np.floor(uu).astype('i'),np.floor(vv).astype('i')
    p,q=ease(uu-a),ease(vv-b)
    def pick(k,j):return src[(b+j)%ny,(a+k)%nx]
    return ((pick(0,0)*(1-p)+pick(1,0)*p)*(1-q)+(pick(0,1)*(1-p)+pick(1,1)*p)*q).astype('f')

def cells(n,u,v):
    # First and second nearest seed define fine angular seams.
    a,b=u*n,v*n
    i,j=np.floor(a).astype('i'),np.floor(b).astype('i')
    src=rng.uniform(.04,.96,(n,n,2)).astype('f')
    one=np.full_like(a,12.)
    two=one.copy()
    for di in (-1,0,1):
        for dj in (-1,0,1):
            k,l=i+di,j+dj
            s=src[l%n,k%n]
            dist=((a-k-s[:,:,0])**2+(b-l-s[:,:,1])**2).astype('f')
            two=np.minimum(two,np.maximum(dist,one))
            one=np.minimum(one,dist)
    return np.sqrt(two)-np.sqrt(one)

def bake(name,height,contrast,alpha,m):
    scale=N/(m*2)
    slopes=[(np.roll(height,1,i)-np.roll(height,-1,i))*scale for i in (1,0)]
    data=np.stack([.5+.5*np.tanh(slopes[0]),.5+.5*np.tanh(slopes[1]),contrast,alpha],-1)
    assert np.isfinite(data).all()
    np.rint(np.clip(data,0,1)*255).astype(np.uint8).tofile(out/(name+'.bytes'))
    print(name,data.mean((0,1)).round(3),data.std((0,1)).round(3))

warp=noise(4,5)*.039+noise(11,7)*.009+noise(29,21)*.002
u=x+warp
drift=noise(17,5,u)+.36*noise(36,7,u)+.19*noise(84,13,u)
bank=noise(6,4)+.32*noise(18,9)
grain=noise(199,121)+.46*noise(461,299)
ridge=ease((drift+.13)*3.65)
scallop=noise(78,19,u)+.51*noise(125,27,u)
h=(.046*drift+.024*ridge+.014*scallop+.0037*grain+.0015*noise(627,557))*(.83+.38*bank)
line=cells(6,x+.15*warp+.0016*grain,y+.46*warp+.0008*grain)
breaks=(1-ease(line/.044))*ease(.48+1.62*bank+.37*noise(8,9))
bake('WindCrust',h,.48+.18*drift+.129*scallop+.075*grain+.21*bank,breaks,7.7)

c=cells(21,x+.003*noise(27,32)+.0008*grain,y+.003*noise(26,32))
f=cells(56,x,y)
shard=np.minimum(c*3,1)*(.59+.34*noise(17,17))+.31*np.minimum(f*3,1)
gravel=.035*shard+.012*noise(34,35)+.003*grain+.002*noise(460,460)
bake('Moraine',gravel,.16+shard*.64+.12*grain,ease((.115-c)*8.7),2.4)
