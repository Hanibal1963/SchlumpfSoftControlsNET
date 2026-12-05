# SevenSegmentControl

Diese Bibliothek enthält zwei Controls:

- **SingleDigit**: Ein Control, das ein einzelnes unterstütztes Zeichen anzeigt.
- **MultiDigit**: Ein Control, das mehrere Zeichen und Dezimalpunkte anzeigen kann.

## 1. Konstruktoren

- `SingleDigit.New()`: Initialisiert eine neue Instanz der `SingleDigit`-Klasse.
- `MultiDigit.New()`: Initialisiert eine neue Instanz von `MultiDigit`.

---

## 2. Ereignisse

- `SingleDigit`: Keine eigenen öffentlichen Ereignisse.
- `MultiDigit`: Keine eigenen öffentlichen Ereignisse.

---

## 3. Eigenschaften

- `SingleDigit.InactiveColor`: Legt die manuelle Farbe inaktiver Segmente fest oder gibt diese zurück. Standard ist `DarkGreen`; bei aktiviertem `AutoInactiveColor` bleibt der Wert gespeichert, wird aber nicht zum Zeichnen verwendet.
- `SingleDigit.AutoInactiveColor As Boolean`: Leitet die Zeichenfarbe inaktiver Segmente bei `True` aus Vorder- und Hintergrundfarbe ab. Standard ist `False`; beim Abschalten wird wieder `InactiveColor` verwendet.
- `SingleDigit.SegmentWidth`: Legt die Breite der LED-Segmente fest oder gibt diese zurück.
- `SingleDigit.ItalicFactor`: Scherkoeffizient für die Kursivschrift der Anzeige.
- `SingleDigit.QualityMode As SegmentQualityMode`: Steuert Kantenglättung und Pixelversatz. Standard ist `Performance`; `HighQuality` verwendet die bisherige Darstellung. Ein nicht unterstützter Wert verursacht `InvalidEnumArgumentException` und lässt den bisherigen Modus unverändert.
- `SingleDigit.DigitValue As String`: Speichert die Eingabe unverändert und bestimmt daraus das Segmentmuster. Eine gemäß der aktuellen Kultur als `Int32` lesbare ganze Zahl wird auf 0 bis 9 begrenzt; sonst entscheidet ausschließlich das erste Zeichen. `Nothing`, eine leere Eingabe oder ein nicht unterstütztes erstes Zeichen ergeben das Muster 0 (alle Segmente inaktiv). Ein Zahlenüberlauf wird wie eine nicht numerische Eingabe anhand des ersten Zeichens behandelt. Diese Fälle lösen keine Ausnahme aus.
- `SingleDigit.CustomBitPattern As Int32`: Speichert jeden `Int32`-Wert unverändert. Nur die Bits 0 bis 6 beeinflussen die sieben Segmente; höhere Bits, auch bei negativen Werten, werden beim Zeichnen ignoriert. Ungültige Werte oder ein Fallback-Zeichen gibt es bei dieser Eigenschaft nicht. Eine spätere Zuweisung an `DigitValue` ersetzt das Muster.
- `SingleDigit.ShowDecimalPoint`: Gibt an, ob die Dezimalpunkt-LED angezeigt wird.
- `SingleDigit.DecimalPointActive`: Gibt an, ob die Dezimalpunkt-LED aktiv ist.
- `SingleDigit.ShowColon`: Gibt an, ob die Doppelpunkt-LEDs angezeigt werden.
- `SingleDigit.ColonActive`: Gibt an, ob die Doppelpunkt-LEDs aktiv sind.
- `SingleDigit.BackColor`: Legt die Hintergrundfarbe des Controls fest oder gibt diese zurück; Standard ist `Black`.
- `SingleDigit.ForeColor`: Legt die Vordergrundfarbe der Segmente des Controls fest oder gibt diese zurück; Standard ist `Lime`.
- `MultiDigit.InactiveColor`: Legt die manuelle Farbe inaktiver Segmente fest oder gibt diese zurück; Standard ist `DarkGreen`. Bei aktiviertem `AutoInactiveColor` bleibt sie gespeichert.
- `MultiDigit.AutoInactiveColor As Boolean`: Aktiviert die Farbableitung für alle vorhandenen und neu erzeugten Einzelanzeigen; Standard ist `False`.
- `MultiDigit.SegmentWidth`: Legt die Breite der LED-Segmente fest oder gibt diese zurück.
- `MultiDigit.ItalicFactor`: Scherkoeffizient für die Kursivschrift der Anzeige.
- `MultiDigit.QualityMode As SegmentQualityMode`: Legt den Qualitätsmodus aller vorhandenen und künftig erzeugten Einzelanzeigen fest. Standard ist `Performance`; ungültige Werte verursachen `InvalidEnumArgumentException` und ändern weder Modus noch Einzelanzeigen.
- `MultiDigit.ShowDecimalPoint`: Gibt an, ob die Dezimalpunkt-LED angezeigt wird.
- `MultiDigit.DigitCount`: Anzahl der Digits; Werte von 1 bis 100 werden übernommen, andere ignoriert.
- `MultiDigit.DigitPadding`: Auffüllung, die für jedes Digit im Control gilt.
- `MultiDigit.Value`: Der auf dem Control anzuzeigende Wert. Eine erneute Zuweisung desselben Werts verändert die Einzelanzeigen nicht und löst keine wertbedingte Neuzeichnung aus.
- `MultiDigit.BackColor`: Legt die Hintergrundfarbe des Controls fest oder gibt diese zurück; Standard ist `Black`.
- `MultiDigit.ForeColor`: Legt die Vordergrundfarbe der Segmente des Controls fest oder gibt diese zurück; Standard ist `Lime`.

---

## 4. Funktionen

- Keine zusätzlichen öffentlichen Funktionen dokumentiert.

---

## 5. Hilfstypen/Strukturen

- `SingleDigit`: Einzelnes 7-Segment-Control.
- `MultiDigit`: Mehrstelliges 7-Segment-Control.
- `SegmentQualityMode`: `Performance` verwendet `SmoothingMode.HighSpeed` und `PixelOffsetMode.HighSpeed`; `HighQuality` verwendet `SmoothingMode.AntiAlias` und `PixelOffsetMode.Default`.

---

## 6. Hinweise

- Die Datei dokumentiert zwei öffentliche Controls in einer gemeinsamen Übersicht.

- `SingleDigit` hält die Segmentpolygone im festen virtuellen Koordinatensystem vor. Größen- und Paddingänderungen werden beim Zeichnen über den Grafikcontainer abgebildet; die Polygone müssen dafür nicht neu berechnet werden. Eine geänderte Segmentbreite aktualisiert die Polygone, ein geänderter Kursivfaktor die zwischengespeicherte Schertransformation beim nächsten Zeichnen. `MultiDigit` nutzt dieses Verhalten für seine einzelnen Anzeigen.

- `MultiDigit.Value` aktualisiert nur abweichende Zeichen, Segmentmuster und Dezimalpunkte. Werden Einzelanzeigen über `Controls` direkt verändert, stellt eine erneute Zuweisung desselben Werts diese Änderungen nicht zurück; bei einer anderen Wertzuweisung werden abweichende Muster wieder angeglichen. Eine Änderung von `DigitCount` wendet den gespeicherten Wert auf die neu erzeugten Anzeigen an.

- `MultiDigit.Value` verteilt einzelne Zeichen von rechts nach links; ein Punkt aktiviert den Dezimalpunkt der folgenden Stelle in dieser Verarbeitungsrichtung. Nicht unterstützte Zeichen erhalten wie bei `SingleDigit` das inaktive Muster 0. Die numerische Begrenzung von `SingleDigit.DigitValue` betrifft dort jeweils nur das einzelne Zeichen, nicht den gesamten Wert.

- **Verhaltensänderung:** Standardmäßig werden Segmente jetzt ohne Kantenglättung gezeichnet. Für die bisherige Darstellung muss `QualityMode` auf `SegmentQualityMode.HighQuality` gesetzt werden. Der Modus gilt auch für Dezimal- und Doppelpunkte.

- **Verhaltensänderung:** Die Standardfarben sind jetzt schwarzer Hintergrund, hellgrüne aktive Segmente (`Lime`) und dunkelgrüne inaktive Segmente (`DarkGreen`) statt `SystemColors.Control`, `DarkGreen` und `DarkGray`. Für das frühere Erscheinungsbild müssen die bisherigen Farben ausdrücklich gesetzt werden. Die neuen Standardfarben erreichen anhand relativer sRGB-Luminanz mindestens 4,5:1 zwischen aktiven Segmenten und Hintergrund beziehungsweise inaktiven Segmenten sowie 2:1 zwischen inaktiven Segmenten und Hintergrund.

- Bei `AutoInactiveColor` wird jede ARGB-Komponente mit 75 % Hintergrund und 25 % Vordergrund gemischt und auf eine ganze Komponente gerundet. Änderungen der Vorder- oder Hintergrundfarbe wirken sich beim nächsten Zeichnen aus; eine gesetzte `InactiveColor` bleibt für das Abschalten der Automatik erhalten. Bei eigenen oder transparenten Farben garantiert die Mischung keinen bestimmten Kontrast; die tatsächliche Darstellung ist vom Hintergrund und der Alpha-Verarbeitung abhängig.

---

## 7. geplante Optimierungen

### 7.1. Zielbild

Schnelles, präzises Segment-Rendering für Single- und MultiDigit-Varianten.

---

### 7.2. Geometrie-Caching einführen

**Status:** &#x2705; Umgesetzt:

Die virtuellen Segmentpolygone und die Schertransformation werden je Anzeige wiederverwendet. Eine Skalierung über den Grafikcontainer erhält die Darstellung bei Größenänderungen, ohne größenabhängige Polygonkopien anzulegen. Pinsel und Transformation werden freigegeben.

**Nutzen:** Deutlich weniger Rechenaufwand beim Repaint.

---

### 7.3. Repaint-Granularität verbessern

**Status:** &#x2705; Umgesetzt:

Wertänderungen aktualisieren nur abweichende Einzelanzeigen; eine erneute Zuweisung desselben Werts erzeugt keine wertbedingte Invalidierung. Der gespeicherte Wert wird nach einer Änderung der Stellenanzahl erneut angewendet.

**Nutzen:** Bessere Performance bei häufigen Updates.

---

### 7.4. Zeichnungsqualität steuerbar machen

**Status:** &#x2705; Umgesetzt:

Beide Controls bieten `QualityMode` mit dem Standard `Performance` und dem optionalen Modus `HighQuality`. `MultiDigit` überträgt den Modus auf seine Einzelanzeigen; ungültige Werte werden abgelehnt.

**Nutzen:** Besserer Kompromiss zwischen Schärfe und Geschwindigkeit.

---

### 7.5. Eingabevalidierung konsolidieren

**Status:** &#x2705; Umgesetzt:

Die Zeichenauflösung und die Begrenzung auf darstellbare Musterbits erfolgen zentral. Die bisherigen Fallback- und Speicherregeln bleiben erhalten und sind in Abschnitt 3 dokumentiert; sie sind auch für `MultiDigit` beschrieben.

**Nutzen:** Vorhersagbares API-Verhalten.

---

### 7.6. Farb- und Kontrastdefaults optimieren

**Status:** &#x2705; Umgesetzt:

Beide Controls verwenden kontrastreiche Standardfarben und unterstützen die optionale Ableitung inaktiver Segmentfarben aus Vorder- und Hintergrundfarbe. Die manuell eingestellte Farbe bleibt beim Umschalten erhalten.

**Nutzen:** Lesbarkeit out-of-the-box verbessern.

---

### 7.7. Empfohlene Reihenfolge

Alle aufgeführten Optimierungen sind umgesetzt.

---

## 8. geplante Erweiterungen

### 8.1. Alphanumerische Musterbibliothek

**Status:** &#x1F4A1; offen.

**Vorschlag:** Vordefinierte Muster für A-F, Sonderzeichen, Minus.

**Umsetzung:** Erweiterte Mapping-Tabelle mit Fallback.

---

### 8.2. Blinking- und Alarmmodus

**Status:** &#x1F4A1; offen.

**Vorschlag:** Blinken einzelner Digits oder ganzer Anzeige.

**Umsetzung:** Timer-gesteuerter Sichtbarkeits- oder Aktivierungswechsel.

---

### 8.3. Übergangsanimationen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Soft-Transition beim Wertwechsel.

**Umsetzung:** Interpolierte Segmenthelligkeit über mehrere Frames.

---

### 8.4. Formatierungsfunktionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Padding, Ausrichtung, Leading-Zeros, Dezimaltrennzeichen.

**Umsetzung:** `DisplayFormat`-Property mit Parser.

---

### 8.5. Datenquellenbindung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Bindings für numerische Werte mit Autoformat.

**Umsetzung:** `Value`-Converter für Zahlen/Strings.

---

### 8.6. Empfohlene Reihenfolge

1. Alphanumerische Musterbibliothek
2. Blinking- und Alarmmodus
3. Übergangsanimationen
4. Formatierungsfunktionen
5. Datenquellenbindung
