' --------------------------------------------------------------------------------------------------------
' Datei: AniGif.vb
' Author: Andreas Sauer
' Datum: 25.04.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Windows.Forms

Imports Microsoft.DotNet.DesignTools.Designers
Imports Microsoft.DotNet.DesignTools.Designers.Actions

Namespace AniGifControl

    ''' <summary>Control zum Anzeigen von animierten Grafiken.</summary>
    <Description("Control zum Anzeigen von animierten Grafiken.")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(AniGif), "AniGifControl.AniGif.bmp")>
    Public Class AniGif

        Inherits UserControl
        Implements IDisposable

#Region "Konstanten"

		''' <summary>GIF-Metadatenschlüssel für die Verzögerungen der einzelnen Frames.</summary>
		Private Const FrameDelayPropertyTag As Int32 = &H5100

		''' <summary>Zusätzlicher Sicherheitsrand um den invalidierten Bildbereich in Pixeln.</summary>
		Private Const FrameInvalidationMargin As Int64 = 2L

#End Region

#Region "Variablen"

		''' <summary>Aktiviert die auf den Bildbereich begrenzte Invalidierung bei Framewechseln.</summary>
		Private _usePartialFrameInvalidation As Boolean

		''' <summary>Zwischengespeicherter Bereich für die Teilinvalidierung.</summary>
		Private _frameInvalidationBounds As Rectangle

		''' <summary>Kennzeichnet einen gültigen zwischengespeicherten Invalidierungsbereich.</summary>
		Private _frameInvalidationBoundsValid As Boolean

		''' <summary>Kennzeichnet eine ausstehende vollständige Neuzeichnung zur Ermittlung des Bildbereichs.</summary>
		Private _fullFrameInvalidationPending As Boolean

		''' <summary>Kennzeichnet die aktuelle Geometrie und entwertet veraltete Zeichenvorgänge.</summary>
		Private _frameInvalidationToken As Object

		''' <summary>Kennzeichnet, dass seit dem Bildwechsel eine Teilinvalidierung ausgelöst wurde.</summary>
		Private _partialFrameInvalidationIssued As Boolean

		''' <summary>Beobachtete übergeordnete Controls für Änderungen des Zeichenbereichs.</summary>
		Private _frameInvalidationAncestors As List(Of Control)

		''' <summary>Aktiviert die Erfassung der Wiedergabe- und Zeichenmetriken.</summary>
		Private _diagnosticsEnabled As Boolean

		''' <summary>Sammelt die Messwerte der aktuellen Diagnostiksitzung.</summary>
		Private _diagnosticsCollector As DiagnosticsCollector

		''' <summary>Stellt eine unveränderliche, leere Diagnostik-Momentaufnahme für stabile Objektidentität bereit.</summary>
		Private Shared ReadOnly _emptyDiagnostics As New AniGifDiagnostics(False, 0, 0, 0, 0, 0, 0)

		''' <summary>Beobachtete übergeordnete Controls für die Sichtbarkeit der Diagnostik.</summary>
		Private _diagnosticsAncestors As List(Of Control)

		''' <summary>Kennzeichnet ein für die Diagnostik verfügbares Control-Handle.</summary>
		Private _diagnosticsHandleAvailable As Boolean

		''' <summary>Benutzerdefinierte Bildrate und Fallback für fehlende oder ungültige GIF-Verzögerungen.</summary>
		Private _FramesPerSecond As Decimal

		''' <summary>Begrenztes FPS-Intervall und Fallback für GIF-Delays.</summary>
		Private _defaultFrameIntervalMs As Int32

		''' <summary>GIF-Frame-Dimension (bei GIFs i. d. R. Time).</summary>
		Private _Dimension As FrameDimension

		''' <summary>Aktueller Frame-Index für die Timer-basierte Wiedergabe.</summary>
		Private _Frame As Int32

		''' <summary>Letzter gültiger Frame-Index des geladenen GIFs.</summary>
		Private _MaxFrame As Int32

		''' <summary>Maximale Anzahl der Segmentdurchläufe; 0 bedeutet unbegrenzte Wiedergabe.</summary>
		Private _loopCount As Int32

		''' <summary>Zählt die seit dem letzten Zurücksetzen abgeschlossenen Segmentdurchläufe.</summary>
		Private _completedLoops As Int32

		''' <summary>Konfigurierter nullbasierter Anfang des Wiedergabebereichs.</summary>
		Private _playRangeStart As Int32

		''' <summary>Konfiguriertes einschließliches Ende des Wiedergabebereichs; -1 steht für das Bildende.</summary>
		Private _playRangeEnd As Int32 = -1

		''' <summary>Kennzeichnet eine abgeschlossene begrenzte Wiedergabe, damit ein Neustart am Segmentanfang beginnt.</summary>
		Private _playbackCompleted As Boolean

		''' <summary>Steuert, ob die Animation automatisch starten soll.</summary>
		Private _Autoplay As Boolean

		''' <summary>Zoomfaktor in Prozent für den Zoom-Modus.</summary>
		Private _ZoomFactor As Decimal

		''' <summary>True = FPS-Intervall, False = GIF-Metadaten-Verzögerung verwenden.</summary>
		Private _CustomDisplaySpeed As Boolean

		''' <summary>Art der Darstellung (Normal, Stretch, Zoom, ...).</summary>
		Private _GifSizeMode As ImageSizeMode
		''' <summary>Qualitäts-Preset für die GIF-Skalierung in den Modi Zoom und Fill.</summary>
		Private _scalingQualityPreset As GifScalingQualityPreset

		''' <summary>Aktuell angezeigtes Bild (intern immer als Bitmap gehalten).</summary>
		Private _Gif As Bitmap

		''' <summary>Hält die Daten eines geladenen GIFs bis zur Freigabe der zugehörigen Bitmap bereit.</summary>
		Private _gifBackingStream As MemoryStream

		''' <summary>Kennzeichnet, ob _Gif vom Control geklont/erstellt wurde und damit freigegeben werden muss.</summary>
		Private _OwnsGif As Boolean

		''' <summary>Interner Status, ob aktuell eine Animation aktiv läuft.</summary>
		Private _IsAnimating As Boolean

		''' <summary>Gewünschter Wiedergabezustand unabhängig von der Sichtbarkeit.</summary>
		Private _playbackState As PlaybackState

		''' <summary>Kennzeichnet, dass die Ressourcenfreigabe des Controls begonnen hat.</summary>
		Private _IsDisposed As Boolean

		''' <summary>Untere Grenze für normalisierte Frame-Intervalle.</summary>
		Private _MinimumFrameIntervalMs As Int32

		''' <summary>Obere Grenze für normalisierte Frame-Intervalle.</summary>
		Private _MaximumFrameIntervalMs As Int32

		''' <summary>Normalisierte Delay-Werte je Frame.</summary>
		Private _NormalizedFrameDelaysMs() As Int32

		''' <summary>Unnormalisierte Delay-Werte der aktuellen Bitmap.</summary>
		Private _rawFrameDelaysMs() As Int32

		''' <summary>Anzahl der aus den GIF-Metadaten gelesenen Frame-Verzögerungen.</summary>
		Private _rawFrameDelayCount As Int32

		''' <summary>Kennzeichnet gültige zwischengespeicherte Frame-Delay-Metadaten.</summary>
		Private _rawFrameDelayCacheValid As Boolean

		''' <summary>Zuletzt bei der Normalisierung verwendetes Fallback-Intervall in Millisekunden.</summary>
		Private _lastFrameDelayFallbackMs As Int32

		''' <summary>Kennzeichnet, dass die interne Bitmap über die Gif-Eigenschaft herausgegeben wurde.</summary>
		Private _gifWasExposed As Boolean

		''' <summary>Zeitstempel des letzten Timer-Ticks.</summary>
		Private _LastFrameTickTimestamp As Int64

		''' <summary>Aktiviert Drift-Korrektur auf Basis der UI-Thread-Last.</summary>
		Private _AdaptiveTiming As Boolean

#End Region

#Region "Öffentliche Ereignisse"

		''' <summary>Wird bei gewünschter Wiedergabe und sichtbarem Control ausgelöst, wenn die Grafik nicht animiert werden kann.</summary>
		''' <param name="sender">Das auslösende Control.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Wird ausgelöst wenn die Grafik nicht animiert werden kann.")>
		Public Event NoAnimation(sender As Object, e As EventArgs)

		''' <summary>Wird ausgelöst, wenn sich die Eigenschaft AutoPlay geändert hat.</summary>
		''' <param name="sender">Das auslösende Control.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Wird ausgelöst wenn sich die Eigenschaft Autoplay geändert hat.")>
		Public Event AutoPlayChanged(sender As Object, e As EventArgs)

		''' <summary>Wird ausgelöst, wenn die Animation gestartet oder nach einer Unterbrechung fortgesetzt wurde.</summary>
		''' <param name="sender">Das auslösende Control.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		''' <remarks>Änderungen der Geschwindigkeit oder Intervallgrenzen lösen das Ereignis nicht aus, solange die Wiedergabe weiterläuft.</remarks>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Wird ausgelöst wenn die Animation gestartet oder nach einer Unterbrechung fortgesetzt wurde.")>
		Public Event AnimationStarted(sender As Object, e As EventArgs)

		''' <summary>Wird ausgelöst, wenn die laufende Animation angehalten oder gestoppt wurde.</summary>
		''' <param name="sender">Das auslösende Control.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		''' <remarks>Änderungen der Geschwindigkeit oder Intervallgrenzen lösen das Ereignis nicht aus, solange die Wiedergabe weiterläuft.</remarks>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Wird ausgelöst wenn die laufende Animation angehalten oder gestoppt wurde.")>
		Public Event AnimationStopped(sender As Object, e As EventArgs)

		''' <summary>Wird nach einer erfolgreichen Änderung des aktuellen Frames ausgelöst.</summary>
		''' <param name="sender">Das auslösende Control.</param>
		''' <param name="e">Der vorherige und der neue nullbasierte Frameindex.</param>
		''' <remarks>Bildzuweisungen und unveränderte Frameindizes lösen das Ereignis nicht aus.</remarks>
		<Browsable(True), Category("Behavior")>
		Public Event FrameChanged(sender As Object, e As FrameChangedEventArgs)

		''' <summary>Wird nach dem regulären Abschluss einer begrenzten Wiedergabe ausgelöst.</summary>
		''' <param name="sender">Das auslösende Control.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		''' <remarks>Manuelles Stoppen, Pause und unbegrenzte Wiedergabe lösen das Ereignis nicht aus.</remarks>
		<Browsable(True), Category("Behavior")>
		Public Event PlaybackCompleted(sender As Object, e As EventArgs)

		''' <summary>Wird bei einem Fehler der Frameauswahl während der Wiedergabe oder bei SeekFrame ausgelöst.</summary>
		''' <param name="sender">Das auslösende Control.</param>
		''' <param name="e">Enthält die ursprüngliche Ausnahme.</param>
		''' <remarks>Die Ausnahme wird nach dem Ereignis erneut ausgelöst. Fehler von Ereignishandlern werden nicht abgefangen.</remarks>
		<Browsable(True), Category("Behavior")>
		Public Event PlaybackError(sender As Object, e As System.IO.ErrorEventArgs)

#End Region

#Region "Interne Ereignisse"

		''' <summary>Veranlasst die erneute Initialisierung nach einem Bildwechsel.</summary>
		Private Event GifChanged()

		''' <summary>Meldet einen Wechsel des Geschwindigkeitsmodus.</summary>
		''' <param name="previousIntervalMs">Bisheriges Sollintervall des aktuellen Frames in Millisekunden.</param>
		Private Event CustomDisplaySpeedChanged(previousIntervalMs As Int32)

		''' <summary>Meldet eine Änderung der benutzerdefinierten Bildrate.</summary>
		''' <param name="previousIntervalMs">Bisheriges Sollintervall des aktuellen Frames in Millisekunden.</param>
		Private Event FramesPerSecondChanged(previousIntervalMs As Int32)

#End Region

#Region "Öffentliche Eigenschaften"

		''' <summary>Steuert den automatischen Start, wenn ein animierbares Bild vorhanden und das Control sichtbar ist.</summary>
		''' <remarks>Eine explizite Pause verändert diese Eigenschaft nicht.</remarks>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Legt fest ob die Animation sofort nach dem laden gestartet wird.")>
		<DefaultValue(False)>
		Public Property AutoPlay() As Boolean
			Get
				Return Me._Autoplay
			End Get
			Set(value As Boolean)
				If Me._Autoplay = value Then Return
				If value Then
					Me.PreparePlaybackStart()
				Else
					Me._completedLoops = 0
				End If
				Me._Autoplay = value
				Me._playbackState = If(value, PlaybackState.Playing, PlaybackState.Stopped)
				RaiseEvent AutoPlayChanged(Me, EventArgs.Empty)
				Me.UpdateTimerState()
			End Set
		End Property

		''' <summary>Legt die Anzahl der Segmentdurchläufe fest; 0 bedeutet unbegrenzte Wiedergabe.</summary>
		''' <remarks>Eine Änderung beginnt die Zählung erneut. Die Eigenschaft muss auf dem UI-Thread verwendet werden.</remarks>
		''' <exception cref="ArgumentOutOfRangeException">Der Wert ist negativ.</exception>
		<Category("Behavior"), DefaultValue(0)>
		Public Property LoopCount As Int32
			Get
				Return Me._loopCount
			End Get
			Set(value As Int32)
				ArgumentOutOfRangeException.ThrowIfNegative(value)
				If Me._loopCount = value Then Return
				Me._loopCount = value
				Me._completedLoops = 0
			End Set
		End Property

		''' <summary>Legt den nullbasierten ersten Frame des Wiedergabebereichs fest.</summary>
		''' <remarks>Der tatsächlich verwendete Bereich wird auf die Frames des aktuellen Bilds begrenzt.</remarks>
		''' <exception cref="ArgumentOutOfRangeException">Der Wert ist negativ.</exception>
		<Category("Behavior"), DefaultValue(0)>
		Public Property PlayRangeStart As Int32
			Get
				Return Me._playRangeStart
			End Get
			Set(value As Int32)
				ArgumentOutOfRangeException.ThrowIfNegative(value)
				If Me._playRangeStart = value Then Return
				Me._playRangeStart = value
				Me.OnPlayRangeChanged()
			End Set
		End Property

		''' <summary>Legt den letzten Frame des Wiedergabebereichs fest; -1 bezeichnet das Bildende.</summary>
		''' <remarks>Der tatsächlich verwendete Bereich wird auf das aktuelle Bild und mindestens auf den Bereichsanfang begrenzt.</remarks>
		''' <exception cref="ArgumentOutOfRangeException">Der Wert ist kleiner als -1.</exception>
		<Category("Behavior"), DefaultValue(-1)>
		Public Property PlayRangeEnd As Int32
			Get
				Return Me._playRangeEnd
			End Get
			Set(value As Int32)
				ArgumentOutOfRangeException.ThrowIfLessThan(value, -1)
				If Me._playRangeEnd = value Then Return
				Me._playRangeEnd = value
				Me.OnPlayRangeChanged()
			End Set
		End Property

		''' <summary>Gibt die animierte GIF-Grafik zurück oder legt diese fest.</summary>
		''' <remarks>Bei der Zuweisung erstellt das Control eine eigene Bitmap-Kopie und gibt fremde Bilder nicht frei. Der Getter liefert die interne Bitmap, die beim Bildwechsel oder bei der Ressourcenfreigabe freigegeben wird. Bei aktivierter Teilinvalidierung kann der erste Zugriff nach einer Teilinvalidierung eine vollständige Invalidierung auslösen. Änderungen der Frame-Delay-Metadaten werden beim nächsten tatsächlichen Wechsel von FPS oder Intervallgrenzen eingelesen. Nothing stellt eine Kopie des Standardbilds wieder her; nach der Ressourcenfreigabe gibt der Getter Nothing zurück.</remarks>
		''' <exception cref="ObjectDisposedException">Die Eigenschaft wird nach Beginn der Ressourcenfreigabe festgelegt.</exception>
		<Browsable(True)>
		<Category("Appearance")>
		<Description("Gibt die animierte Gif-Grafik zurück oder legt diese fest.")>
		<DefaultValue(GetType(Bitmap), "AniGifControl_Standard")>
		Public Property Gif() As Bitmap
			Get
				Do
					Dim image As Bitmap = Me._Gif
					If image Is Nothing OrElse Me._gifWasExposed Then Return image
					Me._gifWasExposed = True
					Me.OnGifExposedForFrameInvalidation()
					If Object.ReferenceEquals(image, Me._Gif) Then Return image
				Loop
			End Get
			Set(value As Bitmap)
				Me.SetGifImage(value)
			End Set
		End Property

		''' <summary>Gibt den Anzeigemodus (Skalierung/Ausrichtung) der GIF‑Grafik zurück oder legt ihn fest.</summary>
		''' <remarks>Zoom passt die Grafik anhand von <see cref="ZoomFactor"/> in die Clientfläche ein. Fill füllt die Clientfläche und kann die Grafik an den Rändern beschneiden. Beide Modi erhalten das Seitenverhältnis bis auf die Rundung auf ganze Pixel.</remarks>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Gibt die Art wie die Grafik angezeigt wird zurück oder legt diese fest.")>
		<DefaultValue(ImageSizeMode.Normal)>
		Public Property GifSizeMode() As ImageSizeMode
			Get
				Return Me._GifSizeMode
			End Get
			Set(value As ImageSizeMode)
				Me.SetGifSizeMode(value)
			End Set
		End Property

		''' <summary>Legt das Qualitäts-Preset für die GIF-Skalierung in den Modi Zoom und Fill fest. Der Standardwert ist Photo.</summary>
		''' <exception cref="InvalidEnumArgumentException">Der Wert ist kein gültiges Qualitäts-Preset.</exception>
		<Browsable(True)>
		<Category("Appearance")>
		<Description("Legt die Qualität der GIF-Skalierung für Zoom und Fill fest.")>
		<DefaultValue(GifScalingQualityPreset.Photo)>
		Public Property ScalingQualityPreset As GifScalingQualityPreset
			Get
				Return Me._scalingQualityPreset
			End Get
			Set(value As GifScalingQualityPreset)
				Me.SetScalingQualityPreset(value)
			End Set
		End Property

		''' <summary>Legt fest, ob die timerbasierte Wiedergabe die benutzerdefinierte Bildrate oder die normalisierten GIF-Verzögerungen verwendet.</summary>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Legt fest ob die benutzerdefinierte Anzeigegeschwindigkeit oder die in der Datei festgelegte Geschwindigkeit benutzt wird.")>
		<DefaultValue(False)>
		Public Property CustomDisplaySpeed As Boolean
			Get
				Return Me._CustomDisplaySpeed
			End Get
			Set(value As Boolean)
				Me.SetCustomDisplaySpeed(value)
			End Set
		End Property

		''' <summary>Legt die benutzerdefinierte Anzeigegeschwindigkeit in Bildern pro Sekunde (FPS) fest.</summary>
		''' <remarks>Werte außerhalb von 1 bis 50 werden begrenzt; gleichwertige Zuweisungen bleiben ohne Wirkung. Die Bildrate dient auch als Fallback für fehlende oder ungültige GIF-Frame-Verzögerungen.</remarks>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Legt die benutzerdefinierte Anzeigegeschwindigkeit in Bildern/Sekunde fest wenn CustomDisplaySpeed auf True festgelegt ist.")>
		<DefaultValue(30D)>
		Public Property FramesPerSecond As Decimal
			Get
				Return Me._FramesPerSecond
			End Get
			Set(value As Decimal)
				Dim validatedValue As Decimal = CheckFramesPerSecondValue(value)
				If Me._FramesPerSecond = validatedValue Then Return

				Dim previousIntervalMs As Int32 = Me.GetFrameIntervalForIndex(Me._Frame)
				Me._FramesPerSecond = validatedValue
				RaiseEvent FramesPerSecondChanged(previousIntervalMs)
			End Set
		End Property

		''' <summary>Legt das minimale Frame-Intervall in Millisekunden fest, das nach der Delay-Normalisierung verwendet wird.</summary>
		''' <remarks>Werte unter 1 werden auf 1 begrenzt; bei Bedarf wird das Maximum angehoben.</remarks>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Legt das minimale Frame-Intervall in Millisekunden fest.")>
		<DefaultValue(20)>
		Public Property MinimumFrameIntervalMs As Int32
			Get
				Return Me._MinimumFrameIntervalMs
			End Get
			Set(value As Int32)
				Me.SetMinimumFrameIntervalMs(value)
			End Set
		End Property

		''' <summary>Legt das maximale Frame-Intervall in Millisekunden fest, das nach der Delay-Normalisierung verwendet wird.</summary>
		''' <remarks>Werte unter 1 werden auf 1 begrenzt; bei Bedarf wird das Minimum abgesenkt.</remarks>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Legt das maximale Frame-Intervall in Millisekunden fest.")>
		<DefaultValue(500)>
		Public Property MaximumFrameIntervalMs As Int32
			Get
				Return Me._MaximumFrameIntervalMs
			End Get
			Set(value As Int32)
				Me.SetMaximumFrameIntervalMs(value)
			End Set
		End Property

		''' <summary>Legt fest, ob das Timer-Intervall adaptiv an erkannte UI-Thread-Last angepasst wird.</summary>
		''' <remarks>Beim Aktivieren beginnt die Zeitmessung neu; beim Deaktivieren bleibt das aktuelle Timer-Intervall zunächst unverändert.</remarks>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Aktiviert adaptive Drift-Korrektur für die Frame-Wiedergabe.")>
		<DefaultValue(False)>
		Public Property AdaptiveTiming As Boolean
			Get
				Return Me._AdaptiveTiming
			End Get
			Set(value As Boolean)
				Me.SetAdaptiveTiming(value)
			End Set
		End Property

		''' <summary>Legt den Zoomfaktor in Prozent für den Modus <see cref="ImageSizeMode.Zoom"/> fest. Werte außerhalb von 1 bis 100 werden begrenzt; der Standardwert ist 50.</summary>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Legt den Zoomfaktor fest wenn GifSizeMode auf Zoom festgelegt ist.")>
		<DefaultValue(50D)>
		Public Property ZoomFactor As Decimal
			Get
				Return Me._ZoomFactor
			End Get
			Set(value As Decimal)
				Me.SetZoomFactor(value)
			End Set
		End Property

		''' <summary>Begrenzt die Neuzeichnung bei Framewechseln optional auf den Bildbereich. Der Standardwert ist <see langword="False"/>.</summary>
		''' <remarks>Bei unbekannter Geometrie oder nach Herausgabe der Bitmap über <see cref="Gif"/> wird vollständig invalidiert. Ein Bildwechsel ermöglicht die Optimierung erneut. Eigene Paint- oder Hintergrundroutinen dürfen nicht bei jedem Frame eine Aktualisierung außerhalb des Bildbereichs benötigen und müssen Transformation und Clip unverändert lassen. Paint- und Invalidated-Bereiche können kleiner sein. Die Elternkette wird bis zum Deaktivieren oder zur Ressourcenfreigabe beobachtet. Die Eigenschaft muss auf dem UI-Thread verwendet werden.</remarks>
		<Browsable(True)>
		<Category("Behavior")>
		<Description("Begrenzt die Neuzeichnung bei Framewechseln optional auf den Bildbereich.")>
		<DefaultValue(False)>
		Public Property UsePartialFrameInvalidation As Boolean
			Get
				Return Me._usePartialFrameInvalidation
			End Get
			Set(value As Boolean)
				If Me._usePartialFrameInvalidation = value Then Return
				Me._usePartialFrameInvalidation = value
				Me._partialFrameInvalidationIssued = False
				Me.ResetFrameInvalidationBounds()
				If value Then
					Me.RefreshFrameInvalidationAncestors()
				Else
					Me.DetachFrameInvalidationAncestors()
				End If
				Me.InvalidateFullFrameArea()
			End Set
		End Property

		''' <summary>Aktiviert oder deaktiviert die optionale Erfassung der Wiedergabe- und Zeichenmetriken. Der Standardwert ist <see langword="False"/>.</summary>
		''' <remarks>Das Aktivieren beginnt eine neue Messung; das Deaktivieren friert die bisherigen Werte ein. Die Eigenschaft muss auf dem UI-Thread verwendet werden.</remarks>
		''' <exception cref="ObjectDisposedException">Die Diagnostik wird nach Beginn der Ressourcenfreigabe aktiviert.</exception>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		<DefaultValue(False)>
		Public Property DiagnosticsEnabled As Boolean
			Get
				Return Me._diagnosticsEnabled
			End Get
			Set(value As Boolean)
				ObjectDisposedException.ThrowIf(value AndAlso (Me._IsDisposed OrElse Me.IsDisposed), Me)
				If Me._diagnosticsEnabled = value Then Return

				If value Then
					If Me._diagnosticsCollector Is Nothing Then Me._diagnosticsCollector = New DiagnosticsCollector()
					Me._diagnosticsCollector.Reset()
					Me._diagnosticsEnabled = True
					Me.RefreshDiagnosticsAncestors()
					Me.UpdateDiagnosticsActivity()
				Else
					Me.SuspendDiagnosticsActivity()
					Me.DetachDiagnosticsAncestors()
					Me._diagnosticsEnabled = False
				End If
			End Set
		End Property

		''' <summary>Gibt eine unveränderliche Momentaufnahme der Diagnostik zurück.</summary>
		''' <remarks>Eingefrorene Werte bleiben nach dem Deaktivieren und nach der Ressourcenfreigabe lesbar. Die Eigenschaft muss auf dem UI-Thread gelesen werden.</remarks>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public ReadOnly Property Diagnostics As AniGifDiagnostics
			Get
				If Me._diagnosticsCollector Is Nothing Then Return _emptyDiagnostics
				If Me._diagnosticsEnabled Then Me.UpdateDiagnosticsActivity()
				Dim timestamp As Int64 = If(Me._diagnosticsCollector.IsActive, Stopwatch.GetTimestamp(), 0L)
				Return Me._diagnosticsCollector.CreateSnapshot(Me._diagnosticsEnabled, timestamp)
			End Get
		End Property

#End Region

#Region "ausgeblendete Eigenschaften"

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property MaximumSize As Size
			Get
				Return MyBase.MaximumSize
			End Get
			Set(value As Size)
				MyBase.MaximumSize = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property MinimumSize As Size
			Get
				Return MyBase.MinimumSize
			End Get
			Set(value As Size)
				MyBase.MinimumSize = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property RightToLeft() As RightToLeft
			Get
				Return MyBase.RightToLeft
			End Get
			Set(value As RightToLeft)
				MyBase.RightToLeft = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property Text() As String
			Get
				Return MyBase.Text
			End Get
			Set(value As String)
				MyBase.Text = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property AllowDrop() As Boolean
			Get
				Return MyBase.AllowDrop
			End Get
			Set(value As Boolean)
				MyBase.AllowDrop = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property AutoScrollOffset As Point
			Get
				Return MyBase.AutoScrollOffset
			End Get
			Set(value As Point)
				MyBase.AutoScrollOffset = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property AutoSize As Boolean
			Get
				Return MyBase.AutoSize
			End Get
			Set(value As Boolean)
				MyBase.AutoSize = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property BackgroundImage() As Image
			Get
				Return MyBase.BackgroundImage
			End Get
			Set(value As Image)
				MyBase.BackgroundImage = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property BackgroundImageLayout() As ImageLayout
			Get
				Return MyBase.BackgroundImageLayout
			End Get
			Set(value As ImageLayout)
				MyBase.BackgroundImageLayout = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property ContextMenuStrip() As ContextMenuStrip
			Get
				Return MyBase.ContextMenuStrip
			End Get
			Set(value As ContextMenuStrip)
				MyBase.ContextMenuStrip = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property Dock() As DockStyle
			Get
				Return MyBase.Dock
			End Get
			Set(value As DockStyle)
				MyBase.Dock = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property Font() As Font
			Get
				Return MyBase.Font
			End Get
			Set(value As Font)
				MyBase.Font = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Public Overrides Property ForeColor() As Color
			Get
				Return MyBase.ForeColor
			End Get
			Set(value As Color)
				MyBase.ForeColor = value
			End Set
		End Property

		''' <summary>Ausgeblendet da für dieses Control nicht relevant.</summary>
		<Browsable(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		<DefaultValue(GetType(Padding), "0")>
		Public Overloads Property Padding As Padding
			Get
				Return MyBase.Padding
			End Get
			Set(value As Padding)
				MyBase.Padding = value
			End Set
		End Property

#End Region

#Region "Öffentliche Methoden"

		''' <summary>Lädt ein GIF aus einem lesbaren Stream ab dessen aktueller Position.</summary>
		''' <param name="source">Eingabestream; dieser bleibt geöffnet und wird bis zum Ende gelesen.</param>
		''' <exception cref="ArgumentNullException">Der Stream ist Nothing.</exception>
		''' <exception cref="ArgumentException">Der Stream ist nicht lesbar oder enthält kein gültiges GIF.</exception>
		''' <exception cref="ObjectDisposedException">Das Control wurde freigegeben.</exception>
		''' <remarks>Das Control hält eine eigene Kopie der Daten. Die Methode muss auf dem UI-Thread aufgerufen werden.</remarks>
		Public Overloads Sub LoadGif(source As Stream)
			Me.ThrowIfAnimationDisposed()
			ArgumentNullException.ThrowIfNull(source, NameOf(source))
			If Not source.CanRead Then Throw New ArgumentException("Der Stream muss lesbar sein.", NameOf(source))

			Dim buffer As New MemoryStream()
			Dim image As Image = Nothing
			Try
				source.CopyTo(buffer)
				buffer.Position = 0
				image = Image.FromStream(buffer, True, True)
				If image.RawFormat.Guid <> ImageFormat.Gif.Guid Then Throw New ArgumentException("Die Daten enthalten kein GIF.", NameOf(source))
				Me.SetGifImage(DirectCast(image, Bitmap), buffer)
			Finally
				' Nur nicht übernommene Ressourcen bleiben Eigentum dieser Methode.
				If image IsNot Nothing AndAlso Not Object.ReferenceEquals(Me._Gif, image) Then image.Dispose()
				If Not Object.ReferenceEquals(Me._gifBackingStream, buffer) Then buffer.Dispose()
			End Try
		End Sub

		''' <summary>Lädt ein GIF aus einem Bytearray, ohne dieses zu verändern oder zu behalten.</summary>
		''' <param name="data">GIF-Daten.</param>
		''' <exception cref="ArgumentNullException">Das Bytearray ist Nothing.</exception>
		''' <exception cref="ArgumentException">Die Daten enthalten kein gültiges GIF.</exception>
		''' <exception cref="ObjectDisposedException">Das Control wurde freigegeben.</exception>
		Public Overloads Sub LoadGif(data As Byte())
			Me.ThrowIfAnimationDisposed()
			ArgumentNullException.ThrowIfNull(data, NameOf(data))
			Using source As New MemoryStream(data, False)
				Me.LoadGif(source)
			End Using
		End Sub

		''' <summary>Lädt ein GIF aus einer Datei und schließt die Datei nach dem Einlesen.</summary>
		''' <param name="path">Pfad zu einer GIF-Datei.</param>
		''' <exception cref="ArgumentNullException">Der Pfad ist Nothing.</exception>
		''' <exception cref="ArgumentException">Der Pfad ist leer oder die Datei enthält kein gültiges GIF.</exception>
		''' <exception cref="IOException">Die Datei kann nicht gelesen werden.</exception>
		''' <exception cref="UnauthorizedAccessException">Der Zugriff auf die Datei wurde verweigert.</exception>
		''' <exception cref="ObjectDisposedException">Das Control wurde freigegeben.</exception>
		Public Overloads Sub LoadGif(path As String)
			Me.ThrowIfAnimationDisposed()
			ArgumentNullException.ThrowIfNull(path, NameOf(path))
			If String.IsNullOrWhiteSpace(path) Then Throw New ArgumentException("Der Pfad darf nicht leer sein.", NameOf(path))
			Using source As FileStream = File.OpenRead(path)
				Me.LoadGif(source)
			End Using
		End Sub

		''' <summary>Initialisiert das Control mit dem Standardbild und den Standardwerten.</summary>
		Public Sub New()
			Me.InitializeComponent() 'Designer-Initialisierung
			' Gepuffertes Zeichnen und Größenänderungen verwenden dieselbe eigene Zeichenroutine.
			Me.SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
			Me.UpdateStyles()
			Me.InitializeDefaults()
		End Sub

		''' <summary>Startet die Animation oder setzt eine pausierte Animation beim aktuellen Frame fort.</summary>
		''' <remarks>Setzt AutoPlay bei Bedarf auf True; nach der Ressourcenfreigabe bleibt der Aufruf ohne Wirkung.</remarks>
		Public Sub StartAnimation()
			If Me._IsDisposed OrElse Me.IsDisposed Then Return
			If Not Me.AutoPlay Then
				Me.AutoPlay = True
			ElseIf Me._playbackState <> PlaybackState.Playing Then
				If Me._playbackState = PlaybackState.Stopped Then Me.PreparePlaybackStart()
				Me._playbackState = PlaybackState.Playing
				Me.UpdateTimerState()
			End If

		End Sub

		''' <summary>Stoppt die Animation und hält den Timer an. Der aktuelle Frame bleibt erhalten.</summary>
		''' <remarks>Setzt AutoPlay bei Bedarf auf False; nach der Ressourcenfreigabe bleibt der Aufruf ohne Wirkung.</remarks>
		Public Sub StopAnimation()
			If Me._IsDisposed OrElse Me.IsDisposed Then Return
			If Me.AutoPlay Then
				Me.AutoPlay = False
			ElseIf Me._playbackState <> PlaybackState.Stopped Then
				Me._playbackState = PlaybackState.Stopped
				Me.UpdateTimerState()
			End If
		End Sub

		''' <summary>Hält die Wiedergabe beim aktuellen Frame an, ohne AutoPlay zu verändern. Bei pausierter oder gestoppter Wiedergabe bleibt der Aufruf ohne Wirkung.</summary>
		Public Sub PauseAnimation()
			If Me._IsDisposed OrElse Me.IsDisposed OrElse Me._playbackState <> PlaybackState.Playing Then Return

			Me._playbackState = PlaybackState.Paused
			Me.StopAnimationCore(True)
		End Sub

		''' <summary>Setzt eine pausierte Wiedergabe beim aktuellen Frame fort und beginnt dessen Intervall erneut. Ohne Pause bleibt der Aufruf ohne Wirkung.</summary>
		Public Sub ResumeAnimation()
			If Me._IsDisposed OrElse Me.IsDisposed OrElse Me._playbackState <> PlaybackState.Paused Then Return

			Me._playbackState = PlaybackState.Playing
			Me.UpdateTimerState()
		End Sub

		''' <summary>Wählt einen Frame aus, ohne den Wiedergabezustand zu verändern. Bei laufender Wiedergabe beginnt dessen Intervall erneut.</summary>
		''' <param name="index">Nullbasierter Index des anzuzeigenden Frames.</param>
		''' <remarks>Setzt den Durchlaufzähler zurück; nach der Ressourcenfreigabe bleibt der Aufruf ohne Wirkung.</remarks>
		''' <exception cref="ArgumentOutOfRangeException">Der Index liegt außerhalb des gültigen Framebereichs.</exception>
		''' <exception cref="InvalidOperationException">Es ist kein Bild vorhanden.</exception>
		Public Sub SeekFrame(index As Int32)
			If Me._IsDisposed OrElse Me.IsDisposed Then Return
			If Me._Gif Is Nothing Then Throw New InvalidOperationException("Es ist kein Bild vorhanden.")
			ArgumentOutOfRangeException.ThrowIfNegative(index)
			ArgumentOutOfRangeException.ThrowIfGreaterThan(index, Me._MaxFrame)
			Me._completedLoops = 0
			Me._playbackCompleted = False
			If index = Me._Frame Then Return

			Dim image As Bitmap = Me._Gif
			Dim previousFrame As Int32 = Me._Frame
			Me.SelectPlaybackFrame(index)
			Me._Frame = index
			If Me._diagnosticsEnabled Then Me._diagnosticsCollector.CancelPendingFrame()

			If Me._IsAnimating AndAlso Me._playbackState = PlaybackState.Playing Then
				' Das neue Intervall beginnt am gewählten Frame, ohne Start-/Stoppereignisse auszulösen.
				Me.Timer.Stop()
				Me.Timer.Interval = Me.GetFrameIntervalForIndex(index)
				If Me._AdaptiveTiming Then Me._LastFrameTickTimestamp = Stopwatch.GetTimestamp()
				Me.Timer.Start()
			End If

			RaiseEvent FrameChanged(Me, New FrameChangedEventArgs(previousFrame, index))
			If Not Me._IsDisposed AndAlso Not Me.IsDisposed AndAlso Object.ReferenceEquals(image, Me._Gif) AndAlso Me._Frame = index Then
				Me.InvalidateIfVisible()
			End If
		End Sub

		''' <summary>Gibt den aktuellen Wiedergabezustand zurück (Playing, Paused, Stopped).</summary>
		''' <returns>Der aktuelle Wiedergabezustand.</returns>
		Public Function GetPlaybackState() As PlaybackState
			Return Me._playbackState
		End Function

		''' <summary>Setzt die Diagnosewerte zurück, ohne den Wiedergabezustand zu ändern.</summary>
		''' <remarks>Bei aktivierter Diagnostik beginnt eine neue Messung. Nach der Ressourcenfreigabe bleibt der Aufruf ohne Wirkung. Der Aufruf muss auf dem UI-Thread erfolgen.</remarks>
		Public Sub ResetDiagnostics()
			If Me._IsDisposed OrElse Me.IsDisposed OrElse Me._diagnosticsCollector Is Nothing Then Return
			Me._diagnosticsCollector.Reset()
			If Me._diagnosticsEnabled Then Me.UpdateDiagnosticsActivity()
		End Sub

#End Region

#Region "Interne Methoden"

		''' <summary>Initialisiert die Wiedergabe, die eigenen Bildressourcen und den Verzögerungs-Cache mit Standardwerten.</summary>
		Private Sub InitializeDefaults()

			Me._FramesPerSecond = 30D
			Me._ZoomFactor = 50D
			Me._GifSizeMode = ImageSizeMode.Normal
			Me._scalingQualityPreset = GifScalingQualityPreset.Photo
			Me._Gif = DirectCast(My.Resources.AniGifControl_Standard.Clone(), Bitmap)
			Me._OwnsGif = True
			Me._CustomDisplaySpeed = False
			Me._Autoplay = False
			Me._IsAnimating = False
			Me._playbackState = PlaybackState.Stopped
			Me._IsDisposed = False
			Me._MinimumFrameIntervalMs = 20
			Me._MaximumFrameIntervalMs = 500
			Me.UpdateDefaultFrameIntervalMs()
			Me._NormalizedFrameDelaysMs = Array.Empty(Of Int32)()
			Me._rawFrameDelaysMs = Array.Empty(Of Int32)()
			Me._rawFrameDelayCount = 0
			Me._rawFrameDelayCacheValid = False
			Me._lastFrameDelayFallbackMs = 0
			Me._gifWasExposed = False
			Me._LastFrameTickTimestamp = 0
			Me._AdaptiveTiming = False
			Me.InitializeGifFrames()

		End Sub

		''' <summary>Ermittelt Dimension, Frameanzahl und Startframe des aktuellen Bilds und erneuert dessen Verzögerungs-Cache.</summary>
		Private Sub InitializeGifFrames()

			Me._Dimension = Nothing
			Me._MaxFrame = 0
			Me._Frame = 0
			Me._rawFrameDelayCacheValid = False

			If Me._Gif Is Nothing Then
				Me.ClearFrameDelayCache()
				Return
			End If

			' Frameauswahl und Metadaten für Standard- und zugewiesene Bilder identisch vorbereiten.
			Me._Dimension = New FrameDimension(Me._Gif.FrameDimensionsList(0))
			Dim frameCount As Int32 = Me._Gif.GetFrameCount(Me._Dimension)
			Me._MaxFrame = Math.Max(0, frameCount - 1)
			Me._completedLoops = 0
			Me._playbackCompleted = False

			If Me._MaxFrame > 0 Then

				Me._Frame = Me.GetPlayRangeStart()
				Dim unused = Me._Gif.SelectActiveFrame(Me._Dimension, Me._Frame)

			End If

			Me.RefreshFrameDelayCache()

		End Sub

		''' <summary>Aktualisiert nach einem Bildwechsel Frames, Zeichenfläche und Timerzustand.</summary>
		Private Sub AniGif_GifChange() Handles Me.GifChanged

			If Me._IsDisposed OrElse Me.IsDisposed Then Return

			Me.InitializeGifFrames()
			Me.InvalidateFullFrameArea()
			Me.UpdateTimerState()

		End Sub

		''' <summary>Übernimmt nach einem Geschwindigkeitsmoduswechsel das neue Sollintervall.</summary>
		''' <param name="previousIntervalMs">Bisheriges Sollintervall des aktuellen Frames in Millisekunden.</param>
		Private Sub AniGif_CustomDisplaySpeedChanged(previousIntervalMs As Int32) Handles _
			Me.CustomDisplaySpeedChanged

			' Nach einem Wechsel zwischen FPS und GIF-Verzögerungen den Timer neu konfigurieren.
			Me.UpdateTimerState(previousIntervalMs)

		End Sub

		''' <summary>Gibt die Animationsressourcen beim Freigeben des Controls frei.</summary>
		''' <param name="sender">Das freigegebene Control.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		Private Sub AniGif_Disposed(sender As Object, e As EventArgs) Handles _
			Me.Disposed

			Me.DisposeAnimationResources()

		End Sub

		''' <summary>Stoppt die Wiedergabe und gibt eigene Bildressourcen sowie Ereignisabonnements einmalig frei.</summary>
		Private Sub DisposeAnimationResources()

			If Me._IsDisposed Then Return
			Me._IsDisposed = True
			Me._playbackState = PlaybackState.Stopped
			Me.DetachFrameInvalidationAncestors()
			Me.ResetFrameInvalidationBounds()
			Me._partialFrameInvalidationIssued = False

			' Den Timer vor dem Freigeben von Bitmap und Komponenten anhalten.
			Me.StopAnimationCore(False)
			If Me._diagnosticsEnabled Then Me.DiagnosticsEnabled = False

			' Nur intern erzeugte Bitmaps freigeben (fremde Instanzen nicht ungefragt disposen).
			If Me._OwnsGif AndAlso Me._Gif IsNot Nothing Then

				Me._Gif.Dispose()
				Me._Gif = Nothing
				Me._OwnsGif = False

			End If

			If Me._gifBackingStream IsNot Nothing Then
				Me._gifBackingStream.Dispose()
				Me._gifBackingStream = Nothing
			End If

			Me.ClearFrameDelayCache()
			Me._gifWasExposed = False

		End Sub

		''' <summary>Aktualisiert Fallback-Intervall, Verzögerungs-Cache und Timer nach einer Bildratenänderung.</summary>
		''' <param name="previousIntervalMs">Bisheriges Sollintervall des aktuellen Frames in Millisekunden.</param>
		Private Sub AniGif_FramesPerSecondChanged(previousIntervalMs As Int32) Handles _
			Me.FramesPerSecondChanged

			' Sicherheitsprüfung
			If Me._FramesPerSecond < 1D Then Me._FramesPerSecond = 1D

			Me.UpdateDefaultFrameIntervalMs()
			Me.RefreshFrameDelayCache(True)
			Me.UpdateTimerState(previousIntervalMs)

		End Sub

		''' <summary>Berechnet das begrenzte Fallback-Intervall aus der eingestellten Bildrate.</summary>
		Private Sub UpdateDefaultFrameIntervalMs()

			Dim fpsInterval As Int32 = CInt(Math.Round(1000D / Math.Max(Me._FramesPerSecond, 1D), MidpointRounding.AwayFromZero))
			Me._defaultFrameIntervalMs = Me.NormalizeFrameIntervalMs(Math.Max(1, fpsInterval))

		End Sub

		''' <summary>Verwirft eingelesene und normalisierte Frame-Verzögerungen.</summary>
		Private Sub ClearFrameDelayCache()

			Me._rawFrameDelaysMs = Array.Empty(Of Int32)()
			Me._rawFrameDelayCount = 0
			Me._rawFrameDelayCacheValid = False
			Me._lastFrameDelayFallbackMs = 0
			Me._NormalizedFrameDelaysMs = Array.Empty(Of Int32)()

		End Sub

		''' <summary>Aktualisiert die normalisierten Verzögerungen und liest bei Bedarf die GIF-Metadaten erneut.</summary>
		''' <param name="fallbackOnly">Aktualisiert bei unveränderten Metadaten nur Frames mit Fallback-Verzögerung.</param>
		Private Sub RefreshFrameDelayCache(Optional fallbackOnly As Boolean = False)

			If Me._Gif Is Nothing OrElse Me._MaxFrame <= 0 Then

				Me.ClearFrameDelayCache()
				Return

			End If

			Dim frameCount As Int32 = Me._MaxFrame + 1
			Dim metadataChanged As Boolean = False

			' Nach der Herausgabe kann die Bitmap auch später noch extern verändert werden.
			If Not Me._rawFrameDelayCacheValid OrElse Me._gifWasExposed Then

				metadataChanged = Me.ReadFrameDelayMetadata(frameCount)

			End If

			If Me._NormalizedFrameDelaysMs.Length <> frameCount Then

				Me._NormalizedFrameDelaysMs = New Int32(frameCount - 1) {}
				metadataChanged = True

			End If

			Dim fallbackDelay As Int32 = Me.GetDefaultFrameIntervalMs()
			If fallbackOnly AndAlso Not metadataChanged AndAlso Me._lastFrameDelayFallbackMs = fallbackDelay Then Return

			For i As Int32 = 0 To frameCount - 1

				If i < Me._rawFrameDelayCount AndAlso Me._rawFrameDelaysMs(i) > 0 Then

					If Not fallbackOnly OrElse metadataChanged Then

						Me._NormalizedFrameDelaysMs(i) = Me.NormalizeFrameIntervalMs(Me._rawFrameDelaysMs(i))

					End If

				Else

					Me._NormalizedFrameDelaysMs(i) = fallbackDelay

				End If

			Next

			Me._lastFrameDelayFallbackMs = fallbackDelay

		End Sub

		''' <summary>Fordert bei sichtbarem, zeichnungsfähigem Control eine Frame-Neuzeichnung an.</summary>
		''' <param name="isTimerFrame">Kennzeichnet einen Timer-Frame für die Diagnostik.</param>
		Private Sub InvalidateIfVisible(Optional isTimerFrame As Boolean = False)

			If Me._IsDisposed OrElse Me.IsDisposed Then Return
			If Not Me.IsHandleCreated Then Return
			If Not Me.IsControlTreeVisible() Then Return
			If Me.ClientSize.Width <= 0 OrElse Me.ClientSize.Height <= 0 Then Return

			Me.InvalidateFrameArea(isTimerFrame)

		End Sub

		''' <summary>Schaltet den Wiedergabebereich nach Ablauf des aktuellen Frameintervalls weiter.</summary>
		''' <param name="sender">Der Animationstimer.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		Private Sub Timer_Tick(sender As Object, e As EventArgs) Handles _
			Timer.Tick

			If Me._IsDisposed OrElse Me.IsDisposed OrElse Me.DesignMode OrElse Not Me.AutoPlay OrElse Me._playbackState <> PlaybackState.Playing Then Exit Sub

			Dim isVisible As Boolean? = Nothing

			If Me._diagnosticsEnabled Then

				If Me._Gif IsNot Nothing Then isVisible = Me.IsControlTreeVisible()
				' Die Diagnoseprüfung löst vor der Timerprüfung keine Ereignishandler aus.
				Me.UpdateDiagnosticsActivity(isVisible)

			End If

			If Me._Gif Is Nothing Then Exit Sub
			If Not If(isVisible, Me.IsControlTreeVisible()) Then Exit Sub

			' wenn Frames = 0 ist das Bild nicht animiert -> Ende
			If Me._MaxFrame = 0 Then Exit Sub

			Dim elapsedMs As Int32 = 0

			If Me._AdaptiveTiming Then

				Dim currentTimestamp As Int64 = Stopwatch.GetTimestamp()

				If Me._LastFrameTickTimestamp > 0 Then

					elapsedMs = CInt(Math.Max(0, ((currentTimestamp - Me._LastFrameTickTimestamp) * 1000L) \ Stopwatch.Frequency))

				End If

				Me._LastFrameTickTimestamp = currentTimestamp

			End If

			' Ein Durchlauf endet erst nach dem Intervall des letzten Segmentframes.
			Dim rangeStart As Int32 = Me.GetPlayRangeStart()
			Dim rangeEnd As Int32 = Me.GetPlayRangeEnd()
			Dim nextFrame As Int32
			If Me._Frame < rangeStart OrElse Me._Frame > rangeEnd Then
				nextFrame = rangeStart
			ElseIf Me._Frame = rangeEnd Then
				If Me._loopCount > 0 Then
					Me._completedLoops += 1
					If Me._completedLoops >= Me._loopCount Then
						Me._playbackCompleted = True
						Me.AutoPlay = False
						RaiseEvent PlaybackCompleted(Me, EventArgs.Empty)
						Return
					End If
				End If
				nextFrame = rangeStart
			Else
				nextFrame = Me._Frame + 1
			End If

			If nextFrame = Me._Frame Then
				Me.Timer.Interval = Me.ApplyAdaptiveTiming(Me.GetFrameIntervalForIndex(Me._Frame), elapsedMs, Me.Timer.Interval)
				Return
			End If

			Dim image As Bitmap = Me._Gif
			Dim previousFrame As Int32 = Me._Frame
			Me.SelectPlaybackFrame(nextFrame)
			Me._Frame = nextFrame

			Dim targetIntervalMs As Int32 = Me.GetFrameIntervalForIndex(Me._Frame)
			Dim adjustedIntervalMs As Int32 = Me.ApplyAdaptiveTiming(targetIntervalMs, elapsedMs, Me.Timer.Interval)
			Me.Timer.Interval = adjustedIntervalMs

			RaiseEvent FrameChanged(Me, New FrameChangedEventArgs(previousFrame, nextFrame))
			If Not Me._IsDisposed AndAlso Not Me.IsDisposed AndAlso Object.ReferenceEquals(image, Me._Gif) AndAlso Me._Frame = nextFrame Then
				Me.InvalidateIfVisible(True)
			End If

		End Sub

		''' <summary>Wählt einen Wiedergabeframe und meldet unterstützte Auswahlfehler, ohne die Ausnahme zu unterdrücken.</summary>
		''' <param name="index">Nullbasierter Index des auszuwählenden Frames.</param>
		Private Sub SelectPlaybackFrame(index As Int32)
			Try
				Dim unused = Me._Gif.SelectActiveFrame(Me._Dimension, index)
			Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is System.Runtime.InteropServices.ExternalException OrElse TypeOf ex Is ObjectDisposedException
				RaiseEvent PlaybackError(Me, New System.IO.ErrorEventArgs(ex))
				Throw
			End Try
		End Sub

		''' <summary>Ermittelt den auf das aktuelle Bild begrenzten Segmentanfang.</summary>
		''' <returns>Nullbasierter Anfangsframe.</returns>
		Private Function GetPlayRangeStart() As Int32
			Return Math.Min(Me._playRangeStart, Me._MaxFrame)
		End Function

		''' <summary>Ermittelt das begrenzte Segmentende, das mindestens dem Segmentanfang entspricht.</summary>
		''' <returns>Nullbasierter einschließlich letzter Segmentframe.</returns>
		Private Function GetPlayRangeEnd() As Int32
			Dim requestedEnd As Int32 = If(Me._playRangeEnd = -1, Me._MaxFrame, Me._playRangeEnd)
			Return Math.Max(Me.GetPlayRangeStart(), Math.Min(requestedEnd, Me._MaxFrame))
		End Function

		''' <summary>Setzt die Durchlaufzählung nach einer Bereichsänderung zurück und wählt bei Bedarf den Anfangsframe.</summary>
		Private Sub OnPlayRangeChanged()
			Me._completedLoops = 0
			Me._playbackCompleted = False
			If Me._IsDisposed OrElse Me.IsDisposed OrElse Me._Gif Is Nothing Then Return
			If Me._Frame < Me.GetPlayRangeStart() OrElse Me._Frame > Me.GetPlayRangeEnd() Then
				Me.SeekFrame(Me.GetPlayRangeStart())
			End If
		End Sub

		''' <summary>Bereitet einen Neustart vor und wählt bei Bedarf den Segmentanfang.</summary>
		Private Sub PreparePlaybackStart()
			Me._completedLoops = 0
			If Me._Gif IsNot Nothing AndAlso (Me._playbackCompleted OrElse Me._Frame < Me.GetPlayRangeStart() OrElse Me._Frame > Me.GetPlayRangeEnd()) Then
				Me.SeekFrame(Me.GetPlayRangeStart())
			End If
			Me._playbackCompleted = False
		End Sub

		''' <summary>Prüft, ob die Bildressourcen des Controls noch verwendet werden dürfen.</summary>
		''' <exception cref="ObjectDisposedException">Die Ressourcenfreigabe des Controls hat begonnen.</exception>
		Private Sub ThrowIfAnimationDisposed()

			ObjectDisposedException.ThrowIf(Me._IsDisposed OrElse Me.IsDisposed, Me)
		End Sub

		''' <summary>Ersetzt das interne Bild und übernimmt bei geladenen GIFs dessen Datenstream und Bitmap.</summary>
		''' <param name="value">Bild oder Nothing für das Standardbild; ohne Datenstream wird es kopiert.</param>
		''' <param name="backingStream">Interner Datenstream des geladenen GIFs oder Nothing für eine Kopie.</param>
		Private Sub SetGifImage(value As Bitmap, Optional backingStream As MemoryStream = Nothing)
			Me.ThrowIfAnimationDisposed()

			' Auch die Standardressource gehört jeder Instanz als eigene Bitmap-Kopie.
			Dim source As Bitmap = If(value, My.Resources.AniGifControl_Standard)
			Dim imageCopy As Bitmap = If(backingStream Is Nothing, DirectCast(source.Clone(), Bitmap), source)

			Me.ResetFrameInvalidationBounds()
			' Vorherige Animation stoppen bevor neues Bild gesetzt wird
			Me.StopAnimationCore(False)

			If Me._OwnsGif AndAlso Me._Gif IsNot Nothing Then

				' Vorheriges, intern besessenes Bild freigeben
				Me._Gif.Dispose()

			End If

			If Me._gifBackingStream IsNot Nothing Then Me._gifBackingStream.Dispose()

			Me._gifWasExposed = False
			Me._partialFrameInvalidationIssued = False
			Me._rawFrameDelayCacheValid = False
			Me._Gif = imageCopy
			Me._OwnsGif = True
			Me._gifBackingStream = backingStream

			RaiseEvent GifChanged()

		End Sub

		''' <summary>Übernimmt den Anzeigemodus und verwirft die bisherige Zeichengeometrie.</summary>
		''' <param name="value">Neuer Anzeigemodus.</param>
		Private Sub SetGifSizeMode(value As ImageSizeMode)

			If Me._GifSizeMode = value Then Return
			Me._GifSizeMode = value
			Me.ResetFrameInvalidationBounds()
			Me.InvalidateFullFrameArea()

		End Sub

		''' <summary>Übernimmt die Skalierungsqualität und fordert eine vollständige Neuzeichnung an.</summary>
		''' <param name="value">Neues Qualitäts-Preset.</param>
		''' <exception cref="InvalidEnumArgumentException">Das Qualitäts-Preset ist nicht definiert.</exception>
		Private Sub SetScalingQualityPreset(value As GifScalingQualityPreset)

			If value <> GifScalingQualityPreset.Photo AndAlso value <> GifScalingQualityPreset.PixelArt Then
				Throw New InvalidEnumArgumentException(NameOf(value), CInt(value), GetType(GifScalingQualityPreset))
			End If

			If Me._scalingQualityPreset = value Then Return
			Me._scalingQualityPreset = value
			Me.ResetFrameInvalidationBounds()
			Me.InvalidateFullFrameArea()

		End Sub

		''' <summary>Wechselt den Geschwindigkeitsmodus und meldet das vorherige Sollintervall.</summary>
		''' <param name="value">True verwendet die eingestellte Bildrate.</param>
		Private Sub SetCustomDisplaySpeed(value As Boolean)

			If Me._CustomDisplaySpeed = value Then Return
			Dim previousIntervalMs As Int32 = Me.GetFrameIntervalForIndex(Me._Frame)
			Me._CustomDisplaySpeed = value
			RaiseEvent CustomDisplaySpeedChanged(previousIntervalMs)

		End Sub

		''' <summary>Begrenzt das minimale Intervall und aktualisiert abhängige Verzögerungen und den Timer.</summary>
		''' <param name="value">Gewünschtes Mindestintervall in Millisekunden.</param>
		Private Sub SetMinimumFrameIntervalMs(value As Int32)

			Dim validatedValue As Int32 = Math.Max(1, value)
			If Me._MinimumFrameIntervalMs = validatedValue Then Return

			Dim previousIntervalMs As Int32 = Me.GetFrameIntervalForIndex(Me._Frame)
			Me._MinimumFrameIntervalMs = validatedValue

			If Me._MaximumFrameIntervalMs < Me._MinimumFrameIntervalMs Then

				Me._MaximumFrameIntervalMs = Me._MinimumFrameIntervalMs

			End If

			Me.UpdateDefaultFrameIntervalMs()
			Me.RefreshFrameDelayCache()
			Me.UpdateTimerState(previousIntervalMs)

		End Sub

		''' <summary>Begrenzt das maximale Intervall und aktualisiert abhängige Verzögerungen und den Timer.</summary>
		''' <param name="value">Gewünschtes Höchstintervall in Millisekunden.</param>
		Private Sub SetMaximumFrameIntervalMs(value As Int32)

			Dim validatedValue As Int32 = Math.Max(1, value)
			If Me._MaximumFrameIntervalMs = validatedValue Then Return

			Dim previousIntervalMs As Int32 = Me.GetFrameIntervalForIndex(Me._Frame)
			Me._MaximumFrameIntervalMs = validatedValue
			If Me._MaximumFrameIntervalMs < Me._MinimumFrameIntervalMs Then
				Me._MinimumFrameIntervalMs = Me._MaximumFrameIntervalMs
			End If

			Me.UpdateDefaultFrameIntervalMs()
			Me.RefreshFrameDelayCache()
			Me.UpdateTimerState(previousIntervalMs)

		End Sub

		''' <summary>Schaltet die adaptive Zeitmessung um und setzt deren Zeitstempel neu.</summary>
		''' <param name="value">True aktiviert die Drift-Korrektur.</param>
		Private Sub SetAdaptiveTiming(value As Boolean)

			If Me._AdaptiveTiming = value Then Return
			Me._AdaptiveTiming = value
			Me._LastFrameTickTimestamp = If(value, Stopwatch.GetTimestamp(), 0L)

		End Sub

		''' <summary>Begrenzt den Zoomfaktor und fordert bei einer Änderung eine Neuzeichnung an.</summary>
		''' <param name="value">Gewünschter Zoomfaktor in Prozent.</param>
		Private Sub SetZoomFactor(value As Decimal)

			Dim validatedZoomFactor As Decimal = CheckZoomFactorValue(value)
			If Me._ZoomFactor = validatedZoomFactor Then Return

			Me._ZoomFactor = validatedZoomFactor
			Me.ResetFrameInvalidationBounds()
			' neu zeichnen
			Me.InvalidateFullFrameArea()

		End Sub

		''' <summary>Gleicht den Timer mit Wiedergabewunsch, Sichtbarkeit und Animierbarkeit ab.</summary>
		''' <param name="previousIntervalMs">Vorheriges Sollintervall oder Nothing, wenn kein Intervallwechsel vorliegt.</param>
		Private Sub UpdateTimerState(Optional previousIntervalMs As Int32? = Nothing)

			If Me._IsDisposed OrElse Me.IsDisposed Then Return

			Dim playbackRequested As Boolean = Not Me.DesignMode AndAlso Me._Autoplay AndAlso
				Me._playbackState = PlaybackState.Playing AndAlso Me._Gif IsNot Nothing AndAlso
				Me.IsControlTreeVisible()

			If Me._IsAnimating AndAlso (Not playbackRequested OrElse Me._MaxFrame <= 0) Then

				Me.StopAnimationCore(True)
				' Ein Ereignishandler kann den Zustand bereits erneut geändert haben.
				Return

			End If

			If Not playbackRequested Then Return
			If Me._MaxFrame <= 0 Then

				RaiseEvent NoAnimation(Me, EventArgs.Empty)
				Return

			End If

			Dim targetIntervalMs As Int32 = Me.GetFrameIntervalForIndex(Me._Frame)
			If Me._IsAnimating Then

				' Das Sollintervall kann vom adaptiv korrigierten Timerintervall abweichen.
				If previousIntervalMs.HasValue AndAlso previousIntervalMs.Value <> targetIntervalMs AndAlso Me.Timer.Interval <> targetIntervalMs Then

					Me.Timer.Interval = targetIntervalMs
					If Me._AdaptiveTiming Then Me._LastFrameTickTimestamp = Stopwatch.GetTimestamp()

				End If
				Return

			End If

			Me.Timer.Interval = targetIntervalMs
			If Me._AdaptiveTiming Then Me._LastFrameTickTimestamp = Stopwatch.GetTimestamp()
			Me.Timer.Start()
			Me._IsAnimating = True
			If Me._diagnosticsEnabled Then Me.UpdateDiagnosticsActivity()
			RaiseEvent AnimationStarted(Me, EventArgs.Empty)

		End Sub

		''' <summary>Stoppt den Timer und aktualisiert den tatsächlichen Animations- und Diagnosezustand.</summary>
		''' <param name="raiseAnimationStopped">True meldet das Anhalten einer zuvor laufenden Animation.</param>
		Private Sub StopAnimationCore(raiseAnimationStopped As Boolean)

			Dim wasAnimating As Boolean = Me._IsAnimating

			Me.Timer.Stop()
			Me._LastFrameTickTimestamp = 0
			Me._IsAnimating = False
			If Me._diagnosticsEnabled Then Me.UpdateDiagnosticsActivity()

			If raiseAnimationStopped AndAlso wasAnimating Then

				RaiseEvent AnimationStopped(Me, EventArgs.Empty)

			End If

		End Sub

		''' <summary>Aktualisiert anhand der Zeichnungs- und Wiedergabebedingungen die aktive Diagnosezeit.</summary>
		''' <param name="isVisible">Bereits ermittelte Sichtbarkeit oder Nothing für eine erneute Prüfung.</param>
		Private Sub UpdateDiagnosticsActivity(Optional isVisible As Boolean? = Nothing)
			If Not Me._diagnosticsEnabled Then Return

			Dim isActive As Boolean = Not Me._IsDisposed AndAlso Not Me.IsDisposed AndAlso Me._IsAnimating AndAlso
				Me._Autoplay AndAlso Me._playbackState = PlaybackState.Playing AndAlso
				Me._diagnosticsHandleAvailable AndAlso Me.IsHandleCreated AndAlso
				Me.ClientSize.Width > 0 AndAlso Me.ClientSize.Height > 0 AndAlso
				If(isVisible, Me.IsControlTreeVisible())
			If isActive <> Me._diagnosticsCollector.IsActive Then

				Me._diagnosticsCollector.SetActive(isActive, Stopwatch.GetTimestamp())

			End If

		End Sub

		''' <summary>Unterbricht die aktive Zeitmessung oder verwirft einen ausstehenden Diagnoseframe.</summary>
		Private Sub SuspendDiagnosticsActivity()

			If Not Me._diagnosticsEnabled Then Return
			If Me._diagnosticsCollector.IsActive Then

				Me._diagnosticsCollector.SetActive(False, Stopwatch.GetTimestamp())

			Else

				Me._diagnosticsCollector.CancelPendingFrame()

			End If

		End Sub

		''' <summary>Erneuert die Sichtbarkeits- und Elternwechselabonnements der Diagnose für die aktuelle Elternkette.</summary>
		Private Sub RefreshDiagnosticsAncestors()

			Me.DetachDiagnosticsAncestors()
			Dim ancestor As Control = Me.Parent
			If ancestor Is Nothing Then Return
			If Me._diagnosticsAncestors Is Nothing Then Me._diagnosticsAncestors = New List(Of Control)()

			While ancestor IsNot Nothing

				Me._diagnosticsAncestors.Add(ancestor)
				AddHandler ancestor.VisibleChanged, AddressOf Me.DiagnosticsAncestorVisibleChanged
				AddHandler ancestor.ParentChanged, AddressOf Me.DiagnosticsAncestorParentChanged
				ancestor = ancestor.Parent

			End While

		End Sub

		''' <summary>Entfernt die Diagnoseabonnements aller zuvor beobachteten Elterncontrols.</summary>
		Private Sub DetachDiagnosticsAncestors()

			If Me._diagnosticsAncestors Is Nothing Then Return
			For Each ancestor As Control In Me._diagnosticsAncestors
				RemoveHandler ancestor.VisibleChanged, AddressOf Me.DiagnosticsAncestorVisibleChanged
				RemoveHandler ancestor.ParentChanged, AddressOf Me.DiagnosticsAncestorParentChanged
			Next
			Me._diagnosticsAncestors.Clear()

		End Sub

		''' <summary>Aktualisiert die Diagnoseaktivität nach einem Sichtbarkeitswechsel eines Elterncontrols.</summary>
		''' <param name="sender">Das geänderte Elterncontrol.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		Private Sub DiagnosticsAncestorVisibleChanged(sender As Object, e As EventArgs)

			If Me._diagnosticsEnabled Then Me.UpdateDiagnosticsActivity()

		End Sub

		''' <summary>Passt die beobachtete Elternkette und die Diagnoseaktivität nach einem Elternwechsel an.</summary>
		''' <param name="sender">Das umgehängte Elterncontrol.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		Private Sub DiagnosticsAncestorParentChanged(sender As Object, e As EventArgs)

			If Not Me._diagnosticsEnabled Then Return
			Me.RefreshDiagnosticsAncestors()
			Me.UpdateDiagnosticsActivity()

		End Sub

		''' <summary>Verwirft die gespeicherte Zeichengeometrie und entwertet laufende Zeichenvorgänge.</summary>
		Private Sub ResetFrameInvalidationBounds()

			Me._frameInvalidationBounds = Rectangle.Empty
			Me._frameInvalidationBoundsValid = False
			Me._fullFrameInvalidationPending = False
			' Ein neues Token entwertet laufende Zeichen- und Invalidierungsvorgänge mit alter Geometrie.
			Me._frameInvalidationToken = If(Me._usePartialFrameInvalidation, New Object(), Nothing)

		End Sub

		''' <summary>Fordert eine vollständige Neuzeichnung an und merkt bei Bedarf die Geometrieermittlung vor.</summary>
		Private Sub InvalidateFullFrameArea()

			If Me._usePartialFrameInvalidation AndAlso Not Me._gifWasExposed AndAlso
				Not Me._frameInvalidationBoundsValid AndAlso Me.IsHandleCreated Then
				Me._fullFrameInvalidationPending = True
			End If
			Me.Invalidate()

		End Sub

		''' <summary>Verwirft die Teilinvalidierungsgeometrie, wenn die interne Bitmap herausgegeben wird.</summary>
		Private Sub OnGifExposedForFrameInvalidation()

			If Not Me._usePartialFrameInvalidation Then Return
			Me.ResetFrameInvalidationBounds()
			If Me._partialFrameInvalidationIssued Then Me.InvalidateFullFrameArea()

		End Sub

		''' <summary>Erneuert die für Teilinvalidierung relevanten Ereignisabonnements der Elternkette.</summary>
		Private Sub RefreshFrameInvalidationAncestors()

			Me.DetachFrameInvalidationAncestors()
			If Not Me._usePartialFrameInvalidation OrElse Me._IsDisposed OrElse Me.IsDisposed Then Return
			Dim ancestor As Control = Me.Parent
			If ancestor Is Nothing Then Return
			If Me._frameInvalidationAncestors Is Nothing Then Me._frameInvalidationAncestors = New List(Of Control)()

			While ancestor IsNot Nothing

				Me._frameInvalidationAncestors.Add(ancestor)
				AddHandler ancestor.BackColorChanged, AddressOf Me.FrameInvalidationAncestorChanged
				AddHandler ancestor.BackgroundImageChanged, AddressOf Me.FrameInvalidationAncestorChanged
				AddHandler ancestor.BackgroundImageLayoutChanged, AddressOf Me.FrameInvalidationAncestorChanged
				AddHandler ancestor.SizeChanged, AddressOf Me.FrameInvalidationAncestorChanged
				AddHandler ancestor.LocationChanged, AddressOf Me.FrameInvalidationAncestorChanged
				AddHandler ancestor.VisibleChanged, AddressOf Me.FrameInvalidationAncestorChanged
				AddHandler ancestor.Layout, AddressOf Me.FrameInvalidationAncestorLayout
				AddHandler ancestor.ParentChanged, AddressOf Me.FrameInvalidationAncestorParentChanged
				Dim scrollable As ScrollableControl = TryCast(ancestor, ScrollableControl)
				If scrollable IsNot Nothing Then AddHandler scrollable.Scroll, AddressOf Me.FrameInvalidationAncestorScroll
				ancestor = ancestor.Parent

			End While

		End Sub

		''' <summary>Entfernt die Ereignisabonnements der zuvor für Teilinvalidierung beobachteten Elterncontrols.</summary>
		Private Sub DetachFrameInvalidationAncestors()

			If Me._frameInvalidationAncestors Is Nothing Then Return

			For Each ancestor As Control In Me._frameInvalidationAncestors

				RemoveHandler ancestor.BackColorChanged, AddressOf Me.FrameInvalidationAncestorChanged
				RemoveHandler ancestor.BackgroundImageChanged, AddressOf Me.FrameInvalidationAncestorChanged
				RemoveHandler ancestor.BackgroundImageLayoutChanged, AddressOf Me.FrameInvalidationAncestorChanged
				RemoveHandler ancestor.SizeChanged, AddressOf Me.FrameInvalidationAncestorChanged
				RemoveHandler ancestor.LocationChanged, AddressOf Me.FrameInvalidationAncestorChanged
				RemoveHandler ancestor.VisibleChanged, AddressOf Me.FrameInvalidationAncestorChanged
				RemoveHandler ancestor.Layout, AddressOf Me.FrameInvalidationAncestorLayout
				RemoveHandler ancestor.ParentChanged, AddressOf Me.FrameInvalidationAncestorParentChanged
				Dim scrollable As ScrollableControl = TryCast(ancestor, ScrollableControl)
				If scrollable IsNot Nothing Then RemoveHandler scrollable.Scroll, AddressOf Me.FrameInvalidationAncestorScroll

			Next

			Me._frameInvalidationAncestors.Clear()

		End Sub

		''' <summary>Verwirft bei einem Layoutwechsel eines Elterncontrols die gespeicherte Bildgeometrie.</summary>
		''' <param name="sender">Das geänderte Elterncontrol.</param>
		''' <param name="e">Die Layout-Ereignisdaten.</param>
		Private Sub FrameInvalidationAncestorLayout(sender As Object, e As LayoutEventArgs)

			Me.FrameInvalidationAncestorChanged(sender, e)

		End Sub

		''' <summary>Verwirft nach dem Scrollen eines Elterncontrols die gespeicherte Bildgeometrie.</summary>
		''' <param name="sender">Das scrollende Elterncontrol.</param>
		''' <param name="e">Die Scroll-Ereignisdaten.</param>
		Private Sub FrameInvalidationAncestorScroll(sender As Object, e As ScrollEventArgs)

			Me.FrameInvalidationAncestorChanged(sender, e)

		End Sub

		''' <summary>Verwirft die gespeicherte Bildgeometrie und fordert bei Sichtbarkeit eine Neuzeichnung an.</summary>
		''' <param name="sender">Das geänderte Elterncontrol.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		Private Sub FrameInvalidationAncestorChanged(sender As Object, e As EventArgs)

			If Not Me._usePartialFrameInvalidation OrElse Me._IsDisposed OrElse Me.IsDisposed Then Return
			Me.ResetFrameInvalidationBounds()
			Me.InvalidateIfVisible()

		End Sub

		''' <summary>Erneuert nach einem Elternwechsel die Abonnements und die Bildgeometrie.</summary>
		''' <param name="sender">Das umgehängte Elterncontrol.</param>
		''' <param name="e">Die Ereignisdaten.</param>
		Private Sub FrameInvalidationAncestorParentChanged(sender As Object, e As EventArgs)

			If Not Me._usePartialFrameInvalidation OrElse Me._IsDisposed OrElse Me.IsDisposed Then Return
			Me.RefreshFrameInvalidationAncestors()
			Me.FrameInvalidationAncestorChanged(sender, e)

		End Sub

		''' <summary>Übernimmt nach einer vollständigen Neuzeichnung die gültigen Grenzen für spätere Teilinvalidierungen.</summary>
		''' <param name="token">Geometriekennung zu Beginn des Zeichenvorgangs.</param>
		''' <param name="imageRectangle">Gezeichnetes Zielrechteck des Bilds.</param>
		''' <param name="e">Zeichenkontext und begrenzender Zeichenbereich.</param>
		Private Sub CompleteFrameInvalidationPaint(token As Object, imageRectangle As Rectangle, e As PaintEventArgs)

			If token Is Nothing OrElse Not Object.ReferenceEquals(token, Me._frameInvalidationToken) OrElse
				Not Me._usePartialFrameInvalidation OrElse Me._gifWasExposed OrElse Me._IsDisposed OrElse Me.IsDisposed OrElse
				Not Me.IsHandleCreated OrElse Not Me.IsControlTreeVisible() Then Return

			' Den Bildbereich erst nach einer vollständigen Neuzeichnung als sicher übernehmen.
			Dim client As Rectangle = Me.ClientRectangle
			If client.Width <= 0 OrElse client.Height <= 0 OrElse Not e.ClipRectangle.Contains(client) Then Return

			Dim bounds As Rectangle = GetFrameInvalidationBounds(imageRectangle, client)
			If bounds.Width <= 0 OrElse bounds.Height <= 0 Then Return
			Me._frameInvalidationBounds = bounds
			Me._frameInvalidationBoundsValid = True

		End Sub

		''' <summary>Invalidiert den bekannten Bildbereich oder fordert eine vollständige Neuzeichnung an.</summary>
		''' <param name="isTimerFrame">Kennzeichnet einen Timer-Frame für die Diagnostik.</param>
		Private Sub InvalidateFrameArea(isTimerFrame As Boolean)

			Dim bounds As Rectangle = Me._frameInvalidationBounds
			Dim usePartial As Boolean = Me._usePartialFrameInvalidation AndAlso Me._frameInvalidationBoundsValid AndAlso
				Not Me._gifWasExposed AndAlso bounds.Width > 0 AndAlso bounds.Height > 0 AndAlso bounds <> Me.ClientRectangle

			' Vor Invalidate markieren, da dessen Ereignishandler erneut in das Control eintreten können.
			If isTimerFrame AndAlso Me._diagnosticsEnabled Then Me._diagnosticsCollector.QueueTimerFrame()
			If Not usePartial Then

				Me.InvalidateFullFrameArea()
				Return

			End If

			Dim token As Object = Me._frameInvalidationToken
			Me._partialFrameInvalidationIssued = True
			Me.Invalidate(bounds)

			' Ein Invalidated-Handler kann Bild oder Geometrie ändern und bereits synchron neu zeichnen.
			If Object.ReferenceEquals(token, Me._frameInvalidationToken) AndAlso Me._usePartialFrameInvalidation AndAlso Not Me._gifWasExposed Then Return
			If Me._IsDisposed OrElse Me.IsDisposed OrElse Not Me.IsHandleCreated OrElse Not Me.IsControlTreeVisible() Then Return
			If Me.ClientSize.Width <= 0 OrElse Me.ClientSize.Height <= 0 Then Return
			Me.InvalidateFullFrameArea()

		End Sub

		''' <summary>Begrenzt ein Intervall auf die konfigurierten Frame-Intervallgrenzen.</summary>
		''' <param name="value">Zu begrenzendes Intervall in Millisekunden.</param>
		''' <returns>Das begrenzte Intervall in Millisekunden.</returns>
		Private Function NormalizeFrameIntervalMs(value As Int32) As Int32

			Dim minInterval As Int32 = Math.Max(1, Me._MinimumFrameIntervalMs)
			Dim maxInterval As Int32 = Math.Max(minInterval, Me._MaximumFrameIntervalMs)
			Return Math.Min(maxInterval, Math.Max(minInterval, value))

		End Function

		''' <summary>Gibt das aus der eingestellten Bildrate berechnete Fallback-Intervall zurück.</summary>
		''' <returns>Das begrenzte Fallback-Intervall in Millisekunden.</returns>
		Private Function GetDefaultFrameIntervalMs() As Int32

			Return Me._defaultFrameIntervalMs

		End Function

		''' <summary>Ermittelt das Sollintervall eines Frames aus Bildrate oder normalisierten GIF-Metadaten.</summary>
		''' <param name="frameIndex">Nullbasierter Frameindex; bei Bedarf auf den Cachebereich begrenzt.</param>
		''' <returns>Das Sollintervall in Millisekunden.</returns>
		Private Function GetFrameIntervalForIndex(frameIndex As Int32) As Int32

			If Me._CustomDisplaySpeed OrElse Me._NormalizedFrameDelaysMs Is Nothing OrElse Me._NormalizedFrameDelaysMs.Length = 0 Then
				Return Me.GetDefaultFrameIntervalMs()
			End If

			Dim safeIndex As Int32 = Math.Min(Math.Max(frameIndex, 0), Me._NormalizedFrameDelaysMs.Length - 1)
			Return Me._NormalizedFrameDelaysMs(safeIndex)

		End Function

		''' <summary>Gleicht bei aktivierter adaptiver Zeitsteuerung die Abweichung des letzten Timerintervalls aus.</summary>
		''' <param name="targetIntervalMs">Sollintervall des nächsten Frames in Millisekunden.</param>
		''' <param name="elapsedMs">Tatsächlich verstrichene Zeit seit dem letzten Tick in Millisekunden.</param>
		''' <param name="lastScheduledIntervalMs">Zuletzt geplantes Timerintervall in Millisekunden.</param>
		''' <returns>Das gegebenenfalls korrigierte und begrenzte Intervall in Millisekunden.</returns>
		Private Function ApplyAdaptiveTiming(targetIntervalMs As Int32, elapsedMs As Int32, lastScheduledIntervalMs As Int32) As Int32

			If Not Me._AdaptiveTiming OrElse elapsedMs <= 0 Then

				Return Me.NormalizeFrameIntervalMs(targetIntervalMs)

			End If

			' Die Abweichung vom letzten geplanten Intervall im nächsten Intervall ausgleichen.
			Dim driftMs As Int32 = elapsedMs - Math.Max(1, lastScheduledIntervalMs)
			Dim adjustedInterval As Int32 = targetIntervalMs - driftMs
			Return Me.NormalizeFrameIntervalMs(adjustedInterval)

		End Function

		''' <summary>Liest die verfügbaren GIF-Frameverzögerungen in den Cache ein.</summary>
		''' <param name="frameCount">Anzahl der Frames des aktuellen Bilds.</param>
		''' <returns>True, wenn sich die eingelesenen Metadaten oder der Cachezustand geändert haben.</returns>
		Private Function ReadFrameDelayMetadata(frameCount As Int32) As Boolean

			Dim metadataChanged As Boolean = Not Me._rawFrameDelayCacheValid
			Dim previousCount As Int32 = Me._rawFrameDelayCount
			Me._rawFrameDelayCacheValid = False
			Dim delayBytes As Byte() = Nothing

			Try

				Dim delayProperty As PropertyItem = Me._Gif.GetPropertyItem(FrameDelayPropertyTag)
				If delayProperty IsNot Nothing Then delayBytes = delayProperty.Value

			Catch ex As ArgumentException

				' Ohne Delay-Metadaten werden für alle Frames Fallbacks verwendet.

			End Try

			Dim availableCount As Int32 = If(delayBytes Is Nothing, 0, Math.Min(frameCount, delayBytes.Length \ 4))

			If Me._rawFrameDelaysMs.Length <> frameCount Then

				Me._rawFrameDelaysMs = New Int32(frameCount - 1) {}
				metadataChanged = True

			End If

			If availableCount <> previousCount Then metadataChanged = True

			' GIF-Delays liegen als vier Byte je Frame in Hundertstelsekunden vor.
			For i As Int32 = 0 To availableCount - 1

				Dim delayInCentiseconds As Int32 = BitConverter.ToInt32(delayBytes, i * 4)
				Dim delayInMs As Int32 = delayInCentiseconds * 10
				If Me._rawFrameDelaysMs(i) <> delayInMs Then metadataChanged = True
				Me._rawFrameDelaysMs(i) = delayInMs

			Next

			Me._rawFrameDelayCount = availableCount
			Me._rawFrameDelayCacheValid = True
			Return metadataChanged

		End Function

		''' <summary>Prüft die WinForms-Sichtbarkeit des Controls einschließlich seiner Elternkette.</summary>
		''' <returns>True, wenn das Control in seiner Elternkette sichtbar ist.</returns>
		Private Function IsControlTreeVisible() As Boolean

			' Der WinForms-Getter berücksichtigt bereits die Sichtbarkeit der Elternkette.
			Return Me.Visible

		End Function

		''' <summary>Beginnt bei ausstehender vollständiger Neuzeichnung die Ermittlung des Bildbereichs.</summary>
		''' <returns>Die aktuelle Geometriekennung oder Nothing, wenn keine Ermittlung aussteht.</returns>
		Private Function BeginFrameInvalidationPaint() As Object

			If Not Me._usePartialFrameInvalidation OrElse Not Me._fullFrameInvalidationPending Then Return Nothing
			Me._fullFrameInvalidationPending = False
			Return Me._frameInvalidationToken

		End Function

		''' <summary>Berechnet den um einen Sicherheitsrand erweiterten und auf die Clientfläche begrenzten Bildbereich.</summary>
		''' <param name="imageRectangle">Zielrechteck des gezeichneten Bilds.</param>
		''' <param name="client">Verfügbare Clientfläche des Controls.</param>
		''' <returns>Der begrenzte Invalidierungsbereich oder ein leeres Rechteck.</returns>
		Private Shared Function GetFrameInvalidationBounds(imageRectangle As Rectangle, client As Rectangle) As Rectangle

			If imageRectangle.Width <= 0 OrElse imageRectangle.Height <= 0 OrElse client.Width <= 0 OrElse client.Height <= 0 Then Return Rectangle.Empty
			' Den Sicherheitsrand vor dem Schnitt mit Int64 berechnen, damit große Zielrechtecke nicht überlaufen.
			Dim left As Int64 = Math.Max(CLng(client.X), CLng(imageRectangle.X) - FrameInvalidationMargin)
			Dim top As Int64 = Math.Max(CLng(client.Y), CLng(imageRectangle.Y) - FrameInvalidationMargin)
			Dim right As Int64 = Math.Min(CLng(client.X) + client.Width, CLng(imageRectangle.X) + imageRectangle.Width + FrameInvalidationMargin)
			Dim bottom As Int64 = Math.Min(CLng(client.Y) + client.Height, CLng(imageRectangle.Y) + imageRectangle.Height + FrameInvalidationMargin)
			If right <= left OrElse bottom <= top Then Return Rectangle.Empty
			Return New Rectangle(CInt(left), CInt(top), CInt(right - left), CInt(bottom - top))

		End Function

		''' <summary>Berechnet die linke obere Ecke des Zeichenrechtecks innerhalb der Clientfläche anhand des Anzeigemodus.</summary>
		''' <param name="Mode">Der Anzeigemodus, der die Bildposition bestimmt.</param>
		''' <param name="Control">Das AniGif-Control, auf dem das Bild gezeichnet wird.</param>
		''' <param name="Gif">Die anzuzeigende Bitmap; ihre Originalgröße wird für CenterImage benötigt.</param>
		''' <param name="RectStartSize">Die berechnete Zielgröße des Zeichenrechtecks für Zoom und Fill.</param>
		''' <returns>Der Startpunkt des Zeichnens oder <see cref="Point.Empty"/> bei fehlendem Bild oder leerer Clientfläche.</returns>
		''' <exception cref="ArgumentNullException">Das Control ist <see langword="Nothing"/>.</exception>
		Private Shared Function GetRectStartPoint(Mode As ImageSizeMode, Control As AniGif, Gif As Bitmap, RectStartSize As Size) As Point

			Dim clientSize As Size = GetClientSize(Control)
			If Gif Is Nothing Then Return Point.Empty

			If clientSize.Width <= 0 OrElse clientSize.Height <= 0 Then Return Point.Empty

			Select Case Mode

				Case ImageSizeMode.Normal
					Return Point.Empty

				Case ImageSizeMode.CenterImage
					Return New Point(CInt((clientSize.Width - Gif.Width) / 2D), CInt((clientSize.Height - Gif.Height) / 2D))

				Case ImageSizeMode.Zoom, ImageSizeMode.Fill
					' Bei Fill können negative Koordinaten durch den mittigen Beschnitt entstehen.
					Return New Point(CInt((clientSize.Width - RectStartSize.Width) / 2D), CInt((clientSize.Height - RectStartSize.Height) / 2D))

				Case Else
					Return Point.Empty

			End Select

		End Function

		''' <summary>Berechnet die Zielgröße des Zeichenrechtecks anhand der Clientfläche und des Anzeigemodus.</summary>
		''' <param name="Mode">Der Anzeigemodus, der die Skalierung bestimmt.</param>
		''' <param name="Control">Das AniGif-Control, das die verfügbare Zeichenfläche vorgibt.</param>
		''' <param name="Gif">Die anzuzeigende Bitmap mit der Originalgröße als Berechnungsgrundlage.</param>
		''' <param name="Zoom">Der relative Zoomfaktor größer als 0 und höchstens 1; nur im Zoom-Modus wirksam.</param>
		''' <returns>Die Zielgröße oder <see cref="Size.Empty"/> bei fehlendem Bild oder leerer Clientfläche. Positive skalierte Größen betragen mindestens ein Pixel je Dimension.</returns>
		''' <exception cref="ArgumentNullException">Das Control ist <see langword="Nothing"/>.</exception>
		''' <exception cref="ArgumentOutOfRangeException">Der relative Zoomfaktor liegt im Zoom-Modus nicht im gültigen Bereich.</exception>
		Private Shared Function GetRectStartSize(Mode As ImageSizeMode, Control As AniGif, Gif As Bitmap, Zoom As Decimal) As Size

			Dim clientSize As Size = GetClientSize(Control)
			If Mode = ImageSizeMode.Zoom AndAlso (Zoom <= 0D OrElse Zoom > 1D) Then Throw New ArgumentOutOfRangeException(NameOf(Zoom))
			If Gif Is Nothing Then Return Drawing.Size.Empty

			If clientSize.Width <= 0 OrElse clientSize.Height <= 0 Then Return Drawing.Size.Empty
			Dim imageSize As Size = Gif.Size

			Select Case Mode

				Case ImageSizeMode.Normal, ImageSizeMode.CenterImage
					Return imageSize

				Case ImageSizeMode.Zoom, ImageSizeMode.Fill
					' Zoom verwendet das kleinere Seitenverhältnis, Fill das größere, um die Fläche zu füllen.
					Dim widthRatio As Int64 = CLng(clientSize.Width) * imageSize.Height
					Dim heightRatio As Int64 = CLng(clientSize.Height) * imageSize.Width
					Dim useWidth As Boolean = If(Mode = ImageSizeMode.Zoom, widthRatio <= heightRatio, widthRatio >= heightRatio)
					Dim clientBasis As Int32 = If(useWidth, clientSize.Width, clientSize.Height)
					Dim imageBasis As Int32 = If(useWidth, imageSize.Width, imageSize.Height)
					Dim zoomScale As Decimal = If(Mode = ImageSizeMode.Zoom, Zoom, 1D)

					' Erst multiplizieren, damit ein periodischer Faktor Halbwerte nicht vorzeitig abrundet.
					Dim scaledWidth As Decimal = CDec(imageSize.Width) * clientBasis * zoomScale / imageBasis
					Dim scaledHeight As Decimal = CDec(imageSize.Height) * clientBasis * zoomScale / imageBasis
					Dim width As Int32 = Math.Max(1, CInt(Math.Round(scaledWidth, MidpointRounding.AwayFromZero)))
					Dim height As Int32 = Math.Max(1, CInt(Math.Round(scaledHeight, MidpointRounding.AwayFromZero)))
					Return New Size(width, height)

				Case Else
					Return imageSize

			End Select

		End Function

		''' <summary>Begrenzt den Zoomfaktor auf 1 bis 100 Prozent.</summary>
		''' <param name="ZoomFactor">Der zu prüfende Zoomfaktor.</param>
		''' <returns>Der korrigierte Zoomfaktor innerhalb des Bereichs 1 bis 100.</returns>
		Private Shared Function CheckZoomFactorValue(ZoomFactor As Decimal) As Decimal

			Select Case ZoomFactor

				Case Is < 1
					' Unterschreitung: Mindestzoom (1) zurückgeben
					Return 1

				Case Is > 100
					' Überschreitung: Maximalzoom (100) zurückgeben
					Return 100

				Case Else
					' Wert liegt im gültigen Bereich → unverändert zurückgeben
					Return ZoomFactor

			End Select

		End Function

		''' <summary>Begrenzt die Bildrate auf 1 bis 50 Frames pro Sekunde.</summary>
		''' <param name="Frames">Die zu prüfende Bildrate in Frames pro Sekunde.</param>
		''' <returns>Die korrigierte Bildrate innerhalb des Bereichs 1 bis 50.</returns>
		Private Shared Function CheckFramesPerSecondValue(Frames As Decimal) As Decimal

			' Stellt sicher, dass der FPS-Wert im zulässigen Bereich liegt (1 bis 50)
			Select Case Frames

				Case Is < 1
					' Unterschreitung: Mindest-FPS (1) zurückgeben
					Return 1

				Case Is > 50
					' Überschreitung: Maximal-FPS (50) zurückgeben
					Return 50

				Case Else
					' Wert liegt im gültigen Bereich → unverändert zurückgeben
					Return Frames

			End Select

		End Function

		''' <summary>Ermittelt die Clientgröße eines AniGif-Controls.</summary>
		''' <param name="Control">Das Control, dessen Clientfläche verwendet wird.</param>
		''' <returns>Die Clientgröße des Controls.</returns>
		''' <exception cref="ArgumentNullException">Das Control ist Nothing.</exception>
		Private Shared Function GetClientSize(Control As AniGif) As Size
			ArgumentNullException.ThrowIfNull(Control, NameOf(Control))
			Return Control.ClientSize
		End Function

#End Region

#Region "überschriebene Methoden"

		''' <summary>Aktualisiert bei Sichtbarkeitsänderungen die Zeichenfläche und Wiedergabe.</summary>
		''' <param name="e">Die Ereignisdaten.</param>
		Protected Overrides Sub OnVisibleChanged(e As EventArgs)

			Me.ResetFrameInvalidationBounds()
			MyBase.OnVisibleChanged(e)
			Me.UpdateTimerState()

		End Sub

		''' <summary>Aktualisiert bei einem Elternwechsel die Beobachtung und Wiedergabe.</summary>
		''' <param name="e">Die Ereignisdaten.</param>
		Protected Overrides Sub OnParentChanged(e As EventArgs)

			Me.ResetFrameInvalidationBounds()
			MyBase.OnParentChanged(e)
			Me.RefreshFrameInvalidationAncestors()
			Me.UpdateTimerState()

			If Me._diagnosticsEnabled Then

				Me.RefreshDiagnosticsAncestors()
				Me.UpdateDiagnosticsActivity()

			End If

		End Sub

		''' <summary>Zeichnet den aktuellen Frame und erfasst gegebenenfalls Diagnostikwerte.</summary>
		''' <param name="e">Zeichenkontext und begrenzender Zeichenbereich.</param>
		Protected Overrides Sub OnPaint(e As PaintEventArgs)

			Dim frameInvalidationToken As Object = Me.BeginFrameInvalidationPaint()
			MyBase.OnPaint(e)

			' Null-Schutz
			If Me._Gif Is Nothing Then Return

			Dim diagnostics As DiagnosticsCollector = Nothing
			Dim diagnosticsVersion As Int64 = 0
			Dim frameGeneration As Int64 = 0
			Dim renderStartTimestamp As Int64 = 0

			If Me._diagnosticsEnabled Then

				Me.UpdateDiagnosticsActivity()
				diagnostics = Me._diagnosticsCollector
				diagnosticsVersion = diagnostics.SessionVersion
				frameGeneration = diagnostics.PendingFrameGeneration
				renderStartTimestamp = Stopwatch.GetTimestamp()

			End If

			' Variable für Zeichenfläche
			Dim g As Graphics = e.Graphics

			' Größe der Zeichenfläche berechnen
			Dim rectstartsize As Size = GetRectStartSize(Me._GifSizeMode, Me, Me._Gif, Me._ZoomFactor / 100)
			If rectstartsize.Width <= 0 OrElse rectstartsize.Height <= 0 Then Return

			' Startpunkt der Zeichenfläche berechnen
			Dim rectstartpoint As Point = GetRectStartPoint(Me._GifSizeMode, Me, Me._Gif, rectstartsize)

			' Qualitätsverbesserung nur bei Skalierung
			If Me._GifSizeMode = ImageSizeMode.Zoom OrElse Me._GifSizeMode = ImageSizeMode.Fill Then

				If Me._scalingQualityPreset = GifScalingQualityPreset.PixelArt Then

					g.InterpolationMode = Drawing2D.InterpolationMode.NearestNeighbor
					g.PixelOffsetMode = Drawing2D.PixelOffsetMode.Half
					g.SmoothingMode = Drawing2D.SmoothingMode.None

				Else

					g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
					g.PixelOffsetMode = Drawing2D.PixelOffsetMode.HighQuality
					g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality

				End If

			End If

			' Zeichenfläche festlegen und Bild zeichnen
			Dim imageRectangle As New Rectangle(rectstartpoint, rectstartsize)
			g.DrawImage(Me._Gif, imageRectangle)

			' Eine während des Zeichnens zurückgesetzte Sitzung darf keine alten Messwerte übernehmen.
			If diagnostics IsNot Nothing AndAlso Me._diagnosticsEnabled AndAlso
				Me._diagnosticsCollector Is diagnostics AndAlso diagnostics.SessionVersion = diagnosticsVersion Then
				Dim renderTicks As Int64 = Stopwatch.GetTimestamp() - renderStartTimestamp
				Dim intersectsClip As Boolean = False

				If frameGeneration <> 0 Then

					Dim clippedRectangle As Rectangle = Rectangle.Intersect(imageRectangle, e.ClipRectangle)
					clippedRectangle = Rectangle.Intersect(clippedRectangle, Me.ClientRectangle)
					intersectsClip = clippedRectangle.Width > 0 AndAlso clippedRectangle.Height > 0 AndAlso g.IsVisible(clippedRectangle)

				End If

				diagnostics.RecordDraw(renderTicks, frameGeneration, intersectsClip)

			End If

			Me.CompleteFrameInvalidationPaint(frameInvalidationToken, imageRectangle, e)

		End Sub

		''' <summary>Aktualisiert Zeichenbereich und Diagnostik nach dem Erstellen des Handles.</summary>
		''' <param name="e">Die Ereignisdaten.</param>
		Protected Overrides Sub OnHandleCreated(e As EventArgs)

			Me.ResetFrameInvalidationBounds()
			Me._diagnosticsHandleAvailable = True
			If Me._diagnosticsEnabled Then Me.UpdateDiagnosticsActivity()
			MyBase.OnHandleCreated(e)
			If Me._diagnosticsEnabled Then Me.UpdateDiagnosticsActivity()

		End Sub

		''' <summary>Verwirft den Zeichenbereich und unterbricht die Diagnostik beim Verlust des Handles.</summary>
		''' <param name="e">Die Ereignisdaten.</param>
		Protected Overrides Sub OnHandleDestroyed(e As EventArgs)

			Me.ResetFrameInvalidationBounds()
			Me._diagnosticsHandleAvailable = False
			Me.SuspendDiagnosticsActivity()
			MyBase.OnHandleDestroyed(e)

		End Sub

		''' <summary>Aktualisiert Zeichenbereich und Diagnostik bei geänderter Clientgröße.</summary>
		''' <param name="e">Die Ereignisdaten.</param>
		Protected Overrides Sub OnClientSizeChanged(e As EventArgs)

			Me.ResetFrameInvalidationBounds()
			If Me._diagnosticsEnabled Then Me.UpdateDiagnosticsActivity()
			MyBase.OnClientSizeChanged(e)
			If Me._diagnosticsEnabled Then Me.UpdateDiagnosticsActivity()

		End Sub

		''' <summary>Verwirft den zwischengespeicherten Zeichenbereich bei Positionsänderungen.</summary>
		''' <param name="e">Die Ereignisdaten.</param>
		Protected Overrides Sub OnLocationChanged(e As EventArgs)

			Me.ResetFrameInvalidationBounds()
			MyBase.OnLocationChanged(e)

		End Sub

		''' <summary>Verwirft den zwischengespeicherten Zeichenbereich bei Layoutänderungen.</summary>
		''' <param name="e">Die Layout-Ereignisdaten.</param>
		Protected Overrides Sub OnLayout(e As LayoutEventArgs)

			Me.ResetFrameInvalidationBounds()
			MyBase.OnLayout(e)

		End Sub

		''' <summary>Verwirft den zwischengespeicherten Zeichenbereich bei Änderung der Hintergrundfarbe.</summary>
		''' <param name="e">Die Ereignisdaten.</param>
		Protected Overrides Sub OnBackColorChanged(e As EventArgs)

			Me.ResetFrameInvalidationBounds()
			MyBase.OnBackColorChanged(e)

		End Sub

		''' <summary>Verwirft den zwischengespeicherten Zeichenbereich bei Änderung des Hintergrundbilds.</summary>
		''' <param name="e">Die Ereignisdaten.</param>
		Protected Overrides Sub OnBackgroundImageChanged(e As EventArgs)

			Me.ResetFrameInvalidationBounds()
			MyBase.OnBackgroundImageChanged(e)

		End Sub

		''' <summary>Verwirft den zwischengespeicherten Zeichenbereich bei Änderung des Hintergrundlayouts.</summary>
		''' <param name="e">Die Ereignisdaten.</param>
		Protected Overrides Sub OnBackgroundImageLayoutChanged(e As EventArgs)

			Me.ResetFrameInvalidationBounds()
			MyBase.OnBackgroundImageLayoutChanged(e)

		End Sub

		''' <summary>Verwirft den zwischengespeicherten Zeichenbereich bei Änderung des Innenabstands.</summary>
		''' <param name="e">Die Ereignisdaten.</param>
		Protected Overrides Sub OnPaddingChanged(e As EventArgs)

			Me.ResetFrameInvalidationBounds()
			MyBase.OnPaddingChanged(e)

		End Sub

		''' <summary>Initialisiert das Layout und aktualisiert den Wiedergabezustand.</summary>
		Protected Overloads Overrides Sub InitLayout()

			MyBase.InitLayout()
			' Nach Layout-Initialisierung den korrekten Animationsmodus setzen
			Me.UpdateTimerState()

		End Sub

#End Region

#Region "Enumerationen"

		''' <summary>Legt die Darstellungsqualität für die Skalierung einer GIF-Grafik fest.</summary>
		Public Enum GifScalingQualityPreset

			''' <summary>Glättet Foto-Inhalte mit hochwertiger bikubischer Interpolation.</summary>
			Photo = 0

			''' <summary>Erhält bei Pixel-Art harte Kanten durch Nächster-Nachbar-Interpolation.</summary>
			PixelArt = 1

		End Enum


		''' <summary>Legt fest, wie eine Grafik innerhalb der verfügbaren Clientfläche eines Controls angezeigt wird.</summary>
		Public Enum ImageSizeMode

			''' <summary>Die Grafik wird in Originalgröße oben links angezeigt.</summary>
			Normal = 0

			''' <summary>Die Grafik wird in Originalgröße zentriert angezeigt.</summary>
			CenterImage = 1

			''' <summary>Die Grafik wird unter Berücksichtigung von <see cref="AniGif.ZoomFactor"/> proportional in die Clientfläche eingepasst und zentriert. Bei 100 % ist sie innerhalb dieser Fläche maximal groß.</summary>
			Zoom = 2

			''' <summary>Die Grafik wird proportional skaliert und zentriert, sodass die Clientfläche vollständig gefüllt ist; dabei können Bildränder abgeschnitten werden.</summary>
			Fill = 3

		End Enum


		''' <summary>Legt den aktuellen Wiedergabestatus einer Animation fest.</summary>
		Public Enum PlaybackState

			''' <summary>Die Animation ist gestoppt.</summary>
			Stopped = 0

			''' <summary>Die Animation wird abgespielt.</summary>
			Playing = 1

			''' <summary>Die Animation ist pausiert.</summary>
			Paused = 2

		End Enum

#End Region

#Region "öffentliche EventArgs"

		''' <summary>Enthält die nullbasierten Indizes eines erfolgreichen Framewechsels.</summary>
		Public NotInheritable Class FrameChangedEventArgs

			Inherits EventArgs

			''' <summary>Erstellt Ereignisdaten für einen Framewechsel.</summary>
			''' <param name="previousFrame">Index des vorherigen Frames.</param>
			''' <param name="currentFrame">Index des neuen Frames.</param>
			Public Sub New(previousFrame As Int32, currentFrame As Int32)
				Me.PreviousFrame = previousFrame
				Me.CurrentFrame = currentFrame
			End Sub

			''' <summary>Gibt den Index des vorherigen Frames zurück.</summary>
			Public ReadOnly Property PreviousFrame As Int32

			''' <summary>Gibt den Index des neuen Frames zurück.</summary>
			Public ReadOnly Property CurrentFrame As Int32
		End Class

#End Region

#Region "interne Klassen"

		''' <summary>Sammelt Messwerte einer Diagnostiksitzung auf dem UI-Thread.</summary>
		Private NotInheritable Class DiagnosticsCollector

			''' <summary>Kennzeichnet die laufende Messung aktiver Wiedergabezeit.</summary>
			Private _isActive As Boolean

			''' <summary>Beginn des aktuellen aktiven Messintervalls in Stopwatch-Ticks.</summary>
			Private _activeStartTimestamp As Int64

			''' <summary>Summe abgeschlossener aktiver Messintervalle in Stopwatch-Ticks.</summary>
			Private _activeTicks As Int64
			''' <summary>Fortlaufende Kennung der vorgemerkten Timer-Framegenerationen.</summary>
			Private _frameGeneration As Int64

			''' <summary>Vorgemerkte Framegeneration oder null, wenn kein Frame aussteht.</summary>
			Private _pendingFrameGeneration As Int64

			''' <summary>Version der Messsitzung zum Erkennen zwischenzeitlicher Rücksetzungen.</summary>
			Private _sessionVersion As Int64

			''' <summary>Anzahl erfolgreich gezeichneter Timer-Framegenerationen.</summary>
			Private _renderedFrames As Int64

			''' <summary>Anzahl vor dem Zeichnen durch spätere Timer-Frames ersetzter Frames.</summary>
			Private _droppedFrames As Int64

			''' <summary>Anzahl erfolgreicher GIF-Zeichenaufrufe.</summary>
			Private _renderOperations As Int64

			''' <summary>Gesamtdauer erfolgreicher Zeichenaufrufe in Stopwatch-Ticks.</summary>
			Private _totalRenderTicks As Int64

			''' <summary>Längste Dauer eines erfolgreichen Zeichenaufrufs in Stopwatch-Ticks.</summary>
			Private _maximumRenderTicks As Int64

			''' <summary>Gibt an, ob aktuell aktive Wiedergabezeit gemessen wird.</summary>
			Friend ReadOnly Property IsActive As Boolean
				Get
					Return Me._isActive
				End Get
			End Property

			''' <summary>Gibt die noch nicht gezeichnete Timer-Framegeneration oder null zurück.</summary>
			Friend ReadOnly Property PendingFrameGeneration As Int64
				Get
					Return Me._pendingFrameGeneration
				End Get
			End Property

			''' <summary>Gibt die Version der aktuellen Messsitzung zurück.</summary>
			Friend ReadOnly Property SessionVersion As Int64
				Get
					Return Me._sessionVersion
				End Get
			End Property

			''' <summary>Setzt die Messwerte zurück und beginnt eine neue Messsitzung.</summary>
			Friend Sub Reset()

				Me._sessionVersion += 1
				Me._isActive = False
				Me._activeStartTimestamp = 0
				Me._activeTicks = 0
				Me._pendingFrameGeneration = 0
				Me._renderedFrames = 0
				Me._droppedFrames = 0
				Me._renderOperations = 0
				Me._totalRenderTicks = 0
				Me._maximumRenderTicks = 0

			End Sub

			''' <summary>Beginnt oder beendet die Messung der aktiven Wiedergabezeit.</summary>
			''' <param name="value">Gibt an, ob die Messung aktiv sein soll.</param>
			''' <param name="timestamp">Aktueller Zeitstempel in Stopwatch-Ticks.</param>
			Friend Sub SetActive(value As Boolean, timestamp As Int64)

				If Me._isActive = value Then Return
				If value Then

					Me._activeStartTimestamp = timestamp

				Else

					' Beim Unterbrechen endet das Intervall; ein ausstehender Frame zählt nicht als Drop.
					Me._activeTicks += timestamp - Me._activeStartTimestamp
					Me._pendingFrameGeneration = 0

				End If
				Me._isActive = value

			End Sub

			''' <summary>Merkt eine Timer-Framegeneration zum Zeichnen vor.</summary>
			Friend Sub QueueTimerFrame()

				If Not Me._isActive Then Return
				' Ein ersetzter, noch nicht gezeichneter Timer-Frame zählt als ausgelassen.
				If Me._pendingFrameGeneration <> 0 Then Me._droppedFrames += 1
				Me._frameGeneration += 1
				Me._pendingFrameGeneration = Me._frameGeneration

			End Sub

			''' <summary>Verwirft den vorgemerkten Frame, ohne ihn als ausgelassen zu zählen.</summary>
			Friend Sub CancelPendingFrame()

				Me._pendingFrameGeneration = 0

			End Sub

			''' <summary>Erfasst einen erfolgreichen Zeichenaufruf und gegebenenfalls den vorgemerkten Frame.</summary>
			''' <param name="elapsedTicks">Dauer des Zeichenaufrufs in Stopwatch-Ticks.</param>
			''' <param name="frameGeneration">Beim Beginn des Zeichnens vorgemerkte Framegeneration oder null.</param>
			''' <param name="intersectsClip">Gibt an, ob das Bild den sichtbaren Zeichenbereich schneidet.</param>
			Friend Sub RecordDraw(elapsedTicks As Int64, frameGeneration As Int64, intersectsClip As Boolean)

				Me._renderOperations += 1
				Me._totalRenderTicks += elapsedTicks
				Me._maximumRenderTicks = Math.Max(Me._maximumRenderTicks, elapsedTicks)

				' Nur die weiterhin aktuelle Generation darf als gezeichneter Timer-Frame zählen.
				If Me._isActive AndAlso intersectsClip AndAlso frameGeneration <> 0 AndAlso frameGeneration = Me._pendingFrameGeneration Then

					Me._renderedFrames += 1
					Me._pendingFrameGeneration = 0

				End If

			End Sub

			''' <summary>Erstellt eine Momentaufnahme einschließlich der laufenden aktiven Zeit.</summary>
			''' <param name="isEnabled">Aktueller Aktivierungszustand der Diagnostik.</param>
			''' <param name="timestamp">Aktueller Stopwatch-Zeitstempel, falls die Messung aktiv ist.</param>
			''' <returns>Eine unveränderliche Momentaufnahme der Messwerte.</returns>
			Friend Function CreateSnapshot(isEnabled As Boolean, timestamp As Int64) As AniGifDiagnostics

				Dim activeTicks As Int64 = Me._activeTicks
				If Me._isActive Then activeTicks += timestamp - Me._activeStartTimestamp
				Return New AniGifDiagnostics(isEnabled, activeTicks, Me._renderedFrames, Me._droppedFrames,
			Me._renderOperations, Me._totalRenderTicks, Me._maximumRenderTicks)

			End Function

		End Class

	End Class

	''' <summary>Stellt die Smart-Tag-Aktionen im Windows-Forms-Designer des jeweiligen Zielframeworks bereit.</summary>
	Friend NotInheritable Class AniGifDesigner

		Inherits ControlDesigner

		''' <summary>Zwischengespeicherte Aktionsliste für diese Designerinstanz.</summary>
		Private _actions As DesignerActionListCollection

		''' <summary>Gibt die Aktionen für das vom Designer verwaltete AniGif-Control zurück.</summary>
		Public Overrides ReadOnly Property ActionLists As DesignerActionListCollection
			Get
				If Me._actions Is Nothing Then
					Me._actions = MyBase.ActionLists
					Me._actions.Add(New AniGifActionList(DirectCast(Me.Component, AniGif)))
				End If
				Return Me._actions
			End Get
		End Property

		''' <summary>Leitet Smart-Tag-Einstellungen über den Designer an das AniGif-Control weiter.</summary>
		Private NotInheritable Class AniGifActionList

			Inherits DesignerActionList

			''' <summary>Das vom Smart-Tag bearbeitete Control.</summary>
			Private ReadOnly _control As AniGif

			''' <summary>Erstellt die Aktionsliste für ein AniGif-Control.</summary>
			''' <param name="control">Das im Designer bearbeitete Control.</param>
			Public Sub New(control As AniGif)
				MyBase.New(control)
				Me._control = control
			End Sub

			''' <summary>Legt den automatischen Wiedergabestart fest.</summary>
			Public Property AutoPlay As Boolean
				Get
					Return Me._control.AutoPlay
				End Get
				Set(value As Boolean)
					Me.SetControlProperty(NameOf(AniGif.AutoPlay), value)
				End Set
			End Property

			''' <summary>Wählt zwischen benutzerdefinierter Geschwindigkeit und GIF-Verzögerungen.</summary>
			Public Property CustomDisplaySpeed As Boolean
				Get
					Return Me._control.CustomDisplaySpeed
				End Get
				Set(value As Boolean)
					Me.SetControlProperty(NameOf(AniGif.CustomDisplaySpeed), value)
				End Set
			End Property

			''' <summary>Legt die benutzerdefinierte Bildrate fest.</summary>
			Public Property FramesPerSecond As Decimal
				Get
					Return Me._control.FramesPerSecond
				End Get
				Set(value As Decimal)
					Me.SetControlProperty(NameOf(AniGif.FramesPerSecond), value)
				End Set
			End Property

			''' <summary>Legt den Anzeigemodus der Grafik fest.</summary>
			Public Property GifSizeMode As AniGif.ImageSizeMode
				Get
					Return Me._control.GifSizeMode
				End Get
				Set(value As AniGif.ImageSizeMode)
					Me.SetControlProperty(NameOf(AniGif.GifSizeMode), value)
				End Set
			End Property

			''' <summary>Erstellt die im Smart-Tag angebotenen Einstellmöglichkeiten.</summary>
			''' <returns>Die in Gruppen angeordneten Smart-Tag-Einträge.</returns>
			Public Overrides Function GetSortedActionItems() As DesignerActionItemCollection
				Dim items As New DesignerActionItemCollection From {
				New DesignerActionHeaderItem("Wiedergabe"),
				New DesignerActionPropertyItem(NameOf(AutoPlay), "Automatisch starten", "Wiedergabe", "Startet die Animation automatisch."),
				New DesignerActionPropertyItem(NameOf(CustomDisplaySpeed), "Benutzerdefinierte Geschwindigkeit", "Wiedergabe", "Verwendet die eingestellte Bildrate statt der GIF-Verzögerungen."),
				New DesignerActionPropertyItem(NameOf(FramesPerSecond), "Bilder pro Sekunde", "Wiedergabe", "Legt die benutzerdefinierte Bildrate fest."),
				New DesignerActionHeaderItem("Darstellung"),
				New DesignerActionPropertyItem(NameOf(GifSizeMode), "Anzeigemodus", "Darstellung", "Legt die Skalierung und Ausrichtung fest.")
			}
				Return items
			End Function

			''' <summary>Setzt eine Eigenschaft über ihren Descriptor für Designeränderungen und Serialisierung.</summary>
			''' <param name="name">Name der Control-Eigenschaft.</param>
			''' <param name="value">Neuer Wert für die Eigenschaft.</param>
			Private Sub SetControlProperty(name As String, value As Object)
				Dim descriptor As PropertyDescriptor = TypeDescriptor.GetProperties(Me._control)(name)
				If descriptor Is Nothing Then Throw New InvalidOperationException($"Die Eigenschaft '{name}' wurde nicht gefunden.")
				descriptor.SetValue(Me._control, value)
			End Sub

		End Class

	End Class

#End Region

	Partial Public Class AniGif

#Region "öffentliche Klassen"

		''' <summary>Unveränderliche Momentaufnahme der optionalen AniGif-Diagnostik.</summary>
		''' <remarks>Die Framewerte beschreiben Zeichenaufrufe des Controls und keine bestätigte Bildschirmausgabe.</remarks>
		Public NotInheritable Class AniGifDiagnostics

			''' <summary>Erstellt eine Momentaufnahme aus den gesammelten Rohwerten.</summary>
			''' <param name="isEnabled">Aktivierungszustand der Diagnostik.</param>
			''' <param name="activeTicks">Aktive Wiedergabezeit in Stopwatch-Ticks.</param>
			''' <param name="renderedFrames">Anzahl gezeichneter Timer-Framegenerationen.</param>
			''' <param name="droppedFrames">Anzahl ersetzter, nicht gezeichneter Timer-Frames.</param>
			''' <param name="renderOperations">Anzahl erfolgreicher Zeichenaufrufe.</param>
			''' <param name="totalRenderTicks">Gesamtdauer der Zeichenaufrufe in Stopwatch-Ticks.</param>
			''' <param name="maximumRenderTicks">Längste Zeichendauer in Stopwatch-Ticks.</param>
			Friend Sub New(isEnabled As Boolean, activeTicks As Int64, renderedFrames As Int64,
				droppedFrames As Int64, renderOperations As Int64, totalRenderTicks As Int64,
				maximumRenderTicks As Int64)

				Me.IsEnabled = isEnabled
				Me.RenderedFrames = renderedFrames
				Me.DroppedFrames = droppedFrames
				Me.RenderOperations = renderOperations
				' Stopwatch-Ticks werden für die Momentaufnahme in TimeSpan-Ticks umgerechnet.
				Me.ActiveDuration = TimeSpan.FromTicks(CLng(Math.Round(CDbl(activeTicks) * TimeSpan.TicksPerSecond / Stopwatch.Frequency, MidpointRounding.AwayFromZero)))

				If activeTicks > 0 Then

					Me.ActualFps = CDbl(renderedFrames) * Stopwatch.Frequency / activeTicks

				End If

				If renderOperations > 0 Then

					Me.AverageRenderTimeMs = CDbl(totalRenderTicks) * 1000.0R / Stopwatch.Frequency / renderOperations
					Me.MaxRenderTimeMs = CDbl(maximumRenderTicks) * 1000.0R / Stopwatch.Frequency

				End If

			End Sub

			''' <summary>Gibt an, ob die Diagnostik zum Zeitpunkt der Momentaufnahme aktiviert ist.</summary>
			Public ReadOnly Property IsEnabled As Boolean

			''' <summary>Gibt die kumulierte aktive und zeichnungsfähige Wiedergabezeit zurück.</summary>
			Public ReadOnly Property ActiveDuration As TimeSpan

			''' <summary>Gibt die mittlere Anzahl gezeichneter Timer-Framegenerationen pro aktiver Sekunde zurück. Ohne messbare aktive Zeit ist der Wert <see langword="Nothing"/>.</summary>
			Public ReadOnly Property ActualFps As Double?

			''' <summary>Gibt die Anzahl der mindestens einmal gezeichneten Timer-Framegenerationen zurück.</summary>
			Public ReadOnly Property RenderedFrames As Int64

			''' <summary>Gibt die Anzahl der durch einen späteren Timer-Frame vor dem Zeichnen ersetzten Frames zurück.</summary>
			Public ReadOnly Property DroppedFrames As Int64

			''' <summary>Gibt die Anzahl erfolgreicher GIF-Zeichenaufrufe zurück, einschließlich wiederholter Repaints.</summary>
			Public ReadOnly Property RenderOperations As Int64

			''' <summary>Gibt die mittlere Dauer eines GIF-Zeichenaufrufs in Millisekunden zurück. Ohne erfolgreichen Zeichenaufruf ist der Wert <see langword="Nothing"/>.</summary>
			Public ReadOnly Property AverageRenderTimeMs As Double?

			''' <summary>Gibt die längste Dauer eines GIF-Zeichenaufrufs in Millisekunden zurück. Ohne erfolgreichen Zeichenaufruf ist der Wert <see langword="Nothing"/>.</summary>
			Public ReadOnly Property MaxRenderTimeMs As Double?

		End Class

#End Region

	End Class

End Namespace
