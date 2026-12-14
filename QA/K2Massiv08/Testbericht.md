# SUMMIT WHITEOUT · K2 0.8

Windows x64, Unity 6000.7.0f1, GeForce RTX 5070, Direct3D 12. Letzter Test am 14. Dezember 2026.

[Vergleich mit 0.7](Vergleich.html) · [Basislager mit F6](Gipfelblick.png) · [Gletscher](Gletscher.png) · [Gipfel](Gipfel.png)

## Spieltests

| Test im Windows-Player | Ergebnis |
| --- | --- |
| Export | Erfolgreich. Der Build-Bericht enthält 0 Fehler und 0 Warnungen. |
| Basislager bis zum Gipfel | 9.765 m Lauf- und Kletterstrecke, 1.095 Griffe, 0 Stürze. Die Simulation erreichte nach 4.886,9 s die Gipfelzone auf 8.610,62 m. |
| Rückkehr | Der Test lud den Gipfelstand mit 799 Wegpunkten und erreichte alle fünf Zwischenlager und das Basislager. Der Zähler stand bei 0 Stürzen und 0 Bergungen. |
| Gletscher | Spalte mit Leiter überquert, gesonderter Teststurz in eine offene Spalte und Bergung erfolgreich. |
| Klettern | Steile Flanke erkannt, mit Eisgeräten 5,73 m aufgestiegen und 3,45 m abgeseilt. |
| Seilschaft, Lager und Karte | Anseilen, Lösen, Zelt, Proviant, Flasche, Rast, Zoomen, Markieren, Speichern und Laden bestanden. |
| Kamera und Höhe | Gipfelblick und Rückkehr zur ursprünglichen Blickrichtung bestanden. Die Kollisionsfläche am Gipfelpunkt liegt auf 8.611 m. |

## Was die Tests zeigen

Die Aufstiegs- und Rückkehrtests speisen Steuerbefehle in die Spiellogik ein. Die Zeiten sind simulierte Spielzeit. Für die Einzelbilder wird die Kamera gezielt zu einem Standort gesetzt. Der Basislagervergleich zeigt auch den geänderten Bildwinkel.

Die 29 Kameraaufnahmen wurden in 1.440 × 810 mit vierfacher Kantenglättung geprüft. Auf keiner Aufnahme lagen alle drei Farbkanäle eines Pixels gleichzeitig über 248 von 255. Der ursprünglich gemeldete weiße Schleier ließ sich im separaten Kameraziel schon vor der Änderung nicht zuverlässig reproduzieren. Ein manueller Vollbildtest im normalen Windows-Fenster steht noch aus.

Die getrennte Renderprobe in 2.560 × 1.440 ergab über 120 Bilder 4,17 ms im Median und 4,33 ms am 95. Perzentil. Sie misst ein Kameraziel im Testlauf. Die Bildrate einer vollständigen Spielsitzung im Vollbild kann davon abweichen.

## Gelände

Die 99.532 Höhenproben des Grundrasters sind unverändert. Die Felsrippen, Eisabbrüche und die letzte Gipfelkuppe sind zusätzliche Spielflächen. [Details zum Höhenmodell](../../Notices/K2_DATEN.md)

## Wiederholung

Für die Kameraaufnahmen dient `--summit-ridge --glacier-look`, für die Bergansichten zusätzlich `--massif`. Die übrigen Tests starten mit `-batchmode --summit-ridge`. Die Zusätze `--expedition06`, `--k2-glacier --summit-endurance` und anschließend `--k2-retrace` wählen Feldtest, Aufstieg und Rückweg. Die Tests benutzen getrennte Teststände.
