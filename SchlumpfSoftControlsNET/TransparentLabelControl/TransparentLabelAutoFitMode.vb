' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelAutoFitMode.vb
' Author: Andreas Sauer
' Datum: 18.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System

Namespace TransparentLabelControl

	''' <summary>Legt fest, wie ein TransparentLabel seinen Text an den verfügbaren Bereich anpasst.</summary>
	Public Enum AutoFitMode

		''' <summary>Verwendet die bestehenden AutoSize- und AutoEllipsis-Eigenschaften.</summary>
		None = 0

		''' <summary>Verwendet die bevorzugte Textgröße als Inhaltsgröße.</summary>
		AutoSize = 1

		''' <summary>Bricht Text an der verfügbaren Breite um.</summary>
		Wrap = 2

		''' <summary>Kürzt überlaufenden Text mit einem Auslassungszeichen.</summary>
		Ellipsis = 3

		''' <summary>Passt die Schriftgröße innerhalb des verfügbaren Bereichs an.</summary>
		ScaleToBounds = 4

	End Enum

End Namespace
