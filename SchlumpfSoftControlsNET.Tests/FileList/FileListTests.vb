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
Imports SchlumpfSoft.ControlsNET.FileListControl.FileList

Namespace SchlumpfSoftControlsNET.Tests.FileListControl

	<TestClass>
	<OSCondition(OperatingSystems.Windows)>
	Public Class FileListTests
		''' <summary>Bewahrt die ursprüngliche Benutzereinstellung während eines Tests auf.</summary>
		Private _originalColumnOrder As String

		''' <summary>Stellt den von MSTest bereitgestellten Testkontext einschließlich des Abbruchtokens bereit.</summary>
		Public Property TestContext As TestContext

		''' <summary>Erfasst die Einstellung vor jedem Test, da Controls sie beim Freigeben speichern.</summary>
		<TestInitialize>
		Public Sub CaptureColumnOrderSetting()
			Me._originalColumnOrder = SchlumpfSoft.ControlsNET.My.MySettings.Default.ListViewColumnOrder
			SchlumpfSoft.ControlsNET.My.MySettings.Default.ListViewColumnOrder = String.Empty
		End Sub

		''' <summary>Prüft das native Spaltenkopfmenü, seine Zustände und das erneute Anbinden nach Handle-Neuerzeugung.</summary>
		<STATestMethod>
		Public Sub ColumnMenu_OpensForHeaderAndPersistsVisibility()
			Dim settings = SchlumpfSoft.ControlsNET.My.MySettings.Default
			Using form As New Form(), control As New FileList()
				control.AutoResizeColumnsEnabled = False
				form.Controls.Add(control)
				Dim custom As FileListColumn = control.AddCustomColumn("Extra", "Extra & Details", 90, Function(info) info.Name)
				control.SetColumnDisplayIndex(custom.Key, 1)
				form.Show()
				Dim list As ListView = FindControl(Of ListView)(control, "listViewEntries")
				Dim field = GetType(FileList).GetField("_columnMenu", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
				Dim menu As ContextMenuStrip = DirectCast(field.GetValue(control), ContextMenuStrip)
				Dim header As IntPtr = NativeMethods.SendMessage(list.Handle, NativeMethods.LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero)
				Assert.AreNotEqual(IntPtr.Zero, header)
				Dim unused = NativeMethods.SendMessage(list.Handle, &H7B, list.Handle, New IntPtr(-1))
				Assert.IsFalse(menu.Visible)
				unused = NativeMethods.SendMessage(header, &H7B, header, New IntPtr(-1))
				Assert.IsTrue(menu.Visible)
				Assert.HasCount(7, menu.Items)
				Dim nameItem As ToolStripMenuItem = DirectCast(menu.Items(0), ToolStripMenuItem)
				Dim customItem As ToolStripMenuItem = DirectCast(menu.Items(1), ToolStripMenuItem)
				Assert.IsFalse(nameItem.Enabled)
				Assert.IsTrue(nameItem.Checked)
				Assert.AreEqual("Extra", customItem.Tag)
				Assert.IsTrue(customItem.Checked)
				customItem.PerformClick()
				Assert.IsFalse(custom.Visible)
				Assert.StartsWith("v2;", settings.ListViewColumnOrder)
				menu.Close()
				Dim recreate = GetType(Control).GetMethod("RecreateHandle", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
				unused = recreate.Invoke(list, Nothing)
				header = NativeMethods.SendMessage(list.Handle, NativeMethods.LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero)
				unused = NativeMethods.SendMessage(list.Handle, &H7B, header, New IntPtr(-1))
				Assert.IsTrue(menu.Visible)
				customItem = DirectCast(menu.Items(1), ToolStripMenuItem)
				Assert.IsFalse(customItem.Checked)
				customItem.PerformClick()
				Assert.IsTrue(custom.Visible)
				menu.Close()
				form.Activate()
				Dim focused As Boolean = list.Focus()
				Application.DoEvents()
				Assert.IsTrue(list.Focused)
				Dim processKey = GetType(FileList).GetMethod("ProcessCmdKey", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
				Dim arguments As Object() = {Message.Create(list.Handle, 0, IntPtr.Zero, IntPtr.Zero), Keys.Control Or Keys.Shift Or Keys.F10}
				Dim handled As Boolean = CBool(processKey.Invoke(control, arguments))
				Assert.IsTrue(handled)
				Assert.IsTrue(menu.Visible)
				menu.Close()
			End Using
		End Sub

		''' <summary>Ungültige Schlüssel dürfen keine benutzerdefinierte Spalte registrieren.</summary>
		''' <param name="key">Der zu prüfende ungültige Schlüssel.</param>
		<STATestMethod>
		<DataRow(Nothing)>
		<DataRow("")>
		<DataRow(" ")>
		<DataRow(" Extra")>
		<DataRow("Extra ")>
		<DataRow("Ex;tra")>
		<DataRow("name")>
		Public Sub AddCustomColumn_InvalidKeyIsRejected(key As String)
			Using control As New FileList()
				Dim exception As ArgumentException = Assert.ThrowsExactly(Of ArgumentException)(
					Sub()
						Dim unused = control.AddCustomColumn(key, "Extra", 80, Function(info) info.Name)
					End Sub)
				Assert.AreEqual("key", exception.ParamName)
				Assert.HasCount(6, control.Columns)
			End Using
		End Sub

		''' <summary>Nullargumente und ungültige Grenzen werden vor einer Spaltenänderung abgelehnt.</summary>
		<STATestMethod>
		Public Sub Columns_NullArgumentsAndInvalidBoundsAreRejected()
			Using control As New FileList()
				Dim missingHeader = Assert.ThrowsExactly(Of ArgumentNullException)(
					Sub()
						Dim unused = control.AddCustomColumn("Extra", Nothing, 80, Function(info) info.Name)
					End Sub)
				Dim missingProvider = Assert.ThrowsExactly(Of ArgumentNullException)(
					Sub()
						Dim unused = control.AddCustomColumn("Extra", "Extra", 80, Nothing)
					End Sub)
				Dim invalidWidth = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(
					Sub()
						Dim unused = control.AddCustomColumn("Extra", "Extra", 0, Function(info) info.Name)
					End Sub)
				Dim missingRemovalKey = Assert.ThrowsExactly(Of ArgumentNullException)(
					Sub()
						Dim unused = control.RemoveCustomColumn(Nothing)
					End Sub)
				Dim missingVisibleKey = Assert.ThrowsExactly(Of ArgumentNullException)(Sub() control.SetColumnVisible(Nothing, True))
				Dim missingWidthKey = Assert.ThrowsExactly(Of ArgumentNullException)(Sub() control.SetColumnWidth(Nothing, 80))
				Dim missingIndexKey = Assert.ThrowsExactly(Of ArgumentNullException)(Sub() control.SetColumnDisplayIndex(Nothing, 0))
				Dim negativeIndex = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() control.SetColumnDisplayIndex("Type", -1))
				Dim excessiveIndex = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() control.SetColumnDisplayIndex("Type", control.Columns.Count))
				Assert.AreEqual("headerText", missingHeader.ParamName)
				Assert.AreEqual("valueProvider", missingProvider.ParamName)
				Assert.AreEqual("width", invalidWidth.ParamName)
				Assert.AreEqual("key", missingRemovalKey.ParamName)
				Assert.AreEqual("key", missingVisibleKey.ParamName)
				Assert.AreEqual("key", missingWidthKey.ParamName)
				Assert.AreEqual("key", missingIndexKey.ParamName)
				Assert.AreEqual("displayIndex", negativeIndex.ParamName)
				Assert.AreEqual("displayIndex", excessiveIndex.ParamName)
				Assert.IsFalse(control.RemoveCustomColumn("Name"))
				Assert.IsFalse(control.RemoveCustomColumn("Unknown"))
				Assert.HasCount(6, control.Columns)
			End Using
		End Sub

		''' <summary>Prüft Callback-Werte und Spaltenänderungen bei bereits geladenen Einträgen in beiden Listenmodi.</summary>
		''' <param name="virtualMode">Gibt den zu prüfenden Darstellungsmodus an.</param>
		<STATestMethod>
		<DataRow(False)>
		<DataRow(True)>
		Public Sub CustomColumn_RegistersDisplaysAndRemovesValues(virtualMode As Boolean)
			Dim root As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())
			Try
				Dim unused = Directory.CreateDirectory(root)
				File.WriteAllText(Path.Combine(root, "file.txt"), "content")
				Using control As New FileList()
					control.AutoResizeColumnsEnabled = False
					control.VirtualModeEnabled = virtualMode
					Dim handle As IntPtr = control.Handle
					control.StartFolder = root
					Dim list As ListView = FindControl(Of ListView)(control, "listViewEntries")
					Dim timer As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
					While timer.Elapsed < TimeSpan.FromSeconds(10) AndAlso list.Items.Count = 0
						Application.DoEvents()
						Threading.Thread.Sleep(10)
					End While
					Assert.HasCount(1, list.Items)
					Dim column As FileListColumn = control.AddCustomColumn("Extension", "Endung", 80, Function(info) info.Extension)
					Assert.AreEqual(".txt", list.Items(0).SubItems(6).Text)
					Assert.HasCount(7, control.Columns)
					control.SetColumnVisible("Extension", False)
					Assert.IsFalse(column.Visible)
					Assert.AreEqual(0, list.Columns(6).Width)
					control.SetColumnWidth("Extension", 95)
					control.SetColumnVisible("Extension", True)
					Assert.AreEqual(95, list.Columns(6).Width)
					Assert.IsTrue(control.RemoveCustomColumn("Extension"))
					Assert.HasCount(6, list.Columns)
					Assert.AreEqual("file.txt", list.Items(0).Text)
				End Using
			Finally
				If Directory.Exists(root) Then Directory.Delete(root, True)
			End Try
		End Sub

		''' <summary>Verhindert doppelte Schlüssel und das Ausblenden der Namensspalte.</summary>
		<STATestMethod>
		Public Sub Columns_InvalidConfigurationIsRejected()
			Using control As New FileList()
				Dim duplicate = Assert.ThrowsExactly(Of ArgumentException)(
					Sub()
						Dim unused = control.AddCustomColumn("Name", "Name", 80, Function(info) info.Name)
					End Sub)
				Dim hiddenName = Assert.ThrowsExactly(Of ArgumentException)(Sub() control.SetColumnVisible("Name", False))
				Dim invalidWidth = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Sub() control.SetColumnWidth("Type", 0))
				Assert.HasCount(6, control.Columns)
			End Using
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
					Assert.HasCount(1, list.Items)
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

		''' <summary>Erwartete Reihenfolge eigener Texte bei aufsteigender Sortierung.</summary>
		Private Shared ReadOnly _customAscending As String() = {"e.txt", "n.txt", "a.txt", "z.txt", "b.txt"}

		''' <summary>Erwartete Reihenfolge eigener Texte bei absteigender Sortierung.</summary>
		Private Shared ReadOnly _customDescending As String() = {"b.txt", "a.txt", "z.txt", "e.txt", "n.txt"}

		''' <summary>Erwartete aufsteigende Namensreihenfolge nach Entfernen der Sortierspalte.</summary>
		Private Shared ReadOnly _customNameAscending As String() = {"a.txt", "b.txt", "e.txt", "n.txt", "z.txt"}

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
				Assert.HasCount(6, lv.Columns)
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
					Assert.StartsWith("v2;", settings.ListViewColumnOrder)
					Using restored As New FileList()
						Assert.AreEqual(expected, restored.ColumnOrderState)
					End Using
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
					Assert.HasCount(3, list.Items)
					Dim onColumnClick = GetType(ListView).GetMethod("OnColumnClick", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
					Dim unused3 = onColumnClick.Invoke(list, {New ColumnClickEventArgs(2)})
					Assert.AreSequenceEqual(_expectedBAZ, Enumerable.Range(0, 3).Select(Function(i) list.Items(i).Text).ToArray())
					list.Items(1).Selected = True
					Dim unused2 = onColumnClick.Invoke(list, {New ColumnClickEventArgs(2)})
					Assert.AreSequenceEqual(_expectedAZB, Enumerable.Range(0, 3).Select(Function(i) list.Items(i).Text).ToArray())
					Assert.HasCount(1, list.SelectedIndices)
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

		''' <summary>Prüft Callback-Cache, Fehlertoleranz und Sortierverhalten eigener Spalten in beiden Listenmodi.</summary>
		''' <param name="virtualMode">Gibt den zu prüfenden Darstellungsmodus an.</param>
		<STATestMethod>
		<DataRow(False)>
		<DataRow(True)>
		Public Sub CustomColumn_SortsCachedValuesAndHandlesFailures(virtualMode As Boolean)
			Dim root As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())
			Using messages As New StringWriter(), listener As New Diagnostics.TextWriterTraceListener(messages)
				Dim unused1 = Diagnostics.Trace.Listeners.Add(listener)
				Try
					Dim unused = Directory.CreateDirectory(root)
					For Each name As String In _customNameAscending
						File.WriteAllText(Path.Combine(root, name), "content")
					Next
					Using form As New Form(), control As New FileList()
						control.AutoResizeColumnsEnabled = False
						control.VirtualModeEnabled = virtualMode
						form.Controls.Add(control)
						Dim failure As System.Runtime.ExceptionServices.ExceptionDispatchInfo = Nothing
						Dim completed As Boolean = False
						' Eine echte Nachrichtenschleife erhält den WinForms-Kontext auch nach asynchronem Warten.
						Dim verify As Func(Of Threading.Tasks.Task) = Async Function()
																		  control.StartFolder = root
																		  Dim list As ListView = FindControl(Of ListView)(control, "listViewEntries")
																		  Dim timer As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
																		  While timer.Elapsed < TimeSpan.FromSeconds(10) AndAlso list.Items.Count <> 5
																			  Await Task.Delay(10, Me.TestContext.CancellationToken)
																		  End While
																		  Assert.HasCount(5, list.Items)
																		  Dim calls As Int32 = 0
																		  Dim column As FileListColumn = control.AddCustomColumn("CallbackTest", "Test", 100,
								Function(info)
									calls += 1
									Select Case info.Name
										Case "e.txt"
											Throw New InvalidOperationException("CallbackTest failure")
										Case "n.txt"
											Return Nothing
										Case "b.txt"
											Return "Zulu"
										Case Else
											Return "alpha"
									End Select
								End Function)
																		  Assert.AreEqual(5, calls)
																		  listener.Flush()
																		  Assert.Contains("CallbackTest failure", messages.ToString())
																		  control.SetColumnDisplayIndex(column.Key, 1)
																		  Dim onColumnClick = GetType(ListView).GetMethod("OnColumnClick", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
																		  Dim clicked = onColumnClick.Invoke(list, {New ColumnClickEventArgs(6)})
																		  Assert.AreSequenceEqual(_customAscending, Enumerable.Range(0, 5).Select(Function(i) list.Items(i).Text).ToArray())
																		  Assert.AreEqual(String.Empty, list.Items(0).SubItems(6).Text)
																		  Assert.AreEqual(String.Empty, list.Items(1).SubItems(6).Text)
																		  list.Items(2).Selected = True
																		  clicked = onColumnClick.Invoke(list, {New ColumnClickEventArgs(6)})
																		  Assert.AreSequenceEqual(_customDescending, Enumerable.Range(0, 5).Select(Function(i) list.Items(i).Text).ToArray())
																		  Assert.AreEqual("a.txt", list.Items(list.SelectedIndices(0)).Text)
																		  control.SetColumnVisible(column.Key, False)
																		  control.VirtualModeEnabled = Not virtualMode
																		  Assert.AreSequenceEqual(_customDescending, Enumerable.Range(0, 5).Select(Function(i) list.Items(i).Text).ToArray())
																		  Assert.AreEqual("a.txt", list.Items(list.SelectedIndices(0)).Text)
																		  Assert.AreEqual(5, calls)
																		  Assert.IsNotNull(TryCast(Threading.SynchronizationContext.Current, WindowsFormsSynchronizationContext))
																		  control.RefreshEntries()
																		  timer.Restart()
																		  While timer.Elapsed < TimeSpan.FromSeconds(10) AndAlso calls <> 10
																			  Await Task.Delay(10, Me.TestContext.CancellationToken)
																		  End While
																		  Assert.AreEqual(10, calls)
																		  Assert.AreSequenceEqual(_customDescending, Enumerable.Range(0, 5).Select(Function(i) list.Items(i).Text).ToArray())
																		  Assert.IsTrue(control.RemoveCustomColumn(column.Key))
																		  Assert.AreSequenceEqual(_customNameAscending, Enumerable.Range(0, 5).Select(Function(i) list.Items(i).Text).ToArray())
																		  Assert.AreEqual(10, calls)
																	  End Function
						AddHandler form.Shown, Async Sub(sender, args)
												   Try
													   Await verify()
													   completed = True
												   Catch ex As Exception
													   ' Fehler nach Ende der Nachrichtenschleife an MSTest weitergeben, statt einen Dialog zu öffnen.
													   failure = System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex)
												   Finally
													   form.Close()
												   End Try
											   End Sub
						Application.Run(form)
						If failure IsNot Nothing Then failure.Throw()
						Assert.IsTrue(completed)
					End Using
				Finally
					Diagnostics.Trace.Listeners.Remove(listener)
					If Directory.Exists(root) Then Directory.Delete(root, True)
				End Try
			End Using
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
					Assert.HasCount(1, list.SelectedIndices)
					Assert.AreEqual("Ordner", list.Items(list.SelectedIndices(0)).Text)

					control.VirtualModeEnabled = False
					Assert.HasCount(3, list.Items)
					Assert.HasCount(1, list.SelectedItems)
					Assert.AreEqual("Ordner", list.SelectedItems(0).Text)
					control.VirtualModeEnabled = True
					Assert.AreEqual(3, list.VirtualListSize)
					Assert.HasCount(1, list.SelectedIndices)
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

		''' <summary>Prüft, dass fehlerhafte gespeicherte Konfigurationen vollständig verworfen werden.</summary>
		''' <param name="replacement">Der fehlerhafte gespeicherte Spalteneintrag.</param>
		<STATestMethod>
		<DataRow("TmFtZQ==,1,0")>
		<DataRow("TmFtZQ==,1,-1")>
		<DataRow("TmFtZQ==,1,2147483648")>
		<DataRow("TmFtZQ==,2,175")>
		<DataRow("TmFtZQ==,1,175;VHlwZQ==,1,60")>
		<DataRow("!!!!,1,175")>
		<DataRow("/w==,1,175")>
		<DataRow("bmFtZQ==,1,175")>
		Public Sub ColumnConfiguration_InvalidEntriesAreRejectedAtomically(replacement As String)
			Dim settings = SchlumpfSoft.ControlsNET.My.MySettings.Default
			Using control As New FileList()
				control.AutoResizeColumnsEnabled = False
				control.SetColumnWidth("Name", 175)
				control.SetColumnDisplayIndex("Type", 0)
			End Using
			Dim validState As String = settings.ListViewColumnOrder
			Assert.Contains("TmFtZQ==,1,175", validState)
			settings.ListViewColumnOrder = validState.Replace("TmFtZQ==,1,175", replacement, StringComparison.Ordinal)
			Using restored As New FileList()
				restored.AutoResizeColumnsEnabled = False
				Assert.AreEqual("v1;Name;Type;Size;Created;LastAccess;LastWrite", restored.ColumnOrderState)
				Assert.IsTrue(restored.Columns(0).Visible)
				Assert.AreEqual(120, restored.Columns(0).Width)
			End Using
		End Sub

		''' <summary>Prüft die Reihenfolge bei späterer Registrierung vor der Handle-Erzeugung.</summary>
		<STATestMethod>
		Public Sub ColumnOrderState_PreservesOrderWhenCustomColumnAddedBeforeHandle()
			Using form As New Form(), control As New FileList()
				control.AutoResizeColumnsEnabled = False
				control.ColumnOrderState = "v1;Type;Name;Size;Created;LastAccess;LastWrite"
				Dim column As FileListColumn = control.AddCustomColumn("Extra", "Extra", 80, Function(info) info.Name)
				Dim expected As String = "v1;Type;Name;Size;Created;LastAccess;LastWrite;Extra"
				Assert.AreEqual(expected, control.ColumnOrderState)
				form.Controls.Add(control)
				form.Show()
				Assert.AreEqual(expected, control.ColumnOrderState)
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
				Assert.StartsWith("v2;", settings.ListViewColumnOrder)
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

		''' <summary>Stellt Reihenfolge, Breite und Sichtbarkeit auch nach verspäteter Spaltenregistrierung wieder her.</summary>
		<STATestMethod>
		Public Sub ColumnConfiguration_RestoresDeferredCustomColumns()
			Dim settings = SchlumpfSoft.ControlsNET.My.MySettings.Default
			Using control As New FileList()
				control.AutoResizeColumnsEnabled = False
				Dim first As FileListColumn = control.AddCustomColumn("First", "Erste", 80, Function(info) info.Name)
				Dim second As FileListColumn = control.AddCustomColumn("Second", "Zweite", 90, Function(info) info.Extension)
				control.SetColumnDisplayIndex(first.Key, 1)
				control.SetColumnDisplayIndex(second.Key, 2)
				control.SetColumnWidth(first.Key, 150)
				control.SetColumnVisible(first.Key, False)
				control.SetColumnWidth("Type", 130)
			End Using
			Assert.StartsWith("v2;", settings.ListViewColumnOrder)
			Using partiallyRestored As New FileList()
				Assert.IsTrue(partiallyRestored.AutoResizeColumnsEnabled)
				partiallyRestored.AutoResizeColumnsEnabled = False
				Dim second As FileListColumn = partiallyRestored.AddCustomColumn("Second", "Zweite", 20, Function(info) info.Extension)
				Assert.AreEqual(90, second.Width)
				partiallyRestored.SetColumnWidth("Type", 140)
			End Using
			Using restored As New FileList()
				restored.AutoResizeColumnsEnabled = False
				Dim second As FileListColumn = restored.AddCustomColumn("Second", "Zweite", 20, Function(info) info.Extension)
				Dim first As FileListColumn = restored.AddCustomColumn("First", "Erste", 20, Function(info) info.Name)
				Assert.IsFalse(first.Visible)
				Assert.AreEqual(150, first.Width)
				Assert.AreEqual(90, second.Width)
				Assert.AreEqual(140, restored.Columns(1).Width)
				Assert.AreEqual("v1;Name;First;Second;Type;Size;Created;LastAccess;LastWrite", restored.ColumnOrderState)
				restored.SetColumnVisible("First", True)
				Assert.AreEqual(150, first.Width)
			End Using
		End Sub

		''' <summary>Stellt benutzerdefinierte Spalten unabhängig von der Groß- und Kleinschreibung ihres gespeicherten Schlüssels wieder her.</summary>
		<STATestMethod>
		Public Sub ColumnConfiguration_RestoresCustomColumnWithDifferentKeyCasing()
			Using control As New FileList()
				control.AutoResizeColumnsEnabled = False
				Dim column As FileListColumn = control.AddCustomColumn("Extra", "Extra", 80, Function(info) info.Name)
				control.SetColumnDisplayIndex(column.Key, 1)
				control.SetColumnWidth(column.Key, 155)
				control.SetColumnVisible(column.Key, False)
				control.SetColumnWidth("Type", 135)
			End Using
			Using restored As New FileList()
				restored.AutoResizeColumnsEnabled = False
				Dim column As FileListColumn = restored.AddCustomColumn("extra", "Extra", 20, Function(info) info.Name)
				Assert.IsFalse(column.Visible)
				Assert.AreEqual(155, column.Width)
				Assert.AreEqual("v1;Name;extra;Type;Size;Created;LastAccess;LastWrite", restored.ColumnOrderState)
			End Using
			Using restoredAgain As New FileList()
				Assert.IsTrue(restoredAgain.AutoResizeColumnsEnabled)
				restoredAgain.AutoResizeColumnsEnabled = False
				Dim column As FileListColumn = restoredAgain.AddCustomColumn("EXTRA", "Extra", 20, Function(info) info.Name)
				Assert.IsFalse(column.Visible)
				Assert.AreEqual(155, column.Width)
				Assert.AreEqual(135, restoredAgain.Columns(1).Width)
				Assert.AreEqual("v1;Name;EXTRA;Type;Size;Created;LastAccess;LastWrite", restoredAgain.ColumnOrderState)
				Assert.IsTrue(restoredAgain.RemoveCustomColumn("EXTRA"))
			End Using
			Using afterRemoval As New FileList()
				afterRemoval.AutoResizeColumnsEnabled = False
				Dim column As FileListColumn = afterRemoval.AddCustomColumn("Extra", "Extra", 45, Function(info) info.Name)
				Assert.IsTrue(column.Visible)
				Assert.AreEqual(45, column.Width)
				Assert.AreEqual(135, afterRemoval.Columns(1).Width)
			End Using
		End Sub

		''' <summary>Prüft den Vorrang der automatischen Anpassung gegenüber gespeicherten Breiten in beiden Listenmodi.</summary>
		''' <param name="virtualMode">Gibt den zu prüfenden Darstellungsmodus an.</param>
		''' <param name="autoResize">Gibt an, ob die Breite automatisch angepasst wird.</param>
		<STATestMethod>
		<DataRow(False, False)>
		<DataRow(False, True)>
		<DataRow(True, False)>
		<DataRow(True, True)>
		Public Sub ColumnConfiguration_AutoResizeRespectsSavedWidths(virtualMode As Boolean, autoResize As Boolean)
			Dim root As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())
			Try
				Dim unused = Directory.CreateDirectory(root)
				File.WriteAllText(Path.Combine(root, "file.txt"), "content")
				Using control As New FileList()
					control.AutoResizeColumnsEnabled = False
					control.SetColumnWidth("Name", 1000)
					control.SetColumnWidth("Type", 850)
					control.SetColumnVisible("Type", False)
					Dim custom As FileListColumn = control.AddCustomColumn("Extra", "Extra", 900, Function(info) info.Name)
					Dim hidden As FileListColumn = control.AddCustomColumn("Hidden", "Versteckt", 950, Function(info) info.Name)
					control.SetColumnVisible(hidden.Key, False)
				End Using
				Using form As New Form(), restored As New FileList()
					Assert.IsTrue(restored.AutoResizeColumnsEnabled)
					restored.AutoResizeColumnsEnabled = autoResize
					restored.VirtualModeEnabled = virtualMode
					form.Controls.Add(restored)
					form.Show()
					restored.StartFolder = root
					Dim list As ListView = FindControl(Of ListView)(restored, "listViewEntries")
					Dim timer As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
					While timer.Elapsed < TimeSpan.FromSeconds(10) AndAlso list.Items.Count = 0
						Application.DoEvents()
						Threading.Thread.Sleep(10)
					End While
					Assert.HasCount(1, list.Items)
					Assert.IsFalse(restored.Columns(1).Visible)
					Assert.AreEqual(850, restored.Columns(1).Width)
					If autoResize Then
						Assert.AreNotEqual(1000, restored.Columns(0).Width)
					Else
						Assert.AreEqual(1000, restored.Columns(0).Width)
					End If
					Dim custom As FileListColumn = restored.AddCustomColumn("Extra", "Extra", 20, Function(info) info.Name)
					Dim hidden As FileListColumn = restored.AddCustomColumn("Hidden", "Versteckt", 20, Function(info) info.Name)
					Assert.IsFalse(hidden.Visible)
					Assert.AreEqual(950, hidden.Width)
					If autoResize Then
						Assert.AreNotEqual(900, custom.Width)
					Else
						Assert.AreEqual(900, custom.Width)
					End If
					restored.SetColumnVisible("Type", True)
					If autoResize Then
						Assert.AreNotEqual(850, restored.Columns(1).Width)
					Else
						Assert.AreEqual(850, restored.Columns(1).Width)
					End If
				End Using
			Finally
				If Directory.Exists(root) Then Directory.Delete(root, True)
			End Try
		End Sub

		''' <summary>Ungültige v2-Konfigurationen werden vollständig verworfen.</summary>
		<STATestMethod>
		Public Sub ColumnConfiguration_InvalidStateDoesNotPartiallyApply()
			Dim settings = SchlumpfSoft.ControlsNET.My.MySettings.Default
			Using control As New FileList()
				control.SetColumnWidth("Name", 175)
			End Using
			settings.ListViewColumnOrder = settings.ListViewColumnOrder.Replace("TmFtZQ==,1,175", "TmFtZQ==,0,175", StringComparison.Ordinal)
			Using restored As New FileList()
				Assert.IsTrue(restored.AutoResizeColumnsEnabled)
				Assert.IsTrue(restored.Columns(0).Visible)
				Assert.AreEqual(120, restored.Columns(0).Width)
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
					Assert.HasCount(1, list.Items)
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
					Assert.HasCount(1, list.Items)
					Assert.AreEqual("new.txt", list.Items(0).Text)
					control.StartFolder = String.Empty
					Application.DoEvents()
					Assert.IsEmpty(list.Items)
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
