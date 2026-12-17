' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelBindDCDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

	Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

		''' <summary>Bindet das Zeichenziel an einen GDI-Gerätekontext.</summary>
		''' <param name="target">Das native Zeichenziel.</param>
		''' <param name="dc">Der GDI-Gerätekontext.</param>
		''' <param name="bounds">Die Grenzen des Zielbereichs.</param>
		''' <returns>Das native HRESULT.</returns>
		<UnmanagedFunctionPointer(CallingConvention.StdCall)>
		Private Delegate Function TransparentLabelBindDCDelegate(target As SafeHandle, dc As IntPtr, ByRef bounds As TransparentLabelNativeRectangle) As Int32

	End Class

End Namespace
