"""Bake the fictional south face. Coordinates in metres, north first.
Run with Python 3 and NumPy. No source DEM or external art required.
"""
import csv, math, struct, zlib
from pathlib import Path
import numpy as np

root = Path(__file__).resolve().parents[1]/'SourceData'/'Tour'
with (root/'Veyra.csv').open(encoding='utf-8-sig') as stream:
    rows = list(csv.DictReader(stream))
points = {r['Name']: tuple(int(r[k])/100 for k in ('UE_X_cm','UE_Y_cm','UE_Z_cm')) for r in rows}
assert points['M25']==(5620,980,3366) and len(points)==36
nx,ny,x0,y0=8192,4608,-1152,-1664
def sat(a): return np.clip(a,0,1)
def ease(a):
    a=sat(a)
    return a*a*(3-2*a)
def field():
    # Coherent displacement, anisotropic fluting on the steep faces
    
    out=np.empty((ny+1,nx+1),np.float32)
    for j in range(0,ny+1,128):
        y=np.arange(j,min(ny+1,j+128),dtype=np.float32)[:,None]+y0
        x=np.arange(nx+1,dtype=np.float32)[None,:]+x0
        def noise(size,seed):
            u=(x-x0)/size
            v=(y-y0)/size
            a=u.astype('i');b=v.astype('i')
            tab=np.random.default_rng(seed).uniform(-1,1,(2+int(ny/size),2+int(nx/size))).astype('f')
            s=ease(u-a.astype('f'));t=ease(v-b.astype('f'))
            return (tab[b,a]*(1-s)+tab[b,a+1]*s)*(1-t)+(tab[b+1,a]*(1-s)+tab[b+1,a+1]*s)*t
        n=noise(307,2);m=noise(123,3);f=noise(39,11);g=noise(13,24)
        u=x+65*n+19*m+7*f
        v=y+43*m+14*f+6*g
        bowl=np.maximum(-95+x*.10,0)+.32*np.maximum(abs(v-560)-1350,0)
        # Single bent apex, secondary broken western tooth, staggered buttresses
        h=bowl
        for cx,cy,top,sx,sy in [
            (5620,980,3366,.96,1.35),(5250,100,3080,.94,1.48),(5160,-20,2990,.95,1.43),
            (5300,208,2990,.82,1.37),(4830,-760,2400,.93,1.04),
            (4100,300,1960,.94,1.18),(3910,791,1870,1.02,1.24),(3890,1350,1820,.97,1.4),
            (2620,-370,1240,.91,1.02),(2680,1350,1190,.98,1.62),
            (1850,1910,930,.91,1.45),(1850,-1180,990,1,1.32),
            (3700,2540,1950,.86,1.03),(5270,2520,2300,.86,1.25),
            (430,-1210,860,.92,1.23),(-600,2210,1130,1,1)]:
            a=(u-cx)*sx;b=(v-cy+.17*(u-cx))*sy
            dist=np.maximum(abs(a),abs(b))+.38*np.minimum(abs(a),abs(b))
            h=np.maximum(h,top-dist)
        lines=v+.32*u+53*n
        ridges=abs(np.sin(.016*lines+.49*m))+.4*abs(np.sin(.042*lines+.64*f))
        h+=(38*n+24*m+12*f+4*g+1.15*noise(5,18)-23*ridges)*(.12+.88*ease(h/430))
        # Serac terraces flow to the moraine, crevasses parallel to tension lines.
        ice=ease((x-95)/220)*ease((1790-x)/620)*ease((1500-v)/430)*ease((v+620)/420)
        stress=(x-.24*v+39*n+13*m+4*f+g)*.057
        h+=ice*(11+8*f+7*m+1.6*g+4*abs(np.sin(.6*stress))-12*sat((np.cos(stress)-.77)*4)**2)
        h+=ease((x-4150)/320)*ease((4960-x)/180)*ease((1300-v)/500)*ease((v+120)/300)*(
            60*np.tanh((u-4490-.00048*(v-510)**2)/27)+11*g)
        h=np.maximum(h,(x-410)*.43-35+25*m+19*f+6*g)
        h=np.minimum(h,3366-.83*np.hypot((x-5620)*.49,(y-980)*.61))
        out[j:j+128]=h
    return out

def stamp(h):
    # Blend overlapping path envelopes once, to avoid steps at forks.
    best=np.full_like(h,10000)
    route=np.zeros_like(h);weight=np.zeros_like(h)
    def segment(a,b,width,phase):
        ax,ay,az=a;bx,by,bz=b
        dx=bx-ax;dy=by-ay;length=math.hypot(dx,dy)
        if length==0:return
        core=max(4,min(width*.19,16))
        pad=core+380
        i=int(min(ax,bx)-x0-pad);j=int(min(ay,by)-y0-pad)
        box=np.s_[j:int(max(ay,by)-y0+pad+2),i:int(max(ax,bx)-x0+pad+2)]
        dst=best[box]
        y,x=np.ogrid[:dst.shape[0],:dst.shape[1]]
        x=x.astype('f')+i+x0-ax;y=y.astype('f')+j+y0-ay
        t=sat((x*dx+y*dy)/length**2)
        d=np.hypot(x-dx*t,y-dy*t)
        w=np.sin(t*np.pi)**2
        side=(x*dy-y*dx)/length
        d2=(d-core*(.8+.2*np.cos(phase+t*12)))/(pad-core)
        dst[:]=np.minimum(dst,d2)
        influence=(1+np.maximum(0,d-core*.6)**2/25)**-2.5 * (1-ease((d-300)/69))
        ripple=.09*np.sin(x*.29+y*.33)+.11*np.sin(x*.41-y*.15)+.037*np.sin(x*1.2+y*.91)
        slope=az+t*(bz-az)+w*((1.4*np.sin(t*17)+.37*np.sin(t*43))*sat((length-80)/300)+ripple+.072*side*np.sin(phase+t*11))
        # Compressive steps with a low shoulder on either side. Take height
        # from the approach so both ends and branch connections stay fixed.
        steps={1:(.42,3.6),2:(.55,5.2),4:(.72,7.4),7:(.39,4.1),
               11:(.64,6.1),13:(.32,4.8),16:(.68,5.6),18:(.54,7.9),
               20:(.43,6.3),22:(.48,5.7),24:(.59,8.3)}
        if phase in steps:
            center,height=steps[phase]
            s=(t-center)*length
            edge=.09*side+.17*np.sin(side*.53)+.62*np.sin(.19*side)
            # Jointed buttresses break the skyline outside the central chimney.
            flank=ease((abs(side)-.95)/3.7)
            bedding=.78*np.sin(side*.61+phase)+.34*np.cos(side*1.7+phase*.5)
            edge+=flank*(2.05*bedding+.92*np.sin(side*1.14))
            step=sat((s-edge)/(1.24+flank*(.95+.73*bedding))+.5)
            crown=ease((s-edge+1.15)/2.6)*ease((12-s)/10)
            slope+=flank*ease((25-abs(side))/9)*(
                height*(.37*bedding+.17*np.sin(.78*s+side*.46))*crown+
                np.maximum(0,1.-abs(s-edge+1.8)/3.5)*(1.13+.85*np.sin(side*.94)))
            slope+=height*(step-ease((s+27)/54))*ease((28-abs(side))/11)
        if phase==3:
            slope+=w*ease(abs(side)/12)*(4*np.sin(side*.38+t*8)-11*sat((np.cos(.16*side+.4*np.sin(t*20))-.92)*14))
        route[box]+=slope*influence;weight[box]+=influence
    for k,r in enumerate(rows):
        name=r['Name']
        if k==0:continue
        ends=[points[r['Previous']],points[name]]
        if k>=26:ends.append(points[r['Next']])
        if k==8:ends.insert(1,(2251,420,1081))
        if k==9:ends.insert(1,(2320,420,1101))
        for a,b in zip(ends,ends[1:]):segment(a,b,int(r['Corridor_m']),k)
    route/=np.maximum(weight,1e-15)
    # Interpolate the long wavelength grade. Keep the original rock faces and
    # wind ribs outside the footpath, attenuating their amplitude near the line.
    def boxblur(src,r,axis):
        temp=src if axis==0 else src.T
        strip=np.cumsum(temp,axis=0,dtype='d')
        q=np.arange(len(temp))
        result=(strip[np.minimum(len(temp)-1,q+r)]-strip[np.maximum(0,q-r)])/(2*r)
        return (result if axis==0 else result.T).astype('f')
    macro=boxblur(boxblur(h,49,0),49,1)
    blend=ease(best)
    h[:]=route+(macro-route)*blend+(h-macro)*ease(best*5.8)
    # Leave broken, irregular boundaries instead of smooth road cuts.
    for j in range(0,ny+1,256):
        y=np.arange(j,min(ny+1,j+256),dtype='f')[:,None]+y0
        x=np.arange(nx+1,dtype='f')[None,:]+x0
        d=best[j:j+256]
        h[j:j+256]+=(.14+.86*ease((x-80)/660))*ease(d*9)*(1-ease(d))*(
          5*np.sin(.068*x+.024*y+1.6*np.sin(y*.067))+2.8*np.sin(.16*y-.076*x+np.sin(x*.17))
          +1.9*np.sin(x*.28+y*.37+1.5*np.cos(y*.22)))
        # Distinct faces between the traverses. A common mask preserves the survey.
        v=y+.27*x+35*np.sin(.009*x+.013*y)
        fold=np.abs(np.sin(v*.014+.54*np.sin(v*.029)+.2*np.sin(.037*x)))
        grain=np.abs(np.sin(v*.052+1.14*np.sin(.014*x)))
        h[j:j+256]+=ease(d*4)*ease((x-390)/1300)*(24-43*fold-12*grain)
        h[j:j+256]=np.minimum(h[j:j+256],3366-.245*np.hypot(x-5620,y-980))
        # Broken parallel ribs and calving terraces flank the lower glacier.
        a=x*.71+y*.66+4*np.sin(.041*y)+1.65*np.sin(.182*x+.067*y)
        b=y*.71-x*.66+1.1*np.sin(a*.29)
        slab=np.sin(a*.22+.7*np.sin(.14*b))+.48*np.sin(.53*b+.11*a)
        lip=np.tanh(3.5*slab)
        mask=ease((x-53)/144)*ease((1400-x)/290)*ease((1510-y)/260)*ease(d*28)
        h[j:j+256]+=mask*(1.6*lip+1.15*slab+2.1*np.cos(.047*b+.014*a)-3*ease((-slab-.93)*5))
    def patch(cx,cy,r,fn):
        box=np.s_[cy-y0-r:cy-y0+r+1,cx-x0-r:cx-x0+r+1]
        y,x=np.ogrid[-r:r+1,-r:r+1]
        x=x.astype('f');y=y.astype('f')
        a=h[box];a+= (fn(x,y)-a)*ease((r-np.hypot(x,y))/(r*.42))
    for k in (0,5,10,15,20,25):
        x,y,z=points[rows[k]['Name']]
        patch(int(x),int(y),42 if not k else 22 if k<25 else 8,lambda a,b:z+.054*ease((np.hypot(a,b)-8)/3)*np.sin(a+b*.41))
    # Sheltered basin east bank, shore at -0.57 m.
    patch(22,-6,23,lambda a,b:np.minimum(.08*np.sin(a+b),-2.1+2.5*((a/14)**2+(b/9)**2)+.21*np.sin(a*.63+b*.7)))
    # Ice block beside the gear terrace and a tilted landing rock.
    patch(6,7,3,lambda a,b:.39*sat(1.74-abs(a+.5*b))*sat(1.68-abs(b))+.12*np.cos(a+b))
    patch(235,190,17,lambda a,b:40+.012*(a+b))
    patch(238,194,2,lambda a,b:40.08+.47*sat(1.16-abs(a-.23*b))*sat(1.35-abs(b)))
    patch(470,515,21,lambda a,b:110+.05*a+.08*b-.28*sat(1-abs(abs(.77*a+.64*b+.48*np.sin(b*.56))-3)*.59))
    patch(2290,420,19,lambda a,b:1086+8*sat(a+.5))
    patch(1112,1230,24,lambda a,b:390+.1*a-30*sat((3.8-abs(b-.31*a-.91*np.sin(.22*a)))*.86)*ease((17-abs(a))/4))
    for name,(x,y,z) in points.items():
        assert abs(h[int(y-y0),int(x-x0)]-z)<.1,(name,h[int(y-y0),int(x-x0)],z)
    # Delta coding compresses very smooth parts losslessly without a large PAK.
    quant=np.rint(h*100).astype('<i4')
    quant[:,1:]=np.diff(quant,axis=1)
    with (root/'Veyra.bytes').open('wb') as out:
        out.write(struct.pack('<iifff',nx,ny,100*x0,100*y0,100))
        out.write(zlib.compress(quant.tobytes(),3))
        print('Veyra bytes',out.tell(), 'min/max',h.min(),h.max())
if __name__=='__main__':stamp(field())
