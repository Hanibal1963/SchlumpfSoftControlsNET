# ShapeControl

Steuerelement zum Darstellen einer Linie, eines Rechtecks oder einer Ellipse.

`ShapeControl` ist ein leichtgewichtiges WinForms-Control zur Darstellung einfacher Vektorformen mit Zeichenoperationen aus `System.Drawing`. Es eignet sich für UI-Trennlinien, einfache Markierungen, Status-Indikatoren oder visuelle Gruppierungen.

## 1. Konstruktoren

- `New()`: Initialisiert eine neue Instanz von `Shape` und richtet Standardwerte sowie Zeichenstile ein.

---

## 2. Ereignisse

- Keine steuerelement-spezifischen Ereignisse dokumentiert.

---

## 3. Eigenschaften

- `ShapeModus`: Legt die anzuzeigende Form fest oder gibt diese zurück.

- `LineWidth`: Legt die Breite der Linie oder Rahmenlinie fest oder gibt diese zurück. Werte kleiner als 1 werden auf 1 gesetzt; der Standardwert ist 2. Endliche Bruchteile werden für die Darstellung auf ganze Pixel gerundet (Mittelpunkte aufwärts); der gespeicherte Wert bleibt unverändert.

- `LineColor`: Legt die Farbe der Linie oder Rahmenlinie fest oder gibt diese zurück.
- `FillColor`: Legt die Füllfarbe für die Form fest oder gibt diese zurück.
- `DiagonalLineModus`: Legt fest, in welcher Richtung eine diagonale Linie gezeichnet wird.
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

- `ShapeModes`: Horizontale, vertikale und diagonale Linie sowie Rechteck und Ellipse, letztere auch gefüllt.
- `DiagonalLineModes`: Diagonale von links oben nach rechts unten oder von links unten nach rechts oben.

---

## 6. Hinweise

- Das Steuerelement zeichnet ausschließlich einfache Formen (Linie, Rechteck, Ellipse) und ist für leichte UI-Dekorationen ausgelegt.
- Die Koordinaten für Linien, Rahmen und Füllungen werden pro Control zwischengespeichert und beim nächsten Zeichnen nach einer Änderung von Größe oder Linienbreite neu berechnet. Formtyp, Diagonalrichtung und Farben wählen die bereits vorbereitete Geometrie beziehungsweise Zeichenmittel aus; es werden keine `GraphicsPath`-Objekte angelegt.
- Zeichenstift und Füllpinsel werden pro Control wiederverwendet. Bei abweichender Linienfarbe oder Linienbreite beziehungsweise Füllfarbe wird das jeweilige Objekt beim nächsten Zeichnen ersetzt und freigegeben. `Dispose` gibt verbleibende Zeichenmittel frei; das Control muss wie andere WinForms-Steuerelemente nach der Verwendung entsorgt werden.
- Änderungen an `ShapeModus`, `LineWidth`, `LineColor`, `FillColor` und `DiagonalLineModus` lösen nur bei tatsächlicher Änderung eine Neuzeichnung aus. Bei vorhandenem Handle wird für den transparenten Hintergrund der betreffende Elternbereich samt untergeordneten Controls invalidiert. Andere geerbte Eigenschaften, Größenänderungen und externe Neuzeichnungsanforderungen werden durch `BeginUpdate()` nicht unterdrückt.
- **Verhaltensänderung:** Die fünf Shape-Setter erstellen bei Änderungen das Fensterhandle nicht mehr neu. Anwendungen dürfen sich daher nicht mehr auf dadurch ausgelöste Handle-Zerstörungs- und Erstellungsereignisse verlassen.
- **Verhaltensänderung:** Linienbreiten werden für den normalen WinForms-Zeichenkontext auf ganze Pixel gerundet. Horizontale und vertikale Linien sowie Rechtecke werden ohne Kantenglättung gezeichnet; Diagonalen und Ellipsen werden geglättet. Der Grafikzustand wird nach dem Zeichnen wiederhergestellt. Bei zusätzlichen Grafiktransformationen durch Aufrufer ist eine Ausrichtung auf physische Gerätepixel nicht garantiert.
- Die Designer-Standardwerte sind `HorizontalLine`, Linienbreite `2`, Linienfarbe `Black`, Füllfarbe `Transparent` und Diagonalrichtung `TopLeftToBottomRight`. Formtyp, Linienbreite und Diagonalrichtung verwenden `DefaultValue`; Linien- und Füllfarbe verwenden stattdessen jeweils `ShouldSerialize` und `Reset`. Dadurch werden keine widersprüchlichen Designer-Metadaten für dieselbe Eigenschaft kombiniert.

---

## 7. bereits umgesetzte Optimierungen

- Geometrie für Rechtecke, Ellipsen und Linien wird abhängig von Größe und Linienbreite zwischengespeichert.
- Zeichenstift und Füllpinsel werden wiederverwendet und bei Bedarf ersetzt oder freigegeben.
- Im normalen WinForms-Zeichenkontext werden Linienbreiten auf ganze Pixel gerundet und Konturen formabhängig geglättet; Grenzen bei Transformationen stehen in Abschnitt 6. Setter invalidieren nur bei Änderungen, und verschachtelte `BeginUpdate`-/`EndUpdate`-Blöcke bündeln Neuzeichnungen.
- Typgerechte Designer-Standardwerte sowie `ShouldSerialize` und `Reset` verbessern die Serialisierung.

---

## 8. bereits umgesetzte Erweiterungen

## 9. geplante Erweiterungen

### 9.1. Zusätzliche Formen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Polygon, abgerundetes Rechteck, Pfeil, Stern.

**Umsetzung:**

1. Die Anforderungen an die Geometrie, die Mindestgröße und das Verhalten bei kleinen Steuerelementabmessungen für Polygon, abgerundetes Rechteck, Pfeil und Stern festlegen.
2. `ShapeModes` um die neuen Formen erweitern und die XML-Dokumentation der Enum-Werte ergänzen.
3. Die formabhängige Geometrieberechnung aus `Shape.vb` in einen internen Geometrie-Builder überführen oder dort klar abgrenzen, damit die bestehende Cache-Strategie für Größe und Linienbreite erhalten bleibt.
4. Formparameter als minimal erforderliche Eigenschaften ergänzen, insbesondere Eckradius, Pfeilrichtung beziehungsweise Pfeilspitzenanteil sowie die Anzahl und Tiefe der Sternzacken.
5. Die Geometrien mit `GraphicsPath` erzeugen, Innen- und Außenbereiche für gefüllte beziehungsweise ungefüllte Formen konsistent behandeln und ungültige Parameter auf dokumentierte Grenzen begrenzen.
6. Designer-Standardwerte, `ShouldSerialize`- und `Reset`-Methoden sowie die Neuzeichnungslogik für alle neuen Eigenschaften ergänzen.
7. Unit-Tests für jeden neuen `ShapeModes`-Wert, Grenzwerte, Füllung, Rahmen, Größenänderungen und die Wiederverwendung beziehungsweise Invalidierung der Geometrie ergänzen.
8. `ShapeControl.md` und die XML-Kommentare um die neuen Formen, Eigenschaften, Parametergrenzen und Anwendungsbeispiele erweitern.

**Nutzen:** Das Steuerelement kann zusätzliche UI-Symbole und Markierungen ohne separate Zeichenlogik in Anwendungen darstellen. Die zentrale Geometrieberechnung hält Rendering, Designer-Unterstützung und Tests konsistent.

### 9.2. Linienarten

**Status:** &#x1F4A1; offen.

**Vorschlag:** Gestrichelt, punktiert, benutzerdefinierte Dash-Patterns.

**Umsetzung:**

1. Das öffentliche Modell für Linienarten festlegen: vordefinierte Werte über `DashStyle` und ein optionales benutzerdefiniertes `DashPattern` als unveränderliche beziehungsweise defensiv kopierte Wertfolge.
2. Eigenschaften für Linienart, Dash-Pattern und bei Bedarf Dash-Offset ergänzen und die Priorität zwischen vordefinierter Linienart und benutzerdefiniertem Pattern eindeutig dokumentieren.
3. Die Eigenschaften in den Zeichenstift-Cache einbeziehen, damit ein `Pen` bei jeder relevanten Änderung korrekt neu erzeugt und das bisherige Objekt freigegeben wird.
4. Die Linienart auf Linien, Rahmen und die Konturen aller unterstützten Formen anwenden; Füllungen dürfen davon nicht beeinflusst werden.
5. Validierung für leere, negative, unendliche oder zu kurze Pattern-Werte implementieren und für ungültige Eingaben ein einheitliches, dokumentiertes Verhalten festlegen.
6. Designer-Serialisierung mit `ShouldSerialize` und `Reset` ergänzen und sicherstellen, dass Arraywerte nicht unbeabsichtigt durch den Aufrufer verändert werden können.
7. Unit-Tests für alle vordefinierten Stile, benutzerdefinierte Patterns, Setter-Invalidierung, Cache-Erneuerung, Reset-Verhalten und die Anwendung auf unterschiedliche Shape-Modi ergänzen.
8. `ShapeControl.md` und die XML-Kommentare um Beispiele, Einschränkungen bei sehr kurzen Linien sowie das Verhalten von `DashPattern` und `DashStyle` erweitern.

**Nutzen:** Anwendungen können Konturen und Linien visuell differenzieren, ohne auf eigene Zeichenroutinen ausweichen zu müssen. Der bestehende Zeichenstift-Cache bleibt auch bei häufigen Neuzeichnungen effizient.

### 9.3. Gradientenfüllung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Linear/Radial statt nur Vollton.

**Umsetzung:**

1. Das öffentliche Füllmodell definieren: Vollton, linearer Gradient und radialer Gradient mit gemeinsamem Füllmodus sowie dokumentierten Standardwerten.
2. Eigenschaften für Füllmodus, zweite beziehungsweise weitere Gradientfarben, linearen Winkel, Mittelpunkt und Radius des radialen Gradienten vorsehen; Wertebereiche und Koordinatensystem festlegen.
3. Eine interne Brush-Factory einführen, die abhängig von Füllmodus und Formgrenzen einen `SolidBrush`, `LinearGradientBrush` oder eine geeignete Pfadfüllung erzeugt.
4. Die Brush-Cache-Strategie um alle füllrelevanten Eigenschaften, die Formgrenzen und die Größe des Steuerelements erweitern; nicht mehr benötigte GDI+-Ressourcen zuverlässig freigeben.
5. Die Füllung ausschließlich auf gefüllte Shape-Modi anwenden und für ungefüllte Formen sowie Linien das bisherige Verhalten beibehalten.
6. Das Verhalten bei transparenten Farben, identischen Gradientfarben, ungültigen Winkeln sowie sehr kleinen oder nicht rechteckigen Geometrien festlegen und testen.
7. Designer-Standardwerte, `ShouldSerialize`- und `Reset`-Methoden sowie gebündelte Neuzeichnungen über `BeginUpdate()` und `EndUpdate()` ergänzen.
8. Unit-Tests für jeden Füllmodus, Farbtransparenz, Größenänderung, Cache-Invalidierung, Ressourcenfreigabe und das Zusammenspiel mit Rahmen und Linienarten ergänzen.
9. `ShapeControl.md` und die XML-Kommentare um die Füllstrategie, Koordinaten, Parametergrenzen und ein Beispiel für lineare und radiale Verläufe erweitern.

**Nutzen:** Gefüllte Formen können ohne zusätzliche Controls oder manuelle GDI+-Zeichenlogik moderne visuelle Hervorhebungen darstellen. Die Brush-Factory kapselt die Ressourcenverwaltung und ermöglicht eine spätere Erweiterung um weitere Füllstrategien.

### 9.4. Interaktionsereignisse

**Status:** &#x1F4A1; offen.

**Vorschlag:** HitTest-basiertes `ShapeClicked`.

**Umsetzung:** Punkt-in-Form-Prüfung und Eventauslösung.

### 9.5. Transformationsoptionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Rotation und Skalierung.

**Umsetzung:** Matrix-Transformation vor dem Zeichnen.
