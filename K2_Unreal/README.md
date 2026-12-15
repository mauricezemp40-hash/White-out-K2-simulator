# SUMMIT WHITEOUT · Veyra

**0.16.0 · Unreal Engine 5.6.1 · Windows x64 · Spielbare Entwicklungsfassung**

![Spiegelsee](Tests/Basislager.png)

## Vom Spiegelsee zur Veyra

Du stehst auf 4.120 Metern. Nimm mit **U** den Rucksack mit und schlag mit **M** das Feldbuch auf. Die erste Etappe führt nach Nordosten über die geteilte Platte zum Schmelzbach. Suche dir dort die direkte Linie durchs Glasfeld oder den Umweg über den Kiesbogen. Vier Hochlager liegen zwischen See und Gipfel. Nach dem Gipfel auf 7.486 Metern zählt die Rückkehr.

Mit **Q** wechselst du zwischen den Augen der Figur und der Schulterkamera. **1** und **2** ziehen die Geräte einzeln. Am Blauen Tor mit **F** in Kletterstellung wechseln, beide Maustasten nacheinander kurz drücken und loslassen. Mit **W** aufsteigen und abwechselnd nachsetzen. Ein weiter Schlag kann unter der Wölbung abprallen.

![Blaues Tor](Tests/Gipfelblick.png)

[Bedienung, Tests und Grenzen](START.md) · [Wegpunkte](SourceData/Tour/Veyra.csv) · [Bewegungsprofil](SourceData/Tour/VeyraMovement.csv)

## K2 und Training

**K2 / Abruzzengrat** öffnet die bisherige Expedition. **F2** führt zum kurzen Klettertraining, **F7** ins Hochlager am K2, **F8** zur blauen Naht mit Schneebrücke und Spaltenbergung. Die LAN-Auswahl gilt für K2 und die blaue Naht. Für die Veyra gibt es die Soloexpedition mit Nina als optionaler Seilpartnerin und eine eigene Übung an der Quarzstufe.

## Start und Build

**K2 starten.cmd** öffnet den lokalen Windows-Build im Nachbarordner **SUMMIT-K2-UE-0.16**. Für einen frischen Checkout **SummitK2.uproject** mit der C++-Werkzeugkette für UE 5.6.1 kompilieren. **Tools/BuildWindows.ps1** erstellt das Windows-Paket. Die Startkarte **K2_Transfer** behält den ursprünglichen Import. Im Spiel baut C++ die gewählte Welt aus ihren eigenen Geländedaten.

Quellcode, Unreal-Inhalte und vorbereitete Spieldaten liegen im Repository. Windows-Pakete, Spielstände und Testfilme bleiben lokal. [K2-Daten](SourceData/Notices/K2_DATEN.md) · [Quellen](SourceData/Notices/Quellen.txt)
