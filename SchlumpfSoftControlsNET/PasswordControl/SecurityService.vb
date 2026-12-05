' --------------------------------------------------------------------------------------------------------
' Datei: SecurityService.vb
' Author: Andreas Sauer
' Datum: 27.07.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Globalization
Imports System.Resources
Imports System.Security.Cryptography

Namespace PasswordControl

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

#If NET472_OR_GREATER Or NET8_0_OR_GREATER Then
        ''' <summary>Für neue Hashes auf Zielplattformen mit SHA-256-Unterstützung verwendeter Algorithmus.</summary>
        Private Const CurrentAlgorithm As String = "SHA256"
#Else
        ''' <summary>Kompatibler Algorithmus für ältere .NET-Framework-Ziele.</summary>
        Private Const CurrentAlgorithm As String = "SHA1"
#End If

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
#If NET472_OR_GREATER Or NET8_0_OR_GREATER Then
                If VerifyDerivedHash(password, salt, iterationCount, expectedHash, "SHA256") Then Return True
#End If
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

#If NET6_0_OR_GREATER Then
            ArgumentNullException.ThrowIfNull(plainText)
#Else
            If plainText Is Nothing Then Throw New ArgumentNullException(NameOf(plainText))
#End If

            ' Wandelt den Klartext in UTF-8-Bytes um, damit die DPAPI mit einem stabilen Binärformat arbeiten kann.
            Dim data As Byte() = Text.Encoding.UTF8.GetBytes(plainText)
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
                Return Text.Encoding.UTF8.GetString(data)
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

#If NET8_0_OR_GREATER Then
            Dim hashAlgorithm As HashAlgorithmName = If(algorithm = "SHA256", HashAlgorithmName.SHA256, HashAlgorithmName.SHA1)
            Return Rfc2898DeriveBytes.Pbkdf2(password, salt, iterationCount, hashAlgorithm, outputLength)
#ElseIf NET472_OR_GREATER Then
            If algorithm = "SHA1" Then
                ' Nur zur Prüfung älterer SHA-1-Hashes; neue Hashes dieses Zielbereichs verwenden SHA-256.
#Disable Warning CA5379
                Using legacy As New Rfc2898DeriveBytes(password, salt, iterationCount)
                    Return legacy.GetBytes(outputLength)
                End Using
#Enable Warning CA5379
            End If
            Using pbkdf2 As New Rfc2898DeriveBytes(password, salt, iterationCount, HashAlgorithmName.SHA256)
                Return pbkdf2.GetBytes(outputLength)
            End Using
#Else
            If algorithm <> "SHA1" Then Throw New NotSupportedException("Dieser Passwort-Hash-Algorithmus wird auf der Zielplattform nicht unterstützt.")
#Disable Warning CA5379
            Using pbkdf2 As New Rfc2898DeriveBytes(password, salt, iterationCount)
                Return pbkdf2.GetBytes(outputLength)
            End Using
#Enable Warning CA5379
#End If

        End Function

    End Class

End Namespace


