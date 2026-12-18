' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelRotation.vb
' Author: Andreas Sauer
' Datum: 18.12.2026
' --------------------------------------------------------------------------------------------------------

Namespace TransparentLabelControl

	''' <summary>Unterstützte Drehwinkel für Bild und Text eines TransparentLabel.</summary>
	Public Enum TransparentLabelRotation

		''' <summary>Keine Drehung.</summary>
		None = 0

		''' <summary>Drehung im Uhrzeigersinn um 90 Grad.</summary>
		QuarterTurn = 90

		''' <summary>Drehung im Uhrzeigersinn um 180 Grad.</summary>
		HalfTurn = 180

		''' <summary>Drehung im Uhrzeigersinn um 270 Grad.</summary>
		ThreeQuarterTurn = 270

	End Enum

End Namespace
