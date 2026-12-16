# Veyra 0.18 · Oberflächen und Klang

Die vier JPEG-Dateien in SourceData/Alpine sind unveränderte Karten in 2K mit lokalen Dateinamen. Beide Anbieter veröffentlichen diese Materialien unter [CC0](https://creativecommons.org/publicdomain/zero/1.0/).

* [Dark Rock von Amal Kumar, Poly Haven](https://polyhaven.com/a/dark_rock) liefert Slate.jpg und SlateN.jpg aus Diffuse und Normal DX.
* [Ice 002 von ambientCG](https://ambientcg.com/view?id=Ice002) liefert Skein.jpg und SkeinN.jpg aus Color und NormalDX im Paket Ice002_2K-JPG. [Lizenz](https://docs.ambientcg.com/license/)

Die WAV-Dateien Contact_00 bis Contact_17 entstehen aus gefiltertem Rauschen und Impulsen in Tools/alpine_audio.py. Tools/veyra_material.py importiert fehlende Dateien mit Unreal Python und baut M_Veyra aus Veyra.ush.

Die 21 zusätzlichen WAV-Dateien Alpine_00 bis Alpine_20 wurden mit Tools/foley.py synthetisch erzeugt. Die sieben Gruppen enthalten je drei Varianten. Zum Himmel gehören Aurora.ush und M_VeyraSky. Shell.ush und M_StormShell zeichnen Gewebe und Reif. Die Veyra und das Panorama sind fiktive Geometrie.

## Veyra 0.20

Die 20 Landschaftsstudien und vier Ausrüstungsstudien im Tourenatlas wurden für dieses Projekt mit OpenAI ImageGen generiert. Dasselbe gilt für die vier Panoramen North, East, South und West und die Materialvorlagen Cascade, Schist, Shale und Bubbles. Die Bildaufträge stehen in [Bildprompts.md](../Atlas/Bildprompts.md). Die zugesandten Fotografien dienen als visuelle Referenz.

Tools/icefall_audio.py erzeugt die 15 weiteren Tondateien Alpine_21 bis Alpine_35 mit NumPy. Tools/relief_blender.py erstellt die 13 Modelle in Veyra-Eisfall.blend und exportiert sie als Relief.bytes. Das Material M_VeyraPowder nutzt Powder.ush für Schneestaub und verwehten Pulverschnee.
