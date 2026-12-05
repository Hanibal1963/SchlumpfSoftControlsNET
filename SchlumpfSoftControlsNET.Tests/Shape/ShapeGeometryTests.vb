' --------------------------------------------------------------------------------------------------------
' Datei: ShapeGeometryTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.ShapeControl

Namespace SchlumpfSoftControlsNET.Tests.ShapeControl

    ''' <summary>Vergleicht die zwischengespeicherte Geometrie mit dem bisherigen Zeichenpfad.</summary>
    <STATestClass>
    Public Class ShapeGeometryTests
        ''' <summary>Prüft alle Formen und beide Diagonalrichtungen vor und nach Geometrieänderungen.</summary>
        <TestMethod>
        Public Sub CachedGeometry_MatchesOriginalAfterChanges()
            Using shape As New PaintableShape With {.Size = New Size(71, 53), .LineColor = Color.Black, .FillColor = Color.Red}
                For Each mode As ShapeModes In [Enum].GetValues(GetType(ShapeModes))
                    shape.ShapeModus = mode
                    For Each direction As DiagonalLineModes In [Enum].GetValues(GetType(DiagonalLineModes))
                        shape.DiagonalLineModus = direction
                        AssertMatches(shape)
                        AssertMatches(shape)
                        shape.LineWidth = 5.5F
                        shape.Size = New Size(47, 39)
                        AssertMatches(shape)
                        shape.LineWidth = 2.0F
                        shape.Size = New Size(71, 53)
                        AssertMatches(shape)
                    Next
                Next
            End Using
        End Sub

        ''' <summary>Vergleicht die gepufferte Darstellung pixelgenau mit den ursprünglichen Operationen.</summary>
        ''' <param name="shape">Die zu prüfende Form.</param>
        Private Shared Sub AssertMatches(shape As PaintableShape)
            Using actual As New Bitmap(shape.Width, shape.Height), expected As New Bitmap(shape.Width, shape.Height)
                Using graphics As Graphics = Graphics.FromImage(actual)
                    graphics.Clear(Color.White)
                    shape.PaintOn(graphics)
                End Using
                Using graphics As Graphics = Graphics.FromImage(expected), pen As New Pen(shape.LineColor, shape.LineWidth), brush As New SolidBrush(shape.FillColor)
                    graphics.Clear(Color.White)
                    Dim half As Single = shape.LineWidth / 2.0F
                    Dim width As Single = Math.Max(0.0F, shape.Width - shape.LineWidth)
                    Dim height As Single = Math.Max(0.0F, shape.Height - shape.LineWidth)
                    Dim fillWidth As Single = Math.Max(0.0F, shape.Width - (2.0F * shape.LineWidth))
                    Dim fillHeight As Single = Math.Max(0.0F, shape.Height - (2.0F * shape.LineWidth))
                    Select Case shape.ShapeModus
                        Case ShapeModes.HorizontalLine
                            graphics.DrawLine(pen, 0, CInt(shape.Height / 2), shape.Width, CInt(shape.Height / 2))
                        Case ShapeModes.VerticalLine
                            graphics.DrawLine(pen, CInt(shape.Width / 2), 0, CInt(shape.Width / 2), shape.Height)
                        Case ShapeModes.DiagonalLine
                            If shape.DiagonalLineModus = DiagonalLineModes.BottomLeftToTopRight Then
                                graphics.DrawLine(pen, 0, shape.Height, shape.Width, 0)
                            Else
                                graphics.DrawLine(pen, 0, 0, shape.Width, shape.Height)
                            End If
                        Case ShapeModes.Rectangle, ShapeModes.FilledRectangle
                            graphics.DrawRectangle(pen, half, half, width, height)
                            If shape.ShapeModus = ShapeModes.FilledRectangle Then graphics.FillRectangle(brush, shape.LineWidth, shape.LineWidth, fillWidth, fillHeight)
                        Case ShapeModes.Ellipse, ShapeModes.FilledEllipse
                            graphics.DrawEllipse(pen, half, half, width, height)
                            If shape.ShapeModus = ShapeModes.FilledEllipse Then graphics.FillEllipse(brush, shape.LineWidth, shape.LineWidth, fillWidth, fillHeight)
                    End Select
                End Using
                For y As Int32 = 0 To shape.Height - 1
                    For x As Int32 = 0 To shape.Width - 1
                        Assert.AreEqual(expected.GetPixel(x, y), actual.GetPixel(x, y), $"Abweichung bei ({x}, {y}), {shape.ShapeModus}.")
                    Next
                Next
            End Using
        End Sub

        ''' <summary>Stellt den geschützten Zeichenpfad für einen kontrollierten Grafikvergleich bereit.</summary>
        Private NotInheritable Class PaintableShape
            Inherits Shape

            ''' <summary>Zeichnet die Form auf die angegebene Grafikoberfläche.</summary>
            ''' <param name="graphics">Zielgrafik für den Vergleich.</param>
            Public Sub PaintOn(graphics As Graphics)
                Using args As New PaintEventArgs(graphics, Me.ClientRectangle)
                    Me.OnPaint(args)
                End Using
            End Sub
        End Class
    End Class
End Namespace