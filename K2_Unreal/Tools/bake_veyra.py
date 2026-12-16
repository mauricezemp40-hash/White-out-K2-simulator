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

def gate(h):
    """Three sheared steps. Do not flatten the side routes. They intersect
    the same thrust fault out in the rock, hundreds of metres from the ice."""
    block=h[:,2290-350-x0:2290+371-x0]
    y,x=np.ogrid[y0-420:y0-420+ny+1,-350:371]
    x=x.astype('f');y=y.astype('f')
    # The lip of the upper cirque starts as a long creased rock bed across
    # both shoulders. Fade the height back into the receiving slope.
    l=np.abs(y)
    off=15*np.sin(.018*y)+3.6*np.cos(.061*y)+1.46*np.sin(.191*y)
    off+=ease((l-194)/400)*(51*np.sin(.008*y)+9*np.sin(.038*y))
    fault=x-24-off
    rise=10+6.4*np.cos(.067*y)**2+8.3*np.sin(.013*y)**2
    sill=(sat((fault+1.7)/3.3)-ease((fault+25)/119))*rise
    block+=sill*ease((l-86)/45)
    # Thirty metres of plan distance to the upper terrace. A shallow
    # platform links the middle and east sectors after the second tier.
    apron=ease((x+28)/23)*ease((115-x)/76)*ease((193-l)/67)
    outer=ease((l-4.1)/11)
    thread=1-ease((np.minimum(abs(y+45),abs(y-63))-2.2)/6.7)
    split=outer*(1-thread*.89)
    fluke=np.sin(.48*y+.6*np.sin(.126*y))+.39*np.sin(y*1.13+.68)
    sweep=(3*np.sin(.08*y)+1.26*fluke-.031*y)*outer
    ledge=1086+8*sat(x+.5+sweep*.75)
    bed=10+sweep+1.02*split*np.sin(.67*y)
    lip=24+(.46*sweep-3.1*np.sin(.087*y)+1.55*fluke)*outer
    mid=sat(.5+(x-bed)/(4.1+1.6*split))
    top=sat(.5+(x-lip)/(5.6+1.3*split))
    ledge=ledge+34*mid+48*top
    # Fracture the two columns of the icefall. Stepped compression lips
    # interrupt the long flutes, with broad snow shelves under the crests.
    # A few shallower chutes allow lateral transfers among the sheets.
    wings=ease((l-4.)/14)*(1-thread*.83)
    rift=np.clip((np.sin(.112*y+.9)+.52*np.sin(.316*y-.28)+.27*np.sin(.788*y))*1.2,-1,1)
    trace=x-13+.95*fluke+2.6*rift+3*np.sin(.116*y)
    lobe=x-21-.3*sweep+.86*fluke+2.1*np.cos(.129*y)
    fold1=sat(.5+trace/2.5)
    fold2=sat(.5+lobe/4.2)
    ledge+=wings*(16*(fold1-mid)+22*(fold2-top))
    ledge+=wings*ease((x-4)/6)*ease((38-x)/11)*(8.3*rift+3.27*np.cos(.36*x+.113*y))
    ledge+=outer*(2.6+1.7*rift)*np.sin(.328*y+.48*x)*ease((29-x)/6)
    # Kinked rock seam on the left, parallel crevasses hooked right.
    buttress=8*np.sin(.068*y)+2.42*fluke+2*np.sin(.72*x+.25*y)
    buttress+=8.7*np.maximum(0,1-abs(y+55+.33*x)/6)
    pillar=(3.4+1.6*fluke+1.45*np.cos(.27*x+.73*y))*np.abs(np.sin(.48*y+.13*x))
    ledge+=split*(buttress+pillar+2.1*np.sin(x*.41+y*.27))
    rake=y-56-.61*x-2.5*np.sin(x*.26)
    ledge-=ease((3.0-abs(rake))/2.5)*ease((28-abs(x-15))/8)*(8+np.sin(x*.54)*2.8)
    ledge-=ease((2.6-abs(rake-13))/2.35)*ease((18-abs(x-12))/7)*10
    ledge+=ease((l-103)/37)*(48+19*np.sin(.095*y+.13*x)+8.3*fluke)
    ledge+=ease((x-30)/5)*(x-30)*.16
    # Let the apron open into the original route to M09, rejoining over
    # 380 metres. Include a return across the same new relief.
    dist=np.hypot(x-30,y)
    corridor=ease((62-abs(y*.4+(x-30)*.916))/52)*ease((x-18)/11)*ease((y+371)/349)
    ridge=1176+np.maximum(0,dist-3)*.188+np.sin(y*.11)*.37
    block+=(ridge-block)*corridor
    left=ease((-y-12)/80)*ease((x-26)/10)*corridor
    apron*=1-left
    block+=(ledge-block)*apron
    # Detached transverse blue slabs under the lip, not in the central
    # approach or the mixed chimney. Collapse stays part of the terrain.
    for xx,yy,ax,ay,ht in [(-9,24,6,11,12),(-11,34,8,6,15),(-16,26,5,8,8),
                            (-10,-32,6,10,11),(-6,-22,5,11,7),(-8,-75,7,15,18),
                            (-23,85,8,19,14),(-27,106,11,21,19)]:
        dx=x-xx;dy=y-yy
        radius=np.maximum(np.abs(dx-.29*dy)/ax, np.abs(.32*dx+dy)/ay)
        depth=1.-radius+.08*np.sin(dy*1.39+.99*dx)
        block+=sat(depth*2.11)*(ht+.56*dy-.35*dx)
    
    # Keep one steep face continuous in every slice across the lateral
    # join. All three entries approach on the dry side of this step.
    crack=(1-ease((l-133)/40))*ease((l-103)/25)
    block+=crack*14*(sat((x-21.)/2.)-ease((x-8.)/58))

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
        h[j:j+256]+=flank*(10-22*vein-5*fork+6*np.sin(.013*chute))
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
    gate(h)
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
    # Repeated forks into thinner ribs and sharp buttresses on the silhouette.
    # Leave the direct step lanes and camp platforms where they were measured.
    for j in range(0,ny+1,128):
        y=np.arange(j,min(ny+1,j+128),dtype='f')[:,None]+y0
        x=np.arange(nx+1,dtype='f')[None,:]+x0
        a=h[j:j+128]
        d=ease((best[j:j+128]-.049)*7)*ease((a-115)/341)
        q=.019*y-.011*x+.031*a+.8*np.sin(.021*x+.008*y)
        warp=np.sin(.067*x-.052*y+.25*np.sin(.099*y))
        crack=abs(np.sin(q+.19*warp))
        fork=abs(np.cos(q*1.92-.059*x+.138*warp))
        faces=np.minimum(crack,fork*.91)+.26*abs(np.sin(q*4+.317*warp))
        shear=15*np.tanh(np.cos(q*1.67+.17*warp)*3.1)+8*np.sin(.09*y-.04*x)
        # Broad shoulder ridges converge on the two western teeth. Retain
        # large, quiet snow faces between the rock ribs. Do not let a high
        # frequency layer turn the full mountain wall into a picket fence.
        crease=abs(np.sin(.0042*y+.007*x+np.sin(.002*x-.0038*y)))
        ledge=(.4-faces)*8+shear*.29+.71*warp+1.22*np.cos(q*5.4)
        a+=d*ledge*(.36+.64*crease)
        front=ease((2810-x)/390)*ease((x-370)/810)*ease((-y+61)/440)
        def peak(cx,cy,z,sx,sy,rake):
            ax=x-cx
            ay=y-cy+rake*ax
            r1=abs(ax)*sx
            r2=abs(ay)*sy
            r=np.maximum(r1,r2)+np.minimum(r1,r2)*.42
            return z-r
        west=peak(2131,-810,2160,1.21,1.52,.31)
        west=np.maximum(west,peak(1990,-858,1965,1.12,1.72,.14))
        west=np.maximum(west,peak(2094,-726,2083,1.41,1.58,.43))
        west=np.maximum(west,peak(1540,-1196,1349,1.22,1.63,-.7))
        west=np.maximum(west,peak(1470,-1102,1320,1.44,1.72,-.41))
        w=y+815+.39*(x-2140)
        g=w/(1+abs(x-2190)*.0024)
        bed=g+.051*(x-2110)+8*np.sin(.012*w+.0036*x)+4.5*np.sin(.038*w-.0027*x)
        f1=abs(np.sin(.039*bed+.17*np.sin(.013*x)))
        f2=abs(np.sin(.088*bed+.113*np.sin(.031*x-.036*w)))
        rib=1-ease(.87*f1+.31*f2)
        west+=ease(abs(x-2131)/180)*(88*rib-55*f1-12*f2+15*np.sin(.031*x+.017*y))
        west+=np.clip(ledge,-8,10)+4*np.sin(.16*y+.09*x)
        a+=front*d*np.maximum(west-a,0)
        # Diverging moraines run along a glacial trough beneath the west wall.
        bed=y+33+.155*x+86*np.sin(.0042*x-.4)
        ice=ease((325-abs(bed))/221)*ease((x-16)/570)*ease((2500-x)/590)*d
        moraine=abs(abs(bed+6*np.sin(.052*x))-104)
        river=19+(x*.243)+.33*abs(bed)+11*ease(1-moraine/18)+8*np.sin(x*.024+y*.04)
        a+=ice*(np.minimum(a,river)-a)
        # Outside the lake, small twin divides break up the foreground. 
        ridge=ease((x-69)/60)*ease((1270-x)/220)*ease((y+375)/410)*ease((1550-y)/540)
        split=abs(np.sin(.043*x+.026*y+.54*np.sin(.028*y)))
        berg=abs(np.sin(.079*y-.037*x+1.73*np.sin(.0074*x)))
        a+=ridge*d*(6.2*np.tanh((.69-berg)*4.8)+5.7*(.43-split)+.12*ledge)
        # A tilted open bowl. Large smooth crossings, shoulder, talus islands.
        lx=x-4040;ly=y-1490
        u=.868*lx+.497*ly
        v=-.497*lx+.868*ly
        width=np.hypot(lx/187,ly/164)
        flank=ease((1-width)/.52)
        grade=2180+u*.229-v*.29+.59*np.sin(u*.066+v*.034)+.45*np.sin(v*.13)
        block=np.maximum(0,12-abs(v+61+.32*u)-.42*abs(u-27))
        grade+=block*1.73+np.maximum(0,8-abs(v-97)-.49*abs(u+33))*2.4
        a+=flank*ease((best[j:j+128]+.003)*29)*(grade-a)
    # Hand laid ice families and resistant rock bands. The terrain is
    # cut here, before quantization, so these are climbable solids with
    # matching tops, shadows, flanks and contact points at every distance.
    def outcrops(n,low,high,seed,sculpt):
        cx,cy,cz=points[rows[n]['Name']]
        dx,dy,_=points[rows[n+1]['Name']]
        bearing=math.atan2(dy-cy,dx-cx)
        cc=math.cos(bearing);ss=math.sin(bearing)
        r=high+45; X=int(cx-x0);Y=int(cy-y0)
        w=np.s_[Y-r:Y+r+1,X-r:X+r+1]
        a=h[w]
        y,x=np.ogrid[-r:r+1,-r:r+1]
        x=x.astype('f');y=y.astype('f')
        u=x*cc+y*ss;v=y*cc-x*ss
        rng=np.random.default_rng(seed)
        keep=ease((best[w]+.013)*50)*ease((np.hypot(x,y)-low)/10)
        if n==3:keep*=ease((np.hypot(x-16,y+5)-13)/7)
        if n==4:keep*=ease((np.hypot(x-12,y+20)-21)/7)
        if n==2:keep*=ease((np.hypot(x,y)-28)/7)
        ridge=np.zeros_like(a)
        for count in range(sculpt):
            stone=n in (6,9,13,18,21,23)
            side=(-1 if count%2==0 else 1)
            edge=rng.uniform(-.51,.89)*high
            offset=side*(rng.uniform(.23,.78)*high)
            if n==11:
                # The Organ. An arc of separated blue pipes and one
                # broken rear rank, with a walkable bowl in the centre.
                angle=rng.uniform(-1.39,1.79)
                rad=rng.uniform(31,52)
                edge=np.cos(angle)*rad+12
                offset=np.sin(angle)*rad+7
            b=rng.uniform(-.3,.32)
            k=u-edge+b*(v-offset)
            j=v-offset-b*.51*(u-edge)
            radius=rng.uniform(4,12) if not stone else rng.uniform(6,18)
            length=rng.uniform(7,22)
            height=rng.uniform(.137,.48)*high
            if n==11:radius*=.81; length*=.55; height*=1.33
            if n in (2,3,4,7,19):height*=.66
            seam=.38*np.sin(.82*k+.52*j)+.38*np.sin(1.17*j-.4*k)
            if stone:
                dome=np.maximum(.59*np.abs(k+1.18*j)/length,
                    np.maximum(np.abs(.87*j-.36*k)/radius,np.abs(k)/length))
                crest=sat((1-dome)*1.52)**.84
                crack=(.7-.7*np.cos(j*.84+.175*k))*sat(1.1-dome)*.37
            else:
                dome=np.maximum(np.abs(j+.21*k)/radius,np.abs(k-.16*j)/length)
                crest=sat((1-dome+.048*seam)*2.79)
                crack=sat(.85-abs(j-.195*k))*sat(1.11-dome)*.62
            pitch=-.29*k+.35*j*side-.143*np.abs(j)+seam
            ridge=np.maximum(ridge,crest*(height+pitch)*(1-crack))
        a+=ridge*keep
        # Dry interleaved gullies and open dark slots. Interrupt each
        # trough before it runs into a route junction.
        for sign in (-1,1):
            axis=sign*high*.48
            groove=v-axis+.14*u+2.4*np.sin(.146*u+.12*v)
            trench=ease((high*.53-np.abs(u))/17)*sat((4.7-np.abs(groove))/3)
            a-=keep*trench*(7+6.9*np.sin(.039*u)**2)*sat(1-ridge/11)
    for spec in [(2,23,102,14,17),(3,17,118,726,58),(4,29,101,222,36),
                 (6,16,129,92,33),(7,18,134,451,44),(9,18,96,721,18),
                 (11,13,91,221,44),(13,14,83,414,11),(17,16,93,152,25),
                 (18,17,75,241,16),(19,20,88,116,25),(21,19,85,828,17),
                 (23,12,71,814,13)]:
        outcrops(*spec)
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
