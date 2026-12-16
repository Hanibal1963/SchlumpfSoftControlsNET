' --------------------------------------------------------------------------------------------------------
' Datei: FormExtendedRTF.vb
' Author: Andreas Sauer
' Datum: 09.09.2026
' --------------------------------------------------------------------------------------------------------

Imports System.IO

Imports SchlumpfSoft.ControlsNET

''' <summary>Demonstriert die Bearbeitung und Formatierung von RTF-Inhalten mit ExtendedRTF.</summary>
Public Class FormExtendedRTF

	''' <summary>Initialisiert das Demoformular und lädt den RTF-Beispielinhalt aus den Ressourcen.</summary>
	Public Sub New()
		Me.InitializeComponent()
		' Der Ressourceninhalt stellt beim Öffnen bereits formatierten Beispieltext bereit.
		Me.ExtendedRTF.Rtf = My.Resources.ExtendedRTF_Testdatei.ToString
	End Sub

#Region "Ereignisbehandlung der Schaltflächen der Formatleiste"

	''' <summary>Schaltet Fettschrift für die aktuelle Auswahl um und aktualisiert die Schaltfläche.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_Bold_Click(sender As Object, e As EventArgs) Handles ToolStripButton_Bold.Click
		Me.ExtendedRTF.ToggleBold()
		' Das Häkchen zeigt den Formatierungszustand nach der Änderung an.
		Me.SetBoldCheckedState()
	End Sub

	''' <summary>Schaltet Kursivschrift für die aktuelle Auswahl um und aktualisiert die Schaltfläche.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_Italic_Click(sender As Object, e As EventArgs) Handles ToolStripButton_Italic.Click
		Me.ExtendedRTF.ToggleItalic()
		' Das Häkchen zeigt den Formatierungszustand nach der Änderung an.
		Me.SetItalicCheckedState()
	End Sub

	''' <summary>Schaltet die Unterstreichung für die aktuelle Auswahl um und aktualisiert die Schaltfläche.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_UnderLine_Click(sender As Object, e As EventArgs) Handles ToolStripButton_UnderLine.Click
		Me.ExtendedRTF.ToggleUnderline()
		' Das Häkchen zeigt den Formatierungszustand nach der Änderung an.
		Me.SetUnderlineCheckedState()
	End Sub

	''' <summary>Schaltet die Durchstreichung für die aktuelle Auswahl um und aktualisiert die Schaltfläche.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_Strikeout_Click(sender As Object, e As EventArgs) Handles ToolStripButton_Strikeout.Click
		Me.ExtendedRTF.ToggleStrikeout()
		' Das Häkchen zeigt den Formatierungszustand nach der Änderung an.
		Me.SetStrikeoutCheckedState()
	End Sub

	''' <summary>Schaltet Aufzählungszeichen für die aktuelle Auswahl um und aktualisiert die Schaltfläche.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_ToggleBullets_Click(sender As Object, e As EventArgs) Handles ToolStripButton_ToggleBullets.Click
		Me.ExtendedRTF.ToggleBullet()
		' Das Häkchen zeigt den Aufzählungszustand nach der Änderung an.
		Me.SetBulletCheckedState()
	End Sub

	''' <summary>Vergrößert die Schriftgröße der Auswahl um bis zu einen Punkt auf höchstens 72 Punkt.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_FontSizeUp_Click(sender As Object, e As EventArgs) Handles ToolStripButton_FontSizeUp.Click
		' Auch gebrochene Schriftgrößen dürfen beim Vergrößern 72 Punkt nicht überschreiten.
		If Me.ExtendedRTF.SelectionFontSize < 72 Then
			Dim newSize As Single = CSng(Me.ExtendedRTF.SelectionFontSize + 1)
			If newSize > 72 Then newSize = 72
			Me.ExtendedRTF.SelectionFontSize = newSize
		End If
	End Sub

	''' <summary>Verkleinert die Schriftgröße der Auswahl um bis zu einen Punkt auf mindestens 8 Punkt.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_FontSizeDown_Click(sender As Object, e As EventArgs) Handles ToolStripButton_FontSizeDown.Click
		' Auch gebrochene Schriftgrößen dürfen beim Verkleinern 8 Punkt nicht unterschreiten.
		If Me.ExtendedRTF.SelectionFontSize > 8 Then
			Dim newSize As Single = CSng(Me.ExtendedRTF.SelectionFontSize - 1)
			If newSize < 8 Then newSize = 8
			Me.ExtendedRTF.SelectionFontSize = newSize
		End If
	End Sub

	''' <summary>Öffnet einen Farbdialog und übernimmt bei Bestätigung die Vordergrundfarbe für die Auswahl.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_ForeColor_Click(sender As Object, e As EventArgs) Handles ToolStripButton_ForeColor.Click
		' Die aktuelle Auswahlfarbe vorbelegen; bei Abbruch bleibt die Formatierung unverändert.
		Using colorDialog As New ColorDialog()
			colorDialog.Color = Me.ExtendedRTF.SelectionForeColor
			If colorDialog.ShowDialog(Me) = DialogResult.OK Then
				Me.ExtendedRTF.SelectionColor = colorDialog.Color
			End If
		End Using
	End Sub

	''' <summary>Öffnet einen Farbdialog und übernimmt bei Bestätigung die Hintergrundfarbe für die Auswahl.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_BackColor_Click(sender As Object, e As EventArgs) Handles ToolStripButton_BackColor.Click
		' Die aktuelle Hintergrundfarbe vorbelegen; bei Abbruch bleibt die Formatierung unverändert.
		Using colorDialog As New ColorDialog()
			colorDialog.Color = Me.ExtendedRTF.SelectionBackColor
			If colorDialog.ShowDialog(Me) = DialogResult.OK Then
				Me.ExtendedRTF.SelectionBackColor = colorDialog.Color
			End If
		End Using
	End Sub

	''' <summary>Öffnet den Schriftdialog und übernimmt bei Bestätigung die Schriftart für die Auswahl.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_FontFormat_Click(sender As Object, e As EventArgs) Handles ToolStripButton_FontFormat.Click
		' Die Schrift der Auswahl vorbelegen; bei Abbruch bleibt die Formatierung unverändert.
		Using fontDialog As New FontDialog()
			fontDialog.Font = Me.ExtendedRTF.SelectionFont
			If fontDialog.ShowDialog(Me) = DialogResult.OK Then
				Me.ExtendedRTF.SelectionFont = fontDialog.Font
				Me.UpdateFormattingButtons()
			End If
		End Using
	End Sub

	''' <summary>Entfernt die Formatierung der Auswahl und aktualisiert die Formatierungsschaltflächen.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_DelFormat_Click(sender As Object, e As EventArgs) Handles ToolStripButton_DelFormat.Click
		Me.ExtendedRTF.ClearFormatting()
		' Die Schaltflächen nach dem Zurücksetzen erneut aus der Auswahl ableiten.
		Me.SetBoldCheckedState()
		Me.SetItalicCheckedState()
		Me.SetUnderlineCheckedState()
		Me.SetStrikeoutCheckedState()
		Me.SetBulletCheckedState()
		Me.SetAlignmentCheckedState()
	End Sub

	''' <summary>Vergrößert den linken Einzug der Auswahl um zehn Pixel.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_LeftIndentUp_Click(sender As Object, e As EventArgs) Handles ToolStripButton_LeftIndentUp.Click
		' Der Einzug der RichTextBox wird in Pixeln angegeben.
		Me.ExtendedRTF.SelectionIndent += 10
	End Sub

	''' <summary>Verkleinert den linken Einzug der Auswahl um bis zu zehn Pixel, jedoch nicht unter null.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_LeftIndentDown_Click(sender As Object, e As EventArgs) Handles ToolStripButton_LeftIndentDown.Click
		' Die Untergrenze verhindert einen negativen Einzug.
		Me.ExtendedRTF.SelectionIndent = Math.Max(0, Me.ExtendedRTF.SelectionIndent - 10)
	End Sub

	''' <summary>Richtet die Auswahl linksbündig aus und aktualisiert die Ausrichtungsschaltflächen.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_TextLeft_Click(sender As Object, e As EventArgs) Handles ToolStripButton_TextLeft.Click
		Me.ExtendedRTF.SelectionAlignment = HorizontalAlignment.Left
		' Die Ausrichtungsschaltflächen müssen zur neuen Absatzformatierung passen.
		Me.SetAlignmentCheckedState()
	End Sub

	''' <summary>Richtet die Auswahl zentriert aus und aktualisiert die Ausrichtungsschaltflächen.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_TextCenter_Click(sender As Object, e As EventArgs) Handles ToolStripButton_TextCenter.Click
		Me.ExtendedRTF.SelectionAlignment = HorizontalAlignment.Center
		' Die Ausrichtungsschaltflächen müssen zur neuen Absatzformatierung passen.
		Me.SetAlignmentCheckedState()
	End Sub

	''' <summary>Richtet die Auswahl rechtsbündig aus und aktualisiert die Ausrichtungsschaltflächen.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_TextRight_Click(sender As Object, e As EventArgs) Handles ToolStripButton_TextRight.Click
		Me.ExtendedRTF.SelectionAlignment = HorizontalAlignment.Right
		' Die Ausrichtungsschaltflächen müssen zur neuen Absatzformatierung passen.
		Me.SetAlignmentCheckedState()
	End Sub

#End Region

#Region "Ereignisbehandlung der Schaltflächen der Bearbeitungsleiste"

	''' <summary>Öffnet einen Dateiöffnungsdialog und lädt die ausgewählte RTF-Datei in das Steuerelement.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolstripButton_Load_Click(sender As Object, e As EventArgs) Handles ToolStripButton_Load.Click
		' Der Dialog startet im Dokumentenordner; bei Abbruch erfolgt kein Öffnen.
		Me.OpenFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
		Me.OpenFileDialog.Filter = $"RTF-Dateien|*.rtf"
		Me.OpenFileDialog.Title = $"RTF-Datei öffenen"
		Dim result = Me.OpenFileDialog.ShowDialog
		If result = DialogResult.OK Then
			Me.ExtendedRTF.LoadFile(Me.OpenFileDialog.FileName)
		End If
	End Sub

	''' <summary>Öffnet einen Dateispeicherdialog und speichert den RTF-Inhalt in der ausgewählten Datei.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolstripButton_Save_Click(sender As Object, e As EventArgs) Handles ToolStripButton_Save.Click
		' Der Dialog startet im Dokumentenordner; bei Abbruch erfolgt kein Speichern.
		Me.SaveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
		Dim result = Me.SaveFileDialog.ShowDialog
		If result = DialogResult.OK Then
			Me.ExtendedRTF.SaveFile(Me.SaveFileDialog.FileName)
		End If
	End Sub

	''' <summary>Macht die letzte Bearbeitung rückgängig, sofern dies möglich ist.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolstripButton_Undo_Click(sender As Object, e As EventArgs) Handles ToolStripButton_Undo.Click
		' Ohne verfügbaren Rückgängig-Schritt bleibt der Inhalt unverändert.
		If Me.ExtendedRTF.CanUndo Then
			Me.ExtendedRTF.Undo()
			Me.UpdateFormattingButtons()
		End If
	End Sub

	''' <summary>Stellt die letzte rückgängig gemachte Bearbeitung wieder her, sofern dies möglich ist.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolstripButton_Redo_Click(sender As Object, e As EventArgs) Handles ToolStripButton_Redo.Click
		' Nur ein zuvor rückgängig gemachter Schritt kann wiederhergestellt werden.
		If Me.ExtendedRTF.CanRedo Then
			Me.ExtendedRTF.Redo()
			Me.UpdateFormattingButtons()
		End If
	End Sub

	''' <summary>Exportiert den Inhalt nach Bestätigung des Speicherdialogs im ausgewählten Format.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_Export_Click(sender As Object, e As EventArgs) Handles ToolStripButton_Export.Click
		' Der Dialog startet im Dokumentenordner; bei Abbruch erfolgt kein Export.
		Me.SaveFileDialog_Export.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
		Dim result = Me.SaveFileDialog_Export.ShowDialog
		Dim filterindex As Int32
		If result = DialogResult.OK Then
			' Der Filterindex ist einsbasiert und bestimmt das Exportformat.
			filterindex = Me.SaveFileDialog_Export.FilterIndex
			Select Case filterindex
				Case 1 : Me.ExtendedRTF.ExportToFile(RTFExportFormat.PlainText, Me.SaveFileDialog_Export.FileName)
				Case 2 : Me.ExtendedRTF.ExportToFile(RTFExportFormat.Html, Me.SaveFileDialog_Export.FileName)
				Case 3 : Me.ExtendedRTF.ExportToFile(RTFExportFormat.Markdown, Me.SaveFileDialog_Export.FileName)
			End Select
		End If
	End Sub

	''' <summary>Öffnet einen Dateiöffnungsdialog und fügt die ausgewählte Bilddatei in die aktuelle Auswahl ein.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolStripButton_InsertImage_Click(sender As Object, e As EventArgs) Handles ToolStripButton_InsertImage.Click
		' Der Dialog startet im Bildordner; bei Abbruch erfolgt kein Öffnen.
		Me.OpenFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
		Me.OpenFileDialog.Filter = $"Bild-Dateien|*.bmp;*.jpg;*.jpeg;*.png;*.gif"
		Me.OpenFileDialog.Title = $"Bild-Datei öffnen"
		Dim result = Me.OpenFileDialog.ShowDialog
		If result = DialogResult.OK Then
			Me.ExtendedRTF.InsertImage(File.ReadAllBytes(Me.OpenFileDialog.FileName))
		End If
	End Sub

	''' <summary>Öffnet den Dialog zum Einfügen eines Links und fügt den ausgewählten Link in das ExtendedRTF-Steuerelement ein.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolstripButton_InsertLink_Click(sender As Object, e As EventArgs) Handles ToolStripButton_InsertLink.Click
		' Öffnet den Dialog zum Einfügen eines Links und fügt den ausgewählten Link in das ExtendedRTF-Steuerelement ein.
		Dim result As DialogResult = DialogInsertLink.ShowDialog(Me.ExtendedRTF)
		If result = DialogResult.OK Then
			Me.ExtendedRTF.InsertLink(displayText:=DialogInsertLink.LinkDescription, target:=DialogInsertLink.Link)
		End If
	End Sub

	''' <summary>Öffnet den Dialog zum Einfügen einer Tabelle und fügt die ausgewählte Tabelle in das ExtendedRTF-Steuerelement ein.</summary>
	''' <param name="sender">Die auslösende Schaltfläche.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ToolstripButton_InsertTable_Click(sender As Object, e As EventArgs) Handles ToolStripButton_InsertTable.Click
		'Dim result As DialogResult = DialogInsertTable.ShowDialog(Me.ExtendedRTF)
		'If result = DialogResult.OK Then
		'	Me.ExtendedRTF.InsertTable(DialogInsertTable.Rows, DialogInsertTable.Columns)
		'End If


		'NOTE: zum Testen der Tabellenfunktionalität wird hier eine 2x2-Tabelle eingefügt, da der Dialog noch nicht implementiert ist.
		Dim rows As IEnumerable(Of IEnumerable(Of String)) = {New String() {"Name", "Wert"}, New String() {"Beispiel", "42"}}
		Me.ExtendedRTF.InsertTableLikeText(rows)



	End Sub

#End Region

#Region "Ereignisbehandlung ExtendedRTF Control"

	''' <summary>Synchronisiert die Formatierungsschaltflächen mit der geänderten Auswahl.</summary>
	''' <param name="sender">Das Steuerelement, dessen Auswahl geändert wurde.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ExtendedRTF_SelectionChanged(sender As Object, e As EventArgs) Handles ExtendedRTF.SelectionChanged
		Me.UpdateFormattingButtons()
	End Sub

	''' <summary>Aktualisiert die Formatleiste nach eigenen Formatierungsoperationen des Controls.</summary>
	''' <param name="sender">Das Steuerelement, dessen Formatierung geändert wurde.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ExtendedRTF_FormattingChanged(sender As Object, e As EventArgs) Handles ExtendedRTF.FormattingChanged
		Me.UpdateFormattingButtons()
	End Sub

	''' <summary>Aktualisiert die Formatleiste nach zusammengefassten Änderungen des Auswahlstils.</summary>
	''' <param name="sender">Das Steuerelement, dessen Auswahlstil geändert wurde.</param>
	''' <param name="e">Die Ereignisdaten.</param>
	Private Sub ExtendedRTF_SelectionStyleChanged(sender As Object, e As EventArgs) Handles ExtendedRTF.SelectionStyleChanged
		Me.UpdateFormattingButtons()
	End Sub

	''' <summary>Übernimmt die aktuelle Auswahlformatierung in alle Formatierungsschaltflächen.</summary>
	Private Sub UpdateFormattingButtons()
		Me.SetBoldCheckedState()
		Me.SetItalicCheckedState()
		Me.SetUnderlineCheckedState()
		Me.SetStrikeoutCheckedState()
		Me.SetBulletCheckedState()
		Me.SetAlignmentCheckedState()
	End Sub

#End Region

#Region "Hilfsmethoden zur Markierung der Ausrichtungsschaltflächen"

	''' <summary>Aktualisiert die Ausrichtungsschaltflächen anhand der Ausrichtung der aktuellen Auswahl.</summary>
	Private Sub SetAlignmentCheckedState()
		' Je nach Absatzformatierung wird genau die zugehörige Schaltfläche markiert.
		Select Case Me.ExtendedRTF.SelectionAlignment
			Case HorizontalAlignment.Left : Me.SetLeftAlignmentCheckedState()
			Case HorizontalAlignment.Center : Me.SetCenterAlignmentCheckedState()
			Case HorizontalAlignment.Right : Me.SetRightAlignmentCheckedState()
		End Select
	End Sub

	''' <summary>Markiert die Schaltfläche für rechtsbündige Ausrichtung und hebt die übrigen Markierungen auf.</summary>
	Private Sub SetRightAlignmentCheckedState()
		' Die Ausrichtungen schließen einander in der Symbolleiste aus.
		Me.ToolStripButton_TextLeft.Checked = False
		Me.ToolStripButton_TextCenter.Checked = False
		Me.ToolStripButton_TextRight.Checked = True
	End Sub

	''' <summary>Markiert die Schaltfläche für zentrierte Ausrichtung und hebt die übrigen Markierungen auf.</summary>
	Private Sub SetCenterAlignmentCheckedState()
		' Die Ausrichtungen schließen einander in der Symbolleiste aus.
		Me.ToolStripButton_TextLeft.Checked = False
		Me.ToolStripButton_TextCenter.Checked = True
		Me.ToolStripButton_TextRight.Checked = False
	End Sub

	''' <summary>Markiert die Schaltfläche für linksbündige Ausrichtung und hebt die übrigen Markierungen auf.</summary>
	Private Sub SetLeftAlignmentCheckedState()
		' Die Ausrichtungen schließen einander in der Symbolleiste aus.
		Me.ToolStripButton_TextLeft.Checked = True
		Me.ToolStripButton_TextCenter.Checked = False
		Me.ToolStripButton_TextRight.Checked = False
	End Sub

#End Region

#Region "Hilfsmethoden zum setzen der Schriftformatierung"

	''' <summary>Übernimmt den Aufzählungsstatus der Auswahl in die zugehörige Schaltfläche.</summary>
	Private Sub SetBulletCheckedState()
		' Der Aufzählungsstatus wird direkt aus der aktuellen Auswahl übernommen.
		Me.ToolStripButton_ToggleBullets.Checked = Me.ExtendedRTF.SelectionBullet
	End Sub

	''' <summary>Übernimmt den Durchstreichungsstatus der Auswahl; ein unbestimmter Status wird nicht markiert.</summary>
	Private Sub SetStrikeoutCheckedState()
		' Eine uneinheitliche Auswahl liefert keinen eindeutigen Wert und wird nicht markiert.
		Me.ToolStripButton_Strikeout.Checked = Me.ExtendedRTF.SelectionStrikeout.GetValueOrDefault(False)
	End Sub

	''' <summary>Übernimmt den Unterstreichungsstatus der Auswahl; ein unbestimmter Status wird nicht markiert.</summary>
	Private Sub SetUnderlineCheckedState()
		' Eine uneinheitliche Auswahl liefert keinen eindeutigen Wert und wird nicht markiert.
		Me.ToolStripButton_UnderLine.Checked = Me.ExtendedRTF.SelectionUnderline.GetValueOrDefault(False)
	End Sub

	''' <summary>Übernimmt den Kursivstatus der Auswahl; ein unbestimmter Status wird nicht markiert.</summary>
	Private Sub SetItalicCheckedState()
		' Eine uneinheitliche Auswahl liefert keinen eindeutigen Wert und wird nicht markiert.
		Me.ToolStripButton_Italic.Checked = Me.ExtendedRTF.SelectionItalic.GetValueOrDefault(False)
	End Sub

	''' <summary>Übernimmt den Fettschriftstatus der Auswahl; ein unbestimmter Status wird nicht markiert.</summary>
	Private Sub SetBoldCheckedState()
		' Eine uneinheitliche Auswahl liefert keinen eindeutigen Wert und wird nicht markiert.
		Me.ToolStripButton_Bold.Checked = Me.ExtendedRTF.SelectionBold.GetValueOrDefault(False)
	End Sub

	Private Sub ExtendedRTF_LinkTargetClicked(sender As Object, e As LinkClickedEventArgs) Handles ExtendedRTF.LinkTargetClicked
		Select Case MessageBox.Show($"Es soll der Link ""{e.LinkText}"" geöffnet werden.", "Link öffnen", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)

			Case DialogResult.OK
				Dim startinfo As New ProcessStartInfo(e.LinkText) With {.UseShellExecute = True}
				Dim unused = Process.Start(startinfo)
			Case DialogResult.Cancel
				Exit Sub
		End Select
	End Sub

#End Region

End Class