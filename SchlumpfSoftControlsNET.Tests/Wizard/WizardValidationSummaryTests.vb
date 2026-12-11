' --------------------------------------------------------------------------------------------------------
' Datei: WizardValidationSummaryTests.vb
' Author: Andreas Sauer
' Datum: 06.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Reflection
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.WizardControl

Namespace SchlumpfSoftControlsNET.Tests.WizardControl

    ''' <summary>Prüft das optionale Fehlermodell und die Lebensdauer seiner Markierungen.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class WizardValidationSummaryTests

        ''' <summary>Fehler, Markierungen und Momentaufnahmen bleiben pro Seite getrennt.</summary>
        <TestMethod>
        Public Sub Errors_AreIndependentAndMarkFields()
            Using first As New WizardPage(), second As New WizardPage(), firstField As New TextBox(), secondField As New TextBox()
                first.Controls.Add(firstField)
                second.Controls.Add(secondField)
                Using a As New WizardValidationSummary(first), b As New WizardValidationSummary(second)
                    a.SetError(firstField, "Erster Fehler")
                    Dim snapshot = a.GetErrors()
                    b.SetError(secondField, "Zweiter Fehler")
                    a.SetError(firstField, "Ersetzt")
                    Assert.AreEqual("Erster Fehler", snapshot(firstField))
                    Assert.AreEqual("Ersetzt", a.GetErrors()(firstField))
                    Assert.AreEqual("Zweiter Fehler", b.GetErrors()(secondField))
                    Assert.AreEqual("Ersetzt", Provider(a).GetError(firstField))
                    a.ClearError(firstField)
                    Assert.AreEqual(String.Empty, Provider(a).GetError(firstField))
                    Assert.IsEmpty(a.GetErrors())
                    Assert.HasCount(1, b.GetErrors())
                    b.ClearErrors()
                    Assert.AreEqual(String.Empty, Provider(b).GetError(secondField))
                End Using
            End Using
        End Sub

        ''' <summary>Abgetrennte Teilbäume verlieren ihre Fehler und die Seitenfreigabe beendet das Modell.</summary>
        <TestMethod>
        Public Sub RemovalAndDisposal_ReleaseErrors()
            Using page As New WizardPage(), panel As New Panel(), field As New TextBox()
                page.Controls.Add(panel)
                panel.Controls.Add(field)
                Dim summary As New WizardValidationSummary(page)
                summary.SetError(field, "Fehler")
                page.Controls.Remove(panel)
                Assert.IsEmpty(summary.GetErrors())
                Assert.AreEqual(String.Empty, Provider(summary).GetError(field))
                page.Dispose()
                Dim unused = Assert.ThrowsExactly(Of ObjectDisposedException)(Function() summary.GetErrors())
                summary.Dispose()
            End Using
        End Sub

        ''' <summary>Feldfreigabe entfernt den Fehler; explizite Modellfreigabe entfernt verbleibende Markierungen.</summary>
        <TestMethod>
        Public Sub Dispose_ReleasesFieldErrorsAndProvider()
            Using page As New WizardPage(), first As New TextBox(), second As New TextBox()
                page.Controls.Add(first)
                page.Controls.Add(second)
                Dim summary As New WizardValidationSummary(page)
                summary.SetError(first, "Erster Fehler")
                summary.SetError(second, "Zweiter Fehler")
                first.Dispose()
                Assert.HasCount(1, summary.GetErrors())
                Dim errorProvider = Provider(summary)
                summary.Dispose()
                Assert.AreEqual(String.Empty, errorProvider.GetError(second))
                Dim unused = Assert.ThrowsExactly(Of ObjectDisposedException)(Sub() summary.ClearErrors())
            End Using
        End Sub

        ''' <summary>Ungültige Eingaben werden zurückgewiesen, ohne Fehler zu hinterlassen.</summary>
        <TestMethod>
        Public Sub InvalidInputs_AreRejected()
            Dim noPage = Assert.ThrowsExactly(Of ArgumentNullException)(Function() New WizardValidationSummary(Nothing))
            Using page As New WizardPage(), field As New TextBox(), other As New TextBox(), summary As New WizardValidationSummary(page)
                page.Controls.Add(field)
                Dim nullField = Assert.ThrowsExactly(Of ArgumentNullException)(Sub() summary.SetError(Nothing, "Fehler"))
                Dim nullMessage = Assert.ThrowsExactly(Of ArgumentNullException)(Sub() summary.SetError(field, Nothing))
                Dim empty = Assert.ThrowsExactly(Of ArgumentException)(Sub() summary.SetError(field, " "))
                Dim outsider = Assert.ThrowsExactly(Of ArgumentException)(Sub() summary.SetError(other, "Fehler"))
                Dim pageField = Assert.ThrowsExactly(Of ArgumentException)(Sub() summary.SetError(page, "Fehler"))
                Dim clearNull = Assert.ThrowsExactly(Of ArgumentNullException)(Sub() summary.ClearError(Nothing))
                other.Dispose()
                Dim disposedField = Assert.ThrowsExactly(Of ObjectDisposedException)(Sub() summary.SetError(other, "Fehler"))
                Assert.IsEmpty(summary.GetErrors())
            End Using
        End Sub

        ''' <summary>Ermittelt den Provider, um die hinterlegte Fehlermeldung unabhängig vom Modell zu prüfen.</summary>
        ''' <param name="summary">Zu prüfendes Fehlermodell.</param>
        ''' <returns>Der interne Provider.</returns>
        Private Shared Function Provider(summary As WizardValidationSummary) As ErrorProvider
            Return DirectCast(GetType(WizardValidationSummary).GetField("_provider", BindingFlags.Instance Or BindingFlags.NonPublic).GetValue(summary), ErrorProvider)
        End Function

    End Class

End Namespace
