' --------------------------------------------------------------------------------------------------------
' Datei: FileListTests.vb
' Author: Andreas Sauer
' Datum: 15.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Windows.Forms
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.FileListControl

Namespace SchlumpfSoftControlsNET.Tests.FileListControl
    <TestClass>
    Public Class FileListTests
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

        ''' <summary>Prüft automatisches Spaltenanpassen sowie Ordnerwechsel und Aktualisierung im virtuellen Modus.</summary>
        <STATestMethod>
        Public Sub VirtualMode_RefreshAndFolderChangeShowCurrentEntries()
            Dim root As String = IO.Path.Combine(IO.Path.GetTempPath(), Guid.NewGuid().ToString())
            Dim first As String = IO.Path.Combine(root, "first")
            Dim second As String = IO.Path.Combine(root, "second")
            Try
                IO.Directory.CreateDirectory(first)
                IO.Directory.CreateDirectory(second)
                IO.File.WriteAllText(IO.Path.Combine(first, "old.txt"), "old")
                IO.File.WriteAllText(IO.Path.Combine(second, "new.txt"), "new")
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
                If IO.Directory.Exists(root) Then IO.Directory.Delete(root, True)
            End Try
        End Sub

        ''' <summary>Prüft virtuelle Darstellung, Sortierung, Größenaktualisierung und den Wechsel beider Modi.</summary>
        <STATestMethod>
        Public Sub VirtualMode_LoadsSortsAndSwitchesWithoutReload()
            Dim root As String = IO.Path.Combine(IO.Path.GetTempPath(), Guid.NewGuid().ToString())
            Try
                IO.Directory.CreateDirectory(IO.Path.Combine(root, "Ordner"))
                IO.File.WriteAllBytes(IO.Path.Combine(root, "Ordner", "inhalt.bin"), New Byte(9) {})
                IO.File.WriteAllText(IO.Path.Combine(root, "z.txt"), "z")
                IO.File.WriteAllText(IO.Path.Combine(root, "a.txt"), "a")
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
                    Dim folderIndex As Integer = Enumerable.Range(0, list.VirtualListSize).Single(Function(i) list.Items(i).Text = "Ordner")
                    Assert.AreEqual(expected, list.Items(folderIndex).SubItems(2).Text)
                    list.Items(folderIndex).Selected = True
                    Dim onColumnClick = GetType(ListView).GetMethod("OnColumnClick", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
                    onColumnClick.Invoke(list, {New ColumnClickEventArgs(0)})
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
                If IO.Directory.Exists(root) Then IO.Directory.Delete(root, True)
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
            Using control As New FileList()
                Assert.AreEqual("Name;Type;Size;Created;LastAccess;LastWrite", control.ColumnOrderState)
            End Using
        End Sub

        <TestMethod>
        Public Sub ColumnOrderState_ApplyValidOrder_ReordersDisplayIndices()
            Using control As New FileList()
                Dim targetOrder As String = "Type;Name;Size;Created;LastAccess;LastWrite"
                control.ColumnOrderState = targetOrder

                Assert.AreEqual(targetOrder, control.ColumnOrderState)

                Dim lv As ListView = FindControl(Of ListView)(control, "listViewEntries")
                Assert.AreEqual(0, lv.Columns(1).DisplayIndex) ' HeaderType
                Assert.AreEqual(1, lv.Columns(0).DisplayIndex) ' HeaderName
            End Using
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
            Dim root As String = IO.Path.Combine(IO.Path.GetTempPath(), Guid.NewGuid().ToString())
            Dim folder As String = IO.Path.Combine(root, "Ordner")
            Try
                IO.Directory.CreateDirectory(IO.Path.Combine(folder, "Unterordner"))
                IO.File.WriteAllBytes(IO.Path.Combine(folder, "datei.bin"), New Byte(9) {})
                IO.File.WriteAllBytes(IO.Path.Combine(folder, "Unterordner", "datei.bin"), New Byte(19) {})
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
                If IO.Directory.Exists(root) Then IO.Directory.Delete(root, True)
            End Try
        End Sub

        ''' <summary>Ein überholter Ladevorgang darf die Anzeige des neuen Ordners nicht überschreiben.</summary>
        <STATestMethod>
        Public Sub StartFolder_ChangeKeepsLatestEntries()
            Dim root As String = IO.Path.Combine(IO.Path.GetTempPath(), Guid.NewGuid().ToString())
            Dim first As String = IO.Path.Combine(root, "first")
            Dim second As String = IO.Path.Combine(root, "second")
            Try
                IO.Directory.CreateDirectory(first)
                IO.Directory.CreateDirectory(second)
                IO.File.WriteAllText(IO.Path.Combine(first, "old.txt"), "old")
                IO.File.WriteAllText(IO.Path.Combine(second, "new.txt"), "new")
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
                If IO.Directory.Exists(root) Then IO.Directory.Delete(root, True)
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
