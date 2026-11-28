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

#End Region

#Region "Ereignisse"

        Private Event StartFolderChanged As System.EventHandler

#End Region

#Region "Öffentliche Eigenschaften"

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

        ''' <summary>
        ''' Ruft einen Wert ab, der angibt, ob die automatische Größenanpassung von Spalten aktiviert ist, oder legt
        ''' diesen Wert fest.
        ''' </summary>
        ''' <value>True, wenn die Spaltengröße automatisch angepasst werden soll; andernfalls False.</value>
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
            ' Verknüpft die ImageList mit dem ListView und lädt Standard-Icons.
            Me.InitializeImageSupport()
            ' Stellt ggf. die zuletzt gespeicherte Spaltenreihenfolge wieder her.
            Me.LoadColumnOrderFromSettings()

        End Sub

        ''' <summary>Merkt die aktuelle Reihenfolge vor einer erneuten Handle-Erzeugung.</summary>
        ''' <param name="sender">Der ListView, dessen Handle freigegeben wird.</param>
        ''' <param name="e">Die Ereignisdaten.</param>
        Private Sub ListViewEntries_HandleDestroyed(sender As Object, e As System.EventArgs) Handles listViewEntries.HandleDestroyed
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
        Private Function AddItem(
                       name As String, created As System.DateTime, lastAccess As System.DateTime, lastWrite As System.DateTime,
                       sizeText As String, size As System.Nullable(Of System.Int64), typeText As String, imageKey As String) As FileEntry

            Dim entry As New FileEntry({name, typeText, sizeText,
                created.ToString("g", Globalization.CultureInfo.CurrentCulture),
                lastAccess.ToString("g", Globalization.CultureInfo.CurrentCulture),
                lastWrite.ToString("g", Globalization.CultureInfo.CurrentCulture)}, imageKey, created, lastAccess, lastWrite, size)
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

        ''' <summary>Erzeugt einen ListView-Eintrag aus den gespeicherten Anzeigedaten.</summary>
        ''' <param name="entry">Der darzustellende Dateneintrag.</param>
        ''' <returns>Ein neuer ListView-Eintrag.</returns>
        Private Shared Function CreateListViewItem(entry As FileEntry) As ListViewItem
            Dim item As New ListViewItem(entry.Texts(0)) With {.ImageKey = entry.ImageKey, .Tag = entry}
            item.SubItems.AddRange(entry.Texts.Skip(1).ToArray())
            Return item
        End Function

        ''' <summary>Fügt im nichtvirtuellen Modus eine Darstellung hinzu.</summary>
        ''' <param name="entry">Der darzustellende Dateneintrag.</param>
        Private Sub AddListViewItem(entry As FileEntry)
            Dim item As ListViewItem = CreateListViewItem(entry)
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
                Me._items(entry).SubItems(2).Text = sizeText
            End If
        End Sub

        ''' <summary>
        ''' Bricht laufende Ladevorgänge ab, nachdem das Control freigegeben wurde.
        ''' </summary>
        Private Sub FileList_Disposed(sender As Object, e As System.EventArgs) Handles Me.Disposed

            If Me._loadCancellation IsNot Nothing Then Me._loadCancellation.Cancel()

        End Sub

        ''' <summary>
        ''' Wendet die aktuelle Sortierkonfiguration auf den ListView an.
        ''' </summary>
        Private Sub ApplyCurrentSort()

            Dim comparer As New ListViewColumnComparer(Me._sortColumn, Me._sortOrder)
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

                ' Wende die gespeicherte Reihenfolge an
                Me.ColumnOrderState = savedState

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
                My.Settings.ListViewColumnOrder = Me.GetColumnOrderState()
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

            ' Vergleiche das ColumnHeader-Objekt mit den bekannten Spalten
            Select Case True

                Case column Is Me.HeaderName
                    Return $"Name"

                Case column Is Me.HeaderType
                    Return "Type"

                Case column Is Me.HeaderSize
                    Return "Size"

                Case column Is Me.HeaderCreated
                    Return "Created"

                Case column Is Me.HeaderLastAccess
                    Return "LastAccess"

                Case column Is Me.HeaderLastWrite
                    Return "LastWrite"

                Case Else
                    Return String.Empty

            End Select

        End Function

        ''' <summary>
        ''' Gibt das ColumnHeader-Objekt für einen gegebenen Spaltenschlüssel zurück.
        ''' </summary>
        ''' <param name="key">Der Spaltenschlüssel (z.B. "Name", "Type").</param>
        ''' <returns>Das ColumnHeader-Objekt oder Nothing, wenn nicht gefunden.</returns>
        Private Function GetColumnByKey(key As String) As ColumnHeader

            ' Vergleiche den Schlüssel (ohne zusätzliche Normalisierung) mit den bekannten Spaltennamen.
            Select Case key.Trim()

                Case "Name"
                    Return Me.HeaderName

                Case "Type"
                    Return Me.HeaderType

                Case "Size"
                    Return Me.HeaderSize

                Case "Created"
                    Return Me.HeaderCreated

                Case "LastAccess"
                    Return Me.HeaderLastAccess

                Case "LastWrite"
                    Return Me.HeaderLastWrite

                Case Else
                    Return Nothing

            End Select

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
                        Dim item As FileEntry = Me.AddItem(entry.Info.Name, entry.Created, entry.LastAccess, entry.LastWrite, "Wird berechnet…", Nothing, "Ordner", FolderImageKey)
                        directoryItems.Add(New System.Collections.Generic.KeyValuePair(Of System.IO.DirectoryInfo, FileEntry)(entry.Info, item))
                    Next
                    For Each entry In entries.Files
                        Dim unused = Me.AddItem(entry.Info.Name, entry.Created, entry.LastAccess, entry.LastWrite, FormatSize(entry.Size), entry.Size, GetFileType(entry.Info), Me.GetFileImageKey(entry.Info))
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
            e.Item = CreateListViewItem(Me._entries(e.ItemIndex))
        End Sub

        ''' <summary>Ermöglicht die Textsuche in der virtuellen Datenquelle.</summary>
        ''' <param name="sender">Der suchende ListView.</param>
        ''' <param name="e">Beschreibt Suchtext, Startposition und Suchoptionen.</param>
        Private Sub ListViewEntries_SearchForVirtualItem(sender As Object, e As SearchForVirtualItemEventArgs) Handles listViewEntries.SearchForVirtualItem
            If Not e.IsTextSearch Then Return
            For index As Int32 = e.StartIndex To Me._entries.Count - 1
                Dim texts As String() = Me._entries(index).Texts
                Dim lastColumn As Int32 = If(e.IncludeSubItemsInSearch, texts.Length - 1, 0)
                For column As Int32 = 0 To lastColumn
                    Dim comparison As Globalization.CompareInfo = Globalization.CultureInfo.CurrentCulture.CompareInfo
                    Dim matches As Boolean = If(e.IsPrefixSearch,
                        comparison.IsPrefix(texts(column), e.Text, Globalization.CompareOptions.IgnoreCase),
                        comparison.Compare(texts(column), e.Text, Globalization.CompareOptions.IgnoreCase) = 0)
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

        ''' <summary>
        ''' Behandelt das HandleCreated-Event und wendet die ausstehende Spaltenreihenfolge an.
        ''' </summary>
        Private Sub ListViewEntries_HandleCreated(sender As Object, e As System.EventArgs) Handles listViewEntries.HandleCreated

            ' Dieser Schritt ist nötig, falls die Reihenfolge vor der Handle-Erzeugung gesetzt wurde.
            Dim targetOrder As System.Collections.Generic.List(Of ColumnHeader) = Nothing
            If Me.TryGetColumnOrder(Me._pendingColumnOrder, targetOrder) Then Me.ApplyColumnOrder(targetOrder)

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

        ''' <summary>Speichert die Anzeigedaten eines Datei- oder Ordnereintrags.</summary>
        Friend NotInheritable Class FileEntry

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

