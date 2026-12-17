' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelTrimmingOptions.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    Partial Friend NotInheritable Class TransparentLabelDirectWriteTextLayout

        ''' <summary>Beschreibt die nativen Optionen zum Kürzen überlaufenden Texts.</summary>
        <StructLayout(LayoutKind.Sequential)>
        Private Structure TransparentLabelTrimmingOptions
            ''' <summary>Granularität der Kürzung.</summary>
            Public Granularity As Int32
            ''' <summary>Optionales Trennzeichen.</summary>
            Public Delimiter As UInt32
            ''' <summary>Anzahl der zu erhaltenden Trennzeichen.</summary>
            Public DelimiterCount As UInt32
        End Structure

    End Class

End Namespace
