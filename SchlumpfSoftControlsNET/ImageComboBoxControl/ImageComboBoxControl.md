# ImageComboBoxControl

Eine erweiterte ComboBox mit Symbolen.

Anregungen zu diesem Control stammen unter anderem aus folgenden Webseiten:

- [Bildsymbol im Eingabefeld der ComboBox anzeigen](https://www.vbarchiv.net/tipps/tipp_1948-bildsymbol-im-eingabefeld-der-combobox-anzeigen.html)

- [ComboBox mit Icons](https://www.vbarchiv.net/forum/read.php?id=22&t=96156&i=96156&v=f)

- [Combo-/ListBox mit ItemData-Eigenschaft erweitern](https://www.vbarchiv.net/tipps/tipp_1468-combo-listbox-mit-itemdata-eigenschaft-erweitern-net.html)

- [How to Display Images in ComboBox in 5 Minutes](https://web.archive.org/web/20120222054732/<http://www.codeproject.com/Articles/106467/How-to-Display-Images-in-ComboBox-in-5-Minutes>)

- [Image ComboBox Control](https://web.archive.org/web/20250819110747/<https://www.codeproject.com/Articles/10670/Image-ComboBox-Control>)

## 1. Konstruktoren

- `ImageComboBox.New()`: Initialisiert eine neue Instanz der Klasse `ImageComboBox`.

- `ImageComboBoxItem.New()`: Initialisiert eine neue Instanz der Klasse `ImageComboBoxItem`.

- `ImageComboBoxItem.New(value As String)`: Initialisiert eine neue Instanz der Klasse `ImageComboBoxItem` mit einem Textwert.

- `ImageComboBoxItem.New(value As String, image As System.Drawing.Image)`: Initialisiert eine neue Instanz der Klasse `ImageComboBoxItem` mit Textwert und Bild.

- `ImageComboBoxCollectionEditor.New()`: Initialisiert eine neue Instanz der Klasse `ImageComboBoxCollectionEditor`.

---

## 2. Ereignisse

- `ImageComboBox`: Keine öffentlichen, spezifischen Ereignisse im Control dokumentiert.

- `ImageComboBoxItem`: Keine öffentlichen Ereignisse dokumentiert.

- `ImageComboBoxCollection.UpdateItems`: Tritt auf, wenn sich die Elemente der Kollektion geändert haben.

- `ImageComboBoxCollectionEditor`: Keine öffentlichen Ereignisse dokumentiert.

---

## 3. Eigenschaften

- `ImageComboBox.Items`: Ruft die Elemente der ComboBox ab.

- `ImageComboBox.Elements`: Ruft die designbare Elementekollektion der ComboBox ab.

- `ImageComboBox.ImageCacheEnabled As Boolean`: Aktiviert die Wiederverwendung skalierter Vorschaubilder. Standardwert ist `False`.

- `ImageComboBox.ShowMissingImagePlaceholder As Boolean`: Zeigt bei `Image = Nothing` einen neutralen Platzhalter an. Standardwert ist `False`; ohne Platzhalter wird kein Bildbereich reserviert.

- `ImageComboBox.DisposeItemImages As Boolean`: Gibt bei `True` die zum Zeitpunkt von `Dispose()` aktuell zugewiesenen Elementbilder frei. Der Standardwert `False` belässt sie beim Aufrufer. Bei `True` dürfen die Bilder nicht anderweitig benötigt werden; gemeinsam mehrfach zugewiesene Bildreferenzen werden vom Control nur einmal freigegeben.

- `ImageComboBoxItem.Value`: Ruft den anzuzeigenden Textwert des Elements ab oder legt ihn fest.

- `ImageComboBoxItem.Image`: Ruft das dem Element zugeordnete Bild ab oder legt es fest.

- `ImageComboBoxCollection.ItemsBase`: Ruft die zugrunde liegende `System.Windows.Forms.ComboBox.ObjectCollection` ab oder legt sie fest.

- `ImageComboBoxCollection.Count`: Gibt die Anzahl der Elemente zurück.

- `ImageComboBoxCollection.IsReadOnly`: Gibt an, ob die Kollektion schreibgeschützt ist.

- `ImageComboBoxCollection.Item(index As Integer)`: Ruft das `ImageComboBoxItem` am angegebenen Index ab oder legt es fest.

- `ImageComboBoxCollectionEditor`: Keine öffentlichen oder geschützten Eigenschaften dokumentiert.

- `ImageComboBoxCollection.ItemsBase` kann auch auf `Nothing` gesetzt werden. Bei Zuweisung einer Sammlung wird diese aus `Elements` aufgebaut; bei einem Fehler wird ihre Wiederherstellung versucht. Schlagen Änderung und Wiederherstellung fehl, enthält eine `AggregateException` beide Fehler.

---

## 4. Funktionen

- `ImageComboBox.CreateControlsInstance() As ControlCollection` (geschützt): Erstellt die Steuerelementsammlung und stellt sicher, dass die Elementekollektion initialisiert ist.

- `ImageComboBox.ClearImageCache()`: Gibt eigene Vorschaubilder frei und fordert eine erneute Darstellung an. Nach Änderungen an Pixeln oder Animationsframes eines bereits zugewiesenen Bildes muss die Anwendung diese Methode aufrufen, wenn der Cache aktiviert ist.

- `ImageComboBoxItem.ToString() As String`: Gibt den Textwert des Elements zurück.

- `ImageComboBoxItem.Dispose()`: Gibt das dem Element zugeordnete Bild frei.

- `ImageComboBoxCollection.Add(value As ImageComboBoxItem) As Integer`: Fügt der Kollektion ein Element hinzu und gibt den Index zurück.

- `ImageComboBoxCollection.IndexOf(value As ImageComboBoxItem) As Integer`: Ermittelt den Index eines bestimmten Elements in der Kollektion.

- `ImageComboBoxCollection.Insert(index As Integer, value As ImageComboBoxItem)`: Fügt ein Element an der angegebenen Position in die Kollektion ein.

- `ImageComboBoxCollection.Remove(value As ImageComboBoxItem) As Boolean`: Entfernt das angegebene Element und gibt an, ob es entfernt wurde.

- `ImageComboBoxCollection.RemoveAt(index As Integer)`: Entfernt das Element am angegebenen Index.

- `ImageComboBoxCollection.Clear()`: Entfernt alle Elemente aus der Kollektion.

- `ImageComboBoxCollection.Contains(value As ImageComboBoxItem) As Boolean`: Prüft, ob ein bestimmtes Element in der Kollektion enthalten ist.

- `ImageComboBoxCollection.CopyTo(array() As ImageComboBoxItem, arrayIndex As Integer)`: Kopiert die Elemente ab dem angegebenen Arrayindex.

- `ImageComboBoxCollection.BeginUpdate()`: Beginnt einen verschachtelbaren Abschnitt, in dem Änderungen unmittelbar erfolgen, aber `UpdateItems` gebündelt wird.

- `ImageComboBoxCollection.EndUpdate()`: Beendet einen solchen Abschnitt. Beim äußersten Abschluss wird nach mindestens einer Änderung ein Ereignis ausgelöst. Ohne passendes `BeginUpdate` wird `InvalidOperationException` ausgelöst. Ein Handlerfehler beim Abschluss setzt die Änderungen nicht zurück; Stapelupdates sind keine Transaktionen.

- `ImageComboBoxCollectionEditor.CreateCollectionItemType() As Type` (geschützt): Gibt den Typ der bearbeitbaren Sammlungselemente zurück.

- `ImageComboBoxCollectionEditor.CreateNewItemTypes() As Type()` (geschützt): Gibt die im Collection-Editor zulässigen neuen Elementtypen zurück.

---

## 5. Hilfstypen/Strukturen

- `ImageComboBoxItem`: Datenträger für Textwert und optionales Bild.

- `ImageComboBoxCollection`: Verwaltungsklasse für `ImageComboBoxItem`-Elemente.

- `ImageComboBoxCollectionEditor`: Design-Time-Editor für die Elementekollektion.

---

## 6. Hinweise

- Die Dokumentation fasst mehrere öffentliche Typen (`ImageComboBox`, `ImageComboBoxItem`, `ImageComboBoxCollection`, `ImageComboBoxCollectionEditor`) in einer Datei zusammen.

- Die Eintragshöhe richtet sich nach `ItemHeight`, das standardmäßig von der Schrift abhängt und auch ausdrücklich gesetzt werden kann. Bilder werden darin quadratisch skaliert; ihre Originalgröße verändert die Höhe nicht. Bei begrenztem Platz wird Text einzeilig mit Auslassungspunkten dargestellt. Bei `RightToLeft.Yes` steht das Bild rechts; die Textfarbe folgt dem Zeichenereignis, einschließlich ausgewählter Einträge.

- Der optionale Bildcache berücksichtigt Bildreferenz, Zielgröße, DPI und Zeichenqualität. Er enthält höchstens 64 Vorschaubilder und ungefähr 8 MiB Pixeldaten; größere Bilder werden direkt gezeichnet. Sammlungsänderungen, ein Austausch der Bildreferenz und die Freigabe des Elements verwerfen den Cache. Änderungen innerhalb einer vorhandenen Bitmap und Animationsframes sind nicht automatisch erkennbar: Dafür ist `ClearImageCache()` nötig. Der Cache kann die Darstellung gegenüber direkter Skalierung verändern. Zugriff und Cacheverwaltung erfolgen auf dem UI-Thread. Nur die vom Control erzeugten Vorschaubilder werden vom Cache freigegeben; das bestehende `ImageComboBoxItem.Dispose()` gibt weiterhin sein zugewiesenes Bild frei.

- Mit `DisposeItemImages = True` übernimmt das Control ausschließlich die beim eigenen `Dispose()` noch zugewiesenen Bilder. Vorher entfernte oder ersetzte Bilder bleiben in der Verantwortung des Aufrufers. Das Control entsorgt keine `ImageComboBoxItem`-Instanzen; deren eigenes `Dispose()` gibt weiterhin das jeweils zugewiesene Bild frei. Werden Bilder oder Elemente an anderer Stelle verwendet, muss der Aufrufer deren Lebensdauer entsprechend koordinieren.

- Änderungen an `Elements` beziehungsweise am verdeckten `Items` werden auch über `IList` mit der gebundenen Basissammlung synchronisiert. `Nothing` und Elemente eines falschen Typs werden abgewiesen. Direkte Änderungen an den geerbten `ComboBox.Items` sind nicht unterstützt; erkannte Abweichungen werden bei der nächsten Änderung gemeldet. Sortierung und Datenbindung des Controls sind für diese Synchronisierung nicht unterstützt. Der Austausch der WinForms-Basissammlung wird erkannt; für die Wiederherstellung muss eine passende Basissammlung erneut zugewiesen werden.

- Während einer Synchronisierung oder Benachrichtigung sind erneute Sammlungsänderungen nicht zulässig. Bei Einzeländerungen wird nach einem Fehler einschließlich eines `UpdateItems`-Handlerfehlers die Wiederherstellung versucht. Falls auch sie fehlschlägt, meldet `AggregateException` beide Fehler und weitere Änderungen werden bis zur erneuten Zuweisung von `ItemsBase` abgewiesen. Externe Nebenwirkungen von Handlern können nicht zurückgesetzt werden.

---

## 7. geplante Optimierungen

### 7.1. Zielbild

Schnelle Darstellung vieler Einträge mit konsistenter Bildqualität.

---

### 7.2. Draw-/Measure-Logik vereinheitlichen

**Status:** &#x2705; Umgesetzt.

Messung und Darstellung verwenden dasselbe einzeilige Textformat. Die bestehende, schriftabhängige beziehungsweise explizit gesetzte `ItemHeight` bleibt maßgeblich; Bilder werden passend skaliert. Text und Bild werden auf den verfügbaren Eintragsbereich begrenzt; die Darstellung berücksichtigt auch rechtsläufige Anordnung.

**Nutzen:** Vorhersagbares Layout bei unterschiedlichen DPI.

---

### 7.3. Bildhandling optimieren

**Status:** &#x2705; Umgesetzt.

Ein begrenzter, optionaler Cache hält skalierte Vorschaubilder unter anderem getrennt nach DPI vor. Für fehlende Bilder kann ein neutraler Platzhalter aktiviert werden; beide Optionen sind standardmäßig deaktiviert. Details zur Freigabe und zu veränderbaren Bildern stehen in Abschnitt 6.

**Nutzen:** Weniger Rendering-Artefakte und bessere Performance.

---

### 7.4. Collectionsynchronisation härten

**Status:** &#x2705; Umgesetzt.

**Nutzen:** Verhindert Inkonsistenzen im Designer und zur Laufzeit.

---

### 7.5. Ressourcenbereinigung verbessern

**Status:** &#x2705; Umgesetzt.

Die standardmäßig deaktivierte Option `DisposeItemImages` lässt das Control die aktuell zugewiesenen Bilder beim eigenen `Dispose()` freigeben. Die Grenzen der Eigentumsübernahme stehen in Abschnitt 6.

**Nutzen:** Reduziert Memory-Leaks bei dynamischen Bildern.

---

### 7.6. Keyboard/Accessibility optimieren

**Status:** &#x2705; Umgesetzt:

Die native Tastaturnavigation mit Pfeiltasten sowie Pos1 und Ende und die Auswahlereignisse sind durch Tests für .NET 8 bis 11 abgesichert. Die Tests senden Tastennachrichten direkt an das Control und ersetzen keine Prüfung mit tatsächlicher Tastatureingabe oder Screenreader.

Eintragsbezogene Accessibility-Namen und -Beschreibungen wurden nicht implementiert. Der untersuchte Provider ist ein isolierter Prototyp und nicht Bestandteil des Controls.

**Nutzen:** Die Tastaturnavigation und Auswahlereignisse sind durch Tests abgesichert.

---

### 7.7. Empfohlene Reihenfolge

Keine offenen Optimierungspunkte.

---

## 8. geplante Erweiterungen

### 8.1. Datenbindung verbessern

**Status:** &#x1F4A1; offen.

**Vorschlag:** Starke Binding-Unterstützung (`DataSource`, `DisplayMember`, `ValueMember`) mit Bildzuordnung.

**Umsetzung:** Interne Mapping-Schicht zwischen Datenobjekt und `ImageComboBoxItem`.

---

### 8.2. Async-Bildladen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Bilder aus Pfad/URL asynchron laden.

**Umsetzung:** Platzhalterbild, CancellationToken und Cache.

---

### 8.3. Gruppierte Einträge

**Status:** &#x1F4A1; offen.

**Vorschlag:** Kategorien/Separatoren in Dropdownliste.

**Umsetzung:** Virtuelle Gruppeneinträge mit eigener Zeichenlogik.

---

### 8.4. AutoComplete mit Symbolen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Symbolunterstützte Vorschlagsliste beim Tippen.

**Umsetzung:** Benutzerdefiniertes Popup mit gefilterten Items.

---

### 8.5. Theme-Unterstützung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Light/Dark-Renderingprofile.

**Umsetzung:** Theme-Objekt für Farben, Padding und Highlight.

---

### 8.6. Empfohlene Reihenfolge

1. Datenbindung verbessern
2. Async-Bildladen
3. Gruppierte Einträge
4. AutoComplete mit Symbolen
5. Theme-Unterstützung
