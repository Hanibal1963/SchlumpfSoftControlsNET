' --------------------------------------------------------------------------------------------------------
' Datei: ExtendedRTFEventTests.vb
' Author: Andreas Sauer
' Datum: 13.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Diagnostics
Imports System.Drawing
Imports System.Threading
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.ExtendedRTFControl

Namespace SchlumpfSoftControlsNET.Tests.ExtendedRTFControl

	''' <summary>Prüft Formatierungsereignisse und entprellte Auswahlbenachrichtigungen auf dem STA-Thread.</summary>
	<STATestClass>
	<OSCondition(OperatingSystems.Windows)>
	Public Class ExtendedRTFEventTests

		''' <summary>Eigene Änderungen melden einmal pro Aufruf; unveränderte und ungültige Werte melden nicht.</summary>
		<TestMethod>
		Public Sub FormattingChanged_ReportsChangesAndIgnoresNoOps()
			Using control As New ExtendedRTF()
				control.Text = "abcd"
				control.Select(0, 4)
				Dim count = 0
				AddHandler control.FormattingChanged, Sub(sender, args) count += 1
				control.SelectionBold = True
				Assert.AreEqual(1, count)
				control.SelectionBold = True
				control.SelectionBold = Nothing
				control.SelectionFontSize = control.SelectionFontSize
				Assert.AreEqual(1, count)
				control.SelectionForeColor = Color.Red
				control.SelectionForeColor = Color.Red
				Assert.AreEqual(2, count)
				control.ClearFormatting()
				Assert.AreEqual(3, count)
				control.ClearFormatting()
				Assert.AreEqual(3, count)
				Dim unused = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() control.SelectionLeftIndent = -1)
				Assert.AreEqual(3, count)
			End Using
		End Sub

		''' <summary>Ein gemischter Stil wird einheitlich gesetzt und eine Transaktion fasst Ereignisse nicht zusammen.</summary>
		<TestMethod>
		Public Sub FormattingChanged_MixedSelectionAndUndoTransaction()
			Using control As New ExtendedRTF()
				control.Text = "abcd"
				control.Select(0, 2)
				control.SelectionBold = True
				control.Select(0, 4)
				Assert.IsFalse(control.SelectionBold.HasValue)
				Dim count = 0
				AddHandler control.FormattingChanged, Sub(sender, args) count += 1
				Using control.BeginUndoTransaction()
					control.SelectionBold = True
					control.SelectionItalic = True
					Assert.AreEqual(2, count)
				End Using
				Assert.AreEqual(2, count)
				Assert.IsTrue(control.SelectionBold.Value)
			End Using
		End Sub

		''' <summary>Schnelle Auswahlwechsel und interne Zwischenpositionen erzeugen eine verzögerte Meldung.</summary>
		<TestMethod>
		Public Sub SelectionStyleChanged_DebouncesSelectionAndFormatting()
			Using control As New ExtendedRTF()
				control.Text = "abcdef"
				Dim count = 0
				Dim baseCount = 0
				Dim owner = Thread.CurrentThread
				AddHandler control.SelectionChanged, Sub(sender, args) baseCount += 1
				AddHandler control.SelectionStyleChanged,
					Sub(sender, args)
						Assert.AreSame(owner, Thread.CurrentThread)
						Assert.AreEqual(1, control.SelectionStart)
						Assert.AreEqual(4, control.SelectionLength)
						count += 1
					End Sub
				control.Select(0, 2)
				control.Select(1, 4)
				control.SelectionBold = True
				Assert.AreEqual(0, count)
				Assert.IsGreaterThan(0, baseCount)
				PumpUntil(Function() count = 1)
				PumpFor(200)
				Assert.AreEqual(1, count)
			End Using
		End Sub

		''' <summary>Eine erneute Auswahländerung aus einem Handler plant eine separate spätere Benachrichtigung.</summary>
		<TestMethod>
		Public Sub SelectionStyleChanged_ReentrantSelectionIsDeliveredLater()
			Using control As New ExtendedRTF()
				control.Text = "abcd"
				Dim count = 0
				Dim depth = 0
				AddHandler control.SelectionStyleChanged,
					Sub(sender, args)
						depth += 1
						Assert.AreEqual(1, depth)
						count += 1
						If count = 1 Then control.Select(2, 1)
						depth -= 1
					End Sub
				control.Select(0, 1)
				PumpUntil(Function() count = 2)
				Assert.AreEqual(2, control.SelectionStart)
			End Using
		End Sub

		''' <summary>Ein zerstörtes Handle und ein freigegebenes Control liefern keine veralteten Timerereignisse.</summary>
		<TestMethod>
		Public Sub SelectionStyleChanged_HandleRecreationAndDisposeCancelPendingEvents()
			Dim count = 0
			Using control As New RecreatedHandleExtendedRtf()
				control.Text = "abcd"
				Dim selectionEvents = 0
				AddHandler control.SelectionStyleChanged, Sub(sender, args) count += 1
				control.Select(0, 2)
				AddHandler control.SelectionChanged, Sub(sender, args) selectionEvents += 1
				control.RecreateNativeHandle()
				PumpFor(250)
				Assert.AreEqual(If(selectionEvents > 0, 1, 0), count)
				count = 0
				control.Select(1, 1)
				PumpUntil(Function() count = 1)
				control.Select(2, 1)
			End Using
			PumpFor(250)
			Assert.AreEqual(1, count)
		End Sub

		''' <summary>Verarbeitet Nachrichten bis zur erfüllten Bedingung oder bis zum Timeout.</summary>
		''' <param name="condition">Erwarteter Zustand.</param>
		Private Shared Sub PumpUntil(condition As Func(Of Boolean))
			Dim clock = Stopwatch.StartNew()
			While Not condition() AndAlso clock.ElapsedMilliseconds < 5000
				Application.DoEvents()
				Thread.Sleep(10)
			End While
			Assert.IsTrue(condition(), "Die erwartete Benachrichtigung ist nicht eingetroffen.")
		End Sub

		''' <summary>Verarbeitet Nachrichten während der angegebenen Zeit.</summary>
		''' <param name="milliseconds">Dauer der Nachrichtenverarbeitung.</param>
		Private Shared Sub PumpFor(milliseconds As Int32)
			Dim clock = Stopwatch.StartNew()
			While clock.ElapsedMilliseconds < milliseconds
				Application.DoEvents()
				Thread.Sleep(10)
			End While
		End Sub

		''' <summary>Erlaubt im Test die Neuerstellung des nativen Rich-Edit-Handles.</summary>
		Private NotInheritable Class RecreatedHandleExtendedRtf
			Inherits ExtendedRTF

			''' <summary>Ersetzt das native Handle unter Verwendung des WinForms-Lebenszyklus.</summary>
			Public Sub RecreateNativeHandle()
				Me.RecreateHandle()
			End Sub

		End Class

	End Class

End Namespace
