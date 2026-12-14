"""Create a shelled glacier vault in Blender and export collision/render topology.
Local +Y follows the former drainage channel. One unit is one metre."""
import bpy, bmesh, math, random, struct
from pathlib import Path
from math import pi,sin,cos,copysign
from mathutils import Vector, noise
root=Path(__file__).resolve().parents[1]
bpy.ops.wm.read_factory_settings(use_empty=True)
rng=random.Random(51186)
def material(name,tint):
    m=bpy.data.materials.new(name)
    m.diffuse_color=(*tint,1)
    return m
ice=material('Tiefeneis',(.037,.28,.46))
snow=material('Firnkrone',(.76,.86,.92))
glaze=material('Schmelzeis',(.19,.64,.79))
def stone(name,vs,fs,mat):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(vs,[],fs)
    mesh.validate()
    bm=bmesh.new()
    bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm,faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    mesh.update()
    mesh.materials.append(mat)
    if mat==ice:
        mesh.materials.append(snow)
        for f in mesh.polygons:
            if f.normal.z>.46: f.material_index=1
    obj=bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(obj)
    return obj
def power(v,s):
    return copysign(abs(v)**s,v)
def n(x,y,z):
    return noise.noise(Vector((x,y,z)),noise_basis='PERLIN_ORIGINAL')
# The continuous load-bearing saddle is cut into bays by longitudinal breaks.
v=[]; faces=[]
cols,rows=94,62
for i in range(cols+1):
    t=i/cols
    th=pi*t
    u=cos(th)
    w=sin(th)
    # tilt the arch crown downhill, widen the western buttress
    X=13.8*u+1.28*w-1.38*w*w
    Z=17.5*w-6.3+1.9*u+.73*sin(th*4.4)
    for j in range(rows):
        a=j*2*pi/rows
        ca,sa=power(cos(a),.64),power(sin(a),.64)
        b=5.2+1.9*u*u+.91*sin(3.1*th)+1.2*sin(th*6)
        r=(5.37+2.89*u*u+1.36*sin(th*5.3))*(1+.14*ca)
        if ca>0:r+=1.27*w+.63*cos(th*11)*w
        if ca<0:r*=.80
        y=sa*b+1.89*sin(th*2.4)+.43*cos(10*th)
        q=th+sa*.042
        sep=min(abs(q-s) for s in (.58,.885,1.27,1.39,1.97,2.1,2.62))
        r-=1.1*max(0,1-sep/.055)**2
        x=X+u*ca*r+.37*y*w
        z=Z+w*ca*r+.17*y
        gr=n(.27*x,.34*y,.26*z)+.46*n(.96*x,.74*y,.631*z)
        fiss=.64*sin(th*22+.19*y)+.23*sin(th*43+.73*y)
        x+=.62*ca*u*gr+.21*gr
        z+=w*(.54*gr+.31*fiss)+.38*gr
        y+=sa*(.77*gr+fiss)
        v.append((x,y,z))
        if i:
            a0=(i-1)*rows+j;a1=(i-1)*rows+(j+1)%rows
            faces.append((a0,a1,a1+rows,a0+rows))
faces += [tuple(range(rows)),tuple(range(cols*rows,(cols+1)*rows))]
body=stone('01 • Gletschertor',v,faces,ice)
# Icicle clusters grow only from a real hit on the lower surface.
v=[]; faces=[]
for batch in range(41):
    px=rng.uniform(-10,10)
    py=rng.choice([-3.0,-2.35,.35,3.45,5.2])+rng.uniform(-.86,.86)
    length=rng.uniform(.73,2.8)
    for k in range(rng.randint(3,10)):
        x=px+rng.uniform(-.93,.93)
        y=py+rng.uniform(-.39,.39)
        hit,p,normal,idx=body.ray_cast((x,y,-.4),(0,0,1))
        if not hit or normal.z>-.27 or p.z<3.8:continue
        h=min(length*rng.uniform(.26,1.13),p.z-3.09)
        r=rng.uniform(.053,.128)*(.32+h*.63)
        start=len(v)
        for level,width in ((-.16,1.33),(.12,1),(.58,.54),(.97,.071)):
            for side in range(6):
                a=side*pi/3+.08*level
                v.append((x+r*width*cos(a)+.055*h*level,y+r*width*sin(a),p.z-h*level))
        for j in range(3):
            for i in range(6):
                a=start+6*j+i;b=start+6*j+(i+1)%6
                faces.append((a,b,b+6,a+6))
        faces.extend([tuple(range(start,start+6)),tuple(range(start+18,start+24))])
icicles=stone('02 • Eisvorhang',v,faces,glaze)
# A toe of fallen, tilted tabular ice breaks the hard transition to the ground.
v=[];faces=[]
for k in range(157):
    side=rng.choice([-1,1]);x=side*rng.uniform(10.4,20.6)
    y=rng.choice([-1,1])*rng.uniform(4.9,10.8)
    h=rng.uniform(.4,1.4)**3
    r=rng.uniform(.45,.93)*h
    start=len(v)
    for j in range(3):
        for i in range(7):
            a=i*2*pi/7
            width=(1.35,1,.66)[j]*rng.uniform(.82,1.19)
            v.append((x+width*r*cos(a)+.24*j*r,y+width*r*.68*sin(a),(-1.8,.46,1)[j]*h+rng.uniform(-.14,.14)*h+.19*cos(a)*h))
    for j in (0,1):
        for i in range(7):
            a=start+7*j+i;b=start+7*j+(i+1)%7
            faces.append((a,b,b+7,a+7))
    faces.extend([tuple(range(start,start+7)),tuple(range(start+14,start+21))])
chips=stone('03 • Bruchschutt',v,faces,ice)
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Art'/'Eistor.blend'))
with (root/'Assets'/'Resources'/'Eistor.bytes').open('wb') as f:
    f.write(b'TOR1')
    for obj in (body,icicles,chips):
        m=obj.data
        m.calc_loop_triangles()
        f.write(struct.pack('<ii',len(m.vertices),len(m.loop_triangles)))
        for pt in m.vertices:
            x,y,z=pt.co
            frost=max(0,min(1,pt.normal.z*1.05+(z-9)*.03))
            depth=max(0,min(1,z*.057+.19))
            if obj==icicles:frost=.03;depth=.51
            if obj==chips:depth=.49+.32*pt.normal.z
            f.write(struct.pack('<fffBBBB',x,z,y,int(frost*255),rng.randint(194,251),int(depth*255),int(183+66*depth)))
        for t in m.loop_triangles:
            a,b,c=t.vertices
            f.write(struct.pack('<iii',a,c,b))
        print('EISTOR',obj.name,len(m.vertices),len(m.loop_triangles),flush=True)
