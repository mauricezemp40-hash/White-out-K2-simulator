"""Blender 5.2. Rebuild the original fieldstone library and the Unity runtime mesh stream."""
from pathlib import Path
import bpy, bmesh, math, random, struct
from mathutils import Vector, noise
from math import sin,cos,pi
base=Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
scene=bpy.context.scene
stone=bpy.data.materials.new('Schiefer · Spaltfläche')
stone.diffuse_color=(.22,.205,.19,1)
stone.roughness=.83
seed=random.Random(86112014)
f=seed.uniform
noise.seed_set(108)
def make(idx):
    # Clip the core along several joint sets. Individual oblique fractures
    # break the corners of the prism. Round only the exposed edges.
    mesh=bmesh.new()
    bmesh.ops.create_cube(mesh,size=2)
    slope=f(-.35,.35)
    for i in range(14):
        a=pi*2*i/8+f(-.14,.14)
        tilt=f(-.34,.34) if i<8 else f(.54,1.12)
        n=Vector((cos(a),sin(a),tilt)).normalized()
        cut=bmesh.ops.bisect_plane(mesh,geom=list(mesh.verts)+list(mesh.edges)+list(mesh.faces),dist=.00001,
             plane_no=n,plane_co=n*f(.68 if i<8 else .76,.99),clear_outer=True)
        loop=[e for e in cut['geom_cut'] if isinstance(e,bmesh.types.BMEdge) and e.is_valid and e.is_boundary]
        if loop:bmesh.ops.holes_fill(mesh,edges=loop,sides=0)
    bmesh.ops.recalc_face_normals(mesh,faces=list(mesh.faces))
    bmesh.ops.bevel(mesh,geom=list(mesh.edges),offset=f(.012,.054),segments=1,affect='EDGES',clamp_overlap=True)
    bmesh.ops.triangulate(mesh,faces=list(mesh.faces))
    bmesh.ops.subdivide_edges(mesh,edges=list(mesh.edges),cuts=2,use_grid_fill=True)
    bmesh.ops.triangulate(mesh,faces=list(mesh.faces))
    mesh.normal_update()
    offset=Vector((f(0,54),f(0,54),f(0,54)))
    def deform(v):
        x,y,z=v.co
        layer=z+slope*x-.23*y
        r=noise.noise(Vector((x*2,y*2,layer*4))+offset)
        chip=noise.noise(Vector((x*5,y*5,z*7))+offset)
        bed=abs(sin(layer*10+idx+.44*r))
        w=.135*r+.044*chip-.048*(1-bed)**6
        v.co+=v.normal*w
        v.co.x+=.17*z*slope+.038*math.floor(3*layer)
        v.co.z+=.14*x-.1*y+.041*r
    for v in mesh.verts:deform(v)
    bmesh.ops.remove_doubles(mesh,verts=list(mesh.verts),dist=.0001)
    # Seal any tiny bevel seams before LOD reduction. Verify closed edges after reduction.
    border=[edge for edge in mesh.edges if edge.is_boundary]
    if border:bmesh.ops.holes_fill(mesh,edges=border,sides=0)
    bmesh.ops.recalc_face_normals(mesh,faces=list(mesh.faces))
    bmesh.ops.triangulate(mesh,faces=list(mesh.faces))
    mesh.normal_update()
    if any(not edge.is_manifold for edge in mesh.edges):
        hull=bmesh.new()
        for v in mesh.verts:hull.verts.new(v.co)
        result=bmesh.ops.convex_hull(hull,input=list(hull.verts))
        bmesh.ops.delete(hull,geom=list(set(result['geom_unused']+result['geom_interior'])),context='VERTS')
        bmesh.ops.triangulate(hull,faces=list(hull.faces))
        bmesh.ops.recalc_face_normals(hull,faces=list(hull.faces))
        mesh.free()
        mesh=hull
    data=bpy.data.meshes.new('Kluftkörper %02d'%idx)
    mesh.to_mesh(data)
    mesh.free()
    data.validate();data.update()
    obj=bpy.data.objects.new(data.name,data)
    scene.collection.objects.link(obj)
    obj.data.materials.append(stone)
    obj.location=((idx%4)*3,(idx//4)*3,0)
    return data
count=12
assets=[make(i) for i in range(count)]
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Schiefer.blend'),compress=True)
target=base.parent/'Assets'/'Resources'/'FieldStones.bytes'
with target.with_suffix('.staging').open('wb') as stream:
    def put(fmt,*args):stream.write(struct.pack('<'+fmt,*args))
    put('4sI',b'SWR1',count)
    for geo in assets:
        # Distinct levels of detail for boulders and smaller pieces of talus.
        for version in range(2):
            obj=next(o for o in scene.objects if o.data==geo)
            dec=obj.modifiers.new(name='Talus',type='DECIMATE')
            dec.ratio=.57 if version==0 else .115
            graph=bpy.context.evaluated_depsgraph_get()
            evaluated=obj.evaluated_get(graph)
            reduced=evaluated.to_mesh()
            reduced.calc_loop_triangles()
            from collections import Counter
            edges=Counter(tuple(sorted(pair)) for tri in reduced.loop_triangles for pair in tri.edge_keys)
            assert edges and all(n==2 for n in edges.values()), (geo.name,version,len(edges))
            verts=[v.co.copy() for v in reduced.vertices]
            half=[(max(v[k] for v in verts)-min(v[k] for v in verts))*.5 for k in range(3)]
            mid=[max(v[k] for v in verts)-half[k] for k in range(3)]
            put('II',len(verts),len(reduced.loop_triangles)*3)
            for v in verts:
                u=[(v[k]-mid[k])/half[k] for k in range(3)]
                put('3f',u[0],u[2],-u[1])
            for tri in reduced.loop_triangles:put('III',*tri.vertices)
            print('SCHIEFER',geo.name,version,len(verts),len(reduced.loop_triangles))
            evaluated.to_mesh_clear()
            obj.modifiers.remove(dec)
target.with_suffix('.staging').replace(target)
print('SCHIEFER_EXPORT_OK',target.stat().st_size)
