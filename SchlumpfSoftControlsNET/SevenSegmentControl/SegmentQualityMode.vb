' --------------------------------------------------------------------------------------------------------
' Datei: SegmentQualityMode.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.ComponentModel

Namespace SevenSegmentControl
    ''' <summary>Legt das Verhältnis zwischen Zeichengeschwindigkeit und Kantenglättung fest.</summary>
    Public Enum SegmentQualityMode
        ''' <summary>Zeichnet ohne Kantenglättung und bevorzugt Geschwindigkeit.</summary>
        Performance = 0
        ''' <summary>Zeichnet mit Kantenglättung und dem bisherigen Pixelversatz.</summary>
        HighQuality = 1
    End Enum

    ''' <summary>Prüft Qualitätswerte einheitlich für Einzel- und Mehrfachanzeigen.</summary>
    Friend Module SegmentQualitySettings
        ''' <summary>Lehnt nicht unterstützte Qualitätswerte ab.</summary>
        ''' <param name="value">Der zu prüfende Qualitätswert.</param>
        ''' <exception cref="InvalidEnumArgumentException">Wenn der Wert kein unterstützter Qualitätsmodus ist.</exception>
        Friend Sub ValidateQualityMode(value As SegmentQualityMode)
            If value <> SegmentQualityMode.Performance AndAlso value <> SegmentQualityMode.HighQuality Then
                Throw New InvalidEnumArgumentException(NameOf(value), CInt(value), GetType(SegmentQualityMode))
            End If
        End Sub
    End Module
End Namespace