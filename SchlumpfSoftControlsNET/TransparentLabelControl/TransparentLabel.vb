' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabel.vb
' Author: Andreas Sauer
' Datum: 05.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Drawing
Imports System.Text
Imports System.Windows.Forms

Namespace TransparentLabelControl

    ''' <summary>Zeigt Text mit transparentem Hintergrund an und verwendet angepasste Fenster- und Zeichenstile.</summary>
    <Description("Ein Steuerelement zum Anzeigen eines Textes mit durchscheinendem Hintergrund.")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(TransparentLabel), "TransparentLabelControl.TransparentLabel.bmp")>
    Public Class TransparentLabel

		Inherits Control

		''' <summary>Erweiterter Fensterstil, der die Zeichenreihenfolge gegenüber gleichgeordneten Fenstern beeinflusst.</summary>
		Private Const WS_EX_TRANSPARENT As Int32 = &H20

        ''' <summary>Unterdrückt die Textsynchronisierung beim Entfernen von Segmenten durch eine Textzuweisung.</summary>
        Private _suppressSegmentChanges As Boolean

        ''' <summary>Speichert die Ausrichtung des Texts im verfügbaren Bereich.</summary>
        Private _textAlign As ContentAlignment = ContentAlignment.TopLeft

        ''' <summary>Gibt an, ob überlaufender Text gekürzt wird.</summary>
        Private _autoEllipsis As Boolean

        ''' <summary>Gibt an, ob Tastaturkürzel im Text ausgewertet werden.</summary>
        Private _useMnemonic As Boolean = True

        ''' <summary>Speichert das vom Aufrufer verwaltete Bild für die Vordergrunddarstellung.</summary>
        Private _image As Image

        ''' <summary>Speichert die Ausrichtung des Vordergrundbilds.</summary>
        Private _imageAlign As ContentAlignment = ContentAlignment.MiddleCenter

        ''' <summary>Verwaltet bei Bedarf den Hinweis auf gekürzten Text.</summary>
        Private _ellipsisToolTip As ToolTip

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

        ''' <summary>Ruft das hinter dem Text dargestellte Bild ab oder legt es fest.</summary>
        ''' <value>Das Bild oder Nothing; die Lebensdauer des Bilds verwaltet der Aufrufer.</value>
        <DefaultValue(CType(Nothing, Object))>
        Public Property Image As Image
            Get
                Return Me._image
            End Get
            Set(value As Image)
                If Object.ReferenceEquals(Me._image, value) Then Return
                Me._image = value
                Me.UpdateContentLayout()
            End Set
        End Property

        ''' <summary>Ruft die Ausrichtung des Bilds im Inhaltsbereich ab oder legt sie fest.</summary>
        ''' <value>Die horizontale und vertikale Bildausrichtung.</value>
        ''' <exception cref="InvalidEnumArgumentException">Der Wert ist keine gültige Ausrichtung.</exception>
        <DefaultValue(ContentAlignment.MiddleCenter)>
        Public Property ImageAlign As ContentAlignment
            Get
                Return Me._imageAlign
            End Get
            Set(value As ContentAlignment)
                If Not [Enum].IsDefined(value) Then Throw New InvalidEnumArgumentException(NameOf(value), CInt(value), GetType(ContentAlignment))
                If Me._imageAlign = value Then Return
                Me._imageAlign = value
                Me.Invalidate()
            End Set
        End Property

        ''' <summary>Ruft die Ausrichtung des Texts ab oder legt sie fest.</summary>
        ''' <value>Die horizontale und vertikale Ausrichtung im Inhaltsbereich.</value>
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

        ''' <summary>Ruft die geordneten Textsegmente ab; Änderungen aktualisieren den Klartext des Controls.</summary>
        ''' <value>Die für den Designer und zur Laufzeit bearbeitbare Segmentsammlung.</value>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
        Public ReadOnly Property Segments As TransparentLabelSegmentCollection

        ''' <summary>Ruft den Klartext ab oder ersetzt ihn und entfernt dabei vorhandene Segmente.</summary>
        ''' <value>Der Text des Controls; bei Segmenten die Verkettung ihrer Texte.</value>
        Public Overrides Property Text As String
            Get
                Return MyBase.Text
            End Get
            Set(value As String)
                Dim hadSegments As Boolean = Me.Segments IsNot Nothing AndAlso Me.Segments.Count > 0
                If hadSegments Then
                    Me._suppressSegmentChanges = True
                    Try
                        Me.Segments.Clear()
                    Finally
                        Me._suppressSegmentChanges = False
                    End Try
                End If
                MyBase.Text = value
                If hadSegments Then Me.UpdateContentLayout()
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
                Dim imageWidth As Int32 = If(Me._image Is Nothing, 0, Me._image.Width)
                Dim imageHeight As Int32 = If(Me._image Is Nothing, 0, Me._image.Height)
                Return New Size(Math.Max(imageWidth, CInt(Math.Ceiling(metrics.WidthIncludingTrailingWhitespace * scale))) + Me.Padding.Horizontal, Math.Max(imageHeight, CInt(Math.Ceiling(metrics.Height * scale))) + Me.Padding.Vertical)
            End Using
        End Function

        ''' <summary>Zeichnet Text und Segmente und benachrichtigt anschließend die Paint-Abonnenten.</summary>
        ''' <param name="e">Zeichenoberfläche und Clipping des Controls.</param>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim bounds As New Rectangle(Me.Padding.Left, Me.Padding.Top, Math.Max(0, Me.ClientSize.Width - Me.Padding.Horizontal), Math.Max(0, Me.ClientSize.Height - Me.Padding.Vertical))
            If bounds.Width > 0 AndAlso bounds.Height > 0 Then
                If Me._image IsNot Nothing Then Me.DrawImage(e.Graphics, bounds)
                Dim scaleX As Single = e.Graphics.DpiX / 96.0F
                Dim scaleY As Single = e.Graphics.DpiY / 96.0F
                Using layout As TransparentLabelDirectWriteTextLayout = Me.CreateTextLayout(bounds.Width / scaleX, bounds.Height / scaleY, Me.AutoEllipsis AndAlso Not Me.AutoSize)
                    TransparentLabelDirect2DTextRenderer.Draw(e.Graphics, bounds, layout, If(Me.Enabled, Me.ForeColor, SystemColors.GrayText))
                End Using
            End If
            MyBase.OnPaint(e)
        End Sub

        ''' <summary>Zeichnet das Vordergrundbild unskaliert und auf den Inhaltsbereich begrenzt.</summary>
        ''' <param name="graphics">Die Zeichenoberfläche des Controls.</param>
        ''' <param name="bounds">Der um das Padding reduzierte Inhaltsbereich.</param>
        Private Sub DrawImage(graphics As Graphics, bounds As Rectangle)
            Dim alignment As ContentAlignment = Me.ImageAlign
            Dim rightAligned As Boolean = alignment = ContentAlignment.TopRight OrElse alignment = ContentAlignment.MiddleRight OrElse alignment = ContentAlignment.BottomRight
            Dim leftAligned As Boolean = alignment = ContentAlignment.TopLeft OrElse alignment = ContentAlignment.MiddleLeft OrElse alignment = ContentAlignment.BottomLeft
            If Me.RightToLeft = RightToLeft.Yes Then
                Dim previousLeft As Boolean = leftAligned
                leftAligned = rightAligned
                rightAligned = previousLeft
            End If
            Dim bottomAligned As Boolean = alignment = ContentAlignment.BottomLeft OrElse alignment = ContentAlignment.BottomCenter OrElse alignment = ContentAlignment.BottomRight
            Dim topAligned As Boolean = alignment = ContentAlignment.TopLeft OrElse alignment = ContentAlignment.TopCenter OrElse alignment = ContentAlignment.TopRight
            Dim x As Int32 = If(leftAligned, bounds.Left, If(rightAligned, bounds.Right - Me._image.Width, bounds.Left + ((bounds.Width - Me._image.Width) \ 2)))
            Dim y As Int32 = If(topAligned, bounds.Top, If(bottomAligned, bounds.Bottom - Me._image.Height, bounds.Top + ((bounds.Height - Me._image.Height) \ 2)))
            Dim state As Drawing2D.GraphicsState = graphics.Save()
            Try
                graphics.SetClip(bounds, Drawing2D.CombineMode.Intersect)
                graphics.DrawImageUnscaled(Me._image, x, y)
            Finally
                graphics.Restore(state)
            End Try
        End Sub

        ''' <summary>Erstellt das gemeinsame Layout für Messung und Darstellung des aktuellen Texts.</summary>
        ''' <param name="width">Breite in geräteunabhängigen Pixeln.</param>
        ''' <param name="height">Höhe in geräteunabhängigen Pixeln.</param>
        ''' <param name="ellipsis">Aktiviert die Kürzung bei Platzmangel.</param>
        ''' <returns>Das nach Gebrauch freizugebende Textlayout.</returns>
        Private Function CreateTextLayout(width As Single, height As Single, ellipsis As Boolean) As TransparentLabelDirectWriteTextLayout
            Dim mapped As New TransparentLabelMnemonicText(Me.Text, Me.UseMnemonic)
            Dim rtl As Boolean = Me.RightToLeft = RightToLeft.Yes
            Dim layout As TransparentLabelDirectWriteTextLayout = TransparentLabelDirectWriteTextLayout.Create(mapped.Text, Me.Font.FontFamily.Name, Me.Font.SizeInPoints * 96.0F / 72.0F, width, height, rtl, Not ellipsis, ellipsis)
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

        ''' <summary>Aktualisiert die automatische Größe und fordert eine erneute Darstellung an.</summary>
        Private Sub UpdateContentLayout()
            If Me.AutoSize Then Me.Size = Me.GetPreferredSize(Size.Empty)
            Me.RefreshEllipsisToolTip()
            Me.Invalidate()
        End Sub

        ''' <summary>Ermittelt den Tooltiptext für einen bei AutoEllipsis überlaufenden Text.</summary>
        ''' <returns>Der sichtbare vollständige Text oder eine leere Zeichenfolge, wenn kein Tooltip benötigt wird.</returns>
        Friend Function GetEllipsisToolTipText() As String
            If Not Me.AutoEllipsis OrElse Me.AutoSize OrElse Me.Text.Length = 0 Then Return String.Empty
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
			If Me._suppressSegmentChanges Then Return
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
