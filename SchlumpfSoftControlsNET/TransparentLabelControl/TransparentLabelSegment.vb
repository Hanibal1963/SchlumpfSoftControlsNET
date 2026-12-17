' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSegment.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Drawing

Namespace TransparentLabelControl

    ''' <summary>Beschreibt einen Textlauf mit optionalem Schriftschnitt und optionaler Vordergrundfarbe.</summary>
    <TypeConverter(GetType(ExpandableObjectConverter))>
    Public NotInheritable Class TransparentLabelSegment

        ''' <summary>Speichert den Text des Segments.</summary>
        Private _text As String = String.Empty

        ''' <summary>Speichert den optionalen Schriftschnitt.</summary>
        Private _style As FontStyle?

        ''' <summary>Speichert die optionale Vordergrundfarbe.</summary>
        Private _foreColor As Color = Color.Empty

        ''' <summary>Benachrichtigt Sammlungen über Änderungen an diesem Segment.</summary>
        Friend Event Changed As EventHandler

		''' <summary>Erstellt ein leeres Segment ohne eigene Formatierung.</summary>
		Public Sub New()
		End Sub

		''' <summary>Ruft den Textlauf ab oder legt ihn fest; Nothing wird als leerer Text behandelt.</summary>
		''' <value>Der Textlauf; standardmäßig eine leere Zeichenfolge.</value>
		<DefaultValue("")>
        Public Property Text As String
            Get
                Return Me._text
            End Get
            Set(value As String)
                Dim newValue As String = If(value, String.Empty)
                If String.Equals(Me._text, newValue, StringComparison.Ordinal) Then Return
                Me._text = newValue
                RaiseEvent Changed(Me, EventArgs.Empty)
            End Set
        End Property

		''' <summary>Ruft den optionalen Schriftschnitt ab oder legt ihn fest.</summary>
		''' <value>Der Schriftschnitt oder Nothing für den Schriftschnitt des Controls.</value>
		<DefaultValue(CType(Nothing, Object))>
		Public Property Style As FontStyle?
			Get
				Return Me._style
			End Get
			Set(value As FontStyle?)
				If Nullable.Equals(Me._style, value) Then Return
				Me._style = value
				RaiseEvent Changed(Me, EventArgs.Empty)
			End Set
		End Property

		''' <summary>Ruft die optionale Vordergrundfarbe ab oder legt sie fest.</summary>
		''' <value>Die Vordergrundfarbe oder Color.Empty für die Vordergrundfarbe des Controls.</value>
		<DefaultValue(GetType(Color), "Empty")>
        Public Property ForeColor As Color
            Get
                Return Me._foreColor
            End Get
            Set(value As Color)
                If Me._foreColor = value Then Return
                Me._foreColor = value
                RaiseEvent Changed(Me, EventArgs.Empty)
            End Set
        End Property

    End Class

End Namespace