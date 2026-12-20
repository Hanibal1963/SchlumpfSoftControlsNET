' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSegmentEditorDialog.vb
' Author: Andreas Sauer
' Datum: 19.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

Namespace TransparentLabelControl

	''' <summary>Stellt den modalen Editor für formatierten TransparentLabel-Text bereit.</summary>
	Partial Friend NotInheritable Class TransparentLabelSegmentEditorDialog

		Inherits Form

		Private ReadOnly _baseFont As Font
		Private ReadOnly _baseColor As Color
		Private _updatingPreview As Boolean
		Private _loadingEditor As Boolean

		''' <summary>Erstellt den Editor und lädt die vorhandenen Segmente in das Textdokument.</summary>
		''' <param name="baseFont">Standardschrift des Controls.</param>
		''' <param name="baseColor">Standardvordergrundfarbe des Controls.</param>
		''' <param name="segments">Vorhandene Segmente.</param>
		Public Sub New(baseFont As Font, baseColor As Color, segments As TransparentLabelSegmentCollection)
			Me.InitializeComponent()
			Me._baseFont = baseFont
			Me._baseColor = baseColor
			Me.RichTextBox_Editor.Font = Me._baseFont
			Me.RichTextBox_Editor.ForeColor = Me._baseColor
			Me.TransparentLabel_Preview.Font = Me._baseFont
			Me.TransparentLabel_Preview.ForeColor = Me._baseColor
			Me.LoadSegments(segments)
			Me.UpdatePreview()
		End Sub

		''' <summary>Erzeugt aus dem aktuellen Rich-Text-Dokument neue Segmente.</summary>
		''' <returns>Die formatierten, zusammengefassten Segmente.</returns>
		Public Function CreateSegments() As IEnumerable(Of TransparentLabelSegment)
			Dim result As New List(Of TransparentLabelSegment)()
			Dim text As String = Me.RichTextBox_Editor.Text
			If text.Length = 0 Then Return result

			Dim start As Int32 = 0
			Dim currentStyle As FontStyle = Me.GetStyleAt(0)
			Dim currentColor As Color = Me.GetColorAt(0)
			For index As Int32 = 1 To text.Length
				Dim style As FontStyle = If(index < text.Length, Me.GetStyleAt(index), currentStyle)
				Dim color As Color = If(index < text.Length, Me.GetColorAt(index), currentColor)
				If index = text.Length OrElse style <> currentStyle OrElse color <> currentColor Then
					result.Add(Me.CreateSegment(text.Substring(start, index - start), currentStyle, currentColor))
					start = index
					currentStyle = style
					currentColor = color
				End If
			Next
			Return result
		End Function

		''' <summary>Lädt die bestehenden Segmente mit ihrer Darstellung in das Rich-Text-Dokument.</summary>
		''' <param name="segments">Zu ladende Segmente.</param>
		Private Sub LoadSegments(segments As TransparentLabelSegmentCollection)
			Me._loadingEditor = True
			Try
            Dim starts As New List(Of Int32)()
            Dim position As Int32 = 0
            For Each segment As TransparentLabelSegment In segments
                starts.Add(position)
                position += segment.Text.Length
            Next

            Me.RichTextBox_Editor.Clear()
            Me.RichTextBox_Editor.Select(0, 0)
            Me.RichTextBox_Editor.SelectionFont = Me._baseFont
            Me.RichTextBox_Editor.SelectionColor = Me._baseColor
            Dim allText As New System.Text.StringBuilder()
            For Each segment As TransparentLabelSegment In segments
                allText.Append(segment.Text)
            Next
            Me.RichTextBox_Editor.Text = allText.ToString()

            Dim index As Int32 = 0
            For Each segment As TransparentLabelSegment In segments
                If segment.Text.Length > 0 Then Me.ApplyLoadedSegmentFormatting(starts(index), segment)
                index += 1
            Next
            Me.RichTextBox_Editor.Select(0, 0)
			Finally
				Me._loadingEditor = False
			End Try
        End Sub

        ''' <summary>Wendet Stil und Farbe eines Segments auf dessen vollständigen RichTextBox-Bereich an.</summary>
        ''' <param name="start">Startposition des Segmentbereichs.</param>
        ''' <param name="segment">Das zu formatierende Segment.</param>
        Private Sub ApplyLoadedSegmentFormatting(start As Int32, segment As TransparentLabelSegment)
            Dim length As Int32 = segment.Text.Length
            Dim style As FontStyle = If(segment.Style, Me._baseFont.Style)
            Dim color As Color = If(segment.ForeColor = Color.Empty, Me._baseColor, segment.ForeColor)
            Me.RichTextBox_Editor.Select(start, length)
            Using font As New Font(Me._baseFont.FontFamily, Me._baseFont.Size, style, Me._baseFont.Unit)
                Me.RichTextBox_Editor.SelectionFont = font
            End Using
            Me.RichTextBox_Editor.Select(start, length)
            Me.RichTextBox_Editor.SelectionColor = color
            Me.RichTextBox_Editor.Select(start, length)
        End Sub

        ''' <summary>Erstellt ein Segment und entfernt Formatwerte, die dem Control-Standard entsprechen.</summary>
        ''' <param name="text">Segmenttext.</param>
        ''' <param name="style">Schriftschnitt des Texts.</param>
        ''' <param name="color">Vordergrundfarbe des Texts.</param>
        ''' <returns>Das normalisierte Segment.</returns>
        Private Function CreateSegment(text As String, style As FontStyle, color As Color) As TransparentLabelSegment
			Return New TransparentLabelSegment With {
				.Text = text,
				.Style = If(style = Me._baseFont.Style, CType(Nothing, FontStyle?), style),
				.ForeColor = If(color = Me._baseColor, Color.Empty, color)}
		End Function

		''' <summary>Liest den Schriftschnitt einer einzelnen Textposition.</summary>
		''' <param name="index">Textposition.</param>
		''' <returns>Der ermittelte Schriftschnitt.</returns>
		Private Function GetStyleAt(index As Int32) As FontStyle
			Me.RichTextBox_Editor.Select(index, 1)
			Dim font As Font = Me.RichTextBox_Editor.SelectionFont
			Return If(font Is Nothing, Me._baseFont.Style, font.Style)
		End Function

		''' <summary>Liest die Vordergrundfarbe einer einzelnen Textposition.</summary>
		''' <param name="index">Textposition.</param>
		''' <returns>Die ermittelte Vordergrundfarbe.</returns>
		Private Function GetColorAt(index As Int32) As Color
			Me.RichTextBox_Editor.Select(index, 1)
			Return Me.RichTextBox_Editor.SelectionColor
		End Function

		''' <summary>Wendet den gewählten Schriftschnitt auf die aktuelle Auswahl an.</summary>
		''' <param name="style">Zu toggelnder Schriftschnitt.</param>
		Private Sub ApplyStyle(style As FontStyle)
			If Me.RichTextBox_Editor.SelectionLength = 0 Then Return
			Dim current As Font = Me.RichTextBox_Editor.SelectionFont
			Dim currentStyle As FontStyle = If(current Is Nothing, Me._baseFont.Style, current.Style)
			Dim newStyle As FontStyle = If((currentStyle And style) = style, currentStyle And Not style, currentStyle Or style)
			Using font As New Font(Me._baseFont.FontFamily, Me._baseFont.Size, newStyle)
				Me.RichTextBox_Editor.SelectionFont = font
			End Using
			Me.UpdatePreview()
		End Sub

		''' <summary>Öffnet die Farbauswahl und wendet die Farbe auf die Auswahl an.</summary>
		''' <param name="sender">Auslösendes Steuerelement.</param>
		''' <param name="e">Ereignisdaten.</param>
		Private Sub SelectColor(sender As Object, e As EventArgs)
			If Me.RichTextBox_Editor.SelectionLength = 0 Then Return
			Using dialog As New ColorDialog With {.Color = Me.RichTextBox_Editor.SelectionColor, .FullOpen = True}
				If dialog.ShowDialog(Me) = DialogResult.OK Then
					Me.RichTextBox_Editor.SelectionColor = dialog.Color
					Me.UpdatePreview()
				End If
			End Using
		End Sub

		''' <summary>Erzeugt die Control-nahe Darstellung der aktuellen Editorinhalte.</summary>
		Private Sub UpdatePreview()
			If Me._updatingPreview OrElse Me.TransparentLabel_Preview Is Nothing OrElse Me.RichTextBox_Editor Is Nothing Then Return
			Me._updatingPreview = True
            Dim selectionStart As Int32 = Me.RichTextBox_Editor.SelectionStart
            Dim selectionLength As Int32 = Me.RichTextBox_Editor.SelectionLength
            Try
                Me.TransparentLabel_Preview.Segments.Clear()
                For Each segment As TransparentLabelSegment In Me.CreateSegments()
                    Me.TransparentLabel_Preview.Segments.Add(segment)
                Next
                Me.TransparentLabel_Preview.Invalidate()
            Finally
                Dim textLength As Int32 = Me.RichTextBox_Editor.TextLength
                Me.RichTextBox_Editor.Select(Math.Min(selectionStart, textLength), Math.Min(selectionLength, textLength - Math.Min(selectionStart, textLength)))
                Me._updatingPreview = False
            End Try
		End Sub

		''' <summary>Synchronisiert die Vorschau nach einer Text- oder Formatänderung.</summary>
		''' <param name="sender">Editor.</param>
		''' <param name="e">Ereignisdaten.</param>
		Private Sub EditorTextChanged(sender As Object, e As EventArgs) Handles RichTextBox_Editor.TextChanged
			Me.UpdatePreview()
		End Sub

		''' <summary>Aktualisiert den Zustand der Formatierungsschaltflächen.</summary>
		''' <param name="sender">Editor.</param>
		''' <param name="e">Ereignisdaten.</param>
		Private Sub EditorSelectionChanged(sender As Object, e As EventArgs) Handles RichTextBox_Editor.SelectionChanged
			Dim font As Font = Me.RichTextBox_Editor.SelectionFont
			Dim style As FontStyle = If(font Is Nothing, Me._baseFont.Style, font.Style)
			Me.ToolStripButton_Bold.Checked = (style And FontStyle.Bold) = FontStyle.Bold
			Me.ToolStripButton_Italic.Checked = (style And FontStyle.Italic) = FontStyle.Italic
			Me.ToolStripButton_Underline.Checked = (style And FontStyle.Underline) = FontStyle.Underline
		End Sub

		''' <summary>
		''' Wendet den gewählten Schriftschnitt oder die gewählte Farbe auf die aktuelle Auswahl an.
		''' </summary>
		''' <param name="sender">Auslösendes Steuerelement.</param>
		''' <param name="e">Ereignisdaten.</param>
		Private Sub ToolStripButton_Click(sender As Object, e As EventArgs) Handles ToolStripButton_Bold.Click, ToolStripButton_Italic.Click, ToolStripButton_Underline.Click, ToolStripButton_Color.Click, Button_OK.Click, Button_Cancel.Click
			Select Case True
				Case sender Is Me.ToolStripButton_Bold : Me.ApplyStyle(FontStyle.Bold)
				Case sender Is Me.ToolStripButton_Italic : Me.ApplyStyle(FontStyle.Italic)
				Case sender Is Me.ToolStripButton_Underline : Me.ApplyStyle(FontStyle.Underline)
				Case sender Is Me.ToolStripButton_Color : Me.SelectColor(sender, e)
				Case sender Is Me.Button_OK : Me.DialogResult = DialogResult.OK
				Case sender Is Me.Button_Cancel : Me.DialogResult = DialogResult.Cancel
			End Select
		End Sub

	End Class

End Namespace
