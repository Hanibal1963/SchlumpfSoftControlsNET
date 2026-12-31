' --------------------------------------------------------------------------------------------------------
' Datei: SingleDigit.vb
' Author: Andreas Sauer
' Datum: 06.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing

Namespace SevenSegmentControl

	''' <summary>Stellt ein einzelnes Siebensegment-LED-Display für eine Ziffer oder ein unterstütztes Zeichen dar.</summary>
    ''' <remarks>Zusätzlich können ein Dezimalpunkt und ein Doppelpunkt dargestellt werden.</remarks>
    <Description("Dieses Steuerelement stellt ein einzelnes Siebensegment-LED-Display dar, das eine Ziffer oder einen Buchstaben anzeigt.")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(SingleDigit), "SevenSegmentControl.SingleDigit.bmp")>
    Public Class SingleDigit

        Inherits Control

#Region "Variablen"

        ''' <summary>Enthält die Eckpunkte der sieben Segmentpolygone.</summary>
        ''' <remarks>Jedes Segment wird durch sechs Punkte beschrieben.</remarks>
        Private ReadOnly _SegmentPoints As Point()()

        ''' <summary>Definiert die virtuelle Höhe der Anzeige.</summary>
        ''' <remarks>Die Höhe dient zur Berechnung der Segmentkoordinaten.</remarks>
        Private ReadOnly _DigitHeight As Int32 = 80

        ''' <summary>Definiert die virtuelle Breite der Anzeige.</summary>
        ''' <remarks>Die Breite dient zur Berechnung der Segmentkoordinaten.</remarks>
        Private ReadOnly _DigitWidth As Int32 = 48

        ''' <summary>Wiederverwendete Schertransformation für das virtuelle Koordinatensystem.</summary>
        ''' <remarks>Bei einer Änderung des Scherfaktors wird sie ersetzt.</remarks>
        Private _italicTransform As Drawing2D.Matrix

        ''' <summary>Kennzeichnet eine Transformation, die nicht mehr zum aktuellen Scherfaktor gehört.</summary>
        ''' <remarks>Die Transformation wird beim nächsten Zeichnen neu erstellt.</remarks>
        Private _italicTransformDirty As Boolean = True

        ''' <summary>Speichert die Breite der Segmentbalken.</summary>
        ''' <remarks>Der Wert beeinflusst die berechneten Polygonpunkte.</remarks>
        Private _SegmentWidth As Int32

        ''' <summary>Speichert den Scherfaktor für die kursive Darstellung.</summary>
        ''' <remarks>Negative Werte neigen die Anzeige nach links.</remarks>
        Private _ItalicFactor As Single

        ''' <summary>Speichert die Hintergrundfarbe des Steuerelements.</summary>
        ''' <remarks>Sie wird auch zur automatischen Ableitung der inaktiven Farbe verwendet.</remarks>
        Private _BackgroundColor As Color

        ''' <summary>Speichert die manuelle Farbe inaktiver Segmente.</summary>
        ''' <remarks>Bei automatischer Farbleitung bleibt dieser Wert erhalten.</remarks>
        Private _InactiveColor As Color

        ''' <summary>Speichert die Vordergrundfarbe aktiver Segmente.</summary>
        ''' <remarks>Sie wird auch zur automatischen Ableitung der inaktiven Farbe verwendet.</remarks>
        Private _ForeColor As Color

        ''' <summary>Speichert den darzustellenden Zeichenwert.</summary>
        ''' <remarks>Das Segmentmuster wird aus der Eingabe abgeleitet.</remarks>
        Private _DigitValue As String

        ''' <summary>Steuert die Darstellung des Dezimalpunkts.</summary>
        ''' <remarks>Der Aktivitätszustand bestimmt dessen Farbe.</remarks>
        Private _ShowDecimalPoint As Boolean

        ''' <summary>Speichert den Aktivitätszustand des Dezimalpunkts.</summary>
        ''' <remarks>Der Zustand wirkt sich aus, wenn der Dezimalpunkt angezeigt wird.</remarks>
        Private _DecimalPointActive As Boolean

        ''' <summary>Steuert die Darstellung des Doppelpunkts.</summary>
        ''' <remarks>Der Doppelpunkt besteht aus zwei Punkten.</remarks>
        Private _ShowColon As Boolean

        ''' <summary>Speichert den Aktivitätszustand des Doppelpunkts.</summary>
        ''' <remarks>Beide Punkte verwenden denselben Zustand.</remarks>
        Private _ColonActive As Boolean

        ''' <summary>Speichert das Bitmuster für die sieben Segmente.</summary>
        ''' <remarks>Für die Darstellung werden nur die Bits 0 bis 6 berücksichtigt.</remarks>
        Private _CustomBitPattern As Int32

        ''' <summary>Zuletzt aus DigitValue erzeugtes Muster zum Erkennen externer Musteränderungen.</summary>
        ''' <remarks>Der Vergleich verhindert unnötige Wertzuweisungen, ohne externe Änderungen zu übersehen.</remarks>
        Private _digitValuePattern As Int32

        ''' <summary>Qualitätseinstellung für die Ausgabe der Segmente.</summary>
        ''' <remarks>Der Anfangswert ist Performance.</remarks>
        Private _qualityMode As SegmentQualityMode = SegmentQualityMode.Performance

        ''' <summary>Steuert die automatische Ableitung der inaktiven Segmentfarbe.</summary>
        ''' <remarks>Der Anfangswert ist False; die manuelle Farbe bleibt gespeichert.</remarks>
        Private _autoInactiveColor As Boolean

#End Region

#Region "Eigenschaften"

        ''' <summary>Aktiviert die Ableitung der inaktiven Farbe aus Vorder- und Hintergrundfarbe.</summary>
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
                Me.Invalidate()
            End Set
        End Property

        ''' <summary>Legt die Zeichenqualität der Segmentanzeige fest.</summary>
        ''' <remarks>Standard ist Performance; HighQuality verwendet die bisherige Kantenglättung.</remarks>
        ''' <exception cref="InvalidEnumArgumentException">Wenn ein nicht unterstützter Modus zugewiesen wird.</exception>
        <Category("Appearance")>
        <Description("Legt die Zeichenqualität der Segmentanzeige fest.")>
        <DefaultValue(SegmentQualityMode.Performance)>
        Public Property QualityMode As SegmentQualityMode
            Get
                Return Me._qualityMode
            End Get
            Set(value As SegmentQualityMode)
				ValidateQualityMode(value)
				If Me._qualityMode = value Then Return
				Me._qualityMode = value
				Me.Invalidate()
			End Set
		End Property

		''' <summary>Legt die Farbe inaktiver Segmente fest oder gibt diese zurück.</summary>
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
				Me.Invalidate()
			End Set
		End Property

		''' <summary>Legt die Breite der LED-Segmente fest oder gibt diese zurück.</summary>
		''' <remarks>Bei einer Änderung werden die Segmentpunkte neu berechnet.</remarks>
		<Category("Appearance")>
		<Description("Legt die Breite der LED-Segmente fest oder gibt diese zurück.")>
		<DefaultValue(10)>
		Public Property SegmentWidth As Int32
			Get
				Return Me._SegmentWidth
			End Get
			Set(value As Int32)
				If Me._SegmentWidth <> value Then
					Me._SegmentWidth = value
					CalculatePoints(Me._SegmentPoints, Me._DigitHeight, Me._DigitWidth, Me._SegmentWidth)
				End If
				Me.Invalidate()
			End Set
		End Property

		''' <summary>Scherkoeffizient für die Kursivschrift der Anzeige.</summary>
		''' <remarks>Standardwert ist -0,1.</remarks>
		<Category("Appearance")>
		<Description("Scherkoeffizient für die Kursivschrift der Anzeige.")>
		<DefaultValue(-0.1)>
		Public Property ItalicFactor As Single
			Get
				Return Me._ItalicFactor
			End Get
			Set(value As Single)
				If Not Me._ItalicFactor.Equals(value) Then Me._italicTransformDirty = True
				Me._ItalicFactor = value
				Me.Invalidate()
			End Set
		End Property

		''' <summary>Legt das anzuzeigende Zeichen fest oder gibt dieses zurück.</summary>
		''' <remarks>Als Int32 gemäß der aktuellen Kultur lesbare Werte werden auf 0 bis 9 begrenzt. Andernfalls wird das erste Zeichen als unterstützter Buchstabe oder Sonderzeichen ausgewertet; auch eine führende Ziffer ergibt dabei das inaktive Muster. Der ursprüngliche Wert bleibt abrufbar.</remarks>
		<Category("Appearance")>
		<Description("Legt das anzuzeigende Zeichen fest oder gibt dieses zurück.")>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
		Public Property DigitValue As String
			Get
				Return Me._DigitValue
			End Get
			Set(value As String)
				Me._CustomBitPattern = 0
				Me._DigitValue = value
				Me.Invalidate()
				Me._CustomBitPattern = GetDigitPattern(value)
				Me._digitValuePattern = Me._CustomBitPattern
			End Set
		End Property

		''' <summary>Legt ein benutzerdefiniertes Bitmuster für die sieben Segmente fest.</summary>
		''' <remarks>Alle Int32-Werte werden unverändert gespeichert; für die Anzeige werden nur die Bits 0 bis 6 berücksichtigt.</remarks>
		<Category("Appearance")>
		<Description("Legt ein benutzerdefiniertes Bitmuster fest, das in den sieben Segmenten angezeigt werden soll.")>
		<DefaultValue(0)>
		Public Property CustomBitPattern As Int32
			Get
				Return Me._CustomBitPattern
			End Get
			Set(value As Int32)
				Me._CustomBitPattern = value
				Me.Invalidate()
			End Set
		End Property

		''' <summary>Gibt an, ob die Dezimalpunkt-LED angezeigt wird.</summary>
		''' <remarks>DecimalPointActive bestimmt die Farbe des angezeigten Punkts.</remarks>
		<Category("Appearance")>
		<Description("Gibt an, ob die Dezimalpunkt-LED angezeigt wird.")>
		<DefaultValue(True)>
		Public Property ShowDecimalPoint As Boolean
			Get
				Return Me._ShowDecimalPoint
			End Get
			Set(value As Boolean)
				Me._ShowDecimalPoint = value
				Me.Invalidate()
			End Set
		End Property

		''' <summary>Gibt an, ob die Dezimalpunkt-LED aktiv ist.</summary>
		''' <remarks>Der Zustand wirkt sich aus, wenn ShowDecimalPoint aktiviert ist.</remarks>
		<Category("Appearance")>
		<Description("Gibt an, ob die Dezimalpunkt-LED aktiv ist.")>
		<DefaultValue(False)>
		Public Property DecimalPointActive As Boolean
			Get
				Return Me._DecimalPointActive
			End Get
			Set(value As Boolean)
				Me._DecimalPointActive = value
				Me.Invalidate()
			End Set
		End Property

		''' <summary>Gibt an, ob die Doppelpunkt-LEDs angezeigt werden.</summary>
		''' <remarks>ColonActive bestimmt die Farbe der angezeigten Punkte.</remarks>
		<Category("Appearance")>
		<Description("Gibt an, ob die Doppelpunkt-LEDs angezeigt werden.")>
		<DefaultValue(False)>
		Public Property ShowColon As Boolean
			Get
				Return Me._ShowColon
			End Get
			Set(value As Boolean)
				Me._ShowColon = value
				Me.Invalidate()
			End Set
		End Property

		''' <summary>Gibt an, ob die Doppelpunkt-LEDs aktiv sind.</summary>
		''' <remarks>Der Zustand wirkt sich aus, wenn ShowColon aktiviert ist.</remarks>
		<Category("Appearance")>
		<Description("Gibt an, ob die Doppelpunkt-LEDs aktiv sind.")>
		<DefaultValue(False)>
		Public Property ColonActive As Boolean
			Get
				Return Me._ColonActive
			End Get
			Set(value As Boolean)
				Me._ColonActive = value
				Me.Invalidate()
			End Set
		End Property

		''' <summary>Legt die Hintergrundfarbe des Controls fest oder gibt diese zurück.</summary>
		''' <remarks>Bei automatischer Farbleitung beeinflusst sie die Farbe inaktiver Segmente.</remarks>
		''' <returns>Aktuelle Hintergrundfarbe.</returns>
		<Category("Appearance")>
		<Description("Legt die Hintergrundfarbe des Controls fest oder gibt diese zurück.")>
		<DefaultValue(GetType(Color), "Black")>
		Public Overrides Property BackColor As Color
			Get
				Return Me._BackgroundColor
			End Get
			Set(value As Color)
				Me._BackgroundColor = value
				Me.Invalidate()
			End Set
		End Property

		''' <summary>Legt die Vordergrundfarbe der Segmente des Controls fest oder gibt diese zurück.</summary>
		''' <remarks>Bei automatischer Farbleitung beeinflusst sie auch die Farbe inaktiver Segmente.</remarks>
		''' <returns>Aktuelle Segment-Vordergrundfarbe.</returns>
		<Category("Appearance")>
		<Description("Legt die Vordergrundfarbe der Segmente des Controls fest oder gibt diese zurück.")>
		<DefaultValue(GetType(Color), "Lime")>
		Public Overrides Property ForeColor As Color
			Get
				Return Me._ForeColor
			End Get
			Set(value As Color)
				Me._ForeColor = value
				Me.Invalidate()
			End Set
		End Property

		''' <summary>Ausgeblendet da nicht relevant für die Funktion der Anzeige.</summary>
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

		''' <summary>Ausgeblendet da nicht relevant für die Funktion der Anzeige.</summary>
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

		''' <summary>Ausgeblendet da nicht relevant für die Funktion der Anzeige.</summary>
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

		''' <summary>Ausgeblendet da nicht relevant für die Funktion der Anzeige.</summary>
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

		''' <summary>Ausgeblendet da nicht relevant für die Funktion der Anzeige.</summary>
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

#Region "Öffentliche Methoden"

		''' <summary>Initialisiert eine neue Instanz der <see cref="SingleDigit"/> -Klasse.</summary>
		''' <remarks>Initialisiert die Standardeinstellungen und berechnet die Segmentpolygone.</remarks>
		Public Sub New()
			Me.InitializeComponent()
			Me.SuspendLayout()
			Me.InitializeDefaults()
			Me.Name = "SevSegSingleDigit"
			Me.Size = New Size(32, 64)
			Me.TabStop = False
			Me.Padding = New Padding(10, 4, 10, 4)
			MyBase.DoubleBuffered = True
			Me._SegmentPoints = New Point(6)() {}
			For i = 0 To 6
				Me._SegmentPoints(i) = New Point(5) {}
			Next
			CalculatePoints(Me._SegmentPoints, Me._DigitHeight, Me._DigitWidth, Me._SegmentWidth)
			Me.ResumeLayout(False)
		End Sub

#End Region

#Region "Interne Methoden"

		''' <summary>Lehnt nicht unterstützte Qualitätswerte ab.</summary>
		''' <remarks>Akzeptiert ausschließlich Performance und HighQuality.</remarks>
		''' <param name="value">Der zu prüfende Qualitätswert.</param>
		''' <exception cref="InvalidEnumArgumentException">Wenn der Wert kein unterstützter Qualitätsmodus ist.</exception>
		Private Shared Sub ValidateQualityMode(value As SegmentQualityMode)
			If value <> SegmentQualityMode.Performance AndAlso value <> SegmentQualityMode.HighQuality Then
				Throw New InvalidEnumArgumentException(NameOf(value), CInt(value), GetType(SegmentQualityMode))
			End If
		End Sub

		''' <summary>Ermittelt das Segmentmuster einer Eingabe mit dem bisherigen leeren Fallback.</summary>
		''' <remarks>Als Int32 lesbare Zahlen werden auf 0 bis 9 begrenzt; andernfalls wird das erste Zeichen als Buchstabe oder Sonderzeichen ausgewertet.</remarks>
		''' <param name="value">Die vollständige Eingabe für die Einzelanzeige.</param>
		''' <returns>Das zugehörige Sieben-Bit-Muster oder 0 bei nicht unterstützter, leerer oder fehlender Eingabe.</returns>
		Private Shared Function GetDigitPattern(value As String) As Int32
            If String.IsNullOrEmpty(value) Then Return 0
            Dim number As Int32
            If Int32.TryParse(value, number) Then
                number = Math.Max(0, Math.Min(9, number))
                Select Case number
                    Case 0 : Return CharacterPattern.Zero
                    Case 1 : Return CharacterPattern.One
                    Case 2 : Return CharacterPattern.Two
                    Case 3 : Return CharacterPattern.Three
                    Case 4 : Return CharacterPattern.Four
                    Case 5 : Return CharacterPattern.Five
                    Case 6 : Return CharacterPattern.Six
                    Case 7 : Return CharacterPattern.Seven
                    Case 8 : Return CharacterPattern.Eight
                    Case 9 : Return CharacterPattern.Nine
                End Select
            Else
                Select Case value(0)
                    Case "A"c, "a"c : Return CharacterPattern.A
                    Case "B"c, "b"c : Return CharacterPattern.B
                    Case "C"c : Return CharacterPattern.C
                    Case "c"c : Return CharacterPattern.cField
                    Case "D"c, "d"c : Return CharacterPattern.D
                    Case "E"c, "e"c : Return CharacterPattern.E
                    Case "F"c, "f"c : Return CharacterPattern.F
                    Case "G"c, "g"c : Return CharacterPattern.G
                    Case "H"c : Return CharacterPattern.H
                    Case "h"c : Return CharacterPattern.hField
                    Case "I"c : Return CharacterPattern.One
                    Case "i"c : Return CharacterPattern.i
                    Case "J"c, "j"c : Return CharacterPattern.J
                    Case "L"c, "l"c : Return CharacterPattern.L
                    Case "N"c, "n"c : Return CharacterPattern.N
                    Case "O"c : Return CharacterPattern.Zero
                    Case "o"c : Return CharacterPattern.o
                    Case "P"c, "p"c : Return CharacterPattern.P
                    Case "Q"c, "q"c : Return CharacterPattern.Q
                    Case "R"c, "r"c : Return CharacterPattern.R
                    Case "S"c, "s"c : Return CharacterPattern.Five
                    Case "T"c, "t"c : Return CharacterPattern.T
                    Case "U"c : Return CharacterPattern.U
                    Case "u"c, "µ"c, "μ"c : Return CharacterPattern.uField
                    Case "Y"c, "y"c : Return CharacterPattern.Y
                    Case "-"c : Return CharacterPattern.Dash
                    Case "="c : Return CharacterPattern.Equals
                    Case "°"c : Return CharacterPattern.Degrees
                    Case "'"c : Return CharacterPattern.Apostrophe
                    Case """"c : Return CharacterPattern.Quote
                    Case "["c, "{"c : Return CharacterPattern.C
                    Case "]"c, "}"c : Return CharacterPattern.RBracket
                    Case "_"c : Return CharacterPattern.Underscore
                    Case "≡"c : Return CharacterPattern.Identical
                    Case "¬"c : Return CharacterPattern.Not
                End Select
            End If
            Return 0
        End Function

        ''' <summary>Begrenzt ein gespeichertes Muster auf die sieben tatsächlich darstellbaren Bits.</summary>
        ''' <remarks>Alle höherwertigen Bits werden für die Darstellung ausgeblendet.</remarks>
        ''' <param name="value">Das unverändert gespeicherte benutzerdefinierte Muster.</param>
        ''' <returns>Die für die Segmentanzeige relevanten Bits.</returns>
        Private Shared Function GetVisiblePattern(value As Int32) As Int32
            Return value And &H7F
        End Function

        ''' <summary>Übernimmt ein Zeichen nur bei geändertem Zeichen oder abweichendem Segmentmuster.</summary>
        ''' <remarks>Ein extern geändertes Bitmuster wird auch bei gleichem Zeichen wiederhergestellt.</remarks>
        ''' <param name="value">Das auf dieser Einzelanzeige darzustellende Zeichen.</param>
        Friend Sub SetDigitValueIfChanged(value As String)
            If Not String.Equals(Me._DigitValue, value, StringComparison.Ordinal) OrElse Me._CustomBitPattern <> Me._digitValuePattern Then
                Me.DigitValue = value
            End If
        End Sub

        ''' <summary>Initialisiert die Standardwerte für die Darstellung.</summary>
        ''' <remarks>Wird während der Konstruktion vor der Berechnung der Segmentpunkte aufgerufen.</remarks>
        Private Sub InitializeDefaults()
            Me._SegmentWidth = 10 ' Aktuelle Segmentbreite (Dicke der LED-Balken) in Pixeln.
            Me._ItalicFactor = -0.1F ' Scherfaktor zur Erzeugung einer kursiven Darstellung (negativ neigt nach links).
            Me._BackgroundColor = Color.Black ' Zwischengespeicherte Hintergrundfarbe des Steuerelements.
            Me._InactiveColor = Color.DarkGreen ' Farbe für inaktive (nicht leuchtende) Segmente.
            Me._ForeColor = Color.Lime  ' Vordergrundfarbe für aktive (leuchtende) Segmente.
            Me._DigitValue = Nothing ' Zu darstellender Zeichenwert (Ziffer/Buchstabe/Sonderzeichen) als String.
            Me._ShowDecimalPoint = True ' Steuert, ob der Dezimalpunkt gezeichnet wird.
            Me._DecimalPointActive = False ' Status des Dezimalpunktes (aktiv = leuchtend).
            Me._ShowColon = False ' Steuert, ob der Doppelpunkt (zwei Punkte) gezeichnet wird.
            Me._ColonActive = False  ' Status des Doppelpunkts (aktiv = beide Punkte leuchten).
            Me._CustomBitPattern = 0 ' Bitmaske für die 7 Segmente (Bit0..Bit6); ermöglicht benutzerdefinierte Muster.
        End Sub

        ''' <summary>Rendert das gesamte Siebensegment-Digit inklusive Segmenten, optionalem Dezimalpunkt und optionalem Doppelpunkt.</summary>
        ''' <remarks>Zeichenqualität, Scherung und Farben werden beim Zeichnen berücksichtigt.</remarks>
        ''' <param name="sender">Quelle des Paint-Ereignisses.</param>
        ''' <param name="e">Paint-Ereignisdaten mit Grafikobjekt.</param>
        Private Sub SevSegsingleDigit_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint
            Dim useValue = GetVisiblePattern(Me._CustomBitPattern)
            Dim inactiveColor As Color = If(Me._autoInactiveColor, Me.GetAutomaticInactiveColor(), Me._InactiveColor)
            Using brushLight As Brush = New SolidBrush(Me._ForeColor), brushDark As Brush = New SolidBrush(inactiveColor)
				' Der Grafikcontainer bildet das virtuelle Koordinatensystem auf den verfügbaren Bereich ab.
                Dim colonWidth As Int32 = CInt(Me._DigitWidth / 4)
                Dim srcRect As RectangleF = If(Me._ShowColon,
                        New RectangleF(0.0F, 0.0F, Me._DigitWidth + colonWidth, Me._DigitHeight),
                        New RectangleF(0.0F, 0.0F, Me._DigitWidth, Me._DigitHeight))
                Dim destRect As New RectangleF(Me.Padding.Left, Me.Padding.Top, Me.Width - Me.Padding.Left - Me.Padding.Right, Me.Height - Me.Padding.Top - Me.Padding.Bottom)
                Dim containerState = e.Graphics.BeginContainer(destRect, srcRect, GraphicsUnit.Pixel)
                Try
                    e.Graphics.Transform = Me.GetItalicTransform()
                    e.Graphics.SmoothingMode = If(Me._qualityMode = SegmentQualityMode.HighQuality, Drawing2D.SmoothingMode.AntiAlias, Drawing2D.SmoothingMode.HighSpeed)
                    e.Graphics.PixelOffsetMode = If(Me._qualityMode = SegmentQualityMode.HighQuality, Drawing2D.PixelOffsetMode.Default, Drawing2D.PixelOffsetMode.HighSpeed)
                    PaintSegments(e, useValue, brushLight, brushDark, Me._SegmentPoints)
                    If Me._ShowDecimalPoint Then
                        e.Graphics.FillEllipse(If(Me._DecimalPointActive, brushLight, brushDark), Me._DigitWidth - 1, Me._DigitHeight - Me._SegmentWidth + 1, Me._SegmentWidth, Me._SegmentWidth)
                    End If
                    If Me._ShowColon Then
                        e.Graphics.FillEllipse(If(Me._ColonActive, brushLight, brushDark), Me._DigitWidth + colonWidth - 4, CInt((Me._DigitHeight / 4) - Me._SegmentWidth + 8), Me._SegmentWidth, Me._SegmentWidth)
                        e.Graphics.FillEllipse(If(Me._ColonActive, brushLight, brushDark), Me._DigitWidth + colonWidth - 4, CInt((Me._DigitHeight * 3 / 4) - Me._SegmentWidth + 4), Me._SegmentWidth, Me._SegmentWidth)
                    End If
                Finally
                    e.Graphics.EndContainer(containerState)
                End Try
            End Using
        End Sub

        ''' <summary>Mengt ein Viertel der Vordergrundfarbe in die Hintergrundfarbe ein.</summary>
        ''' <remarks>Die ARGB-Komponenten werden einzeln gewichtet und gerundet.</remarks>
        ''' <returns>Die aus den ARGB-Komponenten abgeleitete inaktive Farbe.</returns>
        Private Function GetAutomaticInactiveColor() As Color
            Return Color.FromArgb(((3 * CInt(Me._BackgroundColor.A)) + Me._ForeColor.A + 2) \ 4,
                                  ((3 * CInt(Me._BackgroundColor.R)) + Me._ForeColor.R + 2) \ 4,
                                  ((3 * CInt(Me._BackgroundColor.G)) + Me._ForeColor.G + 2) \ 4,
                                  ((3 * CInt(Me._BackgroundColor.B)) + Me._ForeColor.B + 2) \ 4)
        End Function

        ''' <summary>Liefert die Scherung und erstellt sie nur bei geändertem Faktor neu.</summary>
        ''' <remarks>Die zuvor gespeicherte Transformation wird beim Ersetzen freigegeben.</remarks>
        ''' <returns>Die vom Control verwaltete Transformation.</returns>
        Private Function GetItalicTransform() As Drawing2D.Matrix
            If Me._italicTransformDirty OrElse Me._italicTransform Is Nothing Then
                Dim transform As New Drawing2D.Matrix()
                Dim initialized As Boolean = False
                Try
                    transform.Shear(Me._ItalicFactor, 0.0F)
                    initialized = True
                Finally
                    If Not initialized Then transform.Dispose()
                End Try
                If Me._italicTransform IsNot Nothing Then Me._italicTransform.Dispose()
                Me._italicTransform = transform
                Me._italicTransformDirty = False
            End If
            Return Me._italicTransform
        End Function

        ''' <summary>Zeichnet alle sieben Segmente auf Basis des übergebenen Bitmusters.</summary>
        ''' <remarks>Für jedes Segment wird abhängig vom entsprechenden Bit der aktive oder inaktive Pinsel verwendet.</remarks>
        ''' <param name="e">Paint-Ereignisdaten mit Grafikobjekt.</param>
        ''' <param name="BitPattern">Bitmaske für Segmentzustände (Bit 0 bis Bit 6).</param>
        ''' <param name="BrushLight">Pinsel für aktive Segmente.</param>
        ''' <param name="BrushDark">Pinsel für inaktive Segmente.</param>
        ''' <param name="SegmentPoints">Polygonpunkte für alle Segmente.</param>
        Private Shared Sub PaintSegments(e As PaintEventArgs, BitPattern As Int32, BrushLight As Brush, BrushDark As Brush, ByRef SegmentPoints As Point()())
            e.Graphics.FillPolygon(If((BitPattern And &H1) = &H1, BrushLight, BrushDark), SegmentPoints(0))
            e.Graphics.FillPolygon(If((BitPattern And &H2) = &H2, BrushLight, BrushDark), SegmentPoints(1))
            e.Graphics.FillPolygon(If((BitPattern And &H4) = &H4, BrushLight, BrushDark), SegmentPoints(2))
            e.Graphics.FillPolygon(If((BitPattern And &H8) = &H8, BrushLight, BrushDark), SegmentPoints(3))
            e.Graphics.FillPolygon(If((BitPattern And &H10) = &H10, BrushLight, BrushDark), SegmentPoints(4))
            e.Graphics.FillPolygon(If((BitPattern And &H20) = &H20, BrushLight, BrushDark), SegmentPoints(5))
            e.Graphics.FillPolygon(If((BitPattern And &H40) = &H40, BrushLight, BrushDark), SegmentPoints(6))
        End Sub

        ''' <summary>Berechnet die Polygonpunkte für alle Segmente im virtuellen Koordinatensystem der Anzeige.</summary>
        ''' <remarks>Die berechneten Punkte werden im übergebenen Zielarray gespeichert.</remarks>
        ''' <param name="SegmentCornerPoints">Zielarray mit den Segment-Polygonen.</param>
        ''' <param name="DigitHeight">Virtuelle Höhe der Anzeige.</param>
        ''' <param name="DigitWidth">Virtuelle Breite der Anzeige.</param>
        ''' <param name="SegmentWidth">Dicke der einzelnen Segmente.</param>
        Private Shared Sub CalculatePoints(ByRef SegmentCornerPoints As Point()(), DigitHeight As Int32, DigitWidth As Int32, SegmentWidth As Int32)
            Dim halfHeight As Int32 = CInt(DigitHeight / 2)
            Dim halfWidth As Int32 = CInt(SegmentWidth / 2)
            Dim p = 0
            ' Segment 0 (oben)
            SegmentCornerPoints(p)(0).X = SegmentWidth + 1
            SegmentCornerPoints(p)(0).Y = 0
            SegmentCornerPoints(p)(1).X = DigitWidth - SegmentWidth - 1
            SegmentCornerPoints(p)(1).Y = 0
            SegmentCornerPoints(p)(2).X = DigitWidth - halfWidth - 1
            SegmentCornerPoints(p)(2).Y = halfWidth
            SegmentCornerPoints(p)(3).X = DigitWidth - SegmentWidth - 1
            SegmentCornerPoints(p)(3).Y = SegmentWidth
            SegmentCornerPoints(p)(4).X = SegmentWidth + 1
            SegmentCornerPoints(p)(4).Y = SegmentWidth
            SegmentCornerPoints(p)(5).X = halfWidth + 1
            SegmentCornerPoints(p)(5).Y = halfWidth
            p += 1
            ' Segment 1 (oben links)
            SegmentCornerPoints(p)(0).X = 0
            SegmentCornerPoints(p)(0).Y = SegmentWidth + 1
            SegmentCornerPoints(p)(1).X = halfWidth
            SegmentCornerPoints(p)(1).Y = halfWidth + 1
            SegmentCornerPoints(p)(2).X = SegmentWidth
            SegmentCornerPoints(p)(2).Y = SegmentWidth + 1
            SegmentCornerPoints(p)(3).X = SegmentWidth
            SegmentCornerPoints(p)(3).Y = halfHeight - halfWidth - 1
            SegmentCornerPoints(p)(4).X = 4
            SegmentCornerPoints(p)(4).Y = halfHeight - 1
            SegmentCornerPoints(p)(5).X = 0
            SegmentCornerPoints(p)(5).Y = halfHeight - 1
            p += 1
            ' Segment 2 (oben rechts)
            SegmentCornerPoints(p)(0).X = DigitWidth - SegmentWidth
            SegmentCornerPoints(p)(0).Y = SegmentWidth + 1
            SegmentCornerPoints(p)(1).X = DigitWidth - halfWidth
            SegmentCornerPoints(p)(1).Y = halfWidth + 1
            SegmentCornerPoints(p)(2).X = DigitWidth
            SegmentCornerPoints(p)(2).Y = SegmentWidth + 1
            SegmentCornerPoints(p)(3).X = DigitWidth
            SegmentCornerPoints(p)(3).Y = halfHeight - 1
            SegmentCornerPoints(p)(4).X = DigitWidth - 4
            SegmentCornerPoints(p)(4).Y = halfHeight - 1
            SegmentCornerPoints(p)(5).X = DigitWidth - SegmentWidth
            SegmentCornerPoints(p)(5).Y = halfHeight - halfWidth - 1
            p += 1
            ' Segment 3 (Mitte)
            SegmentCornerPoints(p)(0).X = SegmentWidth + 1
            SegmentCornerPoints(p)(0).Y = halfHeight - halfWidth
            SegmentCornerPoints(p)(1).X = DigitWidth - SegmentWidth - 1
            SegmentCornerPoints(p)(1).Y = halfHeight - halfWidth
            SegmentCornerPoints(p)(2).X = DigitWidth - 5
            SegmentCornerPoints(p)(2).Y = halfHeight
            SegmentCornerPoints(p)(3).X = DigitWidth - SegmentWidth - 1
            SegmentCornerPoints(p)(3).Y = halfHeight + halfWidth
            SegmentCornerPoints(p)(4).X = SegmentWidth + 1
            SegmentCornerPoints(p)(4).Y = halfHeight + halfWidth
            SegmentCornerPoints(p)(5).X = 5
            SegmentCornerPoints(p)(5).Y = halfHeight
            p += 1
            ' Segment 4 (unten links)
            SegmentCornerPoints(p)(0).X = 0
            SegmentCornerPoints(p)(0).Y = halfHeight + 1
            SegmentCornerPoints(p)(1).X = 4
            SegmentCornerPoints(p)(1).Y = halfHeight + 1
            SegmentCornerPoints(p)(2).X = SegmentWidth
            SegmentCornerPoints(p)(2).Y = halfHeight + halfWidth + 1
            SegmentCornerPoints(p)(3).X = SegmentWidth
            SegmentCornerPoints(p)(3).Y = DigitHeight - SegmentWidth - 1
            SegmentCornerPoints(p)(4).X = halfWidth
            SegmentCornerPoints(p)(4).Y = DigitHeight - halfWidth - 1
            SegmentCornerPoints(p)(5).X = 0
            SegmentCornerPoints(p)(5).Y = DigitHeight - SegmentWidth - 1
            p += 1
            ' Segment 5 (unten rechts)
            SegmentCornerPoints(p)(0).X = DigitWidth - SegmentWidth
            SegmentCornerPoints(p)(0).Y = halfHeight + halfWidth + 1
            SegmentCornerPoints(p)(1).X = DigitWidth - 4
            SegmentCornerPoints(p)(1).Y = halfHeight + 1
            SegmentCornerPoints(p)(2).X = DigitWidth
            SegmentCornerPoints(p)(2).Y = halfHeight + 1
            SegmentCornerPoints(p)(3).X = DigitWidth
            SegmentCornerPoints(p)(3).Y = DigitHeight - SegmentWidth - 1
            SegmentCornerPoints(p)(4).X = DigitWidth - halfWidth
            SegmentCornerPoints(p)(4).Y = DigitHeight - halfWidth - 1
            SegmentCornerPoints(p)(5).X = DigitWidth - SegmentWidth
            SegmentCornerPoints(p)(5).Y = DigitHeight - SegmentWidth - 1
            p += 1
            ' Segment 6 (unten)
            SegmentCornerPoints(p)(0).X = SegmentWidth + 1
            SegmentCornerPoints(p)(0).Y = DigitHeight - SegmentWidth
            SegmentCornerPoints(p)(1).X = DigitWidth - SegmentWidth - 1
            SegmentCornerPoints(p)(1).Y = DigitHeight - SegmentWidth
            SegmentCornerPoints(p)(2).X = DigitWidth - halfWidth - 1
            SegmentCornerPoints(p)(2).Y = DigitHeight - halfWidth
            SegmentCornerPoints(p)(3).X = DigitWidth - SegmentWidth - 1
            SegmentCornerPoints(p)(3).Y = DigitHeight
            SegmentCornerPoints(p)(4).X = SegmentWidth + 1
            SegmentCornerPoints(p)(4).Y = DigitHeight
            SegmentCornerPoints(p)(5).X = halfWidth + 1
            SegmentCornerPoints(p)(5).Y = DigitHeight - halfWidth
        End Sub

        ''' <summary>Reagiert auf Größenänderungen und fordert ein Neuzeichnen an.</summary>
        ''' <remarks>Die Darstellung wird bei der nächsten Paint-Verarbeitung aktualisiert.</remarks>
        ''' <param name="sender">Quelle des Ereignisses.</param>
        ''' <param name="e">Ereignisdaten der Größenänderung.</param>
        Private Sub SevSegSingleDigit_Resize(sender As Object, e As EventArgs) Handles Me.Resize
            Me.Invalidate()
        End Sub

        ''' <summary>Reagiert auf Änderungen des Innenabstands und fordert ein Neuzeichnen an.</summary>
        ''' <remarks>Die Implementierung der Basisklasse wird vor der Invalidierung aufgerufen.</remarks>
        ''' <param name="e">Ereignisdaten der Padding-Änderung.</param>
        Protected Overrides Sub OnPaddingChanged(e As EventArgs)
            MyBase.OnPaddingChanged(e)
            Me.Invalidate()
        End Sub

        ''' <summary>Zeichnet den Hintergrund in der konfigurierten Hintergrundfarbe.</summary>
        ''' <remarks>Der gesamte Zeichenbereich wird mit der gespeicherten Hintergrundfarbe gefüllt.</remarks>
        ''' <param name="pevent">Paint-Ereignisdaten für das Hintergrundzeichnen.</param>
        Protected Overrides Sub OnPaintBackground(pevent As PaintEventArgs)
            pevent.Graphics.Clear(Me._BackgroundColor)
        End Sub

		''' <summary>Delegiert die Finalisierung an die Basisklasse.</summary>
        ''' <remarks>Die Implementierung delegiert die Finalisierung an die Basisklasse.</remarks>
        Protected Overrides Sub Finalize()
            MyBase.Finalize()
        End Sub

#End Region

#Region "Enumerationen"

		''' <summary>Dies sind die verschiedenen Bitmuster, die Zeichen auf dem Siebensegment-Display abbilden.</summary>
		''' <remarks>Die Bits 0 bis 6 entsprechen den einzelnen Segmenten; ein gesetztes Bit aktiviert das jeweilige Segment.</remarks>
		Friend Enum CharacterPattern

			''' <summary>Leeres Zeichenmuster.</summary>
			''' <remarks>Kein Segment ist aktiv.</remarks>
			None = &H0

			''' <summary>Zeichenmuster für 0.</summary>
			''' <remarks>Aktiviert alle Segmente außer dem mittleren.</remarks>
			Zero = &H77

			''' <summary>Zeichenmuster für 1.</summary>
			''' <remarks>Aktiviert die beiden rechten Segmente.</remarks>
			One = &H24

			''' <summary>Zeichenmuster für 2.</summary>
			''' <remarks>Die Bitmaske legt die leuchtenden Segmente fest.</remarks>
			Two = &H5D

			''' <summary>Zeichenmuster für 3.</summary>
			''' <remarks>Die Bitmaske legt die leuchtenden Segmente fest.</remarks>
			Three = &H6D

			''' <summary>Zeichenmuster für 4.</summary>
			''' <remarks>Die Bitmaske legt die leuchtenden Segmente fest.</remarks>
			Four = &H2E

			''' <summary>Zeichenmuster für 5.</summary>
			''' <remarks>Wird auch für S und s verwendet.</remarks>
			Five = &H6B

			''' <summary>Zeichenmuster für 6.</summary>
			''' <remarks>Die Bitmaske legt die leuchtenden Segmente fest.</remarks>
			Six = &H7B

			''' <summary>Zeichenmuster für 7.</summary>
			''' <remarks>Die Bitmaske legt die leuchtenden Segmente fest.</remarks>
			Seven = &H25

			''' <summary>Zeichenmuster für 8.</summary>
			''' <remarks>Alle sieben Segmente sind aktiv.</remarks>
			Eight = &H7F

			''' <summary>Zeichenmuster für 9.</summary>
			''' <remarks>Die Bitmaske legt die leuchtenden Segmente fest.</remarks>
			Nine = &H6F

			''' <summary>Zeichenmuster für A.</summary>
			''' <remarks>Wird auch für a verwendet.</remarks>
			A = &H3F

			''' <summary>Zeichenmuster für B.</summary>
			''' <remarks>Wird auch für b verwendet.</remarks>
			B = &H7A

			''' <summary>Zeichenmuster für C.</summary>
			''' <remarks>Wird auch für öffnende eckige und geschweifte Klammern verwendet.</remarks>
			C = &H53

			''' <summary>Zeichenmuster für das kleine c.</summary>
			''' <remarks>Unterscheidet sich vom Muster des großen C.</remarks>
			cField = &H58

			''' <summary>Zeichenmuster für D.</summary>
			''' <remarks>Wird auch für d verwendet.</remarks>
			D = &H7C

			''' <summary>Zeichenmuster für E.</summary>
			''' <remarks>Wird auch für e verwendet.</remarks>
			E = &H5B

			''' <summary>Zeichenmuster für F.</summary>
			''' <remarks>Wird auch für f verwendet.</remarks>
			F = &H1B

			''' <summary>Zeichenmuster für G.</summary>
			''' <remarks>Wird auch für g verwendet.</remarks>
			G = &H73

			''' <summary>Zeichenmuster für H.</summary>
			''' <remarks>Unterscheidet sich vom Muster des kleinen h.</remarks>
			H = &H3E

			''' <summary>Zeichenmuster für das kleine h.</summary>
			''' <remarks>Unterscheidet sich vom Muster des großen H.</remarks>
			hField = &H3A

			''' <summary>Zeichenmuster für das kleine i.</summary>
			''' <remarks>Für das große I wird das Muster der Ziffer 1 verwendet.</remarks>
			i = &H20

			''' <summary>Zeichenmuster für J.</summary>
			''' <remarks>Wird auch für j verwendet.</remarks>
			J = &H74

			''' <summary>Zeichenmuster für L.</summary>
			''' <remarks>Wird auch für l verwendet.</remarks>
			L = &H52

			''' <summary>Zeichenmuster für N.</summary>
			''' <remarks>Wird auch für n verwendet.</remarks>
			N = &H38

			''' <summary>Zeichenmuster für das kleine o.</summary>
			''' <remarks>Für das große O wird das Muster der Ziffer 0 verwendet.</remarks>
			o = &H78

			''' <summary>Zeichenmuster für P.</summary>
			''' <remarks>Wird auch für p verwendet.</remarks>
			P = &H1F

			''' <summary>Zeichenmuster für Q.</summary>
			''' <remarks>Wird auch für q verwendet.</remarks>
			Q = &H2F

			''' <summary>Zeichenmuster für R.</summary>
			''' <remarks>Wird auch für r verwendet.</remarks>
			R = &H18

			''' <summary>Zeichenmuster für T.</summary>
			''' <remarks>Wird auch für t verwendet.</remarks>
			T = &H5A

			''' <summary>Zeichenmuster für U.</summary>
			''' <remarks>Unterscheidet sich vom Muster des kleinen u.</remarks>
			U = &H76

			''' <summary>Zeichenmuster für das kleine u.</summary>
			''' <remarks>Wird auch für das Mikrozeichen und den griechischen Buchstaben μ verwendet.</remarks>
			uField = &H70

			''' <summary>Zeichenmuster für Y.</summary>
			''' <remarks>Wird auch für y verwendet.</remarks>
			Y = &H6E

			''' <summary>Zeichenmuster für einen Bindestrich.</summary>
			''' <remarks>Es leuchtet nur das mittlere Segment.</remarks>
			Dash = &H8

			''' <summary>Zeichenmuster für das Gleichheitszeichen.</summary>
			''' <remarks>Das mittlere und das untere Segment sind aktiv.</remarks>
			Equals = &H48

			''' <summary>Zeichenmuster für das Gradzeichen.</summary>
			''' <remarks>Die Bitmaske bildet das Zeichen im oberen Anzeigebereich ab.</remarks>
			Degrees = &HF

			''' <summary>Zeichenmuster für den Apostroph.</summary>
			''' <remarks>Es leuchtet ein oberes Segment.</remarks>
			Apostrophe = &H2

			''' <summary>Zeichenmuster für das Anführungszeichen.</summary>
			''' <remarks>Es leuchten die beiden oberen seitlichen Segmente.</remarks>
			Quote = &H6

			''' <summary>Zeichenmuster für eine rechte Klammer.</summary>
			''' <remarks>Wird für schließende eckige und geschweifte Klammern verwendet.</remarks>
			RBracket = &H65

			''' <summary>Zeichenmuster für den Unterstrich.</summary>
			''' <remarks>Es leuchtet nur das untere Segment.</remarks>
			Underscore = &H40

			''' <summary>Zeichenmuster für das Identisch-Zeichen.</summary>
			''' <remarks>Die drei waagerechten Segmente sind aktiv.</remarks>
			Identical = &H49

			''' <summary>Zeichenmuster für das logische NOT-Zeichen.</summary>
			''' <remarks>Die Bitmaske bildet das Zeichen mit zwei Segmenten ab.</remarks>
			[Not] = &H28

		End Enum


#End Region

	End Class

End Namespace
