# ShapeControl

Steuerelement zum Darstellen von Linien, Rechtecken, Ellipsen, Polygonen, abgerundeten Rechtecken, Pfeilen und Sternen.

`ShapeControl` ist ein leichtgewichtiges WinForms-Control zur Darstellung einfacher Vektorformen mit Zeichenoperationen aus `System.Drawing`. Es eignet sich für UI-Trennlinien, einfache Markierungen, Status-Indikatoren oder visuelle Gruppierungen.

## 1. Konstruktoren

- `New()`: Initialisiert eine neue Instanz von `Shape` und richtet Standardwerte sowie Zeichenstile ein.

---

## 2. Ereignisse

- Keine steuerelement-spezifischen Ereignisse dokumentiert.

---

## 3. Eigenschaften

- `ShapeModus`: Legt die anzuzeigende Form fest oder gibt diese zurück. Der Standardwert ist `HorizontalLine`.
- `LineWidth`: Legt die Breite der Linie oder Rahmenlinie fest oder gibt diese zurück. Werte kleiner als 1, einschließlich negativer Unendlichkeit, werden auf 1 gesetzt; der Standardwert ist 2. Endliche Bruchteile werden für die Darstellung auf ganze Pixel gerundet (Mittelpunkte aufwärts); der gespeicherte Wert bleibt unverändert. `NaN` und positive Unendlichkeit werden gespeichert und beim Zeichnen an GDI+ weitergegeben; für verlässliche Darstellung sollten endliche Werte verwendet werden.
- `LineColor`: Legt die Farbe der Linie oder Rahmenlinie fest oder gibt diese zurück. Der Standardwert ist `Black`.
- `FillColor`: Legt die Volltonfarbe beziehungsweise die erste Verlaufsfarbe für gefüllte Formen fest oder gibt diese zurück. Der Standardwert ist `Transparent`.
- `FillMode`: Wählt zwischen `Solid`, `LinearGradient` und `RadialGradient`. Der Standardwert ist `Solid`; ein nicht definierter Wert löst `ArgumentOutOfRangeException` aus.
- `GradientColor`: Legt die zweite Farbe eines linearen oder radialen Verlaufs fest. Der Standardwert ist `Transparent`.
- `GradientAngle`: Legt den Winkel eines linearen Verlaufs in Grad fest. Endliche Werte werden modulo 360 normalisiert; durch Gleitkommarundung kann bei sehr kleinen negativen Werten genau 360 entstehen. Der Standardwert ist `0`. `NaN` und unendliche Werte lösen `ArgumentOutOfRangeException` aus.
- `GradientCenter`: Legt den Mittelpunkt eines radialen Verlaufs als normalisierte `PointF`-Koordinate fest. `(0, 0)` ist oben links und `(1, 1)` unten rechts; der Standardwert ist `(0,5; 0,5)`. Endliche Komponenten werden einzeln auf den Bereich 0 bis 1 begrenzt; bei `NaN` oder Unendlichkeit wird `ArgumentOutOfRangeException` ausgelöst. Der Designer ermittelt Änderungen und setzt den Wert über `ShouldSerializeGradientCenter` und `ResetGradientCenter` zurück.
- `GradientRadius`: Legt den Radius eines radialen Verlaufs relativ zur kleineren Ausdehnung der Füllfläche fest. Endliche Werte größer als `1` werden auf `1` begrenzt; der Standardwert ist `0,5`. Werte kleiner oder gleich 0 sowie `NaN` und unendliche Werte lösen `ArgumentOutOfRangeException` aus.
- `DashStyle`: Legt die Linienart für Linien und Rahmen fest. Unterstützt unter anderem `Solid`, `Dash`, `Dot`, `DashDot` und `DashDotDot`; Standardwert ist `Solid`. Nicht definierte Enumerationswerte lösen `ArgumentOutOfRangeException` aus.
- `DashPattern`: Legt ein optionales benutzerdefiniertes Muster aus abwechselnden Strich- und Lückenlängen fest. `Nothing` verwendet `DashStyle`; ein gesetztes Muster hat Vorrang. Das Muster muss mindestens zwei strikt positive, endliche Werte enthalten und wird beim Setzen sowie Lesen defensiv kopiert. Ein zu kurzes Muster löst `ArgumentException`, ein ungültiger Musterwert `ArgumentOutOfRangeException` aus.
- `DashOffset`: Verschiebt den Beginn des Linienmusters entlang der Kontur in Zeichenstift-Einheiten. Der Standardwert ist `0`; `NaN` und unendliche Werte lösen `ArgumentOutOfRangeException` aus.
- `DiagonalLineModus`: Legt fest, in welcher Richtung eine diagonale Linie gezeichnet wird.
- `PolygonPointCount`: Legt die Anzahl der Polygonecken fest. Werte werden auf den Bereich 3 bis 32 begrenzt; Standardwert ist 6. Für Sterne gilt stattdessen `StarPointCount`.
- `CornerRadius`: Legt den Eckradius abgerundeter Rechtecke fest. Negative Werte und `NaN` werden auf 0, positive Unendlichkeit auf `Single.MaxValue` gesetzt; der effektive Radius wird an die Controlgröße angepasst. Standardwert ist 8.
- `ArrowDirection`: Legt die Pfeilrichtung (`Up`, `Right`, `Down` oder `Left`) fest; Standardwert ist `Right`.
- `ArrowHeadRatio`: Legt den Anteil der Pfeillänge für die Pfeilspitze fest und beeinflusst auch die Schaftbreite. Werte werden auf den Bereich 0,1 bis 0,9 begrenzt; `NaN` wird durch den Standardwert 0,35 ersetzt.
- `StarPointCount`: Legt die Anzahl der äußeren Sternzacken fest. Werte werden auf den Bereich 3 bis 32 begrenzt; Standardwert ist 5.
- `StarInnerRadiusRatio`: Legt das Verhältnis des inneren zum äußeren Sternradius fest. Werte werden auf den Bereich 0,1 bis 0,9 begrenzt; `NaN` wird durch den Standardwert 0,5 ersetzt.
- `BackColor`: Im Designer ausgeblendet, da für dieses Steuerelement nicht relevant.
- `BackgroundImage`: Im Designer ausgeblendet, da für dieses Steuerelement nicht relevant.
- `BackgroundImageLayout`: Im Designer ausgeblendet, da für dieses Steuerelement nicht relevant.
- `Font`: Im Designer ausgeblendet, da für dieses Steuerelement nicht relevant.
- `ForeColor`: Im Designer ausgeblendet, da für dieses Steuerelement nicht relevant.
- `RightToLeft`: Im Designer ausgeblendet, da für dieses Steuerelement nicht relevant.
- `Text`: Im Designer ausgeblendet, da für dieses Steuerelement nicht relevant.

---

## 4. Funktionen

- `BeginUpdate()`: Beginnt einen Aktualisierungsblock für die Shape-Eigenschaften. Aufrufe dürfen verschachtelt werden und müssen jeweils mit `EndUpdate()` abgeschlossen werden.
- `EndUpdate()`: Beendet einen Aktualisierungsblock. Nach dem äußersten Aufruf wird bei geänderten Shape-Eigenschaften eine Neuzeichnung angefordert. Ohne passenden `BeginUpdate()`-Aufruf wird `InvalidOperationException` ausgelöst. `EndUpdate()` sollte in einem `Finally`-Block aufgerufen werden.

---

## 5. Hilfstypen/Strukturen

- `ShapeModes`: Horizontale, vertikale und diagonale Linie sowie Rechteck, Ellipse, Polygon, abgerundetes Rechteck, Pfeil und Stern. Die flächigen Formen sind jeweils ungefüllt und gefüllt verfügbar.
- `FillModes`: Gleichmäßige Volltonfüllung sowie linearer und radialer Farbverlauf.
- `DiagonalLineModes`: Diagonale von links oben nach rechts unten oder von links unten nach rechts oben.
- `ArrowDirections`: Pfeilrichtung nach oben, rechts, unten oder links.

---

## 6. Hinweise

- Das Steuerelement ist für leichte UI-Dekorationen ausgelegt und zeichnet Linien, Rechtecke, Ellipsen, Polygone, abgerundete Rechtecke, Pfeile und Sterne.
- Die Koordinaten der Grundformen sowie die `GraphicsPath`-Geometrien der neuen Formen werden pro Control zwischengespeichert und nach Änderungen von Größe, Linienbreite oder Formparametern neu berechnet.
- Zeichenstift, Füllpinsel und komplexer Geometriepfad werden pro Control wiederverwendet. Der Füllpinsel berücksichtigt Füllmodus, beide Farben, Winkel, Mittelpunkt, Radius, Füllgrenzen und Controlgröße. Bei Änderungen werden die betroffenen Objekte beim nächsten Zeichnen ersetzt und freigegeben. `Dispose` gibt verbleibende Zeichenmittel frei; das Control muss wie andere WinForms-Steuerelemente nach der Verwendung entsorgt werden.
- Änderungen an Shape-Modi, Farben, Linienbreite, Linienart und Formparametern lösen nur bei tatsächlicher Änderung eine Neuzeichnung aus. Bei vorhandenem Handle wird für den transparenten Hintergrund der betreffende Elternbereich samt untergeordneten Controls invalidiert. Andere geerbte Eigenschaften, Größenänderungen und externe Neuzeichnungsanforderungen werden durch `BeginUpdate()` nicht unterdrückt.
- Shape-Eigenschaften erstellen bei Änderungen das Fensterhandle nicht neu. Anwendungen dürfen sich daher nicht auf dadurch ausgelöste Handle-Zerstörungs- und Erstellungsereignisse verlassen.
- **Verhaltensänderung:** Linienbreiten werden für den normalen WinForms-Zeichenkontext auf ganze Pixel gerundet. Horizontale und vertikale Linien sowie Rechtecke werden ohne Kantenglättung gezeichnet; Diagonalen, Ellipsen und komplexe Pfade werden geglättet. Der Grafikzustand wird nach dem Zeichnen wiederhergestellt. Bei zusätzlichen Grafiktransformationen durch Aufrufer ist eine Ausrichtung auf physische Gerätepixel nicht garantiert.
- Die Designer-Standardwerte sind `HorizontalLine`, Linienbreite `2`, Linienfarbe `Black`, Füllfarbe `Transparent`, `FillMode.Solid`, zweite Verlaufsfarbe `Transparent`, Verlaufswinkel `0`, Verlaufsmittelpunkt `(0,5; 0,5)`, Verlaufsradius `0,5`, `DashStyle.Solid`, kein `DashPattern`, `DashOffset 0`, Diagonalrichtung `TopLeftToBottomRight`, sechs Polygonecken, Eckradius `8`, Pfeilrichtung `Right`, Pfeilspitzenanteil `0,35`, fünf Sternzacken und ein inneres Sternradiusverhältnis von `0,5`.
- Verläufe werden ausschließlich für gefüllte Shape-Modi verwendet. Linien und ungefüllte Formen behalten ihr bisheriges Verhalten.
- Ein linearer Verlauf wird zwischen `FillColor` und `GradientColor` entlang des lokalen Control-Koordinatensystems erzeugt. Ein radialer Verlauf beginnt bei `GradientCenter` mit `FillColor` und läuft bis zum konfigurierten Radius zu `GradientColor`.
- Transparente Farben bleiben transparent. Identische Farben ergeben eine optisch einfarbige Füllung. Bei sehr kleinen Füllflächen wird ein minimal gültiger GDI+-Verlaufsbereich verwendet.
- Ein benutzerdefiniertes Linienmuster beeinflusst ausschließlich Linien und Konturen. Füllungen gefüllter Formen bleiben unabhängig von `DashStyle`, `DashPattern` und `DashOffset` vollflächig.
- Bei sehr kurzen Linien kann ein gültiges Muster vollständig oder weitgehend unsichtbar bleiben, wenn kein Strichabschnitt in die verfügbare Konturlänge passt.

---

## 7. bereits umgesetzte Optimierungen

- Geometrie für Rechtecke, Ellipsen und Linien wird abhängig von Größe und Linienbreite zwischengespeichert.
- Polygon-, abgerundete Rechteck-, Pfeil- und Sternpfade werden abhängig von Größe, Linienbreite und Formparametern zwischengespeichert.
- Zeichenstift und Füllpinsel werden wiederverwendet und bei Bedarf ersetzt oder freigegeben.
- Der Zeichenstift-Cache berücksichtigt Farbe, Breite, `DashStyle`, `DashPattern` und `DashOffset`; bei Änderungen wird der bisherige Zeichenstift freigegeben.
- Im normalen WinForms-Zeichenkontext werden Linienbreiten auf ganze Pixel gerundet und Konturen formabhängig geglättet; Grenzen bei Transformationen stehen in Abschnitt 6. Setter invalidieren nur bei Änderungen, und verschachtelte `BeginUpdate`-/`EndUpdate`-Blöcke bündeln Neuzeichnungen.
- Typgerechte Designer-Standardwerte sowie `ShouldSerialize` und `Reset` für die dafür implementierten Farb-, Verlaufs- und Linienmuster-Eigenschaften verbessern die Serialisierung.
- Der Füllpinsel wird abhängig von Füllmodus, Farben, Verlaufsparametern, Füllgrenzen und Controlgröße als `SolidBrush`, `LinearGradientBrush` oder `PathGradientBrush` gecacht.

---

## 8. bereits umgesetzte Erweiterungen

### zusätzliche Formen

- Die zusätzlichen Formen Polygon, abgerundetes Rechteck, Pfeil und Stern sind jeweils in ungefüllter und gefüllter Variante verfügbar.
- Formparameter werden auf dokumentierte Mindest- und Höchstwerte begrenzt und lösen bei Änderungen eine Neuberechnung der Geometrie aus.
- Polygon, abgerundetes Rechteck, Pfeil und Stern, jeweils ungefüllt und gefüllt.
- Die neuen Modi und Parameter in `ShapeModes`, `ArrowDirections` und `Shape` ergänzen.
- Die Geometrien mit `GraphicsPath` erzeugen und abhängig von Größe, Linienbreite und Parametern zwischenspeichern.
- Gefüllte und ungefüllte Varianten mit den bestehenden Zeichenmitteln und Grafikzustandsregeln zeichnen.
- Parameter auf dokumentierte Grenzen begrenzen und Änderungen gezielt invalidieren.
- Tests für Modi, Parametergrenzen, Darstellung und Grafikzustand ergänzen.
- Unit-Tests für jeden neuen `ShapeModes`-Wert, Grenzwerte, Füllung, Rahmen, Größenänderungen und die Wiederverwendung beziehungsweise Invalidierung der Geometrie ergänzen.
- `ShapeControl.md` und die XML-Kommentare um die neuen Formen, Eigenschaften, Parametergrenzen und Anwendungsbeispiele erweitern.
- Das Steuerelement kann zusätzliche UI-Symbole und Markierungen ohne separate Zeichenlogik in Anwendungen darstellen. Die zentrale Geometrieberechnung hält Rendering, Designer-Unterstützung und Tests konsistent.

### Linienarten

- Gestrichelte, punktierte und weitere vordefinierte Linienarten sowie benutzerdefinierte Dash-Patterns.
- Das öffentliche Modell mit `DashStyle`, `DashPattern` und `DashOffset` festlegen.
- Defensive Kopien für `DashPattern` sowie Vorrang des Patterns gegenüber `DashStyle` implementieren.
- Den Zeichenstift-Cache bei Änderungen der Linienart erneuern und alte GDI+-Ressourcen freigeben.
- Linienarten auf Linien, Rahmen und Konturen aller unterstützten Formen anwenden; Füllungen unverändert lassen.
- Leere, negative, unendliche und zu kurze Pattern-Werte ablehnen und das Verhalten dokumentieren.
- Designer-Serialisierung, `ShouldSerialize`, `Reset` und Unit-Tests ergänzen.
- Beispiele und den Hinweis auf die begrenzte Sichtbarkeit bei sehr kurzen Linien dokumentieren.

Beispiel für eine benutzerdefinierte Kontur:

```vb
Using shape As New Shape()
    shape.ShapeModus = ShapeModes.Rectangle
    shape.DashPattern = New Single() {6.0F, 2.0F, 1.0F, 2.0F}
    shape.DashOffset = 1.0F
End Using
```

Anwendungen können Konturen und Linien visuell differenzieren, ohne auf eigene Zeichenroutinen ausweichen zu müssen. Der bestehende Zeichenstift-Cache bleibt auch bei häufigen Neuzeichnungen effizient.

### Gradientenfüllung

- Vollton-, lineare und radiale Füllungen für alle gefüllten Shape-Modi.
- Das öffentliche Füllmodell definieren: Vollton, linearer Gradient und radialer Gradient mit gemeinsamem Füllmodus sowie dokumentierten Standardwerten.
- Eigenschaften für Füllmodus, zweite beziehungsweise weitere Gradientfarben, linearen Winkel, Mittelpunkt und Radius des radialen Gradienten vorsehen; Wertebereiche und Koordinatensystem festlegen.
- Eine interne Brush-Factory einführen, die abhängig von Füllmodus und Formgrenzen einen `SolidBrush`, `LinearGradientBrush` oder eine geeignete Pfadfüllung erzeugt.
- Die Brush-Cache-Strategie um alle füllrelevanten Eigenschaften, die Formgrenzen und die Größe des Steuerelements erweitern; nicht mehr benötigte GDI+-Ressourcen zuverlässig freigeben.
- Die Füllung ausschließlich auf gefüllte Shape-Modi anwenden und für ungefüllte Formen sowie Linien das bisherige Verhalten beibehalten.
- Das Verhalten bei transparenten Farben, identischen Gradientfarben, ungültigen Winkeln sowie sehr kleinen oder nicht rechteckigen Geometrien festlegen und testen.
- Designer-Standardwerte, `ShouldSerialize`- und `Reset`-Methoden sowie gebündelte Neuzeichnungen über `BeginUpdate()` und `EndUpdate()` ergänzen.
- Unit-Tests für jeden Füllmodus, Farbtransparenz, Größenänderung, Cache-Invalidierung, Ressourcenfreigabe und das Zusammenspiel mit Rahmen und Linienarten ergänzen.
- `ShapeControl.md` und die XML-Kommentare um die Füllstrategie, Koordinaten, Parametergrenzen und Beispiele für lineare und radiale Verläufe erweitern.
- Gefüllte Formen können ohne zusätzliche Controls oder manuelle GDI+-Zeichenlogik moderne visuelle Hervorhebungen darstellen. Die Brush-Factory kapselt die Ressourcenverwaltung und ermöglicht eine spätere Erweiterung um weitere Füllstrategien. Transparente und identische Farben bleiben gültig; sehr kleine Flächen werden mit einem minimalen GDI+-Verlaufsbereich behandelt.

Linearer Verlauf von Rot nach Blau:

```vb
Using shape As New Shape()
    shape.ShapeModus = ShapeModes.FilledRectangle
    shape.FillMode = FillModes.LinearGradient
    shape.FillColor = Color.Red
    shape.GradientColor = Color.Blue
    shape.GradientAngle = 0.0F
End Using
```

Radialer Verlauf mit gelbem Mittelpunkt und transparentem Rand:

```vb
Using shape As New Shape()
    shape.ShapeModus = ShapeModes.FilledEllipse
    shape.FillMode = FillModes.RadialGradient
    shape.FillColor = Color.Yellow
    shape.GradientColor = Color.Transparent
    shape.GradientCenter = New PointF(0.5F, 0.5F)
    shape.GradientRadius = 0.5F
End Using
```

Die Eigenschaften können innerhalb eines `BeginUpdate()`-/`EndUpdate()`-Blocks gemeinsam gesetzt werden, sodass nur eine Neuzeichnung angefordert wird.

---

## 9. geplante Erweiterungen

### Interaktionsereignisse

**Status:** &#x1F4A1; offen.

**Vorschlag:** HitTest-basiertes `ShapeClicked`.

**Umsetzung:** Punkt-in-Form-Prüfung und Eventauslösung.

### Transformationsoptionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Rotation und Skalierung.

**Umsetzung:** Matrix-Transformation vor dem Zeichnen.
