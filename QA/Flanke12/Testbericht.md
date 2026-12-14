# K2 · Lager I und freies Klettern · 0.12.1

[Sechs Aufnahmen aus dem Windows-Spiel](Lager.html) · [Messwerte](Ergebnisse.txt) · [Steuerung](../../Spielstart.txt)

## Selbst ausprobieren

Drücke im Hauptmenü **F5**. Du startest an der Zeltterrasse auf 6.006 m. Amina steht zwischen dem orangefarbenen und dem roten Zelt. **K** gibt dir heißen Tee, füllt Wärme und Kraft auf und erhöht dein Gehtempo für zwei Minuten um 20 Prozent. Drücke noch einmal K für einen Tipp. Im Basislager, im vorgeschobenen Lager und in den vier Hochlagern gibt es je eine Portion pro Tour.

Laufe links oder rechts um das mittlere Zelt herum. Halte **W** in Richtung Steilhang. An einer Wand kannst du auch mit **F** greifen. Drücke **A** oder **D**, um um eine Kante zu klettern. An einem erreichbaren Absatz steigt die Figur mit **W** hinauf. **G** schont die Kraft. Wenn die Figur erschöpft ist, ruht sie kurz am Fels. **F** löst den Halt. Bei einem tatsächlichen Absturz kann **G** helfen, einen erreichbaren Griff zu fassen.

Der Teststart verwendet K2-Camp1-Test12.json und startet bei jedem Aufruf neu. Die normale Expedition speichert in K2-Field12.json. Stände aus 0.11 bleiben getrennt.

## Was gemessen wurde

Die Tests verwenden Unity 6000.7.0f1 und den Windows-Player. Eine Teststeuerung sendet dieselben Bewegungsbefehle wie die Tasten und Maus. Die kurzen Einzeltests beginnen an definierten Punkten, bei den Langstreckentests folgt die Figur der Testlinie selbstständig. Aufnahmen im Stapelbetrieb verwenden die Spielkamera. Die Anzeigen werden für die Bilder auf einer separaten Fläche gezeichnet.

| Prüfung | Ergebnis |
| --- | --- |
| Acht Meter hohe Testwand | Bei 30, 60 und 120 Simulationsschritten pro Sekunde in allen neun Kombinationen geschafft. W allein benötigte rund 11,3 Sekunden, mit Klick rund 9,2 bis 9,4 Sekunden. Die Kraft wurde dabei absichtlich fast geleert. |
| Geneigter Block | An einem 58-Grad-Block gelang der Aufstieg bei allen drei Schrittfrequenzen. |
| Außenkanten | Auf beiden Seiten der Wand um 90 Grad gequert und den Halt behalten. |
| Tritt und Ausstieg | 16,4 Zentimeter hohe Stufe in beiden Richtungen ohne Flugphase passiert. Auch der einzelne Stein, an dem der erste Rückweg hängen blieb, ist separat geprüft. |
| Hang über Lager I | 70 simulierte Sekunden mit W und Sprint, ohne manuellen Griff. Die Figur gewann 50,6 Höhenmeter mit 25 automatischen Griffen. |
| Aufstieg zum Gipfel | 9.779 Meter Wegstrecke ab Basislager, 1.250 Griffe und kein Sturz auf der Testlinie. |
| Rückweg | Vom gespeicherten Gipfelstand zurück ins Basislager. Die Testfigur folgte ihrer eigenen Spur ohne Sturz oder Bergung. |
| Sturz und Vitalität | Aus 11 Metern folgte die Rückkehr zum letzten Stand. Aus 32 Metern lief die Sterbeanimation. Bei null Vitalität knickt die Figur ein, der Körper sinkt ab und die Rückkehr ins Lager folgt. Speichern während der Szene ist gesperrt. Enter kürzt sie nach dem ersten Aufprall ab. |
| Gletscherspalten | 173 Spalten bei 20, 30, 60, 90, 120 und 144 Simulationsschritten pro Sekunde. 1.038 Fälle mit 603.938 Schritten ohne Überschreitung der Prüfgrenzen. |
| Entpacktes Windows-Paket | Klettern, Funk im Eistor, Wetter, Spaltenrettung mit Leiter und westliche Umgehung bestanden. |

## Grenzen

Die Kletterhilfe sucht an der tatsächlichen Kollisionsfläche und nutzt auch tiefe Tritte. Wo eine Wand endet, eine breite Spalte beginnt oder ein Dach weit übersteht, bleibt ein Umweg oder Abseilen nötig. Die neue Griffhilfe gilt für den K2. Der Übungsgrat verwendet eigene Regeln. Die Sturzbewegung ist prozedural animiert. Auf unebenen Flächen können Hände, Kleidung und Gepäck in den Schnee eintauchen. Die Tests decken ausgewählte Routen und Fälle ab. Sie können weder jede Geometrie der offenen Welt noch die Bedienung durch einen Menschen abdecken.
