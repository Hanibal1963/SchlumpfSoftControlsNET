' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelGetMetricsDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    Partial Friend NotInheritable Class TransparentLabelDirectWriteTextLayout

        ''' <summary>Liest die Metriken des nativen Layouts.</summary>
        ''' <param name="layout">Das native Textlayout.</param>
        ''' <param name="metrics">Empfängt die Textmetriken.</param>
        ''' <returns>Das native HRESULT.</returns>
        <UnmanagedFunctionPointer(CallingConvention.StdCall)>
        Private Delegate Function TransparentLabelGetMetricsDelegate(layout As SafeHandle, <Out> ByRef metrics As TransparentLabelDirectWriteTextMetrics) As Int32

    End Class

End Namespace
