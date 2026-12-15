# SUMMIT WHITEOUT · Veyra

15. Dezember 2026 · Version 0.18.0 · UE 5.6.1 · Win64 Development

## Veyra auf einen Blick

Die Südwand führt vom Spiegelsee über vier Hochlager auf 7.486 m und zurück. [50 Punkte zum Anspielen](Tools/Veyra-Stand.md) beschreiben den aktuellen Umfang. Die Veyra ist fiktiv. Schrauben, Verletzungen und Fangkräfte verwenden Spielwerte. Das Spiel eignet sich nicht als Bergsportanleitung.

Im Lager **I** öffnen, mit **W/S** oder dem Mausrad auswählen, mit **D** einpacken und mit **A** ablegen. Die Vorräte sind lokal begrenzt. Mit **U** schultern. Beim Gehen öffnet **I** die Liste als Übersicht. An der Wand sind die Ankerzahlen links oben sichtbar. Mit **K** am Boden kannst du Verletzungen versorgen. Am Scherbengrund kann **E** den anderen Kletterern helfen. Am Gipfel signiert **E** das Gipfelbuch. Für den Abschluss der Tour zum Spiegelsee zurückkehren.

## Schnelltest am Blauen Tor

Im Hauptmenü startet **F3** die Übung am Blauen Tor. **F** wechselt an einer Stufe automatisch von der Schulterkamera zur Kletteransicht und zieht beide Geräte. Schlage mit der linken und der rechten Maustaste ein. Setze mit **Alt + Maustaste** die Füße und steige mit **W** oder **S**. Blau zeigt belastete Kontakte, Orange freie Kontakte. Leere Balken bedeuten, dass du nachsetzen musst. Die Wölbung am Tor verlangt einen kurzen Schlag. Beim Ausstieg kehrt die Schulterkamera zurück.

Zum Sichern das linke Gerät belasten, **K** drücken und das Mausrad vorwärts drehen. Eine Eisschraube braucht acht Schritte, ein Felshaken fünf. Rückwärts drehen nimmt Fortschritt zurück. **F** hängt das Seil ein. Bei einem gehaltenen Sturz startet **G** die Bergung. Im Hängen steuerst du mit **WASD** den Schwung. **C** lässt Seil nach und **F** greift bei erreichbarer Wand erneut. Dann mit der rechten Hand und den Füßen nachsetzen. **X** holt einen erreichbaren Anker zurück. **G** löst am sicheren Stand im Solomodus das Seil und lässt die Sicherung vor Ort. Bei einem langen Sturz können mehrere Sicherungen ausreißen. **Rücktaste** löst an der Wand absichtlich einen Sturz aus. Die Mechanik ist für dieses Spiel ausgelegt.

## Losgehen

Starte **SummitK2.exe** aus **SUMMIT-K2-UE-0.18**. Im Hauptmenü **Veyra / Neue Expedition** wählen. **Fortsetzen** lädt den letzten Veyra-Stand dieser Installation. Die Übung an der Quarzstufe hat einen getrennten Speicherplatz. Zum Laden zuerst die Übung wählen und **F6** drücken. Frühere Builds und ihre Spielstände bleiben in ihren eigenen Ordnern.

Am Spiegelsee liegt dein geschlossener Rucksack in Reichweite. Drücke **U**, dann **M**. Auf der Karte weist Norden nach rechts. Der türkisfarbene Strich zeigt deinen Kurs. Das erste Ziel liegt ungefähr auf **039°**. **Tab** blendet die Linien im Feldbuch ein oder aus. Jede Linie verbindet Wegpunkte und kann Hindernisse schneiden. Suche die tatsächliche Passage im Gelände.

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
| Ausrüstung, Sack abstellen oder öffnen und schließen, aufsetzen | I am Boden, Y, U |
| Flasche aus dem offenen Sack nehmen oder zurückstecken, trinken, abstellen | E, J, X |
| Flasche an Nina geben oder zurücknehmen | E bei naher angeleinter Nina |
| Karte, Wetter, Hilfe, HUD | M, B, H, F10 |
| Licht, Brille, Essen | L, 0, V |
| Speichern im Stand oder im Zelt, Laden, Ruhen im Zelt | F5 draußen, E im Zelt, F6, Z |
| Pause und Rückkehr zum Menü | P und danach Pos1 |

Zum Abstellen mit Y beide Geräte verstauen. Der Sack bleibt an seiner Stelle liegen. Steht Nina zu nah und du willst die Flasche wieder einpacken, lass sie mit **T** warten und gehe mit dem Sack ein paar Schritte weiter. Speichere vor der Rückkehr ins Menü. Bei der Übung an der Quarzstufe ist der Rucksack bereits angelegt.

## Aufbau und Abhängigkeiten

Das Projekt verwendet UE 5.6.1 mit ProceduralMeshComponent, dem C++-Modul SummitK2, Visual Studio 2022 Build Tools und Windows SDK. Der vorhandene Level K2_Transfer lädt SpurMode, SpurWalker und SpurHUD. Die Eingabe erfolgt im PlayerController über C++. SetTour lädt für die Veyra ein getrenntes, komprimiertes 8193 × 4609 Raster. Der Gipfel liegt bei X 562000, Y 98000 und Z 336600 cm. Kollisionsabfragen und Rendergeometrie teilen sich dieselbe Höhenfunktion mit feineren Teilflächen an Platte und Tor. Die Bewegung läuft in Schritten von 1/90 s.

* **SourceData/Tour/Veyra.csv** enthält die Wegpunkte. **Tools/bake_veyra.py** erzeugt daraus mit Python 3 und NumPy die Datei Veyra.bytes. Die Feingeometrie und einige Landmarken haben feste Koordinaten in C++ und im Generator. Bei Verlegung einer Schlüsselstelle beide anpassen.
* **SourceData/Tour/VeyraMovement.csv** steuert Tempo und unbeladene bzw. beladene Sprunghöhe. **Tools/veyra_material.py** baut mit Unreal Python das separate Material aus **Source/SummitK2/Veyra.ush**. Vorbereitete Daten und Materialien sind enthalten.
* **-K2Probe -K2VTest -nullrhi** führt die Bewegungs- und Wegtests aus. **-K2Probe -K2Veyra -RenderOffscreen** liefert Einzelbilder. Mit zusätzlichem **-VFilm** entstehen durchnummerierte Bilder, die **Tools/veyra_clips.py** mit Pillow und dem Pfad zu Saved/K2Checks in stumme MJPEG-Filme umwandelt. Diese Prüfmodi verwenden eigene QA-Spielstände.

## Windows-Test 0.18

Der Win64-Start über SummitK2.exe und 71 automatische Veyra-Prüfungen liefen durch. Dazu gehörten drei Linien am Blauen Tor, der Schutz vor diagonalem Hochsprinten, der Seilfang, erneuter Wandkontakt, der lange Sturz mit ausreißendem Anker, das Nachfüllen des Rucksacks, die brechende Schneedecke und Speichern mit Verletzungen. Die Mehrfachauslösung wurde separat mit vorgegebenen Belastungswerten geprüft.

Der Testcontroller absolvierte [alle 90 Teilstrecken](Tools/Veyra-Wege.md). Der Hauptweg ergab 9,72 km hinauf und 9,70 km zurück. Dazu kommen 40 Prüfungen von Varianten in beiden Richtungen. Der Controller steuert die Spielfigur direkt, plant Atempausen ein und setzt gezielt Griffe nach. Ein vollständiger manueller Durchlauf mit Maus, Tastatur und allen Wetterbedingungen steht aus.

Im Bildtest startete XAudio2. Die 39 generierten WAV-Dateien beider Alpine-Serien enthalten ein Signal ohne digitale Übersteuerung. Zehn Stichproben wurden einzeln abgehört. Der Hörtest für die endgültige Mischung steht aus.

Auch die Menüprobe, 57 Eisprüfungen und 18 Bewegungsprüfungen der früheren Modi bestanden. Die ältere Seilmechanik und die neue Veyra-Expedition sind getrennte Spielmodi.

### Grafikmessung

Win64 Development, RTX 5070, 2560 × 1440, 100 % Renderauflösung, VSync aus, Offscreen ohne Ton. Der Unreal-CSV-Profiler erfasste 1.250 Bilder einer automatischen Kamerafolge am See, im Feldbuch, am Tor und beim Wechsel Richtung Gipfel. Der Mittelwert betrug 78,4 FPS, der Median der Bildzeiten 8,24 ms, das 95. Perzentil 10,96 ms. 19 Bilder brauchten länger als 16,67 ms. Der längste Messwert lag bei 1,90 s. Nach Auslassen der ersten 50 Bilder ergaben sich 92,0 FPS. Die automatischen Bildschirmaufnahmen und die Ortswechsel verursachten einzelne lange Pausen. Beim Start des Profiler-Laufs vergingen laut Zeitstempeln rund 42 Sekunden bis Bild drei. Diese Wartezeit erscheint nur teilweise in den CSV-Bildzeiten. Die Messung belegt keine durchgehenden 60 FPS auf der vollständigen Route.

## Grenzen

Die Veyra wird lokal gespielt. Nina kann am Seil mitgehen, warten und nachsteigen. Die übrigen Seilschaften sind lokale Szenen. Mehrspieler ist auf die bisherigen K2-Modi beschränkt. Gemeinsame Veyra-Spielstände, vernetzte Bergung und das Profil „Letzte Spur“ sind offen.

Der Berg basiert auf einer Höhenkarte. Das Dach des Eisbogens ist sichtbar und unten passierbar. Es bietet keine Kletterkontakte an der Unterseite. Echte Höhlensysteme, freie Materialzerstörung, eine durchgehende Schaftkollision und ein komplett physikalisches Ganzkörpermodell fehlen. Die Arme und Beine im Sturz folgen Gelenkgrenzen und Bodenkontakt. Der Rumpf bleibt geführt. Schnee wird an den Schritten lokal dargestellt. Wasser und ferne Berge sind angenäherte Kulissen. Einzelne Kanten, Seilführungen und Bewegungsübergänge können sichtbar eckig sein. Dem Ton liegen synthetische Ereignisse zugrunde.

Das Packmenü ordnet Gegenstände in feste Kategorien. Die Flasche ist zusätzlich direkt greifbar. Frei verschiebbare Taschen, räumliche Übergaben sämtlicher Gegenstände und eine freie Tastenbelegung fehlen.

## Bisheriges K2-Spiel

Die folgenden Abschnitte beschreiben die bisherigen K2-Modi und frühere Messungen. Der Menüpunkt für die K2-Expedition heißt jetzt **K2 / Abruzzengrat**. Die kurze Kletterrunde ist über **F2** erreichbar, Lager IV über **F7**. Die dort beschriebenen Tasten für Rucksack und Brille gelten nur für K2.

[Archiv der K2-Anleitung ab 0.15](Tools/K2-Archiv.md)
