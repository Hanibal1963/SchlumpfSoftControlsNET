' --------------------------------------------------------------------------------------------------------
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Namespace TransparentLabelControl

	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Partial Friend NotInheritable Class TransparentLabelSegmentEditorDialog
		Inherits System.Windows.Forms.Form

		'Das Formular überschreibt den Löschvorgang, um die Komponentenliste zu bereinigen.
		<System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(ByVal disposing As Boolean)
			Try
				If disposing AndAlso components IsNot Nothing Then
					components.Dispose()
				End If
			Finally
				MyBase.Dispose(disposing)
			End Try
		End Sub

		'Hinweis: Die folgende Prozedur ist für den Windows Form-Designer erforderlich.
		'Das Bearbeiten ist mit dem Windows Form-Designer möglich.  
		'Das Bearbeiten mit dem Code-Editor ist nicht möglich.
		<System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Me.TableLayoutPanel_Root = New TableLayoutPanel()
			Me.ToolStrip_Toolbar = New ToolStrip()
			Me.ToolStripButton_Bold = New ToolStripButton()
			Me.ToolStripButton_Italic = New ToolStripButton()
			Me.ToolStripButton_Underline = New ToolStripButton()
			Me.ToolStripButton_Color = New ToolStripButton()
			Me.RichTextBox_Editor = New RichTextBox()
			Me.Panel_PreviewPanel = New Panel()
			Me.TransparentLabel_Preview = New TransparentLabel()
			Me.FlowLayoutPanel_Buttons = New FlowLayoutPanel()
			Me.Button_OK = New Button()
			Me.Button_Cancel = New Button()
			Me.TableLayoutPanel_Root.SuspendLayout()
			Me.ToolStrip_Toolbar.SuspendLayout()
			Me.Panel_PreviewPanel.SuspendLayout()
			Me.FlowLayoutPanel_Buttons.SuspendLayout()
			Me.SuspendLayout()
			' 
			' TableLayoutPanel_Root
			' 
			Me.TableLayoutPanel_Root.ColumnCount = 1
			Me.TableLayoutPanel_Root.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20.0F))
			Me.TableLayoutPanel_Root.Controls.Add(Me.ToolStrip_Toolbar, 0, 0)
			Me.TableLayoutPanel_Root.Controls.Add(Me.RichTextBox_Editor, 0, 1)
			Me.TableLayoutPanel_Root.Controls.Add(Me.Panel_PreviewPanel, 0, 2)
			Me.TableLayoutPanel_Root.Controls.Add(Me.FlowLayoutPanel_Buttons, 0, 3)
			Me.TableLayoutPanel_Root.Dock = DockStyle.Fill
			Me.TableLayoutPanel_Root.Location = New Point(0, 0)
			Me.TableLayoutPanel_Root.Name = "TableLayoutPanel_Root"
			Me.TableLayoutPanel_Root.Padding = New Padding(8)
			Me.TableLayoutPanel_Root.RowCount = 4
			Me.TableLayoutPanel_Root.RowStyles.Add(New RowStyle())
			Me.TableLayoutPanel_Root.RowStyles.Add(New RowStyle(SizeType.Percent, 55.0F))
			Me.TableLayoutPanel_Root.RowStyles.Add(New RowStyle(SizeType.Percent, 35.0F))
			Me.TableLayoutPanel_Root.RowStyles.Add(New RowStyle())
			Me.TableLayoutPanel_Root.Size = New Size(513, 440)
			Me.TableLayoutPanel_Root.TabIndex = 0
			' 
			' ToolStrip_Toolbar
			' 
			Me.ToolStrip_Toolbar.GripStyle = ToolStripGripStyle.Hidden
			Me.ToolStrip_Toolbar.Items.AddRange(New ToolStripItem() {Me.ToolStripButton_Bold, Me.ToolStripButton_Italic, Me.ToolStripButton_Underline, Me.ToolStripButton_Color})
			Me.ToolStrip_Toolbar.Location = New Point(8, 8)
			Me.ToolStrip_Toolbar.Name = "ToolStrip_Toolbar"
			Me.ToolStrip_Toolbar.Size = New Size(497, 25)
			Me.ToolStrip_Toolbar.TabIndex = 0
			' 
			' ToolStripButton_Bold
			' 
			Me.ToolStripButton_Bold.CheckOnClick = True
			Me.ToolStripButton_Bold.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
			Me.ToolStripButton_Bold.Name = "ToolStripButton_Bold"
			Me.ToolStripButton_Bold.Size = New Size(23, 22)
			Me.ToolStripButton_Bold.Text = "F"
			Me.ToolStripButton_Bold.ToolTipText = "Fett"
			' 
			' ToolStripButton_Italic
			' 
			Me.ToolStripButton_Italic.CheckOnClick = True
			Me.ToolStripButton_Italic.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
			Me.ToolStripButton_Italic.Name = "ToolStripButton_Italic"
			Me.ToolStripButton_Italic.Size = New Size(23, 22)
			Me.ToolStripButton_Italic.Text = "K"
			Me.ToolStripButton_Italic.ToolTipText = "Kursiv"
			' 
			' ToolStripButton_Underline
			' 
			Me.ToolStripButton_Underline.CheckOnClick = True
			Me.ToolStripButton_Underline.Font = New Font("Segoe UI", 9.0F, FontStyle.Underline)
			Me.ToolStripButton_Underline.Name = "ToolStripButton_Underline"
			Me.ToolStripButton_Underline.Size = New Size(23, 22)
			Me.ToolStripButton_Underline.Text = "U"
			Me.ToolStripButton_Underline.ToolTipText = "Unterstrichen"
			' 
			' ToolStripButton_Color
			' 
			Me.ToolStripButton_Color.Name = "ToolStripButton_Color"
			Me.ToolStripButton_Color.Size = New Size(23, 22)
			Me.ToolStripButton_Color.Text = "C"
			Me.ToolStripButton_Color.ToolTipText = "Vordergrundfarbe"
			' 
			' RichTextBox_Editor
			' 
			Me.RichTextBox_Editor.BorderStyle = BorderStyle.FixedSingle
			Me.RichTextBox_Editor.DetectUrls = False
			Me.RichTextBox_Editor.Dock = DockStyle.Fill
			Me.RichTextBox_Editor.HideSelection = False
			Me.RichTextBox_Editor.Location = New Point(11, 36)
			Me.RichTextBox_Editor.Name = "RichTextBox_Editor"
			Me.RichTextBox_Editor.Size = New Size(491, 215)
			Me.RichTextBox_Editor.TabIndex = 1
			Me.RichTextBox_Editor.Text = ""
			' 
			' Panel_PreviewPanel
			' 
			Me.Panel_PreviewPanel.BackColor = SystemColors.Window
			Me.Panel_PreviewPanel.Controls.Add(Me.TransparentLabel_Preview)
			Me.Panel_PreviewPanel.Dock = DockStyle.Fill
			Me.Panel_PreviewPanel.Location = New Point(11, 257)
			Me.Panel_PreviewPanel.Name = "Panel_PreviewPanel"
			Me.Panel_PreviewPanel.Padding = New Padding(8)
			Me.Panel_PreviewPanel.Size = New Size(491, 134)
			Me.Panel_PreviewPanel.TabIndex = 2
			' 
			' TransparentLabel_Preview
			' 
			Me.TransparentLabel_Preview.AccessibleRole = AccessibleRole.StaticText
			Me.TransparentLabel_Preview.AutoFitMode = AutoFitMode.Wrap
			Me.TransparentLabel_Preview.Dock = DockStyle.Fill
			Me.TransparentLabel_Preview.Location = New Point(8, 8)
			Me.TransparentLabel_Preview.Name = "TransparentLabel_Preview"
			Me.TransparentLabel_Preview.Size = New Size(475, 118)
			Me.TransparentLabel_Preview.TabIndex = 0
			Me.TransparentLabel_Preview.TabStop = False
			Me.TransparentLabel_Preview.TextAlign = ContentAlignment.MiddleCenter
			' 
			' FlowLayoutPanel_Buttons
			' 
			Me.FlowLayoutPanel_Buttons.AutoSize = True
			Me.FlowLayoutPanel_Buttons.Controls.Add(Me.Button_OK)
			Me.FlowLayoutPanel_Buttons.Controls.Add(Me.Button_Cancel)
			Me.FlowLayoutPanel_Buttons.Dock = DockStyle.Fill
			Me.FlowLayoutPanel_Buttons.FlowDirection = FlowDirection.RightToLeft
			Me.FlowLayoutPanel_Buttons.Location = New Point(11, 397)
			Me.FlowLayoutPanel_Buttons.Name = "FlowLayoutPanel_Buttons"
			Me.FlowLayoutPanel_Buttons.Size = New Size(491, 32)
			Me.FlowLayoutPanel_Buttons.TabIndex = 3
			' 
			' Button_OK
			' 
			Me.Button_OK.AutoSize = True
			Me.Button_OK.DialogResult = DialogResult.OK
			Me.Button_OK.Location = New Point(413, 3)
			Me.Button_OK.Name = "Button_OK"
			Me.Button_OK.Size = New Size(75, 25)
			Me.Button_OK.TabIndex = 0
			Me.Button_OK.Text = "OK"
			' 
			' Button_Cancel
			' 
			Me.Button_Cancel.AutoSize = True
			Me.Button_Cancel.DialogResult = DialogResult.Cancel
			Me.Button_Cancel.Location = New Point(332, 3)
			Me.Button_Cancel.Name = "Button_Cancel"
			Me.Button_Cancel.Size = New Size(75, 25)
			Me.Button_Cancel.TabIndex = 1
			Me.Button_Cancel.Text = "Abbrechen"
			' 
			' TransparentLabelSegmentEditorDialog
			' 
			Me.AcceptButton = Me.Button_OK
			Me.CancelButton = Me.Button_Cancel
			Me.ClientSize = New Size(513, 440)
			Me.Controls.Add(Me.TableLayoutPanel_Root)
			Me.MaximizeBox = False
			Me.MinimizeBox = False
			Me.MinimumSize = New Size(400, 400)
			Me.Name = "TransparentLabelSegmentEditorDialog"
			Me.ShowIcon = False
			Me.ShowInTaskbar = False
			Me.StartPosition = FormStartPosition.CenterParent
			Me.Text = "TransparentLabel-Text bearbeiten"
			Me.TableLayoutPanel_Root.ResumeLayout(False)
			Me.TableLayoutPanel_Root.PerformLayout()
			Me.ToolStrip_Toolbar.ResumeLayout(False)
			Me.ToolStrip_Toolbar.PerformLayout()
			Me.Panel_PreviewPanel.ResumeLayout(False)
			Me.FlowLayoutPanel_Buttons.ResumeLayout(False)
			Me.FlowLayoutPanel_Buttons.PerformLayout()
			Me.ResumeLayout(False)
		End Sub

		Private components As IContainer
		Private WithEvents TableLayoutPanel_Root As System.Windows.Forms.TableLayoutPanel
		Private WithEvents ToolStrip_Toolbar As System.Windows.Forms.ToolStrip
		Private WithEvents ToolStripButton_Color As System.Windows.Forms.ToolStripButton
		Private WithEvents Panel_PreviewPanel As System.Windows.Forms.Panel
		Private WithEvents FlowLayoutPanel_Buttons As System.Windows.Forms.FlowLayoutPanel
		Private WithEvents Button_OK As System.Windows.Forms.Button
		Private WithEvents Button_Cancel As System.Windows.Forms.Button
		Private WithEvents RichTextBox_Editor As System.Windows.Forms.RichTextBox
		Private WithEvents TransparentLabel_Preview As TransparentLabel
		Private WithEvents ToolStripButton_Bold As System.Windows.Forms.ToolStripButton
		Private WithEvents ToolStripButton_Italic As System.Windows.Forms.ToolStripButton
		Private WithEvents ToolStripButton_Underline As System.Windows.Forms.ToolStripButton

	End Class

End Namespace
