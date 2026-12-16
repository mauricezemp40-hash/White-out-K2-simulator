"""Original location sounds for the Lower Roll, Organ and ladder on Veyra."""
from pathlib import Path
import wave
import numpy as np

rate = 44100
dst = Path(__file__).resolve().parents[1] / "SourceData" / "Alpine"
for i in range(15):
    group, variant = divmod(i, 3)
    rng = np.random.default_rng(109133 + i)
    t = np.arange(round(rate * [1.75, 4.3, 5.1, 3.2, .63][group])) / rate
    f = np.fft.rfftfreq(len(t), 1/rate)

    def layer(low, high):
        spectrum = np.fft.rfft(rng.normal(size=len(t))) * np.exp(-(f/high)**4) * (1-np.exp(-(f/low)**2))
        x = np.fft.irfft(spectrum, n=len(t))
        return x/x.std()

    def shape(at, attack, decay):
        age = np.maximum(0, t-at)
        return -np.expm1(-age/attack)*np.exp(-age/decay)

    def mode(center, width):
        w = np.exp(-.5*((f-center)/width)**2)
        x = np.fft.irfft(np.fft.rfft(rng.normal(size=len(t))) * w, n=len(t))
        return x/x.std()

    if group == 0:   # tensile cracks travel across the crown
        x = .76 * layer(31, 191) * shape(.02, .003, .52)
        for n in range(9):
            at = .02 + (.071+.011*variant)*n + rng.random()*.028
            x += layer(183, 1570+3731*rng.random()) * shape(at, .0017, .021 + rng.random()*.042)*(1.13-.066*n)
        x += mode(213+variant*22, 17)*shape(.57, .019, .21)*.38
    elif group == 1: # slow-pressure pulse followed by a diffuse tail
        x = 1.21*layer(25, 143)*shape(.02, .021, .93)
        x += .43*layer(114, 800)*shape(.036, .12, .65)
        x += .25*layer(430, 3100)*shape(.09, .32, .57)
        chips = layer(364, 4200)
        for n in range(46):
            at = .23 + rng.random()**2*2.78
            x += chips*shape(at, .004, .015+rng.random()*.03)*(.53-.16*at)
        x += .65*layer(32, 172)*shape(.73+.151*variant, .16, .63)
    elif group == 2: # wind crossing left, center and right fissures
        base = [113, 167, 206][variant]
        gust = .77 + .16*np.sin(t*5+variant) + .08*np.sin(t*13)
        x = layer(64, 813)*.52 + mode(base, 8)*.52 + mode(2.29*base, 14)*.38 + mode(3.32*base, 13)*.12
        x *= gust*shape(.03, .63, 2.21)
    elif group == 3: # curtain of small falling ice
        x = layer(210, 1980) * shape(.01, .31, .81)*.53
        pellets = layer(810, 5690)
        for n in range(74):
            at = .08 + 2.9*rng.random()**1.7
            x += pellets*shape(at, .0018, .013 + rng.random()*.02)*(.61-at*.16)
        x += mode(281+variant*17,29)*shape(.49,.04,.17)*.25
    else: # dull aluminum bending under the boot, snow on top
        x = layer(59,282)*shape(.004,.002,.089)*.81
        x += mode(308+variant*27,18)*shape(.012,.002,.083)*.38
        x += layer(711,3731)*shape(.013,.004,.031)*.48
        x += layer(110,584)*shape(.088,.017,.067)*.23
    x = np.tanh(x*(.16/max(.0001, x.std()))) * np.minimum(1.,(t[-1]-t)/.18)
    for delay, weight in ((.082,.083),(.143,.074),(.217,.049)):
        samples = int((delay+variant*.004)*rate)
        x[samples:] += weight * x[:-samples]
    x *= np.minimum(1.,(t[-1]-t)/.085)
    x *= .79/max(.001,np.abs(x).max())
    assert np.isfinite(x).all() and .03 < x.std() < .38 and abs(x[0]) < .0001
    filename = dst / f"Alpine_{21+i:02}.wav"
    with wave.open(str(filename), "wb") as out:
        out.setparams((1,2,rate,0,"NONE","NONE"))
        out.writeframes(np.round(x*32767).astype("<i2").tobytes())
    print(filename.name, round(len(x)/rate,2), round(20*np.log10(x.std()),1), "dBFS")

