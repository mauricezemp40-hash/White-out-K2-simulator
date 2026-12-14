import unreal as u
from pathlib import Path
import json
root=Path(u.Paths.convert_relative_path_to_full(u.Paths.project_dir()))
world=u.get_editor_subsystem(u.UnrealEditorSubsystem).get_editor_world()
actors=u.get_editor_subsystem(u.EditorActorSubsystem).get_all_level_actors()
ground=[a for a in actors if a.get_actor_label().startswith(('SM_Ground_','SM_Crown_'))]
ignored=[a for a in actors if a not in ground]
rows=[]
for a in ground[:2]:
    c=a.static_mesh_component
    b=c.static_mesh.get_editor_property("body_setup")
    rows.append([a.get_actor_label(),str(c.get_collision_enabled()),str(c.get_collision_profile_name()),str(b.get_editor_property("collision_trace_flag")),b.get_editor_property("double_sided_geometry"),str(a.get_actor_bounds(False))])
for s in json.loads((root/'SourceData/FBX/Sites.json').read_text(encoding='utf8')):
    p=u.Vector(*s['location'])
    row=[s['name']]
    for cm in (250,-250,150000,-150000,251):
        z=u.Vector(0,0,cm)
        h=u.SystemLibrary.line_trace_single(world,p+z,p-z,u.TraceTypeQuery.TRACE_TYPE_QUERY1,True,ignored if cm!=251 else [],u.DrawDebugTrace.NONE,True)
        if not h: row.append(None);continue
        q=h.to_tuple()
        if len(rows)<3:u.log("K2CHECK "+str(q)[:550])
        row.append([round(q[5].z-p.z,2),q[9].get_actor_label() if hasattr(q[9],'get_actor_label') else str(q[9])[:40],round(q[6].z,3)])
    rows.append(row)
(root/'Tests/Probe.json').write_text(json.dumps(rows,indent=1,ensure_ascii=False),encoding='utf8')
u.log('K2CHECK PROBE_DONE')
