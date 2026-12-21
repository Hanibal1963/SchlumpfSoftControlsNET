' --------------------------------------------------------------------------------------------------------
' Datei: ExtendedRTFInsertTests.vb
' Author: Andreas Sauer
' Datum: 13.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.ExtendedRTFControl

Namespace SchlumpfSoftControlsNET.Tests.ExtendedRTFControl

	''' <summary>Prüft die Einfügung von Bildern, nativen Links und tabellarischem Text.</summary>
	<STATestClass>
	<OSCondition(OperatingSystems.Windows)>
	Public Class ExtendedRTFInsertTests

		''' <summary>Sendet eine Mausnachricht an das native Rich-Edit-Control.</summary>
		''' <param name="handle">Handle des Testcontrols.</param>
		''' <param name="message">Nachrichtenkennung.</param>
		''' <param name="wParam">Tastenzustand.</param>
		''' <param name="lParam">Mauskoordinaten.</param>
		''' <returns>Das native Nachrichtenergebnis.</returns>
		<DllImport("user32.dll", EntryPoint:="SendMessageW")>
		Private Shared Function SendMessage(handle As IntPtr, message As Int32, wParam As IntPtr, lParam As IntPtr) As IntPtr
		End Function

		''' <summary>GDI+-Bildformate werden als PNG eingebettet und überstehen einen RTF-Roundtrip.</summary>
		<TestMethod>
		Public Sub InsertImage_ConvertsImagesAndRoundTrips()
			Using bitmap As New Bitmap(4, 3), stream As New MemoryStream(), editor As New ExtendedRTF()
				bitmap.SetPixel(0, 0, Color.Red)
				bitmap.Save(stream, ImageFormat.Bmp)
				editor.Text = "vorher nachher"
				editor.Select(0, 6)
				editor.InsertImage(stream.ToArray())
				Assert.Contains("\pict", editor.Rtf)
				Assert.Contains("nachher", editor.Text)
				Using copy As New ExtendedRTF()
					copy.Rtf = editor.Rtf
					Assert.Contains("\pict", copy.Rtf)
				End Using
			End Using
		End Sub

		''' <summary>Tabellenartige Texte ersetzen die Auswahl und normalisieren Zelltrennzeichen.</summary>
		<TestMethod>
		Public Sub InsertTableLikeText_NormalizesAndPreservesUnicode()
			Using editor As New ExtendedRTF()
				editor.Text = "alt"
				editor.SelectAll()
				Dim rows As IEnumerable(Of IEnumerable(Of String)) = {New String() {"Grüße", "a" & vbTab & "b"}, New String() {"世界", "c" & vbCrLf & "d"}}
				editor.InsertTableLikeText(rows)
				Assert.AreEqual("Grüße" & vbTab & "a b" & vbLf & "世界" & vbTab & "c d", editor.Text.Replace(vbCrLf, vbLf, StringComparison.Ordinal))
			End Using
		End Sub

		''' <summary>Ungültige Eingaben und Schreibschutz verändern das Dokument nicht.</summary>
		<TestMethod>
		Public Sub InsertMethods_InvalidInputsAndReadOnlyPreserveDocument()
			Using editor As New ExtendedRTF()
				editor.Text = "unverändert"
				editor.Select(1, 3)
				Dim before = editor.Rtf
				Dim imageError = Assert.ThrowsExactly(Of ArgumentException)(Sub() editor.InsertImage(Array.Empty(Of Byte)()))
				Dim linkError = Assert.ThrowsExactly(Of ArgumentException)(Sub() editor.InsertLink("Text", "relative"))
				Dim rowError = Assert.ThrowsExactly(Of ArgumentException)(Sub() editor.InsertTableLikeText(New IEnumerable(Of String)() {Nothing}))
				editor.ReadOnly = True
				Dim imageReadOnly = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() editor.InsertImage(Array.Empty(Of Byte)()))
				Dim linkReadOnly = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() editor.InsertLink("Text", "https://example.com"))
				Dim tableReadOnly = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() editor.InsertTableLikeText(Array.Empty(Of IEnumerable(Of String))()))
				Assert.AreEqual(before, editor.Rtf)
				Assert.AreEqual(1, editor.SelectionStart)
				Assert.AreEqual(3, editor.SelectionLength)
			End Using
		End Sub

		''' <summary>Manuelle Undo-Transaktionen gruppieren Bilder, Links und Text zu einer Einheit.</summary>
		<TestMethod>
		Public Sub InsertMethods_ManualUndoAndRedo()
			Using editor As New ExtendedRTF(), bitmap As New Bitmap(2, 2), bytes As New MemoryStream()
				bitmap.Save(bytes, ImageFormat.Png)
				editor.Text = "Anfang"
				editor.Select(editor.TextLength, 0)
				editor.ClearUndo()
				Dim before = editor.Rtf
				Using editor.BeginUndoTransaction()
					editor.InsertImage(bytes.ToArray())
					editor.InsertLink("Link", "https://example.org/path")
					Dim stringlist As String() = New String() {"A", "B"}
					editor.InsertTableLikeText(New IEnumerable(Of String)() {stringlist})
				End Using
				Dim after = editor.Rtf
				editor.Undo()
				Assert.AreEqual(before, editor.Rtf)
				editor.Redo()
				Assert.AreEqual(after, editor.Rtf)
			End Using
		End Sub

		''' <summary>Ein Link mit Unicode und RTF-Sonderzeichen bleibt beim Speichern und Laden ein natives Feld.</summary>
		<TestMethod>
		Public Sub InsertLink_RoundTripsEscapedUnicode()
			Using editor As New ExtendedRTF(), copy As New ExtendedRTF()
				editor.InsertLink("Grüße {Welt} \ 世界", "https://example.org/a?x=1&y=2")
				Assert.Contains("HYPERLINK", editor.Rtf)
				copy.Rtf = editor.Rtf
				Assert.Contains("HYPERLINK", copy.Rtf)
				Assert.Contains("Grüße {Welt} \ 世界", copy.Text)
			End Using
		End Sub

		''' <summary>Eine native Mausaktivierung meldet das gespeicherte Ziel nach RTF-Roundtrip.</summary>
		<TestMethod>
		Public Sub InsertLink_ClickReportsTargetAfterRoundTrip()
			Using form As New Form(), editor As New ExtendedRTF()
				editor.Dock = DockStyle.Fill
				form.Controls.Add(editor)
				form.Show()
				editor.InsertLink("Besuchen", "https://example.org/path")
				Dim rtf = editor.Rtf
				editor.Rtf = rtf
				Dim clicked As String = Nothing
				AddHandler editor.LinkTargetClicked, Sub(sender, args) clicked = args.LinkText
				Application.DoEvents()
				Dim point = editor.GetPositionFromCharIndex(editor.Text.IndexOf("Besuchen", StringComparison.Ordinal))
				Dim coordinates = New IntPtr(((point.Y + 4) << 16) Or (point.X + 4))
				Dim down = SendMessage(editor.Handle, &H201, New IntPtr(1), coordinates)
				Dim up = SendMessage(editor.Handle, &H202, IntPtr.Zero, coordinates)
				Assert.AreEqual("https://example.org/path", clicked)
			End Using
		End Sub

		''' <summary>Gleiche Beschriftungen behalten ihre Ziele und ein Linkklick beendet keine laufende Undo-Transaktion.</summary>
		<TestMethod>
		Public Sub InsertLink_ClickDuringUndoTransactionKeepsDistinctTargets()
			Using form As New Form(), editor As New ExtendedRTF()
				editor.Dock = DockStyle.Fill
				form.Controls.Add(editor)
				form.Show()
				editor.ClearUndo()
				Dim before = editor.Rtf
				Dim clicked As String = Nothing
				AddHandler editor.LinkTargetClicked, Sub(sender, args) clicked = args.LinkText
				Using editor.BeginUndoTransaction()
					editor.InsertLink("Gleich", "https://example.org/first")
					editor.SelectedText = " "
					editor.InsertLink("Gleich", "https://example.org/second")
					Application.DoEvents()
					Dim index = editor.Text.LastIndexOf("Gleich", StringComparison.Ordinal)
					Dim point = editor.GetPositionFromCharIndex(index)
					Dim coordinates = New IntPtr(((point.Y + 4) << 16) Or (point.X + 4))
					Dim down = SendMessage(editor.Handle, &H201, New IntPtr(1), coordinates)
					Dim up = SendMessage(editor.Handle, &H202, IntPtr.Zero, coordinates)
					Assert.AreEqual("https://example.org/second", clicked)
					editor.Select(editor.TextLength, 0)
					editor.SelectedText = " Ende"
				End Using
				Dim after = editor.Rtf
				editor.Undo()
				Assert.AreEqual(before, editor.Rtf)
				editor.Redo()
				Assert.AreEqual(after, editor.Rtf)
			End Using
		End Sub

	End Class

End Namespace
