# Geplante Erweiterungen

## 1. ExplorerTreeViewControl

### 1.1. Kontextmenü-Integration

**Status:** &#x1F4A1; offen

**Vorschlag:** Optionales Shell-nahes Kontextmenü je Knoten.

**Umsetzung:** Ereignis `BuildContextMenu(node, menu)` bereitstellen.

### 1.2. Multi-Selection-Modus

**Status:** &#x1F4A1; offen

**Vorschlag:** Mehrfachauswahl von Ordnern.

**Umsetzung:** Interne Selektionsverwaltung plus API `SelectedPaths`.

### 1.3. Such- und Filterfunktion

**Status:** &#x1F4A1; offen

**Vorschlag:** Knoten per Muster/Präfix filtern.

**Umsetzung:** In-Memory-Filter mit Highlighting und optionalem „nur Treffer“-Modus.

### 1.4. Drag&Drop-Unterstützung

**Status:** &#x1F4A1; offen

**Vorschlag:** Dateien/Ordner in den Tree ziehen oder verschieben.

**Umsetzung:** `AllowDrop` aktivieren, Zielpfad über Ereignisse validieren.

### 1.5. Bookmark/Favoriten

**Status:** &#x1F4A1; offen

**Vorschlag:** Häufige Pfade als Favoritenknoten.

**Umsetzung:** Persistente Favoritenliste mit eigener Root-Gruppe.

## 2. FileListControl

### 2.1. Spaltenkonfiguration erweitern

**Status:** &#x1F4A1; offen.

**Vorschlag:** Ein-/Ausblenden, Reihenfolge, benutzerdefinierte Spalten.

**Umsetzung:** Column-Descriptor-Modell mit Persistenz.

### 2.2. Dateivorschau

**Status:** &#x1F4A1; offen

**Vorschlag:** Optionales Vorschaupanel für Bilder/Text/PDF-Metadaten.

**Umsetzung:** Ereignisbasiertes Preview-Provider-Interface.

### 2.3. Filter und Suche

**Status:** &#x1F4A1; offen.

**Vorschlag:** Live-Filter nach Name, Typ, Größe, Datum.

**Umsetzung:** In-Memory-Query oder serverseitige Provider-Schnittstelle.

### 2.4. Dateioperationen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Copy/Move/Delete/Rename als optionales API.

**Umsetzung:** Kommandos mit Confirm-Callbacks und Fehlerkanal.

### 2.5. Watcher-basierte Aktualisierung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Auto-Refresh bei Änderungen im Startordner.

**Umsetzung:** `FileSystemWatcher` mit Debounce und Teilupdates.

## 3. ImageComboBoxControl

### 3.1. Datenbindung verbessern

**Status:** &#x1F4A1; offen.

**Vorschlag:** Starke Binding-Unterstützung (`DataSource`, `DisplayMember`, `ValueMember`) mit Bildzuordnung.

**Umsetzung:** Interne Mapping-Schicht zwischen Datenobjekt und `ImageComboBoxItem`.

### 3.2. Async-Bildladen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Bilder aus Pfad/URL asynchron laden.

**Umsetzung:** Platzhalterbild, CancellationToken und Cache.

### 3.3. Gruppierte Einträge

**Status:** &#x1F4A1; offen.

**Vorschlag:** Kategorien/Separatoren in Dropdownliste.

**Umsetzung:** Virtuelle Gruppeneinträge mit eigener Zeichenlogik.

### 3.4. AutoComplete mit Symbolen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Symbolunterstützte Vorschlagsliste beim Tippen.

**Umsetzung:** Benutzerdefiniertes Popup mit gefilterten Items.

### 3.5. Theme-Unterstützung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Light/Dark-Renderingprofile.

**Umsetzung:** Theme-Objekt für Farben, Padding und Highlight.

## 4. IniFileControl

### 4.1. Schema-/Validierungsregeln

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optionales INI-Schema (Pflichtsektionen, Pflichtkeys, Datentypen).

**Umsetzung:** Validierungs-Engine mit Ergebnisobjekt (Fehler/Warnungen).

### 4.2. Include- und Merge-Unterstützung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Mehrere INI-Dateien zusammenführen (`include=`-Konzept).

**Umsetzung:** Resolver mit Prioritätsregeln und Konfliktstrategie.

### 4.3. Historie und Undo/Redo

**Status:** &#x1F4A1; offen.

**Vorschlag:** Änderungsverlauf für Abschnitt/Eintrag.

**Umsetzung:** Kommandomodell über Add/Rename/Delete/SetValue.

### 4.4. Vergleichsansicht

**Status:** &#x1F4A1; offen.

**Vorschlag:** Zwei INI-Dateien gegenüberstellen.

**Umsetzung:** Diff-API plus optionale Visualisierung in `ContentView`.

### 4.5. Erweiterte Suche

**Status:** &#x1F4A1; offen.

**Vorschlag:** Volltext- und strukturierte Suche über Schlüssel/Werte/Kommentare.

**Umsetzung:** Indizierung beim Laden, Filter-API für UI-Controls.

## 5. NotifyFormControl

### 5.1. Queue-Manager für Benachrichtigungen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Mehrere Meldungen seriell/parallel verwalten.

**Umsetzung:** `NotificationManager` mit Priorität und Ablaufsteuerung.

### 5.2. Interaktive Aktionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Buttons/Links im Notification-Fenster.

**Umsetzung:** Action-Collection mit Callback-Ereignissen.

### 5.3. Fortschritts-Notification

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optionaler Progressbalken innerhalb der Benachrichtigung.

**Umsetzung:** Property `ProgressValue` + animiertes Repaint.

## 6. PasswordControl

### 6.1. Passwortregeln konfigurierbar

**Status:** &#x1F4A1; offen.

**Vorschlag:** Mindestlänge, Zeichenklassen, verbotene Muster.

**Umsetzung:** `PasswordPolicy`-Klasse und Validierungsereignis.

### 6.2. Stärkeanzeige

**Status:** &#x1F4A1; offen.

**Vorschlag:** Visuelle Bewertung (schwach/mittel/stark).

**Umsetzung:** Entropie- oder regelbasierte Berechnung mit Farbfeedback.

### 6.3. Bestätigungsmodus

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optional zweites Eingabefeld zur Bestätigung.

**Umsetzung:** Modus-Property und Event `PasswordsMismatch`.

### 6.4. Provider-Modell für Kryptographie

**Status:** &#x1F4A1; offen.

**Vorschlag:** Austauschbarer Hash-/Schutzprovider.

**Umsetzung:** Interface (z. B. `IPasswordCryptoProvider`) und Standardimplementierung.

### 6.5. Sichere Zwischenablage

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optionales, zeitlich begrenztes Kopieren des Passwortcodes.

**Umsetzung:** Clipboard-Timer mit automatischem Zurücksetzen.

## 7. SevenSegmentControl

### 7.1. Alphanumerische Musterbibliothek

**Status:** &#x1F4A1; offen.

**Vorschlag:** Vordefinierte Muster für A-F, Sonderzeichen, Minus.

**Umsetzung:** Erweiterte Mapping-Tabelle mit Fallback.

### 7.2. Blinking- und Alarmmodus

**Status:** &#x1F4A1; offen.

**Vorschlag:** Blinken einzelner Digits oder ganzer Anzeige.

**Umsetzung:** Timer-gesteuerter Sichtbarkeits- oder Aktivierungswechsel.

### 7.3. Übergangsanimationen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Soft-Transition beim Wertwechsel.

**Umsetzung:** Interpolierte Segmenthelligkeit über mehrere Frames.

### 7.4. Formatierungsfunktionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Padding, Ausrichtung, Leading-Zeros, Dezimaltrennzeichen.

**Umsetzung:** `DisplayFormat`-Property mit Parser.

### 7.5. Datenquellenbindung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Bindings für numerische Werte mit Autoformat.

**Umsetzung:** `Value`-Converter für Zahlen/Strings.

## 8. ShapeControl

### 8.1. Zusätzliche Formen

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

### 8.2. Linienarten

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

### 8.3. Gradientenfüllung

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

### 8.4. Interaktionsereignisse

**Status:** &#x1F4A1; offen.

**Vorschlag:** HitTest-basiertes `ShapeClicked`.

**Umsetzung:** Punkt-in-Form-Prüfung und Eventauslösung.

### 8.5. Transformationsoptionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Rotation und Skalierung.

**Umsetzung:** Matrix-Transformation vor dem Zeichnen.

## 9. WizardControl

### 9.1. Bedingte Seitenflüsse

**Status:** &#x1F4A1; offen.

**Vorschlag:** Verzweigungen abhängig von Eingaben.

**Umsetzung:** Navigationsregeln als deklaratives Rule-Set.

### 9.2. Asynchrone Schrittverarbeitung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Lange Prüfungen/Operationen im Seitenwechsel unterstützen.

**Umsetzung:** Async-Events (`BeforeSwitchPagesAsync`) mit Cancel/Progress.

### 9.3. Validierungsframework pro Seite

**Status:** &#x1F4A1; offen.

**Vorschlag:** Einheitliches Interface für Seitenvalidierung.

**Umsetzung:** `IWizardPageValidation` mit Ergebnisobjekt.

### 9.4. Persistenter Wizard-State

**Status:** &#x1F4A1; offen.

**Vorschlag:** Wiederaufnahme nach Abbruch.

**Umsetzung:** Serialisierung von Seitenindex + Eingabedaten.

### 9.5. Lokalisierungsunterstützung ausbauen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Ressourcenbasierte Texte für Buttons und Seitenelemente.

**Umsetzung:** ResourceManager-Integration und Laufzeitwechsel der Kultur.
