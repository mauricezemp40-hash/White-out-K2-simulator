"""Validate UE 5.6.1 Win64 evidence without relying on the executable's exit code.
Usage from repository root: python K2_Unreal/Tools/verify020.py work/K2Build
Use --fast to omit the long rendered tour, sweep, alternate day and frame benchmark.
"""
from argparse import ArgumentParser
from collections import Counter
from pathlib import Path
import re
import struct
import wave

root = Path(__file__).resolve().parents[1]
fault = re.compile(r': Error:|\bFAIL\b|Failed to compile Material|\[VSM\]|Fatal error|Ensure condition failed', re.I)

# Pass thresholds prevent a disabled probe, menu fallback or truncated log from looking green.
passes = {
    'vtest20': {'VEYRA': 146, 'VLEG': 90},
    'menu20': {'K2TEST': 1},
    'veyra20': {'GEOMETRY': 2},
    'ice20': {'K2ICE': 57},
    'walk20': {'K2TEST': 18},
    'keyboard20': {'VKEY': 31},
    'book20': {'VEYRA': 24},
    'plates20': {}, 'event20': {},
    'scout20': {'JOURNEY': 1},
}
slow = {
    'seeds20': {'VLEG': 64*90},
    'testSeed': {'JOURNEY': 1},
    'journey20': {'JOURNEY': 1},
    'frames20': {},
}
shots = {'menu20': 4, 'veyra20': 24, 'book20': 8, 'plates20': 25, 'event20': 11}


def require(ok, message):
    if not ok:
        raise ValueError(message)


def benchmark(lines):
    scenes = [line for line in lines if line.startswith("VPERF scene=")]
    require(len(scenes)==8, "incomplete benchmark")
    frames = outliers = duration = 0
    for idx, line in enumerate(scenes, 1):
        v = dict(re.findall(r'(\w+)=(\S+)', line))
        n = int(v['n'])
        mean = float(v['mean'])
        require(int(v['scene'])==idx and '2560x1440' in line and n>0 and mean>0, line)
        require(0 < float(v['p50']) <= float(v['p95']) <= float(v['p99']) <= float(v['max']), line)
        frames += n
        duration += mean*n
        outliers += int(v['slow'])
        print(line)
    print(f"{frames} frames, {1000*frames/duration:.2f} fps, {outliers} over 16.67 ms ({outliers/frames*100:.2f}%)")


def check(d, name, expected):
    text = (d/(name+'.log')).read_text(encoding='utf-8-sig', errors='replace')
    defects = [line for line in text.splitlines() if fault.search(line)]
    require(not defects, f'{name}: {defects[:3]}')
    require(text.count('Log file closed')==1 and text.count('LogExit: Exiting.')==1, name+' incomplete')
    lines = [l.split('Display: ',1)[1] for l in text.splitlines() if 'Display: ' in l]
    found = Counter(l.split()[0] for l in lines if 'PASS' in l)
    for probe, minimum in expected.items():
        require(found[probe]>=minimum, f'{name}: expected {minimum} {probe}, found {found[probe]}')
    if name in shots:
        keys = {l.split()[1] for l in lines if l.startswith('K2TEST ') and 'Feet=' in l}
        require(len(keys)>=shots[name], f'{name}: {len(keys)} distinct shots')
    if name in ('vtest20', 'seeds20'):
        days = 64 if name=='seeds20' else 1
        tours = set(re.findall(r'VTOUR \d+ day=(\d+)',text))
        require(len(tours)==days and text.count('main legs=50/50 didTurn=1 finish=1')==days, name+' return to camp')
        legs = Counter(re.findall(r'VLEG (\d+-\d+) PASS',text))
        require(len(legs)==88 and sum(legs.values())==90*days, name+' incomplete set of legs')
    if name=='vtest20':
        for item in ('Blender models=13 valid=1','gate-span-1201-transects PASS','slab-save PASS','ladder-reload PASS','tower-rest PASS'):
            require(item in text, 'missing '+item)
    if name=='book20':
        for i in range(1,25):
            require(f'atlas-png-{i:02} PASS' in text, f'missing page {i}')
    if name=='journey20':
        require(len(set(re.findall(r'K2TEST Tour-(\d+) Feet=',text)))==49, 'incomplete tour captures')
    if 'JOURNEY' in expected:
        require('JOURNEY PASS leg=49 phase=8' in text, name+' no finish')
        print(next(l for l in lines if l.startswith("JOURNEY PASS")))
    if name=='frames20':
        require(re.search(r'SLAB cached=[1-9]\d* fallback=0', text), "slab data was not ready")
        benchmark(lines)
    print(name, dict(found))


def source_checks():
    clips=sorted((root/'SourceData'/'Alpine').glob('Alpine_*.wav'))
    seen=set()
    for i in range(21,36):
        path=next(p for p in clips if p.name==f'Alpine_{i:02}.wav')
        with wave.open(str(path),'rb') as f:
            require((f.getsampwidth(), f.getnchannels(), f.getframerate())==(2,1,44100), path.name)
            pcm=f.readframes(f.getnframes())
            require(len(pcm)==2*f.getnframes() and len(pcm)>44100, path.name)
            peak=max(abs(x) for (x,) in struct.iter_unpack('<h', pcm))
            require(2000<peak<32767 and pcm not in seen, path.name)
            seen.add(pcm)
    print(len(seen),'distinct mono WAV files checked')
    gallery=root/'SourceData'/'Aufnahmen'
    targets=set()
    for chapter in gallery.glob('*.md'):
        for filename in re.findall(r'\]\(([^)]+\.png)\)', chapter.read_text(encoding='utf-8')):
            image=gallery/filename
            with image.open('rb') as file:
                header=file.read(24)
            dimensions=struct.unpack('>II', header[16:])
            require(header[:8]==b'\x89PNG\r\n\x1a\n' and dimensions in [(1920,1080),(1600,900)], filename)
            targets.add(image)
    require(len(targets)>=50, 'gallery incomplete')
    print(len(targets),'distinct images linked from the gallery')


# Run only when explicitly given a freshly packaged Windows folder.
# A list of arguments keeps paths and console settings intact on Windows.
def launch(build, folder, fast):
    import subprocess
    import time
    bootstrap=build.resolve(strict=True)/'SummitK2.exe'
    binary=bootstrap.parent/'SummitK2'/'Binaries'/'Win64'/'SummitK2.exe'
    require(bootstrap.is_file() and binary.is_file(), 'missing packaged executable')
    folder.mkdir(exist_ok=True, parents=True)
    params={
        'vtest20': '-nullrhi -K2VTest',
        'menu20': '-K2Front -ResX=1920 -ResY=1080',
        'veyra20': '-K2Veyra -VDetail -ResX=1920 -ResY=1080',
        'ice20': '-nullrhi -K2IceTest',
        'walk20': '-nullrhi -K2RouteTest',
        'keyboard20': '-K2Front -VKeys -ResX=1920 -ResY=1080',
        'book20': '-K2Veyra -VBook -ResX=1920 -ResY=1080',
        'plates20': '-K2Veyra -VPlates -ResX=1920 -ResY=1080',
        'event20': '-K2Veyra -VAction -ResX=1920 -ResY=1080',
        'scout20': '-K2VTest -VScout -nullrhi',
        'seeds20': '-nullrhi -K2VTest -VDaySweep=64',
        'testSeed': '-K2VTest -VScout -nullrhi -VDay=9785',
        'journey20': '-K2Veyra -VJourney -VDay=2731 -ResX=1600 -ResY=900 -ExecCmds=t.MaxFPS 300',
        'frames20': '-K2Veyra -VPerf -ResX=2560 -ResY=1440 -ExecCmds=r.ScreenPercentage 100',
    }
    flags=('-K2Probe -NoSound -NoVSync -ForceRes -windowed -unattended -NoP4 -NoSplash '
           '-NoLiveCoding -NoSourceControl -RenderOffscreen -culture=en-US').split()
    startup=subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow=subprocess.SW_HIDE
    for test in (passes if fast else {**passes,**slow}):
        dest=(folder/(test+'.log')).resolve()
        require(not dest.exists(), 'use a fresh log directory for '+test)
        exe=bootstrap if test=='vtest20' else binary
        # -ExecCmds accepts a single argument with spaces.
        segment,_,console=params[test].partition(' -ExecCmds=')
        argv=[str(exe), *flags, *segment.split()]
        if console:
            argv.append('-ExecCmds='+console)
        argv.append('-abslog='+str(dest))
        print('Starting', test, flush=True)
        subprocess.run(argv, check=True, cwd=exe.parent, startupinfo=startup)
        if exe==bootstrap:
            # Some versions of the launcher return before their child writes its log.
            until=time.monotonic()+300
            while time.monotonic()<until:
                if dest.exists() and b'Log file closed' in dest.read_bytes()[-2048:]:
                    break
                time.sleep(.5)
        require(dest.exists(), 'no output from '+test)


if __name__=='__main__':
    options=ArgumentParser(description=__doc__)
    options.add_argument('directory',type=Path)
    options.add_argument('--fast',action='store_true')
    options.add_argument('--launch', type=Path, metavar='WINDOWS', help='run a packaged build before checking')
    args=options.parse_args()
    if args.launch:
        launch(args.launch, args.directory, args.fast)
    source_checks()
    for test, expected in (passes if args.fast else {**passes,**slow}).items():
        check(args.directory,test,expected)

