' --------------------------------------------------------------------------------------------------------
' Datei: PasswordVersionTests.vb
' --------------------------------------------------------------------------------------------------------

Imports System.Reflection
Imports System.Security.Cryptography
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.PasswordControl

Namespace SchlumpfSoftControlsNET.Tests.PasswordControl
    ''' <summary>Prüft versionierte und bisherige Passwort-Hashes sowie deren Migration.</summary>
    <STATestClass>
    Public Class PasswordVersionTests
        Private Const PasswordText As String = "example-password"
        Private Const Salt As String = "AAECAwQFBgcICQoLDA0ODw=="
        Private Const Sha1Hash As String = "OUPJFKQlRmbG8C3Fz69Ua/8Zd28yJ4LS+DuqSQlIW7Y="
        Private Const Sha256Hash As String = "2wT0Ac5jiA6XSwBx8p2IalY0g6dA93+mtEnO5hAKExU="

        ''' <summary>Prüft, dass temporäre Daten vollständig überschrieben werden und leere Eingaben zulässig bleiben.</summary>
        <TestMethod>
        Public Sub ClearSensitiveBytes_ZeroesAllBytes()
            Dim service As Type = GetType(Password).Assembly.GetType("SchlumpfSoft.ControlsNET.PasswordControl.SecurityService")
            Assert.IsNotNull(service)
            Dim clear As MethodInfo = service.GetMethod("ClearSensitiveBytes", BindingFlags.NonPublic Or BindingFlags.Static)
            Assert.IsNotNull(clear)
            Dim data As Byte() = {1, 42, 255}
            Dim unused = clear.Invoke(Nothing, New Object() {data})
            For Each value As Byte In data
                Assert.AreEqual(CByte(0), value)
            Next
            Dim unused2 = clear.Invoke(Nothing, New Object() {Array.Empty(Of Byte)()})
            Dim unused3 = clear.Invoke(Nothing, New Object() {Nothing})
        End Sub

        ''' <summary>Prüft DPAPI-Rückgabe und unveränderte Fehler für beschädigte Eingaben.</summary>
        <TestMethod>
        Public Sub ProtectSecret_RoundTripsAndPreservesFailureTypes()
            Dim original As String = "example-" & ChrW(&H20AC)
            Dim protectedValue As String = InvokeService(Of String)("ProtectSecret", original)
            Assert.AreEqual(original, InvokeService(Of String)("UnprotectSecret", protectedValue))
            Dim malformed = Assert.ThrowsExactly(Of TargetInvocationException)(Sub()
                Dim unused = InvokeService(Of String)("UnprotectSecret", "not-base64!")
            End Sub)
            Assert.IsInstanceOfType(Of FormatException)(malformed.InnerException)
            Dim corrupted = Assert.ThrowsExactly(Of TargetInvocationException)(Sub()
                Dim unused = InvokeService(Of String)("UnprotectSecret", "AQID")
            End Sub)
            Assert.IsInstanceOfType(Of CryptographicException)(corrupted.InnerException)
        End Sub

        ''' <summary>Prüft das Format neuer Hashes, zufälligen Salt und Passwortvergleich.</summary>
        <TestMethod>
        Public Sub CreatePasswordHash_UsesVersionedParametersAndRandomSalt()
            Dim first As String = InvokeService(Of String)("CreatePasswordHash", PasswordText)
            Dim second As String = InvokeService(Of String)("CreatePasswordHash", PasswordText)
            Dim parts As String() = first.Split("$"c)
            Assert.HasCount(8, parts)
            Assert.AreEqual("PBKDF2", parts(0))
            Assert.AreEqual("2", parts(1))
            Assert.AreEqual("SHA256", parts(2))
            Assert.AreEqual("100000", parts(3))
            Assert.AreEqual("16", parts(4))
            Assert.AreEqual("32", parts(5))
            Assert.HasCount(16, Convert.FromBase64String(parts(6)))
            Assert.HasCount(32, Convert.FromBase64String(parts(7)))
            Assert.AreNotEqual(first, second)
            Assert.IsTrue(InvokeService(Of Boolean)("VerifyPassword", PasswordText, first))
            Assert.IsFalse(InvokeService(Of Boolean)("VerifyPassword", "wrong-password", first))
        End Sub

        ''' <summary>Prüft fest definierte Altwerte beider bisher verwendeter Algorithmen.</summary>
        <TestMethod>
        <DataRow(Sha1Hash)>
        <DataRow(Sha256Hash)>
        Public Sub VerifyPassword_AcceptsLegacyAlgorithms(hash As String)
            Dim legacy As String = $"PBKDF2$100000${Salt}${hash}"
            Assert.IsTrue(InvokeService(Of Boolean)("VerifyPassword", PasswordText, legacy))
            Assert.IsFalse(InvokeService(Of Boolean)("VerifyPassword", "wrong-password", legacy))
        End Sub

        ''' <summary>Prüft die unabhängige Auswertung der gespeicherten Algorithmus- und Längenangaben.</summary>
        <TestMethod>
        Public Sub VerifyPassword_RejectsInvalidVersionOrParameters()
            Dim valid As String = $"PBKDF2$2$SHA256$100000$16$32${Salt}${Sha256Hash}"
            Dim sha1 As String = $"PBKDF2$2$SHA1$100000$16$32${Salt}${Sha1Hash}"
            Assert.IsTrue(InvokeService(Of Boolean)("VerifyPassword", PasswordText, valid))
            Assert.IsTrue(InvokeService(Of Boolean)("VerifyPassword", PasswordText, sha1))
            Assert.IsFalse(InvokeService(Of Boolean)("VerifyPassword", PasswordText, valid.Replace("$2$", "$3$")))
            Assert.IsFalse(InvokeService(Of Boolean)("VerifyPassword", PasswordText, valid.Replace("$SHA256$", "$SHA1$")))
            Assert.IsFalse(InvokeService(Of Boolean)("VerifyPassword", PasswordText, valid.Replace("$16$32$", "$15$32$")))
            Assert.IsFalse(InvokeService(Of Boolean)("VerifyPassword", PasswordText, valid.Replace("$100000$", "$0$")))
        End Sub

        ''' <summary>Prüft die explizite Migration und das Ausbleiben eines neuen Codes bei falschem Passwort.</summary>
        <TestMethod>
        Public Sub TryUpgradePasswordCode_VerifiesBeforeCreatingNewCode()
            Dim legacy As String = $"PBKDF2$100000${Salt}${Sha1Hash}"
            Dim original As String = InvokeService(Of String)("ProtectSecret", legacy)
            Using control As New Password()
                Dim text As TextBox = DirectCast(control.Controls.Find("TB", True)(0), TextBox)
                text.Text = "wrong-password"
                Dim upgraded As String = "previous"
                Assert.IsFalse(control.TryUpgradePasswordCode(original, upgraded))
                Assert.IsNull(upgraded)
                text.Text = PasswordText
                Assert.IsTrue(control.TryUpgradePasswordCode(original, upgraded))
                Assert.IsNotNull(upgraded)
                Assert.AreNotEqual(original, upgraded)
                Dim newHash As String = InvokeService(Of String)("UnprotectSecret", upgraded)
                Assert.StartsWith("PBKDF2$2$SHA256$", newHash)
                Assert.IsTrue(control.VerifyPasswordCode(upgraded))
                Assert.IsTrue(control.VerifyPasswordCode(original))
            End Using
        End Sub

        ''' <summary>Ruft eine interne Sicherheitsfunktion für die Prüfung ihrer gespeicherten Formate auf.</summary>
        ''' <typeparam name="T">Typ des erwarteten Rückgabewerts.</typeparam>
        ''' <param name="name">Name der aufzurufenden Funktion.</param>
        ''' <param name="arguments">Argumente für den Aufruf.</param>
        ''' <returns>Rückgabewert der Funktion.</returns>
        Private Shared Function InvokeService(Of T)(name As String, ParamArray arguments As Object()) As T
            Dim service As Type = GetType(Password).Assembly.GetType("SchlumpfSoft.ControlsNET.PasswordControl.SecurityService")
            Assert.IsNotNull(service)
            Dim method As MethodInfo = service.GetMethod(name, BindingFlags.Public Or BindingFlags.Static)
            Assert.IsNotNull(method)
            Return DirectCast(method.Invoke(Nothing, arguments), T)
        End Function
    End Class
End Namespace