# DriveWatcher Control

Ein Control zum Überwachen von logischen Laufwerken (Volumes) unter Windows.

Grundlage und Anregung für dieses Control stammen aus dem Internet.

[ActiveVB - VB.NET Tipp 0055: Hinzufügen und Entfernen von USB-Wechselmedien erkennen](http://www.activevb.de/tipps/vbnettipps/tipp0055.html)

Wenn ein neues Laufwerk angeschlossen oder erstellt wird (z. B. eine virtuelle Festplatte), wird ein Ereignis ausgelöst und es werden verschiedene Eigenschaften übergeben.

Wenn ein Laufwerk getrennt wird, wird ebenfalls ein Ereignis ausgelöst und der Laufwerksname übergeben.

DriveWatcher Control wurde mit folgenden Geräten getestet:

- USB-Stick
- CD- oder DVD-Laufwerk (fest verbaut oder über USB-Adapter)
- Festplatten über USB-Adapter
- USB-Floppylaufwerk
- Virtuelle Festplatte
- Netzlaufwerk

---

## 1. Konstruktoren

- `New()`: Initialisiert eine neue Instanz von `DriveWatcher` und erstellt ein Fenster für den Empfang von Geräteänderungen. Falls das Fenster nicht erstellt werden kann, kann eine `Win32Exception` auftreten.
- `New(container As IContainer)`: Initialisiert die Instanz und fügt sie dem angegebenen Komponentencontainer hinzu. `Nothing` ist zulässig und fügt die Instanz keinem Container hinzu. Fehler beim Hinzufügen werden weitergegeben; bereits angelegte Ressourcen werden dabei freigegeben. Auch bei diesem Konstruktor kann die Fenstererstellung eine `Win32Exception` auslösen.

---

## 2. Ereignisse

Ohne `SynchronizingObject` werden alle Ereignisse synchron auf dem Thread ausgelöst, der das Empfangsfenster erstellt hat. Bei einem konfigurierten Synchronisierungsobjekt erfolgt die Zustellung auf dessen Thread. Geschützte `On...`-Methoden, die von abgeleiteten Klassen direkt aufgerufen werden, verwenden ohne Synchronisierungsobjekt den jeweiligen aufrufenden Thread.

Bei den sechs Laufwerksereignissen werden gleiche Ereignisse desselben Laufwerks innerhalb von 200 Millisekunden nach der ersten zugelassenen Meldung unterdrückt. Laufwerksnamen werden ohne Beachtung der Groß-/Kleinschreibung verglichen; andere Laufwerke und Ereignistypen besitzen jeweils eigene Einträge. Ein entgegengesetzter Zustandswechsel (hinzugefügt/entfernt beziehungsweise Medium eingelegt/entfernt) hebt den Eintrag seines Ereignispartners auf, sodass beispielsweise Hinzufügen–Entfernen–Hinzufügen vollständig gemeldet wird. Unterdrückte Duplikate verlängern das Zeitfenster nicht. Die Prüfung erfolgt vor einer gegebenenfalls asynchronen Zustellung. Der Rohereignis-Feed wird nicht entprellt.

- `DriveAdded`: Wird ausgelöst, wenn ein logisches Laufwerk (Volume) hinzugefügt wurde.
- `DriveRemoved`: Wird ausgelöst, wenn ein logisches Laufwerk (Volume) entfernt wurde.
- `MediaInserted`: Wird ausgelöst, wenn ein Medium in einem bestehenden Wechsel-/CD-/DVD-Laufwerk eingelegt wurde.
- `MediaRemoved`: Wird ausgelöst, wenn ein Medium aus einem bestehenden Wechsel-/CD-/DVD-Laufwerk entfernt wurde.
- `NetworkDriveAdded`: Wird ausgelöst, wenn ein Netzlaufwerk hinzugefügt wurde.
- `NetworkDriveRemoved`: Wird ausgelöst, wenn ein Netzlaufwerk entfernt wurde.
- `RawDeviceEventReceived`: Wird bei aktiviertem `DiagnosticMode` für jede vom Empfangsfenster empfangene `WM_DEVICECHANGE`-Nachricht ausgelöst, auch bei aktivem Polling, für andere Gerätetypen und für unvollständige Meldungen. Laufwerksfilter und Entprellung gelten nicht. Die kopierten Ereignisdaten sind im Abschnitt [Hilfstypen/Strukturen](#5-hilfstypenstrukturen) unter `DriveWatcherRawDeviceEventArgs` beschrieben. Die Meldung wird vor der normalen Laufwerksverarbeitung zur Zustellung übergeben; bei asynchroner Zustellung hängt die tatsächliche Ausführungsreihenfolge vom Synchronisierungsobjekt ab.

Im nativen Modus wird bei einer gültigen Ankunfts- oder Entfernungsmeldung zunächst `DriveAdded` beziehungsweise `DriveRemoved` ausgelöst. Je nach Volume-Flags folgt zusätzlich das entsprechende Medien- oder Netzlaufwerkereignis. Filter und Entprellung werden für jedes Ereignis getrennt angewendet. Im Polling-Modus wird für eine erkannte Änderung dagegen nur das jeweils passende Laufwerks-, Medien- oder Netzlaufwerkereignis ausgelöst.

---

## 3. Eigenschaften

- `IncludeDriveTypes As DriveType()`: Zugelassene Laufwerkstypen. `Nothing` oder ein leeres Array deaktiviert den Typfilter (Standard). Ungültige Enumwerte lösen `InvalidEnumArgumentException` aus. Ein- und Ausgabe sind unabhängige Kopien.
- `IncludeLetters As Char()`: Zugelassene Laufwerksbuchstaben von `A` bis `Z`, ohne Beachtung der Groß-/Kleinschreibung. `Nothing` oder ein leeres Array deaktiviert den Buchstabenfilter (Standard). Jeder Eintrag wird mit `Char.ToUpperInvariant` in Großschreibung umgewandelt; liegt das Ergebnis außerhalb von `A` bis `Z`, wird `ArgumentException` ausgelöst. Ein- und Ausgabe sind unabhängige Kopien; zurückgegebene Buchstaben sind großgeschrieben.

Beide Filter gelten gemeinsam für die sechs Laufwerksereignisse, nicht aber für `RawDeviceEventReceived`, und werden vor der Entprellung und Zustellung geprüft. Das Setzen nach `Dispose()` löst `ObjectDisposedException` aus. Beim Ändern eines Filters wird der Entprellungsspeicher geleert; bereits zur Zustellung vorgemerkte Ereignisse behalten ihre ursprüngliche Filterentscheidung. Die Eigenschaften werden nicht vom Designer serialisiert.

```vb
DriveWatcher1.IncludeDriveTypes = {System.IO.DriveType.Removable}
DriveWatcher1.IncludeLetters = {"E"c, "F"c}
```

- `TraceLevel As System.Diagnostics.TraceLevel`: Instanzbezogene Diagnosestufe, standardmäßig `Off`. `Error` meldet Lesefehler mit Ereignistyp, Laufwerk, Feld, Ausnahmetyp und Meldung; `Warning` enthält derzeit dieselben Meldungen. `Info` ergänzt alle verarbeiteten Ereignisse einschließlich ihrer Unterdrückungsentscheidung; `Verbose` ergänzt native Volume-Rohmeldungen mit Windows-Ereigniscode, Laufwerksmaske und Flags. Diese instanzbezogenen Einträge enthalten einen UTC-Zeitstempel im Roundtrip-Format. Unabhängig davon ausgegebene Warnungen zu ungültigen Windows-Nachrichten verwenden dieses Format nicht. Ungültige Enumwerte lösen `InvalidEnumArgumentException` aus, das Setzen nach `Dispose()` löst `ObjectDisposedException` aus.

```vb
DriveWatcher1.TraceLevel = System.Diagnostics.TraceLevel.Verbose
```

- `DiagnosticMode As Boolean`: Aktiviert den Rohereignis-Feed; standardmäßig `False`. Die Einstellung ist unabhängig von `TraceLevel` und `PollingEnabled`. Das Ausschalten betrifft neue Meldungen, nicht bereits vorgemerkte Zustellungen. Nach `Dispose()` löst das Setzen `ObjectDisposedException` aus.
- `PollingEnabled As Boolean`: Aktiviert den Polling-Fallback; standardmäßig `False`. Beim Einschalten wird synchron ein Ausgangszustand gelesen, ohne Ereignisse auszulösen. Während Polling aktiv ist, ersetzt es die nativen Laufwerksereignisse; beim Ausschalten werden diese wieder verwendet. Der Rohereignis-Feed bleibt davon unabhängig. Das Setzen muss auf dem Thread des Empfangsfensters erfolgen; andernfalls wird `InvalidOperationException` ausgelöst. Ein erneutes Aktivieren während einer laufenden Abfrage ist nicht möglich. Das Ausschalten aus einem Ereignishandler ist zulässig. Nach `Dispose()` löst das Setzen `ObjectDisposedException` aus. Ein Fehler der initialen Aufzählung wird weitergegeben und der Modus bleibt ausgeschaltet.
- `PollingInterval As Integer`: Polling-Abstand in Millisekunden, standardmäßig `2000`. Positive Werte sind zulässig; andere lösen `ArgumentOutOfRangeException` aus. Änderungen erfolgen auf dem Thread des Empfangsfensters und gelten auch bei laufendem Polling. Andere Threads lösen `InvalidOperationException`, das Setzen nach `Dispose()` `ObjectDisposedException` aus.

```vb
DriveWatcher1.PollingInterval = 2000
DriveWatcher1.PollingEnabled = True
```

- `SynchronizingObject As System.ComponentModel.ISynchronizeInvoke`: Optionales Ziel für die Zustellung aller Laufwerks- und Rohereignisse; der Standardwert ist `Nothing`. `Nothing` stellt die direkte Zustellung wieder her. Ist `InvokeRequired` wahr, wird die Zustellung asynchron mit `BeginInvoke` vorgemerkt, andernfalls erfolgt sie direkt. Ein Windows Forms-Steuerelement muss bei der Zustellung ein bereits erstelltes Fensterhandle besitzen; andernfalls wird `InvalidOperationException` ausgelöst. Das Setzen nach `Dispose()` löst `ObjectDisposedException` aus. Die Eigenschaft wird zur Laufzeit gesetzt und nicht vom Designer serialisiert.

```vb
' Nach Erstellung des Formularhandles, zum Beispiel im Shown-Ereignis:
DriveWatcher1.SynchronizingObject = Me
```

---

## 4. Funktionen

- `Shared GetCurrentDrives() As IReadOnlyList(Of DriveWatcherDriveSnapshot)`: Ermittelt synchron alle von `DriveInfo.GetDrives()` gemeldeten logischen Laufwerke und liest deren Metadaten. Die Liste und ihre Einträge sind schreibgeschützt. Erwartete Fehler einzelner Felder stehen in `ReadErrors`; Fehler beim Aufzählen und unerwartete Fehler werden weitergegeben. Die Methode benötigt keine Instanz, verwendet keine Ereignisfilter und verändert weder Ereignisse noch deren Typcache.
- `Dispose()`: Die von `Component` geerbte Methode meldet die internen Ereignishandler ab und gibt das Empfangsfenster sowie die verwalteten Komponenten frei. Vorgemerkte Zustellungen werden bei ihrer Ausführung auf Freigabe geprüft und gegebenenfalls verworfen. Da die anschließende Handlerausführung außerhalb der Sperre erfolgt, kann eine Zustellung nach erfolgreicher Prüfung auch während oder nach einer gleichzeitigen Freigabe beginnen oder weiterlaufen. Die Referenz auf das Synchronisierungsobjekt wird entfernt; das Objekt selbst wird nicht freigegeben. Ein mehrfacher Aufruf ist zulässig. Ein Komponentencontainer gibt die bei ihm angemeldete Instanz ebenfalls frei, wenn er selbst freigegeben wird.

---

## 5. Hilfstypen/Strukturen

Die folgenden öffentlichen Typen sind in `DriveWatcher` verschachtelt und außerhalb der Klasse beispielsweise als `DriveWatcher.DriveWatcherAddedEventArgs` ansprechbar.

- `DriveWatcherDriveSnapshot`: Unveränderliche Laufwerksinformationen, die von `DriveWatcher.GetCurrentDrives()` ermittelt werden. Jede Instanz enthält den Zustand zum jeweiligen Abfragezeitpunkt und gegebenenfalls feldbezogene Lesefehler.
  - **Konstruktoren:** Es gibt keinen öffentlichen Konstruktor. Instanzen werden durch `DriveWatcher.GetCurrentDrives()` erstellt.
  - **Ereignisse:** Keine.
  - **Eigenschaften:**
    - `DriveName As String`: Betriebssystemname des Laufwerks, beispielsweise `C:\`.
    - `DriveType As System.IO.DriveType`: Laufwerkstyp; bei einem Lesefehler `Unknown`.
    - `IsReady As Boolean`: Bereitschaft zum Zeitpunkt der Abfrage; bei einem Lesefehler `False`.
    - `VolumeLabel As String` und `DriveFormat As String`: Bezeichnung und Dateisystem; bei nicht verfügbarem Wert jeweils eine leere Zeichenfolge.
    - `AvailableFreeSpace As Long`, `TotalFreeSpace As Long` und `TotalSize As Long`: Verfügbarer Benutzerspeicher, gesamter freier Speicher und Gesamtgröße in Bytes; bei nicht verfügbarem Wert jeweils `0`.
    - `ReadErrors As IReadOnlyDictionary(Of String, Exception)`: Schreibgeschützte Zuordnung fehlgeschlagener Einzelabfragen. Der Schlüssel ist der Eigenschaftsname; `DriveInfo` bezeichnet einen Fehler beim Erstellen der Laufwerksabfrage.
    - Alle Eigenschaften sind schreibgeschützt. Bei nicht bereitem Laufwerk werden Bezeichnung, Dateisystem und Speichergrößen nicht gelesen; eine leere Fehlerzuordnung bestätigt daher nicht, dass diese Werte verfügbar waren.
  - **Funktionen:** Keine eigenen öffentlichen Methoden.
  - **Hilfstypen/Strukturen:** Keine.
  - **Hinweise:** Die Werte werden nacheinander gelesen und sind nicht atomar. `AvailableFreeSpace` kann wegen Benutzerkontingenten von `TotalFreeSpace` abweichen. Die Daten werden nach Erstellung nicht aktualisiert; für neue Werte ist ein erneuter Aufruf erforderlich.
- `DriveWatcherRawDeviceEventArgs`: Unveränderliche Ereignisdaten einer vom Empfangsfenster beobachteten `WM_DEVICECHANGE`-Nachricht. Sie werden bei aktiviertem `DriveWatcher.DiagnosticMode` über `RawDeviceEventReceived` bereitgestellt.
  - **Konstruktoren:** Es gibt keinen öffentlichen Konstruktor. Die Komponente erstellt die Ereignisdaten beim Empfang der Nachricht.
  - **Ereignisse:** Keine.
  - **Eigenschaften:**
    - `EventCode As Long`: Numerischer Wert von `wParam`, beispielsweise `&H8000` für Ankunft oder `&H8004` für vollständige Entfernung.
    - `DeviceType As Integer?`: Gerätetyp aus einem gültigen Header einer Ankunfts- oder vollständigen Entfernungsmeldung, beispielsweise `2` für ein Volume. Ist der Header nicht verfügbar oder wird für den Ereigniscode nicht ausgewertet, ist der Wert `Nothing`.
    - `UnitMask As Integer?`: Unveränderte 32-Bit-Bitmaske einer ausreichend langen Volume-Struktur. Bit 0 steht für A, Bit 25 für Z. Auch eine ungültige oder mehrere Laufwerke umfassende Maske wird unverändert gemeldet. Ohne gültige Volume-Struktur ist der Wert `Nothing`.
    - `Flags As Short?`: Unveränderte 16-Bit-Volume-Flags. Bit 0 kennzeichnet einen Medienwechsel, Bit 1 ein Netzlaufwerk. Ohne gültige Volume-Struktur ist der Wert `Nothing`. Das Vorzeichen ändert das native Bitmuster nicht.
    - `TimestampUtc As DateTimeOffset`: Zeitpunkt der Erfassung auf dem Empfangsthread mit UTC-Offset null.
    - Alle Eigenschaften sind schreibgeschützt. `Nothing` unterscheidet ein nicht verfügbares Feld von einem gelesenen Wert `0`.
  - **Funktionen:** Keine eigenen öffentlichen Funktionen.
  - **Hilfstypen/Strukturen:** Keine.
  - **Hinweise:**
    - Der Feed enthält alle empfangenen `WM_DEVICECHANGE`-Codes, unabhängig von Laufwerksfiltern, Entprellung und Polling. Andere Windows-Nachrichten und rein durch Polling erkannte Änderungen erzeugen keine Rohereignisse.
    - Bei Ankunft und vollständiger Entfernung werden vorhandene Header und Volume-Strukturen nach den Größenprüfungen der Komponente kopiert. Für andere Ereigniscodes werden keine `lParam`-Strukturen ausgewertet. Das Ereignis stellt keine nativen Zeiger oder vollständigen gerätespezifischen Nutzdaten bereit.
    - `SynchronizingObject` steuert die Zustellung. Ein vorgemerktes Ereignis behält seine kopierten Werte auch nach Rückkehr aus der Fensterprozedur; die Freigabeprüfung erfolgt wie bei `Dispose()` beschrieben.
    - Die Zustellung vor der normalen Laufwerksverarbeitung erfolgt synchron oder wird asynchron vorgemerkt. Handlerfehler folgen den Zustellungs- und Windows-Forms-Fehlerregeln der Komponente.
- `DriveWatcherAddedEventArgs`: Enthält `DriveName`, `DriveType`, `IsReady`, `IsNetwork`, `VolumeSerialNumber`, `VolumeLabel`, `DriveFormat`, `AvailableFreeSpace`, `TotalFreeSpace` und `TotalSize`. Die öffentlichen Konstruktoren sind `New()`, `New(DriveName As String)`, `New(DriveName As String, DriveType As DriveType)` und `New(DriveName As String, DriveType As DriveType, IsReady As Boolean)`. Sie prüfen die Argumente nicht und führen keine Systemabfragen durch. Konstruktoren mit Typ initialisieren `IsNetwork` anhand dieses Typs; die Eigenschaften sind anschließend unabhängig voneinander veränderbar.
- `VolumeSerialNumber As UInteger?`: Die von Windows gemeldete Volumeseriennummer, nicht die Hardware-Seriennummer. `Nothing` bedeutet, dass sie nicht gelesen wurde oder die Abfrage fehlgeschlagen ist; auch `0` kann eine gültige Seriennummer sein. Sie wird nur bei bereitem Laufwerk abgefragt. Ein Fehler steht unter `VolumeSerialNumber` in `ReadErrors`.
- `IsNetwork As Boolean`: Bei gelesenen Ereignisdaten anhand von `DriveType.Network` gesetzt; für `NetworkDriveAdded` auch dann `True`, wenn die Typabfrage fehlschlägt. Bei unbekanntem Typ anderer Ereignisse ist der Wert `False`.
- `DriveWatcherAddedEventArgs.ReadErrors As IReadOnlyDictionary(Of String, Exception)`: Schreibgeschützte Fehlerzuordnung für Systemabfragen. Der Schlüssel ist der Name der betroffenen Eigenschaft; `DriveInfo` bezeichnet einen Fehler beim Erstellen der Abfrage. Bei selbst erstellten Ereignisdaten ist die Zuordnung leer. Fehlgeschlagene Felder behalten ihren neutralen Wert (`Unknown`, `False`, leere Zeichenfolge oder `0`). Bei nicht bereitem Laufwerk werden Detailfelder nicht abgefragt. Ein leeres Wörterbuch bedeutet dabei nicht, dass die Detailwerte gelesen wurden.
- `DriveWatcherRemovedEventArgs`: Enthält die veränderbare Eigenschaft `DriveName As String`; beim Entfernen sind keine Metadatenabfragen erforderlich. Die öffentlichen Konstruktoren `New()` und `New(DriveName As String)` führen keine Argumentprüfung oder Systemabfrage durch.
- `DriveWatcherEventType`: Öffentliche Enumeration mit den Werten `Added = 0`, `Removed = 1`, `NetworkAdded = 2`, `NetworkRemoved = 3`, `MediaInserted = 4` und `MediaRemoved = 5`. Sie bezeichnet die intern entprellten Ereignistypen.
- `DriveWatcherEventDebouncer`: Öffentliche Hilfsklasse mit parameterlosem Konstruktor `New()`. Die für Prüfung und Zurücksetzen verwendeten Methoden sind nicht öffentlich; die Komponente verwaltet ihre eigene Instanz.
- `DriveWatcherInfoSnapshotReader`: Öffentliche Hilfsklasse ohne öffentlichen Konstruktor oder eigene öffentliche Methoden. Die Laufwerksabfrage wird über `DriveWatcher.GetCurrentDrives()` bereitgestellt.
- `IDriveWatcherDriveInfoSource`: Öffentliche Schnittstelle für eine Laufwerksdatenquelle mit den schreibgeschützten Eigenschaften `DriveType As DriveType`, `IsReady As Boolean`, `VolumeLabel As String`, `AvailableFreeSpace As Long`, `TotalFreeSpace As Long`, `TotalSize As Long`, `DriveFormat As String` und `VolumeSerialNumber As UInteger`. Die vorhandenen Methoden zur Übergabe einer Datenquelle sind nicht öffentlich.

---

## 6. Hinweise

- Das Control reagiert auf Laufwerksänderungen des Betriebssystems und meldet diese über die genannten Ereignisse.
- Die Informationen hinzugefügter Laufwerke werden unabhängig voneinander gelesen. Erwartete Zugriffs- und Systemfehler stehen in `ReadErrors`; andere Felder bleiben erhalten. `IsReady` kann vom Betriebssystem auch ohne Ausnahme `False` melden, sodass die Ursache nicht immer erkennbar ist. Unerwartete Ausnahmen werden nicht unterdrückt. Die Komponente führt keine WMI-Abfragen durch.
- `GetCurrentDrives()` liest Laufwerke und Eigenschaften nacheinander. Das Ergebnis ist daher keine atomare Momentaufnahme; Laufwerke können während der Abfrage verschwinden und Speicherwerte sich ändern. Die synchrone Abfrage kann insbesondere bei Netzlaufwerken dauern.
- Nur Ankunfts- und vollständige Entfernungsbenachrichtigungen mit gültiger Volume-Struktur werden zu Laufwerksereignissen ausgewertet. Fehlende oder zu kurze Strukturen und ungültige Laufwerksmasken werden über `Trace.TraceWarning` gemeldet. Bei mehreren gesetzten Laufwerksbits wird weiterhin das erste ausgewertet. Der Rohfeed enthält dagegen die vollständige Bitmaske und meldet auch andere `WM_DEVICECHANGE`-Codes. Für andere Codes werden keine `lParam`-Strukturen ausgewertet; die optionalen Strukturfelder sind dann `Nothing`.
- Jede Instanz besitzt genau ein eigenes unsichtbares Empfangsfenster. Windows sendet die standardmäßigen Volume-Benachrichtigungen an dieses Fenster; eine zusätzliche Geräteanmeldung ist dafür nicht erforderlich.
- Das Fenster wird auf dem Thread erstellt, der den Konstruktor aufruft. Für den automatischen Empfang muss dieser Thread eine Windows-Nachrichtenschleife betreiben. `Dispose()` sollte auf demselben Thread aufgerufen werden, damit das Fenster unmittelbar zerstört und der dort betriebene Polling-Timer freigegeben wird; bei einem Aufruf von einem anderen Thread kann sich die Zerstörung des Fensters bis zur Verarbeitung einer Fensternachricht verzögern.
- Der Polling-Timer benötigt ebenfalls die Nachrichtenschleife des Fensterthreads. Die Abfragen laufen dort synchron und können insbesondere bei Netzlaufwerken die Oberfläche blockieren; das Intervall ist kein garantierter Höchstabstand. Zwischen zwei Abfragen vollständig abgeschlossene Zustandswechsel und Medienwechsel ohne erkennbare Bereitschaftsänderung können nicht erkannt werden. Die Momentaufnahmen sind nicht atomar.
- Polling meldet neue beziehungsweise entfernte Netzwerk- und andere Laufwerke getrennt. Bei bereits vorhandenen Wechsel- und CD-/DVD-Laufwerken wird ein Wechsel der Bereitschaft als Medienwechsel gemeldet; ein neues oder entferntes Laufwerk erzeugt nur das jeweilige Laufwerksereignis. Fehler bei Typ- oder Bereitschaftsabfragen erhalten den letzten bekannten Wert für den Vergleich, statt einen Medienwechsel zu erfinden. `IsReady = False` ohne Lesefehler bleibt eine gültige Beobachtung. Ereignisfilter, Entprellung und `SynchronizingObject` gelten auch im Polling-Modus. Beim Start und beim Ausschalten wird der Entprellungsspeicher geleert; bereits vorgemerkte Zustellungen bleiben bestehen.
- Ein Fehler bei der Laufwerksaufzählung wird beim Einschalten direkt und bei einem Timer-Tick gemäß der Windows-Forms-Fehlerbehandlung weitergegeben; der letzte erfolgreiche Vergleichszustand bleibt erhalten. Feldbezogene Lesefehler erscheinen in den Ereignisdaten und ab `TraceLevel.Error` bei jedem Polling-Durchlauf in der Diagnose. Beim Ausschalten oder Freigeben wird der Timer beendet und der Vergleichszustand verworfen.
- Das Synchronisierungsobjekt muss während der Zustellung verfügbar bleiben; sein Thread benötigt für asynchrone Aufrufe eine Nachrichtenschleife. Eine Änderung von `SynchronizingObject` betrifft nachfolgende Ereignisse, nicht bereits vorgemerkte Zustellungen. Die Handlerliste wird erst bei der tatsächlichen Zustellung ausgewertet.
- Fehler beim Vormerken werden weitergegeben. Ausnahmen asynchroner Handler folgen der Fehlerbehandlung des jeweiligen `ISynchronizeInvoke`-Objekts; bei Windows Forms erfolgt diese über den zugehörigen Thread. Für den nativen Nachrichtenweg gelten außerdem die Fehlerbehandlungsregeln von Windows Forms.
- Der Rohfeed verarbeitet nur tatsächlich am Empfangsfenster eintreffende Nachrichten und ergänzt keine künstlichen Meldungen aus dem Polling. Ohne `SynchronizingObject` laufen Rohhandler synchron vor der normalen Nachrichtenverarbeitung; ihre Ausnahmen können diese unterbrechen. Bei hohem Nachrichtenaufkommen können viele asynchrone Zustellungen vorgemerkt werden. Der Feed ist nicht von `TRACE` oder einem Trace-Listener abhängig.
- Die Komponente ist für Windows und Windows Forms vorgesehen.
- Das Entprellungsfenster verwendet eine monotone Zeitmessung und ist nicht konfigurierbar. Abgelaufene Einträge werden bei nachfolgenden Ereignissen entfernt; beim Freigeben wird der Cache geleert.
- Für Entfernungen wird der zuletzt bei einem Hinzufüge- oder Einlegeereignis beobachtete Typ verwendet, auch wenn dieses Ereignis herausgefiltert wurde. Ist keiner bekannt, gilt `DriveType.Unknown`. Für Netzlaufwerk-Ereignisse gilt `DriveType.Network`. Der letzte Typ bleibt bis zu einer erneuten Beobachtung gespeichert und kann bei nicht beobachteten Zustandswechseln veraltet sein. Soll eine Entfernung ohne bekannten Typ zugelassen werden, muss `Unknown` im Typfilter enthalten sein oder der Typfilter deaktiviert werden.
- Die optionale Diagnose schreibt synchron auf dem empfangenden beziehungsweise aufrufenden Thread über `System.Diagnostics.Trace.Listeners`. Die Anwendung verwaltet ihre Listener selbst; sie muss einen geeigneten Listener konfigurieren und bei Bedarf leeren. Trace-Ausgaben benötigen ein mit `TRACE` kompiliertes Control. Listenerfehler werden nicht abgefangen und können die Ereignisverarbeitung unterbrechen. Ausnahmetexte und Laufwerksnamen können sensible Informationen enthalten. Die vorhandenen Warnungen bei ungültigen Windows-Nachrichten bleiben unabhängig von `TraceLevel` aktiv.

---

Das folgende Beispiel filtert auf Wechselmedien, stellt die Ereignisse auf dem UI-Thread zu und verwendet Polling anstelle der nativen Geräteereignisse. `PollingEnabled` und `PollingInterval` müssen auf dem Thread des Empfangsfensters gesetzt werden; deshalb erfolgt die Konfiguration im `Shown`-Ereignis.

```vb
Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
    AddHandler DriveWatcher1.DriveAdded, AddressOf DriveWatcher1_DriveAdded

    DriveWatcher1.SynchronizingObject = Me
    DriveWatcher1.IncludeDriveTypes = {IO.DriveType.Removable}
    DriveWatcher1.PollingInterval = 2000
    DriveWatcher1.PollingEnabled = True
End Sub

Private Sub DriveWatcher1_DriveAdded(sender As Object, e As DriveWatcher.DriveWatcherAddedEventArgs)
    If e.IsReady Then
        DriveLabel.Text = $"{e.DriveName}: {e.VolumeLabel} ({e.TotalSize} Bytes)"
    Else
        DriveLabel.Text = $"{e.DriveName} ist noch nicht bereit."
    End If
End Sub
```

Für eine einmalige, synchrone Übersicht ohne Ereignisüberwachung steht `DriveWatcher.GetCurrentDrives()` zur Verfügung. Feldbezogene Lesefehler werden in `ReadErrors` des jeweiligen `DriveWatcherDriveSnapshot` abgelegt.

```vb
For Each drive In DriveWatcher.GetCurrentDrives()
    Debug.WriteLine($"{drive.DriveName}: {drive.DriveType}, bereit={drive.IsReady}")
Next
```

---

## 7. bereits umgesetzte Optimierungen

- Gleiche Laufwerksereignisse werden je Laufwerk und Ereignistyp innerhalb von 200 ms dedupliziert; entgegengesetzte Zustandswechsel geben sie wieder frei.
- Das optionale `SynchronizingObject` ermöglicht die asynchrone Zustellung auf dessen Thread, ohne dieses erfolgen Geräteereignisse auf dem Thread des Empfangsfensters.
- Bei der Ausführung vorgemerkter Zustellungen wird geprüft, ob `Dispose` bereits erfolgt ist. Laufwerksinformationen werden unabhängig abgefragt, erwartete Fehler über `ReadErrors` bereitgestellt und ungültige Win32-Nachrichten diagnostiziert, WMI wird nicht verwendet.
- Pro Instanz wird ein Empfangsfenster kontrolliert angelegt und freigegeben. Das standardmäßig deaktivierte `TraceLevel` ermöglicht abgestufte Diagnoseausgaben.

---

## 8. bereits umgesetzte Erweiterungen

- `IncludeDriveTypes` und `IncludeLetters` filtern Ereignisse
- `GetCurrentDrives()` liefert Laufwerkssnapshots mit Metadaten und Lesefehlern.
- Erweiterte Ereignisdaten enthalten eine optionale Volumeseriennummer und `IsNetwork`.
- Der Polling-Modus meldet Zustandsänderungen über die vorhandenen Mechanismen
- `DiagnosticMode` stellt zusätzlich kopierte native Rohereignisdaten bereit.

## 9. geplante Erweiterungen

Derzeit sind keine Erweiterungen aufgeführt.
