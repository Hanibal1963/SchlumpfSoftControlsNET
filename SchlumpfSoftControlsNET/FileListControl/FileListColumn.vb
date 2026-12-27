' --------------------------------------------------------------------------------------------------------
' Datei: FileListColumn.vb
' Author: Andreas Sauer
' Datum: 29.04.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Windows.Forms

Namespace FileListControl

	''' <summary>Beschreibt eine vom <see cref="FileList"/>-Steuerelement verwaltete Spalte.</summary>
	''' <remarks>Änderungen an der Konfiguration erfolgen über das zugehörige Steuerelement.</remarks>
	Public NotInheritable Class FileListColumn

		''' <summary>Ruft den eindeutigen, unveränderlichen Schlüssel der Spalte ab.</summary>
		Public ReadOnly Property Key As String

		''' <summary>Ruft einen Wert ab, der angibt, ob es sich um eine benutzerdefinierte Spalte handelt.</summary>
		Public ReadOnly Property IsCustom As Boolean

		''' <summary>Ruft den Anzeigetext der Spaltenüberschrift ab.</summary>
		Public Property HeaderText As String
			Get
				Return Me.Header.Text
			End Get
			Friend Set(value As String)
				Me.Header.Text = value
			End Set
		End Property

		''' <summary>Ruft die zuletzt bekannte sichtbare Breite der Spalte in Pixeln ab oder legt sie fest.</summary>
		''' <remarks>Bei ausgeblendeten Spalten enthält dieser Wert die Breite, die bei erneutem Einblenden wiederhergestellt wird.</remarks>
		Public Property Width As Int32
			Get
				Return If(Me.Visible, Me.Header.Width, Me._width)
			End Get
			Friend Set(value As Int32)
				Me._width = value
				If Me.Visible Then Me.Header.Width = value
			End Set
		End Property

		''' <summary>Ruft ab, ob die Spalte aktuell sichtbar ist, oder legt dies fest.</summary>
		Public Property Visible As Boolean
			Get
				Return Me._visible
			End Get
			Friend Set(value As Boolean)
				If Me._visible = value Then Return
				If Not value Then Me._width = Me.Header.Width
				Me._visible = value
				Me.Header.Width = If(value, Me._width, 0)
			End Set
		End Property

		''' <summary>Bewahrt die Breite ausgeblendeter Spalten auf.</summary>
		Private _width As Int32

		''' <summary>Kennzeichnet die gewollte Sichtbarkeit unabhängig von der aktuellen Fensterbreite.</summary>
		Private _visible As Boolean

		''' <summary>Ermittelt bei benutzerdefinierten Spalten den Anzeigewert eines Dateisystemeintrags.</summary>
		Friend ReadOnly Property ValueProvider As Func(Of System.IO.FileSystemInfo, String)

		''' <summary>Ruft das zugehörige <see cref="ColumnHeader"/>-Objekt ab oder legt es fest.</summary>
		Friend Property Header As ColumnHeader

		''' <summary>Initialisiert eine neue Spaltenbeschreibung.</summary>
		''' <param name="key">Der eindeutige Schlüssel der Spalte.</param>
		''' <param name="isCustom">True, wenn es sich um eine benutzerdefinierte Spalte handelt.</param>
		''' <param name="header">Der zugehörige Spaltenkopf.</param>
		''' <param name="valueProvider">Der Wert-Callback für benutzerdefinierte Spalten, andernfalls Nothing.</param>
		Friend Sub New(key As String, isCustom As Boolean, header As ColumnHeader, valueProvider As Func(Of System.IO.FileSystemInfo, String))
			Me.Key = key
			Me.IsCustom = isCustom
			Me.Header = header
			Me._width = header.Width
			Me._visible = True
			Me.ValueProvider = valueProvider
		End Sub

	End Class

End Namespace
