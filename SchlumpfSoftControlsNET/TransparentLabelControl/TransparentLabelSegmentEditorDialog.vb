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

		''' <summary>Erstellt den Editor und lädt die vorhandenen Segmente in das Textdokument.</summary>
		''' <param name="baseFont">Standardschrift des Controls.</param>
		''' <param name="baseColor">Standardvordergrundfarbe des Controls.</param>
		''' <param name="segments">Vorhandene Segmente.</param>
		Public Sub New(baseFont As Font, baseColor As Color, segments As TransparentLabelSegmentCollection)
			Me.InitializeComponent()
			Me._baseFont = baseFont
			Me._baseColor = baseColor
			AddHandler Me.ToolStripButton_Bold.Click, Sub(sender As Object, e As EventArgs) Me.ApplyStyle(FontStyle.Bold)
			AddHandler Me._italicButton.Click, Sub(sender As Object, e As EventArgs) Me.ApplyStyle(FontStyle.Italic)
			AddHandler Me._underlineButton.Click, Sub(sender As Object, e As EventArgs) Me.ApplyStyle(FontStyle.Underline)
			AddHandler Me._colorButton.Click, AddressOf Me.SelectColor
			AddHandler Me._editor.SelectionChanged, AddressOf Me.EditorSelectionChanged
			AddHandler Me._editor.TextChanged, AddressOf Me.EditorTextChanged

			Me.LoadSegments(segments)
			Me.UpdatePreview()
		End Sub

		''' <summary>Erzeugt aus dem aktuellen Rich-Text-Dokument neue Segmente.</summary>
		''' <returns>Die formatierten, zusammengefassten Segmente.</returns>
		Public Function CreateSegments() As IEnumerable(Of TransparentLabelSegment)
			Dim result As New List(Of TransparentLabelSegment)()
			Dim text As String = Me._editor.Text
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
			For Each segment As TransparentLabelSegment In segments
				Dim start As Int32 = Me._editor.TextLength
				Me._editor.AppendText(segment.Text)
				If segment.Text.Length = 0 Then Continue For
				Me._editor.Select(start, segment.Text.Length)
				Dim style As FontStyle = If(segment.Style, Me._baseFont.Style)
				Using font As New Font(Me._baseFont.FontFamily, Me._baseFont.Size, style)
					Me._editor.SelectionFont = font
				End Using
				Me._editor.SelectionColor = If(segment.ForeColor = Color.Empty, Me._baseColor, segment.ForeColor)
			Next
			Me._editor.Select(0, 0)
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
			Me._editor.Select(index, 1)
			Dim font As Font = Me._editor.SelectionFont
			Return If(font Is Nothing, Me._baseFont.Style, font.Style)
		End Function

		''' <summary>Liest die Vordergrundfarbe einer einzelnen Textposition.</summary>
		''' <param name="index">Textposition.</param>
		''' <returns>Die ermittelte Vordergrundfarbe.</returns>
		Private Function GetColorAt(index As Int32) As Color
			Me._editor.Select(index, 1)
			Return Me._editor.SelectionColor
		End Function

		''' <summary>Wendet den gewählten Schriftschnitt auf die aktuelle Auswahl an.</summary>
		''' <param name="style">Zu toggelnder Schriftschnitt.</param>
		Private Sub ApplyStyle(style As FontStyle)
			If Me._editor.SelectionLength = 0 Then Return
			Dim current As Font = Me._editor.SelectionFont
			Dim currentStyle As FontStyle = If(current Is Nothing, Me._baseFont.Style, current.Style)
			Dim newStyle As FontStyle = If((currentStyle And style) = style, currentStyle And Not style, currentStyle Or style)
			Using font As New Font(Me._baseFont.FontFamily, Me._baseFont.Size, newStyle)
				Me._editor.SelectionFont = font
			End Using
			Me.UpdatePreview()
		End Sub

		''' <summary>Öffnet die Farbauswahl und wendet die Farbe auf die Auswahl an.</summary>
		''' <param name="sender">Auslösendes Steuerelement.</param>
		''' <param name="e">Ereignisdaten.</param>
		Private Sub SelectColor(sender As Object, e As EventArgs)
			If Me._editor.SelectionLength = 0 Then Return
			Using dialog As New ColorDialog With {.Color = Me._editor.SelectionColor, .FullOpen = True}
				If dialog.ShowDialog(Me) = DialogResult.OK Then
					Me._editor.SelectionColor = dialog.Color
					Me.UpdatePreview()
				End If
			End Using
		End Sub

		''' <summary>Synchronisiert die Vorschau nach einer Text- oder Formatänderung.</summary>
		''' <param name="sender">Editor.</param>
		''' <param name="e">Ereignisdaten.</param>
		Private Sub EditorTextChanged(sender As Object, e As EventArgs)
			Me.UpdatePreview()
		End Sub

		''' <summary>Aktualisiert den Zustand der Formatierungsschaltflächen.</summary>
		''' <param name="sender">Editor.</param>
		''' <param name="e">Ereignisdaten.</param>
		Private Sub EditorSelectionChanged(sender As Object, e As EventArgs)
			Dim font As Font = Me._editor.SelectionFont
			Dim style As FontStyle = If(font Is Nothing, Me._baseFont.Style, font.Style)
			Me.ToolStripButton_Bold.Checked = (style And FontStyle.Bold) = FontStyle.Bold
			Me._italicButton.Checked = (style And FontStyle.Italic) = FontStyle.Italic
			Me._underlineButton.Checked = (style And FontStyle.Underline) = FontStyle.Underline
		End Sub

		''' <summary>Erzeugt die Control-nahe Darstellung der aktuellen Editorinhalte.</summary>
		Private Sub UpdatePreview()
			If Me._updatingPreview OrElse Me._preview Is Nothing OrElse Me._editor Is Nothing Then Return
			Me._updatingPreview = True
			Try
				Me._preview.Segments.Clear()
				For Each segment As TransparentLabelSegment In Me.CreateSegments()
					Me._preview.Segments.Add(segment)
				Next
				Me._preview.Invalidate()
			Finally
				Me._updatingPreview = False
			End Try
		End Sub


	End Class

End Namespace
