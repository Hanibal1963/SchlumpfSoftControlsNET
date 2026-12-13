# RTFTextStyle

`RTFTextStyle` beschreibt wiederverwendbare optionale Zeichen- und Absatzattribute für `ExtendedRTF.ApplyStyle`. Nicht gesetzte Attribute erhalten die bestehende Formatierung, auch bei gemischten Auswahlen.

## 1. Konstruktoren

- `New()`: Erstellt einen leeren, veränderbaren Stil. Die Eigenschaften werden erst beim Anwenden validiert.

## 2. Ereignisse

- Keine.

## 3. Eigenschaften

- `FontFamilyName As String`: Installierte Schriftfamilie; `Nothing` erhält die bestehende Familie.
- `FontSize As Single?`: Schriftgröße in Punkten; zulässig sind endliche Werte von 8 bis 1638 einschließlich.
- `Bold`, `Italic`, `Underline`, `Strikeout As Boolean?`: Setzen oder entfernen jeweils das entsprechende Flag; `Nothing` erhält es pro Zeichen.
- `ForeColor`, `BackColor As Color?`: Optionale deckende, nicht leere Farben.
- `Alignment As HorizontalAlignment?`: Optionale horizontale Absatzausrichtung.
- `LeftIndent As Int32?`: Optionaler linker Absatzeinzug in Pixeln; nicht negativ.

## 4. Funktionen

- `CreateHeading() As RTFTextStyle` (Shared): Neue Vorlage mit 16 pt und `Bold = True`.
- `CreateCode() As RTFTextStyle` (Shared): Neue Vorlage mit Schriftfamilie `Consolas`.
- `CreateNote() As RTFTextStyle` (Shared): Neue Vorlage mit `Italic = True`.

Jeder Aufruf erzeugt ein unabhängiges, veränderbares Objekt. Die Vorlagen enthalten nur die genannten Attribute und ändern keine weiteren Eigenschaften:

```vb
editor.ApplyStyle(RTFTextStyle.CreateHeading())
editor.ApplyStyle(RTFTextStyle.CreateCode())
editor.ApplyStyle(RTFTextStyle.CreateNote())
```

## 5. Hilfstypen/Strukturen

- Keine.

## 6. Hinweise

Die Schriftfamilie muss beim Anwenden installiert und von GDI+ unterstützt sein; eine fehlende Familie wird nicht still ersetzt. Farben besitzen keine Transparenz. Das Stilobjekt besitzt keine `Font`- oder anderen GDI-Ressourcen. `ExtendedRTF` verwendet Windows Forms und `System.Drawing` auf dem UI-Thread.

```vb
Dim style As New RTFTextStyle With {
  .FontFamilyName = "Consolas",
  .FontSize = 12.0F,
  .Bold = True,
  .ForeColor = Color.DarkBlue,
  .Alignment = HorizontalAlignment.Left,
  .LeftIndent = 12
}
editor.ApplyStyle(style)
```

## 7. geplante Optimierungen

- Keine.

## 8. geplante Erweiterungen

- Keine.
