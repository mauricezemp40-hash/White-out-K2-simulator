"""Read the original GLO-30 tile. Keep the original 334 by 298 grid and extend the skyline."""
from pathlib import Path
from PIL import Image
import numpy as np, hashlib, sys, struct
project=Path(__file__).resolve().parents[1]
out=project/'Assets'/'Resources'
src=Path(sys.argv[1])
assert hashlib.sha256(src.read_bytes()).hexdigest()=='362c08afd374afb88ac380a34b3ac3536e750f2d339d259075f01e659073473f'
with Image.open(src) as im: raw=np.asarray(im,dtype='<f4')
original=np.fromfile(out/'K2.bytes',dtype='<f4',offset=24).reshape(298,334)
assert np.array_equal(original,raw[320:618,1668:2002])
# Origin is the south-west sample of the detailed grid. Positive z points north.
outer=raw[50:1158,1128:2542][::-1,::3][::3].copy()
assert np.all(np.isfinite(outer)) and 500<outer.min() and outer.max()<8900
with (out/'K2Range.bytes').open('wb') as f:
 f.write(struct.pack('<iiiii',outer.shape[1],outer.shape[0],540,540,3))
 f.write(outer.tobytes())
print('DEM verified',original.shape,outer.shape,outer.min(),outer.max())
