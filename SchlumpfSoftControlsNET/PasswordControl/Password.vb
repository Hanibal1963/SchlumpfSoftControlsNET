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
Imports System.Resources
Imports System.Globalization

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

        ''' <summary>Stellt lokalisierte Beschriftungen für die Passwortinteraktion bereit.</summary>
        Private Shared ReadOnly _uiResources As New ResourceManager("SchlumpfSoft.ControlsNET.PasswordSecurity", GetType(Password).Assembly)

        ''' <summary>Zeigt den optionalen Hinweis während der Eingabe an.</summary>
        Private ReadOnly _capsLockToolTip As New ToolTip()

        ''' <summary>Speichert, ob der Caps-Lock-Hinweis aktiviert ist.</summary>
        Private _showCapsLockWarning As Boolean

        ''' <summary>Verhindert ein erneutes Öffnen des unveränderten Hinweises bei jeder Eingabe.</summary>
        Private _capsLockWarningVisible As Boolean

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
        <Description("Tritt bei Bestätigung einer leeren oder nur aus Leerraum bestehenden Eingabe ein.")>
        Public Event PasswordValidationFailed(sender As Object, e As EventArgs)

#End Region

#Region "Öffentliche Methoden"

        ''' <summary>
        ''' Initialisiert eine neue Instanz des <see cref="Password" /> -Steuerelements.
        ''' </summary>
        Public Sub New()

            Me.InitializeComponent()
            Me.MinimumSize = New Size(100, 20) ' Legt eine Mindestgröße fest, damit Textfeld und Symbol stets sichtbar bleiben.
            Me.Size = New Size(100, 20) ' Setzt die Standardgröße des Steuerelements beim Einfügen in den Designer.
            Me.PB.Image = My.Resources.PasswordControl_noshow ' Zeigt beim Start das Symbol zum Ausblenden des Passworts an.
            Me.TB.UseSystemPasswordChar = True ' Aktiviert die maskierte Eingabe als Standardverhalten.
            Me.UpdateToggleAccessibleName()

        End Sub

        ''' <summary>Aktiviert den Hinweis auf eine eingeschaltete Feststelltaste während der Eingabe.</summary>
        ''' <remarks>Standardmäßig ist der Hinweis deaktiviert.</remarks>
        <DefaultValue(False)>
        <Description("Aktiviert den Hinweis auf eine eingeschaltete Feststelltaste während der Eingabe.")>
        Public Property ShowCapsLockWarning As Boolean
            Get
                Return Me._showCapsLockWarning
            End Get
            Set(value As Boolean)
                If Me._showCapsLockWarning = value Then Return
                Me._showCapsLockWarning = value
                Me.UpdateCapsLockWarning()
            End Set
        End Property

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
			' Erstellt den Hash nur für tatsächlich vorhandene Passworteingaben.
			Dim hash As String = SecurityService.CreatePasswordHash(tbtext)
            ' Schützt den erzeugten Hash zusätzlich, bevor er an andere Komponenten weitergegeben wird.
            Dim passwordcode As String = SecurityService.ProtectSecret(hash)
            ' Benachrichtigt Abonnenten über den neu berechneten Hashwert.
            RaiseEvent PasswortChanged(Me, New PasswordChangedEventArgs(passwordcode))

        End Sub

		''' <summary>Begrenzt die Höhe des Controls auf die Höhe der enthaltenen Eingabeelemente.</summary>
		''' <param name="sender">Das Passwort-Control.</param>
		''' <param name="e">Die Resize-Ereignisdaten.</param>
		Private Sub Password_Resize(sender As Object, e As EventArgs) Handles Me.Resize
            ' Erzwingt eine konstante Höhe, damit das Layout des Passwortfeldes stabil bleibt.
            Me.Height = 20
        End Sub

		''' <summary>Synchronisiert den aktivierten Zustand und die Darstellung der enthaltenen Controls.</summary>
		''' <param name="sender">Das Passwort-Control.</param>
		''' <param name="e">Die Ereignisdaten.</param>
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
            Me.UpdateCapsLockWarning()
        End Sub

		''' <summary>Schaltet die Sichtbarkeit des eingegebenen Passworts um.</summary>
		''' <param name="sender">Die Schaltfläche für die Sichtbarkeitsumschaltung.</param>
		''' <param name="e">Die Klickereignisdaten.</param>
		Private Sub PB_Click(sender As Object, e As EventArgs) Handles PB.Click
            If Not Me.Enabled OrElse Not Me.PB.Enabled Then Return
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
            Me.UpdateToggleAccessibleName()
        End Sub

        ''' <summary>Aktualisiert den zugänglichen Namen entsprechend der nächsten Aktion.</summary>
        Private Sub UpdateToggleAccessibleName()
            Me.PB.AccessibleName = _uiResources.GetString(If(Me._showpasswort, "HidePassword", "ShowPassword"), CultureInfo.CurrentUICulture)
        End Sub

        ''' <summary>Aktualisiert den Hinweis nur bei fokussiertem, aktiviertem Eingabefeld.</summary>
        Private Sub UpdateCapsLockWarning()
            Dim shouldShow As Boolean = Me._showCapsLockWarning AndAlso Me.Enabled AndAlso Me.TB.Focused AndAlso Control.IsKeyLocked(Keys.CapsLock)
            If shouldShow = Me._capsLockWarningVisible Then Return
            If shouldShow Then
                Me._capsLockToolTip.Show(_uiResources.GetString("CapsLockWarning", CultureInfo.CurrentUICulture), Me.TB, 0, Me.TB.Height)
            Else
                Me._capsLockToolTip.Hide(Me.TB)
            End If
            Me._capsLockWarningVisible = shouldShow
        End Sub

        ''' <summary>Aktualisiert den Hinweis bei Fokus- und Tastaturänderungen.</summary>
        Private Sub TB_CapsLockStateChanged(sender As Object, e As EventArgs) Handles TB.GotFocus, TB.LostFocus, TB.KeyUp
            Me.UpdateCapsLockWarning()
        End Sub

        ''' <summary>Verarbeitet die Eingabetaste nur bei aktivierter Passworteingabe.</summary>
        ''' <param name="sender">Das Passworttextfeld.</param>
        ''' <param name="e">Tastendaten der Eingabe.</param>
        Private Sub TB_KeyDown(sender As Object, e As KeyEventArgs) Handles TB.KeyDown
            ' Löst die Hashbildung direkt bei Bestätigung mit der Eingabetaste aus.
            If e.KeyCode = Keys.Enter AndAlso Me.Enabled AndAlso Me.TB.Enabled Then Me.CheckTBText()
        End Sub

#End Region

#Region "öffentliche Klassen"

		''' <summary>
		''' Stellt Daten für das Ereignis bei Änderung des Passwortes bereit.
		''' </summary>
		Public Class PasswordChangedEventArgs

			Inherits EventArgs

			''' <summary>Gibt den erzeugten, DPAPI-geschützten Passwort-Code zurück.</summary>
			''' <value>Der geschützte Code für die Speicherung oder spätere Prüfung.</value>
			Public ReadOnly Property PasswordCode As String

			''' <summary>Initialisiert Ereignisdaten für einen erzeugten Passwort-Code.</summary>
			''' <param name="Code">Der erzeugte Code des Passwortes.</param>
			Public Sub New(Code As String)
				' Speichert den übergebenen Code für den späteren Zugriff im Ereignishandler.
				Me.PasswordCode = Code
			End Sub

		End Class

#End Region

#Region "interne Klassen"

		''' <summary>
		''' Stellt Funktionen zum sicheren Hashing (Validierung) und optionalen Schützen/Entschützen (DPAPI) bereit.
		''' </summary>
		Friend NotInheritable Class SecurityService

			Private Const Iterations As Int32 = 100000
			Private Const SaltSize As Int32 = 16
			Private Const HashSize As Int32 = 32

			''' <summary>Verwaltet die neutralen Meldungen für Format- und DPAPI-Fehler.</summary>
			Private Shared ReadOnly _securityResources As New ResourceManager("SchlumpfSoft.ControlsNET.PasswordSecurity", GetType(SecurityService).Assembly)

			''' <summary>Aktuelle Version des serialisierten Hashformats.</summary>
			Private Const HashFormatVersion As String = "2"

			''' <summary>Für neue Hashes auf Zielplattformen mit SHA-256-Unterstützung verwendeter Algorithmus.</summary>
			Private Const CurrentAlgorithm As String = "SHA256"

			''' <summary>
			''' Erzeugt einen versionierten Passwort-Hash mit Algorithmus und allen Ableitungsparametern.
			''' </summary>
			''' <param name="password">Klartext-Passwort.</param>
			''' <returns>Serialisierter Passwort-Hash.</returns>
			''' <exception cref="ArgumentException">Wenn das Passwort leer ist.</exception>
			Public Shared Function CreatePasswordHash(password As String) As String

				If String.IsNullOrWhiteSpace(password) Then Throw New ArgumentException("Passwort darf nicht leer sein.", NameOf(password))

				' Erzeugt für jedes Passwort einen eigenen Zufalls-Salt, damit identische Eingaben unterschiedliche Hashwerte ergeben.
				Dim salt(SaltSize - 1) As Byte
				Dim hash As Byte() = Nothing
				Try
					Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
						rng.GetBytes(salt)
					End Using
					hash = DerivePbkdf2(password, salt, Iterations, HashSize, CurrentAlgorithm)
					Return $"PBKDF2${HashFormatVersion}${CurrentAlgorithm}${Iterations}${SaltSize}${HashSize}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}"
				Finally
					ClearSensitiveBytes(hash)
					ClearSensitiveBytes(salt)
				End Try

			End Function

			''' <summary>
			''' Validiert ein eingegebenes Passwort gegen einen gespeicherten PBKDF2-Hash.
			''' </summary>
			''' <param name="password">Eingegebenes Klartext-Passwort.</param>
			''' <param name="storedHash">Versionierter oder bisheriger unversionierter PBKDF2-Hash.</param>
			''' <returns>True, wenn gültig; sonst False.</returns>
			''' <exception cref="ArgumentException">Wenn das Passwort oder der gespeicherte Hash leer ist.</exception>
			''' <exception cref="FormatException">Wenn Salt oder Hash im gespeicherten Wert nicht gültig Base64-kodiert sind.</exception>
			''' <exception cref="NotSupportedException">Wenn der gespeicherte Algorithmus auf der Zielplattform nicht verfügbar ist.</exception>
			Public Shared Function VerifyPassword(password As String, storedHash As String) As Boolean

				If String.IsNullOrWhiteSpace(password) Then
					Throw New ArgumentException("Passwort darf nicht leer sein.", NameOf(password))
				End If

				If String.IsNullOrWhiteSpace(storedHash) Then
					Throw New ArgumentException("Hash darf nicht leer sein.", NameOf(storedHash))
				End If

				Dim parts As String() = storedHash.Split("$"c)
				If Not String.Equals(parts(0), "PBKDF2", StringComparison.Ordinal) Then Return False

				Dim legacy As Boolean = parts.Length = 4
				If Not legacy AndAlso (parts.Length <> 8 OrElse Not String.Equals(parts(1), HashFormatVersion, StringComparison.Ordinal)) Then Return False

				Dim algorithm As String = If(legacy, Nothing, parts(2))
				If Not legacy AndAlso algorithm <> "SHA1" AndAlso algorithm <> "SHA256" Then Return False

				Dim iterationCount As Int32
				If Not Int32.TryParse(parts(If(legacy, 1, 3)), iterationCount) OrElse iterationCount <= 0 Then Return False

				Dim salt As Byte() = Nothing
				Dim expectedHash As Byte() = Nothing

				Try

					salt = Convert.FromBase64String(parts(If(legacy, 2, 6)))
					expectedHash = Convert.FromBase64String(parts(If(legacy, 3, 7)))
					If salt.Length < 8 OrElse expectedHash.Length = 0 Then Return False
					If Not legacy Then

						Dim saltLength As Int32
						Dim hashLength As Int32

						If Not Int32.TryParse(parts(4), saltLength) OrElse saltLength <> salt.Length OrElse
					   Not Int32.TryParse(parts(5), hashLength) OrElse hashLength <> expectedHash.Length Then Return False
						Return VerifyDerivedHash(password, salt, iterationCount, expectedHash, algorithm)

					End If

					' Das frühere Format enthält keinen Algorithmus; beide früher verwendeten Verfahren werden geprüft, soweit verfügbar.
					If VerifyDerivedHash(password, salt, iterationCount, expectedHash, "SHA256") Then Return True
					Return VerifyDerivedHash(password, salt, iterationCount, expectedHash, "SHA1")

				Finally

					ClearSensitiveBytes(expectedHash)
					ClearSensitiveBytes(salt)

				End Try

			End Function

			''' <summary>
			''' Verschlüsselt Daten benutzergebunden mit DPAPI (reversibel).
			''' </summary>
			''' <param name="plainText">Zu schützender Klartext.</param>
			''' <returns>Base64-kodierter Ciphertext.</returns>
			''' <exception cref="ArgumentNullException">Wenn <paramref name="plainText" /> den Wert <c>Nothing</c> hat.</exception>
			''' <exception cref="CryptographicException">Wenn der Klartext nicht geschützt werden kann.</exception>
			Public Shared Function ProtectSecret(plainText As String) As String

				ArgumentNullException.ThrowIfNull(plainText)

				' Wandelt den Klartext in UTF-8-Bytes um, damit die DPAPI mit einem stabilen Binärformat arbeiten kann.
				Dim data As Byte() = System.Text.Encoding.UTF8.GetBytes(plainText)
				Dim protectedBytes As Byte() = Nothing
				Try
					protectedBytes = ProcessProtectedData(data, AddressOf ProtectForCurrentUser, "ProtectFailed")
					Return Convert.ToBase64String(protectedBytes)
				Finally
					ClearSensitiveBytes(data)
					ClearSensitiveBytes(protectedBytes)
				End Try

			End Function

			''' <summary>
			''' Entschlüsselt benutzergebundene DPAPI-Daten.
			''' </summary>
			''' <param name="protectedBase64">Base64-kodierter Ciphertext.</param>
			''' <returns>Entschlüsselter Klartext.</returns>
			''' <exception cref="ArgumentException">Wenn <paramref name="protectedBase64" /> leer ist.</exception>
			''' <exception cref="FormatException">Wenn <paramref name="protectedBase64" /> kein gültiger Base64-Text ist.</exception>
			''' <exception cref="CryptographicException">Wenn die DPAPI-Daten nicht für den aktuellen Benutzer entschlüsselt werden können.</exception>
			Public Shared Function UnprotectSecret(protectedBase64 As String) As String

				If String.IsNullOrWhiteSpace(protectedBase64) Then Throw New ArgumentException("Wert darf nicht leer sein.", NameOf(protectedBase64))

				' Wandelt den gespeicherten Base64-Text zurück in die ursprünglich geschützte Bytefolge.
				Dim protectedBytes As Byte()
				Try
					protectedBytes = Convert.FromBase64String(protectedBase64)
				Catch ex As FormatException
					Throw New FormatException(GetSecurityMessage("InvalidProtectedFormat"))
				End Try
				Dim data As Byte() = Nothing
				Try
					data = ProcessProtectedData(protectedBytes, AddressOf UnprotectForCurrentUser, "UnprotectFailed")
					Return System.Text.Encoding.UTF8.GetString(data)
				Finally
					ClearSensitiveBytes(data)
					ClearSensitiveBytes(protectedBytes)
				End Try

			End Function

			''' <summary>Führt einen DPAPI-Vorgang aus und meldet Kryptografiefehler ohne Kontext- oder Eingabedetails.</summary>
			''' <param name="data">Eingabedaten des DPAPI-Vorgangs.</param>
			''' <param name="operation">Auszuführender Schutz- oder Entschlüsselungsvorgang.</param>
			''' <param name="errorKey">Ressourcenschlüssel für den jeweiligen Vorgang.</param>
			''' <returns>Die vom Vorgang erzeugten Bytes.</returns>
			''' <exception cref="CryptographicException">Wenn der DPAPI-Vorgang fehlschlägt.</exception>
			Private Shared Function ProcessProtectedData(data As Byte(), operation As Func(Of Byte(), Byte()), errorKey As String) As Byte()
				Try
					Return operation(data)
				Catch ex As CryptographicException
					' Das ursprüngliche Betriebssystemdetail wird nicht an Aufrufer weitergegeben.
					Throw New CryptographicException(GetSecurityMessage(errorKey))
				End Try
			End Function

			''' <summary>Schützt Daten für den aktuellen Windows-Benutzer.</summary>
			''' <param name="data">Zu schützende Bytes.</param>
			''' <returns>DPAPI-geschützte Bytes.</returns>
			Private Shared Function ProtectForCurrentUser(data As Byte()) As Byte()
				Return ProtectedData.Protect(data, Nothing, DataProtectionScope.CurrentUser)
			End Function

			''' <summary>Entschlüsselt Daten für den aktuellen Windows-Benutzer.</summary>
			''' <param name="data">DPAPI-geschützte Bytes.</param>
			''' <returns>Entschlüsselte Bytes.</returns>
			Private Shared Function UnprotectForCurrentUser(data As Byte()) As Byte()
				Return ProtectedData.Unprotect(data, Nothing, DataProtectionScope.CurrentUser)
			End Function

			''' <summary>Ermittelt eine lokalisierte, von den Eingabedaten unabhängige Sicherheitsmeldung.</summary>
			''' <param name="name">Name des benötigten Ressourceneintrags.</param>
			''' <returns>Lokalisierter Meldungstext.</returns>
			''' <exception cref="MissingManifestResourceException">Wenn der benötigte Ressourceneintrag fehlt.</exception>
			Private Shared Function GetSecurityMessage(name As String) As String
				Dim message As String = _securityResources.GetString(name, CultureInfo.CurrentUICulture)
				If message Is Nothing Then Throw New MissingManifestResourceException($"Die Sicherheitsressource '{name}' fehlt.")
				Return message
			End Function

			''' <summary>
			''' Vergleicht zwei Byte-Arrays in konstanter Zeit, um Timing-Angriffe zu verhindern.
			''' </summary>
			''' <param name="a">Erstes Byte-Array.</param>
			''' <param name="b">Zweites Byte-Array.</param>
			''' <returns>True, wenn die Arrays identisch sind; sonst False.</returns>
			Private Shared Function FixedTimeEquals(a As Byte(), b As Byte()) As Boolean

				If a Is Nothing OrElse b Is Nothing Then Return False
				If a.Length <> b.Length Then Return False

				' Verknüpft alle Byte-Unterschiede bitweise, damit die Schleife unabhängig vom ersten Treffer vollständig durchläuft.
				Dim result As Int32 = 0
				For i As Int32 = 0 To a.Length - 1
					result = result Or (a(i) Xor b(i))
				Next

				Return result = 0

			End Function

			''' <summary>Vergleicht einen gespeicherten Hash mit dem für denselben Algorithmus neu abgeleiteten Wert.</summary>
			''' <param name="password">Zu prüfendes Passwort.</param>
			''' <param name="salt">Gespeicherter Salt.</param>
			''' <param name="iterationCount">Iterationszahl.</param>
			''' <param name="expectedHash">Gespeicherter Vergleichswert.</param>
			''' <param name="algorithm">Kennung des PBKDF2-Algorithmus.</param>
			''' <returns>True bei übereinstimmenden Hashwerten.</returns>
			Private Shared Function VerifyDerivedHash(password As String, salt As Byte(), iterationCount As Int32, expectedHash As Byte(), algorithm As String) As Boolean
				Dim actualHash As Byte() = DerivePbkdf2(password, salt, iterationCount, expectedHash.Length, algorithm)
				Try
					Return FixedTimeEquals(actualHash, expectedHash)
				Finally
					ClearSensitiveBytes(actualHash)
				End Try
			End Function

			''' <summary>Löscht ein temporäres Byte-Array nach der letzten Verwendung, auch bei vorzeitigem Abbruch.</summary>
			''' <param name="buffer">Zu löschendes Array oder <see langword="Nothing"/>.</param>
			Private Shared Sub ClearSensitiveBytes(buffer As Byte())
				If buffer Is Nothing Then Return
				' Visual Basic unterstützt den Span-Parameter von CryptographicOperations.ZeroMemory nicht.
				Array.Clear(buffer, 0, buffer.Length)
			End Sub

			''' <summary>Leitet den Hash mit dem angegebenen, auf der Zielplattform verfügbaren Algorithmus ab.</summary>
			''' <param name="password">Klartext-Passwort.</param>
			''' <param name="salt">Salt der Ableitung.</param>
			''' <param name="iterationCount">Anzahl der PBKDF2-Iterationen.</param>
			''' <param name="outputLength">Länge des Hashwerts in Byte.</param>
			''' <param name="algorithm">Kennung SHA1 oder SHA256.</param>
			''' <returns>Abgeleiteter Hashwert.</returns>
			Private Shared Function DerivePbkdf2(password As String, salt As Byte(), iterationCount As Int32, outputLength As Int32, algorithm As String) As Byte()

				Dim hashAlgorithm As HashAlgorithmName = If(algorithm = "SHA256", HashAlgorithmName.SHA256, HashAlgorithmName.SHA1)
				Return Rfc2898DeriveBytes.Pbkdf2(password, salt, iterationCount, hashAlgorithm, outputLength)

			End Function

		End Class

#End Region

	End Class

End Namespace
