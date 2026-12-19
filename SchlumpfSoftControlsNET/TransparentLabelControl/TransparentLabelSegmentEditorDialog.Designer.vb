' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSegmentEditorDialog.Designer.vb
' Author: Andreas Sauer
' Datum: 19.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Namespace TransparentLabelControl

	Partial Friend NotInheritable Class TransparentLabelSegmentEditorDialog

		''' <summary>Gibt die designererzeugten Komponenten frei.</summary>
		''' <param name="disposing">Gibt an, ob verwaltete Ressourcen freigegeben werden.</param>
		Protected Overrides Sub Dispose(disposing As Boolean)
			If disposing AndAlso Me.components IsNot Nothing Then Me.components.Dispose()
			MyBase.Dispose(disposing)
		End Sub

		''' <summary>Initialisiert die Oberfläche des Texteditordialogs.</summary>
		Private Sub InitializeComponent()
			Me.components = New Container()
			Me._root = New TableLayoutPanel()
			Me._toolbar = New ToolStrip()
			Me._boldButton = New ToolStripButton()
			Me._italicButton = New ToolStripButton()
			Me._underlineButton = New ToolStripButton()
			Me._colorButton = New ToolStripButton()
			Me._editor = New RichTextBox()
			Me._previewPanel = New Panel()
			Me._preview = New TransparentLabel()
			Me._buttons = New FlowLayoutPanel()
			Me._okButton = New Button()
			Me._cancelButton = New Button()
			Me._root.SuspendLayout()
			Me._toolbar.SuspendLayout()
			Me._previewPanel.SuspendLayout()
			Me._buttons.SuspendLayout()
			Me.SuspendLayout()

			Me._root.ColumnCount = 1
			Me._root.RowCount = 4
			Me._root.Padding = New Padding(8)
			Me._root.Dock = DockStyle.Fill
			Me._root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
			Me._root.RowStyles.Add(New RowStyle(SizeType.Percent, 55.0F))
			Me._root.RowStyles.Add(New RowStyle(SizeType.Percent, 35.0F))
			Me._root.RowStyles.Add(New RowStyle(SizeType.AutoSize))

			Me._toolbar.GripStyle = ToolStripGripStyle.Hidden
			Me._boldButton.Text = "F"
			Me._boldButton.CheckOnClick = True
			Me._boldButton.ToolTipText = "Fett"
			Me._italicButton.Text = "K"
			Me._italicButton.CheckOnClick = True
			Me._italicButton.ToolTipText = "Kursiv"
			Me._underlineButton.Text = "U"
			Me._underlineButton.CheckOnClick = True
			Me._underlineButton.ToolTipText = "Unterstrichen"
			Me._colorButton.Text = "Farbe"
			Me._colorButton.ToolTipText = "Vordergrundfarbe"
			Me._toolbar.Items.AddRange(New ToolStripItem() {Me._boldButton, Me._italicButton, Me._underlineButton, Me._colorButton})

			Me._editor.Dock = DockStyle.Fill
			Me._editor.DetectUrls = False
			Me._editor.HideSelection = False
			Me._editor.BorderStyle = BorderStyle.FixedSingle

			Me._previewPanel.Dock = DockStyle.Fill
			Me._previewPanel.BackColor = SystemColors.Window
			Me._previewPanel.Padding = New Padding(8)
			Me._preview.Dock = DockStyle.Fill
			Me._preview.TextAlign = ContentAlignment.MiddleCenter
			Me._preview.AutoFitMode = AutoFitMode.Wrap
			Me._previewPanel.Controls.Add(Me._preview)

			Me._buttons.Dock = DockStyle.Fill
			Me._buttons.FlowDirection = FlowDirection.RightToLeft
			Me._buttons.AutoSize = True
			Me._okButton.Text = "OK"
			Me._okButton.DialogResult = DialogResult.OK
			Me._okButton.AutoSize = True
			Me._cancelButton.Text = "Abbrechen"
			Me._cancelButton.DialogResult = DialogResult.Cancel
			Me._cancelButton.AutoSize = True
			Me._buttons.Controls.Add(Me._okButton)
			Me._buttons.Controls.Add(Me._cancelButton)

			Me._root.Controls.Add(Me._toolbar, 0, 0)
			Me._root.Controls.Add(Me._editor, 0, 1)
			Me._root.Controls.Add(Me._previewPanel, 0, 2)
			Me._root.Controls.Add(Me._buttons, 0, 3)
			Me.Controls.Add(Me._root)

			Me.AcceptButton = Me._okButton
			Me.CancelButton = Me._cancelButton
			Me.ClientSize = New Size(744, 484)
			Me.MinimumSize = New Size(620, 420)
			Me.StartPosition = FormStartPosition.CenterParent
			Me.MinimizeBox = False
			Me.MaximizeBox = False
			Me.ShowInTaskbar = False
			Me.Text = "TransparentLabel-Text bearbeiten"

			Me._buttons.ResumeLayout(False)
			Me._buttons.PerformLayout()
			Me._previewPanel.ResumeLayout(False)
			Me._toolbar.ResumeLayout(False)
			Me._toolbar.PerformLayout()
			Me._root.ResumeLayout(False)
			Me._root.PerformLayout()
			Me.ResumeLayout(False)
		End Sub

		Private components As IContainer
		Private WithEvents _root As TableLayoutPanel
		Private WithEvents _toolbar As ToolStrip
		Private WithEvents _colorButton As ToolStripButton
		Private WithEvents _previewPanel As Panel
		Private WithEvents _buttons As FlowLayoutPanel
		Private WithEvents _okButton As Button
		Private WithEvents _cancelButton As Button
		Private WithEvents _editor As RichTextBox
		Private WithEvents _preview As TransparentLabel
		Private WithEvents _boldButton As ToolStripButton
		Private WithEvents _italicButton As ToolStripButton
		Private WithEvents _underlineButton As ToolStripButton

	End Class

End Namespace
