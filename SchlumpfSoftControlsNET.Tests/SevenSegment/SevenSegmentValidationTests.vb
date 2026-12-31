' --------------------------------------------------------------------------------------------------------
' Datei: SevenSegmentValidationTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.SevenSegmentControl

Namespace SchlumpfSoftControlsNET.Tests.SevenSegmentControl

    ''' <summary>Prüft die Eingabeauflösung und den Umgang mit nicht darstellbaren Musterbits.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class SevenSegmentValidationTests

        ''' <summary>Prüft die bisherigen Fallback- und Begrenzungsregeln einschließlich übergroßer Zahlen.</summary>
        <TestMethod>
        <DataRow(Nothing, 0)>
        <DataRow("", 0)>
        <DataRow("?", 0)>
        <DataRow("W", 0)>
        <DataRow(" 9 ", &H6F)>
        <DataRow("-1", &H77)>
        <DataRow("2147483647", &H6F)>
        <DataRow("-2147483648", &H77)>
        <DataRow("2147483648", 0)>
        <DataRow("-2147483649", &H8)>
		<DataRow("1.5", 0)>
		<DataRow("12abc", 0)>
		<DataRow("Ctext", &H53)>
		<DataRow("ctext", &H58)>
		<DataRow("-text", &H8)>
		Public Sub DigitValue_ResolvesInputAndPreservesOriginal(value As String, expected As Int32)
			Using digit As New SingleDigit()
				digit.DigitValue = value
				Assert.AreEqual(value, digit.DigitValue)
				Assert.AreEqual(expected, digit.CustomBitPattern)
			End Using
		End Sub

		''' <summary>Prüft Dezimalpunkte am Rand, wiederholte Punkte und abgeschnittene Eingaben.</summary>
		''' <param name="value">Darzustellende Zeichenfolge.</param>
		''' <param name="rightPattern">Erwartetes Muster der rechten Stelle.</param>
		''' <param name="rightPoint">Erwarteter Dezimalpunkt der rechten Stelle.</param>
		''' <param name="leftPattern">Erwartetes Muster der linken Stelle.</param>
		''' <param name="leftPoint">Erwarteter Dezimalpunkt der linken Stelle.</param>
		<TestMethod>
		<DataRow("1..", &H24, True, 0, False)>
		<DataRow(".12", &H5D, False, &H24, False)>
		<DataRow("..", 0, True, 0, False)>
		<DataRow("1.2.", &H5D, True, &H24, True)>
		Public Sub MultiDigit_Value_HandlesDecimalPointsAndTruncation(value As String, rightPattern As Int32, rightPoint As Boolean, leftPattern As Int32, leftPoint As Boolean)
			Using display As New MultiDigit With {.Size = New Size(200, 80), .DigitCount = 2, .Value = value}
				Dim right As SingleDigit = DirectCast(display.Controls(0), SingleDigit)
				Dim left As SingleDigit = DirectCast(display.Controls(1), SingleDigit)
				Assert.IsGreaterThan(left.Left, right.Left)
				Assert.AreEqual(rightPattern, right.CustomBitPattern)
				Assert.AreEqual(rightPoint, right.DecimalPointActive)
				Assert.AreEqual(leftPattern, left.CustomBitPattern)
				Assert.AreEqual(leftPoint, left.DecimalPointActive)
			End Using
		End Sub

		''' <summary>Prüft, dass dieselbe Stellenanzahl die Anzeigen ersetzt und den gespeicherten Wert erneut anwendet.</summary>
		<TestMethod>
		Public Sub MultiDigit_DigitCount_SameValueRecreatesDigitsAndReappliesValue()
			Using display As New MultiDigit With {.Value = "12.3"}
				Dim original As SingleDigit = DirectCast(display.Controls(0), SingleDigit)
				original.CustomBitPattern = 0
				display.DigitCount = display.DigitCount
				Dim replacement As SingleDigit = DirectCast(display.Controls(0), SingleDigit)
				Assert.AreNotSame(original, replacement)
				Assert.IsTrue(original.IsDisposed)
				Assert.AreEqual("12.3", display.Value)
				Assert.AreEqual(&H6D, replacement.CustomBitPattern)
			End Using
		End Sub

		''' <summary>Prüft Designer-Standardwert, Serialisierung und Zurücksetzen der Punktdarstellung.</summary>
		''' <param name="propertyName">Name der zu prüfenden Eigenschaft.</param>
		<TestMethod>
		<DataRow(NameOf(SingleDigit.DecimalPointActive))>
		<DataRow(NameOf(SingleDigit.ShowColon))>
		<DataRow(NameOf(SingleDigit.ColonActive))>
		Public Sub SingleDigit_PointProperties_UseRuntimeDesignerDefaults(propertyName As String)
			Using digit As New SingleDigit()
				AssertDesignerDefault(digit, propertyName, False, True)
			End Using
		End Sub

		''' <summary>Prüft Designer-Standardwerte, Serialisierung und Zurücksetzen der mehrstelligen Anzeige.</summary>
		<TestMethod>
		Public Sub MultiDigit_Properties_UseRuntimeDesignerDefaults()
			Using display As New MultiDigit()
				AssertDesignerDefault(display, NameOf(MultiDigit.DigitCount), 4, 1)
				AssertDesignerDefault(display, NameOf(MultiDigit.DigitPadding), New Padding(10, 4, 10, 4), Padding.Empty)
			End Using
		End Sub

		''' <summary>Vergleicht einen Designer-Standardwert mit dem Laufzeitwert und prüft Änderung und Zurücksetzen.</summary>
		''' <param name="control">Steuerelement, dessen Eigenschaft geprüft wird.</param>
		''' <param name="propertyName">Name der zu prüfenden Eigenschaft.</param>
		''' <param name="expectedDefault">Erwarteter Standardwert von Attribut und Steuerelement.</param>
		''' <param name="changedValue">Vom Standardwert abweichender Eigenschaftswert.</param>
		Private Shared Sub AssertDesignerDefault(control As Control, propertyName As String, expectedDefault As Object, changedValue As Object)
			Dim propertyInfo As PropertyDescriptor = TypeDescriptor.GetProperties(control)(propertyName)
			Assert.IsNotNull(propertyInfo, propertyName)
			Dim defaultInfo As DefaultValueAttribute = DirectCast(propertyInfo.Attributes(GetType(DefaultValueAttribute)), DefaultValueAttribute)
			Assert.IsNotNull(defaultInfo, propertyName)
			Assert.AreEqual(expectedDefault, defaultInfo.Value, propertyName)
			Assert.AreEqual(expectedDefault, propertyInfo.GetValue(control), propertyName)
			Assert.IsFalse(propertyInfo.ShouldSerializeValue(control), propertyName)
			Assert.IsFalse(propertyInfo.CanResetValue(control), propertyName)

			propertyInfo.SetValue(control, changedValue)
			Assert.AreEqual(changedValue, propertyInfo.GetValue(control), propertyName)
			Assert.IsTrue(propertyInfo.ShouldSerializeValue(control), propertyName)
			Assert.IsTrue(propertyInfo.CanResetValue(control), propertyName)

			propertyInfo.ResetValue(control)
			Assert.AreEqual(expectedDefault, propertyInfo.GetValue(control), propertyName)
			Assert.IsFalse(propertyInfo.ShouldSerializeValue(control), propertyName)
		End Sub

		''' <summary>Prüft unveränderte Rückgabewerte und identische Bilder für überschüssige Bits.</summary>
		<TestMethod>
        <DataRow(-1, &H7F)>
        <DataRow(128, 0)>
        <DataRow(255, &H7F)>
        <DataRow(Int32.MinValue, 0)>
        <DataRow(Int32.MaxValue, &H7F)>
        Public Sub CustomBitPattern_StoresAllBitsButDrawsOnlySeven(value As Int32, visible As Int32)
            Using digit As New SingleDigit With {.Size = New Size(100, 160), .Padding = New Padding(4)}
                digit.CustomBitPattern = value
                Assert.AreEqual(value, digit.CustomBitPattern)
                Using actual As Bitmap = Render(digit)
                    digit.CustomBitPattern = visible
                    Using expected As Bitmap = Render(digit)
                        For y As Int32 = 0 To actual.Height - 1
                            For x As Int32 = 0 To actual.Width - 1
                                Assert.AreEqual(expected.GetPixel(x, y), actual.GetPixel(x, y), $"Abweichendes Pixel ({x}, {y}).")
                            Next
                        Next
                    End Using
                End Using
            End Using
        End Sub

        ''' <summary>Rendert eine Einzelanzeige für den Vergleich der wirksamen Bits.</summary>
        Private Shared Function Render(digit As SingleDigit) As Bitmap
            Dim image As New Bitmap(digit.Width, digit.Height)
            digit.DrawToBitmap(image, New Rectangle(Point.Empty, image.Size))
            Return image
        End Function

    End Class

End Namespace