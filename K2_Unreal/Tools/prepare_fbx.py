"""Blender 5.2 exporter. All Blender vertices in centimetres, UE X north Y east Z up."""
import sys, math, json, time
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
import bpy
from mathutils import Quaternion
from read_k2 import *
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.unit_settings.system='METRIC'
scene.unit_settings.scale_length=.01
scene.render.fps=30
D=ROOT/'SourceData'/'FBX'
D.mkdir(exist_ok=True,parents=True)
axes=np.array([[0,0,1],[-1,0,0],[0,1,0]],dtype=float)
def convert(p): return p[..., [2,0,1]]*[100,-100,100]
def ue(p):return np.round(convert(p)*[1,-1,1],3).tolist()
def mesh(name,p,n,c,t):
    # The axis change reflects the mesh. Restore its outward face winding as well as its normals.
    p=np.ascontiguousarray(p,dtype=np.float32);t=np.ascontiguousarray(t[:,[0,2,1]],dtype=np.int32)
    m=bpy.data.meshes.new(name)
    m.vertices.add(len(p));m.vertices.foreach_set('co',p.ravel())
    m.loops.add(t.size);m.loops.foreach_set('vertex_index',t.ravel())
    m.polygons.add(len(t));m.polygons.foreach_set('loop_start',np.arange(0,t.size,3,dtype=np.int32))
    m.polygons.foreach_set('use_smooth',np.ones(len(t),dtype=np.bool_))
    m.update(calc_edges=True)
    ca=m.color_attributes.new(name='Color',type='BYTE_COLOR',domain='POINT')
    m.color_attributes.active_color=ca
    ca.data.foreach_set('color_srgb',np.ascontiguousarray(c,dtype='f4').ravel())
    uv=m.uv_layers.new(name='Meters')
    # Project onto the largest face plane. Vertical cliffs and tent walls also get usable UVs.
    v=p[t]
    cross=np.cross(v[:,1]-v[:,0],v[:,2]-v[:,0])
    axes=np.abs(cross).argmax(axis=1)
    coords=np.empty((len(t),3,2),dtype='f4')
    for i in range(3):
        mask=axes==i
        coords[mask,:,0]=v[mask,:,(i+1)%3]*np.where(cross[mask,i,None]<0,-1,1)
        coords[mask,:,1]=v[mask,:,(i+2)%3]
    uv.data.foreach_set('uv',(coords/400).ravel())
    m.normals_split_custom_set_from_vertices(np.ascontiguousarray(n,dtype='f4'))
    obj=bpy.data.objects.new(name,m);bpy.context.collection.objects.link(obj)
    return obj
def fbx(name):
    status=bpy.ops.export_scene.fbx(filepath=str(D/(name+'.fbx')),object_types={'MESH'},apply_unit_scale=True,axis_up='Z',axis_forward='Y',use_mesh_modifiers=False,mesh_smooth_type='FACE',colors_type='SRGB',bake_anim=False,add_leaf_bones=False)
    assert status=={'FINISHED'}
    for o in list(scene.objects):
        m=o.data;bpy.data.objects.remove(o,do_unlink=True);bpy.data.meshes.remove(m)
def category(name,shader):
    if shader!='Summit/Scree':return 'Camp'
    for k,v in [('K2 •','Ground'),('Karakoram • Horizont','Skyline'),('Gipfelschneide','Crown'),('Eisabbruch','HangingIce'),('Eistor','Gate'),('Spaltenzone','Crevasse'),('Séracs','Serac'),('Bruch','IceEdge'),('Gneis','Gneiss')]:
        if name.startswith(k):return v
    return 'Moraine'
def palette(kind,a):
    c=a['c'].astype('f4')/255
    if kind=='Camp':
        c[:,3]=1;return c
    n=a['n'][:,1]; elev=a['p'][:,1]
    slate=np.array([.27,.26,.26]);snow=np.array([.855,.89,.94]);ice=np.array([.285,.57,.695])
    if kind in ('Ground','Skyline','Crown'):
        cover=np.clip((n-.47)*2.6+.38-c[:,0]*.72+(c[:,2]-.5)*.4,0,1)
        cover*=np.clip(.5+elev/460,.56,1)
        blue=c[:,1]*.65
    elif kind in ('Serac','IceEdge','Gate','HangingIce','Crevasse'):
        cover=np.clip(.1+.67*n+.22*c[:,0],0,1)
        blue=np.ones(len(n))
    else:
        cover=np.clip((n-.64)*2.4+np.clip(elev/2000,0,1)*.27-c[:,0]*.52,0,1)
        blue=c[:,1] if kind=='Moraine' else np.zeros(len(n))
    col=slate+(ice-slate)*blue[:,None]
    col+=(snow-col)*cover[:,None]
    c[:,:3]=np.clip(col*(.62+.39*c[:,3,None]),.04,.97);c[:,3]=1
    return c
groups=collections.defaultdict(list)
for name,shader,coll,pivot,a,t in meshes():
    kind=category(name,shader)
    center=(a['p'].max(axis=0)+a['p'].min(axis=0))*.5
    idx=0
    if kind=='Ground':
        idx=round((center[0]-ORIGIN[0])/2000)+6*round((center[2]-ORIGIN[2])/2000)+15
    if kind=='Camp':
        idx=np.argmin([np.linalg.norm(center-[float(s[k]) for k in ['standX','standY','standZ']]) for s in SITES[:6]])
    key=(kind,int(idx))
    groups[key].append((a,t,name,coll))
info=[]
def write_part(kind,idx,seq,entries):
    coords=np.concatenate([a['p'] for a,_,_,_ in entries])
    N=np.concatenate([a['n'] for a,_,_,_ in entries])[:,[2,0,1]]*[1,-1,1]
    C=np.concatenate([palette(kind,a) for a,_,_,_ in entries])
    ix=[];off=0
    for a,t,_,_ in entries:ix.append(t+off);off+=len(a)
    tr=np.concatenate(ix)
    center=np.round((coords.min(0)+coords.max(0))*.5,1).astype(float)
    pos=convert(coords-center);objname=f'SM_{kind}_{idx:02}_{seq:02}'
    obj=mesh(objname,pos,N,C,tr)
    fbx(objname)
    info.append(dict(name=objname,kind=kind,group=idx,location=ue(center-ORIGIN),size=np.round(np.ptp(pos,axis=0),3).tolist(),triangles=len(tr),vertices=len(coords),collision=kind in ('Ground','Crown','Gate','Crevasse','Gneiss','Serac','HangingIce','Moraine'),sources=len(entries)))
    if kind=='Skyline':info[-1]['surface_size']=np.ptp(pos[np.unique(tr)],axis=0).tolist()
    print('READY',objname,len(tr),flush=True)
for (kind,idx),entries in sorted(groups.items()):
    n=seq=0;part=[]
    for entry in entries:
        if n and n+len(entry[1])>355000:
            write_part(kind,idx,seq,part);part=[];seq+=1;n=0
        n+=len(entry[1]);part.append(entry)
    if part:write_part(kind,idx,seq,part)
assert sum(k['triangles'] for k in info)==13152355
(D/'World.json').write_text(json.dumps(info,indent=1))
sites=[]
for row in SITES:
    sites.append(dict(id=int(row['id']),name=row['name'],anchor=ue(np.array([float(row[k]) for k in 'xyz'])-ORIGIN),location=ue(np.array([float(row[k]) for k in ['standX','standY','standZ']])-ORIGIN),altitude=round(float(row['standY'])+4900,2)))
(D/'Sites.json').write_text(json.dumps(sites,indent=1,ensure_ascii=False),encoding='utf8')
motion=list(csv.DictReader((CAP/'Motion.csv').read_text(encoding='utf-8-sig').splitlines()))
assert len(motion)==91*18*5
poses={r['part']:r for r in motion if r['clip']=='Idle' and r['frame']=='0'}
def transform(row):
    p=convert(np.array([float(row[k]) for k in 'xyz']))
    w,x,y,z=[float(row[k]) for k in ('qw','qx','qy','qz')]
    return p,Quaternion((w,-z,x,-y))
for variant in ('Hero','Nina'):
    verts=[];normal=[];colors=[];tri=[];offset=0
    for name,shader,coll,pivot,a,t in meshes('Rig'):
        p,q=transform(poses[name])
        mat=np.array(q.to_matrix())
        verts.append(convert(a['p'])@mat.T+p)
        normal.append((a['n']@axes.T)@mat.T)
        c=a['c'].astype('f4')/255
        if variant=='Nina':
            mask=c[:,3]>.88
            c[mask,:3]=c[mask,0,None]*np.array([.134,.467,.794])
        c[:,3]=1;colors.append(c);tri.append(t+offset);offset+=len(a)
    mesh('SM_'+variant,np.concatenate(verts),np.concatenate(normal),np.concatenate(colors),np.concatenate(tri))
    print('BODY',variant,np.ptp(np.concatenate(verts),axis=0),flush=True)
    fbx('SM_'+variant)
# Preserve part pivots and all sampled motions in an editable source scene.
for name,shader,coll,pivot,a,t in meshes('Rig'):
    c=a['c'].astype('f4')/255;c[:,3]=1
    obj=mesh(name,convert(a['p']),a['n']@axes.T,c,t)
    obj.rotation_mode='QUATERNION'
clips=['Idle','Walk','Run','Air','Climb']
for row in motion:
    obj=bpy.data.objects[row['part']];p,q=transform(row)
    f=1+int(row['frame'])+100*clips.index(row['clip'])
    if obj.rotation_quaternion.dot(q)<0:q.negate()
    obj.location=p;obj.rotation_quaternion=q
    obj.keyframe_insert('location',frame=f);obj.keyframe_insert('rotation_quaternion',frame=f)
for i,k in enumerate(clips):scene.timeline_markers.new(k,frame=1+i*100)
scene.frame_end=491;scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=str(D.parent/'SW_Poses.blend'))
print('BLENDER_K2_OK',len(info),flush=True)

