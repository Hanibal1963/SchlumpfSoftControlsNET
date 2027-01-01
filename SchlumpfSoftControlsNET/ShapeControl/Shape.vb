' --------------------------------------------------------------------------------------------------------
' Datei: Shape.vb
' Author: Andreas Sauer
' Datum: 05.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Namespace ShapeControl

    ''' <summary>Steuerelement zum Darstellen von Linien und geometrischen Formen mit optionaler Vollton- oder Verlaufsfüllung.</summary>
    <Description("Steuerelement zum Darstellen von Linien und geometrischen Formen mit optionaler Vollton- oder Verlaufsfüllung.")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(Shape), "ShapeControl.Shape.bmp")>
    Public Class Shape

        Inherits Control

#Region "Variablen"

        ''' <summary>Speichert den über <see cref="ShapeModus"/> festgelegten Formtyp; standardmäßig wird eine horizontale Linie gezeichnet.</summary>
        Private _ShapeModus As ShapeModes

        ''' <summary>Speichert die über <see cref="LineWidth"/> festgelegte Linien- und Rahmenbreite in Pixeln; der Standardwert beträgt 2.</summary>
        Private _LineWidth As Single

        ''' <summary>Speichert die über <see cref="LineColor"/> festgelegte Farbe für Linien und Rahmen; standardmäßig wird Schwarz verwendet.</summary>
        Private _LineColor As Color

        ''' <summary>Speichert die über <see cref="FillColor"/> festgelegte Füllfarbe für gefüllte Rechtecke und Ellipsen; standardmäßig ist sie transparent.</summary>
        Private _FillColor As Color

        ''' <summary>Speichert die Darstellungsart für den Innenbereich gefüllter Formen; standardmäßig wird eine Volltonfüllung verwendet.</summary>
        Private _FillMode As FillModes

        ''' <summary>Speichert die zweite Farbe für lineare und radiale Verläufe; standardmäßig ist sie transparent.</summary>
        Private _GradientColor As Color

        ''' <summary>Speichert den Winkel eines linearen Verlaufs in Grad; standardmäßig verläuft der Verlauf horizontal.</summary>
        Private _GradientAngle As Single

        ''' <summary>Speichert den normalisierten Mittelpunkt eines radialen Verlaufs.</summary>
        Private _GradientCenter As PointF

        ''' <summary>Speichert den normalisierten Radius eines radialen Verlaufs.</summary>
        Private _GradientRadius As Single

        ''' <summary>Speichert die vordefinierte Linienart für Konturen, sofern kein benutzerdefiniertes Muster gesetzt ist.</summary>
        Private _DashStyle As DashStyle

        ''' <summary>Speichert eine defensive Kopie des benutzerdefinierten Strichmusters oder Nothing für die Verwendung von <see cref="DashStyle"/>.</summary>
        Private _DashPattern As Single()

        ''' <summary>Speichert die Verschiebung des Strichmusters entlang der Kontur.</summary>
        Private _DashOffset As Single

        ''' <summary>Speichert die über <see cref="DiagonalLineModus"/> festgelegte Richtung diagonaler Linien; standardmäßig verläuft sie von links oben nach rechts unten.</summary>
        Private _DiagonalLineModus As DiagonalLineModes

        ''' <summary>Speichert die Anzahl der Ecken für Polygone; standardmäßig werden sechs Ecken verwendet.</summary>
        Private _PolygonPointCount As Int32

        ''' <summary>Speichert den Radius der Ecken abgerundeter Rechtecke in Pixeln.</summary>
        Private _CornerRadius As Single

        ''' <summary>Speichert die Ausrichtung von Pfeilen; standardmäßig zeigt die Spitze nach rechts.</summary>
        Private _ArrowDirection As ArrowDirections

        ''' <summary>Speichert den Anteil der Pfeillänge, der für die Pfeilspitze verwendet wird.</summary>
        Private _ArrowHeadRatio As Single

        ''' <summary>Speichert die Anzahl der äußeren Zacken von Sternen.</summary>
        Private _StarPointCount As Int32

        ''' <summary>Speichert das Verhältnis des inneren zum äußeren Sternradius.</summary>
        Private _StarInnerRadiusRatio As Single

        ''' <summary>Verschachtelungstiefe zusammengefasster Darstellungsänderungen.</summary>
        Private _updateDepth As Int32

        ''' <summary>Kennzeichnet eine während einer Aktualisierung vorgemerkte Neuzeichnung.</summary>
        Private _updatePending As Boolean

        ''' <summary>Zuletzt berechnete Abmessungen und Linienbreite für die Zeichengeometrie.</summary>
        Private _geometrySize As Size

        ''' <summary>Linienbreite, für die die gespeicherten Rechtecke berechnet wurden.</summary>
        Private _geometryLineWidth As Single

        ''' <summary>Kennzeichnet eine bereits berechnete Geometrie.</summary>
        Private _geometryValid As Boolean

        ''' <summary>Gespeicherte Rechtecke für Rahmen und Füllung.</summary>
        Private _outlineBounds As RectangleF

        ''' <summary>Gespeicherter Innenbereich der gefüllten Formen.</summary>
        Private _fillBounds As RectangleF

        ''' <summary>Gespeicherte Mittelpunkte für horizontale und vertikale Linien.</summary>
        Private _center As Point

        ''' <summary>Gespeicherter Punkt aus Breite und Höhe für die Endkoordinaten der Linien.</summary>
        Private _diagonalEnd As Point

        ''' <summary>Zwischengespeicherter Pfad für Polygon, abgerundetes Rechteck, Pfeil und Stern.</summary>
        Private _complexPath As GraphicsPath

        ''' <summary>Wiederverwendeter Zeichenstift; wird bei Änderungen an Farbe, Breite oder Linienart ersetzt.</summary>
        Private _cachedPen As Pen

        ''' <summary>Wiederverwendeter Füllpinsel; wird bei Änderung einer füllrelevanten Eigenschaft oder der Füllgeometrie ersetzt.</summary>
        Private _cachedBrush As Brush

        ''' <summary>Farbe, für die der aktuelle Zeichenstift erstellt wurde.</summary>
        Private _penColor As Color

        ''' <summary>Linienbreite des zwischengespeicherten Zeichenstifts.</summary>
        Private _penWidth As Single

        ''' <summary>Vordefinierte Linienart, für die der aktuelle Zeichenstift erstellt wurde.</summary>
        Private _penDashStyle As DashStyle

        ''' <summary>Strichmuster, für das der aktuelle Zeichenstift erstellt wurde.</summary>
        Private _penDashPattern As Single()

        ''' <summary>Versatz des Strichmusters, für den der aktuelle Zeichenstift erstellt wurde.</summary>
        Private _penDashOffset As Single

        ''' <summary>Füllstrategie, für die der zwischengespeicherte Pinsel erstellt wurde.</summary>
        Private _brushFillMode As FillModes

        ''' <summary>Erste Füllfarbe, für die der zwischengespeicherte Pinsel erstellt wurde.</summary>
        Private _brushColor As Color

        ''' <summary>Zweite Verlaufsfarbe, für die der zwischengespeicherte Pinsel erstellt wurde.</summary>
        Private _brushGradientColor As Color

        ''' <summary>Winkel, für den der zwischengespeicherte lineare Verlauf erstellt wurde.</summary>
        Private _brushGradientAngle As Single

        ''' <summary>Mittelpunkt, für den der zwischengespeicherte radiale Verlauf erstellt wurde.</summary>
        Private _brushGradientCenter As PointF

        ''' <summary>Radius, für den der zwischengespeicherte radiale Verlauf erstellt wurde.</summary>
        Private _brushGradientRadius As Single

        ''' <summary>Füllgrenzen, für die der zwischengespeicherte Pinsel erstellt wurde.</summary>
        Private _brushBounds As RectangleF

        ''' <summary>Controlgröße, für die der zwischengespeicherte Pinsel erstellt wurde.</summary>
        Private _brushSize As Size

#End Region

#Region "Öffentliche Eigenschaften"

        ''' <summary>Legt die anzuzeigende Form fest oder gibt diese zurück.</summary>
        ''' <value>Ein Wert aus <see cref="ShapeModes"/>, der die Form bestimmt.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt die anzuzeigende Form fest oder gibt diese zurück.")>
        <DefaultValue(GetType(ShapeModes), "HorizontalLine")>
        Public Property ShapeModus() As ShapeModes
            Get
                Return Me._ShapeModus
            End Get
            Set(value As ShapeModes)
                If Me._ShapeModus = value Then
                    Return
                End If

                Me._ShapeModus = value
                Me.InvalidateGeometry()
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt die Füllstrategie für gefüllte Formen fest oder gibt diese zurück.</summary>
        ''' <value>Ein Wert aus <see cref="FillModes"/>; der Standardwert ist <see cref="FillModes.Solid"/>.</value>
        ''' <exception cref="ArgumentOutOfRangeException">Der zugewiesene Füllmodus ist nicht definiert.</exception>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt die Füllstrategie für gefüllte Formen fest.")>
        <DefaultValue(GetType(FillModes), "Solid")>
        Public Property FillMode() As FillModes
            Get
                Return Me._FillMode
            End Get
            Set(value As FillModes)
                If Not [Enum].IsDefined(Of FillModes)(value) Then
                    Throw New ArgumentOutOfRangeException(NameOf(value), value, "Die Füllstrategie ist ungültig.")
                End If
                If Me._FillMode = value Then Return
                Me._FillMode = value
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt die zweite Farbe für lineare und radiale Verläufe fest oder gibt diese zurück.</summary>
        ''' <value>Die Farbe am Ende des Verlaufs; der Standardwert ist <see cref="Color.Transparent"/>.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt die zweite Farbe für Farbverläufe fest.")>
        Public Property GradientColor() As Color
            Get
                Return Me._GradientColor
            End Get
            Set(value As Color)
                If Me._GradientColor = value Then Return
                Me._GradientColor = value
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt den Winkel eines linearen Verlaufs in Grad fest oder gibt diesen zurück.</summary>
        ''' <value>Ein endlicher Winkel; Werte werden modulo 360 normalisiert. Durch Gleitkommarundung kann genau 360 entstehen.</value>
        ''' <exception cref="ArgumentOutOfRangeException">Der zugewiesene Winkel ist nicht endlich.</exception>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt den Winkel eines linearen Farbverlaufs in Grad fest.")>
        <DefaultValue(0.0F)>
        Public Property GradientAngle() As Single
            Get
                Return Me._GradientAngle
            End Get
            Set(value As Single)
                If Single.IsNaN(value) OrElse Single.IsInfinity(value) Then
                    Throw New ArgumentOutOfRangeException(NameOf(value), value, "Der Verlaufswinkel muss endlich sein.")
                End If
                Dim normalizedValue As Single = NormalizeGradientAngle(value)
                If Me._GradientAngle.Equals(normalizedValue) Then Return
                Me._GradientAngle = normalizedValue
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt den normalisierten Mittelpunkt eines radialen Verlaufs fest oder gibt diesen zurück.</summary>
        ''' <value>Eine Koordinate relativ zur Füllfläche; endliche Komponenten werden auf den Bereich von 0 bis 1 begrenzt.</value>
        ''' <exception cref="ArgumentOutOfRangeException">Eine zugewiesene Koordinate ist nicht endlich.</exception>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt den normalisierten Mittelpunkt eines radialen Farbverlaufs fest.")>
        Public Property GradientCenter() As PointF
            Get
                Return Me._GradientCenter
            End Get
            Set(value As PointF)
                If Single.IsNaN(value.X) OrElse Single.IsInfinity(value.X) OrElse Single.IsNaN(value.Y) OrElse Single.IsInfinity(value.Y) Then
                    Throw New ArgumentOutOfRangeException(NameOf(value), value, "Der Verlaufsmittelpunkt muss endliche Koordinaten enthalten.")
                End If
                Dim normalizedValue As New PointF(ClampNormalized(value.X), ClampNormalized(value.Y))
                If Me._GradientCenter = normalizedValue Then Return
                Me._GradientCenter = normalizedValue
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt den normalisierten Radius eines radialen Verlaufs fest oder gibt diesen zurück.</summary>
        ''' <value>Ein endlicher Wert größer als 0; Werte über 1 werden auf 1 begrenzt. Der Standardwert ist 0,5.</value>
        ''' <exception cref="ArgumentOutOfRangeException">Der zugewiesene Radius ist nicht endlich oder nicht größer als 0.</exception>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt den normalisierten Radius eines radialen Farbverlaufs fest.")>
        <DefaultValue(0.5F)>
        Public Property GradientRadius() As Single
            Get
                Return Me._GradientRadius
            End Get
            Set(value As Single)
                If Single.IsNaN(value) OrElse Single.IsInfinity(value) OrElse value <= 0.0F Then
                    Throw New ArgumentOutOfRangeException(NameOf(value), value, "Der Verlaufsradius muss endlich und größer als 0 sein.")
                End If
                Dim normalizedValue As Single = Math.Min(1.0F, value)
                If Me._GradientRadius.Equals(normalizedValue) Then Return
                Me._GradientRadius = normalizedValue
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt die vordefinierte Linienart für Linien und Rahmen fest oder gibt diese zurück.</summary>
        ''' <value>Ein gültiger Wert aus <see cref="System.Drawing.Drawing2D.DashStyle"/>; der Standardwert ist <see cref="System.Drawing.Drawing2D.DashStyle.Solid"/>.</value>
        ''' <remarks>Ein gesetztes <see cref="DashPattern"/> hat Vorrang vor dieser Eigenschaft.</remarks>
        ''' <exception cref="ArgumentOutOfRangeException">Die zugewiesene Linienart ist nicht definiert.</exception>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt die vordefinierte Linienart für Linien und Rahmen fest.")>
        <DefaultValue(GetType(DashStyle), "Solid")>
        Public Property DashStyle() As DashStyle
            Get
                Return Me._DashStyle
            End Get
            Set(value As DashStyle)
                If Not [Enum].IsDefined(Of DashStyle)(value) Then
                    Throw New ArgumentOutOfRangeException(NameOf(value), value, "Die Linienart ist ungültig.")
                End If
                If Me._DashStyle = value Then Return
                Me._DashStyle = value
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt ein benutzerdefiniertes Strich- und Lückenmuster fest oder gibt eine defensive Kopie zurück.</summary>
        ''' <value>Nothing für die Verwendung von <see cref="DashStyle"/> oder mindestens zwei strikt positive, endliche Längen.</value>
        ''' <remarks>Die Werte wechseln ab zwischen Strich- und Lückenlängen. Änderungen am übergebenen oder zurückgegebenen Array beeinflussen das Control nicht.</remarks>
        ''' <exception cref="ArgumentException">Das zugewiesene Muster enthält weniger als zwei Werte.</exception>
        ''' <exception cref="ArgumentOutOfRangeException">Ein zugewiesener Musterwert ist nicht endlich oder nicht positiv.</exception>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt ein benutzerdefiniertes Strich- und Lückenmuster für Linien und Rahmen fest.")>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
        Public Property DashPattern() As Single()
            Get
                If Me._DashPattern Is Nothing Then Return Nothing
                Return DirectCast(Me._DashPattern.Clone(), Single())
            End Get
            Set(value As Single())
                ValidateDashPattern(value)
                If AreDashPatternsEqual(Me._DashPattern, value) Then Return
                Me._DashPattern = If(value Is Nothing, Nothing, DirectCast(value.Clone(), Single()))
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt den Versatz des Linienmusters entlang der Kontur fest oder gibt diesen zurück.</summary>
        ''' <value>Ein endlicher Wert in Zeichenstift-Einheiten; der Standardwert ist 0.</value>
        ''' <exception cref="ArgumentOutOfRangeException">Der zugewiesene Versatz ist nicht endlich.</exception>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt den Versatz des Linienmusters entlang der Kontur fest.")>
        <DefaultValue(0.0F)>
        Public Property DashOffset() As Single
            Get
                Return Me._DashOffset
            End Get
            Set(value As Single)
                If Single.IsNaN(value) OrElse Single.IsInfinity(value) Then
                    Throw New ArgumentOutOfRangeException(NameOf(value), value, "Der Linienmuster-Versatz muss endlich sein.")
                End If
                If Me._DashOffset.Equals(value) Then Return
                Me._DashOffset = value
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt die Anzahl der Ecken für reguläre Polygone fest oder gibt diese zurück.</summary>
        ''' <value>Eine ganze Zahl, die auf den Bereich von 3 bis 32 begrenzt wird.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt die Anzahl der Ecken für Polygone fest.")>
        <DefaultValue(6)>
        Public Property PolygonPointCount() As Int32
            Get
                Return Me._PolygonPointCount
            End Get
            Set(value As Int32)
                value = Math.Max(3, Math.Min(32, value))
                If Me._PolygonPointCount = value Then Return
                Me._PolygonPointCount = value
                Me.InvalidateGeometry()
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt den Eckradius abgerundeter Rechtecke in Pixeln fest oder gibt diesen zurück.</summary>
        ''' <value>Ein Radius in Pixeln; negative Werte und NaN werden auf 0, positive Unendlichkeit auf Single.MaxValue gesetzt. Der effektive Radius wird an die Controlgröße angepasst.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt den Eckradius abgerundeter Rechtecke in Pixeln fest.")>
        <DefaultValue(8.0F)>
        Public Property CornerRadius() As Single
            Get
                Return Me._CornerRadius
            End Get
            Set(value As Single)
                If Single.IsNaN(value) OrElse value < 0.0F Then value = 0.0F
                If Single.IsPositiveInfinity(value) Then value = Single.MaxValue
                If Me._CornerRadius.Equals(value) Then Return
                Me._CornerRadius = value
                Me.InvalidateGeometry()
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt die Richtung von Pfeilen fest oder gibt diese zurück.</summary>
        ''' <value>Ein Wert aus <see cref="ArrowDirections"/>.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt die Richtung von Pfeilen fest.")>
        <DefaultValue(GetType(ArrowDirections), "Right")>
        Public Property ArrowDirection() As ArrowDirections
            Get
                Return Me._ArrowDirection
            End Get
            Set(value As ArrowDirections)
                If Me._ArrowDirection = value Then Return
                Me._ArrowDirection = value
                Me.InvalidateGeometry()
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt den Anteil der Pfeillänge für die Pfeilspitze fest oder gibt diesen zurück; der Wert beeinflusst auch die Schaftbreite.</summary>
        ''' <value>Ein auf 0,1 bis 0,9 begrenzter Wert; NaN wird durch 0,35 ersetzt.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt den Anteil der Pfeillänge für die Pfeilspitze fest.")>
        <DefaultValue(0.35F)>
        Public Property ArrowHeadRatio() As Single
            Get
                Return Me._ArrowHeadRatio
            End Get
            Set(value As Single)
                If Single.IsNaN(value) Then value = 0.35F
                If Single.IsInfinity(value) Then value = If(value > 0.0F, 0.9F, 0.1F)
                value = Math.Max(0.1F, Math.Min(0.9F, value))
                If Me._ArrowHeadRatio.Equals(value) Then Return
                Me._ArrowHeadRatio = value
                Me.InvalidateGeometry()
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt die Anzahl der Zacken eines Sterns fest oder gibt diese zurück.</summary>
        ''' <value>Eine ganze Zahl, die auf den Bereich von 3 bis 32 begrenzt wird.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt die Anzahl der Zacken eines Sterns fest.")>
        <DefaultValue(5)>
        Public Property StarPointCount() As Int32
            Get
                Return Me._StarPointCount
            End Get
            Set(value As Int32)
                value = Math.Max(3, Math.Min(32, value))
                If Me._StarPointCount = value Then Return
                Me._StarPointCount = value
                Me.InvalidateGeometry()
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt das Verhältnis des inneren zum äußeren Sternradius fest oder gibt dieses zurück.</summary>
        ''' <value>Ein auf 0,1 bis 0,9 begrenzter Wert; NaN wird durch 0,5 ersetzt.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt das Verhältnis des inneren zum äußeren Sternradius fest.")>
        <DefaultValue(0.5F)>
        Public Property StarInnerRadiusRatio() As Single
            Get
                Return Me._StarInnerRadiusRatio
            End Get
            Set(value As Single)
                If Single.IsNaN(value) Then value = 0.5F
                If Single.IsInfinity(value) Then value = If(value > 0.0F, 0.9F, 0.1F)
                value = Math.Max(0.1F, Math.Min(0.9F, value))
                If Me._StarInnerRadiusRatio.Equals(value) Then Return
                Me._StarInnerRadiusRatio = value
                Me.InvalidateGeometry()
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt die Breite der Linie oder Rahmenlinie fest oder gibt diese zurück.</summary>
        ''' <value>Die Breite der Linie in Pixeln; Werte kleiner als 1 werden auf 1 gesetzt.</value>
        ''' <remarks>Zum Zeichnen wird eine endliche Breite auf ganze Pixel gerundet; der gespeicherte Wert bleibt erhalten. NaN und positive Unendlichkeit werden an GDI+ weitergegeben.</remarks>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt die Breite der Linie oder Rahmenlinie fest oder gibt diese zurück.")>
        <DefaultValue(2.0F)>
        Public Property LineWidth() As Single
            Get
                Return Me._LineWidth
            End Get
            Set(value As Single)
                ' Eine Linienbreite kleiner 1 Pixel ist für die Darstellung nicht sinnvoll.
                If value < 1.0F Then
                    value = 1.0F
                End If

                If Me._LineWidth.Equals(value) Then
                    Return
                End If

                Me._LineWidth = value
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt die Farbe der Linie oder Rahmenlinie fest oder gibt diese zurück.</summary>
        ''' <value>Eine <see cref="Color"/> Instanz für die Linienfarbe.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt die Farbe der Linie oder Rahmenlinie fest oder gibt diese zurück.")>
        Public Property LineColor() As Color
            Get
                Return Me._LineColor
            End Get
            Set(value As Color)
                If Me._LineColor = value Then
                    Return
                End If

                Me._LineColor = value
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt die Füllfarbe für die Form fest oder gibt diese zurück.</summary>
        ''' <value>Eine <see cref="Color"/> Instanz für die Füllung.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt die Füllfarbe für die Form fest oder gibt diese zurück.")>
        Public Property FillColor() As Color
            Get
                Return Me._FillColor
            End Get
            Set(value As Color)
                If Me._FillColor = value Then
                    Return
                End If

                Me._FillColor = value
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt fest, ob eine diagonale Linie von links oben nach rechts unten oder umgekehrt verläuft, oder gibt diesen Wert zurück.</summary>
        ''' <value>Ein Wert aus <see cref="DiagonalLineModes"/> zur Bestimmung der Richtung.</value>
        <Browsable(True)>
        <Category("Appearance")>
        <Description("Legt fest ob eine diagonale Linie von links oben nach rechts unten oder umgekehrt verläuft oder gibt dies zurück.")>
        <DefaultValue(GetType(DiagonalLineModes), "TopLeftToBottomRight")>
        Public Property DiagonalLineModus() As DiagonalLineModes
            Get
                Return Me._DiagonalLineModus
            End Get
            Set(value As DiagonalLineModes)
                If Me._DiagonalLineModus = value Then
                    Return
                End If

                Me._DiagonalLineModus = value
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Wird im Designer ausgeblendet, da diese Eigenschaft für dieses Steuerelement nicht relevant ist.</summary>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        Public Overrides Property BackColor As Color
            Get
                Return MyBase.BackColor
            End Get
            Set(value As Color)
                MyBase.BackColor = value
            End Set
        End Property

        ''' <summary>Wird im Designer ausgeblendet, da diese Eigenschaft für dieses Steuerelement nicht relevant ist.</summary>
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

        ''' <summary>Wird im Designer ausgeblendet, da diese Eigenschaft für dieses Steuerelement nicht relevant ist.</summary>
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

        ''' <summary>Wird im Designer ausgeblendet, da diese Eigenschaft für dieses Steuerelement nicht relevant ist.</summary>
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

        ''' <summary>Wird im Designer ausgeblendet, da diese Eigenschaft für dieses Steuerelement nicht relevant ist.</summary>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        Public Overrides Property ForeColor As Color
            Get
                Return MyBase.ForeColor
            End Get
            Set(value As Color)
                MyBase.ForeColor = value
            End Set
        End Property

        ''' <summary>Wird im Designer ausgeblendet, da diese Eigenschaft für dieses Steuerelement nicht relevant ist.</summary>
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

        ''' <summary>Wird im Designer ausgeblendet, da diese Eigenschaft für dieses Steuerelement nicht relevant ist.</summary>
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

#End Region

#Region "Öffentliche Methoden"

        ''' <summary>Fasst nachfolgende Änderungen der Shape-Eigenschaften bis zum passenden EndUpdate zusammen.</summary>
        ''' <remarks>Aufrufe können verschachtelt werden und müssen jeweils mit EndUpdate abgeschlossen werden.</remarks>
        Public Sub BeginUpdate()
            Me._updateDepth += 1
        End Sub

        ''' <summary>Beendet eine Aktualisierung und fordert nach der äußersten Änderung eine Neuzeichnung an.</summary>
        ''' <exception cref="InvalidOperationException">Wenn kein entsprechender BeginUpdate-Aufruf offen ist.</exception>
        Public Sub EndUpdate()
            If Me._updateDepth = 0 Then Throw New InvalidOperationException("EndUpdate erfordert einen vorherigen BeginUpdate-Aufruf.")
            Me._updateDepth -= 1
            If Me._updateDepth = 0 AndAlso Me._updatePending Then
                Me._updatePending = False
                Me.RequestRepaint()
            End If
        End Sub

        ''' <summary>Initialisiert eine neue Instanz von <see cref="Shape"/>.</summary>
        ''' <remarks>Richtet Standardwerte und Zeichenstile ein.</remarks>
        Public Sub New()
            ' Dieser Aufruf ist für den Designer erforderlich.
            Me.InitializeComponent()
            Me.InitializeStyles()
            ' Eigene Standardwerte und Zeichenstile werden nach der Designer-Initialisierung gesetzt.
            Me.InitializeDefaults()
        End Sub

#End Region

#Region "Interne Methoden"

        ''' <summary>Stellt die für die aktuellen Zeichenparameter passenden GDI-Objekte bereit.</summary>
        Private Sub EnsureDrawingResources()
            ' Neue Objekte werden zuerst erstellt, damit ein Fehler den bisherigen Cache nicht beschädigt.
            Dim pixelWidth As Single = Me.GetPixelLineWidth()
            If Me._cachedPen Is Nothing OrElse Me._penColor <> Me._LineColor OrElse Not Me._penWidth.Equals(pixelWidth) OrElse Me._penDashStyle <> Me._DashStyle OrElse Not AreDashPatternsEqual(Me._penDashPattern, Me._DashPattern) OrElse Not Me._penDashOffset.Equals(Me._DashOffset) Then
                Dim newPen As New Pen(Me._LineColor, pixelWidth) With {.DashStyle = Me._DashStyle}
                If Me._DashPattern IsNot Nothing Then
                    newPen.DashPattern = DirectCast(Me._DashPattern.Clone(), Single())
                End If
                newPen.DashOffset = Me._DashOffset
                If Me._cachedPen IsNot Nothing Then Me._cachedPen.Dispose()
                Me._cachedPen = newPen
                Me._penColor = Me._LineColor
                Me._penWidth = pixelWidth
                Me._penDashStyle = Me._DashStyle
                If Me._penDashPattern IsNot Nothing Then Me._penDashPattern = Nothing
                If Me._DashPattern IsNot Nothing Then Me._penDashPattern = DirectCast(Me._DashPattern.Clone(), Single())
                Me._penDashOffset = Me._DashOffset
            End If
            If Me._cachedBrush Is Nothing OrElse Me._brushFillMode <> Me._FillMode OrElse Me._brushColor <> Me._FillColor OrElse Me._brushGradientColor <> Me._GradientColor OrElse Not Me._brushGradientAngle.Equals(Me._GradientAngle) OrElse Me._brushGradientCenter <> Me._GradientCenter OrElse Not Me._brushGradientRadius.Equals(Me._GradientRadius) OrElse Me._brushBounds <> Me._fillBounds OrElse Me._brushSize <> Me.Size Then
                Dim newBrush As Brush = Me.CreateFillBrush()
                If Me._cachedBrush IsNot Nothing Then Me._cachedBrush.Dispose()
                Me._cachedBrush = newBrush
                Me._brushFillMode = Me._FillMode
                Me._brushColor = Me._FillColor
                Me._brushGradientColor = Me._GradientColor
                Me._brushGradientAngle = Me._GradientAngle
                Me._brushGradientCenter = Me._GradientCenter
                Me._brushGradientRadius = Me._GradientRadius
                Me._brushBounds = Me._fillBounds
                Me._brushSize = Me.Size
            End If
        End Sub

        ''' <summary>Erzeugt einen Füllpinsel für die aktuelle Füllstrategie und Geometrie.</summary>
        ''' <returns>Der neu erzeugte GDI+-Pinsel.</returns>
        Private Function CreateFillBrush() As Brush
            Select Case Me._FillMode
                Case FillModes.LinearGradient
                    Return Me.CreateLinearGradientBrush()
                Case FillModes.RadialGradient
                    Return Me.CreateRadialGradientBrush()
                Case Else
                    Return New SolidBrush(Me._FillColor)
            End Select
        End Function

        ''' <summary>Erzeugt einen linearen Verlauf aus den konfigurierten Farben und dem Winkel.</summary>
        ''' <returns>Der lineare Verlaufsbrush.</returns>
        Private Function CreateLinearGradientBrush() As Brush
            Dim centerX As Single = Me._fillBounds.X + (Me._fillBounds.Width / 2.0F)
            Dim centerY As Single = Me._fillBounds.Y + (Me._fillBounds.Height / 2.0F)
            Dim halfLength As Single = CSng(Math.Sqrt((Me._fillBounds.Width * Me._fillBounds.Width) + (Me._fillBounds.Height * Me._fillBounds.Height)) / 2.0)
            Dim angleRadians As Double = Me._GradientAngle * Math.PI / 180.0
            Dim deltaX As Single = CSng(Math.Cos(angleRadians) * halfLength)
            Dim deltaY As Single = CSng(Math.Sin(angleRadians) * halfLength)
            Dim startPoint As New PointF(centerX - deltaX, centerY - deltaY)
            Dim endPoint As New PointF(centerX + deltaX, centerY + deltaY)
            If startPoint = endPoint Then
                endPoint = New PointF(startPoint.X + 1.0F, startPoint.Y)
            End If
            Return New LinearGradientBrush(startPoint, endPoint, Me._FillColor, Me._GradientColor)
        End Function

        ''' <summary>Erzeugt einen radialen Verlauf über eine kreisförmige Pfadgeometrie.</summary>
        ''' <returns>Der radiale Verlaufsbrush.</returns>
        Private Function CreateRadialGradientBrush() As Brush
            Dim centerPoint As New PointF(Me._fillBounds.X + (Me._fillBounds.Width * Me._GradientCenter.X), Me._fillBounds.Y + (Me._fillBounds.Height * Me._GradientCenter.Y))
            Dim radius As Single = Math.Max(0.5F, Math.Min(Me._fillBounds.Width, Me._fillBounds.Height) * Me._GradientRadius)
            Dim bounds As New RectangleF(centerPoint.X - radius, centerPoint.Y - radius, Math.Max(1.0F, 2.0F * radius), Math.Max(1.0F, 2.0F * radius))
            Using path As New GraphicsPath()
                path.AddEllipse(bounds)
                Dim brush As New PathGradientBrush(path) With {
                    .CenterPoint = centerPoint,
                    .CenterColor = Me._FillColor,
                    .SurroundColors = New Color() {Me._GradientColor}
                }
                Return brush
            End Using
        End Function

        ''' <summary>Rundet die konfigurierte Linienbreite für den Zeichenstift auf ganze Gerätepixel.</summary>
        ''' <returns>Die effektive Breite; nicht endliche Werte werden unverändert an GDI+ weitergegeben.</returns>
        Private Function GetPixelLineWidth() As Single
            If Single.IsNaN(Me._LineWidth) OrElse Single.IsInfinity(Me._LineWidth) Then Return Me._LineWidth
            Return CSng(Math.Round(CDbl(Me._LineWidth), MidpointRounding.AwayFromZero))
        End Function

        ''' <summary>Gibt die vom Control verwalteten Zeichenmittel frei.</summary>
        Private Sub DisposeDrawingResources()
            Try
                If Me._cachedPen IsNot Nothing Then Me._cachedPen.Dispose()
            Finally
                Me._cachedPen = Nothing
                Try
                    If Me._cachedBrush IsNot Nothing Then Me._cachedBrush.Dispose()
                Finally
                    Me._cachedBrush = Nothing
                    If Me._complexPath IsNot Nothing Then Me._complexPath.Dispose()
                    Me._complexPath = Nothing
                End Try
            End Try
        End Sub

        ''' <summary>Berechnet die Zeichenkoordinaten nur bei geänderter Größe oder Linienbreite neu.</summary>
        Private Sub EnsureGeometry()
            Dim pixelWidth As Single = Me.GetPixelLineWidth()
            If Me._geometryValid AndAlso Me._geometrySize = Me.Size AndAlso Me._geometryLineWidth.Equals(pixelWidth) Then Return

            ' Der bisherige Zeichenpfad verwendet dieselben virtuellen Maße für Rechtecke und Ellipsen.
            Dim halfLineWidth As Single = pixelWidth / 2.0F
            Me._outlineBounds = New RectangleF(halfLineWidth, halfLineWidth, Math.Max(0.0F, Me.Width - pixelWidth), Math.Max(0.0F, Me.Height - pixelWidth))
            Me._fillBounds = New RectangleF(pixelWidth, pixelWidth, Math.Max(0.0F, Me.Width - (2.0F * pixelWidth)), Math.Max(0.0F, Me.Height - (2.0F * pixelWidth)))
            Me._center = New Point(CInt(Me.Width / 2), CInt(Me.Height / 2))
            Me._diagonalEnd = New Point(Me.Width, Me.Height)
            Dim newPath As GraphicsPath = Me.CreateComplexPath()
            If Me._complexPath IsNot Nothing Then Me._complexPath.Dispose()
            Me._complexPath = newPath
            Me._geometrySize = Me.Size
            Me._geometryLineWidth = pixelWidth
            Me._geometryValid = True
        End Sub

        ''' <summary>Markiert die zwischengespeicherte Zeichengeometrie als veraltet.</summary>
        Private Sub InvalidateGeometry()
            Me._geometryValid = False
        End Sub

        ''' <summary>Erzeugt den Pfad für eine der neuen komplexen Shape-Formen.</summary>
        ''' <returns>Der neue Zeichenpfad oder Nothing für eine bestehende Grundform.</returns>
        Private Function CreateComplexPath() As GraphicsPath
            Select Case Me._ShapeModus
                Case ShapeModes.Polygon, ShapeModes.FilledPolygon
                    Return Me.CreateRegularPolygonPath(Me._PolygonPointCount)
                Case ShapeModes.RoundedRectangle, ShapeModes.FilledRoundedRectangle
                    Return Me.CreateRoundedRectanglePath()
                Case ShapeModes.Arrow, ShapeModes.FilledArrow
                    Return Me.CreateArrowPath()
                Case ShapeModes.Star, ShapeModes.FilledStar
                    Return Me.CreateStarPath(Me._StarPointCount)
                Case Else
                    Return Nothing
            End Select
        End Function

        ''' <summary>Erzeugt einen zentrierten regulären Polygonpfad.</summary>
        ''' <param name="pointCount">Anzahl der Ecken.</param>
        ''' <returns>Der Polygonpfad.</returns>
        Private Function CreateRegularPolygonPath(pointCount As Int32) As GraphicsPath
            Dim path As New GraphicsPath()
            Dim points(pointCount - 1) As PointF
            Dim centerX As Single = Me.Width / 2.0F
            Dim centerY As Single = Me.Height / 2.0F
            Dim radius As Single = Math.Max(0.0F, (Math.Min(Me.Width, Me.Height) / 2.0F) - Me.GetPixelLineWidth())
            For index As Int32 = 0 To pointCount - 1
                Dim angle As Double = (-Math.PI / 2.0) + (2.0 * Math.PI * index / pointCount)
                points(index) = New PointF(centerX + (CSng(Math.Cos(angle)) * radius), centerY + (CSng(Math.Sin(angle)) * radius))
            Next
            path.AddPolygon(points)
            Return path
        End Function

        ''' <summary>Erzeugt einen abgerundeten Rechteckpfad mit an die Controlgröße angepasstem Radius.</summary>
        ''' <returns>Der Pfad des abgerundeten Rechtecks.</returns>
        Private Function CreateRoundedRectanglePath() As GraphicsPath
            Dim path As New GraphicsPath()
            Dim bounds As RectangleF = Me._outlineBounds
            Dim radius As Single = Math.Min(Me._CornerRadius, Math.Min(bounds.Width, bounds.Height) / 2.0F)
            If radius <= 0.0F Then
                path.AddRectangle(bounds)
                Return path
            End If
            Dim diameter As Single = radius * 2.0F
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180.0F, 90.0F)
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270.0F, 90.0F)
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0.0F, 90.0F)
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90.0F, 90.0F)
            path.CloseFigure()
            Return path
        End Function

        ''' <summary>Erzeugt einen Pfeilpfad in der konfigurierten Richtung.</summary>
        ''' <returns>Der Pfeilpfad.</returns>
        Private Function CreateArrowPath() As GraphicsPath
            Dim path As New GraphicsPath()
            Dim inset As Single = Me.GetPixelLineWidth()
            Dim axisLength As Single = If(Me._ArrowDirection = ArrowDirections.Up OrElse Me._ArrowDirection = ArrowDirections.Down, Me.Height, Me.Width) - (2.0F * inset)
            Dim crossLength As Single = If(Me._ArrowDirection = ArrowDirections.Up OrElse Me._ArrowDirection = ArrowDirections.Down, Me.Width, Me.Height) - (2.0F * inset)
            Dim halfBody As Single = Math.Max(1.0F, crossLength * (1.0F - Me._ArrowHeadRatio) / 2.0F)
            Dim tipLength As Single = Math.Max(1.0F, axisLength * Me._ArrowHeadRatio)
            Dim centerX As Single = Me.Width / 2.0F
            Dim centerY As Single = Me.Height / 2.0F
            Dim startAxis As Single = inset
            Dim endAxis As Single = inset + axisLength
            Dim shoulderAxis As Single = If(Me._ArrowDirection = ArrowDirections.Left OrElse Me._ArrowDirection = ArrowDirections.Up, startAxis + tipLength, endAxis - tipLength)
            Dim points() As PointF
            Select Case Me._ArrowDirection
                Case ArrowDirections.Up
                    points = {
                        New PointF(centerX - halfBody, endAxis), New PointF(centerX + halfBody, endAxis),
                        New PointF(centerX + halfBody, shoulderAxis), New PointF(centerX + (crossLength / 2.0F), shoulderAxis),
                        New PointF(centerX, startAxis), New PointF(centerX - (crossLength / 2.0F), shoulderAxis),
                        New PointF(centerX - halfBody, shoulderAxis)}
                Case ArrowDirections.Down
                    points = {
                        New PointF(centerX - halfBody, startAxis), New PointF(centerX + halfBody, startAxis),
                        New PointF(centerX + halfBody, shoulderAxis), New PointF(centerX + (crossLength / 2.0F), shoulderAxis),
                        New PointF(centerX, endAxis), New PointF(centerX - (crossLength / 2.0F), shoulderAxis),
                        New PointF(centerX - halfBody, shoulderAxis)}
                Case ArrowDirections.Left
                    points = {
                        New PointF(endAxis, centerY - halfBody), New PointF(endAxis, centerY + halfBody),
                        New PointF(shoulderAxis, centerY + halfBody), New PointF(shoulderAxis, centerY + (crossLength / 2.0F)),
                        New PointF(startAxis, centerY), New PointF(shoulderAxis, centerY - (crossLength / 2.0F)),
                        New PointF(shoulderAxis, centerY - halfBody)}
                Case Else
                    points = {
                        New PointF(startAxis, centerY - halfBody), New PointF(startAxis, centerY + halfBody),
                        New PointF(shoulderAxis, centerY + halfBody), New PointF(shoulderAxis, centerY + (crossLength / 2.0F)),
                        New PointF(endAxis, centerY), New PointF(shoulderAxis, centerY - (crossLength / 2.0F)),
                        New PointF(shoulderAxis, centerY - halfBody)}
            End Select
            path.AddPolygon(points)
            Return path
        End Function

        ''' <summary>Erzeugt einen zentrierten Sternpfad mit abwechselndem Außen- und Innenradius.</summary>
        ''' <param name="pointCount">Anzahl der äußeren Zacken.</param>
        ''' <returns>Der Sternpfad.</returns>
        Private Function CreateStarPath(pointCount As Int32) As GraphicsPath
            Dim path As New GraphicsPath()
            Dim points((pointCount * 2) - 1) As PointF
            Dim centerX As Single = Me.Width / 2.0F
            Dim centerY As Single = Me.Height / 2.0F
            Dim outerRadius As Single = Math.Max(0.0F, (Math.Min(Me.Width, Me.Height) / 2.0F) - Me.GetPixelLineWidth())
            Dim innerRadius As Single = outerRadius * Me._StarInnerRadiusRatio
            For index As Int32 = 0 To points.Length - 1
                Dim angle As Double = (-Math.PI / 2.0) + (Math.PI * index / pointCount)
                Dim radius As Single = If(index Mod 2 = 0, outerRadius, innerRadius)
                points(index) = New PointF(centerX + (CSng(Math.Cos(angle)) * radius), centerY + (CSng(Math.Sin(angle)) * radius))
            Next
            path.AddPolygon(points)
            Return path
        End Function

        ''' <summary>Gibt an, ob der Designer eine von Schwarz abweichende Linienfarbe speichern muss.</summary>
        ''' <returns>True, wenn die Linienfarbe vom Standardwert abweicht; andernfalls False.</returns>
        Private Function ShouldSerializeLineColor() As Boolean
            Return Me._LineColor <> Color.Black
        End Function

        ''' <summary>Setzt die Linienfarbe über den Setter auf den Designer-Standard zurück.</summary>
        Private Sub ResetLineColor()
            Me.LineColor = Color.Black
        End Sub

        ''' <summary>Gibt an, ob der Designer eine von Transparent abweichende Füllfarbe speichern muss.</summary>
        ''' <returns>True, wenn die Füllfarbe vom Standardwert abweicht; andernfalls False.</returns>
        Private Function ShouldSerializeFillColor() As Boolean
            Return Me._FillColor <> Color.Transparent
        End Function

        ''' <summary>Setzt die Füllfarbe über den Setter auf den Designer-Standard zurück.</summary>
        Private Sub ResetFillColor()
            Me.FillColor = Color.Transparent
        End Sub

        ''' <summary>Gibt an, ob der Designer eine von Solid abweichende Füllstrategie speichern muss.</summary>
        ''' <returns>True, wenn die Füllstrategie vom Standardwert abweicht; andernfalls False.</returns>
        Private Function ShouldSerializeFillMode() As Boolean
            Return Me._FillMode <> FillModes.Solid
        End Function

        ''' <summary>Setzt die Füllstrategie über den Setter auf den Designer-Standard zurück.</summary>
        Private Sub ResetFillMode()
            Me.FillMode = FillModes.Solid
        End Sub

        ''' <summary>Gibt an, ob der Designer eine von Transparent abweichende zweite Verlaufsfarbe speichern muss.</summary>
        ''' <returns>True, wenn die zweite Verlaufsfarbe vom Standardwert abweicht; andernfalls False.</returns>
        Private Function ShouldSerializeGradientColor() As Boolean
            Return Me._GradientColor <> Color.Transparent
        End Function

        ''' <summary>Setzt die zweite Verlaufsfarbe über den Setter auf den Designer-Standard zurück.</summary>
        Private Sub ResetGradientColor()
            Me.GradientColor = Color.Transparent
        End Sub

        ''' <summary>Gibt an, ob der Designer einen von null abweichenden Verlaufswinkel speichern muss.</summary>
        ''' <returns>True, wenn der Winkel vom Standardwert abweicht; andernfalls False.</returns>
        Private Function ShouldSerializeGradientAngle() As Boolean
            Return Not Me._GradientAngle.Equals(0.0F)
        End Function

        ''' <summary>Setzt den Verlaufswinkel über den Setter auf den Designer-Standard zurück.</summary>
        Private Sub ResetGradientAngle()
            Me.GradientAngle = 0.0F
        End Sub

        ''' <summary>Gibt an, ob der Designer einen vom zentralen Standard abweichenden Verlaufsmittelpunkt speichern muss.</summary>
        ''' <returns>True, wenn der Mittelpunkt vom Standardwert abweicht; andernfalls False.</returns>
        Private Function ShouldSerializeGradientCenter() As Boolean
            Return Me._GradientCenter <> New PointF(0.5F, 0.5F)
        End Function

        ''' <summary>Setzt den Verlaufsmittelpunkt über den Setter auf den Designer-Standard zurück.</summary>
        Private Sub ResetGradientCenter()
            Me.GradientCenter = New PointF(0.5F, 0.5F)
        End Sub

        ''' <summary>Gibt an, ob der Designer einen vom Standardradius abweichenden Verlaufsradius speichern muss.</summary>
        ''' <returns>True, wenn der Radius vom Standardwert abweicht; andernfalls False.</returns>
        Private Function ShouldSerializeGradientRadius() As Boolean
            Return Not Me._GradientRadius.Equals(0.5F)
        End Function

        ''' <summary>Setzt den Verlaufsradius über den Setter auf den Designer-Standard zurück.</summary>
        Private Sub ResetGradientRadius()
            Me.GradientRadius = 0.5F
        End Sub

        ''' <summary>Gibt an, ob der Designer eine von Solid abweichende vordefinierte Linienart speichern muss.</summary>
        ''' <returns>True, wenn die Linienart vom Standardwert abweicht; andernfalls False.</returns>
        Private Function ShouldSerializeDashStyle() As Boolean
            Return Me._DashStyle <> DashStyle.Solid
        End Function

        ''' <summary>Setzt die vordefinierte Linienart über den Setter auf den Designer-Standard zurück.</summary>
        Private Sub ResetDashStyle()
            Me.DashStyle = DashStyle.Solid
        End Sub

        ''' <summary>Gibt an, ob der Designer ein benutzerdefiniertes Linienmuster speichern muss.</summary>
        ''' <returns>True, wenn ein benutzerdefiniertes Muster gesetzt ist; andernfalls False.</returns>
        Private Function ShouldSerializeDashPattern() As Boolean
            Return Me._DashPattern IsNot Nothing
        End Function

        ''' <summary>Setzt das benutzerdefinierte Linienmuster über den Setter zurück auf Nothing.</summary>
        Private Sub ResetDashPattern()
            Me.DashPattern = Nothing
        End Sub

        ''' <summary>Gibt an, ob der Designer einen von null abweichenden Linienmuster-Versatz speichern muss.</summary>
        ''' <returns>True, wenn der Versatz vom Standardwert abweicht; andernfalls False.</returns>
        Private Function ShouldSerializeDashOffset() As Boolean
            Return Not Me._DashOffset.Equals(0.0F)
        End Function

        ''' <summary>Setzt den Linienmuster-Versatz über den Setter auf den Designer-Standard zurück.</summary>
        Private Sub ResetDashOffset()
            Me.DashOffset = 0.0F
        End Sub

        ''' <summary>Prüft ein benutzerdefiniertes Strichmuster vor dessen Übernahme in den Zustand des Controls.</summary>
        ''' <param name="value">Das zu prüfende Muster oder Nothing.</param>
        ''' <exception cref="ArgumentException">Wenn das Muster leer oder kürzer als zwei Werte ist.</exception>
        ''' <exception cref="ArgumentOutOfRangeException">Wenn ein Musterwert nicht endlich oder nicht strikt positiv ist.</exception>
        Private Shared Sub ValidateDashPattern(value As Single())
            If value Is Nothing Then Return
            If value.Length < 2 Then
                Throw New ArgumentException("Ein Linienmuster muss mindestens einen Strich und eine Lücke enthalten.", NameOf(value))
            End If
            For Each patternValue As Single In value
                If Single.IsNaN(patternValue) OrElse Single.IsInfinity(patternValue) OrElse patternValue <= 0.0F Then
                    Throw New ArgumentOutOfRangeException(NameOf(value), patternValue, "Alle Linienmusterwerte müssen endlich und strikt positiv sein.")
                End If
            Next
        End Sub

        ''' <summary>Vergleicht zwei Linienmuster elementweise einschließlich des Nothing-Zustands.</summary>
        ''' <param name="left">Das erste Muster.</param>
        ''' <param name="right">Das zweite Muster.</param>
        ''' <returns>True, wenn beide Muster denselben Inhalt besitzen; andernfalls False.</returns>
        Private Shared Function AreDashPatternsEqual(left As Single(), right As Single()) As Boolean
            If left Is Nothing OrElse right Is Nothing Then Return left Is Nothing AndAlso right Is Nothing
            If left.Length <> right.Length Then Return False
            For index As Int32 = 0 To left.Length - 1
                If Not left(index).Equals(right(index)) Then Return False
            Next
            Return True
        End Function

        ''' <summary>Normalisiert einen Verlaufswinkel modulo 360; durch Gleitkommarundung kann genau 360 entstehen.</summary>
        ''' <param name="value">Der zu normalisierende Winkel.</param>
        ''' <returns>Der normalisierte Winkel.</returns>
        Private Shared Function NormalizeGradientAngle(value As Single) As Single
            Dim normalizedValue As Single = value Mod 360.0F
            If normalizedValue < 0.0F Then normalizedValue += 360.0F
            Return normalizedValue
        End Function

        ''' <summary>Begrenzt eine normalisierte Verlaufskoordinate auf den zulässigen Bereich.</summary>
        ''' <param name="value">Die zu begrenzende Koordinate.</param>
        ''' <returns>Eine Koordinate zwischen 0 und 1.</returns>
        Private Shared Function ClampNormalized(value As Single) As Single
            Return Math.Max(0.0F, Math.Min(1.0F, value))
        End Function

        ''' <summary>Merkt eine Neuzeichnung während einer Aktualisierung vor oder invalidiert den transparenten Bereich einschließlich des übergeordneten Hintergrunds.</summary>
        Private Sub RequestRepaint()
            If Me._updateDepth > 0 Then
                Me._updatePending = True
                Return
            End If
            If Me.Parent IsNot Nothing AndAlso Me.IsHandleCreated Then
                ' WS_EX_TRANSPARENT benötigt ein erneutes Zeichnen der darunterliegenden Steuerelemente.
                Me.Parent.Invalidate(Me.Bounds, True)
            Else
                Me.Invalidate()
            End If
        End Sub

        ''' <summary>Initialisiert die Standardwerte des Steuerelements.</summary>
        Private Sub InitializeDefaults()
            Me._ShapeModus = ShapeModes.HorizontalLine ' Standardform: horizontale Linie
            Me._DiagonalLineModus = DiagonalLineModes.TopLeftToBottomRight ' Standardrichtung der diagonalen Linie
            Me._PolygonPointCount = 6 ' Standardanzahl der Polygonecken
            Me._CornerRadius = 8.0F ' Standardradius für abgerundete Rechtecke
            Me._ArrowDirection = ArrowDirections.Right ' Standardrichtung der Pfeilspitze
            Me._ArrowHeadRatio = 0.35F ' Standardanteil der Pfeilspitze
            Me._StarPointCount = 5 ' Standardanzahl der Sternzacken
            Me._StarInnerRadiusRatio = 0.5F ' Standardverhältnis des inneren Sternradius
            Me._LineColor = Color.Black ' Standardfarbe für Linien und Rahmen
            Me._LineWidth = 2 ' Standard-Linienbreite in Pixeln
            Me._FillColor = Color.Transparent ' Standardfüllung für gefüllte Formen
            Me._FillMode = FillModes.Solid ' Standardmäßig gleichmäßige Volltonfüllung
            Me._GradientColor = Color.Transparent ' Standardfarbe am Ende eines Verlaufs
            Me._GradientAngle = 0.0F ' Standardmäßig horizontaler Verlauf
            Me._GradientCenter = New PointF(0.5F, 0.5F) ' Standardmäßig zentrierter radialer Verlauf
            Me._GradientRadius = 0.5F ' Standardradius relativ zur Füllfläche
            Me._DashStyle = DashStyle.Solid ' Standardmäßig durchgehende Konturen
            Me._DashPattern = Nothing ' Kein benutzerdefiniertes Muster
            Me._DashOffset = 0.0F ' Muster beginnt am Anfang der Kontur
        End Sub

        ''' <summary>Initialisiert die Zeichenstile des Steuerelements.</summary>
        Private Sub InitializeStyles()

            Me.SetStyle(ControlStyles.Opaque, True) ' Steuerung übernimmt die komplette Hintergrund-/Vordergrunddarstellung
            Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, False) ' Kein DoubleBuffer wegen Transparenzverhalten (WS_EX_TRANSPARENT)

        End Sub

        ''' <summary>Zeichnet die aktuell gewählte Form anhand der gesetzten Eigenschaften.</summary>
        ''' <param name="e">Enthält die Grafikoberfläche und Zustandsinformationen für den Zeichenvorgang.</param>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)

            MyBase.OnPaint(e)
            Dim g As Graphics = e.Graphics ' Zeichenoberfläche des Steuerelements

            ' Maße bleiben bei kleinen Controls auf null begrenzt und werden zwischen Repaints wiederverwendet.
            Me.EnsureGeometry()
            Me.EnsureDrawingResources()

            Dim pen As Pen = Me._cachedPen ' Für Linien und Umrandungen
            Dim brush As Brush = Me._cachedBrush ' Für gefüllte Formen

            ' Diagonalen, Ellipsen und komplexe Pfade werden geglättet; der Grafikzustand gehört dem Aufrufer.
            Dim graphicsState As Drawing2D.GraphicsState = g.Save()

			Try

				g.SmoothingMode = If(Me._ShapeModus = ShapeModes.DiagonalLine OrElse Me._ShapeModus = ShapeModes.Ellipse OrElse Me._ShapeModus = ShapeModes.FilledEllipse OrElse Me.IsComplexShape(), Drawing2D.SmoothingMode.AntiAlias, Drawing2D.SmoothingMode.None)
				g.PixelOffsetMode = Drawing2D.PixelOffsetMode.Default

				Select Case Me._ShapeModus

					Case ShapeModes.HorizontalLine  ' horizontale Linie zeichnen (mittig im Rahmen des Controls)
						g.DrawLine(pen, 0, Me._center.Y, Me._diagonalEnd.X, Me._center.Y)

					Case ShapeModes.VerticalLine ' vertikale Linie zeichnen (mittig im Rahmen des Controls)
						g.DrawLine(pen, Me._center.X, 0, Me._center.X, Me._diagonalEnd.Y)

					Case ShapeModes.DiagonalLine ' diagonale Linie zeichnen

						Select Case Me._DiagonalLineModus ' konkrete Richtung der Diagonale auswerten
							Case DiagonalLineModes.BottomLeftToTopRight
								g.DrawLine(pen, 0, Me._diagonalEnd.Y, Me._diagonalEnd.X, 0)

							Case DiagonalLineModes.TopLeftToBottomRight   ' von links oben nach rechts unten
								g.DrawLine(pen, 0, 0, Me._diagonalEnd.X, Me._diagonalEnd.Y)

						End Select

					Case ShapeModes.Rectangle ' einfaches Rechteck zeichnen
						g.DrawRectangle(pen, Me._outlineBounds.X, Me._outlineBounds.Y, Me._outlineBounds.Width, Me._outlineBounds.Height)

                    Case ShapeModes.FilledRectangle  ' einfaches Rechteck zeichnen und ausfüllen
                        g.FillRectangle(brush, Me._fillBounds)
                        g.DrawRectangle(pen, Me._outlineBounds.X, Me._outlineBounds.Y, Me._outlineBounds.Width, Me._outlineBounds.Height)

                    Case ShapeModes.Ellipse ' einfache Ellipse zeichnen
                        g.DrawEllipse(pen, Me._outlineBounds)

                    Case ShapeModes.FilledEllipse ' einfache Ellipse zeichnen und ausfüllen
                        g.FillEllipse(brush, Me._fillBounds)
                        g.DrawEllipse(pen, Me._outlineBounds)

                    Case ShapeModes.Polygon, ShapeModes.RoundedRectangle, ShapeModes.Arrow, ShapeModes.Star
						If Me._complexPath IsNot Nothing Then g.DrawPath(pen, Me._complexPath)

					Case ShapeModes.FilledPolygon, ShapeModes.FilledRoundedRectangle, ShapeModes.FilledArrow, ShapeModes.FilledStar
						If Me._complexPath IsNot Nothing Then
							g.FillPath(brush, Me._complexPath)
							g.DrawPath(pen, Me._complexPath)
						End If

				End Select

			Finally

				g.Restore(graphicsState)

			End Try

		End Sub

        ''' <summary>Gibt an, ob der aktuelle Modus einen gecachten GraphicsPath verwendet.</summary>
        ''' <returns>True für Polygon, abgerundetes Rechteck, Pfeil oder Stern einschließlich gefüllter Varianten; andernfalls False.</returns>
        Private Function IsComplexShape() As Boolean
            Return Me._ShapeModus >= ShapeModes.Polygon
        End Function

        ''' <summary>Legt spezielle Parameter für das ShapeControl fest.</summary>
        ''' <remarks><para>Das Setzen von <c>WS_EX_TRANSPARENT</c> sorgt dafür, dass der Hintergrund des Eltern-Steuerelements durchscheint.</para><para>Weitere Informationen: <see href="https://stackoverflow.com/questions/511320/transparent-control-backgrounds-on-a-vb-net-gradient-filled-form"/> und <see href="https://learn.microsoft.com/de-de/windows/win32/winmsg/extended-window-styles"/>.</para></remarks>
        ''' <value>Ein <see cref="CreateParams"/> Objekt mit erweiterten Stil-Flags.</value>
        Protected Overrides ReadOnly Property CreateParams() As CreateParams
            Get
                Dim cp As CreateParams = MyBase.CreateParams
                ' Aktiviert den erweiterten Fenstilstil WS_EX_TRANSPARENT.
                cp.ExStyle = cp.ExStyle Or &H20
                Return cp
            End Get
        End Property

#End Region

#Region "Enumerationen"

        ''' <summary>Legt fest, welche Form vom <see cref="Shape"/>-Steuerelement dargestellt wird.</summary>
		Public Enum ShapeModes

			''' <summary>Zeichnet eine horizontale Linie in der vertikalen Mitte des Steuerelements.</summary>
			''' <remarks>Die Linie verläuft von der linken Kante des Steuerelements zur rechten Kante.</remarks>
			HorizontalLine = 0

			''' <summary>Zeichnet eine vertikale Linie in der horizontalen Mitte des Steuerelements.</summary>
			''' <remarks>Die Linie verläuft von der oberen Kante des Steuerelements zur unteren Kante.</remarks>
			VerticalLine = 1

			''' <summary>Zeichnet eine diagonale Linie entsprechend dem Wert von <see cref="DiagonalLineModes"/>.</summary>
            ''' <remarks>Die Richtung der Linie wird über die Eigenschaft <see cref="Shape.DiagonalLineModus"/> festgelegt.</remarks>
			DiagonalLine = 2

			''' <summary>Zeichnet ein nicht gefülltes Rechteck.</summary>
			''' <remarks>Das Rechteck wird nur mit einem Rahmen gezeichnet, der Innenbereich bleibt transparent.</remarks>
			Rectangle = 3

			''' <summary>Zeichnet ein Rechteck und füllt dessen Innenbereich.</summary>
            ''' <remarks>Der Innenbereich wird entsprechend <see cref="Shape.FillMode"/> gefüllt und mit einem Rahmen gezeichnet.</remarks>
			FilledRectangle = 4

			''' <summary>Zeichnet eine nicht gefüllte Ellipse (bei gleichen Seitenlängen ein Kreis).</summary>
			''' <remarks>Die Ellipse wird nur mit einem Rahmen gezeichnet, der Innenbereich bleibt transparent.</remarks>
			Ellipse = 5

			''' <summary>Zeichnet eine Ellipse und füllt deren Innenbereich (bei gleichen Seitenlängen ein Kreis).</summary>
            ''' <remarks>Der Innenbereich wird entsprechend <see cref="Shape.FillMode"/> gefüllt und mit einem Rahmen gezeichnet.</remarks>
			FilledEllipse = 6

			''' <summary>Zeichnet ein nicht gefülltes reguläres Polygon.</summary>
            ''' <remarks>Der Innenbereich bleibt transparent. Die Anzahl der Ecken legt <see cref="Shape.PolygonPointCount"/> fest.</remarks>
			Polygon = 7

			''' <summary>Zeichnet ein reguläres Polygon und füllt dessen Innenbereich.</summary>
            ''' <remarks>Der Innenbereich wird entsprechend <see cref="Shape.FillMode"/> gefüllt; <see cref="Shape.PolygonPointCount"/> legt die Anzahl der Ecken fest.</remarks>
			FilledPolygon = 8

            ''' <summary>Zeichnet ein nicht gefülltes Rechteck mit abgerundeten Ecken.</summary>
            ''' <remarks>Der Innenbereich bleibt transparent. Die Rundung der Ecken legt <see cref="Shape.CornerRadius"/> fest.</remarks>
			RoundedRectangle = 9

			''' <summary>Zeichnet ein abgerundetes Rechteck und füllt dessen Innenbereich.</summary>
            ''' <remarks>Der Innenbereich wird entsprechend <see cref="Shape.FillMode"/> gefüllt; <see cref="Shape.CornerRadius"/> legt die Rundung fest.</remarks>
			FilledRoundedRectangle = 10

            ''' <summary>Zeichnet einen nicht gefüllten Pfeil in der festgelegten Richtung.</summary>
            ''' <remarks>Der Innenbereich bleibt transparent. Die Richtung legt <see cref="Shape.ArrowDirection"/> fest.</remarks>
			Arrow = 11

			''' <summary>Zeichnet einen Pfeil in der festgelegten Richtung und füllt dessen Innenbereich.</summary>
            ''' <remarks>Der Innenbereich wird entsprechend <see cref="Shape.FillMode"/> gefüllt; <see cref="Shape.ArrowDirection"/> legt die Richtung fest.</remarks>
			FilledArrow = 12

            ''' <summary>Zeichnet einen nicht gefüllten Stern.</summary>
            ''' <remarks>Der Innenbereich bleibt transparent. Die Anzahl der Spitzen legt <see cref="Shape.StarPointCount"/> fest.</remarks>
			Star = 13

            ''' <summary>Zeichnet einen Stern und füllt dessen Innenbereich.</summary>
            ''' <remarks>Der Innenbereich wird entsprechend <see cref="Shape.FillMode"/> gefüllt; <see cref="Shape.StarPointCount"/> legt die Anzahl der Spitzen fest.</remarks>
			FilledStar = 14

		End Enum

		''' <summary>Legt fest, wie der Innenbereich einer gefüllten Form dargestellt wird.</summary>
		Public Enum FillModes

			''' <summary>Füllt den Innenbereich gleichmäßig mit <see cref="Shape.FillColor"/>.</summary>
			Solid = 0

			''' <summary>Füllt den Innenbereich mit einem linearen Verlauf zwischen <see cref="Shape.FillColor"/> und <see cref="Shape.GradientColor"/>.</summary>
			LinearGradient = 1

			''' <summary>Füllt den Innenbereich mit einem radialen Verlauf um den konfigurierten Mittelpunkt.</summary>
			RadialGradient = 2

		End Enum

        ''' <summary>Legt fest, in welcher Richtung eine diagonale Linie gezeichnet wird.</summary>
		Public Enum DiagonalLineModes

            ''' <summary>Zeichnet die diagonale Linie von links oben nach rechts unten.</summary>
            ''' <remarks>Die Linie verläuft von der oberen linken Ecke des Steuerelements zur unteren rechten Ecke.</remarks>
			TopLeftToBottomRight = 0

            ''' <summary>Zeichnet die diagonale Linie von links unten nach rechts oben.</summary>
            ''' <remarks>Die Linie verläuft von der unteren linken Ecke des Steuerelements zur oberen rechten Ecke.</remarks>
			BottomLeftToTopRight = 1

		End Enum

		''' <summary>Legt die Ausrichtung eines Pfeils im Shape-Steuerelement fest.</summary>
		Public Enum ArrowDirections

			''' <summary>Richtet die Pfeilspitze nach oben aus.</summary>
			Up = 0

			''' <summary>Richtet die Pfeilspitze nach rechts aus.</summary>
			Right = 1

			''' <summary>Richtet die Pfeilspitze nach unten aus.</summary>
			Down = 2

			''' <summary>Richtet die Pfeilspitze nach links aus.</summary>
			Left = 3

		End Enum

#End Region

	End Class

End Namespace
