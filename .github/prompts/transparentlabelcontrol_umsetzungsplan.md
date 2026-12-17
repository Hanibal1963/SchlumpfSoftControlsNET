# Umsetzungsplan: TransparentLabelControl

## Ausgangslage

`TransparentLabel` leitet sich inzwischen direkt von WinForms `Control` ab, nicht mehr von `Label`. Die frühere Zuweisung an `Label` und nicht nachgebildete `Label`-Eigenschaften sind daher nicht mehr verfügbar. Die Transparenz nutzt unter anderem `WS_EX_TRANSPARENT`; ihre Wirkung hängt von Parent und Zeichenreihenfolge ab.

Text und Segmente werden bereits gemeinsam mit DirectWrite gemessen und über Direct2D auf einer transparenten Zwischenfläche gezeichnet. `GetPreferredSize` berücksichtigt `Padding` und die Größe eines optionalen Bilds. `OnPaint` zeichnet das Bild hinter dem Text. `TextAlign`, `RightToLeft`, `UseMnemonic`, `AutoSize` und `AutoEllipsis` sind zu berücksichtigen; bei `AutoSize` wird die Ellipse nicht aktiviert. Der Tooltip für gekürzten Text gehört zum bestehenden Verhalten.

**Stand:** Punkt **14.1 Rich-Text-Light ist umgesetzt**. Die zusätzlichen AutoFit-Modi, Drehung, Schatten/Outline und adaptive Farbe aus **14.2–14.5** sind offen. Einzelne dafür benötigte Bausteine wie Umbruch und Ellipse sind bereits im DirectWrite-Layout vorhanden; sie sind nicht mit einer vollständigen Modusumschaltung gleichzusetzen.

**Empfohlene Reihenfolge der offenen Punkte:** **14.3 → 14.4 → 14.2 → 14.5**. Das bestehende Layout bildet die Grundlage; Rotation und Effekte bauen darauf auf. Die Hintergrundprobe folgt zuletzt. Jeder Punkt kann einzeln abgeschlossen und freigegeben werden.

## Vorbereitung: Kompatibilität und Zeichenmodell

1. Das aktuelle Control, seine Dokumentation und die vorhandenen Windows-/STA-Tests als Ausgangsbasis verwenden, insbesondere Layout-, Segment-, Parent-, Mnemonic-, DirectWrite- und Direct2D-Tests. Das heutige Control-Verhalten ist der Vergleichsmaßstab, nicht das frühere `Label`.
2. Vor jeder Erweiterung deren Zusammenspiel mit `Text`, `Segments`, `Font`, `ForeColor`, `TextAlign`, `Padding`, `AutoSize`, `AutoEllipsis`, `RightToLeft`, `UseMnemonic`, `Enabled`, `Image` und `ImageAlign` festlegen. Text und Bild werden bereits gemeinsam im Inhaltsbereich dargestellt; eventuelle Änderungen daran müssen ausdrücklich dokumentiert werden.
3. Ohne aktivierte neue Erweiterungen die bestehende DirectWrite-/Direct2D-Messung und -Darstellung einschließlich Transparenz, Tooltip und Designerverhalten erhalten. Kein Rückgriff auf das frühere Zeichnen der `Label`-Basisklasse.
4. `CreateTextLayout`, `GetPreferredSize` und `OnPaint` sowie `TransparentLabelDirectWriteTextLayout` und `TransparentLabelDirect2DTextRenderer` als Integrationspunkte prüfen. Messung und Zeichnung müssen konsistente Layoutparameter und DPI-Einheiten verwenden; Ressourcen und Grafikzustand sind auch im Fehlerfall freizugeben beziehungsweise wiederherzustellen.
5. Öffentliche API, Standardwerte, ungültige Werte, Designer-Serialisierung und gegebenenfalls Konfliktregeln vor der jeweiligen Implementierung konkretisieren. Nachstehende Bezeichnungen sind Vorschläge und keine bereits vorhandenen APIs.

**Abnahme:** Bestehende Anwendungen und Regressionstests behalten das Verhalten des aktuellen Controls, solange keine neue Erweiterung aktiviert ist.

## 1. Punkt 14.1 – Rich-Text-Light

**Status: umgesetzt.** `TransparentLabelSegment` stellt Text, optionalen `FontStyle` und optionale Farbe bereit; fehlende Formatierungen verwenden `Font` beziehungsweise `ForeColor` des Controls. Die Segmentsammlung meldet Änderungen und ist als Designerinhalt gekennzeichnet.

Bei vorhandenen Segmenten enthält `Text` deren verketteten Text; eine explizite `Text`-Zuweisung entfernt die Segmente. Das gemeinsame DirectWrite-Layout verarbeitet Segmentformate, Farben und Mnemonic-Positionen. Segment-, Integrations-, Layout- und Rendertests sowie ein Beispiel in der Control-Dokumentation sind vorhanden.

**Für Folgearbeiten:** Synchronisierung und `TextChanged`-Verhalten, Segmentgrenzen einschließlich Mnemonics, Standardfarben, deaktivierten Zustand und Designer-Serialisierung erhalten. Die vorhandenen Tests ergänzen, wenn eine Erweiterung diese Bereiche verändert; eine tatsächliche Designer-Rundreise bleibt zusätzlich zu den vorhandenen Metadatenprüfungen zu verifizieren. Den bereitgestellten Klartext und die Barrierefreiheit bei Änderungen am Textmodell prüfen.

**Abnahme:** Bestehende Segment- und Klartextverwendung funktioniert auch zusammen mit den jeweils neu aktivierten Erweiterungen unverändert.

## 2. Punkt 14.3 – AutoFit-Modi

1. Auf dem bestehenden DirectWrite-Layout für Klartext und Segmente aufbauen; vorhandenen Umbruch, Ellipsenkürzung, `GetPreferredSize`, `AutoSize` und Tooltip nicht parallel neu implementieren.
2. API und Priorität der Modi gegenüber `AutoSize` und `AutoEllipsis` verbindlich festlegen, einschließlich Standardmodus, Designer-Serialisierung und Verhalten widersprüchlicher Einstellungen.
3. Die benötigten Modi auf Basis der bestehenden Mechanismen ergänzen:

   - **AutoSize:** vorhandene bevorzugte Größe einschließlich Bild und `Padding` berücksichtigen.
   - **Wrap:** vorhandenen DirectWrite-Umbruch für die verfügbare Breite gezielt konfigurieren.
   - **Ellipsis:** vorhandene DirectWrite-Kürzung und Tooltip-Regeln einbeziehen.
   - **ScaleToBounds:** Schriftgröße innerhalb dokumentierter Grenzen anpassen; Basis- und Segmentformatierung erhalten und ein Verhalten festlegen, wenn selbst die Mindestgröße nicht passt.

4. Messung, Zeichenbereich, Tooltip und Aktualisierung bei Text-, Segment-, Schrift-, Größen-, Padding-, Bild- und DPI-Änderungen aufeinander abstimmen. Pixel und geräteunabhängige Einheiten konsistent umrechnen.
5. Vorhandene Tests um Grenzgrößen, leeren Text, lange Wörter, Zeilenumbrüche, DPI, widersprüchliche Einstellungen und Kombinationen mit Segmenten, Bild und Tooltip ergänzen.

**Abnahme:** Messung und Darstellung stimmen für Klartext und Segmente überein; ohne neuen Modus bleiben das aktuelle `AutoSize`- und `AutoEllipsis`-Verhalten erhalten.

## 3. Punkt 14.4 – Drehung und Transformation

1. Einen begrenzten, dokumentierten Drehumfang und einen unveränderten Standard festlegen, beispielsweise `0°`, `90°`, `180°` und `270°`. Klären, ob ausschließlich Text oder auch das separat gezeichnete Bild gedreht wird.
2. Die Transformation auf die tatsächliche Direct2D-/Zwischenflächenpipeline abstimmen; Zeichenkoordinaten, Ausrichtung, `Padding`, Clipping und Grafikzustand einschließlich vorhandener GDI+-Transformationen berücksichtigen.
3. Gedrehte Maße bei `GetPreferredSize` und `AutoSize` berücksichtigen; bei 90°/270° die verfügbaren Layoutdimensionen und DPI-Umrechnung prüfen. Das Verhalten des Bilds und des Ellipsis-Tooltips einbeziehen.
4. Kombinationen mit Umbruch, Ellipse, Skalierung, Segmentformatierung, `RightToLeft` und deaktiviertem Zustand prüfen.
5. Tests für alle unterstützten Winkel, Padding, Größenänderungen, Bild, Clipping, DPI und Rückkehr zu `0°` ergänzen; Grafikzustand und tatsächliche Ausgabe überprüfen.

**Abnahme:** Drehung verändert weder den Grafikzustand des Aufrufers noch die Darstellung bei `0°`; bevorzugte Größe und sichtbarer Zeichenbereich passen zusammen.

## 4. Punkt 14.2 – Textschatten und Outline

1. Optionale Eigenschaften für Schattenfarbe und -versatz sowie Outline-Farbe und -breite mit dokumentierten Grenzen definieren; beide Effekte sind standardmäßig deaktiviert.
2. Die Umsetzung in der bestehenden DirectWrite-/Direct2D-Pipeline einschließlich Zwischenfläche und Segment-Farbpinseln entwerfen. Insbesondere prüfen, welche zusätzliche Glyphen-/Geometrieausgabe für eine echte Outline benötigt wird; keine gleichwertige Unterstützung durch die bisherige `DrawTextLayout`-Ausgabe voraussetzen.
3. Festlegen, ob Versatz und Breite vor oder nach Rotation und Skalierung interpretiert werden. Effektüberstände und negative Versätze bei Messung, `AutoSize`, Zwischenflächengröße und Clipping berücksichtigen.
4. Das Zusammenspiel mit Segmentfarben, `Enabled`, transparenten Farben, Bild und Skalierung festlegen. Ressourcen und native Zeichenobjekte auch bei Fehlern zuverlässig freigeben.
5. Tests für Standardwerte, Effektgrenzen, transparente und deaktivierte Effekte, Abschneiden an allen Kanten sowie Kombinationen mit Rotation und Rich-Text ergänzen.

**Abnahme:** Effekte werden innerhalb des definierten Zeichenbereichs nicht unbeabsichtigt abgeschnitten und ändern ohne Aktivierung keine bestehende Darstellung.

## 5. Punkt 14.5 – Hintergrundprobe für adaptive Farbe

1. Die technisch zuverlässig erfassbare Quelle festlegen: Parent-Zeichenbereich und tatsächlich sichtbare, überlagerte Geschwister-Steuerelemente sind nicht zwangsläufig identisch. Mit der vorhandenen transparenten Direct2D-Zwischenfläche und `WS_EX_TRANSPARENT` abstimmen.
2. Eine optionale Hintergrundprobe mit definiertem Verhalten bei fehlendem Parent, nicht verfügbarem Handle oder nicht erfassbarem Hintergrund entwerfen. Fallback ist die normale `ForeColor`.
3. Aus der Probe eine repräsentative Helligkeit ableiten und anhand dokumentierter Kontrastregeln eine geeignete Vordergrundfarbe wählen. Den Einfluss des optionalen Bilds hinter dem Text ausdrücklich festlegen.
4. Festlegen, wie explizite Segmentfarben, deaktivierter Zustand, Schatten und Outline mit der adaptiven Farbe zusammenspielen.
5. Aktualisierung bei relevanten Hintergrund-, Positions-, Größen-, DPI- und Parent-Änderungen vorsehen; rekursive Paint-Aufrufe und unnötiges Neuzeichnen vermeiden. Neu eingeführte Ereignisabonnements bei Parent-Wechsel und Dispose entfernen.
6. Tests für helle und dunkle Hintergründe, Fallback, Bild, Parent-Wechsel und wiederholtes Zeichnen ergänzen. Grenzen bei komplexen oder dynamischen Hintergründen dokumentieren.

**Abnahme:** Die Funktion ist opt-in, fällt zuverlässig auf `ForeColor` zurück und beeinträchtigt die bestehende Transparenz nicht.

## Abschluss und Prüfung

- Pro Unterpunkt XML-Kommentare und `SchlumpfSoftControlsNET/TransparentLabelControl/TransparentLabelControl.md` einschließlich Anwendungsbeispielen aktualisieren; den Status in `SchlumpfSoftControlsNET/geplante Erweiterungen.md` erst nach erfolgreicher Umsetzung ändern. Punkt 14.1 ist dort bereits als umgesetzt eingetragen.
- Bestehende und neue Windows-/STA-Tests ausführen; zusätzlich das Zusammenspiel der Erweiterungen, die Text-/Segment-Synchronisierung und eine tatsächliche Designer-Serialisierung einschließlich Wiederherstellung prüfen.
- Builds für die aktuell konfigurierten Ziele **.NET 8 bis .NET 11 für Windows** durchführen und neue Warnungen beheben beziehungsweise nicht überprüfbare Ziele und Warnungen melden. Durch Builds geänderte Versionsnummern nicht zurücksetzen.
- Die Darstellung zusätzlich in der vorhandenen Demo auf unterschiedlichen Hintergründen und DPI-Einstellungen prüfen, insbesondere Clipping, Bild, Transparenz und Kombinationen aktivierter Erweiterungen.

Die Erweiterungen können jeweils einzeln abgeschlossen und freigegeben werden; sie müssen nicht als eine einzige Änderung umgesetzt werden.
