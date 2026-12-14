"""Verify and encode player-camera samples from the real-time QA trek using Blender 5.2."""
from pathlib import Path
import bpy, sys
home=Path(__file__).resolve().parents[1]
src=home.parent/'SUMMIT-K2-0.6'/'QA'/'Nord'/'Zeitraffer'
sample='--sample' in sys.argv
n=12 if sample else len(list(src.glob('K2-*.jpg')))
assert n>0
assert all((src/f'K2-{j:04d}.jpg').is_file() for j in range(1,n+1))
dest=home/'QA'/'Expedition06'/'Kurzprobe.mp4' if sample else home.parent/'SUMMIT-WHITEOUT-0.6-Zeitraffer.mp4'
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
seq=scene.sequence_editor_create()
images=seq.strips.new_image('Windows-Player',str(src/'K2-0001.jpg'),1,1)
for j in range(2,n+1):images.elements.append(f'K2-{j:04d}.jpg')
images.frame_final_duration=n
r=scene.render
r.use_sequencer=True
scene.frame_start=1
scene.frame_end=n
r.resolution_percentage=100
r.resolution_x=1440
r.resolution_y=810
r.fps=24
r.fps_base=1
scene.view_settings.view_transform='Standard'
r.image_settings.media_type='VIDEO'
r.image_settings.file_format='FFMPEG'
r.ffmpeg.format='MPEG4'
r.ffmpeg.codec='H264'
r.ffmpeg.constant_rate_factor='HIGH'
r.ffmpeg.ffmpeg_preset='GOOD'
r.filepath=str(dest)
r.use_file_extension=False
bpy.ops.render.render(animation=True)
proof=seq.strips.new_movie('Verify',str(dest),3,1)
print('K2_VIDEO',proof.frame_duration,proof.elements[0].orig_width,proof.elements[0].orig_height,dest.stat().st_size)
assert proof.frame_duration==n and proof.elements[0].orig_width==1440 and proof.elements[0].orig_height==810
