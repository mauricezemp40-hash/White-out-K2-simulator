# SUMMIT WHITEOUT · Veyra

**0.19.0 · Unreal Engine 5.6.1 · Windows x64 · Spielbare Entwicklungsfassung**

![Spiegelsee](Tests/Basislager.png)

## Vom Spiegelsee zur Veyra

Du stehst auf 4.120 Metern. Öffne mit **I** den Rucksack. Wähle mit **W/S** einen Gegenstand und nimm mit **D** Nachschub aus dem Lager. **A** legt ihn zurück. Nimm mit **U** den Rucksack mit und schlag mit **M** das Feldbuch auf. Die erste Etappe führt nach Nordosten über die geteilte Platte zum Schmelzbach. Suche dir dort die direkte Linie durchs Glasfeld oder den Umweg über den Kiesbogen. Mit **Tab** im Feldbuch blendest du Weglinien ein. Vier Hochlager liegen zwischen See und Gipfel. Nach dem Gipfel auf 7.486 Metern zählt die Rückkehr.

Im Hauptmenü startet **F3** die Übung am Blauen Tor. **F** wechselt an einer Stufe automatisch von der Schulterkamera zur Kletteransicht und zieht beide Geräte. Schlage mit der linken und der rechten Maustaste ein. Setze mit **Alt + Maustaste** die Füße und steige mit **W** oder **S**. Blau zeigt belastete Kontakte, Orange freie Kontakte. Leere Balken bedeuten, dass du nachsetzen musst. Die Wölbung am Tor verlangt einen kurzen Schlag. Beim Ausstieg kehrt die Schulterkamera zurück.

Nach dem ersten Aufstieg beide Geräte und Schuhe neu setzen. Mit **A** oder **D** querst du auf gleicher Höhe, solange die Wand es zulässt. Die Figur setzt dabei abwechselnd nach. Bei diagonalem Aufstieg steuerst du die Kontakte wieder selbst. Schaue mit der Maus nach unten, um die Steigeisen zu sehen. Halte **Q** und bewege die Maus für den Blick auf die ganze Figur. Beim Loslassen kehrst du zur ursprünglichen Blickrichtung zurück.

Zum Sichern das linke Gerät belasten, **K** drücken und das Mausrad vorwärts drehen. Eine Eisschraube braucht acht Schritte, ein Felshaken fünf. Rückwärts drehen nimmt Fortschritt zurück. **F** hängt das Seil ein. Bei einem gehaltenen Sturz startet **G** die Bergung. Im Hängen steuerst du mit **WASD** den Schwung. **C** lässt Seil nach und **F** greift bei erreichbarer Wand erneut. Dann mit der rechten Hand und den Füßen nachsetzen. **X** holt einen erreichbaren Anker zurück. **G** löst am sicheren Stand im Solomodus das Seil und lässt die Sicherung vor Ort. Bei einem langen Sturz können mehrere Sicherungen ausreißen. **Rücktaste** löst an der Wand absichtlich einen Sturz aus. Die Mechanik ist für dieses Spiel ausgelegt.

![Blaues Tor](Tests/Gipfelblick.png)

[Entwicklungsauftrag mit 50 Zielen](Tools/Veyra-019-Auftrag.md) · [Stand und offene Punkte](Tools/Veyra-019-Stand.md) · [Bedienung, Tests und Grenzen](START.md) · [Wegpunkte](SourceData/Tour/Veyra.csv) · [Bewegungsprofil](SourceData/Tour/VeyraMovement.csv)

**F9** öffnet den Fotomodus im Einzelspiel. Nutze Maus, Mausrad und **W/S** für Winkel, Bildausschnitt und Abstand. **T** ändert das Licht nur für die Vorschau. **Enter** speichert ein Bild, **Esc** kehrt mit der alten Uhrzeit zurück.

## K2 und Training

**K2 / Abruzzengrat** öffnet die bisherige Expedition. **F2** führt zum kurzen Klettertraining, **F7** ins Hochlager am K2, **F8** zur blauen Naht mit Schneebrücke und Spaltenbergung. Die LAN-Auswahl gilt für K2 und die blaue Naht. Für die Veyra gibt es die Soloexpedition mit Nina als optionaler Seilpartnerin und eine eigene Übung an der Quarzstufe.

## Start und Build

**K2 starten.cmd** öffnet den lokalen Windows-Build im Nachbarordner **SUMMIT-K2-UE-0.19**. Für einen frischen Checkout **SummitK2.uproject** mit der C++-Werkzeugkette für UE 5.6.1 kompilieren. **Tools/BuildWindows.ps1** erstellt das Windows-Paket. Die Startkarte **K2_Transfer** behält den ursprünglichen Import. Im Spiel baut C++ die gewählte Welt aus ihren eigenen Geländedaten.

Quellcode, Unreal-Inhalte und vorbereitete Spieldaten liegen im Repository. Windows-Pakete, Spielstände und Testfilme bleiben lokal. [K2-Daten](SourceData/Notices/K2_DATEN.md) · [Eis, Fels und Audio](SourceData/Notices/Alpine.md) · [Quellen](SourceData/Notices/Quellen.txt)
