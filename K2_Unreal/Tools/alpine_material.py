"""Build the two runtime materials for the Abruzzi Ridge, UE 5.6."""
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
    for k,v,p in outputs:assert M.connect_material_property(core,k,p),k
    M.layout_material_expressions(mat)
    M.recompile_material(mat)
    assert L.save_loaded_asset(mat,False)
    u.log('K2CHECK built '+shader)
material('M_Ridge')
source('LocationWS',u.MaterialExpressionWorldPosition)
source('ObserverPos',u.MaterialExpressionCameraPositionWS)
source('Mask',u.MaterialExpressionVertexColor)
for name,tex in [('Granite','CragColor'),('RidgeNormal','CragRelief'),('Firn','Snow'),('Grain','FirnNormal'),('Stone','Rock')]:
    normal=name in ['RidgeNormal','Grain']
    source(name,u.MaterialExpressionTextureObject,texture=L.load_asset('/Game/K2/Textures/'+tex),sampler_type=u.MaterialSamplerType.SAMPLERTYPE_NORMAL if normal else u.MaterialSamplerType.SAMPLERTYPE_COLOR)
param('Sunlight',.74)
param('Squall',.1)
source('Seconds',u.MaterialExpressionTime)
outputs=[('OutNormal',u.CustomMaterialOutputType.CMOT_FLOAT3,u.MaterialProperty.MP_NORMAL),('OutRough',u.CustomMaterialOutputType.CMOT_FLOAT1,u.MaterialProperty.MP_ROUGHNESS),('Scatter',u.CustomMaterialOutputType.CMOT_FLOAT3,u.MaterialProperty.MP_EMISSIVE_COLOR)]
build('Ridge',u.MaterialProperty.MP_BASE_COLOR)
material('M_AnvilSky',True)
source('Eye',u.MaterialExpressionCameraVectorWS)
param('Sunlight',.74)
param('Squall',.1)
param('HourAngle',7.2)
source('Seconds',u.MaterialExpressionTime)
build('Anvil',u.MaterialProperty.MP_EMISSIVE_COLOR)
