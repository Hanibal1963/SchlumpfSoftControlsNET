' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabel.vb
' Author: Andreas Sauer
' Datum: 05.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Design
Imports System.Text
Imports System.Windows.Forms

Namespace TransparentLabelControl

    ''' <summary>Zeigt Text mit transparentem Hintergrund an und verwendet angepasste Fenster- und Zeichenstile.</summary>
    <Description("Ein Steuerelement zum Anzeigen eines Textes mit durchscheinendem Hintergrund.")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(TransparentLabel), "TransparentLabelControl.TransparentLabel.bmp")>
    <Designer(GetType(TransparentLabelDesigner))>
    Public Class TransparentLabel

        Inherits Control

        ''' <summary>Erweiterter Fensterstil, der die Zeichenreihenfolge gegenüber gleichgeordneten Fenstern beeinflusst.</summary>
        Private Const WS_EX_TRANSPARENT As Int32 = &H20

#Region "Variablen"

        ''' <summary>Speichert die Ausrichtung des Texts im verfügbaren Bereich.</summary>
        Private _textAlign As ContentAlignment = ContentAlignment.TopLeft

        ''' <summary>Gibt an, ob überlaufender Text gekürzt wird.</summary>
        Private _autoEllipsis As Boolean

		''' <summary>Speichert den Drehwinkel für den Textinhalt.</summary>
        Private _rotation As TransparentLabelRotation

        ''' <summary>Speichert die Schattenfarbe.</summary>
        Private _shadowColor As Color = Color.Transparent

        ''' <summary>Speichert den Schattenversatz in Pixeln.</summary>
        Private _shadowOffset As Point

        ''' <summary>Speichert die Outlinefarbe.</summary>
        Private _outlineColor As Color = Color.Transparent

        ''' <summary>Speichert die Outlinebreite in Pixeln.</summary>
        Private _outlineWidth As Single

        ''' <summary>Speichert den Modus für die adaptive Vordergrundfarbe.</summary>
        Private _adaptiveColorMode As TransparentLabelAdaptiveColorMode

        ''' <summary>Speichert den optionalen Modus zur automatischen Anpassung des Textlayouts.</summary>
        Private _autoFitMode As AutoFitMode

        ''' <summary>Gibt an, ob Tastaturkürzel im Text ausgewertet werden.</summary>
        Private _useMnemonic As Boolean = True

        ''' <summary>Verwaltet bei Bedarf den Hinweis auf gekürzten Text.</summary>
        Private _ellipsisToolTip As ToolTip

#End Region

#Region "Öffentliche Methoden"

        ''' <summary>Initialisiert eine neue Instanz der <see cref="TransparentLabel"/>-Klasse mit transparentem Hintergrund.</summary>
        Public Sub New()

            ' Die Stil-Einstellungen werden bei der Konstruktion für die transparente Darstellung gesetzt.
            Me.Segments = New TransparentLabelSegmentCollection(AddressOf Me.SegmentsChanged)
            Me.Name = NameOf(TransparentLabel)
            Me.InitializeStyles()
            Me.BackColor = Color.Transparent
            Me.TabStop = False
            Me.AccessibleRole = AccessibleRole.StaticText

        End Sub

#End Region

#Region "Eigenschaften"

        ''' <summary>Ruft den Modus zur Ermittlung einer kontrastreichen Textfarbe ab oder legt ihn fest.</summary>
        ''' <value>Der adaptive Farbmodus; standardmäßig wird ForeColor unverändert verwendet.</value>
        ''' <exception cref="InvalidEnumArgumentException">Der Wert ist kein definierter Farbmodus.</exception>
        <Browsable(True)>
        <Description("Ruft den Modus zur Ermittlung einer kontrastreichen Textfarbe ab oder legt ihn fest.")>
        <DefaultValue(TransparentLabelAdaptiveColorMode.None)>
        Public Property AdaptiveColorMode As TransparentLabelAdaptiveColorMode
            Get
                Return Me._adaptiveColorMode
            End Get
            Set(value As TransparentLabelAdaptiveColorMode)
                If Not [Enum].IsDefined(value) Then Throw New InvalidEnumArgumentException(NameOf(value), CInt(value), GetType(TransparentLabelAdaptiveColorMode))
                If Me._adaptiveColorMode = value Then Return
                Me._adaptiveColorMode = value
                Me.Invalidate()
            End Set
        End Property

        ''' <summary>Ruft die optionale Schattenfarbe ab oder legt sie fest.</summary>
        ''' <value>Eine transparente Farbe deaktiviert den Schatten.</value>
        <Browsable(True)>
        <Description("Ruft die optionale Schattenfarbe ab oder legt sie fest.")>
        <DefaultValue(GetType(Color), "Transparent")>
        Public Property ShadowColor As Color
            Get
                Return Me._shadowColor
            End Get
            Set(value As Color)
                If Me._shadowColor = value Then Return
                Me._shadowColor = value
                Me.Invalidate()
            End Set
        End Property

        ''' <summary>Ruft den Schattenversatz ab oder legt ihn fest.</summary>
        ''' <value>Der Versatz relativ zur Textposition in Pixeln.</value>
        <Browsable(True)>
        <Description("Ruft den Schattenversatz ab oder legt ihn fest.")>
        <DefaultValue(GetType(Point), "0, 0")>
        Public Property ShadowOffset As Point
            Get
                Return Me._shadowOffset
            End Get
            Set(value As Point)
                If Me._shadowOffset = value Then Return
                Me._shadowOffset = value
                Me.Invalidate()
            End Set
        End Property

        ''' <summary>Ruft die optionale Outlinefarbe ab oder legt sie fest.</summary>
        ''' <value>Eine transparente Farbe deaktiviert die Outline.</value>
        <Browsable(True)>
        <Description("Ruft die optionale Outlinefarbe ab oder legt sie fest.")>
        <DefaultValue(GetType(Color), "Transparent")>
        Public Property OutlineColor As Color
            Get
                Return Me._outlineColor
            End Get
            Set(value As Color)
                If Me._outlineColor = value Then Return
                Me._outlineColor = value
                Me.Invalidate()
            End Set
        End Property

        ''' <summary>Ruft die Outlinebreite ab oder legt sie fest.</summary>
        ''' <value>Eine Breite von 0 bis 8 Pixeln; 0 deaktiviert die Outline.</value>
        ''' <exception cref="ArgumentOutOfRangeException">Die Breite liegt außerhalb des gültigen Bereichs.</exception>
        <Browsable(True)>
        <Description("Ruft die Outlinebreite ab oder legt sie fest.")>
        <DefaultValue(0.0F)>
        Public Property OutlineWidth As Single
            Get
                Return Me._outlineWidth
            End Get
            Set(value As Single)
                If Single.IsNaN(value) OrElse Single.IsInfinity(value) OrElse value < 0.0F OrElse value > 8.0F Then Throw New ArgumentOutOfRangeException(NameOf(value))
                If Me._outlineWidth = value Then Return
                Me._outlineWidth = value
                Me.Invalidate()
            End Set
        End Property

		''' <summary>Ruft den Drehwinkel des Texts ab oder legt ihn fest.</summary>
        ''' <value>Ein unterstützter Winkel von 0, 90, 180 oder 270 Grad.</value>
        ''' <exception cref="InvalidEnumArgumentException">Der Wert ist kein unterstützter Drehwinkel.</exception>
        <Browsable(True)>
		<Description("Ruft den Drehwinkel des Texts ab oder legt ihn fest.")>
        <DefaultValue(TransparentLabelRotation.None)>
        Public Property Rotation As TransparentLabelRotation
            Get
                Return Me._rotation
            End Get
            Set(value As TransparentLabelRotation)
                If Not [Enum].IsDefined(value) Then Throw New InvalidEnumArgumentException(NameOf(value), CInt(value), GetType(TransparentLabelRotation))
                If Me._rotation = value Then Return
                Me._rotation = value
                Me.UpdateContentLayout()
            End Set
        End Property

        ''' <summary>
        ''' Ruft den opt-in-Modus zur Anpassung des Texts an den verfügbaren Inhaltsbereich ab oder legt ihn fest.
        ''' </summary>
        ''' <value>Der Anpassungsmodus; standardmäßig <see cref="AutoFitMode.None"/>.</value>
        ''' <exception cref="InvalidEnumArgumentException">Der Wert ist kein definierter Anpassungsmodus.</exception>
        <Browsable(True)>
        <Description("Ruft den opt-in-Modus zur Anpassung des Texts an den verfügbaren Inhaltsbereich ab oder legt ihn fest.")>
        <DefaultValue(AutoFitMode.None)>
        Public Property AutoFitMode As AutoFitMode
            Get
                Return Me._autoFitMode
            End Get
            Set(value As AutoFitMode)
                If Not [Enum].IsDefined(value) Then Throw New InvalidEnumArgumentException(NameOf(value), CInt(value), GetType(AutoFitMode))
                If Me._autoFitMode = value Then Return
                Me._autoFitMode = value
                Me.UpdateContentLayout()
            End Set
        End Property

        ''' <summary>Ruft die Ausrichtung des Texts ab oder legt sie fest.</summary>
        ''' <value>Die horizontale und vertikale Ausrichtung im Inhaltsbereich.</value>
        <Browsable(True)>
        <Description("Ruft die Ausrichtung des Texts ab oder legt sie fest.")>
        <DefaultValue(ContentAlignment.TopLeft)>
        Public Property TextAlign As ContentAlignment
            Get
                Return Me._textAlign
            End Get
            Set(value As ContentAlignment)
                If Not [Enum].IsDefined(value) Then Throw New InvalidEnumArgumentException(NameOf(value), CInt(value), GetType(ContentAlignment))
                If Me._textAlign = value Then Return
                Me._textAlign = value
                Me.Invalidate()
            End Set
        End Property

        ''' <summary>Ruft ab oder legt fest, ob überlaufender Text mit einem Auslassungszeichen gekürzt wird.</summary>
        ''' <value>True für eine Kürzung bei begrenzter Größe.</value>	
        <Browsable(True)>
        <Description("Ruft ab oder legt fest, ob überlaufender Text mit einem Auslassungszeichen gekürzt wird.")>
        <DefaultValue(False)>
        Public Property AutoEllipsis As Boolean
            Get
                Return Me._autoEllipsis
            End Get
            Set(value As Boolean)
                If Me._autoEllipsis = value Then Return
                Me._autoEllipsis = value
                Me.RefreshEllipsisToolTip()
                Me.Invalidate()
            End Set
        End Property

        ''' <summary>Ruft ab oder legt fest, ob Und-Zeichen Tastaturkürzel markieren.</summary>
        ''' <value>True, wenn Mnemonic-Markierungen ausgewertet werden.</value>	   
        <Browsable(True)>
        <Description("Ruft ab oder legt fest, ob Und-Zeichen Tastaturkürzel markieren.")>
        <DefaultValue(True)>
        Public Property UseMnemonic As Boolean
            Get
                Return Me._useMnemonic
            End Get
            Set(value As Boolean)
                If Me._useMnemonic = value Then Return
                Me._useMnemonic = value
                Me.UpdateContentLayout()
            End Set
        End Property

		''' <summary>Ruft den formatierten Text ab oder öffnet im Designer den textorientierten Editor.</summary>
		''' <value>Der Klartext des Controls; Formatierungen werden intern als Segmente verwaltet.</value>
		<Browsable(True)>
		<Description("Ruft den formatierten Text ab oder öffnet im Designer den textorientierten Editor.")>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
        <Editor(GetType(TransparentLabelFormattedTextEditor), GetType(UITypeEditor))>
		Public ReadOnly Property FormatedText As String
			Get
				Return MyBase.Text
			End Get
		End Property

		''' <summary>Stellt die intern verwalteten Textsegmente für Rendering und Designer-Serialisierung bereit.</summary>
		''' <value>Die formatierte Segmentsammlung; sie wird im Eigenschaftenfenster nicht angezeigt.</value>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		<Description("Interne Textsegmente des Controls.")>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
		Public ReadOnly Property Segments As TransparentLabelSegmentCollection

		''' <summary>Stellt den internen Klartextspiegel für die Basisklasse und die Windows-Forms-Infrastruktur bereit.</summary>
		''' <value>Der aus den Segmenten gebildete Klartext oder ein unformatierter Text.</value>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		<Description("Interner Klartextspiegel; verwenden Sie FormatedText für Textänderungen.")>
		Public Overrides Property Text As String
			Get
				Return MyBase.Text
			End Get
			Set(value As String)
				If Me.Segments IsNot Nothing AndAlso Me.Segments.Count > 0 Then Return
				MyBase.Text = value
			End Set
		End Property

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

#End Region

#Region "Interne Methoden"

		''' <summary>Ermittelt die bevorzugte Größe mit demselben Textlayout wie beim Zeichnen.</summary>
		''' <param name="proposedSize">Optionale Begrenzung in Pixeln; null bezeichnet eine unbegrenzte Dimension.</param>
		''' <returns>Die benötigte Größe einschließlich Innenabstand.</returns>
		Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
			Dim scale As Single = Me.DeviceDpi / 96.0F
			Dim width As Single = If(proposedSize.Width > 0, CSng(Math.Max(1, proposedSize.Width - Me.Padding.Horizontal)) / scale, 100000.0F)
			Using layout As TransparentLabelDirectWriteTextLayout = Me.CreateTextLayout(width, 100000.0F, False)
				Dim metrics As TransparentLabelDirectWriteTextMetrics = layout.GetMetrics()
				Dim result As New Size(CInt(Math.Ceiling(metrics.WidthIncludingTrailingWhitespace * scale)) + Me.Padding.Horizontal, CInt(Math.Ceiling(metrics.Height * scale)) + Me.Padding.Vertical)
				If Me.Rotation = TransparentLabelRotation.QuarterTurn OrElse Me.Rotation = TransparentLabelRotation.ThreeQuarterTurn Then result = New Size(result.Height, result.Width)
				Return result
			End Using
		End Function

		''' <summary>Zeichnet Text und Segmente und benachrichtigt anschließend die Paint-Abonnenten.</summary>
		''' <param name="e">Zeichenoberfläche und Clipping des Controls.</param>
		Protected Overrides Sub OnPaint(e As PaintEventArgs)
			Dim bounds As New Rectangle(Me.Padding.Left, Me.Padding.Top, Math.Max(0, Me.ClientSize.Width - Me.Padding.Horizontal), Math.Max(0, Me.ClientSize.Height - Me.Padding.Vertical))
			If bounds.Width > 0 AndAlso bounds.Height > 0 Then
					Dim scaleX As Single = e.Graphics.DpiX / 96.0F
					Dim scaleY As Single = e.Graphics.DpiY / 96.0F
					Dim ellipsis As Boolean = (Me.AutoEllipsis OrElse Me.AutoFitMode = AutoFitMode.Ellipsis) AndAlso Not Me.AutoSize
				Using layout As TransparentLabelDirectWriteTextLayout = Me.CreateTextLayout(bounds.Width / scaleX, bounds.Height / scaleY, ellipsis)
					If Me.Rotation = TransparentLabelRotation.None Then
						TransparentLabelDirect2DTextRenderer.Draw(e.Graphics, bounds, layout, Me.GetEffectiveTextColor(), Me._shadowColor, Me._shadowOffset, Me._outlineColor, Me._outlineWidth)
					Else
						Using bitmap As New Bitmap(Me.ClientSize.Width, Me.ClientSize.Height)
							bitmap.SetResolution(e.Graphics.DpiX, e.Graphics.DpiY)
							Using buffer As Graphics = Graphics.FromImage(bitmap)
								buffer.Clear(Color.Transparent)
								TransparentLabelDirect2DTextRenderer.Draw(buffer, bounds, layout, Me.GetEffectiveTextColor(), Me._shadowColor, Me._shadowOffset, Me._outlineColor, Me._outlineWidth)
							End Using
							Dim rotateType As RotateFlipType = If(Me.Rotation = TransparentLabelRotation.QuarterTurn, RotateFlipType.Rotate90FlipNone, If(Me.Rotation = TransparentLabelRotation.HalfTurn, RotateFlipType.Rotate180FlipNone, RotateFlipType.Rotate270FlipNone))
							bitmap.RotateFlip(rotateType)
							Dim x As Int32 = (Me.ClientSize.Width - bitmap.Width) \ 2
							Dim y As Int32 = (Me.ClientSize.Height - bitmap.Height) \ 2
							e.Graphics.DrawImageUnscaled(bitmap, x, y)
						End Using
					End If
				End Using
			End If
			MyBase.OnPaint(e)
		End Sub

		''' <summary>Ermittelt die für den Hauptpass verwendete Vordergrundfarbe ohne einen rekursiven Paint-Aufruf.</summary>
		''' <returns>Die explizite, deaktivierte oder adaptive Vordergrundfarbe.</returns>
		Private Function GetEffectiveTextColor() As Color
			If Not Me.Enabled Then Return SystemColors.GrayText
			If Me.AdaptiveColorMode = TransparentLabelAdaptiveColorMode.None OrElse Me.Parent Is Nothing Then Return Me.ForeColor
			Dim background As Color = Me.Parent.BackColor
			If background = Color.Transparent OrElse background = Color.Empty Then Return Me.ForeColor
			Dim luminance As Double = ((0.299 * background.R) + (0.587 * background.G) + (0.114 * background.B)) / 255.0
			Return If(luminance >= 0.5, Color.Black, Color.White)
		End Function

		''' <summary>Erstellt das gemeinsame Layout für Messung und Darstellung des aktuellen Texts.</summary>
		''' <param name="width">Breite in geräteunabhängigen Pixeln.</param>
		''' <param name="height">Höhe in geräteunabhängigen Pixeln.</param>
		''' <param name="ellipsis">Aktiviert die Kürzung bei Platzmangel.</param>
		''' <returns>Das nach Gebrauch freizugebende Textlayout.</returns>
		Private Function CreateTextLayout(width As Single, height As Single, ellipsis As Boolean, Optional skipScale As Boolean = False, Optional fontSizeOverride As Single = 0.0F) As TransparentLabelDirectWriteTextLayout
			Dim mapped As New TransparentLabelMnemonicText(Me.Text, Me.UseMnemonic)
			Dim rtl As Boolean = Me.RightToLeft = RightToLeft.Yes
			Dim fontSize As Single = If(fontSizeOverride > 0.0F, fontSizeOverride, Me.Font.SizeInPoints * 96.0F / 72.0F)
			If Me.AutoFitMode = AutoFitMode.ScaleToBounds AndAlso Not skipScale Then fontSize = Me.FindScaleToBoundsFontSize(width, height, ellipsis)
			Dim wrap As Boolean = Me.AutoFitMode = AutoFitMode.Wrap OrElse Me.AutoFitMode = AutoFitMode.ScaleToBounds
			Dim layout As TransparentLabelDirectWriteTextLayout = TransparentLabelDirectWriteTextLayout.Create(mapped.Text, Me.Font.FontFamily.Name, fontSize, width, height, rtl, wrap, ellipsis)
			Try
				Dim horizontal As Int32 = If(Me.TextAlign = ContentAlignment.TopCenter OrElse Me.TextAlign = ContentAlignment.MiddleCenter OrElse Me.TextAlign = ContentAlignment.BottomCenter, 2, If(Me.TextAlign = ContentAlignment.TopRight OrElse Me.TextAlign = ContentAlignment.MiddleRight OrElse Me.TextAlign = ContentAlignment.BottomRight, 1, 0))
				If rtl AndAlso horizontal <> 2 Then horizontal = 1 - horizontal
				Dim vertical As Int32 = If(Me.TextAlign = ContentAlignment.MiddleLeft OrElse Me.TextAlign = ContentAlignment.MiddleCenter OrElse Me.TextAlign = ContentAlignment.MiddleRight, 2, If(Me.TextAlign = ContentAlignment.BottomLeft OrElse Me.TextAlign = ContentAlignment.BottomCenter OrElse Me.TextAlign = ContentAlignment.BottomRight, 1, 0))
				layout.SetAlignment(horizontal, vertical)
				If Me.Segments Is Nothing OrElse Me.Segments.Count = 0 Then
					layout.SetStyle(0, mapped.Text.Length, Me.Font.Style)
				Else
					Dim position As Int32 = 0
					For Each segment As TransparentLabelSegment In Me.Segments
						Dim start As Int32 = mapped.MapPosition(position)
						position += segment.Text.Length
						Dim length As Int32 = mapped.MapPosition(position) - start
						layout.SetStyle(start, length, If(segment.Style, Me.Font.Style))
						If Me.Enabled Then layout.SetColor(start, length, segment.ForeColor)
					Next
				End If
				If Me.ShowKeyboardCues Then
					For Each position As Int32 In mapped.Mnemonics
						Dim length As Int32 = If(Char.IsHighSurrogate(mapped.Text(position)) AndAlso position + 1 < mapped.Text.Length AndAlso Char.IsLowSurrogate(mapped.Text(position + 1)), 2, 1)
						layout.SetMnemonicUnderline(position, length)
					Next
				End If
				Return layout
			Catch
				layout.Dispose()
				Throw
			End Try
		End Function

		''' <summary>Ermittelt per binärer Suche die größte DirectWrite-Schriftgröße, die in den Bereich passt.</summary>
		''' <param name="width">Breite des Inhaltsbereichs in geräteunabhängigen Pixeln.</param>
		''' <param name="height">Höhe des Inhaltsbereichs in geräteunabhängigen Pixeln.</param>
		''' <param name="ellipsis">Gibt an, ob bei der Messung gekürzt werden darf.</param>
		''' <returns>Die passende Schriftgröße in geräteunabhängigen Pixeln.</returns>
		Private Function FindScaleToBoundsFontSize(width As Single, height As Single, ellipsis As Boolean) As Single
			Dim lower As Single = 6.0F
			Dim upper As Single = Math.Max(lower, Me.Font.SizeInPoints * 96.0F / 72.0F)
			For index As Int32 = 0 To 7
				Dim candidate As Single = (lower + upper) / 2.0F
				Using candidateLayout As TransparentLabelDirectWriteTextLayout = Me.CreateTextLayout(width, height, ellipsis, True, candidate)
					Dim metrics As TransparentLabelDirectWriteTextMetrics = candidateLayout.GetMetrics()
					If metrics.Height <= height AndAlso metrics.WidthIncludingTrailingWhitespace <= width Then
						lower = candidate
					Else
						upper = candidate
					End If
				End Using
			Next
			Return lower
		End Function

		''' <summary>Aktualisiert die automatische Größe und fordert eine erneute Darstellung an.</summary>
		Private Sub UpdateContentLayout()
			If Me.AutoSize OrElse Me.AutoFitMode = AutoFitMode.AutoSize Then Me.Size = Me.GetPreferredSize(Size.Empty)
			Me.RefreshEllipsisToolTip()
			Me.Invalidate()
		End Sub

		''' <summary>Ermittelt den Tooltiptext für einen bei AutoEllipsis überlaufenden Text.</summary>
		''' <returns>Der sichtbare vollständige Text oder eine leere Zeichenfolge, wenn kein Tooltip benötigt wird.</returns>
		Friend Function GetEllipsisToolTipText() As String
			If (Not Me.AutoEllipsis AndAlso Me.AutoFitMode <> AutoFitMode.Ellipsis) OrElse Me.AutoSize OrElse Me.AutoFitMode = AutoFitMode.AutoSize OrElse Me.Text.Length = 0 Then Return String.Empty
			Dim width As Int32 = Math.Max(0, Me.ClientSize.Width - Me.Padding.Horizontal)
			Dim height As Int32 = Math.Max(0, Me.ClientSize.Height - Me.Padding.Vertical)
			Dim scale As Single = Me.DeviceDpi / 96.0F
			Using layout As TransparentLabelDirectWriteTextLayout = Me.CreateTextLayout(100000.0F, 100000.0F, True)
				Dim metrics As TransparentLabelDirectWriteTextMetrics = layout.GetMetrics()
				If metrics.WidthIncludingTrailingWhitespace * scale > width OrElse metrics.Height * scale > height Then
					Return New TransparentLabelMnemonicText(Me.Text, Me.UseMnemonic).Text
				End If
			End Using
			Return String.Empty
		End Function

		''' <summary>Aktualisiert einen bereits benötigten Tooltip nach Änderungen an Text oder Größe.</summary>
		Private Sub RefreshEllipsisToolTip()
			If Me._ellipsisToolTip IsNot Nothing Then Me._ellipsisToolTip.SetToolTip(Me, Me.GetEllipsisToolTipText())
		End Sub

		''' <summary>Ordnet den Tooltip beim Betreten des Controls bei Bedarf zu.</summary>
		''' <param name="e">Ereignisdaten der Mausbewegung.</param>
		Protected Overrides Sub OnMouseEnter(e As EventArgs)
			MyBase.OnMouseEnter(e)
			Dim tooltipText As String = Me.GetEllipsisToolTipText()
			If tooltipText.Length > 0 Then
				If Me._ellipsisToolTip Is Nothing Then Me._ellipsisToolTip = New ToolTip()
				Me._ellipsisToolTip.SetToolTip(Me, tooltipText)
			Else
				Me.RefreshEllipsisToolTip()
			End If
		End Sub

		''' <summary>Aktualisiert die Tooltipzuordnung bei geänderter Größe.</summary>
		''' <param name="e">Ereignisdaten der Größenänderung.</param>
		Protected Overrides Sub OnSizeChanged(e As EventArgs)
			MyBase.OnSizeChanged(e)
			Me.RefreshEllipsisToolTip()
			Me.Invalidate()
		End Sub

		''' <summary>Aktualisiert die Tooltipzuordnung bei geänderter automatischer Größe.</summary>
		''' <param name="e">Ereignisdaten der Änderung.</param>
		Protected Overrides Sub OnAutoSizeChanged(e As EventArgs)
			MyBase.OnAutoSizeChanged(e)
			Me.RefreshEllipsisToolTip()
		End Sub

		''' <summary>Gibt die verwaltete Tooltipkomponente beim Freigeben des Controls frei.</summary>
		''' <param name="disposing">True zum Freigeben verwalteter Ressourcen.</param>
		Protected Overrides Sub Dispose(disposing As Boolean)
			If disposing AndAlso Me._ellipsisToolTip IsNot Nothing Then
				Me._ellipsisToolTip.Dispose()
				Me._ellipsisToolTip = Nothing
			End If
			MyBase.Dispose(disposing)
		End Sub

		''' <summary>Aktualisiert das Layout nach einer Textänderung.</summary>
		''' <param name="e">Ereignisdaten der Textänderung.</param>
		Protected Overrides Sub OnTextChanged(e As EventArgs)
			MyBase.OnTextChanged(e)
			Me.UpdateContentLayout()
		End Sub

		''' <summary>Aktualisiert das Layout nach einer Schriftänderung.</summary>
		''' <param name="e">Ereignisdaten der Schriftänderung.</param>
		Protected Overrides Sub OnFontChanged(e As EventArgs)
			MyBase.OnFontChanged(e)
			Me.UpdateContentLayout()
		End Sub

		''' <summary>Aktualisiert das Layout nach einer Änderung des Innenabstands.</summary>
		''' <param name="e">Ereignisdaten der Änderung.</param>
		Protected Overrides Sub OnPaddingChanged(e As EventArgs)
			MyBase.OnPaddingChanged(e)
			Me.UpdateContentLayout()
		End Sub

		''' <summary>Übergibt ein erkanntes Tastaturkürzel an das nächste Control in der Tabulatorreihenfolge.</summary>
		''' <param name="charCode">Das zu prüfende Zeichen.</param>
		''' <returns>True, wenn das Tastaturkürzel verarbeitet wurde.</returns>
		Protected Overrides Function ProcessMnemonic(charCode As Char) As Boolean
			Return If(Me.UseMnemonic AndAlso Me.Enabled AndAlso Me.Visible AndAlso IsMnemonic(charCode, Me.Text) AndAlso Me.Parent IsNot Nothing,
				Me.Parent.SelectNextControl(Me, True, False, True, False),
				MyBase.ProcessMnemonic(charCode))
		End Function

		''' <summary>Verhindert die gleichzeitige Designer-Serialisierung von Klartext und Segmenten.</summary>
		''' <returns>True, wenn der Designer den Klartext serialisieren soll.</returns>
		Private Function ShouldSerializeText() As Boolean
			Return (Me.Segments Is Nothing OrElse Me.Segments.Count = 0) AndAlso Me.Text.Length > 0
		End Function

		''' <summary>Synchronisiert den Klartext nach Änderungen an Segmenten oder deren Reihenfolge.</summary>
		Private Sub SegmentsChanged()
			Dim textBuilder As New StringBuilder()
			For Each segment As TransparentLabelSegment In Me._segments
				Dim builder As StringBuilder = textBuilder.Append(segment.Text)
			Next
			' Der Basissetter erhält TextChanged und den Klartext für Barrierefreiheit, ohne Segmente zu löschen.
			MyBase.Text = textBuilder.ToString()
			Me.UpdateContentLayout()
		End Sub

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
