# ExtendedRTFControl

Erweiterte RichTextBox für Windows Forms mit komfortablen Formatierungs- und Abfragehilfen (Schriftgröße, Stil-Flags, Farben, Einzüge, Ausrichtung) sowie Redraw-Suppression (flackerreduziertes Batch-Update).

- Toolbox: Über Attribute für die Toolbox vorbereitet (`ProvideToolboxControlAttribute`, `ToolboxItem(True)`, `ToolboxBitmap`).
- Mischzustände: Abfragen liefern, wo sinnvoll, `Nothing` (Nullable), wenn die Auswahl uneinheitlich formatiert ist.
- Redraw-Suppression: Internes, verschachtelbares Batching mittels `WM_SETREDRAW` verringert Flackern bei Massenänderungen.
- Mischzustände werden über native Rich-Edit-Formatabfragen ohne Änderung der Auswahl und ohne Unterdrückung von `SelectionChanged` ermittelt.

## 1. Konstruktoren

- `ExtendedRTF.New()`: Initialisiert das Steuerelement und seine Designerkomponenten.

---

## 2. Ereignisse

- `LinkTargetClicked As LinkClickedEventHandler`: Meldet beim linken Mausdruck auf einen nativen Link den von Rich Edit gelieferten Linkbereich in `LinkText`, ohne das Ziel zu öffnen. Auch importierte Links können ungeprüfte Ziele enthalten; die Anwendung muss diese vor einer Weiterverwendung selbst prüfen. Das geerbte `LinkClicked` bleibt separat bestehen.

  Das folgende Beispiel registriert einen Ereignishandler und fügt einen Link ein. Beim Anklicken zeigt der Handler den gemeldeten Linkbereich in einem Statuslabel an:

  ```vb
  AddHandler editor.LinkTargetClicked,
      Sub(sender, e)
          statusLabel.Text = e.LinkText
      End Sub

  editor.InsertLink("Dokumentation", "https://example.org/dokumentation")
  ```

- `FormattingChanged As EventHandler`: Wird synchron nach dem äußersten internen Formatierungsblock ausgelöst, wenn eine eigene Formatierungsoperation ein Attribut geändert hat. Zusammengesetzte Operationen wie `ClearFormatting` melden einmal. Unveränderte Werte und `Nothing` melden nicht; die Vereinheitlichung gemischter Attribute gilt als Änderung. Änderungen innerhalb einer manuellen Undo-Transaktion melden pro Formatierungsoperation und nicht erst bei deren Abschluss. Bereits ausgeführte Teiländerungen werden auch bei einem späteren Fehler gemeldet.
- `SelectionStyleChanged As EventHandler`: Fordert zur erneuten Abfrage des Auswahlstils auf. Auswahlwechsel und eigene Formatierungsänderungen werden nach einer Ruhezeit von 75 ms über einen WinForms-Timer auf dem UI-Thread zusammengefasst. Eine laufende Nachrichtenpumpe ist erforderlich; das Ereignis besagt nicht, dass sich der Stil tatsächlich unterscheidet. Bei gemischter Auswahl sind die dokumentierten `Nothing`- bzw. `Color.Empty`-Ergebnisse zu beachten. Interne zeichenweise Auswahlpositionen werden nicht einzeln gemeldet; `SelectionChanged` bleibt unverändert. Eine während eines Handlers ausgelöste Auswahländerung wird erneut zeitversetzt gemeldet. Ausstehende Meldungen werden bei Handle-Zerstörung oder Dispose verworfen.

  Beide Ereignisse überwachen direkte geerbte Formatierungs-APIs, Undo/Redo und Benutzereingaben nicht vollständig. `SelectionStyleChanged` kann bei diesen Vorgängen dennoch durch einen Auswahlwechsel ausgelöst werden. Ein Ereignishandler darf die Auswahl erneut abfragen oder ändern:

  ```vb
  AddHandler editor.FormattingChanged, Sub(sender, e) statusLabel.Text = "Formatierung geändert"

  AddHandler editor.SelectionStyleChanged,
      Sub(sender, e)
          Dim bold = editor.SelectionBold
          boldButton.CheckState = If(Not bold.HasValue, CheckState.Indeterminate,
                                     If(bold.Value, CheckState.Checked, CheckState.Unchecked))
      End Sub
  ```

  Das Demoformular aktualisiert seine Formatierungsschaltflächen bei `SelectionChanged`, `FormattingChanged` und `SelectionStyleChanged`. Nach der geerbten Schriftzuweisung sowie nach Undo und Redo aktualisiert es die Anzeige zusätzlich ausdrücklich, da diese Vorgänge nicht vollständig von den neuen Ereignissen erfasst werden.

---

## 3. Eigenschaften

- `SelectionFontSize As Single?`: Liest oder setzt die Schriftgröße der aktuellen Auswahl bzw. am Caret. Eine uneinheitliche Auswahl ergibt `Nothing`; ohne Auswahl wird der Font am Caret, falls nicht verfügbar der Control-Font verwendet. Beim Setzen bewirkt `Nothing` keine Änderung; Werte unter 8 lösen `ArgumentOutOfRangeException` aus.
- `SelectionBold As Boolean?`: Liest oder setzt den Fettdruck der aktuellen Auswahl bzw. am Caret.
- `SelectionItalic As Boolean?`: Liest oder setzt Kursiv (`Italic`) der aktuellen Auswahl bzw. am Caret.
- `SelectionUnderline As Boolean?`: Liest oder setzt Unterstreichung der aktuellen Auswahl bzw. am Caret.
- `SelectionStrikeout As Boolean?`: Liest oder setzt Durchstreichung der aktuellen Auswahl bzw. am Caret.

  Für alle vier Stil-Eigenschaften gilt: Eine uneinheitliche Auswahl ergibt `Nothing`; beim Setzen bewirkt `Nothing` keine Änderung. `True` oder `False` setzt das jeweilige Flag für die ganze Auswahl beziehungsweise am Caret und erhält die anderen Stil-Flags. Ohne Auswahl wird beim Lesen der Font am Caret, falls nicht verfügbar der Control-Font verwendet.

- `SelectionForeColor As Color`: Delegiert die Vordergrundfarbe der Auswahl bzw. des Carets an `RichTextBox.SelectionColor`. Bei unterschiedlichen Vordergrundfarben liefert die geerbte Eigenschaft `Color.Empty`, nicht `Nothing`.
- `SelectionBackColor As Color`: Delegiert die Hintergrund-/Highlightfarbe der Auswahl bzw. des Carets an `RichTextBox.SelectionBackColor`; ein eigener Nullable-Mischzustand wird nicht ermittelt.
- `SelectionLeftIndent`: Liest oder setzt den linken Absatz-Einzug (in Pixel) der aktuellen Absatz-/Absatzauswahl bzw. am Caret; bei Mischzustand wird `Nothing` zurückgegeben. Beim Setzen bewirkt `Nothing` keine Änderung; negative Werte lösen `ArgumentOutOfRangeException` aus.

---

## 4. Funktionen

- `InsertImage(imageData As Byte())`: Ersetzt die Auswahl beziehungsweise fügt am Caret ein Bild aus von GDI+ dekodierbaren Bytes ein. Das aktuelle Einzelbild wird als PNG eingebettet; Animationen und zusätzliche Seiten werden nicht übernommen. Die Zwischenablage bleibt unverändert und die Bytes bleiben Eigentum des Aufrufers. Leere oder ungültige Daten lösen `ArgumentException`, `Nothing` löst `ArgumentNullException` aus. Die Bildgröße wird mit 96 DPI interpretiert.

  ```vb
  editor.InsertImage(File.ReadAllBytes("bild.png"))
  ```

- `InsertLink(displayText As String, target As String)`: Ersetzt die Auswahl beziehungsweise fügt am Caret ein natives Linkfeld mit einzeiliger, nicht leerer Beschriftung und absoluter URI ein. Das Ziel wird kanonisiert und nicht automatisch geöffnet. `Nothing` löst `ArgumentNullException`, ungültiger Text oder eine ungültige URI `ArgumentException` aus. Der unveränderte Klartextexport kann die versteckte Feldanweisung enthalten.

  ```vb
  AddHandler editor.LinkTargetClicked, Sub(sender, e) statusLabel.Text = e.LinkText
  editor.InsertLink("Dokumentation", "https://example.org/dokumentation")
  ```

- `InsertTableLikeText(rows As IEnumerable(Of IEnumerable(Of String)))`: Ersetzt die Auswahl durch tabulatorgetrennte Zellen und zeilenumbruchgetrennte Zeilen; es wird keine RTF-Tabelle erzeugt. Tabs und Zeilenumbrüche innerhalb von Zellen werden durch Leerzeichen ersetzt. `Nothing` als Aufzählung löst `ArgumentNullException` aus; `Nothing` als Zeile oder Zelle und Nullzeichen in Zellen lösen `ArgumentException` aus. Eine leere Eingabe verändert die Auswahl nicht.

  ```vb
  Dim rows As IEnumerable(Of IEnumerable(Of String)) = {
      New String() {"Name", "Wert"},
      New String() {"Beispiel", "42"}
  }
  editor.InsertTableLikeText(rows)
  ```

  Alle drei Methoden benötigen den UI-Thread, lösen bei `ReadOnly` eine `InvalidOperationException` aus und öffnen keine Undo-Transaktion. Für eine gemeinsame Undo-Einheit können sie innerhalb von `BeginUndoTransaction()` aufgerufen werden.

- `ApplyStyle(style As RTFTextStyle)`: Wendet gesetzte Zeichen- und Absatzattribute auf die Auswahl beziehungsweise am Caret an. Nicht gesetzte Attribute bleiben je Zeichen beziehungsweise Absatz erhalten. Der Aufruf erhält die Auswahl, verwendet einen Redraw-Batch und meldet tatsächliche Änderungen einmal über `FormattingChanged`. Geerbtes `SelectionChanged` kann interne Auswahlbewegungen melden. Eine Undo-Transaktion wird nicht automatisch begonnen.

  Die Eigenschaften werden vor der ersten Änderung validiert. `Nothing` als Stil löst `ArgumentNullException` aus; eine leere oder nicht installierte Schriftfamilie und leere oder transparente Farben lösen `ArgumentException` aus. Nicht endliche Schriftgrößen, Größen außerhalb von 8 bis 1638 pt, negative Einzüge und ungültige Ausrichtungen lösen `ArgumentOutOfRangeException` aus. Ausnahmen während der Anwendung oder aus Ereignishandlern führen keinen automatischen Rollback durch. Siehe den Unterpunkt `RTFTextStyle` im Abschnitt [Hilfstypen/Strukturen](#5-hilfstypenstrukturen) für alle Attribute und Vorlagen.

  ```vb
  Using editor.BeginUndoTransaction()
      editor.ApplyStyle(RTFTextStyle.CreateHeading())
      editor.ApplyStyle(New RTFTextStyle With {.ForeColor = Color.DarkBlue})
  End Using
  ```

- `BeginUndoTransaction() As IDisposable`: Beginnt manuell eine native Undo-Gruppierung und gibt einen mit `Using` oder `Dispose` zu schließenden Bereich zurück. Aufruf und Freigabe müssen auf dem STA-Erzeugungsthread des Controls erfolgen. Verschachtelte Bereiche werden in umgekehrter Öffnungsreihenfolge geschlossen und gemeinsam als eine Undo-Einheit behandelt; ein wiederholtes `Dispose` ist wirkungslos. Außerhalb dieser Bereiche erfolgt keine zusätzliche automatische Gruppierung durch `ExtendedRTF`.

  Das Control erzeugt bei Bedarf sein Handle. `ObjectDisposedException` meldet ein bereits freigegebenes oder gerade freigegeben werdendes Control. `InvalidOperationException` meldet einen falschen Thread, eine laufende Handle-Zerstörung, nicht verfügbares oder deaktiviertes Undo sowie eine falsche Schließreihenfolge; nach einer falschen Reihenfolge können die Bereiche korrekt geschlossen werden. Native COM-Fehler werden weitergegeben.

  Eine Ausnahme innerhalb eines `Using`-Blocks beendet den Bereich, führt aber keinen Rollback durch. Zerstörung oder Neuerstellung des Handles beendet die offene native Gruppierung und invalidiert ihre Bereiche; weitere Änderungen auf einem neuen Handle erfordern eine neue Transaktion. Der Verlust der nativen Undo-Historie bei einer Handle-Neuerstellung folgt dem Verhalten der geerbten `RichTextBox`.

  Das folgende Beispiel formatiert die aktuelle Auswahl und macht beide Änderungen anschließend gemeinsam rückgängig. `editor` bezeichnet ein vorhandenes `ExtendedRTF` auf seinem STA-Erzeugungsthread:

  ```vb
  Using editor.BeginUndoTransaction()
    editor.SelectionBold = True
    editor.SetSelectionAlignment(HorizontalAlignment.Center)
  End Using

  If editor.CanUndo Then
    editor.Undo()
  End If

  If editor.CanRedo Then
    editor.Redo()
  End If
  ```

  In einer Anwendung können `Undo()` und `Redo()` beispielsweise durch Schaltflächen oder Tastenkombinationen aufgerufen werden. `CanUndo` und `CanRedo` beziehen sich auf den gesamten nativen Verlauf, nicht ausschließlich auf die zuletzt geöffnete Transaktion.

- `Export(format As RTFExportFormat) As String`: Exportiert das vollständige Dokument als Klartext, HTML oder Markdown, ohne Inhalt oder Auswahl zu verändern. Ein leerer Editor wird als leeres Dokument exportiert. Ein unbekanntes Format löst `ArgumentOutOfRangeException`, ein Thread ohne STA-Apartment `InvalidOperationException` aus.
- `ExportToFile(format As RTFExportFormat, path As String)`: Schreibt denselben Export als UTF-8 ohne BOM; vorhandene Dateien werden überschrieben. `Nothing` als Pfad löst `ArgumentNullException` aus; Format-, Konvertierungs- und Dateifehler werden weitergegeben.
- `LoadRtfOrPlainText(content As String) As Boolean`: Ersetzt den Inhalt durch das bereits dekodierte RTF-Dokument. Leere Eingaben und von Rich Edit abgelehntes RTF werden als Klartext übernommen; die Rückgabe ist dann `False`, bei RTF `True`. `Nothing` löst `ArgumentNullException` aus.
- `LoadRtfOrPlainText(content As Byte(), plainTextEncoding As Encoding) As Boolean`: Liest RTF aus den Originalbytes einschließlich der darin deklarierten Codepage. Bei Ablehnung wird Klartext mit der ausdrücklich angegebenen Kodierung dekodiert; eine dazu passende BOM wird entfernt. `True` meldet RTF, `False` Klartext einschließlich leerer Eingaben. `Nothing` löst `ArgumentNullException` aus; nicht dekodierbare Klartextbytes lösen `DecoderFallbackException` aus, ohne den bisherigen Inhalt zu ändern.
- `ClearFormatting()`: Setzt den Schriftstil der Auswahl beziehungsweise am Caret auf `Regular`, die Vorder- und Hintergrundfarbe auf `ForeColor` und `BackColor` des Controls und entfernt die Bullet-Formatierung der betroffenen Absätze. Als Grundlage für die Schrift dient `SelectionFont`, bei `Nothing` der Control-Font. Einzug und Ausrichtung werden nicht ausdrücklich gesetzt; das Entfernen der Bullet-Formatierung kann Absatzformatierung beeinflussen.
- `SetSelectionAlignment(alignment)`: Setzt die horizontale Ausrichtung der aktuellen Absatz-/Absatzauswahl.
- `ToggleBold()`: Schaltet das Fettdruck-Flag der Auswahl bzw. am Caret um.
- `ToggleItalic()`: Schaltet das Kursiv-Flag der Auswahl bzw. am Caret um.
- `ToggleUnderline()`: Schaltet das Unterstreichungs-Flag der Auswahl bzw. am Caret um.
- `ToggleStrikeout()`: Schaltet das Durchstreichungs-Flag der Auswahl bzw. am Caret um.

  Bei allen vier Stil-Toggles wird ein einheitlich gesetztes Flag entfernt. Ist es einheitlich nicht gesetzt oder gemischt (`Nothing`), wird es für die gesamte Auswahl gesetzt; es wird nicht pro Zeichen invertiert. Andere Stil-Flags bleiben erhalten. Ohne Auswahl wird die Formatierung am Caret geändert. Während einer Änderung mit Auswahl können temporäre Selektionen `SelectionChanged` auslösen; anschließend wird die ursprüngliche Auswahl wiederhergestellt.

- `ToggleBullet()`: Invertiert den von `SelectionBullet` gelieferten booleschen Wert und setzt ihn für die betroffenen Absätze; ohne Auswahl betrifft dies den aktuellen Absatz. Ein eigener Mischzustand wird nicht ermittelt und die Absätze werden nicht einzeln invertiert.

---

## 5. Hilfstypen/Strukturen

- `RTFExportFormat` im Namespace `SchlumpfSoft.ControlsNET.ExtendedRTFControl`: `PlainText`, `Html` oder `Markdown`. Markdown besteht aus einem HTML-Block; der Renderer muss HTML und Data-URIs unterstützen.
- `RTFTextStyle`: Beschreibt wiederverwendbare optionale Zeichen- und Absatzattribute für `ExtendedRTF.ApplyStyle`. Nicht gesetzte Attribute erhalten die bestehende Formatierung, auch bei gemischten Auswahlen.
  - **Konstruktoren:**
    - `New()`: Erstellt einen leeren, veränderbaren Stil. Die Eigenschaften werden erst beim Anwenden validiert.
  - **Ereignisse:** Keine.
  - **Eigenschaften:**
    - `FontFamilyName As String`: Installierte Schriftfamilie; `Nothing` erhält die bestehende Familie.
    - `FontSize As Single?`: Schriftgröße in Punkten; zulässig sind endliche Werte von 8 bis 1638 einschließlich.
    - `Bold`, `Italic`, `Underline`, `Strikeout As Boolean?`: Setzen oder entfernen jeweils das entsprechende Flag; `Nothing` erhält es pro Zeichen.
    - `ForeColor`, `BackColor As Color?`: Optionale deckende, nicht leere Farben.
    - `Alignment As HorizontalAlignment?`: Optionale horizontale Absatzausrichtung.
    - `LeftIndent As Int32?`: Optionaler linker Absatzeinzug in Pixeln; nicht negativ.
  - **Funktionen:**
    - `CreateHeading() As RTFTextStyle` (Shared): Neue Vorlage mit 16 pt und `Bold = True`.
    - `CreateCode() As RTFTextStyle` (Shared): Neue Vorlage mit Schriftfamilie `Consolas`.
    - `CreateNote() As RTFTextStyle` (Shared): Neue Vorlage mit `Italic = True`.
    - Jeder Aufruf erzeugt ein unabhängiges, veränderbares Objekt. Die Vorlagen enthalten nur die genannten Attribute und ändern keine weiteren Eigenschaften:

      ```vb
      editor.ApplyStyle(RTFTextStyle.CreateHeading())
      editor.ApplyStyle(RTFTextStyle.CreateCode())
      editor.ApplyStyle(RTFTextStyle.CreateNote())
      ```

  - **Hinweise:** Die Schriftfamilie muss beim Anwenden installiert und von GDI+ unterstützt sein; eine fehlende Familie wird nicht still ersetzt. Farben besitzen keine Transparenz. Das Stilobjekt besitzt keine `Font`- oder anderen GDI-Ressourcen. `ExtendedRTF` verwendet Windows Forms und `System.Drawing` auf dem UI-Thread.

    ```vb
    Dim style As New RTFTextStyle With {
      .FontFamilyName = "Consolas",
      .FontSize = 12.0F,
      .Bold = True,
      .ForeColor = Color.DarkBlue,
      .Alignment = HorizontalAlignment.Left,
      .LeftIndent = 12
    }
    editor.ApplyStyle(style)
    ```

---

## 6. Hinweise

- Die Konstante `MIN_FONT_SIZE` ist in `ExtendedRTFConstants` mit dem Wert `8.0F` definiert.
- Die manuelle Undo-Gruppierung verwendet das Text Object Model des Windows-Rich-Edit-Controls und dessen vorhandenen Undo-/Redo-Verlauf. `ExecuteBatch` unterdrückt weiterhin unabhängig davon das Neuzeichnen; ein eigener Undo-Stapel wird nicht eingeführt. Der Bereich garantiert keinen Rollback und darf nicht über einen Handle-Wechsel hinaus für weitere Änderungen verwendet werden.
- Der Import verwendet den Windows-Rich-Edit-Parser; dessen Akzeptanz ist keine vollständige RTF-Syntaxvalidierung. Nicht unterstützte oder bereits fehlerhaft dekodierte Eingaben können nicht automatisch repariert werden. Die geerbten APIs `Rtf`, `SelectedRtf` und `LoadFile` behalten ihr bisheriges Verhalten; der Klartext-Fallback ist nur über `LoadRtfOrPlainText` verfügbar.
- Die Exportmethoden verwenden das vollständige Dokument, nicht nur `SelectedRtf`, und benötigen einen STA-Thread. Klartext enthält keine Bilder oder Formatierung. HTML und Markdown betten PNG- und JPEG-Bilder als Data-URI ein; andere erkannte Bildformate lösen `NotSupportedException` aus. Nicht alle RTF-Konstrukte werden von RtfPipe unterstützt.
- Mit `InsertImage` eingefügte Bilder werden als PNG-Data-URI exportiert. Bei mit `InsertLink` eingefügten Links enthalten HTML und Markdown den Anzeigetext und das Linkziel; im Klartext kann zusätzlich die versteckte Feldanweisung erscheinen.
- HTML und Markdown sind nicht bereinigt und können gekapseltes HTML oder externe Verweise enthalten. Nicht vertrauenswürdige Dokumente dürfen nicht ungeprüft im Browser dargestellt werden. RtfPipe steht unter der [MIT-Lizenz](https://github.com/erdomke/RtfPipe/blob/master/LICENSE); für moderne .NET-Ziele wird `System.Text.Encoding.CodePages` registriert.

  ```vb
  Dim html = editor.Export(RTFExportFormat.Html)
  editor.ExportToFile(RTFExportFormat.Markdown, "dokument.md")
  ```

---

## 7. bereits umgesetzte Optimierungen

- Die Redraw-Suppression wurde vereinheitlicht.
- Eine gemeinsame Font-Hilfsfunktion vermeidet unveränderte Zuweisungen, bei Auswahltransformationen werden Fonts wiederverwendet und anschließend freigegeben.
- Native Formatabfragen ersetzen Selektionsscans und halten Ergebnisse nur für die jeweilige Abfrage.
- Der explizite RTF-Import bietet bei Ablehnung einen Klartext-Fallback, erhält bei Byte-Eingaben die RTF-Codepage und dekodiert Klartext streng.
- Die API-Dokumentation wurde präzisiert.

---

## 8. bereits umgesetzte Erweiterungen

- Manuell geöffnete, verschachtelbare Bereiche gruppieren Formatierungen und Einfügungen im nativen Undo-/Redo-Verlauf, ohne einen eigenen Undo-Stapel einzuführen.
- Wiederverwendbare und individuell anpassbare Zeichen- und Absatzstile einschließlich Heading, Code und Note lassen sich auf Auswahl oder Caret anwenden, ohne nicht gesetzte Attribute zu überschreiben.
- Bilder, Links mit frei wählbarem Anzeigetext und tabellarischer Text lassen sich validiert an Auswahl oder Caret einfügen; Linkziele werden ohne automatisches Öffnen gemeldet.
- Der bestehende Gesamtdokumentexport für Klartext, HTML und Markdown ist für eingefügte Bilder und Links durch Regressionstests abgesichert; Inhalt und Auswahl bleiben erhalten. Zusätzliche Exportformate oder Optionen wurden nicht eingeführt.
- `FormattingChanged` meldet Änderungen durch eigene Formatierungsoperationen; `SelectionStyleChanged` bündelt Auswahl- und Formatierungsbenachrichtigungen auf dem UI-Thread für die Editorintegration.

## 9. geplante Erweiterungen
