' --------------------------------------------------------------------------------------------------------
' Datei: ImageComboBoxCollectionSynchronizationTests.vb
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.ImageComboBoxControl

Namespace SchlumpfSoftControlsNET.Tests.ImageComboBoxControl

    ''' <summary>Prüft die Synchronisierung der unterschiedlichen Sammlungszugriffe.</summary>
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public Class ImageComboBoxCollectionSynchronizationTests

        ''' <summary>Nichtgenerische Änderungen müssen die Basissammlung in gleicher Reihenfolge aktualisieren.</summary>
        <TestMethod>
        Public Sub NonGenericList_ChangesAreSynchronized()
            Using control As New ImageComboBox(),
                    first As New ImageComboBoxItem("A"),
                    second As New ImageComboBoxItem("B"),
                    replacement As New ImageComboBoxItem("C")
                Dim list As IList = DirectCast(control.Elements, IList)
                Dim baseItems As ComboBox.ObjectCollection = DirectCast(control, ComboBox).Items
                Dim unused = list.Add(first)
                list.Insert(0, second)
                list(1) = replacement
                Assert.HasCount(2, baseItems)
                Assert.AreSame(second, baseItems(0))
                Assert.AreSame(replacement, baseItems(1))
                list.RemoveAt(0)
                Assert.HasCount(1, baseItems)
                Assert.AreSame(replacement, baseItems(0))
                list.Clear()
                Assert.HasCount(0, baseItems)
            End Using
        End Sub

        ''' <summary>Sortierte Controls werden vor einer Änderung ausdrücklich abgewiesen.</summary>
        <TestMethod>
        Public Sub SortedBase_ChangeIsRejected()
            Using control As New ImageComboBox(), first As New ImageComboBoxItem("B")
                control.Sorted = True
                Dim unusedException = Assert.ThrowsExactly(Of InvalidOperationException)(
                    Sub()
                        Dim unusedIndex = control.Elements.Add(first)
                    End Sub)
                Assert.HasCount(0, control.Elements)
                Assert.HasCount(0, DirectCast(control, ComboBox).Items)
            End Using
        End Sub

        ''' <summary>Eine von außen veränderte Basissammlung wird vor der nächsten Änderung erkannt.</summary>
        <TestMethod>
        Public Sub ExternalBaseMutation_IsReported()
            Using control As New ImageComboBox(), first As New ImageComboBoxItem("A"), second As New ImageComboBoxItem("B")
                Dim unused = control.Elements.Add(first)
                DirectCast(control, ComboBox).Items.Clear()
                Dim unusedException = Assert.ThrowsExactly(Of InvalidOperationException)(
                    Sub()
                        Dim unusedIndex = control.Elements.Add(second)
                    End Sub)
                Assert.HasCount(1, control.Elements)
            End Using
        End Sub

        ''' <summary>Ein Handlerfehler beim Abschluss eines Stapels rollt bestätigte Einzeländerungen nicht zurück.</summary>
        <TestMethod>
        Public Sub Batch_EventHandlerThrows_ChangesRemain()
            Using control As New ImageComboBox(), item As New ImageComboBoxItem("A")
                control.Elements.BeginUpdate()
                Dim unused = control.Elements.Add(item)
                AddHandler control.Elements.UpdateItems, Sub(sender, e) Throw New InvalidOperationException("Test")
                Dim unusedException = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() control.Elements.EndUpdate())
                Assert.AreSame(item, control.Elements(0))
                Assert.AreSame(item, DirectCast(control, ComboBox).Items(0))
            End Using
        End Sub

        ''' <summary>Eine fehlerhafte Wiederherstellung wird zusammen mit dem ursprünglichen Fehler gemeldet.</summary>
        <TestMethod>
        Public Sub HandlerChangesDataSource_RollbackFailureIsReported()
            Using control As New ImageComboBox(), first As New ImageComboBoxItem("A"), second As New ImageComboBoxItem("B")
                Dim unused = control.Elements.Add(first)
                AddHandler control.Elements.UpdateItems, Sub(sender, e)
                                                             control.DataSource = New String() {"Extern"}
                                                             Throw New InvalidOperationException("Handlerfehler")
                                                         End Sub
                Dim failure As AggregateException = Assert.ThrowsExactly(Of AggregateException)(
                    Sub()
                        Dim unusedIndex = control.Elements.Add(second)
                    End Sub)
                Assert.HasCount(2, failure.InnerExceptions)
                Dim unusedException = Assert.ThrowsExactly(Of InvalidOperationException)(
                    Sub()
                        Dim unusedIndex = control.Elements.Add(second)
                    End Sub)
            End Using
        End Sub

        ''' <summary>Auch beim Leeren werden beide Listen nach einem Handlerfehler wiederhergestellt.</summary>
        <TestMethod>
        Public Sub Clear_EventHandlerThrows_RestoresBothCollections()
            Using control As New ImageComboBox(), item As New ImageComboBoxItem("A")
                Dim unused = control.Elements.Add(item)
                AddHandler control.Elements.UpdateItems, Sub(sender, e) Throw New InvalidOperationException("Test")
                Dim unusedException = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() control.Elements.Clear())
                Assert.AreSame(item, control.Elements(0))
                Assert.AreSame(item, DirectCast(control, ComboBox).Items(0))
            End Using
        End Sub

        ''' <summary>Verschachtelte Stapel melden mehrere Änderungen erst beim äußersten Abschluss.</summary>
        <TestMethod>
        Public Sub Batch_NestedUpdatesRaiseOneEvent()
            Using control As New ImageComboBox(), first As New ImageComboBoxItem("A"), second As New ImageComboBoxItem("B")
                Dim events As Int32 = 0
                AddHandler control.Elements.UpdateItems, Sub(sender, e) events += 1
                control.Elements.BeginUpdate()
                control.Elements.BeginUpdate()
                Dim unusedIndex = control.Elements.Add(first)
                Dim unused2 = control.Elements.Add(second)
                control.Elements.EndUpdate()
                Assert.AreEqual(0, events)
                control.Elements.EndUpdate()
                Assert.AreEqual(1, events)
                Assert.HasCount(2, DirectCast(control, ComboBox).Items)
                Dim unusedException = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() control.Elements.EndUpdate())
            End Using
        End Sub

        ''' <summary>Wiedereintritt wird abgewiesen, bevor eine weitere Änderung ausgeführt wird.</summary>
        <TestMethod>
        Public Sub Insert_ReentrantMutationIsRejectedAndRolledBack()
            Using control As New ImageComboBox(), first As New ImageComboBoxItem("A"), second As New ImageComboBoxItem("B")
                AddHandler control.Elements.UpdateItems, Sub(sender, e)
                                                             Dim unused = control.Elements.Add(second)
                                                         End Sub
                Dim unusedException = Assert.ThrowsExactly(Of InvalidOperationException)(
                    Sub()
                        Dim unused = control.Elements.Add(first)
                    End Sub)
                Assert.HasCount(0, control.Elements)
                Assert.HasCount(0, DirectCast(control, ComboBox).Items)
            End Using
        End Sub

        ''' <summary>Fremde Typen werden vor Änderungen über die nichtgenerische Schnittstelle abgewiesen.</summary>
        <TestMethod>
        Public Sub NonGenericList_InvalidTypeIsRejected()
            Using control As New ImageComboBox()
                Dim list As IList = DirectCast(control.Elements, IList)
                Dim unusedException = Assert.ThrowsExactly(Of ArgumentException)(
                    Sub()
                        Dim unusedIndex = list.Add("ungueltig")
                    End Sub)
                Assert.HasCount(0, control.Elements)
                Assert.HasCount(0, DirectCast(control, ComboBox).Items)
            End Using
        End Sub

        ''' <summary>Ein fehlgeschlagener Ereignishandler darf die Sammlungen nicht auseinanderlaufen lassen.</summary>
        <TestMethod>
        Public Sub Insert_EventHandlerThrows_RestoresBothCollections()
            Using control As New ImageComboBox(), item As New ImageComboBoxItem("A")
                Dim list As IList = DirectCast(control.Elements, IList)
                AddHandler control.Elements.UpdateItems, Sub(sender, e) Throw New InvalidOperationException("Test")
                Dim unusedException = Assert.ThrowsExactly(Of InvalidOperationException)(
                    Sub()
                        Dim unusedIndex = list.Add(item)
                    End Sub)
                Assert.HasCount(0, control.Elements)
                Assert.HasCount(0, DirectCast(control, ComboBox).Items)
            End Using
        End Sub
    End Class
End Namespace
