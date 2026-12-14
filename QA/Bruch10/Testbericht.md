# SUMMIT WHITEOUT · K2 0.10

Windows x64 · Unity 6000.7.0f1 · URP · 14. Dezember 2026

[22 Spielansichten und Bildvergleich](Wetter.html) · [Auszug aus den Testprotokollen](Ergebnisse.txt) · [Tasten](../../Spielstart.txt)

## Was geprüft wurde

Der Windows-Build endete mit null Fehlern und null Warnungen. Alle zwölf unten zusammengefassten Testläufe haben im endgültigen Player bestanden. Die Teststeuerung gibt Bewegungen, Zugriffe und Zeitschritte an die Spiellogik weiter. Die Bilder kommen aus dem Windows-Player.

| Bereich | Beobachtung |
| --- | --- |
| Wetter | Mittag, Flocken, Sturm, Abend und Nacht, dann zurück zu laufender Zeit und vorheriger Lampe. Der Wechsel ist in der regulären Tour gesperrt. |
| Böen | Bei derselben Böe in der Wand blieb die Kraft mit Gegenhalten bei 100. Ohne Gegenhalten sank sie auf 88,75. Die Karte pausierte die Warnung. |
| Eisbruch | Die Testfigur konnte an der ausgewählten Stelle eine Leiter auflegen. Der Ausgangstest aus zu großer Entfernung wurde durch einen Zustieg zur Kante ersetzt. |
| Rettung über die Leiter | Vom Start bis zur Winde 140,1 m. Nach einem provozierten Rutscher waren 13 Züge nötig. |
| Rettung um die Spalte | 255,2 m über den westlichen Rand. Abgebremste Böe, 12 Züge, kein Rutscher. |
| Beide Rettungen | Kein Versetzen zur Winde. Falsche Hand, Arretieren, Wiederaufnahme, Kartenpause und Ankunft am Rand geprüft. Das Speichern war in der Probe gesperrt. |
| Schnee | Eisabbruch aus dem Lauf ausgelöst, Warnung und Deckung geprüft. |
| Physik | 173 Spalten bei jeweils 20, 30, 60, 90, 120 und 144 Simulationsschritten pro Sekunde. 1.038 Fälle, 421.459 Schritte, 0 Verletzungen der Testbedingungen. Separat 6 Geh- und 8 Laufschritte im Messintervall. |
| Feldtest | Zelt, Rast, Ausrüstung, Leiter, Sturz in eine offene Spalte, Bergung und Vorräte. |
| K2 | Karte, Eiswand, Aufstieg und Abseilen. Eine Rendermessung über 120 Bilder in eine 2560 × 1440 große Textur ergab 4,56 ms Median und 4,77 ms beim 95. Perzentil. |
| Gipfeltour | 9.787 m bis zum Gipfel und 1.090 Griffe. Die Testfigur erreichte den Gipfel ohne Sturz. |
| Rückweg | Über die gespeicherte Spur durch alle sechs Stationen bis zum Basislager. Kein verpasstes Lager, kein Sturz und kein Unfall. |
| Massiv | Gipfelblick, Rückkehr zum vorigen Kamerawinkel und begehbare Gipfelhöhe 8.611 m. |
| Film | Warnung, Deckung, Leiter, Querung, Winde, Abschluss und Tonaufnahme im Player geprüft. |

## Bild und Ton

Der Film besteht aus 1.312 aufgenommenen Bildern mit 1.440 × 810 Pixeln bei 30 Bildern pro Sekunde. Die Sequenz springt zwischen Spielorten und Tageszeiten. Blender hat die Bilder mit dem Stereoton aus dem Spiel zu einer MP4 mit H.264 und AAC zusammengesetzt. Die Lautstärkespitze der Mischung lag bei 0,283 auf einer Skala bis 1.

Jedes zwölfte Pixel in beiden Achsen wurde pro Quellbild auf Helligkeit geprüft. Der größte gemessene Anteil fast weißer Pixel ab Helligkeit 252 von 255 betrug 0,0123 Prozent. Das erfasst großflächige Überbelichtung in dieser Aufnahme. Blendwirkung am eigenen Bildschirm und bei anderen Kamerawinkeln kann abweichen.

## Wiederholbarkeit

Ein alter Screenshot war bei einem Durchlauf für den Schreibzugriff gesperrt. Beide Wege bestanden anschließend mit getrennten Ausgabeordnern. Nach dem Verpacken wurden die Wetterprobe und beide Zustiege zusätzlich aus der frisch entpackten Windows-ZIP erfolgreich wiederholt.

Mit [Test-Paket.ps1](../../Test-Paket.ps1) im Projektordner kannst du diesen letzten Test ausführen. Die ZIP liegt dafür neben dem Projektordner. Der Test erstellt jedes Mal einen eigenen Ordner unter QA, entpackt das Spiel und startet drei unsichtbare Durchläufe. Darin bleiben die Bilder und Protokolle erhalten.

Die Messung der Renderzeit ist keine Garantie für 60 FPS im Vollbild. Die Testläufe simulieren Eingaben und Zeit. Die physischen Funktionstasten und persönliche Speicherstände wurden nicht geprüft. Die Spalten und die Rettung sind Spielinhalte.
