' --------------------------------------------------------------------------------------------------------
' Datei: ShapePixelTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.ShapeControl

Namespace SchlumpfSoftControlsNET.Tests.ShapeControl
    ''' <summary>Prüft Linienbreiten, Kantenglättung und Erhaltung des Grafikzustands.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class ShapePixelTests
        ''' <summary>Achsenparallele Linien für die Breitenprüfung.</summary>
        Private Shared ReadOnly _straightModes As ShapeModes() = {ShapeModes.HorizontalLine, ShapeModes.VerticalLine}

        ''' <summary>Geglättete Konturen für die Darstellungsprüfung.</summary>
        Private Shared ReadOnly _smoothModes As ShapeModes() = {ShapeModes.DiagonalLine, ShapeModes.Ellipse}

        ''' <summary>Neue komplexe Formen, die über einen GraphicsPath gezeichnet werden.</summary>
        Private Shared ReadOnly _complexModes As ShapeModes() = {ShapeModes.Polygon, ShapeModes.FilledPolygon, ShapeModes.RoundedRectangle, ShapeModes.FilledRoundedRectangle, ShapeModes.Arrow, ShapeModes.FilledArrow, ShapeModes.Star, ShapeModes.FilledStar}
        ''' <summary>Prüft die gezeichnete Breite horizontaler und vertikaler Linien in Bildpunkten.</summary>
        ''' <param name="lineWidth">Die konfigurierte Linienbreite.</param>
        ''' <param name="expectedWidth">Die erwartete Breite nach Rundung.</param>
        <TestMethod>
        <DataRow(1.0F, 1)>
        <DataRow(2.0F, 2)>
        <DataRow(3.0F, 3)>
        <DataRow(3.5F, 4)>
        Public Sub StraightLines_UseWholePixelWidths(lineWidth As Single, expectedWidth As Int32)
            Using shape As New PaintableShape With {.Size = New Size(80, 60), .LineColor = Color.Black, .LineWidth = lineWidth}
                For Each mode As ShapeModes In _straightModes
                    shape.ShapeModus = mode
                    Using image As Bitmap = shape.Render()
                        Dim count As Int32 = 0
                        Dim limit As Int32 = If(mode = ShapeModes.HorizontalLine, image.Height, image.Width)
                        For position As Int32 = 0 To limit - 1
                            Dim pixel As Color = If(mode = ShapeModes.HorizontalLine, image.GetPixel(40, position), image.GetPixel(position, 30))
                            If pixel.ToArgb() = Color.Black.ToArgb() Then count += 1
                        Next
                        Assert.AreEqual(expectedWidth, count)
                        Assert.AreEqual(lineWidth, shape.LineWidth)
                    End Using
                Next
            End Using
        End Sub

        ''' <summary>Prüft sichtbare lineare und radiale Farbverläufe in gefüllten Formen.</summary>
        <TestMethod>
        Public Sub GradientFills_RenderConfiguredColorTransitions()
            Using shape As New PaintableShape With {.Size = New Size(100, 80), .ShapeModus = ShapeModes.FilledRectangle, .LineColor = Color.Transparent, .FillColor = Color.Red, .GradientColor = Color.Blue}
                shape.FillMode = FillModes.LinearGradient
                Using image As Bitmap = shape.Render()
                    Dim leftPixel As Color = image.GetPixel(25, 40)
                    Dim rightPixel As Color = image.GetPixel(75, 40)
                    Assert.AreNotEqual(leftPixel.ToArgb(), rightPixel.ToArgb())
                End Using

                shape.FillMode = FillModes.RadialGradient
                shape.GradientCenter = New PointF(0.5F, 0.5F)
                shape.GradientRadius = 0.5F
                Using image As Bitmap = shape.Render()
                    Dim centerPixel As Color = image.GetPixel(50, 40)
                    Dim edgePixel As Color = image.GetPixel(10, 40)
                    Assert.AreNotEqual(centerPixel.ToArgb(), edgePixel.ToArgb())
                End Using
            End Using
        End Sub

        ''' <summary>Prüft die Darstellung gestrichelter Konturen bei Linien, Grundformen und komplexen Formen.</summary>
        <TestMethod>
        Public Sub DashPatterns_RenderAcrossSupportedContourShapes()
            Dim modes() As ShapeModes = {ShapeModes.HorizontalLine, ShapeModes.Rectangle, ShapeModes.FilledEllipse, ShapeModes.FilledStar}
            Using shape As New PaintableShape With {.Size = New Size(100, 80), .LineColor = Color.Black, .FillColor = Color.Gold, .DashPattern = New Single() {4.0F, 2.0F}}
                For Each mode As ShapeModes In modes
                    shape.ShapeModus = mode
                    Using image As Bitmap = shape.Render()
                        Assert.IsTrue(ContainsNonWhitePixel(image), $"Keine Darstellung für {mode}.")
                    End Using
                Next
            End Using
        End Sub

        ''' <summary>Prüft, dass alle neuen komplexen Formen sichtbar gezeichnet werden und den Grafikzustand erhalten.</summary>
        <TestMethod>
        Public Sub ComplexShapes_RenderAndRestoreGraphicsState()
            Using shape As New PaintableShape With {.Size = New Size(100, 80), .LineColor = Color.Black, .FillColor = Color.Gold}
                For Each mode As ShapeModes In _complexModes
                    shape.ShapeModus = mode
                    Using image As New Bitmap(shape.Width, shape.Height), graphics As Graphics = Graphics.FromImage(image)
                        graphics.Clear(Color.White)
                        graphics.SmoothingMode = SmoothingMode.HighSpeed
                        graphics.PixelOffsetMode = PixelOffsetMode.Half
                        Dim originalSmoothing As SmoothingMode = graphics.SmoothingMode
                        Dim originalOffset As PixelOffsetMode = graphics.PixelOffsetMode
                        shape.PaintOn(graphics)
                        Assert.AreEqual(originalSmoothing, graphics.SmoothingMode)
                        Assert.AreEqual(originalOffset, graphics.PixelOffsetMode)
                        Assert.IsTrue(ContainsNonWhitePixel(image), $"Keine Darstellung für {mode}.")
                    End Using
                Next
            End Using
        End Sub

        ''' <summary>Ermittelt, ob ein Bild mindestens einen von Weiß abweichenden Bildpunkt enthält.</summary>
        ''' <param name="image">Das zu prüfende Bild.</param>
        ''' <returns>True, wenn ein gezeichneter Bildpunkt gefunden wurde.</returns>
        Private Shared Function ContainsNonWhitePixel(image As Bitmap) As Boolean
            For y As Int32 = 0 To image.Height - 1
                For x As Int32 = 0 To image.Width - 1
                    If image.GetPixel(x, y).ToArgb() <> Color.White.ToArgb() Then Return True
                Next
            Next
            Return False
        End Function

        ''' <summary>Prüft geglättete diagonale Konturen und unveränderten Grafikzustand nach dem Zeichnen.</summary>
        <TestMethod>
        Public Sub CurvedAndDiagonalShapes_UseAntialiasingAndRestoreGraphicsState()
            Using shape As New PaintableShape With {.Size = New Size(80, 60), .LineColor = Color.Black, .LineWidth = 1}
                For Each mode As ShapeModes In _smoothModes
                    shape.ShapeModus = mode
                    Using image As New Bitmap(80, 60), graphics As Graphics = Graphics.FromImage(image)
                        graphics.Clear(Color.White)
                        graphics.SmoothingMode = SmoothingMode.HighSpeed
                        graphics.PixelOffsetMode = PixelOffsetMode.Half
                        Dim originalSmoothing As SmoothingMode = graphics.SmoothingMode
                        Dim originalOffset As PixelOffsetMode = graphics.PixelOffsetMode
                        shape.PaintOn(graphics)
                        Assert.AreEqual(originalSmoothing, graphics.SmoothingMode)
                        Assert.AreEqual(originalOffset, graphics.PixelOffsetMode)
                        Dim blended As Boolean = False
                        For y As Int32 = 0 To image.Height - 1
                            For x As Int32 = 0 To image.Width - 1
                                Dim pixel As Color = image.GetPixel(x, y)
                                If pixel.R > 0 AndAlso pixel.R < 255 Then blended = True
                            Next
                        Next
                        Assert.IsTrue(blended)
                    End Using
                Next
            End Using
        End Sub

        ''' <summary>Ermöglicht deterministische Zeichenprüfungen auf einer Bitmap.</summary>
        Private NotInheritable Class PaintableShape
            Inherits Shape

            ''' <summary>Zeichnet auf die angegebene Grafikoberfläche.</summary>
            ''' <param name="graphics">Ziel für den Zeichenaufruf.</param>
            Public Sub PaintOn(graphics As Graphics)
                Using args As New PaintEventArgs(graphics, Me.ClientRectangle)
                    Me.OnPaint(args)
                End Using
            End Sub

            ''' <summary>Erstellt eine weiße Bitmap mit der aktuellen Form.</summary>
            ''' <returns>Die vom Aufrufer freizugebende Bitmap.</returns>
            Public Function Render() As Bitmap
                Dim image As New Bitmap(Me.Width, Me.Height)
                Using graphics As Graphics = Graphics.FromImage(image)
                    graphics.Clear(Color.White)
                    Me.PaintOn(graphics)
                End Using
                Return image
            End Function
        End Class
    End Class
End Namespace