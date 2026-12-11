' --------------------------------------------------------------------------------------------------------
' Datei: SevenSegmentValidationTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.SevenSegmentControl

Namespace SchlumpfSoftControlsNET.Tests.SevenSegmentControl

    ''' <summary>Prüft die Eingabeauflösung und den Umgang mit nicht darstellbaren Musterbits.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class SevenSegmentValidationTests

        ''' <summary>Prüft die bisherigen Fallback- und Begrenzungsregeln einschließlich übergroßer Zahlen.</summary>
        <TestMethod>
        <DataRow(Nothing, 0)>
        <DataRow("", 0)>
        <DataRow("?", 0)>
        <DataRow("W", 0)>
        <DataRow(" 9 ", &H6F)>
        <DataRow("-1", &H77)>
        <DataRow("2147483647", &H6F)>
        <DataRow("-2147483648", &H77)>
        <DataRow("2147483648", 0)>
        <DataRow("-2147483649", &H8)>
        <DataRow("Ctext", &H53)>
        <DataRow("ctext", &H58)>
        <DataRow("-text", &H8)>
        Public Sub DigitValue_ResolvesInputAndPreservesOriginal(value As String, expected As Int32)
            Using digit As New SingleDigit()
                digit.DigitValue = value
                Assert.AreEqual(value, digit.DigitValue)
                Assert.AreEqual(expected, digit.CustomBitPattern)
            End Using
        End Sub

        ''' <summary>Prüft unveränderte Rückgabewerte und identische Bilder für überschüssige Bits.</summary>
        <TestMethod>
        <DataRow(-1, &H7F)>
        <DataRow(128, 0)>
        <DataRow(255, &H7F)>
        <DataRow(Int32.MinValue, 0)>
        <DataRow(Int32.MaxValue, &H7F)>
        Public Sub CustomBitPattern_StoresAllBitsButDrawsOnlySeven(value As Int32, visible As Int32)
            Using digit As New SingleDigit With {.Size = New Size(100, 160), .Padding = New Padding(4)}
                digit.CustomBitPattern = value
                Assert.AreEqual(value, digit.CustomBitPattern)
                Using actual As Bitmap = Render(digit)
                    digit.CustomBitPattern = visible
                    Using expected As Bitmap = Render(digit)
                        For y As Int32 = 0 To actual.Height - 1
                            For x As Int32 = 0 To actual.Width - 1
                                Assert.AreEqual(expected.GetPixel(x, y), actual.GetPixel(x, y), $"Abweichendes Pixel ({x}, {y}).")
                            Next
                        Next
                    End Using
                End Using
            End Using
        End Sub

        ''' <summary>Rendert eine Einzelanzeige für den Vergleich der wirksamen Bits.</summary>
        Private Shared Function Render(digit As SingleDigit) As Bitmap
            Dim image As New Bitmap(digit.Width, digit.Height)
            digit.DrawToBitmap(image, New Rectangle(Point.Empty, image.Size))
            Return image
        End Function

    End Class

End Namespace