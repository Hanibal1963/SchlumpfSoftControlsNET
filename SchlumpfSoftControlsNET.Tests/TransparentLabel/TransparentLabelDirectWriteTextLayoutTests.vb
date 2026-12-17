' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelDirectWriteTextLayoutTests.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.TransparentLabelControl

Namespace SchlumpfSoftControlsNET.Tests.TransparentLabelControl

    ''' <summary>Prüft die native Messung und Bereichsformatierung für das Segmentlayout.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
	Public Class TransparentLabelDirectWriteTextLayoutTests

        ''' <summary>Prüft die Messung eines formatierten und umgebrochenen Texts.</summary>
        <TestMethod>
        Public Sub Layout_MeasuresStyledAndWrappedText()
			Using layout As TransparentLabelDirectWriteTextLayout = TransparentLabelDirectWriteTextLayout.Create("Ein langer Text für mehrere Zeilen", "Segoe UI", 16, 75, 500, False, True)
				layout.SetStyle(4, 6, FontStyle.Bold Or FontStyle.Italic Or FontStyle.Underline Or FontStyle.Strikeout)
				Dim metrics As TransparentLabelDirectWriteTextMetrics = layout.GetMetrics()
				Assert.IsGreaterThan(CSng(0), metrics.Width)
				Assert.IsGreaterThan(CSng(0), metrics.Height)
				Assert.IsGreaterThan(CUInt(1), metrics.LineCount)
				Assert.AreEqual(CSng(75), metrics.LayoutWidth)
			End Using
		End Sub

		''' <summary>Prüft, dass bidirektionaler Text ohne getrennte Segmentmessung verarbeitet wird.</summary>
		<TestMethod>
		Public Sub Layout_MeasuresRightToLeftText()
			Using layout As TransparentLabelDirectWriteTextLayout = TransparentLabelDirectWriteTextLayout.Create("مرحبا 123", "Segoe UI", 16, 500, 100, True, False)
				layout.SetStyle(0, 5, FontStyle.Bold)
				Dim metrics As TransparentLabelDirectWriteTextMetrics = layout.GetMetrics()
				Assert.IsGreaterThan(CSng(0), metrics.Width)
				Assert.AreEqual(CUInt(1), metrics.LineCount)
			End Using
		End Sub

		''' <summary>Prüft die Begrenzung von Formatbereichen vor einem nativen Aufruf.</summary>
		<TestMethod>
		Public Sub SetStyle_RejectsRangesOutsideText()
			Using layout As TransparentLabelDirectWriteTextLayout = TransparentLabelDirectWriteTextLayout.Create("Text", "Segoe UI", 16, 100, 100, False, True)
				Dim firstException As ArgumentOutOfRangeException = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() layout.SetStyle(-1, 1, FontStyle.Bold))
				Dim secondException As ArgumentOutOfRangeException = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() layout.SetStyle(3, 2, FontStyle.Bold))
                Assert.AreEqual("start", firstException.ParamName)
                Assert.AreEqual("length", secondException.ParamName)
            End Using
        End Sub

        ''' <summary>Prüft native Ausrichtung und Kürzung mit einem DirectWrite-Auslassungszeichen.</summary>
        <TestMethod>
        Public Sub Layout_AcceptsAlignmentAndEllipsis()
            Using layout As TransparentLabelDirectWriteTextLayout = TransparentLabelDirectWriteTextLayout.Create("Ein langer Text für die Kürzung", "Segoe UI", 16, 50, 25, False, False, True)
                layout.SetAlignment(1, 2)
                layout.SetMnemonicUnderline(0, 1)
                Dim metrics As TransparentLabelDirectWriteTextMetrics = layout.GetMetrics()
                Assert.IsGreaterThan(CSng(0), metrics.Height)
            End Using
        End Sub

        ''' <summary>Prüft die Bereichsgrenzen und leere Farbbereiche für UTF-16-Text.</summary>
        <TestMethod>
        Public Sub SetColor_ValidatesUtf16Ranges()
            Using layout As TransparentLabelDirectWriteTextLayout = TransparentLabelDirectWriteTextLayout.Create("A😀B", "Segoe UI", 16, 100, 100, False, True)
                Dim firstException As ArgumentOutOfRangeException = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() layout.SetColor(-1, 1, Color.Red))
                Dim secondException As ArgumentOutOfRangeException = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() layout.SetColor(3, 2, Color.Red))
                Assert.AreEqual("start", firstException.ParamName)
                Assert.AreEqual("length", secondException.ParamName)
                layout.SetColor(4, 0, Color.Blue)
                Assert.AreEqual(0, layout.ColorRanges.Count)
                layout.SetColor(1, 2, Color.Red)
                Assert.AreEqual(1, layout.ColorRanges.Count)
            End Using
        End Sub

    End Class

End Namespace