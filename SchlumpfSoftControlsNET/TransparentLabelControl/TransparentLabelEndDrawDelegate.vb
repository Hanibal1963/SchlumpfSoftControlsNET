' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelEndDrawDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

	Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

		''' <summary>Beendet den Zeichenvorgang und liefert dessen Ergebnis.</summary>
		''' <param name="target">Das native Zeichenziel.</param>
		''' <param name="tag1">Optionaler Zeiger auf das erste Fehler-Tag.</param>
		''' <param name="tag2">Optionaler Zeiger auf das zweite Fehler-Tag.</param>
		''' <returns>Das native HRESULT des Zeichenvorgangs.</returns>
		<UnmanagedFunctionPointer(CallingConvention.StdCall)>
		Private Delegate Function TransparentLabelEndDrawDelegate(target As SafeHandle, tag1 As IntPtr, tag2 As IntPtr) As Int32

	End Class

End Namespace
