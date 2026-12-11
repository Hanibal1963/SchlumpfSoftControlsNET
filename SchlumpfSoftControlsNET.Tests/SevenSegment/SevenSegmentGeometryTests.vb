' --------------------------------------------------------------------------------------------------------
' Datei: SevenSegmentGeometryTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Reflection
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.SevenSegmentControl

Namespace SchlumpfSoftControlsNET.Tests.SevenSegmentControl

    ''' <summary>Prüft die Wiederverwendung und Aktualisierung der Segmentgeometrie.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class SevenSegmentGeometryTests

        ''' <summary>Prüft Geometrie und Scherung bei wiederholtem Zeichnen und relevanten Änderungen.</summary>
        <TestMethod>
        Public Sub SingleDigit_GeometryIsReusedAndUpdatedWhenNeeded()
            Using digit As New SingleDigit With {.Size = New Size(100, 160), .Padding = New Padding(4), .DigitValue = "8"}
                Using baseline As Bitmap = Render(digit)
                    Dim originalTransform As Matrix = GetTransform(digit)
                    Dim points As Point()() = GetPoints(digit)
                    Dim originalPoint As Point = points(0)(0)
                    digit.ForeColor = Color.Red
                    digit.SegmentWidth = digit.SegmentWidth
                    Using unused As Bitmap = Render(digit)
                        Assert.AreSame(originalTransform, GetTransform(digit))
                        Assert.AreSame(points, GetPoints(digit))
                        Assert.AreEqual(originalPoint, points(0)(0))
                    End Using
                    digit.SegmentWidth = 6
                    Assert.AreNotEqual(originalPoint, points(0)(0))
                    digit.ItalicFactor = 0.25F
                    Using changed As Bitmap = Render(digit)
                        Assert.AreNotSame(originalTransform, GetTransform(digit))
                        Assert.IsTrue(BitmapsDiffer(baseline, changed))
                    End Using
                    digit.ForeColor = Color.Lime
                    digit.SegmentWidth = 10
                    digit.ItalicFactor = -0.1F
                    Using restored As Bitmap = Render(digit)
                        Assert.IsFalse(BitmapsDiffer(baseline, restored))
                    End Using
                End Using
            End Using
        End Sub

        ''' <summary>Prüft die direkte Graphics-Konfiguration des Performance-Modus.</summary>
        <TestMethod>
        Public Sub SingleDigit_PerformanceRenderingMatchesDirectGraphicsSettings()
            Using digit As New SingleDigit With {.Size = New Size(113, 159), .Padding = New Padding(4), .DigitValue = "5", .ShowColon = True, .ColonActive = True, .DecimalPointActive = True}
                Using actual As Bitmap = Render(digit), expected As Bitmap = RenderOriginal(digit)
                    Assert.IsFalse(BitmapsDiffer(expected, actual))
                End Using
            End Using
        End Sub

        ''' <summary>Vergleicht die Ausgabe mit der bisherigen direkten Transformation in mehreren Geometrien.</summary>
        <TestMethod>
        <DataRow(100, 160, 10, -0.1F, False)>
        <DataRow(120, 100, 6, 0.25F, True)>
        <DataRow(65, 110, 14, 0.0F, True)>
        Public Sub SingleDigit_RenderMatchesOriginalTransform(width As Int32, height As Int32, segmentWidth As Int32, italic As Single, showColon As Boolean)
            Using digit As New SingleDigit With {.Size = New Size(width, height), .Padding = New Padding(4), .DigitValue = "5", .SegmentWidth = segmentWidth, .ItalicFactor = italic, .ShowColon = showColon, .ColonActive = True, .DecimalPointActive = True, .QualityMode = SegmentQualityMode.HighQuality}
                Using actual As Bitmap = Render(digit), expected As Bitmap = RenderOriginal(digit)
                    Assert.IsFalse(BitmapsDiffer(expected, actual))
                End Using
            End Using
        End Sub

        ''' <summary>Bildet den ursprünglichen Zeichenpfad ohne zwischengespeicherte Scherung ab.</summary>
        Private Shared Function RenderOriginal(digit As SingleDigit) As Bitmap
            Dim image As New Bitmap(digit.Width, digit.Height)
            Using graphics As Graphics = Graphics.FromImage(image), light As New SolidBrush(digit.ForeColor), dark As New SolidBrush(digit.InactiveColor), transform As New Matrix()
                graphics.Clear(digit.BackColor)
                Dim sourceWidth As Int32 = If(digit.ShowColon, 60, 48)
                Dim source As New RectangleF(0, 0, sourceWidth, 80)
                Dim destination As New RectangleF(digit.Padding.Left, digit.Padding.Top, digit.Width - digit.Padding.Horizontal, digit.Height - digit.Padding.Vertical)
                Dim state As GraphicsContainer = graphics.BeginContainer(destination, source, GraphicsUnit.Pixel)
                transform.Shear(digit.ItalicFactor, 0.0F)
                graphics.Transform = transform
                graphics.SmoothingMode = If(digit.QualityMode = SegmentQualityMode.HighQuality, SmoothingMode.AntiAlias, SmoothingMode.HighSpeed)
                graphics.PixelOffsetMode = If(digit.QualityMode = SegmentQualityMode.HighQuality, PixelOffsetMode.Default, PixelOffsetMode.HighSpeed)
                Dim points As Point()() = GetPoints(digit)
                For index As Int32 = 0 To 6
                    graphics.FillPolygon(If((digit.CustomBitPattern And (1 << index)) <> 0, light, dark), points(index))
                Next
                If digit.ShowDecimalPoint Then graphics.FillEllipse(If(digit.DecimalPointActive, light, dark), 47, 81 - digit.SegmentWidth, digit.SegmentWidth, digit.SegmentWidth)
                If digit.ShowColon Then
                    graphics.FillEllipse(If(digit.ColonActive, light, dark), 56, 28 - digit.SegmentWidth, digit.SegmentWidth, digit.SegmentWidth)
                    graphics.FillEllipse(If(digit.ColonActive, light, dark), 56, 64 - digit.SegmentWidth, digit.SegmentWidth, digit.SegmentWidth)
                End If
                graphics.EndContainer(state)
            End Using
            Return image
        End Function

        ''' <summary>Prüft, dass Größenänderungen die Transformation wiederverwenden und das Bild aktualisieren.</summary>
        <TestMethod>
        Public Sub SingleDigit_ResizeRetainsTransformAndUpdatesOutput()
            Using digit As New SingleDigit With {.Size = New Size(100, 160), .Padding = New Padding(4), .DigitValue = "8"}
                Using first As Bitmap = Render(digit)
                    Dim transform As Matrix = GetTransform(digit)
                    digit.Size = New Size(120, 180)
                    Using resized As Bitmap = Render(digit)
                        Assert.AreSame(transform, GetTransform(digit))
                        Assert.AreEqual(New Size(120, 180), resized.Size)
                    End Using
                    digit.Size = first.Size
                    Using restored As Bitmap = Render(digit)
                        Assert.IsFalse(BitmapsDiffer(first, restored))
                    End Using
                End Using
            End Using
        End Sub

        ''' <summary>Zeichnet das Steuerelement in eine Bitmap.</summary>
        Private Shared Function Render(digit As SingleDigit) As Bitmap
            Dim image As New Bitmap(digit.Width, digit.Height)
            digit.DrawToBitmap(image, New Rectangle(Point.Empty, image.Size))
            Return image
        End Function

        ''' <summary>Liefert die intern gespeicherte Schertransformation.</summary>
        Private Shared Function GetTransform(digit As SingleDigit) As Matrix
            Dim field As FieldInfo = GetType(SingleDigit).GetField("_italicTransform", BindingFlags.Instance Or BindingFlags.NonPublic)
            Assert.IsNotNull(field)
            Return DirectCast(field.GetValue(digit), Matrix)
        End Function

        ''' <summary>Liefert die intern gespeicherten virtuellen Polygonpunkte.</summary>
        Private Shared Function GetPoints(digit As SingleDigit) As Point()()
            Dim field As FieldInfo = GetType(SingleDigit).GetField("_SegmentPoints", BindingFlags.Instance Or BindingFlags.NonPublic)
            Assert.IsNotNull(field)
            Return DirectCast(field.GetValue(digit), Point()())
        End Function

        ''' <summary>Vergleicht zwei gleich große Darstellungen pixelgenau.</summary>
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