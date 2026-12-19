# TransparentLabelControl

Ein .NET-Windows-Forms-Steuerelement (`TransparentLabel`) zum Anzeigen von Text mit durchscheinendem Hintergrund über anderen Steuerelementen oder Grafiken.

Es eignet sich besonders für Oberflächen, bei denen der Hintergrund durchscheinen soll, z. B. bei überlagerten Texten auf Bildern oder farbigen Flächen.

## 1. Konstruktoren

- `New()`: Initialisiert eine neue Instanz der Klasse `TransparentLabel`.

---

## 2. Ereignisse

- Keine eigenen Ereignisse definiert.

---

## 3. Eigenschaften

- `BackColor` (Override): Ausgeblendet; `Color.Transparent` und `Color.Empty` werden akzeptiert und als transparent gesetzt. Andere Werte lösen `ArgumentException` aus.

- `BackgroundImage` (Override): Ausgeblendet, da für dieses Control nicht relevant.

- `BackgroundImageLayout` (Override): Ausgeblendet, da für dieses Control nicht relevant.

- `TextAlign`: Horizontale und vertikale Ausrichtung des Texts; Standard ist `ContentAlignment.TopLeft`. Ungültige Werte lösen `InvalidEnumArgumentException` aus.

- `AutoEllipsis`: Kürzt bei begrenzter Größe überlaufenden Text mit einem Auslassungszeichen und zeigt beim Überfahren den vollständigen Text als Tooltip; Standard ist `False`. Bei `AutoSize` wird nicht gekürzt.

- `AutoFitMode`: Optionaler Modus `None`, `AutoSize`, `Wrap`, `Ellipsis` oder `ScaleToBounds`; `None` erhält das bisherige Zusammenspiel von `AutoSize` und `AutoEllipsis`.

- `Rotation`: Gemeinsamer Drehwinkel von Bild und Text (`None`, `QuarterTurn`, `HalfTurn` oder `ThreeQuarterTurn`); Standard ist `None`.

- `ShadowColor` und `ShadowOffset`: Optionaler Schattenpass; eine transparente Farbe deaktiviert ihn.

- `OutlineColor` und `OutlineWidth`: Optionaler Outlinepass; `OutlineWidth = 0` deaktiviert ihn und Werte über 8 Pixel werden abgelehnt.

- `AdaptiveColorMode`: `None` verwendet `ForeColor`; `BackgroundContrast` wählt anhand der nicht rekursiv ermittelten Parent-Hintergrundfarbe Schwarz oder Weiß und fällt bei fehlender Probe zurück.

- `Image`: Optionales Bild, das unskaliert hinter dem Text innerhalb von `Padding` gezeichnet wird. Das Bild bleibt Eigentum des Aufrufers und muss von diesem freigegeben werden.

- `ImageAlign`: Ausrichtung des Bilds im Inhaltsbereich; Standard ist `ContentAlignment.MiddleCenter`. Bei `RightToLeft.Yes` wird die horizontale Ausrichtung gespiegelt. Ungültige Werte lösen `InvalidEnumArgumentException` aus.

- `UseMnemonic`: Verarbeitet `&` als Tastaturkürzelmarkierung und `&&` als sichtbares Und-Zeichen; Standard ist `True`.

- `Segments` (ReadOnly): Geordnete, im Designer als Inhalt serialisierbare Sammlung von Textsegmenten. Der Eigenschaftseditor öffnet einen textorientierten Editor mit formatierter Texteingabe und einer Live-Vorschau. Unterstützt werden derzeit Text, Fett, Kursiv, Unterstrichen und Vordergrundfarbe. Änderungen an Sammlung oder Segmenten synchronisieren `Text` mit den verketteten Segmenttexten.

- Design-Time-Bearbeitung: Der textorientierte Editor ist zusätzlich über das Smart-Tag und über den Designer-Kontextmenübefehl `Text und Formatierung bearbeiten ...` erreichbar. Diese Zugänge umgehen die direkte Bearbeitung der Collection-Eigenschaft und verwenden dieselbe Live-Vorschau.

- `Text` (Override): Enthält bei vorhandenen Segmenten deren verketteten Klartext. Jede explizite Zuweisung, auch desselben Texts, entfernt die Segmente. Änderungen am synchronisierten Text lösen das geerbte `TextChanged`-Ereignis aus.

- `Font`, `ForeColor`, `Enabled`, `Padding` und `RightToLeft` (geerbt): Beeinflussen Schrift, Standardtextfarbe, deaktivierte Darstellung, Inhaltsbereich und Leserichtung des DirectWrite-Layouts.

- `AutoSize` (geerbt): Passt die Controlgröße an die bevorzugte Größe an. Alternativ übernimmt `AutoFitMode.AutoSize` diese Funktion opt-in, ohne die geerbte Eigenschaft zu setzen.

- `CreateParams` (Protected Override, ReadOnly): Liefert angepasste Erstellungsparameter und aktiviert `WS_EX_TRANSPARENT`, damit der Hintergrund durchscheinen kann.

---

## 4. Funktionen

- `GetPreferredSize(proposedSize As Size) As Size`: Misst Text und Segmente mit DirectWrite und berücksichtigt die Bildgröße sowie `Padding`. Eine Dimension von `0` bedeutet keine Begrenzung.

---

## 5. Hilfstypen/Strukturen

- `TransparentLabelSegment`: Ein Textlauf mit `Text`, optionalem `Style` (`FontStyle?`) und optionaler `ForeColor`. `Nothing` als Text wird zu einer leeren Zeichenfolge; `Nothing` für `Style` und `Color.Empty` für `ForeColor` bedeuten, dass die Werte des Controls verwendet werden sollen. `New()` erstellt ein leeres Segment ohne eigene Formatierung.
- `TransparentLabelSegmentCollection`: Geordnete Sammlung von Segmenten. `Nothing` als Element wird mit `ArgumentNullException` abgelehnt; Änderungen an enthaltenen Segmenten werden an das zugehörige Control weitergemeldet.
- `TransparentLabelSegmentEditor`: Modal geöffneter Designer-Editor für die formatierte Bearbeitung der `Segments`-Sammlung. Der Dialog übernimmt Änderungen erst nach `OK`; `Abbrechen` verwirft sie.

- `AutoFitMode`: Enum mit `None`, `AutoSize`, `Wrap`, `Ellipsis` und `ScaleToBounds`. Der Standardwert `None` verändert das bisherige Verhalten nicht.

- `TransparentLabelRotation`: Enum mit `None`, `QuarterTurn`, `HalfTurn` und `ThreeQuarterTurn` für 0, 90, 180 und 270 Grad.

- `AdaptiveColorMode`: Enum mit `None` und `BackgroundContrast`. Der Kontrastmodus verwendet den einfachen Parent-Hintergrund als Farbquelle.

Beispiel für ein Segment:

```vb
Dim segment As New TransparentLabelSegment With {
    .Text = "Wichtig",
    .Style = FontStyle.Bold,
    .ForeColor = Color.DarkRed
}
Dim label As New TransparentLabel()
label.Segments.Add(segment)
' label.Text enthält nun "Wichtig".
```

Mehrere Segmente können unterschiedliche Formatierungen kombinieren:

```vb
Dim label As New TransparentLabel()
label.Segments.Add(New TransparentLabelSegment With {.Text = "Status: ", .Style = FontStyle.Bold})
label.Segments.Add(New TransparentLabelSegment With {.Text = "bereit", .ForeColor = Color.DarkGreen})
```

Beispiel für ein unskaliertes Bild mit Ausrichtung und Innenabstand:

```vb
Dim label As New TransparentLabel With {
    .Image = Image.FromFile("status.png"),
    .ImageAlign = ContentAlignment.MiddleLeft,
    .Padding = New Padding(4),
    .Text = "Bereit"
}
```

Beispiel für AutoSize und Ellipsis mit Tooltip:

```vb
Dim label As New TransparentLabel With {
    .AutoFitMode = AutoFitMode.Ellipsis,
    .AutoEllipsis = True,
    .Size = New Size(120, 24),
    .Text = "Eine längere Beschriftung"
}
```

Bei gekürztem Text zeigt das Control beim Überfahren den vollständigen Klartext als Tooltip an. Bei `AutoSize` beziehungsweise `AutoFitMode.AutoSize` wird nicht gekürzt.

Beispiel für die optionalen Darstellungsmodi:

```vb
Dim label As New TransparentLabel With {
    .AutoFitMode = AutoFitMode.Wrap,
    .Rotation = TransparentLabelRotation.QuarterTurn,
    .ShadowColor = Color.FromArgb(128, Color.Black),
    .ShadowOffset = New Point(2, 2),
    .AdaptiveColorMode = AdaptiveColorMode.BackgroundContrast
}
```

---

## 6. Hinweise

- Die Darstellung nutzt `WS_EX_TRANSPARENT` und ist für überlagerte Texte auf bereits gezeichnetem Hintergrund vorgesehen. Die tatsächliche Darstellung hängt von Zeichenreihenfolge und übergeordnetem Steuerelement ab.

- `TransparentLabel` verwaltet keine eigenen Parent-Ereignisabonnements; die Behandlung von Parent-Wechseln und transparentem Hintergrund erfolgt durch die WinForms-Basisklasse.

- `TransparentLabel` leitet sich von `Control` statt `Label` ab. Die frühere Zuweisung an Variablen vom Typ `Label` sowie nicht nachgebildete `Label`-Eigenschaften wie `FlatStyle` sind nicht mehr verfügbar. Textmessung und -darstellung verwenden DirectWrite und Direct2D und können optisch vom früheren WinForms-Label abweichen.

- Mehrere Änderungen können durch `SuspendLayout()` und ein im `Finally`-Block aufgerufenes `ResumeLayout(True)` am Parent hinsichtlich des Parent-Layouts gebündelt werden. Eigenschaftsereignisse und Größenänderungen des Labels bleiben dabei unmittelbar wirksam.

- `ScaleToBounds` verwendet eine DirectWrite-basierte binäre Suche zwischen 6 und der ursprünglichen Schriftgröße. Die adaptive Farbprobe verwendet `Parent.BackColor`, nicht die bereits gerenderte Oberfläche; komplexe oder dynamische Parent-Hintergründe fallen deshalb auf `ForeColor` zurück.

---

## 7. bereits umgesetzte Optimierungen

### 7.1. Gemeinsame DirectWrite-Messung

- **Status** &#x2705; Umgesetzt:

- **Umsetzung**
  - Text und Segmente werden gemeinsam mit DirectWrite gemessen.
  - `GetPreferredSize` berücksichtigt `Padding`, Bildgröße und DPI.
  - Vorhandene AutoSize-, Umbruch- und Ellipsis-Regeln verwenden dieselbe Layoutgrundlage wie die Darstellung.

- **Nutzen**
  - Messung und sichtbare Darstellung bleiben konsistent.

### 7.2. Parent-Layoutbündelung

- **Status** &#x2705; Umgesetzt:

- **Umsetzung**
  - Parent-Layoutänderungen können mit `SuspendLayout()` und `ResumeLayout(True)` gebündelt werden.
  - Das Control verwaltet keine zusätzlichen Parent-Ereignisabonnements.

- **Nutzen**
  - Layoutkosten werden reduziert, ohne Eigenschaftsänderungen oder Größenänderungen des Controls zu verzögern.

---

## 8. bereits umgesetzte Erweiterungen

### 8.1. Rich-Text-Light

- **Status** &#x2705; Umgesetzt:

- **Umsetzung**
  - `TransparentLabelSegment` unterstützt optionalen Schriftschnitt und optionale Vordergrundfarbe.
  - Die Segmentsammlung synchronisiert die verketteten Segmenttexte mit `Text`.
  - Segmentgrenzen, Mnemonics, deaktivierte Darstellung und Designer-Serialisierung werden im gemeinsamen Layout berücksichtigt.

- **Nutzen**
  - Einzelne Textbereiche können ohne einen separaten Rich-Text-Renderer hervorgehoben werden.

### 8.2. AutoFit-Modi

- **Status** &#x2705; Umgesetzt:

- **Umsetzung**
  - `AutoFitMode` stellt `None`, `AutoSize`, `Wrap`, `Ellipsis` und `ScaleToBounds` bereit.
  - `None` erhält das bisherige Zusammenspiel von `AutoSize` und `AutoEllipsis`.
  - `ScaleToBounds` ermittelt die größte passende Schriftgröße per DirectWrite-basierter binärer Suche zwischen 6 und der ursprünglichen Schriftgröße.

- **Nutzen**
  - Text kann abhängig vom Anwendungsfall automatisch umgebrochen, gekürzt, skaliert oder auf seine bevorzugte Größe angepasst werden.

### 8.3. Drehung und Transformation

- **Status** &#x2705; Umgesetzt:

- **Umsetzung**
  - `TransparentLabelRotation` unterstützt `None`, `QuarterTurn`, `HalfTurn` und `ThreeQuarterTurn`.
  - Bild und Text werden gemeinsam um die Controlmitte gedreht.
  - Die bevorzugte Größe berücksichtigt bei 90 und 270 Grad vertauschte Dimensionen.
  - Der Graphics-Zustand wird nach dem Zeichnen wiederhergestellt.

- **Nutzen**
  - Beschriftungen können für vertikale oder gedrehte Oberflächen verwendet werden, ohne Bild und Text getrennt verwalten zu müssen.

### 8.4. Textschatten und Outline

- **Status** &#x2705; Umgesetzt:

- **Umsetzung**
  - `ShadowColor` und `ShadowOffset` aktivieren einen optionalen Schattenpass.
  - `OutlineColor` und `OutlineWidth` aktivieren einen optionalen Outlinepass.
  - Transparente Farben beziehungsweise `OutlineWidth = 0` deaktivieren die Effekte.
  - `OutlineWidth` ist auf 8 Pixel begrenzt.

- **Nutzen**
  - Die Lesbarkeit kann auf kontrastreichen oder unruhigen Hintergründen verbessert werden.

### 8.5. Adaptive Vordergrundfarbe

- **Status** &#x2705; Umgesetzt:

- **Umsetzung**
  - `AdaptiveColorMode.BackgroundContrast` prüft nicht rekursiv `Parent.BackColor`.
  - Für helle Hintergründe wird Schwarz, für dunkle Hintergründe Weiß verwendet.
  - Bei fehlendem oder transparentem Parent sowie im deaktivierten Zustand greift der definierte Fallback auf `ForeColor` beziehungsweise `GrayText`.

- **Nutzen**
  - Die Textfarbe kann sich automatisch an einfache helle oder dunkle Parent-Hintergründe anpassen, ohne rekursive Paint-Aufrufe zu erzeugen.

Anwendungsbeispiel für die umgesetzten Erweiterungen:

```vb
Dim label As New TransparentLabel With {
    .AutoFitMode = AutoFitMode.Wrap,
    .Rotation = TransparentLabelRotation.QuarterTurn,
    .ShadowColor = Color.FromArgb(128, Color.Black),
    .ShadowOffset = New Point(2, 2),
    .OutlineColor = Color.White,
    .OutlineWidth = 1.0F,
    .AdaptiveColorMode = AdaptiveColorMode.BackgroundContrast
}
```
