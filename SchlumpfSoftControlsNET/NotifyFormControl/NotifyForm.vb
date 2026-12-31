' --------------------------------------------------------------------------------------------------------
' Datei: NotifyForm.vb
' Author: Andreas Sauer
' Datum: 06.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing

Namespace NotifyFormControl

    ''' <summary>
    ''' Control zum Anzeigen von Benachrichtigungsfenstern.
    ''' </summary>
    <Description("Control zum Anzeigen von Benachrichtigungsfenstern.")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(NotifyForm), "NotifyFormControl.NotifyForm.bmp")>
    Public Class NotifyForm

        Inherits Component

        ''' <summary>Verhindert verschachtelte Initialisierungen über dieselbe Komponenteninstanz.</summary>
        Private _showInProgress As Boolean

#Region "Eigenschaften"

        ''' <summary>
        ''' Legt das Aussehen des Benachrichtigungsfensters fest.
        ''' </summary>
        ''' <value>
        ''' Ein Wert aus <see cref="NotifyFormDesign"/>
        ''' </value>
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


        ''' <summary>
        ''' Legt den Benachrichtigungstext fest der angezeigt werden soll.
        ''' </summary>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt den Benachrichtigungstext fest der angezeigt werden soll.")>
        <DefaultValue("Mitteilung")>
        Public Property Message As String

        ''' <summary>
        ''' Legt die Anzeigedauer des Benachrichtigungsfensters in ms fest.
        ''' </summary>
        ''' <remarks>
        ''' Der Wert 0 bewirkt das kein automatisches schließen des Fensters erfolgt.
        ''' </remarks>
        <Browsable(True)>
        <Category("Behavior")>
        <Description("Legt die Anzeigedauer des Benachrichtigungsfensters in ms fest.")>
        <DefaultValue(5000)>
        Public Property ShowTime As Int32

        ''' <summary>
        ''' Legt das anzuzeigende Symbol im Benachrichtigungsfensters fest.
        ''' </summary>
        ''' <value>
        ''' Ein Wert aus <see cref="NotifyFormStyle"/>
        ''' </value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt das anzuzeigende Symbol im Benachrichtigungsfensters fest.")>
        <DefaultValue(GetType(NotifyFormStyle), "Information")>
        Public Property Style As NotifyFormStyle

        ''' <summary>
        ''' Legt den Text der Titelzeile des Benachrichtigungsfensters fest.
        ''' </summary>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt den Text der Titelzeile des Benachrichtigungsfensters fest.")>
        <DefaultValue("Titel")>
        Public Property Title As String

#End Region

#Region "Öffentliche Methoden"

        ''' <summary>
        ''' Initialisiert eine neue Instanz der <see cref="NotifyForm"/> Klasse mit Standardwerten.
        ''' </summary>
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

        ''' <summary>
        ''' Zeigt das Meldungsfenster an.
        ''' </summary>
        ''' <exception cref="InvalidOperationException">Ein anderer Show-Aufruf derselben Instanz wird gerade initialisiert.</exception>
        ''' <remarks>Nach abgeschlossener Initialisierung kann ein weiterer Aufruf ein unabhängiges Fenster öffnen.</remarks>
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

		''' <summary>
		''' Erstellt eine Instanz des internen Popup-Formulars und zeigt sie an.
		''' </summary>
		Private Shared Sub ShowForm()
			Dim frm As New FormTemplate
			Try
				frm.Initialize()
			Catch
				frm.Dispose()
				Throw
			End Try
		End Sub

		''' <summary>
		''' Ermittelt das explizite Theme oder das zur <see cref="Design"/> -Eigenschaft passende Preset.
		''' </summary>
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

		''' <summary>
		''' Überträgt die Werte des Themes in die Anzeigeparameter des Popup-Formulars.
		''' </summary>
		''' <param name="theme">Das anzuwendende Theme.</param>
		Private Shared Sub SetFormTheme(theme As NotifyFormThemes.NotifyFormTheme)
			FormTemplate.BackgroundColor = theme.BackgroundColor
			FormTemplate.TextFieldColor = theme.TextFieldColor
			FormTemplate.TitleBarColor = theme.TitleBarColor
			FormTemplate.FontColor = theme.FontColor
			FormTemplate.PopupFont = theme.Font
		End Sub

		''' <summary>
		''' Ermittelt das anzuzeigende Symbol entsprechend dem eingestellten Stil.
		''' </summary>
		''' <param name="theme">Das Theme, aus dessen Icon-Set das Bild ausgewählt wird.</param>
		''' <returns>Ein Bild aus dem Icon-Set, das dem aktuell gewählten <see cref="Style"/> entspricht.</returns>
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

		''' <summary>
		''' Definiert die verfügbaren Farbschemata des Benachrichtigungsfensters.
		''' </summary>
		Public Enum NotifyFormDesign As Int32

			''' <summary>
			''' Helles Design mit neutralen Farben.
			''' </summary>
			Bright = 0

			''' <summary>
			''' Farbiges Design mit höherem Kontrast.
			''' </summary>
			Colorful = 1

			''' <summary>
			''' Dunkles Design für zurückhaltende Darstellung.
			''' </summary>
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

		''' <summary>
		''' Definiert die verfügbaren Symboltypen des Benachrichtigungsfensters.
		''' </summary>
		Public Enum NotifyFormStyle As Int32

			''' <summary>
			''' Informationssymbol.
			''' </summary>
			Information = 0

			''' <summary>
			''' Fragesymbol.
			''' </summary>
			Question = 1

			''' <summary>
			''' Symbol für kritische Fehler.
			''' </summary>
			CriticalError = 2

			''' <summary>
			''' Warnsymbol.
			''' </summary>
			Exclamation = 3

		End Enum

#End Region

	End Class

End Namespace
