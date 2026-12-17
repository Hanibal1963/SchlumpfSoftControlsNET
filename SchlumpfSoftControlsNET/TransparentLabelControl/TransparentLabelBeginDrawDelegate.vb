' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelBeginDrawDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

	Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

		''' <summary>Beginnt einen Direct2D-Zeichenvorgang.</summary>
		''' <param name="target">Das native Zeichenziel.</param>
		<UnmanagedFunctionPointer(CallingConvention.StdCall)>
		Private Delegate Sub TransparentLabelBeginDrawDelegate(target As SafeHandle)

	End Class

End Namespace
