' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSetFormatOptionDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    Partial Friend NotInheritable Class TransparentLabelDirectWriteTextLayout

        ''' <summary>Ändert eine native Absatzformateigenschaft.</summary>
        ''' <param name="format">Das native Textformat.</param>
        ''' <param name="value">Der native Eigenschaftswert.</param>
        ''' <returns>Das native HRESULT.</returns>
        <UnmanagedFunctionPointer(CallingConvention.StdCall)>
        Private Delegate Function TransparentLabelSetFormatOptionDelegate(format As SafeHandle, value As Int32) As Int32

    End Class

End Namespace
