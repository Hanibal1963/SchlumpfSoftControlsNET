# FileListControl

FileList ist ein benutzerdefiniertes Control, das Dateien und Verzeichnisse in einem ListView darstellt.

Die folgenden Informationen werden angezeigt:

- Name der Datei oder des Ordners
- Typ der Datei (txt, pdf, ...)
- Die Größe der Datei oder des Ordners (bei der Ordnergröße wird nur der Inhalt dieses Ordners berücksichtigt, nicht die Größe der Unterordner)
- Das Erstelldatum der Datei oder des Ordners
- Das Datum des letzten Zugriffs auf die Datei oder den Ordner
- Das Datum der letzten Änderung der Datei oder des Ordners

Wenn in den Spaltenheader geklickt wird, ändert sich die Sortierung der Liste nach der aktuellen Spalte.

Die Reihenfolge der Spalten kann durch Ziehen verändert werden und wird dabei sowie beim Freigeben des Controls gespeichert.

Ein Rechtsklick auf den Spaltenkopf öffnet ein Menü zum Ein- und Ausblenden der Spalten. Wenn die Liste den Tastaturfokus hat, öffnet `Strg+Umschalt+F10` dasselbe Menü. Die Namensspalte bleibt immer sichtbar.

Die Breite sichtbarer Spalten passt sich standardmäßig automatisch an Inhalt und Überschrift an. Eine gespeicherte Spaltenkonfiguration ändert diese Einstellung nicht. Bei aktivierter Anpassung haben automatisch ermittelte Breiten Vorrang; bei deaktivierter Anpassung gelten die gespeicherten Breiten. Ausgeblendete Spalten behalten ihre gespeicherte Breite bis zum Einblenden.

## 1. Konstruktoren

- `New()`: Initialisiert eine neue Instanz der `FileList`-Klasse, richtet die Benutzeroberfläche ein und lädt die gespeicherte Spaltenreihenfolge.

---

## 2. Ereignisse

- `FileList` deklariert keine eigenen öffentlichen Ereignisse; die geerbten Ereignisse von `UserControl` stehen zur Verfügung.

---

## 3. Eigenschaften

- `StartFolder`: Ruft den Pfad des Startordners ab oder legt ihn fest. `Nothing` wird als leere Zeichenfolge behandelt; führende und abschließende Leerzeichen werden entfernt. Eine Änderung lediglich der Groß-/Kleinschreibung löst kein erneutes Laden aus. Ungültige Pfade werden beim Laden über `Trace` gemeldet.
- `AutoResizeColumnsEnabled`: Gibt an, ob die automatische Größenanpassung von Spalten aktiviert ist. Standardmäßig ist sie aktiviert und bleibt dies auch nach dem Laden einer v2-Konfiguration. Soll eine automatische Anpassung vermieden werden, muss sie vor dem Anzeigen beziehungsweise Registrieren der betreffenden Spalten deaktiviert werden.
- `VirtualModeEnabled`: Aktiviert die bedarfsgerechte Darstellung über den virtuellen ListView-Modus. Standardmäßig ist die Eigenschaft `False`. Ein Wechsel übernimmt die vorhandenen Einträge und die Auswahl ohne erneutes Laden.
- `Columns`: Liefert eine schreibgeschützte Sicht auf die verwalteten `FileList.FileListColumn`-Deskriptoren.
- `ColumnOrderState`: Ruft die Spaltenreihenfolge im Format `v1;Name;Type;Size;Created;LastAccess;LastWrite` ab oder legt sie fest. Frühere unversionierte Listen werden übernommen; die Benutzereinstellung wird beim Speichern auf das erweiterte v2-Format umgestellt. Ungültige, unvollständige, doppelte oder nicht unterstützte Zustände lassen die aktuelle Reihenfolge unverändert; beim erstmaligen Laden bleibt gegebenenfalls die Standardreihenfolge erhalten. `Nothing` und leere Zeichenfolgen werden ignoriert. Ungültige nichtleere Zustände werden über `System.Diagnostics.Trace` gemeldet.

---

## 4. Funktionen

- `RefreshEntries()`: Aktualisiert die Einträge im `ListView` durch erneutes Laden des Startordners.
- `AddCustomColumn(key, headerText, width, valueProvider)`: Registriert eine Spalte und liefert ihren Deskriptor. Für einen leeren, `Nothing` entsprechenden, doppelten, mit Semikolon versehenen oder außen mit Leerzeichen versehenen Schlüssel wird `ArgumentException` ausgelöst; doppelte Schlüssel werden unabhängig von Groß- und Kleinschreibung erkannt. `Nothing` als Beschriftung oder Callback führt zu `ArgumentNullException`, eine nicht positive Breite zu `ArgumentOutOfRangeException`.
- `RemoveCustomColumn(key)`: Entfernt eine benutzerdefinierte Spalte und ihren gespeicherten Zustand; liefert bei unbekanntem Schlüssel oder Standardspalte `False`. Für `Nothing` wird `ArgumentNullException` ausgelöst.
- `SetColumnVisible(key, visible)`: Ändert die Sichtbarkeit. Für `Nothing` wird `ArgumentNullException` ausgelöst; ein unbekannter Schlüssel oder der Versuch, die Namensspalte auszublenden, führt zu `ArgumentException`.
- `SetColumnWidth(key, width)`: Setzt eine positive Breite, auch für eine ausgeblendete Spalte. Für `Nothing` wird `ArgumentNullException`, für einen unbekannten Schlüssel `ArgumentException` und für eine nicht positive Breite `ArgumentOutOfRangeException` ausgelöst.
- `SetColumnDisplayIndex(key, displayIndex)`: Verschiebt eine Spalte auf eine nullbasierte Anzeigeposition; ausgeblendete Spalten zählen mit. Für `Nothing` wird `ArgumentNullException`, für einen unbekannten Schlüssel `ArgumentException` und für eine Position außerhalb der Sammlung `ArgumentOutOfRangeException` ausgelöst.

Beispiel für eine benutzerdefinierte Spalte:

```vb
Dim column = fileList.AddCustomColumn("Extension", "Endung", 100, Function(info) info.Extension)
fileList.SetColumnVisible(column.Key, False)
fileList.SetColumnWidth(column.Key, 120)
fileList.SetColumnVisible(column.Key, True)
fileList.SetColumnDisplayIndex(column.Key, 1)
Dim removed = fileList.RemoveCustomColumn(column.Key)
```

---

## 5. Hilfstypen/Strukturen

- `FileList.FileListColumn`: Öffentlicher, in `FileList` verschachtelter Typ für eine verwaltete Spalte mit `Key`, `IsCustom`, `HeaderText`, `Width` und `Visible`. Die Werte sind außerhalb der Assembly nur lesbar; Änderungen erfolgen über Methoden von `FileList`. Instanzen werden durch `Columns` und `AddCustomColumn` bereitgestellt.

---

## 6. Hinweise

- Die Sortierung verwendet für Größe und Datum die ursprünglichen Byte- beziehungsweise Zeitwerte, für Name, Typ und benutzerdefinierte Spalten kulturabhängige Textvergleiche ohne Beachtung der Groß-/Kleinschreibung. Bei gleichem Spaltenwert folgt eine aufsteigende Namenssortierung; bei gleichem Namen entscheidet zusätzlich der ordinale Vergleich. Eine ausgeblendete Sortierspalte bleibt aktiv. Wird eine benutzerdefinierte Sortierspalte entfernt, erfolgt eine aufsteigende Namenssortierung. Unbekannte Ordnergrößen stehen bei beiden Sortierrichtungen zuletzt. Nach Abschluss der Größenberechnungen wird erneut sortiert.
- Ordnergrößen werden nach der Anzeige der Einträge asynchron berechnet; bis dahin erscheint „Wird berechnet…“. Bei `IOException`, `UnauthorizedAccessException` oder `SecurityException` erscheint „Nicht verfügbar“ und der Fehler wird über `System.Diagnostics.Trace` gemeldet. Ein Ordnerwechsel oder die Freigabe des Controls bricht die laufende Berechnung ab.
- Dateien und Ordner werden getrennt aufgezählt. Nicht lesbare oder zwischenzeitlich entfernte Einträge werden übersprungen; bei einem Aufzählungsfehler bleiben bis dahin gelesene Einträge erhalten. Fehler und ungültige Startpfade werden über `System.Diagnostics.Trace` gemeldet. Eine fehlgeschlagene Aufzählung kann keine danach liegenden Einträge liefern.
- Im virtuellen Modus werden die Anzeigedaten im Speicher gehalten und ListView-Einträge bei Bedarf erzeugt. Die Sortierregeln entsprechen denen des normalen Modus.
- Benutzerdefinierte Werte werden auf dem UI-Thread pro Eintrag und Spalte beim Laden oder bei nachträglicher Registrierung berechnet und für die Darstellung und Sortierung zwischengespeichert. Sortierung und virtuelle Abrufe berechnen sie nicht erneut. Liefert der Callback `Nothing` oder löst er eine Ausnahme aus, wird ein leerer Text verwendet; Ausnahmen werden über `Trace` gemeldet. Die Werte werden beim erneuten Laden neu berechnet.
- Reihenfolge, Sichtbarkeit und Breite werden nach einer Benutzerumordnung und beim Freigeben in der bestehenden Benutzereinstellung gespeichert. Das v2-Format verwendet `v2;` gefolgt von Einträgen `Base64-UTF8-Schlüssel,Sichtbarkeit,Breite`, getrennt durch Semikolons; Sichtbarkeit ist `1` oder `0`. Ungültige Zustände werden vollständig verworfen. Unversionierte und v1-Zustände werden geladen und beim nächsten Speichern auf v2 umgestellt.
- Benutzerdefinierte Spalten und ihre Callbacks müssen nach jedem Start erneut registriert werden. Bei der Zuordnung gespeicherter Schlüssel wird die Groß-/Kleinschreibung ignoriert; die sechs Pflichtschlüssel müssen beim Einlesen einer v2-Konfiguration jedoch exakt `Name`, `Type`, `Size`, `Created`, `LastAccess` und `LastWrite` lauten. Öffentliche Methoden erwarten den registrierten Schlüssel in seiner exakten Schreibweise. Einstellungen nicht registrierter Spalten bleiben für spätere Registrierungen erhalten; das ausdrückliche Entfernen einer registrierten benutzerdefinierten Spalte löscht dagegen ihren gespeicherten Zustand. Lade- und Speicherfehler werden über `System.Diagnostics.Trace` gemeldet.

---

## 7. bereits umgesetzte Optimierungen

- Für große Verzeichnisse wurden der virtuelle ListView-Modus und eine entkoppelte Ordnergrößenberechnung umgesetzt.
- Sortierung und Persistenz wurden stabilisiert
- Dateisystemfehler werden für eine robuste Anzeige auch bei geschützten Pfaden behandelt.

---

## 8. bereits umgesetzte Erweiterungen

- Spalten lassen sich über die API oder das Spaltenkopfmenü ein- und ausblenden und in ihrer Reihenfolge verändern. Benutzerdefinierte Spalten werden mit einem Callback registriert; Reihenfolge, Sichtbarkeit und Breite werden versioniert gespeichert. Ein Beispiel steht in Abschnitt 4.

## 9. geplante Erweiterungen

### 9.1. Dateivorschau

**Status:** offen

**Vorschlag:** Optionales Vorschaupanel für Bilder/Text/PDF-Metadaten.

**Auswirkung:** Eine optionale Vorschau ergänzt die Anzeige, ohne bestehende Spalten zu verändern.

**Umsetzungsschritte:**

1. Eine ereignisbasierte Preview-Provider-Schnittstelle definieren.
2. Vorschaupanel und Provider-Anbindung ergänzen.
3. Auswahlwechsel, Freigabe und Fehlerfälle testen.

### 9.2. Filter und Suche

**Status:** offen.

**Vorschlag:** Live-Filter nach Name, Typ, Größe, Datum.

**Auswirkung:** Die sichtbare Teilmenge ändert sich; Sortierung und Auswahl müssen konsistent bleiben.

**Umsetzungsschritte:**

1. Filtervertrag und Verhalten bei Auswahlwechsel festlegen.
2. Filterung der Einträge in beiden Listenmodi integrieren.
3. Kombinationen mit Sortierung und Aktualisierung testen.

### 9.3. Dateioperationen

**Status:** offen.

**Vorschlag:** Copy/Move/Delete/Rename als optionales API.

**Auswirkung:** Optionale Kommandos verändern das Dateisystem und müssen Fehler nachvollziehbar melden.

**Umsetzungsschritte:**

1. Kommandos, Bestätigungs-Callbacks und Fehlerkanal definieren.
2. Dateioperationen und anschließende Aktualisierung implementieren.
3. Abbruch, Konflikte und Zugriffsfehler testen.

### 9.4. Watcher-basierte Aktualisierung

**Status:** offen.

**Vorschlag:** Auto-Refresh bei Änderungen im Startordner.

**Auswirkung:** Externe Änderungen können die Anzeige automatisch aktualisieren; Ereignisse müssen auf dem UI-Thread verarbeitet werden.

**Umsetzungsschritte:**

1. Lebenszyklus und Fehlerbehandlung eines `FileSystemWatcher` festlegen.
2. Ereignisse bündeln und die Anzeige sicher aktualisieren.
3. Ordnerwechsel, Freigabe und Ereignisfolgen testen.
