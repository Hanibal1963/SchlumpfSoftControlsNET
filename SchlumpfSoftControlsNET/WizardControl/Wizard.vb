' --------------------------------------------------------------------------------------------------------
' Datei: Wizard.vb
' Author: Andreas Sauer
' Datum: 25.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Windows.Forms
Imports System.ComponentModel
Imports System.Drawing

Namespace WizardControl

    ''' <summary>Ein Steuerelement zum Erstellen eines Assistenten.</summary>
    <Description("Ein Control zum erstellen eines Assistenen")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(Wizard), "WizardControl.Wizard.bmp")>
    <Designer(GetType(WizardDesigner))>
    Public Class Wizard

        Inherits UserControl

#Region "Variablen"

        ''' <summary>Bild für die Kopfzeile von Standardseiten.</summary>
        Friend _ImageHeader As Image

        ''' <summary>Bild für Begrüßungs- und Abschlussseiten.</summary>
        Friend _ImageWelcome As Image

        ''' <summary>Optionale Schriftart für die Beschreibung auf Begrüßungs- und Abschlussseiten.</summary>
        Friend _WelcomeFont As Font

        ''' <summary>Optionale Titelschrift für Begrüßungs- und Abschlussseiten.</summary>
        Friend _WelcomeTitleFont As Font

        ''' <summary>Optionale Schriftart für die Beschreibung in Standardseiten.</summary>
        Friend _HeaderFont As Font

        ''' <summary>Optionale Titelschrift für Standardseiten.</summary>
        Friend _HeaderTitleFont As Font

        ''' <summary>Aktuell aktive Seite oder Nothing bei fehlender Auswahl.</summary>
        Friend _SelectedPage As WizardPage

        ''' <summary>Sammlung der Seiten des Assistenten.</summary>
        Friend _Pages As PagesCollection

        ''' <summary>Verhindert erneute Navigation während eines Seitenwechselereignisses.</summary>
        Private _navigating As Boolean

        ''' <summary>Gesetzter Sichtbarkeitsstatus der Hilfeschaltfläche.</summary>
        Friend _ButtonHelpVisible As Boolean

        ''' <summary>Abstand der Abbrechen-Schaltfläche vom rechten und unteren Rand.</summary>
        Friend ReadOnly _OffsetCancel As New Point(84, 36)

        ''' <summary>Abstand der Weiter-Schaltfläche vom rechten und unteren Rand.</summary>
        Friend ReadOnly _OffsetNext As New Point(164, 36)

        ''' <summary>Abstand der Zurück-Schaltfläche vom rechten und unteren Rand.</summary>
        Friend ReadOnly _OffsetBack As New Point(244, 36)

#End Region

#Region "Events"

        ''' <summary>Tritt vor einem Seitenwechsel auf und ermöglicht dessen Validierung und Abbruch.</summary>
        <Category("Behavior")>
        <Description("Tritt auf, bevor die Seiten des Assistenten gewechselt werden, um dem Benutzer die Möglichkeit zur Validierung zu geben.")>
        Public Event BeforeSwitchPages As EventHandler(Of BeforeSwitchPagesEventArgs)

        ''' <summary>Tritt nach einem Seitenwechsel auf und ermöglicht die Einrichtung der neuen Seite.</summary>
        <Category("Behavior")>
        <Description("Tritt auf, nachdem die Seiten des Assistenten gewechselt wurden, und gibt dem Benutzer die Möglichkeit, die neue Seite einzurichten.")>
        Public Event AfterSwitchPages As EventHandler(Of AfterSwitchPagesEventArgs)

        ''' <summary>Tritt beim Abbrechen auf und ermöglicht, das Schließen des Formulars zu verhindern.</summary>
        <Category("Behavior")>
        <Description("Tritt auf wenn der Benutzer auf Abbrechen geklickt hat.")>
        Public Event Cancel As CancelEventHandler

        ''' <summary>Tritt beim Abschluss des Assistenten vor dem Schließen des Formulars auf.</summary>
        <Category("Behavior")>
        <Description("Tritt auf, wenn der Assistent abgeschlossen ist, und gibt dem Benutzer die Möglichkeit, zusätzliche Aufgaben zu erledigen.")>
        Public Event Finish As EventHandler

        ''' <summary>Tritt auf, wenn der Benutzer auf die Hilfeschaltfläche klickt.</summary>
        <Category("Behavior")>
        <Description("Tritt auf, wenn der Benutzer auf die Hilfeschaltfläche klickt.")>
        Public Event Help As EventHandler

#End Region

#Region "Eigenschaften"

        ''' <summary>Ruft die Sichtbarkeit der Hilfeschaltfläche ab oder legt sie fest.</summary>
        ''' <value>True, wenn die Hilfeschaltfläche sichtbar ist, andernfalls False.</value>
        <Browsable(True)>
        <Category("Design")>
        <Description("Ruft die Sichtbarkeit Status der Hilfeschaltfläche ab oder legt diesen fest.")>
        <DefaultValue(True)>
        Public Property VisibleHelp As Boolean
            Get
                Return Me._ButtonHelpVisible
            End Get
            Set(value As Boolean)
                Me._ButtonHelpVisible = value
                Try
                    Dim e As EventArgs = Nothing
                    If Not Me._ButtonHelpVisible Then
                        Me.Controls.Remove(Me.ButtonHelp)
                        Me.OnResize(e)
                    Else
                        Me.Controls.Add(Me.ButtonHelp)
                        Me.OnResize(e)
                    End If
                Catch
                End Try
            End Set
        End Property

        ''' <summary>Ruft die Auflistung der Assistentenseiten ab.</summary>
        ''' <value>Die Auflistung der Seiten als <see cref="PagesCollection"/>.</value>
        <Browsable(True)>
        <Category("Design")>
        <Description("Ruft die Auflistung der Assistentenseiten in diesem Registerkartensteuerelement ab.")>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
        <Editor(GetType(PagesCollectionEditor), GetType(Design.UITypeEditor))>
        Public ReadOnly Property Pages As PagesCollection
            Get
                Return Me._Pages
            End Get
        End Property

        ''' <summary>Ruft das in der Kopfzeile der Standardseiten angezeigte Bild ab oder legt es fest.</summary>
        ''' <value>Das Bild für die Kopfzeile.</value>
        <Browsable(True)>
        <Category("Design")>
        <Description("Ruft das in der Kopfzeile der Standardseiten angezeigte Bild ab oder legt dieses fest.")>
        <DefaultValue(GetType(Image), "WizardControl_HeaderImage")>
        Public Property ImageHeader As Image
            Get
                Return Me._ImageHeader
            End Get
            Set(value As Image)
                If Me._ImageHeader IsNot value Then
                    Me._ImageHeader = value
                    Me.Invalidate()
                End If
            End Set
        End Property

        ''' <summary>Ruft das auf Begrüßungs- und Abschlussseiten angezeigte Bild ab oder legt es fest.</summary>
        ''' <value>Das Bild für Begrüßungs- und Abschlussseiten.</value>
        <Browsable(True)>
        <Category("Design")>
        <Description("Ruft das auf den Begrüßungs- und Abschlussseiten angezeigte Bild ab oder legt es fest.")>
        <DefaultValue(GetType(Image), "WizardControl_WelcomeImage")>
        Public Property ImageWelcome As Image
            Get
                Return Me._ImageWelcome
            End Get
            Set(value As Image)
                If Me._ImageWelcome IsNot value Then
                    Me._ImageWelcome = value
                    Me.Invalidate()
                End If
            End Set
        End Property

        ''' <summary>Ruft die Andockposition im übergeordneten Container ab oder legt sie fest.</summary>
        ''' <value>Die Andockposition des Steuerelements.</value>
        <Browsable(True)>
        <Category("Layout")>
        <Description("Ruft ab oder legt fest, an welcher Kante des übergeordneten Containers ein Steuerelement angedockt ist.")>
        <DefaultValue(DockStyle.Fill)>
        Public Overloads Property Dock As DockStyle
            Get
                Return MyBase.Dock
            End Get
            Set(value As DockStyle)
                MyBase.Dock = value
            End Set
        End Property

        ''' <summary>Ruft die Schriftart für die Beschreibung einer Standardseite ab oder legt sie fest.</summary>
        ''' <value>Die zugewiesene Schriftart oder die Schriftart des Steuerelements, wenn keine zugewiesen ist.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Ruft die Schriftart ab, die zum Anzeigen der Beschreibung einer Standardseite verwendet wird, oder legt diese fest.")>
        <DefaultValue(GetType(Font), "Font")>
        Public Property HeaderFont As Font
            Get
                Return If(Me._HeaderFont, MyBase.Font)
            End Get
            Set(value As Font)
                If Me._HeaderFont IsNot value Then
                    Me._HeaderFont = value
                    Me.Invalidate()
                End If
            End Set
        End Property

        ''' <summary>Ruft die Schriftart für den Titel einer Standardseite ab oder legt sie fest.</summary>
        ''' <value>Die zugewiesene Schriftart oder eine fette, um zwei Punkte größere Standardschrift.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Ruft die Schriftart ab, die zum Anzeigen des Titels einer Standardseite verwendet wird, oder legt diese fest.")>
        <DefaultValue(GetType(Font), "Font")>
        Public Property HeaderTitleFont As Font
            Get
                Return If(
                    Me._HeaderTitleFont,
                    New Font(MyBase.Font.FontFamily, MyBase.Font.Size + 2.0F, FontStyle.Bold))
            End Get
            Set(value As Font)
                If Me._HeaderTitleFont IsNot value Then
                    Me._HeaderTitleFont = value
                    Me.Invalidate()
                End If
            End Set
        End Property

        ''' <summary>Ruft die Schriftart für die Beschreibung einer Begrüßungs- oder Abschlussseite ab oder legt sie fest.</summary>
        ''' <value>Die zugewiesene Schriftart oder die Schriftart des Steuerelements, wenn keine zugewiesen ist.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Ruft die Schriftart ab, die zum Anzeigen der Beschreibung einer Begrüßungs- oder Abschlussseite verwendet wird, oder legt diese fest.")>
        <DefaultValue(GetType(Font), "Font")>
        Public Property WelcomeFont As Font
            Get
                Return If(Me._WelcomeFont, MyBase.Font)
            End Get
            Set(value As Font)
                If Me._WelcomeFont IsNot value Then
                    Me._WelcomeFont = value
                    Me.Invalidate()
                End If
            End Set
        End Property

        ''' <summary>Ruft die Schriftart für den Titel einer Begrüßungs- oder Abschlussseite ab oder legt sie fest.</summary>
        ''' <value>Die zugewiesene Schriftart oder eine fette, um zehn Punkte größere Standardschrift.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Ruft die Schriftart ab, die zum Anzeigen des Titels einer Begrüßungs- oder Abschlussseite verwendet wird, oder legt diese fest.")>
        <DefaultValue(GetType(Font), "Font")>
        Public Property WelcomeTitleFont As Font
            Get
                Return If(
                    Me._WelcomeTitleFont,
                    New Font(MyBase.Font.FontFamily, MyBase.Font.Size + 10.0F, FontStyle.Bold))
            End Get
            Set(value As Font)
                If Me._WelcomeTitleFont IsNot value Then
                    Me._WelcomeTitleFont = value
                    Me.Invalidate()
                End If
            End Set
        End Property

#End Region

#Region "ausgeblendete Eigenschaften"

        ''' <summary>Ruft die aktuell ausgewählte Seite ab oder aktiviert eine Seite aus der Sammlung.</summary>
        ''' <value>Die ausgewählte Seite oder Nothing, wenn keine Seite ausgewählt ist.</value>
        ''' <remarks>Nothing hebt die Auswahl auf; Seiten außerhalb der Sammlung werden ignoriert.</remarks>
        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property SelectedPage As WizardPage
            Get
                Return Me._SelectedPage
            End Get
            Set(value As WizardPage)
                Me.ActivatePage(value)
            End Set
        End Property

        ''' <summary>Ruft den Index der aktuell ausgewählten Seite ab oder aktiviert die Seite am angegebenen Index.</summary>
        ''' <value>Der Seitenindex oder -1, wenn keine Seite ausgewählt ist.</value>
        ''' <remarks>Bei leerer Sammlung wird jeder gesetzte Wert ignoriert. Der Wert -1 ändert die Auswahl nicht.</remarks>
        ''' <exception cref="ArgumentOutOfRangeException">Die Sammlung ist nicht leer und der Index liegt außerhalb des Bereichs von -1 bis zum letzten Seitenindex.</exception>
        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property SelectedIndex As Int32
            Get
                Return Me._Pages.IndexOf(Me._SelectedPage)
            End Get
            Set(value As Int32)
                If Me._Pages.Count = 0 Then
                    Me.ActivatePage(-1)
                    Return
                End If
                If value < -1 OrElse value >= Me._Pages.Count Then
                    Throw New ArgumentOutOfRangeException($"SelectedIndex", value, $"Der Seitenindex muss zwischen 0 und {Me._Pages.Count - 1} liegen ")
                End If
                Me.ActivatePage(value)
            End Set
        End Property

        ''' <summary>Ruft ab oder legt fest, ob die Schaltfläche "Weiter" aktiviert ist.</summary>
        ''' <value>True, wenn die Schaltfläche aktiviert ist, andernfalls False.</value>
        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property NextEnabled As Boolean
            Get
                Return Me.ButtonNext.Enabled
            End Get
            Set(value As Boolean)
                Me.ButtonNext.Enabled = value
            End Set
        End Property

        ''' <summary>Ruft ab oder legt fest, ob die Schaltfläche "Zurück" aktiviert ist.</summary>
        ''' <value>True, wenn die Schaltfläche aktiviert ist, andernfalls False.</value>
        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property BackEnabled As Boolean
            Get
                Return Me.ButtonBack.Enabled
            End Get
            Set(value As Boolean)
                Me.ButtonBack.Enabled = value
            End Set
        End Property

        ''' <summary>Ruft den Text der Schaltfläche "Weiter" ab oder legt ihn fest.</summary>
        ''' <value>Der Schaltflächentext.</value>
        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property NextText As String
            Get
                Return Me.ButtonNext.Text
            End Get
            Set(value As String)
                Me.ButtonNext.Text = value
            End Set
        End Property

        ''' <summary>Ruft den Text der Schaltfläche "Zurück" ab oder legt ihn fest.</summary>
        ''' <value>Der Schaltflächentext.</value>
        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property BackText As String
            Get
                Return Me.ButtonBack.Text
            End Get
            Set(value As String)
                Me.ButtonBack.Text = value
            End Set
        End Property

        ''' <summary>Ruft den Text der Schaltfläche "Abbrechen" ab oder legt ihn fest.</summary>
        ''' <value>Der Schaltflächentext.</value>
        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property CancelText As String
            Get
                Return Me.ButtonCancel.Text
            End Get
            Set(value As String)
                Me.ButtonCancel.Text = value
            End Set
        End Property

        ''' <summary>Ruft den Text der Schaltfläche "Hilfe" ab oder legt ihn fest.</summary>
        ''' <value>Der Schaltflächentext.</value>
        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property HelpText As String
            Get
                Return Me.ButtonHelp.Text
            End Get
            Set(value As String)
                Me.ButtonHelp.Text = value
            End Set
        End Property

#End Region

#Region "öffentliche Methoden"

        ''' <summary>Erstellt einen Assistenten mit Standardbildern, Zeichenstilen und einer leeren Seitensammlung.</summary>
        Public Sub New()
            Me.InitializeComponent()
            Me.InitializeVariables()
            Me.InitializeStyles()
            MyBase.Dock = DockStyle.Fill
            Me._Pages = New PagesCollection(Me)
        End Sub

        ''' <summary>Fordert den Wechsel zur nächsten Seite an oder deaktiviert "Weiter" auf der letzten Seite.</summary>
        Public Sub [Next]()
            If Me._navigating OrElse Me.SelectedIndex < 0 Then
                Return
            End If
            If Me.SelectedIndex = Me._Pages.Count - 1 Then
                Me.ButtonNext.Enabled = False
            Else
                Me.OnBeforeSwitchPages(New BeforeSwitchPagesEventArgs(Me.SelectedIndex, Me.SelectedIndex + 1))
            End If
        End Sub

        ''' <summary>Fordert den Wechsel zur vorherigen Seite an oder deaktiviert "Zurück" auf der ersten Seite.</summary>
        Public Sub Back()
            If Me._navigating OrElse Me.SelectedIndex < 0 Then
                Return
            End If
            If Me.SelectedIndex = 0 Then
                Me.ButtonBack.Enabled = False
            Else
                Me.OnBeforeSwitchPages(New BeforeSwitchPagesEventArgs(Me.SelectedIndex, Me.SelectedIndex - 1))
            End If
        End Sub

#End Region

#Region "interne Methoden"

        ''' <summary>Initialisiert die Bilder und den Ausgangszustand des Assistenten.</summary>
        Private Sub InitializeVariables()
            Me._ImageHeader = My.Resources.WizardControl_HeaderImage
            Me._ImageWelcome = My.Resources.WizardControl_WelcomeImage
            Me._WelcomeFont = Nothing
            Me._WelcomeTitleFont = Nothing
            Me._HeaderFont = Nothing
            Me._HeaderTitleFont = Nothing
            Me._SelectedPage = Nothing
            Me._Pages = Nothing
            Me._ButtonHelpVisible = True
        End Sub

        ''' <summary>Aktiviert benutzerdefiniertes Zeichnen und doppelte Pufferung.</summary>
        Private Sub InitializeStyles()
            Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
            Me.SetStyle(ControlStyles.DoubleBuffer, True)
            Me.SetStyle(ControlStyles.ResizeRedraw, True)
            Me.SetStyle(ControlStyles.UserPaint, True)
        End Sub

        ''' <summary>Aktiviert die Seite am angegebenen Index, sofern dieser gültig ist.</summary>
        ''' <param name="index">Der Seitenindex.</param>
        ''' <remarks>Ungültige Indizes werden ignoriert.</remarks>
        Private Sub ActivatePage(index As Int32)
            If index >= 0 AndAlso index < Me._Pages.Count Then
                Dim page As WizardPage = Me._Pages(index)
                Me.ActivatePage(page)
            End If
        End Sub

        ''' <summary>Aktiviert eine Seite und aktualisiert Anzeige, Fokus und Navigationsschaltflächen.</summary>
        ''' <param name="page">Die zu aktivierende Seite.</param>
        ''' <remarks>Nothing hebt die Auswahl auf; Seiten außerhalb der Sammlung werden ignoriert.</remarks>
        Private Sub ActivatePage(page As WizardPage)
            If page Is Nothing Then
                If Me._SelectedPage IsNot Nothing Then
                    Me._SelectedPage.Visible = False
                End If
                Me._SelectedPage = Nothing
                Me.ButtonBack.Enabled = False
                Me.ButtonNext.Enabled = False
                Me.Invalidate()
                Return
            End If
            If Not Me._Pages.Contains(page) Then
                Return
            End If
            If Me._SelectedPage IsNot Nothing Then
                Me._SelectedPage.Visible = False
            End If
            Me._SelectedPage = page
            If Me._SelectedPage IsNot Nothing Then
                Me._SelectedPage.Parent = Me
                If Not Me.Contains(Me._SelectedPage) Then
                    Me.Container.Add(Me._SelectedPage)
                End If
                Select Case Me._SelectedPage.Style
                    Case PageStyle.Finish
                        Me.ButtonCancel.Text = $"Beenden"
                        Me.ButtonCancel.DialogResult = DialogResult.OK
                    Case Else
                        Me.ButtonCancel.Text = $"Abbruch"
                        Me.ButtonCancel.DialogResult = DialogResult.Cancel
                End Select
                If Me._SelectedPage.Style = PageStyle.Custom And Me._SelectedPage Is Me._Pages(Me._Pages.Count - 1) Then
                    Me.ButtonCancel.Text = $"Weiter"
                    Me.ButtonCancel.DialogResult = DialogResult.OK
                End If
                Me._SelectedPage.SetBounds(0, 0, Me.Width, Me.Height - 48)
                Me._SelectedPage.Visible = True
                Me._SelectedPage.BringToFront()
                FocusFirstTabIndex(Me._SelectedPage)
            End If
            Me.ButtonBack.Enabled = Me.SelectedIndex > 0
            If Me.SelectedIndex < Me._Pages.Count - 1 Then
                Me.ButtonNext.Enabled = True
            Else
                If Not Me.DesignMode Then
                End If
                Me.ButtonNext.Enabled = False
            End If
            If Me._SelectedPage IsNot Nothing Then
                Me._SelectedPage.Invalidate()
            Else
                Me.Invalidate()
            End If
        End Sub

        ''' <summary>Fokussiert das direkt enthaltene fokussierbare Steuerelement mit dem niedrigsten TabIndex.</summary>
        ''' <param name="container">Der Container, dessen Steuerelemente durchsucht werden.</param>
        ''' <remarks>Wenn kein geeignetes Steuerelement gefunden wird, wird versucht, den Container zu fokussieren.</remarks>
        Private Shared Sub FocusFirstTabIndex(container As Control)
            Dim control As Control = Nothing
            For Each control2 As Control In container.Controls
                If control2.CanFocus AndAlso (control Is Nothing OrElse control2.TabIndex < control.TabIndex) Then
                    control = control2
                End If
            Next
            If control IsNot Nothing Then
                Dim unused = control.Focus()
            Else
                Dim unused1 = container.Focus()
            End If
        End Sub

        ''' <summary>Löst das Ereignis vor dem Seitenwechsel aus und führt diesen aus, sofern er nicht abgebrochen wird.</summary>
        ''' <param name="e">Die Ereignisdaten.</param>
        Protected Overridable Sub OnBeforeSwitchPages(e As BeforeSwitchPagesEventArgs)
            If Me._navigating Then Return
            Me._navigating = True
            Try
                Dim originalPage = Me.SelectedPage
                Dim originalVersion = Me._Pages.Version
                RaiseEvent BeforeSwitchPages(Me, e)
                If e.Cancel OrElse Me.SelectedPage IsNot originalPage OrElse Me._Pages.Version <> originalVersion OrElse
                    e.NewIndex < 0 OrElse e.NewIndex >= Me._Pages.Count Then
                    Return
                End If
                Me.ActivatePage(e.NewIndex)
                Me.OnAfterSwitchPages(e)
            Finally
                Me._navigating = False
            End Try
        End Sub

        ''' <summary>Löst das Ereignis nach dem Seitenwechsel aus.</summary>
        ''' <param name="e">Die Ereignisdaten.</param>
        Protected Overridable Sub OnAfterSwitchPages(e As AfterSwitchPagesEventArgs)
            RaiseEvent AfterSwitchPages(Me, e)
        End Sub

        ''' <summary>Löst das Abbruchereignis aus und schließt das Formular, sofern der Abbruch nicht verhindert wird.</summary>
        ''' <param name="e">Die Ereignisdaten.</param>
        Protected Overridable Sub OnCancel(e As CancelEventArgs)
            RaiseEvent Cancel(Me, e)
            If e.Cancel Then
                Me.ParentForm.DialogResult = DialogResult.None
            Else
                Me.ParentForm.Close()
            End If
        End Sub

        ''' <summary>Löst das Abschlussereignis aus und schließt das Formular.</summary>
        ''' <param name="e">Die Ereignisdaten.</param>
        Protected Overridable Sub OnFinish(e As EventArgs)
            RaiseEvent Finish(Me, e)
            Me.ParentForm.Close()
        End Sub

        ''' <summary>Löst das Hilfeereignis aus.</summary>
        ''' <param name="e">Die Ereignisdaten.</param>
        Protected Overridable Sub OnHelp(e As EventArgs)
            RaiseEvent Help(Me, e)
        End Sub

        ''' <summary>Aktiviert nach dem Laden die erste Seite, sofern eine vorhanden ist.</summary>
        ''' <param name="e">Die Ereignisdaten des Ladevorgangs.</param>
        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)
            If Me._Pages.Count > 0 Then
                Me.ActivatePage(0)
            End If
        End Sub

        ''' <summary>Passt die aktive Seite und die Schaltflächen an die neue Größe an.</summary>
        ''' <param name="e">Die Ereignisdaten der Größenänderung.</param>
        Protected Overrides Sub OnResize(e As EventArgs)
            MyBase.OnResize(e)
            Me._SelectedPage?.SetBounds(0, 0, Me.Width, Me.Height - 48)
            Me.ButtonHelp.Location = New Point(Me.ButtonHelp.Location.X, Me.Height - Me._OffsetBack.Y)
            Me.ButtonBack.Location = New Point(Me.Width - Me._OffsetBack.X, Me.Height - Me._OffsetBack.Y)
            Me.ButtonNext.Location = New Point(Me.Width - Me._OffsetNext.X, Me.Height - Me._OffsetNext.Y)
            Me.ButtonCancel.Location = New Point(Me.Width - Me._OffsetCancel.X, Me.Height - Me._OffsetCancel.Y)
            MyBase.Refresh()
        End Sub

        ''' <summary>Zeichnet die Trennlinie oberhalb des Navigationsbereichs.</summary>
        ''' <param name="e">Die Zeichenfläche und weitere Daten des Zeichenereignisses.</param>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim clientRectangle = MyBase.ClientRectangle
            clientRectangle.Y = Me.Height - 48
            clientRectangle.Height = 48
            ControlPaint.DrawBorder3D(e.Graphics, clientRectangle, Border3DStyle.Etched, Border3DSide.Top)
        End Sub

        ''' <summary>Leitet hinzugefügte Steuerelemente gegebenenfalls an die aktive Seite weiter.</summary>
        ''' <param name="e">Die Daten einschließlich des hinzugefügten Steuerelements.</param>
        Protected Overrides Sub OnControlAdded(e As ControlEventArgs)
            If Not (TypeOf e.Control Is WizardPage) AndAlso e.Control IsNot Me.ButtonCancel AndAlso e.Control IsNot Me.ButtonNext AndAlso e.Control IsNot Me.ButtonBack Then
                Me._SelectedPage?.Controls.Add(e.Control)
            Else
                MyBase.OnControlAdded(e)
            End If
        End Sub

#End Region

#Region "Ereignisbehandlung"

        ''' <summary>Löst beim Klicken auf die Hilfeschaltfläche das Hilfeereignis aus.</summary>
        ''' <param name="sender">Die angeklickte Schaltfläche.</param>
        ''' <param name="e">Die Ereignisdaten des Klicks.</param>
        Private Sub ButtonHelp_Click(sender As Object, e As EventArgs) Handles ButtonHelp.Click
            Me.OnHelp(EventArgs.Empty)
        End Sub

        ''' <summary>Fordert beim Klicken den Wechsel zur vorherigen Seite an.</summary>
        ''' <param name="sender">Die angeklickte Schaltfläche.</param>
        ''' <param name="e">Die Ereignisdaten des Klicks.</param>
        Private Sub ButtonBack_Click(sender As Object, e As EventArgs) Handles ButtonBack.Click
            Me.Back()
        End Sub

        ''' <summary>Fordert beim Klicken den Wechsel zur nächsten Seite an.</summary>
        ''' <param name="sender">Die angeklickte Schaltfläche.</param>
        ''' <param name="e">Die Ereignisdaten des Klicks.</param>
        Private Sub ButtonNext_Click(sender As Object, e As EventArgs) Handles ButtonNext.Click
            Me.Next()
        End Sub

        ''' <summary>Behandelt abhängig vom Dialogergebnis den Abbruch oder Abschluss des Assistenten.</summary>
        ''' <param name="sender">Die angeklickte Schaltfläche.</param>
        ''' <param name="e">Die Ereignisdaten des Klicks.</param>
        Private Sub ButtonCancel_Click(sender As Object, e As EventArgs) Handles ButtonCancel.Click
            If Me.ButtonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel Then
                Me.OnCancel(New CancelEventArgs())
            ElseIf Me.ButtonCancel.DialogResult = System.Windows.Forms.DialogResult.OK Then
                Me.OnFinish(EventArgs.Empty)
            End If
        End Sub

#End Region

    End Class


End Namespace