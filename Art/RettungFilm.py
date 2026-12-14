"""Stitch unmodified Unity test captures and their mixer output to a local H.264 preview."""
from pathlib import Path
import bpy
import sys
home=Path(__file__).resolve().parents[1]
src=Path(sys.argv[sys.argv.index('--')+1])
n=int((src/'frames.txt').read_text(encoding='utf-8-sig'))
test='--sample' in sys.argv
if test:n=15
dest=home/'QA'/'Bruch10'/'Vorschau.mp4' if test else home.parent/'SUMMIT-WHITEOUT-0.10-Spielaufnahme.mp4'
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
seq=scene.sequence_editor_create()
strips=seq.strips if hasattr(seq,"strips") else seq.sequences
images=strips.new_image('Windows-Player',str(src/'00000.jpg'),1,1)
for i in range(1,n):images.elements.append(f'{i:05d}.jpg')
images.frame_final_duration=n
if (src/'Ton.wav').exists():strips.new_sound('Spielton',str(src/'Ton.wav'),2,1)
r=scene.render
r.use_sequencer=True
scene.frame_start=1
scene.frame_end=n
r.resolution_percentage=100
r.resolution_x=images.elements[0].orig_width
r.resolution_y=images.elements[0].orig_height
r.fps=30
r.fps_base=1
scene.view_settings.view_transform='Standard'
if hasattr(r.image_settings,'media_type'):r.image_settings.media_type='VIDEO'
r.image_settings.file_format='FFMPEG'
r.ffmpeg.format='MPEG4'
r.ffmpeg.codec='H264'
r.ffmpeg.constant_rate_factor='HIGH'
r.ffmpeg.ffmpeg_preset='GOOD'
r.ffmpeg.audio_codec='AAC'
r.ffmpeg.audio_bitrate=192
r.ffmpeg.audio_mixrate=48000
r.filepath=str(dest)
r.use_file_extension=True
r.use_overwrite=True
print('GRAT_ENCODE',dest,n,r.resolution_x,r.resolution_y)
bpy.ops.render.render(animation=True)
proof=strips.new_movie('Check',str(dest),3,1)
print('GRAT_VIDEO',proof.frame_duration,proof.elements[0].orig_width,proof.elements[0].orig_height,dest.stat().st_size)
assert proof.frame_duration==n and proof.elements[0].orig_width==r.resolution_x
