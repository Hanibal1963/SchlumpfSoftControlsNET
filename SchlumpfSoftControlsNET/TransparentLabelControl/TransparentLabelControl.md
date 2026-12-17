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

- `Image`: Optionales Bild, das unskaliert hinter dem Text innerhalb von `Padding` gezeichnet wird. Das Bild bleibt Eigentum des Aufrufers und muss von diesem freigegeben werden.

- `ImageAlign`: Ausrichtung des Bilds im Inhaltsbereich; Standard ist `ContentAlignment.MiddleCenter`. Bei `RightToLeft.Yes` wird die horizontale Ausrichtung gespiegelt. Ungültige Werte lösen `InvalidEnumArgumentException` aus.

- `UseMnemonic`: Verarbeitet `&` als Tastaturkürzelmarkierung und `&&` als sichtbares Und-Zeichen; Standard ist `True`.

- `Segments` (ReadOnly): Geordnete, im Designer als Inhalt serialisierbare Sammlung von Textsegmenten. Änderungen an Sammlung oder Segmenten synchronisieren `Text` mit den verketteten Segmenttexten.

- `Text` (Override): Enthält bei vorhandenen Segmenten deren verketteten Klartext. Jede explizite Zuweisung, auch desselben Texts, entfernt die Segmente. Änderungen am synchronisierten Text lösen das geerbte `TextChanged`-Ereignis aus.

- `CreateParams` (Protected Override, ReadOnly): Liefert angepasste Erstellungsparameter und aktiviert `WS_EX_TRANSPARENT`, damit der Hintergrund durchscheinen kann.

---

## 4. Funktionen

- `GetPreferredSize(proposedSize As Size) As Size`: Misst Text und Segmente mit DirectWrite und berücksichtigt die Bildgröße sowie `Padding`. Eine Dimension von `0` bedeutet keine Begrenzung.

---

## 5. Hilfstypen/Strukturen

- `TransparentLabelSegment`: Ein Textlauf mit `Text`, optionalem `Style` (`FontStyle?`) und optionaler `ForeColor`. `Nothing` als Text wird zu einer leeren Zeichenfolge; `Nothing` für `Style` und `Color.Empty` für `ForeColor` bedeuten, dass die Werte des Controls verwendet werden sollen. `New()` erstellt ein leeres Segment ohne eigene Formatierung.
- `TransparentLabelSegmentCollection`: Geordnete Sammlung von Segmenten. `Nothing` als Element wird mit `ArgumentNullException` abgelehnt; Änderungen an enthaltenen Segmenten werden an das zugehörige Control weitergemeldet.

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

---

## 6. Hinweise

- Die Darstellung nutzt `WS_EX_TRANSPARENT` und ist für überlagerte Texte auf bereits gezeichnetem Hintergrund vorgesehen. Die tatsächliche Darstellung hängt von Zeichenreihenfolge und übergeordnetem Steuerelement ab.

- `TransparentLabel` verwaltet keine eigenen Parent-Ereignisabonnements; die Behandlung von Parent-Wechseln und transparentem Hintergrund erfolgt durch die WinForms-Basisklasse.

- `TransparentLabel` leitet sich von `Control` statt `Label` ab. Die frühere Zuweisung an Variablen vom Typ `Label` sowie nicht nachgebildete `Label`-Eigenschaften wie `FlatStyle` sind nicht mehr verfügbar. Textmessung und -darstellung verwenden DirectWrite und Direct2D und können optisch vom früheren WinForms-Label abweichen.

- Mehrere Änderungen können durch `SuspendLayout()` und ein im `Finally`-Block aufgerufenes `ResumeLayout(True)` am Parent hinsichtlich des Parent-Layouts gebündelt werden. Eigenschaftsereignisse und Größenänderungen des Labels bleiben dabei unmittelbar wirksam.

---

## 7. bereits umgesetzte Optimierungen

Die Bündelung des Parent-Layouts reduziert Layoutkosten; eine weitergehende Bündelung der Eigenschaftszuweisungen erfolgt nicht. Die WinForms-Basisklasse verwaltet Parent-Ereignisse ohne eigene Abonnements. Die Textmessung erfolgt über DirectWrite.

---

## 8. bereits umgesetzte Erweiterungen
