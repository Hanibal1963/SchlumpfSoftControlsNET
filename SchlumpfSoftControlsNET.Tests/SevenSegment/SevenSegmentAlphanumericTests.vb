' --------------------------------------------------------------------------------------------------------
' Datei: SevenSegmentControlAlphanumericTests.vb
' Author: Andreas Sauer
' Datum: 24.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.SevenSegmentControl

Namespace SchlumpfSoftControlsNET.Tests.SevenSegmentControl

	<TestClass>
	<OSCondition(OperatingSystems.Windows)>
	Public Class SevenSegmentAlphanumericTests

		Private Shared ReadOnly _AlphanumericPatterns As Int32() = {&H3F, &H7A, &H53, &H7C, &H5B, &H1B}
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

		''' <summary>Prüft das Fallback-Muster für ein nicht unterstütztes Zeichen.</summary>
		<TestMethod>
		Public Sub DigitValue_NichtUnterstuetztesZeichen_DeaktiviertAlleSegmente()
			Using digit As New SingleDigit()
				digit.DigitValue = "?"

				Assert.AreEqual(0, digit.CustomBitPattern)
			End Using
		End Sub

		''' <summary>Prüft das Fallback-Muster für eine leere Eingabe.</summary>
		<TestMethod>
		Public Sub DigitValue_LeereEingabe_DeaktiviertAlleSegmente()
			Using digit As New SingleDigit()
				digit.DigitValue = String.Empty

				Assert.AreEqual(0, digit.CustomBitPattern)
			End Using
		End Sub

	End Class

End Namespace
