"""Build the separate Veyra glacier and lake shader, UE 5.6."""
import unreal as u
from pathlib import Path
M=u.MaterialEditingLibrary
L=u.EditorAssetLibrary
base='/Game/K2/Materials'
path=Path(u.Paths.project_dir())/'Source'/'SummitK2'
def material(name,sky=False):
    global mat,inputs,outputs
    if L.does_asset_exist(base+'/'+name):
        mat=L.load_asset(base+'/'+name)
        M.delete_all_material_expressions(mat)
    else:
        mat=u.AssetToolsHelpers.get_asset_tools().create_asset(name,base,u.Material,u.MaterialFactoryNew())
    mat.set_editor_property('two_sided',True)
    if sky:
        mat.set_editor_property('shading_model',u.MaterialShadingModel.MSM_UNLIT)
        mat.set_editor_property('is_sky',True)
    else:
        mat.set_editor_property('tangent_space_normal',False)
    inputs=[];outputs=[]
def source(name,cls,**settings):
    obj=M.create_material_expression(mat,cls,-950,len(inputs)*220-480)
    for key,value in settings.items():obj.set_editor_property(key,value)
    inputs.append((name,obj))
def param(name,v):
    source(name,u.MaterialExpressionScalarParameter,parameter_name=name,default_value=v)
def build(shader,prop):
    core=M.create_material_expression(mat,u.MaterialExpressionCustom,-285,0)
    core.set_editor_property('description',shader)
    def item(cls,**settings):
        obj=cls()
        for key,value in settings.items():obj.set_editor_property(key,value)
        return obj
    core.set_editor_property('inputs',[item(u.CustomInput,input_name=x) for x,_ in inputs])
    core.set_editor_property('output_type',u.CustomMaterialOutputType.CMOT_FLOAT3)
    if outputs:core.set_editor_property('additional_outputs',[item(u.CustomOutput,output_name=k,output_type=v) for k,v,p in outputs])
    core.set_editor_property('code',(path/(shader+'.ush')).read_text(encoding='utf8'))
    for k,obj in inputs:
        assert M.connect_material_expressions(obj,'',core,k),k
    assert M.connect_material_property(core,'',prop)
    for k,v,p in outputs:
        if k=='OutMist':
            fade=M.create_material_expression(mat,u.MaterialExpressionDepthFade,40,220)
            fade.set_editor_property('fade_distance_default',44.0)
            assert M.connect_material_expressions(core,k,fade,'Opacity')
            assert M.connect_material_property(fade,'',p),k
        else:
            assert M.connect_material_property(core,k,p),k
    M.layout_material_expressions(mat)
    M.recompile_material(mat)
    assert L.save_loaded_asset(mat,False)
    u.log('K2CHECK built '+shader)
assets=Path(u.Paths.convert_relative_path_to_full(u.Paths.project_dir()))/'SourceData'/'Alpine'
for src in sorted(assets.iterdir()):
    if src.suffix not in ('.wav','.jpg','.png'):continue
    dest='/Game/K2/'+('Audio' if src.suffix=='.wav' else 'Textures')
    target=dest+'/'+src.stem
    if L.does_asset_exist(target):continue
    if not L.does_asset_exist(target):
        task=u.AssetImportTask()
        for k,v in dict(filename=str(src),destination_path=dest,automated=True,save=True,replace_existing=False).items():
            task.set_editor_property(k,v)
        if src.suffix in ('.jpg','.png'):task.set_editor_property('factory',u.TextureFactory())
        u.AssetToolsHelpers.get_asset_tools().import_asset_tasks([task])
    obj=L.load_asset(target)
    assert obj,target
    if src.suffix=='.png' and src.stem in ('North','South','East','West','Shale','Cascade','Bubbles','Schist'):
        # Use the actual image bounds, without transparent padding at the horizon.
        # The new textures are NPOT, keep them resident for travel and camera cuts.
        obj.set_editor_property('never_stream',True)
        obj.set_editor_property('srgb',True)
        if src.stem in ('East','West','North','South'):
            obj.set_editor_property('address_x',u.TextureAddress.TA_CLAMP)
            obj.set_editor_property('address_y',u.TextureAddress.TA_CLAMP)
        L.save_loaded_asset(obj,False)
    if src.stem in ['SlateN','SkeinN']:
        obj.set_editor_property('compression_settings',u.TextureCompressionSettings.TC_NORMALMAP)
        obj.set_editor_property('srgb',False)
        L.save_loaded_asset(obj,False)
material('M_Veyra')
source('LocationWS',u.MaterialExpressionWorldPosition)
source('ObserverPos',u.MaterialExpressionCameraPositionWS)
source('Mask',u.MaterialExpressionVertexColor)
for name,tex in [('Granite','Slate'),('RidgeNormal','SlateN'),('IceSheet','Skein'),('IceN','SkeinN'),('Firn','Snow'),('Grain','FirnNormal'),('Stone','Rock'),('Schist','Schist'),('Shale','Shale'),('Bubbles','Bubbles'),('Cascade','Cascade')]:
    normal=name in ['RidgeNormal','Grain','IceN']
    source(name,u.MaterialExpressionTextureObject,texture=L.load_asset('/Game/K2/Textures/'+tex),sampler_type=u.MaterialSamplerType.SAMPLERTYPE_NORMAL if normal else u.MaterialSamplerType.SAMPLERTYPE_COLOR)
param('Sunlight',.74)
param('Squall',.1)
source('Seconds',u.MaterialExpressionTime)
outputs=[('OutNormal',u.CustomMaterialOutputType.CMOT_FLOAT3,u.MaterialProperty.MP_NORMAL),('OutRough',u.CustomMaterialOutputType.CMOT_FLOAT1,u.MaterialProperty.MP_ROUGHNESS),('Scatter',u.CustomMaterialOutputType.CMOT_FLOAT3,u.MaterialProperty.MP_EMISSIVE_COLOR)]
build('Veyra',u.MaterialProperty.MP_BASE_COLOR)
material('M_VeyraSky',True)
source('CameraWorld',u.MaterialExpressionCameraPositionWS)
for tile in ('North','East','South','West'):
    source('Range'+tile,u.MaterialExpressionTextureObject,texture=L.load_asset('/Game/K2/Textures/'+tile))
source('Eye',u.MaterialExpressionCameraVectorWS)
param('Sunlight',.74)
param('Squall',.1)
param('HourAngle',7.2)
source('Seconds',u.MaterialExpressionTime)
build('Aurora',u.MaterialProperty.MP_EMISSIVE_COLOR)
material('M_StormShell')
source('Eye',u.MaterialExpressionCameraVectorWS)
source('Pigment',u.MaterialExpressionVertexColor)
source('LocalPoint',u.MaterialExpressionTransformPosition,transform_source_type=u.MaterialPositionTransformSource.TRANSFORMPOSSOURCE_WORLD,transform_type=u.MaterialPositionTransformSource.TRANSFORMPOSSOURCE_LOCAL)
world=M.create_material_expression(mat,u.MaterialExpressionWorldPosition,-1340,110)
assert M.connect_material_expressions(world,'',inputs[-1][1],'')
source('Thread',u.MaterialExpressionTextureObject,texture=L.load_asset('/Game/K2/Textures/Snow'))
source('SeamN',u.MaterialExpressionTextureObject,texture=L.load_asset('/Game/K2/Textures/FirnNormal'),sampler_type=u.MaterialSamplerType.SAMPLERTYPE_NORMAL)
param('Rime',0)
outputs=[('FabricNormal',u.CustomMaterialOutputType.CMOT_FLOAT3,u.MaterialProperty.MP_NORMAL),('Gloss',u.CustomMaterialOutputType.CMOT_FLOAT1,u.MaterialProperty.MP_ROUGHNESS),('Metalness',u.CustomMaterialOutputType.CMOT_FLOAT1,u.MaterialProperty.MP_METALLIC)]
build('Shell',u.MaterialProperty.MP_BASE_COLOR)
material('M_VeyraPowder')
mat.set_editor_property('blend_mode',u.BlendMode.BLEND_TRANSLUCENT)
mat.set_editor_property('shading_model',u.MaterialShadingModel.MSM_UNLIT)
source('PatchUV',u.MaterialExpressionTextureCoordinate)
source('Pigment',u.MaterialExpressionVertexColor)
source('Seconds',u.MaterialExpressionTime)
outputs=[('OutMist',u.CustomMaterialOutputType.CMOT_FLOAT1,u.MaterialProperty.MP_OPACITY)]
build('Powder',u.MaterialProperty.MP_EMISSIVE_COLOR)
