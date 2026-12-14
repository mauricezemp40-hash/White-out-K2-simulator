"""Optional Wave and texture import for the port, independent of the scene."""
from pathlib import Path
import unreal as u
import json
base=Path(u.Paths.convert_relative_path_to_full(u.Paths.project_dir()))
tools=u.AssetToolsHelpers.get_asset_tools()
lib=u.EditorAssetLibrary
found=[]
for sub,suffix,destination in [('Capture/Audio','*.wav','/Game/K2/Audio'),('Textures','*.jpg','/Game/K2/Textures')]:
    for src in sorted((base/'SourceData'/sub).glob(suffix)):
        target=destination+'/'+src.stem
        if not lib.does_asset_exist(target):
            task=u.AssetImportTask()
            for k,v in dict(filename=str(src),destination_path=destination,automated=True,save=True,replace_existing=False).items():
                task.set_editor_property(k,v)
            tools.import_asset_tasks([task])
        obj=lib.load_asset(target)
        if not obj:raise ValueError(target)
        if src.suffix=='.wav':
            assert isinstance(obj,u.SoundWave)
        else:
            assert isinstance(obj,u.Texture2D)
            if src.stem in ['CragRelief','FirnNormal','GneisNormal']:
                obj.set_editor_property('compression_settings',u.TextureCompressionSettings.TC_NORMALMAP)
                obj.set_editor_property('srgb',False)
                lib.save_loaded_asset(obj,False)
            elif src.stem in ['CragHeight','CragOcclusion']:
                obj.set_editor_property('srgb',False)
                lib.save_loaded_asset(obj,False)
        found.append(obj.get_path_name())
assert len(found)==83,len(found)
(base/'Tests/Media.json').write_text(json.dumps(found,indent=2))
u.log('K2CHECK MEDIA_OK '+str(len(found)))
