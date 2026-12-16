"""Build a small mobile gallery from 1080p Win64 probe output. PNGs stay byte-identical.
Run after -K2Veyra with each of -VPlates, -VDetail, -VAction and -VBook.
Use --tour for the uncut -VJourney -VDay=2731 run at 1600x900.
"""
import argparse
from pathlib import Path
import struct
import shutil

output = Path(__file__).resolve().parents[1] / 'SourceData' / 'Aufnahmen'
# Source, file slug, caption. Index entries are deliberately small for mobile data.
pages = [
    ('README', 'Veyra bei Tagesanbruch und am Abend', [
        ('Veyra-21','Gipfelabend','Gipfelbuch signiert, 7.486 m. Der letzte warme Streifen liegt noch auf den Graten.'),
        ('Veyra-08','Blaues-Tor','Das Blaue Tor aus der Anmarschrichtung. Die drei Aufschwünge führen rund 90 Meter höher.'),
        ('Veyra-23','Eisgeraete','Der erste Griff aus der Kletterperspektive. Türkis und Orange unterscheiden die beiden Eisgeräte.'),
        ('Brett','Schneebrett','Das Schneebrett auf dem Fahnenfeld. Im Hintergrund ragen die hohen Gipfel aus der Wolkendecke.'),
    ]),
    ('Tal','Vom Ufer ins Eis',[
        ('Lager','Basislager','Ein Zeltplatz auf der Moräne. Ganz hinten, über dem Eingang, beginnt die Südwand.'),
        ('Veyra-02','Spiegelsee','Am Ufer zwischen Expeditionszelten und Steinschutt.'),
        ('Veyra-03','Schmelzbach','Drei schmale Wasserläufe teilen die Kiesbank.'),
        ('Schritte','Aufbruch','Im Laufschritt über den Firn. Zwei andere Bergsteiger gehen voraus.'),
        ('Veyra-04','Glasfeld','Ein niedriger Bogen verbindet zwei abgebrochene Eisschollen.'),
        ('Veyra-05','Leiter','Blick von der Leiter in die Spalte. Rechts liegt die zweite, brüchige Schneebrücke.'),
        ('Veyra-06','Geroell','Der Geröllbalkon öffnet den Blick auf die nächsten Felstürme.'),
    ]),
    ('Eisfall','Die Untere Walze in vier Momenten',[
        ('Turm','Turm','Zu Beginn steht der Eisturm noch an der Ostseite der Mulde.'),
        ('Turmfall','Turmfall','Die äußeren Säulen geben zeitversetzt nach. Der Kopf des Turms neigt sich nach vorn.'),
        ('Eissturz','Eissturz','Beim Aufprall schießen Splitter aus dem Schnee.'),
        ('Faecher','Faechereis','Das Eis liegt jetzt quer zur Mulde. Diese Ablagerung bleibt bis zum Rückweg im Gelände.'),
    ]),
    ('Wand','Am Blauen Tor',[
        ('Veyra-22','Vorhang','Ein zweiter Kletterer zeigt den Maßstab der Wand.'),
        ('Veyra-24','Aussenblick','Der Blick von der Seite. Im Spiel hältst du dafür Q und bewegst die Maus.'),
        ('Veyra-25','Steigeisen','Blick hinunter zu den beiden Tritten.'),
        ('Schraube','Schraube','Die rechte Hand arbeitet die Sicherung ein. K und das Mausrad steuern den Vorgang.'),
        ('Fang','Fang','Nach dem Loslassen wird die Figur vom eingehängten Seil gehalten.'),
        ('Rueckkehr','Wiedergriff','Zurück an der Wand. Im Hintergrund steigt eine zweite Person nach.'),
    ]),
    ('Hoehe','Oberhalb des Eisbruchs',[
        ('Veyra-09','Schiefersteg','Eine Spur zwischen dem dunklen Schiefer und der hellen Hangkante.'),
        ('Zeltsturm','Zeltsturm','Im Fensterlager zieht Schnee über die Zelte.'),
        ('Veyra-11','Orgel','An der Orgel steht eine Reihe heller, senkrechter Eissäulen.'),
        ('Veyra-12','Schraegband','Vom schrägen Band fällt der Blick in ein Seitental.'),
        ('Veyra-13','Quarzstufe','Der letzte Rücken vor der Quarzstufe im ersten Licht.'),
        ('Veyra-14','Fahnenfeld','Das offene Fahnenfeld vor dem Abgang.'),
        ('Gabel','Auslauf','Die Schneewolke zieht talwärts am Felsen vorbei.'),
    ]),
    ('Grat','Grat und Gipfel',[
        ('Veyra-15','Scherbengrund','Der Scherbengrund liegt am Fuß einer Eiswand.'),
        ('Veyra-16','Becken','Kurze Sicht im Blinden Becken.'),
        ('Veyra-17','Kerbe','Zelte und Seilschaft an der Kerbe.'),
        ('Veyra-18','Zwillinge','Das späte Licht färbt den Fels zwischen den beiden Graten.'),
        ('Veyra-19','Nadeloehr','Durch das Nadelöhr öffnet sich der Blick auf den Horizont.'),
        ('Veyra-20','Panorama','Auf dem höchsten Punkt der Veyra bei klarem Wetter.'),
        ('Westgrat','Westgrat','Vor dem Rückweg im ersten Licht.'),
    ]),
    ('Tour','Unterwegs mit der Spielkamera',[
        ('Tour-02','Bachlauf','02 · Am Schmelzbach. Der erste Kletterer steht schon am linken Ufer.'),
        ('Tour-03','Durchgang','03 · Im Glasfeld gehen wir unter dem Bogen durch.'),
        ('Tour-05','Zelt','05 · In der Roten Kanzel ist noch Tageslicht im Zelt.'),
        ('Tour-12','Sterne','12 · Am Glockenschacht sieht man die Spuren im Lichtkegel und die Sterne über dem Pass.'),
        ('Tour-24','Schlussanstieg','24 · Den letzten Anstieg sieht man erst hinter der Weißen Schneide.'),
        ('Tour-25','Gipfeltour','25 · Auf 7.486 Metern wird der Blick über die Gipfel frei.'),
        ('Tour-28','Nebeltour','28 · Am Hohlen Zahn verschwindet die Sicht auf dem Rückweg fast ganz.'),
        ('Tour-33','Seilschaft','33 · Zurück am Scherbengrund. Die andere Gruppe steht zwischen den Eiswänden.'),
        ('Tour-48','Heimweg','48 · Noch einmal am Schmelzbach. Der Blick geht jetzt talwärts, zwei Etappen vor dem Basislager.'),
    ]),
    ('Feldbuch','Die Karten und Entwürfe im Spiel',[
        ('Sektoren','Karte','Die Karte zeigt die Südwand vor dem Aufbruch. Tab blendet die ungefähren Korridore ein.'),
        ('Buch08','Atlas','Der Atlas im Spiel zeigt ein Konzeptbild des Blauen Tors und zehn Aufgaben.'),
        ('Buch21','Haltung','Entwurfsseite zur Körperhaltung in der Wand.'),
        ('Buch22','Werkzeuge','Entwurfsseite zu Eisgeräten und Handschuhen.'),
        ('Buch23','Stiefel','Entwurfsseite zu Stiefeln und Steigeisen.'),
        ('Buch24','Gepaeck','Entwurfsseite zum Expeditionsrucksack.'),
    ]),
]

def gallery(source, tour):
    required = [p for _, _, row in pages for p, _, _ in row]
    files = {p: (tour if p.startswith('Tour-') else source) / (p+'.png') for p in required}
    for name, path in files.items():
        with path.open('rb') as f:
            data=f.read(24)
        size=(1600,900) if name.startswith('Tour-') else (1920,1080)
        if not data.startswith(b'\x89PNG') or struct.unpack('>II',data[16:])!=size:
            raise ValueError(f'{size} game capture required for {name}')
    output.mkdir(exist_ok=True,parents=True)
    nav = " · ".join(f"[{key if i else 'Auswahl'}]({key}.md)" for i,(key,_,_) in enumerate(pages)).replace('[Hoehe]', '[Höhe]')
    for i,(key,title,images) in enumerate(pages):
        chunks = ['# SUMMIT WHITEOUT · '+title, '**Veyra 0.20**　/　Unreal Engine 5.6.1　/　Windows']
        if i==0:
            chunks.append('Vier Aufnahmen aus dem Spiel. Über die Links kommst du zu den einzelnen Etappen. Tippe ein Bild an, um es in voller Größe anzusehen.')
            chunks.append('**[Neun Bilder aus einer durchgehenden Tour](Tour.md)** · Hier siehst du die normale Perspektive vom ersten Gletscherbach bis zum Wiedersehen mit dem Bach auf dem Rückweg.')
        elif key=='Tour':
            chunks.append('Alle neun Bilder stammen aus demselben Durchlauf der Windows-Fassung mit 1.600 × 900 Pixeln. Ein Testspieler steuert die Figur automatisch. Die Nummern entsprechen der Reihenfolge auf dem Hin- und Rückweg. Die Kamera zeigt jeweils den Moment, in dem die Figur einen Wegpunkt erreicht.')
        elif i==len(pages)-1:
            chunks.append('Diese Aufnahmen zeigen die Benutzeroberfläche. Die eingeblendeten Illustrationen sind Entwürfe für die Spielwelt.')
        chunks.append(nav)
        for original,label,description in images:
            path=output/(label+'.png')
            shutil.copyfile(files[original],path)
            if files[original].read_bytes()!=path.read_bytes():
                raise ValueError(label)
            chunks += [f'[![{description}]({path.name})]({path.name})',description]
        nxt = pages[(i+1)%len(pages)]
        chunks += ['**[Weiter · '+nxt[1]+']('+nxt[0]+'.md)**',nav,
                   '[Entwürfe und 200 Aufgaben](../Atlas/README.md) · [Testprotokoll](../../Tools/Spieltest-020.md) · [Tasten](../../START.md)']
        if i==0:
            chunks.append('Die Kamera fährt für diese Auswahl festgelegte Stellen im laufenden Spiel an. Die Bilder stammen aus mehreren Durchläufen der Windows-Fassung. Die PNG-Dateien sind unverändert und messen 1.920 × 1.080 Pixel.')
        (output/(key+'.md')).write_text('\n\n'.join(chunks)+'\n',encoding='utf8')
    print(len(files),'verified original captures',len(pages),'chapters')

if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('checks',type=Path,help='SummitK2/Saved/K2Checks')
    parser.add_argument('--tour', type=Path, help='separate K2Checks directory for the rendered expedition')
    args=parser.parse_args()
    gallery(args.checks, args.tour or args.checks)

