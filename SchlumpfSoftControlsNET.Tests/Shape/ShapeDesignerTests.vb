' --------------------------------------------------------------------------------------------------------
' Datei: ShapeDesignerTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.ShapeControl
Imports SchlumpfSoft.ControlsNET.ShapeControl.Shape

Namespace SchlumpfSoftControlsNET.Tests.ShapeControl

	''' <summary>Prüft die Standardwerte, Serialisierung und Rücksetzung der Shape-Eigenschaften.</summary>
	<STATestClass>
	<OSCondition(OperatingSystems.Windows)>
	Public Class ShapeDesignerTests

		Private Shared ReadOnly dashPatternValue As Single() = New Single() {3.0F, 1.0F}

		''' <summary>Prüft Designer-Metadaten vor und nach Änderungen sowie nach der Rücksetzung.</summary>
		<TestMethod>
		Public Sub Properties_SerializeOnlyChangesAndResetToDefaults()
			Using shape As New Shape()
				AssertDesignerProperty(shape, "ShapeModus", ShapeModes.HorizontalLine, ShapeModes.Ellipse, True)
				AssertDesignerProperty(shape, "LineWidth", 2.0F, 3.5F, True)
				AssertDesignerProperty(shape, "DiagonalLineModus", DiagonalLineModes.TopLeftToBottomRight, DiagonalLineModes.BottomLeftToTopRight, True)
				AssertDesignerProperty(shape, "LineColor", Color.Black, Color.Red, False)
				AssertDesignerProperty(shape, "FillColor", Color.Transparent, Color.Blue, False)
				AssertDesignerProperty(shape, "FillMode", FillModes.Solid, FillModes.LinearGradient, True)
				AssertDesignerProperty(shape, "GradientColor", Color.Transparent, Color.Green, False)
				AssertDesignerProperty(shape, "GradientAngle", 0.0F, 45.0F, True)
				AssertDesignerProperty(shape, "GradientCenter", New PointF(0.5F, 0.5F), New PointF(0.25F, 0.75F), False)
				AssertDesignerProperty(shape, "GradientRadius", 0.5F, 0.75F, True)
				AssertDesignerProperty(shape, "PolygonPointCount", 6, 8, True)
				AssertDesignerProperty(shape, "CornerRadius", 8.0F, 4.0F, True)
				AssertDesignerProperty(shape, "ArrowDirection", ArrowDirections.Right, ArrowDirections.Up, True)
				AssertDesignerProperty(shape, "ArrowHeadRatio", 0.35F, 0.5F, True)
				AssertDesignerProperty(shape, "StarPointCount", 5, 7, True)
				AssertDesignerProperty(shape, "StarInnerRadiusRatio", 0.5F, 0.25F, True)
				AssertDesignerProperty(shape, "DashStyle", Drawing2D.DashStyle.Solid, Drawing2D.DashStyle.Dash, True)
				AssertDesignerProperty(shape, "DashOffset", 0.0F, 2.0F, True)

				Dim patternProperty As PropertyDescriptor = TypeDescriptor.GetProperties(shape)("DashPattern")
				Assert.IsNotNull(patternProperty)
				Assert.IsFalse(patternProperty.ShouldSerializeValue(shape))
				Assert.IsFalse(patternProperty.CanResetValue(shape))
				patternProperty.SetValue(shape, dashPatternValue)
				Assert.IsTrue(patternProperty.ShouldSerializeValue(shape))
				Assert.IsTrue(patternProperty.CanResetValue(shape))
				patternProperty.ResetValue(shape)
				Assert.IsNull(patternProperty.GetValue(shape))
				Assert.IsFalse(patternProperty.ShouldSerializeValue(shape))
				Assert.IsFalse(patternProperty.CanResetValue(shape))
			End Using
		End Sub

		''' <summary>Prüft Serialisierung und Reset eines vom Designer aufgelösten PropertyDescriptor.</summary>
		''' <param name="shape">Das zu prüfende Control.</param>
		''' <param name="name">Der Name der Eigenschaft.</param>
		''' <param name="defaultValue">Der erwartete Standardwert.</param>
		''' <param name="changedValue">Ein vom Standard abweichender Wert.</param>
		''' <param name="hasDefaultAttribute">Gibt an, ob ein DefaultValue-Attribut erwartet wird.</param>
		Private Shared Sub AssertDesignerProperty(shape As Shape, name As String, defaultValue As Object, changedValue As Object, hasDefaultAttribute As Boolean)
			Dim propertyInfo As PropertyDescriptor = TypeDescriptor.GetProperties(shape)(name)
			Assert.IsNotNull(propertyInfo)
			Dim defaultInfo As DefaultValueAttribute = DirectCast(propertyInfo.Attributes(GetType(DefaultValueAttribute)), DefaultValueAttribute)
			If hasDefaultAttribute Then
				Assert.IsNotNull(defaultInfo)
				Assert.AreEqual(defaultValue, defaultInfo.Value)
			Else
				Assert.IsNull(defaultInfo)
			End If
			Assert.AreEqual(defaultValue, propertyInfo.GetValue(shape))
			Assert.IsFalse(propertyInfo.ShouldSerializeValue(shape))
			Assert.IsFalse(propertyInfo.CanResetValue(shape))
			propertyInfo.SetValue(shape, changedValue)
			Assert.AreEqual(changedValue, propertyInfo.GetValue(shape))
			Assert.IsTrue(propertyInfo.ShouldSerializeValue(shape))
			Assert.IsTrue(propertyInfo.CanResetValue(shape))
			propertyInfo.ResetValue(shape)
			Assert.AreEqual(defaultValue, propertyInfo.GetValue(shape))
			Assert.IsFalse(propertyInfo.ShouldSerializeValue(shape))
			Assert.IsFalse(propertyInfo.CanResetValue(shape))
		End Sub
	End Class
End Namespace