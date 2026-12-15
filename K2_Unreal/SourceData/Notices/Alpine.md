# Veyra 0.18 · Oberflächen und Klang

Die vier JPEG-Dateien in SourceData/Alpine sind unveränderte Karten in 2K mit lokalen Dateinamen. Beide Anbieter veröffentlichen diese Materialien unter [CC0](https://creativecommons.org/publicdomain/zero/1.0/).

* [Dark Rock von Amal Kumar, Poly Haven](https://polyhaven.com/a/dark_rock) liefert Slate.jpg und SlateN.jpg aus Diffuse und Normal DX.
* [Ice 002 von ambientCG](https://ambientcg.com/view?id=Ice002) liefert Skein.jpg und SkeinN.jpg aus Color und NormalDX im Paket Ice002_2K-JPG. [Lizenz](https://docs.ambientcg.com/license/)

Die WAV-Dateien Contact_00 bis Contact_17 entstehen aus gefiltertem Rauschen und Impulsen in Tools/alpine_audio.py. Tools/veyra_material.py importiert fehlende Dateien mit Unreal Python und baut M_Veyra aus Veyra.ush.

Die 21 zusätzlichen WAV-Dateien Alpine_00 bis Alpine_20 wurden mit Tools/foley.py synthetisch erzeugt. Die sieben Gruppen enthalten je drei Varianten. Zum Himmel gehören Aurora.ush und M_VeyraSky. Shell.ush und M_StormShell zeichnen Gewebe und Reif. Die Veyra und das Panorama sind fiktive Geometrie.
