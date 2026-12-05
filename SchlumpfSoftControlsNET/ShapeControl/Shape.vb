' --------------------------------------------------------------------------------------------------------
' Datei: Shape.vb
' Author: Andreas Sauer
' Datum: 05.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Namespace ShapeControl

    ''' <summary>Steuerelement zum Darstellen von Linien, Rechtecken und Ellipsen (gefüllt oder ungefüllt).</summary>
    <Description("Steuerelement zum Darstellen von Linien, Rechtecken und Ellipsen (gefüllt oder ungefüllt).")>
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

        ''' <summary>Speichert die über <see cref="DiagonalLineModus"/> festgelegte Richtung diagonaler Linien; standardmäßig verläuft sie von links oben nach rechts unten.</summary>
        Private _DiagonalLineModus As DiagonalLineModes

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
        ''' <summary>Gespeicherte Endpunkte der beiden diagonalen Linien.</summary>
        Private _diagonalEnd As Point

        ''' <summary>Wiederverwendeter Zeichenstift; wird bei Farb- oder Breitenänderung ersetzt.</summary>
        Private _cachedPen As Pen

        ''' <summary>Wiederverwendeter Füllpinsel; wird bei Änderung der Füllfarbe ersetzt.</summary>
        Private _cachedBrush As SolidBrush

        ''' <summary>Farbe und Breite, für die der aktuelle Zeichenstift erstellt wurde.</summary>
        Private _penColor As Color

        ''' <summary>Linienbreite des zwischengespeicherten Zeichenstifts.</summary>
        Private _penWidth As Single

        ''' <summary>Füllfarbe, für die der zwischengespeicherte Pinsel erstellt wurde.</summary>
        Private _brushColor As Color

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
                Me.RequestRepaint()
            End Set
        End Property

        ''' <summary>Legt die Breite der Linie oder Rahmenlinie fest oder gibt diese zurück.</summary>
        ''' <value>Die Breite der Linie in Pixeln.</value>
        ''' <remarks>Zum Zeichnen wird eine endliche Breite auf ganze Pixel gerundet; der eingestellte Wert bleibt erhalten.</remarks>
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

        ''' <summary>Stellt die für die aktuellen Zeichenparameter passenden GDI-Objekte bereit.</summary>
        Private Sub EnsureDrawingResources()
            ' Neue Objekte werden zuerst erstellt, damit ein Fehler den bisherigen Cache nicht beschädigt.
            Dim pixelWidth As Single = Me.GetPixelLineWidth()
            If Me._cachedPen Is Nothing OrElse Me._penColor <> Me._LineColor OrElse Not Me._penWidth.Equals(pixelWidth) Then
                Dim newPen As New Pen(Me._LineColor, pixelWidth)
                If Me._cachedPen IsNot Nothing Then Me._cachedPen.Dispose()
                Me._cachedPen = newPen
                Me._penColor = Me._LineColor
                Me._penWidth = pixelWidth
            End If
            If Me._cachedBrush Is Nothing OrElse Me._brushColor <> Me._FillColor Then
                Dim newBrush As New SolidBrush(Me._FillColor)
                If Me._cachedBrush IsNot Nothing Then Me._cachedBrush.Dispose()
                Me._cachedBrush = newBrush
                Me._brushColor = Me._FillColor
            End If
        End Sub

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
            Me._geometrySize = Me.Size
            Me._geometryLineWidth = pixelWidth
            Me._geometryValid = True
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

        ''' <summary>Invalidiert den transparenten Bereich einschließlich des übergeordneten Hintergrunds.</summary>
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
            Me._LineColor = Color.Black ' Standardfarbe für Linien und Rahmen
            Me._LineWidth = 2 ' Standard-Linienbreite in Pixeln
            Me._FillColor = Color.Transparent ' Standardfüllung für gefüllte Formen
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

            Dim brush As SolidBrush = Me._cachedBrush ' Für gefüllte Formen

            ' Kantenglättung nur bei schrägen oder gekrümmten Konturen; der Grafikzustand gehört dem Aufrufer.
            Dim graphicsState As Drawing2D.GraphicsState = g.Save()
            Try
                g.SmoothingMode = If(Me._ShapeModus = ShapeModes.DiagonalLine OrElse Me._ShapeModus = ShapeModes.Ellipse OrElse Me._ShapeModus = ShapeModes.FilledEllipse, Drawing2D.SmoothingMode.AntiAlias, Drawing2D.SmoothingMode.None)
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
                        g.DrawRectangle(pen, Me._outlineBounds.X, Me._outlineBounds.Y, Me._outlineBounds.Width, Me._outlineBounds.Height)
                        g.FillRectangle(brush, Me._fillBounds)

                    Case ShapeModes.Ellipse ' einfache Ellipse zeichnen
                        g.DrawEllipse(pen, Me._outlineBounds)

                    Case ShapeModes.FilledEllipse ' einfache Ellipse zeichnen und ausfüllen
                        g.DrawEllipse(pen, Me._outlineBounds)
                        g.FillEllipse(brush, Me._fillBounds)

                End Select
            Finally
                g.Restore(graphicsState)
            End Try
        End Sub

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

    End Class

End Namespace
