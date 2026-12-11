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