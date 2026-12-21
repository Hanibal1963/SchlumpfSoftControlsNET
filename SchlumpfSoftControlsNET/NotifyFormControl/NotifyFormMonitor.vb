' --------------------------------------------------------------------------------------------------------
' Datei: NotifyFormMonitor.vb
' Author: Andreas Sauer
' Datum: 21.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System

Namespace NotifyFormControl

    ''' <summary>Definiert, wie der Zielmonitor eines Benachrichtigungsfensters bestimmt wird.</summary>
    Public Enum NotifyFormMonitor As Int32

        ''' <summary>Verwendet den Monitor, auf dem sich der Mauszeiger beim Aufruf befindet.</summary>
        Mouse = 0

        ''' <summary>Verwendet den primären Monitor.</summary>
        Primary = 1

        ''' <summary>Verwendet den Monitor, dessen Gerätename in <see cref="NotifyForm.MonitorName"/> angegeben ist.</summary>
        Named = 2

    End Enum

End Namespace
