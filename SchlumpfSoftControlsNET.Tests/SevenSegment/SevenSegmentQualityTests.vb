' --------------------------------------------------------------------------------------------------------
' Datei: SevenSegmentQualityTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.SevenSegmentControl

Namespace SchlumpfSoftControlsNET.Tests.SevenSegmentControl

    ''' <summary>Prüft Qualitätsmodi und ihre Übertragung auf Einzelanzeigen.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class SevenSegmentQualityTests

        ''' <summary>Prüft Standard, Invalidierung und unterschiedliche Bildausgabe beider Qualitätsmodi.</summary>
        <TestMethod>
        Public Sub SingleDigit_QualityModeChangesRenderingAndInvalidatesOnlyOnChange()
            Using digit As New SingleDigit With {.Size = New Size(113, 159), .Padding = New Padding(4), .DigitValue = "8", .BackColor = Color.White, .ForeColor = Color.Black, .InactiveColor = Color.White}
                Assert.AreEqual(SegmentQualityMode.Performance, digit.QualityMode)
                Dim unused As IntPtr = digit.Handle
                Dim count As Int32 = 0
                AddHandler digit.Invalidated, Sub(sender, e) count += 1
                Using performance As Bitmap = Render(digit)
                    digit.QualityMode = SegmentQualityMode.Performance
                    Assert.AreEqual(0, count)
                    digit.QualityMode = SegmentQualityMode.HighQuality
                    Assert.AreEqual(1, count)
                    Using quality As Bitmap = Render(digit)
                        Assert.IsTrue(BitmapsDiffer(performance, quality))
                    End Using
                    digit.QualityMode = SegmentQualityMode.Performance
                    Assert.AreEqual(2, count)
                    Using restored As Bitmap = Render(digit)
                        Assert.IsFalse(BitmapsDiffer(performance, restored))
                    End Using
                End Using
            End Using
        End Sub

        ''' <summary>Prüft die Übertragung auf bestehende und neu erzeugte Digits sowie ungültige Werte.</summary>
        <TestMethod>
        Public Sub MultiDigit_QualityModePropagatesAndRejectsInvalidValues()
            Using display As New MultiDigit()
                Assert.AreEqual(SegmentQualityMode.Performance, display.QualityMode)
                display.QualityMode = SegmentQualityMode.HighQuality
                For Each child As Control In display.Controls
                    Assert.AreEqual(SegmentQualityMode.HighQuality, DirectCast(child, SingleDigit).QualityMode)
                Next
                display.DigitCount = 2
                For Each child As Control In display.Controls
                    Assert.AreEqual(SegmentQualityMode.HighQuality, DirectCast(child, SingleDigit).QualityMode)
                Next
                Dim unused = Assert.ThrowsExactly(Of InvalidEnumArgumentException)(Sub() display.QualityMode = CType(42, SegmentQualityMode))
                Assert.AreEqual(SegmentQualityMode.HighQuality, display.QualityMode)
                For Each child As Control In display.Controls
                    Assert.AreEqual(SegmentQualityMode.HighQuality, DirectCast(child, SingleDigit).QualityMode)
                Next
                display.QualityMode = SegmentQualityMode.Performance
                For Each child As Control In display.Controls
                    Assert.AreEqual(SegmentQualityMode.Performance, DirectCast(child, SingleDigit).QualityMode)
                Next
            End Using
        End Sub

        ''' <summary>Prüft, dass ungültige Modi den Zustand einer Einzelanzeige nicht verändern.</summary>
        <TestMethod>
        Public Sub SingleDigit_QualityModeRejectsInvalidValue()
            Using digit As New SingleDigit()
                Dim unused = Assert.ThrowsExactly(Of InvalidEnumArgumentException)(Sub() digit.QualityMode = CType(-1, SegmentQualityMode))
                Assert.AreEqual(SegmentQualityMode.Performance, digit.QualityMode)
            End Using
        End Sub

        ''' <summary>Rendert eine Einzelanzeige in eine Bitmap.</summary>
        Private Shared Function Render(digit As SingleDigit) As Bitmap
            Dim image As New Bitmap(digit.Width, digit.Height)
            digit.DrawToBitmap(image, New Rectangle(Point.Empty, image.Size))
            Return image
        End Function

        ''' <summary>Vergleicht gleich große Darstellungen pixelgenau.</summary>
        Private Shared Function BitmapsDiffer(first As Bitmap, second As Bitmap) As Boolean
            Assert.AreEqual(first.Size, second.Size)
            For y As Int32 = 0 To first.Height - 1
                For x As Int32 = 0 To first.Width - 1
                    If first.GetPixel(x, y) <> second.GetPixel(x, y) Then Return True
                Next
            Next
            Return False
        End Function

    End Class

End Namespace