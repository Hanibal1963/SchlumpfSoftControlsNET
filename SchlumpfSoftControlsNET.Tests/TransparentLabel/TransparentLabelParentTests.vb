' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelParentTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.TransparentLabelControl

Namespace SchlumpfSoftControlsNET.Tests.TransparentLabelControl
    ''' <summary>Prüft die geerbte Behandlung von Elternwechseln transparenter Labels.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class TransparentLabelParentTests
        ''' <summary>Prüft Parent-Wechsel, Entfernen und erneutes Hinzufügen bei vorhandenen Handles.</summary>
        <TestMethod>
        Public Sub Reparent_TracksOnlyCurrentParentsInvalidation()
            Using oldParent As New Panel(), newParent As New Panel(), label As New TransparentLabel With {.Bounds = New Rectangle(10, 10, 100, 40)}
                oldParent.Controls.Add(label)
                Dim unused As IntPtr = oldParent.Handle
                unused = newParent.Handle
                unused = label.Handle
                Dim invalidations As Int32 = 0
                AddHandler label.Invalidated, Sub(sender, e) invalidations += 1

                oldParent.Invalidate(New Rectangle(10, 10, 20, 20), False)
                Assert.AreEqual(1, invalidations)
                newParent.Controls.Add(label)
                Assert.AreSame(newParent, label.Parent)
                invalidations = 0
                oldParent.Invalidate(New Rectangle(10, 10, 20, 20), False)
                Assert.AreEqual(0, invalidations)
                newParent.Invalidate(New Rectangle(10, 10, 20, 20), False)
                Assert.AreEqual(1, invalidations)

                newParent.Controls.Remove(label)
                Assert.IsNull(label.Parent)
                invalidations = 0
                newParent.Invalidate(New Rectangle(10, 10, 20, 20), False)
                Assert.AreEqual(0, invalidations)
                oldParent.Controls.Add(label)
                Assert.AreSame(oldParent, label.Parent)
                invalidations = 0
                oldParent.Invalidate(New Rectangle(10, 10, 20, 20), False)
                Assert.AreEqual(1, invalidations)
                Assert.AreEqual(Color.Transparent, label.BackColor)
            End Using
        End Sub

        ''' <summary>Prüft wiederholte Wechsel vor und nach der Handle-Erstellung ohne doppelte Benachrichtigungen.</summary>
        <TestMethod>
        Public Sub Reparent_RepeatedChangesDoNotDuplicateInvalidation()
            Using first As New Panel(), second As New Panel(), label As New TransparentLabel With {.Bounds = New Rectangle(10, 10, 100, 40)}
                first.Controls.Add(label)
                second.Controls.Add(label)
                Assert.IsFalse(label.IsHandleCreated)
                Dim unused As IntPtr = first.Handle
                unused = second.Handle
                unused = label.Handle
                Dim invalidations As Int32 = 0
                AddHandler label.Invalidated, Sub(sender, e) invalidations += 1
                For iteration As Int32 = 1 To 3
                    first.Controls.Add(label)
                    second.Controls.Add(label)
                Next
                invalidations = 0
                first.Invalidate(New Rectangle(10, 10, 20, 20), False)
                Assert.AreEqual(0, invalidations)
                second.Invalidate(New Rectangle(10, 10, 20, 20), False)
                Assert.AreEqual(1, invalidations)
            End Using
        End Sub

        ''' <summary>Prüft, dass ein ehemaliger Parent das umgehängte Label nicht mehr besitzt.</summary>
        <TestMethod>
        Public Sub Reparent_DisposingFormerParentKeepsLabelAlive()
            Using oldParent As New Panel(), newParent As New Panel(), label As New TransparentLabel()
                oldParent.Controls.Add(label)
                newParent.Controls.Add(label)
                oldParent.Dispose()
                Assert.IsFalse(label.IsDisposed)
                Assert.AreSame(newParent, label.Parent)
            End Using
        End Sub
    End Class
End Namespace