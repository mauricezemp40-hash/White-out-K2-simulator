# SUMMIT WHITEOUT · Spielstart und Übergabe
Stand 15. Dezember 2026 · Version 0.13.0 · UE 5.6.1 · Win64 Development

## Die erste Runde

Öffne **SummitK2.exe** im Ordner **SUMMIT-K2-UE-0.13**. Lass den Ordner mit allen Unterordnern zusammen. Beim ersten Start kann das Laden eine Weile dauern. Im Projektordner **K2_Unreal** führt **K2 starten.cmd** zur gleichen EXE, sofern sie vorhanden ist. Das Spiel startet im Training. Mit **H** öffnest und schließt du die Hilfe.

1. Geh mit **W** ein paar Schritte aus dem Basislager. Drehe die Kamera mit der Maus und lass den kleinen blauen Felsen links oder rechts liegen. Hinter dem Felsen gabelt sich das Gelände. Beim Blick bergauf hat die linke Seite zwei Eisstufen und die rechte eine kürzere Steilstufe. **M** öffnet die Karte ohne vorgeschriebene Laufspur.
2. Nähere dich einer steilen Fläche frontal, bis **F** angeboten wird. Drücke **F**. Schau etwa auf Schulterhöhe. Klicke einmal links und einmal rechts, dann halte **W**. Setze die Hände beim Aufsteigen abwechselnd per Klick neu. Wer zu hoch oder weit seitlich zielt, kann bewusst verfehlen. Die beiden Anzeigen am unteren Bildrand geben Auskunft über die Griffe.
3. Nutze **A** oder **D** für die Querung und **Alt + Mausklick** für den zugehörigen Fuß. Zieh dich oben mit der **Leertaste** über die Kante. Beim Abstieg geh vorsichtig zur Kante, richte die Figur zum Gefälle und drücke **F**. Greife abwechselnd und arbeite dich mit **S** hinunter.
4. Betritt das obere Lager mit **F**. Sichere mit **E** und verlasse das Zelt mit **F**. Im Training reicht es für die Umkehrwertung, bis ans Hochzelt zu gehen. Komm zurück zum Ausgangslager. Nach einem ausreichend weiten Ausflug wird auch ein vorzeitiger Rückzug ausgewertet.
5. **F2** startet den jeweils anderen Modus neu. Sichere vorher im Zelt. **F6** lädt den letzten Stand des aktuellen Modus. **F7** startet eine neue Testtour im Zelt von Lager IV vor Tagesanbruch. Mit **F** gehst du ins Freie. Wer dort speichert, überschreibt den letzten Expeditionsstand.

## Weitere Tasten

| Taste | Funktion |
| --- | --- |
| WASD, linke Umschalttaste | Gehen und Sprinten |
| Q, linke Strg-Taste | Kameraschulter wechseln, Nahsicht umschalten |
| R, T, G | Seilverbindung anfragen oder lösen, Nina wartet oder folgt, helfen oder stabilisieren |
| F | Kontextaktion am Zelt, an der Wand oder an der vorgesehenen Leiterspalte |
| I oder Tab | Gepäck öffnen. W und S wählen aus, Enter legt ein oder aus. Grenze 24 Lastpunkte |
| V, J, O | Proviant verwenden, trinken, Zusatzsauerstoff bei eingepacktem G76 zuschalten |
| L, C | Stirnlampe, Brille |
| B | Wetter aufrufen. Im Training wechselt die Leertaste zwischen Automatik, Sonne, Sturm und Nacht |
| Z | Im Expeditionszelt fünf Spielstunden ruhen |
| P | Pause. Dort mit R zum letzten Stand zurück, mit Enter beenden. Im Netz läuft die Welt weiter |
| Enter nach Sturz oder Rückkehr | Am Lager wieder einsetzen bzw. neue Runde beginnen |

## Technischer Stand

Die Karte **/Game/Maps/K2_Transfer** bleibt als Importansicht erhalten. Das native Spiel setzt im laufenden Level eine eigene Oberfläche, Kamera, Spielerfigur und Anzeige ein. Der Hintergrund verwendet die Karakorum-Höhendaten von **K2Range.bytes** und versetzte Geländeobjekte aus der Unity-Übernahme. Das begehbare Gelände ist für die Spielstrecke modelliert und in der Höhe komprimiert. Angezeigte Höhen und Laufstrecken sind Spielwerte. Diese Karte ist keine Bergsteigeranleitung.

Die Expedition führt über das Gletscherfeld, House’s Chimney, die Schwarze Pyramide, die Schulter und den Bottleneck bis zum Gipfel auf angezeigten 8.611 Metern. Die Rückkehr ins Basislager gehört zur Wertung. Die 138 Datensätze ergeben fünf Etappen mit A- und B-Varianten und Querverbindungen. Das Trainingsgelände ist separat.

* **Source/SummitK2** enthält die C++-Logik. Expedition verarbeitet Eingaben, Walker die Bewegung, SpurTerrain das Gelände, Alpinist die Figur und das Licht. FieldBook zeichnet die Bedienoberfläche. Probe und Circuit sind automatisierte Testläufe.
* **SourceData/Tour** enthält beide vorbereiteten Höhenfelder, den Atlas und die Bewegungsdaten der Figur. Das Spiel lädt 18 Körperteile pro Figur und fünf Bewegungsfolgen mit je 91 Abtastungen. Die Hand- und Fußanpassung ist vereinfacht. Die Blender-Datei **SourceData/SW_Poses.blend** bleibt bearbeitbar.
* **SourceData/Notices** enthält die Herkunftshinweise. Die alten Importmessungen unter **Tests/UnrealReload.json** beschreiben die Transferkarte vor dem Spielstart.
* **Tools/bake_tour.py** erzeugt Spieldaten aus dem separat bereitgestellten Streckenpaket und dem lokalen Capture. Die Rohaufnahmen und der Arbeitsauftrag sind für einen normalen Build entbehrlich.

## Bauen und prüfen

Für einen frischen Checkout werden UE 5.6.1, die C++-Werkzeuge für Visual Studio 2022 und das Windows SDK benötigt. Auf dem Entwicklungsrechner nutzt das Skript die separat vorbereitete lokale Toolchain unter **work/K2Build/HostWin64**. Der geprüfte Build nutzte MSVC 14.38 und Windows SDK 10.0.26100.0. Für die Arbeit am Editor zuerst **SummitK2Editor** für Win64 Development bauen und dann **SummitK2.uproject** öffnen. Der Starter bevorzugt die verpackte EXE. Um Änderungen im Editor zu prüfen, dort **Play** benutzen.

Aus **K2_Unreal** in PowerShell einen Windows-Build erstellen und starten

```powershell
.\Tools\BuildWindows.ps1
& '.\Saved\Distribution\Windows\SummitK2.exe'
```

Für die Einzeltests aus dem Ordner der verpackten EXE jeweils einen Lauf vollständig abschließen lassen. Die Tests verwenden separate QA-Spielstände. Der zweite Aufruf prüft die Datei aus dem ersten. Als Protokolle dienen die Logs unter **SummitK2/Saved/Logs**. Suche nach **K2TEST** und prüfe alle erwarteten PASS-Meldungen, auch wenn der Prozess erfolgreich endet.

```powershell
.\SummitK2.exe -K2Probe -RenderOffscreen -NoSound -windowed -ForceRes -ResX=1440 -ResY=810
.\SummitK2.exe -K2Probe -K2Resume -nullrhi -NoSound
.\SummitK2.exe -K2Probe -K2Camp -RenderOffscreen -NoSound -windowed -ForceRes -ResX=1440 -ResY=810
.\SummitK2.exe -K2Probe -K2RouteTest -nullrhi -NoSound
.\SummitK2.exe -K2Probe -K2Perf -RenderOffscreen -NoSound -NoVSync -windowed -ForceRes -ResX=2560 -ResY=1440 '-ExecCmds=r.ScreenPercentage 100'
```

## Ergebnisse des Windows-Builds

Der UE-Build und die Paketierung schlossen erfolgreich ab. Die EXE lief mit DirectX 12 ohne sichtbares Fenster. Im Interaktionstest bestanden Gehen, Seil, Rettung, Wandkontakt, gezielter Fehlgriff, getrennte Hände, Querung, Ausstieg, Lager, Speichern und Laden, Atlas, Gipfel- und Rückkehrtrigger. Dieser Lauf positioniert die Figur für bestimmte Szenen direkt. Ein neuer Prozess bestätigte den Stand am Trainingszelt mit zwei Portionen Proviant.

Der Streckentest bewegt die Figur hingegen schrittweise mit dem Bewegungscode und Wegpunkten. Bei Bedarf werden Kletteraktionen ausgelöst und Atempausen eingelegt. Ein Schritt entspricht 1/90 Sekunde. Der Test umgeht die normale Tastatureingabe, Kameraführung und den vollständigen Wetterablauf.

| Runde | Wegpunkte | Weg | Simulierte Sekunden | Ergebnis |
| --- | ---: | ---: | ---: | --- |
| Training links hin, rechts zurück | 21 | 400,6 m | 175,0 | Bestanden |
| A hin, B zurück | 1.442 | 16.756,6 m | 7.999,3 | Bestanden |
| B hin, A zurück | 1.442 | 16.756,6 m | 7.978,0 | Bestanden |
| A mit Querungen, Rückweg umgekehrt | 1.490 | 17.321,5 m | 8.262,6 | Bestanden |
| B mit Querungen, Rückweg umgekehrt | 1.490 | 17.323,1 m | 8.240,5 | Bestanden |

Für den Netztest liefen zwei getrennte Instanzen der verpackten Anwendung über 127.0.0.1 und Port 17871. Der Client trat der Trainingskarte des Hosts bei. Beide bestätigten die Seilverbindung. Nach einem simulierten Hängen des Hosts löste der Client die Hilfe aus. Der Host bestätigte den Übergang zum Gehen. Ein erster Durchlauf beendete den Host zu früh. Mit drei Sekunden Startversatz beendeten beide Instanzen den Test erfolgreich.

Der separate Lagertest startete mit Stirnlampe im Zelt von Lager IV und bestätigte den Wechsel ins Freie. Die Aufnahmen **Biwak.png** und **Aufbruch.png** liegen lokal im Windows-Paket unter **SummitK2/Saved/K2Checks**. Im Bildvergleich waren zunächst die Hände im Zelt kaum erkennbar und ein Teil der Öffnung war verstellt. Nach der Korrektur sind Handschuhe und Tagebuch getrennt erkennbar und die Sicht nach draußen ist frei.

### Bildzeiten

RTX 5070, DirectX 12, 2.560 × 1.440, Renderauflösung 100 Prozent, ohne sichtbares Fenster, VSync und Audio aus. Je Abschnitt wurden nach 1,2 Sekunden Anlauf rund vier Sekunden zwischen den Aufrufen der Spielschleife gemessen. Diese Stichproben schließen Start, längeres Streaming, reale Eingabe und Bildausgabe am Monitor aus. 60 Bilder pro Sekunde entsprechen rund 16,67 ms je Bild.

| Szene | Bilder | Median | 95. Perzentil | 99. Perzentil | Maximum |
| --- | ---: | ---: | ---: | ---: | ---: |
| Trainingslager | 495 | 8,07 ms | 9,30 ms | 9,82 ms | 10,17 ms |
| Unterwegs mit Nina | 484 | 8,20 ms | 9,08 ms | 9,41 ms | 9,71 ms |
| Lager IV im Sturm | 592 | 6,68 ms | 7,46 ms | 7,88 ms | 8,37 ms |

Die lokalen Rohprotokolle stehen im Arbeitsordner **work/K2Build**. Maßgeblich sind **pack.log**, **night13.log**, **solo13.log**, **load13.log**, **walk13.log**, **host13.log**, **peer13.log** und **perf13.log**.

## Grenzen und nächster reproduzierbarer Test

* Der erste spielbare Durchlauf ist vorhanden. Der Umfang des vollständigen 41-Kapitel-Auftrags bleibt größer. Die Zielzeiten von fünf Stunden Aufstieg und 105 Minuten Abstieg sind offen. Der kurze Test schafft die Trainingsrunde in knapp drei simulierten Minuten. Ein menschlicher Durchlauf mit Orientierung und Wetter steht aus. Der Datenprüfer ermittelt 256 theoretische Varianten, vier Expeditionsrunden wurden im Bewegungstest geprüft.
* Der Untergrund folgt einem Höhenfeld. Einige Lagerobjekte und kleine Felsen sind Kulisse ohne eigene Kollision. Überhänge, echte Seilreibung, durchgehende Ganzkörperkontakte, vollständige Ragdoll- und Verschüttungsphysik sowie unterschiedliche Todesanimationen fehlen oder sind vereinfacht.
* Der Katalog umfasst 100 Gegenstände und 60 Ereigniseinträge. Gewicht und ausgewählte Objekte wirken sich aus. Die Ereignisse liefern Hinweise und einzelne mechanische Folgen wie einen Schneeschwall. Individuelle Interaktionen für alle Gegenstände und Ereignisse fehlen. Das Tagebuch ist über E im Zelt benutzbar. Das übrige Zeltgepäck ist Kulisse.
* Die Seilschaft ist ein Prototyp. Vier Spieler, Wiederbeitritt, Internetbetrieb, Synchronisation von Wetter und Inventar und gemeinsame Langzeitspeicherstände sind offen. Der Solospielstand lädt den Lagerstand des jeweiligen Modus. Dateien aus Unity werden nicht konvertiert.
* Die Testläufe riefen interne Spielaktionen auf. Die Bedienung mit echter Hardware, die Tonmischung der übernommenen Sounds und eine vollständige Partie über mehrere Stunden wurden nicht abgenommen. Für öffentliche Server ist diese Entwicklungsversion ungeeignet.
* Als nächstes die erste Eisstufe im Training mit Maus und Tastatur jeweils einmal bei Sonne und Sturm queren. Von derselben Stelle aus mit Q die Schulter wechseln, einen zu hohen Griff provozieren und das seitliche Versetzen beider Füße aus der Nahsicht aufnehmen. Die aktuellen automatisierten Prüfungen bestätigen die Spielzustände. Die sichtbare Abweichung zwischen Steigeisen und Eis muss noch gemessen werden.

## Veröffentlichung

Auf dem Entwicklungsrechner prüft die bestehende Windows-Aufgabe den freigegebenen Unreal-Ordner alle fünf Minuten, solange der Benutzer angemeldet ist. Sie wartet bei ganz frischen Änderungen, ignoriert generierte Ordner und stoppt bei widersprüchlichen Änderungen auf GitHub. Der Abgleich läuft vom PC zum öffentlichen Zweig **main**. Neue Inhalte in diesem Ordner müssen zur Veröffentlichung geeignet sein. Auf anderen Rechnern richtet ein Checkout keine Automatik ein. Windows-Paket, Spielstände, Compiler, Rohaufnahmen, Logs und private Einstellungen bleiben lokal.
