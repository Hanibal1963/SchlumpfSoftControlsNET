<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormNotifyForm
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
		Me.NumericUpDown_ShowTime = New NumericUpDown()
		Me.Label_ShowTime = New Label()
		Me.TextBox_Title = New TextBox()
		Me.TextBox_Message = New TextBox()
		Me.Label_Title = New Label()
		Me.Label_Message = New Label()
		Me.ComboBox_Style = New ComboBox()
		Me.ComboBox_Design = New ComboBox()
		Me.Button_ShowWindow = New Button()
		Me.NotifyForm = New NotifyForm()
		Me.Label_Style = New Label()
		Me.Label_Design = New Label()
		Me.ComboBox_Position = New ComboBox()
		Me.ComboBox_Monitor = New ComboBox()
		Me.Label_Position = New Label()
		Me.Label_Monitor = New Label()
		Me.Label_MonitorName = New Label()
		Me.TextBox_MonitorName = New TextBox()
		CType(Me.NumericUpDown_ShowTime, ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		' 
		' NumericUpDown_ShowTime
		' 
		Me.NumericUpDown_ShowTime.Location = New Point(158, 205)
		Me.NumericUpDown_ShowTime.Margin = New Padding(4, 3, 4, 3)
		Me.NumericUpDown_ShowTime.Maximum = New Decimal(New Integer() {30, 0, 0, 0})
		Me.NumericUpDown_ShowTime.Name = "NumericUpDown_ShowTime"
		Me.NumericUpDown_ShowTime.Size = New Size(54, 23)
		Me.NumericUpDown_ShowTime.TabIndex = 0
		' 
		' Label_ShowTime
		' 
		Me.Label_ShowTime.AutoSize = True
		Me.Label_ShowTime.Location = New Point(14, 204)
		Me.Label_ShowTime.Margin = New Padding(4, 0, 4, 0)
		Me.Label_ShowTime.Name = "Label_ShowTime"
		Me.Label_ShowTime.Size = New Size(110, 15)
		Me.Label_ShowTime.TabIndex = 1
		Me.Label_ShowTime.Text = "Anzeigedauer (sec):"
		' 
		' TextBox_Title
		' 
		Me.TextBox_Title.Location = New Point(158, 21)
		Me.TextBox_Title.Margin = New Padding(4, 3, 4, 3)
		Me.TextBox_Title.Name = "TextBox_Title"
		Me.TextBox_Title.Size = New Size(190, 23)
		Me.TextBox_Title.TabIndex = 2
		' 
		' TextBox_Message
		' 
		Me.TextBox_Message.Location = New Point(158, 50)
		Me.TextBox_Message.Margin = New Padding(4, 3, 4, 3)
		Me.TextBox_Message.Multiline = True
		Me.TextBox_Message.Name = "TextBox_Message"
		Me.TextBox_Message.ScrollBars = ScrollBars.Both
		Me.TextBox_Message.Size = New Size(190, 91)
		Me.TextBox_Message.TabIndex = 3
		' 
		' Label_Title
		' 
		Me.Label_Title.AutoSize = True
		Me.Label_Title.Location = New Point(14, 22)
		Me.Label_Title.Margin = New Padding(4, 0, 4, 0)
		Me.Label_Title.Name = "Label_Title"
		Me.Label_Title.Size = New Size(103, 15)
		Me.Label_Title.TabIndex = 4
		Me.Label_Title.Text = "Text der Titelleiste:"
		' 
		' Label_Message
		' 
		Me.Label_Message.AutoSize = True
		Me.Label_Message.Location = New Point(14, 50)
		Me.Label_Message.Margin = New Padding(4, 0, 4, 0)
		Me.Label_Message.Name = "Label_Message"
		Me.Label_Message.Size = New Size(90, 15)
		Me.Label_Message.TabIndex = 5
		Me.Label_Message.Text = "Mitteilungstext:"
		' 
		' ComboBox_Style
		' 
		Me.ComboBox_Style.FormattingEnabled = True
		Me.ComboBox_Style.Items.AddRange(New Object() {"Information", "Frage", "Fehler", "Warnung"})
		Me.ComboBox_Style.Location = New Point(158, 147)
		Me.ComboBox_Style.Margin = New Padding(4, 3, 4, 3)
		Me.ComboBox_Style.Name = "ComboBox_Style"
		Me.ComboBox_Style.Size = New Size(190, 23)
		Me.ComboBox_Style.TabIndex = 6
		' 
		' ComboBox_Design
		' 
		Me.ComboBox_Design.FormattingEnabled = True
		Me.ComboBox_Design.Items.AddRange(New Object() {"Hell", "Farbig", "Dunkel"})
		Me.ComboBox_Design.Location = New Point(158, 176)
		Me.ComboBox_Design.Margin = New Padding(4, 3, 4, 3)
		Me.ComboBox_Design.Name = "ComboBox_Design"
		Me.ComboBox_Design.Size = New Size(190, 23)
		Me.ComboBox_Design.TabIndex = 7
		' 
		' Button_ShowWindow
		' 
		Me.Button_ShowWindow.Location = New Point(228, 330)
		Me.Button_ShowWindow.Margin = New Padding(4, 3, 4, 3)
		Me.Button_ShowWindow.Name = "Button_ShowWindow"
		Me.Button_ShowWindow.Size = New Size(120, 32)
		Me.Button_ShowWindow.TabIndex = 8
		Me.Button_ShowWindow.Text = "Fenster anzeigen"
		Me.Button_ShowWindow.UseVisualStyleBackColor = True
		' 
		' NotifyForm
		' 
		Me.NotifyForm.MonitorName = Nothing
		' 
		' Label_Style
		' 
		Me.Label_Style.AutoSize = True
		Me.Label_Style.Location = New Point(14, 147)
		Me.Label_Style.Name = "Label_Style"
		Me.Label_Style.Size = New Size(76, 15)
		Me.Label_Style.TabIndex = 9
		Me.Label_Style.Text = "Fenster Style:"
		' 
		' Label_Design
		' 
		Me.Label_Design.AutoSize = True
		Me.Label_Design.Location = New Point(14, 176)
		Me.Label_Design.Name = "Label_Design"
		Me.Label_Design.Size = New Size(87, 15)
		Me.Label_Design.TabIndex = 10
		Me.Label_Design.Text = "Fenster Design:"
		' 
		' ComboBox_Position
		' 
		Me.ComboBox_Position.FormattingEnabled = True
		Me.ComboBox_Position.Items.AddRange(New Object() {"links oben", "rechts oben", "links unten", "rechts unten"})
		Me.ComboBox_Position.Location = New Point(158, 234)
		Me.ComboBox_Position.Name = "ComboBox_Position"
		Me.ComboBox_Position.Size = New Size(190, 23)
		Me.ComboBox_Position.TabIndex = 11
		' 
		' ComboBox_Monitor
		' 
		Me.ComboBox_Monitor.FormattingEnabled = True
		Me.ComboBox_Monitor.Items.AddRange(New Object() {"aktiver Monitor", "primärer Monitor", "benannter Monitor"})
		Me.ComboBox_Monitor.Location = New Point(158, 263)
		Me.ComboBox_Monitor.Name = "ComboBox_Monitor"
		Me.ComboBox_Monitor.Size = New Size(190, 23)
		Me.ComboBox_Monitor.TabIndex = 12
		' 
		' Label_Position
		' 
		Me.Label_Position.AutoSize = True
		Me.Label_Position.Location = New Point(14, 237)
		Me.Label_Position.Name = "Label_Position"
		Me.Label_Position.Size = New Size(94, 15)
		Me.Label_Position.TabIndex = 13
		Me.Label_Position.Text = "Fenster Position:"
		' 
		' Label_Monitor
		' 
		Me.Label_Monitor.AutoSize = True
		Me.Label_Monitor.Location = New Point(14, 266)
		Me.Label_Monitor.Name = "Label_Monitor"
		Me.Label_Monitor.Size = New Size(95, 15)
		Me.Label_Monitor.TabIndex = 14
		Me.Label_Monitor.Text = "Anzeigemonitor:"
		' 
		' Label_MonitorName
		' 
		Me.Label_MonitorName.AutoSize = True
		Me.Label_MonitorName.Location = New Point(14, 295)
		Me.Label_MonitorName.Name = "Label_MonitorName"
		Me.Label_MonitorName.Size = New Size(114, 15)
		Me.Label_MonitorName.TabIndex = 15
		Me.Label_MonitorName.Text = "Name des Monitors:"
		' 
		' TextBox_MonitorName
		' 
		Me.TextBox_MonitorName.Location = New Point(158, 292)
		Me.TextBox_MonitorName.Name = "TextBox_MonitorName"
		Me.TextBox_MonitorName.Size = New Size(190, 23)
		Me.TextBox_MonitorName.TabIndex = 16
		' 
		' FormNotifyForm
		' 
		Me.AutoScaleDimensions = New SizeF(7F, 15F)
		Me.AutoScaleMode = AutoScaleMode.Font
		Me.ClientSize = New Size(364, 378)
		Me.Controls.Add(Me.TextBox_MonitorName)
		Me.Controls.Add(Me.Label_MonitorName)
		Me.Controls.Add(Me.Label_Monitor)
		Me.Controls.Add(Me.Label_Position)
		Me.Controls.Add(Me.ComboBox_Monitor)
		Me.Controls.Add(Me.ComboBox_Position)
		Me.Controls.Add(Me.Label_Design)
		Me.Controls.Add(Me.Label_Style)
		Me.Controls.Add(Me.Button_ShowWindow)
		Me.Controls.Add(Me.ComboBox_Design)
		Me.Controls.Add(Me.ComboBox_Style)
		Me.Controls.Add(Me.Label_Message)
		Me.Controls.Add(Me.Label_Title)
		Me.Controls.Add(Me.TextBox_Message)
		Me.Controls.Add(Me.TextBox_Title)
		Me.Controls.Add(Me.Label_ShowTime)
		Me.Controls.Add(Me.NumericUpDown_ShowTime)
		Me.FormBorderStyle = FormBorderStyle.FixedDialog
		Me.Margin = New Padding(4, 3, 4, 3)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FormNotifyForm"
		Me.StartPosition = FormStartPosition.CenterParent
		Me.Text = "NotifyFormControl Demo"
		CType(Me.NumericUpDown_ShowTime, ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub
	Private WithEvents NumericUpDown_ShowTime As NumericUpDown
    Private WithEvents Label_ShowTime As Label
    Private WithEvents TextBox_Title As TextBox
    Private WithEvents TextBox_Message As TextBox
    Private WithEvents Label_Title As Label
    Private WithEvents Label_Message As Label
    Private WithEvents ComboBox_Style As ComboBox
    Private WithEvents ComboBox_Design As ComboBox
    Private WithEvents Button_ShowWindow As Button
    Private WithEvents NotifyForm As SchlumpfSoft.ControlsNET.NotifyFormControl.NotifyForm
	Private WithEvents Label_Style As Label
	Private WithEvents Label_Design As Label
	Private WithEvents ComboBox_Position As ComboBox
	Private WithEvents ComboBox_Monitor As ComboBox
	Private WithEvents Label_Position As Label
	Private WithEvents Label_Monitor As Label
	Private WithEvents Label_MonitorName As Label
	Private WithEvents TextBox_MonitorName As TextBox
End Class
