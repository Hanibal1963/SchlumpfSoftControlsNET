' --------------------------------------------------------------------------------------------------------
' Datei: ParagraphFormat.vb
' Author: Andreas Sauer
' Datum: 12.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace ExtendedRTFControl

    ''' <summary>Relevante Felder der nativen PARAFORMAT-Struktur.</summary>
    <StructLayout(LayoutKind.Explicit, Size:=156)>
    Friend Structure ParagraphFormat

        ''' <summary>Größe der nativen Struktur in Byte.</summary>
        <FieldOffset(0)> Public Size As Int32

        ''' <summary>Kennzeichnet die in der Auswahl einheitlichen Absatzattribute.</summary>
        <FieldOffset(4)> Public Mask As Int32

    End Structure

End Namespace