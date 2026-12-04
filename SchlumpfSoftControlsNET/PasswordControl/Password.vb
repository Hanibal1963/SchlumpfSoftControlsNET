' --------------------------------------------------------------------------------------------------------
' Datei: Password.vb
' Author: Andreas Sauer
' Datum: 24.07.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing
Imports System.Security.Cryptography

Namespace PasswordControl

    ''' <summary>
    ''' Ein Control zur Eingabe und Vergleich von Passwörtern.
    ''' </summary>
    <Description("Ein Control zur Eingabe und Vergleich von Passwörtern.")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(Password), "PasswordControl.Password.bmp")>
    Public Class Password

#Region "Variablen"

        Private _showpasswort As Boolean

#End Region

#Region "Ereignisse"

        ''' <summary>
        ''' Tritt ein, wenn aus einer nicht leeren Passworteingabe ein neuer Code erzeugt wurde.
        ''' </summary>
        ''' <param name="sender">Das Steuerelement, das das Ereignis auslöst.</param>
        ''' <param name="e">Enthält den neu erzeugten Passwort-Code.</param>
        <Description("Tritt ein, wenn aus dem eingegebenen Passwort ein neuer Code erzeugt wurde.")>
        Public Event PasswortChanged(sender As Object, e As PasswordChangedEventArgs)

        ''' <summary>Tritt bei Bestätigung einer leeren oder nur aus Leerraum bestehenden Eingabe ein.</summary>
        ''' <param name="sender">Das Steuerelement, das die Eingabe abgelehnt hat.</param>
        ''' <param name="e">Ereignisdaten ohne Passwort oder Passwort-Code.</param>
        Public Event PasswordValidationFailed(sender As Object, e As EventArgs)

#End Region

#Region "Öffentliche Methoden"

        ''' <summary>
        ''' Initialisiert eine neue Instanz des <see cref="Password" /> -Steuerelements.
        ''' </summary>
        Public Sub New()
            Me.InitializeComponent()
            ' Legt eine Mindestgröße fest, damit Textfeld und Symbol stets sichtbar bleiben.
            Me.MinimumSize = New Size(100, 20)
            ' Setzt die Standardgröße des Steuerelements beim Einfügen in den Designer.
            Me.Size = New Size(100, 20)
            ' Zeigt beim Start das Symbol zum Ausblenden des Passworts an.
            Me.PB.Image = My.Resources.PasswordControl_noshow
            ' Aktiviert die maskierte Eingabe als Standardverhalten.
            Me.TB.UseSystemPasswordChar = True
        End Sub

        ''' <summary>
        ''' Prüft, ob das aktuell eingegebene Passwort zu einem zuvor erzeugten Passwort-Code passt.
        ''' </summary>
        ''' <param name="PasswordCode">
        ''' Der geschützte Passwort-Code, der einen gespeicherten Passwort-Hash enthält.
        ''' </param>
        ''' <returns>
        ''' True, wenn das aktuell eingegebene Passwort mit dem übergebenen Passwort-Code übereinstimmt; andernfalls
        ''' False.
        ''' </returns>
        ''' <exception cref="ArgumentException">
        ''' Wenn der übergebene Passwort-Code oder das aktuell eingegebene Passwort leer ist.
        ''' </exception>
        ''' <exception cref="FormatException">
        ''' Wenn der übergebene Passwort-Code kein gültiger Base64-Text ist.
        ''' </exception>
        ''' <exception cref="CryptographicException">
        ''' Wenn der übergebene Passwort-Code nicht für den aktuellen Benutzer entschlüsselt werden kann.
        ''' </exception>
        ''' <exception cref="NotSupportedException">Wenn der gespeicherte Hashalgorithmus auf der Zielplattform nicht verfügbar ist.</exception>
        Public Function VerifyPasswordCode(PasswordCode As String) As Boolean
            ' Hebt zuerst den Schutz des übergebenen Passwort-Codes auf, um den darin enthaltenen Hash wiederherzustellen.
            Dim pwhash As String = SecurityService.UnprotectSecret(PasswordCode)
            ' Vergleicht das aktuell eingegebene Passwort mit dem wiederhergestellten Hashwert.
            Return SecurityService.VerifyPassword(Me.TB.Text, pwhash)
        End Function

        ''' <summary>Prüft einen Passwort-Code und erzeugt bei Erfolg einen neu geschützten Code im aktuellen Hashformat.</summary>
        ''' <param name="PasswordCode">Der zu prüfende geschützte Passwort-Code.</param>
        ''' <param name="upgradedPasswordCode">Bei Erfolg der neue Code; andernfalls <see langword="Nothing"/>.</param>
        ''' <returns>True bei erfolgreicher Passwortprüfung; andernfalls False.</returns>
        ''' <remarks>Der Aufrufer muss den neuen Code selbst dauerhaft speichern. Auch ein bereits aktueller Code erhält einen neuen Salt.</remarks>
        ''' <exception cref="ArgumentException">Wenn der Passwort-Code, der entschlüsselte Hash oder das eingegebene Passwort leer ist.</exception>
        ''' <exception cref="FormatException">Wenn der Passwort-Code oder Bestandteile des Hashes kein gültiger Base64-Text sind.</exception>
        ''' <exception cref="CryptographicException">Wenn der Passwort-Code nicht entschlüsselt oder der neue Code nicht geschützt werden kann.</exception>
        ''' <exception cref="NotSupportedException">Wenn der gespeicherte Hashalgorithmus auf der Zielplattform nicht verfügbar ist.</exception>
        Public Function TryUpgradePasswordCode(PasswordCode As String, ByRef upgradedPasswordCode As String) As Boolean
            upgradedPasswordCode = Nothing
            Dim storedHash As String = SecurityService.UnprotectSecret(PasswordCode)
            Dim password As String = Me.TB.Text
            Dim newHash As String
            Try
                If Not SecurityService.VerifyPassword(password, storedHash) Then Return False
                newHash = SecurityService.CreatePasswordHash(password)
            Finally
            End Try
            upgradedPasswordCode = SecurityService.ProtectSecret(newHash)
            Return True
        End Function

        ''' <summary>
        ''' Löscht den Inhalt des Passwortfeldes und setzt den Fokus darauf.
        ''' </summary>
        Public Sub ClearPassword()
            Me.TB.Clear()
            Dim unused = Me.TB.Focus()
        End Sub

#End Region

#Region "Interne Methoden"

        ''' <summary>Prüft die Eingabe und meldet entweder einen neuen Code oder die abgelehnte Leereingabe.</summary>
        Private Sub CheckTBText()
            ' Liest den aktuell im Textfeld eingegebenen Passworttext aus.
            Dim tbtext As String = Me.TB.Text
            If String.IsNullOrWhiteSpace(tbtext) Then
                RaiseEvent PasswordValidationFailed(Me, EventArgs.Empty)
                Return
            End If
            Dim hash As String
            Try
                hash = SecurityService.CreatePasswordHash(tbtext)
            Finally
            End Try
            ' Schützt den erzeugten Hash zusätzlich, bevor er an andere Komponenten weitergegeben wird.
            Dim passwordcode As String = SecurityService.ProtectSecret(hash)
            ' Benachrichtigt Abonnenten über den neu berechneten Hashwert.
            RaiseEvent PasswortChanged(Me, New PasswordChangedEventArgs(passwordcode))
        End Sub

        Private Sub Password_Resize(sender As Object, e As EventArgs) Handles Me.Resize
            ' Erzwingt eine konstante Höhe, damit das Layout des Passwortfeldes stabil bleibt.
            Me.Height = 20
        End Sub

        Private Sub Password_EnabledChanged(sender As Object, e As EventArgs) Handles Me.EnabledChanged
            If Me.Enabled Then
                ' Aktiviert die Eingabe und zeigt das Symbol an.
                Me.TB.Enabled = True
                Me.PB.Image = If(Me._showpasswort, My.Resources.PasswordControl_show, My.Resources.PasswordControl_noshow)
            Else
                ' Deaktiviert die Eingabe und blendet das Symbol aus.
                Me.TB.Enabled = False
                Me.PB.Image = If(Me._showpasswort, My.Resources.PasswordControl_showgray, My.Resources.PasswordControl_noshowgray)
            End If
        End Sub

        Private Sub PB_Click(sender As Object, e As EventArgs) Handles PB.Click
            ' Wechselt zwischen der Anzeige des Passworts und der Maskierung.
            Me._showpasswort = Not Me._showpasswort
            If Me._showpasswort Then
                ' Wechselt auf das Symbol für sichtbare Passwörter und zeigt den Text unmaskiert an.
                Me.PB.Image = My.Resources.PasswordControl_show
                Me.TB.UseSystemPasswordChar = False
            Else
                ' Stellt das Symbol für ausgeblendete Passwörter wieder her und maskiert die Eingabe.
                Me.PB.Image = My.Resources.PasswordControl_noshow
                Me.TB.UseSystemPasswordChar = True
            End If
        End Sub

        ''' <summary>Verarbeitet die Eingabetaste nur bei aktivierter Passworteingabe.</summary>
        ''' <param name="sender">Das Passworttextfeld.</param>
        ''' <param name="e">Tastendaten der Eingabe.</param>
        Private Sub TB_KeyDown(sender As Object, e As KeyEventArgs) Handles TB.KeyDown
            ' Löst die Hashbildung direkt bei Bestätigung mit der Eingabetaste aus.
            If e.KeyCode = Keys.Enter AndAlso Me.Enabled AndAlso Me.TB.Enabled Then Me.CheckTBText()
        End Sub

#End Region

    End Class

End Namespace
