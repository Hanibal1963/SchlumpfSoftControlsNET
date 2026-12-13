<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DialogInsertLink
	Inherits System.Windows.Forms.Form

	'Das Formular überschreibt den Löschvorgang, um die Komponentenliste zu bereinigen.
	<System.Diagnostics.DebuggerNonUserCode()> _
	Protected Overrides Sub Dispose(ByVal disposing As Boolean)
		Try
			If disposing AndAlso components IsNot Nothing Then
				components.Dispose()
			End If
		Finally
			MyBase.Dispose(disposing)
		End Try
	End Sub

	'Wird vom Windows Form-Designer benötigt.
	Private components As System.ComponentModel.IContainer

	'Hinweis: Die folgende Prozedur ist für den Windows Form-Designer erforderlich.
	'Das Bearbeiten ist mit dem Windows Form-Designer möglich.  
	'Das Bearbeiten mit dem Code-Editor ist nicht möglich.
	<System.Diagnostics.DebuggerStepThrough()> _
	Private Sub InitializeComponent()
		Me.TableLayoutPanel1 = New TableLayoutPanel()
		Me.Button_OK = New Button()
		Me.Button_Cancel = New Button()
		Me.Label_Link = New Label()
		Me.Label_Linktext = New Label()
		Me.TextBox_Link = New TextBox()
		Me.TextBox_LinkDescription = New TextBox()
		Me.TableLayoutPanel1.SuspendLayout()
		Me.SuspendLayout()
		' 
		' TableLayoutPanel1
		' 
		Me.TableLayoutPanel1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
		Me.TableLayoutPanel1.ColumnCount = 2
		Me.TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
		Me.TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
		Me.TableLayoutPanel1.Controls.Add(Me.Button_OK, 0, 0)
		Me.TableLayoutPanel1.Controls.Add(Me.Button_Cancel, 1, 0)
		Me.TableLayoutPanel1.Location = New Point(323, 82)
		Me.TableLayoutPanel1.Margin = New Padding(4, 3, 4, 3)
		Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
		Me.TableLayoutPanel1.RowCount = 1
		Me.TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
		Me.TableLayoutPanel1.Size = New Size(170, 33)
		Me.TableLayoutPanel1.TabIndex = 0
		' 
		' Button_OK
		' 
		Me.Button_OK.Anchor = AnchorStyles.None
		Me.Button_OK.Location = New Point(4, 3)
		Me.Button_OK.Margin = New Padding(4, 3, 4, 3)
		Me.Button_OK.Name = "Button_OK"
		Me.Button_OK.Size = New Size(77, 27)
		Me.Button_OK.TabIndex = 0
		Me.Button_OK.Text = "OK"
		' 
		' Button_Cancel
		' 
		Me.Button_Cancel.Anchor = AnchorStyles.None
		Me.Button_Cancel.Location = New Point(89, 3)
		Me.Button_Cancel.Margin = New Padding(4, 3, 4, 3)
		Me.Button_Cancel.Name = "Button_Cancel"
		Me.Button_Cancel.Size = New Size(77, 27)
		Me.Button_Cancel.TabIndex = 1
		Me.Button_Cancel.Text = "Abbrechen"
		' 
		' Label_Link
		' 
		Me.Label_Link.AutoSize = True
		Me.Label_Link.Location = New Point(25, 19)
		Me.Label_Link.Name = "Label_Link"
		Me.Label_Link.Size = New Size(64, 15)
		Me.Label_Link.TabIndex = 1
		Me.Label_Link.Text = "Link (URL):"
		' 
		' Label_Linktext
		' 
		Me.Label_Linktext.AutoSize = True
		Me.Label_Linktext.Location = New Point(25, 50)
		Me.Label_Linktext.Name = "Label_Linktext"
		Me.Label_Linktext.Size = New Size(129, 15)
		Me.Label_Linktext.TabIndex = 2
		Me.Label_Linktext.Text = "Linkbeschreibungstext:"
		' 
		' TextBox_Link
		' 
		Me.TextBox_Link.Location = New Point(166, 16)
		Me.TextBox_Link.Name = "TextBox_Link"
		Me.TextBox_Link.Size = New Size(329, 23)
		Me.TextBox_Link.TabIndex = 3
		' 
		' TextBox_LinkDescription
		' 
		Me.TextBox_LinkDescription.Location = New Point(166, 47)
		Me.TextBox_LinkDescription.Name = "TextBox_LinkDescription"
		Me.TextBox_LinkDescription.Size = New Size(329, 23)
		Me.TextBox_LinkDescription.TabIndex = 4
		' 
		' DialogInsertLink
		' 
		Me.AcceptButton = Me.Button_OK
		Me.AutoScaleDimensions = New SizeF(7F, 15F)
		Me.AutoScaleMode = AutoScaleMode.Font
		Me.ClientSize = New Size(507, 129)
		Me.Controls.Add(Me.TextBox_LinkDescription)
		Me.Controls.Add(Me.TextBox_Link)
		Me.Controls.Add(Me.Label_Linktext)
		Me.Controls.Add(Me.Label_Link)
		Me.Controls.Add(Me.TableLayoutPanel1)
		Me.FormBorderStyle = FormBorderStyle.FixedDialog
		Me.Margin = New Padding(4, 3, 4, 3)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "DialogInsertLink"
		Me.ShowIcon = False
		Me.ShowInTaskbar = False
		Me.StartPosition = FormStartPosition.CenterParent
		Me.Text = "Link einfügen"
		Me.TableLayoutPanel1.ResumeLayout(False)
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub
	Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
	Friend WithEvents Button_OK As System.Windows.Forms.Button
	Friend WithEvents Button_Cancel As System.Windows.Forms.Button
	Private WithEvents Label_Link As Label
	Private WithEvents Label_Linktext As Label
	Private WithEvents TextBox_Link As TextBox
	Private WithEvents TextBox_LinkDescription As TextBox

End Class
