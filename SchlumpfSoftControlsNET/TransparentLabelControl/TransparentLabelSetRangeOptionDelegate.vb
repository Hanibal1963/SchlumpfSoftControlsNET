' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSetRangeOptionDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    Partial Friend NotInheritable Class TransparentLabelDirectWriteTextLayout

        ''' <summary>Ändert eine Formatierung innerhalb eines Textbereichs.</summary>
        ''' <param name="layout">Das native Textlayout.</param>
        ''' <param name="value">Der native Eigenschaftswert.</param>
        ''' <param name="range">Der zu formatierende UTF-16-Bereich.</param>
        ''' <returns>Das native HRESULT.</returns>
        <UnmanagedFunctionPointer(CallingConvention.StdCall)>
        Private Delegate Function TransparentLabelSetRangeOptionDelegate(layout As SafeHandle, value As Int32, range As TransparentLabelTextRange) As Int32

    End Class

End Namespace
