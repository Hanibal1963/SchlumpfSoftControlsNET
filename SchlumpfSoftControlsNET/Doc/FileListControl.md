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

Die Reihenfolge der Spalten kann durch Ziehen verändert werden und wird automatisch beim Entladen des Controls gespeichert.

Ein Rechtsklick auf den Spaltenkopf öffnet ein Menü zum Ein- und Ausblenden der Spalten. Wenn die Liste den Tastaturfokus hat, öffnet `Strg+Umschalt+F10` dasselbe Menü. Die Namensspalte bleibt immer sichtbar.

Die Breite sichtbarer Spalten passt sich standardmäßig automatisch an Inhalt und Überschrift an. Eine gespeicherte Spaltenkonfiguration ändert diese Einstellung nicht. Bei aktivierter Anpassung haben automatisch ermittelte Breiten Vorrang; bei deaktivierter Anpassung gelten die gespeicherten Breiten. Ausgeblendete Spalten behalten ihre gespeicherte Breite bis zum Einblenden.

## 1. Konstruktoren

- `New()`: Initialisiert eine neue Instanz der `FileList`-Klasse, richtet die Benutzeroberfläche ein und lädt die gespeicherte Spaltenreihenfolge.

---

## 2. Ereignisse

- Keine öffentlichen Ereignisse vorhanden.

---

## 3. Eigenschaften

- `StartFolder`: Ruft den Pfad des Startordners ab oder legt ihn fest.
- `AutoResizeColumnsEnabled`: Gibt an, ob die automatische Größenanpassung von Spalten aktiviert ist. Standardmäßig ist sie aktiviert und bleibt dies auch nach dem Laden einer v2-Konfiguration. Für die Verwendung gespeicherter Breiten muss sie deaktiviert werden, bevor das Handle erstellt oder eine eigene Spalte registriert wird.
- `VirtualModeEnabled`: Aktiviert die bedarfsgerechte Darstellung über den virtuellen ListView-Modus. Standardmäßig ist die Eigenschaft `False`. Ein Wechsel übernimmt die vorhandenen Einträge und die Auswahl ohne erneutes Laden.
- `Columns`: Liefert eine schreibgeschützte Sicht auf die verwalteten `FileListColumn`-Deskriptoren.
- `ColumnOrderState`: Ruft die Spaltenreihenfolge im Format `v1;Name;Type;Size;Created;LastAccess;LastWrite` ab oder legt sie fest. Frühere unversionierte Listen werden übernommen; die Benutzereinstellung wird beim Speichern auf das erweiterte v2-Format umgestellt. Ungültige, unvollständige, doppelte oder nicht unterstützte Zustände lassen die aktuelle Reihenfolge unverändert; beim erstmaligen Laden bleibt gegebenenfalls die Standardreihenfolge erhalten. `Nothing` und leere Zeichenfolgen werden ignoriert. Ungültige nichtleere Zustände werden über `System.Diagnostics.Trace` gemeldet.

---

## 4. Funktionen

- `RefreshEntries()`: Aktualisiert die Einträge im `ListView` durch erneutes Laden des Startordners.
- `AddCustomColumn(key, headerText, width, valueProvider)`: Registriert eine Spalte mit eindeutigem Schlüssel, Beschriftung, positiver Breite und einem Callback für `FileSystemInfo`. Leere, doppelte, mit Semikolon versehene oder außen mit Leerzeichen versehene Schlüssel sind ungültig. `Nothing` als Beschriftung oder Callback und nicht positive Breiten werden abgelehnt.
- `RemoveCustomColumn(key)`: Entfernt eine benutzerdefinierte Spalte; liefert bei unbekanntem Schlüssel oder Standardspalte `False`. `Nothing` ist nicht zulässig.
- `SetColumnVisible(key, visible)`: Ändert die Sichtbarkeit. Die Namensspalte kann nicht ausgeblendet werden. Unbekannte Schlüssel werden abgelehnt.
- `SetColumnWidth(key, width)`: Setzt eine positive Breite, auch für eine derzeit ausgeblendete Spalte. Unbekannte Schlüssel oder nicht positive Breiten werden abgelehnt.
- `SetColumnDisplayIndex(key, displayIndex)`: Verschiebt eine Spalte auf eine nullbasierte Anzeigeposition; ausgeblendete Spalten zählen mit. Unbekannte Schlüssel und Positionen außerhalb der Sammlung werden abgelehnt.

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

- `FileListColumn`: Beschreibt eine vom Control verwaltete Spalte mit `Key`, `IsCustom`, `HeaderText`, `Width` und `Visible`. Änderungen erfolgen über Methoden von `FileList`.

---

## 6. Hinweise

- Die Sortierung verwendet für Größe und Datum die ursprünglichen Byte- beziehungsweise Zeitwerte, für Name, Typ und benutzerdefinierte Spalten kulturabhängige Textvergleiche ohne Beachtung der Groß-/Kleinschreibung. Bei gleichem Spaltenwert folgt eine aufsteigende Namenssortierung; bei gleichem Namen entscheidet zusätzlich der ordinale Vergleich. Eine ausgeblendete Sortierspalte bleibt aktiv. Wird eine benutzerdefinierte Sortierspalte entfernt, erfolgt eine aufsteigende Namenssortierung. Unbekannte Ordnergrößen stehen bei beiden Sortierrichtungen zuletzt. Nach Abschluss der Größenberechnungen wird erneut sortiert.
- Ordnergrößen werden nach der Anzeige der Einträge asynchron berechnet; bis dahin erscheint „Wird berechnet…“. Bei einem Fehler erscheint „Nicht verfügbar“ und der Fehler wird über `System.Diagnostics.Trace` gemeldet. Ein Ordnerwechsel oder die Freigabe des Controls bricht die laufende Berechnung ab.
- Dateien und Ordner werden getrennt aufgezählt. Nicht lesbare oder zwischenzeitlich entfernte Einträge werden übersprungen; bei einem Aufzählungsfehler bleiben bis dahin gelesene Einträge erhalten. Fehler und ungültige Startpfade werden über `System.Diagnostics.Trace` gemeldet. Eine fehlgeschlagene Aufzählung kann keine danach liegenden Einträge liefern.
- Im virtuellen Modus werden die Anzeigedaten im Speicher gehalten und ListView-Einträge bei Bedarf erzeugt. Die Sortierregeln entsprechen denen des normalen Modus.
- Benutzerdefinierte Werte werden auf dem UI-Thread pro Eintrag und Spalte beim Laden oder bei nachträglicher Registrierung berechnet und für die Darstellung und Sortierung zwischengespeichert. Sortierung und virtuelle Abrufe berechnen sie nicht erneut. Liefert der Callback `Nothing` oder löst er eine Ausnahme aus, wird ein leerer Text verwendet; Ausnahmen werden über `Trace` gemeldet. Die Werte werden beim erneuten Laden neu berechnet.
- Reihenfolge, Sichtbarkeit und Breite werden nach einer Benutzerumordnung und beim Freigeben in der bestehenden Benutzereinstellung gespeichert. Das v2-Format verwendet `v2;` gefolgt von Einträgen `Base64-UTF8-Schlüssel,Sichtbarkeit,Breite`, getrennt durch Semikolons; Sichtbarkeit ist `1` oder `0`. Ungültige Zustände werden vollständig verworfen. Unversionierte und v1-Zustände werden geladen und beim nächsten Speichern auf v2 umgestellt.
- Benutzerdefinierte Spalten und ihre Callbacks müssen nach jedem Start erneut registriert werden. Gespeicherte Schlüssel werden bei der Zuordnung unabhängig von Groß- und Kleinschreibung verglichen; öffentliche Methoden verwenden weiterhin den registrierten Schlüssel in seiner exakten Schreibweise. Einstellungen bleiben auch erhalten, wenn Spalten erst später oder während einer Sitzung gar nicht registriert werden. Lade- und Speicherfehler werden über `System.Diagnostics.Trace` gemeldet.

---

## 7. bereits umgesetzte Optimierungen

- Für große Verzeichnisse wurden der virtuelle ListView-Modus und eine entkoppelte Ordnergrößenberechnung umgesetzt.
- Sortierung und Persistenz wurden stabilisiert
- Dateisystemfehler werden für eine robuste Anzeige auch bei geschützten Pfaden behandelt.

---

## 8. bereits umgesetzte Erweiterungen

- Spalten lassen sich über die API oder das Spaltenkopfmenü ein- und ausblenden und in ihrer Reihenfolge verändern. Benutzerdefinierte Spalten werden mit einem Callback registriert; Reihenfolge, Sichtbarkeit und Breite werden versioniert gespeichert. Ein Beispiel steht in Abschnitt 4.
- Die gezielten FileList-Tests und der Windows-Rebuild mit Analyzern sind bestanden. Im vollständigen Testlauf bestanden zuletzt 732 von 733 Tests; der UI-Automation-Test der `ColorProgressBar` schlug fehl, bestand aber einzeln. Der Designer-Roundtrip und das Kontextmenü wurden nach Rückmeldung des Anwenders manuell ohne Fehler geprüft.

## 9. geplante Erweiterungen

### Dateivorschau

**Status:** &#x1F4A1; offen

**Vorschlag:** Optionales Vorschaupanel für Bilder/Text/PDF-Metadaten.

**Umsetzung:** Ereignisbasiertes Preview-Provider-Interface.

### Filter und Suche

**Status:** &#x1F4A1; offen.

**Vorschlag:** Live-Filter nach Name, Typ, Größe, Datum.

**Umsetzung:** In-Memory-Query oder serverseitige Provider-Schnittstelle.

### Dateioperationen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Copy/Move/Delete/Rename als optionales API.

**Umsetzung:** Kommandos mit Confirm-Callbacks und Fehlerkanal.

### Watcher-basierte Aktualisierung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Auto-Refresh bei Änderungen im Startordner.

**Umsetzung:** `FileSystemWatcher` mit Debounce und Teilupdates.
