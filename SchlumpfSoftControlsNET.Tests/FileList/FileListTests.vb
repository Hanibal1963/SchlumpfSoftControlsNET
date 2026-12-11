' --------------------------------------------------------------------------------------------------------
' Datei: FileListTests.vb
' Author: Andreas Sauer
' Datum: 15.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.IO
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.FileListControl

Namespace SchlumpfSoftControlsNET.Tests.FileListControl
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public Class FileListTests
        ''' <summary>Bewahrt die ursprüngliche Benutzereinstellung während eines Tests auf.</summary>
        Private _originalColumnOrder As String

        ''' <summary>Erfasst die Einstellung vor jedem Test, da Controls sie beim Freigeben speichern.</summary>
        <TestInitialize>
        Public Sub CaptureColumnOrderSetting()
            Me._originalColumnOrder = SchlumpfSoft.ControlsNET.My.MySettings.Default.ListViewColumnOrder
        End Sub

        ''' <summary>Ein ungültiger Pfad darf einen anschließenden gültigen Ladevorgang nicht verhindern.</summary>
        ''' <param name="virtualMode">Gibt den zu prüfenden Darstellungsmodus an.</param>
        <STATestMethod>
        <DataRow(False)>
        <DataRow(True)>
        Public Sub StartFolder_InvalidPathAllowsSubsequentLoad(virtualMode As Boolean)
            Dim root As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())
            Try
                Dim unused = Directory.CreateDirectory(root)
                File.WriteAllText(Path.Combine(root, "available.txt"), "ok")
                Using form As New Form(), control As New FileList()
                    form.Controls.Add(control)
                    control.AutoResizeColumnsEnabled = False
                    control.VirtualModeEnabled = virtualMode
                    form.Show()
                    control.StartFolder = root & ChrW(0)
                    control.StartFolder = root
                    Dim list As ListView = FindControl(Of ListView)(control, "listViewEntries")
                    Dim timer As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
                    While timer.Elapsed < TimeSpan.FromSeconds(10) AndAlso list.Items.Count = 0
                        Application.DoEvents()
                        Threading.Thread.Sleep(10)
                    End While
                    Assert.AreEqual(1, list.Items.Count)
                    Assert.AreEqual("available.txt", list.Items(0).Text)
                End Using
            Finally
                If Directory.Exists(root) Then Directory.Delete(root, True)
            End Try
        End Sub

        ''' <summary>Stellt die vor dem Test vorhandene Einstellung wieder her.</summary>
        <TestCleanup>
        Public Sub RestoreColumnOrderSetting()
            Dim settings = SchlumpfSoft.ControlsNET.My.MySettings.Default
            settings.ListViewColumnOrder = Me._originalColumnOrder
            settings.Save()
        End Sub

        ''' <summary>Stellt ein wiederverwendbares, mit null initialisiertes 1024-Byte-Array bereit.</summary>
        Private Shared ReadOnly _1024ZeroBytes As Byte() = New Byte(1023) {}

        ''' <summary>Stellt ein wiederverwendbares, mit null initialisiertes 10-Byte-Array bereit.</summary>
        Private Shared ReadOnly _10ZeroBytes As Byte() = New Byte(9) {}

        ''' <summary>Stellt ein wiederverwendbares, mit null initialisiertes 20-Byte-Array bereit.</summary>
        Private Shared ReadOnly _20ZeroBytes As Byte() = New Byte(19) {}

        ''' <summary>Stellt ein wiederverwendbares, mit null initialisiertes 999-Byte-Array bereit.</summary>
        Private Shared ReadOnly _999ZeroBytes As Byte() = New Byte(998) {}

        ''' <summary>Stellt das erwartete Ergebnis mit „b.txt, a.txt, z.txt“ bereit.</summary>
        Private Shared ReadOnly _expectedBAZ As String() = {"b.txt", "a.txt", "z.txt"}

        ''' <summary>Stellt das erwartete Ergebnis mit „a.txt, z.txt, b.txt“ bereit.</summary>
        Private Shared ReadOnly _expectedAZB As String() = {"a.txt", "z.txt", "b.txt"}

        <TestMethod>
        Public Sub Constructor_SetsExpectedDefaults()
            Using control As New FileList()
                Dim lv As ListView = FindControl(Of ListView)(control, "listViewEntries")

                Assert.AreEqual(String.Empty, control.StartFolder)
                Assert.IsTrue(control.AutoResizeColumnsEnabled)
                Assert.IsFalse(control.VirtualModeEnabled)
                Assert.IsNotNull(lv)
                Assert.AreEqual(View.Details, lv.View)
                Assert.IsTrue(lv.AllowColumnReorder)
                Assert.AreEqual(6, lv.Columns.Count)
            End Using
        End Sub

        ''' <summary>Eine Benutzerumordnung wird erst nach Übernahme der neuen Anzeigeposition gespeichert.</summary>
        <STATestMethod>
        Public Sub ColumnOrderState_ReorderingPersistsFinalOrder()
            Dim settings = SchlumpfSoft.ControlsNET.My.MySettings.Default
            Dim original As String = settings.ListViewColumnOrder
            Try
                settings.ListViewColumnOrder = String.Empty
                Using form As New Form(), control As New FileList()
                    form.Controls.Add(control)
                    form.Show()
                    Dim list As ListView = FindControl(Of ListView)(control, "listViewEntries")
                    Dim onReordered = GetType(ListView).GetMethod("OnColumnReordered", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
                    Dim unused = onReordered.Invoke(list, {New ColumnReorderedEventArgs(0, 1, list.Columns(0))})
                    list.Columns(0).DisplayIndex = 1
                    Application.DoEvents()
                    Dim expected As String = "v1;Type;Name;Size;Created;LastAccess;LastWrite"
                    Assert.AreEqual(expected, settings.ListViewColumnOrder)
                    Dim recreate = GetType(Control).GetMethod("RecreateHandle", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
                    unused = recreate.Invoke(list, Nothing)
                    Assert.AreEqual(expected, control.ColumnOrderState)
                End Using
            Finally
                settings.ListViewColumnOrder = original
                settings.Save()
            End Try
        End Sub

        ''' <summary>Prüft typisierte Sortierung und Auswahl in beiden Darstellungsmodi.</summary>
        ''' <param name="virtualMode">Gibt den zu prüfenden Darstellungsmodus an.</param>
        <STATestMethod>
        <DataRow(False)>
        <DataRow(True)>
        Public Sub Sorting_UsesTypedValuesAndNameTieBreakers(virtualMode As Boolean)
            Dim root As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())
            Try
                Dim unused4 = Directory.CreateDirectory(root)
                File.WriteAllBytes(Path.Combine(root, "a.txt"), _1024ZeroBytes)
                File.WriteAllBytes(Path.Combine(root, "z.txt"), _1024ZeroBytes)
                File.WriteAllBytes(Path.Combine(root, "b.txt"), _999ZeroBytes)
                Dim earlier As New DateTime(2023, 12, 31, 12, 0, 0)
                Dim later As New DateTime(2024, 1, 1, 12, 0, 0)
                File.SetLastWriteTime(Path.Combine(root, "a.txt"), later)
                File.SetLastWriteTime(Path.Combine(root, "z.txt"), later)
                File.SetLastWriteTime(Path.Combine(root, "b.txt"), earlier)
                Using form As New Form(), control As New FileList()
                    form.Controls.Add(control)
                    control.AutoResizeColumnsEnabled = False
                    control.VirtualModeEnabled = virtualMode
                    form.Show()
                    control.StartFolder = root
                    Dim list As ListView = FindControl(Of ListView)(control, "listViewEntries")
                    Dim timer As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
                    While timer.Elapsed < TimeSpan.FromSeconds(10) AndAlso list.Items.Count <> 3
                        Application.DoEvents()
                        Threading.Thread.Sleep(10)
                    End While
                    Assert.AreEqual(3, list.Items.Count)
                    Dim onColumnClick = GetType(ListView).GetMethod("OnColumnClick", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
                    Dim unused3 = onColumnClick.Invoke(list, {New ColumnClickEventArgs(2)})
                    Assert.AreSequenceEqual(_expectedBAZ, Enumerable.Range(0, 3).Select(Function(i) list.Items(i).Text).ToArray())
                    list.Items(1).Selected = True
                    Dim unused2 = onColumnClick.Invoke(list, {New ColumnClickEventArgs(2)})
                    Assert.AreSequenceEqual(_expectedAZB, Enumerable.Range(0, 3).Select(Function(i) list.Items(i).Text).ToArray())
                    Assert.AreEqual(1, list.SelectedIndices.Count)
                    Assert.AreEqual("a.txt", list.Items(list.SelectedIndices(0)).Text)
                    Dim unused1 = onColumnClick.Invoke(list, {New ColumnClickEventArgs(5)})
                    Assert.AreSequenceEqual(_expectedBAZ, Enumerable.Range(0, 3).Select(Function(i) list.Items(i).Text).ToArray())
                    Dim unused = onColumnClick.Invoke(list, {New ColumnClickEventArgs(5)})
                    Assert.AreSequenceEqual(_expectedAZB, Enumerable.Range(0, 3).Select(Function(i) list.Items(i).Text).ToArray())
                    control.VirtualModeEnabled = Not virtualMode
                    Assert.AreSequenceEqual(_expectedAZB, Enumerable.Range(0, 3).Select(Function(i) list.Items(i).Text).ToArray())
                End Using
            Finally
                If Directory.Exists(root) Then Directory.Delete(root, True)
            End Try
        End Sub

        ''' <summary>Prüft automatisches Spaltenanpassen sowie Ordnerwechsel und Aktualisierung im virtuellen Modus.</summary>
        <STATestMethod>
        Public Sub VirtualMode_RefreshAndFolderChangeShowCurrentEntries()
            Dim root As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())
            Dim first As String = Path.Combine(root, "first")
            Dim second As String = Path.Combine(root, "second")
            Try
                Dim unused1 = Directory.CreateDirectory(first)
                Dim unused = Directory.CreateDirectory(second)
                File.WriteAllText(Path.Combine(first, "old.txt"), "old")
                File.WriteAllText(Path.Combine(second, "new.txt"), "new")
                Using form As New Form(), control As New FileList()
                    form.Controls.Add(control)
                    control.VirtualModeEnabled = True
                    control.StartFolder = first
                    form.Show()
                    control.StartFolder = second
                    control.RefreshEntries()
                    Dim list As ListView = FindControl(Of ListView)(control, "listViewEntries")
                    Dim timer As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
                    While timer.Elapsed < TimeSpan.FromSeconds(10) AndAlso list.VirtualListSize = 0
                        Application.DoEvents()
                        Threading.Thread.Sleep(10)
                    End While
                    Assert.AreEqual(1, list.VirtualListSize)
                    Assert.AreEqual("new.txt", list.Items(0).Text)
                    control.VirtualModeEnabled = False
                    Assert.AreEqual("new.txt", list.Items(0).Text)
                End Using
            Finally
                If Directory.Exists(root) Then Directory.Delete(root, True)
            End Try
        End Sub

        ''' <summary>Prüft virtuelle Darstellung, Sortierung, Größenaktualisierung und den Wechsel beider Modi.</summary>
        <STATestMethod>
        Public Sub VirtualMode_LoadsSortsAndSwitchesWithoutReload()
            Dim root As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())
            Try
                Dim unused1 = Directory.CreateDirectory(Path.Combine(root, "Ordner"))
                File.WriteAllBytes(Path.Combine(root, "Ordner", "inhalt.bin"), _10ZeroBytes)
                File.WriteAllText(Path.Combine(root, "z.txt"), "z")
                File.WriteAllText(Path.Combine(root, "a.txt"), "a")
                Using form As New Form(), control As New FileList()
                    form.Controls.Add(control)
                    control.AutoResizeColumnsEnabled = False
                    control.VirtualModeEnabled = True
                    form.Show()
                    control.StartFolder = root
                    Dim list As ListView = FindControl(Of ListView)(control, "listViewEntries")
                    Dim expected As String = 10.0.ToString("N2", Globalization.CultureInfo.CurrentCulture) & " B"
                    Dim timer As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
                    While timer.Elapsed < TimeSpan.FromSeconds(10) AndAlso (list.VirtualListSize <> 3 OrElse Not Enumerable.Range(0, list.VirtualListSize).Any(Function(i) list.Items(i).Text = "Ordner" AndAlso list.Items(i).SubItems(2).Text = expected))
                        Application.DoEvents()
                        Threading.Thread.Sleep(10)
                    End While
                    Assert.AreEqual(3, list.VirtualListSize)
                    Dim folderIndex As Int32 = Enumerable.Range(0, list.VirtualListSize).Single(Function(i) list.Items(i).Text = "Ordner")
                    Assert.AreEqual(expected, list.Items(folderIndex).SubItems(2).Text)
                    list.Items(folderIndex).Selected = True
                    Dim onColumnClick = GetType(ListView).GetMethod("OnColumnClick", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
                    Dim unused = onColumnClick.Invoke(list, {New ColumnClickEventArgs(0)})
                    Assert.AreEqual("a.txt", list.Items(0).Text)
                    Assert.AreEqual("Ordner", list.Items(1).Text)
                    Assert.AreEqual("z.txt", list.Items(2).Text)
                    Assert.AreEqual("z.txt", list.FindItemWithText("Z.").Text)
                    Assert.IsNull(list.FindItemWithText("z.", False, 0, False))
                    Assert.AreEqual("z.txt", list.FindItemWithText("z.txt", False, 0, False).Text)
                    Assert.AreEqual(1, list.SelectedIndices.Count)
                    Assert.AreEqual("Ordner", list.Items(list.SelectedIndices(0)).Text)

                    control.VirtualModeEnabled = False
                    Assert.AreEqual(3, list.Items.Count)
                    Assert.AreEqual(1, list.SelectedItems.Count)
                    Assert.AreEqual("Ordner", list.SelectedItems(0).Text)
                    control.VirtualModeEnabled = True
                    Assert.AreEqual(3, list.VirtualListSize)
                    Assert.AreEqual(1, list.SelectedIndices.Count)
                    Assert.AreEqual("Ordner", list.Items(list.SelectedIndices(0)).Text)
                    control.StartFolder = String.Empty
                    Assert.AreEqual(0, list.VirtualListSize)
                End Using
            Finally
                If Directory.Exists(root) Then Directory.Delete(root, True)
            End Try
        End Sub

        <TestMethod>
        Public Sub StartFolder_TrimsAndNormalizesNullToEmpty()
            Using control As New FileList()
                control.StartFolder = Nothing
                Assert.AreEqual(String.Empty, control.StartFolder)

                control.StartFolder = "   C:\Temp   "
                Assert.AreEqual("C:\Temp", control.StartFolder)

                control.StartFolder = "c:\temp"
                Assert.AreEqual("C:\Temp", control.StartFolder)
            End Using
        End Sub

        <TestMethod>
        Public Sub AutoResizeColumnsEnabled_CanBeToggled()
            Using control As New FileList()
                control.AutoResizeColumnsEnabled = False
                Assert.IsFalse(control.AutoResizeColumnsEnabled)

                control.AutoResizeColumnsEnabled = True
                Assert.IsTrue(control.AutoResizeColumnsEnabled)
            End Using
        End Sub

        <TestMethod>
        Public Sub ColumnOrderState_DefaultValue_ReturnsExpectedColumns()
            Dim settings = SchlumpfSoft.ControlsNET.My.MySettings.Default
            Dim original As String = settings.ListViewColumnOrder
            Try
                settings.ListViewColumnOrder = String.Empty
                Using control As New FileList()
                    Assert.AreEqual("v1;Name;Type;Size;Created;LastAccess;LastWrite", control.ColumnOrderState)
                End Using
            Finally
                settings.ListViewColumnOrder = original
                settings.Save()
            End Try
        End Sub

        <TestMethod>
        Public Sub ColumnOrderState_ApplyValidOrder_ReordersDisplayIndices()
            Using control As New FileList()
                Dim targetOrder As String = "Type;Name;Size;Created;LastAccess;LastWrite"
                control.ColumnOrderState = targetOrder

                Assert.AreEqual("v1;" & targetOrder, control.ColumnOrderState)

                Dim lv As ListView = FindControl(Of ListView)(control, "listViewEntries")
                Assert.AreEqual(0, lv.Columns(1).DisplayIndex) ' HeaderType
                Assert.AreEqual(1, lv.Columns(0).DisplayIndex) ' HeaderName
            End Using
        End Sub

        ''' <summary>Versionierte, alte und fehlerhafte Zustände werden atomar und rückwärtskompatibel behandelt.</summary>
        <STATestMethod>
        Public Sub ColumnOrderState_ValidatesVersionsAndRetainsLastValidState()
            Using form As New Form(), control As New FileList()
                form.Controls.Add(control)
                Dim expected As String = "v1;Type;Name;Size;Created;LastAccess;LastWrite"
                control.ColumnOrderState = expected
                Dim invalidStates As String() = {
                    "v2;Name;Type;Size;Created;LastAccess;LastWrite",
                    "v1;Name;Type;Size;Created;LastAccess",
                    "v1;Name;Type;Size;Created;LastAccess;Name",
                    "v1;Name;Type;Size;Created;LastAccess;Other",
                    "v1;Name;;Type;Size;Created;LastAccess;LastWrite",
                    "Name;Type;Size;Created;LastAccess;LastWrite;",
                    "v1;Name;Type;Size;Created;LastAccess;LastWrite;"}
                For Each invalid In invalidStates
                    control.ColumnOrderState = invalid
                    Assert.AreEqual(expected, control.ColumnOrderState, invalid)
                Next
                form.Show()
                Assert.AreEqual(expected, control.ColumnOrderState)
                Dim list As ListView = FindControl(Of ListView)(control, "listViewEntries")
                Dim recreate = GetType(Control).GetMethod("RecreateHandle", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
                Dim unused = recreate.Invoke(list, Nothing)
                Assert.AreEqual(expected, control.ColumnOrderState)
            End Using
        End Sub

        ''' <summary>Gespeicherte Altwerte werden beim Laden übernommen und versioniert zurückgeschrieben.</summary>
        <STATestMethod>
        Public Sub ColumnOrderState_LoadsLegacyAndPersistsVersionedState()
            Dim settings = SchlumpfSoft.ControlsNET.My.MySettings.Default
            Dim original As String = settings.ListViewColumnOrder
            Try
                settings.ListViewColumnOrder = "Type;Name;Size;Created;LastAccess;LastWrite"
                Using control As New FileList()
                    Assert.AreEqual("v1;Type;Name;Size;Created;LastAccess;LastWrite", control.ColumnOrderState)
                End Using
                Assert.AreEqual("v1;Type;Name;Size;Created;LastAccess;LastWrite", settings.ListViewColumnOrder)
                Using control As New FileList()
                    Assert.AreEqual("v1;Type;Name;Size;Created;LastAccess;LastWrite", control.ColumnOrderState)
                End Using
                settings.ListViewColumnOrder = "v9;Name;Type;Size;Created;LastAccess;LastWrite"
                Using control As New FileList()
                    Assert.AreEqual("v1;Name;Type;Size;Created;LastAccess;LastWrite", control.ColumnOrderState)
                End Using
            Finally
                settings.ListViewColumnOrder = original
                settings.Save()
            End Try
        End Sub

        <TestMethod>
        Public Sub ColumnOrderState_InvalidOrIncompleteValue_IsIgnored()
            Using control As New FileList()
                Dim originalOrder As String = control.ColumnOrderState

                control.ColumnOrderState = "Name;Type;Size"
                Assert.AreEqual(originalOrder, control.ColumnOrderState)

                control.ColumnOrderState = String.Empty
                Assert.AreEqual(originalOrder, control.ColumnOrderState)

                control.ColumnOrderState = Nothing
                Assert.AreEqual(originalOrder, control.ColumnOrderState)
            End Using
        End Sub

        <TestMethod>
        Public Sub RefreshEntries_ExecutesWithoutError()
            Using control As New FileList()
                control.RefreshEntries()
                Assert.AreEqual(String.Empty, control.StartFolder)
            End Using
        End Sub

        ''' <summary>Prüft die asynchrone Größenberechnung ohne Einbeziehung von Unterordnern.</summary>
        <STATestMethod>
        Public Sub StartFolder_LoadsDirectorySizeWithoutNestedFiles()
            Dim root As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())
            Dim folder As String = Path.Combine(root, "Ordner")
            Try
                Dim unused = Directory.CreateDirectory(Path.Combine(folder, "Unterordner"))
                File.WriteAllBytes(Path.Combine(folder, "datei.bin"), _10ZeroBytes)
                File.WriteAllBytes(Path.Combine(folder, "Unterordner", "datei.bin"), _20ZeroBytes)
                Using control As New FileList()
                    control.AutoResizeColumnsEnabled = False
                    control.StartFolder = root
                    Dim handle As IntPtr = control.Handle
                    Dim list As ListView = FindControl(Of ListView)(control, "listViewEntries")
                    Dim expected As String = 10.0.ToString("N2", Globalization.CultureInfo.CurrentCulture) & " B"
                    Dim timer As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
                    While timer.Elapsed < TimeSpan.FromSeconds(10) AndAlso (list.Items.Count <> 1 OrElse list.Items(0).SubItems(2).Text <> expected)
                        Application.DoEvents()
                        Threading.Thread.Sleep(10)
                    End While
                    Assert.AreEqual(1, list.Items.Count)
                    Assert.AreEqual("Ordner", list.Items(0).Text)
                    Assert.AreEqual(expected, list.Items(0).SubItems(2).Text)
                End Using
            Finally
                If Directory.Exists(root) Then Directory.Delete(root, True)
            End Try
        End Sub

        ''' <summary>Ein überholter Ladevorgang darf die Anzeige des neuen Ordners nicht überschreiben.</summary>
        <STATestMethod>
        Public Sub StartFolder_ChangeKeepsLatestEntries()
            Dim root As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())
            Dim first As String = Path.Combine(root, "first")
            Dim second As String = Path.Combine(root, "second")
            Try
                Dim unused1 = Directory.CreateDirectory(first)
                Dim unused = Directory.CreateDirectory(second)
                File.WriteAllText(Path.Combine(first, "old.txt"), "old")
                File.WriteAllText(Path.Combine(second, "new.txt"), "new")
                Using control As New FileList()
                    control.AutoResizeColumnsEnabled = False
                    Dim handle As IntPtr = control.Handle
                    control.StartFolder = first
                    control.StartFolder = second
                    Dim list As ListView = FindControl(Of ListView)(control, "listViewEntries")
                    Dim timer As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
                    While timer.Elapsed < TimeSpan.FromSeconds(10) AndAlso list.Items.Count = 0
                        Application.DoEvents()
                        Threading.Thread.Sleep(10)
                    End While
                    Assert.AreEqual(1, list.Items.Count)
                    Assert.AreEqual("new.txt", list.Items(0).Text)
                    control.StartFolder = String.Empty
                    Application.DoEvents()
                    Assert.AreEqual(0, list.Items.Count)
                End Using
            Finally
                If Directory.Exists(root) Then Directory.Delete(root, True)
            End Try
        End Sub

        Private Shared Function FindControl(Of T As Control)(root As Control, controlName As String) As T
            Dim result As T = TryFindControl(Of T)(root, controlName)
            If result IsNot Nothing Then
                Return result
            End If

            Assert.Fail($"Control '{controlName}' wurde nicht gefunden.")
            Return Nothing
        End Function

        Private Shared Function TryFindControl(Of T As Control)(root As Control, controlName As String) As T
            For Each child As Control In root.Controls
                If TypeOf child Is T AndAlso String.Equals(child.Name, controlName, StringComparison.Ordinal) Then
                    Return DirectCast(child, T)
                End If

                Dim nested As T = TryFindControl(Of T)(child, controlName)
                If nested IsNot Nothing Then
                    Return nested
                End If
            Next

            Return Nothing
        End Function
    End Class
End Namespace
