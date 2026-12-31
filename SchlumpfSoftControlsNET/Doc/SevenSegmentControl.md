# SevenSegmentControl

Diese Bibliothek enthält zwei Controls:

- **SingleDigit**: Ein Control, das ein einzelnes unterstütztes Zeichen anzeigt.
- **MultiDigit**: Ein Control, das mehrere Zeichen und Dezimalpunkte anzeigen kann.

## 1. Konstruktoren

- `SingleDigit.New()`: Initialisiert eine Einzelanzeige mit der Größe `32 × 64` und `Padding(10, 4, 10, 4)`.
- `MultiDigit.New()`: Initialisiert eine Anzeige mit der Größe `100 × 25` und vier Einzelanzeigen.

Beide Konstruktoren besitzen keine Parameter.

---

## 2. Ereignisse

- `SingleDigit`: Keine eigenen öffentlichen Ereignisse.
- `MultiDigit`: Keine eigenen öffentlichen Ereignisse.

---

## 3. Eigenschaften

- `SingleDigit.InactiveColor`: Legt die manuelle Farbe inaktiver Segmente fest oder gibt diese zurück. Standard ist `DarkGreen`; bei aktiviertem `AutoInactiveColor` bleibt der Wert gespeichert, wird aber nicht zum Zeichnen verwendet.
- `SingleDigit.AutoInactiveColor As Boolean`: Leitet die Zeichenfarbe inaktiver Segmente bei `True` aus Vorder- und Hintergrundfarbe ab. Standard ist `False`; beim Abschalten wird wieder `InactiveColor` verwendet.
- `SingleDigit.SegmentWidth As Int32`: Segmentbreite im virtuellen Koordinatensystem; Standard ist `10`. Der Setter prüft den Wert nicht auf einen gültigen Geometriebereich; ungeeignete oder extreme Werte können entartete Polygone oder einen arithmetischen Überlauf verursachen.
- `SingleDigit.ItalicFactor As Single`: Scherkoeffizient für die Kursivschrift; Standard ist `-0,1`. Der Wert wird nicht validiert und beim nächsten Zeichnen auf die Transformation angewendet.
- `SingleDigit.QualityMode As SegmentQualityMode`: Steuert Kantenglättung und Pixelversatz. Standard ist `Performance`; `HighQuality` verwendet die bisherige Darstellung. Ein nicht unterstützter Wert verursacht `InvalidEnumArgumentException` und lässt den bisherigen Modus unverändert.
- `SingleDigit.DigitValue As String`: Speichert die Eingabe unverändert und bestimmt daraus das Segmentmuster. Eine gemäß der aktuellen Kultur als `Int32` lesbare ganze Zahl wird auf 0 bis 9 begrenzt; andernfalls wird ausschließlich das erste Zeichen als unterstützter Buchstabe oder Sonderzeichen ausgewertet. Führende Ziffern in nicht als `Int32` lesbaren Eingaben wie `1.5` oder `2147483648` ergeben Muster 0, ebenso `Nothing`, leere Eingaben und nicht unterstützte Zeichen. Ein negativer Überlauf wie `-2147483649` ergibt das Minusmuster. Diese Eingaben lösen keine Ausnahme aus.
- `SingleDigit.CustomBitPattern As Int32`: Speichert jeden `Int32`-Wert unverändert. Nur die Bits 0 bis 6 beeinflussen die sieben Segmente; höhere Bits, auch bei negativen Werten, werden beim Zeichnen ignoriert. Ungültige Werte oder ein Fallback-Zeichen gibt es bei dieser Eigenschaft nicht. Eine spätere Zuweisung an `DigitValue` ersetzt das Muster.
- `SingleDigit.ShowDecimalPoint`: Gibt an, ob die Dezimalpunkt-LED angezeigt wird; Standard ist `True`.
- `SingleDigit.DecimalPointActive`: Gibt an, ob die Dezimalpunkt-LED aktiv ist; Standard ist `False`.
- `SingleDigit.ShowColon`: Gibt an, ob die Doppelpunkt-LEDs angezeigt werden; Standard ist `False`.
- `SingleDigit.ColonActive`: Gibt an, ob die Doppelpunkt-LEDs aktiv sind; Standard ist `False`.
- `SingleDigit.BackColor`: Legt die Hintergrundfarbe des Controls fest oder gibt diese zurück; Standard ist `Black`.
- `SingleDigit.ForeColor`: Legt die Vordergrundfarbe der Segmente des Controls fest oder gibt diese zurück; Standard ist `Lime`.
- `MultiDigit.InactiveColor`: Legt die manuelle Farbe inaktiver Segmente fest oder gibt diese zurück; Standard ist `DarkGreen`. Bei aktiviertem `AutoInactiveColor` bleibt sie gespeichert.
- `MultiDigit.AutoInactiveColor As Boolean`: Aktiviert die Farbableitung für alle vorhandenen und neu erzeugten Einzelanzeigen; Standard ist `False`.
- `MultiDigit.SegmentWidth As Int32`: Segmentbreite aller Einzelanzeigen; Standard und Einschränkungen entsprechen `SingleDigit.SegmentWidth`.
- `MultiDigit.ItalicFactor As Single`: Scherkoeffizient aller Einzelanzeigen; Standard und Einschränkungen entsprechen `SingleDigit.ItalicFactor`.
- `MultiDigit.QualityMode As SegmentQualityMode`: Legt den Qualitätsmodus aller vorhandenen und künftig erzeugten Einzelanzeigen fest. Standard ist `Performance`; ungültige Werte verursachen `InvalidEnumArgumentException` und ändern weder Modus noch Einzelanzeigen.
- `MultiDigit.ShowDecimalPoint`: Gibt an, ob die Dezimalpunkt-LED angezeigt wird; Standard ist `True`.
- `MultiDigit.DigitCount As Int32`: Anzahl der Einzelanzeigen; Standard ist `4`. Werte von 1 bis 100 erzeugen neue Einzelanzeigen, auch wenn die Anzahl unverändert ist. Andere Werte werden ohne Ausnahme ignoriert.
- `MultiDigit.DigitPadding As Padding`: Innenabstand jeder Einzelanzeige; Standard ist `Padding(10, 4, 10, 4)`.
- `MultiDigit.Value As String`: Der gespeicherte Anzeigewert; Standard ist `Nothing`. Eine erneute Zuweisung desselben Werts verändert die Einzelanzeigen nicht und löst keine wertbedingte Neuzeichnung aus. Bei einem Wechsel zu `Nothing` oder einer leeren Zeichenfolge werden alle Segmentmuster und Dezimalpunkte deaktiviert.
- `MultiDigit.BackColor`: Legt die Hintergrundfarbe des Controls fest oder gibt diese zurück; Standard ist `Black`.
- `MultiDigit.ForeColor`: Legt die Vordergrundfarbe der Segmente des Controls fest oder gibt diese zurück; Standard ist `Lime`.

---

## 4. Funktionen

- Beide Controls stellen neben den geerbten `Control`-Methoden keine eigenen zusätzlichen öffentlichen Methoden bereit.

---

## 5. Hilfstypen/Strukturen

- `SingleDigit`: Einzelnes 7-Segment-Control.
- `MultiDigit`: Mehrstelliges 7-Segment-Control.
- `SegmentQualityMode`: `Performance` verwendet `SmoothingMode.HighSpeed` und `PixelOffsetMode.HighSpeed`; `HighQuality` verwendet `SmoothingMode.AntiAlias` und `PixelOffsetMode.Default`.

---

## 6. Hinweise

- Die Datei dokumentiert zwei öffentliche Controls in einer gemeinsamen Übersicht.
- Beide Controls und `SegmentQualityMode` liegen im Namespace `SchlumpfSoft.ControlsNET.SevenSegmentControl` und verwenden Windows Forms sowie `System.Drawing`.
- Die `DefaultValue`-Metadaten für `MultiDigit.DigitCount` und `DigitPadding` sowie `SingleDigit.DecimalPointActive`, `ShowColon` und `ColonActive` entsprechen ihren Laufzeitvorgaben. Der Designer kann davon abweichende Werte serialisieren und auf den jeweiligen Standard zurücksetzen.
- `SingleDigit` hält die Segmentpolygone im festen virtuellen Koordinatensystem vor. Größen- und Paddingänderungen werden beim Zeichnen über den Grafikcontainer abgebildet; die Polygone müssen dafür nicht neu berechnet werden. Eine geänderte Segmentbreite aktualisiert die Polygone, ein geänderter Kursivfaktor die zwischengespeicherte Schertransformation beim nächsten Zeichnen. `MultiDigit` nutzt dieses Verhalten für seine einzelnen Anzeigen.
- `MultiDigit.Value` aktualisiert nur abweichende Zeichen, Segmentmuster und Dezimalpunkte. Werden Einzelanzeigen über `Controls` direkt verändert, stellt eine erneute Zuweisung desselben Werts diese Änderungen nicht zurück; bei einer anderen Wertzuweisung werden abweichende Muster wieder angeglichen. Eine Änderung von `DigitCount` wendet den gespeicherten Wert auf die neu erzeugten Anzeigen an.
- `MultiDigit.Value` verteilt einzelne UTF-16-Zeichen von rechts nach links; ein Punkt aktiviert den Dezimalpunkt der folgenden Stelle in dieser Verarbeitungsrichtung und belegt keine eigene Stelle. Mehrere aufeinanderfolgende Punkte aktivieren denselben Dezimalpunkt. Sobald alle Stellen belegt sind, wird der restliche linke Text einschließlich etwaiger Punkte ignoriert. Nicht unterstützte Zeichen erhalten wie bei `SingleDigit` das inaktive Muster 0. Die numerische Begrenzung von `SingleDigit.DigitValue` betrifft dort jeweils nur das einzelne Zeichen, nicht den gesamten Wert.
- **Verhaltensänderung:** Standardmäßig werden Segmente jetzt ohne Kantenglättung gezeichnet. Für die bisherige Darstellung muss `QualityMode` auf `SegmentQualityMode.HighQuality` gesetzt werden. Der Modus gilt auch für Dezimal- und Doppelpunkte.
- **Verhaltensänderung:** Die Standardfarben sind jetzt schwarzer Hintergrund, hellgrüne aktive Segmente (`Lime`) und dunkelgrüne inaktive Segmente (`DarkGreen`) statt `SystemColors.Control`, `DarkGreen` und `DarkGray`. Für das frühere Erscheinungsbild müssen die bisherigen Farben ausdrücklich gesetzt werden. Die neuen Standardfarben erreichen anhand relativer sRGB-Luminanz mindestens 4,5:1 zwischen aktiven Segmenten und Hintergrund beziehungsweise inaktiven Segmenten sowie 2:1 zwischen inaktiven Segmenten und Hintergrund.
- Bei `AutoInactiveColor` wird jede ARGB-Komponente mit 75 % Hintergrund und 25 % Vordergrund gemischt und auf eine ganze Komponente gerundet. Änderungen der Vorder- oder Hintergrundfarbe wirken sich beim nächsten Zeichnen aus; eine gesetzte `InactiveColor` bleibt für das Abschalten der Automatik erhalten. Bei eigenen oder transparenten Farben garantiert die Mischung keinen bestimmten Kontrast; die tatsächliche Darstellung ist vom Hintergrund und der Alpha-Verarbeitung abhängig.

---

## 7. bereits umgesetzte Optimierungen

- Segmentpolygone und Schertransformationen werden wiederverwendet; Skalierung erfolgt über den Grafikcontainer, Zeichenmittel werden freigegeben.
- Wertänderungen invalidieren nur abweichende Einzelanzeigen; nach einer Änderung der Stellenanzahl wird der gespeicherte Wert erneut angewendet.
- Beide Controls bieten `QualityMode` mit `Performance` als Standard und optionalem `HighQuality`. Zeichenauflösung und Musterbitbegrenzung sind zentralisiert; die bestehenden Fallback- und Speicherregeln bleiben erhalten.
- Kontrastreiche Standardfarben und eine optionale Ableitung inaktiver Segmentfarben verbessern die Lesbarkeit, ohne manuell eingestellte Farben beim Umschalten zu verlieren.

---

## 8. bereits umgesetzte Erweiterungen

Die interne Enumeration `CharacterPattern` in `SingleDigit.vb` definiert Bitmuster für Ziffern,
die Buchstaben `A` bis `F`, weitere darstellbare Buchstaben sowie mehrere
Sonderzeichen.

`SingleDigit.GetDigitPattern` ordnet Eingabezeichen den entsprechenden
Segmentmustern zu. Groß- und Kleinbuchstaben werden getrennt behandelt,
wenn dafür unterschiedliche Segmentmuster erforderlich sind.

Unterstützt werden unter anderem:

- Buchstaben `A` bis `F`
- weitere darstellbare Buchstaben wie `G`, `H`, `J`, `L`, `N`, `P`, `Q`, `R`, `T`, `U` und `Y`
- Kleinbuchstaben mit abweichender Darstellung
- Minuszeichen, Gleichheitszeichen und Gradzeichen
- Apostroph und Anführungszeichen
- eckige und geschweifte Klammern
- Unterstrich, Identisch-Zeichen und logisches NOT-Zeichen

Nicht unterstützte Zeichen sowie `Nothing` und leere Eingaben führen zum
Segmentmuster `0`; dadurch bleiben alle Segmente inaktiv.

`MultiDigit` verwendet dieselbe Mapping- und Fallback-Logik über seine
enthaltenen `SingleDigit`-Instanzen.

Beispiel für alphanumerische Zeichen und Dezimalpunkte:

```vb
Dim einzelAnzeige As New SingleDigit With {.DigitValue = "A"}
Dim mehrfachAnzeige As New MultiDigit With {.Value = "12.3"}
```

## 9. geplante Erweiterungen

### 9.1 Blinking- und Alarmmodus

**Status:** offen.

**Vorschlag:** Blinken einzelner Digits oder ganzer Anzeige.

**Auswirkung:** Bestehende statische Anzeigen bleiben unverändert, solange der Modus deaktiviert ist.

**Umsetzungsschritte:**

1. Konfiguration für Stellen und Blinkintervall definieren.
2. Timer und Ressourcenfreigabe implementieren.
3. Anzeigezustände und Deaktivierung testen.

### 9.2 Übergangsanimationen

**Status:** offen.

**Vorschlag:** Soft-Transition beim Wertwechsel.

**Auswirkung:** Aktivierte Animationen verzögern den vollständigen Übergang zum neuen Wert.

**Umsetzungsschritte:**

1. Dauer und Zwischenzustände definieren.
2. Segmenthelligkeit zeitgesteuert interpolieren.
3. Wertwechsel während einer Animation und Ressourcenfreigabe testen.

### 9.3 Formatierungsfunktionen

**Status:** offen.

**Vorschlag:** Padding, Ausrichtung, Leading-Zeros, Dezimaltrennzeichen.

**Auswirkung:** Eine ausdrücklich konfigurierte Formatierung verändert die angezeigte Zeichenfolge; das bisherige Verhalten bleibt ohne Formatierung erhalten.

**Umsetzungsschritte:**

1. Formatoptionen und Kulturverhalten festlegen.
2. `DisplayFormat` und die Umwandlung in einen Anzeigewert implementieren.
3. Ausrichtung, Stellenzahl und Dezimaltrennung testen.

### 9.4 Datenquellenbindung

**Status:** offen.

**Vorschlag:** Bindings für numerische Werte mit Autoformat.

**Auswirkung:** Gebundene Werte benötigen definierte Konvertierungs- und Fehlerregeln; bestehende direkte `Value`-Zuweisungen bleiben möglich.

**Umsetzungsschritte:**

1. Unterstützte Datentypen und Konvertierungsregeln festlegen.
2. Bindung und Konvertierung implementieren.
3. Aktualisierungen und ungültige Werte testen.
