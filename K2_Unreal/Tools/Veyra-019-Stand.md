# Veyra 0.19 · Was sich am Berg geändert hat

15. Dezember 2026 · Unreal Engine 5.6.1 · Win64 Development

[Zum Spielstart](../START.md) · [Die 50 Ziele im Wortlaut](Veyra-019-Auftrag.md) · [Alle Streckenmessungen](Veyra-Wege.md)

## In zwei Minuten an die Eiswand

1. Öffne das Hauptmenü und drücke **F3**. Am Blauen Tor wechselt **F** in die Wandansicht. Drücke beide Maustasten nacheinander kurz. Mit **Alt** und der jeweiligen Maustaste setzt du den linken und den rechten Fuß. Steige ein Stück mit **W**.
2. Setze nach, blicke nach unten und prüfe die Schuhe. Halte **D**, schwenke mit **Q** und Maus in die Außenansicht, lasse **Q** los und quere mit **A** zurück. Achte auf die Höhe im Vergleich zum ersten Stand.
3. Für die Sicherung im Spiel belaste das linke Gerät. Drücke **K**, drehe das Mausrad acht Schritte vorwärts und hänge mit **F** ein. Die Rücktaste löst einen Teststurz aus. Bei gespannter Leine kannst du pendeln und an einer erreichbaren Wand mit **F** wieder einsteigen.
4. Drücke **F9** an der Wand, ändere mit **T** die Lichtstimmung und verlasse die Vorschau mit **Esc**. Die ursprüngliche Tageszeit sollte wieder da sein.

## Was geprüft wurde

Die gepackte Windows-Version wurde in sechs getrennten Prüfläufen gestartet. Alle sechs Prozesse haben sich mit Code 0 beendet. In den Protokollen traten keine fehlgeschlagenen Prüfungen oder als Fehler gemeldeten Materialkompilierungen auf. Die Bildzeitmessung unten ist ein eigener siebter Lauf. Eine zusätzliche Aufnahme mit 267 Einzelbildern dient der Sichtkontrolle von drei kurzen Bewegungen. Nach einem seitlichen Blick an der Wand wurde der sichtbare Ärmelabschluss korrigiert und die Prüfserie wiederholt.

| Bereich | Erfolgreiche Prüfungen | Aussage |
| --- | ---: | --- |
| Veyra | 96 | Zustände und Bewegungen, darunter beidseitige Verletzungen, Behandlung, Speichern, Ausrüstung, Pendelbewegung, Kamerastopp und Schneetiefe |
| Wege | 90 | 25 Strecken aufwärts, 25 zurück, 40 Läufe auf Varianten. Der Westzahn kommt doppelt vor. Insgesamt 88 unterschiedliche gerichtete Verbindungen |
| Eingabe | 15 | Aus dem Menü über die simulierte Eingabeschnittstelle bis zum Klettern, Umschauen, Foto, Lichtvorschau und Abbruch einer Sicherung |
| Geometrie | 2 | Zwei Prüfstellen für Fernsicht und doppelte Flächen, Tal und Gipfel |
| Hauptmenü | 1 | Menü und Startansicht |
| Bisherige Eistests | 57 | Gegenprobe für vorhandene Mechaniken |
| Bisherige Routen | 18 | Gegenprobe für die übrigen Touren |
| **Summe** | **279** | **Protokollierte Erfolge, einschließlich Wiederholungen** |

Der Testcontroller bewegte die Figur auf dem Hauptweg rund **9,73 km hinauf** und **9,70 km hinab**. Er kann Zielpunkte ansteuern, Pausen vorsehen und gezielt Spielsituationen herstellen. Die Zeiten im Streckenprotokoll sind keine Prognose für einen Menschen. Eine von Hand gespielte, vollständige Expedition steht aus.

Beim automatisierten Eingabetest brachte W die Figur zuerst gut 26 cm nach oben. D bewegte sie anschließend 80,3 cm nach rechts und A um 89,6 cm zurück. Die Messung der festen Bewegungsdauer im Physiktest steht getrennt unter Punkt 02.

## Bildzeiten

Unter Windows 11 mit Ryzen 5 7600X und GeForce RTX 5070, Direct3D 12, **2560 × 1440** und 100 Prozent Renderauflösung. Die Messung erfolgte ohne sichtbares Fenster bei eingeschaltetem Rendering, ohne VSync, Ton und Bildschirmaufnahmen. Die Zeit zwischen zwei Bildern umfasst auch die Spielberechnung. Alle Werte nach der FPS-Spalte sind Millisekunden, außer der Anzahl langsamer Bilder.

| Szene | Bilder | FPS | Mittel | Median | P95 | P99 | Spitze | Über 16,67 ms | Spitze am Anfang |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Spiegelsee, zu Fuß | 701 | 116,63 | 8,574 | 8,566 | 9,646 | 9,921 | 10,650 | 0 | 160,931 |
| Blaues Tor, seitlich | 920 | 153,23 | 6,526 | 6,492 | 7,363 | 7,680 | 11,349 | 0 | 202,681 |
| Blaues Tor, Außenansicht | 826 | 137,55 | 7,270 | 7,223 | 8,425 | 8,810 | 9,225 | 0 | 8,934 |
| Gipfel, Rundblick | 829 | 137,88 | 7,253 | 7,170 | 8,315 | 8,750 | 9,695 | 0 | 247,410 |
| Hochlager, Sturm | 764 | 127,29 | 7,856 | 7,792 | 9,046 | 9,535 | 10,132 | 0 | 143,329 |
| Spiegelsee, Sprint | 2412 | 120,52 | 8,298 | 8,221 | 9,390 | 9,782 | 10,341 | 0 | 265,524 |

Insgesamt **6.452 Bilder mit rund 128,9 FPS** in den Messfenstern. Bei 0 von 6.452 Messwerten lag die Bildzeit über 16,67 ms. P95 bedeutet, dass 95 Prozent der Bilder ungefähr innerhalb dieser Zeit fertig waren. In den ersten fünf Szenen werden jeweils rund sechs Sekunden gemessen, beim Sprint rund zwanzig Sekunden und 73,36 m Ortsveränderung.

Beim Aufsetzen jeder Szene geht die erste Phase von 1,55 Sekunden Spielzeit getrennt in die letzte Spalte ein. Sie enthält künstliche Ortswechsel, bei denen Gelände erzeugt wird. Diese Spitzen sind spürbar. Vor der Optimierung betrug die längste Bildzeit beim Wechsel zur Wand 1.310,45 ms und während des Sprints 44,75 ms. Im ersten Durchgang mit wiederverwendetem Höhenfeld und schrittweiser Geländeaktualisierung waren es 206,70 und 14,33 ms. In der Tabelle steht der abschließende Durchlauf nach der Ärmelkorrektur. Die Messungen sind Momentaufnahmen. Zwischenspeicher, sichtbarer Fensterbetrieb, Ton, andere Einstellungen und längere Spielzeiten können das Ergebnis verändern. Durchgehend 60 FPS sind nicht garantiert.

## Stand zu jedem Punkt im Auftrag

„Neu“ kennzeichnet eine Funktion oder Gestaltung aus diesem Durchgang. „Erweitert“ bezeichnet bestehendes Verhalten mit ergänzter Umsetzung oder Prüfung. „Teilweise“ nennt die verbleibende Lücke. „Bestand“ bezeichnet weiter genutzte Funktionen. Die Angaben zur Bedienung und zu Verletzungen sind ausschließlich Spielregeln.


### Körper und Bewegung

| Nr. | Ziel | Stand | Beobachtung und Grenze |
| --- | --- | --- | --- |
| 01 | Der Blick auf den eigenen Körper | Neu | Beim Blick nach unten rückt die Kamera über den Gurt. Beide Knie, Stiefel und Steigeisen sind sichtbar. Sichtbarkeit und Bild „Stiefel“ geprüft. |
| 02 | Eine tatsächlich begehbare Querung | Neu | A und D folgen der Wandkontur mit wechselnden Kontakten. Je 1,56 m am Tor, vertikale Abweichung rund 1 cm pro Richtung. Scharfe Ecken und Wandenden begrenzen den Weg. |
| 03 | Arme mit fester Länge | Neu | Die Gelenkberechnung hält die Längen beider Arme fest. Der Test misst 34 und 31 cm pro Armsegmentpaar. Sehr weit entfernte Kontakte können optisch vom Griff abweichen. |
| 04 | Füße getrennt anheben und setzen | Neu | Jeder Fuß führt seinen eigenen Schritt aus. Mit Alt und der jeweiligen Maustaste kannst du ihn gezielt setzen. Seitlich wechseln die Füße automatisch. |
| 05 | Gewicht über die Hüfte verschieben | Neu | Das Becken folgt dem Standbein und entlastet die verletzte Seite. Der Rucksack folgt der Drehung verzögert. |
| 06 | Natürlich gebeugte Knie | Teilweise | Die Knie erhalten eine bevorzugte Beugerichtung und feste Segmentlängen. Für enge Winkel fehlt eine vollständige Prüfung gegen alle Kleidungsstücke. |
| 07 | Ausholen aus Schulter und Ellenbogen | Neu | Beim Aufziehen beugt sich der Ellenbogen, der Oberarm führt die Bewegung. Testbild „Hieb“ zeigt den angehobenen Arm. |
| 08 | Das Gerät aus dem Eis lösen | Neu | Beim erneuten Schlag bleibt die Spitze zunächst im Eis. Nach dem Entlasten folgen Herausziehen und Rückschwung. Beide Zustandswechsel und die Position der Spitze sind geprüft. |
| 09 | Erschöpfung an Bewegungen erkennen | Teilweise | Atmung und Belastung wirken auf die Haltung. Eigenständige Animationsfolgen für jede Stufe der Erschöpfung bleiben offen. |
| 10 | Ausstieg über eine Kante | Bestand | Der geführte Ausstieg über die Kante und der Wechsel zur Schulteransicht bleiben erhalten. Keine neue handanimierte Mantelbewegung. |

### Kamera

| Nr. | Ziel | Stand | Beobachtung und Grenze |
| --- | --- | --- | --- |
| 11 | Die Außenansicht an der Wand | Neu | Q halten und die Maus bewegen, um beide Füße und Arme an der Wand von außen zu betrachten. Im Tastentest geprüft. |
| 12 | Freie Sicht ohne Verlust der Richtung | Neu | Die Außenansicht hat eigene Winkel. Beim Loslassen kehrt der Blick zum bisherigen Ziel zurück. Die Prüfung vergleicht Richtung und Position. |
| 13 | Bewegung zwischen den Perspektiven | Neu | Die Entfernung zur Figur ändert sich beim Wechsel kontinuierlich. Direkt an Hindernissen darf die Kamera näher heranfahren. |
| 14 | Tiefe beim Blick nach unten | Neu | Die Abwärtsansicht gibt den Blick auf den eigenen Stand frei. Der Bildausschnitt hängt vom Winkel der Wand ab. |
| 15 | Höhe und räumliche Staffelung | Neu | Rückblicke zeigen gegenüberliegende Grate, Tal und ferne Gipfel. Die Rundumsicht ist am Talboden und am Gipfel geprüft. |
| 16 | Schutz vor Kameraüberschneidungen | Teilweise | Die Sichtlinie berücksichtigt Boden, Zelte und den Eisbereich. Für die Wand gibt es einen automatischen Test. Hauchdünne Vorsprünge bleiben ein Risiko. |
| 17 | Ein Bild von der eigenen Expedition | Neu | F9 stoppt das Einzelspiel für die Aufnahme. Maus, W/S, Mausrad und T steuern die Vorschau. Beim Verlassen werden Uhrzeit und Anzeigen wiederhergestellt. |

### Ausrüstung

| Nr. | Ziel | Stand | Beobachtung und Grenze |
| --- | --- | --- | --- |
| 18 | Silhouette der beiden Eisgeräte | Neu | Zwei verschiedenfarbige Geräte mit gebogenen Schäften und abgesetztem Kopf sind in der Hand und aus der Außenansicht sichtbar. |
| 19 | Metall aus der Nähe | Neu | Gezahnte Spitzen und kleine Befestigungen sind als Geometrie gezeichnet. Das Nahbild am Blauen Tor zeigt die Konturen vor hellem Eis. |
| 20 | Griff und Handposition | Neu | Die Hand umfasst einen abgesetzten Griff mit Auflage. Beim Lösen bewegt sich das Gerät mit der Hand. |
| 21 | Volumen der Expeditionshandschuhe | Neu | Die Handschuhe erhalten Volumen über Handrücken, Daumen und abgerundete Finger. Übergänge an den Ärmeln sind im Nahbild sichtbar. |
| 22 | Greifen und Öffnen | Teilweise | Die Finger reagieren gemeinsam auf die Haltung. Einzelne Fingergelenke haben keine frei berechnete Kontaktphysik. |
| 23 | Bewegliche Schlaufen und Kleinteile | Teilweise | Schlaufen und Zubehör schwingen mit der Pose. Eine eigene Seilsimulation pro Schlaufe fehlt. |
| 24 | Bergschuhe und Steigeisen | Neu | Farbige Gamaschen, Sohlen, Bügel und Zacken trennen Schuhe und Steigeisen. Prüfbar mit dem Blick nach unten am Tor. |
| 25 | Schnee auf der Kleidung | Neu | Stiefel und Kleidung sammeln im Schnee Belag. In ruhiger Witterung geht er zurück. Der Test wechselt von der Mulde zum Lager. |

### Sturz und Rückkehr

| Nr. | Ziel | Stand | Beobachtung und Grenze |
| --- | --- | --- | --- |
| 26 | Kollision entlang der ganzen Fallbahn | Teilweise | Die Sturzberechnung prüft die Wand in Teilschritten an zwei Rumpfhöhen. Ein Test erzeugt absichtlich einen seitlichen Anprall. Einzelne Finger und Gurtschlaufen haben keine eigene Kollision. |
| 27 | Drehung und Abfangen | Teilweise | Die Figur federt seitlich ab und behält Bewegung entlang der Fläche. Arme und Beine reagieren auf Sturz und Kontakt. Der Rumpf bleibt geführt. |
| 28 | Zug am Klettergurt | Erweitert | Die bestehende elastische Sicherung bremst den Fall. Der Test prüft Spannung und Hängen nach dem Fang. Bei Überlast können Sicherungen ausreißen. |
| 29 | Beherrschbares Pendeln | Neu | Mit WASD lässt sich der Schwung beeinflussen. Der Test lenkt nach rechts, bremst gegen und greift mit F wieder an die Wand. |
| 30 | Verletzungen nach Körperseite | Neu | Der Spielstand merkt sich die betroffene Seite. Beide Seiten werden durch getrennte Landungen getestet, rechts zusätzlich nach dem Laden. |
| 31 | Ein Fußbruch verändert das Gehen | Neu | Eine schwere Fußverletzung verkürzt den Schritt und sperrt den Sprint. Die Behandlung am Boden lindert den Effekt. Z im Zelt dient der Erholung. |
| 32 | Verletzter Fuß an der Eiswand | Neu | Der verletzte Fuß braucht länger zum Nachsetzen. Ein Test vergleicht die Zeit beider Schuhe direkt. |
| 33 | Die Rückkehr als Spielziel | Bestand | Der Gipfeleintrag und die Rückkehr zum Spiegelsee gehören zur bestehenden Tour. Eine gesonderte Rettungsmission für Verletzte ist offen. |
| 34 | Unterstützung durch Nina | Erweitert | Ninas Übergabe der Flasche wird mit Speichern, Laden, Entfernung und Rückgabe geprüft. Ein selbstständiger Abtransport des Spielers fehlt. |
| 35 | Das Ende eines schweren Sturzes | Teilweise | Die bestehende Sturzpose berücksichtigt die veränderte Bewegung. Eine neue vollständige Todesanimation und ein frei simulierter Körper fehlen. |

### Berg und Eis

| Nr. | Ziel | Stand | Beobachtung und Grenze |
| --- | --- | --- | --- |
| 36 | Eine glaubwürdige Fernsicht | Neu | Der Hintergrund verwendet angepasste Höhenfelder aus den vorhandenen Copernicus-Daten. Die Spielwelt bleibt die erfundene Veyra. |
| 37 | Die Entfernungen der Bergketten | Neu | Höhenstaffelung und Dunst trennen die Ketten. Die Prüfung findet in allen zwölf Blicksektoren Ferngelände. |
| 38 | Große Formen im Fels | Neu | Der Materialcode betont gerichtete Felsstrukturen, Bruchflächen und Schnee in Vertiefungen. Die Wandfarbe verändert sich mit der Beleuchtung. |
| 39 | Die Bewegung eines Gletschers sichtbar machen | Neu | Das Höhenfeld enthält Fließlinien und gestaffelte Bruchzonen. Der Gletscher verändert seine Masse während einer Partie nicht. |
| 40 | Gefrorene Wasserfälle und Eisbrüche | Teilweise | Eisrippen, hängende Spitzen und der Glasbogen brechen die Silhouette. An der Unterseite des Bogens gibt es keine Kletterkontakte. |
| 41 | Tiefe und Farbe im Eis | Neu | Dunkle Spalten, kühlere Kerne und hellere Kanten geben dem Eis Tiefe. Die Wirkung beruht auf Oberfläche und Beleuchtung. |
| 42 | Den Boden aus einem Meter Entfernung prüfen | Neu | Der Boden mischt große Materialfelder mit feiner Struktur. Die Schritte hinterlassen lokale Spuren. Die Übergänge sind stellenweise sichtbar. |
| 43 | Unterschiedlich tiefer Pulverschnee | Neu | In der geprüften Mulde erreicht die Schneedarstellung 52 cm. Die Stiefel sinken ein und werfen Schnee auf. Die ganze Landschaft wird dabei nicht dauerhaft umgeformt. |
| 44 | Verlässliche Grenzen der begehbaren Welt | Teilweise | Grobe Flächen unter Nahflächen werden ausgespart. Im Tal und am Gipfel fanden die Stichproben jeweils 49 Nahflächen und keine geprüften Doppelbelegungen. Das belegt keine lückenlose Kollision überall. |

### Wetter, Lager und Technik

| Nr. | Ziel | Stand | Beobachtung und Grenze |
| --- | --- | --- | --- |
| 45 | Licht mit erkennbarer Tageszeit | Neu | Tief stehendes Licht betont Gipfelkanten. Tageszeit und Wetter wirken auf Himmel und Gelände. Im Fotomodus lässt sich die Richtung des Lichts vergleichen. |
| 46 | Schneefahnen und Windrichtung | Teilweise | Fahnen, Schneeflug und Bewegung an der Kleidung greifen den Wind auf. Eine Strömungsberechnung um jeden Felsen fehlt. |
| 47 | Wolken unter dem Spieler und Whiteout | Neu | Die Wolkenschicht unter den Hochlagen und der Sturm verändern die Fernsicht. Die Lichtwirkung lässt sich mit den Aufnahmen aus dem Lager und von oben vergleichen. |
| 48 | Expeditionen mit einem erkennbaren Ziel | Teilweise | Zusätzliche Zelte, Schneewälle, Licht und kleine Handlungen der Seilschaften beleben die Lager. Andere Gruppen spielen lokale Szenen. Veyra hat keinen durchgehenden Mehrspielermodus. |
| 49 | Geräusche aus der Bewegung ableiten | Teilweise | Schritte und Werkzeuggeräusche sind an Material und Kontakt gebunden. Die Klänge bleiben synthetisch. Die automatisierten Tests liefen stumm, ein Hörvergleich ist offen. |
| 50 | Hohe Grafikqualität bei spielbarer Bildrate | Gemessen | Sechs Szenen mit 100 Prozent Renderauflösung geprüft. Das Höhenfeld bleibt beim Wechsel innerhalb der Veyra im Speicher. Beim Gehen entstehen entfernte Geländeabschnitte schrittweise. |

## Prüfläufe wiederholen

Starte die Programme aus der gepackten Entwicklungsfassung. Verwende für alle Durchläufe die gemeinsamen Parameter `-K2Probe -NoSound -NoVSync -ForceRes -windowed -unattended -NoSplash -RenderOffscreen`. Ergänze jeweils eine der folgenden Zeilen. Die Geometrieprüfung erzeugt gleichzeitig Vergleichsbilder in `SummitK2/Saved/K2Checks`. Die Programme schließen sich nach den jeweiligen Prüfungen selbst.

| Ziel | Weitere Parameter |
| --- | --- |
| Veyra und Strecken | `-nullrhi -K2VTest` |
| Menü | `-K2Front -ResX=1440 -ResY=810` |
| Geometrie und Bilder | `-K2Veyra -VDetail -ResX=1440 -ResY=810` |
| Eingabe | `-K2Front -VKeys -ResX=1440 -ResY=810` |
| Eistests | `-nullrhi -K2IceTest` |
| Routen | `-nullrhi -K2RouteTest` |
| Bildzeiten | `-K2Veyra -VPerf -ResX=2560 -ResY=1440 -ExecCmds="r.ScreenPercentage 100"` |

Die individuellen Schritte stehen im Quellprojekt in `Source/SummitK2/TraverseChecks.cpp` und `Probe.cpp`. Die bereitgestellten Referenzfotos dienten zur Gestaltung. Die ergänzten Spielbilder im Projekt stammen aus dem Windows-Build.
