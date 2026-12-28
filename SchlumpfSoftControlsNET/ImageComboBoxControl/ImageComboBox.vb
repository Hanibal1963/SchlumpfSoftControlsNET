' --------------------------------------------------------------------------------------------------------
' Datei: ImageComboBox.vb
' Author: Andreas Sauer
' Datum: 05.07.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.Drawing
Imports System.Drawing.Design
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Windows.Forms

Namespace ImageComboBoxControl

	''' <summary>Eine erweiterte ComboBox mit Symbolen und einer synchronisierten Elementkollektion.</summary>
	<Description("Eine erweiterte ComboBox mit Symbolen.")>
	<ToolboxItem(True)>
	<ToolboxBitmap(GetType(ImageComboBox), "ImageComboBoxControl.ImageComboBox.bmp")>
	Public Class ImageComboBox

		Inherits ComboBox

#Region "Konstanten"

		''' <summary>Begrenzt die Anzahl eigener Vorschaubilder.</summary>
		Private Const MaxCacheEntries As Int32 = 64
		''' <summary>Begrenzt den ungefähren Pixeldatenbedarf eigener Vorschaubilder in Bytes.</summary>
		Private Const MaxCacheBytes As Int64 = 8L * 1024L * 1024L

#End Region

#Region "Variablen"

		''' <summary>Merkt die von diesem Control zuletzt an Elements gebundene Basissammlung.</summary>
		Private _boundItems As ComboBox.ObjectCollection

		''' <summary>Erfasst den ungefähren Speicherbedarf der aktiven Pixeldaten.</summary>
		Private _cacheBytes As Int64

		''' <summary>Erhöht sich bei jeder Cachefreigabe, um die Wiederverwendung veralteter Vorschaubilder zu verhindern.</summary>
		Private _cacheGeneration As Int32

		''' <summary>Erfasst aktive Zeichenvorgänge und die aktuelle Cachegeneration.</summary>
		Private _drawingCacheDepth As Int32

		''' <summary>Speichert ausschließlich vom Control erzeugte Vorschaubilder.</summary>
		Private ReadOnly _imageCache As New List(Of CacheEntry)()

		''' <summary>Speichert die opt-in Einstellung für Vorschaubilder.</summary>
		Private _imageCacheEnabled As Boolean

		''' <summary>Verhindert die wiederholte Freigabe über mehrfaches Dispose.</summary>
		Private _itemImagesDisposed As Boolean

		''' <summary>Speichert die designbare Elementekollektion.</summary>
		Private _items As ImageComboBoxCollection(Of ImageComboBoxItem)

		''' <summary>Merkt beobachtete Elemente anhand ihrer Identität.</summary>
		Private ReadOnly _observedItems As New List(Of ImageComboBoxItem)()

		''' <summary>Hält während eines verschachtelten Zeichenvorgangs freizugebende Bilder zurück.</summary>
		Private ReadOnly _pendingDisposal As New List(Of Bitmap)()

		''' <summary>Speichert die opt-in Einstellung für fehlende Bilder.</summary>
		Private _showMissingImagePlaceholder As Boolean

#End Region

#Region "öffentliche Eigenschaften"

		''' <summary>Bestimmt, ob das Control die aktuell zugewiesenen Elementbilder beim eigenen Dispose freigibt.</summary>
		''' <remarks>Standardmäßig bleiben die Bilder im Besitz des Aufrufers. Bei aktivierter Option dürfen die Bilder nicht anderweitig benötigt werden. Entfernte oder ersetzte Bilder bleiben in der Verantwortung des Aufrufers.</remarks>
		<DefaultValue(False)>
		<Category("Behavior")>
		Public Property DisposeItemImages As Boolean

		''' <summary>Ruft die designbare, mit der Basissammlung synchronisierte Elementkollektion ab.</summary>
		''' <value>Die Elementkollektion der ComboBox.</value>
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

		''' <summary>Ruft dieselbe Elementkollektion wie <see cref="Elements"/> ab und verdeckt die geerbte Eigenschaft.</summary>
		''' <value>Die Elementkollektion der ComboBox.</value>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public Shadows ReadOnly Property Items As ImageComboBoxCollection(Of ImageComboBoxItem)
			Get
				Return Me.Elements
			End Get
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

#End Region

#Region "öffentliche Methoden"

		''' <summary>Initialisiert die ComboBox als nicht editierbare, eigens gezeichnete Auswahlliste.</summary>
		Public Sub New()

			Me.InitializeComponent()
			Me.DropDownStyle = ComboBoxStyle.DropDownList
			' OwnerDrawVariable ist erforderlich, damit Bild und Text pro Eintrag gemeinsam gezeichnet werden können.
			Me.DrawMode = DrawMode.OwnerDrawVariable

			Me.InitializeItemsCollection()

			AddHandler DrawItem, AddressOf Me.ComboBoxDrawItemEvent
			AddHandler MeasureItem, AddressOf Me.ComboBoxMeasureItem

		End Sub

		''' <summary>Verwirft eigene Vorschaubilder und fordert eine erneute Darstellung an.</summary>
		''' <remarks>Nach fremder Mutation einer Bitmap oder eines Animationsframes ist dieser Aufruf erforderlich; übergebene Bilder werden nicht freigegeben. Der Aufruf muss auf dem UI-Thread erfolgen.</remarks>
		Public Sub ClearImageCache()
			Me.ReleaseImageCache()
			If Not Me.IsDisposed AndAlso Not Me.Disposing Then Me.Invalidate()
		End Sub


#End Region

#Region "interne Ereignisbehandlung"

		''' <summary>Zeichnet Hintergrund, optionales Bild, Text und Fokusrahmen eines Eintrags.</summary>
		''' <param name="sender">Das Steuerelement, das das Zeichenereignis ausgelöst hat.</param>
		''' <param name="e">Zeichenfläche, Zustand und Index des Eintrags.</param>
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

		''' <summary>Bestimmt anhand aller Einträge die Dropdownbreite und übernimmt die konfigurierte Eintragshöhe.</summary>
		''' <param name="sender">Das Steuerelement, das das Messereignis ausgelöst hat.</param>
		''' <param name="e">Zeichenkontext und aufzunehmende Eintragshöhe.</param>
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

#End Region

#Region "interne Methoden"

		''' <summary>Verzögert die Freigabe, solange ein verschachtelter Zeichenvorgang das Bild verwenden kann.</summary>
		''' <param name="preview">Das vom Control erzeugte Vorschaubild.</param>
		Private Sub DisposePreview(preview As Bitmap)
			If Me._drawingCacheDepth > 0 Then
				Me._pendingDisposal.Add(preview)
			Else
				preview.Dispose()
			End If
		End Sub

		''' <summary>Zeichnet ein Bild unmittelbar oder mit einer anhand von Identität, Größe, DPI und Renderqualität passenden Vorschau.</summary>
		''' <param name="graphics">Der Zielzeichenkontext.</param>
		''' <param name="source">Das vom Aufrufer bereitgestellte Originalbild.</param>
		''' <param name="bounds">Der quadratische Zielbereich.</param>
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
		''' <param name="graphics">Der Zielzeichenkontext.</param>
		''' <param name="bounds">Der für den Platzhalter reservierte Bereich.</param>
		Private Shared Sub DrawMissingImagePlaceholder(graphics As Graphics, bounds As Rectangle)
			Dim inset As Int32 = Math.Max(1, bounds.Width \ 5)
			Dim size As Int32 = bounds.Width - (2 * inset)
			If size <= 0 Then Return
			Using pen As New Pen(SystemColors.GrayText)
				graphics.DrawRectangle(pen, bounds.X + inset, bounds.Y + inset, size - 1, size - 1)
			End Using
		End Sub

		''' <summary>Initialisiert die Elementkollektion und bindet sie an die aktuelle WinForms-Basissammlung.</summary>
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

		''' <summary>Verwirft den Cache nach Austausch einer beobachteten Bildreferenz.</summary>
		''' <param name="sender">Das Element, dessen Bildreferenz geändert wurde.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		Private Sub ItemImageChanged(sender As Object, e As EventArgs)
			Me.ClearImageCache()
		End Sub

		''' <summary>Verwirft Vorschaubilder unmittelbar nach einer Sammlungsänderung, auch bei gebündelten Updates.</summary>
		Private Sub ItemsCollectionChanged()
			If Me._imageCacheEnabled Then Me.ReleaseImageCache()
		End Sub

		''' <summary>Beobachtet ein gezeichnetes Element höchstens einmal, auch bei mehrfacher Verwendung.</summary>
		''' <param name="item">Das auf Änderungen der Bildreferenz zu beobachtende Element.</param>
		Private Sub ObserveItem(item As ImageComboBoxItem)
			For Each observed As ImageComboBoxItem In Me._observedItems
				If observed Is item Then Return
			Next
			Me._observedItems.Add(item)
			AddHandler item.ImageChanged, AddressOf Me.ItemImageChanged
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

		''' <summary>Gibt jedes aktuell zugewiesene Bild höchstens einmal frei, ohne Elemente zu entsorgen.</summary>
		Private Sub ReleaseOwnedItemImages()
			If Me._itemImagesDisposed Then Return
			Me._itemImagesDisposed = True
			If Not Me.DisposeItemImages OrElse Me._items Is Nothing Then Return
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

		''' <summary>Fordert nach einer gemeldeten Sammlungsänderung eine erneute Darstellung an.</summary>
		''' <param name="sender">Die geänderte Elementkollektion.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		Private Sub UpdateItems(sender As Object, e As EventArgs)
			Me.Invalidate()
		End Sub

		''' <summary>Erkennt den Austausch der Control-Sammlung sowie nicht unterstützte Betriebsarten.</summary>
		Private Sub ValidateItemsBinding()
			If Me._items.ItemsBase Is Me._boundItems AndAlso
				(Me.Sorted OrElse Me.DataSource IsNot Nothing OrElse Me._boundItems IsNot MyBase.Items) Then
				Throw New InvalidOperationException("Sortierung, Datenbindung oder ein Austausch der Basissammlung werden nicht unterstützt.")
			End If
		End Sub

		''' <summary>Erstellt die Steuerelementsammlung und initialisiert die Elementkollektion.</summary>
		''' <returns>Die von der Basisklasse erstellte <see cref="ControlCollection"/>.</returns>
		Protected Overrides Function CreateControlsInstance() As ControlCollection

			Dim result As ControlCollection = MyBase.CreateControlsInstance()
			Me.InitializeItemsCollection()
			Return result

		End Function

		''' <summary>Erstellt das gemeinsame einzeilige Textformat für Messung und Darstellung.</summary>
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

#End Region

#Region "interne Klassen"

		''' <summary>Enthält Bildidentität, Renderparameter und das zugehörige eigene Vorschaubild.</summary>
		Private NotInheritable Class CacheEntry

			''' <summary>Für die Skalierung verwendete Kompositionsqualität.</summary>
			Public CompositingQuality As CompositingQuality

			''' <summary>Horizontale DPI des ursprünglichen Graphics-Objekts.</summary>
			Public DpiX As Single

			''' <summary>Vertikale DPI des ursprünglichen Graphics-Objekts.</summary>
			Public DpiY As Single

			''' <summary>Für die Skalierung verwendeter Interpolationsmodus.</summary>
			Public Interpolation As InterpolationMode

			''' <summary>Für die Skalierung verwendeter Pixelversatz.</summary>
			Public PixelOffset As PixelOffsetMode

			''' <summary>Vom Control erzeugtes und verwaltetes Vorschaubild.</summary>
			Public Preview As Bitmap

			''' <summary>Kantenlänge der quadratischen Vorschau in Pixeln.</summary>
			Public Size As Int32

			''' <summary>Vom Aufrufer verwaltete Bildreferenz; niemals vom Cache freigegeben.</summary>
			Public Source As Image

		End Class

		''' <summary>Vergleicht Bildreferenzen unabhängig von einer überschriebenen Wertgleichheit.</summary>
		Private NotInheritable Class ImageIdentityComparer
			Implements IEqualityComparer(Of Image)

			''' <summary>Prüft, ob beide Referenzen dasselbe Bild bezeichnen.</summary>
			''' <param name="first">Die erste Bildreferenz.</param>
			''' <param name="second">Die zweite Bildreferenz.</param>
			''' <returns><c>True</c>, wenn beide Referenzen dasselbe Objekt bezeichnen.</returns>
			Public Overloads Function Equals(first As Image, second As Image) As Boolean Implements IEqualityComparer(Of Image).Equals
				Return first Is second
			End Function

			''' <summary>Liefert den identitätsbasierten Hashcode eines Bildes.</summary>
			''' <param name="image">Das anhand seiner Identität zu vergleichende Bild.</param>
			''' <returns>Der identitätsbasierte Hashcode.</returns>
			Public Overloads Function GetHashCode(image As Image) As Int32 Implements IEqualityComparer(Of Image).GetHashCode
				Return System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(image)
			End Function

		End Class

#End Region

#Region "öffentliche Klassen"

		''' <summary>Stellt den Designer-Editor für die Elementkollektion bereit.</summary>
		Public Class ImageComboBoxCollectionEditor

			Inherits CollectionEditor

			''' <summary>Initialisiert den Editor für eine Kollektion von <see cref="ImageComboBoxItem"/>.</summary>
			Public Sub New()
				MyBase.New(GetType(ImageComboBoxCollection(Of ImageComboBoxItem)))
			End Sub

			''' <summary>Gibt den Typ der bearbeitbaren Sammlungselemente zurück.</summary>
			''' <returns>Der Typ <see cref="ImageComboBoxItem"/>.</returns>
			Protected Overrides Function CreateCollectionItemType() As System.Type
				Return GetType(ImageComboBoxItem)
			End Function

			''' <summary>Gibt die im Collection-Editor zulässigen neuen Elementtypen zurück.</summary>
			''' <returns>Ein Array mit dem Typ <see cref="ImageComboBoxItem"/>.</returns>
			Protected Overrides Function CreateNewItemTypes() As System.Type()
				Return New System.Type() {GetType(ImageComboBoxItem)}
			End Function

		End Class

		''' <summary>Verwaltet Elemente und synchronisiert Änderungen mit einer optionalen WinForms-Basissammlung.</summary>
		''' <typeparam name="TComboBoxItem">Der von <see cref="ImageComboBoxItem"/> abgeleitete Elementtyp.</typeparam>
		Public Class ImageComboBoxCollection(Of TComboBoxItem As ImageComboBoxItem)

			Inherits CollectionBase

			Implements IList(Of TComboBoxItem)
			Implements IReadOnlyList(Of TComboBoxItem)

			''' <summary>Enthält die optional gebundene WinForms-Basissammlung.</summary>
			Private _itemsBase As ComboBox.ObjectCollection

			''' <summary>Prüft bei einem Control die weiterhin gültige Zuordnung seiner Basissammlung.</summary>
			Friend Property ValidateBinding As Action

			''' <summary>Informiert das Control unmittelbar über erfolgreiche Sammlungsänderungen, auch innerhalb von BeginUpdate.</summary>
			Friend Property CollectionChanged As Action

			''' <summary>Verhindert Änderungen während Synchronisierung und Benachrichtigung.</summary>
			Private _synchronizing As Boolean

			''' <summary>Merkt eine fehlgeschlagene Wiederherstellung bis zur erneuten Zuweisung.</summary>
			Private _inconsistent As Boolean

			''' <summary>Enthält den Zustand vor der aktuellen CollectionBase-Änderung.</summary>
			Private _beforeChange As Object()

			''' <summary>Erfasst verschachtelte Abschnitte mit gebündelter Benachrichtigung.</summary>
			Private _updateDepth As Int32

			''' <summary>Merkt eine Änderung bis zum Ende des äußersten Abschnitts.</summary>
			Private _updatePending As Boolean

			''' <summary>Tritt nach einer Änderung oder gebündelt beim Abschluss des äußersten Aktualisierungsabschnitts auf.</summary>
			Public Event UpdateItems As EventHandler

			''' <summary>Beginnt einen verschachtelbaren Abschnitt mit gebündelter Benachrichtigung; Änderungen werden sofort übernommen.</summary>
			''' <exception cref="InvalidOperationException">Die Sammlung ist inkonsistent, wird synchronisiert oder die Verschachtelung ist ausgeschöpft.</exception>
			Public Sub BeginUpdate()
				Me.EnsureConsistent()
				Me._updateDepth = CheckedIncrement(Me._updateDepth)
			End Sub

			''' <summary>Beendet einen Abschnitt und meldet Änderungen beim äußersten Abschluss einmalig. Bei einem Ereignisfehler bleiben die Änderungen bestehen.</summary>
			''' <exception cref="InvalidOperationException">Es wurde kein entsprechender Abschnitt begonnen oder die Sammlung ist inkonsistent.</exception>
			Public Sub EndUpdate()
				Me.EnsureConsistent()
				If Me._updateDepth = 0 Then Throw New InvalidOperationException("BeginUpdate wurde nicht aufgerufen.")
				Me._updateDepth -= 1
				If Me._updateDepth = 0 AndAlso Me._updatePending Then
					Me._updatePending = False
					Me._synchronizing = True
					Try
						RaiseEvent UpdateItems(Me, EventArgs.Empty)
					Finally
						Me._synchronizing = False
					End Try
					Me.EnsureConsistent()
				End If
			End Sub

			''' <summary>Erhöht den Verschachtelungszähler mit Überlaufprüfung.</summary>
			''' <param name="value">Bisherige Tiefe.</param>
			''' <returns>Erhöhte Tiefe.</returns>
			Private Shared Function CheckedIncrement(value As Int32) As Int32
				If value = Int32.MaxValue Then Throw New InvalidOperationException("Zu viele verschachtelte Aktualisierungen.")
				Return value + 1
			End Function


			''' <summary>Ruft die optionale Basissammlung ab oder synchronisiert eine neu zugewiesene Sammlung.</summary>
			''' <value>Die zugrunde liegende Objektkollektion der ComboBox oder <c>Nothing</c>.</value>
			''' <remarks>Die Zielkollektion wird aus dieser Sammlung aufgebaut. Bei Fehlern wird ihre Wiederherstellung versucht; fehlschlagende Wiederherstellungen werden mit beiden Fehlern gemeldet.</remarks>
			Public Property ItemsBase As ComboBox.ObjectCollection
				Get
					Return Me._itemsBase
				End Get
				Set(value As ComboBox.ObjectCollection)
					Me.ThrowIfSynchronizing()
					Me._synchronizing = True
					Try
						If value IsNot Nothing Then
							Dim previous As Object() = Snapshot(value)
							Try
								RestoreItems(value, Snapshot(Me.InnerList))
							Catch operationException As Exception
								Try
									RestoreItems(value, previous)
								Catch rollbackException As Exception
									If value Is Me._itemsBase Then Me._inconsistent = True
									Throw New AggregateException("ItemsBase konnte nicht synchronisiert oder wiederhergestellt werden.", operationException, rollbackException)
								End Try
								Throw
							End Try
						End If
						Me._itemsBase = value
						Me._inconsistent = False
					Finally
						Me._synchronizing = False
					End Try
				End Set
			End Property

			''' <summary>Ruft das Element am angegebenen Index ab oder ersetzt es.</summary>
			''' <param name="index">Der nullbasierte Index des Elements.</param>
			''' <value>Das Element am angegebenen Index; beim Setzen nicht <c>Nothing</c>.</value>
			''' <exception cref="ArgumentOutOfRangeException">Der Index liegt außerhalb des gültigen Bereichs.</exception>
			Default Public Property Item(index As Int32) As TComboBoxItem Implements IList(Of TComboBoxItem).Item, IReadOnlyList(Of TComboBoxItem).Item
				Get
					Return CType(Me.List(index), TComboBoxItem)
				End Get
				Set(value As TComboBoxItem)
					Me.List(index) = value
				End Set
			End Property

			''' <summary>Ruft die Anzahl der Elemente ab.</summary>
			''' <value>Die aktuelle Anzahl der Elemente.</value>
			Public Shadows ReadOnly Property Count As Int32 Implements ICollection(Of TComboBoxItem).Count, IReadOnlyCollection(Of TComboBoxItem).Count
				Get
					Return Me.List.Count
				End Get
			End Property

			''' <summary>Gibt an, ob die Kollektion schreibgeschützt ist.</summary>
			''' <value>Immer <c>False</c>, da die Kollektion Änderungen unterstützt.</value>
			Public ReadOnly Property IsReadOnly As Boolean Implements ICollection(Of TComboBoxItem).IsReadOnly
				Get
					Return False
				End Get
			End Property

			''' <summary>Fügt der Kollektion ein Element hinzu und synchronisiert gegebenenfalls die Basissammlung.</summary>
			''' <param name="value">Das hinzuzufügende Element; darf nicht <c>Nothing</c> sein.</param>
			''' <returns>Der nullbasierte Index des hinzugefügten Elements.</returns>
			Public Function Add(value As TComboBoxItem) As Int32
				Return Me.List.Add(value)
			End Function

			''' <summary>Fügt über die generische Sammlungsschnittstelle ein Element hinzu.</summary>
			''' <param name="value">Das hinzuzufügende Element.</param>
			Private Sub AddItem(value As TComboBoxItem) Implements ICollection(Of TComboBoxItem).Add
				Dim unused As Int32 = Me.Add(value)
			End Sub

			''' <summary>Ermittelt den Index eines Elements in der Kollektion.</summary>
			''' <param name="value">Das zu suchende Element.</param>
			''' <returns>Der nullbasierte Index oder -1, wenn das Element nicht gefunden wurde.</returns>
			Public Function IndexOf(value As TComboBoxItem) As Int32 Implements IList(Of TComboBoxItem).IndexOf
				Return Me.List.IndexOf(value)
			End Function

			''' <summary>Fügt ein Element an der angegebenen Position ein.</summary>
			''' <param name="index">Der nullbasierte Einfügeindex.</param>
			''' <param name="value">Das einzufügende Element; darf nicht <c>Nothing</c> sein.</param>
			''' <exception cref="ArgumentOutOfRangeException">Der Index liegt außerhalb des gültigen Bereichs.</exception>
			Public Sub Insert(index As Int32, value As TComboBoxItem) Implements IList(Of TComboBoxItem).Insert
				Me.List.Insert(index, value)
			End Sub

			''' <summary>Entfernt das Element am angegebenen Index.</summary>
			''' <param name="index">Der nullbasierte Index des zu entfernenden Elements.</param>
			''' <exception cref="ArgumentOutOfRangeException">Der Index liegt außerhalb des gültigen Bereichs.</exception>
			Public Overloads Sub RemoveAt(index As Int32) Implements IList(Of TComboBoxItem).RemoveAt
				Me.List.RemoveAt(index)
			End Sub

			''' <summary>Entfernt das erste passende Element aus der Kollektion.</summary>
			''' <param name="value">Das zu entfernende Element.</param>
			''' <returns><c>True</c>, wenn ein Element entfernt wurde; andernfalls <c>False</c>.</returns>
			Public Function Remove(value As TComboBoxItem) As Boolean Implements ICollection(Of TComboBoxItem).Remove
				Me.EnsureConsistent()
				Dim index As Int32 = Me.List.IndexOf(value)
				If index < 0 Then
					' Früher Rückgabepunkt vermeidet unnötige Aktualisierung bei nicht vorhandenem Element.
					Return False
				End If

				Me.List.RemoveAt(index)
				Return True
			End Function

			''' <summary>Entfernt alle Elemente aus der Kollektion, ohne sie zu entsorgen.</summary>
			Public Overloads Sub Clear() Implements ICollection(Of TComboBoxItem).Clear
				Me.List.Clear()
			End Sub

			''' <summary>Prüft Typ und Zustand auch bei Zugriff über nichtgenerische Schnittstellen.</summary>
			''' <param name="value">Das einzufügende, zu ersetzende oder zu entfernende Element.</param>
			Protected Overrides Sub OnValidate(value As Object)
				Me.EnsureConsistent()
				MyBase.OnValidate(value)
				If TypeOf value IsNot TComboBoxItem Then
					Throw New ArgumentException("Das Element hat einen ungültigen Typ.", NameOf(value))
				End If
			End Sub

			''' <summary>Merkt den Zustand vor dem Einfügen.</summary>
			''' <param name="index">Einfügeposition.</param>
			''' <param name="value">Einzufügendes Element.</param>
			Protected Overrides Sub OnInsert(index As Int32, value As Object)
				Me.PrepareChange()
			End Sub

			''' <summary>Synchronisiert ein eingefügtes Element.</summary>
			''' <param name="index">Einfügeposition.</param>
			''' <param name="value">Eingefügtes Element.</param>
			Protected Overrides Sub OnInsertComplete(index As Int32, value As Object)
				Me.CompleteChange(Sub() Me._itemsBase.Insert(index, value), False)
			End Sub

			''' <summary>Merkt den Zustand vor dem Ersetzen.</summary>
			''' <param name="index">Position des Elements.</param>
			''' <param name="oldValue">Bisheriges Element.</param>
			''' <param name="newValue">Neues Element.</param>
			Protected Overrides Sub OnSet(index As Int32, oldValue As Object, newValue As Object)
				Me.PrepareChange()
			End Sub

			''' <summary>Synchronisiert ein ersetztes Element.</summary>
			''' <param name="index">Position des Elements.</param>
			''' <param name="oldValue">Bisheriges Element.</param>
			''' <param name="newValue">Neues Element.</param>
			Protected Overrides Sub OnSetComplete(index As Int32, oldValue As Object, newValue As Object)
				Me.CompleteChange(Sub() Me._itemsBase(index) = newValue, False)
			End Sub

			''' <summary>Merkt den Zustand vor dem Entfernen.</summary>
			''' <param name="index">Position des Elements.</param>
			''' <param name="value">Zu entfernendes Element.</param>
			Protected Overrides Sub OnRemove(index As Int32, value As Object)
				Me.PrepareChange()
			End Sub

			''' <summary>Synchronisiert ein entferntes Element.</summary>
			''' <param name="index">Position des Elements.</param>
			''' <param name="value">Entferntes Element.</param>
			Protected Overrides Sub OnRemoveComplete(index As Int32, value As Object)
				Me.CompleteChange(Sub() Me._itemsBase.RemoveAt(index), False)
			End Sub

			''' <summary>Merkt den Zustand vor dem Leeren, auch für CollectionBase.Clear.</summary>
			Protected Overrides Sub OnClear()
				Me.PrepareChange()
			End Sub

			''' <summary>Synchronisiert das Leeren und stellt bei Fehlern auch die interne Liste wieder her.</summary>
			Protected Overrides Sub OnClearComplete()
				Me.CompleteChange(Sub() Me._itemsBase.Clear(), True)
			End Sub

			''' <summary>Verwirft Wiedereintritt während eines laufenden Synchronisationsvorgangs.</summary>
			Private Sub ThrowIfSynchronizing()
				If Me._synchronizing Then Throw New InvalidOperationException("Während der Synchronisierung sind keine Änderungen zulässig.")
			End Sub

			''' <summary>Prüft die bekannte und die tatsächlich sichtbare Konsistenz.</summary>
			Private Sub EnsureConsistent()
				Me.ThrowIfSynchronizing()
				Me.ValidateBinding?.Invoke()
				If Me._inconsistent OrElse (Me._itemsBase IsNot Nothing AndAlso Not Matches(Me._itemsBase, Snapshot(Me.InnerList))) Then
					Throw New InvalidOperationException("Die Elementkollektionen sind inkonsistent; ItemsBase muss erneut zugewiesen werden.")
				End If
			End Sub

			''' <summary>Prüft die Ausgangslage und sichert sie für die Fehlerbehandlung.</summary>
			Private Sub PrepareChange()
				Me.EnsureConsistent()
				Me._beforeChange = Snapshot(Me.InnerList)
			End Sub

			''' <summary>Synchronisiert die Änderung und rollt bei Fehlern nach Möglichkeit zurück.</summary>
			''' <param name="updateBase">Positionsgenaue Änderung der zugrunde liegenden Kollektion.</param>
			''' <param name="restoreList">Bei Clear muss die interne Liste selbst wiederhergestellt werden.</param>
			Private Sub CompleteChange(updateBase As Action, restoreList As Boolean)
				Dim previous As Object() = Me._beforeChange
				Me._synchronizing = True
				Try
					Try
						If Me._itemsBase IsNot Nothing Then
							updateBase()
							Me.ValidateBinding?.Invoke()
							If Not Matches(Me._itemsBase, Snapshot(Me.InnerList)) Then
								Throw New InvalidOperationException("ItemsBase hat die Änderung nicht in der erwarteten Reihenfolge übernommen.")
							End If
						End If
						Me.CollectionChanged?.Invoke()
						If Me._updateDepth > 0 Then
							Me._updatePending = True
						Else
							RaiseEvent UpdateItems(Me, EventArgs.Empty)
						End If
						Me.ValidateBinding?.Invoke()
						If Me._itemsBase IsNot Nothing AndAlso Not Matches(Me._itemsBase, Snapshot(Me.InnerList)) Then
							Throw New InvalidOperationException("ItemsBase wurde während der Benachrichtigung verändert.")
						End If
					Catch operationException As Exception
						Dim rollbackErrors As New List(Of Exception) From {operationException}
						If Me._itemsBase IsNot Nothing Then
							Try
								RestoreItems(Me._itemsBase, previous)
								Me.ValidateBinding?.Invoke()
							Catch rollbackException As Exception
								rollbackErrors.Add(rollbackException)
							End Try
						End If
						If restoreList Then
							Try
								Me.InnerList.Clear()
								Me.InnerList.AddRange(previous)
							Catch rollbackException As Exception
								rollbackErrors.Add(rollbackException)
							End Try
						End If
						If rollbackErrors.Count > 1 Then
							Me._inconsistent = True
							Throw New AggregateException("Änderung und Wiederherstellung sind fehlgeschlagen.", rollbackErrors)
						End If
						' CollectionBase rollt Insert, Set und Remove selbst zurück, aber nicht Clear.
						Throw
					End Try
				Finally
					Me._beforeChange = Nothing
					Me._synchronizing = False
				End Try
			End Sub

			''' <summary>Erstellt eine referenztreue Momentaufnahme einer Kollektion.</summary>
			''' <param name="items">Zu sichernde Kollektion.</param>
			''' <returns>Elemente in ihrer bisherigen Reihenfolge.</returns>
			Private Shared Function Snapshot(items As ICollection) As Object()
				Dim result(items.Count - 1) As Object
				items.CopyTo(result, 0)
				Return result
			End Function

			''' <summary>Vergleicht Anzahl, Reihenfolge und Objektidentität.</summary>
			''' <param name="items">Zu prüfende Basis-Kollektion.</param>
			''' <param name="expected">Erwartete Elemente.</param>
			''' <returns>True bei identischem Inhalt und identischer Reihenfolge.</returns>
			Private Shared Function Matches(items As ComboBox.ObjectCollection, expected As Object()) As Boolean
				If items.Count <> expected.Length Then Return False
				For index As Int32 = 0 To expected.Length - 1
					If items(index) IsNot expected(index) Then Return False
				Next
				Return True
			End Function

			''' <summary>Stellt eine Basis-Kollektion wieder her und prüft das Ergebnis.</summary>
			''' <param name="items">Wiederherzustellende Kollektion.</param>
			''' <param name="expected">Gewünschter Inhalt.</param>
			Private Shared Sub RestoreItems(items As ComboBox.ObjectCollection, expected As Object())
				If Matches(items, expected) Then Return
				items.Clear()
				For Each item As Object In expected
					Dim unused As Int32 = items.Add(item)
				Next
				If Not Matches(items, expected) Then
					Throw New InvalidOperationException("ItemsBase konnte nicht in der erwarteten Reihenfolge wiederhergestellt werden.")
				End If
			End Sub

			''' <summary>Prüft, ob ein Element in der Kollektion enthalten ist.</summary>
			''' <param name="value">Das zu suchende Element.</param>
			''' <returns><c>True</c>, wenn das Element enthalten ist; andernfalls <c>False</c>.</returns>
			Public Function Contains(value As TComboBoxItem) As Boolean Implements ICollection(Of TComboBoxItem).Contains
				Return Me.List.Contains(value)
			End Function

			''' <summary>Kopiert die Elemente in ihrer Reihenfolge ab dem angegebenen Index in ein Array.</summary>
			''' <param name="array">Das Zielarray.</param>
			''' <param name="arrayIndex">Der nullbasierte Startindex im Zielarray.</param>
			Public Sub CopyTo(array() As TComboBoxItem, arrayIndex As Int32) Implements ICollection(Of TComboBoxItem).CopyTo
				For i As Int32 = 0 To Me.List.Count - 1
					array(arrayIndex + i) = CType(Me.List(i), TComboBoxItem)
				Next
			End Sub

			''' <summary>Erstellt einen generischen Enumerator über die Elemente in ihrer aktuellen Reihenfolge.</summary>
			''' <returns>Ein Enumerator über die Elementkollektion.</returns>
			Private Iterator Function GetGenericEnumerator() As IEnumerator(Of TComboBoxItem) Implements IEnumerable(Of TComboBoxItem).GetEnumerator
				For Each item As TComboBoxItem In Me.List
					Yield item
				Next
			End Function

		End Class

		''' <summary>Repräsentiert ein Element der <see cref="ImageComboBox"/> mit Text und optionalem Bild.</summary>
		<Serializable>
		Public Class ImageComboBoxItem

			Implements IDisposable

			''' <summary>Speichert den anzuzeigenden Text; <c>Nothing</c> wird als leerer Text dargestellt.</summary>
			Private _value As String
			''' <summary>Speichert die aktuelle Bildreferenz, die beim Entsorgen des Elements freigegeben wird.</summary>
			Private _image As Image
			''' <summary>Verhindert die wiederholte Freigabe durch dieselbe Elementinstanz.</summary>
			Private _disposed As Boolean

			''' <summary>Enthält nicht serialisierte Beobachter der Bildreferenz.</summary>
			<NonSerialized>
			Private _imageChanged As EventHandler

			''' <summary>Benachrichtigt Controls über den Austausch der Bildreferenz.</summary>
			Friend Custom Event ImageChanged As EventHandler
				AddHandler(value As EventHandler)
					Me._imageChanged = DirectCast([Delegate].Combine(Me._imageChanged, value), EventHandler)
				End AddHandler
				RemoveHandler(value As EventHandler)
					Me._imageChanged = DirectCast([Delegate].Remove(Me._imageChanged, value), EventHandler)
				End RemoveHandler
				RaiseEvent(sender As Object, e As EventArgs)
					Me._imageChanged?.Invoke(sender, e)
				End RaiseEvent
			End Event

			''' <summary>Ruft den anzuzeigenden Textwert ab oder legt ihn fest.</summary>
			''' <value>Der Textwert oder <c>Nothing</c>; bei der Darstellung entspricht <c>Nothing</c> einer leeren Zeichenfolge.</value>
			Public Property Value As String
				Get
					Return Me._value
				End Get
				Set(value As String)
					Me._value = value
				End Set
			End Property

			''' <summary>Ruft die Bildreferenz ab oder ersetzt sie, ohne das vorherige Bild freizugeben.</summary>
			''' <value>Das zugeordnete Bild oder <c>Nothing</c>.</value>
			Public Property Image As Image
				Get
					Return Me._image
				End Get
				Set(value As Image)
					If Me._image Is value Then Return
					Me._image = value
					RaiseEvent ImageChanged(Me, EventArgs.Empty)
				End Set
			End Property

			''' <summary>Initialisiert ein Element mit leerem Text und einem neuen 1×1-Pixel-Bild.</summary>
			Public Sub New()
				Me._value = String.Empty
				' Das Standardbild gehört zunächst dem Element und wird bei dessen Dispose freigegeben.
				Me._image = New Bitmap(1, 1)
			End Sub

			''' <summary>Initialisiert ein Element mit Text und einem neuen 1×1-Pixel-Bild.</summary>
			''' <param name="value">Der Textwert; <c>Nothing</c> wird als leerer Text dargestellt.</param>
			Public Sub New(value As String)
				Me._value = value
				' Beim späteren Ersetzen muss der Aufrufer das bisherige Bild selbst freigeben.
				Me._image = New Bitmap(1, 1)
			End Sub

			''' <summary>Initialisiert ein Element mit Text und einer optionalen Bildreferenz.</summary>
			''' <param name="value">Der Textwert; <c>Nothing</c> wird als leerer Text dargestellt.</param>
			''' <param name="image">Das zugeordnete Bild oder <c>Nothing</c>.</param>
			Public Sub New(value As String, image As Image)
				Me._value = value
				Me._image = image
			End Sub

			''' <summary>Gibt den Textwert des Elements zurück.</summary>
			''' <returns>Der Textwert oder eine leere Zeichenfolge bei <c>Nothing</c>.</returns>
			Public Overrides Function ToString() As String
				Return If(Me._value, String.Empty)
			End Function

			''' <summary>Gibt das aktuell zugewiesene Bild einmalig frei und benachrichtigt interne Beobachter.</summary>
			Public Sub Dispose() Implements IDisposable.Dispose
				Me.Dispose(True)
				GC.SuppressFinalize(Me)
			End Sub

			''' <summary>Gibt beim verwalteten Entsorgen das aktuell zugewiesene Bild frei.</summary>
			''' <param name="disposing"><c>True</c> zum Freigeben verwalteter Ressourcen; andernfalls <c>False</c>.</param>
			Protected Overridable Sub Dispose(disposing As Boolean)
				If Not Me._disposed Then
					If disposing Then
						' Nur das aktuell zugewiesene Bild wird freigegeben; ersetzte Bilder bleiben beim Aufrufer.
						Me._image?.Dispose()
					End If
					Me._disposed = True
					If disposing Then RaiseEvent ImageChanged(Me, EventArgs.Empty)
				End If
			End Sub

		End Class

#End Region

	End Class

End Namespace