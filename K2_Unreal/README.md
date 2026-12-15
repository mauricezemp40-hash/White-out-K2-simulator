# SUMMIT WHITEOUT · K2
**0.13.0 · Unreal Engine 5.6.1 · Windows x64 · Spielbarer Entwicklungsstand**

![Spielstart im Basislager](Tests/Basislager.png)

Im Training führen zwei Wege um den mittleren Felskopf. Links warten zwei Eisstufen, rechts eine kürzere Wand über der Spalte. Geh bis zum Hochzelt, tritt mit **F** ein und kehre auf der anderen Seite zurück. Erst im Basislager zählt die Runde. Wer vorher umdreht, bekommt eine eigene Rückkehrwertung.

**H** zeigt die Bedienung. **M** öffnet die Karte. **F2** wechselt zwischen Training und Abruzzengrat und startet den jeweiligen Modus neu. Auf dem langen Weg geht es über vier Lager zum Gipfel und wieder hinunter. **F7** ist ein Testeinstieg bei Lager IV. Expeditionshöhen, Wege und Gefahren sind für das Spiel gestaltet. Für echte Touren ist die Karte ungeeignet.

[Spielstart, Tasten und Testprotokoll](START.md) · [Gipfelblick](Tests/Gipfelblick.png) · [Geländedaten](SourceData/Notices/K2_DATEN.md) · [Quellen](SourceData/Notices/Quellen.txt)

## Start

Auf dem Entwicklungsrechner startet **K2 starten.cmd** den separaten Windows-Build. Bei einem frischen GitHub-Download zuerst **SummitK2.uproject** mit der C++-Werkzeugkette für UE 5.6.1 kompilieren. Die Karte **K2_Transfer** zeigt im Editor den Import. Erst **Play** schaltet auf die steuerbare Figur und das Spielgelände um.

Quellcode, Unreal-Inhalte und die für das Spiel benötigten vorbereiteten Daten liegen hier im Repository. Die eigenständige Windows-EXE liegt separat auf dem Entwicklungsrechner. Der Unity-Stand bleibt erhalten.
