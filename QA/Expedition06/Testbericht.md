# SUMMIT WHITEOUT 0.6 · Windows-Prüfbericht

## Was getestet wurde

Der Windows-Player läuft mit Unity 6000.7.0f1 und URP über Direct3D 12 auf einer GeForce RTX 5070. Die Prüfungen steuern die spielbare Figur über dieselben Befehle wie die Eingabeverarbeitung. Es gab keinen menschlichen Komplettdurchlauf. Der Build meldete null Fehler und null Warnungen. Die letzten Änderungen am Testprogramm betreffen den zeitlich synchronisierten Lauf, die Wiederaufnahme der Aufnahme und den Besuch des vorgeschobenen Lagers auf dem Rückweg. Das vollständige normale Spiel wird unabhängig von den Testoptionen gestartet.

## Route

Der aufeinanderfolgende Aufstieg beginnt im Basislager. Die Teststeuerung liest Geländehöhen und Hindernisse, läuft, klettert, greift abwechselnd, rastet, isst und nutzt Sauerstoff. Die Figur wird dabei nicht versetzt. Der Test erfasst das Erreichen des Gipfelbereichs innerhalb von 34 Metern um die Zielkoordinate. Die Route bleibt im Spiel frei wählbar.

| Station | Laufende Strecke | Simulierte aktive Zeit | Griffwechsel |
| --- | ---: | ---: | ---: |
| ABC | 4.283 m | 13 min 28 s | 0 |
| I | 5.494 m | 22 min 02 s | 95 |
| II | 6.347 m | 33 min 58 s | 322 |
| III | 7.230 m | 47 min 39 s | 537 |
| IV | 8.224 m | 67 min 15 s | 918 |
| Gipfelbereich | 9.561 m | 80 min 08 s | 1.074 |

Die Werte stammen aus [Tour.log](Tour.log). Die Zeit im Zelt verändert die Tageszeit, sie wird nicht als aktive Gehzeit gezählt. [Gletscher.log](Gletscher.log) prüft den Zustieg zusätzlich separat. [Spur auf der Karte](Spur.png)

Für die Gegenrichtung startet ein neuer Windows-Prozess mit dem gespeicherten Gipfelstand. Die Steuerung folgt den beim Aufstieg gespeicherten Punkten. Sie erreichte alle fünf Zwischenlager und das Basislager ohne Sturz oder Rücksetzung. Mit dem gespeicherten Aufstieg betrug die simulierte aktive Zeit 2 Stunden, 47 Minuten und 47 Sekunden. [Rückweg](Abstieg.log) · [Ankunft](Rueckkehr.png)

## Physik und Spielzustand

| Prüfung | Ergebnis |
| --- | --- |
| [Zelt, Ausrüstung und Versorgung](Field.log) | Innenansicht, Polar-Ausrüstung, Rast, Werkzeug, Essen, Sauerstoff, Rettung und Auffüllen bestanden |
| [Spalte und Leiter](Leiter.png) | 13,51 m Tiefe in der Mitte des Testquerschnitts. Geprüfte Querung mit G und W ohne Rücksetzung |
| [Freier Sturz](Field.log) | Separater Fall über einer 19,14 m tiefen Stelle. 18,80 m/s höchster Abwärtswert, Rückkehr zum letzten Stand |
| [Spaltenserie](Labor.log) | Alle 156 Spalten bei 20, 30, 60, 90, 120 und 144 Physikschritten pro Sekunde. 936 Fälle mit insgesamt 380.547 Schritten. Größte gemessene Abweichung unter die Oberfläche 0,002 m |
| [Funk und Pausen](Labor.log) | Fünf Meldungen, Proviant in der Wand erst nach einer stabilen Rast. Diese Einzeltests setzen definierte Ausgangspositionen |
| [Karte und Speicherstand](Nord.log) | Zoomen, Verschieben, Setzen und Löschen der Marke, Laden mit Peilung und Spur, Gipfelbericht, Kletter- und Abseilprobe bestanden |
| [Fels und Stürze](Frei.log) | Acht von acht geprüften Felsen im Übungsgelände erklettert, Sturz am Seil abgefangen |
| [Schrittweite](Tritte.log) | 30 Auf- und Abstiegsprüfungen am Übungsgrat bei fünf verschiedenen Zeitschritten |
| [Seilschaft](GratPlayer.log) | Rundwege, Partnerin, Sicherung, Speichern und Laden auf dem Übungsgrat |
| [Schrittbilder](Schritt.png) | Oben Gehen, unten Sprint. Fünf Einzelbilder je Reihe aus der Spielkamera mit seitlicher Prüfposition |

Die Spaltenreihe enthält absichtliche Stürze. Eine Rücksetzung nach einem harten Aufprall ist bei diesen Einzeltests vorgesehen. Die Serien prüfen ausgewählte Zustände und keine beliebigen Kombinationen sämtlicher Eingaben.

## Dauertest

Die zeitlich verteilte Wiederholung aller 936 Spaltenfälle in einer separaten Windows-Testkopie lief 4.823,63 Sekunden. Dabei wurden 380.547 Schritte ausgewertet. 928 absichtliche Stürze führten zu einer Rücksetzung und acht endeten ohne Rücksetzung. In keinem Fall wurden die Prüfgrenzen überschritten. Der größte Messwert unter der Oberfläche lag bei 0,002 m. [Dauerlauf](Dauerlauf.log)

## Bild und Modelle

[Blender 5.2.5 LTS](Blender.log) hat zwölf Schieferkörper mit zwei Detailstufen erzeugt. Beim Export müssen die Kanten jeweils genau zwei Dreiecke verbinden. Unity verwendet 5.347 Exemplare dieser Bibliothek. Das Höhenraster stimmt an den 99.532 ursprünglichen Abtastpunkten mit der Eingangsmessung überein. Felsgruppen, Spalten, Schneeauflagen und Lager sind Spielgestaltung. [Datengrundlage](../../Notices/K2_DATEN.md)

Für den Blendschutz wurde der Helligkeitswert der gespeicherten RGB-Bilder mit den Gewichten 0,2126, 0,7152 und 0,0722 ausgewertet. Im [Schneefeld](Firn.png) lag der Median bei 175 von 255, bei [maximalem Blendschutz](FirnDunkel.png) bei 149. Die Werte beurteilen die Bilddatei. Monitorhelligkeit und persönliches Empfinden können abweichen.

Bei 120 Einzelmessungen auf einer Rendertextur mit 2560 × 1440 Pixeln betrugen der Median 4,27 ms und das 95. Perzentil 5,46 ms. Der Test im Hintergrund erfasst weder die normale Bildschirmausgabe noch einen vollständigen Lauf mit allen Anzeigen. Er belegt keine durchgängigen 60 FPS.

[Start](01-Start.png) · [Schiefer](Schiefer.png) · [Zelt](Biwak.png) · [Ausblick](Ausblick.png) · [Nacht](Nacht.png) · [Sturm](Sturm.png)

Die Bilder stammen aus dem Windows-Player. Die Karte, die Instrumente und das Zeltmenü werden bei verdeckter Ausführung aus den Bedienelementen für die Testkamera rekonstruiert. Die Instrumentenprobe umfasst nur das zusätzliche Expeditionspanel. Die Partnerin ist eine lokale Spielfigur. Die K2-Tour ist eine Spielsimulation, keine Navigationshilfe für den echten Berg.

## Aufnahme des Aufstiegs

Der Windows-Player zeichnet im Testmodus alle acht Spielsekunden die Kamerasicht auf. Es handelt sich um einen automatisierten Test mit 20 Eingabeschritten pro Sekunde. Die Figurensteuerung und die Landschaft entsprechen dem Spiel. Die Kamera wird im Hintergrund für den Test separat gerendert.

Bei der ersten Echtzeitaufnahme verweigerte Windows nach Bild 277 das Überschreiben einer zusätzlichen Kontrollaufnahme im Projektordner. Die ersten 36 Minuten und 56 Sekunden blieben erhalten. Das Testprogramm konnte die erste Bildfolge in einem separaten temporären Verzeichnis verwenden und den Eingabeverlauf bis zum selben Simulationsschritt beschleunigt wiederholen. Die zweite Bildfolge beginnt mit Bild 278. Es war kein ununterbrochener Prozess. Die separate beschleunigte Prüfung des gesamten Aufstiegs lief in einem Prozess durch. [Erster Abschnitt](Echtzeit-Teil1.log) · [Wiederaufnahme](Echtzeit.log)

Die wiederaufgenommene Prüfung lief noch 2.591,94 Sekunden in Echtzeit. Der Gipfel wurde mit 9.561 Metern Wegstrecke, 1.074 Griffwechseln und null Rücksetzungen erreicht. Die Bildfolge umfasst 601 Aufnahmen. Blender prüfte nach dem Export die Bildzahl und die Auflösung des MP4 mit 1440 × 810 Pixeln bei 24 Bildern pro Sekunde. Die etwa 25 Sekunden lange Aufnahme ist stumm. Die letzten Abschnitte spielen nachts. Die Teststeuerung ließ die Stirnlampe aus. Im Spiel schaltet L sie ein.

Die Testkopien nutzten eigene Dateien. Das Überschreiben zusätzlicher Testbilder im Projektverzeichnis war beim ersten Wiederanlauf ebenfalls blockiert. Die endgültige Fortsetzung in einem leeren Testverzeichnis und die dortigen Schreibvorgänge funktionierten. Der Export des Spiels enthält keine Testaufnahmen oder Testspielstände.

