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

**Status:** &#x2705; Umgesetzt:

Icons werden pro Fenster auf die aktuelle Bildfläche skaliert und zwischengespeichert. Das Ausgangslayout wird vor Textmessung und Platzreservierung anhand der Fenster-DPI skaliert; die Einblendung beginnt überwiegend auf dem Zielmonitor.

Bei einer Prüfung mit 144 und 96 DPI in einem Per-Monitor-DPI-bewussten .NET-Framework-4.8-Testhost lag das Fenster nach der Animation zwar auf dem 144-DPI-Monitor, meldete über `DeviceDpi` aber weiterhin 96 DPI; Windows meldete für dasselbe Fenster 144 DPI. Das feste Layout und die Iconvorschau wurden dabei nicht auf 150 % skaliert. Beim Öffnen lag das Fenster zunächst auf dem benachbarten 96-DPI-Monitor. Die Prüfung belegt daher noch keine korrekte High-DPI-Darstellung.

Ein isolierter .NET-10-Testhost mit `PerMonitorV2` bestätigte den anfänglichen Monitorwechsel: Nach der Animation meldeten Windows und `DeviceDpi` auf dem 144-DPI-Monitor übereinstimmend 144 DPI. Fenster und Icon behielten jedoch ihre Pixelgröße. Bei einer mittellangen Nachricht entsprachen die Fenstergrößen den Reservierungen; zwei Fenster überlappten nicht und die letzte Textzeile lag innerhalb des Textfeldes. Eine allgemeine DPI-Korrektheit ist damit nicht belegt.

Ein weiterer isolierter .NET-Framework-4.8-Testhost mit Windows-10-Kompatibilitätsmanifest und `PerMonitorV2`-App-Konfiguration meldete für ein direkt auf dem 96-DPI-Monitor erzeugtes Probeformular über Windows 96 DPI, über `DeviceDpi` jedoch 144 DPI. Bei Verwendung der Windows-Fenster-DPI skalierte die Probe ihre Geometrie auf dem 144-DPI-Monitor auf das 1,5-Fache. Die Übertragbarkeit auf alle unterstützten Framework-Versionen und Hostkonfigurationen sowie die korrekte Textdarstellung sind weiterhin offen.

Nach der Anpassung wurden unter .NET 10 mit `PerMonitorV2` auf Monitoren mit 96 und 144 DPI Fenster- und Icongrößen, überlappungsfreie Reservierungen und die Erreichbarkeit langer Texte beim Scrollen geprüft. Ein .NET-Framework-4.8-Test bestätigte die Fenster- und Icongrößen sowie die Reservierungsgröße auf beiden Monitoren. Weitere Hostkonfigurationen und der Rückfallpfad auf älteren Windows-Versionen sind noch nicht geprüft.

Beim ersten visuellen Vergleich war die Schrift auf dem 96-DPI-Monitor zu klein. Das Formular erhält deshalb nun vor der Textmessung die ursprüngliche Anwendungsschrift zurück. Ein automatisierter .NET-10-Test bestätigte denselben Schriftpunktwert auf beiden Monitoren; beim erneuten visuellen Vergleich wurde die Darstellung auf beiden Monitoren als in Ordnung beurteilt.

Weitere isolierte .NET-10-Tests mit `DpiUnaware` und `SystemAware` bestätigten auf beiden Monitoren die zum jeweiligen Prozesskontext passenden Fenster- und Icongrößen, überlappungsfreie Reservierungen und das Scrollen langer Texte. Die visuelle Darstellung dieser beiden Hostkonfigurationen wurde nicht separat beurteilt.

Der Rückfall auf die System-DPI bei fehlendem API-Einstiegspunkt wurde mit der tatsächlichen Gerätekontext-Abfrage simuliert. Ein Test auf einem älteren Windows-System fand nicht statt; der Rückfallpfad weist bei unterschiedlichen Monitor-DPI keine monitorbezogene Skalierung nach. Der Punkt wurde auf ausdrücklichen Wunsch mit dieser Einschränkung als umgesetzt markiert.

**Nutzen:** Schärfere Darstellung bei High-DPI.

---

### 7.6. Fehlertoleranz im Message-Input

**Status:** &#x2705; Umgesetzt:

`Nothing` wird als leerer Nachrichtentext angezeigt. Lange Nachrichten werden umgebrochen; das Fenster wächst bis zur Arbeitsbereichsgrenze und der Text bleibt scrollbar.

**Nutzen:** Stabile Anzeige bei variierenden Inhalten.

---

### 7.7. Empfohlene Reihenfolge

Alle dokumentierten Optimierungspunkte sind umgesetzt.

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
