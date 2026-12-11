' --------------------------------------------------------------------------------------------------------
' Datei: PagesCollection.vb
' Author: Andreas Sauer
' Datum: 25.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections
Imports System.Windows.Forms
Imports System.ComponentModel

Namespace WizardControl

    ''' <summary>Verwaltet die Seiten eines Assistenten und passt dessen Auswahl beim Einfügen und Entfernen an.</summary>
    Public Class PagesCollection

        Inherits CollectionBase
        Implements IList(Of WizardPage)
        Implements IReadOnlyList(Of WizardPage)

#Region "Variablen"

        ''' <summary>Der Assistent, dessen Seitenauswahl bei Änderungen aktualisiert wird.</summary>
        Private ReadOnly _Owner As Wizard

        ''' <summary>Erkennt Änderungen der Seitenfolge während eines Navigationsereignisses.</summary>
        Friend Property Version As Int64

#End Region

#Region "öffentliche Eigenschaften"

        ''' <summary>Ruft die Seite am angegebenen Index ab oder ersetzt sie.</summary>
        ''' <param name="index">Der nullbasierte Index der Seite.</param>
        ''' <value>Die Seite am angegebenen Index.</value>
        ''' <remarks>Das Ersetzen einer Seite aktualisiert die Auswahl des Assistenten nicht.</remarks>
        ''' <exception cref="ArgumentOutOfRangeException">Der Index liegt außerhalb der Sammlung.</exception>
        Default Public Property Item(index As Int32) As WizardPage Implements IList(Of WizardPage).Item, IReadOnlyList(Of WizardPage).Item
            Get
                Return CType(Me.List(index), WizardPage)
            End Get
            Set(value As WizardPage)
                Me.List(index) = value
            End Set
        End Property

#End Region

#Region "interne Eigenschaften"

        ''' <summary>Gibt über die generische Sammlungsschnittstelle an, ob die Sammlung schreibgeschützt ist.</summary>
        ''' <value>Immer False, da die Sammlung verändert werden kann.</value>
        Private ReadOnly Property IsReadOnly As Boolean Implements ICollection(Of WizardPage).IsReadOnly
            Get
                Return False
            End Get
        End Property

        ''' <summary>Ruft die Anzahl der Seiten über die generischen Sammlungsschnittstellen ab.</summary>
        ''' <value>Die Anzahl der enthaltenen Seiten.</value>
        Private ReadOnly Property CountGeneric As Int32 Implements ICollection(Of WizardPage).Count, IReadOnlyCollection(Of WizardPage).Count
            Get
                Return Me.List.Count
            End Get
        End Property

#End Region

#Region "öffentliche Methoden"

        ''' <summary>Erstellt eine Seitensammlung für den angegebenen Assistenten.</summary>
        ''' <param name="Owner">Der Assistent, dessen Seitenauswahl durch die Sammlung verwaltet wird.</param>
        Friend Sub New(Owner As Wizard)
            Me._Owner = Owner
        End Sub

        ''' <summary>Fügt eine Seite am Ende der Sammlung hinzu und aktiviert sie im Assistenten.</summary>
        ''' <param name="Page">Die hinzuzufügende Seite.</param>
        ''' <returns>Der nullbasierte Index der hinzugefügten Seite.</returns>
        Public Function Add(Page As WizardPage) As Int32
            Return Me.List.Add(Page)
        End Function

        ''' <summary>Fügt die Seiten in der Reihenfolge des Arrays hinzu; jede eingefügte Seite wird aktiviert.</summary>
        ''' <param name="Pages">Die hinzuzufügenden Seiten.</param>
        ''' <exception cref="NullReferenceException">Das Array ist Nothing.</exception>
        Public Sub AddRange(Pages As WizardPage())
            For Each value As WizardPage In Pages
                Dim unused = Me.Add(value)
            Next
        End Sub

        ''' <summary>Sucht die erste Position einer Seite in der Sammlung.</summary>
        ''' <param name="Page">Die gesuchte Seite.</param>
        ''' <returns>Der nullbasierte Index oder -1, wenn die Seite nicht enthalten ist.</returns>
        Public Function IndexOf(Page As WizardPage) As Int32 Implements IList(Of WizardPage).IndexOf
            Return Me.List.IndexOf(Page)
        End Function

        ''' <summary>Fügt eine Seite an der angegebenen Position ein und aktiviert sie im Assistenten.</summary>
        ''' <param name="index">Der nullbasierte Einfügeindex; die Anzahl der Seiten fügt am Ende ein.</param>
        ''' <param name="Page">Die einzufügende Seite.</param>
        ''' <exception cref="ArgumentOutOfRangeException">Der Index liegt außerhalb des zulässigen Einfügebereichs.</exception>
        Public Sub Insert(index As Int32, Page As WizardPage) Implements IList(Of WizardPage).Insert
            Me.List.Insert(index, Page)
        End Sub

        ''' <summary>Entfernt das erste Vorkommen der angegebenen Seite und aktualisiert gegebenenfalls die Auswahl.</summary>
        ''' <param name="Page">Die zu entfernende Seite.</param>
        ''' <exception cref="ArgumentException">Die Seite ist nicht in der Sammlung enthalten.</exception>
        Public Sub Remove(Page As WizardPage)
            Me.List.Remove(Page)
        End Sub

        ''' <summary>Prüft, ob die Sammlung die angegebene Seite enthält.</summary>
        ''' <param name="Page">Die gesuchte Seite.</param>
        ''' <returns>True, wenn die Seite enthalten ist, andernfalls False.</returns>
        Public Function Contains(Page As WizardPage) As Boolean Implements ICollection(Of WizardPage).Contains
            Return Me.List.Contains(Page)
        End Function

        ''' <summary>Entfernt die Seite am angegebenen Index und aktualisiert gegebenenfalls die Auswahl.</summary>
        ''' <param name="index">Der nullbasierte Index der zu entfernenden Seite.</param>
        ''' <exception cref="ArgumentOutOfRangeException">Der Index liegt außerhalb der Sammlung.</exception>
        Public Overloads Sub RemoveAt(index As Int32) Implements IList(Of WizardPage).RemoveAt
            Me.List.RemoveAt(index)
        End Sub

        ''' <summary>Entfernt alle Seiten aus der Sammlung, ohne die Auswahl ausdrücklich zurückzusetzen.</summary>
        Public Overloads Sub Clear() Implements ICollection(Of WizardPage).Clear
            Me.List.Clear()
        End Sub

        ''' <summary>Kopiert die Seiten in ihrer Reihenfolge ab dem angegebenen Index in ein Array.</summary>
        ''' <param name="array">Das Zielarray für die Seiten.</param>
        ''' <param name="arrayIndex">Der nullbasierte Startindex im Zielarray.</param>
        ''' <remarks>Bei einem Fehler während des Kopierens können bereits Seiten ins Zielarray geschrieben worden sein.</remarks>
        Public Sub CopyTo(array() As WizardPage, arrayIndex As Int32) Implements ICollection(Of WizardPage).CopyTo
            For index As Int32 = 0 To Me.List.Count - 1
                array(arrayIndex + index) = CType(Me.List(index), WizardPage)
            Next
        End Sub

#End Region

#Region "interne Methoden"

        ''' <summary>Fügt eine Seite über die generische Sammlungsschnittstelle hinzu.</summary>
        ''' <param name="item">Die hinzuzufügende Seite.</param>
        Private Sub AddGeneric(item As WizardPage) Implements ICollection(Of WizardPage).Add
            Dim unused = Me.Add(item)
        End Sub

        ''' <summary>Entfernt eine vorhandene Seite über die generische Sammlungsschnittstelle.</summary>
        ''' <param name="item">Die zu entfernende Seite.</param>
        ''' <returns>True, wenn die Seite entfernt wurde, andernfalls False.</returns>
        Private Function RemoveGeneric(item As WizardPage) As Boolean Implements ICollection(Of WizardPage).Remove
            If Me.List.Contains(item) Then
                Me.List.Remove(item)
                Return True
            End If

            Return False
        End Function

        ''' <summary>Stellt die Seiten für die generische Enumeration in Sammlungsreihenfolge bereit.</summary>
        ''' <returns>Ein Iterator über die Seiten der Sammlung.</returns>
        Private Iterator Function GetEnumeratorGeneric() As IEnumerator(Of WizardPage) Implements IEnumerable(Of WizardPage).GetEnumerator
            For Each page As WizardPage In Me.List
                Yield page
            Next
        End Function

        ''' <summary>Aktiviert nach dem Einfügen die Seite am Einfügeindex.</summary>
        ''' <param name="index">Der nullbasierte Index der eingefügten Seite.</param>
        ''' <param name="value">Die eingefügte Seite.</param>
        Protected Overrides Sub OnInsertComplete(index As Int32, value As Object)
            MyBase.OnInsertComplete(index, value)
            Me.Version += 1
            Me._Owner.SelectedIndex = index
        End Sub

        ''' <summary>Aktualisiert nach dem Entfernen der ausgewählten Seite die Auswahl des Assistenten.</summary>
        ''' <param name="index">Der frühere nullbasierte Index der entfernten Seite.</param>
        ''' <param name="value">Die entfernte Seite.</param>
        Protected Overrides Sub OnRemoveComplete(index As Int32, value As Object)
            MyBase.OnRemoveComplete(index, value)
            Me.Version += 1
            If Object.ReferenceEquals(Me._Owner.SelectedPage, value) Then
                If Me.InnerList.Count = 0 Then
                    Me._Owner.SelectedPage = Nothing
                Else
                    ' Nach Möglichkeit die nachfolgende Seite auswählen, sonst die letzte verbleibende Seite.
                    Me._Owner.SelectedIndex = If(index < Me.InnerList.Count, index, Me.InnerList.Count - 1)
                End If
            ElseIf Me._Owner.SelectedPage IsNot Nothing Then
                Me._Owner.SelectedPage = Me._Owner.SelectedPage
            End If
        End Sub

        ''' <summary>Erfasst das Ersetzen einer Seite für laufende Navigationsvorgänge.</summary>
        ''' <param name="index">Der Index der ersetzten Seite.</param>
        ''' <param name="oldValue">Die bisherige Seite.</param>
        ''' <param name="newValue">Die neue Seite.</param>
        Protected Overrides Sub OnSetComplete(index As Int32, oldValue As Object, newValue As Object)
            MyBase.OnSetComplete(index, oldValue, newValue)
            Me.Version += 1
        End Sub

        ''' <summary>Erfasst das Leeren der Sammlung für laufende Navigationsvorgänge.</summary>
        Protected Overrides Sub OnClearComplete()
            MyBase.OnClearComplete()
            Me.Version += 1
        End Sub

#End Region

    End Class

End Namespace