# Umsetzungsplan: TransparentLabelControl

## Ausgangslage

`TransparentLabel` erbt von WinForms `Label` und verwendet bislang dessen Text- und Layoutlogik. Die Transparenz beruht unter anderem auf `WS_EX_TRANSPARENT`; ein eigener Text-Renderer ist nicht vorhanden. Bestehende Tests prüfen unter anderem `AutoSize`, Padding und Parent-Wechsel.

**Empfohlene Reihenfolge:** **14.1 → 14.3 → 14.4 → 14.2 → 14.5**. Das Segmentmodell bildet die Grundlage für die gemeinsame Messung. Darauf bauen Rotation und Effekte auf; die Hintergrundprobe wird zuletzt ergänzt, weil sie vom tatsächlichen Zeichenbereich und der Transparenzdarstellung abhängt.

## Vorbereitung: Kompatibilität und Zeichenmodell

1. Bestehende Darstellung und Tests für `SchlumpfSoftControlsNET/TransparentLabelControl/TransparentLabel.vb` als Ausgangsbasis sichern.
2. Festlegen, welche geerbten Eigenschaften der eigene Renderer unterstützt, insbesondere `Text`, `Font`, `ForeColor`, `TextAlign`, `Padding`, `AutoSize`, `AutoEllipsis`, `RightToLeft` und `UseMnemonic`.
3. Standardverhalten unverändert lassen: Ohne aktivierte Erweiterung soll weiterhin die Basisklasse zeichnen und messen.
4. Eine gemeinsame interne Darstellung für Textläufe, gemessene Bereiche und spätere Transformationen entwerfen. Messung und Zeichnung müssen dasselbe Renderingverfahren verwenden.
5. API-Entscheidungen vor der jeweiligen Implementierung konkretisieren; die nachstehenden Namen sind Vorschläge.

**Abnahme:** Bestehende Anwendungen und Layouttests funktionieren ohne aktivierte Erweiterungen unverändert.

## 1. Punkt 14.1 – Rich-Text-Light

1. Ein Segmentmodell für Text, optionalen Schriftschnitt und optionale Farbe definieren. Fehlende Formatierungen übernehmen `Font` beziehungsweise `ForeColor` des Controls.
2. Den Umgang mit `Text` festlegen: Es muss eindeutig sein, welche Quelle bei gesetzten Segmenten maßgeblich ist und welcher Klartext für Barrierefreiheit bereitsteht.
3. Eine für den WinForms-Designer geeignete Segmentverwaltung mit Änderungsbenachrichtigung vorsehen.
4. Einen eigenen Renderer für formatierte Segmente ergänzen; dabei Ausrichtung, Padding, Zeilenumbrüche und das Messen zusammengehörig behandeln.
5. Änderungen an Segmenten, Schrift und Farbe gezielt neu messen beziehungsweise neu zeichnen. Erzeugte Grafikressourcen freigeben.
6. Tests für leere Segmente, gemischte Formate, Änderungen nach dem Hinzufügen, Ausrichtung und Standardverhalten ergänzen.

**Abnahme:** Gemischte Textläufe werden korrekt dargestellt; ohne Segmente bleibt das bisherige Label-Verhalten erhalten.

## 2. Punkt 14.3 – AutoFit-Modi

1. Ein Layoutmodell für normalen Text **und** formatierte Segmente implementieren.
2. Das Zusammenspiel der neuen Modi mit den vorhandenen Eigenschaften `AutoSize` und `AutoEllipsis` verbindlich festlegen, statt gleichartige Einstellungen unabhängig voneinander wirken zu lassen.
3. Die Modi umsetzen:
   - **AutoSize:** benötigte Größe einschließlich Padding ermitteln.
   - **Wrap:** Textläufe an verfügbaren Zeilenbreiten umbrechen.
   - **Ellipsis:** Text bei Platzmangel definiert kürzen.
   - **ScaleToBounds:** Schrift innerhalb dokumentierter Grenzen an den verfügbaren Bereich anpassen.
4. Neuvermessung bei Änderungen von Text, Segmenten, Schrift, Größe, Padding und DPI sicherstellen.
5. Tests für Grenzgrößen, leeren Text, lange Wörter, mehrzeiligen Text und Kombinationen mit Rich-Text ergänzen.

**Abnahme:** Messung und Darstellung stimmen überein; das geerbte `AutoSize`-Verhalten bleibt im Standardmodus erhalten.

## 3. Punkt 14.4 – Drehung und Transformation

1. Zunächst einen begrenzten, dokumentierten Drehumfang festlegen, beispielsweise `0°`, `90°`, `180°` und `270°`; Standard bleibt `0°`.
2. Zeichenkoordinaten, Ausrichtung und Clipping auf Basis des vorhandenen Layouts transformieren. Den Grafikzustand nach dem Zeichnen wiederherstellen.
3. Bei `AutoSize` und Messung die gedrehten Abmessungen berücksichtigen.
4. Die Kombination mit Umbruch, Ellipse, Skalierung und Segmentformatierung prüfen.
5. Tests für alle unterstützten Winkel, Padding, Größenänderungen und Rückkehr zu `0°` ergänzen.

**Abnahme:** Drehung verändert weder den globalen Grafikzustand noch das unveränderte Standardverhalten.

## 4. Punkt 14.2 – Textschatten und Outline

1. Optionale Eigenschaften für Schattenfarbe und -versatz sowie Outline-Farbe und -breite definieren; beide Effekte sind standardmäßig deaktiviert.
2. Effekte in die bestehende Zeichenpipeline integrieren. Dabei festlegen, ob Versatz und Breite vor oder nach der Rotation interpretiert werden.
3. Effektüberstände bei Messung, `AutoSize` und Clipping berücksichtigen.
4. Zusammenspiel mit Segmentfarben und Skalierung definieren; auch deaktivierte oder transparente Effekte prüfen.
5. Grafikobjekte und Schriftressourcen zuverlässig freigeben.
6. Tests für Standardwerte, Effektgrenzen und Kombinationen mit Rotation und Rich-Text ergänzen.

**Abnahme:** Effekte werden nicht unbeabsichtigt abgeschnitten und ändern ohne Aktivierung keine bestehende Darstellung.

## 5. Punkt 14.5 – Hintergrundprobe für adaptive Farbe

1. Zunächst die **technisch zuverlässig erfassbare Quelle** festlegen: Parent-Zeichenbereich und tatsächlich sichtbare, überlagerte Geschwister-Steuerelemente sind nicht zwangsläufig identisch.
2. Eine optionale Hintergrundprobe mit klar definiertem Verhalten bei fehlendem Parent, nicht verfügbarem Handle oder nicht erfassbarem Hintergrund entwerfen. Fallback: normale `ForeColor`.
3. Aus der Probe eine repräsentative Helligkeit ableiten und anhand dokumentierter Kontrastregeln eine geeignete Vordergrundfarbe wählen.
4. Festlegen, wie explizite Segmentfarben und Outline mit der adaptiven Farbe zusammenspielen.
5. Aktualisierung bei relevanten Hintergrund-, Positions-, Größen- und Parent-Änderungen vorsehen; rekursive Paint-Aufrufe und unnötiges Neuzeichnen vermeiden. Ereignisabonnements bei Parent-Wechsel und Dispose entfernen.
6. Tests für helle und dunkle Hintergründe, Fallback, Parent-Wechsel und wiederholtes Zeichnen ergänzen. Grenzen bei komplexen oder dynamischen Hintergründen dokumentieren.

**Abnahme:** Die Funktion ist opt-in, fällt zuverlässig auf `ForeColor` zurück und beeinträchtigt die bestehende Transparenz nicht.

## Abschluss und Prüfung

- Pro Unterpunkt XML-Kommentare und `SchlumpfSoftControlsNET/TransparentLabelControl/TransparentLabelControl.md` einschließlich Anwendungsbeispielen aktualisieren; den Status in `SchlumpfSoftControlsNET/geplante Erweiterungen.md` erst nach erfolgreicher Umsetzung ändern.
- Bestehende und neue Windows-/STA-Tests ausführen; zusätzlich das Zusammenspiel der Erweiterungen und die Designer-Serialisierung prüfen.
- Builds für die aktuell konfigurierten Ziele **.NET 8 bis .NET 11 für Windows** durchführen und neue Warnungen beheben beziehungsweise nicht überprüfbare Warnungen melden.
- Die Darstellung zusätzlich in der vorhandenen Demo auf unterschiedlichen Hintergründen und DPI-Einstellungen prüfen.

Die Erweiterungen können jeweils einzeln abgeschlossen und freigegeben werden; sie müssen nicht als eine einzige Änderung umgesetzt werden.
