# NotifyFormControl

Ein Control zum Anzeigen von Benachrichtigungsfenstern.

Der ursprüngliche Code zu diesem Projekt stammt aus einer nicht mehr verfügbaren Quelle.

## 1. Konstruktoren

- `New()`: Initialisiert eine neue Instanz von `NotifyForm` mit Standardwerten.

---

## 2. Ereignisse

- Keine öffentlichen Ereignisse vorhanden.

---

## 3. Eigenschaften

- `Design`: Legt das Aussehen des Benachrichtigungsfensters fest (`Bright`, `Colorful`, `Dark`).

- `Message`: Legt den Benachrichtigungstext fest. `Nothing` wird bei der Anzeige wie ein leerer Text behandelt; lange Texte werden umgebrochen.

- `ShowTime`: Legt die Anzeigedauer des Benachrichtigungsfensters in Millisekunden fest (`0` = kein automatisches Schließen).

- `Style`: Legt das anzuzeigende Symbol im Benachrichtigungsfenster fest (`Information`, `Question`, `CriticalError`, `Exclamation`).

- `Title`: Legt den Text der Titelzeile des Benachrichtigungsfensters fest.

---

## 4. Funktionen

- `Show()`: Zeigt ein Meldungsfenster mit den aktuellen Einstellungen an. Verschachtelte Aufrufe während der Initialisierung derselben Instanz sowie fehlender Platz auf dem Zielmonitor lösen `InvalidOperationException` aus; spätere Aufrufe öffnen weitere unabhängige Fenster.

---

## 5. Hilfstypen/Strukturen

- `NotifyFormStyle`: Definiert die unterstützten Symboltypen der Benachrichtigung.

- `NotifyFormDesign`: Definiert die verfügbaren Designvarianten.

---

## 6. Hinweise

- `ShowTime = 0` deaktiviert das automatische Schließen des Benachrichtigungsfensters.

- Der Zielmonitor wird beim Aufruf anhand der Mausposition gewählt. Fenster werden innerhalb seines Arbeitsbereichs unten rechts mit 10 Pixel Abstand nach oben gestapelt; freigewordene Plätze werden wiederverwendet. Ist kein Platz vorhanden oder das Fenster größer als der Arbeitsbereich, schlägt `Show()` fehl. Die Reservierung berücksichtigt nur Fenster dieses Controls innerhalb desselben Prozesses. Bereits geöffnete Fenster werden bei Änderungen der Monitoranordnung oder des Arbeitsbereichs nicht neu positioniert.

- Ein- und Ausblenden sind pro Fenster durch einen Zustandsautomaten getrennt. Beim Ausblenden werden laufendes Einblenden und Einschieben beendet. Wird das Schließen abgebrochen, bleibt das Fenster sichtbar. Der Reentrancy-Schutz betrifft dieselbe Komponenteninstanz während der Initialisierung; er ist keine Synchronisierung für gleichzeitige Aufrufe aus mehreren Threads.

- Jedes Fenster hält eine hochwertig skalierte Icon-Vorschau in der aktuellen Größe der Bildfläche vor. Bei Größenänderung wird sie ersetzt und beim Schließen freigegeben; das Ressourcenbild bleibt erhalten.

- Das Ausgangslayout wird vor Textmessung und Reservierung anhand der Fenster-DPI skaliert. Der DPI-Awareness-Modus wird von der aufrufenden Anwendung bestimmt. Auf Windows-Versionen ohne `GetDpiForWindow` wird die System-DPI des Gerätekontexts verwendet; eine monitorbezogene Skalierung bei unterschiedlichen DPI ist mit diesem Rückfallpfad nicht nachgewiesen.

- Die Höhe wird vor der Platzreservierung anhand des Rich-Edit-Zeilenumbruchs und der Schrift im Gerätekontext berechnet. Sie ist auf den Arbeitsbereich begrenzt; längerer Text kann vertikal gescrollt werden. Die Prüfung mit unterschiedlichen Monitor-DPI hat noch keine vollständige DPI-Unterstützung nachgewiesen; die Positionierung bereits geöffneter Fenster wird bei DPI- oder Monitoränderungen nicht neu berechnet.

---

## 7. bereits umgesetzte Optimierungen

Ein Zustandsautomat verhindert konkurrierende Animationen und weist verschachtelte `Show()`-Aufrufe während der Initialisierung ab. Animations- und Auto-Close-Timer laufen auf dem Formularthread und werden beim Entsorgen freigegeben. Benachrichtigungen werden innerhalb des Arbeitsbereichs des Mausmonitors gestapelt; Platzmangel wird gemeldet. Icons werden je Fenster skaliert und zwischengespeichert, das Layout wird anhand der Fenster-DPI angepasst und die Anwendungsschrift vor der Textmessung wiederhergestellt. Tests auf Monitoren mit 96 und 144 DPI decken ausgewählte .NET- und DPI-Konfigurationen ab; weitere Hosts und ältere Windows-Versionen sind nicht vollständig geprüft. Der simulierte Rückfall auf System-DPI belegt keine monitorbezogene Skalierung bei unterschiedlichen Monitor-DPI. `Nothing` wird als leerer Nachrichtentext angezeigt; lange Texte werden umgebrochen und bleiben scrollbar. Weitere Grenzen stehen in Abschnitt 6.

---

## 8. geplante Erweiterungen

### 8.1. Queue-Manager für Benachrichtigungen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Mehrere Meldungen seriell/parallel verwalten.

**Umsetzung:** `NotificationManager` mit Priorität und Ablaufsteuerung.

---

### 8.2. Interaktive Aktionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Buttons/Links im Notification-Fenster.

**Umsetzung:** Action-Collection mit Callback-Ereignissen.

---

### 8.3. Positionierungsoptionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Ecke/Monitor frei wählbar (`TopRight`, `BottomLeft`, ...).

**Umsetzung:** Enum + Berechnung relativ zur WorkingArea.

---

### 8.4. Vorlagen und Themes

**Status:** &#x1F4A1; offen.

**Vorschlag:** Wiederverwendbare Design-Presets.

**Umsetzung:** Theme-Objekte für Farben, Schrift, Icon-Sets.

---

### 8.5. Fortschritts-Notification

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optionaler Progressbalken innerhalb der Benachrichtigung.

**Umsetzung:** Property `ProgressValue` + animiertes Repaint.

---

### 8.6. Empfohlene Reihenfolge

1. Queue-Manager für Benachrichtigungen
2. Interaktive Aktionen
3. Positionierungsoptionen
4. Vorlagen und Themes
5. Fortschritts-Notification
