' --------------------------------------------------------------------------------------------------------
' Datei: FormNotifyForm.vb
' Author: Andreas Sauer
' Datum: 06.09.2026
' --------------------------------------------------------------------------------------------------------

Imports SchlumpfSoft.ControlsNET

Public Class FormNotifyForm

    Public Sub New()
        Me.InitializeComponent()
        Me.TextBox_Title.Text = Me.NotifyForm.Title
        Me.TextBox_Message.Text = Me.NotifyForm.Message
        Me.NumericUpDown_ShowTime.Value = CDec(Me.NotifyForm.ShowTime / 1000)
        Me.ComboBox_Style.SelectedIndex = CInt(Me.NotifyForm.Style)
		Me.ComboBox_Design.SelectedIndex = CInt(Me.NotifyForm.Design)
		Me.ComboBox_Position.SelectedIndex = CInt(Me.NotifyForm.Position)
		Me.ComboBox_Monitor.SelectedIndex = CInt(Me.NotifyForm.Monitor)
	End Sub

    Private Sub Button_ShowWindow_Click(sender As Object, e As EventArgs) Handles Button_ShowWindow.Click
        Me.NotifyForm.Title = Me.TextBox_Title.Text
        Me.NotifyForm.Message = Me.TextBox_Message.Text
        Me.NotifyForm.ShowTime = CInt(Me.NumericUpDown_ShowTime.Value * 1000)
        Me.NotifyForm.Style = CType(Me.ComboBox_Style.SelectedIndex, SchlumpfSoft.ControlsNET.NotifyFormControl.NotifyFormStyle)
		Me.NotifyForm.Design = CType(Me.ComboBox_Design.SelectedIndex, SchlumpfSoft.ControlsNET.NotifyFormControl.NotifyFormDesign)
		Me.NotifyForm.Position = CType(Me.ComboBox_Position.SelectedIndex, SchlumpfSoft.ControlsNET.NotifyFormControl.NotifyFormPosition)
		Me.NotifyForm.Monitor = CType(Me.ComboBox_Monitor.SelectedIndex, SchlumpfSoft.ControlsNET.NotifyFormControl.NotifyFormMonitor)
		Me.NotifyForm.Show()
    End Sub

	Private Sub ComboBox_Monitor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_Monitor.SelectedIndexChanged
		Me.TextBox_MonitorName.Enabled = CType(sender, ComboBox).SelectedIndex = 2
	End Sub

	Private Sub TextBox_MonitorName_TextChanged(sender As Object, e As EventArgs) Handles TextBox_MonitorName.TextChanged
		Me.NotifyForm.MonitorName = Me.TextBox_MonitorName.Text
	End Sub

End Class