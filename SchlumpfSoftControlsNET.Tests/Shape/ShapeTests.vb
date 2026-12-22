' --------------------------------------------------------------------------------------------------------
' Datei: ShapeTests.vb
' Author: Andreas Sauer
' Datum: 15.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.ShapeControl

Namespace SchlumpfSoftControlsNET.Tests.ShapeControl
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public Class ShapeTests

        <TestMethod>
        Public Sub LineWidth_IsClampedToMinimumOne()
            Using control As New Shape()
                control.LineWidth = 0.25F

                Assert.AreEqual(1.0F, control.LineWidth)
            End Using
        End Sub

        <TestMethod>
        Public Sub AdditionalShapeProperties_ClampAndStoreValues()
            Using control As New Shape()
                control.ShapeModus = ShapeModes.FilledStar
                control.PolygonPointCount = 2
                control.CornerRadius = -1.0F
                control.ArrowDirection = ArrowDirections.Up
                control.ArrowHeadRatio = 2.0F
                control.StarPointCount = 40
                control.StarInnerRadiusRatio = 0.0F

                Assert.AreEqual(ShapeModes.FilledStar, control.ShapeModus)
                Assert.AreEqual(3, control.PolygonPointCount)
                Assert.AreEqual(0.0F, control.CornerRadius)
                Assert.AreEqual(ArrowDirections.Up, control.ArrowDirection)
                Assert.AreEqual(0.9F, control.ArrowHeadRatio)
                Assert.AreEqual(32, control.StarPointCount)
                Assert.AreEqual(0.1F, control.StarInnerRadiusRatio)
            End Using
        End Sub

        <TestMethod>
        Public Sub AppearanceProperties_CanBeSetAndReadBack()
            Using control As New Shape()
                control.ShapeModus = ShapeModes.FilledEllipse
                control.DiagonalLineModus = DiagonalLineModes.BottomLeftToTopRight
                control.LineColor = Color.Crimson
                control.FillColor = Color.Gold
                control.LineWidth = 3.5F

                Assert.AreEqual(ShapeModes.FilledEllipse, control.ShapeModus)
                Assert.AreEqual(DiagonalLineModes.BottomLeftToTopRight, control.DiagonalLineModus)
                Assert.AreEqual(Color.Crimson, control.LineColor)
                Assert.AreEqual(Color.Gold, control.FillColor)
                Assert.AreEqual(3.5F, control.LineWidth)
            End Using
        End Sub

        <TestMethod>
        Public Sub CreateParams_ContainsTransparentExtendedStyle()
            Using control As New TestShape()
                Dim cp As CreateParams = control.ExposedCreateParams

                Assert.AreNotEqual(0, cp.ExStyle And &H20)
            End Using
        End Sub

        Private NotInheritable Class TestShape
            Inherits Shape

            Public ReadOnly Property ExposedCreateParams As CreateParams
                Get
                    Return MyBase.CreateParams
                End Get
            End Property
        End Class
    End Class
End Namespace
