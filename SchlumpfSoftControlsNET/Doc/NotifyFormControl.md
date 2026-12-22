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
- `Position`: Legt die Ecke der Arbeitsfläche fest (`TopLeft`, `TopRight`, `BottomLeft`, `BottomRight`). Standard ist `BottomRight`.
- `Monitor`: Legt den Zielmonitor fest (`Mouse`, `Primary` oder `Named`). Standard ist `Mouse`.
- `MonitorName`: Enthält bei `Monitor = Named` den Gerätenamen des Zielmonitors, beispielsweise `\\.\DISPLAY1`. Ein nicht vorhandener Gerätename löst bei `Show()` eine `InvalidOperationException` aus.
- `Message`: Legt den Benachrichtigungstext fest. `Nothing` wird bei der Anzeige wie ein leerer Text behandelt; lange Texte werden umgebrochen.
- `ShowTime`: Legt die Anzeigedauer des Benachrichtigungsfensters in Millisekunden fest (`0` = kein automatisches Schließen).
- `Style`: Legt das anzuzeigende Symbol im Benachrichtigungsfenster fest (`Information`, `Question`, `CriticalError`, `Exclamation`).
- `Theme`: Legt ein vollständiges Theme mit Farben, Schrift und Icon-Set fest. Bei `Nothing` wird das zu `Design` passende Preset verwendet; ein explizites Theme hat Vorrang vor `Design`.
- `Title`: Legt den Text der Titelzeile des Benachrichtigungsfensters fest.

---

## 4. Funktionen

- `Show()`: Zeigt ein Meldungsfenster mit den aktuellen Einstellungen an. Verschachtelte Aufrufe während der Initialisierung derselben Instanz sowie fehlender Platz auf dem Zielmonitor lösen `InvalidOperationException` aus; spätere Aufrufe öffnen weitere unabhängige Fenster.

---

## 5. Hilfstypen/Strukturen

- `NotifyFormStyle`: Definiert die unterstützten Symboltypen der Benachrichtigung.
- `NotifyFormDesign`: Definiert die verfügbaren Designvarianten.
- `NotifyFormTheme`: Kapselt Farben, Schrift und das zugehörige Icon-Set. Die übergebene Schrift und die Bilder bleiben im Besitz des Aufrufers beziehungsweise der Ressourcenverwaltung.
- `NotifyFormIconSet`: Ordnet den vier `NotifyFormStyle`-Werten nicht besitzende `Image`-Instanzen zu.
- `NotifyFormThemes`: Stellt die Presets `Bright`, `Colorful` und `Dark` bereit.
- `NotifyFormPosition`: Definiert die vier unterstützten Ecken und die jeweilige Stapelrichtung.
- `NotifyFormMonitor`: Definiert die Auswahl des Mausmonitors, des primären Monitors oder eines benannten Monitors.

---

## 6. Hinweise

- `ShowTime = 0` deaktiviert das automatische Schließen des Benachrichtigungsfensters.
- Standardmäßig wird beim Aufruf der Monitor unter dem Mauszeiger verwendet. Mit `Monitor = Primary` wird der primäre Monitor gewählt; mit `Monitor = Named` wird `MonitorName` als `Screen.DeviceName` aufgelöst. Fenster werden innerhalb der gewählten Ecke des Arbeitsbereichs mit 10 Pixel Abstand in Richtung Bildschirmmitte gestapelt; freigewordene Plätze werden wiederverwendet. Ist kein Platz vorhanden oder das Fenster größer als der Arbeitsbereich, schlägt `Show()` fehl. Die Reservierung berücksichtigt nur Fenster dieses Controls innerhalb desselben Prozesses und wird getrennt nach Monitor und Ecke geführt. Bereits geöffnete Fenster werden bei Änderungen der Monitoranordnung oder des Arbeitsbereichs nicht neu positioniert.
- Ein- und Ausblenden sind pro Fenster durch einen Zustandsautomaten getrennt. Beim Ausblenden werden laufendes Einblenden und Einschieben beendet. Wird das Schließen abgebrochen, bleibt das Fenster sichtbar. Der Reentrancy-Schutz betrifft dieselbe Komponenteninstanz während der Initialisierung; er ist keine Synchronisierung für gleichzeitige Aufrufe aus mehreren Threads.
- Jedes Fenster hält eine hochwertig skalierte Icon-Vorschau in der aktuellen Größe der Bildfläche vor. Bei Größenänderung wird sie ersetzt und beim Schließen freigegeben; das Ressourcenbild bleibt erhalten.
- Ein Theme wird bei `Show()` aufgelöst. Ein gesetztes `Theme` hat Vorrang vor `Design`; ohne gesetztes Theme werden die Presets `NotifyFormThemes.Bright`, `NotifyFormThemes.Colorful` oder `NotifyFormThemes.Dark` verwendet. Icon-Quellen und Theme-Schriften werden nicht vom Popup freigegeben; das Popup besitzt nur die skalierte Icon-Vorschau beziehungsweise eine eigene Schriftkopie.
- Das Ausgangslayout wird vor Textmessung und Reservierung anhand der Fenster-DPI skaliert. Der DPI-Awareness-Modus wird von der aufrufenden Anwendung bestimmt. Auf Windows-Versionen ohne `GetDpiForWindow` wird die System-DPI des Gerätekontexts verwendet; eine monitorbezogene Skalierung bei unterschiedlichen DPI ist mit diesem Rückfallpfad nicht nachgewiesen.
- Die Höhe wird vor der Platzreservierung anhand des Rich-Edit-Zeilenumbruchs und der Schrift im Gerätekontext berechnet. Sie ist auf den Arbeitsbereich begrenzt; längerer Text kann vertikal gescrollt werden. Die Prüfung mit unterschiedlichen Monitor-DPI hat noch keine vollständige DPI-Unterstützung nachgewiesen; die Positionierung bereits geöffneter Fenster wird bei DPI- oder Monitoränderungen nicht neu berechnet.

---

## 7. bereits umgesetzte Optimierungen

- Ein Zustandsautomat verhindert konkurrierende Animationen und weist verschachtelte `Show()`-Aufrufe während der Initialisierung ab.
- Animations- und Auto-Close-Timer laufen auf dem Formularthread und werden beim Entsorgen freigegeben.
- Benachrichtigungen werden innerhalb des Arbeitsbereichs des Mausmonitors gestapelt; Platzmangel wird gemeldet.
- Icons werden je Fenster skaliert und zwischengespeichert, das Layout wird anhand der Fenster-DPI angepasst und die Anwendungsschrift vor der Textmessung wiederhergestellt.
- Tests auf Monitoren mit 96 und 144 DPI decken ausgewählte .NET- und DPI-Konfigurationen ab; weitere Hosts und ältere Windows-Versionen sind nicht vollständig geprüft.
- Der simulierte Rückfall auf System-DPI belegt keine monitorbezogene Skalierung bei unterschiedlichen Monitor-DPI.
- `Nothing` wird als leerer Nachrichtentext angezeigt; lange Texte werden umgebrochen und bleiben scrollbar.
- Weitere Grenzen stehen in Abschnitt 6.

---

## 8. bereits umgesetzte Erweiterungen

- Die Positionierung unterstützt die vier Ecken der Arbeitsfläche sowie die Auswahl des Mausmonitors, des primären Monitors und eines benannten Monitors. Die Standardeinstellung bleibt die bisherige Anzeige unten rechts auf dem Mausmonitor.

```vb
Using notify As New NotifyForm()
    notify.Position = NotifyFormPosition.TopLeft
    notify.Monitor = NotifyFormMonitor.Primary
    notify.Show()
End Using
```

- Wiederverwendbare Design-Presets mit konsistenter Darstellung und austauschbaren Icon-Sets.

```vb
Dim icons As New NotifyFormIconSet(infoImage, questionImage, errorImage, warningImage)
Dim theme As New NotifyFormTheme(Color.Navy, Color.White, Color.DarkBlue, Color.White, Control.DefaultFont, icons)

Using notify As New NotifyForm()
    notify.Theme = theme
    notify.Style = NotifyFormStyle.Information
    notify.Show()
End Using
```

- Bei der Verwendung benutzerdefinierter Bilder bleibt deren Lebensdauer beim Aufrufer. Das Popup erzeugt für die Anzeige eine eigene skalierte Kopie.

## 9. geplante Erweiterungen

### 9.1. Queue-Manager für Benachrichtigungen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Mehrere Meldungen seriell/parallel verwalten.

**Umsetzung:** `NotificationManager` mit Priorität und Ablaufsteuerung.

### 9.2. Interaktive Aktionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Buttons/Links im Notification-Fenster.

**Umsetzung:** Action-Collection mit Callback-Ereignissen.

### 9.3. Fortschritts-Notification

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optionaler Progressbalken innerhalb der Benachrichtigung.

**Umsetzung:** Property `ProgressValue` + animiertes Repaint.
