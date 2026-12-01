' --------------------------------------------------------------------------------------------------------
' Datei: NotifyFormTests.vb
' Author: Andreas Sauer
' Datum: 15.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing
Imports System.Diagnostics
Imports System.Reflection
Imports System.Windows.Forms
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.NotifyFormControl

Namespace SchlumpfSoftControlsNET.Tests.NotifyFormControl
    <TestClass>
    Public Class NotifyFormTests

        ''' <summary>Prüft die Freigabe aller laufenden Timer bei schnellem Öffnen und Schließen.</summary>
        <STATestMethod>
        Public Sub Show_ImmediateClose_DisposesAllTimers()
            Using notify As New NotifyForm()
                notify.ShowTime = 5000
                For iteration As Int32 = 1 To 3
                    notify.Show()
                    Dim popup As Form = Nothing
                    For Each candidate As Form In Application.OpenForms
                        If candidate.GetType().FullName = "SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate" Then popup = candidate
                    Next
                    Assert.IsNotNull(popup)
                    Dim flags As BindingFlags = BindingFlags.Instance Or BindingFlags.NonPublic
                    Dim names As String() = {"_slideTimer", "_fadeInTimer", "_fadeOutTimer", "_autoCloseTimer"}
                    Dim timers As New List(Of System.Windows.Forms.Timer)
                    For Each name As String In names
                        Dim field As FieldInfo = popup.GetType().GetField(name, flags)
                        Assert.IsNotNull(field)
                        timers.Add(DirectCast(field.GetValue(popup), System.Windows.Forms.Timer))
                    Next
                    Assert.IsTrue(timers(0).Enabled)
                    Assert.IsTrue(timers(1).Enabled)
                    Assert.IsTrue(timers(3).Enabled)
                    popup.Close()
                    Assert.IsTrue(popup.IsDisposed)
                    For Each timer As System.Windows.Forms.Timer In timers
                        Assert.IsFalse(timer.Enabled)
                    Next
                    Application.DoEvents()
                Next
            End Using
        End Sub

        ''' <summary>Prüft das tatsächliche automatische Schließen über die Windows-Nachrichtenschleife.</summary>
        <STATestMethod>
        Public Sub Show_PositiveDuration_ClosesAndDisposesPopup()
            Using notify As New NotifyForm()
                notify.ShowTime = 50
                notify.Show()
                Dim popup As Form = Nothing
                For Each candidate As Form In Application.OpenForms
                    If candidate.GetType().FullName = "SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate" Then popup = candidate
                Next
                Assert.IsNotNull(popup)
                Try
                    Dim clock As Stopwatch = Stopwatch.StartNew()
                    While Not popup.IsDisposed AndAlso clock.Elapsed < TimeSpan.FromSeconds(5)
                        Application.DoEvents()
                        System.Threading.Thread.Sleep(10)
                    End While
                    Assert.IsTrue(popup.IsDisposed, "Das Popup wurde nach Ablauf der Anzeigedauer nicht geschlossen.")
                Finally
                    If Not popup.IsDisposed Then popup.Close()
                End Try
            End Using
        End Sub

        ''' <summary>Prüft, dass ShowTime null keinen automatischen Schließtimer startet.</summary>
        <STATestMethod>
        Public Sub Show_ZeroDuration_DoesNotStartAutoClose()
            Using notify As New NotifyForm()
                notify.ShowTime = 0
                notify.Show()
                Dim popup As Form = Nothing
                For Each candidate As Form In Application.OpenForms
                    If candidate.GetType().FullName = "SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate" Then popup = candidate
                Next
                Assert.IsNotNull(popup)
                Try
                    Dim field As FieldInfo = popup.GetType().GetField("_autoCloseTimer", BindingFlags.Instance Or BindingFlags.NonPublic)
                    Assert.IsNotNull(field)
                    Dim timer As System.Windows.Forms.Timer = DirectCast(field.GetValue(popup), System.Windows.Forms.Timer)
                    Assert.IsFalse(timer.Enabled)
                Finally
                    popup.Close()
                End Try
            End Using
        End Sub

        <TestMethod>
        Public Sub Constructor_SetsExpectedDefaults()
            Using notify As New NotifyForm()
                Assert.AreEqual("Titel", notify.Title)
                Assert.AreEqual("Mitteilung", notify.Message)
                Assert.AreEqual(NotifyFormDesign.Bright, notify.Design)
                Assert.AreEqual(NotifyFormStyle.Information, notify.Style)
                Assert.AreEqual(5000, notify.ShowTime)
            End Using
        End Sub

        <TestMethod>
        Public Sub Properties_CanBeSetAndReadBack()
            Using notify As New NotifyForm()
                notify.Title = "Mein Titel"
                notify.Message = "Meine Mitteilung"
                notify.Design = NotifyFormDesign.Colorful
                notify.Style = NotifyFormStyle.CriticalError
                notify.ShowTime = 2500

                Assert.AreEqual("Mein Titel", notify.Title)
                Assert.AreEqual("Meine Mitteilung", notify.Message)
                Assert.AreEqual(NotifyFormDesign.Colorful, notify.Design)
                Assert.AreEqual(NotifyFormStyle.CriticalError, notify.Style)
                Assert.AreEqual(2500, notify.ShowTime)
            End Using
        End Sub

        <TestMethod>
        Public Sub SetFormDesign_Bright_AppliesExpectedColorsToTemplate()
            Using notify As New NotifyForm()
                notify.Design = NotifyFormDesign.Bright
                Dim unused = InvokePrivateMethod(notify, "SetFormDesign")

                Assert.AreEqual(Color.White, GetTemplateField(Of Color)("BackgroundColor"))
                Assert.AreEqual(Color.White, GetTemplateField(Of Color)("TextFieldColor"))
                Assert.AreEqual(Color.Gray, GetTemplateField(Of Color)("TitleBarColor"))
                Assert.AreEqual(Color.Black, GetTemplateField(Of Color)("FontColor"))
            End Using
        End Sub

        <TestMethod>
        Public Sub SetFormDesign_Colorful_AppliesExpectedColorsToTemplate()
            Using notify As New NotifyForm()
                notify.Design = NotifyFormDesign.Colorful
                Dim unused = InvokePrivateMethod(notify, "SetFormDesign")

                Assert.AreEqual(Color.LightBlue, GetTemplateField(Of Color)("BackgroundColor"))
                Assert.AreEqual(Color.LightBlue, GetTemplateField(Of Color)("TextFieldColor"))
                Assert.AreEqual(Color.LightSeaGreen, GetTemplateField(Of Color)("TitleBarColor"))
                Assert.AreEqual(Color.White, GetTemplateField(Of Color)("FontColor"))
            End Using
        End Sub

        <TestMethod>
        Public Sub SetFormDesign_Dark_AppliesExpectedColorsToTemplate()
            Using notify As New NotifyForm()
                notify.Design = NotifyFormDesign.Dark
                Dim unused = InvokePrivateMethod(notify, "SetFormDesign")

                Assert.AreEqual(Color.FromArgb(83, 79, 75), GetTemplateField(Of Color)("BackgroundColor"))
                Assert.AreEqual(Color.FromArgb(83, 79, 75), GetTemplateField(Of Color)("TextFieldColor"))
                Assert.AreEqual(Color.FromArgb(60, 57, 54), GetTemplateField(Of Color)("TitleBarColor"))
                Assert.AreEqual(Color.White, GetTemplateField(Of Color)("FontColor"))
            End Using
        End Sub

        <TestMethod>
        Public Sub SetFormImage_ReturnsExpectedImageForEachStyle()
            Using notify As New NotifyForm()
                notify.Style = NotifyFormStyle.Information
                Dim infoImage As Image = CType(InvokePrivateMethod(notify, "SetFormImage"), Image)
                Assert.IsNotNull(infoImage)

                notify.Style = NotifyFormStyle.Question
                Dim questionImage As Image = CType(InvokePrivateMethod(notify, "SetFormImage"), Image)
                Assert.IsNotNull(questionImage)

                notify.Style = NotifyFormStyle.CriticalError
                Dim errorImage As Image = CType(InvokePrivateMethod(notify, "SetFormImage"), Image)
                Assert.IsNotNull(errorImage)

                notify.Style = NotifyFormStyle.Exclamation
                Dim warningImage As Image = CType(InvokePrivateMethod(notify, "SetFormImage"), Image)
                Assert.IsNotNull(warningImage)
            End Using
        End Sub

        Private Shared Function GetTemplateField(Of T)(fieldName As String) As T
            Dim targetType As Type = GetType(NotifyForm).Assembly.GetType("SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate")
            Assert.IsNotNull(targetType, "Typ 'FormTemplate' wurde nicht gefunden.")
            Dim field As FieldInfo = targetType.GetField(fieldName, BindingFlags.Public Or BindingFlags.NonPublic Or BindingFlags.Static)
            Assert.IsNotNull(field, $"Feld '{fieldName}' in FormTemplate wurde nicht gefunden.")
            Return CType(field.GetValue(Nothing), T)
        End Function

        Private Shared Function InvokePrivateMethod(target As Object, methodName As String, ParamArray args As Object()) As Object
            Dim flags As BindingFlags = BindingFlags.Instance Or BindingFlags.NonPublic
            Dim m As MethodInfo = target.GetType().GetMethod(methodName, flags)
            Assert.IsNotNull(m, $"Methode '{methodName}' wurde nicht gefunden.")
            Return m.Invoke(target, args)
        End Function
    End Class
End Namespace
