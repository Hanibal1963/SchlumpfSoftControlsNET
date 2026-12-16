# Umsetzungsplan: ShapeControl

## Ausgangslage und Reihenfolge

`ShapeControl.Shape` zeichnet bislang horizontale, vertikale und diagonale Linien sowie Rechtecke und Ellipsen, die teilweise gefüllt sind. `ShapeModes` enthält die Werte 0 bis 6. Geometrie, Zeichenstift und Volltonpinsel werden zwischengespeichert; `BeginUpdate` und `EndUpdate` bündeln Eigenschaftsänderungen. Die Darstellung verwendet `System.Drawing` und ein transparentes WinForms-Control.

**Empfohlene Reihenfolge: 13.1 → 13.2 → 13.3 → 13.5 → 13.4.** Die zusätzlichen Formen schaffen eine gemeinsame Geometriegrundlage. Linienarten und Füllungen erweitern darauf die Zeichenmittel. Transformationen legen das endgültige Koordinatensystem fest; der Hit-Test wird danach an sichtbare Kontur, Füllung und Transformation angepasst. Eine unabhängige Vorbereitung sichert das bisherige Verhalten.

Die angegebenen API-Namen sind Vorschläge. Vor der jeweiligen Umsetzung sind konkrete Signaturen und noch offene Verhaltensentscheidungen festzulegen. Jeder Unterpunkt wird einschließlich Tests und Dokumentation einzeln abgeschlossen; bei größeren Änderungen schrittweise vorgehen und im Guided-Modus vor jedem größeren Schritt eine Freigabe einholen.

## Vorbereitung: Bestand und Zeichenmodell

1. `SchlumpfSoftControlsNET/ShapeControl/Shape.vb`, `ShapeModes.vb` und `DiagonalLineModes.vb` sowie `ShapeControl.md` und die Tests unter `SchlumpfSoftControlsNET.Tests/Shape/` als Ausgangspunkt heranziehen. Standardwerte, Pixelrundung, Füll- und Zeichenreihenfolge, Transparenz, Ressourcenfreigabe und Designer-Verhalten festhalten.
2. Die Tests insbesondere für alle sieben bestehenden Modi, beide Diagonalrichtungen, unterschiedliche Größen und Linienbreiten sowie wiederholtes Zeichnen und `BeginUpdate`/`EndUpdate` als Regressionen erhalten. Die bestehenden Referenzvergleiche dürfen bei neuen Enum-Werten nicht stillschweigend leere Referenzbilder erwarten: Alte Modi explizit abgrenzen und neue Modi separat unabhängig prüfen.
3. Ein gemeinsames internes Geometriemodell für offene Linien und geschlossene Konturen entwerfen. Zeichnung und späterer Hit-Test sollen dieselbe zugrunde liegende Geometrie und dieselben Transformationen verwenden; eine zwingende Umstellung der bisherigen Zeichenoperationen ist nicht erforderlich, wenn sie die Pixelkompatibilität gefährdet.
4. Geltungsbereich der Koordinaten, Füllflächen, Umrisse und Cache-Schlüssel festlegen. Bei ungültigen oder sehr kleinen Abmessungen vorhersehbar und ohne GDI+-Fehler reagieren. Neue Grafikobjekte und ersetzte Cache-Einträge zuverlässig freigeben.
5. Kompatibilitätsgrundsatz festhalten: Neue Funktionen sind ohne Aktivierung wirkungslos; Standarddarstellung, vorhandene Enum-Zahlenwerte, Property-Semantik und Designer-Dateien bleiben erhalten. Keine neuen NuGet-Abhängigkeiten ohne Rücksprache.

**Abnahme:** Bestehende Tests bilden das bisherige Verhalten ab; die Architektur ermöglicht neue Formen, Zeichenmittel und Trefferprüfungen, ohne bestehende Pixeländerungen unbeabsichtigt einzuführen.

## 1. Punkt 13.1 – Zusätzliche Formen

1. `ShapeModes` additiv um Polygon, abgerundetes Rechteck, Pfeil und Stern ergänzen; vorhandene Zahlenwerte nicht ändern. Für jede neue Form verbindlich festlegen, ob es eine Kontur-, Füll- oder beide Varianten gibt und wie sie sich in das bestehende Muster einfügt.
2. Geometrieparameter und ihre Einheiten definieren: insbesondere Polygonpunkte beziehungsweise -ecken, Eckenradius, Pfeilrichtung und -proportionen sowie Sternspitzen und Innenradius. Sinnvolle Standards, erlaubte Grenzen, Verhalten bei ungültigen Eingaben und Auswirkungen einer Größenänderung dokumentieren. Eine frei bearbeitbare Punktliste nur mit eindeutigem Eigentum, Änderungsbenachrichtigung und Designer-Verhalten anbieten.
3. Für geschlossene Formen passende Geometrie-Builder ergänzen; für gegebenenfalls offene Formen deren Füll- und Konturverhalten ausdrücklich festlegen. Innen- und Außenbereiche, Linienbreite, Kantenglättung und Größen nahe null berücksichtigen.
4. Geometrie bei Änderungen aller relevanten Parameter invalidieren; unveränderte Setter dürfen keine unnötigen Neuzeichnungen auslösen. `RequestRepaint`, `BeginUpdate`/`EndUpdate` und die Freigabe ersetzter `GraphicsPath`-Objekte berücksichtigen.
5. Die Auswahl und Steuerung in `SchlumpfSoftControlsNET.Demo/FormShape.vb` und bei Bedarf `FormShape.Designer.vb` um die neuen Modi erweitern. Die vorhandene explizite Index-zu-Modus-Zuordnung und Aktivierung der Füllfarbauswahl beachten.
6. Tests für jede Form und Variante, definierte Geometriepunkte, Füllung und Kontur, kleine beziehungsweise stark unterschiedliche Abmessungen, Parametervalidierung, Cache-Invalidierung, Designer-Serialisierung und alte Modi ergänzen.

**Abnahme:** Alle neuen Formen sind darstellbar und getestet; vorhandene Formen und deren numerische Enum-Werte bleiben unverändert.

## 2. Punkt 13.2 – Linienarten

1. Eigenschaften für durchgezogen, gestrichelt, gepunktet und benutzerdefiniert entwerfen, beispielsweise `DashStyle` und `DashPattern`. Standard bleibt durchgezogen; Namenskonflikte mit `System.Drawing.Drawing2D.DashStyle` vermeiden.
2. Die Regeln für eigene Muster festlegen: gültige Länge und positive endliche Werte, Interpretation relativ zur Stiftbreite, Wechsel zwischen Standard- und benutzerdefiniertem Stil sowie Fehlerverhalten. Arrays beim Setzen und Lesen defensiv kopieren, damit externe Änderungen den Cache nicht unbemerkt verändern.
3. Die Stiftkonfiguration und ihren Cache um Stil und Muster erweitern. Änderungen an Farbe, Breite, Stil oder Muster müssen den Stift vor dem nächsten Zeichnen korrekt ersetzen; Ressourcen auch bei Fehlern und `Dispose` freigeben.
4. Linienenden, Übergänge, geschlossene Konturen und das Zusammenspiel mit allen neuen Formen definieren. Füllungen bleiben unabhängig vom Linienstil; transparente Linienfarben behalten ihre bisherige Bedeutung.
5. Designer-Standardwerte und Serialisierung inklusive eigener Muster festlegen. Zustandswechsel und Aktualisierungsblöcke testen; die Demo um eine geeignete Auswahl ergänzen.
6. Tests für Standardkompatibilität, alle Stile, valide und invalide Muster, defensive Kopien, Parameterwechsel und sichtbare Strichlücken bei verschiedenen Linienbreiten ergänzen.

**Abnahme:** Alle unterstützten Konturen verwenden die gewählte Linienart; ohne Konfiguration bleibt die bisherige durchgezogene Darstellung erhalten.

## 3. Punkt 13.3 – Gradientenfüllung

1. Einen Füllmodus mit Vollton als Standard sowie linearem und radialem Verlauf festlegen. Start- und Endfarbe, Richtung beziehungsweise Winkel und bei Bedarf Mittelpunkt und Ausdehnung definieren; die bestehende `FillColor` im Volltonmodus unverändert weiterverwenden.
2. Eine interne Brush-Factory für gefüllte Formen ergänzen. Lineare Verläufe und radiale Verläufe mit den verfügbaren `System.Drawing.Drawing2D`-Pinseln abbilden; die genaue radiale Interpretation bei nicht kreisförmigen Formen dokumentieren.
3. Für offene Linien und ungefüllte Formen ausdrücklich festlegen, dass Fülleinstellungen keine sichtbare Wirkung haben. Füllbereich, Transparenz, Alpha-Blending und Zeichenreihenfolge mit Rand und Strichmustern festlegen, ohne das bisherige Volltonverhalten zu verändern.
4. Den bisherigen `SolidBrush`-Cache so erweitern oder ersetzen, dass Modus, Farben, Geometrie, Größe und alle Verlaufsparameter berücksichtigt werden. Ungültige beziehungsweise leere Bereiche vor der Pinselerzeugung behandeln; ersetzte und verbleibende Pinsel freigeben.
5. Setter, Standardwerte, Designer-Serialisierung und gebündelte Neuzeichnung prüfen. Eine Demoauswahl für beide Verläufe und ihre Farben vorsehen.
6. Tests für Vollton-Regression, lineare und radiale Farbverteilung, Transparenz, Größen- und Parameterwechsel, leere Bereiche, ungefüllte Formen sowie Ressourcenlebensdauer ergänzen. Pixelprüfungen an repräsentativen Punkten statt unnötig fragiler vollständiger Bildvergleiche ausrichten.

**Abnahme:** Beide Verlaufsarten füllen alle dafür vorgesehenen geschlossenen Formen; Vollton und bestehende Anwendungen bleiben unverändert.

## 4. Punkt 13.5 – Transformationsoptionen

1. Rotation und Skalierung als optionale Eigenschaften definieren, beispielsweise Winkel in Grad und horizontale beziehungsweise vertikale Skalierungsfaktoren. Identitätswerte sind 0° und 1; nur endliche Werte und eine eindeutig dokumentierte positive Skalierung zulassen.
2. Bezugspunkt und Reihenfolge verbindlich festlegen, beispielsweise Skalierung und anschließende Rotation um die Mitte des Clientbereichs. Festhalten, ob Linienbreite und Verlauf mittransformiert werden und dass über den Clientbereich hinausragende Teile abgeschnitten werden; Größe und Layout des Controls ändern sich nicht automatisch.
3. Eine wiederverwendbare Transformationsmatrix für Zeichen- und spätere Trefferlogik bereitstellen. Bestehende `Graphics`-Transformationen respektieren, den Grafikzustand sichern und auch bei Fehlern wiederherstellen. Der Identitätspfad muss das bisherige Zeichnen einschließlich Pixelrundung erhalten.
4. Geometrie-, Stift- und Pinsel-Caches auf Abhängigkeiten prüfen; nach Änderungen an Größe, Formparametern oder Transformation keine veralteten Objekte verwenden. Matrizen und temporäre Zeichenressourcen freigeben. Grenzen der Gerätepixelausrichtung bei Transformationen dokumentieren.
5. Designer-Metadaten, Aktualisierungsblöcke und Demobedienung für Rotation und Skalierung ergänzen.
6. Tests für Identität, 90° und weitere Winkel, gleichmäßige und ungleichmäßige Skalierung, Mittelpunkt und Reihenfolge, Clipping, ungültige Werte, Änderungen nach erneutem Zeichnen sowie die Kombination mit Formen, Strichmustern und Verläufen ergänzen. Wiederherstellung des Grafikzustands gesondert prüfen.

**Abnahme:** Transformationen wirken ausschließlich auf das jeweilige Control; Identität erzeugt keine Regression und die Geometrie ist für den anschließenden Hit-Test eindeutig definiert.

## 5. Punkt 13.4 – Interaktionsereignisse

1. Einen präzisen Ereignisvertrag für `ShapeClicked` festlegen: unterstützte Maustasten, Zeitpunkt und Anzahl der Auslösung, Koordinaten im Clientbereich sowie das Zusammenspiel mit geerbten `Click`- und `MouseClick`-Ereignissen. Kein geerbtes Ereignis unterdrücken oder doppelt auslösen.
2. Die Trefferregeln für offene Linien, ungefüllte Konturen und gefüllte Formen definieren. Linienbreite, transparente Farben, Strichlücken und eine gegebenenfalls konfigurierbare Treffertoleranz ausdrücklich behandeln; die Trefferfläche darf nicht versehentlich den gesamten Clientbereich umfassen.
3. Für die Prüfung die gemeinsame Geometrie nutzen und Clientkoordinaten mit der inversen Transformationsmatrix in den passenden Geometrieraum überführen oder eine nachweislich äquivalente Prüfung durchführen. Nicht invertierbare Transformationen durch Validierung verhindern beziehungsweise sicher behandeln; Clipping auf den Clientbereich beachten.
4. Mausereignisse im WinForms-Lebenszyklus integrieren. Das tatsächliche Verhalten von `WS_EX_TRANSPARENT`, überlappenden Controls und Parent durch Tests und manuelle Prüfung ermitteln; transparente Darstellung allein nicht als Nachweis für eine bestimmte Mausweiterleitung interpretieren.
5. Ereignisdaten und bei Bedarf eine öffentliche Trefferprüfungsfunktion mit XML-Dokumentation und Designer-Verhalten versehen. Die Demo soll Treffer und Nichttreffer sichtbar unterscheiden, ohne das Verhalten geerbter Ereignisse zu verändern.
6. Windows-STA-Tests für Innenbereich, Rand und Außenbereich, alle Formfamilien, Strichlücken, Toleranz, transparente Farben, Rotation und Skalierung, Client-Clipping sowie einzelne und doppelte Klicks ergänzen. Ereignisanzahl und geerbte Ereignisse mitprüfen; ergänzend Parent- und Überlappungsfälle in der Demo prüfen.

**Abnahme:** Das neue Ereignis wird genau gemäß Vertrag bei Treffern ausgelöst; transformierte und untransformierte Formen sowie die bestehenden Mausereignisse verhalten sich konsistent.

## Querschnitt und Abschluss

- Nach jedem Unterpunkt die zugehörigen XML-Kommentare und `SchlumpfSoftControlsNET/ShapeControl/ShapeControl.md` mit Signaturen, Standardwerten, Grenzen, Ausnahmen und Anwendungsbeispielen aktualisieren. Die Abschnitte und Statusangaben gemäß den Projektregeln pflegen; den zugehörigen Punkt in `SchlumpfSoftControlsNET/geplante Erweiterungen.md` erst nach vollständiger Umsetzung und Prüfung als umgesetzt markieren.
- Änderungen an öffentlichen APIs mit Designer-Serialisierung, `DefaultValue` beziehungsweise `ShouldSerialize`/`Reset` und bestehenden `.Designer.vb`-Dateien überprüfen. Tests unter `SchlumpfSoftControlsNET.Tests/Shape/` für jeden Schritt ausführen und um gezielte Kombinations- und Regressionstests erweitern.
- Die betroffenen Windows-Zielplattformen gemäß Projektdateien für .NET 8, 9, 10 und 11 bauen und testen, soweit installierte SDKs und Laufzeiten dies ermöglichen. Neue Compiler- und Analyzerwarnungen an der Ursache beheben; nicht überprüfbare Ziele und verbleibende Warnungen melden. Durch einen Build automatisch geänderte Versionsnummern nicht zurücksetzen.
- Die Demo für Designer, Transparenz, unterschiedliche Größen, Linienbreiten, DPI-Einstellungen und Kombinationen aus Formen, Strichen, Füllungen, Transformationen und Treffern überprüfen. Manuelle Prüfungen und ihre Ergebnisse festhalten.
- Keine Compiler- oder Analyzerwarnungen pauschal unterdrücken. Ressourcenfreigabe und Lebensdauer von Stiften, Pinseln, Pfaden und Matrizen über wiederholte Änderungen und `Dispose` prüfen.
