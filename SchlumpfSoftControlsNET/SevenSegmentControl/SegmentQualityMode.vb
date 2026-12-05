' --------------------------------------------------------------------------------------------------------
' Datei: SegmentQualityMode.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.ComponentModel

Namespace SevenSegmentControl

    ''' <summary>Legt das Verhältnis zwischen Zeichengeschwindigkeit und Kantenglättung fest.</summary>
    ''' <remarks>Die Einstellung wird von Einzel- und Mehrfachanzeigen verwendet.</remarks>
    Public Enum SegmentQualityMode

        ''' <summary>Zeichnet ohne Kantenglättung und bevorzugt Geschwindigkeit.</summary>
        ''' <remarks>Verwendet den schnellen Glättungs- und Pixelversatzmodus.</remarks>
        Performance = 0

        ''' <summary>Zeichnet mit Kantenglättung und dem bisherigen Pixelversatz.</summary>
        ''' <remarks>Verwendet Antialiasing und den Standard-Pixelversatz.</remarks>
        HighQuality = 1

    End Enum

    ''' <summary>Prüft Qualitätswerte einheitlich für Einzel- und Mehrfachanzeigen.</summary>
    ''' <remarks>Nur die definierten Qualitätsmodi werden akzeptiert.</remarks>
    Friend Module SegmentQualitySettings

        ''' <summary>Lehnt nicht unterstützte Qualitätswerte ab.</summary>
        ''' <remarks>Akzeptiert ausschließlich Performance und HighQuality.</remarks>
        ''' <param name="value">Der zu prüfende Qualitätswert.</param>
        ''' <exception cref="InvalidEnumArgumentException">Wenn der Wert kein unterstützter Qualitätsmodus ist.</exception>
        Friend Sub ValidateQualityMode(value As SegmentQualityMode)
            If value <> SegmentQualityMode.Performance AndAlso value <> SegmentQualityMode.HighQuality Then
                Throw New InvalidEnumArgumentException(NameOf(value), CInt(value), GetType(SegmentQualityMode))
            End If
        End Sub

    End Module

End Namespace