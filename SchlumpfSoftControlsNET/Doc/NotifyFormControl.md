# NotifyFormControl

Ein Control zum Anzeigen von Benachrichtigungsfenstern.

Der ursprüngliche Code zu diesem Projekt stammt aus einer nicht mehr verfügbaren Quelle.

## 1. Konstruktoren

- `New()`: Initialisiert eine neue Instanz von `NotifyForm` mit den nachfolgend genannten Standardwerten. Parameter sind nicht erforderlich.

---

## 2. Ereignisse

- `NotifyForm` deklariert keine eigenen öffentlichen Ereignisse. Als `Component` erbt die Klasse unter anderem das Ereignis `Disposed`.

---

## 3. Eigenschaften

- `Design`: Legt das Preset fest (`Bright`, `Colorful`, `Dark`); Standard ist `Bright`. Nicht definierte Werte verwenden ebenfalls `Bright`. Ein explizites `Theme` hat Vorrang.
- `Position`: Legt die Ecke der Arbeitsfläche fest (`TopLeft`, `TopRight`, `BottomLeft`, `BottomRight`). Standard ist `BottomRight`.
- `Monitor`: Legt den Zielmonitor fest (`Mouse`, `Primary` oder `Named`). Standard ist `Mouse`.
- `MonitorName`: Enthält bei `Monitor = Named` den Gerätenamen des Zielmonitors, beispielsweise `\\.\DISPLAY1`; Standard ist `Nothing`. Der Vergleich erfolgt ohne Beachtung der Groß-/Kleinschreibung. Ein fehlender oder unbekannter Gerätename löst bei `Show()` eine `InvalidOperationException` aus.
- `Message`: Legt den Benachrichtigungstext fest; Standard ist `Mitteilung`. `Nothing` wird bei der Anzeige wie ein leerer Text behandelt; lange Texte werden umgebrochen.
- `ShowTime`: Legt die Verzögerung bis zum automatischen Ausblenden in Millisekunden fest; Standard ist 5000. Bei `0` oder negativen Werten erfolgt kein automatisches Schließen.
- `Style`: Legt das anzuzeigende Symbol fest (`Information`, `Question`, `CriticalError`, `Exclamation`); Standard ist `Information`. Nicht definierte Werte zeigen kein Symbol.
- `Theme`: Legt ein vollständiges Theme mit Farben, Schrift und Icon-Set fest. Bei `Nothing` wird das zu `Design` passende Preset verwendet; ein explizites Theme hat Vorrang vor `Design`.
- `Title`: Legt den Text der Titelzeile fest; Standard ist `Titel`.

---

## 4. Funktionen

- `Show()`: Initialisiert und öffnet ein nicht modales Meldungsfenster mit den aktuellen Einstellungen. Spätere Aufrufe öffnen weitere unabhängige Fenster. Eine `InvalidOperationException` tritt bei verschachtelter Initialisierung derselben Instanz, ungültiger Monitorauswahl, fehlendem benanntem Monitor, fehlendem Platz oder einer Fenster-DPI von 0 auf. Bei einem Initialisierungsfehler wird das angelegte Formular freigegeben und der Fehler weitergegeben.

---

## 5. Hilfstypen/Strukturen

- `NotifyForm.NotifyFormStyle`: Definiert die vier unterstützten Symboltypen.
- `NotifyForm.NotifyFormDesign`: Definiert die drei Design-Presets.
- `NotifyForm.NotifyFormThemes.NotifyFormTheme`: Speichert `BackgroundColor`, `TextFieldColor`, `TitleBarColor`, `FontColor`, `Font` und `Icons` als schreibgeschützte Eigenschaften. Der Konstruktor `New(backgroundColor, textFieldColor, titleBarColor, fontColor, font, icons)` löst für `font` oder `icons` gleich `Nothing` eine `ArgumentNullException` aus. Die übergebene Schrift wird vom Theme nicht freigegeben.
- `NotifyForm.NotifyFormThemes.NotifyFormIconSet`: Ordnet den vier Stilen die schreibgeschützten Eigenschaften `Information`, `Question`, `CriticalError` und `Exclamation` zu. `New(information, question, criticalError, exclamation)` löst eine `ArgumentNullException` aus, wenn ein Bild `Nothing` ist. Die Bilder werden vom Icon-Set nicht freigegeben.
- `NotifyForm.NotifyFormThemes`: Stellt die gemeinsam verwendeten Presets `Bright`, `Colorful` und `Dark` bereit.
- `NotifyForm.NotifyFormPosition`: Definiert die vier unterstützten Ecken und die jeweilige Stapelrichtung.
- `NotifyForm.NotifyFormMonitor`: Definiert die Auswahl des Mausmonitors, des primären Monitors oder eines benannten Monitors.

---

## 6. Hinweise

- Die Komponente liegt im Namespace `SchlumpfSoft.ControlsNET.NotifyFormControl`, verwendet Windows Forms und `System.Drawing` und ist für Windows vorgesehen. Die Aufzählungen und `NotifyFormThemes` sind in `NotifyForm` verschachtelt; `NotifyFormTheme` und `NotifyFormIconSet` liegen innerhalb von `NotifyFormThemes`.
- `ShowTime <= 0` deaktiviert das automatische Schließen des Benachrichtigungsfensters; ein manuelles Schließen über das `X` startet das Ausblenden.
- Standardmäßig wird beim Aufruf der Monitor unter dem Mauszeiger verwendet. Mit `Monitor = Primary` wird der primäre Monitor gewählt; mit `Monitor = Named` wird `MonitorName` als `Screen.DeviceName` aufgelöst. Fenster werden innerhalb der gewählten Ecke des Arbeitsbereichs mit 10 Pixel Abstand in Richtung Bildschirmmitte gestapelt; freigewordene Plätze werden wiederverwendet. Ist kein Platz vorhanden oder das Fenster größer als der Arbeitsbereich, schlägt `Show()` fehl. Die Reservierung berücksichtigt nur Fenster dieses Controls innerhalb desselben Prozesses und wird getrennt nach Monitor und Ecke geführt. Bereits geöffnete Fenster werden bei Änderungen der Monitoranordnung oder des Arbeitsbereichs nicht neu positioniert.
- Ein- und Ausblenden sind pro Fenster durch einen Zustandsautomaten getrennt. Beim Ausblenden werden laufendes Einblenden und Einschieben beendet. Wird das Schließen abgebrochen, bleibt das Fenster sichtbar. Der Reentrancy-Schutz betrifft dieselbe Komponenteninstanz während der Initialisierung; die gemeinsam verwendeten Anzeigeparameter und der Schutz synchronisieren gleichzeitige Aufrufe verschiedener Threads oder Instanzen nicht. Die Anwendung muss für einen geeigneten Windows-Forms-UI-Thread mit Nachrichtenverarbeitung sorgen und gleichzeitige Initialisierungen vermeiden.
- Jedes Fenster hält eine hochwertig skalierte Icon-Vorschau in der aktuellen Größe der Bildfläche vor. Bei Größenänderung wird sie ersetzt und beim Schließen freigegeben; das Ressourcenbild bleibt erhalten.
- Ein Theme wird bei `Show()` aufgelöst. Ein gesetztes `Theme` hat Vorrang vor `Design`; ohne gesetztes Theme wird das entsprechende Preset verwendet. Icon-Quellen und Theme-Schriften werden nicht vom Popup freigegeben. Für die Anzeige werden eine skalierte Icon-Vorschau und eine eigene Schriftkopie erzeugt; die Vorschaubitmap wird beim Entsorgen ausdrücklich freigegeben.
- Das Ausgangslayout wird vor Textmessung und Reservierung anhand der Fenster-DPI skaliert. Der DPI-Awareness-Modus wird von der aufrufenden Anwendung bestimmt. Auf Windows-Versionen ohne `GetDpiForWindow` wird die System-DPI des Gerätekontexts verwendet; eine monitorbezogene Skalierung bei unterschiedlichen DPI ist mit diesem Rückfallpfad nicht nachgewiesen.
- Die Höhe wird vor der Platzreservierung anhand des Rich-Edit-Zeilenumbruchs und der Schrift im Gerätekontext berechnet. Der Textbereich wird anhand des Arbeitsbereichs begrenzt; die skalierte Mindestgröße des Fensters bleibt erhalten. Passt das Fenster deshalb nicht in den Arbeitsbereich, schlägt die Reservierung fehl. Längerer Text kann vertikal gescrollt werden. Die Prüfung mit unterschiedlichen Monitor-DPI hat noch keine vollständige DPI-Unterstützung nachgewiesen; die Positionierung bereits geöffneter Fenster wird bei DPI- oder Monitoränderungen nicht neu berechnet.

---

## 7. bereits umgesetzte Optimierungen

- Ein Zustandsautomat verhindert konkurrierende Animationen und weist verschachtelte `Show()`-Aufrufe während der Initialisierung ab.
- Animations- und Auto-Close-Timer laufen auf dem Formularthread und werden beim Entsorgen freigegeben.
- Benachrichtigungen werden innerhalb des Arbeitsbereichs des gewählten Monitors gestapelt; Platzmangel wird gemeldet.
- Icons werden je Fenster skaliert und zwischengespeichert, das Layout wird anhand der Fenster-DPI angepasst und die Anwendungsschrift vor der Textmessung wiederhergestellt.
- Vorhandene Tests prüfen unter anderem Fenster-DPI und Layout; deren erfolgreiche Ausführung auf bestimmten Monitor- und Hostkonfigurationen ist separat nachzuweisen.
- Der simulierte Rückfall auf System-DPI belegt keine monitorbezogene Skalierung bei unterschiedlichen Monitor-DPI.
- `Nothing` wird als leerer Nachrichtentext angezeigt; lange Texte werden umgebrochen und bleiben scrollbar.
- Weitere Grenzen stehen in Abschnitt 6.

---

## 8. bereits umgesetzte Erweiterungen

- Die Positionierung unterstützt die vier Ecken der Arbeitsfläche sowie die Auswahl des Mausmonitors, des primären Monitors und eines benannten Monitors. Die Standardeinstellung bleibt die bisherige Anzeige unten rechts auf dem Mausmonitor.

```vb
Imports SchlumpfSoft.ControlsNET.NotifyFormControl

Using notify As New NotifyForm()
    notify.Position = NotifyForm.NotifyFormPosition.TopLeft
    notify.Monitor = NotifyForm.NotifyFormMonitor.Primary
    notify.Show()
End Using
```

- Wiederverwendbare Design-Presets mit konsistenter Darstellung und austauschbaren Icon-Sets.

```vb
Imports System.Drawing
Imports System.Windows.Forms
Imports SchlumpfSoft.ControlsNET.NotifyFormControl

' Die vier Image-Instanzen werden vom Aufrufer bereitgestellt und verwaltet.
Dim icons As New NotifyForm.NotifyFormThemes.NotifyFormIconSet(infoImage, questionImage, errorImage, warningImage)
Dim theme As New NotifyForm.NotifyFormThemes.NotifyFormTheme(Color.Navy, Color.White, Color.DarkBlue, Color.White, Control.DefaultFont, icons)

Using notify As New NotifyForm()
    notify.Theme = theme
    notify.Style = NotifyForm.NotifyFormStyle.Information
    notify.Show()
End Using
```

- Bei der Verwendung benutzerdefinierter Bilder bleibt deren Lebensdauer beim Aufrufer. Das Popup erzeugt für die Anzeige eine eigene skalierte Kopie.

## 9. geplante Erweiterungen

### 9.1 Queue-Manager für Benachrichtigungen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Mehrere Meldungen seriell/parallel verwalten.

**Auswirkung:** Die direkte Verwendung von `Show()` soll weiterhin möglich bleiben; Reihenfolge und Lebensdauer verwalteter Meldungen wären zusätzlich zu koordinieren.

**Umsetzungsschritte:**

1. Anforderungen an Prioritäten und gleichzeitige Anzeigen festlegen.
2. `NotificationManager` mit Warteschlange und Ablaufsteuerung implementieren.
3. Reihenfolge, Platzmangel und Abschlussbehandlung testen.

### 9.2 Interaktive Aktionen

**Status:** &#x1F4A1; offen.

**Vorschlag:** Buttons/Links im Notification-Fenster.

**Auswirkung:** Zusätzliche Bedienelemente beeinflussen Layout, Tastaturbedienung und Lebensdauer des Fensters.

**Umsetzungsschritte:**

1. Aktionsmodell und Callback-Verhalten festlegen.
2. Bedienelemente und Ereignisse ergänzen.
3. Bedienbarkeit, Layout und Callback-Verhalten testen.

### 9.3 Fortschritts-Notification

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optionaler Progressbalken innerhalb der Benachrichtigung.

**Auswirkung:** Laufende Fortschrittsänderungen benötigen eine Aktualisierung auf dem Formularthread und zusätzlichen Platz im Layout.

**Umsetzungsschritte:**

1. Wertebereich und Aktualisierungsmodell für `ProgressValue` festlegen.
2. Fortschrittsanzeige und Aktualisierung implementieren.
3. Grenzwerte, Threadzugriff und Darstellung testen.
