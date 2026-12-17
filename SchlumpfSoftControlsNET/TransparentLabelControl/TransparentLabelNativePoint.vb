' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelNativePoint.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

	Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

		''' <summary>Beschreibt eine native Position in geräteunabhängigen Pixeln.</summary>
		<StructLayout(LayoutKind.Sequential)>
		Private Structure TransparentLabelNativePoint

			''' <summary>Horizontale Position.</summary>
			Public X As Single

			''' <summary>Vertikale Position.</summary>
			Public Y As Single

		End Structure

	End Class

End Namespace
