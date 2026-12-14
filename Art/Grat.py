"""Parametric expedition clothes and camp, in metres. Run with Blender 5.2 -b.
Runtime coordinates X right, Y up, Z forward. Parts are stored relative to
anatomical joints, with a separate editable Blender scene in Z-up space.
"""
import bpy, struct, math, random
from math import pi, sin, cos, sqrt, exp
from mathutils import Vector, Euler, Matrix
from pathlib import Path
here=Path(__file__).resolve().parent
out=here.parent/'Assets'/'Resources'
random.seed(41)
bpy.ops.wm.read_factory_settings(use_empty=True)
parts={}
mats={}
gold='D99A27'; amber='BD731E'; carbon='202B33'; pitch='101B25'; grey='455361'
web='222D32'; steel='939FA6'; brass='E5AE47'; red='BA4125'; ivory='E9EBDB'; pack='334C50'
def part(name,org):
    global V,F,C
    V,F,C=[],[],[]
    parts[name]=(org,V,F,C)
def rgb(c):
    return tuple(bytes.fromhex(c))
def vertex(v,c,fac=1):
    V.append(tuple(v))
    C.append(tuple(int(max(0,min(255,a*fac))) for a in rgb(c))+(255 if c in (gold,amber) else 180 if c in (steel,brass) else 138 if c=='A95624' else 111 if c=='B44521' else 93 if c=='F7E5CD' else 30,))
def stitch(i,n):
    for a in range(n):
        b=(a+1)%n
        F.extend(((i+a,i+n+a,i+b),(i+b,i+n+a,i+n+b)))
def sp(v,n):
    return math.copysign(pow(abs(v),n),v)
def loft(rows,c,at=(0,0,0),power=.88,n=24,rot=(0,0,0),cloth=0,panel=None,drape=0):
    # rows: height, half-width, half-depth, z shift, shade, x shift
    m=Euler(rot,'XYZ').to_matrix() if isinstance(rot,tuple) else rot
    off=Vector(at)
    for j,row in enumerate(rows):
        y,rx,rz=row[:3]
        dz=row[3] if len(row)>3 else 0
        lum=row[4] if len(row)>4 else 1
        dx=row[5] if len(row)>5 else 0
        idx=len(V)
        for k in range(n):
            a=2*pi*k/n
            b=sin(a*4+1.56*y)+.67*sin(7*a+6*y)+.58*sin(11*a+53*y)
            s=1+cloth*b
            # Long ripstop panels with bias folds converging behind the knee.
            # Work in the segment's rest space so the weave stays fixed during IK.
            warp=sin(2*a+y*6)+.42*cos(3*a-y*13)+.33*sin(5*a+5*y)
            near_joint=exp(-((y+(.355 if drape==2 else .087))/.107)**2)
            fold=sin(65*y+3.73*sin(a+.53)+1.4*warp)+.47*sin(111*y+4*a)
            if drape:
                s+=.018*warp+fold*(.012+.028*near_joint)-.013*max(0,cos(2*a))**18
            px=rx*sp(cos(a),power)*s+dx
            pz=rz*sp(sin(a),power)*s+dz
            py=y+cloth*(.29*sin(a*2+y*4)+.09*sin(a*6))
            if drape:py+=.011*warp
            elif cloth:py+=.008*cos(a+y*6)+.004*sin(3*a-y*8)
            cc=panel(a,y) if panel else c
            shade=(1+cloth*.55*b)
            if drape:shade*=1-.085*max(0,-fold)-.19*max(0,cos(2*a))**18
            vertex(off+m@Vector((px,py,pz)),cc,lum*shade)
        if j:stitch(idx-n,n)
def shell(shape,c,drape,panel):
    rows=[]
    for a,b in zip(shape,shape[1:]):
        n=max(3,math.ceil((b[0]-a[0])*91))
        for j in range(n):
            rows.append(tuple(x+(y-x)*j/n for x,y in zip(a,b)))
    loft(rows+[shape[-1]],c,power=.87,n=32,cloth=.012,panel=panel,drape=drape)
def padded(shape,c,at=(0,0,0),power=.85,n=28,panel=None):
    rings=[]
    for j in range(len(shape)-1):
        a,b=shape[j],shape[j+1]
        for t in [0,.09,.29,.59,.84,.96]:
            y,x,z,o=[a[k]+(b[k]-a[k])*t for k in range(4)]
            f=.963+.064*sin(pi*t)**.42
            rings.append((y,x*f,z*f,o,.75+.25*sin(pi*t)**.44))
    rings.append(shape[-1])
    loft(rings,c,at,power,n,cloth=.019,panel=panel)
def peb(p,r,c,power=.95,n=16,rot=(0,0,0)):
    rows=[]
    for i in range(13):
        a=pi*(i/12-.5)
        rows.append((r[1]*sp(sin(a),power),r[0]*cos(a)**power,r[2]*cos(a)**power))
    loft(rows,c,p,power,n,rot)
def rod(a,b,r,c,r2=None,n=9):
    a,b=Vector(a),Vector(b)
    d=b-a
    if d.length<.00001:return
    r2=r if r2 is None else r2
    loft([(0,0,0),(0,r,r),(d.length,r2,r2),(d.length,0,0)],c,a,1,n,Vector((0,1,0)).rotation_difference(d).to_matrix())
def rope(points,r,c,n=8):
    for a,b in zip(points,points[1:]):rod(a,b,r,c,n=n)
def band(p,r,c,rot=(0,0,0)):
    x,y,z=r
    loft([(-y,0,0),(-y,x*.9,z*.93),(-y*.78,x,z),(y*.77,x,z),(y,x*.9,z*.93),(y,0,0)],c,p,.36,12,rot)
def loop(x,y,z,w,h,r,c,sl=0):
    rope([(x+w*cos(i*pi/10)+sl*h*sin(i*pi/10),y+h*sin(i*pi/10),z) for i in range(21)],r,c)

# Pelvis and harness
part('Belt',(0,.934,0))
peb((0,.002,-.009),(.205,.149,.151),carbon,.79,24)
band((0,.043,0),(.219,.043,.168),web)
band((0,.043,.169),(.061,.032,.012),steel)
band((0,.043,.184),(.032,.02,.008),pitch)
for s in (-1,1):
    loop(.207*s,-.022,-.065,.059,.056,.007,grey,s*.24)
    for j in range(3):
        loop(s*(.216+.017*j),-.051-.019*j,-.058-j*.031,.022,.057,.0055,[steel,brass,steel][j],s*.17)
    rod((s*.228,.04,.1),(s*.23,-.112,.041),.012,web)
    rod((s*.206,.04,-.115),(s*.214,-.105,-.062),.011,web)
    rope([(s*.113,.072,-.17),(s*.14,.028,-.17),(s*.16,.018,-.175),(s*.17,.05,-.17)],.007,steel)
    band((s*.173,.03,-.143),(.026,.016,.013),grey)
    rod((s*.237,-.054,-.133),(s*.229,-.101,-.124),.008,red)
part('Chest',(0,.964,0))
padded([(-.027,.173,.117,0),(.018,.208,.151,0),(.117,.212,.157,.002),
    (.224,.225,.166,.004),(.341,.246,.178,.008),(.459,.247,.162,.002),
    (.523,.194,.133,0),(.555,.087,.096,0)],gold,power=.76,n=40,
    panel=lambda a,y:carbon if abs(sin(a))<.27 and .07<y<.4 else gold)
rope([(0,.012,.151),(0,.16,.165),(0,.34,.197),(0,.471,.167),(0,.555,.124)],.009,carbon)
band((.014,.419,.183),(.009,.033,.004),brass)
padded([(.462,.159,.144,.009),(.526,.197,.172,.006),(.602,.176,.156,-.028),(.637,.11,.102,-.04)],amber)
for s in [-1,1]:
    rope([(s*.138,.11,.123),(s*.141,.244,.154),(s*.147,.35,.167),(s*.167,.487,.14),(s*.164,.529,.038),(s*.169,.484,-.139)],.027,web,10)
    band((s*.149,.344,.184),(.029,.034,.011),steel)
    band((s*.149,.342,.193),(.019,.022,.008),carbon)
    band((s*.163,.44,.177),(.022,.031,.006),ivory if s<0 else grey)
    rod((s*.146,.286,.178),(0,.286,.203),.012,web)
    rope([(s*.068,.083,.16),(s*.096,.127,.166),(s*.128,.189,.166)],.005,carbon)
    rod((s*.066,.074,.154),(s*.078,.054,.155),.005,steel)
    rod((s*.118,.459,.178),(s*.126,.503,.131),.012,grey)
    for i in range(4):rod((s*.164,.311+i*.014,.198),(s*.17,.312+i*.014,.192),.002,ivory)
band((.012,.286,.205),(.026,.017,.015),pitch)
part('Hood',(0,1.622,.02))
peb((0,.045,-.034),(.164,.185,.165),gold,.93,32)
peb((0,.048,.056),(.142,.155,.127),carbon,.9,28)
peb((0,.099,.012),(.159,.145,.17),grey,.91,30)
peb((0,.061,.014),(.166,.037,.179),pitch,.68,28)
peb((0,.051,.143),(.148,.069,.064),pitch,.66,28)
peb((0,.055,.156),(.139,.054,.062),'A95624',.61,30)
peb((-.013,.071,.202),(.112,.016,.016),'F1AC52',.66,24)
peb((0,-.028,.137),(.102,.087,.075),carbon,.79,24)
peb((0,-.001,.201),(.031,.035,.024),grey)
band((0,.153,.174),(.059,.033,.022),pitch)
band((0,.153,.197),(.035,.019,.006),'F7E5CD')
rope([(.134,.061,-.135),(.095,.089,-.181),(0,.093,-.204),(-.095,.089,-.181),(-.134,.061,-.135)],.008,carbon)
for i in (-1,0,1):
    rod((i*.063,.173,-.139),(i*.051,.206,-.093),.008,pitch)
    rod((i*.018,.142,.206),(i*.018,.163,.206),.004,steel)
for s in [-1,1]:
    rod((s*.113,.103,.14),(s*.097,-.072,.13),.006,amber)
    band((s*.142,.037,.102),(.018,.018,.033),brass)
part('Pack',(0,1.01,-.153))
padded([(0,.081,.064,-.129),(.053,.177,.115,-.129),(.212,.193,.141,-.134),
    (.391,.178,.139,-.127),(.552,.164,.128,-.121),(.612,.128,.11,-.118)],pack,power=.61,n=32)
peb((.009,.569,-.147),(.199,.085,.158),pack,.51,28,(.053,0,-.088))
rope([(-.162,.534,-.26),(-.105,.531,-.302),(.006,.529,-.312),(.127,.512,-.299),(.177,.496,-.243)],.008,carbon)
rope([(-.152,.623,-.229),(-.062,.648,-.196),(.052,.644,-.198),(.132,.62,-.216)],.009,pitch)
rope([(-.08,.604,-.302),(-.035,.627,-.297),(-.018,.61,-.307),(-.004,.616,-.307),(.021,.588,-.31)],.004,ivory)
rope([(-.025,.59,-.309),(.008,.612,-.305),(.046,.582,-.312)],.004,ivory)
band((-.14,.506,-.292),(.011,.029,.007),brass,(.05,-.1,.22))
peb((0,.285,-.257),(.143,.192,.049),'42585D',.53,26)
band((0,.302,-.304),(.035,.014,.004),ivory)
band((0,.313,-.308),(.035,.003,.004),red)
for i in range(5):
    band((0,.114+i*.031,-.302),(.032,.006,.006),carbon)
for s in [-1,1]:
    rope([(s*.121,.053,-.231),(s*.126,.155,-.297),(s*.117,.388,-.302),(s*.11,.542,-.306),(s*.108,.631,-.196)],.014,web,8)
    for h in [.144,.412]:
        rod((s*.159,h,-.264),(s*.198,h,-.026),.015,pitch)
    band((s*.116,.406,-.311),(.021,.031,.009),grey)
    band((s*.116,.404,-.32),(.011,.017,.005),pitch)
    band((s*.129,.18,-.308),(.012,.034,.005),red)
rod((.177,.119,-.181),(.177,.402,-.181),.056,'6E8285',n=18)
rod((.177,.401,-.181),(.177,.438,-.181),.049,pitch,n=16)
rod((.177,.438,-.181),(.177,.465,-.181),.023,steel,n=14)
rod((.177,.178,-.181),(.177,.221,-.181),.059,web,n=16)
for i in range(7):
    loop(-.093+i*.007,.354,-.321-.002*i,.045,.121,.006,'B44521',.12)
rod((-.143,.439,-.341),(-.013,.439,-.341),.014,web)
rod((-.189,.06,-.207),(.19,.06,-.207),.079,grey,n=20)
for s in (-1,1):
    rod((s*.134-.015,.06,-.207),(s*.134+.015,.06,-.207),.082,pitch,n=16)

for s,suffix in [(-1,'L'),(1,'R')]:
    part('Upper'+suffix,(s*.254,1.415,0))
    padded([(-.37,.076,.069,0),(-.333,.093,.099,0),(-.232,.105,.115,0),
        (-.128,.113,.121,0),(-.017,.121,.129,0),(.064,.092,.101,0),(.098,.034,.046,0),(.1,0,0,0)],
        gold,panel=lambda a,y:carbon if (cos(a)*s<-.55 or y<-.261 and sin(a)<-.18) else gold)
    band((s*.111,-.115,.007),(.009,.032,.055),ivory)
    band((s*.122,-.112,.007),(.004,.016,.035),red if s<0 else grey)
    rope([(s*.073,.025,.093),(s*.114,-.045,.064),(s*.12,-.111,.005),(s*.109,-.15,-.067),(s*.078,-.212,-.075)],.004,amber)
    band((s*.107,-.238,.011),(.007,.011,.047),carbon)
    part('Fore'+suffix,(s*.254,1.08,0))
    padded([(-.295,.067,.07,.003),(-.236,.084,.083,.002),(-.14,.094,.101,-.002),
        (-.056,.095,.1,-.004),(.009,.087,.09,0),(.038,.068,.068,0)],gold,
        panel=lambda a,y:carbon if (y<-.23 or y>-.09 and sin(a)<-.3) else gold)
    band((0,-.245,0),(.088,.016,.087),pitch)
    part('Glove'+suffix,(s*.254,.748,0))
    peb((0,.049,0),(.07,.067,.081),carbon,.7)
    peb((0,-.015,.014),(.06,.08,.079),pitch,.72)
    peb((s*.038,.002,.015),(.03,.063,.069),grey,.73)
    peb((-s*.052,.00,.044),(.028,.056,.034),carbon,.84,14,(.77,0,0))
    for i in range(3):
        peb((-.019*s,-.056,.054-i*.037),(.039,.035,.019),'303D45',.73,12)
    part('Thigh'+suffix,(s*.113,.938,0))
    shell([(-.453,.067,.074,0),(-.405,.092,.10,0),(-.355,.097,.106,-.009),(-.24,.112,.131,-.012),
        (-.105,.116,.145,-.011),(-.035,.111,.146,-.009),(.067,.085,.099,-.012)],'374652',drape=2,
        panel=lambda a,y:carbon if y<-.29 and sin(a)>.15 or y>-.103 else '374652')
    loft([(-.134,.119,.149,-.006),(-.126,.122,.154,-.006),(-.087,.124,.156,-.006),(-.083,.12,.151,-.006)],web,n=28)
    band((s*.113,-.16,-.017),(.015,.067,.07),grey)
    band((s*.125,-.133,-.017),(.009,.014,.073),pitch)
    rope([(s*.082,-.114,-.14),(s*.086,-.168,-.125),(s*.089,-.236,-.106),(s*.072,-.309,-.088)],.005,pitch)
    rod((s*.119,-.18,-.073),(s*.131,-.212,-.061),.006,red)
    part('Calf'+suffix,(s*.113,.529,0))
    shell([(-.403,.072,.08,.007),(-.341,.081,.097,0),(-.225,.093,.111,-.011),
        (-.12,.097,.112,-.009),(-.067,.09,.106,.004),(.034,.094,.105,.008),(.065,.075,.071,.011)],carbon,drape=1,
        panel=lambda a,y:'364653' if -.31<y<-.05 and sin(a)<.1 else carbon)
    peb((0,-.004,.062),(.094,.108,.069),carbon,.77)
    loft([(-.4,.084,.093),(-.33,.093,.112),(-.21,.108,.127,-.009),(-.189,.104,.124,-.01)],'A66F24',cloth=.012,
        panel=lambda a,y:carbon if abs(cos(a))<.44 or y<-.34 else 'AC7421')
    band((0,-.21,-.005),(.113,.014,.13),web)
    band((s*.112,-.208,-.01),(.011,.018,.023),steel)
    rope([(s*.07,-.201,-.11),(s*.058,-.255,-.113),(s*.046,-.323,-.104)],.004,pitch)
    rod((s*.059,-.248,-.112),(s*.056,-.274,-.111),.005,brass)
    part('Boot'+suffix,(s*.113,.118,0))
    loft([(-.091,.087,.157,.052),(-.066,.093,.17,.052),(-.032,.094,.159,.046),
          (.017,.087,.139,.031),(.066,.082,.099,.003),(.108,.079,.094,-.005)],pitch,power=.59)
    band((0,-.081,.05),(.097,.022,.173),carbon)
    band((0,-.059,.05),(.096,.01,.174),brass)
    band((0,-.104,.05),(.094,.004,.168),steel)
    band((0,-.014,-.104),(.074,.027,.018),grey)
    for j in range(3):
        a=j*.019
        for o in (-1,1):
            rod((o*.047,.062-a,.107+a),(-o*.048,.041-a,.128+a),.005,brass)
            band((o*.053,.058-a,.11+a),(.009,.007,.009),steel)
    for j in range(6):band((0,-.113,-.082+.046*j),(.078,.006,.013),pitch)
    for j in range(5):
        for o in [-1,1]:
            rod((o*.078,-.104,-.086+j*.068),(o*.082,-.122,-.09+j*.071),.01,steel,.003,5)
    for o in [-1,1]:
        rod((o*.05,-.092,.204),(o*.052,-.111,.253),.014,steel,.002,5)
    part('Axe'+suffix,(s*.254,.748,.045))
    rod((0,-.112,0),(0,.099,0),.02,carbon)
    rod((0,-.117,0),(0,-.134,.003),.029,brass)
    rod((0,.089,0),(0,.286,.028),.018,red)
    rod((0,.28,.026),(0,.375,.065),.017,brass)
    rod((0,.383,-.033),(0,.382,.117),.022,steel,.016)
    rod((0,.382,.114),(0,.346,.19),.017,steel,.002)
    for i in range(4):
        rod((0,.368-i*.006,.119+i*.013),(0,.351-i*.003,.125+i*.012),.005,carbon,.002,4)
    rod((0,.383,-.041),(0,.383,-.019),.03,grey)

# Solid-colour vertex groups are shared with the runtime material.
def export(name,parts):
    with (out/(name+'.bytes')).open('wb') as f:
        f.write(struct.pack('<ii',2,len(parts)))
        for key,(pivot,v,faces,colors) in parts.items():
            f.write(struct.pack('<B',len(key))+key.encode('ascii'))
            f.write(struct.pack('<3fii',*pivot,len(v),len(faces)))
            for p,c in zip(v,colors):
                f.write(struct.pack('<3f4B',*p,*c))
            for face in faces:f.write(struct.pack('<3i',*face))
            mesh=bpy.data.meshes.new(key)
            mesh.from_pydata([(x,z,y) for x,y,z in v],[],[tuple(reversed(t)) for t in faces])
            mesh.update()
            obj=bpy.data.objects.new(key,mesh)
            bpy.context.collection.objects.link(obj)
            obj.location=(pivot[0],pivot[2],pivot[1])
            for poly in mesh.polygons:poly.use_smooth=True
            ca=mesh.color_attributes.new(name='Albedo',type='BYTE_COLOR',domain='POINT')
            for i,col in enumerate(colors):ca.data[i].color_srgb=tuple(x/255 for x in col[:3])+(1,)
            if not mats:
                m=bpy.data.materials.new('Gewebe')
                m.use_nodes=True
                node=m.node_tree.nodes.new('ShaderNodeVertexColor')
                node.layer_name='Albedo'
                m.node_tree.links.new(node.outputs['Color'],m.node_tree.nodes['Principled BSDF'].inputs['Base Color'])
                mats['fabric']=m
            obj.data.materials.append(mats['fabric'])
    print('GRAT_EXPORT',name,len(parts),sum(len(p[2]) for p in parts.values()))
export('GratRig',parts)
bpy.ops.mesh.primitive_cube_add(size=1,location=(1.08,0,1))
bpy.context.object.name='Prüfmaß 2 m (nur Blender)'
bpy.context.object.dimensions=(.08,.08,2)
bpy.context.view_layer.update()
print('GRAT_HEIGHT',max(v[1]+origin[1] for origin,verts,_,_ in parts.values() for v in verts))
bpy.ops.wm.save_as_mainfile(filepath=str(here/'Grat.blend'))
