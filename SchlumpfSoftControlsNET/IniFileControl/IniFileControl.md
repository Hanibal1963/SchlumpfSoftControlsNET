# IniFileControl

Ein Set von Controls zum Verwalten und Bearbeiten von INI-Dateien.

Das Set beinhaltet die folgenden Controls:

- **IniFile**: Eine Komponente zum Laden und Bearbeiten von INI-Dateien.
- **ContentView**: Ein Control zum Anzeigen des Inhalts einer INI-Datei.
- **CommentEdit**: Ein Control zum Bearbeiten des Datei- oder Abschnittskommentars.
- **ListEdit**: Ein Control zum Auswählen, Hinzufügen, Umbenennen oder Löschen von Abschnitten oder Einträgen.
- **EntryValueEdit**: Ein Control zum Bearbeiten des Wertes eines Eintrags.

## 1. Konstruktoren

- `IniFile.New()`: Initialisiert die Komponente und ihren Anfangszustand.
- `ContentView.New()`: Initialisiert das Control und übernimmt den initialen Titel.
- `CommentEdit.New()`: Initialisiert das Control und setzt den Startzustand.
- `ListEdit.New()`: Initialisiert das Control und übernimmt den Starttitel.
- `EntryValueEdit.New()`: Initialisiert das Control und übernimmt den Starttitel.

---

## 2. Ereignisse

- `IniFile.FileContentChanged`: Wird ausgelöst, wenn sich der Dateiinhalt geändert hat.
- `IniFile.StructureChanged(sender, e As IniStructureChangedEventArgs)`: Meldet hinzugefügte, umbenannte oder gelöschte Abschnitte und Einträge nach `FileContentChanged`; Einzelheiten zur Reihenfolge und zu Fehlerfällen stehen in Abschnitt 6.
- `IniFile.SectionNameExist`: Wird ausgelöst, wenn ein Abschnittsname bereits vorhanden ist.
- `IniFile.EntryNameExist`: Wird ausgelöst, wenn ein Eintragsname bereits vorhanden ist.
- `CommentEdit.CommentChanged`: Wird ausgelöst, wenn der bearbeitete Kommentar übernommen wurde.
- `ListEdit.ItemAdd`: Wird ausgelöst, wenn ein neuer Eintrag angefordert wurde.
- `ListEdit.ItemRename`: Wird ausgelöst, wenn ein Eintrag umbenannt werden soll.
- `ListEdit.ItemRemove`: Wird ausgelöst, wenn ein Eintrag gelöscht werden soll.
- `ListEdit.SelectedItemChanged`: Wird ausgelöst, wenn sich die Auswahl geändert hat.
- `EntryValueEdit.ValueChanged`: Wird ausgelöst, wenn ein bearbeiteter Wert übernommen wurde.

---

## 3. Eigenschaften

- `IniFile.FileSaved`: Gibt an, ob der aktuelle Zustand bereits gespeichert wurde.
- `IniFile.ParseWarnings As String()`: Unabhängige Kopie der Warnungen der letzten Analyse mit einbasierten Zeilennummern; zunächst leer und bei erfolgreichem Laden oder `CreateNewFile` ersetzt.
- `IniFile.CommentPrefix`: Gibt das Präfixzeichen für Kommentare zurück oder legt es fest.
- `IniFile.FileName`: Gibt den aktuellen Dateinamen zurück oder legt ihn fest.
- `IniFile.FilePath`: Gibt den Pfad zur INI-Datei zurück oder legt ihn fest.
- `IniFile.AutoSave`: Legt fest, ob Änderungen automatisch gespeichert werden.
- `ContentView.TitelText`: Gibt den Titeltext der GroupBox zurück oder legt ihn fest.
- `ContentView.Lines`: Gibt den angezeigten Inhalt als Zeilenarray zurück oder legt ihn fest.
- `CommentEdit.TitelText`: Gibt den Titeltext der GroupBox zurück oder legt ihn fest.
- `CommentEdit.Comment`: Gibt den Kommentar als Zeilenarray zurück oder legt ihn fest.
- `CommentEdit.SectionName`: Gibt den Namen des aktuell bearbeiteten Abschnitts zurück oder legt ihn fest.
- `ListEdit.TitelText`: Gibt den Titeltext der GroupBox zurück oder legt ihn fest.
- `ListEdit.ListItems`: Gibt die anzuzeigenden Listeneinträge zurück oder ersetzt diese.
- `ListEdit.SelectedElement`: Gibt das aktuell ausgewählte Element zurück.
- `EntryValueEdit.TitelText`: Gibt den Titeltext der GroupBox zurück oder legt ihn fest.
- `EntryValueEdit.SelectedSection`: Gibt den aktuell ausgewählten Abschnitt zurück oder legt ihn fest.
- `EntryValueEdit.SelectedEntry`: Gibt den aktuell ausgewählten Eintrag zurück oder legt ihn fest.
- `EntryValueEdit.Value`: Gibt den aktuell bearbeiteten Eintragswert zurück oder legt ihn fest.

---

## 4. Funktionen

- `IniFile.CreateNewFile()`: Erzeugt eine neue INI-Datei mit Beispielinhalt.

- `IniFile.CreateNewFile(CommentPrefix As Char)`: Erzeugt eine neue INI-Datei mit Beispielinhalt und definierbarem Kommentar-Präfix.

- `IniFile.LoadFile(FilePathAndName As String)`: Lädt eine INI-Datei über den vollständigen Pfad.

- `IniFile.LoadFile()`: Lädt die Datei aus `FilePath` und `FileName`.

- `IniFile.SaveFileAs(FilePathAndName As String)`: Speichert den aktuellen Inhalt unter einem vollständigen Zielpfad.

- `IniFile.SaveFile()`: Speichert den aktuellen Inhalt nach `FilePath` und `FileName`.

- `IniFile.GetFileContent() As String()`: Gibt den aktuellen Dateiinhalt als Zeilenarray zurück.

- `IniFile.IsSectionDirty(sectionName As String) As Boolean`: Gibt an, ob der Abschnittsname seit der letzten erfolgreichen Analyse oder Speicherung durch eine Änderung betroffen war; `Nothing` löst `ArgumentNullException` aus.

- `IniFile.IsEntryDirty(sectionName As String, entryName As String) As Boolean`: Gibt an, ob der Eintragsname im Abschnitt seit der letzten erfolgreichen Analyse oder Speicherung betroffen war; `Nothing` als Name löst `ArgumentNullException` aus.

- `IniFile.GetFileComment() As String()`: Gibt die Kommentarzeilen im Dateikopf zurück.

- `IniFile.SetFileComment(CommentLines() As String)`: Ersetzt den Dateikopf-Kommentar vollständig.

- `IniFile.GetSectionNames() As String()`: Gibt alle Abschnittsnamen zurück.

- `IniFile.GetEntryNames(SectionName As String) As String()`: Gibt alle Eintragsnamen eines Abschnitts zurück.

- `IniFile.AddSection(Name As String)`: Fügt einen neuen Abschnitt hinzu.

- `IniFile.AddEntry(Section As String, Name As String)`: Fügt einen neuen Eintrag in einem Abschnitt hinzu.

- `IniFile.RenameSection(OldName As String, NewName As String)`: Benennt einen Abschnitt um.

- `IniFile.RenameEntry(Section As String, OldName As String, NewName As String)`: Benennt einen Eintrag um.

- `IniFile.DeleteSection(Name As String)`: Löscht einen Abschnitt samt zugehörigem Kommentar.

- `IniFile.DeleteEntry(Section As String, Entry As String)`: Löscht einen Eintrag aus einem Abschnitt.

- `IniFile.GetSectionComment(SectionName As String) As String()`: Gibt die Kommentarzeilen eines Abschnitts zurück.

- `IniFile.GetEntryValue(Section As String, Entry As String) As String`: Gibt den Wert eines Eintrags zurück.

- `IniFile.SetSectionComment(Name As String, CommentLines() As String)`: Ersetzt den Kommentar eines Abschnitts vollständig.

- `IniFile.SetEntryValue(Section As String, Entry As String, Value As String)`: Setzt den Wert eines Eintrags.

---

## 5. Hilfstypen/Strukturen

- `IniFile`: Kernkomponente für Laden, Speichern und Bearbeiten von INI-Dateien.
- `IniStructureChangedEventArgs`: Unveränderliche Ereignisdaten mit `Action`, `ElementType`, `SectionName`, `OldName` und `NewName`. Die Komponente erzeugt die Ereignisdaten; es gibt keinen öffentlichen Konstruktor. Bei Abschnittsänderungen ist `SectionName` `Nothing`, beim Hinzufügen `OldName` und beim Löschen `NewName`.
- `IniStructureChangeAction`: `Added`, `Renamed` oder `Deleted`.
- `IniStructureElementType`: `Section` oder `Entry`.
- `ContentView`: Anzeige-Control für den aktuellen INI-Inhalt.
- `CommentEdit`: Editor-Control für Datei- und Abschnittskommentare.
- `ListEdit`: Editor-Control für Abschnitte und Einträge.
- `EntryValueEdit`: Editor-Control für Eintragswerte.
- `CommentEditEventArgs`: Enthält Abschnitt und Kommentar.
- `EntryValueEditEventArgs`: Enthält Abschnitt, Eintrag und neuen Wert.
- `ListEditAddEventArgs`, `ListEditRemoveEventArgs`, `ListEditRenameEventArgs` und `ListEditSelectedElementChangedEventArgs`: Enthalten die jeweiligen Werte der Listenereignisse.

---

## 6. Hinweise

- Die Dokumentation fasst mehrere öffentliche Controls des IniFile-Sets in einer Datei zusammen.

- Das interne, von Windows Forms unabhängige `IniFileCore` hält das Datenmodell und übernimmt Parsing, Serialisierung und Dateizugriff. `IniFile` bleibt die öffentliche Komponentenoberfläche; die bestehenden Meldungsdialoge bei fehlender Auswahl bleiben dort erhalten. Die UI-Controls sind nicht direkt an den Core gekoppelt.

- Beim Laden werden BOM-markierte Unicode-Dateien erkannt; ohne BOM wird UTF-8 verwendet. Das bestehende Speicherverhalten verwendet UTF-8 und übernimmt die Eingabekodierung nicht. Das BOM-Verhalten beim Schreiben hängt vom Zielframework ab.

- Leerzeilen werden ignoriert. Backslashes und weitere `=` im Wert bleiben unverändert; es findet keine Escape-Auswertung statt. Abschnitts- und Eintragsnamen werden wie bisher ohne Unterscheidung nach Kultur, aber mit Beachtung der Groß-/Kleinschreibung verglichen. Bei doppelten Einträgen bleibt der erste Wert erhalten; doppelte Abschnitte werden zusammengeführt. Ungültige Zeilen und Duplikate werden in `ParseWarnings` gemeldet. Nach einer ungültigen Abschnittszeile werden Einträge bis zum nächsten gültigen Abschnitt ignoriert und gemeldet.

- Der geladene Zeilenpuffer bleibt zunächst unverändert. Ein direktes `SaveFile()` schreibt daher auch ignorierte oder doppelte Zeilen; nach einer Modelländerung wird der Inhalt aus dem analysierten Modell neu erzeugt und solche Zeilen gehen verloren.

- Die Änderungsmarkierungen erfassen betroffene Namen, nicht den Vergleich mit früheren Werten: Auch das erneute Setzen desselben Werts markiert den Eintrag. Einträge markieren auch ihren Abschnitt; Änderungen am Abschnittskommentar markieren nur den Abschnitt. Beim Umbenennen sind alte und neue Namen, beim Löschen auch die betroffenen Eintragsnamen markiert. `CreateNewFile` markiert alle erzeugten Abschnitte und Einträge; erfolgreiches Laden oder Speichern setzt die Markierungen zurück. Ein fehlgeschlagenes Speichern erhält sie. Änderungen am Dateikommentar betreffen keinen Abschnitt. Direktes Verändern des von `GetFileContent()` gelieferten Arrays wird nicht verfolgt.

- `AutoSave` bleibt unmittelbar und synchron. Gespeichert wird über eine neue temporäre Datei im Zielverzeichnis und anschließendes Ersetzen eines vorhandenen Ziels beziehungsweise Umbenennen für ein neues Ziel. Das erfordert ein Dateisystem, das diese Operationen unterstützt; Fehler werden weitergegeben. Der atomische Dateiaustausch garantiert keine dauerhafte Speicherung bei Stromausfall und kann gegenüber direktem Überschreiben andere Anforderungen an Verzeichnisrechte und Dateifreigaben haben.

- Für erfolgreiche Add-, Rename- und Delete-Aufrufe wird nach dem bisherigen `FileContentChanged` synchron `StructureChanged` ausgelöst. Bei `AutoSave` erfolgt das nach erfolgreichem Speichern. Konflikte und Löschungen nicht vorhandener Elemente erzeugen kein `StructureChanged`; die bisherigen Konflikt- und Inhaltsereignisse bleiben unverändert. Laden, Speichern und Wert- oder Kommentaränderungen erzeugen kein Strukturereignis. Ausnahmen beim Speichern oder in einem vorherigen Handler verhindern das spätere Strukturereignis; Handlerausnahmen werden weitergegeben und vorgenommene Änderungen nicht zurückgerollt. Verschachtelte Änderungen in Handlern können die Ereignisfolge verschachteln. `ListEdit`-Ereignisse melden weiterhin Benutzeranfragen und nicht notwendigerweise durchgeführte Änderungen.

---

## 7. geplante Optimierungen

### 7.1. Zielbild

Konsistente, robuste INI-Verarbeitung und reaktive UI-Teilcontrols.

---

### 7.2. Datenmodell von UI trennen

**Status:** &#x2705; Umgesetzt:

Das interne Datenmodell sowie Parsing, Serialisierung und Dateizugriff liegen im darstellungsunabhängigen Core. Die öffentliche Komponente und die Präsentationscontrols behalten ihre bisherigen Schnittstellen.

**Nutzen:** Bessere Testbarkeit und geringere Kopplung.

---

### 7.3. Parser robuster machen

**Status:** &#x2705; Umgesetzt:

Warnungen mit Zeilennummern melden ungültige Zeilen und Duplikate. Die Regeln für doppelte Schlüssel, literale Backslashes und Kodierungen sind in Abschnitt 6 beschrieben.

**Nutzen:** Stabileres Verhalten bei realen INI-Varianten.

---

### 7.4. Änderungsverfolgung verbessern

**Status:** &#x2705; Umgesetzt:

Abschnitts- und Eintragsänderungen werden bis zum erfolgreichen Laden oder Speichern verfolgt; die Speicherung erfolgt über einen atomischen Dateiaustausch. Das Entprellen von `AutoSave` wurde auf Wunsch aus dem Umfang genommen.

**Nutzen:** Weniger I/O-Spitzen, geringeres Datenverlustrisiko.

---

### 7.5. Eventmodell konsolidieren

**Status:** &#x2705; Umgesetzt:

`IniFile.StructureChanged` verwendet gemeinsame Ereignisdaten für Add-, Rename- und Delete-Operationen an Abschnitten und Einträgen. Bestehende Ereignisse bleiben erhalten; Reihenfolge und Fehlerfälle stehen in Abschnitt 6.

**Nutzen:** Einfachere Anbindung im Host-Code.

---

### 7.6. Performance bei großen Dateien

**Status:** &#x2705; Umgesetzt:

Abschnitte, Einträge und Abschnittskommentare werden bereits in Dictionaries verwaltet. Die gezielte Abfrage verwendet Dictionary-Zugriffe; die Auflistungs- und Kommentarabfragen kopieren weiterhin die zurückgegebenen Elemente. Eine zusätzliche Lookup-Struktur ist dafür nicht erforderlich. Ein messbarer Geschwindigkeitsgewinn gegenüber einer früheren Implementierung wurde nicht nachgewiesen.

**Nutzen:** Spürbar schneller bei großen INI-Dateien.

---

### 7.7. Empfohlene Reihenfolge

Keine offenen Optimierungspunkte.

---

## 8. geplante Erweiterungen

### 8.1. Schema-/Validierungsregeln

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optionales INI-Schema (Pflichtsektionen, Pflichtkeys, Datentypen).

**Umsetzung:** Validierungs-Engine mit Ergebnisobjekt (Fehler/Warnungen).

---

### 8.2. Include- und Merge-Unterstützung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Mehrere INI-Dateien zusammenführen (`include=`-Konzept).

**Umsetzung:** Resolver mit Prioritätsregeln und Konfliktstrategie.

---

### 8.3. Historie und Undo/Redo

**Status:** &#x1F4A1; offen.

**Vorschlag:** Änderungsverlauf für Abschnitt/Eintrag.

**Umsetzung:** Kommandomodell über Add/Rename/Delete/SetValue.

---

### 8.4. Vergleichsansicht

**Status:** &#x1F4A1; offen.

**Vorschlag:** Zwei INI-Dateien gegenüberstellen.

**Umsetzung:** Diff-API plus optionale Visualisierung in `ContentView`.

---

### 8.5. Erweiterte Suche

**Status:** &#x1F4A1; offen.

**Vorschlag:** Volltext- und strukturierte Suche über Schlüssel/Werte/Kommentare.

**Umsetzung:** Indizierung beim Laden, Filter-API für UI-Controls.

---

### 8.6. Empfohlene Reihenfolge

1. Schema-/Validierungsregeln
2. Include- und Merge-Unterstützung
3. Historie und Undo/Redo
4. Vergleichsansicht
5. Erweiterte Suche
