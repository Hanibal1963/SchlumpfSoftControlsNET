' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelColorRange.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing

Namespace TransparentLabelControl

    ''' <summary>Beschreibt eine Vordergrundfarbe für einen Bereich des unveränderlichen Layouttexts.</summary>
    Friend Structure TransparentLabelColorRange

        ''' <summary>Initialisiert einen Farbbereich in UTF-16-Codeeinheiten.</summary>
        ''' <param name="start">Nullbasierter Anfang des Bereichs.</param>
        ''' <param name="length">Länge des Bereichs.</param>
        ''' <param name="color">Die Vordergrundfarbe oder Color.Empty für die Standardfarbe.</param>
        Friend Sub New(start As Int32, length As Int32, color As Color)
            Me.Start = start
            Me.Length = length
            Me.Color = color
        End Sub

        ''' <summary>Nullbasierter Anfang des Bereichs in UTF-16-Codeeinheiten.</summary>
        Friend ReadOnly Start As Int32

        ''' <summary>Länge des Bereichs in UTF-16-Codeeinheiten.</summary>
        Friend ReadOnly Length As Int32

        ''' <summary>Die Vordergrundfarbe oder Color.Empty für die Standardfarbe.</summary>
        Friend ReadOnly Color As Color

    End Structure

End Namespace
