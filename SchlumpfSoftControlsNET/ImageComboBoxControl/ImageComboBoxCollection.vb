' --------------------------------------------------------------------------------------------------------
' Datei: ImageComboBoxCollection.vb
' Author: Andreas Sauer
' Datum: 05.07.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Windows.Forms

Namespace ImageComboBoxControl

    ''' <summary>
    ''' Stellt eine Kollektion von <see cref="ImageComboBoxItem"/>-Elementen bereit.
    ''' </summary>
    ''' <typeparam name="TComboBoxItem">
    ''' Der Typ der verwalteten ComboBox-Elemente.
    ''' </typeparam>
    Public Class ImageComboBoxCollection(Of TComboBoxItem As ImageComboBoxItem)

        Inherits CollectionBase

        Implements IList(Of TComboBoxItem)
        Implements IReadOnlyList(Of TComboBoxItem)

        Private _itemsBase As ComboBox.ObjectCollection

        ''' <summary>Prüft bei einem Control die weiterhin gültige Zuordnung seiner Basissammlung.</summary>
        Friend Property ValidateBinding As Action

        ''' <summary>Informiert das Control unmittelbar über erfolgreiche Sammlungsänderungen, auch innerhalb von BeginUpdate.</summary>
        Friend Property CollectionChanged As Action

        ''' <summary>Verhindert Änderungen während Synchronisierung und Benachrichtigung.</summary>
        Private _synchronizing As Boolean

        ''' <summary>Merkt eine fehlgeschlagene Wiederherstellung bis zur erneuten Zuweisung.</summary>
        Private _inconsistent As Boolean

        ''' <summary>Enthält den Zustand vor der aktuellen CollectionBase-Änderung.</summary>
        Private _beforeChange As Object()

        ''' <summary>Erfasst verschachtelte Abschnitte mit gebündelter Benachrichtigung.</summary>
        Private _updateDepth As Integer

        ''' <summary>Merkt eine Änderung bis zum Ende des äußersten Abschnitts.</summary>
        Private _updatePending As Boolean

        ''' <summary>
        ''' Tritt auf, wenn sich die Elemente der Kollektion geändert haben.
        ''' </summary>
        Public Event UpdateItems As EventHandler

        ''' <summary>Beginnt einen verschachtelbaren Abschnitt mit gebündelter Benachrichtigung; Änderungen werden sofort übernommen.</summary>
        ''' <exception cref="InvalidOperationException">Die Sammlung ist inkonsistent, wird synchronisiert oder die Verschachtelung ist ausgeschöpft.</exception>
        Public Sub BeginUpdate()
            Me.EnsureConsistent()
            Me._updateDepth = CheckedIncrement(Me._updateDepth)
        End Sub

        ''' <summary>Beendet einen Abschnitt und meldet Änderungen beim äußersten Abschluss einmalig. Bei einem Ereignisfehler bleiben die Änderungen bestehen.</summary>
        ''' <exception cref="InvalidOperationException">Es wurde kein entsprechender Abschnitt begonnen oder die Sammlung ist inkonsistent.</exception>
        Public Sub EndUpdate()
            Me.EnsureConsistent()
            If Me._updateDepth = 0 Then Throw New InvalidOperationException("BeginUpdate wurde nicht aufgerufen.")
            Me._updateDepth -= 1
            If Me._updateDepth = 0 AndAlso Me._updatePending Then
                Me._updatePending = False
                Me._synchronizing = True
                Try
                    RaiseEvent UpdateItems(Me, EventArgs.Empty)
                Finally
                    Me._synchronizing = False
                End Try
                Me.EnsureConsistent()
            End If
        End Sub

        ''' <summary>Erhöht den Verschachtelungszähler mit Überlaufprüfung.</summary>
        ''' <param name="value">Bisherige Tiefe.</param>
        ''' <returns>Erhöhte Tiefe.</returns>
        Private Shared Function CheckedIncrement(value As Integer) As Integer
            If value = Integer.MaxValue Then Throw New InvalidOperationException("Zu viele verschachtelte Aktualisierungen.")
            Return value + 1
        End Function


        ''' <summary>
        ''' Ruft die zugrunde liegende <see cref="ComboBox.ObjectCollection"/> ab oder legt sie fest.
        ''' </summary>
        ''' <value>
        ''' Die zugrunde liegende Objektkollektion der ComboBox.
        ''' </value>
        ''' <remarks>Die Zielkollektion wird aus dieser Sammlung aufgebaut. Bei Fehlern wird ihre Wiederherstellung versucht; fehlschlagende Wiederherstellungen werden mit beiden Fehlern gemeldet.</remarks>
        Public Property ItemsBase As ComboBox.ObjectCollection
            Get
                Return Me._itemsBase
            End Get
            Set(value As ComboBox.ObjectCollection)
                Me.ThrowIfSynchronizing()
                Me._synchronizing = True
                Try
                    If value IsNot Nothing Then
                        Dim previous As Object() = Snapshot(value)
                        Try
                            RestoreItems(value, Snapshot(Me.InnerList))
                        Catch operationException As Exception
                            Try
                                RestoreItems(value, previous)
                            Catch rollbackException As Exception
                                If value Is Me._itemsBase Then Me._inconsistent = True
                                Throw New AggregateException("ItemsBase konnte nicht synchronisiert oder wiederhergestellt werden.", operationException, rollbackException)
                            End Try
                            Throw
                        End Try
                    End If
                    Me._itemsBase = value
                    Me._inconsistent = False
                Finally
                    Me._synchronizing = False
                End Try
            End Set
        End Property

        ''' <summary>
        ''' Ruft das Element am angegebenen Index ab oder legt es fest.
        ''' </summary>
        ''' <param name="index">
        ''' Der nullbasierte Index des Elements.
        ''' </param>
        ''' <value>
        ''' Das <see cref="ImageComboBoxItem"/> am angegebenen Index.
        ''' </value>
        ''' <exception cref="ArgumentOutOfRangeException">
        ''' Der angegebene Index liegt außerhalb des gültigen Bereichs.
        ''' </exception>
        Default Public Property Item(index As Int32) As TComboBoxItem Implements IList(Of TComboBoxItem).Item, IReadOnlyList(Of TComboBoxItem).Item
            Get
                Return CType(Me.List(index), TComboBoxItem)
            End Get
            Set(value As TComboBoxItem)
                Me.List(index) = value
            End Set
        End Property

        Public Shadows ReadOnly Property Count As Int32 Implements ICollection(Of TComboBoxItem).Count, IReadOnlyCollection(Of TComboBoxItem).Count
            Get
                Return Me.List.Count
            End Get
        End Property

        Public ReadOnly Property IsReadOnly As Boolean Implements ICollection(Of TComboBoxItem).IsReadOnly
            Get
                Return False
            End Get
        End Property

        ''' <summary>
        ''' Fügt der Kollektion ein Element hinzu.
        ''' </summary>
        ''' <param name="value">
        ''' Das hinzuzufügende Element.
        ''' </param>
        ''' <returns>
        ''' Der nullbasierte Index des hinzugefügten Elements.
        ''' </returns>
        Public Function Add(value As TComboBoxItem) As Int32
            Return Me.List.Add(value)
        End Function

        Private Sub AddItem(value As TComboBoxItem) Implements ICollection(Of TComboBoxItem).Add
            Dim unused As Int32 = Me.Add(value)
        End Sub

        ''' <summary>
        ''' Ermittelt den Index eines bestimmten Elements in der Kollektion.
        ''' </summary>
        ''' <param name="value">
        ''' Das zu suchende Element.
        ''' </param>
        ''' <returns>
        ''' Der nullbasierte Index des Elements oder -1, wenn das Element nicht gefunden wurde.
        ''' </returns>
        Public Function IndexOf(value As TComboBoxItem) As Int32 Implements IList(Of TComboBoxItem).IndexOf
            Return Me.List.IndexOf(value)
        End Function

        ''' <summary>
        ''' Fügt ein Element an der angegebenen Position in die Kollektion ein.
        ''' </summary>
        ''' <param name="index">
        ''' Der nullbasierte Index, an dem das Element eingefügt werden soll.
        ''' </param>
        ''' <param name="value">
        ''' Das einzufügende Element.
        ''' </param>
        ''' <exception cref="ArgumentOutOfRangeException">
        ''' Der angegebene Index liegt außerhalb des gültigen Bereichs.
        ''' </exception>
        Public Sub Insert(index As Int32, value As TComboBoxItem) Implements IList(Of TComboBoxItem).Insert
            Me.List.Insert(index, value)
        End Sub

        Public Overloads Sub RemoveAt(index As Int32) Implements IList(Of TComboBoxItem).RemoveAt
            Me.List.RemoveAt(index)
        End Sub

        ''' <summary>
        ''' Entfernt das angegebene Element aus der Kollektion.
        ''' </summary>
        ''' <param name="value">
        ''' Das zu entfernende Element.
        ''' </param>
        Public Function Remove(value As TComboBoxItem) As Boolean Implements ICollection(Of TComboBoxItem).Remove
            Me.EnsureConsistent()
            Dim index As Int32 = Me.List.IndexOf(value)
            If index < 0 Then
                ' Früher Rückgabepunkt vermeidet unnötige Aktualisierung bei nicht vorhandenem Element.
                Return False
            End If

            Me.List.RemoveAt(index)
            Return True
        End Function

        ''' <summary>
        ''' Entfernt alle Elemente aus der Kollektion.
        ''' </summary>
        Public Overloads Sub Clear() Implements ICollection(Of TComboBoxItem).Clear
            Me.List.Clear()
        End Sub

        ''' <summary>Prüft Typ und Zustand auch bei Zugriff über nichtgenerische Schnittstellen.</summary>
        ''' <param name="value">Das einzufügende, zu ersetzende oder zu entfernende Element.</param>
        Protected Overrides Sub OnValidate(value As Object)
            Me.EnsureConsistent()
            MyBase.OnValidate(value)
            If Not TypeOf value Is TComboBoxItem Then
                Throw New ArgumentException("Das Element hat einen ungültigen Typ.", NameOf(value))
            End If
        End Sub

        ''' <summary>Merkt den Zustand vor dem Einfügen.</summary>
        ''' <param name="index">Einfügeposition.</param>
        ''' <param name="value">Einzufügendes Element.</param>
        Protected Overrides Sub OnInsert(index As Integer, value As Object)
            Me.PrepareChange()
        End Sub

        ''' <summary>Synchronisiert ein eingefügtes Element.</summary>
        ''' <param name="index">Einfügeposition.</param>
        ''' <param name="value">Eingefügtes Element.</param>
        Protected Overrides Sub OnInsertComplete(index As Integer, value As Object)
            Me.CompleteChange(Sub() Me._itemsBase.Insert(index, value), False)
        End Sub

        ''' <summary>Merkt den Zustand vor dem Ersetzen.</summary>
        ''' <param name="index">Position des Elements.</param>
        ''' <param name="oldValue">Bisheriges Element.</param>
        ''' <param name="newValue">Neues Element.</param>
        Protected Overrides Sub OnSet(index As Integer, oldValue As Object, newValue As Object)
            Me.PrepareChange()
        End Sub

        ''' <summary>Synchronisiert ein ersetztes Element.</summary>
        ''' <param name="index">Position des Elements.</param>
        ''' <param name="oldValue">Bisheriges Element.</param>
        ''' <param name="newValue">Neues Element.</param>
        Protected Overrides Sub OnSetComplete(index As Integer, oldValue As Object, newValue As Object)
            Me.CompleteChange(Sub() Me._itemsBase(index) = newValue, False)
        End Sub

        ''' <summary>Merkt den Zustand vor dem Entfernen.</summary>
        ''' <param name="index">Position des Elements.</param>
        ''' <param name="value">Zu entfernendes Element.</param>
        Protected Overrides Sub OnRemove(index As Integer, value As Object)
            Me.PrepareChange()
        End Sub

        ''' <summary>Synchronisiert ein entferntes Element.</summary>
        ''' <param name="index">Position des Elements.</param>
        ''' <param name="value">Entferntes Element.</param>
        Protected Overrides Sub OnRemoveComplete(index As Integer, value As Object)
            Me.CompleteChange(Sub() Me._itemsBase.RemoveAt(index), False)
        End Sub

        ''' <summary>Merkt den Zustand vor dem Leeren, auch für CollectionBase.Clear.</summary>
        Protected Overrides Sub OnClear()
            Me.PrepareChange()
        End Sub

        ''' <summary>Synchronisiert das Leeren und stellt bei Fehlern auch die interne Liste wieder her.</summary>
        Protected Overrides Sub OnClearComplete()
            Me.CompleteChange(Sub() Me._itemsBase.Clear(), True)
        End Sub

        ''' <summary>Verwirft Wiedereintritt während eines laufenden Synchronisationsvorgangs.</summary>
        Private Sub ThrowIfSynchronizing()
            If Me._synchronizing Then Throw New InvalidOperationException("Während der Synchronisierung sind keine Änderungen zulässig.")
        End Sub

        ''' <summary>Prüft die bekannte und die tatsächlich sichtbare Konsistenz.</summary>
        Private Sub EnsureConsistent()
            Me.ThrowIfSynchronizing()
            Me.ValidateBinding?.Invoke()
            If Me._inconsistent OrElse (Me._itemsBase IsNot Nothing AndAlso Not Matches(Me._itemsBase, Snapshot(Me.InnerList))) Then
                Throw New InvalidOperationException("Die Elementkollektionen sind inkonsistent; ItemsBase muss erneut zugewiesen werden.")
            End If
        End Sub

        ''' <summary>Prüft die Ausgangslage und sichert sie für die Fehlerbehandlung.</summary>
        Private Sub PrepareChange()
            Me.EnsureConsistent()
            Me._beforeChange = Snapshot(Me.InnerList)
        End Sub

        ''' <summary>Synchronisiert die Änderung und rollt bei Fehlern nach Möglichkeit zurück.</summary>
        ''' <param name="updateBase">Positionsgenaue Änderung der zugrunde liegenden Kollektion.</param>
        ''' <param name="restoreList">Bei Clear muss die interne Liste selbst wiederhergestellt werden.</param>
        Private Sub CompleteChange(updateBase As Action, restoreList As Boolean)
            Dim previous As Object() = Me._beforeChange
            Me._synchronizing = True
            Try
                Try
                    If Me._itemsBase IsNot Nothing Then
                        updateBase()
                        Me.ValidateBinding?.Invoke()
                        If Not Matches(Me._itemsBase, Snapshot(Me.InnerList)) Then
                            Throw New InvalidOperationException("ItemsBase hat die Änderung nicht in der erwarteten Reihenfolge übernommen.")
                        End If
                    End If
                    Me.CollectionChanged?.Invoke()
                    If Me._updateDepth > 0 Then
                        Me._updatePending = True
                    Else
                        RaiseEvent UpdateItems(Me, EventArgs.Empty)
                    End If
                    Me.ValidateBinding?.Invoke()
                    If Me._itemsBase IsNot Nothing AndAlso Not Matches(Me._itemsBase, Snapshot(Me.InnerList)) Then
                        Throw New InvalidOperationException("ItemsBase wurde während der Benachrichtigung verändert.")
                    End If
                Catch operationException As Exception
                    Dim rollbackErrors As New List(Of Exception) From {operationException}
                    If Me._itemsBase IsNot Nothing Then
                        Try
                            RestoreItems(Me._itemsBase, previous)
                            Me.ValidateBinding?.Invoke()
                        Catch rollbackException As Exception
                            rollbackErrors.Add(rollbackException)
                        End Try
                    End If
                    If restoreList Then
                        Try
                            Me.InnerList.Clear()
                            Me.InnerList.AddRange(previous)
                        Catch rollbackException As Exception
                            rollbackErrors.Add(rollbackException)
                        End Try
                    End If
                    If rollbackErrors.Count > 1 Then
                        Me._inconsistent = True
                        Throw New AggregateException("Änderung und Wiederherstellung sind fehlgeschlagen.", rollbackErrors)
                    End If
                    ' CollectionBase rollt Insert, Set und Remove selbst zurück, aber nicht Clear.
                    Throw
                End Try
            Finally
                Me._beforeChange = Nothing
                Me._synchronizing = False
            End Try
        End Sub

        ''' <summary>Erstellt eine referenztreue Momentaufnahme einer Kollektion.</summary>
        ''' <param name="items">Zu sichernde Kollektion.</param>
        ''' <returns>Elemente in ihrer bisherigen Reihenfolge.</returns>
        Private Shared Function Snapshot(items As ICollection) As Object()
            Dim result(items.Count - 1) As Object
            items.CopyTo(result, 0)
            Return result
        End Function

        ''' <summary>Vergleicht Anzahl, Reihenfolge und Objektidentität.</summary>
        ''' <param name="items">Zu prüfende Basis-Kollektion.</param>
        ''' <param name="expected">Erwartete Elemente.</param>
        ''' <returns>True bei identischem Inhalt und identischer Reihenfolge.</returns>
        Private Shared Function Matches(items As ComboBox.ObjectCollection, expected As Object()) As Boolean
            If items.Count <> expected.Length Then Return False
            For index As Integer = 0 To expected.Length - 1
                If items(index) IsNot expected(index) Then Return False
            Next
            Return True
        End Function

        ''' <summary>Stellt eine Basis-Kollektion wieder her und prüft das Ergebnis.</summary>
        ''' <param name="items">Wiederherzustellende Kollektion.</param>
        ''' <param name="expected">Gewünschter Inhalt.</param>
        Private Shared Sub RestoreItems(items As ComboBox.ObjectCollection, expected As Object())
            If Matches(items, expected) Then Return
            items.Clear()
            For Each item As Object In expected
                Dim unused As Integer = items.Add(item)
            Next
            If Not Matches(items, expected) Then
                Throw New InvalidOperationException("ItemsBase konnte nicht in der erwarteten Reihenfolge wiederhergestellt werden.")
            End If
        End Sub

        ''' <summary>
        ''' Prüft, ob ein bestimmtes Element in der Kollektion enthalten ist.
        ''' </summary>
        ''' <param name="value">
        ''' Das zu suchende Element.
        ''' </param>
        ''' <returns>
        ''' <c>True</c>, wenn das Element enthalten ist, andernfalls <c>False</c>.
        ''' </returns>
        Public Function Contains(value As TComboBoxItem) As Boolean Implements ICollection(Of TComboBoxItem).Contains
            Return Me.List.Contains(value)
        End Function

        Public Sub CopyTo(array() As TComboBoxItem, arrayIndex As Int32) Implements ICollection(Of TComboBoxItem).CopyTo
            For i As Int32 = 0 To Me.List.Count - 1
                array(arrayIndex + i) = CType(Me.List(i), TComboBoxItem)
            Next
        End Sub

        Private Iterator Function GetGenericEnumerator() As IEnumerator(Of TComboBoxItem) Implements IEnumerable(Of TComboBoxItem).GetEnumerator
            For Each item As TComboBoxItem In Me.List
                Yield item
            Next
        End Function

    End Class

End Namespace
