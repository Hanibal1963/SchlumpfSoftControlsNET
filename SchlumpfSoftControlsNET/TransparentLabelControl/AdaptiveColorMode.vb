' --------------------------------------------------------------------------------------------------------
' Datei: AdaptiveColorMode.vb
' Author: Andreas Sauer
' Datum: 18.12.2026
' --------------------------------------------------------------------------------------------------------

Namespace TransparentLabelControl

    ''' <summary>Legt fest, ob die Textfarbe aus dem verfügbaren Parent-Hintergrund abgeleitet wird.</summary>
    Public Enum AdaptiveColorMode
        ''' <summary>Verwendet unverändert ForeColor.</summary>
        None = 0
        ''' <summary>Wählt anhand der Parent-Helligkeit eine kontrastreiche Vordergrundfarbe.</summary>
        BackgroundContrast = 1
    End Enum

End Namespace
