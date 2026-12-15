# SUMMIT WHITEOUT · K2
**0.14.0 · Unreal Engine 5.6.1 · Windows x64 · Spielbarer Entwicklungsstand**

![Früher Morgen am Einstieg der Expedition](Tests/Basislager.png)

Wähle **Neue Expedition**. Such dir im Gletscherfeld selbst eine Linie zwischen Eisrücken und Moränen. Die Reliefkarte auf **M** zeigt deine Position, Blickrichtung und Höhenlinien. Sie zeichnet dir keinen Weg vor. Vier Lager liegen zwischen dem Start auf 5.150 Metern und dem Gipfel auf 8.611 Metern. Die Runde endet mit der Rückkehr ins Basislager.

Für die erste Wand wähle **Klettertraining**. Geh am Felskopf vorbei und nähere dich einer der Eisstufen. Drücke **F** und setze die Hände mit abwechselnden Mausklicks. **H** zeigt die Bedienung. Wer direkt in großer Höhe starten möchte, kann im Menü **Lager IV bei Nacht** wählen und das Zelt mit **F** verlassen.

[Spielstart, Tasten und Testprotokoll](START.md) · [Gipfelblick](Tests/Gipfelblick.png) · [Geländedaten](SourceData/Notices/K2_DATEN.md) · [Quellen](SourceData/Notices/Quellen.txt)

## Änderungen seit 0.13

* Das Hauptmenü zeigt den Berg in Echtzeit. Es bietet einen Expeditionsspielstand, Training, Nachtstart, experimentelles LAN und Einstellungen für Bild, Ton und Steuerung.
* Das Gelände gewinnt über die Expedition 3.461 Höhenmeter. Brüche im Eis, Felskanten und Querungen prägen das begehbare Höhenfeld. Für die Fernsicht nutzt das Spiel Höhenmodelle aus dem Karakorum. Wege und Gefahren sind fürs Spiel gestaltet. Die Karte eignet sich nicht zur Navigation im Gebirge.
* Die Figur passt Schritte an Hang und Bewegung an. Beim Rutschen und Fallen wirken unter anderem Geschwindigkeit, Untergrund, Hangrichtung und Seilzug. Größere Lagerobjekte haben Kollisionsflächen.
* Mit dem Fernglas **G93** und gedrücktem **N** kannst du den nächsten Abschnitt absuchen. Die Erste-Hilfe-Tasche **G94** hat zwei Anwendungen auf **K**. Bei einer Teilverschüttung im Einzelspiel befreist du dich mit gedrücktem **G**.
* Neue Materialien unterscheiden Schneeauflage, bläuliche Eisflächen und geschichtetes Gestein. Das Licht verändert sich mit Himmel und Wetter.

## Start

Auf dem Entwicklungsrechner öffnet **K2 starten.cmd** die eigenständige EXE im Nachbarordner **SUMMIT-K2-UE-0.14**. Bei einem frischen GitHub-Download zuerst **SummitK2.uproject** mit der C++-Werkzeugkette für UE 5.6.1 kompilieren. Die Karte **K2_Transfer** zeigt im Editor den Import. Über **Play** gelangst du ins Spiel.

Quellcode, Unreal-Inhalte und vorbereitete Daten liegen im Repository. Windows-Paket und Spielstände bleiben lokal. Der Unity-Stand und die lokale Windows-Version 0.13 bleiben erhalten.
