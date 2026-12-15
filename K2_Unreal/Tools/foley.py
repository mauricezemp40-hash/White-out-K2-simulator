"""Original mono contact layers. No field recordings required."""
import numpy as np
from pathlib import Path
import wave
dst=Path(__file__).resolve().parents[1]/'SourceData'/'Alpine'
rate=44100
for i in range(21):
    kind=i//3
    rng=np.random.default_rng(952+i)
    seconds=[.56,.45,.39,1.45,1.2,.94,1.67][kind]
    t=np.arange(round(rate*seconds))/rate
    def bed(low,high):
        f=np.fft.rfftfreq(len(t),1/rate)
        spectrum=np.fft.rfft(rng.normal(size=len(t)))*np.exp(-(f/high)**3)*(1-np.exp(-(f/low)**2))
        y=np.fft.irfft(spectrum,n=len(t))
        return y/y.std()
    def env(at,attack,tail):
        p=np.maximum(0,t-at)
        return -np.expm1(-p/attack)*np.exp(-p/tail)
    if kind==0: # soft sinking powder
        x=bed(70,320)*env(.01,.038,.108)+bed(300,2400)*env(.056,.075,.127)*.68+bed(700,4900)*env(.28,.02,.044)*.46
    if kind==1: # scuff on wet, breaking crust
        x=bed(110,690)*env(.016,.008,.094)*.74
        grains=bed(770,6300)
        for n in range(60):x+=grains*env(rng.uniform(0,.256),.002,.009)*rng.uniform(.04,.34)
    if kind==2: # fabric and harness
        x=bed(410,3800)*env(.033,.059,.077)+bed(2150,7700)*(env(.052,.001,.018)+.73*env(.16,.002,.011))
    if kind==3: # low ice calving, reflected tail
        x=bed(37,149)*(env(0,.019,.33)+.78*env(.32,.07,.21))+bed(388,4300)*env(.005,.003,.092)*.54
        for dt in (.18,.36,.63):x+=.17*np.roll(x,int(dt*rate))
    if kind==4: # exhaled air under hood
        x=bed(105,490)*env(.04,.16,.28)+bed(605,2020)*env(0,.23,.25)*.87
    if kind==5: # pulse pair
        x=bed(42,101)*(env(.01,.009,.041)+.57*env(.195,.005,.056))
    if kind==6: # wind passing a crest
        x=bed(77,240)*env(.04,.34,.43)+bed(233,1790)*env(.17,.49,.41)*.7
    x*=np.clip((seconds-t)*9,0,1)*np.clip(t*440,0,1)
    x=.87*np.tanh(x*.53)
    with wave.open(str(dst/f'Alpine_{i:02}.wav'),'wb') as w:
        w.setparams((1,2,rate,len(t),'NONE','not compressed'))
        w.writeframes((x*32767).astype('<i2').tobytes())
