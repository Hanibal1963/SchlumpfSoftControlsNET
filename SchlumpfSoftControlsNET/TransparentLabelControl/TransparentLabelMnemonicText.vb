' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelMnemonicText.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections.Generic
Imports System.Text

Namespace TransparentLabelControl

    ''' <summary>Bildet den Klartext mit optionalen Mnemonic-Markierungen auf sichtbare UTF-16-Positionen ab.</summary>
    Friend NotInheritable Class TransparentLabelMnemonicText

        ''' <summary>Ordnet jeder Grenze des ursprünglichen Texts die entsprechende sichtbare Textgrenze zu.</summary>
        Private ReadOnly _positions As Int32()

        ''' <summary>Speichert die sichtbaren Positionen der Tastaturkürzel.</summary>
        Private ReadOnly _mnemonics As New List(Of Int32)

        ''' <summary>Erstellt die Abbildung für den vollständigen Text über Segmentgrenzen hinweg.</summary>
        ''' <param name="text">Der vollständige ursprüngliche Text.</param>
        ''' <param name="useMnemonic">Gibt an, ob kaufmännische Und-Zeichen als Markierungen verarbeitet werden.</param>
        Friend Sub New(text As String, useMnemonic As Boolean)
            ArgumentNullException.ThrowIfNull(text)
            Me._positions = New Int32(text.Length) {}
            Dim builder As New StringBuilder(text.Length)
            Dim index As Int32 = 0
            While index < text.Length
                Me._positions(index) = builder.Length
                If useMnemonic AndAlso text(index) = "&"c AndAlso index + 1 < text.Length Then
                    index += 1
                    Me._positions(index) = builder.Length
                    If text(index) <> "&"c Then Me._mnemonics.Add(builder.Length)
                End If
                Dim appended As StringBuilder = builder.Append(text(index))
                index += 1
            End While
            Me._positions(text.Length) = builder.Length
            Me.Text = builder.ToString()
        End Sub

        ''' <summary>Der sichtbare Text ohne aktive Mnemonic-Markierungen.</summary>
        Friend ReadOnly Text As String

        ''' <summary>Die sichtbaren UTF-16-Positionen der Tastaturkürzel.</summary>
        Friend ReadOnly Property Mnemonics As IReadOnlyList(Of Int32)
            Get
                Return Me._mnemonics
            End Get
        End Property

        ''' <summary>Ermittelt die sichtbare Position einer ursprünglichen UTF-16-Textgrenze.</summary>
        ''' <param name="position">Die ursprüngliche Textgrenze.</param>
        ''' <returns>Die entsprechende Textgrenze nach Verarbeitung der Markierungen.</returns>
        Friend Function MapPosition(position As Int32) As Int32
            Return Me._positions(position)
        End Function

    End Class

End Namespace
