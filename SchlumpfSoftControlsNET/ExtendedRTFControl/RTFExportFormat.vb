' --------------------------------------------------------------------------------------------------------
' Datei: RTFExportFormat.vb
' Author: Andreas Sauer
' Datum: 12.12.2026
' --------------------------------------------------------------------------------------------------------

Namespace ExtendedRTFControl

    ''' <summary>Zielformat für den Export eines vollständigen RTF-Dokuments.</summary>
    Public Enum RTFExportFormat

        ''' <summary>Unformatierter Text ohne eingebettete Bilder.</summary>
        PlainText

        ''' <summary>HTML mit eingebetteten Bildern.</summary>
        Html

        ''' <summary>Markdown mit einem HTML-Block zur Erhaltung der Formatierung.</summary>
        Markdown

    End Enum

End Namespace