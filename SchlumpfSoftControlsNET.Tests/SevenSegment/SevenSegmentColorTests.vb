' --------------------------------------------------------------------------------------------------------
' Datei: SevenSegmentColorTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing
Imports System.ComponentModel
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.SevenSegmentControl

Namespace SchlumpfSoftControlsNET.Tests.SevenSegmentControl

    ''' <summary>Prüft Standardkontraste und die optionale Ableitung inaktiver Farben.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class SevenSegmentColorTests

        ''' <summary>Prüft die Kontrastverhältnisse der Standardfarben anhand relativer sRGB-Luminanz.</summary>
        <TestMethod>
        Public Sub DefaultColors_HaveStrongActiveContrast()
            Using digit As New SingleDigit(), display As New MultiDigit()
                Assert.AreEqual(digit.BackColor, display.BackColor)
                Assert.AreEqual(digit.ForeColor, display.ForeColor)
                Assert.AreEqual(digit.InactiveColor, display.InactiveColor)
                Assert.IsFalse(digit.AutoInactiveColor)
                Assert.IsFalse(display.AutoInactiveColor)
                Assert.IsGreaterThanOrEqualTo(4.5R, Contrast(digit.ForeColor, digit.BackColor))
                Assert.IsGreaterThanOrEqualTo(4.5R, Contrast(digit.ForeColor, digit.InactiveColor))
                Assert.IsGreaterThanOrEqualTo(2.0R, Contrast(digit.InactiveColor, digit.BackColor))
                AssertDesignerDefaults(digit)
                AssertDesignerDefaults(display)
            End Using
        End Sub

        ''' <summary>Prüft automatische Farbableitung, Farbänderungen und Wiederherstellung der manuellen Farbe.</summary>
        <TestMethod>
        Public Sub SingleDigit_AutomaticColorMatchesBlendAndPreservesManualColor()
            Using digit As New SingleDigit With {.Size = New Size(100, 160), .Padding = New Padding(4), .DigitValue = "1", .InactiveColor = Color.Blue}
                Using manual As Bitmap = Render(digit)
                    digit.AutoInactiveColor = True
                    Assert.AreEqual(Color.Blue, digit.InactiveColor)
                    Using automatic As Bitmap = Render(digit)
                        digit.AutoInactiveColor = False
                        digit.InactiveColor = Color.FromArgb(0, 64, 0)
                        Using expected As Bitmap = Render(digit)
                            Assert.IsFalse(BitmapsDiffer(automatic, expected))
                        End Using
                    End Using
                    digit.InactiveColor = Color.Blue
                    digit.AutoInactiveColor = True
                    digit.ForeColor = Color.Red
                    digit.BackColor = Color.White
                    Using changed As Bitmap = Render(digit)
                        digit.AutoInactiveColor = False
                        digit.InactiveColor = Color.FromArgb(255, 191, 191)
                        Using expected As Bitmap = Render(digit)
                            Assert.IsFalse(BitmapsDiffer(changed, expected))
                        End Using
                    End Using
                    digit.InactiveColor = Color.Blue
                    digit.ForeColor = Color.Lime
                    digit.BackColor = Color.Black
                    Using restored As Bitmap = Render(digit)
                        Assert.IsFalse(BitmapsDiffer(manual, restored))
                    End Using
                End Using
            End Using
        End Sub

        ''' <summary>Prüft die Übertragung der Einstellung und den Erhalt der manuellen Farbe bei neuen Digits.</summary>
        <TestMethod>
        Public Sub MultiDigit_AutomaticColorPropagatesToExistingAndNewDigits()
            Using display As New MultiDigit With {.InactiveColor = Color.Blue, .AutoInactiveColor = True}
                For Each child As Control In display.Controls
                    Assert.IsTrue(DirectCast(child, SingleDigit).AutoInactiveColor)
                Next
                display.DigitCount = 2
                For Each child As Control In display.Controls
                    Dim digit As SingleDigit = DirectCast(child, SingleDigit)
                    Assert.IsTrue(digit.AutoInactiveColor)
                    Assert.AreEqual(Color.Blue, digit.InactiveColor)
                Next
                display.AutoInactiveColor = False
                For Each child As Control In display.Controls
                    Dim digit As SingleDigit = DirectCast(child, SingleDigit)
                    Assert.IsFalse(digit.AutoInactiveColor)
                    Assert.AreEqual(Color.Blue, digit.InactiveColor)
                Next
            End Using
        End Sub

        ''' <summary>Prüft die für den Designer hinterlegten Standardfarben und den automatischen Modus.</summary>
        Private Shared Sub AssertDesignerDefaults(control As Control)
            Dim properties As PropertyDescriptorCollection = TypeDescriptor.GetProperties(control)
            For Each propertyName As String In {"BackColor", "ForeColor", "InactiveColor", "AutoInactiveColor"}
                Dim propertyInfo As PropertyDescriptor = properties(propertyName)
                Assert.IsNotNull(propertyInfo)
                Dim defaultInfo As DefaultValueAttribute = DirectCast(propertyInfo.Attributes(GetType(DefaultValueAttribute)), DefaultValueAttribute)
                Assert.IsNotNull(defaultInfo)
                Assert.AreEqual(defaultInfo.Value, propertyInfo.GetValue(control))
                Assert.IsFalse(propertyInfo.ShouldSerializeValue(control))
            Next
        End Sub

        ''' <summary>Berechnet das Kontrastverhältnis zweier undurchsichtiger sRGB-Farben.</summary>
        Private Shared Function Contrast(first As Color, second As Color) As Double
            Dim firstLuminance As Double = Luminance(first)
            Dim secondLuminance As Double = Luminance(second)
            Return (Math.Max(firstLuminance, secondLuminance) + 0.05R) / (Math.Min(firstLuminance, secondLuminance) + 0.05R)
        End Function

        ''' <summary>Ermittelt die relative Luminanz einer sRGB-Farbe.</summary>
        Private Shared Function Luminance(color As Color) As Double
            Return (0.2126R * LinearChannel(color.R)) + (0.7152R * LinearChannel(color.G)) + (0.0722R * LinearChannel(color.B))
        End Function

        ''' <summary>Wandelt eine sRGB-Komponente in den linearen Farbraum um.</summary>
        Private Shared Function LinearChannel(channel As Byte) As Double
            Dim value As Double = channel / 255.0R
            Return If(value <= 0.04045R, value / 12.92R, Math.Pow((value + 0.055R) / 1.055R, 2.4R))
        End Function

        ''' <summary>Rendert eine Einzelanzeige für den Farbvergleich.</summary>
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