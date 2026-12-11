' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelLayoutTests.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.TransparentLabelControl

Namespace SchlumpfSoftControlsNET.Tests.TransparentLabelControl
    ''' <summary>Prüft die geerbte automatische Größenanpassung.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class TransparentLabelLayoutTests
        ''' <summary>Prüft, dass auch eine geänderte Innenabstands-Eigenschaft die automatische Größe beeinflusst.</summary>
        <TestMethod>
        Public Sub AutoSize_PaddingChangeUpdatesSizeWithoutTextOrFontChange()
            Using parent As New Panel(), label As New TransparentLabel With {.AutoSize = True, .Text = "Label"}
                parent.Controls.Add(label)
                Dim unused As IntPtr = parent.Handle
                unused = label.Handle
                Dim originalSize As Size = label.Size
                Dim originalFont As Font = label.Font
                label.Padding = New Padding(10)
                Assert.AreEqual("Label", label.Text)
                Assert.AreSame(originalFont, label.Font)
                Assert.AreEqual(originalSize.Width + 20, label.Width)
                Assert.AreEqual(originalSize.Height + 20, label.Height)
            End Using
        End Sub

        ''' <summary>Prüft die vorhandene Layoutbündelung des Parent-Containers und die unveränderte Endgröße.</summary>
        <TestMethod>
        Public Sub ParentSuspendLayout_BatchesChangesWithoutChangingFinalSize()
            Dim immediate As (Count As Int32, Size As Size) = MeasureParentLayouts(False)
            Dim batched As (Count As Int32, Size As Size) = MeasureParentLayouts(True)
            Assert.IsGreaterThan(batched.Count, immediate.Count)
            Assert.AreEqual(immediate.Size, batched.Size)
        End Sub

        ''' <summary>Prüft, ob Eigenschaftsereignisse und AutoSize während ausgesetzten Layouts sofort wirken.</summary>
        ''' <param name="suspendLabel">Gibt an, ob zusätzlich zum Parent auch das Label-Layout ausgesetzt wird.</param>
        <TestMethod>
        <DataRow(False)>
        <DataRow(True)>
        Public Sub SuspendLayout_DoesNotDeferPropertyChanges(suspendLabel As Boolean)
            Using parent As New Panel(), label As New TransparentLabel With {.AutoSize = True, .Text = "Start"}
                parent.Controls.Add(label)
                Dim unused As IntPtr = parent.Handle
                unused = label.Handle
                Dim textChanges As Int32 = 0
                AddHandler label.TextChanged, Sub(sender, e) textChanges += 1
                parent.SuspendLayout()
                If suspendLabel Then label.SuspendLayout()
                Try
                    label.Text = "Zwischenwert"
                    Assert.AreEqual(1, textChanges)
                    Dim sizeBeforePadding As Size = label.Size
                    label.Padding = New Padding(10)
                    Assert.AreEqual(sizeBeforePadding.Width + 20, label.Width)
                    Assert.AreEqual(sizeBeforePadding.Height + 20, label.Height)
                    label.Text = "Endwert"
                    Assert.AreEqual(2, textChanges)
                    Assert.AreEqual("Endwert", label.Text)
                Finally
                    If suspendLabel Then label.ResumeLayout(True)
                    parent.ResumeLayout(True)
                End Try
            End Using
        End Sub

        ''' <summary>Misst die Layout-Ereignisse des Parents bei denselben Eigenschaftsänderungen.</summary>
        ''' <param name="batch">Gibt an, ob das Parent-Layout während der Änderungen ausgesetzt wird.</param>
        ''' <returns>Anzahl der Layout-Ereignisse und resultierende Labelgröße.</returns>
        Private Shared Function MeasureParentLayouts(batch As Boolean) As (Count As Int32, Size As Size)
            Using parent As New Panel(), label As New TransparentLabel With {.AutoSize = True, .Text = "Start"}
                parent.Controls.Add(label)
                Dim unused As IntPtr = parent.Handle
                unused = label.Handle
                Dim count As Int32 = 0
                AddHandler parent.Layout, Sub(sender, e) count += 1
                If batch Then parent.SuspendLayout()
                Try
                    label.Text = "Ein längerer Text"
                    label.Padding = New Padding(10)
                    label.Margin = New Padding(7)
                Finally
                    If batch Then parent.ResumeLayout(True)
                End Try
                Return (count, label.Size)
            End Using
        End Function
    End Class
End Namespace