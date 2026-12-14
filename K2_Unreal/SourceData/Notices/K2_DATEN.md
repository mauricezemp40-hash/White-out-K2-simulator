# K2-Höhendaten

Produced using Copernicus WorldDEM-30 © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

| Merkmal | Wert |
| --- | --- |
| Datensatz | Copernicus DEM GLO-30 Public, AWS-Veröffentlichung des Copernicus DEM 2021, Cloud Optimized GeoTIFF |
| Kachel | `Copernicus_DSM_COG_10_N35_00_E076_00_DEM.tif` |
| Abruf | 3. Dezember 2026, erneut geprüft am 13. Dezember 2026 |
| SHA-256 Rohkachel | `362c08afd374afb88ac380a34b3ac3536e750f2d339d259075f01e659073473f` |
| Horizontales Bezugssystem | WGS84, EPSG 4326, PixelIsPoint |
| Höhenbezug | EGM2008, EPSG 3855 |
| Ausschnitt Südwest / Nordost | `35.828611° N, 76.463333° E` / `35.911111° N, 76.555833° E` |
| Extrakt | 334 × 298 Messpunkte, 25.087 m Ost-West × 30.821 m Nord-Süd im lokalen Maßstab |
| Höhen im Ausschnitt | 4.904,85–8.570,56 m, keine ungültigen Höhen im Import erkannt |
| SHA-256 Spieldaten | `7fbe569d283a9fd6d09c7c1653e7dadae618bada75ac5e9ba9cf53c16362f309` |

[Direkte Kachel](https://copernicus-dem-30m.s3.amazonaws.com/Copernicus_DSM_COG_10_N35_00_E076_00_DEM/Copernicus_DSM_COG_10_N35_00_E076_00_DEM.tif) · [AWS-Datensatz](https://registry.opendata.aws/copernicus-dem/) · [COG-Verarbeitung](https://copernicus-dem-30m.s3.amazonaws.com/readme.html) · [Copernicus-Produktbeschreibung und Lizenzhinweise](https://dataspace.copernicus.eu/explore-data/data-collections/copernicus-contributing-missions/collections-description/COP-DEM)

## Unity 0.5

Die Spielwelt nutzt +X nach Osten und +Z nach Norden. Eine Unity-Einheit entspricht einem Meter. Die interne Höhe liegt 4.900 m unter der angezeigten Höhe. Art/Karakoram.py prüft die Rohkachel gegen den SHA-256-Wert und alle Höhen in Assets/Resources/K2.bytes. Es erzeugt das äußere Panorama K2Range.bytes aus derselben Kachel mit dreifacher Schrittweite.

```powershell
python Art/Karakoram.py C:/Daten/Copernicus_DSM_COG_10_N35_00_E076_00_DEM.tif
```

Für den Aufruf werden NumPy und Pillow benötigt. Die zwei Binärdateien sind bereits im Unity-Projekt. Das Spiel funktioniert offline.

Assets/Grat/NorthernTraverse.cs unterteilt jedes Rasterintervall vierfach. Das Spiel erhält alle Originalwerte. Kleine Unebenheiten, Schneeabsätze für Zelte und Felsgruppen sind ergänzt. Die Karte nutzt das verfeinerte Geländegitter. Einzelne Felsblöcke und Zelte können darüber hinausragen. Die höchsten Originaldaten erreichen 8.570,56 m. Die Angabe 8.611 m im Menü ist die nominelle Gipfelhöhe. Der Messpunkt und das Maximum des Rasters liegen leicht auseinander.

Lager und Gipfel verwenden die geografischen Koordinaten auf Seite 3 des [GPS-Berichts von K2 60 Anni Dopo](https://www.montagna.tv/wp-content/uploads/2014/10/Nota-misurazione-K2-pagine-per-web-ita.pdf). Die Hochzelte stehen an benachbarten Stellen. Die Höhenanzeigen folgen dem Modell. Seit 0.8 ergänzt ein separates Gipfelmodell das Raster. Die Spielkarte eignet sich nicht zur Navigation am Berg.

## Ergänzungen in 0.6

Eisbrüche, Spalten, die kleinen Felsgruppen und ihre Kollisionsflächen sind für das Spiel modelliert. Das veränderte Relief einer Spalte kann auch zwischen den Stützpunkten des Geländerasters von der Karte abweichen. Die dargestellten Wind-, Temperatur- und Wetterwerte stammen aus einer Spielsimulation.

## Gelände in 0.8

Das Grundraster behält die 99.532 Höhenproben. Geröll, Gletscherspalten,
Gneisrippen, die Kanten der Hängegletscher und die Schneeauflage zwischen
den Messpunkten sind für das Spiel modelliert. Die zusätzlichen Fels-
und Eiskörper liegen auf dem Raster und können über die Höhenlinien der
Karte hinausragen. Ihre genauen Positionen sind keine Vermessungsdaten.

Am Gipfelpunkt ergibt die Interpolation des Satellitenrasters 8.565,59 m.
Für die letzten Meter verwendet das Spiel eine zusätzliche modellierte
Oberfläche bis zur nominellen Gipfelhöhe von 8.611 m. Ihre Form dient dem
Spiel. Sie ist keine Messung der Schneehöhe. `SummitCrown.cs` erzeugt
daraus die sichtbare Kuppe, die Höhenabfrage und die Kollisionsflächen.

