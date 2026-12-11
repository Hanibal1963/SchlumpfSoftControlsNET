' --------------------------------------------------------------------------------------------------------
' Datei: FileListSortingTests.vb
' Author: Andreas Sauer
' Datum: 28.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.FileListControl

Namespace SchlumpfSoftControlsNET.Tests.FileListControl

    ''' <summary>Prüft die typisierte Sortierung unabhängig von der Anzeigeformatierung.</summary>
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public Class FileListSortingTests

        ''' <summary>Erwartete Reihenfolge für aufsteigend sortierte Einträge mit Bytegrößen.</summary>
        Private Shared ReadOnly _sizeAscendingExpected As String() = {"small", "a", "z", "unknown"}

        ''' <summary>Erwartete Reihenfolge für absteigend sortierte Einträge mit Bytegrößen.</summary>
        Private Shared ReadOnly _sizeDescendingExpected As String() = {"a", "z", "small", "unknown"}

        ''' <summary>Erwartete Reihenfolge für aufsteigend sortierte Einträge mit identischem Datumsanzeigetext.</summary>
        Private Shared ReadOnly _timeAscendingExpected As String() = {"z", "a"}

        ''' <summary>Erwartete Reihenfolge für aufsteigend sortierte Datumsspalteneinträge.</summary>
        Private Shared ReadOnly _dateAscendingExpected As String() = {"older", "a", "z"}

        ''' <summary>Erwartete Reihenfolge für absteigend sortierte Datumsspalteneinträge.</summary>
        Private Shared ReadOnly _dateDescendingExpected As String() = {"a", "z", "older"}

        ''' <summary>Erwartete Reihenfolge für aufsteigend sortierte Texte mit Namensgleichständen.</summary>
        Private Shared ReadOnly _textAscendingExpected As String() = {"b", "a", "z"}

        ''' <summary>Erwartete Reihenfolge für absteigend sortierte Texte mit Namensgleichständen.</summary>
        Private Shared ReadOnly _textDescendingExpected As String() = {"a", "z", "b"}

        ''' <summary>Größen werden in Bytes und nicht anhand gerundeter Texte oder Einheiten sortiert.</summary>
        <TestMethod>
        Public Sub Comparer_SortsBytesAndKeepsUnknownSizesLast()
            Dim entries As FileList.FileEntry() = {
                CreateEntry("z", "1,00 KB", 1024, New DateTime(2024, 1, 1)),
                CreateEntry("a", "1,00 KB", 1024, New DateTime(2024, 1, 1)),
                CreateEntry("small", "999,00 B", 999, New DateTime(2024, 1, 1)),
                CreateEntry("unknown", "Wird berechnet…", Nothing, New DateTime(2024, 1, 1))}
            Array.Sort(entries, New ListViewColumnComparer(2, SortOrder.Ascending))
            Assert.AreSequenceEqual(_sizeAscendingExpected, entries.Select(Function(entry) entry.Texts(0)).ToArray())
            Array.Sort(entries, New ListViewColumnComparer(2, SortOrder.Descending))
            Assert.AreSequenceEqual(_sizeDescendingExpected, entries.Select(Function(entry) entry.Texts(0)).ToArray())
        End Sub

        ''' <summary>Auch innerhalb derselben angezeigten Minute entscheidet der ursprüngliche Zeitwert.</summary>
        <TestMethod>
        Public Sub Comparer_DistinguishesTimesWithIdenticalDisplayText()
            Dim earlier As New DateTime(2024, 1, 1, 12, 0, 1)
            Dim later As DateTime = earlier.AddSeconds(1)
            Dim entries As FileList.FileEntry() = {CreateEntry("a", "0 B", 0, later), CreateEntry("z", "0 B", 0, earlier)}
            Assert.AreEqual(entries(0).Texts(5), entries(1).Texts(5))
            Array.Sort(entries, New ListViewColumnComparer(5, SortOrder.Ascending))
            Assert.AreSequenceEqual(_timeAscendingExpected, entries.Select(Function(entry) entry.Texts(0)).ToArray())
        End Sub

        ''' <summary>Alle Datumsspalten verwenden Zeitwerte einschließlich Sekunden und Namensgleichstände.</summary>
        <TestMethod>
        Public Sub Comparer_SortsEachDateColumnChronologically()
            Dim earlier As New DateTime(2023, 12, 31, 23, 59, 1)
            Dim later As New DateTime(2024, 1, 1, 0, 0, 1)
            Dim entries As FileList.FileEntry() = {
                CreateEntry("z", "0 B", 0, later),
                CreateEntry("a", "0 B", 0, later),
                CreateEntry("older", "0 B", 0, earlier)}
            For column As Int32 = 3 To 5
                Array.Sort(entries, New ListViewColumnComparer(column, SortOrder.Ascending))
                Assert.AreSequenceEqual(_dateAscendingExpected, entries.Select(Function(entry) entry.Texts(0)).ToArray())
                Array.Sort(entries, New ListViewColumnComparer(column, SortOrder.Descending))
                Assert.AreSequenceEqual(_dateDescendingExpected, entries.Select(Function(entry) entry.Texts(0)).ToArray())
            Next
        End Sub

        ''' <summary>Gleichtypige Einträge behalten bei beiden Richtungen die Namenssortierung.</summary>
        <TestMethod>
        Public Sub Comparer_SortsTextAndBreaksTiesByName()
            Dim entries As FileList.FileEntry() = {
                CreateEntry("z", "0 B", 0, DateTime.MinValue),
                CreateEntry("a", "0 B", 0, DateTime.MinValue),
                CreateEntry("b", "0 B", 0, DateTime.MinValue)}
            entries(2).Texts(1) = "Andere"
            Array.Sort(entries, New ListViewColumnComparer(1, SortOrder.Ascending))
            Assert.AreSequenceEqual(_textAscendingExpected, entries.Select(Function(entry) entry.Texts(0)).ToArray())
            Array.Sort(entries, New ListViewColumnComparer(1, SortOrder.Descending))
            Assert.AreSequenceEqual(_textDescendingExpected, entries.Select(Function(entry) entry.Texts(0)).ToArray())
        End Sub

        ''' <summary>Erstellt einen Dateneintrag mit absichtlich nicht chronologisch sortierbaren Datumstexten.</summary>
        ''' <param name="name">Der Name des Eintrags.</param>
        ''' <param name="sizeText">Der formatierte Größenwert.</param>
        ''' <param name="size">Die Größe in Bytes oder Nothing.</param>
        ''' <param name="timestamp">Der Zeitwert aller Datumsspalten.</param>
        ''' <returns>Der Dateneintrag für den Vergleich.</returns>
        Private Shared Function CreateEntry(name As String, sizeText As String, size As Int64?, timestamp As DateTime) As FileList.FileEntry
            Return New FileList.FileEntry({name, "TXT-Datei", sizeText, timestamp.ToString("dd.MM.yyyy HH:mm"), timestamp.ToString("dd.MM.yyyy HH:mm"), timestamp.ToString("dd.MM.yyyy HH:mm")}, "", timestamp, timestamp, timestamp, size)
        End Function

    End Class
End Namespace