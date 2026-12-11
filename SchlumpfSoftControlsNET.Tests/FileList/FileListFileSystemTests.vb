' --------------------------------------------------------------------------------------------------------
' Datei: FileListFileSystemTests.vb
' Author: Andreas Sauer
' Datum: 28.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Threading
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.FileListControl

Namespace SchlumpfSoftControlsNET.Tests.FileListControl

    ''' <summary>Prüft Teilresultate und Abbruch der Dateisystemaufzählung.</summary>
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public Class FileListFileSystemTests

        ''' <summary>Erwartete Reihenfolge der erfolgreich gelesenen Einträge.</summary>
        Private Shared ReadOnly _expectedAvailableEntries As String() = {"first.txt", "last.txt"}

        ''' <summary>Erwarteter erster Eintrag bei Abbruch oder Aufzählungsfehler.</summary>
        Private Shared ReadOnly _expectedFirstEntry As String() = {"first.txt"}

        ''' <summary>Fehlende oder geschützte Einträge dürfen benachbarte Ergebnisse nicht verhindern.</summary>
        <TestMethod>
        Public Sub ReadAvailableEntries_SkipsOnlyFailedEntries()
            Dim entries As FileInfo() = {New FileInfo("first.txt"), New FileInfo("denied.txt"), New FileInfo("gone.txt"), New FileInfo("security.txt"), New FileInfo("last.txt")}
            Dim result = FileList.ReadAvailableEntries(
                Function() entries.AsEnumerable(),
                Function(entry)
                    Select Case entry.Name
                        Case "denied.txt"
                            Throw New UnauthorizedAccessException("Zugriff verweigert")
                        Case "gone.txt"
                            Throw New FileNotFoundException("Datei entfernt")
                        Case "security.txt"
                            Throw New Security.SecurityException("Zugriff verweigert")
                        Case Else
                            Return entry.Name
                    End Select
                End Function, "Testordner", CancellationToken.None)
            Assert.AreSequenceEqual(_expectedAvailableEntries, result.ToArray())
        End Sub

        ''' <summary>Ein während des Lesens ausgelöster Abbruch verhindert die Verarbeitung weiterer Einträge.</summary>
        <TestMethod>
        Public Sub ReadAvailableEntries_CancelsDuringEnumeration()
            Using cancellation As New CancellationTokenSource()
                Dim visited As New List(Of String)()
                Dim entries As FileInfo() = {New FileInfo("first.txt"), New FileInfo("last.txt")}
                Dim unused1 = Assert.ThrowsExactly(Of OperationCanceledException)(
                    Sub()
                        Dim unused = FileList.ReadAvailableEntries(Function() entries.AsEnumerable(),
                        Function(entry)
                            visited.Add(entry.Name)
                            cancellation.Cancel()
                            Return entry.Name
                        End Function, "Testordner", cancellation.Token)
                    End Sub)
                Assert.AreSequenceEqual(_expectedFirstEntry, visited.ToArray())
            End Using
        End Sub

        ''' <summary>Ein Aufzählungsfehler erhält bereits gefundene Einträge.</summary>
        <TestMethod>
        Public Sub ReadAvailableEntries_EnumerationErrorKeepsPartialResults()
            Dim result = FileList.ReadAvailableEntries(Function() EnumerateUntilError(), Function(entry) entry.Name, "Testordner", CancellationToken.None)
            Assert.AreSequenceEqual(_expectedFirstEntry, result.ToArray())
        End Sub

        ''' <summary>Ein Abbruch wird weitergereicht und nicht als Dateisystemfehler behandelt.</summary>
        <TestMethod>
        Public Sub ReadAvailableEntries_CancellationIsPropagated()
            Using cancellation As New CancellationTokenSource()
                cancellation.Cancel()
                Dim unused1 = Assert.ThrowsExactly(Of OperationCanceledException)(
                    Sub()
                        Dim unused = FileList.ReadAvailableEntries(Function() EnumerateUntilError(), Function(entry) entry.Name, "Testordner", cancellation.Token)
                    End Sub)
            End Using
        End Sub

        ''' <summary>Unerwartete Programmfehler werden nicht als Teilresultat verborgen.</summary>
        <TestMethod>
        Public Sub ReadAvailableEntries_UnexpectedErrorsArePropagated()
            Dim unused1 = Assert.ThrowsExactly(Of InvalidOperationException)(
                Sub()
                    Dim unused = FileList.ReadAvailableEntries(Function() New FileInfo() {New FileInfo("first.txt")}.AsEnumerable(),
                    Function(entry) ThrowUnexpected(entry), "Testordner", CancellationToken.None)
                End Sub)
        End Sub

        ''' <summary>Liefert einen Eintrag und simuliert anschließend einen Fehler des Enumerators.</summary>
        ''' <returns>Eine nach dem ersten Eintrag abbrechende Aufzählung.</returns>
        Private Shared Iterator Function EnumerateUntilError() As IEnumerable(Of FileInfo)
            Yield New FileInfo("first.txt")
            Throw New IOException("Aufzählung fehlgeschlagen")
        End Function

        ''' <summary>Simuliert einen unerwarteten Programmfehler beim Aufbereiten eines Eintrags.</summary>
        ''' <param name="entry">Der betroffene Eintrag.</param>
        ''' <returns>Es wird kein Wert zurückgegeben.</returns>
        Private Shared Function ThrowUnexpected(entry As FileInfo) As String
            Throw New InvalidOperationException(entry.Name)
        End Function

    End Class
End Namespace