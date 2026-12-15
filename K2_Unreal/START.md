# SUMMIT WHITEOUT · Veyra

15. Dezember 2026 · Version 0.17.0 · UE 5.6.1 · Win64 Development

## Was noch offen ist

Die Veyra ist eine spielbare erste Fassung. Die Höhenkarte bildet den Berg, alle 36 Marken und die Wege ab. Die Strecke enthält ausgearbeitete Stellen am See, an der Platte und am Blauen Tor. Viele spätere Stationen besitzen bisher nur Gelände und Ortsnamen. Echte Überhänge, begehbare Höhlen, vollständige Materialbrüche, individuelle Verletzungen und ein physikalisches Ganzkörpermodell fehlen. Die Wulst prüft Schlagdauer und Lage am Tor. Der Schaft wird noch nicht auf seiner gesamten Bahn gegen jede Fläche geprüft. Der See verwendet eine vereinfachte Spiegelung.

Die Veyra spielt man lokal. Nina kann am Seil mitgehen, warten und nachsteigen. Die LAN-Modi gehören zum bisherigen K2 und zur blauen Naht. Ein gemeinsamer Veyra-Spielstand, Auftragsteilung zwischen mehreren PCs, die verzögerte Netzwerkprobe, das Profil „Letzte Spur“ und die komplette Spaltenbergung der neuen Route sind offen.

Rucksack und Flasche haben eigene Zustände. Das vollständige räumliche Packen, Werfen aller Gegenstände, beidhändige Übergabeanimationen, ein Inventar mit frei wählbaren Fächern und die komplette Neubelegung fehlen. Beim Wechsel zwischen getragenem und offenem Sack ändern sich Modell und Pose noch abrupt. Die vier Hochlager sind ähnlich eingerichtet. Wetter, Ton und Seil beruhen teilweise auf den bestehenden K2-Systemen.

## Schnelltest am Blauen Tor

Im Hauptmenü startet **F3** die Übung am Blauen Tor. **F** wechselt an einer Stufe automatisch von der Schulterkamera zur Kletteransicht und zieht beide Geräte. Schlage mit der linken und der rechten Maustaste ein. Setze mit **Alt + Maustaste** die Füße und steige mit **W** oder **S**. Blau zeigt belastete Kontakte, Orange freie Kontakte. Leere Balken bedeuten, dass du nachsetzen musst. Die Wölbung am Tor verlangt einen kurzen Schlag. Beim Ausstieg kehrt die Schulterkamera zurück.

Zum Sichern das linke Gerät belasten, **K** drücken und das Mausrad vorwärts drehen. Eine Eisschraube braucht acht Schritte, ein Felshaken fünf. Rückwärts drehen nimmt Fortschritt zurück. **F** hängt das Seil ein. Bei einem gehaltenen Sturz startet **G** die Bergung. Im Solomodus holt **G** am sicheren Stand das Material wieder ein. **Rücktaste** löst an der Wand absichtlich einen Sturz aus. Die Mechanik ist für dieses Spiel ausgelegt.

## Losgehen

Starte **SummitK2.exe** aus **SUMMIT-K2-UE-0.17**. Im Hauptmenü **Veyra / Neue Expedition** wählen. **Fortsetzen** lädt den letzten Veyra-Stand dieser Installation. Die Übung an der Quarzstufe hat einen getrennten Speicherplatz. Zum Laden zuerst die Übung wählen und **F6** drücken. Frühere Builds und ihre Spielstände bleiben in ihren eigenen Ordnern.

Am Spiegelsee liegt dein geschlossener Rucksack in Reichweite. Drücke **U**, dann **M**. Auf der Karte weist Norden nach rechts. Der türkisfarbene Strich zeigt deinen Kurs. Das erste Ziel liegt ungefähr auf **039°**. Die Linie im Feldbuch verbindet Wegpunkte und kann Hindernisse schneiden. Suche die tatsächliche Passage im Gelände.

| Aktion | Eingabe |
| --- | --- |
| Gehen, Blick, Schulterseite | WASD, Maus, Q |
| Laufen, kurzer Sprint, vorsichtig gehen | Shift, Shift + Strg, C halten |
| Sprung oder Ausstieg an der Wand | Leertaste |
| Zelt, Kletterstellung, Abstieg an einer Kante | F |
| Linkes und rechtes Eisgerät ziehen oder verstauen | 1 und 2 |
| Schlag links oder rechts | Maustaste kurz drücken oder bis zu einer halben Sekunde ausholen und loslassen |
| Füße setzen, seitlich queren | Alt + linke oder rechte Maustaste, A oder D |
| Aufsteigen, absteigen, abstützen | W, S, G |
| Anker an der Wand | K, Mausrad hoch, F zum Einhängen, X zum Bergen |
| Nina anseilen, warten, nachholen | R, T, G |
| Ausrüstung, Sack abstellen oder öffnen und schließen, aufsetzen | Tab am Boden, I, U |
| Flasche aus dem offenen Sack nehmen oder zurückstecken, trinken, abstellen | E, J, X |
| Flasche an Nina geben oder zurücknehmen | E bei naher angeleinter Nina |
| Karte, Wetter, Hilfe, HUD | M, B, H, F10 |
| Licht, Brille, Essen | L, 0, V |
| Speichern im Stand oder im Zelt, Laden, Ruhen im Zelt | F5 draußen, E im Zelt, F6, Z |
| Pause und Rückkehr zum Menü | P und danach Pos1 |

Zum Öffnen beide Geräte verstauen. Der Sack bleibt an seiner Stelle liegen. Steht Nina zu nah und du willst die Flasche wieder einpacken, lass sie mit **T** warten und gehe mit dem Sack ein paar Schritte weiter. Speichere vor der Rückkehr ins Menü. Bei der Übung an der Quarzstufe ist der Rucksack bereits angelegt.

## Aufbau und Abhängigkeiten

Das Projekt verwendet UE 5.6.1 mit ProceduralMeshComponent, dem C++-Modul SummitK2, Visual Studio 2022 Build Tools und Windows SDK. Der vorhandene Level K2_Transfer lädt SpurMode, SpurWalker und SpurHUD. Die Eingabe erfolgt im PlayerController über C++. SetTour lädt für die Veyra ein getrenntes, komprimiertes 8193 × 4609 Raster. Der Gipfel liegt bei X 562000, Y 98000 und Z 336600 cm. Kollisionsabfragen und Rendergeometrie teilen sich dieselbe Höhenfunktion mit feineren Teilflächen an Platte und Tor. Die Bewegung läuft in Schritten von 1/90 s.

* **SourceData/Tour/Veyra.csv** enthält die Wegpunkte. **Tools/bake_veyra.py** erzeugt daraus mit Python 3 und NumPy die Datei Veyra.bytes. Die Feingeometrie und einige Landmarken haben feste Koordinaten in C++ und im Generator. Bei Verlegung einer Schlüsselstelle beide anpassen.
* **SourceData/Tour/VeyraMovement.csv** steuert Tempo und unbeladene bzw. beladene Sprunghöhe. **Tools/veyra_material.py** baut mit Unreal Python das separate Material aus **Source/SummitK2/Veyra.ush**. Vorbereitete Daten und Materialien sind enthalten.
* **-K2Probe -K2VTest -nullrhi** führt die Bewegungs- und Wegtests aus. **-K2Probe -K2Veyra -RenderOffscreen** liefert Einzelbilder. Mit zusätzlichem **-VFilm** entstehen durchnummerierte Bilder, die **Tools/veyra_clips.py** mit Pillow und dem Pfad zu Saved/K2Checks in stumme MJPEG-Filme umwandelt. Diese Prüfmodi verwenden eigene QA-Spielstände.

## Windows-Test 0.17

Der separate Win64-Build startete über SummitK2.exe. Die Menüprobe und 47 Veyra-Prüfungen liefen durch. Darunter waren drei Linien am Blauen Tor in beiden Richtungen, der Sprung über die geteilte Platte, der Schutz vor Hochsprinten und diagonalem Hochlaufen an der Übungswand, das Nachsetzen der Füße, die Wölbung, der Felsanker, die Drehrichtung der Schraube, der Solofang und die Bergung. 57 Eis- und 18 Bewegungsprüfungen der älteren Modi bestanden ebenfalls.

Der automatische Controller hat [50 Hauptabschnitte und 40 Teilstrecken der Varianten](Tools/Veyra-Wege.md) zurückgelegt. Er nimmt Atempausen und setzt Kontakte gezielt nach. Die Strecke wurde ohne vollständigen Wetterzyklus simuliert. Die Tests prüfen die Spiellogik direkt. Ein vollständiger manueller Durchlauf mit Maus und Tastatur und ein Hörtest im Spiel stehen aus. Alle 18 neuen Audiodateien sind geladen und auf Signalpegel geprüft.

Der Unreal-CSV-Test auf der RTX 5070 bei 2560 × 1440, 100 Prozent Renderauflösung, ohne VSync und ohne Audio ergab über 1.250 Frames im Offscreen-Modus durchschnittlich 92,4 FPS. Der Median der Framezeit lag bei 7,31 ms. 14 Frames überschritten 16,67 ms. Die längste Framezeit beim Start betrug 1.374 ms. Spitzen während der automatischen Bildaufnahmen erreichten 485 ms. Diese kurze Messung umfasst keine durchgehende Expedition.

Die neuen Regeln gelten für die Veyra. Die bisherigen K2- und LAN-Modi behalten ihre eigene Steuerung. F3 startet eine separate Übung und verlässt eine laufende Tour. Vorher F5 zum Speichern im Stand verwenden.

## Frühere Prüfung der Windows-Fassung 0.16

Die bisherige Fassung 0.15 lud den K2. Am Boden war kein Sprung implementiert. Die Geräte wurden erst in Kletterhaltung verwendet. Vor der Umstellung lief die vorhandene Eisprobe einschließlich Hinweg, Klettern und Rückweg durch. Der alte Build bleibt unter SUMMIT-K2-UE-0.15 erhalten.

| Probe | Ergebnis |
| --- | --- |
| Start aus eigenem Ordner | Menü, Einstellungen und Neue Expedition bis zur Ansicht am Spiegelsee geprüft |
| Gelände | 36 Referenzpunkte in der Höhenfunktion geprüft. Das nachträglich ergänzte Sprungloch wurde gegenüber dem Messpunkt versetzt. Die Stellflächen der drei Uferzelte liegen über der Wasserlinie. |
| Stand und Lauf | 37,96 cm gemessene Sprunghöhe ohne Gepäck. Doppelsprung blockiert. Vom Ursprung zur geteilten Platte gelaufen und über den Riss gesprungen. |
| Blaues Tor | Drei Linien mit Pause, Ausstieg und kontrolliertem Abstieg. Ein langer und ein kurzer Schlag wurden an derselben Stelle verglichen. |
| Material | Beide Geräte im freien Gelände gezogen. Offenen Sack und abgelegte Flasche gespeichert und geladen. Übergabe an Nina verringert die Last um zwei Punkte. Getrennte Speicherplätze für Quarzstufe und Spiegelsee geprüft. |
| Stein | Am Geröllbalkon ausgelöst und bis zum Stillstand simuliert. |
| Hauptweg | 25 Abschnitte aufwärts und 25 abwärts mit dem automatischen Bewegungscontroller. Gipfel und Rückkehr registriert. In den Lagern hat die Figur geruht. |
| Varianten | 40 gerichtete Teilwege mit separater Anfangsposition geprüft. Der Westzahn hat Hinweg und Rückweg zur selben Kerbe. |

Die [Streckenmessung](Tools/Veyra-Wege.md) führt alle 90 Teilwege auf. Hindernisse, Seil und Gipfel wurden durch wiederholbare C++-Proben geprüft. Die lange Runde berechnet die Bewegung ohne Rendering und ohne fortlaufende Wettersimulation. Ihre Zeiten liegen unter den Entwurfswerten von 165 und 137 Minuten. Die tatsächliche Dauer mit Orientierung, Wetter, Gepäck und menschlichen Eingaben ist offen. Die Prüfungen an der Wand und in der Übung verwenden feste Startpositionen. Es gibt keine menschliche Komplettbesteigung, keinen Hörtest und keinen Langzeittest bei 1440p.

Die lokalen Filme liegen unter **SummitK2/Saved/K2Checks/Veyra** im Windows-Build. Sie zeigen fortlaufende gerenderte Bilder mit 20 simulierten Bildern je Sekunde ohne Ton. **Pack.avi** zeigt Abstellen, Öffnen, Entnehmen, Zurücklegen, Schließen und Schultern. **Tor.avi** vergleicht beide Schläge. **Stein.avi** verfolgt den Brocken. Die Sequenzen sind skriptgesteuerte Spielproben. Die zugehörigen Rohbilder und Spielstände gehören zur QA und schalten keinen Fortschritt für einen Spieler frei.

**Stein-Weit.avi** ergänzt die stark vergrößerte Ansicht um den Blick aus größerer Entfernung aus dem ersten 0.16-Build vor der Zeltkorrektur. In der Nahansicht gerät der Stein beim Aufprall kurz an den Bildrand.

## Leistung und Kontrollläufe 0.16

Auf dem Ryzen 5 7600X mit RTX 5070 wurde die separate Windows-Fassung bei 2560 × 1440, D3D12, 100 Prozent Renderauflösung, ohne VSync und ohne Ton gemessen. Der erste Profilstart über den Startparameter csvCaptureFrames führte vor der Grafikinitialisierung zu einem Unreal-Abbruch. Beim erneuten Test startete die Messung über den Konsolenbefehl csvprofile frames=1250 nach der Grafikinitialisierung. Dieser Durchlauf endete regulär.

| Messung der 1.250 Bilder einschließlich Start und Bildschirmfotos | Ergebnis |
| --- | ---: |
| Durchschnitt | 93,6 FPS |
| Mittlere Bildzeit als Median | 7,06 ms |
| 95. Perzentil | 9,29 ms |
| 99. Perzentil | 19,39 ms |
| Über 16,67 ms | 15 Bilder |
| Größter Ausreißer | 1.415,58 ms im ersten Bild |

Die Messung umfasst einen kurzen Szenenwechsel mit See, Karte, Ausrüstung und Eiswand im Offscreen-Betrieb. Mehrere Spitzen fallen mit den Bildschirmaufnahmen zusammen. Sie erlaubt keine Zusage von durchgehend 60 FPS. Der finale Build bestand die 31 Veyra-Prüfungen und 90 Wegproben sowie 57 Prüfungen zur blauen Naht und 18 bisherige Bewegungs- und Routentests. Die 24 zusätzlichen Eingabeprüfungen der bisherigen Modi liefen auf dem ersten 0.16-Build.

## Bisheriges K2-Spiel

Die folgenden Abschnitte beschreiben die bisherigen K2-Modi und frühere Messungen. Der Menüpunkt für die K2-Expedition heißt jetzt **K2 / Abruzzengrat**. Die kurze Kletterrunde ist über **F2** erreichbar, Lager IV über **F7**. Die dort beschriebenen Tasten für Rucksack und Brille gelten nur für K2.

[Archiv der K2-Anleitung ab 0.15](Tools/K2-Archiv.md)
