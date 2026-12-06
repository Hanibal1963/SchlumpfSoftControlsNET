# ExplorerTreeViewControl

Eine wiederverwendbare WinForms-Komponente zur Anzeige und Navigation der Windows-Verzeichnisstruktur (ähnlich dem linken Bereich des Windows-Explorers).

Unterstützt Laufwerke, spezielle Benutzerordner (Desktop, Dokumente, Downloads, Musik, Bilder, Videos) sowie die rekursive Navigation durch Unterordner.

Änderungen am Dateisystem (neue, gelöschte oder umbenannte Ordner, Laufwerks-Hotplug) werden dynamisch erkannt.

## 1. Konstruktoren

- `New()`: Initialisiert das Steuerelement, lädt die erforderlichen Bilder und setzt den Wurzelknoten des TreeViews. Spezialordner und Laufwerke werden nach Erstellung des TreeView-Handles im Hintergrund ermittelt.

---

## 2. Ereignisse

- `SelectedPathChanged`: Wird nach erfolgreicher Zugriffsprüfung auf dem UI-Thread ausgelöst. Bei interaktiver Auswahl erfolgt diese Prüfung im Hintergrund; überholte Auswahlprüfungen lösen kein Ereignis aus.

---

## 3. Eigenschaften

- `SelectedPath` (nur lesen): Gibt den zuletzt erfolgreich geprüften ausgewählten Pfad zurück. Während einer laufenden Prüfung oder bei nicht zugänglicher Auswahl bleibt der bisherige Wert erhalten.

- `LineColor`: Gibt die Farbe der Linien zwischen den Knoten zurück oder legt diese fest.

- `ShowLines`: Gibt an, ob Linien zwischen den Knoten angezeigt werden.

- `ShowPlusMinus`: Legt fest, ob die Plus- und Minuszeichen zum Anzeigen von Unterknoten angezeigt werden.

- `ShowRootLines`: Gibt an, ob Linien zwischen den Stammknoten angezeigt werden.

- `Indent`: Ruft den Abstand für das Einrücken der einzelnen Ebenen von untergeordneten Strukturknoten ab oder legt diesen fest.

- `ItemHeight`: Ruft die Höhe des jeweiligen Strukturknotens im Strukturansicht-Steuerelement ab oder legt diese fest.

- `BackColor`: Legt die Hintergrundfarbe für das Steuerelement fest oder gibt diese zurück.

- `ForeColor`: Legt die Vordergrundfarbe für das Anzeigen von Text fest oder gibt diese zurück.

- `Font`: Legt die Schriftart für den Text im Steuerelement fest oder gibt diese zurück.

---

## 4. Funktionen

- `ExpandPath(path As String) As Boolean`: Öffnet und selektiert den Knoten zum angegebenen Verzeichnispfad (auch bei noch nicht geladenen Unterknoten) und liefert `True` bei erfolgreicher Zugriffsprüfung, sonst `False`. `Nothing`, eine leere Zeichenfolge und reine Leerzeichen liefern `False`. Die Navigation und die Auswahlprüfung erfolgen synchron und können den UI-Thread blockieren.

- `ExpandPathAsync(path As String) As Task(Of Boolean)`: Navigiert über noch nicht geladene Ebenen und bestätigt die Auswahl nach einer Zugriffsprüfung im Hintergrund. Die Aufgabe liefert `True` bei erfolgreicher Auswahl und sonst `False`, unter anderem für leere, fehlende oder nicht zugängliche Pfade sowie bei Abbruch. Eine neue Navigation, eine andere Auswahl, das Zuklappen eines Knotens, die Zerstörung des Handles oder die Entsorgung bricht einen laufenden Auftrag ab. Der Aufruf muss auf dem UI-Thread bei erstelltem TreeView-Handle erfolgen; andernfalls schlägt die Aufgabe mit `InvalidOperationException` fehl. Fehler bei der Pfadverarbeitung oder unerwartete Abfragefehler werden über die Aufgabe weitergegeben.

---

## 5. Hilfstypen/Strukturen

- `SelectedPathChangedEventArgs`: Enthält die Ereignisdaten für Pfadänderungen.

---

## 6. Hinweise

- Dateisystemänderungen werden über interne FileSystemWatcher und Laufwerksüberwachung nachgeführt.

---

## 7. bereits umgesetzte Optimierungen

Unterverzeichnisse werden erst beim Aufklappen geladen; Platzhalter und Ladezustände zeigen auch fehlende, geschützte oder nicht verfügbare Verzeichnisse an und ermöglichen erneute Versuche. Dateisystemabfragen und asynchrone Pfadnavigation laufen im Hintergrund; Ergebnisse werden auf dem UI-Thread angewendet und veraltete Aufträge verworfen. Die synchrone Navigation und vorgelagerte `DriveWatcher`-Abfragen können weiterhin blockieren. Symbole, Spezialordner und Systemlaufwerk werden pro Prozess zwischengespeichert; Änderungen an Spezialordnerpfaden werden erst nach einem Neustart übernommen. Fehler werden gezielt markiert, unerwartete Fehler protokolliert oder über die Aufgabe weitergegeben. Verzeichnisereignisse werden nach 200 ms Ruhezeit gebündelt und nur betroffene Teilbäume aktualisiert.

---

## 8. geplante Erweiterungen

### 8.1. Kontextmenü-Integration

**Status:** &#x1F4A1; offen

**Vorschlag:** Optionales Shell-nahes Kontextmenü je Knoten.

**Umsetzung:** Ereignis `BuildContextMenu(node, menu)` bereitstellen.

---

### 8.2. Multi-Selection-Modus

**Status:** &#x1F4A1; offen

**Vorschlag:** Mehrfachauswahl von Ordnern.

**Umsetzung:** Interne Selektionsverwaltung plus API `SelectedPaths`.

---

### 8.3. Such- und Filterfunktion

**Status:** &#x1F4A1; offen

**Vorschlag:** Knoten per Muster/Präfix filtern.

**Umsetzung:** In-Memory-Filter mit Highlighting und optionalem „nur Treffer“-Modus.

---

### 8.4. Drag&Drop-Unterstützung

**Status:** &#x1F4A1; offen

**Vorschlag:** Dateien/Ordner in den Tree ziehen oder verschieben.

**Umsetzung:** `AllowDrop` aktivieren, Zielpfad über Ereignisse validieren.

---

### 8.5. Bookmark/Favoriten

**Status:** &#x1F4A1; offen

**Vorschlag:** Häufige Pfade als Favoritenknoten.

**Umsetzung:** Persistente Favoritenliste mit eigener Root-Gruppe.

---

### 8.6. Empfohlene Reihenfolge

1. Kontextmenü-Integration
2. Multi-Selection-Modus
3. Such- und Filterfunktion
4. Drag&Drop-Unterstützung
5. Bookmark/Favoriten
