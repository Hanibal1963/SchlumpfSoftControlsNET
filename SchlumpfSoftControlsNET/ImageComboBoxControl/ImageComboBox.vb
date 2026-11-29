' --------------------------------------------------------------------------------------------------------
' Datei: ImageComboBox.vb
' Author: Andreas Sauer
' Datum: 05.07.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing
Imports System.Drawing.Design
Imports System.Windows.Forms
Imports System.ComponentModel
Imports System.Collections.Generic
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging

Namespace ImageComboBoxControl

    ''' <summary>
    ''' Eine erweiterte ComboBox mit Symbolen.
    ''' </summary>
    <Description("Eine erweiterte ComboBox mit Symbolen.")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(ImageComboBox), "ImageComboBoxControl.ImageComboBox.bmp")>
    Public Class ImageComboBox

        Inherits ComboBox

        Private _items As ImageComboBoxCollection(Of ImageComboBoxItem)

        ''' <summary>Merkt die von diesem Control zuletzt an Elements gebundene Basissammlung.</summary>
        Private _boundItems As ComboBox.ObjectCollection

        ''' <summary>Legt fest, ob beim Freigeben aktuelle Elementbilder dem Control gehören.</summary>
        Private _disposeItemImages As Boolean

        ''' <summary>Verhindert die wiederholte Freigabe über mehrfaches Dispose.</summary>
        Private _itemImagesDisposed As Boolean

        ''' <summary>Bestimmt, ob das Control die aktuell zugewiesenen Elementbilder beim eigenen Dispose freigibt.</summary>
        ''' <remarks>Standardmäßig bleiben die Bilder im Besitz des Aufrufers. Bei aktivierter Option dürfen die Bilder nicht anderweitig benötigt werden. Entfernte oder ersetzte Bilder bleiben in der Verantwortung des Aufrufers.</remarks>
        <DefaultValue(False)>
        <Category("Behavior")>
        Public Property DisposeItemImages As Boolean
            Get
                Return Me._disposeItemImages
            End Get
            Set(value As Boolean)
                Me._disposeItemImages = value
            End Set
        End Property

        ''' <summary>Gibt jedes aktuell zugewiesene Bild höchstens einmal frei, ohne Elemente zu entsorgen.</summary>
        Private Sub ReleaseOwnedItemImages()
            If Me._itemImagesDisposed Then Return
            Me._itemImagesDisposed = True
            If Not Me._disposeItemImages OrElse Me._items Is Nothing Then Return
            Dim images As New HashSet(Of Image)(New ImageIdentityComparer())
            For Each item As ImageComboBoxItem In Me._items
                If item IsNot Nothing AndAlso item.Image IsNot Nothing Then
                    Dim unused As Boolean = images.Add(item.Image)
                End If
            Next
            For Each image As Image In images
                image.Dispose()
            Next
        End Sub

        ''' <summary>Vergleicht Bildreferenzen unabhängig von einer überschriebenen Wertgleichheit.</summary>
        Private NotInheritable Class ImageIdentityComparer
            Implements IEqualityComparer(Of Image)

            ''' <summary>Prüft, ob beide Referenzen dasselbe Bild bezeichnen.</summary>
            Public Overloads Function Equals(first As Image, second As Image) As Boolean Implements IEqualityComparer(Of Image).Equals
                Return first Is second
            End Function

            ''' <summary>Liefert den identitätsbasierten Hashcode eines Bildes.</summary>
            Public Overloads Function GetHashCode(image As Image) As Int32 Implements IEqualityComparer(Of Image).GetHashCode
                Return System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(image)
            End Function
        End Class

        ''' <summary>Begrenzt die Anzahl und den ungefähren Pixeldatenbedarf eigener Vorschaubilder.</summary>
        Private Const MaxCacheEntries As Int32 = 64
        Private Const MaxCacheBytes As Int64 = 8L * 1024L * 1024L

        ''' <summary>Speichert ausschließlich vom Control erzeugte Vorschaubilder.</summary>
        Private ReadOnly _imageCache As New List(Of CacheEntry)()
        ''' <summary>Merkt beobachtete Elemente anhand ihrer Identität.</summary>
        Private ReadOnly _observedItems As New List(Of ImageComboBoxItem)()
        ''' <summary>Hält während eines verschachtelten Zeichenvorgangs freizugebende Bilder zurück.</summary>
        Private ReadOnly _pendingDisposal As New List(Of Bitmap)()
        ''' <summary>Erfasst aktive Zeichenvorgänge und die aktuelle Cachegeneration.</summary>
        Private _drawingCacheDepth As Int32
        Private _cacheGeneration As Int32
        ''' <summary>Erfasst den ungefähren Speicherbedarf der aktiven Pixeldaten.</summary>
        Private _cacheBytes As Int64
        ''' <summary>Speichert die opt-in Einstellung für Vorschaubilder.</summary>
        Private _imageCacheEnabled As Boolean
        ''' <summary>Speichert die opt-in Einstellung für fehlende Bilder.</summary>
        Private _showMissingImagePlaceholder As Boolean

        ''' <summary>Enthält Bildidentität, Renderparameter und das zugehörige eigene Vorschaubild.</summary>
        Private NotInheritable Class CacheEntry
            ''' <summary>Vom Aufrufer verwaltete Bildreferenz; niemals vom Cache freigegeben.</summary>
            Public Source As Image
            ''' <summary>Vom Control erzeugtes und verwaltetes Vorschaubild.</summary>
            Public Preview As Bitmap
            ''' <summary>Kantenlänge der quadratischen Vorschau in Pixeln.</summary>
            Public Size As Int32
            ''' <summary>Horizontale DPI des ursprünglichen Graphics-Objekts.</summary>
            Public DpiX As Single
            ''' <summary>Vertikale DPI des ursprünglichen Graphics-Objekts.</summary>
            Public DpiY As Single
            ''' <summary>Für die Skalierung verwendeter Interpolationsmodus.</summary>
            Public Interpolation As InterpolationMode
            ''' <summary>Für die Skalierung verwendeter Pixelversatz.</summary>
            Public PixelOffset As PixelOffsetMode
            ''' <summary>Für die Skalierung verwendete Kompositionsqualität.</summary>
            Public CompositingQuality As CompositingQuality
        End Class

        ''' <summary>Aktiviert die begrenzte Wiederverwendung skalierter Vorschaubilder; standardmäßig deaktiviert.</summary>
        ''' <remarks>Änderungen an Pixeln oder Animationsframes fremder Bilder sind nicht beobachtbar. Danach muss <see cref="ClearImageCache"/> aufgerufen werden. Wie bei WinForms üblich muss der Zugriff auf dem UI-Thread erfolgen.</remarks>
        <DefaultValue(False)>
        <Category("Appearance")>
        Public Property ImageCacheEnabled As Boolean
            Get
                Return Me._imageCacheEnabled
            End Get
            Set(value As Boolean)
                If Me._imageCacheEnabled = value Then Return
                Me._imageCacheEnabled = value
                Me.ClearImageCache()
            End Set
        End Property

        ''' <summary>Zeigt für fehlende Bilder einen neutralen Platzhalter; standardmäßig deaktiviert.</summary>
        <DefaultValue(False)>
        <Category("Appearance")>
        Public Property ShowMissingImagePlaceholder As Boolean
            Get
                Return Me._showMissingImagePlaceholder
            End Get
            Set(value As Boolean)
                If Me._showMissingImagePlaceholder = value Then Return
                Me._showMissingImagePlaceholder = value
                ' OwnerDrawVariable misst die Breite beim Erstellen des nativen Handles erneut.
                If Me.IsHandleCreated AndAlso Not Me.Disposing AndAlso Not Me.IsDisposed Then Me.RecreateHandle()
                Me.Invalidate()
            End Set
        End Property

        ''' <summary>Verwirft eigene Vorschaubilder und fordert eine erneute Darstellung an.</summary>
        ''' <remarks>Nach fremder Mutation einer Bitmap oder eines Animationsframes ist dieser Aufruf erforderlich; übergebene Bilder werden nicht freigegeben. Der Aufruf muss auf dem UI-Thread erfolgen.</remarks>
        Public Sub ClearImageCache()
            Me.ReleaseImageCache()
            If Not Me.IsDisposed AndAlso Not Me.Disposing Then Me.Invalidate()
        End Sub

        ''' <summary>Entfernt Beobachter und gibt eigene Bilder sofort oder nach dem aktuellen Zeichenvorgang frei.</summary>
        Private Sub ReleaseImageCache()
            Me._cacheGeneration = If(Me._cacheGeneration = Int32.MaxValue, 0, Me._cacheGeneration + 1)
            For Each item As ImageComboBoxItem In Me._observedItems
                RemoveHandler item.ImageChanged, AddressOf Me.ItemImageChanged
            Next
            Me._observedItems.Clear()
            For Each entry As CacheEntry In Me._imageCache
                Me.DisposePreview(entry.Preview)
            Next
            Me._imageCache.Clear()
            Me._cacheBytes = 0
        End Sub

        ''' <summary>Verwirft den Cache nach Austausch einer beobachteten Bildreferenz.</summary>
        Private Sub ItemImageChanged(sender As Object, e As EventArgs)
            Me.ClearImageCache()
        End Sub

        ''' <summary>Beobachtet ein gezeichnetes Element höchstens einmal, auch bei mehrfacher Verwendung.</summary>
        Private Sub ObserveItem(item As ImageComboBoxItem)
            For Each observed As ImageComboBoxItem In Me._observedItems
                If observed Is item Then Return
            Next
            Me._observedItems.Add(item)
            AddHandler item.ImageChanged, AddressOf Me.ItemImageChanged
        End Sub

        ''' <summary>Verzögert die Freigabe, solange ein verschachtelter Zeichenvorgang das Bild verwenden kann.</summary>
        Private Sub DisposePreview(preview As Bitmap)
            If Me._drawingCacheDepth > 0 Then
                Me._pendingDisposal.Add(preview)
            Else
                preview.Dispose()
            End If
        End Sub

        ''' <summary>
        ''' Ruft die Elemente der ComboBox ab.
        ''' </summary>
        ''' <value>
        ''' Die Kollektion der Elemente.
        ''' </value>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Shadows ReadOnly Property Items As ImageComboBoxCollection(Of ImageComboBoxItem)
            Get
                Return Me.Elements
            End Get
        End Property

        ''' <summary>
        ''' Ruft die designbare Elementekollektion der ComboBox ab.
        ''' </summary>
        ''' <value>
        ''' Die Elemente der ComboBox.
        ''' </value>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
        <Editor(GetType(ImageComboBoxCollectionEditor), GetType(UITypeEditor))>
        <MergableProperty(False)>
        <Description("Die Elemente der ComboBox.")>
        <Category("Data")>
        Public ReadOnly Property Elements As ImageComboBoxCollection(Of ImageComboBoxItem)
            Get
                If Me._items Is Nothing Then
                    Me.InitializeItemsCollection()
                End If

                Return Me._items
            End Get
        End Property

        ''' <summary>
        ''' Initialisiert eine neue Instanz der Klasse <see cref="ImageComboBox"/>.
        ''' </summary>
        Public Sub New()

            Me.InitializeComponent()
            Me.DropDownStyle = ComboBoxStyle.DropDownList
            ' OwnerDrawVariable ist erforderlich, damit Bild und Text pro Eintrag gemeinsam gezeichnet werden können.
            Me.DrawMode = DrawMode.OwnerDrawVariable

            Me.InitializeItemsCollection()

            AddHandler DrawItem, AddressOf Me.ComboBoxDrawItemEvent
            AddHandler MeasureItem, AddressOf Me.ComboBoxMeasureItem

        End Sub

        ''' <summary>
        ''' Erstellt die Steuerelementsammlung und stellt sicher, dass die Elementekollektion initialisiert ist.
        ''' </summary>
        ''' <returns>
        ''' Die neu erstellte <see cref="ControlCollection"/>.
        ''' </returns>
        Protected Overrides Function CreateControlsInstance() As ControlCollection

            Dim result As ControlCollection = MyBase.CreateControlsInstance()
            Me.InitializeItemsCollection()
            Return result

        End Function

        ''' <summary>
        ''' Initialisiert die Elementekollektion der ComboBox.
        ''' </summary>
        Private Sub InitializeItemsCollection()

            If Me._items Is Nothing Then
                Me._items = New ImageComboBoxCollection(Of ImageComboBoxItem) With {
                    .ValidateBinding = AddressOf Me.ValidateItemsBinding,
                    .CollectionChanged = AddressOf Me.ItemsCollectionChanged
                }
                AddHandler Me._items.UpdateItems, AddressOf Me.UpdateItems
            End If

            ' Die Basis-Items werden bei jeder Initialisierung neu zugewiesen, damit Designer und Laufzeit synchron bleiben.
            Me._boundItems = MyBase.Items
            Me._items.ItemsBase = Me._boundItems

        End Sub

        ''' <summary>Erkennt den Austausch der Control-Sammlung sowie nicht unterstützte Betriebsarten.</summary>
        Private Sub ValidateItemsBinding()
            If Me._items.ItemsBase Is Me._boundItems AndAlso
                (Me.Sorted OrElse Me.DataSource IsNot Nothing OrElse Me._boundItems IsNot MyBase.Items) Then
                Throw New InvalidOperationException("Sortierung, Datenbindung oder ein Austausch der Basissammlung werden nicht unterstützt.")
            End If
        End Sub

        ''' <summary>
        ''' Aktualisiert die Anzeige der Elemente in der ComboBox.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        Private Sub UpdateItems(sender As Object, e As EventArgs)
            Me.Invalidate()
        End Sub

        ''' <summary>Verwirft Vorschaubilder unmittelbar nach einer Sammlungsänderung, auch bei gebündelten Updates.</summary>
        Private Sub ItemsCollectionChanged()
            If Me._imageCacheEnabled Then Me.ReleaseImageCache()
        End Sub

        ''' <summary>
        ''' Ermittelt die Höhe und Breite der Einträge in der ComboBox, um die Anzeige korrekt zu gestalten.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        Private Sub ComboBoxMeasureItem(sender As Object, e As MeasureItemEventArgs)

            Using format As StringFormat = Me.CreateItemTextFormat()
                Dim maxWidth As Int32 = 0

                ' Die maximale Breite wird vorab ermittelt, damit Einträge mit Bild nicht abgeschnitten werden.
                For Each comboItem As ImageComboBoxItem In Me.Elements

                    Dim itemText As String = String.Empty
                    Dim imageWidth As Int32 = 0

                    If comboItem IsNot Nothing Then
                        itemText = If(comboItem.Value, String.Empty)

                        If comboItem.Image IsNot Nothing OrElse Me._showMissingImagePlaceholder Then
                            imageWidth = Me.ItemHeight
                        End If
                    End If

                    Dim textWidth As Int32 = CInt(Math.Ceiling(e.Graphics.MeasureString(itemText, Me.Font, Int32.MaxValue, format).Width))
                    Dim totalWidth As Int32 = imageWidth + textWidth + 8

                    If totalWidth > maxWidth Then
                        maxWidth = totalWidth
                    End If

                Next

                Me.DropDownWidth = Math.Max(maxWidth, Me.Width)
                e.ItemHeight = Me.ItemHeight

            End Using

        End Sub

        ''' <summary>
        ''' Erstellt das gemeinsame einzeilige Textformat für Messung und Darstellung.
        ''' </summary>
        ''' <returns>Ein vom Aufrufer freizugebendes Textformat.</returns>
        Private Function CreateItemTextFormat() As StringFormat
            Dim format As New StringFormat() With {
                .FormatFlags = StringFormatFlags.NoWrap,
                .Trimming = StringTrimming.EllipsisCharacter,
                .LineAlignment = StringAlignment.Center
            }
            If Me.RightToLeft = RightToLeft.Yes Then
                format.FormatFlags = format.FormatFlags Or StringFormatFlags.DirectionRightToLeft
            End If
            Return format
        End Function

        ''' <summary>
        ''' Zeichnet die Einträge in der ComboBox mit Bild und Text.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        Private Sub ComboBoxDrawItemEvent(sender As Object, e As DrawItemEventArgs)

            e.DrawBackground()

            If e.Index >= 0 AndAlso e.Index < Me.Elements.Count Then
                Dim comboboxItem As ImageComboBoxItem = Me.Elements(e.Index)
                If comboboxItem IsNot Nothing Then
                    If Me._imageCacheEnabled Then Me.ObserveItem(comboboxItem)

                    Dim imageWidth As Int32 = Math.Min(Me.ItemHeight, Math.Min(e.Bounds.Width, e.Bounds.Height))
                    Dim textBounds As Rectangle = e.Bounds

                    If (comboboxItem.Image IsNot Nothing OrElse Me._showMissingImagePlaceholder) AndAlso imageWidth > 0 Then

                        Dim imageLeft As Int32 = If(Me.RightToLeft = RightToLeft.Yes, e.Bounds.Right - imageWidth, e.Bounds.X)
                        Dim imageBounds As New Rectangle(imageLeft, e.Bounds.Y, imageWidth, imageWidth)
                        If comboboxItem.Image IsNot Nothing Then
                            Me.DrawItemImage(e.Graphics, comboboxItem.Image, imageBounds)
                        Else
                            DrawMissingImagePlaceholder(e.Graphics, imageBounds)
                        End If
                        If Me.RightToLeft <> RightToLeft.Yes Then
                            textBounds.X += imageWidth
                        End If
                        textBounds.Width -= imageWidth

                    End If

                    Dim text As String = If(comboboxItem.Value, String.Empty)

                    If textBounds.Width > 0 AndAlso textBounds.Height > 0 Then
                        Using format As StringFormat = Me.CreateItemTextFormat(),
                              brush As New SolidBrush(e.ForeColor)
                            e.Graphics.DrawString(text, Me.Font, brush, textBounds, format)
                        End Using
                    End If
                End If

            End If

            e.DrawFocusRectangle()

        End Sub

        ''' <summary>Zeichnet ein Bild unmittelbar oder mit einer anhand von Identität, Größe, DPI und Renderqualität passenden Vorschau.</summary>
        Private Sub DrawItemImage(graphics As Graphics, source As Image, bounds As Rectangle)
            If Not Me._imageCacheEnabled OrElse CLng(bounds.Width) * bounds.Height > MaxCacheBytes \ 4 Then
                graphics.DrawImage(source, bounds.X, bounds.Y, bounds.Width, bounds.Height)
                Return
            End If

            Me._drawingCacheDepth += 1
            Try
                Dim entry As CacheEntry = Nothing
                For Each candidate As CacheEntry In Me._imageCache
                    If candidate.Source Is source AndAlso candidate.Size = bounds.Width AndAlso
                        candidate.DpiX = graphics.DpiX AndAlso candidate.DpiY = graphics.DpiY AndAlso
                        candidate.Interpolation = graphics.InterpolationMode AndAlso candidate.PixelOffset = graphics.PixelOffsetMode AndAlso
                        candidate.CompositingQuality = graphics.CompositingQuality Then
                        entry = candidate
                        Exit For
                    End If
                Next
                If entry Is Nothing Then
                    Dim generation As Int32 = Me._cacheGeneration
                    Dim preview As Bitmap = Nothing
                    Try
                        preview = New Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppPArgb)
                        preview.SetResolution(graphics.DpiX, graphics.DpiY)
                        Using previewGraphics As Graphics = Graphics.FromImage(preview)
                            previewGraphics.InterpolationMode = graphics.InterpolationMode
                            previewGraphics.PixelOffsetMode = graphics.PixelOffsetMode
                            previewGraphics.CompositingQuality = graphics.CompositingQuality
                            previewGraphics.CompositingMode = CompositingMode.SourceCopy
                            previewGraphics.DrawImage(source, 0, 0, bounds.Width, bounds.Height)
                        End Using
                        ' Bei Wiedereintritt darf eine inzwischen verworfene Generation nicht wieder eingefügt werden.
                        If generation <> Me._cacheGeneration OrElse Not Me._imageCacheEnabled OrElse Me.IsDisposed OrElse Me.Disposing Then
                            graphics.DrawImage(source, bounds.X, bounds.Y, bounds.Width, bounds.Height)
                            Return
                        End If
                        Dim bytes As Int64 = CLng(bounds.Width) * bounds.Height * 4
                        While Me._imageCache.Count >= MaxCacheEntries OrElse Me._cacheBytes + bytes > MaxCacheBytes
                            Dim oldest As CacheEntry = Me._imageCache(0)
                            Me._imageCache.RemoveAt(0)
                            Me._cacheBytes -= CLng(oldest.Size) * oldest.Size * 4
                            Me.DisposePreview(oldest.Preview)
                        End While
                        entry = New CacheEntry With {
                            .Source = source, .Preview = preview, .Size = bounds.Width,
                            .DpiX = graphics.DpiX, .DpiY = graphics.DpiY,
                            .Interpolation = graphics.InterpolationMode, .PixelOffset = graphics.PixelOffsetMode,
                            .CompositingQuality = graphics.CompositingQuality
                        }
                        Me._imageCache.Add(entry)
                        Me._cacheBytes += bytes
                        preview = Nothing
                    Finally
                        If preview IsNot Nothing Then preview.Dispose()
                    End Try
                End If
                graphics.DrawImage(entry.Preview, bounds, 0, 0, entry.Size, entry.Size, GraphicsUnit.Pixel)
            Finally
                Me._drawingCacheDepth -= 1
                If Me._drawingCacheDepth = 0 Then
                    For Each preview As Bitmap In Me._pendingDisposal
                        preview.Dispose()
                    Next
                    Me._pendingDisposal.Clear()
                End If
            End Try
        End Sub

        ''' <summary>Zeichnet einen neutralen Rahmen innerhalb des für ein fehlendes Bild reservierten Bereichs.</summary>
        Private Shared Sub DrawMissingImagePlaceholder(graphics As Graphics, bounds As Rectangle)
            Dim inset As Int32 = Math.Max(1, bounds.Width \ 5)
            Dim size As Int32 = bounds.Width - (2 * inset)
            If size <= 0 Then Return
            Using pen As New Pen(SystemColors.GrayText)
                graphics.DrawRectangle(pen, bounds.X + inset, bounds.Y + inset, size - 1, size - 1)
            End Using
        End Sub

    End Class

End Namespace