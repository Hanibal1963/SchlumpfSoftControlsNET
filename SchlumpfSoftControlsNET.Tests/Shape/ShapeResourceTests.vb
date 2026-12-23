' --------------------------------------------------------------------------------------------------------
' Datei: ShapeResourceTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Reflection
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.ShapeControl

Namespace SchlumpfSoftControlsNET.Tests.ShapeControl
    ''' <summary>Prüft Lebensdauer und Wiederverwendung der GDI-Zeichenmittel.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class ShapeResourceTests
        ''' <summary>Prüft getrennten Austausch bei Änderungen und Freigabe beim Dispose.</summary>
        <TestMethod>
        Public Sub DrawingResources_AreReusedReplacedAndDisposed()
            Using shape As New PaintableShape With {.Size = New Size(100, 80), .ShapeModus = ShapeModes.FilledRectangle}
                shape.PaintOnce()
                Dim pen As Pen = GetResource(Of Pen)(shape, "_cachedPen")
                Dim brush As Brush = GetResource(Of Brush)(shape, "_cachedBrush")
                shape.PaintOnce()
                Assert.AreSame(pen, GetResource(Of Pen)(shape, "_cachedPen"))
                Assert.AreSame(brush, GetResource(Of SolidBrush)(shape, "_cachedBrush"))
                shape.LineColor = Color.Red
                shape.PaintOnce()
                Dim changedPen As Pen = GetResource(Of Pen)(shape, "_cachedPen")
                Assert.AreNotSame(pen, changedPen)
                Assert.AreEqual(Color.Red, changedPen.Color)
                Assert.AreSame(brush, GetResource(Of SolidBrush)(shape, "_cachedBrush"))
                Dim unused = Assert.ThrowsExactly(Of ArgumentException)(Sub() DrawWithPen(pen))
                shape.LineWidth = 5.0F
                shape.PaintOnce()
                Dim widerPen As Pen = GetResource(Of Pen)(shape, "_cachedPen")
                Assert.AreNotSame(changedPen, widerPen)
                Assert.AreEqual(5.0F, widerPen.Width)
                unused = Assert.ThrowsExactly(Of ArgumentException)(Sub() DrawWithPen(changedPen))
                shape.FillColor = Color.Blue
                shape.PaintOnce()
                Dim changedBrush As Brush = GetResource(Of Brush)(shape, "_cachedBrush")
                Assert.AreNotSame(brush, changedBrush)
                Dim unusedBrush = Assert.IsInstanceOfType(Of SolidBrush)(changedBrush)
                Assert.AreEqual(Color.Blue, DirectCast(changedBrush, SolidBrush).Color)
                Assert.AreSame(widerPen, GetResource(Of Pen)(shape, "_cachedPen"))
                unused = Assert.ThrowsExactly(Of ArgumentException)(Sub() DrawWithBrush(brush))

                shape.FillMode = FillModes.LinearGradient
                shape.GradientColor = Color.White
                shape.PaintOnce()
                Dim gradientBrush As Brush = GetResource(Of Brush)(shape, "_cachedBrush")
                Dim unusedGradientBrush = Assert.IsInstanceOfType(Of LinearGradientBrush)(gradientBrush)
                Assert.AreNotSame(changedBrush, gradientBrush)
                unused = Assert.ThrowsExactly(Of ArgumentException)(Sub() DrawWithBrush(changedBrush))

                shape.FillMode = FillModes.RadialGradient
                shape.PaintOnce()
                Dim radialBrush As Brush = GetResource(Of Brush)(shape, "_cachedBrush")
                Dim unusedRadialBrush = Assert.IsInstanceOfType(Of PathGradientBrush)(radialBrush)
                Assert.AreNotSame(gradientBrush, radialBrush)
                unused = Assert.ThrowsExactly(Of ArgumentException)(Sub() DrawWithBrush(gradientBrush))

				shape.Size = New Size(120, 90)
                shape.PaintOnce()
                Dim resizedBrush As Brush = GetResource(Of Brush)(shape, "_cachedBrush")
                Assert.AreNotSame(radialBrush, resizedBrush)
                unused = Assert.ThrowsExactly(Of ArgumentException)(Sub() DrawWithBrush(radialBrush))
                shape.Dispose()
                unused = Assert.ThrowsExactly(Of ArgumentException)(Sub() DrawWithPen(widerPen))
                unused = Assert.ThrowsExactly(Of ArgumentException)(Sub() DrawWithBrush(resizedBrush))
            End Using
        End Sub

        ''' <summary>Liest den gecachten Zeichenstift oder Pinsel aus dem Control.</summary>
        ''' <typeparam name="T">Der erwartete Typ des Zeichenmittels.</typeparam>
        ''' <param name="shape">Das zu prüfende Control.</param>
        ''' <param name="name">Der Name des Cache-Feldes.</param>
        ''' <returns>Das gespeicherte Zeichenmittel.</returns>
        Private Shared Function GetResource(Of T As Class)(shape As Shape, name As String) As T
            Dim field As FieldInfo = GetType(Shape).GetField(name, BindingFlags.Instance Or BindingFlags.NonPublic)
            Assert.IsNotNull(field)
            Dim result As T = DirectCast(field.GetValue(shape), T)
            Assert.IsNotNull(result)
            Return result
        End Function

        ''' <summary>Zeichnet mit einem Stift, um dessen native Freigabe zu prüfen.</summary>
        ''' <param name="pen">Der zu prüfende Zeichenstift.</param>
        Private Shared Sub DrawWithPen(pen As Pen)
            Using bitmap As New Bitmap(2, 2), graphics As Graphics = Graphics.FromImage(bitmap)
                graphics.DrawLine(pen, 0, 0, 1, 1)
            End Using
        End Sub

        ''' <summary>Zeichnet mit einem Pinsel, um dessen native Freigabe zu prüfen.</summary>
        ''' <param name="brush">Der zu prüfende Pinsel.</param>
        Private Shared Sub DrawWithBrush(brush As Brush)
            Using bitmap As New Bitmap(2, 2), graphics As Graphics = Graphics.FromImage(bitmap)
                graphics.FillRectangle(brush, 0, 0, 1, 1)
            End Using
        End Sub

        ''' <summary>Ermöglicht kontrollierte Paint-Aufrufe ohne sichtbares Fenster.</summary>
        Private NotInheritable Class PaintableShape
            Inherits Shape

            ''' <summary>Zeichnet die Form auf eine temporäre Bitmap.</summary>
            Public Sub PaintOnce()
                Using bitmap As New Bitmap(Me.Width, Me.Height), graphics As Graphics = Graphics.FromImage(bitmap), args As New PaintEventArgs(graphics, Me.ClientRectangle)
                    Me.OnPaint(args)
                End Using
            End Sub
        End Class
    End Class
End Namespace