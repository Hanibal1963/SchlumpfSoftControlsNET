<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormAniGif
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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormAniGif))
		Me.CheckBox_AutoPlay = New CheckBox()
		Me.CheckBox_CustomDisplaySpeed = New CheckBox()
		Me.NumericUpDown_CustomDisplaySpeed = New NumericUpDown()
		Me.Label_Animation = New Label()
		Me.Button_Back = New Button()
		Me.Button_Forward = New Button()
		Me.NumericUpDown_ZoomFactor = New NumericUpDown()
		Me.ComboBox_SizeMode = New ComboBox()
		Me.Label_FramesPerSecound = New Label()
		Me.Label_Zoomfaktor = New Label()
		Me.Button_StartAnimation = New Button()
		Me.Button_StopAnimation = New Button()
		Me.CheckBox_AdaptiveTiming = New CheckBox()
		Me.Label_SizeMode = New Label()
		Me.Label_ScalingQualityPreset = New Label()
		Me.ComboBox_ScalingQualityPreset = New ComboBox()
		Me.Label_EventMessage = New Label()
		Me.Button_Pause = New Button()
		Me.Button_Resume = New Button()
		Me.CheckBox_Diagnostics = New CheckBox()
		Me.CheckBox_PartialFrameInvalidation = New CheckBox()
		Me.Button_Diagnostics = New Button()
		Me.AniGif = New AniGif()
		Me.Button_OpenFile = New Button()
		CType(Me.NumericUpDown_CustomDisplaySpeed, ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.NumericUpDown_ZoomFactor, ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		' 
		' CheckBox_AutoPlay
		' 
		Me.CheckBox_AutoPlay.AutoSize = True
		Me.CheckBox_AutoPlay.Location = New Point(327, 17)
		Me.CheckBox_AutoPlay.Margin = New Padding(4, 3, 4, 3)
		Me.CheckBox_AutoPlay.Name = "CheckBox_AutoPlay"
		Me.CheckBox_AutoPlay.Size = New Size(74, 19)
		Me.CheckBox_AutoPlay.TabIndex = 1
		Me.CheckBox_AutoPlay.Text = "Autoplay"
		Me.CheckBox_AutoPlay.UseVisualStyleBackColor = True
		' 
		' CheckBox_CustomDisplaySpeed
		' 
		Me.CheckBox_CustomDisplaySpeed.AutoSize = True
		Me.CheckBox_CustomDisplaySpeed.Location = New Point(327, 44)
		Me.CheckBox_CustomDisplaySpeed.Margin = New Padding(4, 3, 4, 3)
		Me.CheckBox_CustomDisplaySpeed.Name = "CheckBox_CustomDisplaySpeed"
		Me.CheckBox_CustomDisplaySpeed.Size = New Size(253, 19)
		Me.CheckBox_CustomDisplaySpeed.TabIndex = 2
		Me.CheckBox_CustomDisplaySpeed.Text = "Benutzerdefinierte Anzeigegeschwindigkeit"
		Me.CheckBox_CustomDisplaySpeed.UseVisualStyleBackColor = True
		' 
		' NumericUpDown_CustomDisplaySpeed
		' 
		Me.NumericUpDown_CustomDisplaySpeed.Location = New Point(538, 187)
		Me.NumericUpDown_CustomDisplaySpeed.Margin = New Padding(4, 3, 4, 3)
		Me.NumericUpDown_CustomDisplaySpeed.Maximum = New Decimal(New Integer() {50, 0, 0, 0})
		Me.NumericUpDown_CustomDisplaySpeed.Name = "NumericUpDown_CustomDisplaySpeed"
		Me.NumericUpDown_CustomDisplaySpeed.Size = New Size(55, 23)
		Me.NumericUpDown_CustomDisplaySpeed.TabIndex = 3
		Me.NumericUpDown_CustomDisplaySpeed.Value = New Decimal(New Integer() {1, 0, 0, 0})
		' 
		' Label_Animation
		' 
		Me.Label_Animation.BorderStyle = BorderStyle.FixedSingle
		Me.Label_Animation.Location = New Point(14, 297)
		Me.Label_Animation.Margin = New Padding(4, 0, 4, 0)
		Me.Label_Animation.Name = "Label_Animation"
		Me.Label_Animation.Size = New Size(578, 18)
		Me.Label_Animation.TabIndex = 4
		' 
		' Button_Back
		' 
		Me.Button_Back.Image = CType(resources.GetObject("Button_Back.Image"), Image)
		Me.Button_Back.Location = New Point(14, 329)
		Me.Button_Back.Margin = New Padding(4, 3, 4, 3)
		Me.Button_Back.Name = "Button_Back"
		Me.Button_Back.Size = New Size(50, 28)
		Me.Button_Back.TabIndex = 5
		Me.Button_Back.UseVisualStyleBackColor = True
		' 
		' Button_Forward
		' 
		Me.Button_Forward.Image = CType(resources.GetObject("Button_Forward.Image"), Image)
		Me.Button_Forward.Location = New Point(71, 329)
		Me.Button_Forward.Margin = New Padding(4, 3, 4, 3)
		Me.Button_Forward.Name = "Button_Forward"
		Me.Button_Forward.Size = New Size(50, 28)
		Me.Button_Forward.TabIndex = 6
		Me.Button_Forward.UseVisualStyleBackColor = True
		' 
		' NumericUpDown_ZoomFactor
		' 
		Me.NumericUpDown_ZoomFactor.Location = New Point(327, 258)
		Me.NumericUpDown_ZoomFactor.Margin = New Padding(4, 3, 4, 3)
		Me.NumericUpDown_ZoomFactor.Name = "NumericUpDown_ZoomFactor"
		Me.NumericUpDown_ZoomFactor.Size = New Size(55, 23)
		Me.NumericUpDown_ZoomFactor.TabIndex = 7
		' 
		' ComboBox_SizeMode
		' 
		Me.ComboBox_SizeMode.FormattingEnabled = True
		Me.ComboBox_SizeMode.Items.AddRange(New Object() {"normale Anzeige", "zentrierte Anzeige", "gezoomte Anzeige", "ausgefüllte Anzeige"})
		Me.ComboBox_SizeMode.Location = New Point(434, 220)
		Me.ComboBox_SizeMode.Margin = New Padding(4, 3, 4, 3)
		Me.ComboBox_SizeMode.Name = "ComboBox_SizeMode"
		Me.ComboBox_SizeMode.Size = New Size(158, 23)
		Me.ComboBox_SizeMode.TabIndex = 8
		' 
		' Label_FramesPerSecound
		' 
		Me.Label_FramesPerSecound.AutoSize = True
		Me.Label_FramesPerSecound.Location = New Point(323, 189)
		Me.Label_FramesPerSecound.Margin = New Padding(4, 0, 4, 0)
		Me.Label_FramesPerSecound.Name = "Label_FramesPerSecound"
		Me.Label_FramesPerSecound.Size = New Size(177, 15)
		Me.Label_FramesPerSecound.TabIndex = 9
		Me.Label_FramesPerSecound.Text = "Geschwindigkeit Bilder/Sekunde"
		' 
		' Label_Zoomfaktor
		' 
		Me.Label_Zoomfaktor.AutoSize = True
		Me.Label_Zoomfaktor.Location = New Point(388, 261)
		Me.Label_Zoomfaktor.Margin = New Padding(4, 0, 4, 0)
		Me.Label_Zoomfaktor.Name = "Label_Zoomfaktor"
		Me.Label_Zoomfaktor.Size = New Size(126, 15)
		Me.Label_Zoomfaktor.TabIndex = 10
		Me.Label_Zoomfaktor.Text = "% ausgefülltes Control"
		' 
		' Button_StartAnimation
		' 
		Me.Button_StartAnimation.Image = CType(resources.GetObject("Button_StartAnimation.Image"), Image)
		Me.Button_StartAnimation.Location = New Point(128, 329)
		Me.Button_StartAnimation.Margin = New Padding(4, 3, 4, 3)
		Me.Button_StartAnimation.Name = "Button_StartAnimation"
		Me.Button_StartAnimation.Size = New Size(50, 28)
		Me.Button_StartAnimation.TabIndex = 11
		Me.Button_StartAnimation.UseVisualStyleBackColor = True
		' 
		' Button_StopAnimation
		' 
		Me.Button_StopAnimation.Image = CType(resources.GetObject("Button_StopAnimation.Image"), Image)
		Me.Button_StopAnimation.Location = New Point(300, 329)
		Me.Button_StopAnimation.Margin = New Padding(4, 3, 4, 3)
		Me.Button_StopAnimation.Name = "Button_StopAnimation"
		Me.Button_StopAnimation.Size = New Size(50, 28)
		Me.Button_StopAnimation.TabIndex = 12
		Me.Button_StopAnimation.UseVisualStyleBackColor = True
		' 
		' CheckBox_AdaptiveTiming
		' 
		Me.CheckBox_AdaptiveTiming.AutoSize = True
		Me.CheckBox_AdaptiveTiming.Location = New Point(327, 70)
		Me.CheckBox_AdaptiveTiming.Margin = New Padding(4, 3, 4, 3)
		Me.CheckBox_AdaptiveTiming.Name = "CheckBox_AdaptiveTiming"
		Me.CheckBox_AdaptiveTiming.Size = New Size(113, 19)
		Me.CheckBox_AdaptiveTiming.TabIndex = 13
		Me.CheckBox_AdaptiveTiming.Text = "Adaptive Timing"
		Me.CheckBox_AdaptiveTiming.UseVisualStyleBackColor = True
		' 
		' Label_SizeMode
		' 
		Me.Label_SizeMode.AutoSize = True
		Me.Label_SizeMode.Location = New Point(323, 224)
		Me.Label_SizeMode.Margin = New Padding(4, 0, 4, 0)
		Me.Label_SizeMode.Name = "Label_SizeMode"
		Me.Label_SizeMode.Size = New Size(86, 15)
		Me.Label_SizeMode.TabIndex = 14
		Me.Label_SizeMode.Text = "Anzeigemodus"
		' 
		' Label_ScalingQualityPreset
		' 
		Me.Label_ScalingQualityPreset.AutoSize = True
		Me.Label_ScalingQualityPreset.Location = New Point(323, 157)
		Me.Label_ScalingQualityPreset.Margin = New Padding(4, 0, 4, 0)
		Me.Label_ScalingQualityPreset.Name = "Label_ScalingQualityPreset"
		Me.Label_ScalingQualityPreset.Size = New Size(89, 15)
		Me.Label_ScalingQualityPreset.TabIndex = 15
		Me.Label_ScalingQualityPreset.Text = "Anzeigequalität"
		' 
		' ComboBox_ScalingQualityPreset
		' 
		Me.ComboBox_ScalingQualityPreset.FormattingEnabled = True
		Me.ComboBox_ScalingQualityPreset.Items.AddRange(New Object() {"Foto", "Pixel Art"})
		Me.ComboBox_ScalingQualityPreset.Location = New Point(446, 153)
		Me.ComboBox_ScalingQualityPreset.Margin = New Padding(4, 3, 4, 3)
		Me.ComboBox_ScalingQualityPreset.Name = "ComboBox_ScalingQualityPreset"
		Me.ComboBox_ScalingQualityPreset.Size = New Size(146, 23)
		Me.ComboBox_ScalingQualityPreset.TabIndex = 16
		' 
		' Label_EventMessage
		' 
		Me.Label_EventMessage.BorderStyle = BorderStyle.Fixed3D
		Me.Label_EventMessage.Location = New Point(14, 370)
		Me.Label_EventMessage.Margin = New Padding(4, 0, 4, 0)
		Me.Label_EventMessage.Name = "Label_EventMessage"
		Me.Label_EventMessage.Size = New Size(579, 180)
		Me.Label_EventMessage.TabIndex = 17
		' 
		' Button_Pause
		' 
		Me.Button_Pause.Image = My.Resources.Resources.AniGif_Pause
		Me.Button_Pause.Location = New Point(186, 329)
		Me.Button_Pause.Margin = New Padding(4, 3, 4, 3)
		Me.Button_Pause.Name = "Button_Pause"
		Me.Button_Pause.Size = New Size(50, 28)
		Me.Button_Pause.TabIndex = 18
		Me.Button_Pause.UseVisualStyleBackColor = True
		' 
		' Button_Resume
		' 
		Me.Button_Resume.Image = My.Resources.Resources.AniGif_Resume
		Me.Button_Resume.Location = New Point(243, 329)
		Me.Button_Resume.Margin = New Padding(4, 3, 4, 3)
		Me.Button_Resume.Name = "Button_Resume"
		Me.Button_Resume.Size = New Size(50, 28)
		Me.Button_Resume.TabIndex = 19
		Me.Button_Resume.UseVisualStyleBackColor = True
		' 
		' CheckBox_Diagnostics
		' 
		Me.CheckBox_Diagnostics.AutoSize = True
		Me.CheckBox_Diagnostics.Location = New Point(327, 97)
		Me.CheckBox_Diagnostics.Margin = New Padding(4, 3, 4, 3)
		Me.CheckBox_Diagnostics.Name = "CheckBox_Diagnostics"
		Me.CheckBox_Diagnostics.Size = New Size(112, 19)
		Me.CheckBox_Diagnostics.TabIndex = 20
		Me.CheckBox_Diagnostics.Text = "Diagnosemodus"
		Me.CheckBox_Diagnostics.UseVisualStyleBackColor = True
		' 
		' CheckBox_PartialFrameInvalidation
		' 
		Me.CheckBox_PartialFrameInvalidation.AutoSize = True
		Me.CheckBox_PartialFrameInvalidation.Location = New Point(327, 123)
		Me.CheckBox_PartialFrameInvalidation.Margin = New Padding(4, 3, 4, 3)
		Me.CheckBox_PartialFrameInvalidation.Name = "CheckBox_PartialFrameInvalidation"
		Me.CheckBox_PartialFrameInvalidation.Size = New Size(117, 19)
		Me.CheckBox_PartialFrameInvalidation.TabIndex = 21
		Me.CheckBox_PartialFrameInvalidation.Text = "Teilaktualisierung"
		Me.CheckBox_PartialFrameInvalidation.UseVisualStyleBackColor = True
		' 
		' Button_Diagnostics
		' 
		Me.Button_Diagnostics.Image = My.Resources.Resources.AniGif_Diagnostics
		Me.Button_Diagnostics.Location = New Point(355, 329)
		Me.Button_Diagnostics.Margin = New Padding(4, 3, 4, 3)
		Me.Button_Diagnostics.Name = "Button_Diagnostics"
		Me.Button_Diagnostics.Size = New Size(50, 28)
		Me.Button_Diagnostics.TabIndex = 22
		Me.Button_Diagnostics.UseVisualStyleBackColor = True
		' 
		' AniGif
		' 
		Me.AniGif.BorderStyle = BorderStyle.FixedSingle
		Me.AniGif.FramesPerSecond = New Decimal(New Integer() {10, 0, 0, 0})
		Me.AniGif.Gif = CType(resources.GetObject("AniGif.Gif"), Bitmap)
		Me.AniGif.Location = New Point(14, 14)
		Me.AniGif.Margin = New Padding(5, 3, 5, 3)
		Me.AniGif.Name = "AniGif"
		Me.AniGif.Padding = New Padding(0)
		Me.AniGif.Size = New Size(288, 267)
		Me.AniGif.TabIndex = 0
		Me.AniGif.ZoomFactor = New Decimal(New Integer() {50, 0, 0, 0})
		' 
		' Button_OpenFile
		' 
		Me.Button_OpenFile.Image = My.Resources.Resources.AniGif_OpenFile
		Me.Button_OpenFile.Location = New Point(412, 329)
		Me.Button_OpenFile.Margin = New Padding(4, 3, 4, 3)
		Me.Button_OpenFile.Name = "Button_OpenFile"
		Me.Button_OpenFile.Size = New Size(50, 28)
		Me.Button_OpenFile.TabIndex = 23
		Me.Button_OpenFile.UseVisualStyleBackColor = True
		' 
		' FormAniGif
		' 
		Me.AutoScaleDimensions = New SizeF(7F, 15F)
		Me.AutoScaleMode = AutoScaleMode.Font
		Me.ClientSize = New Size(606, 561)
		Me.Controls.Add(Me.Button_OpenFile)
		Me.Controls.Add(Me.Button_Diagnostics)
		Me.Controls.Add(Me.CheckBox_PartialFrameInvalidation)
		Me.Controls.Add(Me.CheckBox_Diagnostics)
		Me.Controls.Add(Me.Button_Resume)
		Me.Controls.Add(Me.Button_Pause)
		Me.Controls.Add(Me.Label_EventMessage)
		Me.Controls.Add(Me.ComboBox_ScalingQualityPreset)
		Me.Controls.Add(Me.Label_ScalingQualityPreset)
		Me.Controls.Add(Me.Label_SizeMode)
		Me.Controls.Add(Me.CheckBox_AdaptiveTiming)
		Me.Controls.Add(Me.Button_StopAnimation)
		Me.Controls.Add(Me.Button_StartAnimation)
		Me.Controls.Add(Me.Label_Zoomfaktor)
		Me.Controls.Add(Me.Label_FramesPerSecound)
		Me.Controls.Add(Me.ComboBox_SizeMode)
		Me.Controls.Add(Me.NumericUpDown_ZoomFactor)
		Me.Controls.Add(Me.Button_Forward)
		Me.Controls.Add(Me.Button_Back)
		Me.Controls.Add(Me.Label_Animation)
		Me.Controls.Add(Me.NumericUpDown_CustomDisplaySpeed)
		Me.Controls.Add(Me.CheckBox_CustomDisplaySpeed)
		Me.Controls.Add(Me.CheckBox_AutoPlay)
		Me.Controls.Add(Me.AniGif)
		Me.FormBorderStyle = FormBorderStyle.FixedDialog
		Me.Margin = New Padding(4, 3, 4, 3)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FormAniGif"
		Me.StartPosition = FormStartPosition.CenterParent
		Me.Text = "AniGif Demo"
		CType(Me.NumericUpDown_CustomDisplaySpeed, ComponentModel.ISupportInitialize).EndInit()
		CType(Me.NumericUpDown_ZoomFactor, ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub
	Private WithEvents AniGif As SchlumpfSoft.ControlsNET.AniGifControl.AniGif
    Private WithEvents CheckBox_AutoPlay As CheckBox
    Private WithEvents CheckBox_CustomDisplaySpeed As CheckBox
    Private WithEvents NumericUpDown_CustomDisplaySpeed As NumericUpDown
    Private WithEvents Label_Animation As Label
    Private WithEvents Button_Back As Button
    Private WithEvents Button_Forward As Button
    Private WithEvents NumericUpDown_ZoomFactor As NumericUpDown
    Private WithEvents ComboBox_SizeMode As ComboBox
    Private WithEvents Label_FramesPerSecound As Label
    Private WithEvents Label_Zoomfaktor As Label
    Private WithEvents Button_StartAnimation As Button
    Friend WithEvents Button_StopAnimation As Button
    Private WithEvents CheckBox_AdaptiveTiming As CheckBox
    Private WithEvents Label_SizeMode As Label
    Private WithEvents Label_ScalingQualityPreset As Label
    Private WithEvents ComboBox_ScalingQualityPreset As ComboBox
    Private WithEvents Label_EventMessage As Label
    Private WithEvents Button_Pause As Button
    Private WithEvents Button_Resume As Button
    Private WithEvents CheckBox_Diagnostics As CheckBox
    Private WithEvents CheckBox_PartialFrameInvalidation As CheckBox
    Friend WithEvents Button_Diagnostics As Button
    Friend WithEvents Button_OpenFile As Button
End Class
