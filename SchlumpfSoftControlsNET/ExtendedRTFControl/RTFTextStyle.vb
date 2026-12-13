' --------------------------------------------------------------------------------------------------------
' Datei: RTFTextStyle.vb
' Author: Andreas Sauer
' Datum: 13.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing
Imports System.Windows.Forms

Namespace ExtendedRTFControl

	''' <summary>Beschreibt optionale Zeichen- und Absatzattribute für die Anwendung auf eine Auswahl oder den Caret.</summary>
	''' <remarks>Nicht gesetzte Eigenschaften erhalten den bisherigen Wert. Die Validierung erfolgt beim Anwenden auf ExtendedRTF.</remarks>
	Public NotInheritable Class RTFTextStyle

		''' <summary>Ruft den Namen der installierten Schriftfamilie ab oder legt ihn fest; Nothing erhält die bestehende Familie.</summary>
		Public Property FontFamilyName As String

		''' <summary>Ruft die Schriftgröße in Punkten ab oder legt sie fest; Nothing erhält die bestehende Größe.</summary>
		Public Property FontSize As Single?

		''' <summary>Ruft das optionale Fettdruck-Flag ab oder legt es fest.</summary>
		Public Property Bold As Boolean?

		''' <summary>Ruft das optionale Kursiv-Flag ab oder legt es fest.</summary>
		Public Property Italic As Boolean?

		''' <summary>Ruft das optionale Unterstreichungs-Flag ab oder legt es fest.</summary>
		Public Property Underline As Boolean?

		''' <summary>Ruft das optionale Durchstreichungs-Flag ab oder legt es fest.</summary>
		Public Property Strikeout As Boolean?

		''' <summary>Ruft die optionale Vordergrundfarbe ab oder legt sie fest.</summary>
		Public Property ForeColor As Color?

		''' <summary>Ruft die optionale Hintergrundfarbe ab oder legt sie fest.</summary>
		Public Property BackColor As Color?

		''' <summary>Ruft die optionale horizontale Absatzausrichtung ab oder legt sie fest.</summary>
		Public Property Alignment As HorizontalAlignment?

		''' <summary>Ruft den optionalen linken Absatzeinzug in Pixeln ab oder legt ihn fest.</summary>
		Public Property LeftIndent As Int32?

		''' <summary>Erzeugt eine neue Vorlage für eine fette Überschrift mit 16 Punkt.</summary>
		''' <returns>Ein unabhängiges, veränderbares Stilobjekt.</returns>
		Public Shared Function CreateHeading() As RTFTextStyle
			Return New RTFTextStyle With {.FontSize = 16.0F, .Bold = True}
		End Function

		''' <summary>Erzeugt eine neue Code-Vorlage mit der Schriftfamilie Consolas.</summary>
		''' <returns>Ein unabhängiges, veränderbares Stilobjekt.</returns>
		Public Shared Function CreateCode() As RTFTextStyle
			Return New RTFTextStyle With {.FontFamilyName = "Consolas"}
		End Function

		''' <summary>Erzeugt eine neue kursiv formatierte Notizvorlage.</summary>
		''' <returns>Ein unabhängiges, veränderbares Stilobjekt.</returns>
		Public Shared Function CreateNote() As RTFTextStyle
			Return New RTFTextStyle With {.Italic = True}
		End Function

	End Class

End Namespace
