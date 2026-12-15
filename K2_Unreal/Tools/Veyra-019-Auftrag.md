# SUMMIT WHITEOUT — Veyra
## Entwicklungsauftrag für die Südwand, Fassung 0.19

Arbeite im vorhandenen Unreal-Projekt von SUMMIT WHITEOUT. Ausgangspunkt ist die spielbare Windows-Fassung 0.18. Entwickle die Veyra als eigenständigen, fiktiven Berg weiter. Bewahre ihre Geografie mit dem Spiegelsee auf 4.120 Metern, vier Hochlagern und dem Gipfel auf 7.486 Metern. Der Aufstieg endet spielerisch erst mit der Rückkehr. Dieser Text beschreibt das gewünschte Erlebnis und die Kriterien, an denen ein neuer Stand gemessen wird. Er ist ein Auftrag und kein Bericht über bereits fertige Funktionen. Trenne in der Auslieferung zwischen tatsächlich gebauten, teilweise ausgeführten und noch offenen Punkten.

### Was die erste Minute an der Wand erzählen soll

Starte am Fuß des Blauen Tors. Aus der normalen Schulteransicht erkennst du die steile Fläche über dem schmalen Vorfeld. Ein glatter dunkelblauer Bereich schneidet in eine milchige Schicht. Oben hat sich ein weißer Saum gebildet. Das Licht lässt das Eis tief wirken. Der Bergsteiger hebt den Kopf. Als du F drückst, nimmt er seine Geräte zur Hand. Schaust du hinunter, erkennst du die Knie im Stoff, zwei unterschiedlich weit vorstehende Stiefel, das Seil am Gurt und den schmalen Streifen Boden unter dir. Beim ersten Kontakt bleibt die Spitze am gewählten Ort. Der Arm beugt sich, sobald du dich näher an den Griff bewegst. Ein Geräusch und wenige fortspringende Splitter geben dir Rückmeldung. Du siehst, woher dein Gewicht gerade getragen wird.

Ein paar Züge später versperrt dir eine Wulst den direkten Weg. Du kannst einen kürzeren Schlag versuchen oder seitlich in die schattige Rinne ausweichen. Beim Wechsel nach links löst sich ein Fuß. Die Hüfte wandert langsam über den anderen. Der freie Stiefel streicht mit der Spitze über das Eis und setzt weiter links auf. Die Faust der belasteten Hand bleibt stehen. Die Bewegung wirkt anstrengend und kontrollierbar. Wenn du beim Queren zu weit willst, erkennst du am langen Arm und an der fehlenden Fußstütze den Grund, warum es stockt. Ein kurzer Hinweis hilft beim ersten Versuch. Nach einigen Zügen solltest du ihn kaum noch brauchen.

Halte Q. Die Kamera schwenkt sanft über deine Schulter zurück. Du erkennst das helle Profil deiner Jacke vor der Wand, die letzte Sicherung unter dir und das Gelände tief unten zwischen deinen Beinen. Drehe die Sicht zur Seite. Jetzt siehst du den Abstand zwischen Brust und Eis und erkennst eine bessere Position für den nächsten Zug. Das Loslassen führt dich genau zu deiner alten Blickrichtung zurück. Du hast keinen Griff verbraucht, keinen Tritt gesetzt und keinen Zentimeter Höhe geschenkt bekommen. Die Kamera hilft dir, die Situation zu verstehen. Anschließend triffst du deine Entscheidung selbst.

Ein Fehler darf diese Szene spannender machen. Ein Fuß rutscht ab. Der Körper dreht sich um die verbleibenden Kontakte. Die Schulter trifft das Eis, das Seil kommt unter Last und die Beine pendeln nach vorne. Nach dem ersten Schreck kannst du dich ausrichten und weiterklettern. Vielleicht ist jetzt der rechte Fuß verletzt. Du überlegst, ob du weiter aufsteigen oder zum letzten Zelt zurückgehen willst. Sorge dafür, dass eine solche Entscheidung auch nach dem ersten imposanten Panorama noch lange in Erinnerung bleibt.

### Leitlinien für die Umsetzung

Beginne mit den Fehlern, die den Spieler unmittelbar an der Steuerung hindern. Die vorhandene Figur, die Kamera und die Kontaktberechnung müssen dieselbe Körperhaltung beschreiben. Nutze die existierende Simulation mit festen Zeitschritten, die getrennten Spielstände und das Übungsgelände. Prüfe zunächst isolierte Bewegungen am Blauen Tor, dann weitere Hangrichtungen und schließlich die komplette Tour. Erhalte die ältere K2-Expedition und ihre Übungsmodi. Änderungen an gemeinsamen Dateien müssen auch mit den bisherigen Spielfiguren funktionieren. Vermeide einen Umbau, der die älteren Spielstände ohne erkennbaren Vorteil unbrauchbar macht.

Verwende die eingereichten Bilder in der Reihenfolge der sechs Sendungen als visuellen Vergleich. Übernimm Formen, Lichtverhältnisse, Größenordnungen und erkennbare Bewegungsphasen in eigene Modelle und Materialien. Das Projekt braucht keine abfotografierten Herstellerzeichen, Bildunterschriften oder Wasserzeichen. Führe bei zusätzlichen externen Inhalten einen Herkunftsnachweis. Für das Panorama darf eine Kombination aus gestaffelten Fernbergen und Bildflächen gewählt werden, sofern sie sich bei einer Kamerafahrt und bei wechselndem Wetter stimmig verhält. Die Veyra selbst muss als begehbare Welt erhalten bleiben. Rein dekorative Bereiche außerhalb der Karte dürfen dem Spieler keinen begehbaren Anschluss vortäuschen.

Arbeite die folgenden fünfzig Punkte in der angegebenen Abhängigkeit ab. Bei knapper Zeit haben funktionierende Eingaben, eindeutige Kontakte, Kamerasicherheit und der Schutz bestehender Spielstände Vorrang. Bewerte danach die optische Wirkung aus normalem Spielabstand. Ein detaillierter Handschuh, der beim Ausholen mitten durchs Bild schnellt, braucht zuerst eine bessere Bahn. Nimm jede Verbesserung aus der Sicht eines Spielers ab, der eine Hand an der Maus hat und mit der anderen gleichzeitig mehrere Befehle ausführen muss.

## I. Körper und Kletterbewegung

### 01 · Der Blick auf den eigenen Körper

Zeige beim Blick nach unten beide Oberschenkel, die Knie, Unterschenkel und Schuhe der tatsächlich gesteuerten Figur. Lege fest, welche Körperteile in Augennähe ausgeblendet werden müssen, damit weder Helminnenseite noch Jackenkragen die Sicht verdecken. Der Gürtel darf am unteren Rand ins Bild kommen. Er gibt dem Seil einen nachvollziehbaren Ursprung. Nutze für den Blick aus den Augen dieselben Stützpunkte wie für die Außenkamera. Kontrolliere den Übergang beim Absenken des Blickes in kleinen Schritten. Es darf keine Stelle geben, an der plötzlich beide Beine verschwinden. Betrachte anschließend die Figur von der Seite und vergiss auch die Stellung beim Abstieg nicht.

### 02 · Eine tatsächlich begehbare Querung

A und D sollen entlang der lokalen Wand nach links und rechts führen. Der Körper muss sich dabei auf einer Fläche bewegen, deren Richtung sich auch im Verlauf einer kurzen Querung ändern kann. Bestimme die seitliche Richtung an der aktuellen Wand und untersuche benachbarte Kontaktmöglichkeiten. Ein seitlicher Schritt sollte möglichst wenig Höhe verändern. Stelle sicher, dass beim Nachsetzen eines Geräts ein neuer Kontakt seitlich vor dem Körper erreichbar ist. Eine Eingabe darf an einer glatten Stelle nicht das gesamte Bewegungsbudget durch einen Sprung in der Höhenberechnung verlieren. Teste eine Querung von mindestens zwei Körperbreiten in beiden Richtungen und eine anschließende Rückkehr über dieselbe Linie.

### 03 · Arme mit fester Länge

Behandle Oberarm und Unterarm als zwei feste Abschnitte zwischen Schulter, Ellenbogen und Handgelenk. Positioniere den Ellenbogen so, dass er sich nachvollziehbar nach außen und unten beugt. Bleibt das Gerät über der Schulter im Eis, richte den Griff unterhalb seines Kopfes aus. Wenn ein Ziel zu weit entfernt ist, beende die Reichbewegung sichtbar kurz davor oder ändere die Körperposition innerhalb der verfügbaren Stützen. Vermeide eine optische Verbindung durch eine immer länger werdende Röhre. Protokolliere bei extremen Posen die Abstände zwischen den Gelenken. Bei einer seitlichen Drehung der Kamera dürfen die Abstände ebenso wenig wachsen wie bei einem langen Schlag.

### 04 · Füße getrennt anheben und setzen

Erhalte die bekannte Kombination aus Alt und linker oder rechter Maustaste. Der gewählte Fuß löst sich sichtbar, zieht ein wenig von der Wand fort und hebt sich zum neuen Kontakt. Vermeide einen Sprung im Bild, wenn der neue Kontakt direkt neben dem alten liegt. Richte die Schuhspitze zur Wand und die Sohle so aus, dass die Steigeisen die Fläche nachvollziehbar berühren. Der zweite Fuß darf unterdessen stehen bleiben. Teste links tief und rechts hoch, danach die umgekehrte Stellung. Prüfe zusätzlich die erste Bewegung nach dem automatischen Wechsel in die Kletteransicht. Ein leerer Kontakt darf keine belastete Stütze darstellen.

### 05 · Gewicht über die Hüfte verschieben

Mache die Stützseite am Rumpf erkennbar. Befindet sich der linke Fuß allein an der Wand, verschiebt sich der Schwerpunkt leicht nach links. Beim Greifen rechts dreht sich die rechte Schulter zur Wand. Die Hüfte darf der Hand mit kleiner Verzögerung folgen. Lass die Ausrüstung jeweils etwas später reagieren, damit man die Masse des Rucksacks spürt. Am Ende der Bewegung findet der Körper wieder eine stabile Haltung. Prüfe die Seitenverlagerung auch bei diagonaler Eingabe. Der Rumpf darf sich unter wechselnden Befehlen weder hektisch schütteln noch weit aus dem Gurt schieben. Die Verschiebung bleibt begrenzt und endet weich.

### 06 · Natürlich gebeugte Knie

Lass ein hoch gesetztes Bein im Knie stärker beugen. Die Schuhspitze ist der Kontaktpunkt, das Knie liegt zwischen Hüfte und Fuß und weicht je nach Seite ein wenig nach außen aus. Prüfe bei geringem Wandabstand, ob für die Beugung genügend Platz bleibt. Ein weit herausstehender Absatz kann eine neue Fußposition oder etwas mehr Abstand des Beckens erfordern. Das Knie darf sich beim Wechsel der Stützseite nicht rückwärts durchstrecken. Ein freier Fuß soll nach einem Ausrutscher mit Verzögerung nach unten fallen. Sobald ein neuer Halt besteht, muss die Schwingung des freien Beins zuverlässig enden.

### 07 · Ausholen aus Schulter und Ellenbogen

Beginne einen Schlag mit einer kleinen Bewegung im Schultergürtel. Die Hand zieht das Gerät zurück, der Ellenbogen öffnet sich und der Kopf folgt einem Bogen. Die Kraft des Schlages darf die Ausholweite verändern. Die Position des anderen Arms bleibt durch seinen Kontakt vorgegeben. Nutze kurze und lange Eingaben, um die Unterschiede am Blauen Tor zu inszenieren. Zeige den Kopf des Geräts beim höchsten Punkt kurz am oberen Rand des Bildes. Wenn der Spieler beim Ausholen die Maus bewegt, soll das Handgelenk dem neuen Ziel folgen, ohne dabei die gesamte Wand oder den ruhenden Anker zu verschieben.

### 08 · Das Gerät aus dem Eis lösen

Unterteile die Bewegung in Entlasten, Lösen, Absenken und erneutes Ausholen. Die belastete Spitze bleibt anfangs am Kontakt. Beim Entlasten dreht sich der Griff geringfügig um die Spitze. Ein kurzer Impuls löst sie aus der Fläche. Anschließend zieht die Hand das Gerät in einem kontrollierten Bogen nach unten. Ein Stück weit wird der Ellenbogen dabei sichtbar. Erst nach dieser Bewegung beginnt der folgende Schlag. Achte besonders auf schnelles Antippen und sofortiges Loslassen der Taste. Speichere eine früh losgelassene Eingabe bis zum passenden Animationsmoment. Der Spieler muss den Befehl nicht wiederholen. Prüfe, dass ein Kontakt dabei höchstens einmal verloren und einmal neu erworben wird.

### 09 · Erschöpfung an Bewegungen erkennen

Beginne bei guter Verfassung mit ruhigen Handbewegungen. Sobald die Ausdauer sinkt, verlangsamt sich das Zurückziehen leicht. Die noch freie Hand kann unruhiger werden. Ein festgesetztes Gerät muss seinen Kontakt trotzdem beibehalten. Lass die Atmung bei einer Pause stufenweise ausklingen und kleine Bewegungen der Jacke damit zusammenpassen. Spieler, die Kamerawackeln deaktivieren, sollen den Zustand weiterhin am Körper und im Ton erkennen. Prüfe den Fall, dass während starker Erschöpfung ein neuer Tritt gesetzt wird. Das kurze Zittern darf die Zielfläche nicht so stark verschieben, dass ein eigentlich zulässiger Griff zufällig scheitert.

### 10 · Ausstieg über eine Kante

Führe die Figur bei einer erreichbaren Oberkante über mehrere Posen auf sicheren Boden. Zuerst verlagert sich der Oberkörper nach vorne. Eine Hand stützt, das höher stehende Knie zieht nach und dann streckt sich die Figur auf. Prüfe vor dem Wechsel, ob für beide Füße und den Rumpf Platz vorhanden ist. Ein dünner Vorsprung ohne Stehfläche darf keinen automatischen Ausstieg auslösen. An einer seitlich verlaufenden Kante muss die Kamera lange genug bei der Figur bleiben, damit der Spieler seine nächste Bewegungsrichtung erkennt. Teste den Ausstieg von links und rechts und das kontrollierte Zurückgehen an einer zu schmalen Kante.

## II. Kamera und Orientierung

### 11 · Die Außenansicht an der Wand

Nutze Q als gehaltene Taste an der Wand. Am Boden soll dieselbe Taste weiterhin die Schulter wechseln. Platziere die Kamera für den ersten Überblick ein paar Meter hinter dem Bergsteiger und etwas über dessen Schwerpunkt. Die Figur soll vom Helm bis zu den Steigeisen in den Bildausschnitt passen. Lasse Platz für den Weg über dem Kopf und für den letzten Sicherungspunkt unter dem Gurt. Wird Q mitten in einer Bewegung gedrückt, muss die aktuelle Pose nahtlos weiterlaufen. Ein Umschalten der Darstellung darf weder die Seilspannung verändern noch ein noch nicht gesetztes Gerät als belastet markieren.

### 12 · Freie Sicht ohne Verlust der Richtung

Während die Außenansicht aktiv ist, dreht die Maus den Blick um den Kletterer. Lege einen eigenen Winkel für diese Kamera an. Halte die Ausrichtung zur Wand, die zuletzt gewählte Schlagrichtung und die Blickhöhe des Spielers unabhängig davon fest. Beim Loslassen von Q findet der Spieler seine ursprüngliche Sicht wieder. Ein Unterbrechen durch Pause, Sturz oder Kletterausstieg soll den Blick in einen gültigen Zustand überführen. Teste auch, wie sich ein Gelegenheitsnutzer verhält, der beim Schauen beide Maustasten betätigt. Verhindere unbeabsichtigte Schläge während einer reinen Kameradrehung und zeige die Bedienung möglichst knapp.

### 13 · Bewegung zwischen den Perspektiven

Lasse die Kamera beim Übergang beschleunigen und vor dem Ziel abbremsen. Als Ausgangspunkt sind ungefähr vier Zehntelsekunden sinnvoll. Das Ergebnis soll bei unterschiedlichen Bildraten vergleichbar aussehen. Vermeide eine Fahrt durch Hinterkopf und Rucksack. Blende die obere Körperhälfte erst ein, sobald die Kamera ausreichend weit entfernt ist. Prüfe die Gegenrichtung mit besonderer Sorgfalt. Die großen Geräte für die Nahansicht und die Geräte der Außenansicht dürfen an keiner Stelle gleichzeitig über der Schulter schweben. Unterbrich den Übergang nach der Hälfte durch Loslassen. Die Kamera soll von ihrer momentanen Position zurückfahren und dabei nicht zuerst an einen Endpunkt springen.

### 14 · Tiefe beim Blick nach unten

Führe den Blick vom Gurt entlang des Seils über den letzten Kontakt zur Wand unter der Figur. Das Seil muss auch bei steilem Blickwinkel eine erkennbare Breite behalten. Helle es bei starker Entfernung behutsam mit dem Dunst auf. Vermeide eine durchgehende leuchtende Linie, die den Weg durch das gesamte Tal verrät. Auf dem Vorfeld sollen alte Spuren, verstreute kleine Felsbrocken oder eine zweite Figur einen Maßstab liefern. Kontrolliere den Blick auf der ersten niedrigen Stufe und an einer hohen Querung. Der Unterschied muss sich aus dem Gelände ergeben. Ein starker künstlicher Zoom würde die Distanz verfälschen.

### 15 · Höhe und räumliche Staffelung

Baue das Bild in mehreren Entfernungsbereichen auf. In Griffweite liegen Eis mit scharfen Bruchrändern und das Material der Handschuhe. Im mittleren Bereich zeichnen sich Rippen, Eisfälle und Seilpartner klar ab. Das Tal bekommt eine schwächere Farbsättigung und weichere Kontraste. In großer Entfernung müssen einzelne Gipfel noch an ihren Silhouetten unterscheidbar sein. Ein naher Grat zieht beim Drehen der Kamera deutlich schneller durchs Bild als eine weit dahinter liegende Kette. Prüfe diesen Effekt auch in Bewegung. Dunst muss die Entfernung verständlich machen, ohne bei heiterem Wetter die entscheidenden Formen der Südwand zu verdecken.

### 16 · Schutz vor Kameraüberschneidungen

Kontrolliere den gesamten Weg zwischen Kameraziel und gewünschtem Standort. Berücksichtige eine kleine räumliche Reserve um die Linse, damit die Bildecken in engen Passagen nicht ins Eis geraten. Bei einem Hindernis verkürzt sich der Abstand schnell. Sobald der Raum frei ist, darf die Kamera etwas langsamer zum normalen Abstand zurückkehren. Untersuche den Sonderfall einer fast senkrechten Wand mit geringer Ausladung. Der Kamerastandort kann über dem berechneten Boden liegen und trotzdem durch die Fläche sehen, wenn ein Zwischenpunkt verdeckt ist. Kontrolliere auch den Eisbogen, das seitliche Vorbeigehen an einem Zelt und die Landung nach einem Sturz.

### 17 · Ein Bild von der eigenen Expedition

Erweitere die vorhandene Möglichkeit, die Anzeigen auszublenden, zu einem Fotomodus. Die wichtigsten Funktionen sind ein ruhiger Bildausschnitt, eine stufenlos einstellbare Entfernung, eine wählbare Brennweite und ein sicherer Weg zurück ins Spiel. Nutze für Lichtvarianten eine Vorschau, falls das Ändern der Uhrzeit sonst einen Wetterzyklus oder die Vorräte verändern würde. Ein Foto soll keinen Spielfortschritt schreiben. Gib bei einer Aufnahme eine knappe Bestätigung mit einem auffindbaren Speicherort. Teste die Funktion auf einem Grat und im Lager. Kontrolliere nach Rückkehr, dass weder das Sichtfeld der Fotokamera noch eine angehaltene Simulation im normalen Spiel zurückbleibt.

## III. Hände, Schuhe und Ausrüstung

### 18 · Silhouette der beiden Eisgeräte

Entwerfe einen eigenen Satz technischer Eisgeräte. Die Seitenansicht soll einen deutlich gebogenen Schaft, einen schlankeren Mittelteil und einen abgesetzten unteren Griff zeigen. Halte die Klinge im Verhältnis zum Kopf fein. Die Öffnungen und Übergänge im Metall sollen auch vor hellem Schnee als Formen erkennbar bleiben. Verwende an der rechten und linken Seite kleine farbliche Unterschiede, damit man die Schlagfolge auf einen Blick verfolgen kann. Richte das Modell am Griffpunkt und an der tatsächlichen Spitze aus. Auch wenn der Schaft schräg gehalten wird, müssen beide Enden mit der Hand und dem gewählten Punkt im Eis übereinstimmen.

### 19 · Metall aus der Nähe

Gib der metallischen Fläche mehrere Stufen der Rauheit. Die polierten Kanten greifen Licht anders auf als eine matte Beschichtung. An häufig berührten Stellen wirkt die Farbe etwas abgetragen. Nutze feine unterschiedliche Kratzer statt eines einheitlichen hellen Rauschens. Die Schraubenköpfe dürfen im Seitenlicht kurz aufblitzen, bei grauem Himmel bleibt die Form durch die Kanten sichtbar. Kontrolliere die Geräte in der Auflösung, in der gespielt wird. Wenn ein Detail nur in einer extremen Vergrößerung wirkt, überlege, ob es als Materialdetail günstiger wäre. Reserviere echte Geometrie vor allem für Klinge, Griffschutz und Außenkontur.

### 20 · Griff und Handposition

Passe die Form des unteren Griffs an eine geschlossene Hand mit dickem Handschuh an. Ein kleiner Vorsprung unter dem kleinen Finger und ein zweiter oberhalb der Hand geben dem Gerät eine klare Richtung. Im Material soll die Gummierung erkennbar dunkler und matter sein. Sorge für fließende Übergänge zwischen schmalen und breiteren Stellen. Wenn der Griff beim Ansetzen nach innen rotiert, folgt die Hand als gemeinsame Einheit. Ein versetzter Griff darf nicht wie ein zweiter Stab neben der Faust aussehen. Prüfe die Kontur bei drei unterschiedlich starken Ausholbewegungen und bei der Rückkehr in die Ruhehaltung.

### 21 · Volumen der Expeditionshandschuhe

Modelliere eine weich gewölbte Handfläche mit verstärktem Handrücken, getrenntem Daumen und breiten Fingern. Lege eine Manschette um das Handgelenk, die sich mit dem Ärmel überschneidet. Bei jeder Bewegung muss die Verbindung geschlossen bleiben. Der Schnitt eines dicken Kältehandschuhs zeigt an den Knöcheln Polsterung und an der Innenfläche einen dunkleren griffigen Bereich. Setze Nähte sparsam an Stellen, an denen sie die Form erklären. Teste mit hellem und dunklem Hintergrund. Der Umriss muss sofort als geschlossene Hand lesbar sein. Ein kugelförmiger Handschuh mit einigen lose danebenliegenden Fingern wäre als Nahmodell zu ungenau.

### 22 · Greifen und Öffnen

Gib jedem Finger eine eigene Ausgangslage und eine leicht andere Länge. Beim Schließen legen sich die Finger von außen um den Griff. Der Daumen liegt quer dazu. Der große Handschuh darf im Profil etwas zusammengedrückt wirken. Beim Ansetzen einer Sicherung ändert sich die Handhaltung, weil dort ein anderer Gegenstand gehalten wird. Wenn nur eine kleine Zahl unterschiedlicher Posen möglich ist, priorisiere das Halten, das Entlasten und die Arbeit an der Sicherung. Achte auf die Reihenfolge beim Gerätewechsel. Die Finger müssen sich lösen, bevor das Gerät die Hand verlässt. Prüfe den Übergang in beiden Ansichten und bei abgebrochenem Bohren.

### 23 · Bewegliche Schlaufen und Kleinteile

Verbinde die Schlaufe an zwei optisch nachvollziehbaren Punkten mit dem Gerät und dem Handgelenk. Gib der Mitte ein wenig Durchhang. Beim raschen Absenken bleibt sie kurz zurück, schwingt nach und beruhigt sich wieder. Berücksichtige die Blickrichtung, damit eine Schlaufe selten die Mitte des Bildes kreuzt. Kleinteile am Klettergurt können eine verwandte Bewegung benutzen, sollen aber eine andere Länge und Trägheit besitzen. Beim Stillstehen im Lager fällt die Bewegung fast vollständig ab. Prüfe, ob sie nach einem Ortswechsel oder einer Wiederherstellung des Spielstands sofort auf eine normale Länge zurückgesetzt wird.

### 24 · Bergschuhe und Steigeisen

Übernimm aus den Schuhreferenzen die hohe isolierende Gamasche, eine breite verstärkte Kappe, die profilierte dunkle Sohle und den farblich abgesetzten Rand. Die vorderen Zacken des Steigeisens stehen ein Stück vor dem Schuh. Seitliche Zacken und die Verbindung unter der Sohle müssen beim Blick nach unten sichtbar sein. Im Schnee verdeckt die Oberfläche einen passenden Anteil davon. Auf blankem Eis soll die vordere Kontur den Kontakt klar darstellen. Wenn ein Fuß frei hängt, kippt die Schuhspitze leicht nach unten. Beim nächsten Kontakt richtet sie sich zur Wand. Schaue dir die Schuhe besonders beim Queren über eine schräg verlaufende Rinne an.

### 25 · Schnee auf der Kleidung

Speichere die Menge an anhaftendem Schnee als veränderlichen Zustand. Beim längeren Gehen im Pulver werden zuerst Schuhe und Hosenbeine weiß. Bei Gegenwind sammelt sich Reif an der windzugewandten Seite von Kapuze, Handschuhen und Schulter. Schütze die Unterseiten des Rucksacks und die tieferen Stofffalten vor gleichmäßigem Überzug. Lasse bei trockenem Wetter und im Zelt die ursprüngliche Farbe langsam wieder hervortreten. Beim Ausschütteln oder bei einem kräftigen Schritt löst sich ein Teil des lockeren Schnees. Vergleiche denselben Charakter in einem klaren Ausgangsbild, nach einem Sturm und nach einer Erholungspause. Seine Kleidung muss in allen drei Bildern wiedererkennbar bleiben.

## IV. Abstürze und ihre Folgen

### 26 · Kollision entlang der ganzen Fallbahn

Prüfe zwischen der alten und der neuen Körperposition auch die Strecke, die in einem einzigen Simulationsschritt zurückgelegt wird. Bei hoher Fallgeschwindigkeit kann ein schmaler Felsvorsprung sonst übersprungen werden. Berücksichtige neben den Füßen den Bereich von Becken, Brust und Kopf. Bestimme, welche Fläche zuerst getroffen wird. Die Bewegung senkrecht auf diese Fläche verliert einen großen Anteil ihrer Geschwindigkeit. Die seitliche Bewegung bleibt je nach Untergrund teilweise erhalten. Ein kurzer Stoß kann den Körper vom Eis ablenken. Eine fast parallele Bewegung an einer Wand soll weiterhin ein Abrutschen ermöglichen. Verhindere ein ständiges Zurückfedern aus derselben Berührung.

### 27 · Drehung und Abfangen

Nutze beim Verlust des Kontakts die letzte sichtbare Körperhaltung und die Bewegungsrichtung. Wer seitlich abrutscht, beginnt anders zu rotieren als jemand, der beide Füße gleichzeitig verliert. Arme und Beine können mit kurzer Verzögerung folgen. Der Rucksack macht das Profil schwerer und verändert, welche Seite zuerst gegen die Wand kommt. Die Drehung braucht Grenzen, besonders wenn das Seil schon gespannt ist. Der Spieler soll beim Zuschauen die Ursache erkennen können. Zeige den Absturz von außen mit stabiler Blickführung. Vermeide eine Kamera, die jede einzelne Körperrotation übernimmt. Bei einer kurzen Landung soll sich die Figur rasch wieder fangen können.

### 28 · Zug am Klettergurt

Führe den sichtbaren Seilstrang zum Gurt. Beim Fangen soll zuerst die lose Seillänge verschwinden. Dann setzt die Verlangsamung über eine begrenzte Strecke ein. Das Becken wird gehalten, Schultern und Füße bewegen sich noch ein Stück weiter. Eine kurze Gegenbewegung schließt die erste Phase ab. Ein Geräusch der Ausrüstung und ein kräftiges Ausatmen genügen zur Bestätigung. Zeige dem Spieler, ob er noch an einem Punkt hängt. Ein zu langer ungesicherter Abschnitt kann im Spiel zum Verlust der letzten Platzierung führen. Verwende dafür nachvollziehbare Spielwerte und kennzeichne die Mechanik als vereinfachte Simulation. Vermeide Aussagen über die Belastbarkeit echter Ausrüstung.

### 29 · Beherrschbares Pendeln

Erhalte beim Spannen des Seils einen Teil der Geschwindigkeit entlang der möglichen Pendelbahn. Eine kleine Bewegung nach vorne oder zur Seite kann den Bogen verändern. Der Spieler soll darüber wieder in Reichweite der Wand gelangen. Bremse die Bewegung ohne Eingaben allmählich ab. Bei Kontakt mit einer Fläche darf das Seil die Figur nicht hindurchziehen. Zeige mit einem kurzen, ortsbezogenen Hinweis, wann F zum Wiederanfassen bereit ist. Prüfe die Rückkehr an die Wand bei mehreren Seillängen. Die Möglichkeit zum Ablassen mit C und die Bergung mit G müssen weiterhin unabhängig erreichbar bleiben, auch wenn eine Hand gerade kein Gerät trägt.

### 30 · Verletzungen nach Körperseite

Ermittle beim Aufprall die zuerst belastete Seite und die Körperregion. Speichere mindestens linken und rechten Fuß getrennt. Unterscheide eine schmerzhafte Landung von einem schweren Schaden, der die gesamte nächste Etappe beeinflusst. Die Schwere wird durch den Anteil der Bewegung in Richtung der getroffenen Fläche bestimmt. Kleine Sprünge im Lager dürfen keine Verletzung auslösen. Ein Streifen der Wand bei wesentlich höherer Geschwindigkeit kann glimpflich verlaufen, wenn die Bewegung fast parallel zur Wand war. Verwende eine kurze Sperrzeit gegen mehrfache Schadensereignisse desselben Kontakts. Zeige im Rucksack verständlich an, welche Seite betroffen und welche Funktion eingeschränkt ist.

### 31 · Ein Fußbruch verändert das Gehen

Eine schwere Fußverletzung soll das Gangbild sichtbar asymmetrisch machen. Auf der betroffenen Seite setzt die Figur kürzer auf. Der gesunde Fuß trägt das Gewicht länger. Das Becken bewegt sich anders, die Schritte werden ungleich laut und schnelle Sprints stehen vorübergehend nicht zur Verfügung. Ein Verband kann im Spiel den Schmerz reduzieren, während die eigentliche Einschränkung bestehen bleibt. Bestimme einen nachvollziehbaren Zeitpunkt für die Erholung, etwa die Rückkehr in ein ausgestattetes Lager. Ein Speichervorgang, ein Wechsel der Ansicht oder das Öffnen eines Menüs darf den Zustand nicht löschen. Prüfe beide Seiten im direkten Vergleich bei gleicher Blickrichtung und derselben Gehstrecke.

### 32 · Verletzter Fuß an der Eiswand

Beim erneuten Einstieg an der Wand soll die schwächere Seite ihren Zustand behalten. Ein mit diesem Fuß ausgeführter Tritt braucht länger, trägt weniger Gewicht oder begrenzt den nächsten Zug. Eine kleine Kennzeichnung neben der betroffenen Seite des Kontaktfeldes kann das erklären. Der Spieler muss weiterhin eine sinnvolle Wahl haben. Er kann den gesunden Fuß neu setzen, eine kürzere Bewegung ausführen oder kontrolliert Höhe verlieren. Untersuche besonders die Kombination aus geringer Ausdauer, einem verletzten Fuß und einer kurzen Querung. Die Simulation darf daraus keine unauflösbare Warteposition erzeugen, in der weder Abstieg noch Nachsetzen möglich ist.

### 33 · Die Rückkehr als Spielziel

Sorge dafür, dass eine umgekehrte Tour spielerisch anerkannt wird. Zeige auf der Karte den Weg zum letzten erreichbaren Lager und seine ungefähre Entfernung. Wer Hilfe braucht, darf eine andere Variante wählen als beim Aufstieg. Die Entscheidung, einen Gipfelversuch abzubrechen, soll sich durch erhaltene Vorräte oder einen geretteten Partner sinnvoll anfühlen. Prüfe einen Rückweg mit wenig Proviant, einer Verletzung und bereits gesetzten Ankern. Die zuvor benutzten Punkte sollten erkennbar bleiben, sofern sie nicht verloren gegangen sind. Speichere den Zustand so, dass nach dem Fortsetzen dieselbe Entscheidungssituation besteht und kein neuer Versuch erzwungen wird.

### 34 · Unterstützung durch Nina

Binde die vorhandene Partnerin in den Rückzug ein. In Reichweite kann Nina Material übernehmen oder eine bereits vorhandene Bergungsaktion unterstützen. Zeige die Übergabe am Gegenstand und in der Lastanzeige. Ein Gegenstand, den Nina trägt, darf nur einmal vorhanden sein. Bleibt die Partnerin zurück, ist er für den Spieler an seinem neuen Standort nicht erreichbar. Wird die Verbindung gelöst, muss geklärt sein, wo die Ausrüstung danach liegt. Verhindere, dass eine Hilfsfunktion in jedem beliebigen Gelände eine Versetzung durch den Berg erlaubt. Erhalte die Möglichkeit eines vollständigen Solospiels. Teste die Übergabe vor und nach dem Laden eines Spielstands.

### 35 · Das Ende eines schweren Sturzes

Lass den Körper beim letzten Aufprall zunächst ausrollen oder in einer Vertiefung zum Stillstand kommen. Ein Arm kann weiter oben am Hang liegen und ein Bein abgewinkelt bleiben. Die Haltung ergibt sich aus den letzten Kontakten. Richte das Bild auf den ruhenden Körper und seine Umgebung. Reduziere Atem und Geräusche der Bewegung, lasse den Wind kurz hörbar und zeige dann die Möglichkeiten zur Rückkehr. Verzichte auf drastische Verletzungsdarstellungen. Das Ende soll die Ursache deutlich machen, etwa einen zu langen Sturz, einen ausgerissenen Punkt oder ein ungeschütztes Abrutschen. Beim erneuten Start müssen alle vorübergehenden Bewegungsdaten sauber zurückgesetzt werden.

## V. Landschaft, Licht und Oberflächen

### 36 · Eine glaubwürdige Fernsicht

Gestalte das Panorama zuerst vom See, dann von jedem Hochlager und zuletzt vom Gipfel. Verwende die Bergbilder als Anhaltspunkt für das Verhältnis von dunklem Fels zu hellen Schneeflächen. Hinter einem tiefen Tal darf eine hohe steile Pyramide stehen. Daneben liegen niedrigere Rücken und flachere Sättel. Unterbreche eine fortlaufende Kette in regelmäßigen Abständen durch größere, asymmetrische Einschnitte. Vermeide einen gleich hohen Ring aus Spitzen um den Spieler. Wenn eine Fotokulisse verwendet wird, müssen Sonne, Wolken und Blickrichtung zu ihrer Beleuchtung passen. Bevorzuge für stark wechselnde Lichtstimmungen räumliche Geometrie mit eigenem Schattenverlauf.

### 37 · Die Entfernungen der Bergketten

Lege mindestens drei gut unterscheidbare Entfernungsbereiche fest. Die mittleren Rücken müssen in ihren Tälern einen Anschluss an die nächste Geländestufe besitzen. In großer Entfernung reichen starke Silhouetten und eine glaubwürdige Beleuchtung. Einzelne Zacken dürfen durch Wolken verdeckt sein und später wieder hervortreten. Kontrolliere die Übergänge an den Ecken der vorhandenen Höhenkarte. Eine lange, gerade Wand am Kartenrand zerstört den Eindruck eines durchgehenden Massivs. Prüfe durch einen langsamen Rundblick, ob sich Berge wiederholen oder ihre Position zwischen Aufnahmen verändert. Ein unverwechselbarer Doppelgipfel kann dem Spieler als Anhaltspunkt dienen, wenn der Kompass gerade ausgeblendet ist.

### 38 · Große Formen im Fels

Beginne mit mehreren schräg übereinanderliegenden Schichtpaketen. Schneide einzelne tiefe Rinnen durch diese Pakete und lasse kleinere Felsplatten an ihren unteren Enden liegen. Erst in der Nahansicht kommen Risse und feine Verwitterung hinzu. Gleiche die Form der spielbaren Stufen mit der sichtbaren Kontur ab. Wer auf eine ebene Felsplatte schaut, sollte dort stehen können, wenn die Neigung es zulässt. Vermeide kleine, zufällig verteilte Erhebungen auf jeder Fläche. Die dunklen Platten und hellen Kanten der Referenzbilder wirken vor allem deshalb groß, weil die Richtung ihrer Schichtung über viele Meter erhalten bleibt. Gib den einzelnen Abschnitten der Route unterschiedliche Gesteinsfarben.

### 39 · Die Bewegung eines Gletschers sichtbar machen

Lege eine breite, allmählich gekrümmte Hauptströmung durch das Tal. Kleinere Zuflüsse vereinen sich entlang dunkler Schuttbänder. Diese Linien gehören zu den Formen des Gletschers und können den Blick vom Lager zum nächsten Eisfall lenken. Die Mitte darf ruhiger sein, während sich das Eis an engen Stellen aufwirft. Verändere die Richtung und den Abstand der Bruchkanten entlang des Verlaufs. Schaue aus der Nähe zwischen die Blöcke und dann von der Roten Kanzel hinunter. Aus beiden Perspektiven muss erkennbar sein, dass die Formen zu demselben Gletscher gehören. Eine gleichmäßig geriffelte Ebene würde diese Maßstäbe verwischen.

### 40 · Gefrorene Wasserfälle und Eisbrüche

Erzeuge mindestens drei unterscheidbare Formen. Ein milchiger Fall an einer Felswand besteht aus mehreren übereinander gewachsenen Säulen. Im flacheren Gelände bilden fließende Eislippen und einzelne Spalten eine Passage. An der Außenseite eines Eisbruchs brechen große, kantige Blöcke mit dunklen Tiefen auf. Hängende Eiszapfen sollen in Gruppen auftreten, mit freiem Raum dazwischen. Die Dicke nimmt nach unten ab. Vermeide gleich lange spitze Zähne entlang einer geraden Kante. Definiere für jedes größere Element, ob es sichtbar, begehbar, passierbar oder zum Klettern gedacht ist. Stelle besonders bei einem Durchgang unter Eis eine nachvollziehbare Kamerafahrt sicher.

### 41 · Tiefe und Farbe im Eis

Trenne optisch die Oberfläche mit kleinen Kratzern von einer darunter liegenden Schicht aus gebrochenem und eingeschlossenem Material. Beim Drehen des Kopfes kann sich die tiefere Schicht gegenüber der Oberfläche geringfügig verschieben. Der tatsächliche Kontakt eines Geräts bleibt unverändert. Hinter feinen weißen Linien liegt blaues oder graugrünes Eis. Besonders tiefe Stellen dürfen dunkler werden. Beschränke kräftiges Türkis auf einzelne Bereiche, sonst verlieren die Risse ihre räumliche Wirkung. Teste die Projektion auf waagerechtem Boden, senkrechter Wand und diagonaler Verbindung. In keiner Richtung sollten die Risse über viele Meter zu parallelen Streifen verzerrt werden.

### 42 · Den Boden aus einem Meter Entfernung prüfen

Beurteile den Untergrund beim Gehen, beim Blick auf die Stiefel und aus der Kniehöhe einer ruhenden Figur. Kleine Steine liegen bevorzugt in Vertiefungen und am Fuß größerer Wände. Am See ist der Kies stellenweise dunkel und feucht. Höher am Berg wird der Untergrund heller und der Übergang zum Firn deutlicher. Lege schmale Streifen aus Schutt über das Eis, wo die Landschaft dafür einen Ursprung bietet. Nutze die unterschiedlichen Schrittgeräusche passend zur sichtbaren Fläche. Wenn große Steine die Bewegung behindern, brauchen sie eine nachvollziehbare räumliche Abdeckung. Vermeide auf der gesamten Strecke wiederkehrende identische Steinformen in gleichen Abständen.

### 43 · Unterschiedlich tiefer Pulverschnee

Verteile den weichen Schnee in geschützten Mulden, hinter Kuppen und auf einzelnen ruhigen Hängen. Plane einen fließenden Übergang von festem Firn über knöcheltiefes Einsinken bis zu vereinzelten tiefen Taschen. Ein Schritt hebt das Bein stärker an und schiebt einen Teil des Schnees an den Rand der Spur. Beim Auftreten steigen wenige feine Teilchen auf. Die Oberfläche darf die Füße bedecken, der Spieler soll aber jederzeit einen tragfähigen Untergrund behalten. Die Kamera folgt der Belastung gedämpft. Trenne diesen Zustand klar vom Durchbrechen einer Schneebrücke über einer echten Spalte. Prüfe insbesondere den Wechsel vom tiefsten Punkt einer Mulde zurück auf blankes Eis.

### 44 · Verlässliche Grenzen der begehbaren Welt

Vergleiche die Höhenwerte der Bewegungsabfrage mit den tatsächlich gezeichneten Dreiecken. Untersuche Übergänge zwischen den nahen fein aufgelösten Flächen und dem gröberen Modell in der Ferne. Eine grobe Fläche darf im Nahbereich weder über die feinere Oberfläche hinausragen noch einen offenen Spalt an deren Rand hinterlassen. Prüfe besonders das Glasfeld, die Bruchstelle der Schneebrücke, den Bereich direkt unter dem Eisbogen und die Austrittskanten der hohen Lager. Protokolliere die Koordinaten auffälliger Stellen. Nutze einen kurzen Weg in beide Richtungen und einen schrägen Anlauf. Ein isolierter Test genau auf dem Mittelpunkt einer Wegmarke kann seitliche Fehler leicht übersehen.

### 45 · Licht mit erkennbarer Tageszeit

Das erste Licht streift die höchsten Gipfel. Der See und die tiefen Rinnen liegen noch im Schatten. Die warme Fläche wandert im Tagesverlauf die Wand hinunter. Mittags wird das Licht neutraler. Abends treten an den Graten erneut warme Kanten hervor. Bewahre in allen Stimmungen die Struktur heller Schneefelder und die dunklen Konturen von Handschuhen und Gurt. Ein Blick von einem dunklen Fels in den Himmel soll keine sekundenlange Blendung verursachen. Kontrolliere dasselbe Bild mit ausgeschalteten Anzeigen. Der Charakter muss sich auch in diesem Fall deutlich vom Hintergrund lösen. Die Sonne darf ihre stärkste Wirkung auf einen kleinen Bildbereich begrenzen.

## VI. Wetter, Ton und Leistung

### 46 · Schneefahnen und Windrichtung

Beginne mit einer Windrichtung, die in allen beteiligten Systemen gleich interpretiert wird. Fahnen, lose Schlaufen, Schnee am Boden, Wolkenbewegung und die Körperhaltung sollen gemeinsam eine Böe anzeigen. Erzeuge an ausgewählten exponierten Graten Schneefahnen, die mit zunehmendem Abstand von der Kante breiter und durchsichtiger werden. Unterbreche den Strom der Teilchen durch ruhigere Momente. Der Spieler soll vom nächsten windgeschützten Punkt aus beurteilen können, ob gerade ein günstiger Zeitpunkt für eine Querung kommt. Eine kräftige Böe kann den Ton deutlich vor dem Auftreffen verändern. Bei einem plötzlichen Wechsel der Richtung dürfen alte Teilchen ihre vorherige Bahn kurz fortsetzen.

### 47 · Wolken unter dem Spieler und Whiteout

Ordne dem Berg mehrere Höhenbereiche für Dunst und Wolken zu. Im Tal kann ein flacher grauer Himmel hängen, während die oberen Zelte bereits über einer hellen Wolkendecke liegen. Beim Eintauchen in die Wolkenschicht verringern sich zuerst die Kontraste ferner Gipfel. Im vollständigen Whiteout verlieren sich auch Konturen in wenigen Metern Entfernung. Die Möglichkeit, auf die eigenen Schuhe und das Seil zu schauen, bleibt erhalten. Verwende einen kühlen Grauton für eine geschlossene Wolke und ein helleres Streulicht an ihrer sonnigen Oberkante. Vergleiche ein Bild direkt vor dem Eintritt mit einer Aufnahme aus dem Inneren. Eine einfache Überbelichtung würde die Orientierung unnötig erschweren.

### 48 · Expeditionen mit einem erkennbaren Ziel

Verteile kleine Gruppen dort, wo sie eine nachvollziehbare Aufgabe erfüllen. Im Lager richtet jemand Ausrüstung her. Auf dem Gletscher quert eine Seilschaft ein flacheres Band. An einem Engpass entsteht kurz eine Warteposition. Bei Einbruch der Nacht bleiben einzelne Lichtpunkte sichtbar. Eine entfernte Gruppe kann Hinweise auf Entfernungen geben, ohne die ideale Route vollständig zu verraten. Setze kleine Ereignisse so ein, dass jede Etappe ihren Charakter behält. Eine ruhige Strecke gewinnt durch das entfernte Grollen eines Eisabbruchs. Ein weiterer unmittelbarer Gefahrenmoment wäre dort möglicherweise weniger wirkungsvoll. Prüfe insbesondere, dass fremde Figuren auf dem Gelände stehen und ihre Seile keinen Fels durchschneiden.

### 49 · Geräusche aus der Bewegung ableiten

Starte einen Schrittklang in dem Moment, in dem der Schuh belastet wird. Trenne das Eindringen in weichen Schnee vom kurzen Aufsetzen auf hartem Eis und vom Nachrutschen kleiner Steine. Das Herausziehen eines Geräts kann ein kurzes Knirschen und einen helleren Anteil erhalten. Ein harter Kontakt erzeugt einen kräftigeren, dennoch kurzen Impuls. Vermeide eine identische hohe Bestätigung bei jedem Schlag. Verändere die Lautstärke mit dem Aufwand und wiederhole direkte Nachbarvarianten selten. Beim Anhalten müssen Atem, Wind und entfernte Ereignisse Platz im Klangbild bekommen. Beurteile die Mischung im Spiel mit mehreren gleichzeitigen Geräuschen und unterscheide dies von einer reinen Kontrolle der Quelldateien.

### 50 · Hohe Grafikqualität bei spielbarer Bildrate

Nutze als Zielgerät die vorhandene RTX 5070. Miss bei einer Auflösung von 2560 mal 1440 und dokumentiere die interne Auflösung. Für ein Ziel von sechzig Bildern pro Sekunde stehen im Mittel ungefähr sechzehn bis siebzehn Millisekunden pro Bild zur Verfügung. Berichte zusätzlich den Anteil langsamer Bilder und die längsten Ausreißer. Trenne den ersten Start, das Nachladen neuer Gebiete, die Aufnahme von Bildschirmfotos und eine ruhige Bewegungssequenz. Behalte die hochwertige Darstellung von Handschuhen und Eis in der Nahansicht bei. Spare zuerst an unsichtbaren Flächen, unnötig oft aktualisierter Ferngeometrie und unveränderten Materialien. Eine Auswahl für besonders hohe Qualität soll im Menü erklären, welche Effekte zusätzliche Leistung kosten.

## VII. Bildregie für alle 74 Referenzen

Die folgenden Bildnummern beziehen sich auf die ursprüngliche Reihenfolge innerhalb der jeweiligen Sendung. Die Beschreibungen reichen aus, um den Auftrag auch ohne die Zwischenablage zu verstehen. Nutze sie beim direkten Vergleich mit Spielbildern. Trenne bei jedem Foto die beobachtete Form von der Entscheidung, wie sie in die fiktive Welt passt. Besonders bei stark zugeschnittenen Motiven ist der sichtbare Ausschnitt keine vollständige Vorlage für das dahinterliegende Gelände.

### Gruppe A · Erste elf Bilder zu Haltung, Geräten und Gebirge

1. Der rote Bergsteiger trägt einen langen dunklen Rucksack und steht schräg zur weißen Fläche. Zwischen Rücken und Wand bleibt Luft. Stelle den Rucksack als Masse hinter den Schultern dar, sodass die Neigung des Körpers schon an der äußeren Kontur ablesbar ist.
2. Die violette Jacke sitzt über einem roten Gurt. Beide Knie sind unterschiedlich stark angewinkelt, während die Hüfte den Zug aufnimmt. Nutze die Haltung unmittelbar nach dem Abfangen. Die freien Geräte hängen tiefer als die belastete Hand.
3. Der weit entfernte Kletterer in dunkler Kleidung gibt dem gefrorenen Wasserfall einen Maßstab. Baue für die Außenansicht eine Passage, in der große helle Eiswülste noch oberhalb des Kopfes weit in die Höhe reichen.
4. Die sichernde Figur steht im unteren Bildbereich, die kletternde Person mehrere Meter höher. Beurteile an dieser Aufteilung die Lesbarkeit des Seils. Der Blick muss zwischen beiden Körpern wandern können, ohne dass die Verbindung unterwegs verloren geht.
5. Die starke Untersicht zeigt einen weit ausgestellten Fuß vor einer steilen Kante. Prüfe an einem solchen Kamerawinkel die Unterseite des Bergschuhs, den Gurt und die seitliche Reichweite. Größere Lücken zwischen Kleidungssegmenten fallen hier besonders deutlich auf.
6. Das Eis läuft über eine geneigte Fläche zwischen dunklen Felsen. Am Rand hängen lange dünne Eiszapfen. Mische diese Formen an Übergängen zum Fels. Nutze die sichtbare Tiefe der Sicherungspunkte für die Perspektive im Rückblick.
7. Am hellgrünen Gerät ist der untere Griff deutlich gegenüber dem Kopf versetzt. Übernimm diese erkennbare Biegung in die Seitenkontur. Die markanten dunklen Griffbereiche müssen selbst bei verkleinertem Bildausschnitt unterscheidbar bleiben.
8. Das helle Metall des zweiten Geräts hat eine schmalere Silhouette. Vergleiche die Breite des Kopfes mit der Dicke des Schafts. Reduziere unnötig große Verbindungsteile, die einen technischen Gegenstand wie ein Spielzeug wirken lassen.
9. Die blaue Außenfläche führt mit einem sanften Bogen zum schwarzen Griff. Verwende eine klare Hauptfarbe am Schaft und einen kleinen zweiten Akzent nahe dem Handschuh. Die Klinge bekommt einen dunklen Rand und schmale Lichtkanten.
10. Die rote Variante hat deutliche Aussparungen im Körper. Nutze die Idee negativer Zwischenräume für einzelne Stellen des eigenen Modells. Achte darauf, dass kleine Öffnungen bei der Bewegung im Abstand weniger Meter keine flimmernden Punkte ergeben.
11. Der Talblick zeigt einen großen hellen Gletscher, der sich zwischen dunklen Bergen hindurchzieht. Übernimm die Größenverhältnisse für den Rückblick aus der Höhe. Der Verlauf soll über mehrere Geländestufen hinweg erkennbar sein und sich im Dunst verlieren.

### Gruppe B · Zehn Bilder aus der Nähe und während der Bewegung

1. Der fast schwarze Handschuh geht über eine schmale Manschette in den Ärmel über. Die Hand liegt deutlich unter dem Gerätekopf. Nutze diese Aufnahme für die Position des Handgelenks, wenn die Spitze bereits an der Wand sitzt.
2. Beide Geräte stehen in verschiedenen Winkeln vor hellem Eis. Vergleiche im Spiel die Größe der Hände mit dem sichtbaren Anteil der Schäfte. Die Griffpositionen dürfen ein wenig asymmetrisch sein, selbst wenn beide Kontakte gleich hoch liegen.
3. Die Person im roten Oberteil hält ein Gerät weit über dem Gesicht. Der Ellenbogen ist deutlich gebeugt. Erzeuge eine ähnliche Silhouette am höchsten Punkt des Ausholens und kontrolliere die Position der freien Hand vor der Brust.
4. In der weiten Aufnahme bleibt nur ein schmales Stück Wand vor dem offenen Tal. Baue eine vergleichbare Kante an einem der oberen Bänder. Die Seitenansicht soll hier kurz eine deutlich größere Tiefe offenbaren als der frontale Blick ins Eis.
5. Ein hohes Knie kontrastiert mit einem fast gestreckten Bein. Stelle diese Pose am Übergang zwischen zwei Tritten nach. Der Fuß unter dem hohen Knie braucht eine sichtbare Kontaktstelle und der freie Raum unter der Sohle des anderen bleibt kontrollierbar.
6. Der rote Kletterer steht nahe an einer gerundeten Eisfläche. Das Seil läuft unterhalb seiner Beine aus dem Bild. Prüfe die Silhouette beim Warten in der Wand, insbesondere den Abstand vom Rücken zum hinteren Rand der Kamera.
7. Eine kleine Figur hängt zwischen Eis und einem dunklen Felsüberhang. Verwende den leeren Raum um die Figur als Kompositionsvorlage für einen erhaltenen Seilfang. Der freie Raum macht die Fallhöhe besser verständlich als eine große Warnanzeige.
8. Beim Hängen bildet der Körper einen Winkel zwischen Beinen und Oberkörper. Verwende diese Stellung als Ruhepunkt eines Pendels. Ein Wiederanfassen beginnt mit dem Ausrichten zur Fläche und einer kontrollierten Annäherung der Schuhspitzen.
9. Eine zweite Person steht oberhalb einer eisigen Kuppe. Das Seil verbindet die zwei Höhenstufen. Sorge beim Ausstieg dafür, dass ein Partner, der schon oben steht, weder vom Schnee verschluckt wird noch scheinbar in der Luft schwebt.
10. Das Doppelbild zeigt zwei aufeinanderfolgende Körperstellungen während eines Kontrollverlusts. Vergleiche die Position der Hüfte vor und nach dem Ausschwingen. Die Beine bewegen sich weiter, während der Gurt die Bewegung des Rumpfes bereits begrenzt.

### Gruppe C · Acht Bilder zu Schnee, Stand und Schuhen

1. Die Kamera blickt von unten auf zwei verschieden hoch stehende Füße. Unter den Sohlen sind dunkle und farbige Teile der Ausrüstung sichtbar. Prüfe den Blick nach oben bei einer zweiten Seilschaft und behalte den Abstand zwischen ihren Beinen.
2. Die Aufnahme von der Seite zeigt unten viele kleine Personen und eine hohe, fast bildfüllende Wand. Ordne dem Übungsgelände ein klar erkennbares Vorfeld zu. Wer von oben schaut, sollte seinen Ausgangspunkt selbst bei wenig sichtbarer Umgebung wiederfinden.
3. Der einzelne gelbe Expeditionsschuh im Schnee zeigt eine breite Kappe und den hohen Abschluss um den Unterschenkel. Verwende diese Außenkontur für das getragene Modell und prüfe die Textur an der Ferse beim normalen Laufen.
4. Die Person mit geöffneten Armen steht auf einem sanft gerundeten Schneefeld. Dieser ruhige Hintergrund eignet sich für eine Gipfelpose. Der Horizont darf dabei frei bleiben und die Figur sollte einen klaren Bodenschatten besitzen.
5. Der hohe schwarze Schaft geht in einen gelben Fußteil über. Ziehe die textile Gamasche in die Hosenkontur hinein. Ein schmaler farbiger Rand genügt als Abschluss. Setze am Knöchel kleine Falten und eine dunkle Verstärkung ein.
6. Der Schuh berührt eine sehr kleine Kante. Teste eine Fußstellung, bei der nur die vorderen Bereiche Kontakt haben. Die Ferse darf frei stehen. Die gesamte Fußsohle auf die steile Fläche zu drehen würde die Haltung unglaubwürdig machen.
7. Die seitliche Produktaufnahme zeigt die Abstände der Zacken unter der Sohle. Gib den Zacken eine gerichtete Form, mit klar erkennbaren Lücken und einer flacheren Verbindung dazwischen. Prüfe besonders ihren Schatten bei tiefem Sonnenstand.
8. Die kniende Person hält die Hände am Schuh. Die Hose bildet über dem Knie mehrere große Falten. Nutze das Motiv für die Prüfung der Körperproportionen in einer tiefen Beuge, etwa bei der Erholung im Lager oder beim hohen Antreten.

### Gruppe D · Vierzehn Bilder zu den Flanken und zum Eis

1. Das erste Talpanorama zeigt eine helle Pyramide über einem dunklen Sockel. Richte den Blick vom See so aus, dass sich mindestens eine markante Spitze klar vom Himmel trennt. Lass daneben einen niedrigeren Sattel für den Verlauf der Wolken frei.
2. Aus großer Höhe sind viele ungleich hohe Ketten und zusammenlaufende Täler erkennbar. Nutze ein unterschiedliches Verhältnis zwischen breiten Rücken und schmalen Spitzen. Wiederhole dieselbe Silhouette auch dann selten, wenn die einzelnen Formen weit voneinander entfernt liegen.
3. Im warmen Streiflicht erscheinen nur einzelne Seiten der Felsnadeln orange. Die Vorderseiten bleiben kühl und dunkel. Nutze den Farbunterschied für den Abend. Eine starke globale Färbung würde gerade diese Trennung der Bergketten wieder aufheben.
4. Die langen Streifen auf dem Gletscher krümmen sich gemeinsam um eine Engstelle. Führe die dunklen Bänder durch mehrere Abschnitte hindurch und lasse ihre Breite variieren. Kleine Gesteinsgruppen dürfen den Verlauf lokal unterbrechen und später wieder aufnehmen.
5. In der Nahaufnahme greifen dunkle Felsblöcke schräg ineinander. Der Schnee liegt vor allem auf den nach oben zeigenden Flächen. Setze an einer spielbaren Kletterstelle ausreichend große Einzelblöcke ein, damit die nächste Handbewegung im Gelände ablesbar ist.
6. Der Schutt unter den Füßen einer Gruppe wirkt trocken, hell und grob. Hinter der Gruppe steigt eine deutlich größere Wand auf. Setze im Anmarsch einen solchen Wechsel der Größenordnung ein. Probiere die Wirkung mit einer Figur von normaler Spielgröße aus.
7. Die gestufte Schneeflanke endet in einem schmalen dunklen Talband. Baue oberhalb eines zerklüfteten Bereichs auch größere zusammenhängende Schneeschultern. Dadurch bekommen die tiefen Rinnen daneben mehr Gewicht und der Blick findet einen ruhigeren Bereich.
8. Die zweite Ansicht der Felsstufe zeigt kleine Schneepolster zwischen den Platten. Gestalte diese Polster räumlich weich und ungleich dick. Sie dürfen bei der Kollision keine unvorhersehbaren Sprünge über die benachbarte sichtbare Felskante auslösen.
9. Der helle Doppelgipfel vor dunkelblauem Himmel besitzt eine stark ausgeprägte Schneekante. Nutze sie als Fernmerkmal. Aus niedriger Höhe liefern dunkle Sockel den nötigen Kontrast. Weiter oben wird die wechselnde Breite der Schneekante erkennbar.
10. Eine tiefe blaue Spalte ist von hell zerbrochenem Eis umgeben. Orientiere die Farbverteilung an der Öffnung. Nach unten und in engen Zwischenräumen kann der Blauton satter und dunkler werden. An der Oberfläche muss die helle Struktur erhalten bleiben.
11. In der nahen Aufnahme sind harte Einschlüsse und winzige dunkle Bruchlinien erkennbar. Verteile solche Details gruppenweise. Unmittelbar am Schlagpunkt dürfen ein paar kleine neue Linien und Splitter erscheinen. Weiter weg genügen größere, ruhigere Kristallflächen.
12. Das milchige Eis hat breite vertikale Bahnen und nur wenige harte Bruchkanten. Nutze diese ruhigere Variante zwischen zwei stark zerklüfteten Bereichen. Gerade bei langen Kletterpassagen entlastet sie das Auge und macht bewegte Handschuhe gut sichtbar.
13. Der graugrüne Spalt läuft weich ins körnige Eis aus. Mische feine dunkle Partikel an der Trennlinie ein. Die Oberfläche kann hier stumpfer reflektieren als die klare Wand am Blauen Tor. Ein feuchtes Geräusch unterstützt den Materialwechsel.
14. Die hohe Eisfront hat einen dunkleren inneren Bereich unter einer dünnen hellen Auflage. Nutze die Aufnahme für die Größenstaffelung am Rand der Unteren Walze. Große Pfeiler werden an einzelnen Stellen durch schmale dunkle Kanäle unterbrochen.

### Gruppe E · Neun Bilder zu Schnee und Gletscherlandschaft

1. Der Aufstieg in tiefem Schnee zeigt vor dem Knie einen erhöhten Rand. Zeichne den Unterschied zwischen der unberührten Fläche und dem verdichteten Tritt. Am Hang sollte ein kleiner Teil des losen Materials nach unten entweichen.
2. Die Person arbeitet gegen seitlich aufgewirbelten Schnee an. Nutze mehrere feine Gruppen von Teilchen mit unterschiedlichen Geschwindigkeiten. Die Jacke bleibt in den kurzen Lücken zwischen den Böen sichtbar. Gib dem Sturm einen erkennbaren Rhythmus.
3. Die zahllosen Eiskanten im Tal bilden größere Gruppen und dazwischen schmale Durchgänge. Baue die Gruppe zuerst als zusammenhängende Masse. Öffne anschließend nur an ausgewählten Stellen eine Passage. Vermeide gleich große Hindernisse auf einem rechteckigen Raster.
4. Der breite Strom zieht sich durch das Tal und geht in engere Rinnen über. Übernimm die Veränderung der Breite. Die Vegetation des fotografierten Tals ist für die hochalpine Veyra entbehrlich. Maßgeblich sind Linienführung und Größenverhältnisse.
5. Der Fernblick über die Gebirgsketten zeigt mehrere verzweigte Gletscher. Setze einen kleineren Nebenstrom in der Ferne so ein, dass er dem mittleren Tal optisch zufließt. Diese Verbindung hilft bei der Orientierung aus höher gelegenen Lagern.
6. Die türkise Front trifft auf Wasser mit einzelnen schwimmenden Eisstücken. Am Spiegelsee können kleine helle Bruchstücke am geschützten Ufer liegen. Halte die zentrale Spiegelung ruhig und vermeide eine über den ganzen See verteilte weiße Schicht.
7. Eine liegende Figur hinterlässt eine ungleichmäßige Vertiefung im Schnee. Nutze die Aufnahme für die Endhaltung nach einem Sturz. Stelle sicher, dass Rumpf und Beine in der Seitenansicht auf dem Hang liegen und der Kopf sichtbar bleibt.
8. Bei der vereisten Figur bleiben Rucksackgurte und Teile des orangefarbenen Stoffs erkennbar. Sammle Reif entlang der Kapuzenkante, auf den Schultern und an den Ärmeln. Gib der Vorderseite bei Wind mehr Schnee als geschützten Bereichen.
9. Die aufrechte Figur an der Wand zeigt den Verlauf einer langen Sicherung und das Herabhängen der Stiefel. Beschränke die Übernahme auf Haltung, Maßstab und Schwerkraft. Zeige eine eindeutige Spielsituation mit erkennbaren Möglichkeiten zum Handeln.

### Gruppe F · Elf Bilder zur Expedition und zum Licht

1. Eine schmale Leiter überspannt eine tiefe Spalte zwischen unregelmäßigen Eisrändern. Sollte eine solche Passage eingesetzt werden, braucht sie zwei sichtbare Auflager, ein nachvollziehbares Ende und eine alternative Linie. Vermeide einen kilometerweit sichtbaren künstlichen Steg.
2. Am Gipfel heben sich kräftige Kleidungsfarben und Fahnen vom blauen Himmel ab. Setze den Gipfelpunkt zurückhaltend in Szene. Die eigene Fahne bleibt nach dem Eintrag erkennbar. Gib der Figur Platz für ein Bild mit dem freien Horizont.
3. Die stilisierte Aufnahme arbeitet mit starker Gegenlichtkante, Bewegung im Schnee und einer klaren Richtung des Aufstiegs. Übernimm die Wirkung des Lichtes auf die Kontur. Behalte für die körperliche Bewegung die Proportionen der übrigen fotografischen Referenzen bei.
4. Die Seilschaft überquert einen Eisbruch nacheinander. Eine wartende Gruppe kann das Gelände beleben. Sie braucht Platz vor dem Engpass. Vermeide eine Figur, die dauerhaft genau dort steht, wo der Spieler seinen nächsten Tritt setzen muss.
5. Auf dem schmalen Grat verdecken sich mehrere Expeditionen teilweise. Nutze ein solches Motiv an einem ausgewählten Punkt der Gipfeletappe. Die Weite dahinter entsteht durch die leeren hellen Flächen und einen dunklen Grat im Vordergrund.
6. Am Fuß einer großen Wand sind nur die oberen Teile der gelben Zelte sichtbar. Prüfe den Start im Lager aus Augenhöhe und in der Schulterperspektive. Auch dort sollte ein Stück der späteren Route als Landschaft erkennbar sein.
7. Das erste warme Licht liegt auf einem breiten oberen Schneefeld. Achte auf den dunklen Bereich darunter. Wenn die Sonne weiter steigt, muss die Wärme der oberen Schneefläche abnehmen und die Zeichnung im Schatten deutlicher werden.
8. Die Abendsonne trennt eine helle Spitze von einem sehr dunklen Vordergrund. Verwende diese Szene zur Kontrolle des Kontrastumfangs. Auch eine dunkle Person vor einem solchen Hintergrund braucht einen erkennbaren äußeren Rand und lesbare Ausrüstung.
9. Das orangefarbene Licht trifft eine einzelne Seite einer steilen Gipfelfläche. Richte die Farbe nach der tatsächlichen Flächenausrichtung aus. Die Schattenseite kann nahezu blau bleiben. Beachte auch, dass ein bedeckter Abend schwächere direkte Lichtanteile besitzen sollte.
10. Der See spiegelt einen hellen Himmel zwischen dunklen Bergflanken. Verwende die Bewegung der Wasseroberfläche sparsam. Wähle eine niedrige Kameraposition für das Vergleichsbild und prüfe, ob die auffälligsten Berge im Wasser zum sichtbaren Horizont passen.
11. Die bunten Fahnen stehen vor mehreren Dunstschichten und einem Wolkenmeer. Diese Komposition eignet sich für ein Hochlager oberhalb der Wolken. Halte den mittleren Teil des Bildes frei, damit der Blick über die Fahnen ins Tal gleiten kann.

### Gruppe G · Elf Bilder zu Sichtverlust und Lagerbau

1. Im grauen Whiteout löst sich eine einzelne dunkle Person fast im Hintergrund auf. Bewahre etwas Kontrast im Nahbereich. Das Seil und die eigenen Schuhe sollen weiterhin lesbar bleiben, auch wenn der Horizont vollständig verschwindet.
2. Das Gegenlicht im verwehten Schnee lässt ferne Personen nur als Andeutung erscheinen. Verwende das Bild als obere Grenze der Lichtwirkung. Ein kompletter Verlust der Bildinformation über mehrere Sekunden wäre für das Spiel zu anstrengend.
3. Die Person vor gelben Zelten steht breitbeinig im Wind. Lass die Körperhaltung auf starke Böen reagieren. Zeltleinen haben eine klare Richtung, die Stoffflächen zeigen kleine Bewegungen. Direkt unter den Zelträndern bleibt etwas dunklerer Schnee sichtbar.
4. Dunkle Steine ragen durch eine dünne Schneedecke. Diese Kombination eignet sich für die Annäherung an eine Felsstufe bei schlechtem Wetter. Die ersten Meter Boden müssen trotz geringer Fernsicht eine brauchbare Orientierung über die Hangrichtung geben.
5. Eine weit nach vorne gebeugte Person hebt ein Bein gegen den Wind. Verwende die Pose kurz während einer kräftigen Böe. Sobald die Belastung abnimmt, richtet sich der Körper wieder auf. Die Eingabe muss dabei vorhersehbar bleiben.
6. Die Gruppe bewegt sich in einer Folge schwacher Silhouetten. Verwende sie als Maßstab für das Verschwinden von Mitspielern im Wetter. Sichtbarkeit darf sich mit der Entfernung ändern. Eine kurze Lichtreflexion kann die letzte erkennbare Bewegung sein.
7. Das Lager unter einem massiven Gipfel zeigt warme Zelte vor einer kalten, dunklen Wand. Plane am Spiegelsee einen ähnlichen Blick durch eine freie Gasse. Verteile Zelte leicht gedreht und unterschiedlich weit vom gedachten Mittelpunkt entfernt.
8. Das große Basislager enthält neben Schlafzelten auch höhere Gemeinschaftszelte und Ausrüstung. Unterscheide die Funktionen über Form und Anordnung. Ein Bereich mit Vorräten braucht freien Zugang. Der Einstiegspunkt des Spielers soll auch mit vollem Rucksack frei bleiben.
9. Wenige kleine Zelte an einer hellen Schulter wirken deutlich ausgesetzter als das Basislager. Reduziere zwischen den Lagern die Menge der herumliegenden Gegenstände. Ein einzelner auffälliger Windschutz kann dem höchsten Lager eine deutliche eigene Silhouette geben.
10. Viele farbige Zelte stehen in kleinen Gruppen zwischen Schutt. Nutze diese Verteilung als Fernmotiv am See. In unmittelbarer Nähe sollten die wichtigsten Schlafplätze und der Bereich zum Umpacken ohne Umwege erreichbar sein.
11. In das Hochlager sind tiefe Mulden eingegraben. Ihre Ränder werfen lange, ungleichmäßige Schatten. Baue neben den Zelten niedrige Schutzwälle mit einem freien Zugang. Achte darauf, dass ein Spieler beim Verlassen des Zelts weder innerhalb eines Walls noch unter einer Schneeoberfläche erscheint.

## VIII. Regie entlang der Route

### Vom Spiegelsee über die geteilte Platte zum Schmelzbach

Gib dem Start eine eindeutige räumliche Ordnung. Der Spieler steht in der Nähe seines Gepäcks und sieht einen offenen Weg aus dem Lager. Beim ersten Blick zurück erkennt er sein Zelt an der Farbe einer kleinen Stoffbahn. Das Ufer verläuft unregelmäßig und lässt an einer Stelle einen freien Blick auf die Bergkette zu. Zwischen Lager und Platte darf die Bewegung zunächst unkompliziert bleiben. Hier soll man die neue Fußarbeit bei wechselndem Untergrund kennenlernen. Kurz vor dem Spalt fällt die Aufmerksamkeit auf einen dunklen Rand im Schnee. Ein Sprung und eine vorsichtige Umgehung müssen sich klar voneinander unterscheiden. Prüfe, wie gut die Landestelle in einer tieferen Schulteransicht sichtbar bleibt. Am Bach geht der trockene Klang der Steine in eine feuchtere Oberfläche über. Der Kiesbogen bietet einen anderen Blickwinkel auf dieselbe Landschaft.

### Vom Glasfeld zur Roten Kanzel

Verwende den Eisbogen als eindeutig wiedererkennbare Landmarke. Von weitem erkennt man zuerst seine dunkle Öffnung. Aus der Nähe sollen die beiden Stützen in einer größeren Masse verschwinden und überhängende Eislippen kleine Schatten erzeugen. Die brüchige Schneedecke in der Umgebung braucht eine lesbare Warnung und eine alternative Linie. Wer die Spalte bereits geöffnet hat, muss sie auch nach dem Laden an derselben Stelle wiederfinden. Die Blaue Kehle darf den Blick einengen. Lasse über der Engstelle wieder Platz für einen freien Rückblick auf die unteren Bereiche. Die Rote Treppe kann eine wärmere Gesteinsfarbe erhalten, die sich bis zum Lager ausbreitet. Kontrolliere, dass Schnee in den flachen Vertiefungen liegt und steile Platten stellenweise freigibt.

### Über den Geröllbalkon und das Blaue Tor zum Fensterlager

Beginne mit loserem Material, das nach einem Aufprall ein Stück den Hang hinunterläuft. Das Geräusch soll den Blick zur Ursache lenken. Am Übergang zur Unteren Walze erscheinen die ersten größeren Eisrippen und darüber die eigentliche Wand. Gestalte das Blaue Tor als Hauptprüfstelle für alle Bewegungen. Die Mitte trägt eine Wulst, seitlich bleiben schmalere Linien. Wer zum Eisfenster ausweicht, sollte in der Ferne denselben Felskopf wiedererkennen. Hinter dem Tor wechselt der Untergrund zum Schiefersteg. Kontrolliere die Einmündung des Kanzelgrats ins Fensterlager besonders gründlich. In der vorigen Fassung war eine zu steile Landekante bereits einmal ein Hindernis für den Testcontroller. Prüfe diese Passage nach jeder Änderung der Höhenkarte erneut.

### Die Orgel, der Glockenschacht und das schräge Band

Die Orgel braucht eine Gruppe ungleich hoher senkrechter Formen. Wind und ein entferntes Echo geben dem Ort einen eigenen Charakter. Die oberen Kanten der Säulen ziehen den Blick zur nächsten Schulter. Auf dem Rückweg sorgt der bereits vorhandene Schutt beim Glockenschacht für eine veränderte Linie. Halte die Sicht auf die nahe Begrenzung im schrägen Band frei. Eine Kamera, die sich tief durch seitlichen Fels drückt, kann hier den gesamten Weg verdecken. Die Varianten Dunkler Bauch und Bogenrippe sollen über ihre Beleuchtung und die Öffnung zum Tal erkennbar bleiben. An der Quarzstufe sind Materialwechsel zwischen dunkler Wand und heller Naht ein guter Test für die Auswahl der Sicherung. Am Windhafen kann der Spieler den Zustand seiner Beine und Vorräte prüfen.

### Vom Fahnenfeld zur Kerbe

Der offene Bereich hinter dem Windhafen ist ein geeigneter Ort für vereinzelte tiefere Verwehungen. Das Gewicht der Ausrüstung soll beim Heraussteigen spürbar sein. Im Scherbengrund wartet die fremde Gruppe. Kontrolliere, dass während einer Hilfsaktion die Figur eine verständliche Haltung einnimmt und der Vorrat nur einmal sinkt. Oben an der Sichelkante ist der Blick über die Wolken wichtiger als ein weiteres unmittelbares Hindernis. Das Blinde Becken verändert diese Orientierung. Teile der Umgebung können hinter einer tieferen Wolke verschwinden. Die Ostschulter und die Unterlippe bieten einen anderen Winkel zum Becken. Am Lager in der Kerbe müssen sich die wenigen Zelte deutlich von den größeren Gruppen am See unterscheiden.

### Die letzten Meter über den Zwillingsgrat

Wähle für diese Etappe wenige besonders markante Formen. Die beiden Kuppen des Zwillingsgrats sollten auch aus dem Augenwinkel voneinander unterscheidbar sein. Ein tiefes Schattenband hinter dem Hohlen Zahn lenkt die Aufmerksamkeit wieder zum Nahbereich. Am Nadelöhr ist seitliches Klettern eine sinnvolle Alternative zum direkten Zug. Stelle sicher, dass eine längere Ausrüstung am Rücken keinen erzwungenen Kamerasprung verursacht. Über die Weiße Schneide darf sich der Blick allmählich nach beiden Seiten öffnen. Die Nordrampe braucht einen eigenständigen Zugang, während der Westzahn als Abstecher erkennbar bleibt. Auf dem Gipfel folgt ein Moment ohne neue Störmeldung. Der Spieler kann sich umsehen, das Buch signieren und eine Aufnahme machen. Danach ist der Weg ins Tal wieder ein Teil des Spiels.

## IX. Abnahme und Übergabe

### Prüfszene eins · Vier Kontakte am Blauen Tor

Starte die Übung über das Hauptmenü. Führe den Einstieg mit der üblichen Taste aus. Setze beide Geräte und anschließend zwei getrennte Tritte. Kontrolliere den alten und neuen Kontakt sowohl im normalen Bild als auch bei maximal gesenktem Blick. Fahre die Kamera hinaus. Vergleiche die Position der linken Schuhspitze mit dem hellen Riss daneben. Fahre zurück und schaue noch einmal auf denselben Punkt. Er muss an derselben Stelle geblieben sein. Wiederhole den Ablauf mit einer freien Hand. Ein versehentlicher Schlag oder eine veränderte Körperhöhe nach dem Blickwechsel ist ein Fehler. Gib bei einem Problem an, ob es im Eingangszustand, während der Fahrt oder nach dem Zurückschalten auftritt.

### Prüfszene zwei · Die Querung unter Last

Beginne ein Stück über dem Fuß der Wand. Wechsle mit einer kurzen Seiteneingabe die Belastung, setze ein Gerät weiter außen und ziehe den dazugehörigen Fuß nach. Wiederhole die Bewegung, bis mehrere Körperbreiten zurückgelegt sind. Ermittle die horizontale Verschiebung und die Höhenänderung getrennt. Stoppe und prüfe die Figur von außen. Kehre in die andere Richtung zurück. Wiederhole das Verfahren am Rand der Wulst, wo die Wand leicht ihre Richtung ändert. Dokumentiere Rückmeldungen, die dem Spieler einen falschen Grund für die Blockade nennen. Vergleiche eine kurze Eingabe mit einer gehaltenen Taste. Eine schnellere Bildrate darf keine längere Reichweite erzeugen.

### Prüfszene drei · Lösen, Fallen und Weiterklettern

Setze in der Übung eine Sicherung aus dem Inventar und hänge das Spielseil ein. Löse einen kurzen Sturz aus. Prüfe die Bewegung bis zum Fang und beobachte den Abstand zwischen Körper und Wand. Gib vor dem vollständigen Ausschwingen eine Bewegung zur Wand ein. Warte auf einen erreichbaren Kontakt und verwende F. Die Figur muss sich wieder an der Wand ausrichten. Neue Handkontakte, ein Tritt und ein weiterer Zug müssen möglich sein. Wiederhole den Ablauf mit Ablassen und einer zweiten Sicherung. Führe außerdem eine getrennte Simulation mit sehr langem Fall aus. Halte fest, welche Teile des Tests auf erzwungenen Startzuständen beruhen und welche durch die normalen Spielbefehle entstanden sind.

### Prüfszene vier · Rückzug mit eingeschränkter Bewegung

Erzeuge einen wiederholbaren Aufprall auf die linke Seite und anschließend einen auf die rechte. Vergleiche die Lage der betroffenen Seite im Rucksack, im Gangbild und an der Wand. Probiere dieselbe kurze Strecke jeweils mit und ohne Gepäck. Speichere an einem gültigen Punkt und lade den Zustand erneut. Bewege dich anschließend bergab zu einem Lager und beobachte die Erholung. Der Gesundheitswert und eine seitenspezifische Einschränkung müssen getrennt verständlich bleiben. Kontrolliere, ob ein bereits benutzter Verband im Inventar fehlt. Prüfe, ob das Wechseln in eine Übung den Zustand der eigentlichen Expedition unberührt lässt.

### Prüfszene fünf · Schnee, Wolken und Beleuchtung

Lege einen Rundweg von einer festen Fläche in eine geschützte Mulde und wieder zurück. Nimm bei vergleichbarer Blickhöhe vier Bilder auf. Das erste zeigt den festen Boden, das zweite die tiefste Stelle, das dritte den Austritt mit noch anhaftendem Schnee und das vierte die Figur nach einer Erholung. Prüfe den Abstand zwischen Kamera und Boden sowie die Höhe des Beckens und der Füße. Vergleiche danach ein Bild aus dem klaren Lager mit einem Bild bei starkem Schneefall. Schließe einen Blick von einem hohen Standort über die Wolkendecke an. Bei einer Fehlfunktion müssen die Koordinaten und der relevante Wetterzustand festgehalten werden, damit der nächste Versuch denselben Fall trifft.

### Prüfszene sechs · Leistungsprüfung und sichere Auslieferung

Erzeuge ein neues Windows-Paket in einem eigenen Versionsordner. Starte die tatsächliche ausführbare Datei und wiederhole die Bewegungstests. Kontrolliere die Protokolle auf Materialfehler, fehlende Inhalte, unerwartete Abbrüche und fehlgeschlagene Prüfungen. Prüfe insbesondere die ältere Expedition, nachdem gemeinsame Kamera- oder Bewegungsfunktionen verändert wurden. Halte Beispielbilder aus dem fertigen Paket bereit. Nutze für die Leistungsmessung eine dokumentierte Kamerafolge und gib an, ob Bildschirmaufnahmen enthalten sind. Erfinde für nicht durchgeführte Prüfungen kein positives Ergebnis. Nenne verbleibende Probleme so, dass sie im Spiel auffindbar sind.

Schreibe eine kurze Bedienungsanleitung für die neuen Befehle. Unterscheide in einer eigenen Übersicht die Ziele dieses Auftrags von den tatsächlich ausgelieferten Funktionen. Gib den Pfad zum spielbaren Paket und eine schnelle Möglichkeit zum Einstieg in die wichtigsten Szenen an. Synchronisiere den geprüften Projektstand über den bestehenden Weg. Belasse Spielstände, temporäre Bilddateien, unveröffentlichte Referenzen und Fehlersuche außerhalb des öffentlichen Quellprojekts. Der nächste Entwicklungsdurchlauf soll ohne erneutes Erraten der Ausgangslage an der wichtigsten noch offenen Stelle beginnen können.

### Schlusskontrolle aus Spielersicht

Stelle dich vor der Übergabe an einen Ort, den der Spieler innerhalb weniger Minuten erreichen kann. Lasse die Figur kurz stehen. Achte darauf, ob Gewicht, Temperatur und Wind auch ohne eingeblendete Zahlen zu erkennen sind. Gehe einige Schritte, schaue nach unten und drehe dich langsam um. An welchen Stellen verlieren die Füße ungewollt den Boden? Wo verdeckt der Rucksack die Sicht? Welcher Fels wirkt aus der Entfernung vielversprechend und verliert beim Näherkommen seine Struktur? Notiere zu jedem auffälligen Punkt die Position, die Blickrichtung und eine kurze reproduzierbare Bewegung. Eine solche Beobachtung ergänzt den automatischen Streckentest, der vor allem die Erreichbarkeit überprüft.

Wiederhole abschließend eine vertraute Bewegung aus der alten Version. Der Spieler soll wiedererkennen, wie das Einhängen einer Sicherung und das Weiterklettern funktionieren. Die Verbesserung soll dort spürbar werden, wo vorher die Verbindung zwischen Eingabe und Darstellung fehlte. Ein Fuß setzt sichtbar um, der Spieler gewinnt seitlich Raum, die Hand löst sich nachvollziehbar und der Blick aus der Wand zeigt den zurückgelegten Weg. Verwende diese kleine Folge als Maß für den Erfolg der ersten Arbeitsphase. Eine funktionierende, wiederholbare Bewegung gibt dem Spieler Vertrauen, sich an höhere und schwierigere Stellen des Berges heranzuwagen.

