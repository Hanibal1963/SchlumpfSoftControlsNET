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

Die Breite der Spalten passt sich automatisch an den Inhalt an.

## 1. Konstruktoren

- `New()`: Initialisiert eine neue Instanz der `FileList`-Klasse, richtet die Benutzeroberfläche ein und lädt die gespeicherte Spaltenreihenfolge.

---

## 2. Ereignisse

- Keine öffentlichen Ereignisse vorhanden.

---

## 3. Eigenschaften

- `StartFolder`: Ruft den Pfad des Startordners ab oder legt ihn fest.

- `AutoResizeColumnsEnabled`: Gibt an, ob die automatische Größenanpassung von Spalten aktiviert ist.

- `VirtualModeEnabled`: Aktiviert die bedarfsgerechte Darstellung über den virtuellen ListView-Modus. Standardmäßig ist die Eigenschaft `False`. Ein Wechsel übernimmt die vorhandenen Einträge und die Auswahl ohne erneutes Laden.

- `ColumnOrderState`: Ruft die Spaltenreihenfolge im Format `v1;Name;Type;Size;Created;LastAccess;LastWrite` ab oder legt sie fest. Frühere unversionierte Listen werden übernommen und beim Speichern auf `v1` umgestellt. Ungültige, unvollständige, doppelte oder nicht unterstützte Zustände lassen die aktuelle Reihenfolge unverändert; beim erstmaligen Laden bleibt gegebenenfalls die Standardreihenfolge erhalten. `Nothing` und leere Zeichenfolgen werden ignoriert. Ungültige nichtleere Zustände werden über `System.Diagnostics.Trace` gemeldet.

---

## 4. Funktionen

- `RefreshEntries()`: Aktualisiert die Einträge im `ListView` durch erneutes Laden des Startordners.

---

## 5. Hilfstypen/Strukturen

- Keine zusätzlichen öffentlichen Hilfstypen oder Strukturen dokumentiert.

---

## 6. Hinweise

- Die Sortierung verwendet für Größe und Datum die ursprünglichen Byte- beziehungsweise Zeitwerte, für Name und Typ kulturabhängige Textvergleiche ohne Beachtung der Groß-/Kleinschreibung. Bei gleichem Spaltenwert folgt eine aufsteigende Namenssortierung; bei gleichem Namen entscheidet zusätzlich der ordinale Vergleich. Unbekannte Ordnergrößen stehen bei beiden Sortierrichtungen zuletzt. Nach Abschluss der Größenberechnungen wird erneut sortiert.

- Ordnergrößen werden nach der Anzeige der Einträge asynchron berechnet; bis dahin erscheint „Wird berechnet…“. Bei einem Fehler erscheint „Nicht verfügbar“ und der Fehler wird über `System.Diagnostics.Trace` gemeldet. Ein Ordnerwechsel oder die Freigabe des Controls bricht die laufende Berechnung ab.
- Dateien und Ordner werden getrennt aufgezählt. Nicht lesbare oder zwischenzeitlich entfernte Einträge werden übersprungen; bei einem Aufzählungsfehler bleiben bis dahin gelesene Einträge erhalten. Fehler und ungültige Startpfade werden über `System.Diagnostics.Trace` gemeldet. Eine fehlgeschlagene Aufzählung kann keine danach liegenden Einträge liefern.

- Im virtuellen Modus werden die Anzeigedaten im Speicher gehalten und ListView-Einträge bei Bedarf erzeugt. Die Sortierregeln entsprechen denen des normalen Modus.

- Die Spaltenreihenfolge wird nach einer Benutzerumordnung und beim Freigeben in den Benutzereinstellungen gespeichert. Lade- und Speicherfehler werden über `System.Diagnostics.Trace` gemeldet.

---

## 7. geplante Optimierungen

### 7.1. Zielbild

Große Verzeichnisse performant laden und bedienen.

---

### 7.2. Virtuellen ListView-Modus prüfen

**Status:** &#x2705; Umgesetzt

**Nutzen:** Deutlich bessere Performance bei vielen Dateien.

---

### 7.3. Ordnergrößenberechnung entkoppeln

**Status:** &#x2705; Umgesetzt

**Nutzen:** Sofortige Anzeige ohne UI-Blockade.

---

### 7.4. Sortierung stabilisieren

**Status:** &#x2705; Umgesetzt

**Nutzen:** Erwartbares Sortierverhalten.

---

### 7.5. Persistenz robuster machen

**Status:** &#x2705; Umgesetzt

**Nutzen:** Weniger Fehler nach Updates.

---

### 7.6. Dateisystemfehler abfangen

**Status:** &#x2705; Umgesetzt

**Nutzen:** Stabile Anzeige auch bei geschützten Pfaden.

---

### 7.7. Empfohlene Reihenfolge

Alle vorgesehenen Optimierungen sind umgesetzt.

---

## 8. geplante Erweiterungen

### 8.1. Spaltenkonfiguration erweitern

**Status:** &#x1F4A1; offen.

**Vorschlag:** Ein-/Ausblenden, Reihenfolge, benutzerdefinierte Spalten.

**Umsetzung:** Column-Descriptor-Modell mit Persistenz.

---

### 8.2. Dateivorschau

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optionales Vorschaupanel für Bilder/Text/PDF-Metadaten.

**Umsetzung:** Ereignisbasiertes Preview-Provider-Interface.

---

### 8.3. Filter und Suche

**Status:** &#x1F4A1; offen.

**Vorschlag:** Live-Filter nach Name, Typ, Größe, Datum.

**Umsetzung:** In-Memory-Query oder serverseitige Provider-Schnittstelle.

---

### 8.4. Dateioperationen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Copy/Move/Delete/Rename als optionales API.

**Umsetzung:** Kommandos mit Confirm-Callbacks und Fehlerkanal.

---

### 8.5. Watcher-basierte Aktualisierung

**Status:** &#x1F4A1; offen.

**Vorschlag:** Auto-Refresh bei Änderungen im Startordner.

**Umsetzung:** `FileSystemWatcher` mit Debounce und Teilupdates.

---

### 8.6. Empfohlene Reihenfolge

1. Spaltenkonfiguration erweitern
2. Dateivorschau
3. Filter und Suche
4. Dateioperationen
5. Watcher-basierte Aktualisierung
