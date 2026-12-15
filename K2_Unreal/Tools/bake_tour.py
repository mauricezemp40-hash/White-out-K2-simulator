"""Bake the original rig and the two independent game surfaces. Input: extracted design data, local Unity capture."""
from pathlib import Path
import numpy as np, csv,json,sys,struct,collections,math
from read_k2 import *
input_dir=Path(sys.argv[1])
out=ROOT/'SourceData/Tour'
out.mkdir(exist_ok=True)
def floats(f,values):
    f.write(np.array(values,dtype='<f4').tobytes())
def vec(a):return np.asarray(a)[...,[2,0,1]]
def rows(name):return list(csv.DictReader((input_dir/(name+'.csv')).read_text(encoding='utf-8-sig').splitlines()))
motion=list(csv.DictReader((CAP/'Motion.csv').read_text(encoding='utf-8-sig').splitlines()))
parts=[s['part'] for s in motion[:18]]
rig={i:(a,t) for i,_,_,_,a,t in meshes('Rig')}
with (out/'Alpinist.bytes').open('wb') as f:
    for key in parts:
        a,t=rig[key]
        f.write(struct.pack('<II',len(a),t.size))
        floats(f,np.column_stack([vec(a['p'])*100,vec(a['n']),a['c']/255]))
        f.write(t.astype('<i4').tobytes())
    for anim in ['Idle','Walk','Run','Air','Climb']:
        for row in (r for r in motion if r['clip']==anim):
            floats(f,[float(row[s])*100 for s in 'zxy']+[float(row['q'+s]) for s in 'zxyw'])
segments=json.loads((input_dir/'K2_Strecke.json').read_text(encoding='utf8'))
catalog={'routes':list(segments.values()),'events':rows('Ereignisse'),'gear':rows('Ausrustung')}
for e in catalog['routes']:
    e.pop('action',None);e.pop('scene',None)

def blend(v):
    v=np.clip(v,0,1)
    return v*v*(3-2*v)
def scarp(x,a,w):return blend((x-a)/w)
def rock(x,y,a,b,r,s,h):
    # Tilted fractured blocks with asymmetric shoulders rather than smooth cones.
    u=(x-a)/r;v=(y-b)/s
    plane=np.maximum(abs(u+.27*v),abs(v-.22*u))
    d=.46*plane+.54*np.sqrt(u*u+v*v)
    notch=.029*np.sin(.89*x+.36*y)+.018*np.cos(1.18*y-.29*x)+.059*np.sin(.27*x-.47*y)
    return h*(1-blend((d+notch-.38)/.68))*(.91+.25*u-.13*v+.017*np.sin(.61*x+.91*y))
def value_field(x,y,step,seed):
    # Deterministic lattice. The same lattice points serve both sides of a streamed tile.
    rng=np.random.default_rng(seed)
    ux=(x+196)/step;uy=(y+540)/step
    ix=ux.astype(np.int32);iy=uy.astype(np.int32)
    grid=rng.uniform(-1,1,(int(1080/step)+8,int(9450/step)+8))
    tx=blend(ux-ix);ty=blend(uy-iy)
    return (grid[iy,ix]*(1-tx)+grid[iy,ix+1]*tx)*(1-ty)+(grid[iy+1,ix]*(1-tx)+grid[iy+1,ix+1]*tx)*ty
def fracture(x,y):
    # Offset pressure ridges, ragged parallel clefts and cross joints in metres.
    u=x+.33*y+2.1*np.sin(.19*y+.071*x)+.55*np.sin(.73*x-.4*y)+.16*np.cos(1.45*y)
    v=y-.22*x+1.81*np.sin(.117*x)+.58*np.sin(.65*y)
    edge=abs(np.sin(u*.153+.81*np.sin(v*.057)))
    cross=abs(np.sin(v*.227+.4*np.cos(u*.18)))
    cap=blend((edge-.098)/.23)*blend((cross-.036)/.18)
    roll=.54+.46*np.cos(.15*u-.09*v)
    return (cap*(3.1+3.3*roll+.7*np.sin(v*.31)+.34*np.sin(.52*u+.65*v))-3.4
        -8*blend((.18-edge)/.15)*(.51+.49*roll)-2*blend((.12-cross)/.1))
def train(x,y):
    # Two different shelves. Keep the walk-in, both landings and the tent flat.
    left=np.interp(x,[-64,0,34,69,89,90,94,105,108,112,137,150,160,210],[-7,0,3,7,11,11,11.2,15,15,16,21,23,23,27])
    left=left+5*scarp(x+.10*(y+27),90,1.55)+6*scarp(x-.07*(y+22),108,1.7)
    right=np.interp(x,[-64,0,34,69,80,99,107,111,122,137,150,160,210],[-7,0,3,7,12,17,17.5,18.4,25,29,31,31,35])
    right=right+3*scarp(x+.12*(y-34),107,1.1)
    z=left+(right-left)*blend((y+12)/25)
    # The central buttress blocks the straight line, the south flank falls away.
    for spec in [(35,0,7,5,6),(94,3,23,20,15),(111,8,17,18,17),(122,-6,8,11,11),(96,52,28,11,16),(97,-52,25,17,21),(129,32,8,6,7),(60,-25,9,7,7),(73,41,8,4,4)]:
        z+=rock(x,y,*spec)
    z-=12*blend((x-83)/8)*blend((107-x)/7)*blend((y-19)/5)*blend((34-y)/4)
    sheet=blend((x-28)/18)*blend((159-x)/20)*blend((abs(y)-42)/9)
    z+=sheet*(fracture(x,y)*1.24+3.7)
    z-=13*blend((abs(y)-53)/17)
    z+=.07*np.sin(.55*x+.19*y)*np.sin(.66*y)+.022*np.cos(1.7*x+y)
    return z
# Leave the first platform and ladder in place. Make the glacier apron long
# enough to separate altitude gain from the view straight out of the tent.
def stretch(x):return x+1536*np.clip((x-440.)/935.,0,1)
for seg in segments.values():
    for p in seg['pts']:p[0]=round(100*stretch(p[0]/100.))
# The measured outer dome at (28,-15) intersects the draft approach.
# Keep the common route inside the open lane between the two rows of tents.
for p,side in zip(segments['E1-Z1']['pts'],[0,-186,-315,-521,-790,-960,-1070,-1100,-1380]):
    p[1]=side
segments['E1-Z2']['pts'][0][1]=-1380
def track(letter):
    result=[]
    for k,s in segments.items():
        if k[3] not in ('Z',letter,'G'): continue
        for i,point in enumerate(s['pts'][:-1]):
            result.append([v/100 for v in point]+[s['width'],s['stage']])
    return np.array(result+[[8800.33,0,1038.3,4,5]])
A,B=track('A'),track('B')
camps=[(0,0)]+[(s['pts'][-1][0]/100,s['pts'][-1][2]/100) for k,s in segments.items() if k.endswith('G6')]
# Restore each camp to its designed relative height. Distribute extra rise to
# gentle samples so we do not multiply the angle of existing cliff faces.
stations=np.arange(0,8801.01,.25)
zshift=np.zeros_like(stations)
target=np.array([0,950,1550,2150,2650,3461],float)
def slope(t):
    h=np.interp(stations,t[:,0],t[:,2])
    return np.gradient(h,.25)
steep=np.maximum(slope(A),slope(B))
for j in range(1,len(camps)):
    x1,h1=camps[j-1];x2,h2=camps[j]
    r=blend((stations-x1-12)/16)*blend((x2-stations-12)/16)
    if j==1:r*=blend((stations-466)/125)
    rise=r*np.clip(.88-steep,.035,1)
    rise=np.convolve(rise,np.ones(9)/9,'same')
    zshift+=(target[j]-h2-target[j-1]+h1)*np.cumsum(rise)/rise.sum()
def lift(x):return np.interp(x,stations,zshift)
for e in catalog['routes']:
    # Keep raw section geometry for the bake, publish transformed centimetre coordinates.
    e['world']=[[px,py,round(pz+100*float(lift(px/100)))] for px,py,pz in e['pts']]
(out/'Atlas.json').write_text(json.dumps(catalog,ensure_ascii=False),encoding='utf8')
def longmap(x,y):
    def line(t):
        return [np.interp(x,t[:,0],t[:,j]) for j in [1,2,3]]
    a,za,wa=line(A);b,zb,wb=line(B)
    mix=blend((y-a)/np.maximum(b-a,.1))
    z=za+(zb-za)*mix
    da=abs(y-a);db=abs(y-b)
    d=np.minimum(da-wa*.48,db-wb*.48)
    for k,g in segments.items():
        if k.endswith('-X'):
            s=np.array(g['pts'])/100
            dist=abs(x-s[0,0])+np.maximum(0,np.maximum(s[0,1]-y,y-s[-1,1]))
            z+=(np.interp(y,s[:,1],s[:,2])-z)*(1-blend(dist/11))
            d=np.minimum(d,dist-2)
    z+=lift(x)
    z-=np.maximum(0,x-8808)*1.33+blend(-x/65)*36
    # Coherent buttresses in the rock bands. The glacier is a basin, the
    # chimney is enclosed, the shoulder opens and the summit tapers off.
    ridge=blend((b-a-18)/55)*blend((y-a)/21)*blend((b-y)/21)
    axis=np.interp(x,[0,440,2911,9600],[0,440,1375,8064])
    ice=1-blend((axis-930)/410)+blend((axis-4020)/470)*blend((5310-axis)/440)
    buttress=blend((axis-970)/460)*blend((4220-axis)/470)
    broad=value_field(x,y,73,763)
    local=value_field(x,y,31,142)
    talus=value_field(x,y,8,347)
    scale=blend((d-.4)/(15+6*local+4*broad))
    u=x*.017+y*.028+1.3*np.sin(.013*x)+broad*1.37+.39*local
    v=.03*x-.021*y+.82*np.sin(.029*y)+broad
    bands=np.abs(np.sin(u)+.33*np.cos(2.5*v)+.042*np.sin(8.4*u-.21*v))
    shelf=np.clip(1.1-bands,-.34,.86)
    rough=(np.sin(y*.63+x*.45)+.71*np.sin(x*1.63-y*.42)+1.22*np.cos(x*.48-y*.79))
    outer=np.maximum(d-26,0)
    side=np.tanh(y/22)
    exposure=blend((axis-5360)/740)
    z+=scale*((15+21*shelf)*ridge+(8*shelf-5)*(1-ridge))*blend((x-31)/80)
    z+=outer*(buttress*(.81*side+.31)+ice*.09-exposure*.73-.22)
    z+=scale*blend((x-31)/80)*(.112*outer+8)*(shelf+.54*np.sin(x*.012+y*.023))*(1.-.62*ice)
    z+=blend((d-.55)/7)*rough*(.12+buttress*.24)
    # A shoulder of broken slabs, slanting across the fall line rather than a picket fence.
    joint=x*.043+y*.076+.44*np.cos(.14*y+.038*x)+.18*np.sin(.25*x-.19*y)
    plate=np.clip((joint-np.floor(joint))-.04,0,.86)
    z+=scale*buttress*(plate-.5)*3.4
    z-=blend((x-28)/55)*blend((208-x)/55)*np.maximum(0,za-4)*.63
    z+=.064*np.sin(y*.7+x*.41)+.029*np.cos(y*1.4+x*.8)
    # E1 pressure zones, E4 icefall, E5 hanging serac above the traverse.
    broken=ice*blend((x-25)/55)+.96*blend((axis-5650)/170)*blend((6610-axis)/140)
    offset=1.6+3.4*(1+broad)+1.12*local+.8*np.cos(.189*y)
    broken*=blend((x-55)/96)
    intensity=.16+.94*blend((broad+.44)/.52)*blend((local+.67)/.61)
    shattered=fracture(x+local*6+talus*.55,y+broad*16-local*2.8)
    z+=broken*blend((d-offset)/5.6)*(shattered*intensity+1.7+local*3.6+talus*.88)
    z+=blend((d-.45)/11)*(.7*talus+1.7*local+3.4*broad)*blend((x-32)/65)
    # Use the adjoining real flanks across the border of the high-detail strip.
    dem=np.fromfile(ROOT/'SourceData/Data/K2.bytes',dtype='<f4',offset=24).reshape(298,334)
    row=np.clip(109-(x-8800.33)/(1.7*30.82127),0,296.999)
    col=np.clip(177+y/25.08655,0,332.999)
    i=row.astype(int);j=col.astype(int);r=row-i;c=col-j
    geo=(dem[i,j]*(1-c)+dem[i,j+1]*c)*(1-r)+(dem[i+1,j]*(1-c)+dem[i+1,j+1]*c)*r-5150
    face=blend((abs(y)-220)/290)
    z+=(geo-z+13*broad+3*local)*face
    z+=blend((axis-5820)/120)*blend((6480-axis)/150)*blend((y-b-6)/26)*(59+17*shelf)
    for key,g in segments.items():
        if g['kind'] not in ('Steileis','Felsklettern','Leiter'):continue
        p=np.array(g['pts'])/100
        cx,cy,cz=p[4]
        if cx<x.min()-25 or cx>x.max()+25:continue
        if g['kind']=='Leiter':
            z-=12*blend((5-abs(x-cx))/.95)*blend((15-abs(y-cy))/3)
        else:
            r=x-cx+.095*(y-cy)
            z+=(scarp(r,-.85,1.7)-scarp(r,-13,26))*blend((17-abs(y-cy))/7)*(6 if g['kind']=='Steileis' else 4.5)
    # Give the final ridge a narrow, clean skyline with a steep concave apron below it.
    crest=blend((axis-6850)/365)
    crest=crest*(1-face)
    z=(1-crest)*z+crest*(za+lift(x)-np.maximum(0,x-8808)*1.33-np.maximum(0,abs(y)-6)*.93+.12*rough+blend((abs(y)-9)/30)*(broad*6+local*2))
    for cx,cz in camps:
        z+=(cz+lift(cx)-z)*(1-blend((np.hypot(x-cx,y)-7)/8))
    return z
for title,nx,ny,x0,y0,step,func in [('Courtyard',576,416,-64,-104,.5,train),('Spur',9216,1024,-128,-512,1,longmap)]:
    with (out/(title+'.bytes')).open('wb') as f:
        f.write(struct.pack('<iifff',nx,ny,x0*100,y0*100,step*100))
        for start in range(0,ny+1,64):
            x=np.arange(nx+1,dtype=float)[None,:]*step+x0
            y=np.arange(start,min(ny+1,start+64),dtype=float)[:,None]*step+y0
            z=func(x,y)
            # Match the actual foundations of the imported tent cluster in both modes.
            if y.min() < 30 and y.max() > -30:
                area=x[0]<54
                X=x[:,area]
                ground=z[:,area]
                base=np.zeros_like(ground)
                weight=np.zeros_like(ground)
                for ax,ay,az in [(0,0,0),(3,-6,-.40),(10,-8,-.66),(14,-3,-.18),(-3,8,.20),(-5,-7,-.57),(9,10,1.48),(16,-17,-2.85),(22,-17,-3.35),(28,-15,-3.66),(16,11,1.24),(22,12,1.63),(28,17,1.12)]:
                    w=1/(3+(X-ax)**2+(y-ay)**2)**1.7
                    base+=w*az
                    weight+=w
                fade=blend((X+15)/8)*blend((54-X)/23)*blend((29-abs(y))/9)
                z[:,area]=ground+(base/weight-ground)*fade
            assert np.isfinite(z).all()
            f.write(np.round(z*100).astype('<i4').tobytes())
print(parts,camps,len(segments),len(catalog['gear']),len(catalog['events']))
