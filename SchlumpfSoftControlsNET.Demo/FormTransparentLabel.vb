' --------------------------------------------------------------------------------------------------------
' Datei: FormTransparentLabel.vb
' Author: Andreas Sauer
' Datum: 09.09.2026
' --------------------------------------------------------------------------------------------------------

Imports SchlumpfSoft.ControlsNET

Public Class FormTransparentLabel

	Public Sub New()
		Me.InitializeComponent()
		'Me.TransparentLabel.Segments.Add(New TransparentLabelControl.TransparentLabelSegment With {.Text = "Dieser Text überlagert das" & Environment.NewLine, .Style = Drawing.FontStyle.Bold})
		'Me.TransparentLabel.Segments.Add(New TransparentLabelControl.TransparentLabelSegment With {.Text = "darunterliegende Bild", .ForeColor = Drawing.Color.DarkRed})
		Me.TransparentLabel.Segments.Item(1).Text = $"{vbCrLf}"
		Me.TransparentLabel.Segments.Item(3).Text = $"{vbCrLf}"




	End Sub


End Class