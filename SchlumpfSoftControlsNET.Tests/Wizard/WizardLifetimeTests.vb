' --------------------------------------------------------------------------------------------------------
' Datei: WizardLifetimeTests.vb
' Author: Andreas Sauer
' Datum: 06.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.WizardControl

Namespace SchlumpfSoftControlsNET.Tests.WizardControl

    ''' <summary>Prüft die Freigabe der Seiten und die Besitzverhältnisse externer Ressourcen.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class WizardLifetimeTests

        ''' <summary>Auch eine vom Parent gelöste Seite und die ausgeblendete Hilfe werden freigegeben.</summary>
        <TestMethod>
        Public Sub Dispose_ReleasesPagesAndHiddenHelpWithoutDisposingUserImage()
            Using image As New Bitmap(10, 10), wizard As New Wizard()
                Dim page As New PageStandard()
                Dim unused As Int32 = wizard.Pages.Add(page)
                page.Parent = Nothing
                wizard.ImageHeader = image
                wizard.VisibleHelp = False
                Dim help = wizard.ButtonHelp
                wizard.Dispose()
                Assert.IsTrue(page.IsDisposed)
                Assert.IsTrue(help.IsDisposed)
                Assert.IsEmpty(wizard.Pages)
                Assert.IsNull(wizard.SelectedPage)
                Assert.AreEqual(10, image.Width)
            End Using
        End Sub

    End Class

End Namespace