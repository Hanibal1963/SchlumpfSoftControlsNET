' --------------------------------------------------------------------------------------------------------
' Datei: FileList.vb
' Author: Andreas Sauer
' Datum: 29.04.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Linq
Imports System.Windows.Forms
Imports System.ComponentModel
Imports System.Drawing
Imports System.Threading
Imports System.Threading.Tasks

Namespace FileListControl

    ''' <summary>
    ''' FileList ist ein benutzerdefiniertes Control, das Dateien und Verzeichnisse in einem ListView darstellt. Es
    ''' bietet Funktionalität zum Sortieren von Spalten, Anpassen der Spaltengröße sowie zum Speichern und Laden der
    ''' Spaltenreihenfolge.
    ''' </summary>
    <ToolboxItem(True)>
    <DesignTimeVisible(True)>
    <Description("Steuerelement zum Anzeigen der Dateien und Unterordner eines Ordners.")>
    <ToolboxBitmap(GetType(FileList), "FileListControl.FileList.bmp")>
    Public Class FileList

        Inherits UserControl

#Region "Konstanten"

        Private Const FolderImageKey As String = "__folder"
        Private Const DefaultFileImageKey As String = "__file"
        ''' <summary>Kennzeichnet das aktuelle Speicherformat der Spaltenreihenfolge.</summary>
        Private Const ColumnOrderVersion As String = "v1"
        ''' <summary>Kennzeichnet das Speicherformat mit Breite und Sichtbarkeit.</summary>
        Private Const ColumnConfigurationVersion As String = "v2"
        ''' <summary>Enthält die für gültige gespeicherte Zustände erforderlichen Standardspalten.</summary>
        Private Shared ReadOnly _standardColumnKeys As String() = {"Name", "Type", "Size", "Created", "LastAccess", "LastWrite"}

#End Region

#Region "Variablen"

        Private _startFolder As String = String.Empty
        Private _sortColumn As System.Int32 = 1
        Private _sortOrder As SortOrder = SortOrder.Descending
        Private _autoResizeColumnsEnabled As Boolean = True
        Private ReadOnly _entryImageList As New ImageList()

        ''' <summary>Speichert die gewünschte Spaltenreihenfolge, die angewendet werden soll, sobald das Handle des Controls erstellt wurde.</summary>
        Private _pendingColumnOrder As String = String.Empty
        ''' <summary>Unterdrückt Speichervorgänge während einer programmgesteuerten Umordnung.</summary>
        Private _applyingColumnOrder As Boolean

        ''' <summary>Steuert den Abbruch des jeweils aktuellen Ladevorgangs.</summary>
        Private _loadCancellation As CancellationTokenSource

        ''' <summary>Enthält die angezeigten Daten unabhängig von ListViewItem-Instanzen.</summary>
        Private ReadOnly _entries As New System.Collections.Generic.List(Of FileEntry)()

        ''' <summary>Ordnet den Daten im nichtvirtuellen Modus ihre Listeneinträge zu.</summary>
        Private ReadOnly _items As New System.Collections.Generic.Dictionary(Of FileEntry, ListViewItem)()

        ''' <summary>Ordnet die vorhandenen Spaltenköpfe ihren stabilen Schlüsseln zu.</summary>
        Private ReadOnly _columns As New System.Collections.Generic.List(Of FileListColumn)()

        ''' <summary>Bewahrt geladene Zustände einschließlich noch nicht registrierter Spalten auf.</summary>
        Private ReadOnly _savedColumns As New System.Collections.Generic.List(Of SavedColumn)()

        ''' <summary>Verwaltet das nur für den Spaltenkopf verwendete Kontextmenü.</summary>
        Private ReadOnly _columnMenu As New ContextMenuStrip()

        ''' <summary>Beobachtet Kontextmenüanforderungen am nativen ListView-Fenster.</summary>
        Private ReadOnly _columnMenuWindow As ColumnMenuWindow

#End Region

#Region "Ereignisse"

        Private Event StartFolderChanged As System.EventHandler

#End Region

#Region "Öffentliche Eigenschaften"

        ''' <summary>Ruft die registrierten Standard- und benutzerdefinierten Spalten ab.</summary>
        ''' <value>Eine schreibgeschützte Sicht auf die verwalteten Spaltendeskriptoren.</value>
        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property Columns As System.Collections.Generic.IReadOnlyList(Of FileListColumn)
            Get
                Return Me._columns.AsReadOnly()
            End Get
        End Property

        ''' <summary>Aktiviert oder deaktiviert den virtuellen ListView-Modus.</summary>
        ''' <value>True für bedarfsgerecht erzeugte Listeneinträge; standardmäßig False.</value>
        ''' <remarks>Ein Wechsel übernimmt die vorhandenen Daten und die aktuelle Auswahl ohne erneutes Laden.</remarks>
        <Description("Aktiviert die bedarfsgerechte Erstellung von Listeneinträgen.")>
        <Category("Behavior")>
        <DefaultValue(False)>
        Public Property VirtualModeEnabled As Boolean
            Get
                Return Me.listViewEntries.VirtualMode
            End Get
            Set(value As Boolean)
                If value = Me.listViewEntries.VirtualMode Then Return
                Dim selected As System.Collections.Generic.List(Of FileEntry) = Me.GetSelectedEntries()
                Me.listViewEntries.BeginUpdate()
                Try
                    If Me.listViewEntries.VirtualMode Then
                        Me.listViewEntries.VirtualListSize = 0
                    Else
                        Me.listViewEntries.Items.Clear()
                        Me.listViewEntries.ListViewItemSorter = Nothing
                    End If
                    Me._items.Clear()
                    Me.listViewEntries.VirtualMode = value
                    If value Then
                        Me.ApplyCurrentSort()
                        Me.listViewEntries.VirtualListSize = Me._entries.Count
                    Else
                        For Each entry In Me._entries
                            Me.AddListViewItem(entry)
                        Next
                        Me.ApplyCurrentSort()
                    End If
                    Me.RestoreSelection(selected)
                    If Me._autoResizeColumnsEnabled Then Me.AdjustColumnWidths()
                Finally
                    Me.listViewEntries.EndUpdate()
                End Try
            End Set
        End Property

        ''' <summary>
        ''' Ruft den Pfad des Startordners ab oder legt ihn fest.
        ''' </summary>
        ''' <remarks>
        ''' Wenn ein neuer Ordner gesetzt wird, wird das <c>StartFolderChanged</c>-Event ausgelöst.
        ''' </remarks>
        ''' <value>
        ''' Der Pfad zum Startordner oder eine leere Zeichenfolge.
        ''' </value>
        <Description("Ruft den Pfad des Startordners ab oder legt ihn fest.")>
        <Category("Data")>
        <Browsable(True)>
        <DefaultValue("")>
        Public Property StartFolder As String
            Get
                Return Me._startFolder
            End Get
            Set(value As String)
                ' Normalisiere den Wert: Nothing wird zu leerer Zeichenfolge, führende/trailende Leerzeichen werden entfernt.
                Dim normalizedValue As String = If(value, String.Empty).Trim()
                ' Vergleich ist nicht case-sensitiv, um unnötige Reloads bei gleichem Pfad zu vermeiden.
                If String.Equals(Me._startFolder, normalizedValue, System.StringComparison.OrdinalIgnoreCase) Then
                    Return
                End If
                Me._startFolder = normalizedValue
                RaiseEvent StartFolderChanged(Me, System.EventArgs.Empty)
            End Set
        End Property

		''' <summary>Ruft ab oder legt fest, ob die automatische Größenanpassung von Spalten aktiviert ist.</summary>
		''' <value>True, wenn die Spaltengröße automatisch angepasst werden soll; andernfalls False.</value>
		''' <remarks>Bei aktivierter Anpassung werden sichtbare Spalten nach Anzeige und Aktualisierung anhand ihres Inhalts statt ihrer gespeicherten Breite angepasst.</remarks>
		<Description("Ruft einen Wert ab, der angibt, ob die automatische Größenanpassung von Spalten aktiviert ist, oder legt diesen Wert fest.")>
		<Category("Behavior")>
		<Browsable(True)>
		<DefaultValue(True)>
		Public Property AutoResizeColumnsEnabled As Boolean
			Get
				Return Me._autoResizeColumnsEnabled
			End Get
			Set(value As Boolean)
				If Me._autoResizeColumnsEnabled = value Then
					Return
				End If
				Me._autoResizeColumnsEnabled = value
				' Bei Aktivierung sofort die Spaltenbreiten anpassen
				If Me._autoResizeColumnsEnabled Then
					Me.AdjustColumnWidths()
				End If
			End Set
		End Property

		''' <summary>
		''' Ruft den aktuellen Zustand der Spaltenreihenfolge als Zeichenfolge ab oder legt ihn fest.
		''' </summary>
		''' <value>Ein versionierter String mit der Spaltenreihenfolge, beginnend mit <c>v1;</c>.</value>
		''' <remarks>Unversionierte ältere Zustände werden übernommen. Ungültige Zustände lassen die aktuelle Reihenfolge unverändert und werden über Trace gemeldet.</remarks>
		<Description("Ruft den aktuellen Zustand der Spaltenreihenfolge als Zeichenfolge ab oder legt ihn fest.")>
		<Category("Layout")>
		<Browsable(True)>
		<DefaultValue("v1;Name;Type;Size;Created;LastAccess;LastWrite")>
		Public Property ColumnOrderState As String
			Get
				Return Me.GetColumnOrderState()
			End Get
			Set(value As String)
				Dim targetOrder As System.Collections.Generic.List(Of ColumnHeader) = Nothing
				If Not Me.TryGetColumnOrder(value, targetOrder) Then
					If Not String.IsNullOrWhiteSpace(value) Then System.Diagnostics.Trace.TraceWarning("Ungültiger oder nicht unterstützter Spaltenzustand; die aktuelle Reihenfolge bleibt erhalten.")
					Return
				End If
				Me.ApplyColumnOrder(targetOrder)
				Me._pendingColumnOrder = Me.GetColumnOrderState()
			End Set
		End Property
#End Region

#Region "Öffentliche Methoden"

		''' <summary>
		''' Initialisiert eine neue Instanz der FileList-Klasse. Initialisiert die Benutzeroberfläche, die
		''' Bildunterstützung und lädt die gespeicherte Spaltenreihenfolge.
		''' </summary>
		Public Sub New()

			' Initialisiert die vom Designer erzeugten Controls.
			Me.InitializeComponent()
			Me.InitializeColumns()
			Me._columnMenuWindow = New ColumnMenuWindow(Me)
			If Me.listViewEntries.IsHandleCreated Then Me.AttachColumnMenuWindow()
			' Verknüpft die ImageList mit dem ListView und lädt Standard-Icons.
			Me.InitializeImageSupport()
			' Stellt ggf. die zuletzt gespeicherte Spaltenreihenfolge wieder her.
			Me.LoadColumnOrderFromSettings()

		End Sub

		''' <summary>Merkt die aktuelle Reihenfolge vor einer erneuten Handle-Erzeugung.</summary>
		''' <param name="sender">Der ListView, dessen Handle freigegeben wird.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		Private Sub ListViewEntries_HandleDestroyed(sender As Object, e As System.EventArgs) Handles listViewEntries.HandleDestroyed
			If Me._columnMenuWindow IsNot Nothing AndAlso Me._columnMenuWindow.Handle <> IntPtr.Zero Then Me._columnMenuWindow.ReleaseHandle()
			If Not Me.Disposing AndAlso Not Me.IsDisposed AndAlso Not Me._applyingColumnOrder Then
				Me._pendingColumnOrder = Me.GetColumnOrderState()
			End If
		End Sub

		''' <summary>
		''' Aktualisiert die Einträge im ListView durch erneutes Laden des Startordners.
		''' </summary>
		Public Sub RefreshEntries()
			RaiseEvent StartFolderChanged(Me, System.EventArgs.Empty)
		End Sub

		''' <summary>Registriert eine benutzerdefinierte Spalte und berechnet ihre Werte für vorhandene Einträge.</summary>
		''' <param name="key">Eindeutiger Schlüssel ohne Semikolon und ohne führende oder nachfolgende Leerzeichen.</param>
		''' <param name="headerText">Anzeigetext des Spaltenkopfs.</param>
		''' <param name="width">Anfängliche Breite in Pixeln; muss größer als null sein.</param>
		''' <param name="valueProvider">Liefert den Anzeigetext für eine Datei oder einen Ordner.</param>
		''' <returns>Der vom Control verwaltete Deskriptor.</returns>
		''' <exception cref="ArgumentException">Der Schlüssel ist ungültig oder bereits vergeben.</exception>
		''' <exception cref="ArgumentNullException">Der Anzeigetext oder Callback ist Nothing.</exception>
		''' <exception cref="ArgumentOutOfRangeException">Die Breite ist nicht positiv.</exception>
		Public Function AddCustomColumn(key As String, headerText As String, width As Int32, valueProvider As System.Func(Of System.IO.FileSystemInfo, String)) As FileListColumn
			If String.IsNullOrWhiteSpace(key) OrElse key <> key.Trim() OrElse key.Contains(";"c) Then Throw New System.ArgumentException("Ungültiger Spaltenschlüssel.", NameOf(key))
			System.ArgumentNullException.ThrowIfNull(headerText)
			System.ArgumentNullException.ThrowIfNull(valueProvider)
			System.ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width)
			If Me._columns.Any(Function(column) String.Equals(column.Key, key, System.StringComparison.OrdinalIgnoreCase)) Then Throw New System.ArgumentException("Der Spaltenschlüssel ist bereits vergeben.", NameOf(key))
			If Me._savedColumns.Count > 0 Then
				Dim currentConfiguration As String = Me.GetColumnConfiguration()
			End If
			Dim header As New ColumnHeader() With {.Text = headerText, .Width = width}
			Dim descriptor As New FileListColumn(key, True, header, valueProvider)
			Me._columns.Add(descriptor)
			Dim unused = Me.listViewEntries.Columns.Add(header)
			Me.ApplySavedColumns()
			For Each entry As FileEntry In Me._entries
				UpdateCustomValue(entry, descriptor)
				If Not Me.listViewEntries.VirtualMode Then
					Dim subItem = Me._items(entry).SubItems.Add(entry.CustomTexts(key))
				End If
			Next
			If Me._autoResizeColumnsEnabled AndAlso Me.listViewEntries.IsHandleCreated Then Me.AdjustColumnWidths()
			Me.listViewEntries.Invalidate()
			Return descriptor
		End Function

		''' <summary>Entfernt eine zuvor registrierte benutzerdefinierte Spalte.</summary>
		''' <param name="key">Der Schlüssel der zu entfernenden Spalte.</param>
		''' <returns>True, wenn die Spalte entfernt wurde; andernfalls False.</returns>
		''' <exception cref="ArgumentNullException">Der Schlüssel ist Nothing.</exception>
		Public Function RemoveCustomColumn(key As String) As Boolean
			System.ArgumentNullException.ThrowIfNull(key)
			Dim column As FileListColumn = Me._columns.FirstOrDefault(Function(candidate) candidate.Key = key AndAlso candidate.IsCustom)
			If column Is Nothing Then Return False
			Dim index As Int32 = column.Header.Index
			If Me._sortColumn = index Then
				Me._sortColumn = 0
				Me._sortOrder = SortOrder.Ascending
			ElseIf Me._sortColumn > index Then
				Me._sortColumn -= 1
			End If
			For Each entry As FileEntry In Me._entries
				Dim unused = entry.CustomTexts.Remove(key)
				If Not Me.listViewEntries.VirtualMode Then Me._items(entry).SubItems.RemoveAt(index)
			Next
			If Me._savedColumns.Count > 0 Then
				Dim currentConfiguration As String = Me.GetColumnConfiguration()
			End If
			Me.listViewEntries.Columns.Remove(column.Header)
			Dim removed = Me._columns.Remove(column)
			Dim removedStates As Int32 = Me._savedColumns.RemoveAll(Function(saved) String.Equals(saved.Key, key, System.StringComparison.OrdinalIgnoreCase))
			Me._pendingColumnOrder = Me.GetColumnOrderState()
			column.Header.Dispose()
			Me.ApplyCurrentSort()
			Return True
		End Function

		''' <summary>Legt die Sichtbarkeit einer registrierten Spalte fest.</summary>
		''' <param name="key">Der Schlüssel der Spalte.</param>
		''' <param name="visible">True zum Einblenden; False zum Ausblenden.</param>
		''' <exception cref="ArgumentException">Die Spalte ist unbekannt oder die Namensspalte soll ausgeblendet werden.</exception>
		Public Sub SetColumnVisible(key As String, visible As Boolean)
			Dim column As FileListColumn = Me.RequireColumn(key)
			If column.Key = "Name" AndAlso Not visible Then Throw New System.ArgumentException("Die Namensspalte muss sichtbar bleiben.", NameOf(visible))
			column.Visible = visible
			If visible AndAlso Me._autoResizeColumnsEnabled AndAlso Me.listViewEntries.IsHandleCreated Then Me.AdjustColumnWidths()
		End Sub

		''' <summary>Prüft einen vollständigen gespeicherten Zustand, bevor Änderungen vorgenommen werden.</summary>
		''' <param name="state">Versionierte Spaltenkonfiguration.</param>
		''' <param name="result">Die bei Erfolg ermittelten Spaltenzustände.</param>
		''' <returns>True für eine vollständig gültige Konfiguration.</returns>
		Private Shared Function TryParseColumnConfiguration(state As String, ByRef result As System.Collections.Generic.List(Of SavedColumn)) As Boolean
			result = Nothing
			Dim tokens As String() = state.Split(";"c)
			If tokens.Length < 7 OrElse tokens(0) <> ColumnConfigurationVersion Then Return False
			Dim columns As New System.Collections.Generic.List(Of SavedColumn)()
			Dim keys As New System.Collections.Generic.HashSet(Of String)(System.StringComparer.OrdinalIgnoreCase)
			For index As Int32 = 1 To tokens.Length - 1
				Dim fields As String() = tokens(index).Split(","c)
				If fields.Length <> 3 OrElse (fields(1) <> "1" AndAlso fields(1) <> "0") Then Return False
				Dim key As String
				Try
					Dim bytes As Byte() = System.Convert.FromBase64String(fields(0))
					key = New System.Text.UTF8Encoding(False, True).GetString(bytes)
				Catch ex As System.Exception When TypeOf ex Is System.FormatException OrElse TypeOf ex Is System.Text.DecoderFallbackException
					Return False
				End Try
				Dim width As Int32
				If String.IsNullOrWhiteSpace(key) OrElse key <> key.Trim() OrElse key.Contains(";"c) OrElse Not keys.Add(key) Then Return False
				If Not Int32.TryParse(fields(2), Globalization.NumberStyles.None, Globalization.CultureInfo.InvariantCulture, width) OrElse width <= 0 Then Return False
				If key = "Name" AndAlso fields(1) <> "1" Then Return False
				columns.Add(New SavedColumn(key, fields(1) = "1", width))
			Next
			For Each standard As String In _standardColumnKeys
				If Not columns.Any(Function(column) String.Equals(column.Key, standard, System.StringComparison.Ordinal)) Then Return False
			Next
			result = columns
			Return True
		End Function

		''' <summary>Wendet gespeicherte Werte auf registrierte Spalten an und behält unbekannte Schlüssel für später.</summary>
		Private Sub ApplySavedColumns()
			If Me._savedColumns.Count = 0 Then Return
			Dim ordered As New System.Collections.Generic.List(Of ColumnHeader)()
			For Each saved As SavedColumn In Me._savedColumns
				Dim column As FileListColumn = Me._columns.FirstOrDefault(Function(candidate) String.Equals(candidate.Key, saved.Key, System.StringComparison.OrdinalIgnoreCase))
				If column Is Nothing Then Continue For
				column.Visible = saved.Visible
				column.Width = saved.Width
				ordered.Add(column.Header)
			Next
			For Each column As FileListColumn In Me._columns.OrderBy(Function(candidate) candidate.Header.DisplayIndex)
				If Not ordered.Contains(column.Header) Then ordered.Add(column.Header)
			Next
			Me.ApplyColumnOrder(ordered)
			Me._pendingColumnOrder = Me.GetColumnOrderState()
		End Sub

		''' <summary>Erzeugt den persistierbaren Zustand einschließlich noch nicht registrierter Spalten.</summary>
		''' <returns>Die versionierte Konfiguration.</returns>
		Private Function GetColumnConfiguration() As String
			Dim active As New System.Collections.Generic.Queue(Of FileListColumn)(Me._columns.OrderBy(Function(column) column.Header.DisplayIndex))
			Dim merged As New System.Collections.Generic.List(Of SavedColumn)()
			For Each saved As SavedColumn In Me._savedColumns
				If Me._columns.Any(Function(column) String.Equals(column.Key, saved.Key, System.StringComparison.OrdinalIgnoreCase)) Then
					Dim column As FileListColumn = active.Dequeue()
					merged.Add(New SavedColumn(column.Key, column.Visible, System.Math.Max(1, column.Width)))
				Else
					merged.Add(saved)
				End If
			Next
			While active.Count > 0
				Dim column As FileListColumn = active.Dequeue()
				merged.Add(New SavedColumn(column.Key, column.Visible, System.Math.Max(1, column.Width)))
			End While
			Me._savedColumns.Clear()
			Me._savedColumns.AddRange(merged)
			Return ColumnConfigurationVersion & ";" & String.Join(";", merged.Select(Function(column) System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(column.Key)) & "," & If(column.Visible, "1", "0") & "," & column.Width.ToString(Globalization.CultureInfo.InvariantCulture)))
		End Function

		''' <summary>Legt die sichtbare beziehungsweise beim Einblenden wiederherzustellende Spaltenbreite fest.</summary>
		''' <param name="key">Der Schlüssel der Spalte.</param>
		''' <param name="width">Die positive Breite in Pixeln.</param>
		''' <exception cref="ArgumentException">Die Spalte ist unbekannt.</exception>
		''' <exception cref="ArgumentOutOfRangeException">Die Breite ist nicht positiv.</exception>
		Public Sub SetColumnWidth(key As String, width As Int32)
			System.ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width)
			Me.RequireColumn(key).Width = width
		End Sub

		''' <summary>Verschiebt eine Spalte an eine neue Anzeigeposition.</summary>
		''' <param name="key">Der Schlüssel der Spalte.</param>
		''' <param name="displayIndex">Die nullbasierte Position einschließlich ausgeblendeter Spalten.</param>
		''' <exception cref="ArgumentException">Die Spalte ist unbekannt.</exception>
		''' <exception cref="ArgumentOutOfRangeException">Die Position liegt außerhalb der Spaltensammlung.</exception>
		Public Sub SetColumnDisplayIndex(key As String, displayIndex As Int32)
			Dim column As FileListColumn = Me.RequireColumn(key)
			If displayIndex < 0 OrElse displayIndex >= Me._columns.Count Then Throw New System.ArgumentOutOfRangeException(NameOf(displayIndex))
			column.Header.DisplayIndex = displayIndex
			Me._pendingColumnOrder = Me.GetColumnOrderState()
		End Sub

#End Region

#Region "Interne Methoden"

		''' <summary>
		''' Fügt einen neuen Eintrag zur Datenquelle und gegebenenfalls zum ListView hinzu.
		''' </summary>
		''' <param name="name">Der Name des Eintrags.</param>
		''' <param name="created">Das Erstellungsdatum.</param>
		''' <param name="lastAccess">Das Datum des letzten Zugriffs.</param>
		''' <param name="lastWrite">Das Datum der letzten Änderung.</param>
		''' <param name="sizeText">Die Größe als formatierter Text.</param>
		''' <param name="size">Die Größe in Bytes oder Nothing, solange sie unbekannt ist.</param>
		''' <param name="typeText">Der Dateityp als Text.</param>
		''' <param name="imageKey">Der Bildschlüssel aus der ImageList.</param>
		''' <returns>Der Dateneintrag für spätere Aktualisierungen.</returns>
		Private Function AddItem(name As String, created As System.DateTime, lastAccess As System.DateTime,
					   lastWrite As System.DateTime, sizeText As String, size As System.Nullable(Of System.Int64),
					   typeText As String, imageKey As String, info As System.IO.FileSystemInfo) As FileEntry

			Dim entry As New FileEntry({name, typeText, sizeText,
				created.ToString("g", Globalization.CultureInfo.CurrentCulture),
				lastAccess.ToString("g", Globalization.CultureInfo.CurrentCulture),
				lastWrite.ToString("g", Globalization.CultureInfo.CurrentCulture)},
									   imageKey, created, lastAccess, lastWrite, size) With {.Info = info}

			For Each column As FileListColumn In Me._columns.Where(Function(candidate) candidate.IsCustom)
				UpdateCustomValue(entry, column)
			Next

			Me._entries.Add(entry)
			If Not Me.listViewEntries.VirtualMode Then Me.AddListViewItem(entry)
			Return entry

		End Function

		''' <summary>Liest verfügbare Einträge einzeln und behält Ergebnisse bei Aufzählungs- oder Zugriffsfehlern.</summary>
		''' <typeparam name="TInfo">Der Dateisystemtyp der aufzuzählenden Einträge.</typeparam>
		''' <typeparam name="TResult">Der Typ der aufbereiteten Metadaten.</typeparam>
		''' <param name="source">Erzeugt die Dateisystemaufzählung.</param>
		''' <param name="readEntry">Liest die Metadaten eines einzelnen Eintrags.</param>
		''' <param name="path">Der Pfad der aufgezählten Quelle für die Fehlerdiagnose.</param>
		''' <param name="cancellationToken">Bricht die Verarbeitung bei einem Ordnerwechsel ab.</param>
		''' <returns>Alle bis zum Abbruch der Aufzählung erfolgreich gelesenen Einträge.</returns>
		Friend Shared Function ReadAvailableEntries(Of TInfo As System.IO.FileSystemInfo, TResult)(
			source As System.Func(Of System.Collections.Generic.IEnumerable(Of TInfo)),
			readEntry As System.Func(Of TInfo, TResult), path As String,
			cancellationToken As CancellationToken) As System.Collections.Generic.List(Of TResult)

			Dim results As New System.Collections.Generic.List(Of TResult)()
			Try
				cancellationToken.ThrowIfCancellationRequested()
				For Each entry As TInfo In source()
					cancellationToken.ThrowIfCancellationRequested()
					Try
						results.Add(readEntry(entry))
					Catch ex As System.Exception When TypeOf ex Is System.IO.IOException OrElse TypeOf ex Is System.UnauthorizedAccessException OrElse TypeOf ex Is System.Security.SecurityException
						cancellationToken.ThrowIfCancellationRequested()
						System.Diagnostics.Trace.TraceError("Eintrag '{0}' konnte nicht gelesen werden: {1}", entry.FullName, ex)
					End Try
				Next
			Catch ex As System.Exception When TypeOf ex Is System.IO.IOException OrElse TypeOf ex Is System.UnauthorizedAccessException OrElse TypeOf ex Is System.Security.SecurityException
				cancellationToken.ThrowIfCancellationRequested()
				System.Diagnostics.Trace.TraceError("Einträge in '{0}' konnten nicht vollständig aufgezählt werden: {1}", path, ex)
			End Try
			Return results
		End Function

		''' <summary>Aktualisiert einen Dateisystemeintrag und meldet zwischenzeitlich entfernte Einträge.</summary>
		''' <param name="entry">Der vor dem Lesen zu aktualisierende Eintrag.</param>
		''' <exception cref="System.IO.FileNotFoundException">Der Eintrag ist nicht mehr verfügbar.</exception>
		Private Shared Sub RefreshFileSystemEntry(entry As System.IO.FileSystemInfo)
			entry.Refresh()
			If Not entry.Exists Then Throw New System.IO.FileNotFoundException("Der Dateisystemeintrag ist nicht verfügbar.", entry.FullName)
		End Sub

		''' <summary>Registriert die vom Designer erzeugten Standardspalten mit unveränderlichen Schlüsseln.</summary>
		Private Sub InitializeColumns()
			Me.AddStandardColumn("Name", Me.HeaderName)
			Me.AddStandardColumn("Type", Me.HeaderType)
			Me.AddStandardColumn("Size", Me.HeaderSize)
			Me.AddStandardColumn("Created", Me.HeaderCreated)
			Me.AddStandardColumn("LastAccess", Me.HeaderLastAccess)
			Me.AddStandardColumn("LastWrite", Me.HeaderLastWrite)
		End Sub

		''' <summary>Verknüpft eine Standardspalte mit ihrem vorhandenen Spaltenkopf.</summary>
		''' <param name="key">Der stabile Schlüssel der Spalte.</param>
		''' <param name="header">Der vom Designer erzeugte Spaltenkopf.</param>
		Private Sub AddStandardColumn(key As String, header As ColumnHeader)
			Dim column As New FileListColumn(key, False, header, Nothing)
			Me._columns.Add(column)
		End Sub

		''' <summary>Sucht einen registrierten Deskriptor und meldet unbekannte Schlüssel.</summary>
		''' <param name="key">Der Schlüssel der gesuchten Spalte.</param>
		''' <returns>Der zugehörige Deskriptor.</returns>
		''' <exception cref="ArgumentException">Der Schlüssel ist nicht registriert.</exception>
		Private Function RequireColumn(key As String) As FileListColumn
			System.ArgumentNullException.ThrowIfNull(key)
			Dim column As FileListColumn = Me._columns.FirstOrDefault(Function(candidate) String.Equals(candidate.Key, key, System.StringComparison.Ordinal))
			If column Is Nothing Then Throw New System.ArgumentException("Unbekannter Spaltenschlüssel.", NameOf(key))
			Return column
		End Function

		''' <summary>Berechnet und speichert den Callback-Wert, ohne andere Einträge bei Callback-Fehlern zu verlieren.</summary>
		''' <param name="entry">Der betroffene Dateisystemeintrag.</param>
		''' <param name="column">Die benutzerdefinierte Spalte.</param>
		Private Shared Sub UpdateCustomValue(entry As FileEntry, column As FileListColumn)
			Try
				entry.CustomTexts(column.Key) = If(column.ValueProvider(entry.Info), String.Empty)
			Catch ex As System.Exception
				System.Diagnostics.Trace.TraceError("Wert der Spalte '{0}' für '{1}' konnte nicht berechnet werden: {2}", column.Key, entry.Info.FullName, ex)
				entry.CustomTexts(column.Key) = String.Empty
			End Try
		End Sub

		''' <summary>Ermittelt den gespeicherten Text einer Standardspalte anhand ihres Schlüssels.</summary>
		''' <param name="entry">Der darzustellende Datei- oder Ordnereintrag.</param>
		''' <param name="key">Der stabile Schlüssel der Spalte.</param>
		''' <returns>Der Anzeigetext oder eine leere Zeichenfolge für einen unbekannten Schlüssel.</returns>
		Private Shared Function GetEntryText(entry As FileEntry, key As String) As String
			Select Case key
				Case "Name"
					Return entry.Texts(0)
				Case "Type"
					Return entry.Texts(1)
				Case "Size"
					Return entry.Texts(2)
				Case "Created"
					Return entry.Texts(3)
				Case "LastAccess"
					Return entry.Texts(4)
				Case "LastWrite"
					Return entry.Texts(5)
				Case Else
					Dim result As String = Nothing
					Return If(entry.CustomTexts.TryGetValue(key, result), result, String.Empty)
			End Select
		End Function

		''' <summary>Erzeugt einen ListView-Eintrag aus den gespeicherten Anzeigedaten.</summary>
		''' <param name="entry">Der darzustellende Dateneintrag.</param>
		''' <returns>Ein neuer ListView-Eintrag.</returns>
		Private Function CreateListViewItem(entry As FileEntry) As ListViewItem
			Dim item As New ListViewItem(GetEntryText(entry, Me.GetColumnKey(Me.listViewEntries.Columns(0)))) With {.ImageKey = entry.ImageKey, .Tag = entry}
			For index As Int32 = 1 To Me.listViewEntries.Columns.Count - 1
				Dim unused = item.SubItems.Add(GetEntryText(entry, Me.GetColumnKey(Me.listViewEntries.Columns(index))))
			Next
			Return item
		End Function

		''' <summary>Fügt im nichtvirtuellen Modus eine Darstellung hinzu.</summary>
		''' <param name="entry">Der darzustellende Dateneintrag.</param>
		Private Sub AddListViewItem(entry As FileEntry)
			Dim item As ListViewItem = Me.CreateListViewItem(entry)
			Me._items.Add(entry, item)
			Dim unused = Me.listViewEntries.Items.Add(item)
		End Sub

		''' <summary>Ermittelt die ausgewählten Dateneinträge vor einer Neuordnung.</summary>
		''' <returns>Die aktuell ausgewählten Einträge.</returns>
		Private Function GetSelectedEntries() As System.Collections.Generic.List(Of FileEntry)
			Return If(Me.listViewEntries.VirtualMode,
				Me.listViewEntries.SelectedIndices.Cast(Of Int32)().Select(Function(index) Me._entries(index)).ToList(),
				Me._items.Where(Function(pair) pair.Value.Selected).Select(Function(pair) pair.Key).ToList())
		End Function

		''' <summary>Stellt die Auswahl anhand der Dateneinträge wieder her.</summary>
		''' <param name="selected">Die zuvor ausgewählten Einträge.</param>
		Private Sub RestoreSelection(selected As System.Collections.Generic.List(Of FileEntry))
			If selected.Count = 0 Then Return
			If Me.listViewEntries.VirtualMode Then
				Dim selectedSet As New System.Collections.Generic.HashSet(Of FileEntry)(selected)
				For index As Int32 = 0 To Me._entries.Count - 1
					If selectedSet.Contains(Me._entries(index)) Then Me.listViewEntries.Items(index).Selected = True
				Next
			Else
				For Each entry In selected
					Me._items(entry).Selected = True
				Next
			End If
		End Sub

		''' <summary>Aktualisiert die Größenanzeige in der Datenquelle und im aktiven Darstellungsmodus.</summary>
		''' <param name="entry">Der zu aktualisierende Ordner.</param>
		''' <param name="sizeText">Der formatierte Größen- oder Fehlertext.</param>
		''' <param name="size">Die Größe in Bytes oder Nothing bei einem Fehler.</param>
		Private Sub UpdateEntrySize(entry As FileEntry, sizeText As String, size As System.Nullable(Of System.Int64))
			entry.Texts(2) = sizeText
			entry.Size = size
			If Me.listViewEntries.VirtualMode Then
				Me.listViewEntries.Invalidate()
			Else
				Dim header As ColumnHeader = Me.GetColumnByKey("Size")
				If header IsNot Nothing AndAlso header.Index >= 0 Then Me._items(entry).SubItems(header.Index).Text = sizeText
			End If
		End Sub

		''' <summary>
		''' Bricht laufende Ladevorgänge ab, nachdem das Control freigegeben wurde.
		''' </summary>
		Private Sub FileList_Disposed(sender As Object, e As System.EventArgs) Handles Me.Disposed

			If Me._loadCancellation IsNot Nothing Then Me._loadCancellation.Cancel()
			If Me._columnMenuWindow IsNot Nothing AndAlso Me._columnMenuWindow.Handle <> IntPtr.Zero Then Me._columnMenuWindow.ReleaseHandle()
			Me._columnMenu.Dispose()

		End Sub

		''' <summary>
		''' Wendet die aktuelle Sortierkonfiguration auf den ListView an.
		''' </summary>
		Private Sub ApplyCurrentSort()

			Dim column As FileListColumn = Me.RequireColumn(Me.GetColumnKey(Me.listViewEntries.Columns(Me._sortColumn)))
			Dim comparer As ListViewColumnComparer = If(column.IsCustom, New ListViewColumnComparer(column.Key, Me._sortOrder), New ListViewColumnComparer(Me._sortColumn, Me._sortOrder))
			If Me.listViewEntries.VirtualMode Then
				Dim selected As System.Collections.Generic.List(Of FileEntry) = Me.GetSelectedEntries()
				Me.listViewEntries.SelectedIndices.Clear()
				Me._entries.Sort(comparer)
				Me.RestoreSelection(selected)
				Me.listViewEntries.Invalidate()
			Else
				Me.listViewEntries.ListViewItemSorter = comparer
				Me.listViewEntries.Sort()
			End If

		End Sub

		''' <summary>
		''' Gibt den aktuellen Zustand der Spaltenreihenfolge als durch Semikolons getrennte Zeichenfolge zurück.
		''' </summary>
		''' <returns>Ein String mit der Spaltenreihenfolge oder eine leere Zeichenfolge.</returns>
		Private Function GetColumnOrderState() As String

			' Wenn keine Spalten vorhanden sind, gebe leere Zeichenfolge zurück
			If Me.listViewEntries.Columns.Count = 0 Then
				Return String.Empty
			End If

			' Hole alle Spalten, sortiere sie nach ihrem DisplayIndex und erstelle einen String
			Return ColumnOrderVersion & ";" & String.Join(";", Enumerable.Range(0, Me.listViewEntries.Columns.Count).Select(Function(i) Me.listViewEntries.Columns(i)).OrderBy(Function(column) column.DisplayIndex).Select(Function(column) Me.GetColumnKey(column)))

		End Function

		''' <summary>
		''' Validiert einen aktuellen oder unversionierten Zustand vollständig vor der Anwendung.
		''' </summary>
		''' <param name="orderState">Der gespeicherte Zustand mit optionaler Versionskennung.</param>
		''' <param name="targetOrder">Die validierten Spalten oder Nothing bei ungültigem Zustand.</param>
		''' <returns>True, wenn der Zustand vollständig und unterstützt ist.</returns>
		Private Function TryGetColumnOrder(orderState As String, ByRef targetOrder As System.Collections.Generic.List(Of ColumnHeader)) As Boolean
			targetOrder = Nothing
			If String.IsNullOrWhiteSpace(orderState) OrElse Me.listViewEntries.Columns.Count = 0 Then
				Return False
			End If

			Dim tokens As String() = orderState.Split(";"c).Select(Function(token) token.Trim()).ToArray()
			If tokens.Length = Me.listViewEntries.Columns.Count + 1 Then
				If Not String.Equals(tokens(0), ColumnOrderVersion, System.StringComparison.Ordinal) Then Return False
				tokens = tokens.Skip(1).ToArray()
			End If
			If tokens.Length <> Me.listViewEntries.Columns.Count Then
				Return False
			End If

			Dim columns As New System.Collections.Generic.List(Of ColumnHeader)(tokens.Length)
			For Each token As String In tokens
				Dim column As ColumnHeader = Me.GetColumnByKey(token)
				If column Is Nothing OrElse columns.Contains(column) Then Return False
				columns.Add(column)
			Next
			targetOrder = columns
			Return True
		End Function

		''' <summary>Wendet eine vollständig validierte Spaltenreihenfolge ohne Zwischenpersistenz an.</summary>
		''' <param name="targetOrder">Die Spalten in der gewünschten Anzeigereihenfolge.</param>
		Private Sub ApplyColumnOrder(targetOrder As System.Collections.Generic.List(Of ColumnHeader))
			Me._applyingColumnOrder = True
			Try
				For displayIndex As System.Int32 = 0 To targetOrder.Count - 1
					targetOrder(displayIndex).DisplayIndex = displayIndex
				Next
			Finally
				Me._applyingColumnOrder = False
			End Try
		End Sub

		''' <summary>
		''' Lädt die gespeicherte Spaltenreihenfolge aus den Anwendungseinstellungen.
		''' </summary>
		Private Sub LoadColumnOrderFromSettings()

			Try

				' Hole die gespeicherte Spaltenreihenfolge aus den Einstellungen
				Dim savedState As String = My.Settings.ListViewColumnOrder
				If String.IsNullOrWhiteSpace(savedState) Then
					Return
				End If

				If savedState.StartsWith(ColumnConfigurationVersion & ";", System.StringComparison.Ordinal) Then
					Dim columns As System.Collections.Generic.List(Of SavedColumn) = Nothing
					If Not TryParseColumnConfiguration(savedState, columns) Then
						System.Diagnostics.Trace.TraceWarning("Ungültige Spaltenkonfiguration; die Standardeinstellungen bleiben erhalten.")
						Return
					End If
					Me._savedColumns.AddRange(columns)
					Me.ApplySavedColumns()
					If Me._autoResizeColumnsEnabled AndAlso Me.listViewEntries.IsHandleCreated Then Me.AdjustColumnWidths()
				Else
					Me.ColumnOrderState = savedState
				End If

			Catch ex As System.Configuration.ConfigurationErrorsException
				System.Diagnostics.Trace.TraceError("Spaltenreihenfolge konnte nicht geladen werden: {0}", ex)
			Catch ex As System.IO.IOException
				System.Diagnostics.Trace.TraceError("Spaltenreihenfolge konnte nicht geladen werden: {0}", ex)
			Catch ex As System.UnauthorizedAccessException
				System.Diagnostics.Trace.TraceError("Spaltenreihenfolge konnte nicht geladen werden: {0}", ex)
			Catch ex As System.Security.SecurityException
				System.Diagnostics.Trace.TraceError("Spaltenreihenfolge konnte nicht geladen werden: {0}", ex)
			End Try

		End Sub

		''' <summary>
		''' Speichert die aktuelle Spaltenreihenfolge in den Anwendungseinstellungen.
		''' </summary>
		Private Sub SaveColumnOrderToSettings()

			If Me.listViewEntries.Columns.Count = 0 Then
				Return
			End If

			Try

				' Hole den aktuellen Zustand und speichere ihn
				My.Settings.ListViewColumnOrder = Me.GetColumnConfiguration()
				My.Settings.Save()

			Catch ex As System.Configuration.ConfigurationErrorsException
				System.Diagnostics.Trace.TraceError("Spaltenreihenfolge konnte nicht gespeichert werden: {0}", ex)
			Catch ex As System.IO.IOException
				System.Diagnostics.Trace.TraceError("Spaltenreihenfolge konnte nicht gespeichert werden: {0}", ex)
			Catch ex As System.UnauthorizedAccessException
				System.Diagnostics.Trace.TraceError("Spaltenreihenfolge konnte nicht gespeichert werden: {0}", ex)
			Catch ex As System.Security.SecurityException
				System.Diagnostics.Trace.TraceError("Spaltenreihenfolge konnte nicht gespeichert werden: {0}", ex)
			End Try

		End Sub

		''' <summary>
		''' Passt die Breite aller Spalten basierend auf dem Inhalt und der Kopfzeile an.
		''' </summary>
		Private Sub AdjustColumnWidths()

			If Me.listViewEntries.Columns.Count = 0 Then
				Return
			End If

			' Iteriere durch jede Spalte
			For columnIndex As System.Int32 = 0 To Me.listViewEntries.Columns.Count - 1
				Dim descriptor As FileListColumn = Me.RequireColumn(Me.GetColumnKey(Me.listViewEntries.Columns(columnIndex)))
				If Not descriptor.Visible Then Continue For

				' Passe zuerst auf Inhalts-Größe an und speichere die Breite
				Me.listViewEntries.AutoResizeColumn(columnIndex, ColumnHeaderAutoResizeStyle.ColumnContent)
				Dim contentWidth As System.Int32 = Me.listViewEntries.Columns(columnIndex).Width

				' Passe dann auf Header-Größe an
				Me.listViewEntries.AutoResizeColumn(columnIndex, ColumnHeaderAutoResizeStyle.HeaderSize)
				Dim headerWidth As System.Int32 = Me.listViewEntries.Columns(columnIndex).Width

				' Setze die Spaltenbreite auf das Maximum von Inhalt und Header
				Me.listViewEntries.Columns(columnIndex).Width = System.Math.Max(contentWidth, headerWidth)

			Next

		End Sub

		''' <summary>
		''' Initialisiert die Bildunterstützung mit Ordner- und Dateisymbolen.
		''' </summary>
		Private Sub InitializeImageSupport()

			' Konfiguriere die ImageList mit 32-Bit Farben und 16x16 Pixel Größe
			Me._entryImageList.ColorDepth = ColorDepth.Depth32Bit
			Me._entryImageList.ImageSize = New Size(16, 16)

			' Füge die ImageList zum ListView hinzu
			Me.listViewEntries.SmallImageList = Me._entryImageList

			' Füge die Standard-Symbole hinzu
			Me.AddImageIfMissing(FolderImageKey, GetSmallSystemIcon("folder", NativeMethods.FILE_ATTRIBUTE_DIRECTORY))
			Me.AddImageIfMissing(DefaultFileImageKey, GetSmallSystemIcon("file", NativeMethods.FILE_ATTRIBUTE_NORMAL))

		End Sub

		''' <summary>
		''' Holt den Bildschlüssel für eine Datei basierend auf ihrer Erweiterung. Wenn das Symbol noch nicht in der
		''' ImageList vorhanden ist, wird es hinzugefügt.
		''' </summary>
		''' <param name="file">Das <see cref="System.IO.FileInfo"/>-Objekt der Datei.</param>
		''' <returns>Der Bildschlüssel aus der ImageList.</returns>
		Private Function GetFileImageKey(file As System.IO.FileInfo) As String

			' Verwende die Dateierweiterung als Schlüssel, oder den Standard-Dateischlüssel
			Dim key As String = If(String.IsNullOrWhiteSpace(file.Extension), DefaultFileImageKey, file.Extension.ToLowerInvariant())

			' Wenn das Bild bereits vorhanden ist, gebe den Schlüssel zurück
			If Me._entryImageList.Images.ContainsKey(key) Then
				Return key
			End If

			' Hole das Symbol für den Dateityp vom System
			Dim icon = If(key = DefaultFileImageKey,
				GetSmallSystemIcon("file", NativeMethods.FILE_ATTRIBUTE_NORMAL),
				GetSmallSystemIcon("*" & key, NativeMethods.FILE_ATTRIBUTE_NORMAL))

			' Füge das Symbol zur ImageList hinzu
			Me.AddImageIfMissing(key, icon)
			Return key

		End Function

		''' <summary>
		''' Fügt ein Bild zur ImageList hinzu, wenn es noch nicht vorhanden ist.
		''' </summary>
		''' <param name="key">Der Schlüssel für das Bild.</param>
		''' <param name="icon">Das Icon-Objekt, das hinzugefügt werden soll.</param>
		<CodeAnalysis.SuppressMessage("Style", "IDE0031:NULL-Weitergabe verwenden", Justification:="<Ausstehend>")>
		Private Sub AddImageIfMissing(key As String, icon As Icon)

			' Prüfe, ob das Bild bereits vorhanden ist
			If Me._entryImageList.Images.ContainsKey(key) Then
				' Wenn ja, gebe den Speicher des Icons frei und kehre zurück
				If icon IsNot Nothing Then
					icon.Dispose()
				End If
				Return
			End If

			' Wenn das Icon null ist, verwende einen Fallback
			If icon Is Nothing Then
				Dim fallback As Bitmap = SystemIcons.Application.ToBitmap()
				Me._entryImageList.Images.Add(key, fallback)
				Return
			End If

			' Konvertiere das Icon zu einer Bitmap und füge es hinzu
			Dim bitmap As Bitmap = icon.ToBitmap()
			Me._entryImageList.Images.Add(key, bitmap)
			icon.Dispose()

		End Sub

		''' <summary>
		''' Holt das Symbol einer Datei oder eines Ordners vom System. Verwendet Windows-API-Aufrufe
		''' (<c>SHGetFileInfo</c>), um das Symbol zu beschaffen.
		''' </summary>
		''' <param name="path">Pfad, Dateiname oder Suchmuster (z. B. <c>*.txt</c>).</param>
		''' <param name="fileAttributes">Die Dateiattribute (z. B. <c>FILE_ATTRIBUTE_DIRECTORY</c>).</param>
		''' <returns>
		''' Ein geklontes <see cref="Icon"/> oder <c>Nothing</c>, wenn kein Symbol ermittelt werden konnte.
		''' </returns>
		Private Shared Function GetSmallSystemIcon(path As String, fileAttributes As System.UInt32) As Icon

			' Erstelle eine SHFILEINFO-Struktur für die API-Aufrufe
			Dim fileInfo As New NativeMethods.SHFILEINFO()

			' Rufe SHGetFileInfo auf um das Symbol zu erhalten
			Dim result As System.IntPtr = NativeMethods.SHGetFileInfo(
			path, fileAttributes, fileInfo,
			CUInt(System.Runtime.InteropServices.Marshal.SizeOf(fileInfo)),
			NativeMethods.SHGFI_ICON Or NativeMethods.SHGFI_SMALLICON Or NativeMethods.SHGFI_USEFILEATTRIBUTES)

			' Prüfe auf Fehler
			If result = System.IntPtr.Zero OrElse fileInfo.hIcon = System.IntPtr.Zero Then
				Return Nothing
			End If

			Dim icon As Icon = Nothing

			Try

				' Das Icon wird geklont, damit es nach dem Freigeben des nativen Handles weiter gültig bleibt.
				icon = DirectCast(Icon.FromHandle(fileInfo.hIcon).Clone(), Icon)

			Finally

				' Gebe das Handle frei
				Dim unused = NativeMethods.DestroyIcon(fileInfo.hIcon)

			End Try

			Return icon

		End Function

		''' <summary>
		''' Berechnet die Größe der unmittelbar im Verzeichnis enthaltenen Dateien.
		''' </summary>
		''' <param name="directory">Das DirectoryInfo-Objekt des Verzeichnisses.</param>
		''' <param name="cancellationToken">Bricht die Berechnung beim Wechsel des Startordners ab.</param>
		''' <returns>Die Größe der unmittelbar enthaltenen Dateien in Bytes.</returns>
		Private Shared Function GetDirectorySizeSafe(directory As System.IO.DirectoryInfo, cancellationToken As CancellationToken) As System.Int64

			Dim total As System.Int64 = 0
			For Each file In directory.EnumerateFiles()
				cancellationToken.ThrowIfCancellationRequested()
				total += file.Length
			Next
			Return total

		End Function

		''' <summary>
		''' Gibt die Dateityp-Beschreibung für eine Datei zurück.
		''' </summary>
		''' <param name="file">Das FileInfo-Objekt der Datei.</param>
		''' <returns>Eine Zeichenfolge mit der Dateityp-Beschreibung.</returns>
		Private Shared Function GetFileType(file As System.IO.FileInfo) As String

			' Wenn keine Erweiterung vorhanden ist, gebe "Datei" zurück
			If String.IsNullOrWhiteSpace(file.Extension) Then
				Return "Datei"
			End If

			' Gebe die Erweiterung in Großbuchstaben mit "-Datei" zurück
			Return file.Extension.ToUpperInvariant() & "-Datei"

		End Function

		''' <summary>
		''' Formatiert eine Byte-Größe in ein lesbares Format (B, KB, MB, GB, TB).
		''' </summary>
		''' <param name="bytes">Die Größe in Bytes.</param>
		''' <returns>Die formatierte Größe als Zeichenfolge.</returns>
		Private Shared Function FormatSize(bytes As System.Int64) As String

			' Definiere die Einheiten
			Dim units As String() = {"B", "KB", "MB", "GB", "TB"}
			Dim size As Double = bytes
			Dim unitIndex As System.Int32 = 0

			' Konvertiere die Größe in die passende Einheit
			While size >= 1024 AndAlso unitIndex < units.Length - 1
				size /= 1024
				unitIndex += 1
			End While

			' Gebe die formatierte Größe mit 2 Dezimalstellen zurück
			Return size.ToString("N2", Globalization.CultureInfo.CurrentCulture) & " " & units(unitIndex)

		End Function

		''' <summary>
		''' Gibt den Schlüssel einer Spalte basierend auf ihrem ColumnHeader-Objekt zurück.
		''' </summary>
		''' <param name="column">Das ColumnHeader-Objekt.</param>
		''' <returns>Ein String-Schlüssel für die Spalte.</returns>
		Private Function GetColumnKey(column As ColumnHeader) As String
			Dim descriptor As FileListColumn = Me._columns.FirstOrDefault(Function(candidate) candidate.Header Is column)
			Return If(descriptor Is Nothing, String.Empty, descriptor.Key)
		End Function

		''' <summary>
		''' Gibt das ColumnHeader-Objekt für einen gegebenen Spaltenschlüssel zurück.
		''' </summary>
		''' <param name="key">Der Spaltenschlüssel (z.B. "Name", "Type").</param>
		''' <returns>Das ColumnHeader-Objekt oder Nothing, wenn nicht gefunden.</returns>
		Private Function GetColumnByKey(key As String) As ColumnHeader
			Dim descriptor As FileListColumn = Me._columns.FirstOrDefault(Function(candidate) String.Equals(candidate.Key, key.Trim(), System.StringComparison.Ordinal))
			Return descriptor?.Header
		End Function

#End Region

#Region "Ereignisbehandlungen"

		''' <summary>
		''' Behandelt das StartFolderChanged-Event und lädt die Einträge aus dem Startordner. Sortiert die Einträge und
		''' passt die Spaltenbreiten an.
		''' </summary>
		Private Async Sub FileList_StartFolderChanged(sender As Object, e As System.EventArgs) Handles Me.StartFolderChanged

			If Me._loadCancellation IsNot Nothing Then Me._loadCancellation.Cancel()
			If Me.listViewEntries.VirtualMode Then
				Me.listViewEntries.VirtualListSize = 0
			Else
				Me.listViewEntries.Items.Clear()
			End If
			Me._entries.Clear()
			Me._items.Clear()
			If Not Me.IsHandleCreated OrElse Me.IsDisposed OrElse String.IsNullOrWhiteSpace(Me._startFolder) Then Return

			Dim cancellation As New CancellationTokenSource()
			Me._loadCancellation = cancellation
			Dim token As CancellationToken = cancellation.Token
			Dim path As String = Me._startFolder

			Try
				Dim directory As New System.IO.DirectoryInfo(path)
				Dim entries = Await Task.Run(Function()
												 token.ThrowIfCancellationRequested()
												 Dim directories = ReadAvailableEntries(
													 Function() directory.EnumerateDirectories(),
													 Function(d)
														 RefreshFileSystemEntry(d)
														 Return New With {.Info = d, .Created = d.CreationTime, .LastAccess = d.LastAccessTime, .LastWrite = d.LastWriteTime}
													 End Function, path, token)
												 Dim files = ReadAvailableEntries(
													 Function() directory.EnumerateFiles(),
													 Function(f)
														 RefreshFileSystemEntry(f)
														 Return New With {.Info = f, .Created = f.CreationTime, .LastAccess = f.LastAccessTime, .LastWrite = f.LastWriteTime, .Size = f.Length}
													 End Function, path, token)
												 Return New With {
													 .Directories = directories.OrderBy(Function(d) d.Info.Name, System.StringComparer.CurrentCultureIgnoreCase).ToArray(),
													 .Files = files.OrderBy(Function(f) f.Info.Name, System.StringComparer.CurrentCultureIgnoreCase).ToArray()}
											 End Function, token)
				token.ThrowIfCancellationRequested()
				Dim directoryItems As New System.Collections.Generic.List(Of System.Collections.Generic.KeyValuePair(Of System.IO.DirectoryInfo, FileEntry))()
				Me.listViewEntries.BeginUpdate()
				Try
					For Each entry In entries.Directories
						Dim item As FileEntry = Me.AddItem(entry.Info.Name, entry.Created, entry.LastAccess, entry.LastWrite, "Wird berechnet…", Nothing, "Ordner", FolderImageKey, entry.Info)
						directoryItems.Add(New System.Collections.Generic.KeyValuePair(Of System.IO.DirectoryInfo, FileEntry)(entry.Info, item))
					Next
					For Each entry In entries.Files
						Dim unused = Me.AddItem(entry.Info.Name, entry.Created, entry.LastAccess, entry.LastWrite, FormatSize(entry.Size), entry.Size, GetFileType(entry.Info), Me.GetFileImageKey(entry.Info), entry.Info)
					Next
					Me.ApplyCurrentSort()
					If Me.listViewEntries.VirtualMode Then Me.listViewEntries.VirtualListSize = Me._entries.Count
					If Me._autoResizeColumnsEnabled Then Me.AdjustColumnWidths()
				Finally
					Me.listViewEntries.EndUpdate()
				End Try

				For Each entry In directoryItems
					token.ThrowIfCancellationRequested()
					Try
						Dim size As System.Int64 = Await Task.Run(Function() GetDirectorySizeSafe(entry.Key, token), token)
						token.ThrowIfCancellationRequested()
						Me.UpdateEntrySize(entry.Value, FormatSize(size), size)
					Catch ex As System.IO.IOException
						token.ThrowIfCancellationRequested()
						System.Diagnostics.Trace.TraceError("Ordnergröße für '{0}' konnte nicht berechnet werden: {1}", entry.Key.FullName, ex)
						Me.UpdateEntrySize(entry.Value, "Nicht verfügbar", Nothing)
					Catch ex As System.UnauthorizedAccessException
						token.ThrowIfCancellationRequested()
						System.Diagnostics.Trace.TraceError("Ordnergröße für '{0}' konnte nicht berechnet werden: {1}", entry.Key.FullName, ex)
						Me.UpdateEntrySize(entry.Value, "Nicht verfügbar", Nothing)
					Catch ex As System.Security.SecurityException
						token.ThrowIfCancellationRequested()
						System.Diagnostics.Trace.TraceError("Ordnergröße für '{0}' konnte nicht berechnet werden: {1}", entry.Key.FullName, ex)
						Me.UpdateEntrySize(entry.Value, "Nicht verfügbar", Nothing)
					End Try
				Next
				Me.ApplyCurrentSort()
				If Me._autoResizeColumnsEnabled Then Me.AdjustColumnWidths()
			Catch ex As OperationCanceledException When token.IsCancellationRequested
				' Ein neuer Ladevorgang ersetzt die Ergebnisse des vorherigen.
			Catch ex As System.IO.IOException
				System.Diagnostics.Trace.TraceError("Ordner '{0}' konnte nicht geladen werden: {1}", path, ex)
			Catch ex As System.UnauthorizedAccessException
				System.Diagnostics.Trace.TraceError("Ordner '{0}' konnte nicht geladen werden: {1}", path, ex)
			Catch ex As System.Security.SecurityException
				System.Diagnostics.Trace.TraceError("Ordner '{0}' konnte nicht geladen werden: {1}", path, ex)
			Catch ex As System.ArgumentException
				System.Diagnostics.Trace.TraceError("Ungültiger Ordnerpfad '{0}': {1}", path, ex)
			Catch ex As System.NotSupportedException
				System.Diagnostics.Trace.TraceError("Nicht unterstützter Ordnerpfad '{0}': {1}", path, ex)
			Finally
				If Me._loadCancellation Is cancellation Then Me._loadCancellation = Nothing
				cancellation.Dispose()
			End Try

		End Sub

		''' <summary>Lädt einen vor der Handle-Erzeugung gesetzten Startordner.</summary>
		Private Sub FileList_HandleCreated(sender As Object, e As System.EventArgs) Handles Me.HandleCreated
			If Not String.IsNullOrWhiteSpace(Me._startFolder) Then RaiseEvent StartFolderChanged(Me, System.EventArgs.Empty)
		End Sub

		''' <summary>Verhindert Aktualisierungen für ein nicht mehr vorhandenes Fensterhandle.</summary>
		Private Sub FileList_HandleDestroyed(sender As Object, e As System.EventArgs) Handles Me.HandleDestroyed
			If Me._loadCancellation IsNot Nothing Then Me._loadCancellation.Cancel()
		End Sub

		''' <summary>Erzeugt im virtuellen Modus nur den vom ListView angeforderten Eintrag.</summary>
		''' <param name="sender">Der anfordernde ListView.</param>
		''' <param name="e">Enthält den angeforderten Index und das Ergebnis.</param>
		Private Sub ListViewEntries_RetrieveVirtualItem(sender As Object, e As RetrieveVirtualItemEventArgs) Handles listViewEntries.RetrieveVirtualItem
			e.Item = Me.CreateListViewItem(Me._entries(e.ItemIndex))
		End Sub

		''' <summary>Ermöglicht die Textsuche in der virtuellen Datenquelle.</summary>
		''' <param name="sender">Der suchende ListView.</param>
		''' <param name="e">Beschreibt Suchtext, Startposition und Suchoptionen.</param>
		Private Sub ListViewEntries_SearchForVirtualItem(sender As Object, e As SearchForVirtualItemEventArgs) Handles listViewEntries.SearchForVirtualItem
			If Not e.IsTextSearch Then Return
			For index As Int32 = e.StartIndex To Me._entries.Count - 1
				Dim lastColumn As Int32 = If(e.IncludeSubItemsInSearch, Me.listViewEntries.Columns.Count - 1, 0)
				For column As Int32 = 0 To lastColumn
					Dim text As String = GetEntryText(Me._entries(index), Me.GetColumnKey(Me.listViewEntries.Columns(column)))
					Dim comparison As Globalization.CompareInfo = Globalization.CultureInfo.CurrentCulture.CompareInfo
					Dim matches As Boolean = If(e.IsPrefixSearch,
						comparison.IsPrefix(text, e.Text, Globalization.CompareOptions.IgnoreCase),
						comparison.Compare(text, e.Text, Globalization.CompareOptions.IgnoreCase) = 0)
					If matches Then
						e.Index = index
						Return
					End If
				Next
			Next
		End Sub

		''' <summary>
		''' Behandelt das ColumnClick-Event zum Sortieren nach Spalten. Wechselt zwischen aufsteigender und absteigender
		''' Sortierung bei wiederholtem Klick.
		''' </summary>
		Private Sub ListViewEntries_ColumnClick(sender As Object, e As ColumnClickEventArgs) Handles listViewEntries.ColumnClick

			' Prüfe, ob auf dieselbe Spalte geklickt wurde
			If e.Column = Me._sortColumn Then

				' Wechsle die Sortierreihenfolge
				Me._sortOrder = If(Me._sortOrder = System.Windows.Forms.SortOrder.Ascending, SortOrder.Descending, SortOrder.Ascending)

			Else

				' Neue Spalte - setze auf aufsteigend
				Me._sortColumn = e.Column
				Me._sortOrder = SortOrder.Ascending

			End If

			' Wende die neue Sortierung an
			Me.ApplyCurrentSort()

		End Sub

		''' <summary>Stellt die Spaltenreihenfolge und gegebenenfalls die automatischen Breiten nach der Handle-Erzeugung her.</summary>
		''' <param name="sender">Die ListView, deren Handle erstellt wurde.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		Private Sub ListViewEntries_HandleCreated(sender As Object, e As System.EventArgs) Handles listViewEntries.HandleCreated

			Me.AttachColumnMenuWindow()
			' Dieser Schritt ist nötig, falls die Reihenfolge vor der Handle-Erzeugung gesetzt wurde.
			Dim targetOrder As System.Collections.Generic.List(Of ColumnHeader) = Nothing
			If Me.TryGetColumnOrder(Me._pendingColumnOrder, targetOrder) Then Me.ApplyColumnOrder(targetOrder)
			If Me._autoResizeColumnsEnabled AndAlso Me._columns.Count = Me.listViewEntries.Columns.Count Then Me.AdjustColumnWidths()

		End Sub

        ''' <summary>Verbindet die Nachrichtenbehandlung mit dem aktuellen ListView-Handle.</summary>
        Private Sub AttachColumnMenuWindow()
            If Me._columnMenuWindow IsNot Nothing AndAlso Me._columnMenuWindow.Handle = IntPtr.Zero Then
                Me._columnMenuWindow.AssignHandle(Me.listViewEntries.Handle)
            End If
        End Sub

        ''' <summary>Öffnet das Spaltenmenü per Tastatur, ohne das reguläre Kontextmenü zu ersetzen.</summary>
        ''' <param name="msg">Die zu verarbeitende Fensternachricht.</param>
        ''' <param name="keyData">Die gedrückte Tastenkombination.</param>
        ''' <returns>True, wenn die Tastenkombination verarbeitet wurde.</returns>
        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            If keyData = (Keys.Control Or Keys.Shift Or Keys.F10) AndAlso Me.listViewEntries.Focused Then
                Dim header As IntPtr = NativeMethods.SendMessage(Me.listViewEntries.Handle, NativeMethods.LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero)
                Dim bounds As NativeMethods.RECT
                If header <> IntPtr.Zero AndAlso NativeMethods.GetWindowRect(header, bounds) Then
                    Me.ShowColumnMenu(New Point(bounds.Left, bounds.Bottom))
                    Return True
                End If
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        ''' <summary>Erstellt Menüeinträge in aktueller Anzeigereihenfolge und öffnet das Menü.</summary>
        ''' <param name="screenPosition">Die gewünschte Position in Bildschirmkoordinaten.</param>
        Private Sub ShowColumnMenu(screenPosition As Point)
            While Me._columnMenu.Items.Count > 0
                Dim oldItem As ToolStripItem = Me._columnMenu.Items(0)
                Me._columnMenu.Items.RemoveAt(0)
                oldItem.Dispose()
            End While
            For Each column As FileListColumn In Me._columns.OrderBy(Function(candidate) candidate.Header.DisplayIndex)
                Dim item As New ToolStripMenuItem(column.HeaderText.Replace("&", "&&", System.StringComparison.Ordinal)) With {
                    .Checked = column.Visible,
                    .Enabled = column.Key <> "Name",
                    .Tag = column.Key,
                    .AccessibleName = column.HeaderText
                }
                AddHandler item.Click, AddressOf Me.ColumnMenuItem_Click
                Dim unused = Me._columnMenu.Items.Add(item)
            Next
            Me._columnMenu.Show(screenPosition)
        End Sub

        ''' <summary>Ändert die Sichtbarkeit der gewählten Spalte und speichert die Konfiguration.</summary>
        ''' <param name="sender">Der gewählte Menüeintrag.</param>
        ''' <param name="e">Die Ereignisdaten.</param>
        Private Sub ColumnMenuItem_Click(sender As Object, e As System.EventArgs)
            Dim item As ToolStripMenuItem = TryCast(sender, ToolStripMenuItem)
            If item Is Nothing Then Return
            Dim key As String = TryCast(item.Tag, String)
            Dim column As FileListColumn = Me._columns.FirstOrDefault(Function(candidate) String.Equals(candidate.Key, key, System.StringComparison.Ordinal))
            If column Is Nothing OrElse column.Key = "Name" Then Return
            Me.SetColumnVisible(column.Key, Not column.Visible)
            Me.SaveColumnOrderToSettings()
        End Sub

        ''' <summary>
        ''' Behandelt das ColumnReordered-Event und speichert die neue Spaltenreihenfolge.
        ''' </summary>
        Private Sub ListViewEntries_ColumnReordered(sender As Object, e As ColumnReorderedEventArgs) Handles listViewEntries.ColumnReordered

            If Me._applyingColumnOrder Then Return
            ' ColumnReordered wird ausgelöst, bevor der neue DisplayIndex übernommen wurde.
            Dim unused = Me.listViewEntries.BeginInvoke(New MethodInvoker(Sub()
                                                                              If Me.IsDisposed OrElse Me.Disposing Then Return
                                                                              Me._pendingColumnOrder = Me.GetColumnOrderState()
                                                                              Me.SaveColumnOrderToSettings()
                                                                          End Sub))

        End Sub

#End Region

        ''' <summary>Erkennt Kontextmenüanforderungen, die vom nativen Spaltenkopf weitergeleitet werden.</summary>
        Private NotInheritable Class ColumnMenuWindow

            Inherits NativeWindow

            ''' <summary>Kennzeichnet die Windows-Nachricht für eine Kontextmenüanforderung.</summary>
            Private Const WmContextMenu As Int32 = &H7B

            ''' <summary>Referenziert das Control für die Anzeige des Menüs.</summary>
            Private ReadOnly _owner As FileList

            ''' <summary>Initialisiert die Nachrichtenbehandlung für ein FileList-Control.</summary>
            ''' <param name="owner">Das zugehörige Control.</param>
            Public Sub New(owner As FileList)
                Me._owner = owner
            End Sub

            ''' <summary>Verarbeitet ausschließlich Kontextmenüanforderungen des Spaltenkopfs.</summary>
            ''' <param name="m">Die empfangene Fensternachricht.</param>
            Protected Overrides Sub WndProc(ByRef m As Message)
                If m.Msg = WmContextMenu Then
                    Dim header As IntPtr = NativeMethods.SendMessage(Me.Handle, NativeMethods.LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero)
                    If header <> IntPtr.Zero AndAlso m.WParam = header Then
                        Dim packed As Int64 = m.LParam.ToInt64()
                        Dim position As Point
                        If packed = -1 Then
                            Dim bounds As NativeMethods.RECT
                            If Not NativeMethods.GetWindowRect(header, bounds) Then Return
                            position = New Point(bounds.Left, bounds.Bottom)
                        Else
                            Dim x As Int32 = CInt(packed And &HFFFFL)
                            Dim y As Int32 = CInt((packed >> 16) And &HFFFFL)
                            If x >= &H8000 Then x -= &H10000
                            If y >= &H8000 Then y -= &H10000
                            position = New Point(x, y)
                        End If
                        Me._owner.ShowColumnMenu(position)
                        Return
                    End If
                End If
                MyBase.WndProc(m)
            End Sub
        End Class

        ''' <summary></summary>
        Private NotInheritable Class SavedColumn

            ''' <summary>Enthält den stabilen Schlüssel.</summary>
            Public ReadOnly Key As String

            ''' <summary>Enthält die gespeicherte Sichtbarkeit.</summary>
            Public ReadOnly Visible As Boolean

            ''' <summary>Enthält die zuletzt sichtbare Breite in Pixeln.</summary>
            Public ReadOnly Width As Int32

            ''' <summary>Initialisiert einen gespeicherten Spaltenzustand.</summary>
            ''' <param name="key">Der stabile Schlüssel.</param>
            ''' <param name="visible">Die gespeicherte Sichtbarkeit.</param>
            ''' <param name="width">Die zuletzt sichtbare Breite.</param>
            Public Sub New(key As String, visible As Boolean, width As Int32)
                Me.Key = key
                Me.Visible = visible
                Me.Width = width
            End Sub

        End Class

        ''' <summary>Speichert einen Spaltenzustand unabhängig von einer konkreten Registrierung.</summary>
        Friend NotInheritable Class FileEntry

            ''' <summary>Stellt den Dateisystemeintrag für benutzerdefinierte Wertanbieter bereit.</summary>
            Public Info As System.IO.FileSystemInfo

            ''' <summary>Speichert Callback-Ergebnisse anhand der stabilen Spaltenschlüssel.</summary>
            Public ReadOnly CustomTexts As New System.Collections.Generic.Dictionary(Of String, String)(System.StringComparer.Ordinal)

            ''' <summary>Enthält die Texte in der Reihenfolge der ListView-Spalten.</summary>
            Public ReadOnly Texts As String()

            ''' <summary>Bezeichnet das Symbol in der gemeinsamen ImageList.</summary>
            Public ReadOnly ImageKey As String

            ''' <summary>Enthält die unformatierten Zeitwerte für die chronologische Sortierung.</summary>
            Public ReadOnly Created As System.DateTime

            ''' <summary>Enthält den letzten Zugriff für die chronologische Sortierung.</summary>
            Public ReadOnly LastAccess As System.DateTime

            ''' <summary>Enthält die letzte Änderung für die chronologische Sortierung.</summary>
            Public ReadOnly LastWrite As System.DateTime

            ''' <summary>Enthält die Größe in Bytes oder Nothing bei ausstehender beziehungsweise fehlgeschlagener Berechnung.</summary>
            Public Size As System.Nullable(Of System.Int64)

            ''' <summary>Erstellt einen Eintrag mit den bereits formatierten Anzeigedaten.</summary>
            ''' <param name="texts">Die Texte der sechs Spalten.</param>
            ''' <param name="imageKey">Der Schlüssel des Symbols.</param>
            ''' <param name="created">Der unformatierte Erstellungszeitpunkt.</param>
            ''' <param name="lastAccess">Der unformatierte letzte Zugriffszeitpunkt.</param>
            ''' <param name="lastWrite">Der unformatierte letzte Änderungszeitpunkt.</param>
            ''' <param name="size">Die Größe in Bytes oder Nothing bei unbekannter Größe.</param>
            Public Sub New(texts As String(), imageKey As String, created As System.DateTime, lastAccess As System.DateTime, lastWrite As System.DateTime, size As System.Nullable(Of System.Int64))
                Me.Texts = texts
                Me.ImageKey = imageKey
                Me.Created = created
                Me.LastAccess = lastAccess
                Me.LastWrite = lastWrite
                Me.Size = size
            End Sub

        End Class

    End Class

End Namespace

