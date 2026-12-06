# Geplante Erweiterungen

## 1. AniGifControl

### 1.1. Playback-API erweitern

**Status:** &#x2705; Umgesetzt.

**Umsetzung:** `PauseAnimation()`, `ResumeAnimation()` und `SeekFrame(index)` verwenden einen internen Wiedergabezustand und steuern den Timer entsprechend.

### 1.2. Loop- und Segmentsteuerung

**Status:** &#x2705; Umgesetzt.

**Vorschlag:** Eigenschaften `LoopCount`, `PlayRangeStart`, `PlayRangeEnd`.

**Umsetzung:** `LoopCount`, `PlayRangeStart` und `PlayRangeEnd` steuern die begrenzte oder endlose Segmentwiedergabe. Einzelheiten stehen in [AniGifControl.md](AniGifControl/AniGifControl.md).

### 1.3. Eventmodell ausbauen

**Status:** &#x2705; Umgesetzt.

**Vorschlag:** `FrameChanged`, `PlaybackCompleted`, `PlaybackError`.

**Umsetzung:** Ereignisse melden Framewechsel, den regulären Abschluss begrenzter Wiedergaben und Fehler bei der Frameauswahl. Einzelheiten stehen in [AniGifControl.md](AniGifControl/AniGifControl.md).

### 1.4. Quellenvielfalt erhöhen

**Status:** &#x2705; Umgesetzt.

**Vorschlag:** Laden aus Stream/ByteArray/Dateipfad.

**Umsetzung:** `LoadGif(...)` lädt GIF-Daten aus Stream, Bytearray oder Datei. Einzelheiten stehen in [AniGifControl.md](AniGifControl/AniGifControl.md).

### 1.5. Design-Time-Unterstützung

**Status:** &#x2705; Umgesetzt.

**Vorschlag:** Smart-Tag für AutoPlay/Speed/SizeMode.

**Umsetzung:** Eine `DesignerActionList` stellt `AutoPlay`, `CustomDisplaySpeed`, `FramesPerSecond` und `GifSizeMode` im klassischen Designer und im Out-of-Process-Designer für .NET 8 bis .NET 10 bereit. Einzelheiten stehen in [AniGifControl.md](AniGifControl/AniGifControl.md).

## 2. ColorProgressBarControl

### 2.1. Mehr Darstellungsmodi

**Status:** &#x2705; umgesetzt

**Vorschlag:** `ProgressStyle` mit `Solid`, `Gradient`, `Striped`, `Marquee`.

**Umsetzung:** Renderingpfad je Style verzweigen, gemeinsame Geometrie wiederverwenden.

### 2.2. Textanzeige integrieren

**Status:** &#x2705; umgesetzt

**Vorschlag:** Prozent-/Werttext im Balken (`ShowText`, `TextFormat`).

**Umsetzung:** Textmessung zentralisieren, Kontrastfarbe automatisch wählen.

### 2.3. Animierte Übergänge

**Status:** &#x2705; umgesetzt

**Vorschlag:** Weiches Interpolieren bei Sprüngen des `Value`.

**Umsetzung:** Zielwert und Istwert trennen, Timer-basiertes easing.

### 2.4. Segmentierter Fortschritt

**Status:** &#x2705; umgesetzt

**Vorschlag:** Optionale Segmentanzeige (z. B. 10 Blöcke).

**Umsetzung:** Segmentanzahl und Abstand als Properties.

### 2.5. Schwellenwertfarben

**Status:** &#x2705; umgesetzt

**Vorschlag:** Dynamischer Farbwechsel bei Schwellwerten.

**Umsetzung:** `Thresholds`-Collection mit Bereich/Farbe.

## 3. DriveWatcherControl

### 3.1. Filterbare Events

**Status:** &#x2705; Umgesetzt.

**Vorschlag:** Nur bestimmte DriveTypes oder Buchstaben melden.

**Umsetzung:** `IncludeDriveTypes` und `IncludeLetters` filtern alle sechs Ereignisse vor der Entprellung; Entfernungen verwenden den zuletzt beobachteten Laufwerkstyp beziehungsweise `Unknown`.

### 3.2. Snapshot-API

**Status:** &#x2705; Umgesetzt.

**Vorschlag:** `GetCurrentDrives()` mit Metadaten (Typ, Label, Dateisystem, frei/belegt).

**Umsetzung:** `GetCurrentDrives()` liefert schreibgeschützte `DriveWatcherDriveSnapshot`-Einträge einschließlich Metadaten und feldbezogener Lesefehler.

### 3.3. Erweiterte EventArgs

**Status:** &#x2705; Umgesetzt.

**Vorschlag:** Seriennummer und IsNetwork. Dateisystem (`DriveFormat`) und `VolumeLabel` sind bereits in `DriveWatcherAddedEventArgs` enthalten.

**Umsetzung:** `DriveWatcherAddedEventArgs` stellt die optionale Windows-Volumeseriennummer und `IsNetwork` bereit. Bestehende Konstruktoren bleiben erhalten; Fehler der Seriennummernabfrage werden in `ReadErrors` erfasst.

### 3.4. Polling-Fallback

**Status:** &#x2705; Umgesetzt.

**Vorschlag:** Optionaler Fallback-Modus bei fehlenden Systemevents.

**Umsetzung:** `PollingEnabled` schaltet auf den intervallbasierten Vergleich um; `PollingInterval` bestimmt den Abstand. Der erste Zustand dient als Ausgangsbasis, danach werden Änderungen über die vorhandenen Ereignisse, Filter und Zustellungsmechanismen gemeldet.

### 3.5. Diagnosemodus

**Status:** &#x2705; Umgesetzt.

**Vorschlag:** `DiagnosticMode` mit Rohereignis- Feed.

**Umsetzung:** `DiagnosticMode` aktiviert das separate Ereignis `RawDeviceEventReceived` mit kopierten nativen Meldungsdaten, unabhängig von Filtern, Entprellung und Polling.

## 4. DriveWatcherRawDeviceEventArgs

## 5. ExplorerTreeViewControl

### 5.1. Kontextmenü-Integration

**Status:** &#x1F4A1; offen

**Vorschlag:** Optionales Shell-nahes Kontextmenü je Knoten.

**Umsetzung:** Ereignis `BuildContextMenu(node, menu)` bereitstellen.

### 5.2. Multi-Selection-Modus

**Status:** &#x1F4A1; offen

**Vorschlag:** Mehrfachauswahl von Ordnern.

**Umsetzung:** Interne Selektionsverwaltung plus API `SelectedPaths`.

### 5.3. Such- und Filterfunktion

**Status:** &#x1F4A1; offen

**Vorschlag:** Knoten per Muster/Präfix filtern.

**Umsetzung:** In-Memory-Filter mit Highlighting und optionalem „nur Treffer“-Modus.

### 5.4. Drag&Drop-Unterstützung

**Status:** &#x1F4A1; offen

**Vorschlag:** Dateien/Ordner in den Tree ziehen oder verschieben.

**Umsetzung:** `AllowDrop` aktivieren, Zielpfad über Ereignisse validieren.

### 5.5. Bookmark/Favoriten

**Status:** &#x1F4A1; offen

**Vorschlag:** Häufige Pfade als Favoritenknoten.

**Umsetzung:** Persistente Favoritenliste mit eigener Root-Gruppe.

## 6. ExtendedRTFControl

### 6.1. Undo/Redo-Transaktionen

**Status:** &#x1F4A1; offen

**Vorschlag:** Batch-Formatierungen als eine Undo-Operation gruppieren.

**Umsetzung:** Native Nachrichten oder internes Kommandomodell kapseln.

### 6.2. Stilvorlagen

**Status:** &#x1F4A1; offen

**Vorschlag:** Wiederverwendbare Textstile (`Heading`, `Code`, `Note`).

**Umsetzung:** Style-Objekte definieren und auf Selektion anwenden.

### 6.3. Einfüge-APIs erweitern

**Status:** &#x1F4A1; offen

**Vorschlag:** `InsertImage`, `InsertLink`, `InsertTableLikeText`.

**Umsetzung:** RTF-Snippet-Builder mit Validierung.

### 6.4. Exportoptionen

**Status:** &#x1F4A1; offen

**Vorschlag:** Export nach PlainText/HTML/Markdown (Basis).

**Umsetzung:** Adapter-Layer je Zielformat.

### 6.5. Ereignisse für Editorintegration

**Status:** &#x1F4A1; offen

**Vorschlag:** `FormattingChanged`, `SelectionStyleChanged`.

**Umsetzung:** Bestehende `SelectionChanged`-Ableitung mit Debounce ergänzen.

## 7. FileListControl

### 7.1. Spaltenkonfiguration erweitern

**Status:** &#x1F4A1; offen.

**Vorschlag:** Ein-/Ausblenden, Reihenfolge, benutzerdefinierte Spalten.

**Umsetzung:** Column-Descriptor-Modell mit Persistenz.

### 7.2. Dateivorschau

**Status:** &#x1F4A1; offen

**Vorschlag:** Optionales Vorschaupanel für Bilder/Text/PDF-Metadaten.

**Umsetzung:** Ereignisbasiertes Preview-Provider-Interface.

### 7.3. Filter und Suche

**Status:** &#x1F4A1; offen.

**Vorschlag:** Live-Filter nach Name, Typ, Größe, Datum.

**Umsetzung:** In-Memory-Query oder serverseitige Provider-Schnittstelle.

### 7.4. Dateioperationen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Copy/Move/Delete/Rename als optionales API.

**Umsetzung:** Kommandos mit Confirm-Callbacks und Fehlerkanal.

### 7.5. Watcher-basierte Aktualisierung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Auto-Refresh bei Änderungen im Startordner.

**Umsetzung:** `FileSystemWatcher` mit Debounce und Teilupdates.

## 8. ImageComboBoxControl

### 8.1. Datenbindung verbessern

**Status:** &#x1F4A1; offen.

**Vorschlag:** Starke Binding-Unterstützung (`DataSource`, `DisplayMember`, `ValueMember`) mit Bildzuordnung.

**Umsetzung:** Interne Mapping-Schicht zwischen Datenobjekt und `ImageComboBoxItem`.

### 8.2. Async-Bildladen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Bilder aus Pfad/URL asynchron laden.

**Umsetzung:** Platzhalterbild, CancellationToken und Cache.

### 8.3. Gruppierte Einträge

**Status:** &#x1F4A1; offen.

**Vorschlag:** Kategorien/Separatoren in Dropdownliste.

**Umsetzung:** Virtuelle Gruppeneinträge mit eigener Zeichenlogik.

### 8.4. AutoComplete mit Symbolen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Symbolunterstützte Vorschlagsliste beim Tippen.

**Umsetzung:** Benutzerdefiniertes Popup mit gefilterten Items.

### 8.5. Theme-Unterstützung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Light/Dark-Renderingprofile.

**Umsetzung:** Theme-Objekt für Farben, Padding und Highlight.

## 9. IniFileControl

### 9.1. Schema-/Validierungsregeln

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optionales INI-Schema (Pflichtsektionen, Pflichtkeys, Datentypen).

**Umsetzung:** Validierungs-Engine mit Ergebnisobjekt (Fehler/Warnungen).

### 9.2. Include- und Merge-Unterstützung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Mehrere INI-Dateien zusammenführen (`include=`-Konzept).

**Umsetzung:** Resolver mit Prioritätsregeln und Konfliktstrategie.

### 9.3. Historie und Undo/Redo

**Status:** &#x1F4A1; offen.

**Vorschlag:** Änderungsverlauf für Abschnitt/Eintrag.

**Umsetzung:** Kommandomodell über Add/Rename/Delete/SetValue.

### 9.4. Vergleichsansicht

**Status:** &#x1F4A1; offen.

**Vorschlag:** Zwei INI-Dateien gegenüberstellen.

**Umsetzung:** Diff-API plus optionale Visualisierung in `ContentView`.

### 9.5. Erweiterte Suche

**Status:** &#x1F4A1; offen.

**Vorschlag:** Volltext- und strukturierte Suche über Schlüssel/Werte/Kommentare.

**Umsetzung:** Indizierung beim Laden, Filter-API für UI-Controls.

## 10. NotifyFormControl

### 10.1. Queue-Manager für Benachrichtigungen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Mehrere Meldungen seriell/parallel verwalten.

**Umsetzung:** `NotificationManager` mit Priorität und Ablaufsteuerung.

### 10.2. Interaktive Aktionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Buttons/Links im Notification-Fenster.

**Umsetzung:** Action-Collection mit Callback-Ereignissen.

### 10.3. Positionierungsoptionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Ecke/Monitor frei wählbar (`TopRight`, `BottomLeft`, ...).

**Umsetzung:** Enum + Berechnung relativ zur WorkingArea.

### 10.4. Vorlagen und Themes

**Status:** &#x1F4A1; offen.

**Vorschlag:** Wiederverwendbare Design-Presets.

**Umsetzung:** Theme-Objekte für Farben, Schrift, Icon-Sets.

### 10.5. Fortschritts-Notification

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optionaler Progressbalken innerhalb der Benachrichtigung.

**Umsetzung:** Property `ProgressValue` + animiertes Repaint.

## 11. PasswordControl

### 11.1. Passwortregeln konfigurierbar

**Status:** &#x1F4A1; offen.

**Vorschlag:** Mindestlänge, Zeichenklassen, verbotene Muster.

**Umsetzung:** `PasswordPolicy`-Klasse und Validierungsereignis.

### 11.2. Stärkeanzeige

**Status:** &#x1F4A1; offen.

**Vorschlag:** Visuelle Bewertung (schwach/mittel/stark).

**Umsetzung:** Entropie- oder regelbasierte Berechnung mit Farbfeedback.

### 11.3. Bestätigungsmodus

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optional zweites Eingabefeld zur Bestätigung.

**Umsetzung:** Modus-Property und Event `PasswordsMismatch`.

### 11.4. Provider-Modell für Kryptographie

**Status:** &#x1F4A1; offen.

**Vorschlag:** Austauschbarer Hash-/Schutzprovider.

**Umsetzung:** Interface (z. B. `IPasswordCryptoProvider`) und Standardimplementierung.

### 11.5. Sichere Zwischenablage

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optionales, zeitlich begrenztes Kopieren des Passwortcodes.

**Umsetzung:** Clipboard-Timer mit automatischem Zurücksetzen.

## 12. SevenSegmentControl

### 12.1. Alphanumerische Musterbibliothek

**Status:** &#x1F4A1; offen.

**Vorschlag:** Vordefinierte Muster für A-F, Sonderzeichen, Minus.

**Umsetzung:** Erweiterte Mapping-Tabelle mit Fallback.

### 12.2. Blinking- und Alarmmodus

**Status:** &#x1F4A1; offen.

**Vorschlag:** Blinken einzelner Digits oder ganzer Anzeige.

**Umsetzung:** Timer-gesteuerter Sichtbarkeits- oder Aktivierungswechsel.

### 12.3. Übergangsanimationen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Soft-Transition beim Wertwechsel.

**Umsetzung:** Interpolierte Segmenthelligkeit über mehrere Frames.

### 12.4. Formatierungsfunktionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Padding, Ausrichtung, Leading-Zeros, Dezimaltrennzeichen.

**Umsetzung:** `DisplayFormat`-Property mit Parser.

### 12.5. Datenquellenbindung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Bindings für numerische Werte mit Autoformat.

**Umsetzung:** `Value`-Converter für Zahlen/Strings.

## 13. ShapeControl

### 13.1. Zusätzliche Formen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Polygon, abgerundetes Rechteck, Pfeil, Stern.

**Umsetzung:** `ShapeModes` erweitern und Geometrie-Builder ergänzen.

### 13.2. Linienarten

**Status:** &#x1F4A1; offen.

**Vorschlag:** Gestrichelt, punktiert, benutzerdefinierte Dash-Patterns.

**Umsetzung:** Neue Properties für `DashStyle`/`DashPattern`.

### 13.3. Gradientenfüllung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Linear/Radial statt nur Vollton.

**Umsetzung:** Fill-Strategie mit Brush-Factory.

### 13.4. Interaktionsereignisse

**Status:** &#x1F4A1; offen.

**Vorschlag:** HitTest-basiertes `ShapeClicked`.

**Umsetzung:** Punkt-in-Form-Prüfung und Eventauslösung.

### 13.5. Transformationsoptionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Rotation und Skalierung.

**Umsetzung:** Matrix-Transformation vor dem Zeichnen.

## 14. TransparentLabelControl

### 14.1. Rich-Text-Light

**Status:** &#x1F4A1; offen.

**Vorschlag:** Teilformatierung (fett, kursiv, farbig) im Label.

**Umsetzung:** Segmentmodell für Textläufe und eigener Renderer.

### 14.2. Textschatten/Outline

**Status:** &#x1F4A1; offen.

**Vorschlag:** Verbesserte Lesbarkeit über komplexem Hintergrund.

**Umsetzung:** Schattierungs- und Outline-Properties.

### 14.3. AutoFit-Modi

**Status:** &#x1F4A1; offen.

**Vorschlag:** `AutoSize`, `Wrap`, `Ellipsis`, `ScaleToBounds`.

**Umsetzung:** Einheitliche Messlogik mit Modusumschaltung.

### 14.4. Drehung/Transformation

**Status:** &#x1F4A1; offen.

**Vorschlag:** Textrotation (z. B. 90°/270°).

**Umsetzung:** Graphics-Transformation vor Textausgabe.

### 14.5. Hintergrundprobe für adaptive Farbe

**Status:** &#x1F4A1; offen.

**Vorschlag:** Automatische Schriftfarbe abhängig vom Hintergrund.

**Umsetzung:** Luminanzmessung aus Parent-Renderbereich.

## 15. WizardControl

### 15.1. Bedingte Seitenflüsse

**Status:** &#x1F4A1; offen.

**Vorschlag:** Verzweigungen abhängig von Eingaben.

**Umsetzung:** Navigationsregeln als deklaratives Rule-Set.

### 15.2. Asynchrone Schrittverarbeitung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Lange Prüfungen/Operationen im Seitenwechsel unterstützen.

**Umsetzung:** Async-Events (`BeforeSwitchPagesAsync`) mit Cancel/Progress.

### 15.3. Validierungsframework pro Seite

**Status:** &#x1F4A1; offen.

**Vorschlag:** Einheitliches Interface für Seitenvalidierung.

**Umsetzung:** `IWizardPageValidation` mit Ergebnisobjekt.

### 15.4. Persistenter Wizard-State

**Status:** &#x1F4A1; offen.

**Vorschlag:** Wiederaufnahme nach Abbruch.

**Umsetzung:** Serialisierung von Seitenindex + Eingabedaten.

### 15.5. Lokalisierungsunterstützung ausbauen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Ressourcenbasierte Texte für Buttons und Seitenelemente.

**Umsetzung:** ResourceManager-Integration und Laufzeitwechsel der Kultur.
