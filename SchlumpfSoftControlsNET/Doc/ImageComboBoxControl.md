# ImageComboBoxControl

Eine erweiterte ComboBox mit Symbolen.

Anregungen zu diesem Control stammen unter anderem aus folgenden Webseiten:

- [Bildsymbol im Eingabefeld der ComboBox anzeigen](https://www.vbarchiv.net/tipps/tipp_1948-bildsymbol-im-eingabefeld-der-combobox-anzeigen.html)
- [ComboBox mit Icons](https://www.vbarchiv.net/forum/read.php?id=22&t=96156&i=96156&v=f)
- [Combo-/ListBox mit ItemData-Eigenschaft erweitern](https://www.vbarchiv.net/tipps/tipp_1468-combo-listbox-mit-itemdata-eigenschaft-erweitern-net.html)
- [How to Display Images in ComboBox in 5 Minutes](https://web.archive.org/web/20120222054732/<http://www.codeproject.com/Articles/106467/How-to-Display-Images-in-ComboBox-in-5-Minutes>)
- [Image ComboBox Control](https://web.archive.org/web/20250819110747/<https://www.codeproject.com/Articles/10670/Image-ComboBox-Control>)

## 1. Konstruktoren

- `ImageComboBox.New()`: Initialisiert eine nicht editierbare Auswahlliste mit `DrawMode.OwnerDrawVariable`.
- `ImageComboBox.ImageComboBoxItem.New()`: Erstellt ein Element mit leerem Text und einem neuen Bild der Größe 1 × 1 Pixel.
- `ImageComboBox.ImageComboBoxItem.New(value As String)`: Erstellt ein Element mit dem angegebenen Text und einem neuen Bild der Größe 1 × 1 Pixel. `Nothing` ist als Text zulässig und wird leer dargestellt.
- `ImageComboBox.ImageComboBoxItem.New(value As String, image As System.Drawing.Image)`: Übernimmt Text und Bildreferenz; beide dürfen `Nothing` sein. Bei `image = Nothing` wird kein Standardbild erzeugt.
- `ImageComboBox.ImageComboBoxCollection(Of TComboBoxItem).New()`: Erstellt eine leere Sammlung ohne gebundene Basissammlung. `TComboBoxItem` muss `ImageComboBoxItem` oder ein davon abgeleiteter Typ sein.
- `ImageComboBox.ImageComboBoxCollectionEditor.New()`: Erstellt den Collection-Editor für Elemente vom Typ `ImageComboBoxItem`.

---

## 2. Ereignisse

- `ImageComboBox`: Keine öffentlichen, spezifischen Ereignisse im Control dokumentiert.
- `ImageComboBoxItem`: Keine öffentlichen Ereignisse dokumentiert.
- `ImageComboBoxCollection.UpdateItems`: Tritt auf, wenn sich die Elemente der Kollektion geändert haben.
- `ImageComboBoxCollectionEditor`: Keine öffentlichen Ereignisse dokumentiert.

---

## 3. Eigenschaften

- `ImageComboBox.Items`: Ruft dieselbe Kollektion wie `Elements` ab. Die Eigenschaft verdeckt `ComboBox.Items` und wird im Designer nicht angezeigt.
- `ImageComboBox.Elements As ImageComboBox.ImageComboBoxCollection(Of ImageComboBox.ImageComboBoxItem)`: Ruft die designbare Elementkollektion der ComboBox ab.
- `ImageComboBox.ImageCacheEnabled As Boolean`: Aktiviert die Wiederverwendung skalierter Vorschaubilder. Standardwert ist `False`.
- `ImageComboBox.ShowMissingImagePlaceholder As Boolean`: Zeigt bei `Image = Nothing` einen neutralen Platzhalter an. Standardwert ist `False`; ohne Platzhalter wird kein Bildbereich reserviert.
- `ImageComboBox.DisposeItemImages As Boolean`: Gibt bei `True` die zum Zeitpunkt von `Dispose()` aktuell zugewiesenen Elementbilder frei. Der Standardwert `False` belässt sie beim Aufrufer. Bei `True` dürfen die Bilder nicht anderweitig benötigt werden; gemeinsam mehrfach zugewiesene Bildreferenzen werden vom Control nur einmal freigegeben.
- `ImageComboBoxItem.Value As String`: Ruft den anzuzeigenden Textwert ab oder legt ihn fest. `Nothing` wird wie ein leerer Text dargestellt.
- `ImageComboBoxItem.Image As System.Drawing.Image`: Ruft die Bildreferenz ab oder legt sie fest. `Nothing` ist zulässig; ein beim Ersetzen bisher zugewiesenes Bild wird nicht automatisch freigegeben.
- `ImageComboBoxCollection.ItemsBase`: Ruft die zugrunde liegende `System.Windows.Forms.ComboBox.ObjectCollection` ab oder legt sie fest.
- `ImageComboBoxCollection.Count`: Gibt die Anzahl der Elemente zurück.
- `ImageComboBoxCollection.IsReadOnly`: Gibt an, ob die Kollektion schreibgeschützt ist.
- `ImageComboBoxCollection.Item(index As Integer) As TComboBoxItem`: Ruft das Element am nullbasierten Index ab oder ersetzt es. Ein ungültiger Index löst `ArgumentOutOfRangeException` aus; ein neues Element darf nicht `Nothing` sein.
- `ImageComboBoxCollectionEditor`: Keine öffentlichen oder geschützten Eigenschaften dokumentiert.
- `ImageComboBoxCollection.ItemsBase` kann auch auf `Nothing` gesetzt werden. Bei Zuweisung einer Sammlung wird diese aus `Elements` aufgebaut; bei einem Fehler wird ihre Wiederherstellung versucht. Schlagen Änderung und Wiederherstellung fehl, enthält eine `AggregateException` beide Fehler.

---

## 4. Funktionen

- `ImageComboBox.CreateControlsInstance() As ControlCollection` (geschützt): Erstellt die Steuerelementsammlung und stellt sicher, dass die Elementekollektion initialisiert ist.
- `ImageComboBox.ClearImageCache()`: Gibt eigene Vorschaubilder frei und fordert eine erneute Darstellung an. Nach Änderungen an Pixeln oder Animationsframes eines bereits zugewiesenen Bildes muss die Anwendung diese Methode aufrufen, wenn der Cache aktiviert ist.
- `ImageComboBoxItem.ToString() As String`: Gibt den Textwert oder bei `Nothing` eine leere Zeichenfolge zurück.
- `ImageComboBoxItem.Dispose()`: Gibt das aktuell zugewiesene Bild einmalig frei; die Lebensdauer gemeinsam verwendeter Bilder muss entsprechend koordiniert werden.
- `ImageComboBoxCollection.Add(value As TComboBoxItem) As Integer`: Fügt ein Element hinzu und gibt seinen nullbasierten Index zurück. Das Element darf nicht `Nothing` sein.
- `ImageComboBoxCollection.IndexOf(value As TComboBoxItem) As Integer`: Ermittelt den Index eines Elements oder gibt `-1` zurück, wenn es fehlt.
- `ImageComboBoxCollection.Insert(index As Integer, value As TComboBoxItem)`: Fügt ein Element an der angegebenen Position ein. Das Element darf nicht `Nothing` sein; ein ungültiger Index löst `ArgumentOutOfRangeException` aus.
- `ImageComboBoxCollection.Remove(value As TComboBoxItem) As Boolean`: Entfernt das erste passende Element und gibt an, ob es entfernt wurde.
- `ImageComboBoxCollection.RemoveAt(index As Integer)`: Entfernt das Element am angegebenen Index.
- `ImageComboBoxCollection.Clear()`: Entfernt alle Elemente aus der Kollektion.
- `ImageComboBoxCollection.Contains(value As TComboBoxItem) As Boolean`: Prüft, ob ein bestimmtes Element in der Kollektion enthalten ist.
- `ImageComboBoxCollection.CopyTo(array() As TComboBoxItem, arrayIndex As Integer)`: Kopiert die Elemente ab dem angegebenen Arrayindex.
- `ImageComboBoxCollection.BeginUpdate()`: Beginnt einen verschachtelbaren Abschnitt, in dem Änderungen unmittelbar erfolgen, aber `UpdateItems` gebündelt wird. Bei inkonsistenter Sammlung, laufender Synchronisierung oder ausgeschöpfter Verschachtelung wird `InvalidOperationException` ausgelöst.
- `ImageComboBoxCollection.EndUpdate()`: Beendet einen solchen Abschnitt. Beim äußersten Abschluss wird nach mindestens einer Änderung ein Ereignis ausgelöst. Ohne passendes `BeginUpdate` wird `InvalidOperationException` ausgelöst. Ein Handlerfehler beim Abschluss setzt die Änderungen nicht zurück; Stapelupdates sind keine Transaktionen.
- `ImageComboBoxCollectionEditor.CreateCollectionItemType() As Type` (geschützt): Gibt den Typ der bearbeitbaren Sammlungselemente zurück.
- `ImageComboBoxCollectionEditor.CreateNewItemTypes() As Type()` (geschützt): Gibt die im Collection-Editor zulässigen neuen Elementtypen zurück.

---

## 5. Hilfstypen/Strukturen

- `ImageComboBox.ImageComboBoxItem`: Im Control verschachtelter Datenträger für Text und optionales Bild.
- `ImageComboBox.ImageComboBoxCollection(Of TComboBoxItem As ImageComboBoxItem)`: Im Control verschachtelte generische Elementkollektion; implementiert `IList(Of TComboBoxItem)` und `IReadOnlyList(Of TComboBoxItem)`.
- `ImageComboBox.ImageComboBoxCollectionEditor`: Im Control verschachtelter Design-Time-Editor für die Elementkollektion.

---

## 6. Hinweise

- Der Namespace lautet `SchlumpfSoft.ControlsNET.ImageComboBoxControl`. Die Hilfstypen sind in `ImageComboBox` verschachtelt. Die Kurzformen `ImageComboBoxItem`, `ImageComboBoxCollection` und `ImageComboBoxCollectionEditor` in dieser Dokumentation beziehen sich auf diese verschachtelten Typen; die Sammlung ist immer generisch.
- Die parameterlosen und reinen Textkonstruktoren von `ImageComboBoxItem` erzeugen jeweils ein eigenes 1 × 1 Pixel großes Bild. Für einen wirklich fehlenden Bildwert den Konstruktor mit `image := Nothing` verwenden. Beim Austausch eines Bildes muss der Aufrufer dessen bisherige Referenz und Freigabe selbst verwalten.
- Die Eintragshöhe richtet sich nach `ItemHeight`, das standardmäßig von der Schrift abhängt und auch ausdrücklich gesetzt werden kann. Bilder werden darin quadratisch skaliert; ihre Originalgröße verändert die Höhe nicht. Bei begrenztem Platz wird Text einzeilig mit Auslassungspunkten dargestellt. Bei `RightToLeft.Yes` steht das Bild rechts; die Textfarbe folgt dem Zeichenereignis, einschließlich ausgewählter Einträge.
- Der optionale Bildcache berücksichtigt Bildreferenz, Zielgröße, DPI und Zeichenqualität. Er enthält höchstens 64 Vorschaubilder und ungefähr 8 MiB Pixeldaten; größere Bilder werden direkt gezeichnet. Sammlungsänderungen, ein Austausch der Bildreferenz und die Freigabe des Elements verwerfen den Cache. Änderungen innerhalb einer vorhandenen Bitmap und Animationsframes sind nicht automatisch erkennbar: Dafür ist `ClearImageCache()` nötig. Der Cache kann die Darstellung gegenüber direkter Skalierung verändern. Zugriff und Cacheverwaltung erfolgen auf dem UI-Thread. Nur die vom Control erzeugten Vorschaubilder werden vom Cache freigegeben; das bestehende `ImageComboBoxItem.Dispose()` gibt weiterhin sein zugewiesenes Bild frei.
- Mit `DisposeItemImages = True` übernimmt das Control ausschließlich die beim eigenen `Dispose()` noch zugewiesenen Bilder. Vorher entfernte oder ersetzte Bilder bleiben in der Verantwortung des Aufrufers. Das Control entsorgt keine `ImageComboBoxItem`-Instanzen; deren eigenes `Dispose()` gibt weiterhin das jeweils zugewiesene Bild frei. Werden Bilder oder Elemente an anderer Stelle verwendet, muss der Aufrufer deren Lebensdauer entsprechend koordinieren.
- Änderungen an `Elements` beziehungsweise am verdeckten `Items` werden auch über `IList` mit der gebundenen Basissammlung synchronisiert. `Nothing` und Elemente eines falschen Typs werden abgewiesen. Direkte Änderungen an den geerbten `ComboBox.Items` sind nicht unterstützt; erkannte Abweichungen werden bei der nächsten Änderung gemeldet. Sortierung und Datenbindung des Controls sind für diese Synchronisierung nicht unterstützt. Der Austausch der WinForms-Basissammlung wird erkannt; für die Wiederherstellung muss eine passende Basissammlung erneut zugewiesen werden.
- Während einer Synchronisierung oder Benachrichtigung sind erneute Sammlungsänderungen nicht zulässig. Bei Einzeländerungen wird nach einem Fehler einschließlich eines `UpdateItems`-Handlerfehlers die Wiederherstellung versucht. Falls auch sie fehlschlägt, meldet `AggregateException` beide Fehler und weitere Änderungen werden bis zur erneuten Zuweisung von `ItemsBase` abgewiesen. Externe Nebenwirkungen von Handlern können nicht zurückgesetzt werden.

---

## 7. bereits umgesetzte Optimierungen

- Messung und Darstellung verwenden ein gemeinsames einzeiliges Textformat; Text und skalierte Bilder werden auf den verfügbaren Bereich begrenzt, auch bei rechtsläufiger Anordnung.
- Ein optionaler begrenzter Cache für Vorschaubilder und ein Platzhalter für fehlende Bilder sind standardmäßig deaktiviert.
- Die Collectionsynchronisation wurde gehärtet; `DisposeItemImages` ermöglicht optional die Freigabe zugewiesener Bilder beim Entsorgen.
- Die native Tastaturnavigation und Auswahlereignisse sind für .NET 10 durch Tests abgesichert, jedoch nicht mit tatsächlicher Tastatureingabe oder Screenreader geprüft.
- Eintragsbezogene Accessibility-Namen und -Beschreibungen wurden nicht implementiert; der untersuchte Provider ist nur ein isolierter Prototyp.
- Grenzen des Bild-Caches und der Eigentumsübernahme stehen in Abschnitt 6.

---

## 8. bereits umgesetzte Erweiterungen

- Der optionale Platzhalter zeigt bei fehlendem Bild eine neutrale Markierung. Mit `Nothing` im Bildkonstruktor bleibt das Element tatsächlich bildlos:

  ```vb
  Using control As New ImageComboBox(),
        item As New ImageComboBox.ImageComboBoxItem("Ohne Bild", Nothing)
      control.ShowMissingImagePlaceholder = True
      Dim index As Integer = control.Elements.Add(item)
  End Using
  ```

- Verschachtelte Aktualisierungsabschnitte bündeln das öffentliche Ereignis `UpdateItems`. `EndUpdate` gehört auch bei einem Fehler in einen `Finally`-Block:

  ```vb
  Using control As New ImageComboBox(),
        first As New ImageComboBox.ImageComboBoxItem("Erster", Nothing),
        second As New ImageComboBox.ImageComboBoxItem("Zweiter", Nothing)
      control.Elements.BeginUpdate()
      Try
          Dim firstIndex As Integer = control.Elements.Add(first)
          Dim secondIndex As Integer = control.Elements.Add(second)
      Finally
          control.Elements.EndUpdate()
      End Try
  End Using
  ```

## 9. geplante Erweiterungen

### 9.1 Datenbindung verbessern

**Status:** &#x1F4A1; offen.

**Vorschlag:** Starke Binding-Unterstützung (`DataSource`, `DisplayMember`, `ValueMember`) mit Bildzuordnung.

**Umsetzung:** Interne Mapping-Schicht zwischen Datenobjekt und `ImageComboBoxItem`.

Die neue Zuordnung müsste mit der bestehenden Sammlungssynchronisation vereinbar sein.

1. Datenobjekte und Bildzuordnung definieren.
2. Mapping und Synchronisation implementieren und testen.

### 9.2 Async-Bildladen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Bilder aus Pfad/URL asynchron laden.

**Umsetzung:** Platzhalterbild, CancellationToken und Cache.

Die Bildzuweisung müsste auf dem UI-Thread erfolgen und bestehende Besitzregeln berücksichtigen.

1. Lade- und Abbruchvertrag festlegen.
2. Laden, UI-Aktualisierung und Ressourcenfreigabe implementieren und testen.

### 9.3 Gruppierte Einträge

**Status:** &#x1F4A1; offen.

**Vorschlag:** Kategorien/Separatoren in Dropdownliste.

**Umsetzung:** Virtuelle Gruppeneinträge mit eigener Zeichenlogik.

Gruppenköpfe dürften die Auswahl und Indizierung regulärer Einträge nicht unbeabsichtigt verändern.

1. Gruppierungs- und Auswahlverhalten definieren.
2. Darstellung und Navigation implementieren und testen.

### 9.4 AutoComplete mit Symbolen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Symbolunterstützte Vorschlagsliste beim Tippen.

**Umsetzung:** Benutzerdefiniertes Popup mit gefilterten Items.

Ein editierbarer Eingabemodus würde das bisherige `DropDownList`-Verhalten erweitern.

1. Eingabe- und Filterverhalten festlegen.
2. Popup und Tastaturnavigation implementieren und testen.

### 9.5 Theme-Unterstützung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Light/Dark-Renderingprofile.

**Umsetzung:** Theme-Objekt für Farben, Padding und Highlight.

Die Voreinstellung müsste die bestehende Darstellung erhalten.

1. Theme-Werte und Standardverhalten definieren.
2. Zeichenlogik anpassen und verschiedene Designs testen.
