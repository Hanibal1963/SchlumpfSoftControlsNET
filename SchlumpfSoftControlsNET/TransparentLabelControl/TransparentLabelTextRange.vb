' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelTextRange.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    Partial Friend NotInheritable Class TransparentLabelDirectWriteTextLayout

        ''' <summary>Beschreibt einen Bereich in UTF-16-Codeeinheiten für DirectWrite.</summary>
        <StructLayout(LayoutKind.Sequential)>
        Private Structure TransparentLabelTextRange
            ''' <summary>Nullbasierter Anfang des Bereichs.</summary>
            Public StartPosition As UInt32
            ''' <summary>Länge des Bereichs.</summary>
            Public Length As UInt32
        End Structure

    End Class

End Namespace
