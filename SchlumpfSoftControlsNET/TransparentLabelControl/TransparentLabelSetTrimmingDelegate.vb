' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSetTrimmingDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    Partial Friend NotInheritable Class TransparentLabelDirectWriteTextLayout

        ''' <summary>Legt das native Kürzungsverfahren und sein Auslassungszeichen fest.</summary>
        ''' <param name="format">Das native Textformat.</param>
        ''' <param name="options">Die Kürzungsoptionen.</param>
        ''' <param name="sign">Das native Auslassungszeichen.</param>
        ''' <returns>Das native HRESULT.</returns>
        <UnmanagedFunctionPointer(CallingConvention.StdCall)>
        Private Delegate Function TransparentLabelSetTrimmingDelegate(format As SafeHandle, ByRef options As TransparentLabelTrimmingOptions, sign As SafeHandle) As Int32

    End Class

End Namespace
