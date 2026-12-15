"""Build non-tonal contact sounds for Veyra. Python + NumPy, PCM16 mono."""
from pathlib import Path
import numpy as np
import wave
out=Path(__file__).resolve().parents[1]/'SourceData'/'Alpine'
out.mkdir(exist_ok=True)
rate=44100
for i in range(18):
    rng=np.random.default_rng(512+i)
    family=i//3
    # boot on crust, talus, axe, fracture, screw, rope
    low,high,tail,count,duration=[
        (220,4500,.135,77,.39),(350,6500,.083,25,.43),
        (150,8300,.054,32,.62),(490,11200,.044,64,.55),
        (460,5300,.034,18,.155),(180,2800,.086,39,.37)][family]
    t=np.arange(round(rate*duration))/rate
    def band(lo,hi):
        freq=np.fft.rfftfreq(len(t),1/rate)
        x=np.fft.irfft(np.fft.rfft(rng.normal(size=len(t)))*np.exp(-(freq/hi)**3)*(1-np.exp(-(freq/lo)**2)),n=len(t))
        return x/x.std()
    def env(start,decay,attack=.002):
        p=np.maximum(0,t-start)
        return -np.expm1(-p/attack)*np.exp(-p/decay)
    contact=band(low,high)
    body=band(70,190+35*(i%3))
    texture=band(1300,high)
    weight=[.9,.72,1.3,.52,.25,.44][family]
    x=body*weight*env(.004,tail*.9,.003)
    x+=contact*.43*env(0,tail,.00045 if family in (2,3) else .008)
    if family in (0,1):
        x+=band(190,780)*.49*env(.069,tail*.61,.013)
    if family==2:
        x+=band(170,1400)*1.6*env(0,.026,.00025)+band(80,620)*.21*env(.084,.112)
    for _ in range(count):
        delay=rng.exponential(tail*.96)
        x+=texture*env(delay,rng.uniform(.001,.011),.00026)*rng.uniform(.10,.53)*np.exp(-delay/(tail*2))
    x*=np.minimum(1,(duration-t)*80)
    x=np.tanh(x*([.34,.48,.58,.48,.47,.39][family]))
    with wave.open(str(out/f'Contact_{i:02}.wav'),'wb') as dst:
        dst.setparams((1,2,rate,len(x),'NONE','not compressed'))
        dst.writeframes((x*28400).astype('<i2').tobytes())
