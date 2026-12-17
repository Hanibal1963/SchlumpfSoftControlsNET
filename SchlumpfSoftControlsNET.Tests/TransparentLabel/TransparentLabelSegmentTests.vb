' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSegmentTests.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.TransparentLabelControl

Namespace SchlumpfSoftControlsNET.Tests.TransparentLabelControl

    ''' <summary>Prüft die Eigenschaften und Änderungsüberwachung von Textsegmenten.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class TransparentLabelSegmentTests

        ''' <summary>Prüft Standardwerte, Normalisierung und Benachrichtigung nur bei tatsächlichen Änderungen.</summary>
        <TestMethod>
        Public Sub SegmentChanges_NotifyOnlyWhenValuesChange()
            Dim changes As Int32 = 0
            Dim segments As New TransparentLabelSegmentCollection(Sub() changes += 1)
            Dim segment As New TransparentLabelSegment()
            Assert.AreEqual(String.Empty, segment.Text)
            Assert.IsFalse(segment.Style.HasValue)
            Assert.AreEqual(Color.Empty, segment.ForeColor)
            segments.Add(segment)
            segment.Text = Nothing
            segment.Text = "Text"
            segment.Text = "Text"
            segment.Style = FontStyle.Bold
            segment.ForeColor = Color.Red
            Assert.AreEqual(4, changes)
        End Sub

        ''' <summary>Prüft, dass Mehrfachverweise nur einmal überwacht und nach dem letzten Entfernen gelöst werden.</summary>
        <TestMethod>
        Public Sub DuplicateSegments_AreObservedUntilLastReferenceIsRemoved()
            Dim changes As Int32 = 0
            Dim segments As New TransparentLabelSegmentCollection(Sub() changes += 1)
            Dim segment As New TransparentLabelSegment()
            segments.Add(segment)
            segments.Add(segment)
            segment.Text = "Erster Wert"
            Assert.AreEqual(3, changes)
            segments.RemoveAt(0)
            segment.Text = "Zweiter Wert"
            Assert.AreEqual(5, changes)
            segments.Clear()
            segment.Text = "Nicht mehr beobachtet"
            Assert.AreEqual(6, changes)
        End Sub

    End Class

End Namespace