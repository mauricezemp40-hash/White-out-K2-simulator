# SUMMIT WHITEOUT · Veyra

**0.18.0 · Unreal Engine 5.6.1 · Windows x64 · Spielbare Entwicklungsfassung**

![Spiegelsee](Tests/Basislager.png)

## Vom Spiegelsee zur Veyra

Du stehst auf 4.120 Metern. Öffne mit **I** den Rucksack. Wähle mit **W/S** einen Gegenstand und nimm mit **D** Nachschub aus dem Lager. **A** legt ihn zurück. Nimm mit **U** den Rucksack mit und schlag mit **M** das Feldbuch auf. Die erste Etappe führt nach Nordosten über die geteilte Platte zum Schmelzbach. Suche dir dort die direkte Linie durchs Glasfeld oder den Umweg über den Kiesbogen. Mit **Tab** im Feldbuch blendest du Weglinien ein. Vier Hochlager liegen zwischen See und Gipfel. Nach dem Gipfel auf 7.486 Metern zählt die Rückkehr.

Im Hauptmenü startet **F3** die Übung am Blauen Tor. **F** wechselt an einer Stufe automatisch von der Schulterkamera zur Kletteransicht und zieht beide Geräte. Schlage mit der linken und der rechten Maustaste ein. Setze mit **Alt + Maustaste** die Füße und steige mit **W** oder **S**. Blau zeigt belastete Kontakte, Orange freie Kontakte. Leere Balken bedeuten, dass du nachsetzen musst. Die Wölbung am Tor verlangt einen kurzen Schlag. Beim Ausstieg kehrt die Schulterkamera zurück.

Zum Sichern das linke Gerät belasten, **K** drücken und das Mausrad vorwärts drehen. Eine Eisschraube braucht acht Schritte, ein Felshaken fünf. Rückwärts drehen nimmt Fortschritt zurück. **F** hängt das Seil ein. Bei einem gehaltenen Sturz startet **G** die Bergung. Im Hängen steuerst du mit **WASD** den Schwung. **C** lässt Seil nach und **F** greift bei erreichbarer Wand erneut. Dann mit der rechten Hand und den Füßen nachsetzen. **X** holt einen erreichbaren Anker zurück. **G** löst am sicheren Stand im Solomodus das Seil und lässt die Sicherung vor Ort. Bei einem langen Sturz können mehrere Sicherungen ausreißen. **Rücktaste** löst an der Wand absichtlich einen Sturz aus. Die Mechanik ist für dieses Spiel ausgelegt.

![Blaues Tor](Tests/Gipfelblick.png)

[50 Verbesserungen und Grenzen](Tools/Veyra-Stand.md) · [Bedienung, Tests und Grenzen](START.md) · [Wegpunkte](SourceData/Tour/Veyra.csv) · [Bewegungsprofil](SourceData/Tour/VeyraMovement.csv)

## K2 und Training

**K2 / Abruzzengrat** öffnet die bisherige Expedition. **F2** führt zum kurzen Klettertraining, **F7** ins Hochlager am K2, **F8** zur blauen Naht mit Schneebrücke und Spaltenbergung. Die LAN-Auswahl gilt für K2 und die blaue Naht. Für die Veyra gibt es die Soloexpedition mit Nina als optionaler Seilpartnerin und eine eigene Übung an der Quarzstufe.

## Start und Build

**K2 starten.cmd** öffnet den lokalen Windows-Build im Nachbarordner **SUMMIT-K2-UE-0.18**. Für einen frischen Checkout **SummitK2.uproject** mit der C++-Werkzeugkette für UE 5.6.1 kompilieren. **Tools/BuildWindows.ps1** erstellt das Windows-Paket. Die Startkarte **K2_Transfer** behält den ursprünglichen Import. Im Spiel baut C++ die gewählte Welt aus ihren eigenen Geländedaten.

Quellcode, Unreal-Inhalte und vorbereitete Spieldaten liegen im Repository. Windows-Pakete, Spielstände und Testfilme bleiben lokal. [K2-Daten](SourceData/Notices/K2_DATEN.md) · [Eis, Fels und Audio](SourceData/Notices/Alpine.md) · [Quellen](SourceData/Notices/Quellen.txt)
