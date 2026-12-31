' --------------------------------------------------------------------------------------------------------
' Datei: MultiDigitRepaintTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Collections.Generic
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.SevenSegmentControl

Namespace SchlumpfSoftControlsNET.Tests.SevenSegmentControl

    ''' <summary>Prüft die gezielte Invalidierung der Einzelanzeigen beim Wertwechsel.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class MultiDigitRepaintTests

        ''' <summary>Erwartete Invalidierungen, wenn keine Anzeige geändert wird.</summary>
        Private Shared ReadOnly _noInvalidations As Int32() = {0, 0, 0, 0}

        ''' <summary>Erwartete Invalidierungen bei Änderung der rechten Anzeige.</summary>
        Private Shared ReadOnly _rightInvalidation As Int32() = {1, 0, 0, 0}

        ''' <summary>Erwartete Invalidierungen beim Dezimalpunkt der dritten Anzeige von rechts.</summary>
        Private Shared ReadOnly _decimalInvalidation As Int32() = {0, 0, 1, 0}

        ''' <summary>Prüft gleiche Werte, geänderte Zeichen und geänderte Dezimalpunkte anhand der Invalidierungen.</summary>
        <TestMethod>
        Public Sub Value_OnlyInvalidatesAffectedDigits()
            Using display As New MultiDigit With {.Size = New Drawing.Size(400, 80), .Value = "1234"}
                Dim digits As List(Of SingleDigit) = GetDigits(display)
                Dim counts(digits.Count - 1) As Int32
                For i As Int32 = 0 To digits.Count - 1
                    Dim index As Int32 = i
                    Dim unused As IntPtr = digits(i).Handle
                    AddHandler digits(i).Invalidated, Sub(sender, e) counts(index) += 1
                Next

                display.Value = "1234"
                Assert.AreSequenceEqual(_noInvalidations, counts)
                display.Value = "1235"
                Assert.AreSequenceEqual(_rightInvalidation, counts)
                Array.Clear(counts, 0, counts.Length)
                display.Value = "12.35"
                Assert.AreSequenceEqual(_decimalInvalidation, counts)
                Assert.IsTrue(digits(2).DecimalPointActive)
                Array.Clear(counts, 0, counts.Length)
				' Das zusätzliche linke Zeichen liegt außerhalb der vier sichtbaren Stellen.
				display.Value = "912.35"
				Assert.AreSequenceEqual(_noInvalidations, counts)
				Assert.AreEqual("912.35", display.Value)
            End Using
        End Sub

        ''' <summary>Prüft das erneute Anwenden des Werts bei neu erzeugten Digits und das Wiederherstellen geänderter Muster.</summary>
        <TestMethod>
        Public Sub Value_ReappliesAfterDigitCountChangesAndRestoresAlteredPatterns()
            Using display As New MultiDigit With {.Size = New Drawing.Size(400, 80), .Value = "12.3"}
                display.DigitCount = 2
                Dim digits As List(Of SingleDigit) = GetDigits(display)
                Assert.AreEqual(&H6D, digits(0).CustomBitPattern)
                Assert.AreEqual(&H5D, digits(1).CustomBitPattern)
                Assert.IsTrue(digits(1).DecimalPointActive)
                digits(0).CustomBitPattern = 0
                display.Value = "12.3"
                Assert.AreEqual(0, digits(0).CustomBitPattern)
                display.Value = "92.3"
                Assert.AreEqual(&H6D, digits(0).CustomBitPattern)
                display.DigitCount = 4
                digits = GetDigits(display)
                Assert.AreEqual(&H6D, digits(0).CustomBitPattern)
                Assert.AreEqual(&H5D, digits(1).CustomBitPattern)
                Assert.AreEqual(&H6F, digits(2).CustomBitPattern)
                Assert.AreEqual(0, digits(3).CustomBitPattern)
                display.Value = Nothing
                For Each digit As SingleDigit In digits
                    Assert.AreEqual(0, digit.CustomBitPattern)
                    Assert.IsFalse(digit.DecimalPointActive)
                Next
            End Using
        End Sub

        ''' <summary>Liefert die Anzeigen in der Reihenfolge von rechts nach links.</summary>
        Private Shared Function GetDigits(display As MultiDigit) As List(Of SingleDigit)
            Dim digits As New List(Of SingleDigit)
            For Each child As Control In display.Controls
                Dim digit As SingleDigit = TryCast(child, SingleDigit)
                If digit IsNot Nothing Then digits.Add(digit)
            Next
            digits.Sort(Function(left, right) right.Left.CompareTo(left.Left))
            Return digits
        End Function

    End Class

End Namespace