' --------------------------------------------------------------------------------------------------------
' Datei: ExtendedRTFStyleTests.vb
' Author: Andreas Sauer
' Datum: 13.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.ExtendedRTFControl

Namespace SchlumpfSoftControlsNET.Tests.ExtendedRTFControl

	''' <summary>Prüft die Anwendung wiederverwendbarer Zeichen- und Absatzstile.</summary>
	<STATestClass>
	<OSCondition(OperatingSystems.Windows)>
	Public Class ExtendedRTFStyleTests

		''' <summary>Vordefinierte Vorlagen sind unabhängig und setzen nur ihre festgelegten Attribute.</summary>
		<TestMethod>
		Public Sub Presets_AreIndependentAndApplySpecifiedAttributes()
			Dim heading = RTFTextStyle.CreateHeading()
			heading.Bold = False
			Assert.IsTrue(RTFTextStyle.CreateHeading().Bold.Value)
			Using control As New ExtendedRTF()
				control.Text = "Beispiel"
				control.SelectAll()
				control.ApplyStyle(RTFTextStyle.CreateHeading())
				Assert.AreEqual(16.0F, control.SelectionFontSize.Value)
				Assert.IsTrue(control.SelectionBold.Value)
				control.ApplyStyle(RTFTextStyle.CreateCode())
				Using selected = control.SelectionFont
					Assert.AreEqual("Consolas", selected.FontFamily.Name)
				End Using
				Assert.IsTrue(control.SelectionBold.Value)
				control.ApplyStyle(RTFTextStyle.CreateNote())
				Assert.IsTrue(control.SelectionItalic.Value)
				Assert.AreEqual(16.0F, control.SelectionFontSize.Value)
			End Using
		End Sub

		''' <summary>Ein individueller Stil erhält nicht gesetzte gemischte Zeichenattribute und die Auswahl.</summary>
		<TestMethod>
		Public Sub ApplyStyle_MixedSelectionPreservesUnspecifiedAttributes()
			Using control As New ExtendedRTF()
				control.Text = "abcd"
				control.Select(0, 2)
				control.SelectionBold = True
				control.Select(0, 4)
				Dim count = 0
				AddHandler control.FormattingChanged, Sub(sender, args) count += 1
				Dim style As New RTFTextStyle With {.Italic = True, .ForeColor = Color.Red, .BackColor = Color.Yellow, .Alignment = HorizontalAlignment.Center, .LeftIndent = 20}
				control.ApplyStyle(style)
				Assert.AreEqual(1, count)
				Assert.AreEqual(0, control.SelectionStart)
				Assert.AreEqual(4, control.SelectionLength)
				Assert.IsFalse(control.SelectionBold.HasValue)
				Assert.IsTrue(control.SelectionItalic.Value)
				Assert.AreEqual(Color.Red.ToArgb(), control.SelectionForeColor.ToArgb())
				Assert.AreEqual(Color.Yellow.ToArgb(), control.SelectionBackColor.ToArgb())
				Assert.AreEqual(HorizontalAlignment.Center, control.SelectionAlignment)
				Assert.AreEqual(20, control.SelectionLeftIndent.Value)
				control.Select(0, 2)
				Assert.IsTrue(control.SelectionBold.Value)
				control.Select(2, 2)
				Assert.IsFalse(control.SelectionBold.Value)
			End Using
		End Sub

		''' <summary>Gemischte Flags werden bei explizitem False einheitlich entfernt.</summary>
		<TestMethod>
		Public Sub ApplyStyle_ExplicitFalseResolvesMixedFlag()
			Using control As New ExtendedRTF()
				control.Text = "abcd"
				control.Select(0, 2)
				control.SelectionBold = True
				control.SelectAll()
				control.ApplyStyle(New RTFTextStyle With {.Bold = False})
				Assert.IsTrue(control.SelectionBold.HasValue)
				Assert.IsFalse(control.SelectionBold.Value)
			End Using
		End Sub

		''' <summary>Ein Stil wirkt ohne Auswahl auf das Eingabeformat und ein No-op löst kein Ereignis aus.</summary>
		<TestMethod>
		Public Sub ApplyStyle_CaretAndNoOp()
			Using control As New ExtendedRTF()
				control.Text = "abc"
				control.Select(1, 0)
				Dim count = 0
				AddHandler control.FormattingChanged, Sub(sender, args) count += 1
				control.ApplyStyle(New RTFTextStyle())
				Assert.AreEqual(0, count)
				control.ApplyStyle(New RTFTextStyle With {.Bold = True, .FontSize = 16.0F})
				Assert.AreEqual(1, count)
				Assert.AreEqual(1, control.SelectionStart)
				Assert.AreEqual(0, control.SelectionLength)
				Assert.IsTrue(control.SelectionBold.Value)
				control.ApplyStyle(New RTFTextStyle With {.Bold = True, .FontSize = 16.0F})
				Assert.AreEqual(1, count)
			End Using
		End Sub

		''' <summary>Ungültige Stilwerte ändern weder Inhalt noch Auswahl oder Formatierung.</summary>
		<TestMethod>
		Public Sub ApplyStyle_InvalidValuesAreRejectedBeforeMutation()
			Using control As New ExtendedRTF()
				control.Text = "abc"
				control.SelectAll()
				Dim before = control.Rtf
				Dim count = 0
				AddHandler control.FormattingChanged, Sub(sender, args) count += 1
				Dim nullError = Assert.ThrowsExactly(Of ArgumentNullException)(Sub() control.ApplyStyle(Nothing))
				Dim sizeError = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() control.ApplyStyle(New RTFTextStyle With {.Bold = True, .FontSize = Single.NaN}))
				Dim smallError = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() control.ApplyStyle(New RTFTextStyle With {.Bold = True, .FontSize = 7.0F}))
				Dim bigError = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() control.ApplyStyle(New RTFTextStyle With {.FontSize = 1639.0F}))
				Dim indentError = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() control.ApplyStyle(New RTFTextStyle With {.Bold = True, .LeftIndent = -1}))
				Dim alignError = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() control.ApplyStyle(New RTFTextStyle With {.Bold = True, .Alignment = CType(999, HorizontalAlignment)}))
				Dim colorError = Assert.ThrowsExactly(Of ArgumentException)(Sub() control.ApplyStyle(New RTFTextStyle With {.Bold = True, .ForeColor = Color.Empty}))
				Dim familyError = Assert.ThrowsExactly(Of ArgumentException)(Sub() control.ApplyStyle(New RTFTextStyle With {.Bold = True, .FontFamilyName = "FontDoesNotExist_987654321"}))
				Assert.AreEqual(before, control.Rtf)
				Assert.AreEqual(0, control.SelectionStart)
				Assert.AreEqual(3, control.SelectionLength)
				Assert.AreEqual(0, count)
			End Using
		End Sub

		''' <summary>Eine manuelle Undo-Transaktion gruppiert Zeichen- und Absatzänderungen der Vorlage.</summary>
		<TestMethod>
		Public Sub ApplyStyle_ManualUndoAndRedo()
			Using control As New ExtendedRTF()
				control.Text = "abc"
				control.SelectAll()
				control.ClearUndo()
				Dim before = control.Rtf
				Using control.BeginUndoTransaction()
					control.ApplyStyle(New RTFTextStyle With {.Bold = True, .Italic = True, .ForeColor = Color.Red, .Alignment = HorizontalAlignment.Center})
				End Using
				Dim after = control.Rtf
				Assert.AreNotEqual(before, after)
				control.Undo()
				Assert.AreEqual(before, control.Rtf)
				control.Redo()
				Assert.AreEqual(after, control.Rtf)
			End Using
		End Sub

	End Class

End Namespace
