' --------------------------------------------------------------------------------------------------------
' Datei: SevenSegmentAlphanumericTests.vb
' Author: Andreas Sauer
' Datum: 24.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.SevenSegmentControl

Namespace SchlumpfSoftControlsNET.Tests.SevenSegmentControl

	''' <summary>Prüft die alphanumerischen Segmentmuster.</summary>
	<STATestClass>
	<OSCondition(OperatingSystems.Windows)>
	Public Class SevenSegmentAlphanumericTests

		''' <summary>Erwartete Muster für die Buchstaben A bis F.</summary>
		Private Shared ReadOnly _AlphanumericPatterns As Int32() = {&H3F, &H7A, &H53, &H7C, &H5B, &H1B}
		''' <summary>Eingaben zu den erwarteten Buchstabenmustern.</summary>
		Private Shared ReadOnly _AlphanumericValues As String() = {"A", "B", "C", "D", "E", "F"}

		''' <summary>Prüft die Segmentmuster für die Buchstaben A bis F.</summary>
		<TestMethod>
		Public Sub DigitValue_BuchstabenBisF_VerwendetKorrekteMuster()
			Using digit As New SingleDigit()
				For index As Int32 = 0 To _AlphanumericValues.Length - 1
					digit.DigitValue = _AlphanumericValues(index)

					Assert.AreEqual(_AlphanumericPatterns(index), digit.CustomBitPattern, _AlphanumericValues(index))
				Next
			End Using
		End Sub

		''' <summary>Prüft das Segmentmuster für das Minuszeichen.</summary>
		<TestMethod>
		Public Sub DigitValue_Minuszeichen_VerwendetDasMinusmuster()
			Using digit As New SingleDigit()
				digit.DigitValue = "-"

				Assert.AreEqual(&H8, digit.CustomBitPattern)
			End Using
		End Sub

	End Class

End Namespace
