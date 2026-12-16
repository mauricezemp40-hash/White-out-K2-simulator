# Spieltest · Veyra 0.20.0

16. Dezember 2026 · Unreal Engine 5.6.1 · Windows x64 Development · D3D12

[Aufnahmen aus dem Spiel](../SourceData/Aufnahmen/README.md) · [Laufende Tour](../SourceData/Aufnahmen/Tour.md) · [Anleitung](../START.md) · [Messwerte der einzelnen Wege](Veyra-Wege.md)

## Was sich im Spiel prüfen lässt

Im Hauptmenü bringt **F3** die Figur ans Blaue Tor. Probiere dort zuerst **F** und beide Maustasten. Setze die Steigeisen mit **Alt** und der jeweiligen Maustaste. Halte **Q** und drehe die Kamera zu den Füßen. Prüfe, ob du die beiden Eisgeräte auch beim Queren an der Farbe erkennst. Probiere auch einen Absprung mit **S + Leertaste** und zwei gesetzten Füßen. Der Test für einen abgefangenen Sturz setzt ein eingehängtes Seil voraus. **Rücktaste** löst die Kontakte.

Die Unterschiede auf dem Weg erkennt man am besten mit **F4** und der Kapitelwahl. Die Leiter und die Schneebrücke liegen auf Seite 04, der Eisturm auf 07, das Blaue Tor auf 08 und das Fahnenfeld auf 14. **F3** startet die jeweilige Übung. Dieselben Stellen lassen sich in der Expedition von unten und auf dem Rückweg von oben erreichen.

## Technische Abnahme

| Prüfung | Beobachtung im Windows-Build |
|---|---|
| Verpackung | BuildCookRun erfolgreich. Der Cook meldete 0 Fehler und 0 Warnungen. Start über die äußere SummitK2.exe und über die Spielbinärdatei geprüft. |
| Funktionsprüfungen | 146 bestandene Prüfungen. Enthalten sind die Zustandswechsel beim Loslassen, Abspringen, Pendeln, Abseilen, Verletzen, Bergen, Packen und Wiederladen. Manche prüfen dieselbe Funktion an mehreren Stellen. |
| Eingaben | 31 bestandene Schritte mit simulierten Tastendrücken und Maustasten. Menü, beide Hände und Füße, Querung in beide Richtungen, Außenblick, Fotomodus, Atlas, Karte, Pause, Sturz und diagonaler Absprung. |
| Geometrie | 13 Blender-Modelle vom Spiel gelesen. Der Test am Blauen Tor prüft 1.201 Querschnitte auf steiles Gelände. Zwei Panorama-Prüfungen erreichten alle zwölf Sektoren und fanden jeweils 49 nahe Objekte ohne gemeldete Überlappung. Der Test deckt keine beliebigen Kollisionen ab. |
| Tagesvarianten | 64 Bergtage × 90 Wegprüfungen ergeben 5.760 erfolgreiche Abschnitte. 50 pro Tag gehören zum Aufstieg und Rückweg. Hinzu kommen 40 separat geprüfte Verbindungen über die Varianten. Zusammen sind es 88 verschiedene gerichtete Verbindungen pro Tag, weil ein Abstecher am selben Punkt endet. |
| Länge | Auf der Hauptlinie lag die gemessene Bewegung je nach Bergtag zwischen 19.632,0 und 19.656,4 Metern für Hin- und Rückweg. Das sind Strecken des Testspielers, keine vorgeschriebene Lauflinie. |
| Weitere Durchläufe | Zwei beschleunigte Durchgänge ohne Bildausgabe erreichten das Tourende. Bergtag 2731 endete mit 93,00 Vitalität, Bergtag 9785 mit 28,54. |
| Atlas | Alle 24 Bilder wurden in Unreal geladen. 20 Kapitel mit insgesamt 200 Aufgaben und vier Ausrüstungsseiten. Mehrere Aufgaben verwenden dieselbe Mechanik oder dasselbe Ereignis. |
| Frühere K2-Modi | 57 Prüfungen im Klettertest und 18 im Routentest bestanden. |
| Lokales Archiv | CRC aller Dateien geprüft. Die entpackte Kopie bestand noch einmal die kurze Testreihe samt Eingaben, Grafikproben, Tour ohne Bildausgabe und K2. Die ZIP enthält keine Spielstände. |
| Audio | 15 neue, voneinander verschiedene Mono-Tondateien mit 44,1 kHz synthetisch erzeugt und auf Datenlänge und Spitzenpegel geprüft. Die automatisierten Durchläufe liefen ohne Ton. Hörtest und Mix im laufenden Spiel stehen aus. |

### Die Tour mit Bildausgabe

Der Testspieler hat in einer einzigen Sitzung alle 25 Etappen bis zum Gipfel und alle 25 Etappen zurück bewältigt. Die Spielkamera lief mit 1.600 × 900 Pixeln. Die Simulation verwendete sechs Physikschritte pro Bild und war auf maximal 300 Bilder je realer Sekunde begrenzt. Damit kann die Spielzeit deutlich schneller vergehen als die reale Zeit. Der Rechner brauchte rund 17,7 Minuten für 236.532 Bilder. Die Spiellogik erfasste 15.752,2 Sekunden, also rund 4 Stunden und 23 Minuten Bewegung, Pausen und Entscheidungen der Testfigur. Am Ziel blieben 93 Vitalität. Aus den 49 automatischen Zwischenaufnahmen sind [neun im Tourenkapitel](../SourceData/Aufnahmen/Tour.md) zu sehen.

## Bildrate der Windows-Fassung

GeForce RTX 5070, 2.560 × 1.440 Pixel, Screen Percentage 100, VSync aus. Der Durchlauf erfolgte mit Bildberechnung im Hintergrund und deaktivierter Audioausgabe. Der Rechner führte während dieser Messung nur eine Spielinstanz aus. Die Bildzeit ist die Zeit zwischen zwei Aufrufen der Prüflogik. Sie enthält auch Wartezeiten und ist kein isolierter GPU-Wert.

Über 8.673 Bilder und rund 66,1 Sekunden ergeben sich **131,3 FPS**. 11 Bilder (0,13 %) dauerten länger als 16,67 ms. Die 60 FPS sind ein Zielwert. Der Durchschnitt sagt wenig darüber aus, wie stark es beim Erscheinen neuer Inhalte kurz ruckeln kann.

| Szene | Bilder | FPS | p95 ms | p99 ms | Maximum ms | Über 16,67 ms | Laden max. ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| Aufbruch am Spiegelsee | 755 | 124,6 | 9,75 | 11,98 | 123,33 | 2 | 515,04 |
| Seitliches Queren am Eis | 926 | 154,1 | 7,98 | 8,88 | 25,88 | 2 | 437,33 |
| Außenkamera an der Wand | 786 | 130,8 | 9,34 | 10,94 | 14,32 | 0 | 12,43 |
| Rundblick am Gipfel | 901 | 150,1 | 7,79 | 10,31 | 14,56 | 0 | 499,26 |
| Windhafen im Sturm | 824 | 137,2 | 8,71 | 10,35 | 12,65 | 0 | 290,66 |
| Sprint mit nachgeladenem Gelände | 2.455 | 122,7 | 9,58 | 12,07 | 24,24 | 6 | 475,92 |
| Eisturm an der Unteren Walze | 974 | 122,0 | 9,12 | 9,73 | 10,38 | 0 | 258,62 |
| Schneebrett am Fahnenfeld | 1.052 | 131,8 | 8,24 | 8,51 | 26,84 | 1 | 272,60 |

Die beiden Perzentile zeigen, unter welcher Zeit 95 bzw. 99 Prozent der Bilder lagen. Nach jedem erzwungenen Ortswechsel stehen die ersten 1,55 Sekunden separat in der letzten Spalte. Sie sind aus den übrigen Messwerten herausgerechnet. Beim Sprint umfasst die Messung danach rund 20 Sekunden. Spitzen während des Laufens bleiben enthalten. Die Durchschnittswerte gelten nur für diese Szenen auf diesem Rechner.

### Zweite Messung und Schneebrett

Der zweite Lauf mit derselben Fassung erreichte über 9.064 Bilder 137,3 FPS. Beim Sprint lag ein Bild bei 17,5 ms und beim Schneebrett eines bei 27,7 ms. Die längste Ladephase für ein einzelnes Bild beim direkten Wechsel lag im ersten Durchgang bei 515 ms und im zweiten bei 319 ms. Der erste Start kann beim Vorbereiten der Grafik zusätzlich stocken.

In der vorherigen Testfassung lag das längste Bild der Schneebrettszene bei 72,0 bzw. 72,2 ms. Zuvor wurde beim Stillstand der Lawine das komplette betroffene Gelände auf einmal neu berechnet. Die Windows-Fassung bereitet jetzt während der Bewegung jeweils ein Geländestück vor und übergibt alle gemeinsam beim Stillstand. Bei beiden Läufen waren neun von neun Stücken rechtzeitig fertig. Die Spitzen in dieser Szene sanken auf 26,8 und 27,7 ms. Damit bleibt noch ein kurzer Ruckler messbar.

## Test wiederholen

Für das Bauen ist die lokale Werkzeugkette von Unreal 5.6.1 erforderlich. Aus dem Projektordner `K2_Unreal` in PowerShell zuerst `./Tools/BuildWindows.ps1` starten. Das Skript erstellt standardmäßig `Saved/Distribution/Windows`. Ein neuer, leerer Protokollordner pro Aufruf hält die Ergebnisse getrennt.

```powershell
python Tools/verify020.py Saved/ProbeKurz --launch Saved/Distribution/Windows --fast
python Tools/verify020.py Saved/ProbeLang --launch Saved/Distribution/Windows
python Tools/verify020.py Saved/ProbeLang
```

Der erste Befehl führt die kurze Reihe aus. Der zweite ergänzt die 64 Bergtage, einen weiteren simulierten Aufstieg, den gerenderten Durchlauf und die acht Messszenen. Der dritte wertet die vorhandenen Protokolle erneut aus. Der Test benötigt Python ab 3.9 und den vollständigen Quellordner mit Galerie und Audiodaten. Die PNG-Aufnahmen der Spielinstanz landen unter `SummitK2/Saved/K2Checks` im verwendeten Paket. Die QA-Schalter sind für die Entwicklungsfassung vorgesehen.

## Grenzen

Die Prüfung steuert die Figur mit programmierten Eingaben und bekannten Zwischenzielen. Sie misst die Erreichbarkeit. Ob ein Spieler im Whiteout die richtige Querung findet, lässt sich damit nicht entscheiden. Die gerenderten Bilder sind unveränderte Aufnahmen des Spiels. Das Feldbuch enthält zusätzlich als Entwürfe gekennzeichnete Illustrationen. Einige Felsen und die Figur sind noch stilisiert. Die fernen Ketten verwenden eine Panoramakulisse. Die Veyra spielt sich solo oder mit einer computergesteuerten Begleiterin. Ein Test mit einem zweiten PC im LAN fand nicht statt.

