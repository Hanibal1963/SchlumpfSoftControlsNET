<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormTransparentLabel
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
		Dim TransparentLabelSegment1 As TransparentLabelSegment = New TransparentLabelSegment()
		Dim TransparentLabelSegment2 As TransparentLabelSegment = New TransparentLabelSegment()
		Dim TransparentLabelSegment3 As TransparentLabelSegment = New TransparentLabelSegment()
		Dim TransparentLabelSegment4 As TransparentLabelSegment = New TransparentLabelSegment()
		Dim TransparentLabelSegment5 As TransparentLabelSegment = New TransparentLabelSegment()
		Dim TransparentLabelSegment6 As TransparentLabelSegment = New TransparentLabelSegment()
		Dim TransparentLabelSegment7 As TransparentLabelSegment = New TransparentLabelSegment()
		Dim TransparentLabelSegment8 As TransparentLabelSegment = New TransparentLabelSegment()
		Dim TransparentLabelSegment9 As TransparentLabelSegment = New TransparentLabelSegment()
		Me.PictureBox = New PictureBox()
		Me.TransparentLabel = New TransparentLabel()
		CType(Me.PictureBox, ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		' 
		' PictureBox
		' 
		Me.PictureBox.Image = My.Resources.Resources.PapaSchlumpf1
		Me.PictureBox.Location = New Point(61, 44)
		Me.PictureBox.Margin = New Padding(4, 3, 4, 3)
		Me.PictureBox.Name = "PictureBox"
		Me.PictureBox.Size = New Size(161, 162)
		Me.PictureBox.SizeMode = PictureBoxSizeMode.StretchImage
		Me.PictureBox.TabIndex = 1
		Me.PictureBox.TabStop = False
		' 
		' TransparentLabel
		' 
		Me.TransparentLabel.AccessibleRole = AccessibleRole.StaticText
		Me.TransparentLabel.AutoFitMode = AutoFitMode.Wrap
		Me.TransparentLabel.Font = New Font("Microsoft Sans Serif", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
		Me.TransparentLabel.Location = New Point(48, 83)
		Me.TransparentLabel.Margin = New Padding(4, 3, 4, 3)
		Me.TransparentLabel.Name = "TransparentLabel"
		TransparentLabelSegment1.ForeColor = Color.Black
		TransparentLabelSegment1.Style = FontStyle.Bold
		TransparentLabelSegment1.Text = "Dieser"
		TransparentLabelSegment2.ForeColor = Color.Black
		TransparentLabelSegment2.Text = " "
		TransparentLabelSegment3.ForeColor = Color.FromArgb(CByte(255), CByte(128), CByte(64))
		TransparentLabelSegment3.Style = FontStyle.Italic
		TransparentLabelSegment3.Text = "Text" & vbLf
		TransparentLabelSegment4.ForeColor = Color.Blue
		TransparentLabelSegment4.Text = "überlagert"
		TransparentLabelSegment5.ForeColor = Color.Black
		TransparentLabelSegment5.Text = " "
		TransparentLabelSegment6.ForeColor = Color.Green
		TransparentLabelSegment6.Style = FontStyle.Bold
		TransparentLabelSegment6.Text = "das" & vbLf
		TransparentLabelSegment7.ForeColor = Color.Red
		TransparentLabelSegment7.Style = FontStyle.Italic
		TransparentLabelSegment7.Text = "darunterliegende"
		TransparentLabelSegment8.ForeColor = Color.Black
		TransparentLabelSegment8.Text = " "
		TransparentLabelSegment9.ForeColor = Color.Gray
		TransparentLabelSegment9.Style = FontStyle.Underline
		TransparentLabelSegment9.Text = "Bild"
		Me.TransparentLabel.Segments.Add(TransparentLabelSegment1)
		Me.TransparentLabel.Segments.Add(TransparentLabelSegment2)
		Me.TransparentLabel.Segments.Add(TransparentLabelSegment3)
		Me.TransparentLabel.Segments.Add(TransparentLabelSegment4)
		Me.TransparentLabel.Segments.Add(TransparentLabelSegment5)
		Me.TransparentLabel.Segments.Add(TransparentLabelSegment6)
		Me.TransparentLabel.Segments.Add(TransparentLabelSegment7)
		Me.TransparentLabel.Segments.Add(TransparentLabelSegment8)
		Me.TransparentLabel.Segments.Add(TransparentLabelSegment9)
		Me.TransparentLabel.Size = New Size(228, 139)
		Me.TransparentLabel.TabIndex = 2
		Me.TransparentLabel.TabStop = False
		' 
		' FormTransparentLabel
		' 
		Me.AutoScaleDimensions = New SizeF(7F, 15F)
		Me.AutoScaleMode = AutoScaleMode.Font
		Me.BackColor = SystemColors.Control
		Me.ClientSize = New Size(327, 287)
		Me.Controls.Add(Me.TransparentLabel)
		Me.Controls.Add(Me.PictureBox)
		Me.FormBorderStyle = FormBorderStyle.FixedDialog
		Me.Margin = New Padding(4, 3, 4, 3)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FormTransparentLabel"
		Me.StartPosition = FormStartPosition.CenterParent
		Me.Text = "TransparentLabel Demo"
		CType(Me.PictureBox, ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Private WithEvents PictureBox As PictureBox
	Private WithEvents TransparentLabel As TransparentLabel
End Class
