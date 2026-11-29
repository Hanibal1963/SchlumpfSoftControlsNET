' --------------------------------------------------------------------------------------------------------
' Datei: IniStructureChangedEventArgs.vb
' Author: Andreas Sauer
' Datum: 29.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System

Namespace IniFileControl

    ''' <summary>Art einer erfolgreich durchgeführten Strukturänderung.</summary>
    Public Enum IniStructureChangeAction

        ''' <summary>Ein Abschnitt oder Eintrag wurde hinzugefügt.</summary>
        Added

        ''' <summary>Ein Abschnitt oder Eintrag wurde umbenannt.</summary>
        Renamed

        ''' <summary>Ein Abschnitt oder Eintrag wurde entfernt.</summary>
        Deleted

    End Enum

    ''' <summary>Art des von einer Strukturänderung betroffenen Elements.</summary>
    Public Enum IniStructureElementType

        ''' <summary>Ein Abschnitt der INI-Datei.</summary>
        Section

        ''' <summary>Ein Eintrag innerhalb eines Abschnitts.</summary>
        Entry

    End Enum

    ''' <summary>Beschreibt eine durchgeführte Änderung an einem Abschnitt oder Eintrag.</summary>
    Public NotInheritable Class IniStructureChangedEventArgs

        Inherits EventArgs

        ''' <summary>Erzeugt Ereignisdaten für eine von der Komponente durchgeführte Änderung.</summary>
        ''' <param name="action">Art der Änderung.</param>
        ''' <param name="elementType">Art des betroffenen Elements.</param>
        ''' <param name="sectionName">Abschnittsname für Einträge; bei Abschnitten Nothing.</param>
        ''' <param name="oldName">Alter Name bei Umbenennung oder Löschung; sonst Nothing.</param>
        ''' <param name="newName">Neuer Name bei Hinzufügen oder Umbenennung; sonst Nothing.</param>
        Friend Sub New(action As IniStructureChangeAction, elementType As IniStructureElementType, sectionName As String, oldName As String, newName As String)
            Me.Action = action
            Me.ElementType = elementType
            Me.SectionName = sectionName
            Me.OldName = oldName
            Me.NewName = newName
        End Sub

        ''' <summary>Art der durchgeführten Änderung.</summary>
        Public ReadOnly Property Action As IniStructureChangeAction

        ''' <summary>Art des betroffenen Elements.</summary>
        Public ReadOnly Property ElementType As IniStructureElementType

        ''' <summary>Abschnitt des betroffenen Eintrags; bei Abschnittsänderungen Nothing.</summary>
        Public ReadOnly Property SectionName As String

        ''' <summary>Alter Name bei Umbenennung oder Löschung; andernfalls Nothing.</summary>
        Public ReadOnly Property OldName As String

        ''' <summary>Neuer Name bei Hinzufügen oder Umbenennung; andernfalls Nothing.</summary>
        Public ReadOnly Property NewName As String

    End Class

End Namespace