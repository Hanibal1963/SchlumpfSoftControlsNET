Imports System.Linq
Imports System.Windows.Forms
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.ExtendedRTFControl
Imports SchlumpfSoftControlsNET.Demo

Namespace SchlumpfSoftControlsNET.Tests.ExtendedRTFControl

	<STATestClass>
	<OSCondition(OperatingSystems.Windows)>
	Public Class DemoInsertLinkTests

        ''' <summary>Die Formatleiste spiegelt eigene Formatierung sowie Undo und Redo des Demoeditors wider.</summary>
        <TestMethod>
        Public Sub FormattingButtons_UpdateAfterFormattingUndoAndRedo()
            Using form As New FormExtendedRTF()
                form.Show()
                Dim editor = DirectCast(form.Controls.Find("ExtendedRTF", True)(0), ExtendedRTF)
                Dim formatToolbar = DirectCast(form.Controls.Find("ToolStrip_Format", True)(0), ToolStrip)
                Dim editToolbar = DirectCast(form.Controls.Find("ToolStrip_Bearbeiten", True)(0), ToolStrip)
                Dim bold = DirectCast(formatToolbar.Items.Find("ToolStripButton_Bold", True)(0), ToolStripButton)
                Dim undo = DirectCast(editToolbar.Items.Find("ToolStripButton_Undo", True)(0), ToolStripButton)
                Dim redo = DirectCast(editToolbar.Items.Find("ToolStripButton_Redo", True)(0), ToolStripButton)
                editor.Text = "Beispiel"
                editor.SelectAll()
                editor.ClearUndo()
                editor.SelectionBold = True
                Assert.IsTrue(bold.Checked)
                undo.PerformClick()
                Assert.IsFalse(bold.Checked)
                redo.PerformClick()
                Assert.IsTrue(bold.Checked)
            End Using
        End Sub

        <TestMethod>
        Public Sub InsertLink_UsesDialogDescriptionAndUrlInCorrectOrder()
            Using form As New FormExtendedRTF(), timer As New Timer()
                form.Show()
                Dim editor = DirectCast(form.Controls.Find("ExtendedRTF", True)(0), ExtendedRTF)
                editor.Clear()
                Dim toolbar = DirectCast(form.Controls.Find("ToolStrip_Bearbeiten", True)(0), ToolStrip)
                Dim button = DirectCast(toolbar.Items.Find("ToolStripButton_InsertLink", True)(0), ToolStripButton)
                Dim callbackError As Exception = Nothing
                timer.Interval = 100
                AddHandler timer.Tick,
                    Sub(sender, e)
                        Dim dialog = Application.OpenForms.OfType(Of DialogInsertLink)().FirstOrDefault()
                        If dialog Is Nothing Then Return
                        timer.Stop()
                        Try
                            DirectCast(dialog.Controls.Find("TextBox_Link", True)(0), TextBox).Text = "https://google.de"
                            DirectCast(dialog.Controls.Find("TextBox_LinkDescription", True)(0), TextBox).Text = "Google"
                            DirectCast(dialog.Controls.Find("Button_OK", True)(0), Button).PerformClick()
                        Catch ex As Exception
                            callbackError = ex
                            dialog.DialogResult = DialogResult.Cancel
                        End Try
                    End Sub
                timer.Start()
                button.PerformClick()
                timer.Stop()
                Assert.IsNull(callbackError)
                Assert.Contains("Google", editor.Text)
                Assert.Contains("HYPERLINK", editor.Rtf)
                Assert.Contains("https://google.de", editor.Rtf)
            End Using
        End Sub

    End Class

End Namespace
