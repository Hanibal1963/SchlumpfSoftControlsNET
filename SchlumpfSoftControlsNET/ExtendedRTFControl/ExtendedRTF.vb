' --------------------------------------------------------------------------------------------------------
' Datei: ExtendedRTF.vb
' Author: Andreas Sauer
' Datum: 06.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Threading
Imports System.Runtime.InteropServices
Imports System.IO
Imports System.Text

Namespace ExtendedRTFControl

	''' <summary>
	''' Erweiterte <see cref="RichTextBox"/> mit bequemen Formatierungs- und
	''' Abfrage-Hilfen für Auswahl und Caret (u.a. Schriftgröße, Stil-Flags,
	''' Vorder-/Hintergrundfarbe, Absatz-Einzüge, Ausrichtung) sowie Batch-Updates
	''' über Redraw-Suppression.
	''' </summary>
	''' <remarks>
	''' <list type="bullet">
	'''  <item>
	'''   <description>Redraw-Suppression zur Verringerung von Flackern und zur Leistungssteigerung via <c>WM_SETREDRAW</c> (siehe <see cref="BeginUpdate"/> /<see cref="EndUpdate"/>).</description>
	'''  </item>
	''' </list>
	''' <list type="bullet">
	'''  <item>
	'''   <description>Mischzustände in der Auswahl werden (soweit implementiert) als <c>Nothing</c> gemeldet (z.B. bei Stil-Flags, Schriftgröße, Einzug).<br/>
	'''  Farbwerte werden an die geerbten RichTextBox-Eigenschaften
	''' delegiert.</description>
	'''  </item>
	''' </list>
	''' <list type="bullet">
	'''  <item>
	'''   <description>Mischzustände werden ohne temporäre Änderungen der Auswahl
	''' ermittelt.</description>
	'''  </item>
	''' </list>
	''' <para><b>Hinweis:</b><br/>
	'''  Transformationen über die gesamte Auswahl erfolgen per Zeichen und können
	''' bei sehr großen Texten zeitintensiv sein;<br/>
	'''  nutzen Sie nach Möglichkeit Batch-Blöcke.</para>
	''' </remarks>
	<Description("Erweiterte RichTextBox mit bequemen Formatierungs- und Abfrage-Hilfen für Auswahl und Caret (u.a. Schriftgröße, Stil-Flags, Vorder-/Hintergrundfarbe, Absatz-Einzüge, Ausrichtung) sowie Batch-Updates über Redraw-Suppression.")>
	<ToolboxItem(True)>
	<ToolboxBitmap(GetType(ExtendedRTF), "ExtendedRTFControl.ExtendedRTF.bmp")>
	Public Class ExtendedRTF

#Region "Variablen"

		''' <summary>Erfasst die Anzahl der noch nicht beendeten, geschachtelten Update-Blöcke.</summary>
		Private _updateNesting As Int32

		''' <summary>Speichert das native Handle, für das die Neuzeichnung unterdrückt wurde.</summary>
		Private _redrawHandle As IntPtr

		''' <summary>Der Erzeugungsthread, auf dem die WinForms- und TOM-Aufrufe stattfinden müssen.</summary>
		Private ReadOnly _ownerThread As Thread = Thread.CurrentThread

		''' <summary>Die native Dokumentreferenz der aktuell geöffneten Undo-Transaktion.</summary>
		Private _undoDocument As ITextDocument

		''' <summary>Der zuletzt geöffnete und noch nicht geschlossene Undo-Scope.</summary>
		Private _currentUndoScope As UndoTransactionScope

		''' <summary>Verhindert erneute Transaktionen während der nativen Handle-Zerstörung.</summary>
		Private _destroyingHandle As Boolean

		''' <summary>Entprellt Änderungen der Auswahl auf dem Erzeugungsthread.</summary>
		Private _selectionStyleTimer As System.Windows.Forms.Timer

		''' <summary>Merkt eine Auswahländerung während eines internen Formatierungsblocks vor.</summary>
		Private _selectionStylePending As Boolean

		''' <summary>Merkt eine tatsächliche Formatierungsänderung im aktuellen Batch vor.</summary>
		Private _formattingChanged As Boolean

#End Region

#Region "Ereignisse"

		''' <summary>Meldet das Ziel eines aktivierten Rich-Edit-Links, ohne es zu öffnen.</summary>
		''' <remarks>Das Ziel stammt aus dem nativen Linkbereich; Anwendungen müssen es vor einer Verwendung selbst prüfen.</remarks>
		Public Event LinkTargetClicked As LinkClickedEventHandler

		''' <summary>Wird nach einer Änderung durch eine eigene Formatierungsoperation des Controls ausgelöst.</summary>
		''' <remarks>Verschachtelte Formatierungsblöcke melden gemeinsam; geerbte APIs und Undo/Redo werden nicht vollständig überwacht.</remarks>
		Public Event FormattingChanged As EventHandler

		''' <summary>Meldet zeitversetzt, dass der wirksame Stil der Auswahl erneut abgefragt werden sollte.</summary>
		''' <remarks>Auswahlwechsel und eigene Formatierungsänderungen werden auf dem UI-Thread zusammengefasst; ein anderer Stil wird nicht garantiert.</remarks>
		Public Event SelectionStyleChanged As EventHandler

#End Region

#Region "Eigenschaften"

		''' <summary>
		''' Liest oder setzt die Schriftgröße der aktuellen Auswahl bzw. am Caret.
		''' </summary>
		''' <remarks>
		''' Bei uneinheitlicher Auswahl wird <see langword="Nothing"/> zurückgegeben. Ohne Auswahl wird die Größe am
		''' Caret gelesen; fehlt dort ein Font, wird der Control-Font verwendet. Das Setzen von <see langword="Nothing"/>
		''' bewirkt keine Änderung; andere Werte werden gegen <c>MIN_FONT_SIZE</c> geprüft.
		''' </remarks>
		''' <value>
		''' <see cref="Single?"/>: Konkreter Wert oder <see langword="Nothing"/> bei Mischzustand.
		''' </value>
		''' <exception cref="ArgumentOutOfRangeException">Die zugewiesene Größe liegt unter <c>MIN_FONT_SIZE</c>.</exception>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public Property SelectionFontSize As Single?
			Get
				If Me.SelectionLength = 0 Then
					Dim f = Me.SelectionFont
					If f Is Nothing Then f = Me.Font
					Return f.Size
				End If
				Dim format = Me.GetSelectionCharacterFormat()
				If (format.Mask And CFM_SIZE) = 0 Then Return Nothing
				Return CSng(format.Height) / 20.0F
			End Get
			Set(value As Single?)
				If Not value.HasValue Then Exit Property
				If value.Value < MIN_FONT_SIZE Then
					Throw New ArgumentOutOfRangeException(NameOf(value), $"Schriftgröße muss mindestens {MIN_FONT_SIZE} sein.")
				End If
				Me.SetSelectionFontSize(value.Value)
			End Set
		End Property

		''' <summary>
		''' Liest oder setzt den Fettdruck der aktuellen Auswahl bzw. am Caret.
		''' </summary>
		''' <remarks>
		''' Bei uneinheitlicher Auswahl wird <see langword="Nothing"/> zurückgegeben. Das Setzen von
		''' <see langword="Nothing"/> bewirkt keine Änderung; andere Werte setzen das Flag für die gesamte Auswahl
		''' beziehungsweise am Caret, ohne die übrigen Stil-Flags zu ändern.
		''' </remarks>
		''' <value>
		''' <see cref="Boolean?"/>: <see langword="True"/> oder <see langword="False"/>, bzw. <see langword="Nothing"/>
		''' bei Mischzustand.
		''' </value>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public Property SelectionBold As Boolean?
			Get
				If Me.SelectionLength = 0 Then
					Dim f = Me.SelectionFont
					If f Is Nothing Then f = Me.Font
					Return f.Bold
				End If
				Return Me.GetUniformFontFlag(FontStyle.Bold)
			End Get
			Set(value As Boolean?)
				If Not value.HasValue Then Exit Property
				Me.ApplyStyleFlag(FontStyle.Bold, value.Value)
			End Set
		End Property

		''' <summary>
		''' Liest oder setzt Kursiv (Italic) der aktuellen Auswahl bzw. am Caret.
		''' </summary>
		''' <remarks>
		''' Bei uneinheitlicher Auswahl wird <see langword="Nothing"/> zurückgegeben. Das Setzen von
		''' <see langword="Nothing"/> bewirkt keine Änderung; andere Werte setzen das Flag für die gesamte Auswahl
		''' beziehungsweise am Caret, ohne die übrigen Stil-Flags zu ändern.
		''' </remarks>
		''' <value>
		''' <see cref="Boolean?"/>: <see langword="True"/> oder <see langword="False"/>, bzw. <see langword="Nothing"/>
		''' bei Mischzustand.
		''' </value>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public Property SelectionItalic As Boolean?
			Get
				If Me.SelectionLength = 0 Then
					Dim f = Me.SelectionFont
					If f Is Nothing Then f = Me.Font
					Return f.Italic
				End If
				Return Me.GetUniformFontFlag(FontStyle.Italic)
			End Get
			Set(value As Boolean?)
				If Not value.HasValue Then Exit Property
				Me.ApplyStyleFlag(FontStyle.Italic, value.Value)
			End Set
		End Property

		''' <summary>
		''' Liest oder setzt Unterstreichung der aktuellen Auswahl bzw. am Caret.
		''' </summary>
		''' <remarks>
		''' Bei uneinheitlicher Auswahl wird <see langword="Nothing"/> zurückgegeben. Das Setzen von
		''' <see langword="Nothing"/> bewirkt keine Änderung; andere Werte setzen das Flag für die gesamte Auswahl
		''' beziehungsweise am Caret, ohne die übrigen Stil-Flags zu ändern.
		''' </remarks>
		''' <value>
		''' <see cref="Boolean?"/>: <see langword="True"/> oder <see langword="False"/>, bzw. <see langword="Nothing"/>
		''' bei Mischzustand.
		''' </value>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public Property SelectionUnderline As Boolean?
			Get
				If Me.SelectionLength = 0 Then
					Dim f = Me.SelectionFont
					If f Is Nothing Then f = Me.Font
					Return f.Underline
				End If
				Return Me.GetUniformFontFlag(FontStyle.Underline)
			End Get
			Set(value As Boolean?)
				If Not value.HasValue Then Exit Property
				Me.ApplyStyleFlag(FontStyle.Underline, value.Value)
			End Set
		End Property

		''' <summary>
		''' Liest oder setzt Durchstreichung der aktuellen Auswahl bzw. am Caret.
		''' </summary>
		''' <remarks>
		''' Bei uneinheitlicher Auswahl wird <see langword="Nothing"/> zurückgegeben. Das Setzen von
		''' <see langword="Nothing"/> bewirkt keine Änderung; andere Werte setzen das Flag für die gesamte Auswahl
		''' beziehungsweise am Caret, ohne die übrigen Stil-Flags zu ändern.
		''' </remarks>
		''' <value>
		''' <see cref="Boolean?"/>: <see langword="True"/> oder <see langword="False"/>, bzw. <see langword="Nothing"/>
		''' bei Mischzustand.
		''' </value>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public Property SelectionStrikeout As Boolean?
			Get
				If Me.SelectionLength = 0 Then
					Dim f = Me.SelectionFont
					If f Is Nothing Then f = Me.Font
					Return f.Strikeout
				End If
				Return Me.GetUniformFontFlag(FontStyle.Strikeout)
			End Get
			Set(value As Boolean?)
				If Not value.HasValue Then Exit Property
				Me.ApplyStyleFlag(FontStyle.Strikeout, value.Value)
			End Set
		End Property

		''' <summary>
		''' Liest oder setzt die aktuelle Vordergrundfarbe (Textfarbe) der Auswahl bzw. am Caret.
		''' </summary>
		''' <remarks>
		''' Delegiert an <see cref="RichTextBox.SelectionColor"/>. Bei unterschiedlichen Farben in der Auswahl
		''' wird <see cref="Color.Empty"/> zurückgegeben, nicht <see langword="Nothing"/>.
		''' </remarks>
		''' <value>
		''' <see cref="Color"/> der Auswahl bzw. am Caret.
		''' </value>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public Property SelectionForeColor As Color
			Get
				Return Me.SelectionColor
			End Get
			Set(value As Color)
				Me.ExecuteBatch(Sub()
									Dim previous = Me.SelectionColor
									Me.SelectionColor = value
									If previous.IsEmpty OrElse previous.ToArgb() <> value.ToArgb() Then Me.MarkFormattingChanged()
								End Sub)
			End Set
		End Property

		''' <summary>
		''' Liest oder setzt die aktuelle Hintergrund-/Highlightfarbe der Auswahl bzw. am Caret.
		''' </summary>
		''' <remarks>
		''' Delegiert an <see cref="RichTextBox.SelectionBackColor"/>; es wird kein eigener Nullable-Mischzustand ermittelt.
		''' </remarks>
		''' <value>
		''' <see cref="Color"/> der Markierung/Hinterlegung.
		''' </value>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public Overloads Property SelectionBackColor As Color
			Get
				Return MyBase.SelectionBackColor
			End Get
			Set(value As Color)
				Me.ExecuteBatch(Sub()
									Dim previous = MyBase.SelectionBackColor
									MyBase.SelectionBackColor = value
									If previous.IsEmpty OrElse previous.ToArgb() <> value.ToArgb() Then Me.MarkFormattingChanged()
								End Sub)
			End Set
		End Property

		''' <summary>
		''' Liest oder setzt den linken Absatz-Einzug (in Pixel) der aktuellen Absatz-/Absatzauswahl bzw. am Caret.
		''' </summary>
		''' <remarks>
		''' Bei uneinheitlicher Auswahl wird <see langword="Nothing"/> zurückgegeben. Das Setzen von
		''' <see langword="Nothing"/> bewirkt keine Änderung. Der Einzug wirkt auf die ausgewählten Absätze
		''' beziehungsweise ohne Auswahl auf den aktuellen Absatz.
		''' </remarks>
		''' <value>
		''' <see cref="Int32"/>: konkreter Einzug oder <see langword="Nothing"/> bei Mischzustand.
		''' </value>
		''' <exception cref="ArgumentOutOfRangeException">Der zugewiesene Einzug ist negativ.</exception>
		<Browsable(False)>
		<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
		Public Property SelectionLeftIndent As Int32?
			Get
				If Me.SelectionLength = 0 Then Return Me.SelectionIndent
				Dim format As New ParagraphFormat With {.Size = Marshal.SizeOf(Of ParagraphFormat)()}
				Dim unused = GetParagraphFormat(Me.Handle, EM_GETPARAFORMAT, IntPtr.Zero, format)
				If (format.Mask And PFM_STARTINDENT) = 0 Then Return Nothing
				Return Me.SelectionIndent
			End Get
			Set(value As Int32?)
				If Not value.HasValue Then Exit Property
				If value.Value < 0 Then Throw New ArgumentOutOfRangeException(NameOf(value), "Einzug darf nicht negativ sein.")
				Me.ExecuteBatch(Sub()
									Dim previous = Me.SelectionLeftIndent
									Me.SelectionIndent = value.Value
									If Not previous.HasValue OrElse previous.Value <> value.Value Then Me.MarkFormattingChanged()
								End Sub)
			End Set
		End Property

#End Region

#Region "Öffentliche Methoden"

		''' <summary>Initialisiert das Steuerelement und seine Designerkomponenten.</summary>
		Public Sub New()
			' Dieser Aufruf ist für den Designer erforderlich.
			Me.InitializeComponent()
			' Fügen Sie Initialisierungen nach dem InitializeComponent()-Aufruf hinzu.
		End Sub

		''' <summary>Ersetzt die Auswahl durch ein natives Linkfeld mit unabhängigem Anzeigetext.</summary>
		''' <param name="displayText">Nicht leerer, einzeiliger Text für die sichtbare Linkbeschriftung.</param>
		''' <param name="target">Absolute URI des Linkziels; sie wird nicht automatisch geöffnet.</param>
		''' <exception cref="ArgumentNullException">Ein Parameter ist Nothing.</exception>
		''' <exception cref="ArgumentException">Der Anzeigetext oder das Linkziel ist ungültig.</exception>
		''' <exception cref="InvalidOperationException">Das Steuerelement ist schreibgeschützt.</exception>
		''' <remarks>Die URI wird kanonisiert und im nativen Feld gespeichert; der bestehende Klartextexport kann die versteckte Feldanweisung enthalten.</remarks>
		Public Sub InsertLink(displayText As String, target As String)
			ArgumentNullException.ThrowIfNull(displayText)
			ArgumentNullException.ThrowIfNull(target)
			Me.EnsureInsertionAllowed()
			If String.IsNullOrWhiteSpace(displayText) OrElse displayText.Any(Function(c) Char.IsControl(c)) Then Throw New ArgumentException("Die Linkbeschriftung muss einzeilig und nicht leer sein.", NameOf(displayText))
			Dim address As Uri = Nothing
			If Not Uri.TryCreate(target, UriKind.Absolute, address) Then Throw New ArgumentException("Das Linkziel muss eine absolute URI sein.", NameOf(target))
			Dim escapedTarget = address.AbsoluteUri.Replace("""", "%22", StringComparison.Ordinal)
			Dim rtf = "{\rtf1\ansi\uc1{\field{\*\fldinst HYPERLINK """ & EscapeRtfText(escapedTarget) & """}{\fldrslt " & EscapeRtfText(displayText) & "}}}"
			Me.SelectedRtf = rtf
		End Sub

		''' <summary>Kodiert Text so, dass er keine RTF-Steuerwörter oder Gruppen erzeugt.</summary>
		''' <param name="text">Zu kodierender Unicode-Text.</param>
		''' <returns>Der RTF-sichere Text.</returns>
		Private Shared Function EscapeRtfText(text As String) As String
			Dim builder As New StringBuilder()
			For Each character In text
				Dim code = AscW(character)
				If character = "\"c OrElse character = "{"c OrElse character = "}"c Then
					Dim unused2 = builder.Append("\"c).Append(character)
				ElseIf code < 32 OrElse code > 126 Then
					If code > Int16.MaxValue Then code -= 65536
					Dim unused1 = builder.Append("\u").Append(code.ToString(Globalization.CultureInfo.InvariantCulture)).Append("?"c)
				Else
					Dim unused = builder.Append(character)
				End If
			Next
			Return builder.ToString()
		End Function

		''' <summary>Liest einen nativen Linkbereich ohne Änderung der UI-Auswahl oder der Undo-Historie.</summary>
		''' <param name="start">Anfang des von Rich Edit gemeldeten Linkziels.</param>
		''' <param name="finish">Exklusives Ende des Linkziels.</param>
		''' <returns>Der Text des nativen Linkbereichs.</returns>
		Private Function ReadNativeLinkTarget(start As Int32, finish As Int32) As String
			Dim document = GetUndoDocument(Me.Handle)
			Try
				Dim range As ITextRange = Nothing
				Marshal.ThrowExceptionForHR(document.Range(start, finish, range))
				If range Is Nothing Then Throw New InvalidOperationException("Der native Linkbereich ist nicht verfügbar.")
				Try
					Dim value As String = Nothing
					Marshal.ThrowExceptionForHR(range.GetText(value))
					Return value
				Finally
					Dim unused = Marshal.ReleaseComObject(range)
				End Try
			Finally
				Dim unused = Marshal.ReleaseComObject(document)
			End Try
		End Function

		''' <summary>Leitet native Linkaktivierungen an das separate Zielereignis weiter.</summary>
		''' <param name="m">Die von WinForms reflektierte Fensternachricht.</param>
		Protected Overrides Sub WndProc(ByRef m As Message)
			Const wmReflectNotify As Int32 = &H204E
			Const enLink As Int32 = &H70B
			Const wmLeftButtonDown As Int32 = &H201
			If m.Msg = wmReflectNotify AndAlso m.LParam <> IntPtr.Zero Then
				Dim header = Marshal.PtrToStructure(Of RichEditNotificationHeader)(m.LParam)
				If header.Code = enLink Then
					Dim notification = Marshal.PtrToStructure(Of RichEditLinkNotification)(m.LParam)
					If notification.Message = wmLeftButtonDown AndAlso notification.Start >= 0 AndAlso notification.Finish > notification.Start Then
						Dim target = Me.ReadNativeLinkTarget(notification.Start, notification.Finish)
						If Not String.IsNullOrEmpty(target) Then RaiseEvent LinkTargetClicked(Me, New LinkClickedEventArgs(target))
					End If
				End If
			End If
			MyBase.WndProc(m)
		End Sub

		''' <summary>Ersetzt die Auswahl durch ein aus Bildbytes dekodiertes und als PNG eingebettetes Bild.</summary>
		''' <param name="imageData">Bilddaten eines von GDI+ unterstützten Formats; die Daten bleiben Eigentum des Aufrufers.</param>
		''' <exception cref="ArgumentNullException">Die Bilddaten sind Nothing.</exception>
		''' <exception cref="ArgumentException">Die Bilddaten sind leer, ungültig oder werden von GDI+ nicht unterstützt.</exception>
		''' <exception cref="InvalidOperationException">Das Steuerelement ist schreibgeschützt.</exception>
		''' <remarks>Das aktuelle Einzelbild wird ohne Zwischenablage eingebettet. Eine Undo-Transaktion wird nicht automatisch begonnen.</remarks>
		Public Sub InsertImage(imageData As Byte())
			ArgumentNullException.ThrowIfNull(imageData)
			Me.EnsureInsertionAllowed()
			If imageData.Length = 0 Then Throw New ArgumentException("Die Bilddaten dürfen nicht leer sein.", NameOf(imageData))
			Dim rtf As String
			Using source As New MemoryStream(imageData, False)
				Using decodedImage = Image.FromStream(source, True, True)
					Using bitmap As New Bitmap(decodedImage.Width, decodedImage.Height)
						Using canvas = Graphics.FromImage(bitmap)
							canvas.DrawImage(decodedImage, 0, 0, decodedImage.Width, decodedImage.Height)
						End Using
						Using encoded As New MemoryStream()
							bitmap.Save(encoded, ImageFormat.Png)
							Dim width = CLng(decodedImage.Width) * 15
							Dim height = CLng(decodedImage.Height) * 15
							rtf = $"{{\rtf1\ansi{{\pict\pngblip\picw{decodedImage.Width}\pich{decodedImage.Height}\picwgoal{width}\pichgoal{height} {Convert.ToHexString(encoded.ToArray())}}}}}"
						End Using
					End Using
				End Using
			End Using
			Me.EnsureInsertionAllowed()
			Me.SelectedRtf = rtf
		End Sub

		''' <summary>Fügt Zeilen mit durch Tabulatoren getrennten Zellen als normalen Text ein.</summary>
		''' <param name="rows">Zeilen und Zellen; weder die Aufzählungen noch einzelne Zellen dürfen Nothing sein.</param>
		''' <exception cref="ArgumentNullException">Die Zeilenaufzählung ist Nothing.</exception>
		''' <exception cref="ArgumentException">Eine Zeile oder Zelle ist Nothing oder enthält ein Nullzeichen.</exception>
		''' <exception cref="InvalidOperationException">Das Steuerelement ist schreibgeschützt.</exception>
		''' <remarks>Tabulatoren und Zeilenumbrüche innerhalb von Zellen werden durch Leerzeichen ersetzt; eine leere Aufzählung ändert die Auswahl nicht.</remarks>
		Public Sub InsertTableLikeText(rows As Collections.Generic.IEnumerable(Of Collections.Generic.IEnumerable(Of String)))
			ArgumentNullException.ThrowIfNull(rows)
			Me.EnsureInsertionAllowed()
			Dim builder As New StringBuilder()
			Dim firstRow = True
			For Each row In rows
				If row Is Nothing Then Throw New ArgumentException("Eine Zeile darf nicht Nothing sein.", NameOf(rows))
				If Not firstRow Then Dim unused2 = builder.Append(vbCrLf)
				firstRow = False
				Dim firstCell = True
				For Each cell In row
					If cell Is Nothing OrElse cell.Contains(ChrW(0)) Then Throw New ArgumentException("Eine Zelle darf nicht Nothing sein oder ein Nullzeichen enthalten.", NameOf(rows))
					If Not firstCell Then Dim unused1 = builder.Append(ChrW(9))
					firstCell = False
					Dim unused = builder.Append(cell.Replace(vbCrLf, " ", StringComparison.Ordinal).Replace(ChrW(13), " "c).Replace(ChrW(10), " "c).Replace(ChrW(9), " "c))
				Next
			Next
			If builder.Length = 0 Then Return
			Me.EnsureInsertionAllowed()
			Me.SelectedText = builder.ToString()
		End Sub

		''' <summary>Prüft vor einer Einfügung den Lebenszyklus und den Schreibschutz des Controls.</summary>
		Private Sub EnsureInsertionAllowed()
			ObjectDisposedException.ThrowIf(Me.IsDisposed OrElse Me.Disposing, Me)
			If Me.ReadOnly Then Throw New InvalidOperationException("Das Steuerelement ist schreibgeschützt.")
		End Sub

		''' <summary>Wendet die gesetzten Attribute einer Stilvorlage auf die Auswahl oder den Caret an.</summary>
		''' <param name="style">Die Stilvorlage; nicht gesetzte Attribute bleiben unverändert.</param>
		''' <exception cref="ArgumentNullException">Die Stilvorlage ist Nothing.</exception>
		''' <exception cref="ArgumentException">Eine Schriftfamilie oder Farbe ist ungültig beziehungsweise nicht verfügbar.</exception>
		''' <exception cref="ArgumentOutOfRangeException">Die Schriftgröße, die Ausrichtung oder der Einzug ist ungültig.</exception>
		''' <remarks>Die Formatierung nutzt einen Redraw-Batch und erzeugt keine Undo-Transaktion. Bei Ausnahmen während der Anwendung erfolgt kein Rollback.</remarks>
		Public Sub ApplyStyle(style As RTFTextStyle)
			ArgumentNullException.ThrowIfNull(style)
			' Eine Momentaufnahme verhindert Änderungen durch reentrante Ereignishandler während der Anwendung.
			Dim snapshot As New RTFTextStyle With {
				.FontFamilyName = style.FontFamilyName, .FontSize = style.FontSize,
				.Bold = style.Bold, .Italic = style.Italic, .Underline = style.Underline, .Strikeout = style.Strikeout,
				.ForeColor = style.ForeColor, .BackColor = style.BackColor,
				.Alignment = style.Alignment, .LeftIndent = style.LeftIndent
			}
			ValidateTextStyle(snapshot)
			Using family = If(snapshot.FontFamilyName Is Nothing, Nothing, New FontFamily(snapshot.FontFamilyName))
				Dim hasFont = family IsNot Nothing OrElse snapshot.FontSize.HasValue OrElse snapshot.Bold.HasValue OrElse snapshot.Italic.HasValue OrElse snapshot.Underline.HasValue OrElse snapshot.Strikeout.HasValue
				Me.ExecuteBatch(Sub()
									If hasFont Then Me.ApplyFontTransformationCore(Function(source) CreateStyledFont(source, family, snapshot))
									If snapshot.ForeColor.HasValue Then Me.SelectionForeColor = snapshot.ForeColor.Value
									If snapshot.BackColor.HasValue Then Me.SelectionBackColor = snapshot.BackColor.Value
									If snapshot.Alignment.HasValue Then Me.SetSelectionAlignment(snapshot.Alignment.Value)
									If snapshot.LeftIndent.HasValue Then Me.SelectionLeftIndent = snapshot.LeftIndent.Value
								End Sub)
			End Using
		End Sub

		''' <summary>Beginnt eine manuelle, verschachtelbare Gruppierung des nativen Undo-Verlaufs.</summary>
		''' <returns>Ein auf dem Erzeugungsthread in umgekehrter Öffnungsreihenfolge freizugebender Bereich.</returns>
		''' <exception cref="ObjectDisposedException">Das Steuerelement wird bereits freigegeben oder wurde freigegeben.</exception>
		''' <exception cref="InvalidOperationException">Der Aufruf erfolgt nicht auf dem STA-Erzeugungsthread, das Handle wird zerstört oder natives Undo ist nicht verfügbar.</exception>
		''' <exception cref="COMException">Die native TOM-Schnittstelle meldet einen Fehler.</exception>
		''' <remarks>Nur der äußerste Bereich beginnt und beendet die native Gruppierung. Eine Ausnahme im Bereich löst keinen automatischen Rollback aus; bei Handle-Zerstörung werden offene Bereiche beendet.</remarks>
		Public Function BeginUndoTransaction() As IDisposable
			Me.EnsureUndoThread()
			ObjectDisposedException.ThrowIf(Me.IsDisposed OrElse Me.Disposing, Me)
			If Me._destroyingHandle Then Throw New InvalidOperationException("Während der Handle-Zerstörung kann keine Undo-Transaktion begonnen werden.")

			If Me._currentUndoScope IsNot Nothing Then
				Dim nestedScope As New UndoTransactionScope(Me, Me._currentUndoScope)
				Me._currentUndoScope = nestedScope
				Return nestedScope
			End If

			' Die Handle-Erzeugung kann Ereignisse auslösen, die ihrerseits eine Transaktion beginnen.
			Dim handle = Me.Handle
			ObjectDisposedException.ThrowIf(Me.IsDisposed OrElse Me.Disposing, Me)
			If Me._destroyingHandle OrElse Not Me.IsHandleCreated OrElse Me.Handle <> handle Then
				Throw New InvalidOperationException("Das Handle wurde während des Transaktionsbeginns geändert.")
			End If
			If Me._currentUndoScope IsNot Nothing Then
				Dim nestedScope As New UndoTransactionScope(Me, Me._currentUndoScope)
				Me._currentUndoScope = nestedScope
				Return nestedScope
			End If

			Dim scope As New UndoTransactionScope(Me, Nothing)
			Dim document = GetUndoDocument(handle)
			Try
				Dim result = document.BeginEditCollection()
				ThrowIfUndoOperationFailed(result, "Die native Undo-Gruppierung konnte nicht gestartet werden.")
			Catch
				Dim unused = Marshal.ReleaseComObject(document)
				Throw
			End Try
			Me._undoDocument = document
			Me._currentUndoScope = scope
			Return scope
		End Function

		''' <summary>Exportiert das vollständige Dokument, ohne die Auswahl zu verändern.</summary>
		''' <param name="format">Das gewünschte Exportformat.</param>
		''' <returns>Der exportierte Inhalt.</returns>
		''' <exception cref="ArgumentOutOfRangeException">Das Exportformat ist unbekannt.</exception>
		''' <exception cref="InvalidOperationException">Der aufrufende Thread ist kein STA-Thread.</exception>
		''' <remarks>HTML und Markdown sind nicht für die Anzeige nicht vertrauenswürdiger Inhalte bereinigt.</remarks>
		Public Function Export(format As RTFExportFormat) As String
			Return RTFExporter.Export(If(Me.Rtf, "{\rtf1\ansi }"), format)
		End Function

		''' <summary>Exportiert das vollständige Dokument als UTF-8-Datei ohne Byte-Reihenfolge-Markierung.</summary>
		''' <param name="format">Das gewünschte Exportformat.</param>
		''' <param name="path">Der Dateipfad; vorhandene Dateien werden überschrieben.</param>
		''' <exception cref="ArgumentNullException">Der Pfad ist <see langword="Nothing"/>.</exception>
		''' <exception cref="ArgumentOutOfRangeException">Das Exportformat ist unbekannt.</exception>
		''' <exception cref="InvalidOperationException">Der aufrufende Thread ist kein STA-Thread.</exception>
		Public Sub ExportToFile(format As RTFExportFormat, path As String)
			RTFExporter.ExportToFile(If(Me.Rtf, "{\rtf1\ansi }"), format, path)
		End Sub

		''' <summary>Lädt RTF oder übernimmt bei Ablehnung durch Rich Edit den unveränderten Eingabetext als Klartext.</summary>
		''' <param name="content">Bereits dekodierter RTF- oder Klartext; darf nicht <see langword="Nothing"/> sein.</param>
		''' <returns><see langword="True"/> bei RTF-Import, sonst <see langword="False"/> für Klartext einschließlich leerer Eingaben.</returns>
		''' <exception cref="ArgumentNullException"><paramref name="content"/> ist <see langword="Nothing"/>.</exception>
		''' <remarks>Das Ergebnis meldet den gewählten Importweg; die geerbte Rtf-Eigenschaft bleibt unverändert.</remarks>
		Public Function LoadRtfOrPlainText(content As String) As Boolean
#If NET6_0_OR_GREATER Then
			ArgumentNullException.ThrowIfNull(content, NameOf(content))
#Else
            If content Is Nothing Then Throw New ArgumentNullException(NameOf(content))
#End If
			If content.Length = 0 Then
				Me.Text = String.Empty
				Return False
			End If

			Using candidate As New RichTextBox()
				Dim handle = candidate.Handle
				Try
					candidate.Rtf = content
				Catch ex As ArgumentException
					Me.Text = content
					Return False
				End Try
				Me.Rtf = candidate.Rtf
			End Using
			Return True
		End Function

		''' <summary>Lädt RTF-Bytes oder dekodiert bei Ablehnung den Inhalt als Klartext.</summary>
		''' <param name="content">Bytes des RTF- oder Klartextdokuments; dürfen nicht <see langword="Nothing"/> sein.</param>
		''' <param name="plainTextEncoding">Explizite Kodierung für den Klartext-Fallback; darf nicht <see langword="Nothing"/> sein.</param>
		''' <returns><see langword="True"/> bei RTF-Import, sonst <see langword="False"/> für Klartext einschließlich leerer Eingaben.</returns>
		''' <exception cref="ArgumentNullException">Ein Parameter ist <see langword="Nothing"/>.</exception>
		''' <exception cref="DecoderFallbackException">Die Bytes sind mit der angegebenen Klartextkodierung nicht dekodierbar.</exception>
		''' <remarks>RTF wird aus den Originalbytes gelesen, damit die im Dokument angegebene Codepage erhalten bleibt.
		''' Eine zur Klartextkodierung passende Byte-Reihenfolge-Markierung wird entfernt; andere Kodierungen werden nicht erraten.</remarks>
		Public Function LoadRtfOrPlainText(content As Byte(), plainTextEncoding As Encoding) As Boolean
#If NET6_0_OR_GREATER Then
			ArgumentNullException.ThrowIfNull(content, NameOf(content))
			ArgumentNullException.ThrowIfNull(plainTextEncoding, NameOf(plainTextEncoding))
#Else
            If content Is Nothing Then Throw New ArgumentNullException(NameOf(content))
            If plainTextEncoding Is Nothing Then Throw New ArgumentNullException(NameOf(plainTextEncoding))
#End If

			If content.Length > 0 Then
				Using candidate As New RichTextBox(), source As New MemoryStream(content, False)
					Dim handle = candidate.Handle
					Dim parsed = True
					Try
						candidate.LoadFile(source, RichTextBoxStreamType.RichText)
					Catch ex As ArgumentException
						parsed = False
					End Try
					If parsed Then
						Me.Rtf = candidate.Rtf
						Return True
					End If
				End Using
			End If

			Dim strictEncoding = DirectCast(plainTextEncoding.Clone(), Encoding)
			strictEncoding.DecoderFallback = DecoderFallback.ExceptionFallback
			Dim preamble = plainTextEncoding.GetPreamble()
			Dim offset = 0
			If preamble.Length > 0 AndAlso content.Length >= preamble.Length Then
				Dim matches = True
				For i = 0 To preamble.Length - 1
					If content(i) <> preamble(i) Then
						matches = False
						Exit For
					End If
				Next
				If matches Then offset = preamble.Length
			End If
			Dim text = strictEncoding.GetString(content, offset, content.Length - offset)
			Me.Text = text
			Return False
		End Function

		''' <summary>Lädt eine RTF-Datei oder übernimmt bei Ablehnung durch Rich Edit den unveränderten Klartext.</summary>
		''' <param name="path">Der Pfad der zu ladenden Datei.</param>
		Public Overloads Sub LoadFile(path As String)
			MyBase.LoadFile(path)
		End Sub

		''' <summary>Speichert das vollständige Dokument als RTF-Datei.</summary>
		''' <param name="path">Der Pfad der zu speichernden Datei.</param>
		Public Overloads Sub SaveFile(path As String)
			MyBase.SaveFile(path)
		End Sub

		''' <summary>Entfernt Formatierungen (Schriftstil, Vorder-/Hintergrundfarbe, Bullet-Aufzählung) vollständig aus aktueller
		''' Auswahl oder – ohne Auswahl – ab der Caret-Position.</summary>
		''' <remarks>
		''' Setzt den Schriftstil auf Regular, Vorder- und Hintergrundfarbe auf die Control-Farben und entfernt die
		''' Bullet-Formatierung der betroffenen Absätze. Als Grundlage dient <see cref="RichTextBox.SelectionFont"/> oder,
		''' falls dieser <see langword="Nothing"/> ist, der Control-Font. Bei keiner Auswahl wird das Format am Caret
		''' zurückgesetzt; Absatz-Einzug und -Ausrichtung werden nicht ausdrücklich geändert.
		''' </remarks>
		Public Sub ClearFormatting()
			Me.ExecuteBatch(Sub()
								Dim baseFont = Me.SelectionFont
								Dim mixedFont = baseFont Is Nothing
								If mixedFont Then baseFont = Me.Font
								Dim forceReset = mixedFont
								If Me.SelectionLength > 0 Then
									Dim format = Me.GetSelectionCharacterFormat()
									Const requiredMask As Int32 = CFM_SIZE Or CFM_FACE Or CFM_CHARSET Or CFM_FONT_STYLES
									forceReset = forceReset OrElse (format.Mask And requiredMask) <> requiredMask
								End If
								Dim resetFont = CreateFont(baseFont, baseFont.Size, FontStyle.Regular, forceReset)
								If resetFont IsNot baseFont Then
									Using resetFont
										Me.SelectionFont = resetFont
										Me.MarkFormattingChanged()
									End Using
								End If
								Me.SelectionForeColor = Me.ForeColor
								Me.SelectionBackColor = Me.BackColor
								Dim bulletChanged = Me.IsParagraphFormatMixed(&H20) OrElse Me.SelectionBullet
								Me.SelectionBullet = False
								If bulletChanged Then Me.MarkFormattingChanged()
							End Sub)
		End Sub

		''' <summary>Setzt die horizontale Ausrichtung der aktuellen Absatz-/Absatzauswahl.</summary>
		''' <remarks> Wirkt absatzweise. Bei keiner Auswahl wird der aktuelle Absatz ausgerichtet.</remarks>
		''' <param name="alignment">Die gewünschte horizontale Ausrichtung.</param>
		Public Sub SetSelectionAlignment(alignment As HorizontalAlignment)
			Me.ExecuteBatch(
				Sub()
					Dim changed = Me.IsParagraphFormatMixed(&H8) OrElse Me.SelectionAlignment <> alignment
					Me.SelectionAlignment = alignment
					If changed Then Me.MarkFormattingChanged()
				End Sub)
		End Sub

		''' <summary>Schaltet Fettdruck für aktuelle Auswahl bzw. Caret um.</summary>
		''' <remarks>
		''' Ein einheitlich gesetztes Flag wird entfernt, ein nicht gesetztes oder gemischtes Flag für alle
		''' ausgewählten Zeichen gesetzt. Andere Stil-Flags bleiben erhalten. Ohne Auswahl wirkt die Änderung am Caret.
		''' Interne temporäre Auswahländerungen können <see cref="RichTextBox.SelectionChanged"/> auslösen.
		''' </remarks>
		Public Sub ToggleBold()
			Me.SelectionBold = Not Me.SelectionBold.GetValueOrDefault(False)
		End Sub

		''' <summary>Schaltet Kursiv für aktuelle Auswahl bzw. Caret um.</summary>
		''' <remarks>
		''' Ein einheitlich gesetztes Flag wird entfernt, ein nicht gesetztes oder gemischtes Flag für alle
		''' ausgewählten Zeichen gesetzt. Andere Stil-Flags bleiben erhalten. Ohne Auswahl wirkt die Änderung am Caret.
		''' Interne temporäre Auswahländerungen können <see cref="RichTextBox.SelectionChanged"/> auslösen.
		''' </remarks>
		Public Sub ToggleItalic()
			Me.SelectionItalic = Not Me.SelectionItalic.GetValueOrDefault(False)
		End Sub

		''' <summary>Schaltet Unterstreichung für aktuelle Auswahl bzw. Caret um.</summary>
		''' <remarks>
		''' Ein einheitlich gesetztes Flag wird entfernt, ein nicht gesetztes oder gemischtes Flag für alle
		''' ausgewählten Zeichen gesetzt. Andere Stil-Flags bleiben erhalten. Ohne Auswahl wirkt die Änderung am Caret.
		''' Interne temporäre Auswahländerungen können <see cref="RichTextBox.SelectionChanged"/> auslösen.
		''' </remarks>
		Public Sub ToggleUnderline()
			Me.SelectionUnderline = Not Me.SelectionUnderline.GetValueOrDefault(False)
		End Sub

		''' <summary>Schaltet Durchstreichung für aktuelle Auswahl bzw. Caret um.</summary>
		''' <remarks>
		''' Ein einheitlich gesetztes Flag wird entfernt, ein nicht gesetztes oder gemischtes Flag für alle
		''' ausgewählten Zeichen gesetzt. Andere Stil-Flags bleiben erhalten. Ohne Auswahl wirkt die Änderung am Caret.
		''' Interne temporäre Auswahländerungen können <see cref="RichTextBox.SelectionChanged"/> auslösen.
		''' </remarks>
		Public Sub ToggleStrikeout()
			Me.SelectionStrikeout = Not Me.SelectionStrikeout.GetValueOrDefault(False)
		End Sub

		''' <summary>Schaltet Bullet-Aufzählung für aktuelle Absatz-/Absatzauswahl um.</summary>
		''' <remarks>
		''' Invertiert den von <see cref="RichTextBox.SelectionBullet"/> gemeldeten Wert und weist ihn den betroffenen
		''' Absätzen zu. Ohne Auswahl wirkt die Änderung am aktuellen Absatz; ein separater Mischzustand wird nicht ermittelt.
		''' </remarks>
		Public Sub ToggleBullet()
			Me.ExecuteBatch(
				Sub()
					Me.SelectionBullet = Not Me.SelectionBullet
					Me.MarkFormattingChanged()
				End Sub)
		End Sub

#End Region

#Region "Interne Methoden"

		''' <summary>Validiert alle Stilwerte vor der ersten Änderung des Dokuments.</summary>
		''' <param name="style">Die zu prüfende Momentaufnahme.</param>
		Private Shared Sub ValidateTextStyle(style As RTFTextStyle)
			If style.FontFamilyName IsNot Nothing AndAlso String.IsNullOrWhiteSpace(style.FontFamilyName) Then Throw New ArgumentException("Die Schriftfamilie darf nicht leer sein.", NameOf(style))
			If style.FontSize.HasValue AndAlso (Not Single.IsFinite(style.FontSize.Value) OrElse style.FontSize.Value < MIN_FONT_SIZE OrElse style.FontSize.Value > 1638.0F) Then Throw New ArgumentOutOfRangeException(NameOf(style), "Die Schriftgröße muss zwischen 8 und 1638 Punkten liegen.")
			If style.LeftIndent.HasValue AndAlso style.LeftIndent.Value < 0 Then Throw New ArgumentOutOfRangeException(NameOf(style), "Der Einzug darf nicht negativ sein.")
			If style.Alignment.HasValue AndAlso Not [Enum].IsDefined(style.Alignment.Value) Then Throw New ArgumentOutOfRangeException(NameOf(style), "Die Ausrichtung ist ungültig.")
			If style.ForeColor.HasValue AndAlso (style.ForeColor.Value.IsEmpty OrElse style.ForeColor.Value.A <> 255) Then Throw New ArgumentException("Die Vordergrundfarbe muss deckend und nicht leer sein.", NameOf(style))
			If style.BackColor.HasValue AndAlso (style.BackColor.Value.IsEmpty OrElse style.BackColor.Value.A <> 255) Then Throw New ArgumentException("Die Hintergrundfarbe muss deckend und nicht leer sein.", NameOf(style))
		End Sub

		''' <summary>Erzeugt bei geänderten Attributen eine Schrift und erhält alle nicht gesetzten Stil-Flags.</summary>
		''' <param name="source">Die bisherige Schrift.</param>
		''' <param name="family">Die validierte gewünschte Familie oder Nothing.</param>
		''' <param name="style">Die zu verwendende Stil-Momentaufnahme.</param>
		''' <returns>Die Ausgangsschrift oder eine neu erzeugte und vom Aufrufer freizugebende Schrift.</returns>
		Private Shared Function CreateStyledFont(source As Font, family As FontFamily, style As RTFTextStyle) As Font
			Dim target = source.Style
			If style.Bold.HasValue Then target = If(style.Bold.Value, target Or FontStyle.Bold, target And Not FontStyle.Bold)
			If style.Italic.HasValue Then target = If(style.Italic.Value, target Or FontStyle.Italic, target And Not FontStyle.Italic)
			If style.Underline.HasValue Then target = If(style.Underline.Value, target Or FontStyle.Underline, target And Not FontStyle.Underline)
			If style.Strikeout.HasValue Then target = If(style.Strikeout.Value, target Or FontStyle.Strikeout, target And Not FontStyle.Strikeout)
			Dim sameFamily = family Is Nothing OrElse String.Equals(source.FontFamily.Name, family.Name, StringComparison.OrdinalIgnoreCase)
			Dim sameSize = Not style.FontSize.HasValue OrElse source.SizeInPoints = style.FontSize.Value
			If sameFamily AndAlso sameSize AndAlso target = source.Style Then Return source
			Dim targetFamily = If(family, source.FontFamily)
			Dim targetSize = If(style.FontSize.HasValue, style.FontSize.GetValueOrDefault(), source.Size)
			Dim unit = If(style.FontSize.HasValue, GraphicsUnit.Point, source.Unit)
			Return New Font(targetFamily, targetSize, target, unit, source.GdiCharSet, source.GdiVerticalFont)
		End Function

		''' <summary>
		''' Liefert ein einheitliches Bool-Stil-Flag für die aktuelle Auswahl oder Nothing bei Mischzustand.
		''' </summary>
		''' <param name="flag">Das abzufragende Stil-Flag.</param>
		''' <returns>Ein einheitliches Bool-Stil-Flag oder Nothing bei Mischzustand.</returns>
		Private Function GetUniformFontFlag(flag As FontStyle) As Boolean?
			Dim format = Me.GetSelectionCharacterFormat()
			Dim mask = CInt(flag)
			If (format.Mask And mask) = 0 Then Return Nothing
			Return (format.Effects And mask) <> 0
		End Function

		''' <summary>Prüft, ob ein Absatzattribut in der Auswahl uneinheitlich ist.</summary>
		''' <param name="mask">Native Maske des abzufragenden Absatzattributs.</param>
		''' <returns>Bei uneinheitlichem Attribut <see langword="True"/>, andernfalls <see langword="False"/>.</returns>
		Private Function IsParagraphFormatMixed(mask As Int32) As Boolean
			Dim format As New ParagraphFormat With {.Size = Marshal.SizeOf(Of ParagraphFormat)()}
			Dim unused = GetParagraphFormat(Me.Handle, EM_GETPARAFORMAT, IntPtr.Zero, format)
			Return (format.Mask And mask) = 0
		End Function

		''' <summary>Ermittelt die einheitlichen Zeichenattribute ohne Änderung der Auswahl.</summary>
		''' <returns>Die temporär gespeicherten nativen Formatierungsattribute.</returns>
		Private Function GetSelectionCharacterFormat() As CharacterFormat
			Dim format As New CharacterFormat With {.Size = Marshal.SizeOf(Of CharacterFormat)()}
			Dim unused = GetCharacterFormat(Me.Handle, EM_GETCHARFORMAT, New IntPtr(SCF_SELECTION), format)
			Return format
		End Function

		''' <summary>
		''' Setzt die Schriftgröße der aktuellen Auswahl oder des Carets.
		''' </summary>
		''' <param name="newSize">Die bereits durch die Eigenschaft validierte Schriftgröße.</param>
		Private Sub SetSelectionFontSize(newSize As Single)
			Dim currentSize = Me.SelectionFontSize
			If currentSize.HasValue AndAlso currentSize.Value = newSize Then Return
			Me.ApplyFontTransformation(
					Function(f)
						Return CreateFont(f, newSize, f.Style)
					End Function)
		End Sub

		''' <summary>
		''' Wendet oder entfernt ein einzelnes FontStyle-Flag auf die aktuelle Auswahl oder den Caret an.
		''' </summary>
		''' <param name="flag">Das FontStyle-Flag, das angewendet oder entfernt werden soll.</param>
		''' <param name="enabled">Gibt an, ob das Flag angewendet (True) oder entfernt (False) werden soll.</param>
		Private Sub ApplyStyleFlag(flag As FontStyle, enabled As Boolean)
			Dim current = If(Me.SelectionLength = 0, CType(Nothing, Boolean?), Me.GetUniformFontFlag(flag))
			If current.HasValue AndAlso current.Value = enabled Then Return
			Me.ApplyFontTransformation(
					Function(f)
						Dim targetStyle = If(enabled, f.Style Or flag, f.Style And Not flag)
						Return CreateFont(f, f.Size, targetStyle)
					End Function)
		End Sub

		''' <summary>Erstellt nur bei einer Änderung der Schriftattribute einen neuen Font.</summary>
		''' <param name="source">Schrift mit den zu erhaltenden Eigenschaften.</param>
		''' <param name="size">Gewünschte Schriftgröße in der Einheit der Ausgangsschrift.</param>
		''' <param name="style">Gewünschter Schriftstil.</param>
		''' <param name="force">Erstellt auch bei gleichen Attributen einen Font für gemischte Auswahlen.</param>
		''' <returns>Den Ausgangsfont oder einen vom Aufrufer freizugebenden neuen Font.</returns>
		Private Shared Function CreateFont(source As Font, size As Single, style As FontStyle, Optional force As Boolean = False) As Font
			If Not force AndAlso source.Size = size AndAlso source.Style = style Then Return source
			Return New Font(source.FontFamily, size, style, source.Unit, source.GdiCharSet, source.GdiVerticalFont)
		End Function

		''' <summary>
		''' Wendet eine Transformation auf den aktuellen Font der Auswahl oder des Carets an.
		''' </summary>
		''' <param name="transform">Eine Funktion, die den aktuellen Font nimmt und einen neuen Font zurückgibt.</param>
		Private Sub ApplyFontTransformation(transform As Func(Of Font, Font))
			Me.ExecuteBatch(Sub() Me.ApplyFontTransformationCore(transform))
		End Sub

		''' <summary>Transformiert die Auswahl innerhalb des bereits gestarteten Batch-Blocks.</summary>
		''' <param name="transform">Erzeugt den gewünschten Font aus dem aktuellen Font.</param>
		Private Sub ApplyFontTransformationCore(transform As Func(Of Font, Font))
			If Me.SelectionLength = 0 Then
				Using selectedFont = Me.SelectionFont
					Dim f = If(selectedFont, Me.Font)
					Dim nf = transform(f)
					If nf Is Nothing OrElse nf Is f Then Return
					Using nf
						Me.SelectionFont = nf
						Me.MarkFormattingChanged()
					End Using
				End Using
				Return
			End If
			Dim start = Me.SelectionStart ' Auswahl: pro Zeichen anwenden (RichTextBox hat kein native Multi-Teil-Transform API auf .NET-Level)
			Dim len = Me.SelectionLength
			Dim cache As New Collections.Generic.Dictionary(Of String, Font)(StringComparer.Ordinal)
			Try
				For i = 0 To len - 1
					Me.[Select](start + i, 1)
					Using selectedFont = Me.SelectionFont
						Dim f = If(selectedFont, Me.Font)
						Dim key = FontCacheKey(f)
						Dim apply As Font = Nothing
						If Not cache.TryGetValue(key, apply) Then
							Dim transformed = transform(f)
							If transformed IsNot f Then apply = transformed
							cache.Add(key, apply)
						End If
						If apply IsNot Nothing Then
							Me.SelectionFont = apply
							Me.MarkFormattingChanged()
						End If
					End Using
				Next
			Finally
				Try
					Me.[Select](start, len)
				Finally
					For Each cachedFont In cache.Values
						If cachedFont IsNot Nothing Then cachedFont.Dispose()
					Next
				End Try
			End Try
		End Sub

		''' <summary>
		''' Erzeugt einen konsistenten Cache-Schlüssel für einen Font basierend auf seinen Eigenschaften.
		''' </summary>
		''' <param name="f">Der Font, für den der Cache-Schlüssel erstellt werden soll.</param>
		''' <returns>Ein String, der den Font eindeutig identifiziert.</returns>
		Private Shared Function FontCacheKey(f As Font) As String
			Return $"{f.FontFamily.Name}|{f.Size}|{CInt(f.Style)}|{CInt(f.Unit)}|{f.GdiCharSet}|{f.GdiVerticalFont}"
		End Function

		''' <summary>Prüft den Erzeugungsthread und das für Rich Edit erforderliche STA-Apartment.</summary>
		Private Sub EnsureUndoThread()
			If Thread.CurrentThread IsNot Me._ownerThread OrElse Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA Then
				Throw New InvalidOperationException("Undo-Transaktionen müssen auf dem STA-Erzeugungsthread des Steuerelements verwendet werden.")
			End If
		End Sub

		''' <summary>Ermittelt das TOM-Dokument und gibt beide nativen Abfragereferenzen zuverlässig frei.</summary>
		''' <param name="handle">Das gültige Handle des Rich-Edit-Steuerelements.</param>
		''' <returns>Eine vom Aufrufer freizugebende verwaltete COM-Referenz.</returns>
		Private Shared Function GetUndoDocument(handle As IntPtr) As ITextDocument
			Dim richEditOle As IntPtr = IntPtr.Zero
			Dim textDocument As IntPtr = IntPtr.Zero
			Try
				Dim messageResult = GetRichEditOle(handle, EM_GETOLEINTERFACE, IntPtr.Zero, richEditOle)
				If messageResult = IntPtr.Zero OrElse richEditOle = IntPtr.Zero Then
					Throw New InvalidOperationException("Die OLE-Schnittstelle des Rich-Edit-Steuerelements ist nicht verfügbar.")
				End If

				Dim interfaceId = GetType(ITextDocument).GUID
				Dim queryResult = Marshal.QueryInterface(richEditOle, interfaceId, textDocument)
				Marshal.ThrowExceptionForHR(queryResult)
				If textDocument = IntPtr.Zero Then Throw New InvalidOperationException("Die TOM-Dokumentschnittstelle ist nicht verfügbar.")
				Return DirectCast(Marshal.GetTypedObjectForIUnknown(textDocument, GetType(ITextDocument)), ITextDocument)
			Finally
				If textDocument <> IntPtr.Zero Then
					Dim unused = Marshal.Release(textDocument)
				End If
				If richEditOle <> IntPtr.Zero Then
					Dim unused = Marshal.Release(richEditOle)
				End If
			End Try
		End Function

		''' <summary>Behandelt native HRESULT-Fehler und positive Rückgabewerte ohne erfolgreiche Gruppierung.</summary>
		''' <param name="result">Das unveränderte HRESULT der TOM-Methode.</param>
		''' <param name="message">Fehlermeldung für einen positiven Rückgabewert.</param>
		Private Shared Sub ThrowIfUndoOperationFailed(result As Int32, message As String)
			If result < 0 Then Marshal.ThrowExceptionForHR(result)
			If result <> 0 Then Throw New InvalidOperationException(message)
		End Sub

		''' <summary>Schließt den aktuellen Scope und beendet bei Bedarf die native Gruppierung.</summary>
		''' <param name="scope">Der zuletzt geöffnete Scope der aktuellen Transaktion.</param>
		Private Sub EndUndoScope(scope As UndoTransactionScope)
			Me.EnsureUndoThread()
			If Me._currentUndoScope IsNot scope Then
				Throw New InvalidOperationException("Undo-Transaktionen müssen in umgekehrter Öffnungsreihenfolge beendet werden.")
			End If
			If scope.Parent IsNot Nothing Then
				Me._currentUndoScope = scope.Parent
				Return
			End If
			Me.CloseUndoTransaction()
		End Sub

		''' <summary>Beendet und invalidiert die aktuelle Transaktion einschließlich aller verschachtelten Scopes.</summary>
		Private Sub CloseUndoTransaction()
			Dim document = Me._undoDocument
			If document Is Nothing Then Return

			' Vor dem COM-Aufruf invalidieren, damit Reentranz keine alte Transaktion wiederverwendet.
			Me._undoDocument = Nothing
			Dim scope = Me._currentUndoScope
			Me._currentUndoScope = Nothing
			While scope IsNot Nothing
				Dim parent = scope.Parent
				scope.Invalidate()
				scope = parent
			End While

			Try
				Dim result = document.EndEditCollection()
				ThrowIfUndoOperationFailed(result, "Die native Undo-Gruppierung konnte nicht beendet werden.")
			Finally
				Dim unused = Marshal.ReleaseComObject(document)
			End Try
		End Sub

		''' <summary>Kapselt einen manuell geöffneten Undo-Bereich und seine Verschachtelung.</summary>
		Private NotInheritable Class UndoTransactionScope
			Implements IDisposable

			''' <summary>Das Control, bis der Bereich beendet oder invalidiert wurde.</summary>
			Private _owner As ExtendedRTF

			''' <summary>Erstellt einen Bereich für das Control und seinen äußeren Bereich.</summary>
			''' <param name="owner">Das zugehörige Steuerelement.</param>
			''' <param name="parent">Der äußere Bereich oder <see langword="Nothing"/>.</param>
			Public Sub New(owner As ExtendedRTF, parent As UndoTransactionScope)
				Me._owner = owner
				Me.Parent = parent
			End Sub

			''' <summary>Liefert den beim Öffnen unmittelbar äußeren Bereich.</summary>
			''' <value>Der äußere Bereich oder <see langword="Nothing"/>.</value>
			Public ReadOnly Property Parent As UndoTransactionScope

			''' <summary>Verhindert nach dem Transaktionsende weitere Zugriffe auf das Control.</summary>
			Public Sub Invalidate()
				Me._owner = Nothing
			End Sub

			''' <summary>Beendet den Bereich auf dem Erzeugungsthread; wiederholte Aufrufe sind wirkungslos.</summary>
			Public Sub Dispose() Implements IDisposable.Dispose
				Dim owner = Me._owner
				If owner Is Nothing Then Return
				owner.EndUndoScope(Me)
				Me._owner = Nothing
			End Sub
		End Class

		''' <summary>Führt eine Formatierung aus und beendet den Batch auch bei Fehlern.</summary>
		''' <param name="operation">Die im Batch auszuführende Formatierung.</param>
		Private Sub ExecuteBatch(operation As Action)
			Me.BeginUpdate()
			Try
				operation()
			Finally
				Me.EndUpdate()
			End Try
		End Sub

		''' <summary>Merkt eine Änderung bis zum Ende des äußersten Formatierungsblocks vor.</summary>
		Private Sub MarkFormattingChanged()
			Me._formattingChanged = True
		End Sub

		''' <summary>Plant die Benachrichtigung für die endgültige Auswahl auf dem UI-Thread.</summary>
		Private Sub ScheduleSelectionStyleChanged()
			If Me.IsDisposed OrElse Me.Disposing OrElse Me._destroyingHandle OrElse Not Me.IsHandleCreated Then Return
			Me._selectionStylePending = True
			If Me._updateNesting > 0 Then Return
			If Me._selectionStyleTimer Is Nothing Then
				Me._selectionStyleTimer = New System.Windows.Forms.Timer With {.Interval = 75}
				AddHandler Me._selectionStyleTimer.Tick, AddressOf Me.SelectionStyleTimerTick
			End If
			Me._selectionStyleTimer.Stop()
			Me._selectionStyleTimer.Start()
		End Sub

		''' <summary>Löst die zusammengefasste Auswahlbenachrichtigung nach der Ruhezeit aus.</summary>
		''' <param name="sender">Der WinForms-Timer.</param>
		''' <param name="e">Die Ereignisdaten des Timers.</param>
		Private Sub SelectionStyleTimerTick(sender As Object, e As EventArgs)
			Dim timer = Me._selectionStyleTimer
			If timer Is Nothing OrElse sender IsNot timer Then Return
			timer.Stop()
			If Me.IsDisposed OrElse Me.Disposing OrElse Me._destroyingHandle OrElse Not Me.IsHandleCreated Then Return
			If Me._updateNesting > 0 Then Return
			If Not Me._selectionStylePending Then Return
			Me._selectionStylePending = False
			RaiseEvent SelectionStyleChanged(Me, EventArgs.Empty)
		End Sub

		''' <summary>Stoppt den Timer und verwirft Benachrichtigungen für das bisherige Handle.</summary>
		Private Sub ReleaseSelectionStyleTimer()
			Me._selectionStylePending = False
			Dim timer = Me._selectionStyleTimer
			Me._selectionStyleTimer = Nothing
			If timer Is Nothing Then Return
			timer.Stop()
			RemoveHandler timer.Tick, AddressOf Me.SelectionStyleTimerTick
			timer.Dispose()
		End Sub

		''' <summary>Behält das geerbte Auswahlereignis bei und plant die separate Stilbenachrichtigung.</summary>
		''' <param name="e">Die Ereignisdaten der Auswahländerung.</param>
		Protected Overrides Sub OnSelectionChanged(e As EventArgs)
			MyBase.OnSelectionChanged(e)
			Me.ScheduleSelectionStyleChanged()
		End Sub

		''' <summary>
		''' Startet einen verschachtelbaren Batch-Block, der das Neuzeichnen des Controls unterdrückt, um Flackern zu
		''' vermeiden und die Leistung zu verbessern. Bei verschachtelten Aufrufen wird das Neuzeichnen erst wieder
		''' aktiviert, wenn alle Blöcke beendet wurden.
		''' </summary>
		Private Sub BeginUpdate()
			If Interlocked.Increment(Me._updateNesting) = 1 Then
				Me.SuppressRedraw()
			End If
		End Sub

		''' <summary>
		''' Beendet einen verschachtelbaren Batch-Block, der das Neuzeichnen des Controls unterdrückt.
		''' </summary>
		Private Sub EndUpdate()
			If Interlocked.Decrement(Me._updateNesting) <> 0 Then Return
			If Me._redrawHandle <> IntPtr.Zero Then
				Dim handle = Me._redrawHandle
				Me._redrawHandle = IntPtr.Zero
				Dim unused = SendMessage(handle, WM_SETREDRAW, True, IntPtr.Zero)
				Me.Invalidate()
				Me.Update()
			End If
			Dim changed = Me._formattingChanged
			Me._formattingChanged = False
			If changed OrElse Me._selectionStylePending Then Me.ScheduleSelectionStyleChanged()
			If changed Then RaiseEvent FormattingChanged(Me, EventArgs.Empty)
		End Sub

		''' <summary>Übernimmt einen laufenden Batch auf ein neu erzeugtes Fensterhandle.</summary>
		''' <param name="e">Die Ereignisdaten der Handle-Erzeugung.</param>
		Protected Overrides Sub OnHandleCreated(e As EventArgs)
			MyBase.OnHandleCreated(e)
			If Me._updateNesting > 0 Then
				Me.SuppressRedraw()
			End If
		End Sub

		''' <summary>Beendet offene Undo-Bereiche und vergisst das zerstörte Handle.</summary>
		''' <param name="e">Die Ereignisdaten der Handle-Zerstörung.</param>
		Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
			Me._destroyingHandle = True
			Try
				Me.ReleaseSelectionStyleTimer()
				Try
					Me.CloseUndoTransaction()
				Finally
					Me._redrawHandle = IntPtr.Zero
					MyBase.OnHandleDestroyed(e)
				End Try
			Finally
				Me._destroyingHandle = False
			End Try
		End Sub

		''' <summary>Unterdrückt Redraw nur für sichtbare Controls, da WM_SETREDRAW deren Sichtbarkeit verändert.</summary>
		Private Sub SuppressRedraw()
			If Me.IsHandleCreated AndAlso Me.Visible Then
				Me._redrawHandle = Me.Handle
				Dim unused = SendMessage(Me._redrawHandle, WM_SETREDRAW, False, IntPtr.Zero)
			End If
		End Sub

#End Region

	End Class

End Namespace
