"""Encode consecutive unmodified Unreal QA frames as a silent Motion JPEG AVI. Requires Pillow."""
from pathlib import Path
import struct, io, sys
from PIL import Image
folder=Path(sys.argv[1])
out=folder/'Veyra'
out.mkdir(exist_ok=True)
def part(tag, data):
    return tag+struct.pack('<I',len(data))+data+b'\0'*(len(data)%2)
def group(tag,*parts):
    return part(b'LIST',tag+b''.join(parts))
for name,count in [('Pack',123),('Tor',73),('Stein',71)]:
    video=bytearray()
    index=bytearray()
    top=0
    for i in range(count):
        with Image.open(folder/f'{name}_{i:03}.png') as im:
            w,h=im.size
            buf=io.BytesIO()
            im.convert('RGB').save(buf,format='JPEG',quality=93)
        payload=buf.getvalue()
        index+=struct.pack('<4sIII',b'00dc',16,len(video)+4,len(payload))
        video+=part(b'00dc',payload)
        top=max(top,len(payload))
    avih=part(b'avih',struct.pack('<14I',50000,top*20,0,16,count,0,1,top,w,h,0,0,0,0))
    strh=part(b'strh',struct.pack('<4s4sIHH8I4h',b'vids',b'MJPG',0,0,0,0,1,20,0,count,top,0xffffffff,0,0,0,w,h))
    strf=part(b'strf',struct.pack('<IiiHH4sIiiii',40,w,h,1,24,b'MJPG',w*h*3,0,0,0,0))
    data=part(b'RIFF',b'AVI '+group(b'hdrl',avih,group(b'strl',strh,strf))+group(b'movi',video)+part(b'idx1',index))
    path=out/(name+'.avi')
    path.write_bytes(data)
    assert len(data)==struct.unpack_from('<I',data,4)[0]+8
    print(path.name,w,h,count,len(data))
