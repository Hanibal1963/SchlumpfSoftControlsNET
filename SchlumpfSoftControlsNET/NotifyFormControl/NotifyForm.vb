' --------------------------------------------------------------------------------------------------------
' Datei: NotifyForm.vb
' Author: Andreas Sauer
' Datum: 06.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Namespace NotifyFormControl

	''' <summary>Komponente zum Anzeigen unabhängiger Benachrichtigungsfenster auf einem Windows-Desktop.</summary>
    <Description("Control zum Anzeigen von Benachrichtigungsfenstern.")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(NotifyForm), "NotifyFormControl.NotifyForm.bmp")>
    Public Class NotifyForm

        Inherits Component

#Region "Variablen"

		''' <summary>Verhindert verschachtelte Initialisierungen über dieselbe Komponenteninstanz.</summary>
		Private _showInProgress As Boolean

#End Region

#Region "Eigenschaften"

		''' <summary>Legt das Design-Preset fest, sofern kein eigenes Theme gesetzt ist.</summary>
		''' <value>Ein Wert aus <see cref="NotifyFormDesign"/>; standardmäßig <see cref="NotifyFormDesign.Bright"/>.</value>
		''' <remarks>Ein nicht definierter Wert verwendet das helle Preset.</remarks>
		<Browsable(True)>
        <Category("Appearance")>
        <Description("Legt das Aussehen des Benachrichtigungsfensters fest.")>
        <DefaultValue(GetType(NotifyFormDesign), "Bright")>
        Public Property Design As NotifyFormDesign

        ''' <summary>Legt ein vollständiges Theme für Farben, Schrift und Symbole fest.</summary>
        ''' <value>Ein benutzerdefiniertes Theme oder <see langword="Nothing"/> für das über <see cref="Design"/> gewählte Preset.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt ein vollständiges Theme für Farben, Schrift und Symbole fest.")>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public Property Theme As NotifyFormThemes.NotifyFormTheme

		''' <summary>Legt die Ecke der Arbeitsfläche fest, an der das Benachrichtigungsfenster angezeigt wird.</summary>
		''' <value>Ein Wert aus <see cref="NotifyFormPosition"/>; standardmäßig <see cref="NotifyFormPosition.BottomRight"/>.</value>
		<Browsable(True)>
        <Category("Behavior")>
        <Description("Legt die Ecke der Arbeitsfläche für das Benachrichtigungsfenster fest.")>
        <DefaultValue(GetType(NotifyFormPosition), "BottomRight")>
        Public Property Position As NotifyFormPosition

        ''' <summary>Legt fest, welcher Monitor für das Benachrichtigungsfenster verwendet wird.</summary>
        ''' <value>Ein Wert aus <see cref="NotifyFormMonitor"/>; standardmäßig der Monitor unter dem Mauszeiger.</value>
        <Browsable(True)>
        <Category("Behavior")>
        <Description("Legt den Zielmonitor für das Benachrichtigungsfenster fest.")>
        <DefaultValue(GetType(NotifyFormMonitor), "Mouse")>
        Public Property Monitor As NotifyFormMonitor

        ''' <summary>Gibt den Gerätenamen des Zielmonitors an, wenn <see cref="Monitor"/> auf <see cref="NotifyFormMonitor.Named"/> steht.</summary>
        ''' <value>Ein Gerätename aus <see cref="Screen.AllScreens"/> oder <see langword="Nothing"/>.</value>
        <Browsable(True)>
        <Category("Behavior")>
        <Description("Gibt den Gerätenamen des benannten Zielmonitors an.")>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
        Public Property MonitorName As String


		''' <summary>Legt den umgebrochenen und bei Bedarf scrollbar angezeigten Nachrichtentext fest.</summary>
		''' <value>Der Nachrichtentext; standardmäßig „Mitteilung“. <see langword="Nothing"/> wird als leerer Text angezeigt.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt den Benachrichtigungstext fest der angezeigt werden soll.")>
        <DefaultValue("Mitteilung")>
        Public Property Message As String

		''' <summary>Legt die Verzögerung bis zum automatischen Ausblenden in Millisekunden fest.</summary>
		''' <value>Standardmäßig 5000; Werte kleiner oder gleich 0 deaktivieren das automatische Schließen.</value>
        <Browsable(True)>
        <Category("Behavior")>
        <Description("Legt die Anzeigedauer des Benachrichtigungsfensters in ms fest.")>
        <DefaultValue(5000)>
        Public Property ShowTime As Int32

		''' <summary>Legt das anzuzeigende Symbol im Benachrichtigungsfenster fest.</summary>
		''' <value>Ein Wert aus <see cref="NotifyFormStyle"/>; standardmäßig <see cref="NotifyFormStyle.Information"/>.</value>
		''' <remarks>Bei einem nicht definierten Wert wird kein Symbol angezeigt.</remarks>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt das anzuzeigende Symbol im Benachrichtigungsfensters fest.")>
        <DefaultValue(GetType(NotifyFormStyle), "Information")>
        Public Property Style As NotifyFormStyle

		''' <summary>Legt den Text der Titelzeile des Benachrichtigungsfensters fest.</summary>
		''' <value>Der Titeltext; standardmäßig „Titel“.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt den Text der Titelzeile des Benachrichtigungsfensters fest.")>
        <DefaultValue("Titel")>
        Public Property Title As String

#End Region

#Region "Öffentliche Methoden"

		''' <summary>Initialisiert eine neue Instanz der Klasse <see cref="NotifyForm"/> mit den dokumentierten Standardwerten.</summary>
        Public Sub New()
            Me.InitializeComponent()
            Me.Title = $"Titel"
            Me.Message = $"Mitteilung"
            Me.Design = NotifyFormDesign.Bright
            Me.Style = NotifyFormStyle.Information
            Me.ShowTime = 5000
            Me.Position = NotifyFormPosition.BottomRight
            Me.Monitor = NotifyFormMonitor.Mouse
            Me.MonitorName = Nothing
            Me.Theme = Nothing
        End Sub

		''' <summary>Initialisiert und öffnet ein nicht modales Benachrichtigungsfenster mit den aktuellen Einstellungen.</summary>
		''' <exception cref="InvalidOperationException">Die Instanz wird bereits initialisiert, die Monitorauswahl ist ungültig, der benannte Monitor fehlt, die Fenster-DPI ist ungültig oder auf dem Zielmonitor ist kein Platz.</exception>
		''' <remarks>Nach abgeschlossener Initialisierung kann ein weiterer Aufruf ein unabhängiges Fenster öffnen. Gleichzeitige Aufrufe sind nicht synchronisiert.</remarks>
        <Description("Zeigt das Meldungsfenster an.")>
        Public Sub Show()
            If Me._showInProgress Then Throw New InvalidOperationException("Ein Show-Aufruf dieser Instanz wird bereits initialisiert.")
            Me._showInProgress = True
            Try
				' Überträgt die aktuellen Einstellungen in die statischen Anzeigeparameter der Formularvorlage.
				Dim theme As NotifyFormThemes.NotifyFormTheme = Me.ResolveTheme()
				FormTemplate.Image = Me.SetFormImageForTheme(theme)
				FormTemplate.Title = Me.Title
				FormTemplate.Message = Me.Message
				FormTemplate.ShowTime = Me.ShowTime
				FormTemplate.Position = Me.Position
				FormTemplate.Monitor = Me.Monitor
				FormTemplate.MonitorName = Me.MonitorName
				SetFormTheme(theme)
				ShowForm()
			Finally
				Me._showInProgress = False
			End Try

		End Sub

#End Region

#Region "Interne Methoden"

		''' <summary>Erstellt das Popup und gibt es frei, falls seine Initialisierung fehlschlägt.</summary>
		Private Shared Sub ShowForm()
			Dim frm As New FormTemplate
			Try
				frm.Initialize()
			Catch
				frm.Dispose()
				Throw
			End Try
		End Sub

		''' <summary>Ermittelt das explizite Theme oder das zur Eigenschaft <see cref="Design"/> passende Preset.</summary>
		''' <returns>Das für die nächste Anzeige zu verwendende Theme.</returns>
		Private Function ResolveTheme() As NotifyFormThemes.NotifyFormTheme
			If Me.Theme IsNot Nothing Then Return Me.Theme
			Select Case Me.Design
				Case NotifyFormDesign.Colorful : Return NotifyFormThemes.Colorful
				Case NotifyFormDesign.Dark : Return NotifyFormThemes.Dark
				Case Else : Return NotifyFormThemes.Bright
			End Select
		End Function

		''' <summary>Überträgt das aktuell aufgelöste Theme; bleibt für bestehende interne Tests und Aufrufer erhalten.</summary>
		Private Sub SetFormDesign()
			SetFormTheme(Me.ResolveTheme())
		End Sub

		''' <summary>Überträgt die Werte des Themes in die Anzeigeparameter des Popup-Formulars.</summary>
		''' <param name="theme">Das anzuwendende Theme.</param>
		Private Shared Sub SetFormTheme(theme As NotifyFormThemes.NotifyFormTheme)
			FormTemplate.BackgroundColor = theme.BackgroundColor
			FormTemplate.TextFieldColor = theme.TextFieldColor
			FormTemplate.TitleBarColor = theme.TitleBarColor
			FormTemplate.FontColor = theme.FontColor
			FormTemplate.PopupFont = theme.Font
		End Sub

		''' <summary>Ermittelt das anzuzeigende Symbol entsprechend dem eingestellten Stil.</summary>
		''' <param name="theme">Das Theme, aus dessen Icon-Set das Bild ausgewählt wird.</param>
		''' <returns>Das zum <see cref="Style"/> passende Bild oder <see langword="Nothing"/> bei einem nicht definierten Stil.</returns>
		Private Function SetFormImageForTheme(theme As NotifyFormThemes.NotifyFormTheme) As Image
			Dim result As Image = Nothing
			Select Case Me.Style
			' Ordnet den ausgewählten Stil dem passenden Ressourcensymbol zu.
				Case NotifyFormStyle.CriticalError : result = theme.Icons.CriticalError
				Case NotifyFormStyle.Exclamation : result = theme.Icons.Exclamation
				Case NotifyFormStyle.Information : result = theme.Icons.Information
				Case NotifyFormStyle.Question : result = theme.Icons.Question
			End Select
			Return result
		End Function

		''' <summary>Ermittelt das Icon anhand des aktuell aufgelösten Themes.</summary>
		''' <returns>Das zum aktuellen Stil gehörende Icon.</returns>
		Private Function SetFormImage() As Image
			Return Me.SetFormImageForTheme(Me.ResolveTheme())
		End Function

#End Region

#Region "öffentliche Klassen"

		''' <summary>Stellt die mitgelieferten, wiederverwendbaren Themes des NotifyFormControl bereit.</summary>
		Public NotInheritable Class NotifyFormThemes

#Region "öffentliche Eigenschaften"

			''' <summary>Helles Theme mit neutraler Titelzeile und schwarzer Schrift.</summary>
			''' <value>Das gemeinsam verwendete helle Standardtheme.</value>
			Public Shared ReadOnly Property Bright As NotifyFormTheme = CreateBrightTheme()

			''' <summary>Farbiges Theme mit hellblauem Inhaltsbereich und türkisfarbener Titelzeile.</summary>
			''' <value>Das gemeinsam verwendete farbige Theme.</value>
			Public Shared ReadOnly Property Colorful As NotifyFormTheme = CreateColorfulTheme()

			''' <summary>Dunkles Theme mit kontrastreicher weißer Schrift.</summary>
			''' <value>Das gemeinsam verwendete dunkle Theme.</value>
			Public Shared ReadOnly Property Dark As NotifyFormTheme = CreateDarkTheme()

#End Region

#Region "öffentliche Methoden"

			''' <summary>Verhindert die Instanziierung der Sammlung statischer Theme-Presets.</summary>
			Private Sub New()
			End Sub

#End Region

#Region "interne Methoden"

			''' <summary>Erstellt das helle Standardtheme aus den vorhandenen Ressourcen.</summary>
			''' <returns>Ein vollständiges helles Theme.</returns>
			Private Shared Function CreateBrightTheme() As NotifyFormTheme
				Return New NotifyFormTheme(Color.White, Color.White, Color.Gray, Color.Black, Control.DefaultFont, CreateDefaultIconSet())
			End Function

			''' <summary>Erstellt das farbige Theme aus den vorhandenen Ressourcen.</summary>
			''' <returns>Ein vollständiges farbiges Theme.</returns>
			Private Shared Function CreateColorfulTheme() As NotifyFormTheme
				Return New NotifyFormTheme(Color.LightBlue, Color.LightBlue, Color.LightSeaGreen, Color.White, Control.DefaultFont, CreateDefaultIconSet())
			End Function

			''' <summary>Erstellt das dunkle Theme aus den vorhandenen Ressourcen.</summary>
			''' <returns>Ein vollständiges dunkles Theme.</returns>
			Private Shared Function CreateDarkTheme() As NotifyFormTheme
				Dim darkColor As Color = Color.FromArgb(83, 79, 75)
				Return New NotifyFormTheme(darkColor, darkColor, Color.FromArgb(60, 57, 54), Color.White, Control.DefaultFont, CreateDefaultIconSet())
			End Function

			''' <summary>Ordnet die vorhandenen Standardressourcen den vier Benachrichtigungsstilen zu.</summary>
			''' <returns>Ein Icon-Set mit den unveränderten Projektressourcen.</returns>
			Private Shared Function CreateDefaultIconSet() As NotifyFormIconSet
				Return New NotifyFormIconSet(
				My.Resources.NotifyFormControl_Information,
				My.Resources.NotifyFormControl_Question,
				My.Resources.NotifyFormControl_CriticalError,
				My.Resources.NotifyFormControl_Warning)
			End Function

#End Region

#Region "öffentliche Klassen"

			''' <summary>Ordnet jedem Benachrichtigungsstil ein Icon für ein Theme zu.</summary>
			Public NotInheritable Class NotifyFormIconSet

				''' <summary>Initialisiert ein vollständiges Icon-Set.</summary>
				''' <param name="information">Icon für Informationsmeldungen.</param>
				''' <param name="question">Icon für Rückfragen.</param>
				''' <param name="criticalError">Icon für kritische Fehler.</param>
				''' <param name="exclamation">Icon für Warnungen.</param>
				''' <exception cref="ArgumentNullException">Wird ausgelöst, wenn eines der Icons fehlt.</exception>
				Public Sub New(information As Image, question As Image, criticalError As Image, exclamation As Image)
					ArgumentNullException.ThrowIfNull(information)
					ArgumentNullException.ThrowIfNull(question)
					ArgumentNullException.ThrowIfNull(criticalError)
					ArgumentNullException.ThrowIfNull(exclamation)

					Me.Information = information
					Me.Question = question
					Me.CriticalError = criticalError
					Me.Exclamation = exclamation
				End Sub

				''' <summary>Gibt das Informationsicon zurück.</summary>
				''' <value>Das nicht vom Icon-Set verwaltete Informationsbild.</value>
				Public ReadOnly Property Information As Image

				''' <summary>Gibt das Frageicon zurück.</summary>
				''' <value>Das nicht vom Icon-Set verwaltete Fragebild.</value>
				Public ReadOnly Property Question As Image

				''' <summary>Gibt das Icon für kritische Fehler zurück.</summary>
				''' <value>Das nicht vom Icon-Set verwaltete Fehlerbild.</value>
				Public ReadOnly Property CriticalError As Image

				''' <summary>Gibt das Warnicon zurück.</summary>
				''' <value>Das nicht vom Icon-Set verwaltete Warnbild.</value>
				Public ReadOnly Property Exclamation As Image

			End Class

			''' <summary>Beschreibt die wiederverwendbaren Farben, Schriften und Symbole eines Benachrichtigungsthemas.</summary>
			Public NotInheritable Class NotifyFormTheme

				''' <summary>Initialisiert ein Theme mit den vollständigen Darstellungswerten und dem zugehörigen Icon-Set.</summary>
				''' <param name="backgroundColor">Hintergrundfarbe des Popup-Formulars.</param>
				''' <param name="textFieldColor">Hintergrundfarbe des Nachrichtentextfeldes.</param>
				''' <param name="titleBarColor">Hintergrundfarbe der Titelzeile.</param>
				''' <param name="fontColor">Textfarbe für Titel, Nachricht und Schließen-Schaltfläche.</param>
				''' <param name="font">Schrift für Titel und Nachricht; die Instanz wird nicht vom Theme freigegeben.</param>
				''' <param name="icons">Icon-Set für die vier Werte von <see cref="NotifyForm.NotifyFormStyle"/>.</param>
				''' <exception cref="ArgumentNullException">Wird ausgelöst, wenn <paramref name="font"/> oder <paramref name="icons"/> fehlt.</exception>
				Public Sub New(backgroundColor As Color, textFieldColor As Color, titleBarColor As Color, fontColor As Color, font As Font, icons As NotifyFormIconSet)
					ArgumentNullException.ThrowIfNull(font)
					ArgumentNullException.ThrowIfNull(icons)

					Me.BackgroundColor = backgroundColor
					Me.TextFieldColor = textFieldColor
					Me.TitleBarColor = titleBarColor
					Me.FontColor = fontColor
					Me.Font = font
					Me.Icons = icons
				End Sub

				''' <summary>Gibt die Hintergrundfarbe des Popup-Formulars zurück.</summary>
				''' <value>Die Hintergrundfarbe der gesamten Benachrichtigung.</value>
				Public ReadOnly Property BackgroundColor As Color

				''' <summary>Gibt die Hintergrundfarbe des Nachrichtentextfeldes zurück.</summary>
				''' <value>Die Hintergrundfarbe der Nachrichtenfläche.</value>
				Public ReadOnly Property TextFieldColor As Color

				''' <summary>Gibt die Hintergrundfarbe der Titelzeile zurück.</summary>
				''' <value>Die Farbe von Titelzeile, Trennbereich und Schließen-Schaltfläche.</value>
				Public ReadOnly Property TitleBarColor As Color

				''' <summary>Gibt die Textfarbe der Benachrichtigung zurück.</summary>
				''' <value>Die Vordergrundfarbe für Titel, Nachricht und Schließen-Schaltfläche.</value>
				Public ReadOnly Property FontColor As Color

				''' <summary>Gibt die für Titel und Nachricht vorgesehene Schrift zurück.</summary>
				''' <value>Eine vom Aufrufer bereitgestellte, wiederverwendbare Schriftinstanz.</value>
				Public ReadOnly Property Font As Font

				''' <summary>Gibt das zu diesem Theme gehörende Icon-Set zurück.</summary>
				''' <value>Die vier stilabhängigen Symbole des Themes.</value>
				Public ReadOnly Property Icons As NotifyFormIconSet

			End Class

#End Region

		End Class

#End Region

#Region "interne Klassen"

		''' <summary>Formularvorlage für die Anzeige eines Benachrichtigungsfensters (Popup) mit Titel, Symbol und Nachricht.</summary>
		Private NotInheritable Class FormTemplate

			Inherits Form

#Region "Variablen"

			''' <summary>Hintergrundfarbe des Benachrichtigungsformulars.</summary>
			Public Shared BackgroundColor As Color

			''' <summary>Schriftfarbe für den Titel und die Nachricht.</summary>
			Public Shared FontColor As Color

			''' <summary>Schrift des aktuell angezeigten Themes für Titel und Nachricht.</summary>
			Public Shared PopupFont As Font

			''' <summary>Symbolbild, das im Benachrichtigungsfenster angezeigt wird.</summary>
			Public Shared Image As Image

			''' <summary>Textnachricht, die im Benachrichtigungsfenster dargestellt wird.</summary>
			Public Shared Message As String

			''' <summary>Wartezeit in Millisekunden bis zum automatischen Schließen; nicht positive Werte deaktivieren den Timer.</summary>
			Public Shared ShowTime As Int32

			''' <summary>Hintergrundfarbe des Nachrichtentextfeldes.</summary>
			Public Shared TextFieldColor As Color

			''' <summary>Titeltext für die Titelleiste des Benachrichtigungsfensters.</summary>
			Public Shared Title As String

			''' <summary>Hintergrundfarbe der Titelleiste.</summary>
			Public Shared TitleBarColor As Color

			''' <summary>Ecke der Arbeitsfläche, an der das Fenster angezeigt wird.</summary>
			Public Shared Position As NotifyForm.NotifyFormPosition

			''' <summary>Legt den Zielmonitor für die Anzeige des Fensters fest.</summary>
			Public Shared Monitor As NotifyForm.NotifyFormMonitor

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

			''' <summary>Zeigt den umgebrochenen Nachrichtentext mit vertikaler Bildlaufleiste an.</summary>
			Private ReadOnly RichTextBoxMessage As New RichTextBox

			' Timer laufen auf dem Formularthread und gehören zur Lebensdauer des Formulars.
			''' <summary>Steuert die horizontale Einschubanimation auf dem Formularthread.</summary>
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

#Region "Öffentliche Methoden"

			''' <summary>Initialisiert das Popup, reserviert seinen Platz und zeigt es nicht modal an.</summary>
			Public Sub Initialize()
				If PopupFont IsNot Nothing Then Me.Font = New Font(PopupFont, PopupFont.Style)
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
				If Position = NotifyForm.NotifyFormPosition.TopLeft OrElse Position = NotifyForm.NotifyFormPosition.BottomLeft Then
					Me._slideDirection = 1
					Me.Location = New Point(screen.WorkingArea.Left + (Me.Width \ 2) + 1, Me._reservedBounds.Top)
				Else
					Me._slideDirection = -1
					Me.Location = New Point(screen.WorkingArea.Right - (Me.Width \ 2) - 1, Me._reservedBounds.Top)
				End If
				Me.Show()
			End Sub

			''' <summary>Gibt die Reservierung, Timer und eigene Vorschaubitmap frei und ruft die Basisimplementierung auf.</summary>
			''' <param name="disposing"><see langword="True"/> zum Freigeben verwalteter Ressourcen; andernfalls <see langword="False"/>.</param>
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

			''' <summary>Delegiert die Finalisierung an die Basisklasse.</summary>
			Protected Overrides Sub Finalize()
				MyBase.Finalize()
			End Sub

#End Region

#Region "Interne Methoden"

			''' <summary>Schließt das Formular und delegiert den Aufruf bei Bedarf an den Formularthread.</summary>
			Private Sub CloseForm()
				If Me.InvokeRequired Then
					Dim unused = Me.Invoke(New MethodInvoker(AddressOf Me.CloseForm))
				Else
					Me.Close()
				End If
			End Sub

			''' <summary>Fügt die benötigten Steuerelemente zur Formularoberfläche hinzu.</summary>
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

			''' <summary>Startet bei positiver Verzögerung den Timer für das automatische Ausblenden.</summary>
			Private Sub StartAutoClose()
				If ShowTime > 0 Then
					Me._autoCloseTimer.Interval = ShowTime
					AddHandler Me._autoCloseTimer.Tick, AddressOf Me.AutoCloseTimer_Tick
					Me._autoCloseTimer.Start()
				End If
			End Sub

			''' <summary>Beendet den einmaligen Auto-Close-Timer und startet das Ausblenden.</summary>
			''' <param name="sender">Der auslösende Timer.</param>
			''' <param name="e">Ereignisdaten des Timers.</param>
			Private Sub AutoCloseTimer_Tick(sender As Object, e As EventArgs)
				Me._autoCloseTimer.Stop()
				RemoveHandler Me._autoCloseTimer.Tick, AddressOf Me.AutoCloseTimer_Tick
				Me.BeginFadeOut()
			End Sub

			''' <summary>Startet beim Laden die Einschub-, Einblend- und gegebenenfalls die Auto-Close-Timer.</summary>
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

			''' <summary>Startet die timerbasierte Einblendanimation über den beibehaltenen Einstiegspunkt.</summary>
			Private Sub FormFadeIn()
				' Der Einstiegspunkt bleibt für bestehende interne Aufrufer erhalten.
				Me.StartFadeIn()
			End Sub

			''' <summary>Startet das Einblenden nur während der Eintrittsphase.</summary>
			Private Sub StartFadeIn()
				If Me._animationState <> AnimationState.Entering Then Return
				Me.Opacity = 0.1
				Me._fadeInTimer.Interval = 40
				AddHandler Me._fadeInTimer.Tick, AddressOf Me.FadeInTimer_Tick
				Me._fadeInTimer.Start()
			End Sub

			''' <summary>Erhöht die Deckkraft schrittweise und beendet das Einblenden bei voller Sichtbarkeit.</summary>
			''' <param name="sender">Der auslösende Timer.</param>
			''' <param name="e">Ereignisdaten des Timers.</param>
			Private Sub FadeInTimer_Tick(sender As Object, e As EventArgs)
				If Me._animationState <> AnimationState.Entering Then Return
				Me.Opacity = Math.Min(1.0, Me.Opacity + 0.1)
				If Me.Opacity >= 1.0 Then
					Me._fadeInTimer.Stop()
					RemoveHandler Me._fadeInTimer.Tick, AddressOf Me.FadeInTimer_Tick
					Me._animationState = AnimationState.Visible
				End If
			End Sub

			''' <summary>Startet die horizontale Bewegung zur reservierten Position.</summary>
			Private Sub StartSlideIn()
				Me._slideTimer.Interval = 8
				AddHandler Me._slideTimer.Tick, AddressOf Me.SlideTimer_Tick
				Me._slideTimer.Start()
			End Sub

			''' <summary>Reserviert den nächsten freien Platz an der konfigurierten Ecke des Zielmonitors.</summary>
			''' <param name="monitorName">Gerätename des Zielmonitors.</param>
			''' <param name="workingArea">Arbeitsbereich in Bildschirmkoordinaten.</param>
			''' <param name="position">Ecke, an der das Fenster ausgerichtet und gestapelt wird.</param>
			Private Sub ReservePosition(monitorName As String, workingArea As Rectangle, position As NotifyForm.NotifyFormPosition)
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
			Private Shared Function GetReservationKey(monitorName As String, position As NotifyForm.NotifyFormPosition) As String
				Return $"{monitorName}|{CInt(position)}"
			End Function

			''' <summary>Ermittelt den Monitor anhand der konfigurierten Auswahl.</summary>
			''' <returns>Den Zielmonitor.</returns>
			''' <exception cref="InvalidOperationException">Der benannte Monitor wurde nicht gefunden oder die Monitorauswahl ist ungültig.</exception>
			Private Shared Function ResolveMonitor() As Screen
				Select Case Monitor
					Case NotifyForm.NotifyFormMonitor.Mouse
						Return Screen.FromPoint(Cursor.Position)
					Case NotifyForm.NotifyFormMonitor.Primary
						Return Screen.PrimaryScreen
					Case NotifyForm.NotifyFormMonitor.Named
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
				Return FindAvailableBounds(workingArea, size, occupied, NotifyForm.NotifyFormPosition.BottomRight)
			End Function

			''' <summary>Ermittelt einen freien Platz relativ zur angegebenen Ecke.</summary>
			''' <param name="workingArea">Arbeitsbereich in Bildschirmkoordinaten.</param>
			''' <param name="size">Größe des Fensters.</param>
			''' <param name="occupied">Bereits reservierte Fensterbereiche.</param>
			''' <param name="position">Ecke für Ausrichtung und Stapelrichtung.</param>
			''' <returns>Freier Bereich oder Rectangle.Empty bei Platzmangel.</returns>
			Private Shared Function FindAvailableBounds(workingArea As Rectangle, size As Size, occupied As IEnumerable(Of Rectangle), position As NotifyForm.NotifyFormPosition) As Rectangle
				Const gap As Int32 = 10
				If size.Width <= 0 OrElse size.Height <= 0 OrElse size.Width > workingArea.Width OrElse size.Height > workingArea.Height Then Return Rectangle.Empty
				Dim x As Int32 = If(position = NotifyForm.NotifyFormPosition.TopLeft OrElse position = NotifyForm.NotifyFormPosition.BottomLeft, workingArea.Left, workingArea.Right - size.Width)
				Dim y As Int32 = If(position = NotifyForm.NotifyFormPosition.TopLeft OrElse position = NotifyForm.NotifyFormPosition.TopRight, workingArea.Top, workingArea.Bottom - size.Height)
				Dim stepY As Int32 = If(position = NotifyForm.NotifyFormPosition.TopLeft OrElse position = NotifyForm.NotifyFormPosition.TopRight, size.Height + gap, -(size.Height + gap))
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

			''' <summary>Bewegt das Fenster zur Zielposition und beendet dort den Einschubtimer.</summary>
			''' <param name="sender">Der auslösende Timer.</param>
			''' <param name="e">Ereignisdaten des Timers.</param>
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

			''' <summary>Verringert die Deckkraft und stellt sie wieder her, falls das Schließen abgebrochen wird.</summary>
			''' <param name="sender">Der auslösende Timer.</param>
			''' <param name="e">Ereignisdaten des Timers.</param>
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

			''' <summary>Behandelt den Klick auf das Schließen-Label und startet das Ausblenden.</summary>
			''' <param name="sender">Das Objekt, das das Ereignis ausgelöst hat.</param>
			''' <param name="e">Ereignisdaten des Klickereignisses.</param>
			Private Sub Lbl_Close_Click(sender As Object, e As EventArgs)
				' Bei manuellem Schließen: AutoClose abbrechen und Fade-Out starten
				Me._autoCloseTimer.Stop()
				Me.BeginFadeOut()
			End Sub

			''' <summary>Konfiguriert das Label zum manuellen Schließen.</summary>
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

			''' <summary>Konfiguriert das Label für den Titeltext.</summary>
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

			''' <summary>Konfiguriert das Trenn-Panel zwischen Symbol- und Textbereich.</summary>
			Private Sub SetPropertys_Panel_Spacer()
				With Me.PanelSpacer
					.BackColor = TitleBarColor
					.Location = New Point(119, 36)
					.Name = "PanelSpacer"
					.Size = New Size(1, 92)
					.TabIndex = 2
				End With
			End Sub

			''' <summary>Konfiguriert die Titelleiste und ihre Beschriftungen.</summary>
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

			''' <summary>Konfiguriert die Bildfläche und erstellt die erste Symbolvorschau.</summary>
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

			''' <summary>Konfiguriert die schreibgeschützte und scrollbar umgebrochene Nachrichtenfläche.</summary>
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

			''' <summary>Initialisiert die Designer-Komponenten des Formulars.</summary>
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

#Region "Enumerationen"

			''' <summary>Phasen des Fensters; Ein- und Ausblenden dürfen nicht gleichzeitig laufen.</summary>
			Private Enum AnimationState
				''' <summary>Das Fenster wurde erstellt, aber noch nicht geladen.</summary>
				Created
				''' <summary>Das Fenster wird eingeblendet und eingeschoben.</summary>
				Entering
				''' <summary>Das Fenster ist sichtbar.</summary>
				Visible
				''' <summary>Das Fenster wird ausgeblendet.</summary>
				Exiting
				''' <summary>Das Fenster wird freigegeben.</summary>
				Closed
			End Enum

#End Region

#Region "API Definitionen"

			''' <summary>Ermittelt die DPI entsprechend dem Bewusstseinskontext eines Fensters unter Windows 10 oder neuer.</summary>
			''' <param name="window">Handle des zu messenden Fensters.</param>
			''' <returns>Fenster-DPI oder 0 bei ungültigem Handle.</returns>
			<DllImport("user32.dll")>
			Private Shared Function GetDpiForWindow(window As IntPtr) As UInt32
			End Function

#End Region

		End Class

#End Region

#Region "Enumerationen"

		''' <summary>Definiert, wie der Zielmonitor eines Benachrichtigungsfensters bestimmt wird.</summary>
		Public Enum NotifyFormMonitor As Int32

			''' <summary>Verwendet den Monitor, auf dem sich der Mauszeiger beim Aufruf befindet.</summary>
			Mouse = 0

			''' <summary>Verwendet den primären Monitor.</summary>
			Primary = 1

			''' <summary>Verwendet den Monitor, dessen Gerätename in <see cref="NotifyForm.MonitorName"/> angegeben ist.</summary>
			Named = 2

		End Enum

		''' <summary>Definiert die verfügbaren Farbschemata des Benachrichtigungsfensters.</summary>
		Public Enum NotifyFormDesign As Int32

			''' <summary>Helles Design mit neutralen Farben.</summary>
			Bright = 0

			''' <summary>Farbiges Design mit hellblauem Inhalt und türkisfarbener Titelzeile.</summary>
			Colorful = 1

			''' <summary>Dunkles Design mit weißer Schrift.</summary>
			Dark = 2

		End Enum

		''' <summary>Definiert die Ecke der Arbeitsfläche, an der ein Benachrichtigungsfenster platziert wird.</summary>
		Public Enum NotifyFormPosition As Int32

			''' <summary>Platziert das Fenster oben links und stapelt weitere Fenster nach unten.</summary>
			TopLeft = 0

			''' <summary>Platziert das Fenster oben rechts und stapelt weitere Fenster nach unten.</summary>
			TopRight = 1

			''' <summary>Platziert das Fenster unten links und stapelt weitere Fenster nach oben.</summary>
			BottomLeft = 2

			''' <summary>Platziert das Fenster unten rechts und stapelt weitere Fenster nach oben.</summary>
			BottomRight = 3

		End Enum

		''' <summary>Definiert die verfügbaren Symboltypen des Benachrichtigungsfensters.</summary>
		Public Enum NotifyFormStyle As Int32

			''' <summary>Informationssymbol.</summary>
			Information = 0

			''' <summary>Fragesymbol.</summary>
			Question = 1

			''' <summary>Symbol für kritische Fehler.</summary>
			CriticalError = 2

			''' <summary>Warnsymbol.</summary>
			Exclamation = 3

		End Enum

#End Region

	End Class

End Namespace
