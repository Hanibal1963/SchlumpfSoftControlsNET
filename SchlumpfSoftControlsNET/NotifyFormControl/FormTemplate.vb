' --------------------------------------------------------------------------------------------------------
' Datei: FormTemplate.vb
' Author: Andreas Sauer
' Datum: 06.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Windows.Forms
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.ComponentModel
Imports System.Collections.Generic
Imports System.Runtime.InteropServices

Namespace NotifyFormControl

	''' <summary>Formularvorlage für die Anzeige eines Benachrichtigungsfensters (Popup) mit Titel, Symbol und Nachricht.</summary>
	Friend NotInheritable Class FormTemplate

        Inherits Form

#Region "Variablen"

		''' <summary>Hintergrundfarbe des Benachrichtigungsformulars.</summary>
		Public Shared BackgroundColor As Color

		''' <summary>Schriftfarbe für den Titel und die Nachricht.</summary>
		Public Shared FontColor As Color

		''' <summary>Symbolbild, das im Benachrichtigungsfenster angezeigt wird.</summary>
		Public Shared Image As Image

		''' <summary>Textnachricht, die im Benachrichtigungsfenster dargestellt wird.</summary>
		Public Shared Message As String

		''' <summary>Wartezeit in Millisekunden bis zum automatischen Schließen; der Wert 0 deaktiviert das automatische Schließen.</summary>
		Public Shared ShowTime As Int32

		''' <summary>Hintergrundfarbe des Nachrichtentextfeldes.</summary>
		Public Shared TextFieldColor As Color

		''' <summary>Titeltext für die Titelleiste des Benachrichtigungsfensters.</summary>
		Public Shared Title As String

		''' <summary>Hintergrundfarbe der Titelleiste.</summary>
		Public Shared TitleBarColor As Color

		''' <summary>Ecke der Arbeitsfläche, an der das Fenster angezeigt wird.</summary>
		Public Shared Position As NotifyFormPosition

		''' <summary>Legt den Zielmonitor für die Anzeige des Fensters fest.</summary>
		Public Shared Monitor As NotifyFormMonitor

		''' <summary>Gerätename des Zielmonitors für die Auswahl eines benannten Monitors.</summary>
		Public Shared MonitorName As String

		''' <summary>Schaltflächenähnliches Label zum Schließen des Benachrichtigungsfensters.</summary>
		Private ReadOnly LabelClose As New Label

		''' <summary>Label-Steuerelement zur Anzeige des Fenstertitels.</summary>
		Private ReadOnly LabelTitle As New Label

		''' <summary>Trenn-Panel zwischen dem Symbolbereich und dem Nachrichtentext.</summary>
		Private ReadOnly PanelSpacer As New Panel

		''' <summary>Panel der Titelleiste mit Titel und Schließen-Label.</summary>
		Private ReadOnly PanelTitle As New Panel

		''' <summary>PictureBox zur Anzeige des für die Benachrichtigung festgelegten Symbols.</summary>
		Private ReadOnly PictureBoxImage As New PictureBox

		''' <summary>Unveränderte Ressourcenreferenz für die Lebensdauer dieses Fensters.</summary>
		Private _iconSource As Image

        ''' <summary>Im Fensterbesitz befindliche Vorschau für die aktuelle Bildgröße.</summary>
        Private _scaledIcon As Bitmap

        Private ReadOnly RichTextBoxMessage As New RichTextBox ' RichTextBox zur Anzeige der Nachricht.

		' Timer laufen auf dem Formularthread und gehören zur Lebensdauer des Formulars.
		''' <summary>Steuert die Einblendanimation des Benachrichtigungsfensters auf dem Formularthread.</summary>
		Private ReadOnly _slideTimer As New System.Windows.Forms.Timer()

		''' <summary>Steuert die Ausblendanimation des Benachrichtigungsfensters auf dem Formularthread.</summary>
		Private ReadOnly _fadeOutTimer As New System.Windows.Forms.Timer()

		''' <summary>Steuert die Einblendanimation des Benachrichtigungsfensters auf dem Formularthread.</summary>
		Private ReadOnly _fadeInTimer As New System.Windows.Forms.Timer()

        ''' <summary>Steuert die automatische Schließverzögerung auf dem Formularthread.</summary>
        Private ReadOnly _autoCloseTimer As New System.Windows.Forms.Timer()

		''' <summary>Horizontale Zielposition, die während der Einblendanimation angefahren wird.</summary>
		Private _slideTargetX As Int32

		''' <summary>Richtung der horizontalen Bewegung während der Einblendanimation.</summary>
		Private _slideDirection As Int32

        ''' <summary>Schützt monitorbezogene Platzreservierungen auch bei mehreren UI-Threads.</summary>
        Private Shared ReadOnly _positionLock As New Object()

        ''' <summary>Belegte Zielrechtecke je Monitor, unabhängig von der momentanen Animation.</summary>
        Private Shared ReadOnly _positions As New Dictionary(Of String, List(Of Rectangle))(StringComparer.OrdinalIgnoreCase)

        ''' <summary>Monitor der eigenen Reservierung; Nothing bezeichnet keine Reservierung.</summary>
        Private _monitorName As String

        ''' <summary>Für dieses Fenster reservierter Zielbereich.</summary>
        Private _reservedBounds As Rectangle

        ''' <summary>Skalierungsfaktor der Ausgangsmaße für die DPI des Fensters.</summary>
        Private _layoutScale As Single = 1.0F

		''' <summary>Aktuelle Phase der Animation auf dem Formularthread.</summary>
		Private _animationState As AnimationState = AnimationState.Created

#End Region

		''' <summary>Fasen des Fensters; Ein- und Ausblenden dürfen nicht gleichzeitig laufen.</summary>
		Private Enum AnimationState
			Created
			Entering
			Visible
			Exiting
			Closed
		End Enum

		''' <summary>Ermittelt die DPI entsprechend dem Bewusstseinskontext eines Fensters unter Windows 10 oder neuer.</summary>
		''' <param name="window">Handle des zu messenden Fensters.</param>
		''' <returns>Fenster-DPI oder 0 bei ungültigem Handle.</returns>
		<DllImport("user32.dll")>
		Private Shared Function GetDpiForWindow(window As IntPtr) As UInt32
		End Function

#Region "Öffentliche Methoden"

		''' <summary>
		''' Initialisiert die Form-Eigenschaften und zeigt das Popup-Fenster an.
		''' </summary>
		Public Sub Initialize()
            Dim initialFont As Font = Me.Font
            With Me
                .MaximizeBox = False
                .MinimizeBox = False
                .BackColor = BackgroundColor
                .ForeColor = FontColor
                .Size = New Size(504, 138)
                .FormBorderStyle = FormBorderStyle.None
                .StartPosition = FormStartPosition.Manual
                .AutoScaleMode = AutoScaleMode.None
            End With
            Dim screen As Screen = ResolveMonitor()
            Me.Location = New Point(screen.WorkingArea.Right - Me.Width, screen.WorkingArea.Top)
            Me.InitializeControls()
            Me.ScaleForWindowDpi()
            ' Der Punktwert der Anwendungsschrift darf beim Erzeugen auf einem anderen Monitor nicht schrumpfen.
            Me.Font = initialFont
            Me.AdjustMessageHeight(screen.WorkingArea.Height)
            Me.ReservePosition(screen.DeviceName, screen.WorkingArea, Position)
            Me._slideTargetX = Me._reservedBounds.Left
            If Position = NotifyFormPosition.TopLeft OrElse Position = NotifyFormPosition.BottomLeft Then
                Me._slideDirection = 1
				Me.Location = New Point(screen.WorkingArea.Left + (Me.Width \ 2) + 1, Me._reservedBounds.Top)
			Else
				Me._slideDirection = -1
				Me.Location = New Point(screen.WorkingArea.Right - (Me.Width \ 2) - 1, Me._reservedBounds.Top)
			End If
			Me.Show()
        End Sub

        ''' <summary>
        ''' Gibt verwendete Ressourcen frei und ruft die Basisimplementierung auf.
        ''' </summary>
        ''' <param name="disposing">
        ''' <see langword="True"/>, wenn verwaltete Ressourcen freigegeben werden sollen; andernfalls
        ''' <see langword="False"/>.
        ''' </param>
        Protected Overrides Sub Dispose(disposing As Boolean)
            Try
                If disposing Then
                    Me._animationState = AnimationState.Closed
                    Me.ReleasePosition()
                    Me._slideTimer.Stop()
                    Me._fadeOutTimer.Stop()
                    Me._fadeInTimer.Stop()
                    Me._autoCloseTimer.Stop()
                    Me._slideTimer.Dispose()
                    Me._fadeOutTimer.Dispose()
                    Me._fadeInTimer.Dispose()
                    Me._autoCloseTimer.Dispose()
                    RemoveHandler Me.PictureBoxImage.SizeChanged, AddressOf Me.IconSizeChanged
                    Me.PictureBoxImage.Image = Nothing
                    If Me._scaledIcon IsNot Nothing Then
                        Me._scaledIcon.Dispose()
                        Me._scaledIcon = Nothing
                    End If
                    Me.LabelClose.Dispose()
                    Me.LabelTitle.Dispose()
                    Me.PanelSpacer.Dispose()
                    Me.PanelTitle.Dispose()
                    Me.PictureBoxImage.Dispose()
                    Me.RichTextBoxMessage.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        ''' <summary>
        ''' Finalizer der Klasse; delegiert an den Basis-Finalizer.
        ''' </summary>
        Protected Overrides Sub Finalize()
            MyBase.Finalize()
        End Sub

#End Region

#Region "Interne Methoden"

        ''' <summary>
        ''' Schließt das Formular threadsicher und verwendet bei Bedarf
        ''' <see cref="Control.Invoke([Delegate])"/>.
        ''' </summary>
        Private Sub CloseForm()
            If Me.InvokeRequired Then
                Dim unused = Me.Invoke(New MethodInvoker(AddressOf Me.CloseForm))
            Else
                Me.Close()
            End If
        End Sub

        ''' <summary>
        ''' Fügt alle benötigten Steuerelemente zur Formularoberfläche hinzu.
        ''' </summary>
        Private Sub AddControls()
            With Me.Controls
                .Add(Me.LabelTitle)
                .Add(Me.LabelClose)
                .Add(Me.PanelSpacer)
                .Add(Me.PanelTitle)
                .Add(Me.RichTextBoxMessage)
                .Add(Me.PictureBoxImage)
            End With
        End Sub

        ''' <summary>
        ''' Führt den automatischen Schließvorgang nach Ablauf der eingestellten Zeit aus.
        ''' </summary>
        Private Sub StartAutoClose()
            If ShowTime > 0 Then
                Me._autoCloseTimer.Interval = ShowTime
                AddHandler Me._autoCloseTimer.Tick, AddressOf Me.AutoCloseTimer_Tick
                Me._autoCloseTimer.Start()
            End If
        End Sub

        ''' <summary>
        ''' Beendet den einmaligen Auto-Close-Timer und startet das Ausblenden.
        ''' </summary>
        ''' <param name="sender">Der auslösende Timer.</param>
        ''' <param name="e">Ereignisdaten des Timers.</param>
        Private Sub AutoCloseTimer_Tick(sender As Object, e As EventArgs)
            Me._autoCloseTimer.Stop()
            RemoveHandler Me._autoCloseTimer.Tick, AddressOf Me.AutoCloseTimer_Tick
            Me.BeginFadeOut()
        End Sub

        ''' <summary>
        ''' Initialisiert beim Laden die Steuerelemente, positioniert das Fenster und startet die Timer.
        ''' </summary>
        ''' <param name="sender">Das Objekt, das das Ereignis ausgelöst hat.</param>
        ''' <param name="e">Ereignisdaten zum Ladevorgang des Formulars.</param>
        Private Sub Form_Load(sender As Object, e As EventArgs) Handles Me.Load
            Me.Opacity = 0.1
            AddHandler Me.LabelClose.Click, AddressOf Me.Lbl_Close_Click

            Me._animationState = AnimationState.Entering
            Me.StartSlideIn()
            Me.StartFadeIn()
            Me.StartAutoClose()
        End Sub

        ''' <summary>Initialisiert die Anzeige vor der Messung und Platzreservierung.</summary>
        Private Sub InitializeControls()
            With Me
                .SetPropertys_Lbl_Close()
                .SetPropertys_Panel_Spacer()
                .SetPropertys_Pb_Image()
                .SetPropertys_Panel_Title()
                .SetPropertys_Lbl_Title()
                .SetPropertys_Txt_Msg()
                .AddControls()
                .ActiveControl = .Controls.Item(1)
            End With
        End Sub

        ''' <summary>Skaliert die festen Ausgangsmaße vor Textmessung und Reservierung anhand der Fenster-DPI.</summary>
        Private Sub ScaleForWindowDpi()
            Dim dpi As Single = ResolveWindowDpi(Function() GetDpiForWindow(Me.Handle), AddressOf Me.GetSystemDpi)
            Me._layoutScale = dpi / 96.0F
            If Me._layoutScale <> 1.0F Then Me.Scale(New SizeF(Me._layoutScale, Me._layoutScale))
        End Sub

        ''' <summary>Verwendet die Fenster-DPI und fällt nur bei einer fehlenden Windows-API auf die System-DPI zurück.</summary>
        ''' <param name="windowDpi">Abfrage der DPI des Fensterhandles.</param>
        ''' <param name="systemDpi">Abfrage der System-DPI für ältere Windows-Versionen.</param>
        ''' <returns>Die für das Layout zu verwendende DPI.</returns>
        Private Shared Function ResolveWindowDpi(windowDpi As Func(Of UInt32), systemDpi As Func(Of Single)) As Single
            Try
                Dim dpi As Single = windowDpi()
                If dpi = 0 Then Throw New InvalidOperationException("Die DPI des Benachrichtigungsfensters konnte nicht ermittelt werden.")
                Return dpi
            Catch ex As EntryPointNotFoundException
                Return systemDpi()
            End Try
        End Function

        ''' <summary>Ermittelt die System-DPI aus dem Gerätekontext für Windows-Versionen ohne Fenster-DPI-API.</summary>
        ''' <returns>Horizontale DPI des Gerätekontexts.</returns>
        Private Function GetSystemDpi() As Single
            Using graphics As Graphics = Me.CreateGraphics()
                Return graphics.DpiX
            End Using
        End Function

        ''' <summary>Misst die tatsächlich umgebrochenen Rich-Edit-Zeilen und begrenzt die Höhe auf den Arbeitsbereich.</summary>
        ''' <param name="maxHeight">Maximale Fensterhöhe des Zielmonitors.</param>
        Private Sub AdjustMessageHeight(maxHeight As Int32)
            Dim unused = Me.RichTextBoxMessage.Handle
            Dim text As String = Me.RichTextBoxMessage.Text
            Dim lastLine As Int32 = Me.RichTextBoxMessage.GetLineFromCharIndex(text.Length)
            Dim lineHeight As Int32
            Using graphics As Graphics = Me.RichTextBoxMessage.CreateGraphics()
                lineHeight = CInt(Math.Ceiling(Me.RichTextBoxMessage.Font.GetHeight(graphics)))
            End Using
            Dim margin As Int32 = CInt(Math.Round(10 * Me._layoutScale))
            Dim textPadding As Int32 = CInt(Math.Round(8 * Me._layoutScale))
            Dim minimumTextHeight As Int32 = Me.RichTextBoxMessage.Height
            Dim minimumHeight As Int32 = Me.Height
            Dim minimumSpacerHeight As Int32 = Me.PanelSpacer.Height
            Dim desiredHeight As Int64 = (CLng(lastLine + 1) * lineHeight) + textPadding
            Dim maximumTextHeight As Int32 = Math.Max(1, maxHeight - Me.RichTextBoxMessage.Top - margin)
            Dim textHeight As Int32 = CInt(Math.Min(maximumTextHeight, Math.Max(CLng(minimumTextHeight), desiredHeight)))
            Me.RichTextBoxMessage.Height = textHeight
            Me.Height = Math.Max(minimumHeight, Me.RichTextBoxMessage.Top + textHeight + margin)
            Me.PanelSpacer.Height = Math.Max(minimumSpacerHeight, Me.Height - Me.PanelSpacer.Top - margin)
        End Sub

        ''' <summary>
        ''' Führt die Einblendanimation des Formulars aus.
        ''' </summary>
        Private Sub FormFadeIn()
            ' Backward compatible stub: startet den Timer-basierten Fade-In
            Me.StartFadeIn()
        End Sub

        Private Sub StartFadeIn()
            If Me._animationState <> AnimationState.Entering Then Return
            Me.Opacity = 0.1
            Me._fadeInTimer.Interval = 40
            AddHandler Me._fadeInTimer.Tick, AddressOf Me.FadeInTimer_Tick
            Me._fadeInTimer.Start()
        End Sub

        Private Sub FadeInTimer_Tick(sender As Object, e As EventArgs)
            If Me._animationState <> AnimationState.Entering Then Return
            Me.Opacity = Math.Min(1.0, Me.Opacity + 0.1)
            If Me.Opacity >= 1.0 Then
                Me._fadeInTimer.Stop()
                RemoveHandler Me._fadeInTimer.Tick, AddressOf Me.FadeInTimer_Tick
                Me._animationState = AnimationState.Visible
            End If
        End Sub

        Private Sub StartSlideIn()
            Me._slideTimer.Interval = 8
            AddHandler Me._slideTimer.Tick, AddressOf Me.SlideTimer_Tick
            Me._slideTimer.Start()
        End Sub

        ''' <summary>Reserviert den nächsten freien Platz an der konfigurierten Ecke des Zielmonitors.</summary>
        ''' <param name="monitorName">Gerätename des Zielmonitors.</param>
        ''' <param name="workingArea">Arbeitsbereich in Bildschirmkoordinaten.</param>
        ''' <param name="position">Ecke, an der das Fenster ausgerichtet und gestapelt wird.</param>
        Private Sub ReservePosition(monitorName As String, workingArea As Rectangle, position As NotifyFormPosition)
            SyncLock _positionLock
                Dim reservationKey As String = GetReservationKey(monitorName, position)
                Dim occupied As List(Of Rectangle) = Nothing
                Dim existing As Boolean = _positions.TryGetValue(reservationKey, occupied)
                If Not existing Then
                    occupied = New List(Of Rectangle)()
                End If
                Dim bounds As Rectangle = FindAvailableBounds(workingArea, Me.Size, occupied, position)
                If bounds.IsEmpty Then Throw New InvalidOperationException("Auf dem Zielmonitor ist kein freier Platz für die Benachrichtigung vorhanden.")
                If Not existing Then _positions.Add(reservationKey, occupied)
                occupied.Add(bounds)
                Me._monitorName = reservationKey
                Me._reservedBounds = bounds
            End SyncLock
        End Sub

        ''' <summary>Erzeugt einen Schlüssel, der Reservierungen nach Monitor und Ecke trennt.</summary>
        ''' <param name="monitorName">Gerätename des Zielmonitors.</param>
        ''' <param name="position">Ecke der Reservierung.</param>
        ''' <returns>Eindeutiger Schlüssel für die Reservierungsgruppe.</returns>
        Private Shared Function GetReservationKey(monitorName As String, position As NotifyFormPosition) As String
            Return $"{monitorName}|{CInt(position)}"
        End Function

        ''' <summary>Ermittelt den Monitor anhand der konfigurierten Auswahl.</summary>
        ''' <returns>Den Zielmonitor.</returns>
        ''' <exception cref="InvalidOperationException">Wenn ein benannter Monitor nicht gefunden wird.</exception>
        Private Shared Function ResolveMonitor() As Screen
            Select Case Monitor
                Case NotifyFormMonitor.Mouse
                    Return Screen.FromPoint(Cursor.Position)
                Case NotifyFormMonitor.Primary
                    Return Screen.PrimaryScreen
                Case NotifyFormMonitor.Named
                    For Each candidate As Screen In Screen.AllScreens
                        If String.Equals(candidate.DeviceName, MonitorName, StringComparison.OrdinalIgnoreCase) Then Return candidate
                    Next
                    Throw New InvalidOperationException("Der konfigurierte Zielmonitor wurde nicht gefunden.")
                Case Else
                    Throw New InvalidOperationException("Die konfigurierte Monitorauswahl ist ungültig.")
            End Select
        End Function

        ''' <summary>Ermittelt einen vollständig sichtbaren und mit Abstand freien Stapelplatz.</summary>
        ''' <param name="workingArea">Arbeitsbereich in Bildschirmkoordinaten.</param>
        ''' <param name="size">Größe des Fensters.</param>
        ''' <param name="occupied">Bereits reservierte Fensterbereiche.</param>
        ''' <returns>Freier Bereich oder Rectangle.Empty bei Platzmangel.</returns>
        Private Shared Function FindAvailableBounds(workingArea As Rectangle, size As Size, occupied As IEnumerable(Of Rectangle)) As Rectangle
            Return FindAvailableBounds(workingArea, size, occupied, NotifyFormPosition.BottomRight)
        End Function

        ''' <summary>Ermittelt einen freien Platz relativ zur angegebenen Ecke.</summary>
        ''' <param name="workingArea">Arbeitsbereich in Bildschirmkoordinaten.</param>
        ''' <param name="size">Größe des Fensters.</param>
        ''' <param name="occupied">Bereits reservierte Fensterbereiche.</param>
        ''' <param name="position">Ecke für Ausrichtung und Stapelrichtung.</param>
        ''' <returns>Freier Bereich oder Rectangle.Empty bei Platzmangel.</returns>
        Private Shared Function FindAvailableBounds(workingArea As Rectangle, size As Size, occupied As IEnumerable(Of Rectangle), position As NotifyFormPosition) As Rectangle
            Const gap As Int32 = 10
            If size.Width <= 0 OrElse size.Height <= 0 OrElse size.Width > workingArea.Width OrElse size.Height > workingArea.Height Then Return Rectangle.Empty
            Dim x As Int32 = If(position = NotifyFormPosition.TopLeft OrElse position = NotifyFormPosition.BottomLeft, workingArea.Left, workingArea.Right - size.Width)
            Dim y As Int32 = If(position = NotifyFormPosition.TopLeft OrElse position = NotifyFormPosition.TopRight, workingArea.Top, workingArea.Bottom - size.Height)
            Dim stepY As Int32 = If(position = NotifyFormPosition.TopLeft OrElse position = NotifyFormPosition.TopRight, size.Height + gap, -(size.Height + gap))
            While y >= workingArea.Top AndAlso y + size.Height <= workingArea.Bottom
                Dim candidate As New Rectangle(x, y, size.Width, size.Height)
                Dim collision As Boolean = False
                For Each item As Rectangle In occupied
                    Dim expanded As Rectangle = item
                    expanded.Inflate(0, gap)
                    If candidate.IntersectsWith(expanded) Then
                        collision = True
                        Exit For
                    End If
                Next
                If Not collision Then Return candidate
                y += stepY
            End While
            Return Rectangle.Empty
        End Function

        ''' <summary>Gibt die Fensterreservierung bei Freigabe oder fehlgeschlagener Initialisierung wieder frei.</summary>
        Private Sub ReleasePosition()
            SyncLock _positionLock
                If Me._monitorName Is Nothing Then Return
                Dim occupied As List(Of Rectangle) = Nothing
                If Not _positions.TryGetValue(Me._monitorName, occupied) Then
                    Me._monitorName = Nothing
                    Return
                End If
                Dim unused = occupied.Remove(Me._reservedBounds)
                If occupied.Count = 0 Then
                    Dim unused2 = _positions.Remove(Me._monitorName)
                End If
                Me._monitorName = Nothing
            End SyncLock
        End Sub

        Private Sub SlideTimer_Tick(sender As Object, e As EventArgs)
            If Me._animationState <> AnimationState.Entering AndAlso Me._animationState <> AnimationState.Visible Then Return
            Dim stepSize As Int32 = 20
            Dim x As Int32 = Me.Location.X + (stepSize * Me._slideDirection)
            If (Me._slideDirection < 0 AndAlso x <= Me._slideTargetX) OrElse (Me._slideDirection > 0 AndAlso x >= Me._slideTargetX) Then
                x = Me._slideTargetX
                Me._slideTimer.Stop()
                RemoveHandler Me._slideTimer.Tick, AddressOf Me.SlideTimer_Tick
            End If
            Me.Location = New Point(x, Me.Location.Y)
        End Sub

        ''' <summary>Wechselt einmalig zum Ausblenden und beendet alle konkurrierenden Timer.</summary>
        Private Sub BeginFadeOut()
            If Me._animationState = AnimationState.Exiting OrElse Me._animationState = AnimationState.Closed Then Return
            Me._animationState = AnimationState.Exiting
            Me._autoCloseTimer.Stop()
            Me._fadeInTimer.Stop()
            Me._slideTimer.Stop()
            Me._fadeOutTimer.Interval = 60
            AddHandler Me._fadeOutTimer.Tick, AddressOf Me.FadeOutTimer_Tick
            Me._fadeOutTimer.Start()
        End Sub

        Private Sub FadeOutTimer_Tick(sender As Object, e As EventArgs)
            If Me._animationState <> AnimationState.Exiting Then Return
            Me.Opacity = Math.Max(0.0, Me.Opacity - 0.1)
            If Me.Opacity <= 0.0 Then
                Me._fadeOutTimer.Stop()
                RemoveHandler Me._fadeOutTimer.Tick, AddressOf Me.FadeOutTimer_Tick
                Me.Close()
                If Not Me.IsDisposed Then
                    ' Ein abgebrochener FormClosing-Vorgang muss das Fenster sichtbar und bedienbar lassen.
                    Me.Opacity = 1.0
                    Me._animationState = AnimationState.Visible
                End If
            End If
        End Sub

        ''' <summary>
        ''' Behandelt den Klick auf das Schließen-Label und beendet das Popup sofort.
        ''' </summary>
        ''' <param name="sender">Das Objekt, das das Ereignis ausgelöst hat.</param>
        ''' <param name="e">Ereignisdaten des Klickereignisses.</param>
        Private Sub Lbl_Close_Click(sender As Object, e As EventArgs)
            ' Bei manuellem Schließen: AutoClose abbrechen und Fade-Out starten
            Me._autoCloseTimer.Stop()
            Me.BeginFadeOut()
        End Sub

        ''' <summary>
        ''' Setzt die Eigenschaften des Schließen-Labels.
        ''' </summary>
        Private Sub SetPropertys_Lbl_Close()
            With Me.LabelClose
                .AutoSize = True
                .BackColor = TitleBarColor
                .ForeColor = FontColor
                .Location = New Point(478, 9)
                .Name = "LblClose"
                .Size = New Size(14, 13)
                .TabIndex = 1
                .Text = "X"
            End With
        End Sub

        ''' <summary>
        ''' Setzt die Eigenschaften des Titel-Labels.
        ''' </summary>
        Private Sub SetPropertys_Lbl_Title()
            With Me.LabelTitle
                .AutoSize = True
                .BackColor = TitleBarColor
                .ForeColor = FontColor
                .Location = New Point(11, 9)
                .Name = "LblTitle"
                .Size = New Size(27, 13)
                .TabIndex = 0
                .Text = Title
            End With
        End Sub

        ''' <summary>
        ''' Setzt die Eigenschaften des Trenn-Panels zwischen Symbol- und Textbereich.
        ''' </summary>
        Private Sub SetPropertys_Panel_Spacer()
            With Me.PanelSpacer
                .BackColor = TitleBarColor
                .Location = New Point(119, 36)
                .Name = "PanelSpacer"
                .Size = New Size(1, 92)
                .TabIndex = 2
            End With
        End Sub

        ''' <summary>
        ''' Setzt die Eigenschaften des Titel-Panels.
        ''' </summary>
        Private Sub SetPropertys_Panel_Title()
            With Me.PanelTitle
                .BackColor = TitleBarColor
                .Controls.Add(Me.LabelClose)
                .Controls.Add(Me.LabelTitle)
                .Location = New Point(0, -1)
                .Name = "PanelTitle"
                .Size = New Size(505, 29)
                .TabIndex = 0
            End With
        End Sub

        ''' <summary>
        ''' Setzt die Eigenschaften der PictureBox für das Benachrichtigungssymbol.
        ''' </summary>
        Private Sub SetPropertys_Pb_Image()
            Me._iconSource = Image
            With Me.PictureBoxImage
                .BackColor = Color.Transparent
                .Location = New Point(12, 36)
                .Name = "PicBoxImage"
                .Size = New Size(92, 92)
                .TabIndex = 1
                .TabStop = False
                .SizeMode = PictureBoxSizeMode.Normal
            End With
            AddHandler Me.PictureBoxImage.SizeChanged, AddressOf Me.IconSizeChanged
            Me.UpdateScaledIcon()
        End Sub

        ''' <summary>Aktualisiert die Vorschau, wenn sich die Größe der Bildfläche ändert.</summary>
        ''' <param name="sender">Die Bildfläche.</param>
        ''' <param name="e">Ereignisdaten der Größenänderung.</param>
        Private Sub IconSizeChanged(sender As Object, e As EventArgs)
            Me.UpdateScaledIcon()
        End Sub

        ''' <summary>Erstellt eine größenabhängige Vorschau und ersetzt nur die im Fensterbesitz befindliche Bitmap.</summary>
        Private Sub UpdateScaledIcon()
            Dim size As Size = Me.PictureBoxImage.ClientSize
            Dim preview As Bitmap = Nothing
            If Me._iconSource IsNot Nothing AndAlso size.Width > 0 AndAlso size.Height > 0 Then
                preview = New Bitmap(size.Width, size.Height)
                Try
                    Using graphics As Graphics = Graphics.FromImage(preview)
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic
                        graphics.DrawImage(Me._iconSource, New Rectangle(Point.Empty, size), 0, 0, Me._iconSource.Width, Me._iconSource.Height, GraphicsUnit.Pixel)
                    End Using
                Catch
                    preview.Dispose()
                    Throw
                End Try
            End If
            Dim previous As Bitmap = Me._scaledIcon
            Me.PictureBoxImage.Image = preview
            Me._scaledIcon = preview
            If previous IsNot Nothing Then previous.Dispose()
        End Sub

        ''' <summary>
        ''' Setzt die Eigenschaften der RichTextBox für den Nachrichtentext.
        ''' </summary>
        Private Sub SetPropertys_Txt_Msg()
            With Me.RichTextBoxMessage
                .BackColor = TextFieldColor
                .ForeColor = FontColor
                .BorderStyle = BorderStyle.None
                .Location = New Point(133, 37)
                .Multiline = True
                .WordWrap = True
                .ScrollBars = RichTextBoxScrollBars.Vertical
                .Name = "RiTxtMsg"
                .Size = New Size(361, 90)
                .TabIndex = 3
                .ReadOnly = True
                .Text = If(Message, String.Empty)
                .SelectionProtected = True
                .Cursor = Cursors.Arrow
            End With
        End Sub

        ''' <summary>
        ''' Initialisiert die Designer-Komponenten des Formulars.
        ''' </summary>
        Private Sub InitializeComponent()
            Me.SuspendLayout()
            '
            'FormTemplate
            '
            Me.ClientSize = New Size(284, 261)
            Me.Name = "FormTemplate"
            Me.ResumeLayout(False)
        End Sub

#End Region

    End Class

End Namespace
