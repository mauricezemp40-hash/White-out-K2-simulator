"""Capture an actual editor viewport. Only for an unattended editor with -ExecutePythonScript."""
import unreal as u
from pathlib import Path
import time,traceback
base=Path(u.Paths.convert_relative_path_to_full(u.Paths.project_dir()))
api=u.get_editor_subsystem(u.UnrealEditorSubsystem)
ed=u.get_editor_subsystem(u.LevelEditorSubsystem)
if api.get_editor_world().get_name()!='K2_Transfer':
    assert ed.load_level('/Game/Maps/K2_Transfer')
u.get_editor_subsystem(u.EditorActorSubsystem).set_selected_level_actors([])
u.EditorPythonScripting.set_keep_python_script_alive(True)
views=[('Basislager',(-555,-58,183),(9,6)),('Gipfelblick',(517420,35400,365100),(-17,144))]
state={'start':time.monotonic(),'phase':0,'idx':0,'time':time.monotonic()}
def stop():
    u.unregister_slate_post_tick_callback(state['tick'])
    u.EditorPythonScripting.set_keep_python_script_alive(False)
def step(dt):
    try:
        now=time.monotonic()
        if now-state['start']>170:
            u.log_error('PREVIEW_TIMEOUT');stop();return
        i=state['idx']
        if i>=len(views):
            u.log('K2CHECK PREVIEW_DONE');stop();return
        name,p,rot=views[i]
        path=base/'Tests'/(name+'.png')
        if state['phase']==0:
            api.set_level_viewport_camera_info(u.Vector(*p),u.Rotator(roll=0,pitch=rot[0],yaw=rot[1]))
            state['phase']=1;state['time']=now
        elif state['phase']==1 and now-state['time']>(8 if i==0 else 4):
            state['phase']=-1
            state['job']=u.AutomationLibrary.take_high_res_screenshot(1440,810,str(path),delay=.3,force_game_view=True)
            u.log('K2CHECK IMAGE '+str(path))
            state['phase']=2;state['time']=now
        elif state['phase']==2 and path.exists() and path.stat().st_size>1024 and path.stat().st_mtime>=time.time()-(now-state['time'])-1:
            state['idx']+=1;state['phase']=0
    except Exception:
        u.log_error(traceback.format_exc());stop()
state['tick']=u.register_slate_post_tick_callback(step)
u.log("K2CHECK PREVIEW_STARTED")
