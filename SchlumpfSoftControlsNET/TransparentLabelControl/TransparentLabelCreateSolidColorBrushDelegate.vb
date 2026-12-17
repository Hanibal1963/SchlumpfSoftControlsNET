' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelCreateSolidColorBrushDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

	Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

		''' <summary>Erstellt einen einfarbigen Direct2D-Pinsel.</summary>
		''' <param name="target">Das native Zeichenziel.</param>
		''' <param name="color">Die Farbe des Pinsels.</param>
		''' <param name="properties">Optionale Pinseleigenschaften.</param>
		''' <param name="brush">Empfängt den freizugebenden Pinsel.</param>
		''' <returns>Das native HRESULT.</returns>
		<UnmanagedFunctionPointer(CallingConvention.StdCall)>
		Private Delegate Function TransparentLabelCreateSolidColorBrushDelegate(target As SafeHandle, ByRef color As TransparentLabelNativeColor, properties As IntPtr, <Out> ByRef brush As TransparentLabelSafeDirect2DHandle) As Int32

	End Class

End Namespace
