' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelCreateTextFormatDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    Partial Friend NotInheritable Class TransparentLabelDirectWriteTextLayout

        ''' <summary>Erstellt ein natives DirectWrite-Textformat.</summary>
        ''' <param name="factory">Die native DirectWrite-Factory.</param>
        ''' <param name="fontFamily">Name der Schriftfamilie.</param>
        ''' <param name="fontCollection">Optionale Schriftsammlung.</param>
        ''' <param name="weight">Native Schriftstärke.</param>
        ''' <param name="style">Nativer Schriftstil.</param>
        ''' <param name="stretch">Native Schriftbreite.</param>
        ''' <param name="fontSize">Schriftgröße in geräteunabhängigen Pixeln.</param>
        ''' <param name="locale">Gebietsschema des Textformats.</param>
        ''' <param name="format">Empfängt das freizugebende Format.</param>
        ''' <returns>Das native HRESULT.</returns>
        <UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet:=CharSet.Unicode)>
        Private Delegate Function TransparentLabelCreateTextFormatDelegate(factory As SafeHandle, <MarshalAs(UnmanagedType.LPWStr)> fontFamily As String, fontCollection As IntPtr, weight As Int32, style As Int32, stretch As Int32, fontSize As Single, <MarshalAs(UnmanagedType.LPWStr)> locale As String, <Out> ByRef format As TransparentLabelSafeDirectWriteTextHandle) As Int32

    End Class

End Namespace
