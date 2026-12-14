"""Blender FBX round-trip validation. No scene is saved."""
import bpy,json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
d=root/'SourceData/FBX'
items=json.loads((d/'World.json').read_text())
for who in ['Hero','Nina']:
    items.append({'name':'SM_'+who,'size':[84.61,90.07,183.32],'triangles':73074})
checked=[]
scene=bpy.context.scene
scene.unit_settings.system='METRIC'
scene.unit_settings.scale_length=.01
def clean():
    for a in list(scene.objects):
        bpy.data.objects.remove(a,do_unlink=True)
    for mesh in list(bpy.data.meshes):
        if mesh.users==0:bpy.data.meshes.remove(mesh)
clean()
for ent in items:
    name=ent['name']
    result=bpy.ops.import_scene.fbx(filepath=str(d/(name+'.fbx')),use_anim=False,colors_type='SRGB')
    assert result=={'FINISHED'}
    obj,=list(scene.objects)
    assert obj.type=='MESH' and len(obj.data.color_attributes) and len(obj.data.uv_layers),name
    assert len(obj.data.polygons)==ent['triangles'],(name,len(obj.data.polygons),ent['triangles'])
    sz=list(obj.dimensions)
    assert all(abs(a-b)<max(.1,.00001*b) for a,b in zip(sz,ent['size'])),(name,sz,ent['size'])
    checked.append({'name':name,'size':sz,'triangles':len(obj.data.polygons)})
    clean()
(root/'Tests/BlenderImport.json').write_text(json.dumps(checked,indent=2))
print("FBX_VERIFIED",len(items))
