import unreal as ue
from pathlib import Path
import traceback
here=Path(ue.Paths.convert_relative_path_to_full(ue.Paths.project_dir()))/'Tools'
contexts=[]
for fn in ['verify_level.py','import_media.py','preview.py']:
    target=here/fn
    scope={'__name__':'__main__','__file__':str(target)}
    contexts.append(scope)
    try:exec(compile(target.read_text(encoding='utf8'),str(target),'exec'),scope)
    except Exception:
        ue.log_error(fn+' '+traceback.format_exc())
        (here.parent/'Tests'/('Failed_'+fn+'.txt')).write_text(traceback.format_exc(),encoding='utf8')
