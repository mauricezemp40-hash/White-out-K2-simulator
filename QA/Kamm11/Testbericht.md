# SUMMIT WHITEOUT · K2 · 0.11

Windows x64 · Unity 6000.7.0f1 · URP · Blender 5.2.5 LTS · 14. Dezember 2026

[20 Ansichten mit 8 direkten Vergleichen](Gletscher.html) · [Testergebnisse](Ergebnisse.txt) · [Tasten](../../Spielstart.txt)

## Die neue Passage testen

Drücke im Hauptmenü **F11**. Vom Depot aus sind es knapp 44 Meter Luftlinie bis zum Funkgerät unter dem Eistor. Die Eiswand hat links und rechts eigene Kollisionsflächen. Beim ersten Probelauf versperrte ein älterer Eisblock den hinteren Ausgang. Der Generator hält jetzt den Durchgang frei. Die endgültige Testfigur ist vom Vorfeld bis mehr als elf Meter hinter die Mitte des Bogens gegangen.

Die Funkprobe läuft ohne Speichern. Der Test hat den Sender mit normalen Spielbefehlen erreicht, sich vom Gerät gelöst, es wieder übernommen, beide Frequenzen eingestellt und den Rückweg innerhalb des 95-Sekunden-Fensters abgeschlossen. Mit automatischer Steuerung dauerte der Lauf 20,23 Sekunden. Das ist keine Vorgabe für menschliche Spieler. Getrennte Prüfungen haben Kartenpause, Zeitablauf und Neustart abgedeckt.

## Ergebnisse im Windows-Player

Der Build endete mit null Fehlern und null Warnungen. Alle 15 automatisierten Läufe im Protokoll bestanden.

| Bereich | Ergebnis |
| --- | --- |
| Eistor und Funk | Durchquerung, zwei Kanäle, zeitbegrenzter Rückweg, Ziellinie am Depot und Neustart bestanden. |
| Leiter und Feld | 20 gemessene Kontakte. Die größte Abweichung entlang der Leiter betrug 0,36 mm zur Sprossenmitte. Gemessen wurde ein Punkt an der Stiefelsohle. Zelt, Sturz in eine offene Spalte und Bergung funktionierten. |
| Wetter | Fünf Vorschauen und Rückkehr zum laufenden Wetter. Bei derselben Querböe blieben mit G 100 Kraftpunkte, ohne G 88,75. Die normale Expedition sperrt die Vorschau. |
| Schnee und Eisbruch | Eisabbruch aus dem Lauf, rechtzeitige Deckung, Ausweichen, Treffer, Auflegen der Leiter und Stoppen nach dem Sprint geprüft. |
| Rettung | Zwei Zustiege ab dem Start. 140,1 m mit Leiter und 255,2 m über den westlichen Rand. 13 Züge mit einem provozierten Rutscher, 12 Züge mit rechtzeitiger Bremse. |
| Berg und Karte | Alle sechs Verbindungen zwischen den Lagerregionen, alle 18 Unterkünfte, Speichern und Laden im Testprofil, Kamera, Gipfelhöhe 8.611 m und Abseilen geprüft. |
| Durchgehender Aufstieg | 9.742 m auf der Testlinie, 1.105 Griffe und kein Sturz. |
| Abstieg | Aus dem gespeicherten Gipfelstand über die eigene Spur zurück zum Basislager. Keine Bergung, kein Sturz. Die Figur rastete nicht in jedem Lager. |
| Spaltenphysik | 173 Spalten bei jeweils 20, 30, 60, 90, 120 und 144 Simulationsschritten pro Sekunde. 1.038 Fälle mit 421.459 Schritten. Keine Verletzung der Testbedingungen. |
| Übungsgrat | 30 Wandtests mit unterschiedlichen Zeitschritten, acht bestiegene Felsen, Seilfang über der Kante und Rettung geprüft. |
| Aufnahme | Das Spiel hat die Funkmission vom Aufbruch bis zur Ankunft ohne Ortswechsel durch den Testcode aufgezeichnet. Vorher und nachher wechselt die Kamera per Schnitt zu anderen Orten am Berg. |

## Grafik und Ton

Die Messung über 120 Bilder in eine Rendertextur mit 2.560 × 1.440 Pixeln ergab 6,48 ms im Mittel, 6,62 ms Median und 7,06 ms beim 95. Perzentil. Für 0.10 lag der Median in diesem Test bei 4,56 ms. Die Grafik beansprucht mehr Rechenzeit. Die Werte decken keinen vollständigen Spieldurchlauf am Monitor ab.

Blender hat die 1.122 Originalbilder mit 1.440 × 810 Pixeln und den Spielton bei 48 kHz zu einer MP4 mit H.264 und AAC zusammengesetzt. Beim Export wies Blender auf drei Zugriffe auf Eigenschaften hin, die für Blender 6 zur Entfernung vorgesehen sind. Blender 5.2.5 hat die Datei wieder geöffnet und die Bildzahl bestätigt. Bei 30 Bildern pro Sekunde ergibt das rund 37,4 Sekunden. Die Aufnahme zeigt eine automatisch gesteuerte Runde.

## Grenzen und Wiederholung

Die Funkprobe, beide Zustiege zur Winde und die Wetterprobe wurden zusätzlich aus einem frisch entpackten Archiv ausgeführt. [Test-Paket.ps1](../../Test-Paket.ps1) wiederholt diese vier Tests mit der Windows-ZIP neben dem Projektverzeichnis.

Die Tests benutzen simulierte Eingaben. Physische Funktionstasten, persönliche Spielstände und das optionale Funkgerät während eines vollständigen normalen Aufstiegs wurden nicht separat betätigt. Die Ferneffekte an der Südwand gehören zur Kulisse. Das Eistor, die Spalten und der Funkauftrag sind für das Spiel gestaltet.
