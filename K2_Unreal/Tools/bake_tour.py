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
(out/'Atlas.json').write_text(json.dumps(catalog,ensure_ascii=False),encoding='utf8')
def blend(v):
    v=np.clip(v,0,1)
    return v*v*(3-2*v)
def scarp(x,a,w):return blend((x-a)/w)
def rock(x,y,a,b,r,s,h):
    d=np.sqrt(((x-a)/r)**2+((y-b)/s)**2)
    j=.019*np.sin(.86*x+.48*y)+.013*np.cos(1.2*y)+.058*np.sin(.32*x-.41*y)
    facet=.17*(x-a)/r-.21*(y-b)/s+.038*np.sin(.67*x+.37*y)+.012*np.sin(1.7*y)
    return h*(1-blend((d+j-.11)/.89))*(.95+facet)
def train(x,y):
    # Two different shelves. Keep the walk-in, both landings and the tent flat.
    left=np.interp(x,[-64,0,34,69,89,90,94,105,108,112,137,150,160,210],[-7,0,3,7,11,11,11.2,15,15,16,21,23,23,27])
    left=left+5*scarp(x+.10*(y+27),90,1.55)+6*scarp(x-.07*(y+22),108,1.7)
    right=np.interp(x,[-64,0,34,69,80,99,107,111,122,137,150,160,210],[-7,0,3,7,12,17,17.5,18.4,25,29,31,31,35])
    right=right+3*scarp(x+.12*(y-34),107,1.1)
    z=left+(right-left)*blend((y+12)/25)
    # The central buttress blocks the straight line, the south flank falls away.
    for spec in [(35,0,7,5,6),(94,3,23,20,15),(111,8,17,18,17),(122,-6,8,11,11),(96,52,28,11,16),(97,-52,25,17,21),(129,32,8,6,7),(60,-25,9,7,7),(77,35,9,5,7)]:
        z+=rock(x,y,*spec)
    z-=12*blend((x-83)/8)*blend((107-x)/7)*blend((y-19)/5)*blend((34-y)/4)
    z-=13*blend((abs(y)-53)/17)
    z+=.07*np.sin(.55*x+.19*y)*np.sin(.66*y)+.022*np.cos(1.7*x+y)
    return z
def track(letter):
    result=[]
    for k,s in segments.items():
        if k[3] not in ('Z',letter,'G'): continue
        for i,point in enumerate(s['pts'][:-1]):
            result.append([v/100 for v in point]+[s['width'],s['stage']])
    return np.array(result+[[7264.33,0,1038.3,4,5]])
A,B=track('A'),track('B')
camps=[(0,0)]+[(s['pts'][-1][0]/100,s['pts'][-1][2]/100) for k,s in segments.items() if k.endswith('G6')]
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
    z+=blend((x-7264)/60)*(-90)-blend(-x/65)*36
    ridge=blend((b-a-18)/55)*blend((y-a)/21)*blend((b-y)/21)
    noise=np.sin(x*.044+y*.08)+.52*np.cos(x*.176-y*.21)+.32*np.sin(x*.317+y*.158)
    z+=blend((d-1)/30)*((21+noise*11)*ridge-(1-ridge)*(11+noise*6))
    z-=np.clip(d-32,0,None)*(.43+.29*blend((x-1360)/4200))
    z+=blend((d-.3)/7)*(np.sin(y*.83+x*.291)*.7+.5*noise+.4*np.sin(x*1.7))
    z+=.09*np.sin(y*.7+x*.41)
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
    for cx,cz in camps:
        z+=(cz-z)*(1-blend((np.hypot(x-cx,y)-7)/8))
    return z
for title,nx,ny,x0,y0,step,func in [('Courtyard',576,416,-64,-104,.5,train),('Spur',7680,1024,-128,-512,1,longmap)]:
    with (out/(title+'.bytes')).open('wb') as f:
        f.write(struct.pack('<iifff',nx,ny,x0*100,y0*100,step*100))
        for start in range(0,ny+1,64):
            x=np.arange(nx+1,dtype=float)[None,:]*step+x0
            y=np.arange(start,min(ny+1,start+64),dtype=float)[:,None]*step+y0
            z=func(x,y)
            # Match the actual foundations of the imported tent cluster in both modes.
            if y.min() < 30 and y.max() > -30:
                area=x[0]<42
                X=x[:,area]
                ground=z[:,area]
                base=np.zeros_like(ground)
                weight=np.zeros_like(ground)
                for ax,ay,az in [(0,0,0),(3,-6,-.40),(10,-8,-.66),(14,-3,-.18),(-3,8,.20),(-5,-7,-.57),(9,10,1.48),(16,-17,-2.85),(22,-17,-3.35),(28,-15,-3.66),(16,11,1.24),(22,12,1.63),(28,17,1.12)]:
                    w=1/(3+(X-ax)**2+(y-ay)**2)**1.7
                    base+=w*az
                    weight+=w
                fade=blend((X+15)/8)*blend((42-X)/11)*blend((29-abs(y))/9)
                z[:,area]=ground+(base/weight-ground)*fade
            assert np.isfinite(z).all()
            f.write(np.round(z*100).astype('<i4').tobytes())
print(parts,camps,len(segments),len(catalog['gear']),len(catalog['events']))
