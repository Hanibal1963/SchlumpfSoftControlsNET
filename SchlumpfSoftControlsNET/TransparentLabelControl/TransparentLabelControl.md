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

- `FlatStyle` (Shadows): Ausgeblendet, da für dieses Control nicht relevant.

- `CreateParams` (Protected Override, ReadOnly): Liefert angepasste Erstellungsparameter und aktiviert `WS_EX_TRANSPARENT`, damit der Hintergrund durchscheinen kann.

---

## 4. Funktionen

- Keine zusätzlichen öffentlichen Funktionen dokumentiert.

---

## 5. Hilfstypen/Strukturen

- Keine zusätzlichen öffentlichen Hilfstypen oder Strukturen dokumentiert.

---

## 6. Hinweise

- Die Darstellung nutzt `WS_EX_TRANSPARENT` und ist für überlagerte Texte auf bereits gezeichnetem Hintergrund vorgesehen. Die tatsächliche Darstellung hängt von Zeichenreihenfolge und übergeordnetem Steuerelement ab.

- `TransparentLabel` verwaltet keine eigenen Parent-Ereignisabonnements; die Behandlung von Parent-Wechseln und transparentem Hintergrund erfolgt durch die WinForms-Basisklasse.

- Mehrere Änderungen können durch `SuspendLayout()` und ein im `Finally`-Block aufgerufenes `ResumeLayout(True)` am Parent hinsichtlich des Parent-Layouts gebündelt werden. Eigenschaftsereignisse und Größenänderungen des Labels bleiben dabei unmittelbar wirksam.

---

## 7. bereits umgesetzte Optimierungen

Die vorhandene WinForms-Größenberechnung und Bündelung des Parent-Layouts reduzieren Layoutkosten; eine weitergehende Bündelung der Eigenschaftszuweisungen erfolgt nicht. Die WinForms-Basisklasse verwaltet Parent-Ereignisse ohne eigene Abonnements. Layout, Endgröße und wiederholte Parent-Wechsel sind unter .NET 8 bis 11 getestet; .NET Framework wurde für das Layout nicht geprüft.

---

## 8. bereits umgesetzte Erweiterungen
