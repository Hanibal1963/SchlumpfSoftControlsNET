' --------------------------------------------------------------------------------------------------------
' Datei: MultiDigit.vb
' Author: Andreas Sauer
' Datum: 06.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing

Namespace SevenSegmentControl

    ''' <summary>Stellt ein Control dar, das mehrere Siebensegmentanzeigen enthält.</summary>
    ''' <remarks>Die Einzelanzeigen werden von rechts nach links angeordnet und gemeinsam konfiguriert.</remarks>
    <Description("Stellt ein Control dar, das mehrere Siebensegmentanzeigen enthält.")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(MultiDigit), "SevenSegmentControl.MultiDigit.bmp")>
    Public Class MultiDigit

        Inherits Control

#Region "Definition der Variablen"

        ''' <summary>Enthält die untergeordneten Einzelanzeigen zur Darstellung der Zeichen.</summary>
        ''' <remarks>Der Index 0 bezeichnet die rechte Einzelanzeige.</remarks>
        Private _Digits As SingleDigit()

        ''' <summary>Speichert den Innenabstand, der für jede Einzelanzeige angewendet wird.</summary>
        ''' <remarks>Änderungen werden über UpdateSegments an die Einzelanzeigen übertragen.</remarks>
        Private _DigitPadding As Padding

        ''' <summary>Speichert den aktuell darzustellenden Textwert.</summary>
        ''' <remarks>ApplyValue verteilt die Zeichen und Dezimalpunkte auf die Einzelanzeigen.</remarks>
        Private _Value As String

        ''' <summary>Speichert die Breite der LED-Segmente in Pixeln.</summary>
        ''' <remarks>Der Wert wird an alle Einzelanzeigen weitergegeben.</remarks>
        Private _SegmentWidth As Int32

        ''' <summary>Speichert den Scherkoeffizienten für die Kursivschrift; negative Werte neigen nach links.</summary>
        ''' <remarks>Der Wert wird an alle Einzelanzeigen weitergegeben.</remarks>
        Private _ItalicFactor As Single

        ''' <summary>Speichert die Hintergrundfarbe des Controls.</summary>
        ''' <remarks>Die Farbe wird auch für den Hintergrund der Einzelanzeigen verwendet.</remarks>
        Private _BackgroundColor As Color

        ''' <summary>Speichert die Farbe, mit der inaktive Segmente gezeichnet werden.</summary>
        ''' <remarks>Bei automatischer Farbleitung bleibt dieser manuelle Wert gespeichert.</remarks>
        Private _InactiveColor As Color

        ''' <summary>Speichert die Farbe, mit der aktive Segmente gezeichnet werden.</summary>
        ''' <remarks>Der Wert wird an alle Einzelanzeigen weitergegeben.</remarks>
        Private _ForeColor As Color

        ''' <summary>Gibt an, ob der Dezimalpunkt pro Einzelanzeige sichtbar sein kann.</summary>
        ''' <remarks>Die Aktivierung einzelner Dezimalpunkte wird durch den Anzeigewert bestimmt.</remarks>
        Private _ShowDecimalPoint As Boolean

        ''' <summary>Qualitätseinstellung für alle enthaltenen Einzelanzeigen.</summary>
        ''' <remarks>Der Anfangswert ist Performance.</remarks>
        Private _qualityMode As SegmentQualityMode = SegmentQualityMode.Performance

        ''' <summary>Steuert die automatische Ableitung der inaktiven Segmentfarbe.</summary>
        ''' <remarks>Der Anfangswert ist False; die manuelle Farbe bleibt gespeichert.</remarks>
        Private _autoInactiveColor As Boolean

#End Region

#Region "Definition der Eigenschaften"

        ''' <summary>Aktiviert die automatische Ableitung der inaktiven Farbe für alle Einzelanzeigen.</summary>
        ''' <remarks>Standard ist False. Die manuell eingestellte InactiveColor bleibt beim Umschalten erhalten.</remarks>
        <Category("Appearance")>
        <Description("Leitet die Farbe inaktiver Segmente aus Vorder- und Hintergrundfarbe ab.")>
        <DefaultValue(False)>
        Public Property AutoInactiveColor As Boolean
            Get
                Return Me._autoInactiveColor
            End Get
            Set(value As Boolean)
                If Me._autoInactiveColor = value Then Return
                Me._autoInactiveColor = value
                For Each digit As SingleDigit In Me._Digits
                    digit.AutoInactiveColor = value
                Next
            End Set
        End Property

        ''' <summary>Legt die Zeichenqualität aller Einzelanzeigen fest.</summary>
        ''' <remarks>Standard ist Performance; HighQuality verwendet die bisherige Kantenglättung.</remarks>
        ''' <exception cref="InvalidEnumArgumentException">Wenn ein nicht unterstützter Modus zugewiesen wird.</exception>
        <Category("Appearance")>
        <Description("Legt die Zeichenqualität aller Einzelanzeigen fest.")>
        <DefaultValue(SegmentQualityMode.Performance)>
        Public Property QualityMode As SegmentQualityMode
            Get
                Return Me._qualityMode
            End Get
            Set(value As SegmentQualityMode)
                ValidateQualityMode(value)
                If Me._qualityMode = value Then Return
                Me._qualityMode = value
                For Each digit As SingleDigit In Me._Digits
                    digit.QualityMode = value
                Next
            End Set
        End Property

        ''' <summary> Legt die Farbe inaktiver Segmente fest oder gibt diese zurück.</summary>
        ''' <remarks>Bei aktivem AutoInactiveColor wird dieser gespeicherte Wert nicht zum Zeichnen verwendet.</remarks>
        <Category("Appearance")>
        <Description("Legt die Farbe inaktiver Segmente fest oder gibt diese zurück.")>
        <DefaultValue(GetType(Color), "DarkGreen")>
        Public Property InactiveColor As Color
            Get
                Return Me._InactiveColor
            End Get
            Set(value As Color)
                Me._InactiveColor = value
                Me.UpdateSegments()
            End Set
        End Property

        ''' <summary> Legt die Breite der LED-Segmente fest oder gibt diese zurück.</summary>
        ''' <remarks>Der Wert wird in Pixeln angegeben und an alle Einzelanzeigen übertragen.</remarks>
        <Category("Appearance")>
        <Description("Legt die Breite der LED-Segmente fest oder gibt diese zurück.")>
        <DefaultValue(10)>
        Public Property SegmentWidth As Int32
            Get
                Return Me._SegmentWidth
            End Get
            Set(value As Int32)
                Me._SegmentWidth = value
                Me.UpdateSegments()
            End Set
        End Property

        ''' <summary>Scherkoeffizient für die Kursivschrift der Anzeige.</summary>
        ''' <remarks>Standardwert ist -0.1</remarks>
        <Category("Appearance")>
        <Description("Scherkoeffizient für die Kursivschrift der Anzeige.")>
        <DefaultValue(-0.1)>
        Public Property ItalicFactor As Single
            Get
                Return Me._ItalicFactor
            End Get
            Set(value As Single)
                Me._ItalicFactor = value
                Me.UpdateSegments()
            End Set
        End Property

        ''' <summary> Gibt an, ob die Dezimalpunkt-LED angezeigt wird.</summary>
        ''' <remarks>Die Einstellung gilt für alle Einzelanzeigen; der Anzeigewert bestimmt die aktiven Dezimalpunkte.</remarks>
        <Category("Appearance")>
        <Description("Gibt an, ob die Dezimalpunkt-LED angezeigt wird.")>
        <DefaultValue(True)>
        Public Property ShowDecimalPoint As Boolean
            Get
                Return Me._ShowDecimalPoint
            End Get
            Set(value As Boolean)
                Me._ShowDecimalPoint = value
                Me.UpdateSegments()
            End Set
        End Property

        ''' <summary>Anzahl der Digits in diesem Control.</summary>
        ''' <remarks>Werte von 1 bis 100 erzeugen neue Einzelanzeigen; andere Werte werden ignoriert.</remarks>
        <Category("Appearance")>
        <Description("Anzahl der Digits in diesem Control.")>
        <DefaultValue(1)>
        Public Property DigitCount As Int32
            Get
                Return Me._Digits.Length
            End Get
            Set(value As Int32)
                If value > 0 AndAlso value <= 100 Then Me.CreateSegments(value)
            End Set
        End Property

        ''' <summary>Auffüllung, die für jedes Digit im Control gilt.</summary>
        ''' <remarks>Passen Sie diese Zahlen an, um das perfekte Erscheinungsbild für das Control Ihrer Größe zu erhalten.</remarks>
        <Category("Appearance")>
        <Description("Auffüllung, die für jedes Digit im Control gilt.")>
        <DefaultValue(GetType(Padding), "0,0,0,0")>
        Public Property DigitPadding As Padding
            Get
                Return Me._DigitPadding
            End Get
            Set(value As Padding)
                Me._DigitPadding = value
                Me.UpdateSegments()
            End Set
        End Property

        ''' <summary>Der auf dem Control anzuzeigende Wert.</summary>
        ''' <remarks>Kann Zahlen, bestimmte Buchstaben und Dezimalpunkte enthalten. Die erneute Zuweisung desselben Werts verändert die Einzelanzeigen nicht.</remarks>
        <Category("Appearance")>
        <Description("Der auf dem Control anzuzeigende Wert.")>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
        Public Property Value As String
            Get
                Return Me._Value
            End Get
            Set(value As String)
                If String.Equals(Me._Value, value, StringComparison.Ordinal) Then Return
                Me._Value = value
                Me.ApplyValue()
            End Set
        End Property

        ''' <summary>Legt die Hintergrundfarbe des Controls fest oder gibt diese zurück.</summary>
        ''' <remarks>Die Farbe wird auch an alle Einzelanzeigen übertragen.</remarks>
        <Category("Appearance")>
        <Description("Legt die Hintergrundfarbe des Controls fest oder gibt diese zurück.")>
        <DefaultValue(GetType(Color), "Black")>
        Public Overrides Property BackColor As Color
            Get
                Return Me._BackgroundColor
            End Get
            Set(value As Color)
                Me._BackgroundColor = value
                Me.UpdateSegments()
            End Set
        End Property

        ''' <summary>Legt die Vordergrundfarbe der Segmente des Controls fest oder gibt diese zurück.</summary>
        ''' <remarks>Die Farbe wird an alle Einzelanzeigen übertragen.</remarks>
        <Category("Appearance")>
        <Description("Legt die Vordergrundfarbe der Segmente des Controls fest oder gibt diese zurück.")>
        <DefaultValue(GetType(Color), "Lime")>
        Public Overrides Property ForeColor As Color
            Get
                Return Me._ForeColor
            End Get
            Set(value As Color)
                Me._ForeColor = value
                Me.UpdateSegments()
            End Set
        End Property

        ''' <summary>ausgeblendet da nicht relevant.</summary>
        ''' <remarks>Der Zugriff wird an die gleichnamige Eigenschaft der Basisklasse weitergeleitet.</remarks>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        Public Overrides Property BackgroundImage As Image
            Get
                Return MyBase.BackgroundImage
            End Get
            Set(value As Image)
                MyBase.BackgroundImage = value
            End Set
        End Property

        ''' <summary>ausgeblendet da nicht relevant.</summary>
        ''' <remarks>Der Zugriff wird an die gleichnamige Eigenschaft der Basisklasse weitergeleitet.</remarks>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        Public Overrides Property BackgroundImageLayout As ImageLayout
            Get
                Return MyBase.BackgroundImageLayout
            End Get
            Set(value As ImageLayout)
                MyBase.BackgroundImageLayout = value
            End Set
        End Property

        ''' <summary>ausgeblendet da nicht relevant.</summary>
        ''' <remarks>Der Zugriff wird an die gleichnamige Eigenschaft der Basisklasse weitergeleitet.</remarks>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        Public Overrides Property Font As Font
            Get
                Return MyBase.Font
            End Get
            Set(value As Font)
                MyBase.Font = value
            End Set
        End Property

        ''' <summary>ausgeblendet da nicht relevant.</summary>
        ''' <remarks>Der Zugriff wird an die gleichnamige Eigenschaft der Basisklasse weitergeleitet.</remarks>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        Public Overrides Property Text As String
            Get
                Return MyBase.Text
            End Get
            Set(value As String)
                MyBase.Text = value
            End Set
        End Property

        ''' <summary>ausgeblendet da nicht relevant.</summary>
        ''' <remarks>Der Zugriff wird an die gleichnamige Eigenschaft der Basisklasse weitergeleitet.</remarks>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        Public Overrides Property RightToLeft As RightToLeft
            Get
                Return MyBase.RightToLeft
            End Get
            Set(value As RightToLeft)
                MyBase.RightToLeft = value
            End Set
        End Property

#End Region

#Region "Definition der öffentlichen Methoden"

        ''' <summary>Initialisiert eine neue Instanz von <see cref="MultiDigit"/>.</summary>
        ''' <remarks>Initialisiert die Standardeinstellungen und erstellt vier Einzelanzeigen.</remarks>
        Public Sub New()
            Me.InitializeComponent()
            Me.InitializeDefaults()
            Me.SuspendLayout()
            Me.Name = "SevSegMultiDigit"
            Me.Size = New Size(100, 25)
            AddHandler Resize, New EventHandler(AddressOf Me.SevSegMultiDigit_Resize)
            Me.TabStop = False
            Me._DigitPadding = New Padding(10, 4, 10, 4)
            Me.CreateSegments(4)
            Me.ResumeLayout(False)
        End Sub

        ''' <summary>Initialisiert die Standardwerte für die Darstellung.</summary>
        ''' <remarks>Wird während der Konstruktion vor dem Erstellen der Einzelanzeigen aufgerufen.</remarks>
        Private Sub InitializeDefaults()
            Me._SegmentWidth = 10 ' Breite der LED-Segmente in Pixeln.
            Me._ItalicFactor = -0.1F ' Scherkoeffizient zur Simulation von Kursivschrift (negativ = nach links geneigt).
            Me._BackgroundColor = Color.Black ' Hintergrundfarbe des Controls.
            Me._InactiveColor = Color.DarkGreen ' Farbe, mit der inaktive Segmente gezeichnet werden.
            Me._ForeColor = Color.Lime ' Farbe, mit der aktive Segmente gezeichnet werden.
            Me._ShowDecimalPoint = True ' Gibt an, ob der Dezimalpunkt pro Digit sichtbar sein kann.
        End Sub

#End Region

#Region "Definition der internen Methoden"

        ''' <summary>Erstellt die angegebene Anzahl von <see cref="SingleDigit"/> -Instanzen und bindet sie als untergeordnete Steuerelemente an.</summary>
        ''' <remarks>Vorhandene Einzelanzeigen werden zuvor entfernt und freigegeben; bei nicht positiver Anzahl werden keine neuen erstellt.</remarks>
        ''' <param name="count">Anzahl der zu erzeugenden Digits.</param>
        Private Sub CreateSegments(count As Int32)
            If Me._Digits IsNot Nothing Then
                For i = 0 To Me._Digits.Length - 1
                    ' Bestehende Digits sauber aus dem visuellen Baum entfernen und freigeben.
                    Me._Digits(i).Parent = Nothing
                    Me._Digits(i).Dispose()
                Next
            End If
            If count <= 0 Then Return
            Me._Digits = New SingleDigit(count - 1) {}
            For i = 0 To count - 1
                Me._Digits(i) = New SingleDigit With {
                        .Parent = Me,
                        .Top = 0,
                        .Height = Me.Height,
                        .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom,
                        .Visible = True
                    }
            Next
            Me.ResizeSegments()
            Me.UpdateSegments()
            Me.ApplyValue()
        End Sub

        ''' <summary>Verteilt den aktuellen Wert von rechts nach links und aktualisiert nur abweichende Digits.</summary>
        ''' <remarks>Dezimalpunkte belegen keine eigene Anzeige; nicht verwendete Anzeigen werden geleert.</remarks>
        Private Sub ApplyValue()
            Dim characters(Me._Digits.Length - 1) As String
            Dim decimalPoints(Me._Digits.Length - 1) As Boolean
            If Me._Value IsNot Nothing Then
                Dim segmentIndex As Int32 = 0
                For i As Int32 = Me._Value.Length - 1 To 0 Step -1
                    If segmentIndex >= Me._Digits.Length Then Exit For
                    If Me._Value(i) = "."c Then
                        decimalPoints(segmentIndex) = True
                    Else
                        characters(segmentIndex) = Me._Value(i).ToString()
                        segmentIndex += 1
                    End If
                Next
            End If
            For i As Int32 = 0 To Me._Digits.Length - 1
                Dim digit As SingleDigit = Me._Digits(i)
                If characters(i) Is Nothing Then
                    If digit.CustomBitPattern <> 0 Then digit.CustomBitPattern = 0
                Else
                    digit.SetDigitValueIfChanged(characters(i))
                End If
                If digit.DecimalPointActive <> decimalPoints(i) Then digit.DecimalPointActive = decimalPoints(i)
            Next
        End Sub

        ''' <summary>Berechnet Breite und Position aller Digits neu, damit die Anzeige gleichmäßig über die verfügbare Breite verteilt ist.</summary>
        ''' <remarks>Die Einzelanzeige mit Index 0 wird rechts positioniert.</remarks>
        Private Sub ResizeSegments()
            Dim segWidth As Int32 = CInt(Me.Width / Me._Digits.Length)
            For i = 0 To Me._Digits.Length - 1
                ' Digits werden von rechts nach links positioniert,
                ' damit der niedrigstwertige Stellenwert rechts liegt.
                Me._Digits(i).Left = CInt(Me.Width * (Me._Digits.Length - 1 - i) / Me._Digits.Length)
                Me._Digits(i).Width = segWidth
            Next
        End Sub

        ''' <summary>Überträgt die aktuell gesetzten Anzeigeeigenschaften auf alle enthaltenen Digits.</summary>
        ''' <remarks>Auch Qualitätseinstellung und automatische Farbleitung werden übernommen.</remarks>
        Private Sub UpdateSegments()
            For i = 0 To Me._Digits.Length - 1
                Me._Digits(i).BackColor = Me._BackgroundColor
                Me._Digits(i).InactiveColor = Me._InactiveColor
                Me._Digits(i).ForeColor = Me._ForeColor
                Me._Digits(i).SegmentWidth = Me._SegmentWidth
                Me._Digits(i).ItalicFactor = Me._ItalicFactor
                Me._Digits(i).ShowDecimalPoint = Me._ShowDecimalPoint
                Me._Digits(i).QualityMode = Me._qualityMode
                Me._Digits(i).AutoInactiveColor = Me._autoInactiveColor
                Me._Digits(i).Padding = Me._DigitPadding
            Next
        End Sub

        ''' <summary>Reagiert auf Größenänderungen des Steuerelements und passt die Digit-Geometrie an.</summary>
        ''' <remarks>Delegiert die Neuberechnung an ResizeSegments.</remarks>
        ''' <param name="sender">Quelle des Ereignisses.</param>
        ''' <param name="e">Ereignisdaten der Größenänderung.</param>
        Private Sub SevSegMultiDigit_Resize(sender As Object, e As EventArgs)
            Me.ResizeSegments()
        End Sub

        ''' <summary>Zeichnet den Hintergrund des Steuerelements in der konfigurierten Hintergrundfarbe.</summary>
        ''' <remarks>Der gesamte Zeichenbereich wird mit der gespeicherten Hintergrundfarbe gefüllt.</remarks>
        ''' <param name="pevent">Zeichenkontext für den Hintergrund.</param>
        Protected Overrides Sub OnPaintBackground(pevent As PaintEventArgs)
            pevent.Graphics.Clear(Me._BackgroundColor)
        End Sub

#End Region

    End Class

End Namespace
