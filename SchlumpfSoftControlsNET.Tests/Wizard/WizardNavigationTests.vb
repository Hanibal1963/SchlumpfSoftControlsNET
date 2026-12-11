' --------------------------------------------------------------------------------------------------------
' Datei: WizardNavigationTests.vb
' Author: Andreas Sauer
' Datum: 06.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.WizardControl

Namespace SchlumpfSoftControlsNET.Tests.WizardControl

    ''' <summary>Prüft Auswahl und Ereignisfluss bei der Navigation im Assistenten.</summary>
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public Class WizardNavigationTests

        ''' <summary>Prüft die Navigationsgrenze nach dem Entfernen einer anderen Seite.</summary>
        <TestMethod>
        Public Sub RemoveLastPage_UpdatesNextButton()
            Using wizard As New Wizard()
                Dim first As New PageStandard()
                Dim second As New PageStandard()
                Dim unused = wizard.Pages.Add(first)
                unused = wizard.Pages.Add(second)
                wizard.SelectedPage = first
                Assert.IsTrue(wizard.NextEnabled)
                wizard.Pages.Remove(second)
                Assert.AreSame(first, wizard.SelectedPage)
                Assert.IsFalse(wizard.NextEnabled)
            End Using
        End Sub

        ''' <summary>Prüft die Navigationsgrenzen und die Schaltflächenzustände.</summary>
        <TestMethod>
        Public Sub Navigation_TracksPageBoundaries()
            Using wizard As New Wizard()
                wizard.Back()
                wizard.Next()
                Assert.IsNull(wizard.SelectedPage)
                Dim first As New PageWelcome()
                Dim middle As New PageStandard()
                Dim last As New PageFinish()
                Dim unused = wizard.Pages.Add(first)
                unused = wizard.Pages.Add(middle)
                unused = wizard.Pages.Add(last)
                wizard.SelectedPage = first
                Assert.IsFalse(wizard.BackEnabled)
                Assert.IsTrue(wizard.NextEnabled)
                wizard.Next()
                Assert.AreSame(middle, wizard.SelectedPage)
                Assert.IsTrue(wizard.BackEnabled)
                Assert.IsTrue(wizard.NextEnabled)
                wizard.Next()
                Assert.AreSame(last, wizard.SelectedPage)
                Assert.IsFalse(wizard.NextEnabled)
                Assert.AreEqual(DialogResult.OK, wizard.ButtonCancel.DialogResult)
                wizard.Back()
                Assert.AreSame(middle, wizard.SelectedPage)
            End Using
        End Sub

        ''' <summary>Prüft, dass der Schutz nach einer Ausnahme wieder freigegeben wird.</summary>
        <TestMethod>
        Public Sub BeforeEvent_ExceptionDoesNotBlockLaterNavigation()
            Using wizard As New Wizard()
                Dim first As New PageStandard()
                Dim second As New PageStandard()
                Dim unused = wizard.Pages.Add(first)
                unused = wizard.Pages.Add(second)
                wizard.SelectedPage = first
                Dim throwError As Boolean = True
                AddHandler wizard.BeforeSwitchPages, Sub(sender, e)
                                                         If throwError Then Throw New InvalidOperationException()
                                                     End Sub
                Dim exception = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() wizard.Next())
                Assert.IsNotNull(exception)
                throwError = False
                wizard.Next()
                Assert.AreSame(second, wizard.SelectedPage)
            End Using
        End Sub

        ''' <summary>Prüft, dass Sammlungsänderungen im Nachereignis erhalten bleiben.</summary>
        <TestMethod>
        Public Sub AfterEvent_RemovingActivePagePreservesCollectionSelection()
            Using wizard As New Wizard()
                Dim first As New PageStandard()
                Dim second As New PageStandard()
                Dim unused = wizard.Pages.Add(first)
                unused = wizard.Pages.Add(second)
                wizard.SelectedPage = first
                AddHandler wizard.AfterSwitchPages, Sub(sender, e) wizard.Pages.Remove(second)
                wizard.Next()
                Assert.AreSame(first, wizard.SelectedPage)
                Assert.IsFalse(wizard.NextEnabled)
            End Using
        End Sub

        ''' <summary>Prüft Abbruch und Wiederverwendung nach einem abgebrochenen Wechsel.</summary>
        <TestMethod>
        Public Sub Cancel_LeavesSelectionAndSuppressesAfterEvent()
            Using wizard As New Wizard()
                Dim first As New PageStandard()
                Dim second As New PageStandard()
                Dim unused = wizard.Pages.Add(first)
                unused = wizard.Pages.Add(second)
                wizard.SelectedPage = first
                Dim afterCount As Int32 = 0
                Dim cancel As Boolean = True
                AddHandler wizard.BeforeSwitchPages, Sub(sender, e) e.Cancel = cancel
                AddHandler wizard.AfterSwitchPages, Sub(sender, e) afterCount += 1
                wizard.Next()
                Assert.AreSame(first, wizard.SelectedPage)
                Assert.AreEqual(0, afterCount)
                cancel = False
                wizard.Next()
                Assert.AreSame(second, wizard.SelectedPage)
                Assert.AreEqual(1, afterCount)
            End Using
        End Sub

        ''' <summary>Prüft, dass rekursive Navigation in beiden Wechselereignissen ignoriert wird.</summary>
        <TestMethod>
        Public Sub Navigation_IgnoresRecursiveCallsInEvents()
            Using wizard As New Wizard()
                Dim first As New PageStandard()
                Dim second As New PageStandard()
                Dim third As New PageStandard()
                Dim unused = wizard.Pages.Add(first)
                unused = wizard.Pages.Add(second)
                unused = wizard.Pages.Add(third)
                wizard.SelectedPage = first
                Dim beforeCount As Int32 = 0
                Dim afterCount As Int32 = 0
                AddHandler wizard.BeforeSwitchPages, Sub(sender, e)
                                                         beforeCount += 1
                                                         wizard.Next()
                                                     End Sub
                AddHandler wizard.AfterSwitchPages, Sub(sender, e)
                                                        afterCount += 1
                                                        wizard.Back()
                                                    End Sub
                wizard.Next()
                Assert.AreSame(second, wizard.SelectedPage)
                Assert.AreEqual(1, beforeCount)
                Assert.AreEqual(1, afterCount)
            End Using
        End Sub

        ''' <summary>Prüft den veränderbaren Zielindex sowie ungültige Ziele.</summary>
        <TestMethod>
        Public Sub BeforeEvent_CanRedirectOrRejectInvalidTarget()
            Using wizard As New Wizard()
                Dim first As New PageStandard()
                Dim second As New PageStandard()
                Dim third As New PageStandard()
                Dim unused = wizard.Pages.Add(first)
                unused = wizard.Pages.Add(second)
                unused = wizard.Pages.Add(third)
                wizard.SelectedPage = first
                Dim target As Int32 = -1
                Dim afterCount As Int32 = 0
                AddHandler wizard.BeforeSwitchPages, Sub(sender, e) e.NewIndex = target
                AddHandler wizard.AfterSwitchPages, Sub(sender, e) afterCount += 1
                wizard.Next()
                Assert.AreSame(first, wizard.SelectedPage)
                Assert.AreEqual(0, afterCount)
                target = 2
                wizard.Next()
                Assert.AreSame(third, wizard.SelectedPage)
                Assert.AreEqual(1, afterCount)
            End Using
        End Sub

        ''' <summary>Prüft, dass Sammlungsänderungen keinen Wechsel auf einen veralteten Index auslösen.</summary>
        <TestMethod>
        Public Sub BeforeEvent_CollectionMutationAbortsPendingTransition()
            Using wizard As New Wizard()
                Dim first As New PageStandard()
                Dim second As New PageStandard()
                Dim third As New PageStandard()
                Dim unused = wizard.Pages.Add(first)
                unused = wizard.Pages.Add(second)
                unused = wizard.Pages.Add(third)
                wizard.SelectedPage = first
                Dim afterCount As Int32 = 0
                AddHandler wizard.BeforeSwitchPages, Sub(sender, e) wizard.Pages.Remove(second)
                AddHandler wizard.AfterSwitchPages, Sub(sender, e) afterCount += 1
                wizard.Next()
                Assert.AreSame(first, wizard.SelectedPage)
                Assert.AreEqual(0, afterCount)
            End Using
        End Sub

        ''' <summary>Prüft, dass direkte Auswahl im Ereignis als Sonderweg erhalten bleibt.</summary>
        <TestMethod>
        Public Sub BeforeEvent_DirectSelectionIsPreserved()
            Using wizard As New Wizard()
                Dim first As New PageStandard()
                Dim second As New PageStandard()
                Dim third As New PageStandard()
                Dim unused = wizard.Pages.Add(first)
                unused = wizard.Pages.Add(second)
                unused = wizard.Pages.Add(third)
                wizard.SelectedPage = first
                Dim afterCount As Int32 = 0
                AddHandler wizard.BeforeSwitchPages, Sub(sender, e) wizard.SelectedPage = third
                AddHandler wizard.AfterSwitchPages, Sub(sender, e) afterCount += 1
                wizard.Next()
                Assert.AreSame(third, wizard.SelectedPage)
                Assert.AreEqual(0, afterCount)
            End Using
        End Sub

    End Class

End Namespace
