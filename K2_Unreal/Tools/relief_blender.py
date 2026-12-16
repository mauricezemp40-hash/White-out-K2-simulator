"""Veyra / field equipment and ice architecture. Run from Blender 5.2 in background.
The authored file uses centimetres in a Z-up frame. Its source is portable.
A small static vertex stream lets the existing procedural rig use these same meshes.
"""
import bpy, bmesh, math, random, struct
from math import sin,cos,pi
from pathlib import Path
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
sc.unit_settings.system='METRIC'
sc.unit_settings.scale_length=.01
bpy.context.preferences.filepaths.save_version=0
out=Path(__file__).resolve().parents[1]/'SourceData'
surfaces=[
 ('Basalt rubber',(.012,.016,.021)),('Woven grip',(.041,.053,.064)),
 ('Marine anodised',(.018,.257,.287)),('Satin steel',(.331,.375,.403)),
 ('Forged carbon',(.070,.090,.104)),('Ground bevel',(.68,.75,.81)),
 ('Copper oxide',(.87,.192,.011)),('Keeper',(.96,.544,.019)),
 ('Clear ice',(.03,.91,.81)),('Fresh frost',(.02,.30,.96)),('Shale',(.94,.02,.82)),
 ('Joint',(.93,.04,.42)),('Fallen snow',(.07,.16,.79))]
mats=[]
for name,rgb in surfaces:
    mat=bpy.data.materials.new(name)
    mat.diffuse_color=(*rgb,1)
    mat.metallic=.78 if name in ['Satin steel','Ground bevel','Forged carbon'] else .09
    mat.roughness=.32 if mat.metallic>.6 else .66
    mats.append(mat)
parts=[]
def begin():
    global verts,faces,inks
    verts=[];faces=[];inks=[]
def poly(p,c):
    faces.append(p);inks.append(c)
def join(rings,n,c,end=True):
    start=len(verts)
    for i,row in enumerate(rings):
        assert len(row)==n
        verts.extend(row)
        if i:
            a=start+(i-1)*n
            for k in range(n):
                p=a+k;q=a+(k+1)%n
                poly([p,q,q+n,p+n],c(i,k) if callable(c) else c)
    if end:
        poly([start+i for i in reversed(range(n))],c(0,0) if callable(c) else c)
        poly([len(verts)-n+i for i in range(n)],c(len(rings),0) if callable(c) else c)
def tube(p,q,r,c,n=10,r2=None):
    p=Vector(p);q=Vector(q);a=(q-p).normalized()
    b=a.orthogonal().normalized();d=a.cross(b)
    join([[v+s*(cos(t*2*pi/n)*b+sin(t*2*pi/n)*d) for t in range(n)] for v,s in [(p,r),(q,r2 if r2 else r)]],n,c)
def side(points,width,c):
    join([[(x,y,z) for x,z in points] for y in [-width/2,width/2]],len(points),c)
def end(name,offset,bevel=0,smooth=True,layer=None):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(verts,[],faces)
    for m in mats:mesh.materials.append(m)
    for p,c in zip(mesh.polygons,inks):p.material_index=c
    mesh.update()
    bm=bmesh.new();bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm,faces=bm.faces[:])
    if bevel:
        edges=[e for e in bm.edges if e.is_manifold and e.calc_face_angle()>.63]
        bmesh.ops.bevel(bm,geom=edges,offset=bevel,segments=2,affect='EDGES',clamp_overlap=True)
    bm.to_mesh(mesh);bm.free()
    obj=bpy.data.objects.new(name,mesh)
    sc.collection.objects.link(obj);obj.location=offset
    mesh.update()
    for p in mesh.polygons:p.use_smooth=smooth
    parts.append(obj)
    return obj
def shaft(z):
    t=max(0,min(1,(z-6)/31))
    return -5.6*sin(t*pi*.94)**1.5+max(0,1-z/6)*min(0,-.041*z)
begin()
rings=[]
for z,r,s in [(-10.2,1.86,1.35),(-9,1.64,1.51),(-8,1.62,1.48),(-3,1.72,1.58),(4,1.69,1.6),(7,1.58,1.39),(8,1.73,1.51),(9,1.38,1.19),(11,1.4,1.08),(14,1.36,1.02),(17,1.36,1.01),(20,1.31,1.),(22,1.34,1.),(25,1.39,1.),(28,1.42,1.04),(31,1.49,1.1),(34,1.68,1.24),(36.7,1.98,1.36),(37.5,2,1.39)]:
    rings.append([(shaft(z)+r*cos(k*pi/7),s*sin(k*pi/7),z) for k in range(14)])
join(rings,14,lambda i,k:0 if i<7 else 4 if i<9 or i>16 else 2 if k not in [0,7] else 1)
for i in range(13):
    z=-8.9+i*1.22
    tube((shaft(z),0,z),(shaft(z+.4),0,z+.4),1.78,1 if i not in [1,11] else 2,14,1.72)
side([(-1.6,-7),(-2,-10.7),(-1.8,-12.2),(3,-10.8),(6.5,-8.1),(6.3,-6.1),(5,-7.1),(2.5,-8.5),(.5,-8.9)],3.45,0)
side([(-1.6,6),(-2.2,8.2),(-.3,10),(1.5,9),(5.1,10),(5.3,8.9),(3,7.4),(.7,6.4)],3.7,1)
side([(-2.9,32),(-4.8,35),(-3.5,38.2),(.8,39.42),(5.5,38.4),(5.6,36.9),(1.11,34.9),(-.43,32)],2.62,3)
side([(-4.1,34.44),(-6.1,34.7),(-6.1,38.6),(-4.1,38.4)],4,4)
tube((-6.15,0,36.7),(-6.93,0,36.7),2.18,3,12,2.33)
# Narrow forged pick with a stepped spine, ground edge and sawtooth underside.
def edge(x):
    return 37.25+.105*x-.0219*x*x
join([[(x,y,edge(x)+h) for y,h in [(-w,-s*.42),(-w,s*.38),(-.58*w,s*.6),(.58*w,s*.6),(w,s*.38),(w,-s*.42),(0,-s*.6)]] for x,w,s in [(2,.65,3.87),(4,.57,3.5),(7,.44,2.97),(10,.39,2.49),(13,.32,1.94),(15,.29,1.54),(17,.19,.90),(18,.053,.18)]],7,lambda i,k:5 if k in (4,5) or i>6 else 4)
for i in range(9):
    x=5.36+i*1.31
    z=edge(x)-1.42+.109*i
    side([(x-1.,z+.42),(x+.31,z-1.16+.058*i),(x+.35,z+.43)],.54,4)
for x,z in [(-2.03,36.1),(.66,37.54),(1.67,36.14),(-1.15,33.9)]:
    for s in [-1,1]:
        tube((x,1.2*s,z),(x,1.55*s,z),.642,4,12)
        tube((x,1.51*s,z),(x,1.69*s,z),.478,5,10)
        tube((x,1.68*s,z),(x,1.71*s,z),.23,0,6)
end('Rime-47',(0,0,0),.035)
# Two self-locking carabiners, carried on the belt.
begin()
def oval(t):return (3.16*cos(t)*(.96+.23*sin(t)),0,5.3*sin(t))
for k in range(24):
    a=k*2*pi/24;b=(k+1)*2*pi/24
    tube(oval(a),oval(b),.51,3 if k in [0,1,2,21,22,23] else 2,7)
tube(oval(-.47),oval(.42),.775,7,10)
for k in range(6):tube(oval(k*.105-.41),oval(k*.105-.37),.823,4,10)
end('Snap',(0,-19,0))
# Front-point dual rail assembly; the ankle is the origin.
begin()
for s in [-1,1]:
    side0=[(-9,-8),(-6,-9),(4,-9.6),(16,-9.3),(20,-8.95),(24,-8.97)]
    for i in range(5):
        x,z=side0[i];x2,z2=side0[i+1]
        tube((x,s*6.91,z),(x2,s*6.91,z2),.86,4,6)
    for x in [-8,-4,6,13,20]:
        start=len(verts)
        side([(x-1.52,-8.93),(x-.51,-12.33),(x+1.41,-13.92),(x+1.08,-8.93)],.491,3)
        for i in range(start,len(verts)):
            x1,y1,z1=verts[i]
            verts[i]=(x1,y1+s*6.91,z1)
    start=len(verts)
    side([(18,-8.53),(22,-10.2),(29.65,-10.33),(27.19,-8.9),(22,-8.12)],.74,5)
    for i in range(start,len(verts)):
        x1,y1,z1=verts[i]
        verts[i]=(x1,y1+s*5.81,z1)
    tube((-9,6.87*s,-8),(-10,6.8*s,4),.52,3)
    tube((-10,6.8*s,4),(8,8.73*s,4.8),.81,6)
    tube((8,8.73*s,4.8),(18,6.86*s,-9),.83,4)
    tube((19,7.2*s,-9),(22,7.18*s,-.9),.4,5)
for x in [-9,-4,12,18,22]:
    tube((x,-6.9,-9),(x,6.9,-9),1.02,6,6)
tube((22,-7.18,-.9),(22,7.18,-.9),.42,5,9)
end('Spur',(0,-41,0),.021,False)
# Hanging ice flutes and angular bedrock. X points out of the wall.
# Retain true silhouette changes even from the side and below.
for index in range(10):
    rng=random.Random(201+index)
    begin()
    ice=index<6
    cut=index%3
    for j in range((9 if ice else 3)-cut):
        s=(1. if not j else rng.uniform(.15,.41))
        ox=(0 if not j else rng.uniform(.21,.73));oy=0 if not j else rng.uniform(-.83,.86)
        n=rng.randint(6,10)
        phase=rng.random()
        radii=[rng.uniform(.74,1.24) for _ in range(n)]
        depth=(1 if not j else rng.uniform(.23,1.11))
        stretch=rng.uniform(.48,.89)
        slope=rng.uniform(.17,.39)
        rows=[(-.12,.05),(-.05,.16),(.11,.35),(.32,.49),(.53,.58),(.71,.64),(.88,.73),(.97,.61),(1,.32)] if ice else [(-.3,1.),(.2,1.1),(.82,1.),(.93,.79),(1.,.69)]
        rows2=[]
        for i,(t,rad) in enumerate(rows):
            row=[]
            for k in range(n):
                theta=phase+2*pi*k/n
                rho=radii[k]*rad*s*rng.uniform(.88,1.08)
                xx=ox+rho*cos(theta)*stretch
                yy=oy+rho*sin(theta)
                zz=t*depth+(1-depth)+rng.uniform(-.046,.046)*depth
                if ice:xx+=.21*(t-.5)+.024*sin(t*8+theta)
                else:
                    xx+=slope*(.57-t)
                    yy+=slope*(.55-t)
                    zz+=.28*yy+.11*xx
                row.append((xx,yy,zz))
            rows2.append(row)
        join(rows2,n,lambda i,k:(9 if i>=len(rows)-2 else 8) if ice else (12 if i>=len(rows)-1 and cut!=1 else 10 if k%5 else 11))
    end(('Flute' if ice else 'Gneiss')+str(index),(-17,10*index,0),0,ice)
# A single indexed triangle stream. Recalculate exported coordinates from
# Blender's final evaluated data, keeping the source editable by object.
with (out/'Tour'/'Relief.bytes').open('wb') as stream:
    stream.write(struct.pack('<4sI',b'VYR2',len(parts)))
    for obj in parts:
        mesh=obj.data
        mesh.calc_loop_triangles()
        index={};vs=[];indices=[]
        for tri in mesh.loop_triangles:
            pts=[mesh.vertices[i] for i in tri.vertices]
            if tri.area<.00000001:continue
            for v in pts:
                nor=v.normal if tri.use_smooth else tri.normal
                key=(v.index,tri.material_index,tuple(round(k,3) for k in nor))
                if key not in index:
                    index[key]=len(vs)
                    vs.append(struct.pack('<6fI',*v.co,*nor,tri.material_index))
                indices.append(index[key])
        assert len(indices)%3==0 and max(indices)<len(vs)<65000
        stream.write(struct.pack('<II',len(vs),len(indices)))
        stream.write(b''.join(vs));stream.write(struct.pack('<%dI'%len(indices),*indices))
        print('VYR2',obj.name,len(vs),len(indices)//3)
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Blender'/'Veyra-Eisfall.blend'),compress=True,relative_remap=True)

