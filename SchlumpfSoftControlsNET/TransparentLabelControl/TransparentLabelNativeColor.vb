' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelNativeColor.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

	Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

		''' <summary>Beschreibt eine native Direct2D-Farbe mit geraden Alphaanteilen.</summary>
		<StructLayout(LayoutKind.Sequential)>
		Private Structure TransparentLabelNativeColor
			''' <summary>Roter Farbanteil.</summary>
			Public Red As Single
			''' <summary>Grüner Farbanteil.</summary>
			Public Green As Single
			''' <summary>Blauer Farbanteil.</summary>
			Public Blue As Single
			''' <summary>Deckkraft.</summary>
			Public Alpha As Single
		End Structure

	End Class

End Namespace
