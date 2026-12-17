' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelDrawTextLayoutDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

	Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

		''' <summary>Zeichnet ein vorhandenes DirectWrite-Textlayout.</summary>
		''' <param name="target">Das native Zeichenziel.</param>
		''' <param name="origin">Der Ursprung des Textlayouts.</param>
		''' <param name="layout">Das zu zeichnende native Textlayout.</param>
		''' <param name="brush">Der Standardpinsel für den Text.</param>
		''' <param name="options">Die nativen Zeichenoptionen.</param>
		<UnmanagedFunctionPointer(CallingConvention.StdCall)>
		Private Delegate Sub TransparentLabelDrawTextLayoutDelegate(target As SafeHandle, origin As TransparentLabelNativePoint, layout As SafeHandle, brush As SafeHandle, options As Int32)

	End Class

End Namespace
