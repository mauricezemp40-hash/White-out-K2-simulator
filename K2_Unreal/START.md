# SUMMIT WHITEOUT | Umstieg auf Unreal Engine 5.6.1

## Morgen starten

Öffne **K2 starten.cmd** in diesem Ordner. Alternativ öffne **SummitK2.uproject**. Der Starter verwendet gezielt den Editor 5.6 unter C:\Program Files\Epic Games. Er führt keinen Import aus und überschreibt keine Änderungen.

Die Karte **/Game/Maps/K2_Transfer** ist eine Arbeitskopie für die Portierung von Unity 0.12.1. Du kannst dich in der Perspektivansicht mit gedrückter rechter Maustaste und WASD bewegen. Mit E und Q geht es auf und ab. Klicke im Outliner unter **Tour / Standorte** auf ein Ziel, gehe mit der Maus zurück in die Ansicht und drücke F. Mit gedrückter rechter Maustaste kannst du die Geschwindigkeit per Mausrad anpassen. Der kleine Pfeil im Boden markiert einen Prüfpunkt. Für die Arbeit an deinem Spiel speichere die Karte zuerst unter einem neuen Namen.

## Was bereitliegt

- Die Welt umfasst 25 Geländeteile und weitere Modelle für Fels, Eis, Moränen, sechs Lager, die Gipfelkuppe und das Panorama. Die Lage der sichtbaren Formen stammt aus einem separaten Export des Unity-Spiels. Das Material zeigt für diese erste Prüfung vereinfachte Scheitelpunktfarben.
- Das Basislager liegt am lokalen Ursprung. X zeigt nach Norden, Y nach Osten und Z nach oben. Eine Unreal-Einheit entspricht einem Zentimeter. Die Spielhöhe in Metern ist Z geteilt durch 100 plus 4.963,2965736. Der Standort Bottleneck ist ein modellierter Testpunkt aus der letzten Spielsitzung.
- **SourceData/FBX/Sites.json** enthält getrennte Koordinaten für Kartenposition und Zeltstand. **World.json** enthält die Transformationsdaten der einzelnen FBX-Dateien. Nur mit diesen Versätzen passen die lokalen Netze zusammen. **SourceData/Capture/Crevasses.csv** enthält die Ränder von 173 Spalten im ursprünglichen Unity-System.
- Die beiden Personen sind statische Vergleichsmodelle. **SourceData/SW_Poses.blend** enthält die 18 beweglichen Teile des Bergsteigers mit fünf Beispielbewegungen und Zeitmarken ab Bild 1, 101, 201, 301 und 401. Der Kletterausschnitt benutzt synthetische Kontaktpunkte. Die Bewegungen zeigen die alte Steuerung exemplarisch. Für eine steuerbare Figur müssen Skelett, Animation und IK noch verbunden werden.
- Die drei Blender-Originale, zwei Ausrüstungsteile, acht Texturen, die Schrift, 75 WAV-Dateien, binäre Ausgangsdaten und Quellenhinweise liegen unter **SourceData**. Die ursprünglichen C#-Skripte bleiben im Nachbarordner **SummitWhiteout/Assets**. Die Exportwerkzeuge befinden sich unter **Tools**. Sie sind für die normale Arbeit im Editor entbehrlich.

## Was bereits geprüft ist

Unreal Engine 5.6.1 hat die gespeicherte Karte beim Neustart automatisch geladen. Die Aufnahmen [Basislager](Tests/Basislager.png) und [Gipfelblick](Tests/Gipfelblick.png) stammen aus dem Editor unter DirectX 12. Beide zeigen das vereinfachte Prüfmaterial. Die acht importierten Texturen und 75 Sounds liegen in **Content/K2** für die spätere Zuordnung bereit.

Beim ersten Export waren die Dreiecke des Geländes nach unten ausgerichtet. Der korrigierte Export berücksichtigt die Spiegelung beim Achsenwechsel. Nach erneutem Import und Neustart trafen alle acht Messstrahlen von oben auf das Gelände. Die maximale Höhenabweichung gegenüber den Standorten im Unity-Export betrug 0,017 cm. Alle acht Tests mit einer 184 cm hohen Kollisionskapsel mit 34 cm Radius trafen ebenfalls das richtige Gelände. Die Werte im [Messbericht](Tests/UnrealReload.json) beziehen sich auf einzelne Standorte. Die Begehbarkeit zwischen den Punkten und das Klettern sind noch offen.

Unreal meldet bei einigen Netzen sehr kurze Tangenten und Binormalen. Prüfe diese Stellen vor dem Einsatz detaillierter Normal Maps, insbesondere an Eis, Felsen und Zelten. Die Navigation warnt wegen der hohen Dreieckszahlen. Erstelle vor der Wegsuche für Begleiter vereinfachte Kollisionsnetze. Bisher nutzt das Gelände die sichtbaren Dreiecke zur Prüfung. Lagerobjekte und beide Referenzfiguren haben keine aktive Spielkollision. Am Gipfel ist der Rand des Panoramas sichtbar.

Beim deutschen Editorstart erschienen vor dem Laden der Karte fünf Meldungen „LogAutomationTest: Error: Condition failed“. Beim Vergleich mit derselben UnrealEditor.exe und der temporären Option `-culture=en-US` traten sie nicht auf. Beide Prozesse endeten mit Code 0 und bestanden die Kartenprüfung. Die genaue Ursache ist offen. Der Starter lässt die Spracheinstellungen unverändert. Die Protokolle liegen lokal im Ordner **Tests**.

## Reihenfolge für die erste spielbare Fassung

1. Erstelle auf einer Kopie der Karte einen steuerbaren Third-Person-Character. Prüfe den 183 cm großen Referenzkörper, die Kapsel, den Hangkontakt und die Kamera am Basislager. Starte mit 210 cm/s für Gehen und 460 cm/s für Sprint.
2. Portiere die Kontaktabfragen aus FreeRock.cs und FirnTraverse.cs zuerst an einem Block beim Eistor. Teste Einstieg, Queren, Pause, Ausstieg, Abseilen und den Rückweg. Prüfe die Sohlen und Hände mit einer seitlichen Kamera. Die vereinfachten Kollisionsflächen verlangen einen eigenen Test.
3. Verwende die Standortliste für Karte und Übungsstarts. Bewahre den freien Weg zwischen Basislager, ABC, Lager I bis IV und Gipfel. Nutze eigene Übungsspeicher für Lager I, Bottleneck und Gipfel. Alte Unity-Spielstände bleiben getrennt.
4. Übertrage Partnerin und Seil aus RidgeTeam.cs und RidgeLink.cs, danach Lagerinteraktionen, Wetter, Audio, Vitalwerte, Dialoge und Spielstände. Das bestehende Spiel simuliert Nina lokal. Netzwerkfunktionen benötigen eigene Tests mit zwei Clients.
5. Ersetze die Vorschaufarben schrittweise durch Unreal-Materialien für Schnee, Gneis, Eis und Stoff. Vergleiche Gegenlicht und Nachtsicht mit den alten Testaufnahmen in SUMMIT-K2-0.12.1/QA/Nord. Prüfe Lumen und Nanite erst mit identischer Kamera und Frametime-Messung. Die erste Karte ist eine Importprobe.
6. Plane die Windows-Paketierung nach der ersten Spiellogik. Für Blueprints ist im vorliegenden Projekt kein eigenes C++-Modul erforderlich. Vor dem ersten nativen Modul prüfe die Microsoft C++-Werkzeuge und das Windows SDK. Siehe [Epic für 5.6](https://dev.epicgames.com/documentation/en-us/unreal-engine/setting-up-visual-studio-development-environment-for-cplusplus-projects-in-unreal-engine?application_version=5.6).

## GitHub und lokale Dateien

Die [Unreal-Arbeitskopie auf GitHub](https://github.com/mauricezemp40-hash/White-out-K2-simulator/tree/main/K2_Unreal) ist öffentlich. Das Unity-Projekt liegt weiterhin im Stammverzeichnis des Repositorys. Öffne für Unreal die Datei **K2_Unreal/SummitK2.uproject**. Die Windows-Fassung von Unity bleibt auf dem Entwicklungsrechner unter **SUMMIT-K2-0.12.1/SUMMIT WHITEOUT.exe** spielbar.

Auf dem ursprünglichen Entwicklungsrechner überträgt eine Windows-Aufgabe gespeicherte Änderungen aus **K2_Unreal** auf den Zweig **main**. Sie prüft alle fünf Minuten, solange der Benutzer angemeldet ist. Bei Änderungen innerhalb der letzten 55 Sekunden wartet sie auf den nächsten Lauf. Vor dem Speichern neuer Inhalte in diesem Ordner bitte die Veröffentlichungsrechte prüfen und private Daten außerhalb des Projekts halten.

Die Übertragung läuft vom Entwicklungsrechner zu GitHub. Wenn jemand den veröffentlichten Unreal-Ordner direkt ändert, stoppt der nächste betroffene Upload zur manuellen Abstimmung. Ein Download des Repositorys richtet auf anderen Rechnern keine Automatik ein.

Die Dateien **World.k2bin** und **Rig.k2bin**, lokale Editor-Einstellungen, der Android-Zugangsschlüssel, Backups, Logs und Caches bleiben lokal. Für die erste Veröffentlichung wurden acht Texturen ohne persönliche Importpfade neu aus den beigefügten Bilddateien importiert. Die Karte dient ausschließlich der Spieleentwicklung.
