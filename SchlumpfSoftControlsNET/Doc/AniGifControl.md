# AniGifControl

Ein Control zum Anzeigen von animierten GIF-Grafiken.

Grundlage und Anregung für dieses Steuerelement stammen aus dem Buch **"Visual Basic 2015 - Grundlagen und Profiwissen"** von Walter Dobrenz und Thomas Gewinnus.

Der ursprüngliche Quelltext wurde verändert und um weitere Funktionen erweitert.

> &#x26A0; **Hinweis**
>
> Dieser Code sollte für mich als Übung dienen und ich denke das er auch für andere Anfänger interessant sein dürfte.

Weitere Infos unter:

[HANSER Fachbuch](https://www.hanser-fachbuch.de/fachbuch/artikel/9783446446052)

[Buchleser freigegeben auf onedrive](https://onedrive.live.com/?id=root&cid=D73E81A6F971DBA7&qt=people&personId=de18bb46da92110)

## 1. Konstruktoren

- `New()`: Initialisiert eine neue Instanz des Controls und setzt die Standarddarstellung.

---

## 2. Ereignisse

- `NoAnimation`: Wird ausgelöst, wenn bei gewünschter Wiedergabe und sichtbarem Control die Grafik nicht animiert werden kann. Eine gleichwertige FPS-Zuweisung löst keine erneute Prüfung aus.
- `AutoPlayChanged`: Wird ausgelöst, wenn sich die Eigenschaft `AutoPlay` geändert hat.
- `AnimationStarted`: Wird ausgelöst, wenn die Animation startet oder nach einer Unterbrechung fortgesetzt wird. Reine Timingänderungen bei weiterlaufender Wiedergabe lösen das Ereignis nicht aus.
- `AnimationStopped`: Wird ausgelöst, wenn eine laufende Animation angehalten oder gestoppt wird, beispielsweise durch Pause oder Unsichtbarkeit. Reine Timingänderungen bei weiterlaufender Wiedergabe lösen das Ereignis nicht aus.
- `FrameChanged(sender, e As AniGif.FrameChangedEventArgs)`: Wird nach einem tatsächlichen Framewechsel durch den Timer oder `SeekFrame()` ausgelöst, auch bei indirekter Frameauswahl durch eine Bereichsänderung oder einen Neustart. `e.PreviousFrame` und `e.CurrentFrame` enthalten die nullbasierten Indizes. Eine Bildzuweisung, ein unveränderter Index und ein Einzelbildsegment ohne Framewechsel lösen das Ereignis nicht aus. Das Ereignis erfolgt nach der Frameauswahl und Timerkonfiguration, vor der Invalidierung; es bestätigt keine Bildschirmdarstellung.
- `PlaybackCompleted(sender, e As EventArgs)`: Wird einmal nach dem regulären Abschluss einer begrenzten Wiedergabe ausgelöst, nach `AutoPlayChanged` und dem gegebenenfalls ausgelösten `AnimationStopped`. Pause, manuelles Stoppen, Fehler und unbegrenzte Wiedergabe lösen es nicht aus. Ein vorheriger Ereignishandler kann bereits eine neue Wiedergabe gestartet haben.
- `PlaybackError(sender, e As System.IO.ErrorEventArgs)`: Meldet `ArgumentException`, `ObjectDisposedException` und `ExternalException` bei der Frameauswahl durch Timer oder `SeekFrame()`. `e.GetException()` liefert die ursprüngliche Ausnahme, die anschließend erneut ausgelöst wird; der Wiedergabezustand wird dadurch nicht automatisch geändert. Validierungsfehler, Bildinitialisierung, Zeichenfehler und Ausnahmen von Ereignishandlern werden nicht als `PlaybackError` gemeldet. Die Ereignisse werden synchron auf dem aufrufenden UI-Thread ausgelöst; Ausnahmen der Handler werden weitergegeben.

---

## 3. Eigenschaften

- `AutoPlay`: Steuert, ob die GIF-Animation automatisch gestartet wird, sobald ein animierbares Bild vorhanden und das Control sichtbar ist. Eine explizite Pause verändert den Wert nicht.
- `LoopCount`: Anzahl der Segmentdurchläufe; `0` (Standard) bedeutet unbegrenzte Wiedergabe. Negative Werte lösen `ArgumentOutOfRangeException` aus. Nach dem letzten Frameintervall eines begrenzten Durchlaufs wird `AutoPlay` auf `False` und der Wiedergabezustand auf `Stopped` gesetzt; der letzte Frame bleibt sichtbar. Ein erneuter Start beginnt am Segmentanfang.
- `PlayRangeStart`: Nullbasierter erster Segmentframe, Standard `0`. Negative Werte lösen `ArgumentOutOfRangeException` aus.
- `PlayRangeEnd`: Nullbasierter letzter Segmentframe, einschließlich; `-1` (Standard) bezeichnet das Bildende. Werte kleiner als `-1` lösen `ArgumentOutOfRangeException` aus.
  Die wirksamen Grenzen werden auf das aktuelle Bild begrenzt; ein Ende vor dem Anfang ergibt ein Segment aus einem Frame. Änderungen des Bereichs setzen den Durchlaufzähler zurück und wählen bei Bedarf den Segmentanfang. Die Werte bleiben bei Bildwechsel erhalten. Die Eigenschaften müssen auf dem UI-Thread verwendet werden.
- `Gif`: Gibt die aktuell verwendete interne Bitmap zurück oder legt eine GIF-Grafik fest. Bei der Zuweisung erstellt das Control eine eigene Kopie und gibt vom Aufrufer verwaltete Bilder nicht frei. Die zurückgegebene interne Bitmap gehört dem Control und wird bei einem Bildwechsel oder bei der Ressourcenfreigabe freigegeben. `Nothing` stellt eine Kopie des Standardbilds wieder her. Nach Beginn der Ressourcenfreigabe lösen beide Zuweisungen eine `ObjectDisposedException` aus, ohne das übergebene Bild zu verändern. Nach abgeschlossener Freigabe gibt der Getter `Nothing` zurück. Bei aktivierter Teilinvalidierung kann der erste Zugriff nach einer Teilinvalidierung eine vollständige Neuzeichnung auslösen. Die Zuweisung muss auf dem UI-Thread des Controls erfolgen.
- `GifSizeMode`: Legt die Skalierung und Ausrichtung der GIF-Grafik fest. `Zoom` passt das Bild proportional in die Clientfläche ein, `Fill` füllt sie proportional und kann Bildränder abschneiden. `Normal` und `CenterImage` verwenden die Originalgröße.
- `ScalingQualityPreset`: Legt die Interpolation für `ImageSizeMode.Zoom` und `ImageSizeMode.Fill` fest. Standard ist `Photo`; ein Wechsel fordert eine Neuzeichnung an. Andere Werte als `Photo` und `PixelArt` lösen `System.ComponentModel.InvalidEnumArgumentException` aus.
- `UsePartialFrameInvalidation`: Begrenzt bei `True` die Invalidierung von Timer-Framewechseln und `SeekFrame()` nach Möglichkeit auf den Bildbereich. Standard ist `False`; ein Wechsel fordert eine vollständige Neuzeichnung an. Bei unbekannter Geometrie wird zunächst vollständig invalidiert. Nach Herausgabe der internen Bitmap über `Gif` bleibt die vollständige Invalidierung bis zur nächsten Bildzuweisung bestehen. Die Eigenschaft muss auf dem UI-Thread verwendet werden.
- `CustomDisplaySpeed`: Legt fest, ob die timerbasierte Wiedergabe die benutzerdefinierte Anzeigegeschwindigkeit (FPS) oder normalisierte GIF-Metadaten-Delays verwendet. Ein Moduswechsel unterbricht eine laufende Wiedergabe nicht.
- `FramesPerSecond`: Legt die benutzerdefinierte Anzeigegeschwindigkeit in Bildern pro Sekunde (FPS) fest und dient auch als Fallback für fehlende oder ungültige GIF-Delays. Werte werden auf 1 bis 50 begrenzt; eine nach der Begrenzung gleichwertige Zuweisung bleibt ohne Wirkung.
- `MinimumFrameIntervalMs`: Legt die untere Grenze für normalisierte Frame-Delays in Millisekunden fest. Werte unter 1 werden auf 1 gesetzt; überschreitet die Grenze das Maximum, wird dieses entsprechend erhöht.
- `MaximumFrameIntervalMs`: Legt die obere Grenze für normalisierte Frame-Delays in Millisekunden fest. Werte unter 1 werden auf 1 gesetzt; unterschreitet die Grenze das Minimum, wird dieses entsprechend gesenkt.
- `AdaptiveTiming`: Aktiviert optional eine adaptive Drift-Korrektur bei UI-Thread-Last.
- `DiagnosticsEnabled`: Aktiviert die optionale Diagnostik; der Standardwert ist `False`. Das Aktivieren beginnt eine neue Messung, das Deaktivieren friert die Werte ein. Eine Aktivierung nach Beginn der Ressourcenfreigabe löst `ObjectDisposedException` aus. Die Eigenschaft wird nicht im Designer serialisiert und muss auf dem UI-Thread verwendet werden.
- `Diagnostics`: Gibt eine unveränderliche `AniGifDiagnostics`-Momentaufnahme zurück. Vor der ersten Aktivierung sind die Zähler leer; nach dem Deaktivieren und nach `Dispose()` bleiben die eingefrorenen Werte lesbar. Der Abruf muss auf dem UI-Thread erfolgen. Die Beschreibung der einzelnen Werte steht oben bei `AniGifDiagnostics`.
- `ZoomFactor`: Legt den Zoomfaktor für `Zoom` in Prozent der eingepassten Größe fest. Der Standardwert ist 50; Werte außerhalb von 1 bis 100 werden auf diesen Bereich begrenzt. In den übrigen Modi hat der Wert keine Wirkung.
- `MaximumSize`: Ausgeblendet, da für dieses Control nicht relevant.
- `MinimumSize`: Ausgeblendet, da für dieses Control nicht relevant.
- `Padding`: Ausgeblendet, da für dieses Control nicht relevant.
- `RightToLeft`: Ausgeblendet, da für dieses Control nicht relevant.
- `Text`: Ausgeblendet, da für dieses Control nicht relevant.
- `AllowDrop`: Ausgeblendet, da für dieses Control nicht relevant.
- `AutoScrollOffset`: Ausgeblendet, da für dieses Control nicht relevant.
- `AutoSize`: Ausgeblendet, da für dieses Control nicht relevant.
- `BackgroundImage`: Ausgeblendet, da für dieses Control nicht relevant.
- `BackgroundImageLayout`: Ausgeblendet, da für dieses Control nicht relevant.
- `ContextMenuStrip`: Ausgeblendet, da für dieses Control nicht relevant.
- `Dock`: Ausgeblendet, da für dieses Control nicht relevant.
- `Font`: Ausgeblendet, da für dieses Control nicht relevant.
- `ForeColor`: Ausgeblendet, da für dieses Control nicht relevant.

---

## 4. Funktionen

- `LoadGif(source As Stream)`: Liest GIF-Daten ab der aktuellen Position bis zum Streamende, auch aus nicht suchbaren Streams. Der Stream muss lesbar sein, bleibt geöffnet und kann nach dem Aufruf freigegeben werden. `Nothing` löst `ArgumentNullException`, ein nicht lesbarer Stream `ArgumentException` aus. Lesefehler werden weitergegeben.
- `LoadGif(data As Byte())`: Lädt GIF-Daten aus einem Bytearray. Das Array wird weder verändert noch für die spätere Wiedergabe benötigt. `Nothing` löst `ArgumentNullException` aus.
- `LoadGif(path As String)`: Lädt eine GIF-Datei und schließt sie nach dem Einlesen. `Nothing` löst `ArgumentNullException`, ein leerer oder nur aus Leerraum bestehender Pfad `ArgumentException` aus. Dateisystem- und Zugriffsfehler werden weitergegeben.

  Alle drei Überladungen akzeptieren ausschließlich GIF-Daten, erstellen eine interne Datenkopie und verwenden die bestehende Bildwechsel- und Wiedergabesteuerung. Ungültige oder andere Bildformate lösen `ArgumentException` aus; je nach GDI+-Version können ungültige Bilddaten auch `OutOfMemoryException` auslösen. Bei Validierungs- oder Lesefehlern bleibt das bisherige Bild erhalten. Nach Beginn der Ressourcenfreigabe wird `ObjectDisposedException` ausgelöst. Die Methoden müssen auf dem UI-Thread aufgerufen werden. Der interne Datenstream wird bei Bildwechsel oder Ressourcenfreigabe nach der Bitmap freigegeben.

- `StartAnimation()`: Setzt `AutoPlay` auf `True` und startet die Animation beziehungsweise setzt eine Pause beim aktuellen Frame fort. Ein bereits laufender Start ist wirkungslos.
- `PauseAnimation()`: Hält eine laufende Wiedergabe beim aktuellen Frame an, ohne `AutoPlay` zu ändern. Bei bereits pausierter oder gestoppter Wiedergabe bleibt der Aufruf ohne Wirkung.
- `ResumeAnimation()`: Setzt eine pausierte Wiedergabe beim aktuellen Frame fort. Dessen vollständiges Intervall beginnt neu; bei unsichtbarem Control wird bis zur erneuten Sichtbarkeit gewartet. Ohne vorherige Pause bleibt der Aufruf ohne Wirkung.
- `SeekFrame(index As Int32)`: Wählt den nullbasierten Frame `index` aus, ohne den Wiedergabezustand zu ändern. Gültig sind Werte von `0` bis zum letzten Frame; bei einem statischen Bild ist nur `0` gültig. Ungültige Werte lösen `ArgumentOutOfRangeException` aus, ein fehlendes Bild löst `InvalidOperationException` aus. Bei laufender Wiedergabe beginnt das Intervall des gewählten Frames neu.
- `StopAnimation()`: Setzt `AutoPlay` auf `False` und stoppt die Wiedergabe. Der aktuelle Frame bleibt erhalten.
- `GetPlaybackState() As AniGif.PlaybackState`: Gibt den gewünschten Wiedergabezustand zurück. Der Anfangszustand ist `Stopped`; bei der Ressourcenfreigabe wird der Zustand auf `Stopped` gesetzt. Die Methode benötigt keine Parameter und löst keine eigenen Ausnahmen aus.
- `ResetDiagnostics()`: Setzt alle Diagnosewerte zurück, ohne den Wiedergabezustand zu ändern. Bei aktivierter Diagnostik beginnt eine neue Messung; nach `Dispose()` bleibt der Aufruf ohne Wirkung.

Die Wiedergabesteuerungsmethoden bleiben nach `Dispose()` ohne Wirkung; `GetPlaybackState()` gibt weiterhin den gespeicherten Zustand zurück. Alle genannten Methoden sollen auf dem UI-Thread des Controls aufgerufen werden.

---

## 5. Hilfstypen/Strukturen

Die folgenden öffentlichen Hilfstypen sind in `SchlumpfSoft.ControlsNET.AniGifControl.AniGif` verschachtelt und werden beispielsweise als `AniGif.ImageSizeMode` angesprochen. Gegenüber früheren Versionen mit eigenständigen Typen im Namespace ändern sich dadurch die öffentlichen Typnamen; vorhandener Aufrufercode muss entsprechend angepasst und neu kompiliert werden.

- `FrameChangedEventArgs`: Unveränderliche Ereignisdaten mit `PreviousFrame` und `CurrentFrame` als `Int32`. Der öffentliche Konstruktor `New(previousFrame As Int32, currentFrame As Int32)` übernimmt die Werte unverändert und führt keine Validierung durch.
- `ImageSizeMode`: Definiert die Modi `Normal`, `CenterImage`, `Zoom` und `Fill` zur Größenanpassung und Ausrichtung der GIF-Grafik.
- `GifScalingQualityPreset`: `Photo` verwendet `HighQualityBicubic` für geglättete Bilder; `PixelArt` verwendet `NearestNeighbor` und `PixelOffsetMode.Half` für harte Pixelkanten.
- `PlaybackState`: Öffentliche Aufzählung mit `Stopped = 0` (gestoppt), `Playing = 1` (Wiedergabe), und `Paused = 2` (pausiert).
- `AniGifDiagnostics`: Unveränderliche Momentaufnahme der optionalen Diagnostik eines `AniGif`-Controls. Sie beschreibt dessen Timer-Framegenerationen und GIF-Zeichenaufrufe, nicht die bestätigte Bildschirmausgabe.
  - **Konstruktoren:** Es gibt keinen öffentlichen Konstruktor. Eine Momentaufnahme wird über die Eigenschaft `AniGif.Diagnostics` erstellt.
  - **Ereignisse:** Die Klasse stellt keine eigenen Ereignisse bereit.
  - **Eigenschaften:** Alle Eigenschaften sind schreibgeschützt und beziehen sich auf den Zeitpunkt des Abrufs.
    - `IsEnabled As Boolean`: Gibt an, ob die Diagnostik bei Erstellung der Momentaufnahme aktiviert war.
    - `ActiveDuration As TimeSpan`: Kumulierte Zeit, in der die Animation lief und das Control sichtbar, mit Handle und nicht leerer Clientfläche zeichnungsfähig war.
    - `ActualFps As Double?`: Mittlere Anzahl unterschiedlicher gezeichneter Timer-Framegenerationen pro aktiver Sekunde. Ohne messbare aktive Zeit ist der Wert `Nothing`; bei aktiver Zeit ohne gezeichneten Timer-Frame ist er `0`.
    - `RenderedFrames As Int64`: Anzahl unterschiedlicher Timer-Framegenerationen mit mindestens einem erfolgreichen GIF-Zeichenaufruf, dessen Zielbereich den wirksamen Clip schneidet. Wiederholte Repaints und manuelle Frameauswahl zählen nicht zusätzlich.
    - `DroppedFrames As Int64`: Anzahl anstehender Timer-Framegenerationen, die vor einem passenden Zeichenaufruf durch einen späteren Timer-Frame ersetzt wurden. Absichtliche Abbrüche und verspätete Timer-Ticks zählen nicht als Drops.
    - `RenderOperations As Int64`: Anzahl erfolgreicher GIF-Zeichenaufrufe, einschließlich wiederholter Repaints und statischer Bilder.
    - `AverageRenderTimeMs As Double?`: Durchschnittliche Dauer der erfolgreichen GIF-Zeichenaufrufe in Millisekunden; ohne Zeichenaufruf `Nothing`.
    - `MaxRenderTimeMs As Double?`: Längste Dauer der erfolgreichen GIF-Zeichenaufrufe in Millisekunden; ohne Zeichenaufruf `Nothing`.
  - **Funktionen:** Die Klasse stellt keine eigenen öffentlichen Methoden bereit.
  - **Hilfstypen/Strukturen:** Die Klasse definiert keine eigenen öffentlichen Hilfstypen oder Strukturen.
  - **Hinweise:**
    - Die Diagnostik wird mit `AniGif.DiagnosticsEnabled` aktiviert. Eine erneute Aktivierung und `AniGif.ResetDiagnostics()` beginnen eine neue Messung; Deaktivieren und `Dispose()` frieren die bisherigen Werte ein.
    - Eine Pause, Unsichtbarkeit innerhalb der Elternkette, ein fehlendes Handle oder eine leere Clientfläche unterbrechen die aktive Zeitmessung. Ausstehende Timer-Frames werden dabei verworfen, ohne als Drops zu zählen; dasselbe gilt für `SeekFrame()`, Bildwechsel und Reset.
    - Sichtbarkeitswechsel werden auf dem UI-Thread erfasst. Zuvor ausgeführte, blockierende Ereignishandler der Eltern können den gemessenen Zeitpunkt des Wechsels verschieben.
    - Die Renderzeit umfasst die Geometrieberechnung und `DrawImage`, nicht `MyBase.OnPaint`, externe Paint-Handler oder die Ausgabe durch das Betriebssystem. Ein erfolgreicher Zeichenaufruf wird auch dann als Renderoperation gezählt, wenn sein Zielbereich den Clip nicht schneidet.
    - Die Messung verwendet `System.Diagnostics.Stopwatch`. Die Frame- und Operationszähler verwenden `Int64`; die Zeitangaben und die Bildrate verwenden `Double`.
    - Das Control und der Abruf der Momentaufnahme müssen auf dessen UI-Thread verwendet werden. Bereits abgerufene Momentaufnahmen ändern sich nicht, wenn weitere Messwerte erfasst werden.

---

## 6. Hinweise

- Der Smart-Tag bietet die Einstellungen `AutoPlay`, `CustomDisplaySpeed`, `FramesPerSecond` und `GifSizeMode`. Änderungen erfolgen über die Property-Descriptoren des Controls, damit der Designer sie wie Änderungen im Eigenschaftenfenster behandeln kann. Die Bildrate wirkt unmittelbar nur bei aktivierter benutzerdefinierter Geschwindigkeit.
- Das aktuelle Projekt zielt auf `net10.0-windows`. Der Smart-Tag verwendet die Out-of-Process-Designer-API des `Microsoft.WinForms.Designer.SDK`. Die Designerregistrierung wird zur Laufzeit als Typname bereitgestellt und erfordert keinen laufenden Designer-Host.
- Gegenüber der früheren Darstellung berücksichtigen `Zoom` und `Fill` das Seitenverhältnis der Clientfläche. Die Zentrierung erfolgt auch bei `CenterImage` anhand der Clientfläche und nicht anhand der äußeren Control-Größe.
- Skalierte Zielabmessungen werden auf ganze Pixel gerundet; Halbwerte werden aufgerundet und jede Dimension beträgt bei nicht leerer Clientfläche mindestens ein Pixel. Dadurch kann das Seitenverhältnis bei sehr kleinen Darstellungen geringfügig abweichen.
- Bei leerer Clientfläche wird kein Bild gezeichnet. Größenänderungen veranlassen eine vollständige Neuzeichnung, auch wenn keine Animation läuft.
- Die Zielabmessungen verwenden `Int32`. Übersteigt eine skalierte Abmessung dessen darstellbaren Bereich, wird eine `OverflowException` ausgelöst.
- `ScalingQualityPreset` wirkt nur bei `Zoom` und `Fill`; auf `Normal` und `CenterImage` hat es keinen Einfluss. `Photo` entspricht dem bisherigen Standard-Interpolationsverfahren.
- Repaints werden bei laufender Animation nur noch angefordert, wenn das Control sichtbar ist.
- Frame-Delays werden aus den GIF-Metadaten (`0x5100`) gelesen, mit Fallbacks versehen und auf `MinimumFrameIntervalMs`/`MaximumFrameIntervalMs` begrenzt.
- Beide Geschwindigkeitsarten verwenden den Timer; neu gezeichnet wird nur bei einem tatsächlichen Framewechsel.
- Bei aktivierter `UsePartialFrameInvalidation` wird nach einer vollständigen Neuzeichnung der Bildbereich mit einem Sicherheitsrand von zwei Pixeln und begrenzt auf die Clientfläche invalidiert. Bild-, Layout-, Größen-, Hintergrund-, Sichtbarkeits- und Handleänderungen führen bei Bedarf zunächst wieder zu einer vollständigen Invalidierung. `Fill` oder ein großes Bild können die gesamte Clientfläche beanspruchen.
- Im Opt-in wird die Elternkette auf Hintergrund-, Größen-, Positions-, Layout-, Scroll-, Sichtbarkeits- und Elternwechsel beobachtet. Die Ereignisabonnements werden beim Umhängen angepasst und beim Deaktivieren oder Freigeben des Controls entfernt.
- Die Teilinvalidierung ist ein Opt-in: `Paint`- und `Invalidated`-Handler können kleinere Bereiche erhalten. Eigene Paint- oder Hintergrundroutinen dürfen dann nicht bei jedem Frame eine Aktualisierung außerhalb des Bildbereichs benötigen und müssen Transformation und Clip des `Graphics`-Objekts vor der GIF-Zeichnung unverändert lassen. Im Demo kann die Option über „Teilaktualisierung“ ein- und ausgeschaltet werden.
- Mit `AdaptiveTiming = True` wird das nächste Intervall über eine Drift-Korrektur an die tatsächliche UI-Thread-Laufzeit angepasst.
- Bei deaktiviertem `AdaptiveTiming` werden im Wiedergabepfad keine Zeitstempel zur Drift-Korrektur erfasst. Die optionale Diagnostik verwendet weiterhin ihre eigenen Zeitmessungen.
- Änderungen von Geschwindigkeit und Intervallgrenzen übernehmen ein geändertes Sollintervall des aktuellen Frames, ohne die laufende Wiedergabe zu stoppen. Wird dafür ein anderer Timerwert gesetzt, beginnt bei aktiviertem `AdaptiveTiming` die Zeitmessung für dieses Intervall neu. Bei unverändertem Sollintervall bleibt eine adaptive Korrektur erhalten; entspricht das neue Sollintervall bereits dem Timerwert, bleibt auch die laufende Zeitmessung unverändert.
- Bei animierten Bildern werden die unnormalisierten Frame-Delays der internen Bitmap zwischengespeichert. Solange diese Bitmap nicht über `Gif` zurückgegeben wurde, werden ihre Metadaten bei Einstellungsänderungen nicht erneut gelesen.
- Nach einer Rückgabe über `Gif` werden mögliche externe Metadatenänderungen bis zum nächsten Bildwechsel bei jedem tatsächlichen Wechsel von FPS oder Intervallgrenzen erneut eingelesen. Eine Bildzuweisung liest die Metadaten der neuen Bitmap-Kopie ein. Gleichwertige Einstellungen und ein bloßer Geschwindigkeitsmoduswechsel erneuern den Delay-Cache nicht.
- Pause und Fortsetzen verändern `AutoPlay` nicht. `AnimationStopped` beziehungsweise `AnimationStarted` werden nur beim tatsächlichen Anhalten beziehungsweise Wiederanlaufen ausgelöst; eine Frameauswahl löst diese Ereignisse nicht aus.
- Ein Durchlauf endet nach Ablauf des Intervalls des letzten Segmentframes. Bei einem Segment aus einem Frame wird dessen Intervall ebenfalls für jeden Durchlauf abgewartet. Pause und Unsichtbarkeit erhalten den Zähler; ein expliziter Stopp, eine Änderung von `LoopCount` oder des Bereichs, `SeekFrame()` und ein Bildwechsel setzen ihn zurück. Ein außerhalb des Segments ausgewählter Frame wird beim nächsten Timer-Tick durch den Segmentanfang ersetzt. Statische Bilder lösen weiterhin `NoAnimation` aus.
- Der mit `GetPlaybackState()` abgefragte Zustand ist unabhängig von der Sichtbarkeit. `Playing` bedeutet nicht zwangsläufig, dass die Animation tatsächlich läuft, beispielsweise bei einem unsichtbaren Control oder einer nicht animierbaren Grafik.
- Bei ausgeblendeten Eltern kann der Timer weiterlaufen, wenn WinForms keinen entsprechenden Sichtbarkeitswechsel am Control auslöst. Solange `Visible` wegen der Elternkette `False` liefert, schalten Timer-Ticks keinen Frame um und fordern keine Frame-Neuzeichnung an.
- Beim Austausch von `Gif` werden laufende Wiedergabemechanismen gestoppt, intern erzeugte Bilder freigegeben und der Frame auf den wirksamen Segmentanfang gesetzt. Eine explizite Pause bleibt erhalten.
- Jede Instanz besitzt eine eigene Bitmap-Kopie des Standardbilds, damit Frameänderungen andere Instanzen nicht beeinflussen.
- Die Diagnostik erfasst nur bei laufender Wiedergabe, sichtbarer Elternkette, vorhandenem Handle und nicht leerer Clientfläche aktive Zeit und Timer-Framegenerationen. Pause, Stopp, Unsichtbarkeit, fehlendes Handle und leere Clientfläche unterbrechen diese Zeitmessung.
- Sichtbarkeitswechsel der Eltern werden auf dem UI-Thread verarbeitet. Zuvor ausgeführte, blockierende Ereignishandler können den erfassten Zeitpunkt des Wechsels verschieben.
- `ActualFps` ist der Mittelwert der mindestens einmal mit passendem Clip gezeichneten Timer-Framegenerationen über die aktive Messzeit. Ohne messbare aktive Zeit ist der Wert `Nothing`; bei aktiver Zeit ohne gezeichneten Timer-Frame ist er `0`. Wiederholte Repaints und `SeekFrame()` zählen nicht als zusätzliche Frames.
- `DroppedFrames` zählt Timer-Framegenerationen, die vor einem passenden Zeichenaufruf durch einen späteren Timer-Frame ersetzt wurden. Abgebrochene ausstehende Frames bei Pause, Unsichtbarkeit, Handle-Verlust, leerer Clientfläche, `SeekFrame()`, Bildwechsel, Reset oder Ressourcenfreigabe zählen nicht als Drops. Verspätete Timer-Ticks sind keine übersprungenen GIF-Frames.
- Die Renderzeiten erfassen erfolgreiche GIF-Zeichenaufrufe einschließlich Geometrieberechnung und `DrawImage`, aber ohne `MyBase.OnPaint` und externe Paint-Handler. Sie umfassen auch Repaints und statische Bilder; ohne erfolgreichen Zeichenaufruf sind Mittelwert und Maximum `Nothing`. Fehler beim Zeichnen werden weiterhin an den Aufrufer weitergegeben.
- FPS und Drops beschreiben Zeichenaufrufe des Controls, nicht die tatsächliche vollständige Ausgabe auf dem Bildschirm. Bei deaktivierter Diagnostik werden keine Diagnosezeitstempel pro Tick oder Paint erfasst; eine Momentaufnahme wird erst beim Abruf erstellt.

---

**Beispiel**

Das folgende Beispiel lädt eine GIF-Datei, spielt die Frames 2 bis 8 zweimal ab und reagiert auf den Abschluss der Wiedergabe. `LoadGif` kopiert die Bilddaten; der Dateipfad muss nach dem Aufruf nicht weiter vorgehalten werden.

```vb
Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    AddHandler AniGif1.PlaybackCompleted, AddressOf AniGif1_PlaybackCompleted

    AniGif1.GifSizeMode = SchlumpfSoft.ControlsNET.AniGifControl.AniGif.ImageSizeMode.Zoom
    AniGif1.PlayRangeStart = 2
    AniGif1.PlayRangeEnd = 8
    AniGif1.LoopCount = 2
    AniGif1.LoadGif("C:\Bilder\animation.gif")
    AniGif1.StartAnimation()
End Sub

Private Sub AniGif1_PlaybackCompleted(sender As Object, e As EventArgs)
    StatusLabel.Text = "Die Wiedergabe ist abgeschlossen."
End Sub
```

`PauseAnimation`, `ResumeAnimation` und `SeekFrame` verändern `AutoPlay` nicht. `StopAnimation` setzt `AutoPlay` dagegen auf `False`. `SeekFrame` akzeptiert nullbasierte Frameindizes.

---

## 7. bereits umgesetzte Optimierungen

Die GIF-Wiedergabe wurde für geringere CPU-Last, zuverlässiges Timing und eine sichere Ressourcenverwaltung optimiert:

- Frameberechnung und Zeichenanforderung sind getrennt; framebedingte Neuzeichnungen erfolgen bei tatsächlichen Framewechseln. Die Sichtbarkeitsprüfung berücksichtigt die Elternkette ohne redundante Abfragen.
- Bildwechsel und `Dispose(Boolean)` geben Bild, Timer und Ereignisabonnements kontrolliert frei. Wiederholte Start- und Stoppaufrufe sind abgesichert; GIF-Zuweisungen während oder nach der Freigabe lösen eine `ObjectDisposedException` aus, ohne das übergebene Bild zu verwenden oder freizugeben.
- Frame-Delays werden normalisiert und durch Intervallgrenzen begrenzt; adaptives Timing berücksichtigt die UI-Thread-Last. Unnötige Timer-Neustarts und Ereignisse bei unveränderten Einstellungen werden vermieden.
- Delay-Rohwerte und Arrays werden pro Bitmap wiederverwendet, FPS-Intervalle vorberechnet und Zeitmessungen nur bei aktivem adaptivem Timing durchgeführt. Nach Herausgabe der veränderbaren Bitmap über `Gif` werden Metadaten bei tatsächlichen FPS- oder Grenzänderungen erneut geprüft. Der Rohdaten-Cache benötigt ungefähr 4 Byte pro Frame zuzüglich Array-Overhead.
- `Zoom` und `Fill` berücksichtigen die Seitenverhältnisse der Clientfläche; `ScalingQualityPreset` bietet mit `PixelArt` und `Photo` geeignete Interpolationsmodi.
- `UsePartialFrameInvalidation` ermöglicht optional die auf das Bildzielrechteck begrenzte Aktualisierung. Standardmäßig bleibt die vollständige Invalidierung erhalten; bei unbekannter oder geänderter Geometrie sowie nach Herausgabe der Bitmap wird wieder vollständig invalidiert. Externe Zeichenroutinen dürfen bei aktivierter Option nicht auf eine frameweise Aktualisierung außerhalb des Bildbereichs angewiesen sein und müssen Transformation und Clip vor der GIF-Zeichnung unverändert lassen.
- Die optionale Diagnostik erfasst Timer-Framegenerationen, aktive Wiedergabezeit und GIF-Zeichenaufrufe getrennt. `Diagnostics` liefert eine Momentaufnahme; `ResetDiagnostics()` beginnt eine neue Messung.
- Ungenutzte `ImageAnimator`-Pfade wurden entfernt; beide Geschwindigkeitsarten verwenden weiterhin den Timer.
Tests sichern unter anderem Timing und Metadaten, Sichtbarkeit und Elternwechsel, Rendering und Skalierung, Ressourcenfreigabe, Rückeintritte sowie reale WinForms-Timerläufe ab. Lokale Messungen zeigten geringere Allokationen bei Metadatenänderungen und kleinere Aktualisierungsbereiche im Teilmodus; aus isolierten Timing- und Sichtbarkeitsmessungen lässt sich jedoch kein verlässlicher Gesamtgeschwindigkeitsgewinn ableiten.

---

## 8. bereits umgesetzte Erweiterungen

- Die Wiedergabe kann pausiert, fortgesetzt und gezielt positioniert werden.
- `LoopCount`, `PlayRangeStart` und `PlayRangeEnd` steuern die Segmentwiedergabe.
- Ereignisse melden Framewechsel, regulären Abschluss und Fehler.
- `LoadGif(...)` unterstützt Streams, Bytearrays und Dateien.
- Eine `DesignerActionList` stellt Wiedergabe- und Darstellungsoptionen im klassischen und im Out-of-Process-Designer für .NET 10 bereit.

## 9. geplante Erweiterungen
