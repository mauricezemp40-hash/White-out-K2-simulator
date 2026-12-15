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
        u=x+41*n+11*m+2.6*f
        v=y+23*m+5*f+1.8*g
        bowl=np.maximum(-95+x*.10,0)+.32*np.maximum(abs(v-560)-1350,0)
        # Single bent apex, secondary broken western tooth, staggered buttresses
        h=bowl
        for cx,cy,top,sx,sy in [
            (5620,980,3366,.96,1.35),(5070,-425,2620,1.33,1.44),(5120,-241,2520,1.08,1.56),
            (5390,1730,2730,1.08,1.47),(4830,-760,2400,.93,1.04),
            (4100,300,1960,.94,1.18),(3910,791,1870,1.02,1.24),(3890,1350,1820,.97,1.4),
            (2620,-370,1240,.91,1.02),(2680,1350,1190,.98,1.62),
            (1850,1910,930,.91,1.45),(1850,-1180,990,1,1.32),
            (2510,-1110,1630,1.24,1.88),(2250,-1040,1520,1.25,1.84),
            (3520,2240,2130,1.17,1.71),(3650,2370,2070,1.26,1.67),
            (4390,-990,2510,1.12,1.81),(1800,2400,1430,1.24,1.51),
            (3700,2540,1950,.86,1.03),(5270,2520,2300,.86,1.25),
            (430,-1210,860,.92,1.23),(-600,2210,1130,1,1)]:
            a=(u-cx)*sx;b=(v-cy+.17*(u-cx))*sy
            dist=np.maximum(abs(a),abs(b))+.38*np.minimum(abs(a),abs(b))
            h=np.maximum(h,top-dist)
        # Corrugated spurs. Converging ridges connect the cirques to the summit.
        jct=v-980+.18*(u-5620)
        fan=jct/(.8+abs(u-5620)/2200)
        rib=abs(np.sin(fan*.011+.87*n+.34*m))+.36*abs(np.sin(.032*fan+.66*m))
        h+=ease((h-220)/890)*(45-94*rib+7*f-3*abs(g))
        lines=v+.32*u+53*n
        ridges=abs(np.sin(.016*lines+.49*m))+.4*abs(np.sin(.042*lines+.64*f))
        h+=(26*n+12*m+5*f+1.9*g+.64*noise(5,18)-18*ridges)*(.12+.88*ease(h/430))
        # Serac terraces flow to the moraine, crevasses parallel to tension lines.
        ice=ease((x-95)/220)*ease((1790-x)/620)*ease((1500-v)/430)*ease((v+620)/420)
        stress=(x-.24*v+39*n+13*m+4*f+g)*.057
        h+=ice*(9+3*f+5*m+.8*g+4*abs(np.sin(.6*stress))-8*sat((np.cos(stress)-.77)*4)**2)
        h+=ease((x-4150)/320)*ease((4960-x)/180)*ease((1300-v)/500)*ease((v+120)/300)*(
            60*np.tanh((u-4490-.00048*(v-510)**2)/27)+11*g)
        h=np.maximum(h,(x-410)*.34-36+13*m+3*f+1.2*g)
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
        influence=(1+np.maximum(0,d-core*.6)**2/25)**-2.5 * (1-ease((d-355)/32))
        ripple=.09*np.sin(x*.29+y*.33)+.11*np.sin(x*.41-y*.15)+.037*np.sin(x*1.2+y*.91)
        slope=az+t*(bz-az)-ease((az-2770)/390)*np.maximum(0,d-core)*.73+w*((1.4*np.sin(t*17)+.37*np.sin(t*43))*sat((length-80)/300)+ripple+.072*side*np.sin(phase+t*11))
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
    # Raise the apron under the high traverses, smoothly enough that it
    # joins the ridge away from the traverse instead of forming a shear wall.
    for j in range(0,ny+1,128):
        y=np.arange(j,min(ny+1,j+128),dtype='f')[:,None]+y0
        x=np.arange(nx+1,dtype='f')[None,:]+x0
        skirt=np.full_like(h[j:j+128],-2000)
        for name,(cx,cy,z) in points.items():
            if z<300:continue
            dx=x-cx;dy=y-cy
            if np.min(abs(dy))>1240:continue
            r=np.hypot(dx,dy)
            apron=z-1.02*r-29-71*ease((r-720)/410)
            skirt=np.maximum(skirt,apron)
        channel=y-.21*x+74*np.sin(x*.0029)+21*np.sin(.0064*y-.0089*x)
        noise=4.3*np.cos(.042*channel)+2.4*np.sin(.073*channel+.017*x)+1.5*np.sin(.11*channel+.12*x)
        # Resample the underlying rock relief rather than stamping identical waves.
        base=h[j:j+128]
        block=np.minimum(70,np.maximum(-70,base-(.41*x-180)))
        gullies=9*np.sin(.004*x+.006*y)+3.4*np.sin(.023*x-.016*y)
        channel+=gullies+block*.08
        noise+=.36*block+6*np.sin(.033*channel+.32*gullies+.004*x)+2.3*np.cos(.11*channel-.11*gullies)
        h[j:j+128]=np.maximum(h[j:j+128],skirt+noise-13*np.abs(np.sin(.016*channel)))
    macro=boxblur(boxblur(h,49,0),49,1)
    blend=ease(best*(1.19+.07*np.cos(route*.017)))
    h[:]=route+(macro-route)*blend+(h-macro)*ease(best*4.4)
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
        h[j:j+256]+=ease(d*4)*ease((x-390)/1300)*(9-17*fold-4*grain)
        h[j:j+256]=np.minimum(h[j:j+256],3366-.245*np.hypot(x-5620,y-980))
        # Offset bedrock seams and wind lips preserve the main line and alter the flanks.
        transverse=y-.44*x+6.4*np.sin(.058*x)+1.3*np.sin(.17*x+.21*y)
        frac=np.abs(np.sin(transverse*.053+.34*np.sin(.027*y)))
        ribs=np.sin(.021*x-.014*y)+.68*np.cos(y*.041+x*.051)
        h[j:j+256]+=ease(d*27)*ease((x-500)/1410)*(1-ease(d*2))*(7-10*frac+4*ribs)
        # Broken parallel ribs and calving terraces flank the lower glacier.
        a=x*.71+y*.66+4*np.sin(.041*y)+1.65*np.sin(.182*x+.067*y)
        b=y*.71-x*.66+1.1*np.sin(a*.29)
        slab=np.sin(a*.22+.7*np.sin(.14*b)+1.2*np.sin(.079*a-.033*b))+.48*np.sin(.53*b+.11*a)
        lip=np.tanh(3.5*slab)
        mask=ease((x-53)/144)*ease((1400-x)/290)*ease((1510-y)/260)*ease(d*28)*(.72+.28*np.sin(.028*x+.017*y))
        h[j:j+256]+=mask*(1.3*lip+.85*slab+1.2*np.cos(.047*b+.014*a)-3*ease((-slab-.93)*5))
        # Transverse crevasse fields break across the flow, with their own
        # pressure ridges. Keep both the main route and alternatives unchanged.
        river=y-135-.54*x-134*np.sin(.004*x-.62)
        side=river/(.64+.39*ease(x/900))
        tongue=ease((x-74)/160)*ease((1580-x)/320)*ease((970-abs(side))/328)*ease((d-.025)*7)
        fracture=x+.20*river+.00073*river**2+11*np.sin(.013*y)+3*np.sin(.044*y+.032*x)
        blocks=fracture*.148+.62*np.sin(.064*fracture+.052*y)+.51*np.sin(.083*x-.105*y)
        joint=side*.13+.63*np.sin(.069*fracture)+.34*np.sin(.137*side)
        fin=np.tanh(2.2*(.18+np.cos(blocks)+.47*np.sin(joint)))
        rift=ease((np.cos(.42*blocks+.34*np.cos(joint))-.79)*6)
        shear=ease(.28+np.sin(.016*river+.006*x)+.3*np.sin(.041*river))
        moraine=ease((32-abs(side-252-25*np.sin(.014*x)))/32)
        h[j:j+256]+=tongue*(shear*(6.5*fin+2.35*np.cos(joint)-9.7*rift+1.8*np.cos(.117*side))+5*moraine)
        # Cut the long apron below each rock buttress into branching gullies.
        flank=ease((d-.13)*1.65)*ease((x-1250)/800)*ease((5400-x)/550)
        chute=y+.21*x+44*np.sin(x*.0052+y*.001)+13*np.sin(x*.021+y*.006)
        vein=np.abs(np.sin(.023*chute+.71*np.sin(.047*chute)))
        fork=np.abs(np.sin(.076*chute-.014*x+.54*np.sin(.053*y)))
        h[j:j+256]+=flank*(25-49*vein-9*fork+6*np.sin(.013*chute))
    def patch(cx,cy,r,fn):
        box=np.s_[cy-y0-r:cy-y0+r+1,cx-x0-r:cx-x0+r+1]
        y,x=np.ogrid[-r:r+1,-r:r+1]
        x=x.astype('f');y=y.astype('f')
        a=h[box];a+= (fn(x,y)-a)*ease((r-np.hypot(x,y))/(r*.42))
    for k in (0,5,10,15,20,25):
        x,y,z=points[rows[k]['Name']]
        patch(int(x),int(y),42 if not k else 22 if k<25 else 8,lambda a,b:z+.054*ease((np.hypot(a,b)-8)/3)*np.sin(a+b*.41))
    # The NW shoulder rises across the end of the V04 traverse. Roll the
    # landing out across 50 m so that the side approach meets the camp terrace.
    row,col=1514,3842
    area=h[row-62:row+63,col-62:col+63]
    dy,dx=np.ogrid[-62:63,-62:63]
    along=.769*dy-.64*dx
    across=.64*dy+.769*dx
    ramp=1420-.726*np.maximum(0,along-7.7)
    mix=ease((10-abs(across))/5)*ease((along-5)/4)*ease((53-along)/18)
    area+=(ramp-area)*mix
    # Sheltered basin east bank, shore at -0.57 m.
    patch(22,-6,23,lambda a,b:np.minimum(.08*np.sin(a+b),-2.1+2.5*((a/14)**2+(b/9)**2)+.21*np.sin(a*.63+b*.7)))
    # Ice block beside the gear terrace and a tilted landing rock.
    patch(6,7,3,lambda a,b:.39*sat(1.74-abs(a+.5*b))*sat(1.68-abs(b))+.12*np.cos(a+b))
    patch(235,190,17,lambda a,b:40+.012*(a+b))
    patch(238,194,2,lambda a,b:40.08+.47*sat(1.16-abs(a-.23*b))*sat(1.35-abs(b)))
    patch(470,515,21,lambda a,b:110+.05*a+.08*b-.28*sat(1-abs(abs(.77*a+.64*b+.48*np.sin(b*.56))-3)*.59))
    patch(2290,420,19,lambda a,b:1086+8*sat(a+.5))
    patch(1112,1230,24,lambda a,b:390+.1*a-30*sat((3.8-abs(b-.31*a-.91*np.sin(.22*a)))*.86)*ease((17-abs(a))/4))
    # Ice funnels bordering the route. A snow lid at the first funnel
    # is a separate runtime patch, so opening it reveals the true floor.
    patch(876,850,13,lambda a,b:243+.13*a+.09*b-13*ease((2.9-abs(b-.22*a))/2.15)*ease((10-abs(a))/4))
    for i in (11,14,17,21,23):
        cx,cy,z=points[rows[i]['Name']]
        dx,dy,_=points[rows[i+1]['Name']]
        bearing=math.atan2(dy-cy,dx-cx)
        for sign in (-1,1):
            x=int(cx-sign*math.sin(bearing)*21)
            y=int(cy+sign*math.cos(bearing)*21)
            def pillar(a,b):
                s=a*math.cos(bearing)+b*math.sin(bearing)
                t=b*math.cos(bearing)-a*math.sin(bearing)
                cut=abs(t+.29*s+.43*np.sin(s*1.14))
                face=(1.4+.35*sign)*np.maximum(0,10-cut-.31*abs(s))
                if i==17:face*=-.91
                return z+s*.36+face+1.3*np.sin(.41*s+.3*t)
            patch(x,y,13,pillar)
    # Wind-packed banks flank the high tents. Bake the arcs directly into
    # the same triangulated surface sampled for walking, footprints and falls.
    for idx in (10,15,20):
        cx,cy,z=points[rows[idx]['Name']]
        for ox,oy in ((1.65,-4.18),(-3.5,6.35),(7.3,-6.93),(-7.99,-2.90)):
            i=int(cx-x0+ox);j=int(cy-y0+oy)
            box=np.s_[j-6:j+7,i-6:i+7]
            y,x=np.ogrid[-6:7,-6:7]
            x=x+i+x0-cx-ox;y=y+j+y0-cy-oy
            length=np.hypot(x*.88,y)
            crest=ease(1-abs(length-2.76)/1.52)
            opening=ease((x+2.14)/2.36)*ease((abs(y+oy)-1.19)/1.5)
            h[box]+=crest*opening*(.61+.16*np.sin(y+.3*x)+.25*(idx/20))
    # Preserve the summit as the sole high point after local relief edits.
    yy,xx=np.ogrid[y0:y0+ny+1,x0:x0+nx+1]
    np.minimum(h,3366-.18*np.maximum(0,np.hypot(xx-5620,yy-980)-8),out=h)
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
