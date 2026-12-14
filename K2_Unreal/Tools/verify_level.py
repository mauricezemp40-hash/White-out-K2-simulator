"""Unreal Editor level smoke test. Run in a fresh session after import."""
import unreal as u
import json, traceback
from pathlib import Path
root=Path(u.Paths.convert_relative_path_to_full(u.Paths.project_dir()))
def main():
    levels=u.get_editor_subsystem(u.LevelEditorSubsystem)
    editor=u.get_editor_subsystem(u.UnrealEditorSubsystem)
    sub=u.get_editor_subsystem(u.EditorActorSubsystem)
    path='/Game/Maps/K2_Transfer'
    world=editor.get_editor_world()
    startup=world.get_name() if world else None
    if not world or world.get_name()!='K2_Transfer':
        assert levels.load_level(path)
        world=editor.get_editor_world()
    assets=u.EditorAssetLibrary
    actors=sub.get_all_level_actors()
    models={a.get_actor_label():a for a in actors if isinstance(a,u.StaticMeshActor)}
    report=json.loads((root/'Tests/UnrealImport.json').read_text())
    expected=json.loads((root/'SourceData/FBX/World.json').read_text())
    sites=json.loads((root/'SourceData/FBX/Sites.json').read_text(encoding='utf8'))
    assert len(models)==67,len(models)
    assert len([a for a in actors if isinstance(a,u.PlayerStart)])==1
    assert len([a for a in actors if isinstance(a,u.TargetPoint)])==8
    for r in report['meshes']:
        assert assets.does_asset_exist(r['asset']),r['asset']
    for row in expected:
        actor=models[row['name']]
        assert (actor.get_actor_location()-u.Vector(*row['location'])).length()<.5
        assert actor.static_mesh_component.static_mesh is not None
        assert 'M_Transfer' in actor.static_mesh_component.get_material(0).get_name()
    probes=[]
    terrain=[a for name,a in models.items() if name.startswith(('SM_Ground_', 'SM_Crown_'))]
    assert len(terrain)>1
    other=[a for a in actors if a not in terrain]
    for s in sites:
        loc=u.Vector(*s['location'])
        hit=u.SystemLibrary.line_trace_single(world,loc+u.Vector(0,0,250),loc-u.Vector(0,0,250),
            u.TraceTypeQuery.TRACE_TYPE_QUERY1,True,other,u.DrawDebugTrace.NONE,True)
        item={'name':s['name'],'trace':hit is not None}
        if hit is not None:
            data=hit.to_tuple()
            item.update(dz_cm=round(data[5].z-loc.z,3),normal_z=round(data[6].z,4),surface=data[9].get_actor_label())
        capsule=u.SystemLibrary.capsule_trace_single(world,loc+u.Vector(0,0,255),loc-u.Vector(0,0,80),
            34.,92.,u.TraceTypeQuery.TRACE_TYPE_QUERY1,False,[],u.DrawDebugTrace.NONE,True)
        if capsule:
            parts=capsule.to_tuple()
            item['capsule_surface']=parts[9].get_actor_label()
            item['capsule_dz_cm']=round(parts[5].z-loc.z,3)
        probes.append(item)
    result=dict(engine=u.SystemLibrary.get_engine_version(),startup=startup,map=world.get_name(),actors=len(actors),
                meshes=len(models),probes=probes,assets_checked=len(report['meshes']))
    (root/'Tests/UnrealReload.json').write_text(json.dumps(result,indent=2,ensure_ascii=False),encoding='utf8')
    assert len(probes)==8 and all(v['trace'] and abs(v['dz_cm'])<1 and v['normal_z']>.6 for v in probes),probes
    assert all(v.get('capsule_surface')==v['surface'] and abs(v['capsule_dz_cm'])<35 for v in probes),probes
    u.log('K2_RELOAD_OK 67 meshes, 8 terrain rays and 8 capsule traces')
try:main()
except Exception:
    (root/'Tests/LastReloadError.txt').write_text(traceback.format_exc(),encoding='utf8')
    u.log_error(traceback.format_exc())
    raise
