"""Run from Unreal Editor 5.6. Creates an editable geometry review level. Never overwrites a saved user level."""
from pathlib import Path
import unreal as u
import json, traceback, time
root=Path(u.Paths.convert_relative_path_to_full(u.Paths.project_dir()))
source=root/'SourceData/FBX'
report=root/'Tests/UnrealImport.json'
data=json.loads((source/'World.json').read_text())
sites=json.loads((source/'Sites.json').read_text(encoding='utf8'))
asset=u.EditorAssetLibrary
ats=u.AssetToolsHelpers.get_asset_tools()
levels=u.get_editor_subsystem(u.LevelEditorSubsystem)
actors=u.get_editor_subsystem(u.EditorActorSubsystem)
M=u.MaterialEditingLibrary
out='/Game/Maps/K2_Transfer'
records=[]
def log(s):
    u.log('K2CHECK '+str(s))
def load_or_create_mat():
    path='/Game/K2/Materials/M_Transfer'
    if asset.does_asset_exist(path):return asset.load_asset(path)
    mat=ats.create_asset('M_Transfer','/Game/K2/Materials',u.Material,u.MaterialFactoryNew())
    mat.set_editor_property('two_sided',True)
    vc=M.create_material_expression(mat,u.MaterialExpressionVertexColor,-450,-100)
    assert M.connect_material_property(vc,'',u.MaterialProperty.MP_BASE_COLOR)
    rough=M.create_material_expression(mat,u.MaterialExpressionConstant,-200,170)
    rough.set_editor_property('r',.78)
    M.connect_material_property(rough,'',u.MaterialProperty.MP_ROUGHNESS)
    M.recompile_material(mat)
    assert asset.save_loaded_asset(mat,False)
    return mat
def loadmesh(item,mat):
    name=item['name']
    dst='/Game/K2/'+item['kind']
    path=dst+'/'+name
    saved=asset.does_asset_exist(path)
    if saved:
        obj=asset.load_asset(path)
    else:
        task=u.AssetImportTask()
        settings=u.FbxImportUI()
        for k,v in dict(automated_import_should_detect_type=False,mesh_type_to_import=u.FBXImportType.FBXIT_STATIC_MESH,
                    import_mesh=True,import_as_skeletal=False,import_materials=False,import_textures=False,import_animations=False).items():
            settings.set_editor_property(k,v)
        opts=settings.get_editor_property('static_mesh_import_data')
        for k,v in dict(combine_meshes=True,auto_generate_collision=False,generate_lightmap_u_vs=False,
                    convert_scene=False,convert_scene_unit=False,force_front_x_axis=False,build_nanite=False,
                    normal_import_method=u.FBXNormalImportMethod.FBXNIM_IMPORT_NORMALS,
                    vertex_color_import_option=u.VertexColorImportOption.REPLACE).items():
            opts.set_editor_property(k,v)
        for k,v in dict(filename=str(source/(name+'.fbx')),destination_name=name,destination_path=dst,
                         automated=True,save=False,replace_existing=False,options=settings,factory=u.FbxFactory()).items():
            task.set_editor_property(k,v)
        ats.import_asset_tasks([task])
        obj=next((a for a in task.get_objects() if isinstance(a,u.StaticMesh)),None)
    if obj is None: raise RuntimeError('No asset for '+path)
    box=obj.get_bounding_box()
    size=box.max-box.min
    dims=[size.x,size.y,size.z]
    if 'size' in item:
        for found,want in zip(dims,item.get('surface_size',item['size'])):
            if abs(found-want)>max(4,.008*want):raise ValueError(str((name,'units/axes',dims,item['size'])))
    if not saved:obj.set_material(0,mat)
    if item['collision'] and not saved:
        body=obj.get_editor_property('body_setup')
        if body is not None:
            body.set_editor_property('collision_trace_flag',u.CollisionTraceFlag.CTF_USE_COMPLEX_AS_SIMPLE)
    if not saved:assert asset.save_loaded_asset(obj,False),name
    records.append(dict(asset=obj.get_path_name(),size=dims))
    log(f'{len(records)} {name} size={dims}')
    return obj
def spawn(cls,pos,name,folder,rot=(0,0,0)):
    log('SPAWN '+name)
    a=actors.spawn_actor_from_class(cls,u.Vector(*pos),u.Rotator(roll=rot[0],pitch=rot[1],yaw=rot[2]))
    if not a:raise RuntimeError('spawn '+name)
    a.set_actor_label(name);a.set_folder_path(folder)
    return a
def main():
    if (root/'Content/Maps/K2_Transfer.umap').exists() and report.exists():
        raise RuntimeError('Review level already delivered. Use a new level name for another import.')
    mat=load_or_create_mat()
    models=[]
    for name,pos,yaw in [('Hero',[0,0,1],5),('Nina',[134,240,1],-120)]:
        models.append(dict(name='SM_'+name,kind='People',collision=False,location=pos,yaw=yaw,size=[84.61,90.07,183.32]))
    models+=data
    objects=[]
    for item in models:
        objects.append((item,loadmesh(item,mat)))
    assert len(objects)==67
    if (root/'Content/Maps/K2_Transfer.umap').exists():
        import hashlib
        if hashlib.sha256((root/'Content/Maps/K2_Transfer.umap').read_bytes()).hexdigest()!='8affc5373103e45174a649587f759ab4b7278ec5b9caf22d610f61dbc904c3bc':
            raise RuntimeError('Will not overwrite K2_Transfer')
        assert levels.load_level(out)
        assert not any(isinstance(a,u.StaticMeshActor) for a in actors.get_all_level_actors())
    elif not levels.new_level(out,False):raise RuntimeError('new_level')
    for item,obj in objects:
        a=spawn(u.StaticMeshActor,item['location'],item['name'],'K2/'+item['kind'],(0,0,item.get('yaw',0)))
        c=a.static_mesh_component
        c.set_static_mesh(obj)
        if not item['collision']:
            c.set_collision_profile_name('NoCollision')
            c.set_collision_enabled(u.CollisionEnabled.NO_COLLISION)
            a.set_actor_enable_collision(False)
    sun=spawn(u.DirectionalLight,(0,0,3600),'Morgensonne','Licht',(0,-32,-46))
    lamp=sun.get_component_by_class(u.DirectionalLightComponent)
    lamp.set_mobility(u.ComponentMobility.MOVABLE)
    lamp.set_intensity(7.0)
    lamp.set_editor_property('atmosphere_sun_light',True)
    spawn(u.SkyAtmosphere,(0,0,-1000),'Atmosphaere','Licht')
    sky=spawn(u.SkyLight,(0,0,1900),'Himmelslicht','Licht').get_component_by_class(u.SkyLightComponent)
    sky.set_mobility(u.ComponentMobility.MOVABLE)
    sky.set_intensity(2.25)
    fog=spawn(u.ExponentialHeightFog,(0,0,-17000),'Talnebel','Licht').get_component_by_class(u.ExponentialHeightFogComponent)
    fog.set_fog_density(.003)
    spawn(u.PlayerStart,(-510,0,179),'Start im Basislager','Tour',(0,0,5))
    for s in sites:
        a=spawn(u.TargetPoint,s['location'],str(s['id'])+' '+s['name']+' '+str(s['altitude'])+' m','Tour/Standorte')
        a.set_editor_property('tags',['SW_Site_'+str(s['id'])])
    actors.set_selected_level_actors([])
    editor=u.get_editor_subsystem(u.UnrealEditorSubsystem)
    editor.set_level_viewport_camera_info(u.Vector(-555,-58,183),u.Rotator(pitch=9,yaw=6,roll=0))
    log('SAVE')
    if not levels.save_current_level():raise RuntimeError('save_current_level')
    report.write_text(json.dumps(dict(version=u.SystemLibrary.get_engine_version(),map=out,markers=len(sites),meshes=records),indent=2))
    log('K2_IMPORT_OK '+str(len(records)))
try:main()
except Exception:
    (root/'Tests/LastImportError.txt').write_text(traceback.format_exc(),encoding='utf8')
    log(traceback.format_exc())
    raise



