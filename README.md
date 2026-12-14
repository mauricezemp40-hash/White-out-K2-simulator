# SUMMIT WHITEOUT · K2 · 0.12.1

**F5 startet direkt in Lager I.** Die Testtour hat einen eigenen Speicherstand. **Enter** startet eine normale Expedition. **K** gibt dir beim Kocher heißen Tee und bei einem weiteren Gespräch einen Tipp. Am Hang mit **W** automatisch greifen, mit einem Mausklick den Zug beschleunigen und mit **G** rasten. Der Übungsgrat behält die manuelle Grifftechnik.

[Klettertests und Stürze](QA/Flanke12/Testbericht.md) · [Lager I vor und nach dem Ausbau](QA/Flanke12/Lager.html) · [Tasten](Spielstart.txt)

**Drücke F11 für Funk im Eistor.** Finde die Antenne, stelle mit **U** und **A / D** beide Kanäle ein und folge dem roten Rauch zum Depot. Du hast für den Hin- und Rückweg 95 Sekunden. **M** pausiert mit der Karte. **U** startet nach dem Lauf einen neuen Versuch. In der Expedition steht der Sender ohne Zeitlimit zur Verfügung.

[Spielaufnahmen vergleichen](QA/Kamm11/Gletscher.html) · [Testbericht](QA/Kamm11/Testbericht.md) · [Steuerung](Spielstart.txt)

### Gletscher und Bewegung

Das [Eistor](Art/Eistor.blend) hat eine begehbare Öffnung. [Eistor.py](Art/Eistor.py) erzeugt in Blender 5.2 Gewölbe, Eisvorhang und Schutt und exportiert die Geometrie als Eistor.bytes. Die Kollision verwendet das Gewölbe und den Schutt. Die dünnen Zapfen sind Dekoration. [BlueIce.py](Art/BlueIce.py) und [KammWolken.py](Art/KammWolken.py) schreiben mit NumPy die vorberechneten Riss- und Dichtefelder. Der Build enthält die fertigen Daten.

Die Wolkenbank liegt im Gelände. Wind treibt sie über die Hänge. Am Basislager kannst du an der Südwand eine Staublawine beobachten. Sie ist ein fernes Landschaftsereignis. Der Eisabbruch am Gletscher bleibt die lokale Gefahr. Die Figur sucht auf der Leiter die nächste Sprosse, balanciert mit den Armen und bremst mit verzögertem Rucksackschwung.

### Spaltenrettung und Wetter

**F10 im Hauptmenü** startet die Spaltenrettung ohne Speichern. Nutze **M** für die Karte. Finde die Winde am Nordufer und wähle deinen Weg um die Spalte oder über eine Leiter (**J** zum Auslegen, **G + W** zum Queren). Mit **U** übernimmst du die Winde oder arretierst sie. Wechsle nach Anzeige zwischen linker und rechter Maustaste. Bei einer Böe bremst du mit **G**. Im normalen Aufstieg kannst du den Notruf am ersten Eisbruch mit **U** annehmen oder deine Tour fortsetzen.

**F7** schaltet in den Proben **F9** und **F10** durch fünf Wetter- und Lichtstimmungen und zurück zum laufenden Wetter. Wolken, Verwehungen und die Farbe des Eises verändern sich mit Tageszeit und Wind. Bei einer angekündigten Querböe in der Wand schützt dich **G**. **X** wischt die Brille frei.

[Wetter, Eisbruch und Rettung im Bild](QA/Bruch10/Wetter.html) · [Testbericht 0.10](QA/Bruch10/Testbericht.md) · [Steuerung](Spielstart.txt)

## Gletscherprobe aus 0.9

**Zum Ausprobieren** drücke im Hauptmenü **F9** und sprinte mit **Umschalt + W** in den Eisbruch. Beim Knacken kannst du die Falllinie verlassen oder **G** halten, bis die Eisbrocken vorbeispringen. Die Anzeige wechselt zu Türkis, sobald deine Figur in Deckung ist. Die Gletscherprobe lässt den Spielstand unberührt.

Der Sprint hat eine kurze Flugphase. Beim Gehen rollen die Stiefel über die Zehen ab. Rucksack und Schultern bewegen sich zeitversetzt. Der Wind hat Rillen in den Schnee gezogen. Am Lager treten Schiefersplitter aus dem Boden. Die Oberflächen lassen sich mit [Snowfields.py](Art/Snowfields.py) und NumPy neu berechnen. [Aufnahmen vergleichen](QA/Firn09/Vergleich.html) · [Testbericht 0.9](QA/Firn09/Testbericht.md)

## Expedition

Drücke **Enter** oder wähle **K2 / Expedition starten**. Die Tour beginnt am Basislager mit Blick zum Gipfel. Öffne mit **M** die Karte, um die Lager, deinen Standort und die Höhenlinien zu sehen. Markiere mit einem Klick dein eigenes Zwischenziel. In der Landschaft gibt es keine eingezeichnete Aufstiegslinie. [Spielstart und Steuerung](Spielstart.txt) · [Bildvergleich](QA/K2Massiv08/Vergleich.html) · [Testbericht 0.8](QA/K2Massiv08/Testbericht.md).

**F6** richtet im Stand die Kamera auf den Gipfel aus. Oben zeigt die Kamera das Panorama. Ein zweiter Tastendruck stellt die vorige Ansicht wieder her. **F9** startet im Hauptmenü eine separate Gletscherprobe ohne Speichern. Die Expedition liest bei Bedarf vorhandene Stände aus 0.11, 0.10, 0.9, 0.8, 0.7 oder 0.6 und schreibt nur in den neuen Speicherstand.

Das K2-Gebiet umfasst rund 8,35 × 9,15 km. Die Camps orientieren sich an den WGS84-Koordinaten der Expedition von 2014. Die Landschaft nutzt Copernicus GLO-30 und ergänzt lokale Details zwischen den Originalpunkten. Die Zelte stehen auf kleinen, spielerisch angepassten Schneeabsätzen. [Daten, Raster und Grenzen](Notices/K2_DATEN.md).

Speichere über die Karte auf festem Grund. Bei den Zelten kannst du mit T rasten. In großer Höhe kostet Sprinten mehr Ausdauer. An steilen Hängen mit F einsteigen, mit WASD steigen, für schnelle Züge klicken, G zum Rasten halten. Mit E kannst du dich an geeigneten Stellen abseilen. Am Gipfel kannst du entscheiden, ob du den Bericht öffnest oder zurück zum Basislager gehst.

Am Zelt öffnet **T** das Lager mit Ausrüstung, Wetterprognose und Funkgerät. **I** wählt die Eisgeräte, **J** legt die Leiter auf, **O** schaltet die Sauerstoffflasche, **H** nutzt Proviant. **B** zeigt auf Wunsch die Peilung. Bei geöffneter Karte blendet **P** die tatsächlich gelaufene Spur ein. **F8** fotografiert die Spielansicht ohne Oberfläche. Der Blendschutz unter **Esc → Einstellungen** reduziert die Helligkeit von Schnee und Himmel. Alte Speicherstände bleiben getrennt.

Die zwölf Felsmodelle liegen in [Schiefer.blend](Art/Schiefer.blend). Das Skript [Schiefer.py](Art/Schiefer.py) baut sie mit Blender 5.2 im Hintergrund neu und exportiert zwei Detailstufen nach Assets/Resources/FieldStones.bytes. Blender wird zum Spielen und für den normalen Unity-Build nicht benötigt. Der Windows-Export enthält das fertige Ressourcenpaket.

Die K2-Expedition verwendet NorthernTraverse.cs für das Gelände, SummitTour.cs für Verlauf und Speicherstände, K2Map.cs für die Karte und FirnTraverse.cs für geneigte Kletterflächen. Die Figuren, Seilphysik und Wettersteuerung teilen sich K2 und Übungsgrat. Ein Spieler steuert die Hauptfigur. Nina wird lokal simuliert.

## Übungsgrat · separate Runde aus 0.4

Der Übungsgrat beginnt bei 5.000 m im Basislager. Am roten Punkt führt der linke Weg über zwei Eisstufen, der rechte über ein Felsband und eine Kletterstufe. Beide erreichen das Hochlager bei 5.034 m. Die Rückkehr ins Lager schließt den Lauf ab. Wegwahl, Zeit, Ausrutscher und Kontaktversuche erscheinen in der Auswertung. Der Rundweg ist eine eigenständige, fiktive Verdichtung des Bergs.

Die Tasten und die erste Eiswand sind in [Spielstart.txt](Spielstart.txt) erklärt. [Testbericht 0.4](QA/Expeditionslager/Testbericht.md) dokumentiert die Windows-Tests. Der [Bildvergleich 0.3 und 0.4](QA/Expeditionslager/Vergleich.html) zeigt das überarbeitete Massiv vom Lager aus. Für Version 0.2 gibt es einen [älteren Testbericht](QA/Grat/Testbericht.md) und einen [Bildvergleich](QA/Grat/Vergleich.html). In der Pause mit F1 oder Esc kannst du Tasten ergänzen, den Blick einstellen und Greifen mit nur einer Maustaste wählen.

## Expeditionslager und Felsmaterial

Die sieben Zelte im Basislager und die drei Zelte im Hochlager stehen in Assets/Grat/ExpeditionSites.cs. Das Hochlager ersetzt das bisherige Testzelt und behält denselben Speicherort. Die Zelte sind Außenmodelle. Die zusätzliche Felsgeometrie in Talus.cs und Massif.cs verwendet die gleichen Dreiecke für Darstellung und Kollision. Die vier Crag-Texturen in Assets/Resources stammen von Poly Haven. Einzelheiten stehen in Notices/Quellen.txt.

## Freiklettern und Erkundung

Mit Umschalt sprinten, mit der Leertaste springen. Geh rechts hinter Nina an den Felsen und greife mit F. An hohen Wänden zeigen die Handhinweise den nächsten Griff. Mit A und D kannst du seitlich nach einer besseren Linie suchen. An einer Kante oder in der Wand startest du mit E das Abseilen. B wechselt das Kompassziel.

FreeRock prüft die Geometrie für Hände und Füße. Descent simuliert den freien Fall, den Seilfang und das 40-m-Seil. Mit Nina begrenzt zusätzlich das 8-m-Partnerseil die Reichweite. Für Windows-Tests dienen die Schalter `--grat-free`, `--grat-test --grat-team`, `--grat-delta`, `--grat-profile` und `--whiteout-qa`. Für die Aufnahme wird `--grat-film --freerock` verwendet. Die Testläufe einzeln starten und Protokolle mit `-logFile` unter QA/Expeditionslager ablegen.

## Der Rundweg

- **Terrain** · RidgeWorld und RidgeFaces legen das Gelände in Metern an. Die Höhe an Schuhen und Geräten folgt der Dreiecksfläche. Das Raster hat 20 cm Abstand, am Felsband 5 cm und an den Kletterstufen 4 × 2 cm. Aufgesetzte Felsköpfe und Rippen ergänzen die Oberfläche. Massif aktiviert die Kollision der umliegenden Bergflächen in der Nähe der Figur. Die Erkundungsfläche hat einen Radius von 5,2 km. Der äußerste Hintergrund bleibt Kulisse.
- **Figuren** · Art/Grat.py erzeugt in Blender 5.2 die bearbeitbare Datei Grat.blend und die 18 Teile in Assets/Resources/GratRig.bytes. RidgeBody löst Arme und Beine mit jeweils zwei Gelenksegmenten. Beide Figuren verwenden denselben Aufbau. Zum erneuten Export Blender mit `--background --factory-startup --python Art/Grat.py` aufrufen. Für den normalen Build liegen die fertigen Daten bei.
- **Klettern** · BelayWall prüft die beiden Hände einzeln gegen Reichweite, Oberflächennormale, Hindernisse und brüchiges Eis. W oder S belastet beide Griffe. Die Steigeisen versetzen nacheinander. Über die Lippe geht es mit der Leertaste.
- **Seil** · Nina ist eine lokale Trainingspartnerin. Es gibt keine Netzwerksitzung. Sie folgt der zurückgelegten Spur. RidgeLink berechnet den Weg zwischen den Gurten mit Durchhang, Umlenkungen und Begrenzung der Bewegung. RidgeSlip und RidgeAssist behandeln die Rutschprobe am blauen Rand vor dem Hochlager. Der Fangversuch ist eine Spielregel. Die Simulation eignet sich nicht zur Ausbildung.
- **Speichern** · F schreibt im Hochlager `Grat-v2.json` unter `%USERPROFILE%\AppData\LocalLow\Summit Whiteout\SUMMIT WHITEOUT`. Die lange Etappe nutzt weiter `Etappe01.json`. Die Prüfungen verwenden separate Dateien. Beim Laden wird Nina bei bestehender Verbindung am Lagerplatz neu positioniert.

Außerdem bleibt die bisherige Solo-Etappe vom Basislager über den Moränenbogen und die Eisterrasse nach Lager 1 spielbar. Auch dort kann auf dem Rückweg eine andere Linie gewählt werden.

## Unity und Build

1. Den Projektordner mit Assets, Packages und ProjectSettings in Unity Hub öffnen. Unity 6000.7.0f1, URP 17.7.0 und Input System 6.7.0. Das Ziel ist Windows x86-64 mit Mono.
2. In Assets/Scenes/Etappe01.unity Play drücken. Auf dem Titelbild mit Enter starten. Expedition bindet den Grat über Assets/Grat/RidgeGame.cs ein. Die Nahgeometrie, Figuren und Kollisionen entstehen zur Laufzeit.
3. Für den Export Unity schließen und im Projektordner unter Windows in PowerShell `./Build.ps1` aufrufen. Das Skript erwartet den aktivierten Editor im Standardordner von Unity Hub. ExportGame.Windows öffnet die vorhandene Startszene, prüft die Expedition-Komponente und schreibt den Player in den benachbarten Ordner SUMMIT-K2-0.12.1. NODE_USE_SYSTEM_CA gilt für den Buildprozess. Die Unity-Pakete stehen in Packages/manifest.json und packages-lock.json.
4. Der Windows-Ordner braucht die Unity-Datenordner und DLLs. Beim manuellen Verpacken Spielstart.txt und Notices beilegen und die Debug-Sicherung weglassen. Mit Python 3.11 oder neuer erstellt `python Package12.py player project` beide Archive. Mit `player` oder `project` lässt sich ein einzelnes Archiv erzeugen. Das Skript überschreibt keine ZIP-Dateien. Package11.py gilt für den Vorgänger.
5. `./Test-Paket.ps1` entpackt das Windows-Archiv neben den Testberichten in ein neues Verzeichnis. Die Funkmission, die Wetterprobe und beide Rettungswege laufen automatisch.

Pack.fbx und Pick.fbx sind bereits Bestandteil des Projekts. Für den optionalen erneuten Export mit Blender 5.2.5 und Gear.py liegen die Ausgangsdateien eine Ebene über dem Unity-Ordner unter art/gear/source. Zur Ausführung des Spiels und zum Bauen der fertigen Quellen ist dieser Schritt überflüssig.

## Lange Etappe · bisherige Fassung 0.1

Die folgenden Tests und Grenzen gelten für die separate lange Etappe, die über **LANGE ETAPPE** zugänglich bleibt.

Im Windows-Build die EXE mit `-screen-fullscreen 0 -screen-width 1440 -screen-height 810 --whiteout-qa` starten. Der automatisierte Durchlauf schreibt Screenshots in QA neben der EXE und SW_TEST, SW_PROFILE und SW_RESULT ins Player-Log. Der Probe-Spielstand ist getrennt. QA/Testlauf.txt dokumentiert den letzten Lauf.

Die Tests nutzen eine virtuelle Unity-Tastatur für den Start, Bewegung, Ausrüstung und Pause. Danach läuft der Spielermotor beschleunigt in 40-ms-Schritten mit der optionalen Spurhilfe, automatisch gesetztem Material und Pausen. Für die Sturzprobe wird die Kraft nahe null gesetzt. Die Zeiten sind simulierte Expeditionszeiten, keine Testzeiten menschlicher Spieler.

| Strecke | Aufstieg | Gesamte Tour |
| --- | --- | --- |
| Über die Leiter hin, über die Felsrippe zurück | 27 min 51 s | 53 min 46 s |
| Über die Felsrippe hin, über die Leiter zurück | 31 min 13 s | 55 min 20 s |

Beide Auf- und Abstiege, Leiter, Zwischenstand laden, geplante Umkehr, gesicherter Sturz und Rückkehr zum Stand bestanden. Windows x64, GeForce RTX 5070, Direct3D 12, 1440 × 810, 4× MSAA. Die Stichprobe über 90 Bilder im Basislager bei 120 Bildern/s Zielwert ergab 8,33 ms Median und 8,34 ms am 95. Perzentil. Das reguläre Spiel zielt auf 90 Bilder/s. Die Probe erfasst keine komplette Tour in Echtzeit.

### Grenzen der langen Etappe

Die erste Etappe ist ein Prototyp. Die geplanten 60 Minuten je Kampagnenetappe sind noch nicht abgestimmt. Die übrigen vier Etappen sind im Atlas als Ausblick verfügbar. Keine Netzwerksitzungen oder Partnerrettung. Der Motor nutzt ein eigenes Höhenfeld und begehbare Bänder. Leitern und Fixseil sind auf geeignete Bereiche beschränkt. Die Animation ist prozedural, einzelne Hände und Füße können in die Oberfläche greifen oder darüber schweben. Es gibt keine vollständige Kontakt-IK oder physikalische Seilsimulation. Die angezeigte Spielhöhe ist auf 5000 bis 6050 m skaliert. Die Wetterzustände wechseln zeitgesteuert und lassen sich mit V überschreiben.

Das neue Format Etappe01.json nutzt eigene Zwischenstände und liest keine Spielstände des früheren Godot-Prototyps. Die in den Quellen enthaltenen Konzeptmotive sind für die lokale Arbeit übernommen. Nutzungsnachweise und Hinweise stehen in Notices.
