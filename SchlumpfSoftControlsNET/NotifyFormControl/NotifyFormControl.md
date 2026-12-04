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

- Die Höhe wird vor der Platzreservierung anhand des Rich-Edit-Zeilenumbruchs und der Schrift im Gerätekontext berechnet. Sie ist auf den Arbeitsbereich begrenzt; längerer Text kann vertikal gescrollt werden. Der Text und das Layout wurden nicht auf Monitoren mit unterschiedlichen DPI-Einstellungen geprüft; die Positionierung bereits geöffneter Fenster wird bei DPI- oder Monitoränderungen nicht neu berechnet.

---

## 7. geplante Optimierungen

### 7.1. Zielbild

Ressourcenschonende, flüssige Benachrichtigungen mit konsistentem Verhalten.

---

### 7.2. Animationslogik zentralisieren

**Status:** &#x2705; Umgesetzt:

Ein Zustandsautomat verhindert konkurrierende Animationen. Verschachtelte `Show()`-Aufrufe derselben Instanz während der Initialisierung werden abgewiesen; spätere Aufrufe erzeugen weiterhin separate Fenster.

**Nutzen:** Keine flackernden oder überlappenden Zustände.

---

### 7.3. Timer-/Handle-Management absichern

**Status:** &#x2705; Umgesetzt:

Animations- und Auto-Close-Timer laufen auf dem Formularthread und werden beim Freigeben des Fensters gestoppt und entsorgt. Schnelles Öffnen und Schließen, automatisches Schließen sowie `ShowTime = 0` sind getestet.

**Nutzen:** Keine Lecks bei häufiger Nutzung.

---

### 7.4. Multi-Monitor/Taskbar-Kollisionen verbessern

**Status:** &#x2705; Umgesetzt:

Benachrichtigungen werden auf dem Mausmonitor innerhalb des Arbeitsbereichs gestapelt. Platzmangel wird ausdrücklich gemeldet; Einzelheiten und Grenzen stehen in Abschnitt 6.

**Nutzen:** Zuverlässige Sichtbarkeit auf allen Setups.

---

### 7.5. Rendering-Qualität erhöhen

**Status:** &#x26A0; Teilweise umgesetzt:

Icons werden pro Fenster auf die aktuelle Bildfläche skaliert und zwischengespeichert. Die Textmessung berücksichtigt den Gerätekontext; die zuverlässige Darstellung und Platzreservierung bei unterschiedlichen DPI-Einstellungen ist noch nicht nachgewiesen.

**Umsetzung:**

- Textmessung, Layout und Platzreservierung bei unterschiedlichen DPI-Einstellungen prüfen und gegebenenfalls anpassen.

**Nutzen:** Schärfere Darstellung bei High-DPI.

---

### 7.6. Fehlertoleranz im Message-Input

**Status:** &#x2705; Umgesetzt:

`Nothing` wird als leerer Nachrichtentext angezeigt. Lange Nachrichten werden umgebrochen; das Fenster wächst bis zur Arbeitsbereichsgrenze und der Text bleibt scrollbar.

**Nutzen:** Stabile Anzeige bei variierenden Inhalten.

---

### 7.7. Empfohlene Reihenfolge

1. DPI-Rendering abschließen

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
