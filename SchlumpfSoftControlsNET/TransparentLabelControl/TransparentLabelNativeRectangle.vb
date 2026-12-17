' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelNativeRectangle.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

	Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

		''' <summary>Beschreibt ein natives Pixelrechteck.</summary>
		<StructLayout(LayoutKind.Sequential)>
		Private Structure TransparentLabelNativeRectangle

			''' <summary>Linke Grenze.</summary>
			Public Left As Int32

			''' <summary>Obere Grenze.</summary>
			Public Top As Int32

			''' <summary>Rechte Grenze.</summary>
			Public Right As Int32

			''' <summary>Untere Grenze.</summary>
			Public Bottom As Int32

		End Structure

	End Class

End Namespace
