# Der erste Grat · Testbericht Windows 0.2

Stand vom 13. Dezember 2026, direkt aus dem bestehenden Unity-Projekt SummitWhiteout. Die Szene Assets/Scenes/Etappe01.unity bedient beide Spielmodi. Windows x86-64, Mono, Unity 6000.7.0f1, URP 17.7.0, Input System 6.7.0. Der Editor meldete beim Export null Buildfehler und null Buildwarnungen.

[Vorher und nachher ansehen](Vergleich.html) · [Bedienung](../../Spielstart.txt) · [Zeitprotokoll](Arbeitsprotokoll.txt)

## Start aus dem Archiv

Die Windows-ZIP enthält 196 Dateien. Die CRC-Prüfung war fehlerfrei. Nach dem Entpacken entsprach der SHA-256-Wert der EXE dem Original. Die frisch entpackte Version öffnete ohne Testparameter das Hauptmenü. Ein Klick auf **DEN GRAT STARTEN** lud die Szene mit beiden Figuren in 3,125 s laut Player.log. Gehen und Blickwechsel waren im Spielfenster sichtbar. Die über Windows ferngesteuerten Tasten Enter und Esc bewirkten bei dieser Prüfung keinen sichtbaren Wechsel. Der Test der Bildschirmsteuerung endete bei Übernahme des Fensters durch den Benutzer. Die separaten Input-System-Tests sind unten aufgeführt.

Das Video enthält 1.486 Bilder mit 1440 × 810 Pixeln bei 30 Bildern pro Sekunde. Die aufgezeichnete Stereospur hat 48 kHz und dauert 49,536 s. Blender 5.2.5 hat die MP4 nach dem Export wieder eingelesen und die Bildzahl bestätigt.

## Vier vollständige Runden

Im separat gestarteten Windows-Player führt der Test die Figur über die Bewegungs- und Kletterbefehle vom Lager zum Zelt und zurück. Die Steuerung kennt den Verlauf der Spur. Ein Schritt entspricht 40 ms simulierter Zeit. Der Test setzt keine Position zwischen Start und Ankunft außer beim absichtlichen Laden des gespeicherten Standes am Testzelt.

| Hinweg | Rückweg | Begleitung | Am Zelt | Simulierte Zeit | Gesetzte Hände | Fehlgriffe |
|---|---|---|---|---:|---:|---:|
| Eis | Fels | Nina | Gespeichert | 6 min 14,9 s | 72 | 1 |
| Fels | Eis | Solo | Gespeichert und geladen | 5 min 56,7 s | 52 | 0 |
| Fels | Eis | Nina | Gespeichert und geladen | 5 min 57,6 s | 52 | 0 |
| Eis | Fels | Solo | Gespeichert | 6 min 14,0 s | 72 | 1 |

Der Fehlgriff im Eis ist beabsichtigt. Das linke Gerät bleibt gesetzt, während das rechte ausbricht. Danach geht es seitlich weiter. Der andere Aufstieg prüft das Felsband und den Abstieg über beide Eisstufen. Die Auswertung im Spiel zählt die aktive Spielzeit ohne das Pausenmenü. Wie lange die erste freie Erkundung dauert, ist offen. Das Ziel von acht bis fünfzehn Minuten wurde nicht mit menschlichen Spielern vermessen.

## Einzelprüfungen

Für gezielte Tests beginnen die Figuren an den jeweiligen Stellen. Die Seil- und Rutschprobe ist im Spiel abseits der Hauptspur am blauen Rand neben dem oberen Stand erreichbar.

| Prüfung | Ergebnis |
|---|---|
| Klettern | 30 von 30 Auf- und Abstiegen bei 20, 30, 60, 90 und 144 Simulationsschritten je Sekunde. Für ruhende Kontaktpunkte lag die gemessene Abweichung unter 1 mm. |
| Griffwechsel | W und S ohne zwei Kontakte gesperrt. Seitliches Versetzen, Ermüdung, Erholung, Abbruch, Schulterwechsel und bestätigter Ausstieg bestanden. |
| Verbindung | Ablehnung, Zeitablauf, Annehmen, Warten, Folgen, Lösen auf Schnee und vorgemerktes Lösen unter Zug bestanden. Beim Zugtest erreichte die Seillänge 8,001 m. |
| Umlenkung | Über die Eiskante 6,68 m mit einer Umlenkung. Auf freier Fläche löste sie sich wieder. |
| Rutschen | Frühes G begrenzte die Bewegung auf 0,33 m, automatischer Halt mit Nina auf 2,02 m. Solo erreichte die Figur nach 4,39 m die Auffangmulde. |
| Rollenwechsel | Ninas Rutschweg mit früher Hilfe 0,41 m, mit automatischem Halt 2,16 m. Beide Male gelang die Rückkehr. |
| Kamera | Der Oberkörper lag in allen 36.622 Simulationsschritten der vier Runden im Sichtfeld. Kein Geländetreffer auf der geprüften Sichtlinie. Der größte Kameraweg pro Schritt sank von 14,14 auf 2,20 m. |
| Eingabe | Virtuelle Unity-Tastatur und -Maus für Gehen, Lampe, Schulter, Nahsicht, Anfrage, Lösen und beide Geräte. Zusatztasten und abwechselnder Einhandmodus geprüft. |
| Lange Etappe | Beide Wege mit Leiter, Laden, Umkehr und gesichertem Sturz im bisherigen Test bestanden. Gesamtzeiten 53 min 46 s und 55 min 20 s simuliert. |

## Grafik und Leistung

Die Figur füllt im Lager rund 18 %, an der Gabelung 23 %, auf dem Felsband 27 % und beim Greifen 36 % der Bildhöhe. Der Aufbau des Grats im Haupttest dauerte etwa drei Sekunden. Das misst den Szenenaufbau ab Auswahl im Menü, ohne den Start von Windows, Unity-Logo oder die Verweildauer im Menü.

RTX 5070, Ryzen 5 7600X, Direct3D 12, 2560 × 1440. Im Profiltest wurde das reguläre Limit von 90 Bildern pro Sekunde ausgeschaltet. Kurze Stichproben ohne Aussage zur Mindestleistung über die gesamte Runde.

| Position | Bilder | Median | 95. Perzentil | Bilder/s im Mittel |
|---|---:|---:|---:|---:|
| Lager | 196 | 7,30 ms | 9,39 ms | 136,5 |
| Gabelung | 184 | 6,79 ms | 9,11 ms | 143,5 |
| Felsband | 185 | 5,27 ms | 7,95 ms | 180,4 |
| Wand | 184 | 4,57 ms | 6,25 ms | 214,6 |

Weitere Fensterformate an der Wand waren 1280 × 800, 1600 × 700 und 960 × 540. Die Griffe blieben beim Wechsel gesetzt. Das Direct3D-Protokoll enthält einen Hinweis zur nicht verfügbaren Info-Queue. Der Player hat die Bilder ausgegeben und alle Tests abgeschlossen.

## Reproduktion

Die EXE im benachbarten Windows-Ordner mit `-screen-fullscreen 0 -screen-width 1440 -screen-height 810` und jeweils einer der folgenden Varianten starten. Für das Profil 2560 × 1440 wählen. Mit `-logFile` und einem absoluten Dateinamen lässt sich die Ausgabe sichern.

| Variante | Protokoll |
|---|---|
| `--grat-test --grat-team` | [Vier Runden und Einzeltests](GratPlayer.log) |
| `--grat-delta` | [Zeitschritte und Kletterkontakte](Tritte.log) |
| `--grat-profile` | [Leistung und Eingabe](Profil.log) |
| `--whiteout-qa` | [Lange Etappe](Etappe.log) |
| `--grat-film` | [Aufnahme](Film.log) |

Der Film setzt einzelne Szenen aus dem Player zusammen. Zwischen den Szenen wurden gezielt Ausgangspositionen gesetzt. RidgeFilm.cs verwendet die Spielkamera und den Unity-Ton. Art/Film.py verbindet die Bilder mit der Tonspur in Blender. Der Videoclip zeigt Auszüge, die vier Runden sind separat protokolliert.

## Bekannte Grenzen

- Nina ist eine lokale Trainingspartnerin. Ihre Bewegungen folgen einer vereinfachten Spur der ersten Figur. Gelegentliche Überschneidungen von Stoff, Rucksack, Seil oder Fels sind möglich.
- Die Sichtprüfung erfasst einen Punkt am Oberkörper und prüft Kollisionen mit der Spielumgebung. Sie sagt wenig über die Sichtbarkeit einzelner Finger, Schuhspitzen und frei gewählte extreme Kamerawinkel aus.
- Felsflächen und entfernte Bergkämme wirken stellenweise kantig. Die höchste Detailstufe konzentriert sich auf den begehbaren Abschnitt. Nur die vorgesehenen drei Stufen sind kletterbar.
- Das Testzelt markiert den Wendepunkt dieser Probe. Der weitere Aufstieg über die Hochlager zum Gipfel und Online-Koop sind nicht umgesetzt. Das Spiel ist keine Anleitung zum Bergsteigen.
