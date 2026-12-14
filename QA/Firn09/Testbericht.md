# SUMMIT WHITEOUT · K2 · Testbericht 0.9

14. Dezember 2026 · Windows x64 · Unity 6000.7.0f1 · GeForce RTX 5070

[Spielstart und Steuerung](../../Spielstart.txt) · [Interaktiver Bildvergleich](Vergleich.html) · [Auszug aus den Protokollen](Ergebnisse.txt)

## Selbst ausprobieren

Drücke im Hauptmenü **F9**, halte **W** und **Umschalt** und laufe auf die Eisformationen zu. Auf die erste Warnung kannst du auf drei Arten reagieren. Lauf seitlich aus der Falllinie, bremse rechtzeitig ab oder halte **G**, bis die Brocken vorbei sind. Die Anzeige färbt sich nach 0,24 Sekunden in Deckung türkis. Beim nächsten Test kannst du geradeaus weitersprinten und die Unterschiede vergleichen. F9 verändert den Expeditionsstand nicht.

## Spiel und Technik

- Die Stiefel setzen nacheinander auf. Die Figur rollt beim Gehen ab, hebt beim Sprint beide Füße kurz vom Boden und neigt sich in die Kurve. Der Rucksack folgt etwas später. Der Fußkontakt löst Abdrücke und auf Schnee einen kleinen Sprühstoß aus.
- Zwei mit NumPy erzeugte Oberflächen ergänzen die vorhandenen Geländetexturen. Windrillen und Eisrisse wechseln mit der lokalen Schneedecke. Im Lager erzeugen kleine Schiefersplitter zusätzliches Relief. Sie haben keine eigenen Hindernisse für die Spielfigur.
- Der Eisabbruch beginnt an einem Eisgrat in der Nähe. Mit dem ersten Knacken wird die Falllinie festgelegt. Die Gruppe auf dem Gletscher reagiert ebenfalls. Die einzelnen Eisstücke springen mit vereinfachter Schwerkraft und Rückprall über das Gelände. Eine gemeinsame Trefferzone bestimmt die Folgen. Die Stücke sind keine einzeln bekletterbaren Hindernisse.
- Auf kleinen Steinen galt beim Weiterklettern im Steilhang eine zu enge Toleranz. Das konnte den Abstieg blockieren. Die Prüfung berücksichtigt nun die Höhe der Steinauflage. Auf schmalen Felsrippen prüft die Hand auch näher zur Körpermitte und schräg versetzte Griffe bei gleicher maximaler Reichweite.

## Durchgehende Tour

Der Windows-Player simulierte Gehen, Sprinten, Nachgreifen, Pausen und die Versorgung über die Spielsteuerung. Der Test lief beschleunigt. Der Aufstieg passierte ABC und Lager I bis IV. Nach dem Speichern am Gipfel lud ein zweiter Prozess denselben Stand und folgte der aufgezeichneten Spur bis zum Basislager.

| Test | Ergebnis |
| --- | --- |
| Export | 0 Fehler und 0 Warnungen im Unity-Buildbericht |
| Aufstieg | Gipfel erreicht, 9.767 m Weg, 1.101 Griffwechsel, 0 Stürze |
| Abstieg | Basislager erreicht, 0 übersprungene Wegpunkte, 0 Stürze, 0 Bergungen |
| Eisabbruch | 11 Ereignisse auf dem Hinweg und 12 auf dem Rückweg |

## Bilder und Ton

Der Vergleich enthält vier Paare aus dem Windows-Player vor und nach der Überarbeitung sowie [zehn Phasen der Beinbewegung](Schritt.png). Bei der [Aufnahme mit Warnung](Deckung.jpg) wurde die Oberfläche mit denselben Zeichenbefehlen auf eine separate Renderfläche ausgegeben. Die Spielfigur wurde für die Schnitte vom Lager zum Eisbruch und vom Eisbruch zum Gipfel neu platziert. Die automatisierte Tour lief separat.

Der lokale Film enthält 487 Bilder mit 1.440 × 810 Pixeln bei 30 Bildern pro Sekunde und 48-kHz-Stereoton. Die Aufnahme stammt aus dem Grafiktest vor den abschließenden Korrekturen an Steilhang und Handsuche. Blender hat Bildfolge und Spielton zu H.264 und AAC zusammengefügt. Der Bildtest hat in allen 487 Bildern Kontrast gemessen. Die Filmrate ist fest vorgegeben.

## Weitere Prüfungen

Alle 173 angelegten Gletscherspalten wurden mit 20, 30, 60, 90, 120 und 144 Simulationsschritten pro Sekunde geprüft. Die 1.038 Fälle mit insgesamt 421.459 Schritten blieben innerhalb der Grenzwerte für Durchdringung und Fallgeschwindigkeit. Es gab 1.030 Rückholungen und acht gestoppte Stürze. Die größte gemessene Durchdringung lag bei 2 mm.

Beim Start aus der Gletscherprobe löste normales Sprinten den Eisabbruch aus. Zusätzliche Tests prüften gezielt das Pausieren auf der Karte, Deckung, seitliches Ausweichen und den ungeschützten Treffer. Weitere Durchläufe prüften Leiter, Spaltensturz, Rückholung, Proviant, Zelt, Lagerausrüstung, Klettern, Abseilen und das erneute Laden der Tour.

Der separate Rendertest mit 120 Stichproben bei 2.560 × 1.440 Pixeln ergab im Mittel 6,69 ms, im Median 6,56 ms und am 95. Perzentil 7,67 ms. Das ist eine Messung auf einer Renderfläche. Sie belegt keine durchgehend erreichbare Vollbildrate.

## Grenzen der Prüfung

Die Tests liefen automatisiert auf dem Windows-Rechner. Sie decken eine vollständige Tour und gezielte Sonderfälle ab. Freie Routen, alle Kameraeinstellungen und Eingaben bei unterschiedlichen Bildraten können sich anders verhalten. Die Kletter- und Eismechanik ist für das Spiel entworfen.

Für die Version 0.9 gibt es eine eigene Speicherdatei K2-Field09.json. Beim ersten Fortsetzen kann das Spiel auf frühere Stände zurückgreifen. Die QA verwendet getrennte Dateien. Die Rückkehrprüfung nutzte einen neu gespeicherten 0.9-Stand. Eine ältere private Tour wurde nicht geladen.

