' --------------------------------------------------------------------------------------------------------
' Datei: FormTransparentLabel.vb
' Author: Andreas Sauer
' Datum: 09.09.2026
' --------------------------------------------------------------------------------------------------------

Imports SchlumpfSoft.ControlsNET

Public Class FormTransparentLabel

	Public Sub New()
		Me.InitializeComponent()
		Me.TransparentLabel.Segments.Item(1).Text = $"{vbCrLf}"
		Me.TransparentLabel.Segments.Item(3).Text = $"{vbCrLf}"
		Me.TransparentLabel.Segments.Item(5).Text = $"{vbCrLf}"
	End Sub


End Class