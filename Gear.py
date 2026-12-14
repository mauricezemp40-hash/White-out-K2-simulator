# Convert the two existing source models to FBX, preserving colour groups.
import bpy, pathlib, sys
root=pathlib.Path(__file__).parent
for src,dst in [('expedition-pack','Pack'),('ice-tool','Pick')]:
    bpy.ops.wm.open_mainfile(filepath=str(root.parent/'art'/'gear'/'source'/(src+'.blend')),use_scripts=False)
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.convert(target='MESH')
    bpy.context.view_layer.objects.active=bpy.context.selected_objects[0]
    bpy.ops.object.join()
    bpy.context.scene.cursor.location=(0,0,0)
    bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
    bpy.ops.export_scene.fbx(filepath=str(root/'Assets'/'Resources'/(dst+'.fbx')),use_selection=True,object_types={'MESH'},bake_anim=False,axis_forward='-Z',axis_up='Y',bake_space_transform=True)
