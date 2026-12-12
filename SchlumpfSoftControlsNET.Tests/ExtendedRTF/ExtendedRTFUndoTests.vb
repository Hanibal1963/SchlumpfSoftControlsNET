' --------------------------------------------------------------------------------------------------------
' Datei: ExtendedRTFUndoTests.vb
' Author: Andreas Sauer
' Datum: 13.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices
Imports System.Threading
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.ExtendedRTFControl

Namespace SchlumpfSoftControlsNET.Tests.ExtendedRTFControl

    ''' <summary>Prüft die manuelle Gruppierung des nativen Rich-Edit-Undo-Verlaufs.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class ExtendedRTFUndoTests

        ''' <summary>Setzt die maximale Zahl nativer Undo-Einträge auf null, um deaktiviertes Undo zu prüfen.</summary>
        Private Const EM_SETUNDOLIMIT As Int32 = &H452

        ''' <summary>Sendet eine native Rich-Edit-Nachricht für die Undo-Grenzwertprüfung.</summary>
        ''' <param name="handle">Handle des Testcontrols.</param>
        ''' <param name="message">Kennung der Nachricht.</param>
        ''' <param name="wParam">Der gewünschte Grenzwert.</param>
        ''' <param name="lParam">Nicht verwendeter Parameter.</param>
        ''' <returns>Der vom Control gesetzte Grenzwert.</returns>
        <DllImport("user32.dll", EntryPoint:="SendMessageW")>
        Private Shared Function SendMessage(handle As IntPtr, message As Int32, wParam As IntPtr, lParam As IntPtr) As IntPtr
        End Function

        ''' <summary>Ein Undo und Redo stellen Zeichen-, Absatz- und Einfügeänderungen gemeinsam wieder her.</summary>
        <TestMethod>
        Public Sub UndoTransaction_GroupsFormattingInsertionAndRedo()
            Using control As New ExtendedRTF()
                control.Text = "Alpha Beta"
                control.Select(0, 5)
                Dim initialRtf = control.Rtf
                control.ClearUndo()

                Using control.BeginUndoTransaction()
                    control.SelectionBold = True
                    control.SetSelectionAlignment(HorizontalAlignment.Center)
                    control.Select(control.TextLength, 0)
                    control.SelectedText = " Ende"
                End Using

                Dim modifiedRtf = control.Rtf
                Assert.AreEqual("Alpha Beta Ende", control.Text)
                Assert.IsTrue(control.CanUndo)
                control.Undo()
                Assert.AreEqual("Alpha Beta", control.Text)
                Assert.AreEqual(initialRtf, control.Rtf)
                Assert.IsTrue(control.CanRedo)
                control.Redo()
                Assert.AreEqual("Alpha Beta Ende", control.Text)
                Assert.AreEqual(modifiedRtf, control.Rtf)
            End Using
        End Sub

        ''' <summary>Verschachtelte Bereiche bilden eine native Undo-Gruppe ohne Verlust älterer Einträge.</summary>
        <TestMethod>
        Public Sub UndoTransaction_NestedScopesPreserveExistingHistory()
            Using control As New ExtendedRTF()
                control.Text = "Alt"
                control.ClearUndo()
                control.Select(control.TextLength, 0)
                control.SelectedText = " vorher"
                Assert.IsTrue(control.CanUndo)
                Dim priorRtf = control.Rtf

                Using control.BeginUndoTransaction()
                    control.SelectedText = " A"
                    Using control.BeginUndoTransaction()
                        control.SelectedText = " B"
                    End Using
                    control.SelectedText = " C"
                End Using

                Assert.AreEqual("Alt vorher A B C", control.Text)
                control.Undo()
                Assert.AreEqual("Alt vorher", control.Text)
                Assert.AreEqual(priorRtf, control.Rtf)
                Assert.IsTrue(control.CanUndo)
                control.Undo()
                Assert.AreEqual("Alt", control.Text)
                control.Redo()
                control.Redo()
                Assert.AreEqual("Alt vorher A B C", control.Text)
            End Using
        End Sub

        ''' <summary>Leere Bereiche verändern weder das Dokument noch bereits verfügbare Undo- und Redo-Einträge.</summary>
        <TestMethod>
        Public Sub UndoTransaction_EmptyScopesPreserveUndoAndRedo()
            Using control As New ExtendedRTF()
                control.Text = "Alt"
                control.ClearUndo()
                control.Select(control.TextLength, 0)
                control.SelectedText = " neu"
                Dim updatedRtf = control.Rtf
                Using control.BeginUndoTransaction()
                    Using control.BeginUndoTransaction()
                    End Using
                End Using
                Assert.AreEqual(updatedRtf, control.Rtf)
                Assert.IsTrue(control.CanUndo)
                control.Undo()
                Assert.AreEqual("Alt", control.Text)
                Assert.IsTrue(control.CanRedo)
                Using control.BeginUndoTransaction()
                End Using
                Assert.IsTrue(control.CanRedo)
                control.Redo()
                Assert.AreEqual("Alt neu", control.Text)
            End Using
        End Sub

        ''' <summary>Eine Ausnahme beendet den Scope, macht Änderungen aber nicht automatisch rückgängig.</summary>
        <TestMethod>
        Public Sub UndoTransaction_ExceptionClosesScopeWithoutRollback()
            Using control As New ExtendedRTF()
                control.Text = "Alt"
                control.ClearUndo()
                Dim failure = Assert.ThrowsExactly(Of InvalidOperationException)(
                    Sub()
                        Using control.BeginUndoTransaction()
                            control.Select(control.TextLength, 0)
                            control.SelectedText = " A"
                            control.SelectedText = " B"
                            Throw New InvalidOperationException("Testfehler")
                        End Using
                    End Sub)
                Assert.AreEqual("Testfehler", failure.Message)
                Assert.AreEqual("Alt A B", control.Text)
                control.Undo()
                Assert.AreEqual("Alt", control.Text)
                control.Redo()
                Assert.AreEqual("Alt A B", control.Text)
                Using control.BeginUndoTransaction()
                End Using
            End Using
        End Sub

        ''' <summary>Außerhalb expliziter Scopes bleiben Control-eigene Formatierungen getrennte Undo-Schritte.</summary>
        <TestMethod>
        Public Sub UndoTransaction_NoAutomaticGroupingOutsideScope()
            Using control As New ExtendedRTF()
                control.Text = "Text"
                control.SelectAll()
                control.ClearUndo()
                control.SelectionBold = True
                control.SetSelectionAlignment(HorizontalAlignment.Center)
                control.Undo()
                control.SelectAll()
                Assert.IsTrue(control.SelectionBold.GetValueOrDefault())
                Assert.AreEqual(HorizontalAlignment.Left, control.SelectionAlignment)
                control.Undo()
                control.SelectAll()
                Assert.IsFalse(control.SelectionBold.GetValueOrDefault())
            End Using
        End Sub

        ''' <summary>Eine falsche Schließreihenfolge bleibt korrigierbar; mehrfaches Dispose ist wirkungslos.</summary>
        <TestMethod>
        Public Sub UndoTransaction_RejectsOutOfOrderDisposeAndAllowsRetry()
            Using control As New ExtendedRTF()
                control.Text = "Alt"
                control.ClearUndo()
                Dim outer = control.BeginUndoTransaction()
                Dim inner = control.BeginUndoTransaction()
                Dim failure = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() outer.Dispose())
                Assert.IsNotNull(failure)
                control.Select(control.TextLength, 0)
                control.SelectedText = " neu"
                inner.Dispose()
                inner.Dispose()
                outer.Dispose()
                outer.Dispose()
                control.Undo()
                Assert.AreEqual("Alt", control.Text)
            End Using
        End Sub

        ''' <summary>Ein Fremdthread darf weder ein neues Handle anlegen noch einen aktiven Scope freigeben.</summary>
        <TestMethod>
        Public Sub UndoTransaction_RejectsOtherThreadBeforeHandleAndDuringScope()
            Using control As New ExtendedRTF()
                Dim beginFailure = RunOnOtherThread(Sub()
                                                        Dim unused = control.BeginUndoTransaction()
                                                    End Sub)
				Dim unused1 = Assert.IsInstanceOfType(Of InvalidOperationException)(beginFailure)
				Assert.IsFalse(control.IsHandleCreated)
				Dim scope = control.BeginUndoTransaction()
                Dim disposeFailure = RunOnOtherThread(Sub() scope.Dispose())
				Dim unused2 = Assert.IsInstanceOfType(Of InvalidOperationException)(disposeFailure)
				scope.Dispose()
				Using control.BeginUndoTransaction()
                End Using
            End Using
        End Sub

        ''' <summary>Ein auf einem MTA-Thread erzeugtes Control darf keine TOM-Transaktion öffnen.</summary>
        <TestMethod>
        Public Sub UndoTransaction_RejectsMtaThread()
            Dim failure = RunOnOtherThread(
                Sub()
                    Using control As New ExtendedRTF()
                        Dim unused = control.BeginUndoTransaction()
                    End Using
                End Sub)
			Dim unused1 = Assert.IsInstanceOfType(Of InvalidOperationException)(failure)
		End Sub

		''' <summary>Nach der Freigabe des Controls bleiben alte Scopes harmlos und neue werden abgelehnt.</summary>
		<TestMethod>
        Public Sub UndoTransaction_ControlDisposeClosesOpenScopes()
            Dim control As New ExtendedRTF()
            Dim outer = control.BeginUndoTransaction()
            Dim inner = control.BeginUndoTransaction()
            control.Dispose()
            inner.Dispose()
            outer.Dispose()
            Dim failure = Assert.ThrowsExactly(Of ObjectDisposedException)(
                Sub()
                    Dim unused = control.BeginUndoTransaction()
                End Sub)
            Assert.IsNotNull(failure)
        End Sub

        ''' <summary>Ein Handle-Wechsel invalidiert alte Scopes und erlaubt eine neue Transaktion.</summary>
        <TestMethod>
        Public Sub UndoTransaction_HandleRecreationInvalidatesOldScopes()
            Using control As New RecreatedHandleExtendedRtf()
                control.Text = "Alt"
                Dim outer = control.BeginUndoTransaction()
                Dim inner = control.BeginUndoTransaction()
                control.Select(control.TextLength, 0)
                control.SelectedText = " neu"
                control.RecreateNativeHandle()
                outer.Dispose()
                inner.Dispose()
                Assert.AreEqual("Alt neu", control.Text)
                control.ClearUndo()
                Using control.BeginUndoTransaction()
                    control.Select(control.TextLength, 0)
                    control.SelectedText = " A"
                    control.SelectedText = " B"
                End Using
                control.Undo()
                Assert.AreEqual("Alt neu", control.Text)
            End Using
        End Sub

        ''' <summary>Ein deaktivierter nativer Undo-Verlauf darf nicht als erfolgreiche Transaktion gemeldet werden.</summary>
        <TestMethod>
        Public Sub UndoTransaction_DisabledUndoFailsExplicitly()
            Using control As New ExtendedRTF()
                Dim result = SendMessage(control.Handle, EM_SETUNDOLIMIT, IntPtr.Zero, IntPtr.Zero)
                Assert.AreEqual(IntPtr.Zero, result)
                Dim failure = Assert.ThrowsExactly(Of InvalidOperationException)(
                    Sub()
                        Dim unused = control.BeginUndoTransaction()
                    End Sub)
                Assert.IsNotNull(failure)
            End Using
        End Sub

        ''' <summary>Führt eine Aktion auf einem separaten MTA-Thread aus und liefert deren Ausnahme.</summary>
        ''' <param name="action">Die auf dem separaten Thread auszuführende Aktion.</param>
        ''' <returns>Die ausgelöste Ausnahme oder <see langword="Nothing"/> bei Erfolg.</returns>
        Private Shared Function RunOnOtherThread(action As Action) As Exception
            Dim failure As Exception = Nothing
            Dim worker As New Thread(Sub()
                                         Try
                                             action()
                                         Catch ex As Exception
                                             failure = ex
                                         End Try
                                     End Sub)
            worker.SetApartmentState(ApartmentState.MTA)
            worker.Start()
            worker.Join()
            Return failure
        End Function

        ''' <summary>Macht die geschützte Handle-Neuerstellung für Lebensdauertests verfügbar.</summary>
        Private NotInheritable Class RecreatedHandleExtendedRtf
            Inherits ExtendedRTF

            ''' <summary>Ersetzt das native Handle unter Verwendung des WinForms-Lebenszyklus.</summary>
            Public Sub RecreateNativeHandle()
                Me.RecreateHandle()
            End Sub
        End Class
    End Class
End Namespace