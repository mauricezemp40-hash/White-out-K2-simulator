# SUMMIT WHITEOUT · Spielstart und Übergabe
Stand 15. Dezember 2026 · Version 0.14.0 · UE 5.6.1 · Win64 Development

## Die erste Runde

Öffne **SummitK2.exe** im Ordner **SUMMIT-K2-UE-0.14**. Lass den Ordner mit allen Unterordnern zusammen. Beim ersten Start kann das Laden eine Weile dauern. Im Projektordner **K2_Unreal** führt **K2 starten.cmd** zur gleichen EXE, sofern sie vorhanden ist. Im Hauptmenü wählst du per Maus oder mit **W**, **S** und **Enter**. Unter **Einstellungen** kannst du Auflösungsskala, Kamerabewegung, Mausempfindlichkeit, Y-Achse und Lautstärke anpassen. Mit **H** öffnest und schließt du im Spiel die Hilfe.

**Neue Expedition** beginnt am Gletscher auf 5.150 Metern. Nutze **M** vor der ersten Querung. Die Schattierung und die 40-Meter-Höhenlinien zeigen Rücken und Senken. Der Pfeil markiert deine Position und Blickrichtung. Auf **B** findest du das Wetter. Such dir eine eigene Linie zu Lager I. **Fortsetzen** benötigt einen gespeicherten Expeditionsstand dieser Installation. Version 0.13 hat einen eigenen Speicherordner.

**Lager IV bei Nacht** bringt dich direkt ins Hochlager. Verlasse das Zelt mit **F**. **L** schaltet die Stirnlampe. Speichern mit **E** ersetzt den aktuellen Expeditionsstand. Zum bloßen Ausprobieren kannst du mit **P** und dann **Pos1** ins Menü zurückkehren.

## Erste Kletterrunde im Training

Wähle **Klettertraining** für eine kurze Runde mit zwei möglichen Aufstiegen.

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
| N halten | Mit eingepacktem G93 im Stand das Gelände durchs Fernglas betrachten |
| K | Im Stand mit G94 bis zu 32 Vitalität zurückgewinnen. Zwei Anwendungen pro Runde |
| G halten | Bei Teilverschüttung im Einzelspiel den Fortschrittsbalken füllen |
| B | Wetter aufrufen. Im Training wechselt die Leertaste zwischen Automatik, Sonne, Sturm und Nacht |
| Z | Im Expeditionszelt fünf Spielstunden ruhen. Im LAN regenerieren, während die gemeinsame Uhr weiterläuft |
| F10 | Anzeigen aus- oder einblenden |
| P, dann Pos1 | Im Einzelspiel zum Hauptmenü zurückkehren |
| P | Pause. Dort mit R zum letzten Stand zurück, mit Enter beenden. Im Netz läuft die Welt weiter |
| Enter nach Sturz oder Rückkehr | Am Lager wieder einsetzen bzw. neue Runde beginnen |

## Schnee und Sicht

Achte auf die Warnung vor einem Schneebruch. Wer sich dem betroffenen Bereich nähert, kann rechtzeitig umdrehen oder mit **G** abstützen. Bei einem direkten Treffer auf flacherem Gelände kann die Figur im Einzelspiel teilweise im Schnee feststecken. Halte dann **G** rund 3,2 Sekunden gedrückt. Die Anzeige zählt von 18 Sekunden herunter. Nach Ablauf ohne Befreiung startet **Enter** am letzten Lager. Das sind vereinfachte Spielregeln.

Im Menü **Seilschaft im LAN** kann ein Spieler die Expedition starten. Der zweite gibt im selben privaten Netzwerk die Adresse des Hosts ein. **R** fragt eine Verbindung an, **G** hilft bei einem Hänger. Das ist ein Prototyp für ein vertrautes Netzwerk. Es gibt keine öffentliche Spielersuche.

## Technischer Stand

Die Karte **/Game/Maps/K2_Transfer** bleibt als Importansicht erhalten. Das native Spiel setzt im laufenden Level eine eigene Oberfläche, Kamera, Spielerfigur und Anzeige ein. **Massif.cpp** baut die Fernsicht aus den lokalen Höhenmodellen von K2 und Karakorum auf. Das begehbare Höhenfeld ist eigens für die Spielstrecke modelliert. Der Höhenunterschied vom Basislager zum Gipfel beträgt nun auch in der Spielwelt 3.461 Meter. Die Grafik verwendet eigene Fels-, Eis-, Schnee- und Himmelsmaterialien. Die Routen sind gestalterisch angepasst. Diese Karte ist keine Bergsteigeranleitung.

Die Expedition führt über das Gletscherfeld, House’s Chimney, die Schwarze Pyramide, die Schulter und den Bottleneck bis zum Gipfel auf angezeigten 8.611 Metern. Die Rückkehr ins Basislager gehört zur Wertung. Die 138 Datensätze ergeben fünf Etappen mit A- und B-Varianten und Querverbindungen. Das Trainingsgelände ist separat.

* **Source/SummitK2** enthält die C++-Logik. Expedition verarbeitet Eingaben. Walker und Dynamics berechnen Bewegung, Seilzug, Rutschen und Sturz. SpurTerrain erzeugt die begehbare Oberfläche. Alpinist steuert die Figur und das Licht. Front und FieldBook zeichnen Menüs, Karte und Anzeigen. Tools/alpine_material.py erzeugt die Materialien aus Ridge.ush und Anvil.ush im Unreal Editor. Probe und Circuit sind automatisierte Testläufe.
* **SourceData/Tour** enthält beide vorbereiteten Höhenfelder, den Atlas und die Bewegungsdaten der Figur. Das Spiel lädt 18 Körperteile pro Figur und fünf Bewegungsfolgen mit je 91 Abtastungen. Anpassungen an Hangneigung, Schritte und Fußkontakte ergänzen diese Daten zur Laufzeit. Die Blender-Datei **SourceData/SW_Poses.blend** bleibt bearbeitbar.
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
.\SummitK2.exe -K2Probe -K2AllRoutes -nullrhi -NoSound
.\SummitK2.exe -K2Probe -K2Front -RenderOffscreen -NoSound -windowed -ForceRes -ResX=1440 -ResY=810
.\SummitK2.exe -K2Probe -K2Keys -RenderOffscreen -NoSound -windowed -ForceRes -ResX=1440 -ResY=810
.\SummitK2.exe -K2Probe -K2Perf -RenderOffscreen -NoSound -NoVSync -windowed -ForceRes -ResX=2560 -ResY=1440 '-ExecCmds=r.ScreenPercentage 100'
```

## Ergebnisse des Windows-Builds 0.14

Die geprüfte Windows-Version ist ein Win64-Development-Build aus Unreal Engine 5.6.1. Für die Tests wurden die verpackte EXE und eigene QA-Spielstände verwendet. Die Vergleiche entstanden aus dem gerenderten Spiel, ohne Nachbearbeitung. Die Startansicht ist unter **Tests/Basislager.png** zu sehen, die Gipfelszene unter **Tests/Gipfelblick.png**.

| Test | Ergebnis | Aussage |
| --- | --- | --- |
| Hauptmenü | bestanden | Titel, Einstellungen, Start der Expedition und Reliefkarte aufgenommen |
| Solotest | 13 bestanden | Gehen, Seil, Rettung, Wandkontakt, Fehlgriff, Handwechsel, Querung, Ausstieg, Zelt, Laden, Atlas, Gipfel und Rückkehr |
| Neuer Prozess | bestanden | Gespeichertes Trainingslager mit zwei Portionen Proviant geladen |
| Lager IV | 2 bestanden | Start vor Tagesanbruch und Wechsel aus dem Zelt ins Freie |
| Physik und Interaktionen | 13 bestanden | Kontakt mit dem Zelt, Flugbahn, Landungen, Aufprall, Seilfang, Hochziehen, Bremsen, Schneebruch und begrenzter Vorrat |
| Eingaben | 17 bestanden | Per Unreal-Controller ausgelöste Tastendrücke, unter anderem Sprint, Inventar, Lagerwechsel, Speichern, Laden, Fernglas, G94 und Freikämpfen |
| Wegpunkte | 5 bestanden | Trainingsrunde und vier vorgegebene Expeditionsrunden |
| Verzweigungen | 256 von 256 bestanden | Kombinierte Hin- und Rückwege über die 138 hinterlegten Streckenabschnitte |
| Zwei lokale Instanzen | bestanden | Seilverbindung und Hilfe nach einem simulierten Hänger auf dem Host über 127.0.0.1 und Port 17871 |

Der Solotest positioniert die Figur für einzelne Szenen direkt. Der Streckentest folgt Wegpunkten und bewegt die Figur mit dem Bewegungscode bei 90 Schritten pro simulierter Sekunde. Er löst Kletteraktionen und Pausen automatisch aus. Die Tests über alle Kombinationen umgehen Teile des Szenenaufbaus, verarbeiten aber die Kollisionsflächen der Lager. Sie umfassen weder eine manuelle Wegsuche noch den vollständigen Wetter- und Gefahrenverlauf. Die gemessenen Reisezeiten gelten nur für diesen Ablauf.

### Gemessene Wege

| Testrunde | Wegpunkte | Weg in km | Simulierte Sekunden |
| --- | ---: | ---: | ---: |
| Training | 21 | 0,403 | 156,9 |
| A hin, B zurück | 1.442 | 20,779 | 8.346,9 |
| B hin, A zurück | 1.442 | 20,777 | 8.341,2 |
| Mit Querungen ab Seite A | 1.490 | 21,343 | 8.574,6 |
| Mit Querungen ab Seite B | 1.490 | 21,343 | 8.569,1 |

Die zusätzlichen 256 Varianten ergeben sich aus 2 × 4 × 4 × 4 × 2 Möglichkeiten. In den drei mittleren Etappen kann der Test die Seite wechseln. Er folgt jedem so gebildeten Weg auch in Gegenrichtung. Alle unabhängigen Kombinationen unterschiedlicher Hin- und Rückwege sind damit nicht abgedeckt. Die Rundstrecken lagen bei 20,23 bis 21,78 km, die simulierten Zeiten bei 8.134 bis 8.742 Sekunden.

### Bildzeiten

RTX 5070, DirectX 12, 2.560 × 1.440, Renderauflösung 100 Prozent. VSync und Ton aus, ohne sichtbares Fenster. Je Szene nach 1,2 Sekunden Anlauf rund vier Sekunden Messdauer. Angegeben sind die Abstände zwischen den Aufrufen der Spielschleife. Ein Bildbudget für 60 Bilder pro Sekunde liegt bei rund 16,67 ms. Der Kurztest schließt Startzeit, längeres Nachladen, reale Eingaben und Monitorwiedergabe aus.

| Szene | Bilder | Median | 95. Perzentil | 99. Perzentil | Maximum |
| --- | ---: | ---: | ---: | ---: | ---: |
| Trainingslager | 468 | 7,61 ms | 11,57 ms | 12,13 ms | 12,45 ms |
| Unterwegs mit Nina | 453 | 7,85 ms | 11,72 ms | 11,99 ms | 12,34 ms |
| Lager IV im Sturm | 474 | 7,54 ms | 11,85 ms | 12,31 ms | 13,13 ms |

Beim Start meldete Unreal eine überfüllte Warteschlange für virtuelle Schatten auf herkömmlichen Meshes. Das kann die Leistung beeinträchtigen. Während mehrerer paralleler Prüfungen verzögerte sich die Aufnahme des Titelbilds. Der einzelne Wiederholungslauf **single141.log** erstellte alle vier Menü- und Spielaufnahmen ohne diese Verzögerung. Die Warnung zu den Schatten blieb bestehen.

Die Protokolle liegen lokal unter **work/K2Build**. Maßgeblich sind **pack0141.log**, **menu141.log**, **solo141.log**, **load141.log**, **walk141.log**, **full141.log**, **buttons141.log**, **night141.log**, **host141.log**, **peer141.log** und **perf141.log**.

## Stand der Arbeiten nach Kapiteln

| Kapitel | In 0.14 spielbar oder übernommen | Weiter zu prüfen oder umzusetzen |
| --- | --- | --- |
| 00–04 | Eigenständiger Unreal-Start, übernommene Modelle, Höhenfelder, Tondateien und kurze Trainingsrunde | Vergleich der restlichen Unity-Szenen mit dem neuen Spiel |
| 05–07 | Fünf Etappen, Rückweg, zwei Hände, automatische und manuelle Tritte, Anpassen der Schrittlänge | Reisezeit mit Spielern und Kontaktmessung auf schwierigen Tritten |
| 08–09 | Begleiterin, gegenseitiges Anseilen, Rutschen, Flugbahn, Abfangen und Aufprall | Vollständige Körperphysik und mehrere gleichzeitig belastete Seilverbindungen |
| 10–12 | Lastgrenze, Proviant, Wasser, Sauerstoff, Fernglas, Erste-Hilfe-Tasche, Lager und Schlaf | Ausrüstung vollständig am Körper abbilden und bei verschiedenen Lasten abstimmen |
| 13–15 | Tageslicht, Wind, Wolken, örtliche Warnungen, Schneeschwall und Teilverschüttung | Länger liegende Ablagerungen und gemeinsam gesteuerte Rettungen |
| 16–19 | Übergang zwischen Fels, Schnee und Eis, bewegter Himmel, vorhandene Tonvarianten, Reliefkarte und Bedienhilfe | Vergleich der Lichtsituationen am Monitor, Materialvielfalt der Lager und Tonmischung |
| 20–21 | Lokale Spielstände, experimentelles LAN, eigener Gebirgsaufbau, 3.461 Meter Höhengewinn | Gemeinsame Kampagne auf mehreren Rechnern und Wiederbeitritt |
| 22–26 und 33–38 | Spielbare Wege durch Gletscher, Felspassagen, Schwarze Pyramide, Schulter, Bottleneck und Gipfelbereich | Jede Querung bei mehreren Wetterlagen von Menschen in beide Richtungen spielen lassen |
| 27–32 und 39–40 | Wiederholbare Tests, Windows-Paket, Quellenhinweise, Katalogdaten und dokumentierte Übergabe | Vollständige Langzeitabnahme, individuelle Wirkungen der restlichen Katalogeinträge und Nachweise für eine öffentliche Veröffentlichung |

## Offene Punkte aus den 41 Kapiteln

* Die Zielzeiten von fünf Stunden Aufstieg und 105 Minuten Abstieg wurden bisher nicht mit menschlichen Spielern erreicht oder bestätigt. Der Zeitbedarf der automatischen Runden liegt deutlich darunter.
* Das Gelände ist ein Höhenfeld. Freie Überhänge, beliebige Zwischenanker, vollständige Seilreibung, Ragdoll-Physik und individuell animierte Unfallfolgen bleiben offen. Kleine Steine und ein Teil der Lagerdekoration sind Kulisse. Der Fußkontakt ist angenähert.
* 100 Gegenstände und 60 Ereigniseinträge sind eingelesen. Es gibt mechanische Effekte für ausgewählte Gegenstände und Situationen. Individuell ausgearbeitete Interaktionen für den gesamten Katalog, ein vollständig bedienbares 3D-Inventar und vollständige Verschüttung mit Teamrettung fehlen.
* Zwei lokale Instanzen decken nur einen Teil der Seilschaft ab. Vier Personen über mehrere PCs, Synchronisation der gesamten Welt, Wiederbeitritt und gemeinsame Langzeitspeicherstände sind offen. Unity-Spielstände werden nicht umgewandelt.
* Die Tests liefen ohne Ton. Die Tonmischung, echte Maus- und Tastatureingaben, Sicht bei langem Wetterwechsel und eine mehrstündige menschliche Runde stehen aus. Die lokale Fassung ist kein öffentlicher Server.

Für die nächste Abnahme im Training die erste Eisstufe jeweils einmal bei Sonne und Sturm queren. Von derselben Stelle aus mit **Q** die Schulter wechseln, einen zu hohen Griff provozieren und das seitliche Versetzen beider Füße aus der Nahsicht aufnehmen. Die sichtbare Abweichung zwischen Steigeisen und Eis muss noch gemessen werden.

## Veröffentlichung

Auf dem Entwicklungsrechner prüft die bestehende Windows-Aufgabe den freigegebenen Unreal-Ordner alle fünf Minuten, solange der Benutzer angemeldet ist. Sie wartet bei ganz frischen Änderungen, ignoriert generierte Ordner und stoppt bei widersprüchlichen Änderungen auf GitHub. Der Abgleich läuft vom PC zum öffentlichen Zweig **main**. Neue Inhalte in diesem Ordner müssen zur Veröffentlichung geeignet sein. Auf anderen Rechnern richtet ein Checkout keine Automatik ein. Windows-Paket, Spielstände, Compiler, Rohaufnahmen, Logs und private Einstellungen bleiben lokal.
