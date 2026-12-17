' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSetTextAntialiasModeDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

	Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

		''' <summary>Legt das Antialiasingverfahren des Zeichenziels fest.</summary>
		''' <param name="target">Das native Zeichenziel.</param>
		''' <param name="mode">Das native Antialiasingverfahren.</param>
		<UnmanagedFunctionPointer(CallingConvention.StdCall)>
		Private Delegate Sub TransparentLabelSetTextAntialiasModeDelegate(target As SafeHandle, mode As Int32)

	End Class

End Namespace
