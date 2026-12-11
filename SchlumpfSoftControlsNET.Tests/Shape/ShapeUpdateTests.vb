' --------------------------------------------------------------------------------------------------------
' Datei: ShapeUpdateTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.ShapeControl

Namespace SchlumpfSoftControlsNET.Tests.ShapeControl

    ''' <summary>Prüft zusammengefasste Änderungen und die Invalidierung transparenter Formen.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class ShapeUpdateTests

        ''' <summary>Prüft alle Shape-Setter auf Wertegleichheit, Mindestbreite und stabilen Handle.</summary>
        <TestMethod>
        Public Sub Setters_InvalidateOnlyForChangesAndKeepHandle()
            Using shape As New Shape()
                Dim handle As IntPtr = shape.Handle
                Dim count As Int32 = 0
                AddHandler shape.Invalidated, Sub(sender, e) count += 1
                shape.ShapeModus = shape.ShapeModus
                shape.LineWidth = shape.LineWidth
                shape.LineColor = shape.LineColor
                shape.FillColor = shape.FillColor
                shape.DiagonalLineModus = shape.DiagonalLineModus
                Assert.AreEqual(0, count)
                shape.ShapeModus = ShapeModes.Rectangle
                shape.LineWidth = 0
                shape.LineWidth = -1
                shape.LineColor = Color.Red
                shape.FillColor = Color.Blue
                shape.DiagonalLineModus = DiagonalLineModes.BottomLeftToTopRight
                Assert.AreEqual(5, count)
                Assert.AreEqual(1.0F, shape.LineWidth)
                Assert.AreEqual(handle, shape.Handle)
            End Using
        End Sub

        ''' <summary>Prüft verschachtelte Aktualisierungen, unveränderte Blöcke und nicht passende EndUpdate-Aufrufe.</summary>
        <TestMethod>
        Public Sub Updates_CoalesceAndValidateNesting()
            Using shape As New Shape()
                Dim handle As IntPtr = shape.Handle
                Dim count As Int32 = 0
                AddHandler shape.Invalidated, Sub(sender, e) count += 1
                shape.BeginUpdate()
                shape.BeginUpdate()
                shape.LineColor = Color.Red
                shape.ShapeModus = ShapeModes.Ellipse
                shape.EndUpdate()
                Assert.AreEqual(0, count)
                shape.EndUpdate()
                Assert.AreEqual(1, count)
                Assert.AreEqual(handle, shape.Handle)
                shape.BeginUpdate()
                shape.LineColor = Color.Red
                shape.EndUpdate()
                Assert.AreEqual(1, count)
                Dim unused = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() shape.EndUpdate())
                shape.LineColor = Color.Blue
                Assert.AreEqual(2, count)
            End Using
        End Sub

        ''' <summary>Prüft die Invalidierung des Elternbereichs für transparente Formen.</summary>
        <TestMethod>
        Public Sub ChangedShape_InvalidatesParentBoundsAfterBatch()
            Using parent As New Panel(), shape As New Shape With {.Bounds = New Rectangle(10, 15, 80, 60)}
                parent.Controls.Add(shape)
                Dim parentHandle As IntPtr = parent.Handle
                Dim shapeHandle As IntPtr = shape.Handle
                Dim count As Int32 = 0
                Dim dirty As Rectangle = Rectangle.Empty
                AddHandler parent.Invalidated, Sub(sender, e)
                                                   count += 1
                                                   dirty = e.InvalidRect
                                               End Sub
                shape.BeginUpdate()
                shape.LineWidth = 8
                shape.ShapeModus = ShapeModes.DiagonalLine
                Assert.AreEqual(0, count)
                shape.EndUpdate()
                Assert.AreEqual(1, count)
                Assert.AreEqual(shape.Bounds, dirty)
                Assert.AreEqual(shapeHandle, shape.Handle)
            End Using
        End Sub

    End Class

End Namespace