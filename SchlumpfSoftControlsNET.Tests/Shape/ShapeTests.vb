' --------------------------------------------------------------------------------------------------------
' Datei: ShapeTests.vb
' Author: Andreas Sauer
' Datum: 15.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.ShapeControl

Namespace SchlumpfSoftControlsNET.Tests.ShapeControl
    <TestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class ShapeTests

        Private Shared ReadOnly ShortPattern As Single() = {1.0F}
        Private Shared ReadOnly ZeroPattern As Single() = {1.0F, 0.0F}
        Private Shared ReadOnly NegativePattern As Single() = {-1.0F, 1.0F}
        Private Shared ReadOnly NanPattern As Single() = {Single.NaN, 1.0F}

        <TestMethod>
        Public Sub LineWidth_IsClampedToMinimumOne()
            Using control As New Shape()
                control.LineWidth = 0.25F

                Assert.AreEqual(1.0F, control.LineWidth)
            End Using
        End Sub

        ''' <summary>Prüft die Standardwerte und die gültigen Füllstrategien.</summary>
        <TestMethod>
        Public Sub FillProperties_UseDefaultsAndSupportAllModes()
            Using control As New Shape()
                Assert.AreEqual(FillModes.Solid, control.FillMode)
                Assert.AreEqual(Color.Transparent, control.FillColor)
                Assert.AreEqual(Color.Transparent, control.GradientColor)
                Assert.AreEqual(0.0F, control.GradientAngle)
                Assert.AreEqual(New PointF(0.5F, 0.5F), control.GradientCenter)
                Assert.AreEqual(0.5F, control.GradientRadius)

                control.FillMode = FillModes.LinearGradient
                Assert.AreEqual(FillModes.LinearGradient, control.FillMode)
                control.FillMode = FillModes.RadialGradient
                Assert.AreEqual(FillModes.RadialGradient, control.FillMode)
            End Using
        End Sub

        ''' <summary>Prüft die Normalisierung des Winkels sowie die Begrenzung von Mittelpunkt und Radius.</summary>
        <TestMethod>
        Public Sub FillProperties_NormalizeAndClampValues()
            Using control As New Shape()
                control.GradientAngle = -90.0F
                Assert.AreEqual(270.0F, control.GradientAngle)
                control.GradientAngle = 450.0F
                Assert.AreEqual(90.0F, control.GradientAngle)
                control.GradientCenter = New PointF(-1.0F, 2.0F)
                Assert.AreEqual(New PointF(0.0F, 1.0F), control.GradientCenter)
                control.GradientRadius = 2.0F
                Assert.AreEqual(1.0F, control.GradientRadius)
            End Using
        End Sub

        ''' <summary>Prüft die Ablehnung ungültiger Füllmodi und nicht endlicher Verlaufswerte.</summary>
        <TestMethod>
        Public Sub FillProperties_RejectInvalidValues()
            Using control As New Shape()
                Dim unusedMode = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(
                    Sub() control.FillMode = DirectCast(99, FillModes))
                Dim unusedAngle = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(
                    Sub() control.GradientAngle = Single.NaN)
                Dim unusedCenter = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(
                    Sub() control.GradientCenter = New PointF(Single.PositiveInfinity, 0.5F))
                Dim unusedRadius = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(
                    Sub() control.GradientRadius = 0.0F)
            End Using
        End Sub

        ''' <summary>Prüft Standardwerte, defensive Kopien und die Priorität eines benutzerdefinierten Linienmusters.</summary>
        <TestMethod>
		Public Sub DashProperties_UseDefaultsAndDefensiveCopies()
			Using control As New Shape()
				Assert.AreEqual(DashStyle.Solid, control.DashStyle)
				Assert.IsNull(control.DashPattern)
				Assert.AreEqual(0.0F, control.DashOffset)

				Dim pattern() As Single = {4.0F, 2.0F}
				control.DashStyle = DashStyle.Dot
				control.DashPattern = pattern
				pattern(0) = 99.0F
				Dim returnedPattern() As Single = control.DashPattern
				returnedPattern(1) = 99.0F

				Assert.AreEqual(4.0F, control.DashPattern(0))
				Assert.AreEqual(2.0F, control.DashPattern(1))
				Assert.AreEqual(DashStyle.Dot, control.DashStyle)

				control.DashPattern = Nothing
				Assert.IsNull(control.DashPattern)
			End Using
		End Sub

		''' <summary>Prüft die Ablehnung ungültiger Linienarten, Musterwerte und Musterlängen.</summary>
		<TestMethod>
		Public Sub DashProperties_RejectInvalidValues()
			Using control As New Shape()
				Dim unusedStyle = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(
					Sub()
						control.DashStyle = DirectCast(99, DashStyle)
					End Sub)
				Dim unusedShort = Assert.ThrowsExactly(Of ArgumentException)(
					Sub()
						control.DashPattern = ShortPattern
					End Sub)
				Dim unusedZero = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(
					Sub()
						control.DashPattern = ZeroPattern
					End Sub)
				Dim unusedNegative = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(
					Sub()
						control.DashPattern = NegativePattern
					End Sub)
				Dim unusedNan = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(
					Sub()
						control.DashPattern = NanPattern
					End Sub)
				Dim unusedInfinity = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(
					Sub()
						control.DashOffset = Single.PositiveInfinity
					End Sub)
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
