' --------------------------------------------------------------------------------------------------------
' Datei: Settings.vb
' Author: Andreas Sauer
' Datum: 29.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Configuration

Namespace My

    ''' <summary>Erweitert die generierte Einstellungsklasse um Ereignishandler für Änderungen, Laden und Speichern.</summary>
    Partial Friend NotInheritable Class MySettings

        ''' <summary> Initialisiert eine neue Instanz der MySettings-Klasse. </summary>
        Public Sub New()

        End Sub

        ''' <summary>Behandelt Änderungen an Eigenschaften der Einstellungsklasse; derzeit ist keine Aktion vorgesehen.</summary>
        ''' <param name="sender">Die Einstellungsklasse, deren Eigenschaft geändert wurde.</param>
        ''' <param name="e">Die Ereignisdaten mit dem Namen der geänderten Eigenschaft.</param>
        Private Sub MySettings_PropertyChanged(sender As Object, e As PropertyChangedEventArgs) Handles Me.PropertyChanged

        End Sub

        ''' <summary>Behandelt eine bevorstehende Änderung einer Einstellung; derzeit wird die Änderung nicht beeinflusst.</summary>
        ''' <param name="sender">Die Einstellungsklasse, deren Einstellung geändert werden soll.</param>
        ''' <param name="e">Die Ereignisdaten zur vorgesehenen Änderung; darüber kann sie abgebrochen werden.</param>
        Private Sub MySettings_SettingChanging(sender As Object, e As SettingChangingEventArgs) Handles Me.SettingChanging

        End Sub

        ''' <summary>Behandelt das Laden der Einstellungswerte; derzeit ist keine weitere Verarbeitung vorgesehen.</summary>
        ''' <param name="sender">Die Einstellungsklasse, deren Werte geladen wurden.</param>
        ''' <param name="e">Die Ereignisdaten mit dem verwendeten Einstellungsanbieter.</param>
        Private Sub MySettings_SettingsLoaded(sender As Object, e As SettingsLoadedEventArgs) Handles Me.SettingsLoaded

        End Sub

        ''' <summary>Behandelt das bevorstehende Speichern der Einstellungen; derzeit wird das Speichern nicht beeinflusst.</summary>
        ''' <param name="sender">Die Einstellungsklasse, deren Werte gespeichert werden sollen.</param>
        ''' <param name="e">Die Ereignisdaten, über die das Speichern abgebrochen werden kann.</param>
        Private Sub MySettings_SettingsSaving(sender As Object, e As CancelEventArgs) Handles Me.SettingsSaving

        End Sub

        ''' <summary>Führt bei der Finalisierung die Bereinigung der Basisklasse aus.</summary>
        Protected Overrides Sub Finalize()
            MyBase.Finalize()
        End Sub

    End Class

End Namespace
