' --------------------------------------------------------------------------------------------------------
' Datei: DriveWatcher.vb
' Author: Andreas Sauer
' Datum: 28.04.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security

Imports Microsoft

Namespace DriveWatcherControl

	''' <summary>
	''' Steuerelement zum Überwachen von logischen Laufwerken (Volumes).<br/> Erkennt das Hinzufügen und Entfernen von
	''' Laufwerken.
	''' </summary>
	''' <remarks>
	''' Dieses Komponentenobjekt erzeugt intern ein natives Fenster, um Windows-Nachrichten für Geräteänderungen
	''' (<c>WM_DEVICECHANGE</c>) zu empfangen.<br/> Bei relevanten Ereignissen werden die .NET-Events
	''' <see cref="DriveAdded"/> und <see cref="DriveRemoved"/> ausgelöst.<br/> Für Medienwechsel werden zusätzlich
	''' <see cref="MediaInserted"/> und <see cref="MediaRemoved"/> bereitgestellt.<br/> Für Netzlaufwerke werden
	''' zusätzlich <see cref="NetworkDriveAdded"/> und <see cref="NetworkDriveRemoved"/> bereitgestellt.
	''' Ohne <see cref="SynchronizingObject"/> werden Geräteereignisse auf dem Thread des Empfangsfensters ausgelöst.
	''' Mit einem Synchronisierungsobjekt können die Ereignisse auf dessen Thread zugestellt werden.
	''' Identische Ereignisse desselben Laufwerks werden innerhalb von 200 Millisekunden unterdrückt;
	''' ein entgegengesetzter Zustandswechsel hebt die Unterdrückung für das entsprechende Ereignispaar auf.
	''' </remarks>
	<ToolboxItem(True)>
	<DesignTimeVisible(True)>
	<Description("Steuerelement zum Überwachen der Anzahl der Laufwerke.")>
	<ToolboxBitmap(GetType(DriveWatcher), "DriveWatcherControl.DriveWatcher.bmp")>
	Public Class DriveWatcher

		Inherits Component

#Region "Variablen"

		''' <summary>Empfangsfenster für native Geräteänderungen und deren Ereignisse.</summary>
		Private WithEvents NatForm As DriveWatcherNativeForm ' Unsichtbares natives Fenster für den Empfang von WM_DEVICECHANGE.

		''' <summary>Timer für den optionalen, auf dem Fensterthread laufenden Vergleich.</summary>
		Private WithEvents PollingTimer As System.Windows.Forms.Timer

		''' <summary>Synchronisiert Zustellung, Freigabe und Diagnoseeinstellungen.</summary>
		Private ReadOnly _notificationSyncRoot As New Object

		''' <summary>Optionales Ziel für die threadübergreifende Ereigniszustellung.</summary>
		Private _synchronizingObject As ISynchronizeInvoke

		''' <summary>Kennzeichnet die beendete Ereigniszustellung.</summary>
		Private _notificationDisposed As Boolean

		''' <summary>Aktuelle Diagnosestufe dieser Instanz.</summary>
		Private _traceLevel As TraceLevel = TraceLevel.Off

		''' <summary>Aktiviert die optionale Zustellung nativer Rohereignisse.</summary>
		Private _diagnosticMode As Boolean

		''' <summary>Unterdrückt wiederholte Laufwerksereignisse innerhalb des Zeitfensters.</summary>
		Private ReadOnly _debouncer As New DriveWatcherEventDebouncer()

		''' <summary>Momentaufnahme der zugelassenen Laufwerkstypen; leer bedeutet keine Einschränkung.</summary>
		Private _includeDriveTypes As DriveType() = Array.Empty(Of DriveType)()

		''' <summary>Momentaufnahme der zugelassenen Laufwerksbuchstaben; leer bedeutet keine Einschränkung.</summary>
		Private _includeLetters As Char() = Array.Empty(Of Char)()

		''' <summary>Zuletzt beobachtete Typen, auch für nachfolgende Entfernungsereignisse.</summary>
		Private ReadOnly _driveTypes As New Dictionary(Of String, DriveType)(StringComparer.OrdinalIgnoreCase)

		''' <summary>Thread, auf dem Empfangsfenster und Polling-Timer betrieben werden.</summary>
		Private ReadOnly _ownerThreadId As Int32 = Environment.CurrentManagedThreadId

		''' <summary>Abfrageintervall in Millisekunden.</summary>
		Private _pollingInterval As Int32 = 2000

		''' <summary>Aktivierter Polling-Modus; native Laufwerksereignisse werden dann nicht zugestellt.</summary>
		Private _pollingEnabled As Boolean

		''' <summary>Verhindert verschachtelte Abfragen durch eine erneut betretene Nachrichtenschleife.</summary>
		Private _pollingBusy As Boolean

		''' <summary>Letzter erfolgreicher Vergleichszustand, unabhängig von Ereignisfiltern.</summary>
		Private _pollingState As New Dictionary(Of String, PollingDriveState)(StringComparer.OrdinalIgnoreCase)

		''' <summary>Liefert vollständige Ereignisdaten für den nächsten Vergleich.</summary>
		Private _pollingSource As Func(Of IReadOnlyList(Of DriveWatcherAddedEventArgs)) = AddressOf ReadPollingDrives

#End Region

#Region "Öffentliche Ereignisse"

		''' <summary>Wird bei aktivem Diagnosemodus für jede empfangene WM_DEVICECHANGE-Nachricht ausgelöst.</summary>
		''' <param name="sender">Die auslösende DriveWatcher-Instanz.</param>
		''' <param name="e">Kopierte Rohdaten ohne native Zeiger.</param>
		''' <remarks>Das Ereignis ist unabhängig von Laufwerksfiltern, Entprellung und Polling und verwendet SynchronizingObject.</remarks>
		<Description("Meldet native Geräteänderungen im Diagnosemodus.")>
		Public Event RawDeviceEventReceived(sender As Object, e As DriveWatcherRawDeviceEventArgs)

		''' <summary>
		''' Wird ausgelöst, wenn ein logisches Laufwerk (Volume) hinzugefügt wurde.
		''' </summary>
		''' <param name="sender">Die auslösende Instanz des <see cref="DriveWatcher"/>.</param>
		''' <param name="e">Die Laufwerksinformationen im <see cref="DriveWatcherAddedEventArgs"/>.</param>
		''' <remarks>
		''' Das Ereignis wird typischerweise bei Anschluss eines Wechselmediums (z. B. USB-Stick) ausgelöst. Wenn das
		''' Volume noch nicht bereit ist (<see cref="DriveWatcherAddedEventArgs.IsReady"/> = False), sind Größen-/Formatfelder
		''' neutral befüllt.
		''' </remarks>
		<Description("Wird ausgelöst wenn ein Laufwerk hinzugefügt wurde.")>
		Public Event DriveAdded(sender As Object, e As DriveWatcherAddedEventArgs)

		''' <summary>
		''' Wird ausgelöst, wenn ein logisches Laufwerk (Volume) entfernt wurde.
		''' </summary>
		''' <param name="sender">Die auslösende Instanz des <see cref="DriveWatcher"/>.</param>
		''' <param name="e">Informationen zum entfernten Laufwerk im <see cref="DriveWatcherRemovedEventArgs"/>.</param>
		''' <remarks>
		''' Das Ereignis enthält mindestens den Laufwerksnamen (z. B. "E:\"). Nach dem Entfernen sind keine
		''' Größen-/Formatinformationen verfügbar.
		''' </remarks>
		<Description("Wird ausgelöst wenn ein Laufwerk entfernt wurde.")>
		Public Event DriveRemoved(sender As Object, e As DriveWatcherRemovedEventArgs)

		''' <summary>
		''' Wird ausgelöst, wenn ein Medium in einem bestehenden Wechsel-/CD-/DVD-Laufwerk eingelegt wurde.
		''' </summary>
		''' <param name="sender">Die auslösende Instanz des <see cref="DriveWatcher"/>.</param>
		''' <param name="e">Die Laufwerksinformationen im <see cref="DriveWatcherAddedEventArgs"/>.</param>
		<Description("Wird ausgelöst wenn ein Medium eingelegt wurde.")>
		Public Event MediaInserted(sender As Object, e As DriveWatcherAddedEventArgs)

		''' <summary>
		''' Wird ausgelöst, wenn ein Medium aus einem bestehenden Wechsel-/CD-/DVD-Laufwerk entfernt wurde.
		''' </summary>
		''' <param name="sender">Die auslösende Instanz des <see cref="DriveWatcher"/>.</param>
		''' <param name="e">Informationen zum Laufwerk im <see cref="DriveWatcherRemovedEventArgs"/>.</param>
		<Description("Wird ausgelöst wenn ein Medium entfernt wurde.")>
		Public Event MediaRemoved(sender As Object, e As DriveWatcherRemovedEventArgs)

		''' <summary>
		''' Wird ausgelöst, wenn ein Netzlaufwerk hinzugefügt wurde.
		''' </summary>
		''' <param name="sender">Die auslösende Instanz des <see cref="DriveWatcher"/>.</param>
		''' <param name="e">Die Laufwerksinformationen im <see cref="DriveWatcherAddedEventArgs"/>.</param>
		<Description("Wird ausgelöst wenn ein Netzlaufwerk hinzugefügt wurde.")>
		Public Event NetworkDriveAdded(sender As Object, e As DriveWatcherAddedEventArgs)

		''' <summary>
		''' Wird ausgelöst, wenn ein Netzlaufwerk entfernt wurde.
		''' </summary>
		''' <param name="sender">Die auslösende Instanz des <see cref="DriveWatcher"/>.</param>
		''' <param name="e">Informationen zum entfernten Netzlaufwerk im <see cref="DriveWatcherRemovedEventArgs"/>.</param>
		<Description("Wird ausgelöst wenn ein Netzlaufwerk entfernt wurde.")>
		Public Event NetworkDriveRemoved(sender As Object, e As DriveWatcherRemovedEventArgs)

#End Region

#Region "Öffentliche Eigenschaften"

		''' <summary>Aktiviert die Zustellung von nativen Geräteänderungen über RawDeviceEventReceived.</summary>
		''' <value>Standardmäßig <see langword="False"/>; unabhängig von TraceLevel und PollingEnabled.</value>
		''' <remarks>Das Abschalten betrifft neue Nachrichten; bereits vorgemerkte Zustellungen bleiben bestehen.</remarks>
		''' <exception cref="ObjectDisposedException">Die Eigenschaft wird nach der Freigabe gesetzt.</exception>
		<DefaultValue(False)>
		<Description("Aktiviert die Zustellung nativer Geräte-Rohereignisse.")>
		Public Property DiagnosticMode As Boolean
			Get
				SyncLock Me._notificationSyncRoot
					Return Me._diagnosticMode
				End SyncLock
			End Get
			Set(value As Boolean)
				SyncLock Me._notificationSyncRoot
#Disable Warning CA1513 ' ObjectDisposedException.ThrowIf ist unter .NET Framework nicht verfügbar.
					If Me._notificationDisposed Then Throw New ObjectDisposedException(NameOf(DriveWatcher))
#Enable Warning CA1513
					Me._diagnosticMode = value
				End SyncLock
			End Set
		End Property

		''' <summary>Aktiviert den Vergleich von Laufwerksmomentaufnahmen anstelle nativer Ereignisse.</summary>
		''' <remarks>Das Setzen erfolgt auf dem Thread des Empfangsfensters. Die erste synchrone Abfrage erzeugt keine Ereignisse; schlägt sie fehl, wird der Fehler weitergegeben und Polling bleibt deaktiviert. Danach ist eine Nachrichtenschleife erforderlich.</remarks>
		''' <exception cref="ObjectDisposedException">Die Komponente wurde freigegeben.</exception>
		''' <exception cref="InvalidOperationException">Das Setzen erfolgt auf einem anderen Thread oder die Aktivierung während einer Polling-Abfrage.</exception>
		<DefaultValue(False)>
		<Description("Aktiviert den laufwerksbasierten Polling-Fallback anstelle nativer Ereignisse.")>
		Public Property PollingEnabled As Boolean
			Get
				SyncLock Me._notificationSyncRoot
					Return Me._pollingEnabled
				End SyncLock
			End Get
			Set(value As Boolean)
				Me.CheckPollingThread()
				If value AndAlso Me._pollingBusy Then Throw New InvalidOperationException("Der Polling-Modus kann während einer Abfrage nicht aktiviert werden.")
				If value = Me._pollingEnabled Then Return
				If value Then
					Dim initial = Me.CreatePollingState(Me._pollingSource(), Nothing)
					Dim timer As New System.Windows.Forms.Timer With {.Interval = Me._pollingInterval}
					Dim started As Boolean = False
					Try
						timer.Start()
						started = True
					Finally
						If Not started Then timer.Dispose()
					End Try
					Me._pollingState = initial
					Me.PollingTimer = timer
					SyncLock Me._notificationSyncRoot
						Me._pollingEnabled = True
						Me._driveTypes.Clear()
					End SyncLock
					Me._debouncer.Clear()
					Me.RememberPollingTypes(initial)
				Else
					SyncLock Me._notificationSyncRoot
						Me._pollingEnabled = False
					End SyncLock
					Dim timer = Me.PollingTimer
					Me.PollingTimer = Nothing
					If timer IsNot Nothing Then timer.Dispose()
					Me._pollingState = New Dictionary(Of String, PollingDriveState)(StringComparer.OrdinalIgnoreCase)
					Me._debouncer.Clear()
				End If
			End Set
		End Property

		''' <summary>Ruft das Polling-Intervall in Millisekunden ab oder legt es fest.</summary>
		''' <value>Ein positiver Wert; standardmäßig 2000 Millisekunden.</value>
		''' <exception cref="ArgumentOutOfRangeException">Das Intervall ist nicht positiv.</exception>
		''' <exception cref="ObjectDisposedException">Die Komponente wurde freigegeben.</exception>
		''' <exception cref="InvalidOperationException">Das Setzen erfolgt nicht auf dem Thread des Empfangsfensters.</exception>
		<DefaultValue(2000)>
		<Description("Intervall des Polling-Fallbacks in Millisekunden.")>
		Public Property PollingInterval As Int32
			Get
				Return Me._pollingInterval
			End Get
			Set(value As Int32)
				Me.CheckPollingThread()
#If NET8_0_OR_GREATER Then
				ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, NameOf(value))
#Else
                If value <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(value))
#End If
				If Me.PollingTimer IsNot Nothing Then Me.PollingTimer.Interval = value
				Me._pollingInterval = value
			End Set
		End Property

		''' <summary>Ruft die zugelassenen Laufwerkstypen ab oder legt sie fest.</summary>
		''' <value>Eine kopierte Liste; <see langword="Nothing"/> oder eine leere Liste deaktiviert den Typfilter.</value>
		''' <remarks>Bei Entfernungen wird der zuletzt beobachtete Typ verwendet; ohne bekannten Typ gilt Unknown.</remarks>
		''' <exception cref="InvalidEnumArgumentException">Ein Eintrag ist kein gültiger Laufwerkstyp.</exception>
		''' <exception cref="ObjectDisposedException">Die Eigenschaft wird nach dem Freigeben gesetzt.</exception>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public Property IncludeDriveTypes As DriveType()
			Get
				SyncLock Me._notificationSyncRoot
					Return DirectCast(Me._includeDriveTypes.Clone(), DriveType())
				End SyncLock
			End Get
			Set(value As DriveType())
				SyncLock Me._notificationSyncRoot
#Disable Warning CA1513 ' ObjectDisposedException.ThrowIf ist unter .NET Framework nicht verfügbar.
					If Me._notificationDisposed Then Throw New ObjectDisposedException(NameOf(DriveWatcher))
#Enable Warning CA1513
					Dim values As DriveType() = If(value Is Nothing, Array.Empty(Of DriveType)(), DirectCast(value.Clone(), DriveType()))
					For Each driveType In values
#Disable Warning CA2263 ' Die generische IsDefined-Überladung ist unter .NET Framework nicht verfügbar.
						If Not [Enum].IsDefined(GetType(DriveType), driveType) Then Throw New InvalidEnumArgumentException(NameOf(value), CInt(driveType), GetType(DriveType))
#Enable Warning CA2263
					Next
					Me._includeDriveTypes = values
					Me._debouncer.Clear()
				End SyncLock
			End Set
		End Property

		''' <summary>Ruft die zugelassenen Laufwerksbuchstaben ab oder legt sie fest.</summary>
		''' <value>Eine kopierte Liste; <see langword="Nothing"/> oder eine leere Liste deaktiviert den Buchstabenfilter.</value>
		''' <remarks>Jeder Eintrag wird mit <see cref="Char.ToUpperInvariant(Char)"/> in Großschreibung umgewandelt; das Ergebnis muss zwischen A und Z liegen.</remarks>
		''' <exception cref="ArgumentException">Ein Eintrag ist kein Laufwerksbuchstabe von A bis Z.</exception>
		''' <exception cref="ObjectDisposedException">Die Eigenschaft wird nach dem Freigeben gesetzt.</exception>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public Property IncludeLetters As Char()
			Get
				SyncLock Me._notificationSyncRoot
					Return DirectCast(Me._includeLetters.Clone(), Char())
				End SyncLock
			End Get
			Set(value As Char())
				SyncLock Me._notificationSyncRoot
#Disable Warning CA1513 ' ObjectDisposedException.ThrowIf ist unter .NET Framework nicht verfügbar.
					If Me._notificationDisposed Then Throw New ObjectDisposedException(NameOf(DriveWatcher))
#Enable Warning CA1513
					Dim values As Char() = If(value Is Nothing, Array.Empty(Of Char)(), DirectCast(value.Clone(), Char()))
					For index As Int32 = 0 To values.Length - 1
						Dim letter As Char = Char.ToUpperInvariant(values(index))
						If letter < "A"c OrElse letter > "Z"c Then Throw New ArgumentException("Nur Laufwerksbuchstaben von A bis Z sind zulässig.", NameOf(value))
						values(index) = letter
					Next
					Me._includeLetters = values
					Me._debouncer.Clear()
				End SyncLock
			End Set
		End Property

		''' <summary>Ruft die optionale Diagnosestufe für diese Instanz ab oder legt sie fest.</summary>
		''' <value>Die Diagnosestufe; standardmäßig <see cref="System.Diagnostics.TraceLevel.Off"/>.</value>
		''' <remarks>
		''' Error meldet Fehler beim Lesen von Laufwerksinformationen, Info zusätzlich Ereignisse einschließlich
		''' unterdrückter Duplikate und Verbose zusätzlich native Volume-Rohdaten. Warning enthält dieselben
		''' Meldungen wie Error. Die Ausgabe erfolgt über <see cref="Trace.Listeners"/> auf dem aufrufenden Thread.
		''' Warnungen über ungültige native Nachrichten sind von dieser Einstellung unabhängig.
		''' </remarks>
		''' <exception cref="InvalidEnumArgumentException">Der Wert ist keine gültige Diagnosestufe.</exception>
		''' <exception cref="ObjectDisposedException">Die Eigenschaft wird nach dem Freigeben gesetzt.</exception>
		<DefaultValue(TraceLevel.Off)>
		<Description("Optionale Diagnosestufe für Laufwerksmeldungen.")>
		Public Property TraceLevel As TraceLevel
			Get
				SyncLock Me._notificationSyncRoot
					Return Me._traceLevel
				End SyncLock
			End Get
			Set(value As TraceLevel)
				SyncLock Me._notificationSyncRoot
#Disable Warning CA1513 ' ObjectDisposedException.ThrowIf ist unter .NET Framework nicht verfügbar.
					If Me._notificationDisposed Then Throw New ObjectDisposedException(NameOf(DriveWatcher))
#Enable Warning CA1513
#Disable Warning CA2263 ' Die generische IsDefined-Überladung ist unter .NET Framework nicht verfügbar.
					If Not [Enum].IsDefined(GetType(TraceLevel), value) Then
#Enable Warning CA2263
						Throw New InvalidEnumArgumentException(NameOf(value), CInt(value), GetType(TraceLevel))
					End If
					Me._traceLevel = value
				End SyncLock
			End Set
		End Property

		''' <summary>Ruft das optionale Objekt für die Zustellung der Ereignisse auf dessen Thread ab oder legt es fest.</summary>
		''' <value>Das Synchronisierungsobjekt oder <see langword="Nothing"/> für die direkte Zustellung.</value>
		''' <remarks>Ohne Synchronisierungsobjekt werden Geräteereignisse synchron auf dem Thread des Empfangsfensters ausgelöst. Ist <see cref="ISynchronizeInvoke.InvokeRequired"/> wahr, erfolgt die Zustellung asynchron über <see cref="ISynchronizeInvoke.BeginInvoke"/>. Ein Windows Forms-Steuerelement muss beim Auslösen bereits ein Fensterhandle besitzen und sein Thread muss Nachrichten verarbeiten. Eine Änderung gilt für nachfolgende Ereignisse; bereits vorgemerkte Zustellungen behalten ihr ursprüngliches Ziel. Vorgemerkte Zustellungen werden vor der Handlerausführung auf Freigabe geprüft. Da die Handler außerhalb der Sperre laufen, kann eine Zustellung nach erfolgreicher Prüfung auch während oder nach einer gleichzeitigen Freigabe beginnen oder weiterlaufen. Die Handlerliste wird bei der tatsächlichen Zustellung ausgewertet. Fehler des Synchronisierungsobjekts und der Handler werden nicht abgefangen.</remarks>
		''' <exception cref="ObjectDisposedException">Die Eigenschaft wird nach dem Freigeben der Komponente gesetzt.</exception>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		<Description("Optionales Objekt zur Zustellung der Ereignisse auf dessen Thread.")>
		Public Property SynchronizingObject As ISynchronizeInvoke
			Get
				SyncLock Me._notificationSyncRoot
					Return Me._synchronizingObject
				End SyncLock
			End Get
			Set(value As ISynchronizeInvoke)
				SyncLock Me._notificationSyncRoot
#Disable Warning CA1513 ' ObjectDisposedException.ThrowIf ist unter .NET Framework nicht verfügbar.
					If Me._notificationDisposed Then Throw New ObjectDisposedException(NameOf(DriveWatcher))
#Enable Warning CA1513
					Me._synchronizingObject = value
				End SyncLock
			End Set
		End Property

#End Region

#Region "Öffentliche Methoden"

		''' <summary>Ermittelt die aktuell vom Betriebssystem gemeldeten logischen Laufwerke und ihre Metadaten.</summary>
		''' <returns>Eine schreibgeschützte Liste unabhängiger Laufwerksmomentaufnahmen.</returns>
		''' <remarks>Die synchrone Abfrage berücksichtigt keine Ereignisfilter und löst keine Ereignisse aus. Laufwerke und Eigenschaften werden nacheinander gelesen; die Daten bilden daher keinen atomaren Systemzustand ab. Einzelne erwartete Lesefehler stehen in der jeweiligen Momentaufnahme. Fehler bei der Aufzählung und unerwartete Fehler werden weitergegeben.</remarks>
		Public Shared Function GetCurrentDrives() As IReadOnlyList(Of DriveWatcherDriveSnapshot)
			Dim names As New List(Of String)()
			For Each drive In DriveInfo.GetDrives()
				names.Add(drive.Name)
			Next
			Return DriveWatcherInfoSnapshotReader.ReadCurrent(names, Function(name) New DriveWatcherInfoSource(name))
		End Function

		''' <summary>
		''' Initialisiert eine neue Instanz von <see cref="DriveWatcher"/>.
		''' </summary>
		''' <remarks>
		''' Das Empfangsfenster wird auf dem aufrufenden Thread erstellt und sollte auf demselben Thread mit
		''' <see cref="Component.Dispose()"/> freigegeben werden.
		''' </remarks>
		''' <exception cref="Win32Exception">Das Empfangsfenster konnte nicht erstellt werden.</exception>
		Public Sub New()

			MyBase.New()
			Me.InitializeComponent()
			' WithEvents registriert die Handler einmalig für dieses Empfangsfenster.
			Me.NatForm = New DriveWatcherNativeForm()

		End Sub

		''' <summary>Ersetzt die Datenquelle für deterministische Tests vor dem Aktivieren.</summary>
		''' <param name="source">Liefert die Laufwerksdaten für jeden Vergleich.</param>
		Friend Sub SetPollingSource(source As Func(Of IReadOnlyList(Of DriveWatcherAddedEventArgs)))
			Me.CheckPollingThread()
#If NET8_0_OR_GREATER Then
			ArgumentNullException.ThrowIfNull(source, NameOf(source))
#Else
            If source Is Nothing Then Throw New ArgumentNullException(NameOf(source))
#End If
			If Me.PollingEnabled Then Throw New InvalidOperationException("Die Datenquelle kann bei aktivem Polling nicht geändert werden.")
			Me._pollingSource = source
		End Sub

#End Region

#Region "Interne Methoden"

		''' <summary>Prüft Lebensdauer und Threadzugehörigkeit der Polling-Konfiguration.</summary>
		''' <exception cref="ObjectDisposedException">Die Komponente wurde freigegeben.</exception>
		''' <exception cref="InvalidOperationException">Der aktuelle Thread ist nicht der Fensterthread.</exception>
		Private Sub CheckPollingThread()
			SyncLock Me._notificationSyncRoot
#Disable Warning CA1513 ' ObjectDisposedException.ThrowIf ist unter .NET Framework nicht verfügbar.
				If Me._notificationDisposed Then Throw New ObjectDisposedException(NameOf(DriveWatcher))
#Enable Warning CA1513
			End SyncLock
			If Environment.CurrentManagedThreadId <> Me._ownerThreadId Then Throw New InvalidOperationException("Polling muss auf dem Thread des Empfangsfensters konfiguriert werden.")
		End Sub

		''' <summary>Liest alle Laufwerke einschließlich der für Ereignisse benötigten Metadaten.</summary>
		''' <returns>Die beim aktuellen Durchlauf gelesenen Laufwerksdaten.</returns>
		Private Shared Function ReadPollingDrives() As IReadOnlyList(Of DriveWatcherAddedEventArgs)
			Dim result As New List(Of DriveWatcherAddedEventArgs)()
			For Each drive In DriveInfo.GetDrives()
				result.Add(DriveWatcherInfoSnapshotReader.Read(drive.Name))
			Next
			Return result
		End Function

		''' <summary>Übernimmt zuverlässige Werte und bewahrt ältere Werte bei fehlgeschlagenen Einzelabfragen.</summary>
		''' <param name="drives">Aktuell gelesene Laufwerke.</param>
		''' <param name="previous">Vorheriger Vergleichszustand oder Nothing beim Start.</param>
		''' <returns>Neuer Zustand mit case-insensitiven Laufwerksnamen.</returns>
		Private Function CreatePollingState(drives As IReadOnlyList(Of DriveWatcherAddedEventArgs), previous As Dictionary(Of String, PollingDriveState)) As Dictionary(Of String, PollingDriveState)
			Dim result As New Dictionary(Of String, PollingDriveState)(StringComparer.OrdinalIgnoreCase)
			For Each drive In drives
				If Me.IsTraceEnabled(System.Diagnostics.TraceLevel.Error) Then
					For Each entry In drive.ReadErrors
						WriteDiagnostic($"ReadError Event=Polling Drive={drive.DriveName} Field={entry.Key} Exception={entry.Value.GetType().FullName} Message={entry.Value.Message}")
					Next
				End If
				Dim old As PollingDriveState = Nothing
				If previous IsNot Nothing Then
					Dim unused = previous.TryGetValue(drive.DriveName, old)
				End If
				Dim type = drive.DriveType
				Dim ready As Boolean? = drive.IsReady
				If drive.ReadErrors.ContainsKey("DriveInfo") OrElse drive.ReadErrors.ContainsKey(NameOf(drive.DriveType)) Then
					type = If(old Is Nothing, DriveType.Unknown, old.DriveType)
				End If
				If drive.ReadErrors.ContainsKey("DriveInfo") OrElse drive.ReadErrors.ContainsKey(NameOf(drive.IsReady)) Then
					ready = old?.Ready
				End If
				result.Add(drive.DriveName, New PollingDriveState(drive, type, ready))
			Next
			Return result
		End Function

		''' <summary>Merkt Typen auch für später gefilterte Entfernungsereignisse vor.</summary>
		''' <param name="state">Aktuelle Laufwerkszustände.</param>
		Private Sub RememberPollingTypes(state As Dictionary(Of String, PollingDriveState))
			SyncLock Me._notificationSyncRoot
				For Each entry In state
					If entry.Value.DriveType <> DriveType.Unknown Then Me._driveTypes(entry.Key) = entry.Value.DriveType
				Next
			End SyncLock
		End Sub

		''' <summary>Führt den zeitgesteuerten Vergleich auf dem Fensterthread aus.</summary>
		''' <param name="sender">Der auslösende Timer.</param>
		''' <param name="e">Die Timer-Ereignisdaten.</param>
		Private Sub PollingTimer_Tick(sender As Object, e As EventArgs) Handles PollingTimer.Tick
			Me.PollNow()
		End Sub

		''' <summary>Vergleicht einen vollständigen neuen Zustand und meldet daraus abgeleitete Änderungen.</summary>
		''' <remarks>Ein Fehler bei der Aufzählung wird weitergegeben und verändert den vorherigen Zustand nicht.</remarks>
		Friend Sub PollNow()
			Me.CheckPollingThread()
			If Not Me.PollingEnabled OrElse Me._pollingBusy Then Return
			Me._pollingBusy = True
			Try
				Dim previous = Me._pollingState
				Dim current = Me.CreatePollingState(Me._pollingSource(), previous)
				Me._pollingState = current
				For Each entry In previous
					If Not Me.PollingEnabled Then Return
					Dim nextState As PollingDriveState = Nothing
					If Not current.TryGetValue(entry.Key, nextState) OrElse IsNetworkReplacement(entry.Value, nextState) Then
						Me.PublishPollingRemoval(entry.Key, entry.Value.DriveType)
					End If
				Next
				For Each entry In current
					If Not Me.PollingEnabled Then Return
					Dim old As PollingDriveState = Nothing
					If Not previous.TryGetValue(entry.Key, old) OrElse IsNetworkReplacement(old, entry.Value) Then
						Me.PublishPollingAddition(entry.Value, False)
					ElseIf (entry.Value.DriveType = DriveType.Removable OrElse entry.Value.DriveType = DriveType.CDRom) AndAlso old.Ready.HasValue AndAlso entry.Value.Ready.HasValue AndAlso old.Ready.Value <> entry.Value.Ready.Value Then
						If entry.Value.Ready.Value Then
							Me.PublishPollingAddition(entry.Value, True)
						Else
							Me.OnMediaRemoved(New DriveWatcherRemovedEventArgs(entry.Key))
						End If
					End If
				Next
				Me.RememberPollingTypes(current)
			Finally
				Me._pollingBusy = False
			End Try
		End Sub

		''' <summary>Erkennt den Wechsel zwischen Netzwerk- und anderem bekanntem Laufwerkstyp.</summary>
		''' <param name="old">Vorheriger Zustand.</param>
		''' <param name="current">Aktueller Zustand.</param>
		''' <returns>Ob ein Entfernungs- und Hinzufügeereignis erforderlich ist.</returns>
		Private Shared Function IsNetworkReplacement(old As PollingDriveState, current As PollingDriveState) As Boolean
			Return old.DriveType <> DriveType.Unknown AndAlso current.DriveType <> DriveType.Unknown AndAlso old.DriveType = DriveType.Network <> (current.DriveType = DriveType.Network)
		End Function

		''' <summary>Meldet eine erkannte Entfernung mit dem zuletzt bekannten Typ.</summary>
		''' <param name="name">Name des entfernten Laufwerks.</param>
		''' <param name="driveType">Zuletzt bekannter Laufwerkstyp.</param>
		Private Sub PublishPollingRemoval(name As String, driveType As DriveType)
			If driveType = DriveType.Network Then
				Me.OnNetworkDriveRemoved(New DriveWatcherRemovedEventArgs(name))
			Else
				Me.OnDriveRemoved(New DriveWatcherRemovedEventArgs(name))
			End If
		End Sub

		''' <summary>Meldet ein erkanntes Laufwerk beziehungsweise ein eingelegtes Medium.</summary>
		''' <param name="state">Aktuelle Laufwerksdaten.</param>
		''' <param name="media">Gibt an, ob ein Medienwechsel gemeldet wird.</param>
		Private Sub PublishPollingAddition(state As PollingDriveState, media As Boolean)
			Dim data = state.Data
			If media Then
				Me.OnMediaInserted(data)
			ElseIf state.DriveType = DriveType.Network Then
				data.IsNetwork = True
				Me.OnNetworkDriveAdded(data)
			Else
				Me.OnDriveAdded(data)
			End If
		End Sub

		''' <summary>
		''' Übernimmt das interne NativeForm-Ereignis für ein hinzugefügtes Laufwerk.
		''' </summary>
		''' <remarks>
		''' Die Methode überführt Laufwerksinformationen in stabile EventArgs. Falls ein Laufwerk noch nicht
		''' bereit ist, bleiben Detailfelder neutral befüllt.
		''' </remarks>
		''' <param name="sender">Das native Empfangsfenster.</param>
		''' <param name="e">Der Name des hinzugefügten Laufwerks.</param>
		Private Sub NatForm_DriveAdded(sender As Object, e As String) Handles NatForm.DriveAdded
			If Me.PollingEnabled Then Return
			Me.OnDriveAdded(Me.ReadDriveInfo(e, DriveWatcherEventType.Added))
		End Sub

		''' <summary>
		''' Übernimmt das interne NativeForm-Ereignis für ein entferntes Laufwerk.
		''' </summary>
		''' <param name="sender">Das native Empfangsfenster.</param>
		''' <param name="e">Der Name des entfernten Laufwerks.</param>
		Private Sub NatForm_DriveRemoved(sender As Object, e As String) Handles NatForm.DriveRemoved
			If Me.PollingEnabled Then Return

			' Beim Entfernen ist typischerweise nur noch der Laufwerksname zuverlässig vorhanden.
			Dim arg As New DriveWatcherRemovedEventArgs(e)
			Me.OnDriveRemoved(arg)

		End Sub

		''' <summary>
		''' Übernimmt das interne NativeForm-Ereignis für ein eingelegtes Medium in einem bestehenden
		''' Wechsel-/CD-/DVD-Laufwerk.
		''' </summary>
		''' <param name="sender">Die auslösende Instanz von <see cref="DriveWatcherNativeForm"/>.</param>
		''' <param name="e">Die Laufwerksinformationen des betroffenen Laufwerks.</param>
		Private Sub NatForm_MediaInserted(sender As Object, e As String) Handles NatForm.MediaInserted
			If Me.PollingEnabled Then Return

			Me.OnMediaInserted(Me.ReadDriveInfo(e, DriveWatcherEventType.MediaInserted))

		End Sub

		''' <summary>
		''' Übernimmt das interne NativeForm-Ereignis für ein entferntes Medium aus einem bestehenden
		''' Wechsel-/CD-/DVD-Laufwerk.
		''' </summary>
		''' <param name="sender">Die auslösende Instanz von <see cref="DriveWatcherNativeForm"/>.</param>
		''' <param name="e">Die Laufwerksinformationen des betroffenen Laufwerks.</param>
		Private Sub NatForm_MediaRemoved(sender As Object, e As String) Handles NatForm.MediaRemoved
			If Me.PollingEnabled Then Return

			Dim arg As New DriveWatcherRemovedEventArgs(e)
			Me.OnMediaRemoved(arg)

		End Sub

		''' <summary>
		''' Übernimmt das interne NativeForm-Ereignis für ein hinzugefügtes Netzlaufwerk.
		''' </summary>
		''' <remarks>
		''' Die Methode überführt Laufwerksinformationen in stabile EventArgs. Falls ein Laufwerk noch nicht
		''' bereit ist, bleiben Detailfelder neutral befüllt.
		''' </remarks>
		''' <param name="sender">Das native Empfangsfenster.</param>
		''' <param name="e">Der Name des hinzugefügten Netzlaufwerks.</param>
		Private Sub NatForm_NetworkDriveAdded(sender As Object, e As String) Handles NatForm.NetworkDriveAdded
			If Me.PollingEnabled Then Return

			Me.OnNetworkDriveAdded(Me.ReadDriveInfo(e, DriveWatcherEventType.NetworkAdded))

		End Sub

		''' <summary>Stellt eine native Geräteänderung bei aktiviertem Diagnosemodus zu.</summary>
		''' <param name="sender">Das native Empfangsfenster.</param>
		''' <param name="eventCode">Numerischer Windows-Ereigniscode.</param>
		''' <param name="deviceType">Gerätetyp oder Nothing.</param>
		''' <param name="unitMask">Volume-Bitmaske oder Nothing.</param>
		''' <param name="flags">Volume-Flags oder Nothing.</param>
		Private Sub NatForm_RawDeviceObserved(sender As Object, eventCode As Int64, deviceType As Int32?, unitMask As Int32?, flags As Int16?) Handles NatForm.RawDeviceObserved
			SyncLock Me._notificationSyncRoot
				If Me._notificationDisposed OrElse Not Me._diagnosticMode Then Return
			End SyncLock
			Dim data As New DriveWatcherRawDeviceEventArgs(eventCode, deviceType, unitMask, flags, DateTimeOffset.UtcNow)
			Me.DispatchEvent(Sub() RaiseEvent RawDeviceEventReceived(Me, data))
		End Sub

		''' <summary>Protokolliert bei ausführlicher Diagnose die nativen Volume-Daten.</summary>
		''' <param name="sender">Das native Empfangsfenster.</param>
		''' <param name="eventCode">Der native Ereigniscode.</param>
		''' <param name="driveName">Der Name des betroffenen Laufwerks.</param>
		''' <param name="unitMask">Die native Laufwerksbitmaske.</param>
		''' <param name="flags">Die nativen Volume-Flags.</param>
		Private Sub NatForm_VolumeObserved(sender As Object, eventCode As Int32, driveName As String, unitMask As Int32, flags As Int16) Handles NatForm.VolumeObserved
			If Me.IsTraceEnabled(System.Diagnostics.TraceLevel.Verbose) Then
				WriteDiagnostic($"Native EventCode=0x{eventCode:X4} Drive={driveName} UnitMask=0x{unitMask:X8} Flags=0x{CInt(flags) And &HFFFF:X4}")
			End If
		End Sub

		''' <summary>Liest einen Laufwerks-Snapshot und protokolliert gegebenenfalls Lesefehler.</summary>
		''' <param name="driveName">Der Name des zu lesenden Laufwerks.</param>
		''' <param name="eventType">Der Ereignistyp für die Diagnose.</param>
		''' <returns>Die gelesenen Laufwerksinformationen einschließlich etwaiger Lesefehler.</returns>
		Private Function ReadDriveInfo(driveName As String, eventType As DriveWatcherEventType) As DriveWatcherAddedEventArgs
			Dim result As DriveWatcherAddedEventArgs = DriveWatcherInfoSnapshotReader.Read(driveName)
			If eventType = DriveWatcherEventType.NetworkAdded Then result.IsNetwork = True
			If Me.IsTraceEnabled(System.Diagnostics.TraceLevel.Error) Then
				For Each entry In result.ReadErrors
					WriteDiagnostic($"ReadError Event={eventType} Drive={driveName} Field={entry.Key} Exception={entry.Value.GetType().FullName} Message={entry.Value.Message}")
				Next
			End If
			Return result
		End Function

		''' <summary>Schreibt eine Diagnosemeldung mit UTC-Zeitstempel in den Trace.</summary>
		''' <param name="message">Der Inhalt der Diagnosemeldung.</param>
		Private Shared Sub WriteDiagnostic(message As String)
			Dim timestamp As String = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture)
			Trace.WriteLine($"DriveWatcher Timestamp={timestamp} {message}")
		End Sub

		''' <summary>Prüft die Diagnosestufe unter Berücksichtigung der Freigabe.</summary>
		''' <param name="level">Die mindestens benötigte Diagnosestufe.</param>
		''' <returns>Ob die Diagnose für diese Stufe aktiviert ist.</returns>
		Private Function IsTraceEnabled(level As System.Diagnostics.TraceLevel) As Boolean
			SyncLock Me._notificationSyncRoot
				Return Not Me._notificationDisposed AndAlso Me._traceLevel >= level
			End SyncLock
		End Function

		''' <summary>
		''' Übernimmt das interne NativeForm-Ereignis für ein entferntes Netzlaufwerk.
		''' </summary>
		''' <param name="sender">Das native Empfangsfenster.</param>
		''' <param name="e">Der Name des entfernten Netzlaufwerks.</param>
		Private Sub NatForm_NetworkDriveRemoved(sender As Object, e As String) Handles NatForm.NetworkDriveRemoved
			If Me.PollingEnabled Then Return

			Dim arg As New DriveWatcherRemovedEventArgs(e)
			Me.OnNetworkDriveRemoved(arg)

		End Sub

		''' <summary>
		''' Löst das öffentliche Ereignis <see cref="DriveAdded"/> aus.
		''' </summary>
		''' <param name="e">Die Ereignisdaten des hinzugefügten Laufwerks.</param>
		Protected Overridable Sub OnDriveAdded(e As DriveWatcherAddedEventArgs)

			If Not Me.IsIncluded(e.DriveName, e.DriveType, True) Then Return
			' Verhindert doppelte Signale bei schnellen Mehrfachmeldungen derselben Quelle.
			If Me.IsDebouncedEvent(e.DriveName, DriveWatcherEventType.Added) Then Return

			Me.DispatchEvent(Sub() RaiseEvent DriveAdded(Me, e))

		End Sub

		''' <summary>
		''' Löst das öffentliche Ereignis <see cref="DriveRemoved"/> aus.
		''' </summary>
		''' <param name="e">Die Ereignisdaten des entfernten Laufwerks.</param>
		Protected Overridable Sub OnDriveRemoved(e As DriveWatcherRemovedEventArgs)

			If Not Me.IsIncluded(e.DriveName, DriveType.Unknown, False) Then Return
			' Verhindert doppelte Signale bei schnellen Mehrfachmeldungen derselben Quelle.
			If Me.IsDebouncedEvent(e.DriveName, DriveWatcherEventType.Removed) Then Return

			Me.DispatchEvent(Sub() RaiseEvent DriveRemoved(Me, e))

		End Sub

		''' <summary>
		''' Löst das öffentliche Ereignis <see cref="MediaInserted"/> aus.
		''' </summary>
		''' <param name="e">Die Ereignisdaten des eingelegten Mediums.</param>
		Protected Overridable Sub OnMediaInserted(e As DriveWatcherAddedEventArgs)

			If Not Me.IsIncluded(e.DriveName, e.DriveType, True) Then Return
			If Me.IsDebouncedEvent(e.DriveName, DriveWatcherEventType.MediaInserted) Then Return

			Me.DispatchEvent(Sub() RaiseEvent MediaInserted(Me, e))

		End Sub

		''' <summary>
		''' Löst das öffentliche Ereignis <see cref="MediaRemoved"/> aus.
		''' </summary>
		''' <param name="e">Die Ereignisdaten des entfernten Mediums.</param>
		Protected Overridable Sub OnMediaRemoved(e As DriveWatcherRemovedEventArgs)

			If Not Me.IsIncluded(e.DriveName, DriveType.Unknown, False) Then Return
			If Me.IsDebouncedEvent(e.DriveName, DriveWatcherEventType.MediaRemoved) Then Return

			Me.DispatchEvent(Sub() RaiseEvent MediaRemoved(Me, e))

		End Sub

		''' <summary>
		''' Löst das öffentliche Ereignis <see cref="NetworkDriveAdded"/> aus.
		''' </summary>
		''' <param name="e">Die Ereignisdaten des hinzugefügten Netzlaufwerks.</param>
		Protected Overridable Sub OnNetworkDriveAdded(e As DriveWatcherAddedEventArgs)

			If Not Me.IsIncluded(e.DriveName, DriveType.Network, True) Then Return
			If Me.IsDebouncedEvent(e.DriveName, DriveWatcherEventType.NetworkAdded) Then Return

			Me.DispatchEvent(Sub() RaiseEvent NetworkDriveAdded(Me, e))

		End Sub

		''' <summary>
		''' Löst das öffentliche Ereignis <see cref="NetworkDriveRemoved"/> aus.
		''' </summary>
		''' <param name="e">Die Ereignisdaten des entfernten Netzlaufwerks.</param>
		Protected Overridable Sub OnNetworkDriveRemoved(e As DriveWatcherRemovedEventArgs)

			If Not Me.IsIncluded(e.DriveName, DriveType.Network, True) Then Return
			If Me.IsDebouncedEvent(e.DriveName, DriveWatcherEventType.NetworkRemoved) Then Return

			Me.DispatchEvent(Sub() RaiseEvent NetworkDriveRemoved(Me, e))

		End Sub

		''' <summary>
		''' Stellt ein Ereignis direkt oder über das konfigurierte Synchronisierungsobjekt zu.
		''' </summary>
		''' <param name="raiseEventAction">Die auszuführende Ereignisbenachrichtigung.</param>
		Private Sub DispatchEvent(raiseEventAction As Action)
			Dim target As ISynchronizeInvoke
			' Das Ziel wird einmalig erfasst; spätere Änderungen betreffen nur neue Ereignisse.
			SyncLock Me._notificationSyncRoot
				If Me._notificationDisposed Then Return
				target = Me._synchronizingObject
			End SyncLock

			If target IsNot Nothing Then
				Dim targetControl As System.Windows.Forms.Control = TryCast(target, System.Windows.Forms.Control)
				' InvokeRequired kann ohne Fensterhandle fälschlich False zurückgeben.
				If targetControl IsNot Nothing AndAlso Not targetControl.IsHandleCreated Then
					Throw New InvalidOperationException("Das Synchronisierungsobjekt muss ein erstelltes Fensterhandle besitzen.")
				End If

				If target.InvokeRequired Then
					' Die Freigabe wird beim späteren Ausführen erneut geprüft.
					Dim unused = target.BeginInvoke(New Action(Sub() Me.RaiseEventIfActive(raiseEventAction)), Nothing)
					Return
				End If
			End If

			Me.RaiseEventIfActive(raiseEventAction)
		End Sub

		''' <summary>Unterdrückt vorgemerkte Ereignisse, wenn die Komponente zum Zeitpunkt der Prüfung bereits freigegeben wurde.</summary>
		''' <param name="raiseEventAction">Die auszuführende Ereignisbenachrichtigung.</param>
		Private Sub RaiseEventIfActive(raiseEventAction As Action)
			SyncLock Me._notificationSyncRoot
				If Me._notificationDisposed Then Return
			End SyncLock
			' Handler außerhalb der Sperre ausführen; eine gleichzeitige Freigabe kann danach erfolgen.
			raiseEventAction()
		End Sub

		''' <summary>
		''' Beendet die Ereigniszustellung und entfernt die Referenz auf das Synchronisierungsobjekt.
		''' </summary>
		Private Sub StopEventDispatch()
			SyncLock Me._notificationSyncRoot
				Me._notificationDisposed = True
				Me._diagnosticMode = False
				Me._pollingEnabled = False
				Me._synchronizingObject = Nothing
				Me._driveTypes.Clear()
			End SyncLock
			Dim timer = Me.PollingTimer
			Me.PollingTimer = Nothing
			If timer IsNot Nothing Then timer.Dispose()
			Me._pollingState = New Dictionary(Of String, PollingDriveState)(StringComparer.OrdinalIgnoreCase)
			Me._debouncer.Clear()
		End Sub

		''' <summary>Aktualisiert bekannte Typen und prüft beide Filter atomar.</summary>
		''' <param name="driveName">Gemeldeter Laufwerksname.</param>
		''' <param name="driveType">Beobachteter Typ oder Unknown bei einer Entfernung.</param>
		''' <param name="hasType">Ob der Typ aus dem aktuellen Ereignis stammt.</param>
		''' <returns>Ob das Ereignis beide aktiven Filter erfüllt.</returns>
		Private Function IsIncluded(driveName As String, driveType As DriveType, hasType As Boolean) As Boolean
			SyncLock Me._notificationSyncRoot
				If Me._notificationDisposed Then Return False
				If Not String.IsNullOrEmpty(driveName) Then
					If hasType Then
						Me._driveTypes(driveName) = driveType
					Else
						Dim knownType As DriveType
						If Me._driveTypes.TryGetValue(driveName, knownType) Then driveType = knownType
					End If
				End If
				If Me._includeLetters.Length > 0 AndAlso (String.IsNullOrEmpty(driveName) OrElse Array.IndexOf(Me._includeLetters, Char.ToUpperInvariant(driveName(0))) < 0) Then Return False
				Return Me._includeDriveTypes.Length = 0 OrElse Array.IndexOf(Me._includeDriveTypes, driveType) >= 0
			End SyncLock
		End Function

		''' <summary>
		''' Prüft, ob ein Laufwerksereignis als Duplikat innerhalb des Entprellungsfensters gilt.
		''' </summary>
		''' <param name="driveName">Der Laufwerksname aus dem Ereignis.</param>
		''' <param name="eventType">Der Typ des Laufwerksereignisses.</param>
		''' <returns>
		''' <see langword="True"/>, wenn das Ereignis unterdrückt werden soll; andernfalls <see langword="False"/>.
		''' </returns>
		Private Function IsDebouncedEvent(driveName As String, eventType As DriveWatcherEventType) As Boolean

			Dim duplicate As Boolean = Me._debouncer.IsDuplicate(driveName, eventType)
			If Me.IsTraceEnabled(System.Diagnostics.TraceLevel.Info) Then
				WriteDiagnostic($"Event={eventType} Drive={driveName} Suppressed={duplicate}")
			End If
			Return duplicate

		End Function

#End Region

#Region "interne Klassen"

		''' <summary>Speichert die zuletzt verlässlich beobachteten Vergleichswerte eines Laufwerks.</summary>
		Private NotInheritable Class PollingDriveState

			''' <summary>Beim letzten Vergleich gelesene Ereignisdaten.</summary>
			Friend ReadOnly Data As DriveWatcherAddedEventArgs

			''' <summary>Letzter bekannter Typ; Unknown bezeichnet einen unbekannten Typ.</summary>
			Friend ReadOnly DriveType As DriveType

			''' <summary>Letzter bekannter Bereitschaftsstatus; Nothing bezeichnet einen unbekannten Status.</summary>
			Friend ReadOnly Ready As Boolean?

			''' <summary>Erstellt einen unveränderlichen Vergleichszustand.</summary>
			''' <param name="data">Aktuelle Ereignisdaten.</param>
			''' <param name="driveType">Zuletzt bekannter Laufwerkstyp.</param>
			''' <param name="ready">Zuletzt bekannte Bereitschaft.</param>
			Friend Sub New(data As DriveWatcherAddedEventArgs, driveType As DriveType, ready As Boolean?)
				Me.Data = data
				Me.DriveType = driveType
				Me.Ready = ready
			End Sub

		End Class

		''' <summary>Stellt Laufwerksinformationen über <see cref="DriveInfo"/> bereit.</summary>
		Private NotInheritable Class DriveWatcherInfoSource

			Implements IDriveWatcherDriveInfoSource

			''' <summary>Fragt die Volumeseriennummer über die Windows-Dateisystem-API ab.</summary>
			''' <param name="rootPath">Stammverzeichnis des Volumes mit abschließendem Backslash.</param>
			''' <param name="volumeName">Nicht benötigter Namenspuffer.</param>
			''' <param name="volumeNameSize">Größe des Namenspuffers.</param>
			''' <param name="serialNumber">Empfängt die Volumeseriennummer.</param>
			''' <param name="maximumComponentLength">Nicht benötigte maximale Komponentenlänge.</param>
			''' <param name="fileSystemFlags">Nicht benötigte Dateisystemflags.</param>
			''' <param name="fileSystemName">Nicht benötigter Dateisystempuffer.</param>
			''' <param name="fileSystemNameSize">Größe des Dateisystempuffers.</param>
			''' <returns>Gibt an, ob die Abfrage erfolgreich war.</returns>
			<DllImport("kernel32.dll", EntryPoint:="GetVolumeInformationW", CharSet:=CharSet.Unicode, SetLastError:=True, ExactSpelling:=True)>
			Private Shared Function GetVolumeInformation(rootPath As String, volumeName As IntPtr, volumeNameSize As UInt32, ByRef serialNumber As UInt32, maximumComponentLength As IntPtr, fileSystemFlags As IntPtr, fileSystemName As IntPtr, fileSystemNameSize As UInt32) As <MarshalAs(UnmanagedType.Bool)> Boolean
			End Function

			''' <summary>Enthält das zugrunde liegende Laufwerksobjekt.</summary>
			Private ReadOnly _drive As DriveInfo

			''' <summary>Initialisiert die Datenquelle für ein Laufwerk.</summary>
			''' <param name="name">Name des abzufragenden Laufwerks.</param>
			Friend Sub New(name As String)
				' Die einzelnen Eigenschaften werden erst bei ihrem Abruf gelesen.
				Me._drive = New DriveInfo(name)
			End Sub

			''' <summary>Ruft den Laufwerkstyp ab.</summary>
			Public ReadOnly Property DriveType As DriveType Implements IDriveWatcherDriveInfoSource.DriveType
				Get
					Return Me._drive.DriveType
				End Get
			End Property

			''' <summary>Ruft die Volumeseriennummer ab und meldet Windows-Fehler als Ausnahme.</summary>
			Public ReadOnly Property VolumeSerialNumber As UInt32 Implements IDriveWatcherDriveInfoSource.VolumeSerialNumber
				Get
					Dim serialNumber As UInt32
					If Not GetVolumeInformation(Me._drive.Name, IntPtr.Zero, 0UI, serialNumber, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 0UI) Then
						Throw New Win32Exception(Marshal.GetLastWin32Error())
					End If
					Return serialNumber
				End Get
			End Property

			''' <summary>Ruft den Bereitschaftsstatus ab.</summary>
			Public ReadOnly Property IsReady As Boolean Implements IDriveWatcherDriveInfoSource.IsReady
				Get
					Return Me._drive.IsReady
				End Get
			End Property

			''' <summary>Ruft die Volumebezeichnung ab.</summary>
			Public ReadOnly Property VolumeLabel As String Implements IDriveWatcherDriveInfoSource.VolumeLabel
				Get
					Return Me._drive.VolumeLabel
				End Get
			End Property

			''' <summary>Ruft den für den aktuellen Benutzer verfügbaren freien Speicherplatz in Bytes ab.</summary>
			Public ReadOnly Property AvailableFreeSpace As Int64 Implements IDriveWatcherDriveInfoSource.AvailableFreeSpace
				Get
					Return Me._drive.AvailableFreeSpace
				End Get
			End Property

			''' <summary>Ruft den gesamten freien Speicherplatz in Bytes ab.</summary>
			Public ReadOnly Property TotalFreeSpace As Int64 Implements IDriveWatcherDriveInfoSource.TotalFreeSpace
				Get
					Return Me._drive.TotalFreeSpace
				End Get
			End Property

			''' <summary>Ruft die Gesamtgröße in Bytes ab.</summary>
			Public ReadOnly Property TotalSize As Int64 Implements IDriveWatcherDriveInfoSource.TotalSize
				Get
					Return Me._drive.TotalSize
				End Get
			End Property

			''' <summary>Ruft den Namen des Dateisystems ab.</summary>
			Public ReadOnly Property DriveFormat As String Implements IDriveWatcherDriveInfoSource.DriveFormat
				Get
					Return Me._drive.DriveFormat
				End Get
			End Property

		End Class

		''' <summary>
		''' Repräsentiert ein unsichtbares natives Fenster zum Empfangen von Windows-Nachrichten für Geräteänderungen.
		''' </summary>
		''' <remarks>
		''' Die Klasse verarbeitet <c> WM_DEVICECHANGE</c>, wertet relevante Broadcast-Strukturen aus und löst bei
		''' Volume-Änderungen die Ereignisse <see cref="DriveAdded"/> und <see cref="DriveRemoved"/> aus.
		''' Für Medienwechsel in Wechsel-/CD-/DVD-Laufwerken stehen zusätzlich
		''' <see cref="MediaInserted"/> und <see cref="MediaRemoved"/> zur Verfügung.
		''' Für Netzlaufwerke stehen zusätzlich <see cref="NetworkDriveAdded"/> und
		''' <see cref="NetworkDriveRemoved"/> zur Verfügung.
		''' </remarks>
		Private NotInheritable Class DriveWatcherNativeForm

			Inherits NativeWindow
			Implements IDisposable

#Region "Variablen"

			''' <summary>Gibt an, ob die Instanz bereits freigegeben wurde.</summary>
			Private _disposedValue As Boolean

#End Region

#Region " Konstanten"

			''' <summary>Windows-Nachricht für Geräteänderungen.</summary>
			''' <remarks>Wird vom Betriebssystem gesendet, wenn z. B. USB-Medien eingesteckt oder entfernt werden.</remarks>
			Private Const WM_DEVICECHANGE As Int32 = &H219

			''' <summary>Ereigniscode für die Ankunft eines Geräts.</summary>
			''' <remarks>Sie geben an, ob ein Gerät angekommen ist oder entfernt wurde.</remarks>
			Private Const DBT_DEVICEARRIVAL As Int32 = &H8000

			''' <summary>Ereigniscode für die abgeschlossene Entfernung eines Geräts.</summary>
			Private Const DBT_DEVICEREMOVECOMPLETE As Int32 = &H8004

			''' <summary>Kennzeichnet einen Medienwechsel.</summary>
			''' <remarks>
			''' Flag-Bits in DEV_BROADCAST_VOLUME.dbcv_flags.
			''' DBTF_MEDIA: Wechselmedium wurde eingelegt/entfernt (z. B. CD/DVD/SD-Karte).
			''' DBTF_NET: Das betroffene Laufwerk ist ein Netzlaufwerk.
			''' </remarks>
			Private Const DBTF_MEDIA As Int16 = &H1

			''' <summary>Kennzeichnet ein Netzlaufwerk.</summary>
			Private Const DBTF_NET As Int16 = &H2

#End Region

#Region "Interne Auflistungen"

			''' <summary>Gerätetypen in Windows-Broadcast-Strukturen.</summary>
			''' <remarks>
			''' Die Werte werden in den Broadcast-Strukturen als Integer geliefert.
			''' Für diese Klasse ist primär DBT_DEVTYP.VOLUME relevant.
			''' </remarks>
			Private Enum DBT_DEVTYP

				''' <summary>Herstellerspezifische Geräteklasse.</summary>
				OEM = 0

				''' <summary>Geräteknoten im Plug-and-Play-Baum.</summary>
				DEVNODE = 1

				''' <summary>Logisches Volume beziehungsweise Laufwerk.</summary>
				VOLUME = 2

				''' <summary>Portgerät.</summary>
				PORT = 3

				''' <summary>Netzwerkressource.</summary>
				NET = 4

				''' <summary>Geräteschnittstellenklasse.</summary>
				DEVICEINTERFACE = 5

				''' <summary>Dateisystem-Handle.</summary>
				HANDLE = 6

			End Enum

#End Region

#Region "Interne Strukturen"

			''' <summary>Gemeinsamer Header einer Geräte-Broadcast-Meldung.</summary>
			''' <remarks>
			''' Die Struktur wird in <c>WM_DEVICECHANGE</c>-Nachrichten übergeben.
			''' Sie enthält die Gesamtgröße der Meldung, den Gerätetyp und ein reserviertes Feld
			''' https://learn.microsoft.com/de-de/windows/win32/api/dbt/ns-dbt-dev_broadcast_hdr
			''' </remarks>
			Private Structure DEV_BROADCAST_HDR

				''' <summary>Gesamtgröße der Struktur in Bytes.</summary>
				Public dbch_size As Int32

				''' <summary>Gerätetyp der Meldung als Wert von <see cref="DBT_DEVTYP"/>.</summary>
				Public dbch_devicetype As Int32

				''' <summary>Von Windows reserviertes Feld.</summary>
				Public dbch_reserved As Int32

			End Structure

			''' <summary>Broadcast-Daten für eine Volume-Änderung.</summary>
			''' <remarks>
			''' Die Struktur wird in <c>WM_DEVICECHANGE</c>-Nachrichten übergeben. Sie enthält die Gesamtgröße der Meldung,
			''' den Gerätetyp, ein reserviertes Feld, die Laufwerksmaske und Zusatzinformationen.
			''' https://learn.microsoft.com/de-de/windows/win32/api/dbt/ns-dbt-dev_broadcast_volume
			''' </remarks>
			Private Structure DEV_BROADCAST_VOLUME

				''' <summary>Gesamtgröße der Struktur in Bytes.</summary>
				Public dbch_size As Int32

				''' <summary>Gerätetyp der Meldung für ein Volume. (für Volumes: DBT_DEVTYP.VOLUME)</summary>
				Public dbch_devicetype As Int32

				''' <summary>Von Windows reserviertes Feld.</summary>
				Public dbch_reserved As Int32

				''' <summary>Bitmaske der betroffenen Laufwerksbuchstaben von A bis Z. (Bit 0=A ... Bit 25=Z)</summary>
				Public dbcv_unitmask As Int32

				''' <summary>Zusatzinformationen zum Medienwechsel oder Netzlaufwerk als Bitmaske.</summary>
				''' <remarks> Die Werte sind in den Konstanten DBTF_MEDIA  (&amp;H1 - Medienwechsel) und DBTF_NET (&amp;H2 -Netzlaufwerk) definiert. </remarks>
				Public dbcv_flags As Int16

			End Structure

#End Region

#Region "Öffentliche Ereignisse"

			''' <summary>Meldet eine empfangene Geräteänderung mit den sicher auswertbaren Rohfeldern.</summary>
			''' <param name="sender">Das Empfangsfenster.</param>
			''' <param name="eventCode">Unveränderter Windows-Ereigniscode.</param>
			''' <param name="deviceType">Gerätetyp aus einem gültigen Header oder Nothing.</param>
			''' <param name="unitMask">Volume-Bitmaske oder Nothing.</param>
			''' <param name="flags">Volume-Flags oder Nothing.</param>
			Public Event RawDeviceObserved(sender As Object, eventCode As Int64, deviceType As Int32?, unitMask As Int32?, flags As Int16?)

			''' <summary>Wird vor der Verarbeitung einer gültigen Volume-Meldung ausgelöst.</summary>
			''' <param name="sender">Das Empfangsfenster.</param>
			''' <param name="eventCode">Der Windows-Ereigniscode.</param>
			''' <param name="driveName">Der erste gemeldete Laufwerksname.</param>
			''' <param name="unitMask">Die unveränderte Laufwerksmaske.</param>
			''' <param name="flags">Die unveränderten Volume-Flags.</param>
			Public Event VolumeObserved(sender As Object, eventCode As Int32, driveName As String, unitMask As Int32, flags As Int16)

			''' <summary>Wird ausgelöst, wenn ein logisches Volume vom Betriebssystem als hinzugefügt gemeldet wird. </summary>
			''' <param name="sender">Die auslösende Instanz von <see cref="DriveWatcherNativeForm"/>.</param>
			''' <param name="e">Der gemeldete Laufwerksname.</param>
			Public Event DriveAdded(sender As Object, e As String)

			''' <summary>Wird ausgelöst, wenn ein logisches Volume vom Betriebssystem als entfernt gemeldet wird.</summary>
			''' <param name="sender">Die auslösende Instanz von <see cref="DriveWatcherNativeForm"/>.</param>
			''' <param name="e">Der gemeldete Laufwerksname.</param>
			Public Event DriveRemoved(sender As Object, e As String)

			''' <summary>Wird ausgelöst, wenn ein Medium in einem bestehenden Wechsel-/CD-/DVD-Laufwerk eingelegt wurde.</summary>
			''' <param name="sender">Die auslösende Instanz von <see cref="DriveWatcherNativeForm"/>.</param>
			''' <param name="e">Der gemeldete Laufwerksname.</param>
			Public Event MediaInserted(sender As Object, e As String)

			''' <summary>Wird ausgelöst, wenn ein Medium aus einem bestehenden Wechsel-/CD-/DVD-Laufwerk entfernt wurde.</summary>
			''' <param name="sender">Die auslösende Instanz von <see cref="DriveWatcherNativeForm"/>.</param>
			''' <param name="e">Der gemeldete Laufwerksname.</param>
			Public Event MediaRemoved(sender As Object, e As String)

			''' <summary>Wird ausgelöst, wenn ein Netzlaufwerk vom Betriebssystem als hinzugefügt gemeldet wird.</summary>
			''' <param name="sender">Die auslösende Instanz von <see cref="DriveWatcherNativeForm"/>.</param>
			''' <param name="e">Der gemeldete Laufwerksname.</param>
			Public Event NetworkDriveAdded(sender As Object, e As String)

			''' <summary>Wird ausgelöst, wenn ein Netzlaufwerk vom Betriebssystem als entfernt gemeldet wird.</summary>
			''' <param name="sender">Die auslösende Instanz von <see cref="DriveWatcherNativeForm"/>.</param>
			''' <param name="e">Der gemeldete Laufwerksname.</param>
			Public Event NetworkDriveRemoved(sender As Object, e As String)

#End Region

#Region "Öffentliche Methoden"

			''' <summary>
			''' Initialisiert eine neue Instanz von <see cref="DriveWatcherNativeForm"/> und erstellt ein eigenes Fensterhandle.
			''' </summary>
			Public Sub New()
				' NativeWindow besitzt anfangs kein eigenes Fensterhandle.
				' Durch CreateHandle erzeugen wir ein unsichtbares Fenster,
				' an das Windows Nachrichten zustellen kann.
				Me.CreateHandle(New CreateParams)
			End Sub

			''' <summary>
			''' Erstellt das Empfangsfenster, solange die Instanz nicht freigegeben wurde.
			''' </summary>
			''' <param name="cp">Die Parameter für das native Fenster.</param>
			''' <exception cref="ObjectDisposedException">Die Instanz wurde bereits freigegeben.</exception>
			''' <exception cref="InvalidOperationException">Für diese Instanz existiert bereits ein Fensterhandle.</exception>
			Public Overrides Sub CreateHandle(cp As CreateParams)
#If NET8_0_OR_GREATER Then
				ObjectDisposedException.ThrowIf(Me._disposedValue, Me)
#Else
            If Me._disposedValue Then Throw New ObjectDisposedException(NameOf(DriveWatcherNativeForm))
#End If
				MyBase.CreateHandle(cp)
			End Sub

			''' <summary>
			''' Gibt Ressourcen der Instanz frei.
			''' </summary>
			Public Sub Dispose() Implements IDisposable.Dispose
				Me.Dispose(disposing:=True)
				GC.SuppressFinalize(Me)
			End Sub

			''' <summary>
			''' Implementiert das eigentliche Dispose-Muster.
			''' </summary>
			''' <param name="disposing">
			''' <see langword="True"/>, wenn verwaltete Ressourcen freigegeben werden sollen; andernfalls
			''' <see langword="False"/>.
			''' </param>
			Protected Sub Dispose(disposing As Boolean)
				If Not Me._disposedValue Then
					If disposing Then
						' Das von CreateHandle erzeugte Fensterhandle freigeben.
						' Danach werden keine weiteren Nachrichten mehr empfangen.
						Me.DestroyHandle()
					End If

					Me._disposedValue = True
				End If
			End Sub

#End Region

#Region "Interne Methoden"

			''' <summary>Prüft den Broadcast-Header und verarbeitet Volume-Strukturen oder meldet die verfügbaren Rohdaten.</summary>
			''' <param name="m">Die empfangene Windows-Nachricht.</param>
			Private Sub HandleHeader(ByRef m As Message)

				Dim header As DEV_BROADCAST_HDR

				' Vor dem Auslesen den Zeiger und die gemeldete Mindestgröße prüfen.
				If m.LParam = IntPtr.Zero Then
					RaiseEvent RawDeviceObserved(Me, m.WParam.ToInt64(), Nothing, Nothing, Nothing)

					Trace.TraceWarning("WM_DEVICECHANGE enthält keinen Geräteheader.")
					Return

				End If

				If Marshal.ReadInt32(m.LParam) < Marshal.SizeOf(Of DEV_BROADCAST_HDR)() Then
					RaiseEvent RawDeviceObserved(Me, m.WParam.ToInt64(), Nothing, Nothing, Nothing)

					Trace.TraceWarning("WM_DEVICECHANGE enthält einen zu kurzen Geräteheader.")
					Return

				End If

				header = DirectCast(m.GetLParam(header.GetType), DEV_BROADCAST_HDR)

				If header.dbch_devicetype = DBT_DEVTYP.VOLUME Then

					' Die Volume-Struktur benötigt mehr Platz als der gemeinsame Header.
					If header.dbch_size < Marshal.SizeOf(Of DEV_BROADCAST_VOLUME)() Then
						RaiseEvent RawDeviceObserved(Me, m.WParam.ToInt64(), header.dbch_devicetype, Nothing, Nothing)
						Trace.TraceWarning("WM_DEVICECHANGE enthält eine zu kurze Volume-Struktur.")
						Return
					End If

					Me.HandleVolume(m)

				Else
					RaiseEvent RawDeviceObserved(Me, m.WParam.ToInt64(), header.dbch_devicetype, Nothing, Nothing)

				End If

			End Sub

			''' <summary>
			''' Verarbeitet Volume-Benachrichtigungen und löst die entsprechenden .NET-Ereignisse aus.
			''' </summary>
			''' <param name="m">Die empfangene Windows-Nachricht.</param>
			Private Sub HandleVolume(ByRef m As Message)
				Dim volume As DEV_BROADCAST_VOLUME

				' lParam als Volume-Struktur auslesen. Darin liegt u. a. die Unit-Maske,
				' aus der der Laufwerksbuchstabe berechnet wird.
				Dim objVolume As Object = m.GetLParam(volume.GetType)
				If Not VisualBasic.IsNothing(objVolume) Then
					volume = DirectCast(objVolume, DEV_BROADCAST_VOLUME)
					RaiseEvent RawDeviceObserved(Me, m.WParam.ToInt64(), volume.dbch_devicetype, volume.dbcv_unitmask, volume.dbcv_flags)

					' Der Name ist bereits bekannt, auch wenn das Laufwerk nicht mehr lesbar ist.
					Dim driveLetter As Char = Me.DriveFromMask(volume.dbcv_unitmask)
					If driveLetter = ControlChars.NullChar Then
						Trace.TraceWarning("WM_DEVICECHANGE enthält keine gültige Laufwerksmaske.")
						Return
					End If
					Dim driveName As String = $"{driveLetter}:\"
					RaiseEvent VolumeObserved(Me, CInt(m.WParam), driveName, volume.dbcv_unitmask, volume.dbcv_flags)

					' wParam enthält den konkreten Änderungstyp (Ankunft/Entfernen).
					' dbcv_flags enthält Zusatzkontext zur Art des Volumes.
					Dim isMediaEvent As Boolean = (volume.dbcv_flags And DBTF_MEDIA) = DBTF_MEDIA
					Dim isNetworkVolume As Boolean = (volume.dbcv_flags And DBTF_NET) = DBTF_NET
					Select Case CInt(m.WParam)
						Case DBT_DEVICEARRIVAL
							' Internes Ereignis „Laufwerk hinzugefügt" weitergeben.
							RaiseEvent DriveAdded(Me, driveName)

							' Bei gesetztem DBTF_MEDIA handelt es sich um einen Medienwechsel
							' (z. B. CD eingelegt, SD-Karte eingesetzt) im vorhandenen Laufwerk.
							If isMediaEvent AndAlso Not isNetworkVolume Then
								RaiseEvent MediaInserted(Me, driveName)
							End If

							' Bei gesetztem DBTF_NET handelt es sich um ein Netzlaufwerk.
							If isNetworkVolume Then
								RaiseEvent NetworkDriveAdded(Me, driveName)
							End If
						Case DBT_DEVICEREMOVECOMPLETE
							' Internes Ereignis „Laufwerk entfernt" weitergeben.
							RaiseEvent DriveRemoved(Me, driveName)

							' Bei gesetztem DBTF_MEDIA handelt es sich um einen Medienwechsel
							' (z. B. CD entnommen, SD-Karte entfernt) im vorhandenen Laufwerk.
							If isMediaEvent AndAlso Not isNetworkVolume Then
								RaiseEvent MediaRemoved(Me, driveName)
							End If

							' Bei gesetztem DBTF_NET handelt es sich um ein Netzlaufwerk.
							If isNetworkVolume Then
								RaiseEvent NetworkDriveRemoved(Me, driveName)
							End If
					End Select
				End If
			End Sub

			''' <summary>
			''' Ermittelt aus der Unit-Maske den ersten enthaltenen Laufwerksbuchstaben.
			''' </summary>
			''' <param name="mask">Bitmaske aus <c>dbcv_unitmask</c>.</param>
			''' <returns>Den Laufwerksbuchstaben von <c>A</c> bis <c>Z</c>.</returns>
			''' <remarks>Wenn kein Laufwerksbuchstabe gesetzt ist, wird das Nullzeichen zurückgegeben.</remarks>
			Private Function DriveFromMask(mask As Int32) As Char

				' Standardwert für den Fall, dass kein Bit gesetzt ist.
				Dim result As Char = ControlChars.NullChar
				' Jedes Bit der Maske steht für einen Buchstaben:
				' Bit 0 = A, Bit 1 = B, ..., Bit 25 = Z.
				For b As Int32 = 0 To 25
					If (mask And CInt(2 ^ b)) <> 0 Then

						' ASCII 65 entspricht „A".
						result = VisualBasic.Chr(65 + b)
						Exit For
					End If
				Next b
				Return result
			End Function

#End Region

#Region "Überschriebene Methoden"

			''' <summary>
			''' Verarbeitet eingehende Fensternachrichten und reagiert auf <c> WM_DEVICECHANGE</c>.
			''' </summary>
			''' <param name="m">Die zu verarbeitende Windows-Nachricht.</param>
			Protected Overrides Sub WndProc(ByRef m As Message)

				' Zentrale Eintrittsstelle für alle Fensternachrichten dieses NativeWindow.
				' Für dieses Control interessiert ausschließlich WM_DEVICECHANGE.
				If m.Msg = WM_DEVICECHANGE Then
					If m.WParam = New IntPtr(DBT_DEVICEARRIVAL) OrElse m.WParam = New IntPtr(DBT_DEVICEREMOVECOMPLETE) Then
						Me.HandleHeader(m)
					Else
						' Andere Ereignistypen besitzen unterschiedliche lParam-Formate.
						RaiseEvent RawDeviceObserved(Me, m.WParam.ToInt64(), Nothing, Nothing, Nothing)
					End If
				End If

				' Nicht verarbeitete Nachrichten an die Basisklasse weiterreichen.
				MyBase.WndProc(m)
			End Sub

			''' <summary>
			''' Finalizer als Sicherheitsnetz für den Fall, dass <see cref="Dispose()"/> nicht aufgerufen wurde.
			''' </summary>
			Protected Overrides Sub Finalize()

				' Kein managed Cleanup mehr; nur das allgemeine Dispose-Muster abschließen.
				Me.Dispose(disposing:=False)
				MyBase.Finalize()
			End Sub

#End Region

		End Class

#End Region

#Region "öffentliche Klassen"

		''' <summary>Stellt die beim Abruf ermittelten Informationen eines Laufwerks unveränderlich bereit.</summary>
		''' <remarks>Fehlgeschlagene Abfragen sind in <see cref="ReadErrors"/> enthalten; Detailwerte werden nur bei Bereitschaft gelesen.</remarks>
		Public NotInheritable Class DriveWatcherDriveSnapshot

			''' <summary>Erstellt eine unabhängige Momentaufnahme aus den gelesenen Laufwerksdaten.</summary>
			''' <param name="source">Die durch den Laufwerksleser ermittelten Daten.</param>
			Friend Sub New(source As DriveWatcherAddedEventArgs)
				Me.DriveName = source.DriveName
				Me.DriveType = source.DriveType
				Me.IsReady = source.IsReady
				Me.VolumeLabel = source.VolumeLabel
				Me.DriveFormat = source.DriveFormat
				Me.AvailableFreeSpace = source.AvailableFreeSpace
				Me.TotalFreeSpace = source.TotalFreeSpace
				Me.TotalSize = source.TotalSize
				Dim errors As New Dictionary(Of String, Exception)(StringComparer.Ordinal)
				For Each entry In source.ReadErrors
					errors.Add(entry.Key, entry.Value)
				Next
				Me.ReadErrors = New ReadOnlyDictionary(Of String, Exception)(errors)
			End Sub

			''' <summary>Ruft den Namen des Laufwerks ab.</summary>
			Public ReadOnly Property DriveName As String

			''' <summary>Ruft den Laufwerkstyp oder bei einem Lesefehler Unknown ab.</summary>
			Public ReadOnly Property DriveType As DriveType

			''' <summary>Gibt an, ob das Laufwerk zum Zeitpunkt der Abfrage bereit war.</summary>
			Public ReadOnly Property IsReady As Boolean

			''' <summary>Ruft die Volumebezeichnung ab; ohne verfügbaren Wert ist sie leer.</summary>
			Public ReadOnly Property VolumeLabel As String

			''' <summary>Ruft das Dateisystem ab; ohne verfügbaren Wert ist es leer.</summary>
			Public ReadOnly Property DriveFormat As String

			''' <summary>Ruft den für den aktuellen Benutzer verfügbaren Speicher in Bytes ab.</summary>
			Public ReadOnly Property AvailableFreeSpace As Int64

			''' <summary>Ruft den gesamten freien Speicher in Bytes ab.</summary>
			Public ReadOnly Property TotalFreeSpace As Int64

			''' <summary>Ruft die Gesamtgröße des Laufwerks in Bytes ab.</summary>
			Public ReadOnly Property TotalSize As Int64

			''' <summary>Ruft die schreibgeschützte Zuordnung fehlgeschlagener Einzelabfragen ab.</summary>
			Public ReadOnly Property ReadErrors As IReadOnlyDictionary(Of String, Exception)

		End Class

		''' <summary>Erstellt eine Momentaufnahme verfügbarer Laufwerksinformationen.</summary>
		Public NotInheritable Class DriveWatcherInfoSnapshotReader

			''' <summary>Verhindert die Instanziierung der Hilfsklasse.</summary>
			Private Sub New()
			End Sub

			''' <summary>Liest eine Momentaufnahme über die reguläre Laufwerksdatenquelle.</summary>
			''' <param name="name">Name des abzufragenden Laufwerks.</param>
			''' <returns>Die Laufwerksdaten und gegebenenfalls Lesefehler.</returns>
			Friend Shared Function Read(name As String) As DriveWatcherAddedEventArgs

				Return Read(name, Function(driveName) New DriveWatcherInfoSource(driveName))

			End Function

			''' <summary>Liest die angegebenen Laufwerke über die bereitgestellte Datenquellenfabrik.</summary>
			''' <param name="names">Bei der Enumeration ermittelte Laufwerksnamen.</param>
			''' <param name="factory">Erstellt die Datenquelle für einen Laufwerksnamen.</param>
			''' <returns>Eine schreibgeschützte Liste unabhängiger Momentaufnahmen.</returns>
			Friend Shared Function ReadCurrent(names As IEnumerable(Of String), factory As Func(Of String, IDriveWatcherDriveInfoSource)) As IReadOnlyList(Of DriveWatcherDriveSnapshot)
				Dim result As New List(Of DriveWatcherDriveSnapshot)()
				For Each name In names
					result.Add(New DriveWatcherDriveSnapshot(Read(name, factory, False)))
				Next
				Return result.AsReadOnly()
			End Function

			''' <summary>Liest eine Momentaufnahme über eine vorgegebene Datenquellenfabrik.</summary>
			''' <param name="name">Name des abzufragenden Laufwerks.</param>
			''' <param name="factory">Erstellt die Datenquelle für den Laufwerksnamen.</param>
			''' <param name="includeSerialNumber">Gibt an, ob die Volumeseriennummer gelesen wird.</param>
			''' <returns>Die Laufwerksdaten und gegebenenfalls Lesefehler.</returns>
			''' <exception cref="ArgumentNullException">Die Fabrik ist <see langword="Nothing"/>.</exception>
			''' <exception cref="InvalidOperationException">Die Fabrik liefert ohne erfassten Lesefehler keine Datenquelle.</exception>
			Friend Shared Function Read(name As String, factory As Func(Of String, IDriveWatcherDriveInfoSource), Optional includeSerialNumber As Boolean = True) As DriveWatcherAddedEventArgs

				ArgumentNullException.ThrowIfNull(factory, NameOf(factory))

				Dim result As New DriveWatcherAddedEventArgs(name) With {.VolumeLabel = "", .DriveFormat = ""}
				Dim source = ReadValue(result, NameOf(DriveInfo), Function() factory(name), DirectCast(Nothing, IDriveWatcherDriveInfoSource))

				If source Is Nothing Then

					If result.ReadErrors.Count = 0 Then Throw New InvalidOperationException("Die Laufwerksabfrage lieferte keine Datenquelle.")
					Return result

				End If

				result.DriveType = ReadValue(result, NameOf(result.DriveType), Function() source.DriveType, DriveType.Unknown)
				result.IsNetwork = result.DriveType = DriveType.Network
				result.IsReady = ReadValue(result, NameOf(result.IsReady), Function() source.IsReady, False)

				' Medienabhängige Eigenschaften nur bei gemeldeter Bereitschaft abfragen.
				If result.IsReady Then

					' Einzelne Fehler dürfen die übrigen Metadaten nicht unterdrücken.
					result.VolumeLabel = ReadValue(result, NameOf(result.VolumeLabel), Function() source.VolumeLabel, "")
					result.AvailableFreeSpace = ReadValue(result, NameOf(result.AvailableFreeSpace), Function() source.AvailableFreeSpace, 0L)
					result.TotalFreeSpace = ReadValue(result, NameOf(result.TotalFreeSpace), Function() source.TotalFreeSpace, 0L)
					result.TotalSize = ReadValue(result, NameOf(result.TotalSize), Function() source.TotalSize, 0L)
					result.DriveFormat = ReadValue(result, NameOf(result.DriveFormat), Function() source.DriveFormat, "")
					If includeSerialNumber Then
						result.VolumeSerialNumber = ReadValue(Of UInt32?)(result, NameOf(result.VolumeSerialNumber), Function() source.VolumeSerialNumber, Nothing)
					End If

				End If

				Return result

			End Function

			''' <summary>Liest einen Wert und erfasst erwartete Zugriffs- und Abfragefehler.</summary>
			''' <typeparam name="T">Typ des gelesenen Werts.</typeparam>
			''' <param name="result">Momentaufnahme zur Aufnahme eines Lesefehlers.</param>
			''' <param name="propertyName">Name der Eigenschaft oder der Laufwerksabfrage.</param>
			''' <param name="getter">Funktion zum Lesen des Werts.</param>
			''' <param name="fallback">Ersatzwert bei einem erfassten Fehler.</param>
			''' <returns>Der gelesene Wert oder der Ersatzwert.</returns>
			Private Shared Function ReadValue(Of T)(result As DriveWatcherAddedEventArgs, propertyName As String, getter As Func(Of T), fallback As T) As T

				Try

					Return getter()

				Catch ex As IOException
					result.AddReadError(propertyName, ex)

				Catch ex As UnauthorizedAccessException
					result.AddReadError(propertyName, ex)

				Catch ex As SecurityException
					result.AddReadError(propertyName, ex)

				Catch ex As Win32Exception
					result.AddReadError(propertyName, ex)

					' Argumentfehler nur beim Erstellen der Datenquelle abfangen.
				Catch ex As ArgumentException When propertyName = NameOf(DriveInfo)
					result.AddReadError(propertyName, ex)

				End Try

				Return fallback

			End Function

		End Class

		''' <summary>Unterdrückt kurzzeitig wiederholte Laufwerksereignisse gleichen Typs.</summary>
		Public NotInheritable Class DriveWatcherEventDebouncer

			''' <summary>Zeitfenster für Wiederholungen in Millisekunden.</summary>
			Private Const WindowMilliseconds As Int32 = 200

			''' <summary>Schützt den Ereignisspeicher vor gleichzeitigem Zugriff.</summary>
			Private ReadOnly _syncRoot As New Object()

			''' <summary>Speichert Zeitstempel je Laufwerk und Ereignistyp.</summary>
			Private ReadOnly _events As New Dictionary(Of String, Int64?())(StringComparer.OrdinalIgnoreCase)

			''' <summary>Liefert den aktuellen Zeitstempel.</summary>
			Private ReadOnly _clock As Func(Of Int64)

			''' <summary>Gibt die Zeitstempeltakte pro Sekunde an.</summary>
			Private ReadOnly _frequency As Int64

			''' <summary>Initialisiert die Entprellung mit der Stoppuhr als Zeitquelle.</summary>
			Public Sub New()

				Me.New(AddressOf Stopwatch.GetTimestamp, Stopwatch.Frequency)

			End Sub

			''' <summary>Initialisiert die Entprellung mit einer vorgegebenen Zeitquelle.</summary>
			''' <param name="clock">Funktion zum Abrufen des aktuellen Zeitstempels.</param>
			''' <param name="frequency">Positive Anzahl der Zeitstempeltakte pro Sekunde.</param>
			''' <exception cref="ArgumentNullException">Die Zeitquelle ist <see langword="Nothing"/>.</exception>
			''' <exception cref="ArgumentOutOfRangeException">Die Frequenz ist nicht positiv.</exception>
			Friend Sub New(clock As Func(Of Int64), frequency As Int64)

				ArgumentNullException.ThrowIfNull(clock, NameOf(clock))
				ArgumentOutOfRangeException.ThrowIfNegativeOrZero(frequency, NameOf(frequency))
				Me._clock = clock
				Me._frequency = frequency

			End Sub

			''' <summary>Prüft ein Ereignis und merkt neue Ereignisse für das Zeitfenster vor.</summary>
			''' <param name="driveName">Laufwerksname; <see langword="Nothing"/> gilt als leerer Name.</param>
			''' <param name="eventType">Art des Ereignisses.</param>
			''' <returns><see langword="True"/>, wenn das Ereignis noch als Duplikat gilt.</returns>
			Friend Function IsDuplicate(driveName As String, eventType As DriveWatcherEventType) As Boolean

				SyncLock Me._syncRoot

					Dim now As Int64 = Me._clock()
					Dim expiredDrives As New List(Of String)()

					' Abgelaufene Zeitstempel entfernen und leere Laufwerkseinträge sammeln.
					For Each entry In Me._events

						Dim hasActiveEvent As Boolean = False

						For index As Int32 = 0 To entry.Value.Length - 1

							If entry.Value(index).HasValue Then

								If Me.IsExpired(now, entry.Value(index).Value) Then entry.Value(index) = Nothing
								If entry.Value(index).HasValue Then hasActiveEvent = True

							End If

						Next

						If Not hasActiveEvent Then expiredDrives.Add(entry.Key)

					Next

					' Einträge erst nach dem Durchlaufen des Wörterbuchs entfernen.
					For Each expiredDrive In expiredDrives

						Dim unused = Me._events.Remove(expiredDrive)

					Next

					Dim key As String = If(driveName, "")
					Dim events As Int64?() = Nothing

					If Not Me._events.TryGetValue(key, events) Then

						events = New Int64?(5) {}
						Me._events.Add(key, events)

					End If

					Dim eventIndex As Int32 = CInt(eventType)
					If events(eventIndex).HasValue Then Return True

					' Ein entgegengesetzter Zustandswechsel macht die frühere Meldung erneut möglich.
					' Die Aufzählungswerte ordnen entgegengesetzte Ereignisse paarweise an.
					events(eventIndex Xor 1) = Nothing
					events(eventIndex) = now

					Return False

				End SyncLock

			End Function

			''' <summary>Prüft, ob ein Zeitstempel außerhalb des Entprellungsfensters liegt.</summary>
			''' <param name="now">Aktueller Zeitstempel.</param>
			''' <param name="previous">Zeitstempel des früheren Ereignisses.</param>
			''' <returns><see langword="True"/>, wenn das Zeitfenster überschritten ist.</returns>
			Private Function IsExpired(now As Int64, previous As Int64) As Boolean

				Return CDbl(now - previous) * 1000.0 / Me._frequency > WindowMilliseconds

			End Function

			''' <summary>Entfernt alle gespeicherten Ereignisse.</summary>
			Friend Sub Clear()

				SyncLock Me._syncRoot

					Me._events.Clear()

				End SyncLock

			End Sub

		End Class

		''' <summary>Stellt eine unveränderliche Kopie der verfügbaren Daten einer nativen Geräteänderung bereit.</summary>
		''' <remarks>Ein nicht verfügbarer Strukturwert ist <see langword="Nothing"/>; native Zeiger werden nicht gespeichert.</remarks>
		Public NotInheritable Class DriveWatcherRawDeviceEventArgs

			Inherits EventArgs

			''' <summary>Erstellt Ereignisdaten aus der synchron empfangenen Windows-Nachricht.</summary>
			''' <param name="eventCode">Unveränderter numerischer Wert von wParam.</param>
			''' <param name="deviceType">Gerätetyp aus einem gültigen Header oder Nothing.</param>
			''' <param name="unitMask">Unveränderte Volume-Bitmaske oder Nothing.</param>
			''' <param name="flags">Unveränderte Volume-Flags oder Nothing.</param>
			''' <param name="timestampUtc">Zeitpunkt des Nachrichtenempfangs in UTC.</param>
			Friend Sub New(eventCode As Int64, deviceType As Int32?, unitMask As Int32?, flags As Int16?, timestampUtc As DateTimeOffset)
				Me.EventCode = eventCode
				Me.DeviceType = deviceType
				Me.UnitMask = unitMask
				Me.Flags = flags
				Me.TimestampUtc = timestampUtc
			End Sub

			''' <summary>Ruft den numerischen Windows-Geräteereigniscode aus wParam ab.</summary>
			Public ReadOnly Property EventCode As Int64

			''' <summary>Ruft den nativen Gerätetyp ab, sofern ein gültiger Header ausgewertet wurde.</summary>
			Public ReadOnly Property DeviceType As Int32?

			''' <summary>Ruft die unveränderte 32-Bit-Volume-Laufwerksmaske ab, sofern verfügbar.</summary>
			Public ReadOnly Property UnitMask As Int32?

			''' <summary>Ruft die unveränderten 16-Bit-Volume-Flags ab, sofern verfügbar.</summary>
			Public ReadOnly Property Flags As Int16?

			''' <summary>Ruft den UTC-Zeitpunkt des Nachrichtenempfangs ab.</summary>
			Public ReadOnly Property TimestampUtc As DateTimeOffset

		End Class

		''' <summary>Definiert die Datenquelle für eine Laufwerksmomentaufnahme.</summary>
		Public Interface IDriveWatcherDriveInfoSource

			''' <summary>Ruft den Laufwerkstyp ab.</summary>
			ReadOnly Property DriveType As DriveType

			''' <summary>Ruft den Bereitschaftsstatus ab.</summary>
			ReadOnly Property IsReady As Boolean

			''' <summary>Ruft die Volumebezeichnung ab.</summary>
			ReadOnly Property VolumeLabel As String

			''' <summary>Ruft den für den aktuellen Benutzer verfügbaren freien Speicherplatz in Bytes ab.</summary>
			ReadOnly Property AvailableFreeSpace As Int64

			''' <summary>Ruft den gesamten freien Speicherplatz in Bytes ab.</summary>
			ReadOnly Property TotalFreeSpace As Int64

			''' <summary>Ruft die Gesamtgröße in Bytes ab.</summary>
			ReadOnly Property TotalSize As Int64

			''' <summary>Ruft den Namen des Dateisystems ab.</summary>
			ReadOnly Property DriveFormat As String

			''' <summary>Ruft die vom Dateisystem vergebene Volumeseriennummer ab.</summary>
			ReadOnly Property VolumeSerialNumber As UInt32

		End Interface

#End Region

#Region "öffentliche Enumerationen"

		''' <summary>
		''' Stellt Ereignisdaten für ein hinzugefügtes Laufwerk bereit.
		''' </summary>
		''' <remarks>
		''' Diese Argumente werden typischerweise mit einem Ereignis wie <c>DriveWatcher.DriveAdded</c>
		''' übergeben und enthalten<br/>
		''' grundlegende Metadaten des erkannten Laufwerks<br/>
		''' (z. B. Name, Volumebezeichnung, Dateisystem, Typ und Speichergrößen in Bytes).
		''' </remarks>
		Public Class DriveWatcherAddedEventArgs

			Inherits EventArgs

			''' <summary>Speichert Lesefehler nach Eigenschaftsnamen.</summary>
			Private ReadOnly _readErrorsDictionary As New Dictionary(Of String, Exception)(StringComparer.Ordinal)

#Region "Öffentliche Eigenschaften"

			''' <summary>
			''' Ruft den Namen eines Laufwerks ab oder legt ihn fest, z. B. <c>C:\</c>.
			''' </summary>
			''' <remarks>
			''' Der Wert entspricht typischerweise <see cref="IO.DriveInfo.Name"/>.
			''' </remarks>
			Public Property DriveName As String

			''' <summary>
			''' Ruft die Volumebezeichnung eines Laufwerks ab oder legt diese fest.
			''' </summary>
			''' <remarks>
			''' Entspricht der vom Betriebssystem gemeldeten Bezeichnung (z. B. „System“,
			''' „USB_STICK“).
			''' </remarks>
			Public Property VolumeLabel As String

			''' <summary>
			''' Ruft die Gesamtmenge an verfügbarem freiem Speicherplatz in Bytes ab<br/>
			''' oder legt sie fest, die für den aktuellen Benutzer auf dem Laufwerk verfügbar
			''' ist.
			''' </summary>
			''' <remarks>
			''' Dieser Wert kann von <see cref="TotalFreeSpace"/> abweichen, wenn Kontingente
			''' gelten.
			''' </remarks>
			Public Property AvailableFreeSpace As Int64

			''' <summary>
			''' Ruft die Gesamtmenge an freiem Speicherplatz in Bytes ab<br/>
			''' oder legt sie fest, die auf dem Laufwerk verfügbar ist (unabhängig von
			''' Benutzerkontingenten).
			''' </summary>
			Public Property TotalFreeSpace As Int64

			''' <summary>
			''' Ruft die Gesamtgröße des Speicherplatzes in Bytes auf einem Laufwerk ab<br/>
			''' oder legt sie fest.
			''' </summary>
			Public Property TotalSize As Int64

			''' <summary>
			''' Ruft den Namen des Dateisystems ab oder legt ihn fest, z. B. <c>NTFS</c> oder <c>FAT32</c>.
			''' </summary>
			Public Property DriveFormat As String

			''' <summary>
			''' Ruft den Laufwerkstyp ab oder legt ihn fest,<br/>
			''' z. B. <see cref="IO.DriveType.CDRom"/>, <see
			''' cref="IO.DriveType.Removable"/>, <see
			''' cref="IO.DriveType.Network"/> oder <see
			''' cref="IO.DriveType.Fixed"/>.
			''' </summary>
			Public Property DriveType As IO.DriveType

			''' <summary>
			''' Ruft einen Wert ab oder legt diesen fest, der angibt, ob ein Laufwerk bereit
			''' ist<br/>
			''' (Medien vorhanden, lesbar).
			''' </summary>
			Public Property IsReady As Boolean

			''' <summary>Ruft die vom Dateisystem gemeldete Volumeseriennummer ab oder legt sie fest.</summary>
			''' <remarks>Ein nicht verfügbarer Wert ist <see langword="Nothing"/>; er ist keine Hardware-Seriennummer.</remarks>
			Public Property VolumeSerialNumber As UInt32?

			''' <summary>Gibt an, ob das Laufwerk als Netzlaufwerk erkannt wurde.</summary>
			''' <remarks>Bei unbekanntem Laufwerkstyp ist der Wert standardmäßig <see langword="False"/>.</remarks>
			Public Property IsNetwork As Boolean

			''' <summary>Ruft die Fehler beim Lesen der Laufwerksinformationen ab. Die Schlüssel entsprechen den Eigenschaftsnamen; <c>DriveInfo</c> bezeichnet einen Fehler beim Erstellen der Abfrage.</summary>
			''' <remarks>Die Auflistung ist schreibgeschützt. Eine leere Auflistung bedeutet nicht, dass nicht abgefragte Detailwerte verfügbar waren.</remarks>
			Public ReadOnly Property ReadErrors As IReadOnlyDictionary(Of String, Exception)

			''' <summary>Erfasst einen Lesefehler für eine Eigenschaft.</summary>
			''' <param name="propertyName">Name der Eigenschaft oder der Laufwerksabfrage.</param>
			''' <param name="errorValue">Beim Lesen aufgetretene Ausnahme.</param>
			Friend Sub AddReadError(propertyName As String, errorValue As Exception)
				Me._readErrorsDictionary.Add(propertyName, errorValue)
			End Sub

#End Region

#Region "Öffentliche Methoden"

			''' <summary>
			''' Initialisiert eine leere Instanz von <see cref="DriveWatcherAddedEventArgs"/>.
			''' </summary>
			Public Sub New()

				MyBase.New
				' Die Sicht bleibt mit dem internen Fehlerwörterbuch verbunden.
				Me.ReadErrors = New ReadOnlyDictionary(Of String, Exception)(Me._readErrorsDictionary)

			End Sub

			''' <summary>
			''' Initialisiert eine Instanz mit Laufwerksnamen.
			''' </summary>
			''' <param name="DriveName">Der Name des Laufwerks, z. B. <c>E:\</c>.</param>
			Public Sub New(DriveName As String)

				MyClass.New
				Me.DriveName = DriveName

			End Sub

			''' <summary>
			''' Initialisiert eine Instanz mit Laufwerksnamen und Laufwerkstyp.
			''' </summary>
			''' <param name="DriveName">Der Name des Laufwerks, z. B. <c>E:\</c>.</param>
			''' <param name="DriveType">Der erkannte Typ des Laufwerks.</param>
			Public Sub New(DriveName As String, DriveType As IO.DriveType)

				MyClass.New
				Me.DriveName = DriveName
				Me.DriveType = DriveType
				Me.IsNetwork = DriveType = IO.DriveType.Network

			End Sub

			''' <summary>
			''' Initialisiert eine Instanz mit Laufwerksnamen, Typ und Bereitschaftsstatus.
			''' </summary>
			''' <param name="DriveName">Der Name des Laufwerks, z. B. <c>E:\</c>.</param>
			''' <param name="DriveType">Der erkannte Typ des Laufwerks.</param>
			''' <param name="IsReady">Gibt an, ob das Laufwerk direkt lesbar ist.</param>
			Public Sub New(DriveName As String, DriveType As IO.DriveType, IsReady As Boolean)

				MyClass.New
				Me.DriveName = DriveName
				Me.DriveType = DriveType
				Me.IsNetwork = DriveType = IO.DriveType.Network
				Me.IsReady = IsReady

			End Sub

#End Region

#Region "überschriebene Methoden"

			''' <summary>
			''' Finalizer der Basisklasse; keine zusätzlichen Ressourcen in dieser Klasse.
			''' </summary>
			Protected Overrides Sub Finalize()

				MyBase.Finalize()

			End Sub

#End Region

		End Class

		''' <summary>
		''' Stellt Ereignisdaten für ein entferntes Laufwerk bereit.
		''' </summary>
		''' <remarks>
		''' Diese Argumente werden typischerweise mit einem Ereignis wie <c>DriveWatcher.DriveRemoved</c> übergeben<br/>
		''' und enthalten mindestens den Namen des entfernten Laufwerks.
		''' </remarks>
		Public Class DriveWatcherRemovedEventArgs

			Inherits EventArgs

#Region "Öffentliche Eigenschaften"

			''' <summary>
			''' Ruft den Namen des Laufwerks ab oder legt ihn fest, z. B. <c>C:\</c>.
			''' </summary>
			Public Property DriveName As String

#End Region

#Region "Öffentliche Methoden"

			''' <summary>
			''' Initialisiert eine leere Instanz von <see cref="DriveWatcherRemovedEventArgs"/>.
			''' </summary>
			Public Sub New()

				MyBase.New

			End Sub

			''' <summary>
			''' Initialisiert eine Instanz mit Laufwerksnamen.
			''' </summary>
			''' <param name="DriveName">Der Name des entfernten Laufwerks, z. B. <c>E:\</c>.</param>
			Public Sub New(DriveName As String)

				MyClass.New
				Me.DriveName = DriveName

			End Sub

#End Region

#Region "Überschriebene Methoden"

			''' <summary>
			''' Finalizer der Basisklasse; keine zusätzlichen Ressourcen in dieser Klasse.
			''' </summary>
			Protected Overrides Sub Finalize()

				MyBase.Finalize()

			End Sub

#End Region

		End Class

		''' <summary>Bezeichnet die paarweise gegenüberstehenden Laufwerksereignisse.</summary>
		Public Enum DriveWatcherEventType

			''' <summary>Ein Laufwerk wurde hinzugefügt.</summary>
			Added = 0

			''' <summary>Ein Laufwerk wurde entfernt.</summary>
			Removed = 1

			''' <summary>Ein Netzlaufwerk wurde hinzugefügt.</summary>
			NetworkAdded = 2

			''' <summary>Ein Netzlaufwerk wurde entfernt.</summary>
			NetworkRemoved = 3

			''' <summary>Ein Medium wurde eingelegt.</summary>
			MediaInserted = 4

			''' <summary>Ein Medium wurde entfernt.</summary>
			MediaRemoved = 5

		End Enum

#End Region

	End Class

End Namespace
