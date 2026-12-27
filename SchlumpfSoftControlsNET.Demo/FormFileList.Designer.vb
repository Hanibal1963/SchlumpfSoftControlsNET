<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormFileList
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

    'Wird vom Windows Form-Designer benötigt.
    Private components As System.ComponentModel.IContainer

	'Hinweis: Die folgende Prozedur ist für den Windows Form-Designer erforderlich.
	'Das Bearbeiten ist mit dem Windows Form-Designer möglich.
	'Das Bearbeiten mit dem Code-Editor ist nicht möglich.
	<System.Diagnostics.DebuggerStepThrough()>
	Private Sub InitializeComponent()
		Me.FileList = New FileList()
		Me.Button_SelectPath = New Button()
		Me.Label_SelectedPath = New Label()
		Me.TableLayoutPanel = New TableLayoutPanel()
		Me.FolderBrowserDialog = New FolderBrowserDialog()
		Me.TableLayoutPanel.SuspendLayout()
		Me.SuspendLayout()
		'
		' FileList
		'
		Me.FileList.BorderStyle = BorderStyle.Fixed3D
		Me.TableLayoutPanel.SetColumnSpan(Me.FileList, 2)
		Me.FileList.Dock = DockStyle.Fill
		Me.FileList.Location = New Point(6, 48)
		Me.FileList.Margin = New Padding(5, 3, 5, 3)
		Me.FileList.Name = "FileList"
		Me.FileList.Size = New Size(817, 471)
		Me.FileList.TabIndex = 0
		'
		' Button_SelectPath
		'
		Me.Button_SelectPath.Location = New Point(5, 4)
		Me.Button_SelectPath.Margin = New Padding(4, 3, 4, 3)
		Me.Button_SelectPath.Name = "Button_SelectPath"
		Me.Button_SelectPath.Size = New Size(133, 35)
		Me.Button_SelectPath.TabIndex = 1
		Me.Button_SelectPath.Text = "Pfad wählen ..."
		Me.Button_SelectPath.UseVisualStyleBackColor = True
		'
		' Label_SelectedPath
		'
		Me.Label_SelectedPath.Dock = DockStyle.Fill
		Me.Label_SelectedPath.Location = New Point(147, 1)
		Me.Label_SelectedPath.Margin = New Padding(4, 0, 4, 0)
		Me.Label_SelectedPath.Name = "Label_SelectedPath"
		Me.Label_SelectedPath.Size = New Size(677, 42)
		Me.Label_SelectedPath.TabIndex = 2
		Me.Label_SelectedPath.TextAlign = ContentAlignment.MiddleLeft
		'
		' TableLayoutPanel
		'
		Me.TableLayoutPanel.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
		Me.TableLayoutPanel.ColumnCount = 2
		Me.TableLayoutPanel.ColumnStyles.Add(New ColumnStyle())
		Me.TableLayoutPanel.ColumnStyles.Add(New ColumnStyle())
		Me.TableLayoutPanel.Controls.Add(Me.Button_SelectPath, 0, 0)
		Me.TableLayoutPanel.Controls.Add(Me.Label_SelectedPath, 1, 0)
		Me.TableLayoutPanel.Controls.Add(Me.FileList, 1, 1)
		Me.TableLayoutPanel.Location = New Point(14, 14)
		Me.TableLayoutPanel.Margin = New Padding(4, 3, 4, 3)
		Me.TableLayoutPanel.Name = "TableLayoutPanel"
		Me.TableLayoutPanel.RowCount = 2
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle())
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle())
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 20.0F))
		Me.TableLayoutPanel.Size = New Size(827, 523)
		Me.TableLayoutPanel.TabIndex = 3
		'
		' FolderBrowserDialog
		'
		Me.FolderBrowserDialog.Description = "Wähle einen Ordner"
		Me.FolderBrowserDialog.RootFolder = Environment.SpecialFolder.MyComputer
		Me.FolderBrowserDialog.SelectedPath = "d:\Dokumente"
		Me.FolderBrowserDialog.ShowNewFolderButton = False
		'
		' FormFileList
		'
		Me.AutoScaleDimensions = New SizeF(7.0F, 15.0F)
		Me.AutoScaleMode = AutoScaleMode.Font
		Me.ClientSize = New Size(858, 552)
		Me.Controls.Add(Me.TableLayoutPanel)
		Me.FormBorderStyle = FormBorderStyle.FixedDialog
		Me.Margin = New Padding(4, 3, 4, 3)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FormFileList"
		Me.StartPosition = FormStartPosition.CenterParent
		Me.Text = "FileList Demo"
		Me.TableLayoutPanel.ResumeLayout(False)
		Me.ResumeLayout(False)

	End Sub

	Private WithEvents FileList As SchlumpfSoft.ControlsNET.FileListControl.FileList
    Private WithEvents TableLayoutPanel As TableLayoutPanel
    Private WithEvents Button_SelectPath As Button
    Private WithEvents Label_SelectedPath As Label
    Private WithEvents FolderBrowserDialog As FolderBrowserDialog
End Class
