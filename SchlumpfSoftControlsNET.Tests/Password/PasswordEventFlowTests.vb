' --------------------------------------------------------------------------------------------------------
' Datei: PasswordEventFlowTests.vb
' Author: Andreas Sauer
' Datum: 04.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Reflection
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.PasswordControl

Namespace SchlumpfSoftControlsNET.Tests.PasswordControl
    ''' <summary>Prüft die Ereignisse für bestätigte und abgelehnte Passworteingaben.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class PasswordEventFlowTests
        ''' <summary>Prüft, dass leere Eingaben nur das Validierungsereignis ohne Passwortdaten auslösen.</summary>
        <TestMethod>
        <DataRow("")>
        <DataRow("   ")>
        <DataRow(vbTab)>
        Public Sub Enter_EmptyInputRaisesOnlyValidationFailure(input As String)
            Using control As New Password()
                Dim text As TextBox = DirectCast(control.Controls.Find("TB", True)(0), TextBox)
                Dim changedCount As Int32 = 0
                Dim failedCount As Int32 = 0
                Dim eventSender As Object = Nothing
                Dim eventData As EventArgs = Nothing
                AddHandler control.PasswortChanged, Sub(sender, e) changedCount += 1
                AddHandler control.PasswordValidationFailed, Sub(sender, e)
                                                                 failedCount += 1
                                                                 eventSender = sender
                                                                 eventData = e
                                                             End Sub
                text.Text = input
                RaiseKeyDown(text, Keys.Enter)
                Assert.AreEqual(0, changedCount)
                Assert.AreEqual(1, failedCount)
                Assert.AreSame(control, eventSender)
                Assert.AreSame(EventArgs.Empty, eventData)
                Assert.AreEqual(input, text.Text)
            End Using
        End Sub

        ''' <summary>Prüft die einheitliche Schaltfläche für Maus und Tastatur sowie deren deaktivierten Zustand.</summary>
        <TestMethod>
        Public Sub VisibilityButton_TogglesMaskAndAccessibleAction()
            Using control As New Password()
                Dim text As TextBox = DirectCast(control.Controls.Find("TB", True)(0), TextBox)
                Dim button As Button = DirectCast(control.Controls.Find("PB", True)(0), Button)
                Assert.IsTrue(button.TabStop)
                Assert.IsTrue(text.UseSystemPasswordChar)
                Dim firstAction As String = button.AccessibleName
                Assert.IsNotNull(firstAction)
                Assert.AreNotEqual(String.Empty, firstAction)
                button.PerformClick()
                Assert.IsFalse(text.UseSystemPasswordChar)
                Assert.AreNotEqual(firstAction, button.AccessibleName)
                button.PerformClick()
                Assert.IsTrue(text.UseSystemPasswordChar)
                Assert.AreEqual(firstAction, button.AccessibleName)
                control.Enabled = False
                button.PerformClick()
                Assert.IsTrue(text.UseSystemPasswordChar)
            End Using
        End Sub

        ''' <summary>Prüft die standardmäßig deaktivierte und konfigurierbare Caps-Lock-Hinweisanzeige.</summary>
        <TestMethod>
        Public Sub CapsLockWarning_DefaultsToOffAndCanBeChanged()
            Using control As New Password()
                Assert.IsFalse(control.ShowCapsLockWarning)
                control.ShowCapsLockWarning = True
                Assert.IsTrue(control.ShowCapsLockWarning)
                control.ShowCapsLockWarning = False
                Assert.IsFalse(control.ShowCapsLockWarning)
            End Using
        End Sub
        ''' <summary>Prüft, dass ein gültiges Passwort einschließlich Randzeichen unverändert bestätigt wird.</summary>
        <TestMethod>
        Public Sub Enter_ValidInputRaisesOnlyVerifiablePasswordCode()
            Using control As New Password()
                Dim text As TextBox = DirectCast(control.Controls.Find("TB", True)(0), TextBox)
                Dim changedCount As Int32 = 0
                Dim failedCount As Int32 = 0
                Dim code As String = Nothing
                AddHandler control.PasswortChanged, Sub(sender, e)
                                                        changedCount += 1
                                                        code = e.PasswordCode
                                                    End Sub
                AddHandler control.PasswordValidationFailed, Sub(sender, e) failedCount += 1
                text.Text = " example-password "
                RaiseKeyDown(text, Keys.Enter)
                Assert.AreEqual(1, changedCount)
                Assert.AreEqual(0, failedCount)
                Assert.IsNotNull(code)
                Assert.IsTrue(control.VerifyPasswordCode(code))
                text.Text = "example-password"
                Assert.IsFalse(control.VerifyPasswordCode(code))
                control.ClearPassword()
                Assert.AreEqual(1, changedCount)
                Assert.AreEqual(0, failedCount)
            End Using
        End Sub

        ''' <summary>Prüft, dass andere Tasten und deaktivierte Controls keine Eingabeereignisse erzeugen.</summary>
        <TestMethod>
        Public Sub KeyDown_OtherKeyOrDisabledControlRaisesNoEvents()
            Using control As New Password()
                Dim text As TextBox = DirectCast(control.Controls.Find("TB", True)(0), TextBox)
                Dim count As Int32 = 0
                AddHandler control.PasswortChanged, Sub(sender, e) count += 1
                AddHandler control.PasswordValidationFailed, Sub(sender, e) count += 1
                text.Text = "example-password"
                RaiseKeyDown(text, Keys.A)
                control.Enabled = False
                RaiseKeyDown(text, Keys.Enter)
                text.Text = String.Empty
                RaiseKeyDown(text, Keys.Enter)
                Assert.AreEqual(0, count)
            End Using
        End Sub

        ''' <summary>Löst ein Tastenereignis am inneren Textfeld aus.</summary>
        ''' <param name="text">Das zu prüfende Textfeld.</param>
        ''' <param name="key">Die auszulösende Taste.</param>
        Private Shared Sub RaiseKeyDown(text As TextBox, key As Keys)
            Dim method As MethodInfo = GetType(TextBox).GetMethod("OnKeyDown", BindingFlags.Instance Or BindingFlags.NonPublic)
            Assert.IsNotNull(method)
            Dim unused = method.Invoke(text, New Object() {New KeyEventArgs(key)})
        End Sub
    End Class
End Namespace