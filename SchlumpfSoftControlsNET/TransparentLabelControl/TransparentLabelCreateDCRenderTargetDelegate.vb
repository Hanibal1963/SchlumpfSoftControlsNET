' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelCreateDCRenderTargetDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

	Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

		''' <summary>Erstellt ein Direct2D-Zeichenziel für GDI.</summary>
		''' <param name="factory">Die native Direct2D-Factory.</param>
		''' <param name="properties">Die Eigenschaften des Zeichenziels.</param>
		''' <param name="target">Empfängt das freizugebende Zeichenziel.</param>
		''' <returns>Das native HRESULT.</returns>
		<UnmanagedFunctionPointer(CallingConvention.StdCall)>
		Private Delegate Function TransparentLabelCreateDCRenderTargetDelegate(factory As SafeHandle, ByRef properties As TransparentLabelRenderTargetProperties, <Out> ByRef target As TransparentLabelSafeDirect2DHandle) As Int32

	End Class

End Namespace
