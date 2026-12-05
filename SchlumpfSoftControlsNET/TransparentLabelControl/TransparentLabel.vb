' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabel.vb
' Author: Andreas Sauer
' Datum: 05.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Namespace TransparentLabelControl

    ''' <summary>Zeigt Text mit transparentem Hintergrund an und verwendet angepasste Fenster- und Zeichenstile.</summary>
    <Description("Ein Steuerelement zum Anzeigen eines Textes mit durchscheinendem Hintergrund.")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(TransparentLabel), "TransparentLabelControl.TransparentLabel.bmp")>
    Public Class TransparentLabel

        Inherits Label

        ''' <summary>Erweiterter Fensterstil, der die Zeichenreihenfolge gegenüber gleichgeordneten Fenstern beeinflusst.</summary>
        Private Const WS_EX_TRANSPARENT As Int32 = &H20

#Region "Öffentliche Methoden"

        ''' <summary>Initialisiert eine neue Instanz der <see cref="TransparentLabel"/>-Klasse mit transparentem Hintergrund.</summary>
        Public Sub New()

            ' Die Stil-Einstellungen werden bei der Konstruktion für die transparente Darstellung gesetzt.
            Me.Name = NameOf(TransparentLabel)
            Me.InitializeStyles()
            Me.BackColor = Color.Transparent

        End Sub

#End Region

#Region "Eigenschaften"

        ''' <summary>Ruft die Hintergrundfarbe ab oder setzt sie auf transparent. Im Designer ist die Eigenschaft ausgeblendet.</summary>
        ''' <value>Die transparente Hintergrundfarbe; <see cref="Color.Empty"/> wird ebenfalls als Eingabe akzeptiert.</value>
        ''' <exception cref="ArgumentException">Der zugewiesene Wert ist weder <see cref="Color.Transparent"/> noch <see cref="Color.Empty"/>.</exception>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        <DefaultValue(GetType(Color), "Transparent")>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Overrides Property BackColor As Color
            Get
                Return MyBase.BackColor
            End Get
            Set(value As Color)
                ' Color.Empty wird wie ein transparenter Wert behandelt; andere Farben verletzen die Transparenzvorgabe.
                If value <> Color.Transparent AndAlso value <> Color.Empty Then
                    Throw New ArgumentException("Für dieses Steuerelement ist nur Color.Transparent zulässig.", NameOf(value))
                End If

                ' Für dieses Steuerelement wird BackColor immer transparent erzwungen.
                MyBase.BackColor = Color.Transparent
            End Set
        End Property

        ''' <summary>Ruft das Hintergrundbild der Basisklasse ab oder legt es fest. Im Designer ist die Eigenschaft ausgeblendet.</summary>
        ''' <value>Das Hintergrundbild des Steuerelements.</value>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Overrides Property BackgroundImage As Image
            Get
                ' Trotz der Ausblendung im Designer bleibt der Zugriff über die Basiseigenschaft möglich.
                Return MyBase.BackgroundImage
            End Get
            Set(value As Image)
                MyBase.BackgroundImage = value
            End Set
        End Property

        ''' <summary>Ruft die Anordnung des Hintergrundbilds ab oder legt sie in der Basisklasse fest. Im Designer ist die Eigenschaft ausgeblendet.</summary>
        ''' <value>Die Anordnung des Hintergrundbilds.</value>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Overrides Property BackgroundImageLayout As ImageLayout
            Get
                ' Die Anordnung wird weiterhin von der Basisklasse verwaltet.
                Return MyBase.BackgroundImageLayout
            End Get
            Set(value As ImageLayout)
                MyBase.BackgroundImageLayout = value
            End Set
        End Property

        ''' <summary>Ruft den Darstellungsstil der Basisklasse ab oder legt ihn fest. Im Designer ist die Eigenschaft ausgeblendet.</summary>
        ''' <value>Der Darstellungsstil des Labels.</value>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Shadows Property FlatStyle As FlatStyle
            Get
                ' Shadows verdeckt die Basiseigenschaft für diesen Typ; der Wert bleibt in der Basisklasse gespeichert.
                Return MyBase.FlatStyle
            End Get
            Set(value As FlatStyle)
                MyBase.FlatStyle = value
            End Set
        End Property

#End Region

#Region "Interne Methoden"

        ''' <summary>Konfiguriert die relevanten <see cref="ControlStyles"/> für das Label.</summary>
        ''' <remarks><para><see cref="ControlStyles.Opaque"/> unterdrückt das Zeichnen des Hintergrunds; <see cref="ControlStyles.SupportsTransparentBackColor"/> erlaubt transparente Hintergrundfarben.</para><para>Das Deaktivieren von <c>OptimizedDoubleBuffer</c> hilft, unerwünschte Übermal-Effekte zu vermeiden.</para></remarks>
        Private Sub InitializeStyles()

            ' Relevante Transparenz-Styles in einem Schritt setzen.
            Me.SetStyle(ControlStyles.Opaque Or ControlStyles.SupportsTransparentBackColor, True)

            ' Doppelbuffering für eine zum Eltern-Steuerelement konsistente Transparenzdarstellung deaktivieren.
            Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, False)

            ' Style-Änderungen auf das Handle anwenden.
            Me.UpdateStyles()

        End Sub

        ''' <summary>Liefert angepasste Erstellungsparameter für das Fensterhandle des Steuerelements.</summary>
        ''' <remarks><para><c>WS_EX_TRANSPARENT</c> verzögert das Zeichnen, bis darunterliegende gleichgeordnete Fenster desselben Threads gezeichnet wurden.</para><para>Weitere Informationen: <see href="https://stackoverflow.com/questions/511320/transparent-control-backgrounds-on-a-vb-net-gradient-filled-form"/> und <see href="https://learn.microsoft.com/de-de/windows/win32/winmsg/extended-window-styles"/>.</para></remarks>
        ''' <value>Die angepassten <see cref="CreateParams"/> mit aktiviertem WS_EX_TRANSPARENT-Stil.</value>
        Protected Overrides ReadOnly Property CreateParams As CreateParams
            Get
                ' Ausgangswerte vom Basistyp übernehmen.
                Dim cp As CreateParams = MyBase.CreateParams

                ' Erweiterten Fensterstil WS_EX_TRANSPARENT hinzufügen.
                ' Quelle: https://learn.microsoft.com/de-de/windows/win32/winmsg/extended-window-styles
                cp.ExStyle = cp.ExStyle Or WS_EX_TRANSPARENT

                ' Angepasste Erstellungsparameter an WinForms zurückgeben.
                Return cp
            End Get
        End Property

#End Region

    End Class

End Namespace
