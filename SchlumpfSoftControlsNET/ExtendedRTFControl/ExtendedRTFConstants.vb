' --------------------------------------------------------------------------------------------------------
' Datei: ExtendedRTFConstants.vb
' Author: Andreas Sauer
' Datum: 12.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System

Namespace ExtendedRTFControl

    ''' <summary>Enthält Konstanten für Rich-Edit-Abfragen und die Formatierung von ExtendedRTF.</summary>
    Friend Module ExtendedRTFConstants

        ''' <summary>Aktiviert oder unterdrückt das Neuzeichnen eines Fensters.</summary>
        Friend Const WM_SETREDRAW As Int32 = &HB

        ''' <summary>Ermittelt die Zeichenformatierung der aktuellen Auswahl.</summary>
        Friend Const EM_GETCHARFORMAT As Int32 = &H43A

        ''' <summary>Ermittelt die Absatzformatierung der aktuellen Auswahl.</summary>
        Friend Const EM_GETPARAFORMAT As Int32 = &H43D

        ''' <summary>Fordert die OLE-Schnittstelle des Rich-Edit-Steuerelements an.</summary>
        Friend Const EM_GETOLEINTERFACE As Int32 = &H43C

        ''' <summary>Wählt die aktuelle Auswahl für eine Zeichenformatabfrage.</summary>
        Friend Const SCF_SELECTION As Int32 = 1

        ''' <summary>Kennzeichnet einen einheitlichen linken Absatzeinzug.</summary>
        Friend Const PFM_STARTINDENT As Int32 = 1

        ''' <summary>Kennzeichnet eine einheitliche Schriftgröße.</summary>
        Friend Const CFM_SIZE As Int32 = &H80000000

        ''' <summary>Kennzeichnet eine einheitliche Schriftfamilie.</summary>
        Friend Const CFM_FACE As Int32 = &H20000000

        ''' <summary>Kennzeichnet einen einheitlichen Zeichensatz.</summary>
        Friend Const CFM_CHARSET As Int32 = &H8000000

        ''' <summary>Kennzeichnet die vier von FontStyle unterstützten Stilattribute.</summary>
        Friend Const CFM_FONT_STYLES As Int32 = &HF

        ''' <summary>Legt die kleinste zulässige Schriftgröße fest.</summary>
        ''' <remarks>Kann bei Bedarf angepasst werden.</remarks>
        Public Const MIN_FONT_SIZE As Single = 8.0F

    End Module

End Namespace