' --------------------------------------------------------------------------------------------------------
' Datei: NotifyFormPosition.vb
' Author: Andreas Sauer
' Datum: 21.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System

Namespace NotifyFormControl

    ''' <summary>Definiert die Ecke der Arbeitsfläche, an der ein Benachrichtigungsfenster platziert wird.</summary>
    Public Enum NotifyFormPosition As Int32

        ''' <summary>Platziert das Fenster oben links und stapelt weitere Fenster nach unten.</summary>
        TopLeft = 0

        ''' <summary>Platziert das Fenster oben rechts und stapelt weitere Fenster nach unten.</summary>
        TopRight = 1

        ''' <summary>Platziert das Fenster unten links und stapelt weitere Fenster nach oben.</summary>
        BottomLeft = 2

        ''' <summary>Platziert das Fenster unten rechts und stapelt weitere Fenster nach oben.</summary>
        BottomRight = 3

    End Enum

End Namespace
