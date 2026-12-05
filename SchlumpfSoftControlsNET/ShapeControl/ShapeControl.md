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

## 7. geplante Optimierungen

### 7.1. Zielbild

Leichtgewichtiges Vektor-Control mit sauberer Zeichenqualität.

---

### 7.2. Zeichenpfade cachen

**Status:** &#x2705; Umgesetzt:

Die Koordinaten für Rechtecke, Ellipsen und Linien werden abhängig von Größe und Linienbreite zwischengespeichert. Die Berechnung erfolgt bei Bedarf vor dem nächsten Zeichnen; die bisherigen Zeichenoperationen bleiben erhalten.

**Nutzen:** Weniger CPU-Last bei häufigen Repaints.

---

### 7.3. GDI-Objekte wiederverwenden

**Status:** &#x2705; Umgesetzt:

Zeichenstift und Füllpinsel werden bei unveränderten Parametern wiederverwendet und bei Bedarf ersetzt. Ersetzte und verbleibende Zeichenmittel werden freigegeben.

**Nutzen:** Bessere Stabilität über lange Laufzeit.

---

### 7.4. Pixelgenauigkeit verbessern

**Status:** &#x2705; Umgesetzt:

Im normalen WinForms-Zeichenkontext werden Linienbreiten auf ganze Pixel gerundet und Konturen abhängig vom Formtyp geglättet. Die Grenzen bei zusätzlichen Grafiktransformationen sind in Abschnitt 6 beschrieben.

**Nutzen:** Schärfere Linien ohne „verwaschene“ Kanten.

---

### 7.5. Property-Setter optimieren

**Status:** &#x2705; Umgesetzt:

Die Shape-Setter invalidieren nur bei Wertänderung; verschachtelte `BeginUpdate`-/`EndUpdate`-Blöcke fassen ihre Neuzeichnungen zusammen. Der transparente Elternbereich wird berücksichtigt, ohne das Fensterhandle neu zu erstellen.

**Nutzen:** Reduziert redundante Repaints.

---

### 7.6. Designer-Verhalten härten

**Status:** &#x2705; Umgesetzt:

Die Designer-Standardwerte sind typgerecht angegeben; für die Farben bestimmen `ShouldSerialize` und `Reset` die Speicherung und Rücksetzung. Die Behandlung aller fünf Eigenschaften wird über `PropertyDescriptor` geprüft.

**Nutzen:** Sauberere Designer-Serialisierung.

---

### 7.7. Empfohlene Reihenfolge

Alle aufgeführten Optimierungen sind umgesetzt.

---

## 8. geplante Erweiterungen

### 8.1. Zusätzliche Formen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Polygon, abgerundetes Rechteck, Pfeil, Stern.

**Umsetzung:** `ShapeModes` erweitern und Geometrie-Builder ergänzen.

---

### 8.2. Linienarten

**Status:** &#x1F4A1; offen.

**Vorschlag:** Gestrichelt, punktiert, benutzerdefinierte Dash-Patterns.

**Umsetzung:** Neue Properties für `DashStyle`/`DashPattern`.

---

### 8.3. Gradientenfüllung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Linear/Radial statt nur Vollton.

**Umsetzung:** Fill-Strategie mit Brush-Factory.

---

### 8.4. Interaktionsereignisse

**Status:** &#x1F4A1; offen.

**Vorschlag:** HitTest-basiertes `ShapeClicked`.

**Umsetzung:** Punkt-in-Form-Prüfung und Eventauslösung.

---

### 8.5. Transformationsoptionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Rotation und Skalierung.

**Umsetzung:** Matrix-Transformation vor dem Zeichnen.

---

### 8.6. Reihenfolge zur Durchführung

1. Zusätzliche Formen
2. Linienarten
3. Gradientenfüllung
4. Interaktionsereignisse
5. Transformationsoptionen
