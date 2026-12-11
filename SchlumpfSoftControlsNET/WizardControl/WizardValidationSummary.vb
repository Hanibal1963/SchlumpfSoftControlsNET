' --------------------------------------------------------------------------------------------------------
' Datei: WizardValidationSummary.vb
' Author: Andreas Sauer
' Datum: 06.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows.Forms

Namespace WizardControl

    ''' <summary>Verwaltet optionale Feldfehler einer Assistentenseite unabhängig von deren Navigation.</summary>
    ''' <remarks>Der Aufrufer verwendet höchstens eine Instanz pro Seite auf dem UI-Thread und gibt sie frei. Beim Freigeben der Seite wird sie ebenfalls freigegeben. Abgetrennte Felder verlieren ihre Fehler; Momentaufnahmen behalten ihre Referenzen.</remarks>
    Public NotInheritable Class WizardValidationSummary

        Implements IDisposable

#Region "Variablen"

        ''' <summary>Seite, deren Steuerelementhierarchie überwacht wird.</summary>
        Private ReadOnly _page As WizardPage

        ''' <summary>Provider für die Anzeige der Feldfehler.</summary>
        Private ReadOnly _provider As ErrorProvider

        ''' <summary>Aktuelle Fehlermeldungen, nach Steuerelement indiziert.</summary>
        Private ReadOnly _errors As New Dictionary(Of Control, String)()

        ''' <summary>Kennzeichnet die bereits erfolgte Freigabe des Modells.</summary>
        Private _disposed As Boolean

#End Region

#Region "öffentliche Methoden"

        ''' <summary>Erstellt ein leeres Fehlermodell für eine noch nicht freigegebene Seite.</summary>
        ''' <param name="page">Seite, deren untergeordnete Felder markiert werden sollen.</param>
        ''' <exception cref="ArgumentNullException">Die Seite ist Nothing.</exception>
        ''' <exception cref="ObjectDisposedException">Die Seite wurde bereits freigegeben.</exception>
        Public Sub New(page As WizardPage)
#If NET8_0_OR_GREATER Then
            ArgumentNullException.ThrowIfNull(page)
            ObjectDisposedException.ThrowIf(page.IsDisposed OrElse page.Disposing, NameOf(page))
#Else
            If page Is Nothing Then Throw New ArgumentNullException(NameOf(page))
            If page.IsDisposed OrElse page.Disposing Then Throw New ObjectDisposedException(NameOf(page))
#End If
            Me._page = page
            Me._provider = New ErrorProvider() With {.BlinkStyle = ErrorBlinkStyle.NeverBlink}
            AddHandler Me._page.Disposed, AddressOf Me.PageDisposed
            Me.WatchTree(Me._page)
        End Sub

        ''' <summary>Gibt eine unveränderliche Momentaufnahme der Fehler mit ihren Feldern zurück.</summary>
        ''' <returns>Feld- und Fehlermeldungspaare zum Zeitpunkt des Aufrufs.</returns>
        ''' <exception cref="ObjectDisposedException">Das Fehlermodell wurde freigegeben.</exception>
        Public Function GetErrors() As IReadOnlyDictionary(Of Control, String)
            Me.ThrowIfDisposed()
            Return New ReadOnlyDictionary(Of Control, String)(New Dictionary(Of Control, String)(Me._errors))
        End Function

        ''' <summary>Setzt oder ersetzt einen Feldfehler und hinterlegt die Fehlermeldung beim ErrorProvider zur Anzeige.</summary>
        ''' <param name="field">Ein nicht freigegebenes untergeordnetes Steuerelement der Seite.</param>
        ''' <param name="message">Nicht leere Fehlermeldung für die Markierung.</param>
        ''' <exception cref="ArgumentNullException">Feld oder Meldung ist Nothing.</exception>
        ''' <exception cref="ArgumentException">Das Feld gehört nicht zur Seite oder die Meldung ist leer beziehungsweise besteht nur aus Leerraum.</exception>
        ''' <exception cref="ObjectDisposedException">Das Fehlermodell oder das Feld wurde freigegeben.</exception>
        Public Sub SetError(field As Control, message As String)
            Me.ThrowIfDisposed()
#If NET8_0_OR_GREATER Then
            ArgumentNullException.ThrowIfNull(field)
            ArgumentNullException.ThrowIfNull(message)
            ObjectDisposedException.ThrowIf(field.IsDisposed OrElse field.Disposing, NameOf(field))
#Else
            If field Is Nothing Then Throw New ArgumentNullException(NameOf(field))
            If message Is Nothing Then Throw New ArgumentNullException(NameOf(message))
            If field.IsDisposed OrElse field.Disposing Then Throw New ObjectDisposedException(NameOf(field))
#End If
            If field Is Me._page OrElse Not Me._page.Contains(field) Then Throw New ArgumentException("Das Feld muss zur Seite gehören.", NameOf(field))
            If String.IsNullOrWhiteSpace(message) Then Throw New ArgumentException("Die Meldung darf nicht leer sein.", NameOf(message))
            Me._provider.SetError(field, message)
            Me._errors(field) = message
        End Sub

        ''' <summary>Entfernt einen Feldfehler und dessen Markierung; unbekannte Felder bleiben unverändert.</summary>
        ''' <param name="field">Das betroffene Steuerelement.</param>
        ''' <exception cref="ArgumentNullException">Das Feld ist Nothing.</exception>
        ''' <exception cref="ObjectDisposedException">Das Fehlermodell wurde freigegeben.</exception>
        Public Sub ClearError(field As Control)
            Me.ThrowIfDisposed()
#If NET8_0_OR_GREATER Then
            ArgumentNullException.ThrowIfNull(field)
#Else
            If field Is Nothing Then Throw New ArgumentNullException(NameOf(field))
#End If
            Me.RemoveError(field)
        End Sub

        ''' <summary>Entfernt sämtliche Fehler und Markierungen dieser Instanz.</summary>
        ''' <exception cref="ObjectDisposedException">Das Fehlermodell wurde freigegeben.</exception>
        Public Sub ClearErrors()
            Me.ThrowIfDisposed()
            Me._provider.Clear()
            Me._errors.Clear()
        End Sub

        ''' <summary>Entfernt Markierungen und Ereignisbindungen und gibt den internen ErrorProvider frei.</summary>
        Public Sub Dispose() Implements IDisposable.Dispose
            If Me._disposed Then Return
            Me._disposed = True
            RemoveHandler Me._page.Disposed, AddressOf Me.PageDisposed
            Me.UnwatchTree(Me._page)
            Me._errors.Clear()
            Me._provider.Dispose()
        End Sub

#End Region

#Region "interne Methoden"

        ''' <summary>Überwacht einen Teilbaum auf hinzugefügte und entfernte Felder.</summary>
        ''' <param name="control">Wurzel des Teilbaums.</param>
        Private Sub WatchTree(control As Control)
            AddHandler control.ControlAdded, AddressOf Me.ChildAdded
            AddHandler control.ControlRemoved, AddressOf Me.ChildRemoved
            For Each child As Control In control.Controls
                Me.WatchTree(child)
            Next
        End Sub

        ''' <summary>Entfernt die Überwachung eines Teilbaums.</summary>
        ''' <param name="control">Wurzel des Teilbaums.</param>
        Private Sub UnwatchTree(control As Control)
            RemoveHandler control.ControlAdded, AddressOf Me.ChildAdded
            RemoveHandler control.ControlRemoved, AddressOf Me.ChildRemoved
            For Each child As Control In control.Controls
                Me.UnwatchTree(child)
            Next
        End Sub

        ''' <summary>Erweitert die Überwachung um neu hinzugefügte Teilbäume.</summary>
        ''' <param name="sender">Überwachtes übergeordnetes Steuerelement.</param>
        ''' <param name="e">Informationen zum hinzugefügten Steuerelement.</param>
        Private Sub ChildAdded(sender As Object, e As ControlEventArgs)
            Me.WatchTree(e.Control)
        End Sub

        ''' <summary>Entfernt Fehler und Überwachung für einen abgetrennten Teilbaum.</summary>
        ''' <param name="sender">Bisheriges übergeordnetes Steuerelement.</param>
        ''' <param name="e">Informationen zum entfernten Steuerelement.</param>
        Private Sub ChildRemoved(sender As Object, e As ControlEventArgs)
            Dim removed As New List(Of Control)()
            For Each field As Control In Me._errors.Keys
                If field Is e.Control OrElse e.Control.Contains(field) Then removed.Add(field)
            Next
            For Each field As Control In removed
                Me.RemoveError(field)
            Next
            Me.UnwatchTree(e.Control)
        End Sub

        ''' <summary>Entfernt eine vorhandene Markierung und den zugehörigen Eintrag.</summary>
        ''' <param name="field">Das betroffene Steuerelement.</param>
        Private Sub RemoveError(field As Control)
            If Me._errors.Remove(field) Then Me._provider.SetError(field, String.Empty)
        End Sub

        ''' <summary>Gibt das Modell mit seiner Seite frei.</summary>
        ''' <param name="sender">Die freigegebene Seite.</param>
        ''' <param name="e">Ereignisdaten.</param>
        Private Sub PageDisposed(sender As Object, e As EventArgs)
            Me.Dispose()
        End Sub

        ''' <summary>Verhindert die Verwendung nach der Freigabe.</summary>
        ''' <exception cref="ObjectDisposedException">Das Fehlermodell wurde freigegeben.</exception>
        Private Sub ThrowIfDisposed()
#If NET8_0_OR_GREATER Then
            ObjectDisposedException.ThrowIf(Me._disposed, Me)
#Else
            If Me._disposed Then Throw New ObjectDisposedException(NameOf(WizardValidationSummary))
#End If
        End Sub

#End Region

    End Class

End Namespace
