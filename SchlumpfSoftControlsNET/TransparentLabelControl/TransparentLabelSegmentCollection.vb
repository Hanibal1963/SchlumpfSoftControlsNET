' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSegmentCollection.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections.ObjectModel

Namespace TransparentLabelControl

    ''' <summary>Verwaltet die geordneten Textsegmente eines TransparentLabel.</summary>
    Public NotInheritable Class TransparentLabelSegmentCollection

        Inherits Collection(Of TransparentLabelSegment)

        ''' <summary>Benachrichtigt das zugehörige Control über Änderungen an der Sammlung oder ihren Segmenten.</summary>
        Private ReadOnly _changed As Action

        ''' <summary>Erstellt eine Sammlung für das zugehörige Control.</summary>
        ''' <param name="changed">Benachrichtigung nach einer Änderung.</param>
        Friend Sub New(changed As Action)
            ArgumentNullException.ThrowIfNull(changed)
            Me._changed = changed
        End Sub

        ''' <summary>Fügt ein Segment ein und verfolgt dessen Änderungen.</summary>
        ''' <param name="index">Position des Segments.</param>
        ''' <param name="item">Einzufügendes Segment.</param>
        ''' <exception cref="ArgumentNullException">Das Segment ist Nothing.</exception>
        Protected Overrides Sub InsertItem(index As Int32, item As TransparentLabelSegment)
            ArgumentNullException.ThrowIfNull(item)
            Dim alreadyPresent As Boolean = Me.Contains(item)
            MyBase.InsertItem(index, item)
            If Not alreadyPresent Then AddHandler item.Changed, AddressOf Me.SegmentChanged
            Me._changed()
        End Sub

        ''' <summary>Ersetzt ein Segment und passt die Änderungsüberwachung an.</summary>
        ''' <param name="index">Position des zu ersetzenden Segments.</param>
        ''' <param name="item">Neues Segment.</param>
        ''' <exception cref="ArgumentNullException">Das Segment ist Nothing.</exception>
        Protected Overrides Sub SetItem(index As Int32, item As TransparentLabelSegment)
            ArgumentNullException.ThrowIfNull(item)
            Dim previous As TransparentLabelSegment = Me(index)
            Dim alreadyPresent As Boolean = Me.Contains(item)
            MyBase.SetItem(index, item)
            If Not Me.Contains(previous) Then RemoveHandler previous.Changed, AddressOf Me.SegmentChanged
            If Not alreadyPresent Then AddHandler item.Changed, AddressOf Me.SegmentChanged
            Me._changed()
        End Sub

        ''' <summary>Entfernt ein Segment und beendet bei Bedarf dessen Überwachung.</summary>
        ''' <param name="index">Position des zu entfernenden Segments.</param>
        Protected Overrides Sub RemoveItem(index As Int32)
            Dim previous As TransparentLabelSegment = Me(index)
            MyBase.RemoveItem(index)
            If Not Me.Contains(previous) Then RemoveHandler previous.Changed, AddressOf Me.SegmentChanged
            Me._changed()
        End Sub

        ''' <summary>Entfernt alle Segmente und deren Änderungsüberwachung.</summary>
        Protected Overrides Sub ClearItems()
            If Me.Count = 0 Then Return
            For Each item As TransparentLabelSegment In Me
                RemoveHandler item.Changed, AddressOf Me.SegmentChanged
            Next
            MyBase.ClearItems()
            Me._changed()
        End Sub

        ''' <summary>Leitet Änderungen eines enthaltenen Segments an das Control weiter.</summary>
        ''' <param name="sender">Das geänderte Segment.</param>
        ''' <param name="e">Ereignisdaten der Segmentänderung.</param>
        Private Sub SegmentChanged(sender As Object, e As EventArgs)
            Me._changed()
        End Sub

    End Class

End Namespace