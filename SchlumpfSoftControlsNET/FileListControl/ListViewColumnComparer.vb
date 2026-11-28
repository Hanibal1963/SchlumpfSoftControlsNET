' --------------------------------------------------------------------------------------------------------
' Datei: ListViewColumnComparer.vb
' Author: Andreas Sauer
' Datum: 30.04.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Windows.Forms

Namespace FileListControl

    ''' <summary>
    ''' Vergleicht Dateieinträge anhand ihrer typisierten Werte in beiden ListView-Modi.
    ''' </summary>
    Friend NotInheritable Class ListViewColumnComparer

        Implements IComparer
        Implements IComparer(Of FileList.FileEntry)

#Region "Variablen"

        ''' <summary>
        ''' Index der für den Vergleich verwendeten Spalte.
        ''' </summary>
        Private ReadOnly _column As Int32

        ''' <summary>
        ''' Gibt an, ob auf- oder absteigend sortiert wird.
        ''' </summary>
        Private ReadOnly _order As SortOrder

#End Region

#Region "Öffentliche Methoden"

        ''' <summary>
        ''' Initialisiert einen neuen Comparer mit Zielspalte und Sortierreihenfolge.
        ''' </summary>
        ''' <param name="column">Der Spaltenindex, nach dem verglichen werden soll.</param>
        ''' <param name="order">Die gewünschte Sortierreihenfolge.</param>
        Public Sub New(column As Int32, order As SortOrder)

            Me._column = column
            Me._order = order

        End Sub

        ''' <summary>
        ''' Vergleicht zwei Listeneinträge für den Sortiervorgang der ListView.
        ''' </summary>
        ''' <param name="x">Erstes Vergleichsobjekt (erwartet: <see cref="ListViewItem"/>).</param>
        ''' <param name="y">Zweites Vergleichsobjekt (erwartet: <see cref="ListViewItem"/>).</param>
        ''' <returns>
        ''' Kleiner 0, wenn <paramref name="x"/> vor <paramref name="y"/> sortiert wird;
        ''' größer 0 im umgekehrten Fall; 0 bei Gleichheit.
        ''' Gleichwertige Einträge werden aufsteigend nach Namen sortiert.
        ''' </returns>
        Public Function Compare(x As Object, y As Object) As Int32 Implements IComparer.Compare

            Dim leftItem As ListViewItem = DirectCast(x, ListViewItem)
            Dim rightItem As ListViewItem = DirectCast(y, ListViewItem)
            Return Me.Compare(DirectCast(leftItem.Tag, FileList.FileEntry), DirectCast(rightItem.Tag, FileList.FileEntry))

        End Function

        ''' <summary>Vergleicht die ursprünglichen Werte und löst Gleichstände anhand des Namens auf.</summary>
        ''' <param name="left">Der erste Dateneintrag.</param>
        ''' <param name="right">Der zweite Dateneintrag.</param>
        ''' <returns>Das Vergleichsergebnis für die aktuelle Spalte und Reihenfolge.</returns>
        Public Function Compare(left As FileList.FileEntry, right As FileList.FileEntry) As Int32 Implements IComparer(Of FileList.FileEntry).Compare

            Dim result As Int32
            Select Case Me._column
                Case 2
                    ' Unbekannte Größen bleiben unabhängig von der Sortierrichtung am Ende.
                    If left.Size.HasValue <> right.Size.HasValue Then Return If(left.Size.HasValue, -1, 1)
                    result = If(left.Size.HasValue, left.Size.GetValueOrDefault().CompareTo(right.Size.GetValueOrDefault()), 0)
                Case 3
                    result = left.Created.CompareTo(right.Created)
                Case 4
                    result = left.LastAccess.CompareTo(right.LastAccess)
                Case 5
                    result = left.LastWrite.CompareTo(right.LastWrite)
                Case Else
                    result = StringComparer.CurrentCultureIgnoreCase.Compare(left.Texts(Me._column), right.Texts(Me._column))
            End Select

            If result <> 0 Then Return If(Me._order = SortOrder.Descending, -result, result)
            result = StringComparer.CurrentCultureIgnoreCase.Compare(left.Texts(0), right.Texts(0))
            If result <> 0 Then Return result
            Return StringComparer.Ordinal.Compare(left.Texts(0), right.Texts(0))

        End Function

#End Region

    End Class

End Namespace

