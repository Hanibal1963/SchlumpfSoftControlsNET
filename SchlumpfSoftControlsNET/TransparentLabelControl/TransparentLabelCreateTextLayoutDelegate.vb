' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelCreateTextLayoutDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    Partial Friend NotInheritable Class TransparentLabelDirectWriteTextLayout

        ''' <summary>Erstellt das native Layout für einen unveränderlichen Text.</summary>
        ''' <param name="factory">Die native DirectWrite-Factory.</param>
        ''' <param name="text">Der unveränderliche Layouttext.</param>
        ''' <param name="length">Die Textlänge in UTF-16-Codeeinheiten.</param>
        ''' <param name="format">Das native Basisformat.</param>
        ''' <param name="width">Breite des Layoutbereichs.</param>
        ''' <param name="height">Höhe des Layoutbereichs.</param>
        ''' <param name="layout">Empfängt das freizugebende Layout.</param>
        ''' <returns>Das native HRESULT.</returns>
        <UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet:=CharSet.Unicode)>
        Private Delegate Function TransparentLabelCreateTextLayoutDelegate(factory As SafeHandle, <MarshalAs(UnmanagedType.LPWStr)> text As String, length As UInt32, format As SafeHandle, width As Single, height As Single, <Out> ByRef layout As TransparentLabelSafeDirectWriteTextHandle) As Int32

    End Class

End Namespace
