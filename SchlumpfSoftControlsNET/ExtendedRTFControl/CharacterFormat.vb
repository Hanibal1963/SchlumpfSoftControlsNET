' --------------------------------------------------------------------------------------------------------
' Datei: CharacterFormat.vb
' Author: Andreas Sauer
' Datum: 12.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace ExtendedRTFControl

    ''' <summary>Relevante Felder der nativen Unicode-CHARFORMAT-Struktur.</summary>
    <StructLayout(LayoutKind.Explicit, Size:=92)>
    Friend Structure CharacterFormat

        ''' <summary>Größe der nativen Struktur in Byte.</summary>
        <FieldOffset(0)> Public Size As Int32

        ''' <summary>Kennzeichnet die in der Auswahl einheitlichen Attribute.</summary>
        <FieldOffset(4)> Public Mask As Int32

        ''' <summary>Enthält die gesetzten Zeichenattribute.</summary>
        <FieldOffset(8)> Public Effects As Int32

        ''' <summary>Enthält die Schriftgröße in Twips.</summary>
        <FieldOffset(12)> Public Height As Int32

    End Structure

End Namespace