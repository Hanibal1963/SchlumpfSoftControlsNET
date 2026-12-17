' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelCreateEllipsisDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    Partial Friend NotInheritable Class TransparentLabelDirectWriteTextLayout

        ''' <summary>Erstellt ein natives Auslassungszeichen für das Textformat.</summary>
        ''' <param name="factory">Die native DirectWrite-Factory.</param>
        ''' <param name="format">Das zugehörige Textformat.</param>
        ''' <param name="sign">Empfängt das freizugebende Auslassungszeichen.</param>
        ''' <returns>Das native HRESULT.</returns>
        <UnmanagedFunctionPointer(CallingConvention.StdCall)>
        Private Delegate Function TransparentLabelCreateEllipsisDelegate(factory As SafeHandle, format As SafeHandle, <Out> ByRef sign As TransparentLabelSafeDirectWriteTextHandle) As Int32

    End Class

End Namespace
