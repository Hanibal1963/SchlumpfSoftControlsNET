' --------------------------------------------------------------------------------------------------------
' Datei: NotifyFormTests.vb
' Author: Andreas Sauer
' Datum: 15.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing
Imports System.Diagnostics
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.NotifyFormControl

Namespace SchlumpfSoftControlsNET.Tests.NotifyFormControl
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public Class NotifyFormTests

        ''' <summary>Ermittelt die tatsächliche Fenster-DPI für den Vergleich mit der Layoutgröße.</summary>
        ''' <param name="window">Handle des angezeigten Fensters.</param>
        ''' <returns>Die DPI des Fensters entsprechend seiner DPI-Awareness.</returns>
        <DllImport("user32.dll")>
        Private Shared Function GetDpiForWindow(window As IntPtr) As UInt32
        End Function

        ''' <summary>Prüft die simulierte fehlende Windows-API und die unveränderte Weitergabe sonstiger Fehler.</summary>
        <TestMethod>
        Public Sub ResolveWindowDpi_UsesFallbackOnlyForMissingEntryPoint()
            Dim template As Type = GetType(NotifyForm).Assembly.GetType("SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate")
            Assert.IsNotNull(template)
            Dim resolve As MethodInfo = template.GetMethod("ResolveWindowDpi", BindingFlags.NonPublic Or BindingFlags.Static)
            Assert.IsNotNull(resolve)
            Dim missingApi As Func(Of UInt32) = Function() As UInt32
                                                    Throw New EntryPointNotFoundException()
                                                End Function
            Dim systemDpi As Func(Of Single) = Function() 120.0F
            Dim fallback As Single = DirectCast(resolve.Invoke(Nothing, New Object() {missingApi, systemDpi}), Single)
            Assert.AreEqual(120.0F, fallback)

            Dim windowDpi As Func(Of UInt32) = Function() 144UI
            Dim unexpectedFallback As Func(Of Single) = Function() As Single
                                                            Throw New InvalidOperationException("Der Rückfallpfad darf nicht aufgerufen werden.")
                                                        End Function
            Dim actual As Single = DirectCast(resolve.Invoke(Nothing, New Object() {windowDpi, unexpectedFallback}), Single)
            Assert.AreEqual(144.0F, actual)

            Dim invalidWindowDpi As Func(Of UInt32) = Function() 0UI
            Dim exception = Assert.ThrowsExactly(Of TargetInvocationException)(Sub()
                                                                                   Dim unused = resolve.Invoke(Nothing, New Object() {invalidWindowDpi, systemDpi})
                                                                               End Sub)
            Dim unused1 = Assert.IsInstanceOfType(Of InvalidOperationException)(exception.InnerException)
        End Sub

        ''' <summary>Simuliert die fehlende API mit der tatsächlichen Gerätekontext-Abfrage eines Formulars.</summary>
        <STATestMethod>
        Public Sub ResolveWindowDpi_MissingApiUsesRealGraphicsDpi()
            Dim template As Type = GetType(NotifyForm).Assembly.GetType("SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate")
            Assert.IsNotNull(template)
            Dim resolve As MethodInfo = template.GetMethod("ResolveWindowDpi", BindingFlags.NonPublic Or BindingFlags.Static)
            Dim getSystemDpi As MethodInfo = template.GetMethod("GetSystemDpi", BindingFlags.NonPublic Or BindingFlags.Instance)
            Assert.IsNotNull(resolve)
            Assert.IsNotNull(getSystemDpi)
            Using popup As Form = DirectCast(Activator.CreateInstance(template, nonPublic:=True), Form)
                Dim missingApi As Func(Of UInt32) = Function() As UInt32
                                                        Throw New EntryPointNotFoundException()
                                                    End Function
                Dim systemDpi As Func(Of Single) = DirectCast([Delegate].CreateDelegate(GetType(Func(Of Single)), popup, getSystemDpi), Func(Of Single))
                Dim actual As Single = DirectCast(resolve.Invoke(Nothing, New Object() {missingApi, systemDpi}), Single)
                Using graphics As Graphics = popup.CreateGraphics()
                    Assert.AreEqual(graphics.DpiX, actual)
                End Using
            End Using
        End Sub

        ''' <summary>Prüft die Zielmonitorzuordnung und das zur Fenster-DPI passende Layout unmittelbar nach Show.</summary>
        <STATestMethod>
        Public Sub Show_UsesWindowDpiBeforeReservingPosition()
            Using notify As New NotifyForm()
                notify.ShowTime = 0
                Dim screen As Screen = Screen.FromPoint(Cursor.Position)
                notify.Show()
                Dim popup As Form = Nothing
                For Each candidate As Form In Application.OpenForms
                    If candidate.GetType().FullName = "SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate" Then popup = candidate
                Next
                Assert.IsNotNull(popup)
                Try
                    Dim dpi As UInt32 = GetDpiForWindow(popup.Handle)
                    Assert.IsGreaterThan(0UI, dpi)
                    Assert.AreEqual(screen.DeviceName, Screen.FromHandle(popup.Handle).DeviceName)
                    Dim flags As BindingFlags = BindingFlags.Instance Or BindingFlags.NonPublic
                    Dim picture As PictureBox = DirectCast(popup.GetType().GetField("PictureBoxImage", flags).GetValue(popup), PictureBox)
                    Dim message As RichTextBox = DirectCast(popup.GetType().GetField("RichTextBoxMessage", flags).GetValue(popup), RichTextBox)
                    Dim reservation As Rectangle = DirectCast(popup.GetType().GetField("_reservedBounds", flags).GetValue(popup), Rectangle)
                    Assert.AreEqual(CInt(Math.Round(504.0 * dpi / 96.0)), popup.Width)
                    Assert.AreEqual(CInt(Math.Round(92.0 * dpi / 96.0)), picture.Width)
                    Assert.AreEqual(picture.ClientSize, picture.Image.Size)
                    Assert.AreEqual(Control.DefaultFont.SizeInPoints, popup.Font.SizeInPoints, 0.01F)
                    Assert.AreEqual(popup.Font.SizeInPoints, message.Font.SizeInPoints, 0.01F)
                    Assert.AreEqual(popup.Size, reservation.Size)
                    Assert.IsTrue(screen.WorkingArea.Contains(reservation))
                Finally
                    popup.Close()
                End Try
            End Using
        End Sub

        ''' <summary>Prüft Leerwerte und die Höhenanpassung samt Platzreservierung langer Nachrichten.</summary>
        <STATestMethod>
        Public Sub Message_NullAndLongText_AdjustsHeightAndRetainsText()
            Using notify As New NotifyForm()
                notify.ShowTime = 0
                notify.Message = Nothing
                notify.Title = Nothing
                notify.Show()
                Dim emptyPopup As Form = Nothing
                For Each candidate As Form In Application.OpenForms
                    If candidate.GetType().FullName = "SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate" Then emptyPopup = candidate
                Next
                Assert.IsNotNull(emptyPopup)
                Dim flags As BindingFlags = BindingFlags.Instance Or BindingFlags.NonPublic
                Dim field As FieldInfo = emptyPopup.GetType().GetField("RichTextBoxMessage", flags)
                Assert.IsNotNull(field)
                Dim emptyText As RichTextBox = DirectCast(field.GetValue(emptyPopup), RichTextBox)
                Assert.AreEqual(String.Empty, emptyText.Text)
                Dim initialHeight As Int32 = emptyPopup.Height
                emptyPopup.Close()

                notify.Message = String.Concat(Enumerable.Repeat("Ein umgebrochener Satz mit mehreren Wörtern. ", 12))
                notify.Show()
                Dim mediumPopup As Form = Nothing
                For Each candidate As Form In Application.OpenForms
                    If candidate.GetType().FullName = "SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate" Then mediumPopup = candidate
                Next
                Assert.IsNotNull(mediumPopup)
                Try
                    Dim mediumText As RichTextBox = DirectCast(field.GetValue(mediumPopup), RichTextBox)
                    Dim lastPosition As Point = mediumText.GetPositionFromCharIndex(mediumText.TextLength - 1)
                    Assert.IsGreaterThan(initialHeight, mediumPopup.Height)
                    Assert.IsLessThanOrEqualTo(mediumText.ClientSize.Height, lastPosition.Y + mediumText.Font.Height)
                Finally
                    mediumPopup.Close()
                End Try

                notify.Message = String.Concat(Enumerable.Repeat("Eine lange Nachricht mit mehreren umgebrochenen Wörtern. ", 40))
                notify.Show()
                Dim popup As Form = Nothing
                For Each candidate As Form In Application.OpenForms
                    If candidate.GetType().FullName = "SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate" Then popup = candidate
                Next
                Assert.IsNotNull(popup)
                Try
                    Dim text As RichTextBox = DirectCast(field.GetValue(popup), RichTextBox)
                    Assert.AreEqual(notify.Message, text.Text)
                    Assert.IsGreaterThan(initialHeight, popup.Height)
                    Assert.IsLessThanOrEqualTo(Screen.FromPoint(Cursor.Position).WorkingArea.Height, popup.Height)
                    Dim reservation As FieldInfo = popup.GetType().GetField("_reservedBounds", flags)
                    Assert.IsNotNull(reservation)
                    Assert.AreEqual(popup.Height, DirectCast(reservation.GetValue(popup), Rectangle).Height)
                Finally
                    popup.Close()
                End Try
            End Using
        End Sub

        ''' <summary>Prüft Vorschaugröße, Wiederverwendung, Erneuerung und Freigabe ohne Entsorgen des Ressourcenbildes.</summary>
        <STATestMethod>
        Public Sub IconPreview_ReusesAndReplacesOwnedBitmap()
            Using notify As New NotifyForm()
                notify.ShowTime = 0
                notify.Show()
                Dim popup As Form = Nothing
                For Each candidate As Form In Application.OpenForms
                    If candidate.GetType().FullName = "SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate" Then popup = candidate
                Next
                Assert.IsNotNull(popup)
                Dim flags As BindingFlags = BindingFlags.Instance Or BindingFlags.NonPublic
                Dim pictureField As FieldInfo = popup.GetType().GetField("PictureBoxImage", flags)
                Dim sourceField As FieldInfo = popup.GetType().GetField("_iconSource", flags)
                Assert.IsNotNull(pictureField)
                Assert.IsNotNull(sourceField)
                Dim picture As PictureBox = DirectCast(pictureField.GetValue(popup), PictureBox)
                Dim source As Image = DirectCast(sourceField.GetValue(popup), Image)
                Dim first As Bitmap = DirectCast(picture.Image, Bitmap)
                Try
                    Assert.IsNotNull(source)
                    Assert.IsNotNull(first)
                    Assert.AreNotSame(source, first)
                    Assert.AreEqual(picture.ClientSize, first.Size)
                    picture.Refresh()
                    Assert.AreSame(first, picture.Image)
                    picture.Size = New Size(48, 48)
                    Dim second As Bitmap = DirectCast(picture.Image, Bitmap)
                    Assert.AreNotSame(first, second)
                    Assert.AreEqual(New Size(48, 48), second.Size)
                    Dim unused = Assert.ThrowsExactly(Of ArgumentException)(Sub()
                                                                                 Dim pixel = first.GetPixel(0, 0)
                                                                             End Sub)
                    Assert.IsGreaterThan(0, source.Width)
                    popup.Close()
                    Dim unused2 = Assert.ThrowsExactly(Of ArgumentException)(Sub()
                                                                                  Dim pixel = second.GetPixel(0, 0)
                                                                              End Sub)
                    Assert.IsGreaterThan(0, source.Width)
                Finally
                    If Not popup.IsDisposed Then popup.Close()
                End Try
            End Using
        End Sub

        ''' <summary>Prüft Stapelplätze mit negativem Monitorursprung, Abstand, Platzmangel und freier Lücke.</summary>
        <TestMethod>
        Public Sub Positioning_UsesWorkingAreaAndReusesFreeSlots()
            Dim template As Type = GetType(NotifyForm).Assembly.GetType("SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate")
            Assert.IsNotNull(template)
            Dim find As MethodInfo = Nothing
            For Each candidate As MethodInfo In template.GetMethods(BindingFlags.NonPublic Or BindingFlags.Static)
                If candidate.Name = "FindAvailableBounds" AndAlso candidate.GetParameters().Length = 3 Then find = candidate
            Next
            Assert.IsNotNull(find)
            Dim area As New Rectangle(-1200, -200, 800, 500)
            Dim size As New Size(300, 150)
            Dim occupied As New List(Of Rectangle)
            Dim first As Rectangle = DirectCast(find.Invoke(Nothing, New Object() {area, size, occupied}), Rectangle)
            Assert.AreEqual(New Rectangle(-700, 150, 300, 150), first)
            occupied.Add(first)
            Dim second As Rectangle = DirectCast(find.Invoke(Nothing, New Object() {area, size, occupied}), Rectangle)
            Assert.AreEqual(New Rectangle(-700, -10, 300, 150), second)
            occupied.Add(second)
            Dim third As Rectangle = DirectCast(find.Invoke(Nothing, New Object() {area, size, occupied}), Rectangle)
            Assert.AreEqual(New Rectangle(-700, -170, 300, 150), third)
            occupied.Add(third)
            Dim full As Rectangle = DirectCast(find.Invoke(Nothing, New Object() {area, size, occupied}), Rectangle)
            Assert.AreEqual(Rectangle.Empty, full)
            Dim unused = occupied.Remove(second)
            Dim reused As Rectangle = DirectCast(find.Invoke(Nothing, New Object() {area, size, occupied}), Rectangle)
            Assert.AreEqual(second, reused)
            Dim tooWide As Rectangle = DirectCast(find.Invoke(Nothing, New Object() {area, New Size(801, 100), occupied}), Rectangle)
            Assert.AreEqual(Rectangle.Empty, tooWide)
        End Sub

        ''' <summary>Prüft die Ausrichtung und Stapelrichtung aller unterstützten Ecken.</summary>
        <TestMethod>
        Public Sub Positioning_SupportsAllCorners()
            Dim template As Type = GetType(NotifyForm).Assembly.GetType("SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate")
            Assert.IsNotNull(template)
            Dim find As MethodInfo = Nothing
            For Each candidate As MethodInfo In template.GetMethods(BindingFlags.NonPublic Or BindingFlags.Static)
                If candidate.Name = "FindAvailableBounds" AndAlso candidate.GetParameters().Length = 4 Then find = candidate
            Next
            Assert.IsNotNull(find)
            Dim area As New Rectangle(100, 50, 800, 500)
            Dim size As New Size(300, 150)
            Dim occupied As New List(Of Rectangle)
            Dim topLeft As Rectangle = DirectCast(find.Invoke(Nothing, New Object() {area, size, occupied, NotifyFormPosition.TopLeft}), Rectangle)
            Dim topRight As Rectangle = DirectCast(find.Invoke(Nothing, New Object() {area, size, occupied, NotifyFormPosition.TopRight}), Rectangle)
            Dim bottomLeft As Rectangle = DirectCast(find.Invoke(Nothing, New Object() {area, size, occupied, NotifyFormPosition.BottomLeft}), Rectangle)
            Dim bottomRight As Rectangle = DirectCast(find.Invoke(Nothing, New Object() {area, size, occupied, NotifyFormPosition.BottomRight}), Rectangle)
            Assert.AreEqual(New Rectangle(100, 50, 300, 150), topLeft)
            Assert.AreEqual(New Rectangle(600, 50, 300, 150), topRight)
            Assert.AreEqual(New Rectangle(100, 400, 300, 150), bottomLeft)
            Assert.AreEqual(New Rectangle(600, 400, 300, 150), bottomRight)
            occupied.Add(topLeft)
            Dim nextTopLeft As Rectangle = DirectCast(find.Invoke(Nothing, New Object() {area, size, occupied, NotifyFormPosition.TopLeft}), Rectangle)
            Assert.AreEqual(New Rectangle(100, 210, 300, 150), nextTopLeft)
        End Sub

        ''' <summary>Prüft, dass ein nicht vorhandener benannter Monitor als Konfigurationsfehler gemeldet wird.</summary>
        <STATestMethod>
        Public Sub Show_NamedMonitorMustExist()
            Using notify As New NotifyForm()
                notify.ShowTime = 0
                notify.Monitor = NotifyFormMonitor.Named
                notify.MonitorName = "\\.\DISPLAY_DOES_NOT_EXIST"
                Dim unused = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() notify.Show())
            End Using
        End Sub

        ''' <summary>Prüft, dass ein vollständig belegter Zielmonitor durch Show ausdrücklich gemeldet wird.</summary>
        <STATestMethod>
        Public Sub Show_FullMonitorThrowsAndCanRetryAfterRelease()
            Dim template As Type = GetType(NotifyForm).Assembly.GetType("SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate")
            Assert.IsNotNull(template)
            Dim field As FieldInfo = template.GetField("_positions", BindingFlags.NonPublic Or BindingFlags.Static)
            Assert.IsNotNull(field)
            Dim positions = DirectCast(field.GetValue(Nothing), Dictionary(Of String, List(Of Rectangle)))
            Dim screen As Screen = Screen.FromPoint(Cursor.Position)
            Dim occupied As List(Of Rectangle) = Nothing
            Dim reservationKey As String = $"{screen.DeviceName}|3"
            Dim created As Boolean = Not positions.TryGetValue(reservationKey, occupied)
            If created Then
                occupied = New List(Of Rectangle)()
                positions.Add(reservationKey, occupied)
            End If
            occupied.Add(screen.WorkingArea)
            Using notify As New NotifyForm()
                notify.ShowTime = 0
                Try
                    Dim unused = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() notify.Show())
                Finally
                    Dim unused = occupied.Remove(screen.WorkingArea)
                    If created Then
                        Dim unused2 = positions.Remove(reservationKey)
                    End If
                End Try
                notify.Show()
                Dim popup As Form = Nothing
                For Each candidate As Form In Application.OpenForms
                    If candidate.GetType() Is template Then popup = candidate
                Next
                Assert.IsNotNull(popup)
                popup.Close()
            End Using
        End Sub

        ''' <summary>Prüft echte Fensterreservierung und Wiederverwendung nach dem Schließen.</summary>
        <STATestMethod>
        Public Sub Show_ReservesDistinctPositionsAndReusesClosedSlot()
            Using notify As New NotifyForm()
                notify.ShowTime = 0
                Dim popups As New List(Of Form)
                Try
                    notify.Show()
                    notify.Show()
                    For Each candidate As Form In Application.OpenForms
                        If candidate.GetType().FullName = "SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate" Then popups.Add(candidate)
                    Next
                    Assert.HasCount(2, popups)
                    Dim field As FieldInfo = popups(0).GetType().GetField("_reservedBounds", BindingFlags.Instance Or BindingFlags.NonPublic)
                    Assert.IsNotNull(field)
                    Dim first As Rectangle = DirectCast(field.GetValue(popups(0)), Rectangle)
                    Dim second As Rectangle = DirectCast(field.GetValue(popups(1)), Rectangle)
                    Assert.IsFalse(first.IntersectsWith(second))
                    Assert.IsTrue(Screen.FromPoint(Cursor.Position).WorkingArea.Contains(first))
                    popups(0).Close()
                    notify.Show()
                    Dim replacement As Form = Nothing
                    For Each candidate As Form In Application.OpenForms
                        If candidate.GetType() Is popups(1).GetType() AndAlso candidate IsNot popups(1) Then replacement = candidate
                    Next
                    Assert.IsNotNull(replacement)
                    popups.Add(replacement)
                    Assert.AreEqual(first, DirectCast(field.GetValue(replacement), Rectangle))
                Finally
                    For Each popup As Form In popups
                        If Not popup.IsDisposed Then popup.Close()
                    Next
                End Try
            End Using
        End Sub

        ''' <summary>Prüft, dass wiederholtes Ausblenden die Einblendtimer beendet und Ausblendschritte zulässt.</summary>
        <STATestMethod>
        Public Sub Animation_RepeatedFadeOutStopsFadeInAndAdvancesOnce()
            Using notify As New NotifyForm()
                notify.ShowTime = 0
                notify.Show()
                Dim popup As Form = Nothing
                For Each candidate As Form In Application.OpenForms
                    If candidate.GetType().FullName = "SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate" Then popup = candidate
                Next
                Assert.IsNotNull(popup)
                Try
                    popup.Opacity = 0.8
                    Dim flags As BindingFlags = BindingFlags.Instance Or BindingFlags.NonPublic
                    Dim fadeIn As System.Windows.Forms.Timer = DirectCast(popup.GetType().GetField("_fadeInTimer", flags).GetValue(popup), System.Windows.Forms.Timer)
                    Dim slide As System.Windows.Forms.Timer = DirectCast(popup.GetType().GetField("_slideTimer", flags).GetValue(popup), System.Windows.Forms.Timer)
                    Dim fadeOut As System.Windows.Forms.Timer = DirectCast(popup.GetType().GetField("_fadeOutTimer", flags).GetValue(popup), System.Windows.Forms.Timer)
                    Dim unused = InvokePrivateMethod(popup, "BeginFadeOut")
                    Dim unused2 = InvokePrivateMethod(popup, "BeginFadeOut")
                    Assert.IsFalse(fadeIn.Enabled)
                    Assert.IsFalse(slide.Enabled)
                    Assert.IsTrue(fadeOut.Enabled)
                    Dim before As Double = popup.Opacity
                    Dim unused3 = InvokePrivateMethod(popup, "FadeOutTimer_Tick", fadeOut, EventArgs.Empty)
                    Assert.AreEqual(before - 0.1, popup.Opacity, 0.02)
                    Dim unused4 = InvokePrivateMethod(popup, "FadeInTimer_Tick", fadeIn, EventArgs.Empty)
                    Assert.AreEqual(before - 0.1, popup.Opacity, 0.02)
                Finally
                    popup.Close()
                End Try
            End Using
        End Sub

        ''' <summary>Prüft, dass ein abgebrochenes Schließen das Popup sichtbar und erneut schließbar lässt.</summary>
        <STATestMethod>
        Public Sub Animation_CancelledCloseRestoresVisibleState()
            Using notify As New NotifyForm()
                notify.ShowTime = 0
                notify.Show()
                Dim popup As Form = Nothing
                For Each candidate As Form In Application.OpenForms
                    If candidate.GetType().FullName = "SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate" Then popup = candidate
                Next
                Assert.IsNotNull(popup)
                Dim handler As FormClosingEventHandler = Sub(sender, e) e.Cancel = True
                AddHandler popup.FormClosing, handler
                Try
                    popup.Opacity = 0.1
                    Dim unused = InvokePrivateMethod(popup, "BeginFadeOut")
                    Dim unused2 = InvokePrivateMethod(popup, "FadeOutTimer_Tick", Nothing, EventArgs.Empty)
                    Assert.IsFalse(popup.IsDisposed)
                    Assert.AreEqual(1.0, popup.Opacity, 0.02)
                    Dim state As FieldInfo = popup.GetType().GetField("_animationState", BindingFlags.Instance Or BindingFlags.NonPublic)
                    Assert.IsNotNull(state)
                    Assert.AreEqual("Visible", state.GetValue(popup).ToString())
                Finally
                    RemoveHandler popup.FormClosing, handler
                    popup.Close()
                End Try
                Assert.IsTrue(popup.IsDisposed)
            End Using
        End Sub

        ''' <summary>Prüft den Schutz während der Initialisierung sowie mehrere reguläre Fenster derselben Instanz.</summary>
        <STATestMethod>
        Public Sub Show_RejectsReentryButAllowsSubsequentWindows()
            Using notify As New NotifyForm()
                notify.ShowTime = 0
                Dim field As FieldInfo = GetType(NotifyForm).GetField("_showInProgress", BindingFlags.Instance Or BindingFlags.NonPublic)
                Assert.IsNotNull(field)
                field.SetValue(notify, True)
                Dim unused = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() notify.Show())
                field.SetValue(notify, False)
                Dim popups As New List(Of Form)
                Try
                    notify.Show()
                    notify.Show()
                    For Each candidate As Form In Application.OpenForms
                        If candidate.GetType().FullName = "SchlumpfSoft.ControlsNET.NotifyFormControl.FormTemplate" Then popups.Add(candidate)
                    Next
                    Assert.HasCount(2, popups)
                    Assert.AreNotSame(popups(0), popups(1))
                Finally
                    For Each popup As Form In popups
                        popup.Close()
                    Next
                End Try
            End Using
        End Sub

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

		<TestMethod>
		Public Sub NotifyFormThemes_ProvideExistingDesignValues()
			Assert.AreEqual(Color.White, NotifyFormThemes.Bright.BackgroundColor)
			Assert.AreEqual(Color.Gray, NotifyFormThemes.Bright.TitleBarColor)
			Assert.AreEqual(Color.LightBlue, NotifyFormThemes.Colorful.BackgroundColor)
			Assert.AreEqual(Color.LightSeaGreen, NotifyFormThemes.Colorful.TitleBarColor)
			Assert.AreEqual(Color.FromArgb(83, 79, 75), NotifyFormThemes.Dark.BackgroundColor)
			Assert.AreEqual(Color.FromArgb(60, 57, 54), NotifyFormThemes.Dark.TitleBarColor)
			Assert.IsNotNull(NotifyFormThemes.Bright.Font)
			Assert.IsNotNull(NotifyFormThemes.Bright.Icons.Information)
		End Sub

		<TestMethod>
		Public Sub ExplicitTheme_TakesPrecedenceOverDesign()
			Using customFont As New Font(Control.DefaultFont.FontFamily, 12.0F, FontStyle.Bold)
				Using information As New Bitmap(1, 1), question As New Bitmap(1, 1), criticalError As New Bitmap(1, 1), exclamation As New Bitmap(1, 1)
					Dim icons As New NotifyFormIconSet(information, question, criticalError, exclamation)
					Dim customTheme As New NotifyFormTheme(Color.Pink, Color.Pink, Color.Purple, Color.Yellow, customFont, icons)
					Using notify As New NotifyForm()
						notify.Design = NotifyFormDesign.Dark
						notify.Theme = customTheme
						Dim unused = InvokePrivateMethod(notify, "SetFormDesign")

						Assert.AreEqual(Color.Pink, GetTemplateField(Of Color)("BackgroundColor"))
						Assert.AreEqual(Color.Purple, GetTemplateField(Of Color)("TitleBarColor"))
						Assert.AreEqual(Color.Yellow, GetTemplateField(Of Color)("FontColor"))
						Assert.AreSame(customFont, GetTemplateField(Of Font)("PopupFont"))
					End Using
				End Using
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
