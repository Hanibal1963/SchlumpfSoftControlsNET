' --------------------------------------------------------------------------------------------------------
' Datei: IniFileTests.vb
' Author: Andreas Sauer
' Datum: 15.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.IO
Imports System.Text
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.IniFileControl

Namespace SchlumpfSoftControlsNET.Tests.IniFileControl
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public Class IniFileTests

        ''' <summary>Erwartete Kommentare und Namen aus der Beispiel-INI-Datei.</summary>
        Private Shared ReadOnly _sampleHeader As String() = {"Header comment", "Second header line"}

        ''' <summary>Erwartete Abschnittsnamen der Beispiel-INI-Datei.</summary>
        Private Shared ReadOnly _sampleSections As String() = {"General", "Other"}

        ''' <summary>Erwarteter Kommentar des Beispielabschnitts.</summary>
        Private Shared ReadOnly _sampleSectionComment As String() = {"Section comment"}

        ''' <summary>Erwartete Eintragsnamen des Beispielabschnitts.</summary>
        Private Shared ReadOnly _sampleEntryNames As String() = {"Name", "Connection", "Blank"}

        ''' <summary>Inhalt und erwarteter Abschnitt der Ersatzdatei.</summary>
        Private Shared ReadOnly _replacementFileLines As String() = {"[Replacement]", "Key = new"}

        ''' <summary>Erwarteter Abschnitt nach Laden der Ersatzdatei.</summary>
        Private Shared ReadOnly _replacementSections As String() = {"Replacement"}

        ''' <summary>Kommentarzeilen für den Test der Kommentaränderung.</summary>
        Private Shared ReadOnly _updatedHeader As String() = {"Updated header", "Second line"}

        ''' <summary>Abschnittskommentar für den Test der Kommentaränderung.</summary>
        Private Shared ReadOnly _updatedSection As String() = {"Updated section"}

        ''' <summary>Erwartete Einträge für den ListEdit-Test.</summary>
        Private Shared ReadOnly _expectedListItems As String() = {"General", "Database"}

        ''' <summary>Abschnitte der deutschen Beispieldatei.</summary>
        Private Shared ReadOnly _germanSections As String() = {"Allgemein", "Datenbank", "Logging"}

        ''' <summary>Abschnitte nach Umbenennung des ersten Abschnitts.</summary>
        Private Shared ReadOnly _renamedGermanSections As String() = {"Application", "Datenbank", "Logging"}

        ''' <summary>Kommentar des allgemeinen Beispielabschnitts.</summary>
        Private Shared ReadOnly _germanSectionComment As String() = {"Anwendungsname und Version"}

        ''' <summary>Einträge des allgemeinen Beispielabschnitts.</summary>
        Private Shared ReadOnly _germanEntryNames As String() = {"AppName", "Version"}

        ''' <summary>Erwartete Kommentarzeilen des Ereignistests.</summary>
        Private Shared ReadOnly _expectedEventComment As String() = {"first", "second"}

        Private _tempDirectory As String = String.Empty

        <TestInitialize>
        Public Sub CreateTemporaryDirectory()

            Me._tempDirectory = Path.Combine(Path.GetTempPath(), $"IniFileTests_{Guid.NewGuid():N}")
            Dim unused = Directory.CreateDirectory(Me._tempDirectory)

        End Sub

        ''' <summary>Prüft, dass AutoSave vor dem Strukturereignis abgeschlossen ist und Handlerfehler durchgereicht werden.</summary>
        <TestMethod>
        Public Sub StructureChanged_AutoSaveCompletesBeforeEventAndHandlerErrorPropagates()

            Dim filePath As String = Path.Combine(Me._tempDirectory, "structure.ini")
            Using ini As New IniFile()
                ini.CreateNewFile()
                ini.SaveFileAs(filePath)
                ini.AutoSave = True
                Dim handler As IniFile.StructureChangedEventHandler = Sub(sender, e)
                                                                          Assert.IsTrue(ini.FileSaved)
                                                                          Assert.IsFalse(ini.IsSectionDirty("Saved"))
                                                                          Assert.Contains("[Saved]", File.ReadAllText(filePath))
                                                                          Throw New InvalidOperationException("structure handler")
                                                                      End Sub
                AddHandler ini.StructureChanged, handler
                Dim unused = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() ini.AddSection("Saved"))
                Assert.Contains("Saved", ini.GetSectionNames())
                Assert.IsTrue(ini.FileSaved)
                RemoveHandler ini.StructureChanged, handler
            End Using

        End Sub

        ''' <summary>Prüft Reihenfolge und Nutzdaten aller sechs Strukturänderungen.</summary>
        <TestMethod>
        Public Sub StructureChanged_ReportsSectionAndEntryChangesAfterContentChanged()

            Using ini As New IniFile()
                ini.CreateNewFile()
                Dim order As New List(Of String)
                Dim changes As New List(Of IniStructureChangedEventArgs)
                AddHandler ini.FileContentChanged, Sub(sender, e) order.Add("content")
                AddHandler ini.StructureChanged, Sub(sender, e)
                                                     Assert.AreSame(ini, sender)
                                                     order.Add("structure")
                                                     changes.Add(e)
                                                 End Sub

                ini.AddSection("S")
                ini.AddEntry("S", "A")
                ini.RenameEntry("S", "A", "B")
                ini.DeleteEntry("S", "B")
                ini.RenameSection("S", "T")
                ini.DeleteSection("T")

                Assert.HasCount(12, order)
                For index As Int32 = 0 To 10 Step 2
                    Assert.AreEqual("content", order(index))
                    Assert.AreEqual("structure", order(index + 1))
                Next
                Assert.HasCount(6, changes)
                AssertStructureChange(changes(0), IniStructureChangeAction.Added, IniStructureElementType.Section, Nothing, Nothing, "S")
                AssertStructureChange(changes(1), IniStructureChangeAction.Added, IniStructureElementType.Entry, "S", Nothing, "A")
                AssertStructureChange(changes(2), IniStructureChangeAction.Renamed, IniStructureElementType.Entry, "S", "A", "B")
                AssertStructureChange(changes(3), IniStructureChangeAction.Deleted, IniStructureElementType.Entry, "S", "B", Nothing)
                AssertStructureChange(changes(4), IniStructureChangeAction.Renamed, IniStructureElementType.Section, Nothing, "S", "T")
                AssertStructureChange(changes(5), IniStructureChangeAction.Deleted, IniStructureElementType.Section, Nothing, "T", Nothing)
            End Using

        End Sub

        ''' <summary>Vergleicht sämtliche öffentlichen Felder eines Strukturereignisses.</summary>
        Private Shared Sub AssertStructureChange(actual As IniStructureChangedEventArgs, action As IniStructureChangeAction, elementType As IniStructureElementType, section As String, oldName As String, newName As String)

            Assert.AreEqual(action, actual.Action)
            Assert.AreEqual(elementType, actual.ElementType)
            Assert.AreEqual(section, actual.SectionName)
            Assert.AreEqual(oldName, actual.OldName)
            Assert.AreEqual(newName, actual.NewName)

        End Sub

        ''' <summary>Prüft, dass Konflikte, leere Löschungen und Fehler kein Strukturereignis auslösen.</summary>
        <TestMethod>
        Public Sub StructureChanged_ExcludesConflictsNoOpsAndFailedNotifications()

            Using ini As New IniFile()
                ini.CreateNewFile()
                Dim count As Int32 = 0
                AddHandler ini.StructureChanged, Sub(sender, e) count += 1
                ini.AddSection("Allgemein")
                ini.AddEntry("Allgemein", "AppName")
                ini.DeleteEntry("Allgemein", "Missing")
                ini.DeleteSection("Missing")
                Assert.AreEqual(0, count)

                Dim handler As IniFile.FileContentChangedEventHandler = Sub(sender, e) Throw New InvalidOperationException("handler")
                AddHandler ini.FileContentChanged, handler
                Dim unused = Assert.ThrowsExactly(Of InvalidOperationException)(Sub() ini.AddSection("Created"))
                Assert.AreEqual(0, count)
                Assert.Contains("Created", ini.GetSectionNames())
                RemoveHandler ini.FileContentChanged, handler

                ini.FilePath = Path.Combine(Me._tempDirectory, "missing")
                ini.AutoSave = True
                Dim unused2 = Assert.ThrowsExactly(Of DirectoryNotFoundException)(Sub() ini.AddSection("Unsaved"))
                Assert.AreEqual(0, count)
                Assert.Contains("Unsaved", ini.GetSectionNames())
                Assert.IsTrue(ini.IsSectionDirty("Unsaved"))
            End Using

        End Sub

        ''' <summary>Prüft, dass ein fehlgeschlagenes Ersetzen das Original und die Änderungsmarkierung erhält.</summary>
        <TestMethod>
        Public Sub SaveFile_LockedDestinationPreservesOriginalAndCleansTemporaryFile()

            Dim path As String = System.IO.Path.Combine(Me._tempDirectory, "locked.ini")
            File.WriteAllText(path, "[S]" & vbCrLf & "value=original")

            Using ini As New IniFile()
                ini.LoadFile(path)
                ini.SetEntryValue("S", "value", "changed")
                Using locked As New FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None)
                    Dim unused = Assert.ThrowsExactly(Of IOException)(Sub() ini.SaveFile())
                End Using
                Assert.AreEqual("[S]" & vbCrLf & "value=original", File.ReadAllText(path))
                Assert.IsTrue(ini.IsEntryDirty("S", "value"))
                Assert.IsFalse(ini.FileSaved)
                Assert.HasCount(1, Directory.GetFiles(Me._tempDirectory))
                ini.SaveFile()
                Assert.Contains("value = changed", File.ReadAllText(path))
                Assert.IsFalse(ini.IsEntryDirty("S", "value"))
                Assert.HasCount(1, Directory.GetFiles(Me._tempDirectory))
            End Using

        End Sub

        ''' <summary>Prüft Markierungen beim Hinzufügen, Löschen, bei Kommentaren und erneutem Laden.</summary>
        <TestMethod>
        Public Sub DirtyTracking_AddDeleteCommentAndLoad()

            Dim path As String = System.IO.Path.Combine(Me._tempDirectory, "tracking.ini")

            Using ini As New IniFile()
                ini.CreateNewFile()
                ini.SaveFileAs(path)
                ini.AddSection("New")
                ini.AddEntry("New", "Value")
                Assert.IsTrue(ini.IsSectionDirty("New"))
                Assert.IsTrue(ini.IsEntryDirty("New", "Value"))
                ini.DeleteEntry("New", "Value")
                Assert.IsTrue(ini.IsEntryDirty("New", "Value"))
                Dim comments As String() = {"changed"}
                ini.SetSectionComment("Datenbank", comments)
                Assert.IsTrue(ini.IsSectionDirty("Datenbank"))
                Assert.IsFalse(ini.IsEntryDirty("Datenbank", "Server"))
                ini.LoadFile(path)
                Assert.IsFalse(ini.IsSectionDirty("New"))
                Assert.IsFalse(ini.IsSectionDirty("Datenbank"))
                Dim unused = Assert.ThrowsExactly(Of ArgumentNullException)(
                    Sub()
                        Dim unusedResult = ini.IsSectionDirty(Nothing)
                    End Sub)
                Dim unused2 = Assert.ThrowsExactly(Of ArgumentNullException)(
                    Sub()
                        Dim unusedResult = ini.IsEntryDirty("New", Nothing)
                    End Sub)
            End Using

        End Sub

        ''' <summary>Prüft Änderungsmarkierungen für neue, umbenannte und gelöschte Namen.</summary>
        <TestMethod>
        Public Sub DirtyTracking_TracksSectionAndEntryChangesUntilSave()

            Using ini As New IniFile()
                ini.CreateNewFile()
                Assert.IsTrue(ini.IsSectionDirty("Allgemein"))
                Assert.IsTrue(ini.IsEntryDirty("Allgemein", "AppName"))
                ini.SaveFileAs(Path.Combine(Me._tempDirectory, "dirty.ini"))
                Assert.IsFalse(ini.IsSectionDirty("Allgemein"))
                Assert.IsFalse(ini.IsEntryDirty("Allgemein", "AppName"))

                ini.RenameEntry("Allgemein", "AppName", "NewName")
                Assert.IsTrue(ini.IsSectionDirty("Allgemein"))
                Assert.IsTrue(ini.IsEntryDirty("Allgemein", "AppName"))
                Assert.IsTrue(ini.IsEntryDirty("Allgemein", "NewName"))
                ini.RenameSection("Allgemein", "Renamed")
                Assert.IsTrue(ini.IsSectionDirty("Renamed"))
                Assert.IsTrue(ini.IsEntryDirty("Allgemein", "Version"))
                Assert.IsTrue(ini.IsEntryDirty("Renamed", "Version"))
                ini.DeleteSection("Renamed")
                Assert.IsTrue(ini.IsEntryDirty("Renamed", "NewName"))
                Assert.IsFalse(ini.IsSectionDirty("Datenbank"))
                Assert.IsFalse(ini.IsEntryDirty("Datenbank", "Server"))

                ini.SaveFile()
                Assert.IsFalse(ini.IsSectionDirty("Allgemein"))
                Assert.IsFalse(ini.IsSectionDirty("Renamed"))
                Assert.IsFalse(ini.IsEntryDirty("Renamed", "NewName"))
            End Using

        End Sub

        ''' <summary>Prüft Fehler- und AutoSave-Verhalten des Änderungszustands.</summary>
        <TestMethod>
        Public Sub DirtyTracking_FailedSaveRetainsChangesAndAutoSaveClearsThem()

            Using ini As New IniFile()
                ini.CreateNewFile()
                ini.SaveFileAs(Path.Combine(Me._tempDirectory, "autosave-dirty.ini"))
                ini.FilePath = Path.Combine(Me._tempDirectory, "missing")
                ini.AutoSave = True
                Dim unused = Assert.ThrowsExactly(Of DirectoryNotFoundException)(Sub() ini.SetEntryValue("Allgemein", "AppName", "changed"))
                Assert.IsFalse(ini.FileSaved)
                Assert.IsTrue(ini.IsEntryDirty("Allgemein", "AppName"))

                ini.FilePath = Me._tempDirectory
                ini.SaveFile()
                Assert.IsTrue(ini.FileSaved)
                Assert.IsFalse(ini.IsEntryDirty("Allgemein", "AppName"))
                ini.SetEntryValue("Allgemein", "AppName", "saved")
                Assert.IsTrue(ini.FileSaved)
                Assert.IsFalse(ini.IsEntryDirty("Allgemein", "AppName"))
            End Using

        End Sub

        ''' <summary>Prüft, dass getrennte Komponenteninstanzen ihre Modelle unabhängig bearbeiten und speichern.</summary>
        <TestMethod>
        Public Sub SeparateInstances_LoadModifyAndSaveIndependentModels()

            Dim firstPath As String = Path.Combine(Me._tempDirectory, "first.ini")
            Dim secondPath As String = Path.Combine(Me._tempDirectory, "second.ini")
            File.WriteAllText(firstPath, "; header" & vbCrLf & "[S]" & vbCrLf & "; section" & vbCrLf & "value=first")
            File.WriteAllText(secondPath, "[S]" & vbCrLf & "value=second")

            Using first As New IniFile(), second As New IniFile()
                first.LoadFile(firstPath)
                second.LoadFile(secondPath)
                first.SetEntryValue("S", "value", "changed")
                first.SaveFile()

                Assert.AreEqual("changed", first.GetEntryValue("S", "value"))
                Assert.AreEqual("second", second.GetEntryValue("S", "value"))
                Assert.AreEqual("header", first.GetFileComment()(0))
                Assert.AreEqual("section", first.GetSectionComment("S")(0))
                Assert.Contains("value = changed", File.ReadAllText(firstPath))
                Assert.Contains("value=second", File.ReadAllText(secondPath))
                second.LoadFile(firstPath)
                Assert.AreEqual("changed", second.GetEntryValue("S", "value"))
            End Using

        End Sub

        ''' <summary>Prüft Warnungen und die deterministische Behandlung problematischer Eingabezeilen.</summary>
        <TestMethod>
        Public Sub LoadFile_ReportsInvalidAndDuplicateLinesWithoutLosingFirstValue()

            Dim filePath As String = Path.Combine(Me._tempDirectory, "warnings.ini")
            Dim content As String = String.Join(vbCrLf, "", "orphan=value", "[General]", "path=C:\temp\file", "path=second", "=empty", "[General]", "other=a=b", "[broken", "ignored=value", "[Next]", "key=ok")
            File.WriteAllText(filePath, content)

            Using ini As New IniFile()
                ini.LoadFile(filePath)

                Assert.AreEqual("C:\temp\file", ini.GetEntryValue("General", "path"))
                Assert.AreEqual("a=b", ini.GetEntryValue("General", "other"))
                Assert.AreEqual("ok", ini.GetEntryValue("Next", "key"))
                Assert.HasCount(6, ini.ParseWarnings)
                Assert.Contains("Zeile 2:", ini.ParseWarnings(0))
                Assert.Contains("Zeile 5:", ini.ParseWarnings(1))
                Assert.Contains("Zeile 6:", ini.ParseWarnings(2))
                Assert.Contains("Zeile 7:", ini.ParseWarnings(3))
                Assert.Contains("Zeile 9:", ini.ParseWarnings(4))
                Assert.Contains("Zeile 10:", ini.ParseWarnings(5))
            End Using

        End Sub

        ''' <summary>Prüft BOM-Erkennung und das Zurücksetzen von Warnungen bei erneuter Analyse.</summary>
        <TestMethod>
        Public Sub LoadFile_DetectsUnicodeBomAndReplacesWarnings()

            Dim filePath As String = Path.Combine(Me._tempDirectory, "unicode.ini")

            Using ini As New IniFile()
                File.WriteAllText(filePath, "[S]" & vbCrLf & "a=1" & vbCrLf & "a=2", New UTF8Encoding(True))
                ini.LoadFile(filePath)
                Assert.HasCount(1, ini.ParseWarnings)
                Dim copy As String() = ini.ParseWarnings
                copy(0) = "changed"
                Assert.Contains("Zeile 3:", ini.ParseWarnings(0))

                File.WriteAllText(filePath, "[Grün]" & vbCrLf & "Wert=ä", Encoding.Unicode)
                ini.LoadFile(filePath)
                Assert.AreEqual("ä", ini.GetEntryValue("Grün", "Wert"))
                Assert.IsEmpty(ini.ParseWarnings)

                ini.SetEntryValue("Grün", "Wert", "ö")
                ini.SaveFile()
                Dim bytes As Byte() = File.ReadAllBytes(filePath)
                Assert.AreEqual(&HD, CInt(bytes(0)))
                Assert.Contains("Wert = ö", Encoding.UTF8.GetString(bytes))

                ini.CreateNewFile()
                Assert.IsEmpty(ini.ParseWarnings)
            End Using

        End Sub

        <TestCleanup>
        Public Sub DeleteTemporaryDirectory()

            If Directory.Exists(Me._tempDirectory) Then
                Directory.Delete(Me._tempDirectory, recursive:=True)
            End If

        End Sub

        <TestMethod>
        Public Sub Constructor_SetsExpectedDefaults()
            Using ini As New IniFile()
                Assert.IsFalse(ini.FileSaved)
                Assert.AreEqual(";"c, ini.CommentPrefix)
                Assert.AreEqual("neue Datei.ini", ini.FileName)
                Assert.AreEqual(String.Empty, ini.FilePath)
                Assert.IsFalse(ini.AutoSave)
            End Using
        End Sub

        <TestMethod>
        Public Sub CreateNewFile_UsesDefaultPrefixAndCreatesSampleContent()
            Using ini As New IniFile()
                Dim changeCount As Int32
                AddHandler ini.FileContentChanged, Sub(sender, e)
                                                       changeCount += 1
                                                   End Sub

                ini.CreateNewFile()

                Assert.AreEqual(";"c, ini.CommentPrefix)
                Assert.IsFalse(ini.FileSaved)
                Assert.AreEqual(1, changeCount)

                Assert.AreSequenceEqual(_germanSections, ini.GetSectionNames())

                Assert.AreEqual("MeineApp", ini.GetEntryValue("Allgemein", "AppName"))
                Assert.AreEqual("3306", ini.GetEntryValue("Datenbank", "Port"))
                Assert.Contains("; INI - Datei Beispiel", ini.GetFileContent())
                Assert.Contains("AppName = MeineApp", ini.GetFileContent())
            End Using
        End Sub

        <TestMethod>
        Public Sub CreateNewFile_WithCustomPrefix_UsesPrefixForComments()
            Using ini As New IniFile()
                ini.CreateNewFile("#"c)

                Assert.AreEqual("#"c, ini.CommentPrefix)
                Assert.AreSequenceEqual(New String() {"INI - Datei Beispiel", "Diese Datei wurde von " & Application.ProductName & " erzeugt"}, ini.GetFileComment())

                Assert.AreSequenceEqual(_germanSectionComment, ini.GetSectionComment("Allgemein"))

                Assert.Contains("# INI - Datei Beispiel", ini.GetFileContent())
            End Using
        End Sub

        <TestMethod>
        Public Sub LoadFile_ParsesCommentsSectionsAndValuesIncludingEquals()
            Dim filePath As String = Path.Combine(Me._tempDirectory, "sample.ini")
            File.WriteAllLines(filePath, New String() {
                "; Header comment",
                "; Second header line",
                String.Empty,
                "[General]",
                "; Section comment",
                "Name = value",
                "Connection = server=local;port=1433",
                "Blank =",
                "[Other]",
                "Count = 42"
            })

            Using ini As New IniFile()
                ini.LoadFile(filePath)

                Assert.IsTrue(ini.FileSaved)
                Assert.AreEqual(Me._tempDirectory, ini.FilePath)
                Assert.AreEqual("sample.ini", ini.FileName)

                Assert.AreSequenceEqual(_sampleHeader, ini.GetFileComment())
                Assert.AreSequenceEqual(_sampleSections, ini.GetSectionNames())
                Assert.AreSequenceEqual(_sampleSectionComment, ini.GetSectionComment("General"))
                Assert.AreSequenceEqual(_sampleEntryNames, ini.GetEntryNames("General"))

                Assert.AreEqual("value", ini.GetEntryValue("General", "Name"))
                Assert.AreEqual("server=local;port=1433", ini.GetEntryValue("General", "Connection"))
                Assert.AreEqual(String.Empty, ini.GetEntryValue("General", "Blank"))
                Assert.AreEqual("42", ini.GetEntryValue("Other", "Count"))
                Assert.IsNull(ini.GetEntryNames("Missing"))
                Assert.IsNull(ini.GetSectionComment("Missing"))
            End Using
        End Sub

        <TestMethod>
        Public Sub LoadFile_ReplacesPreviouslyLoadedStateAndRaisesChangeEvent()
            Dim filePath As String = Path.Combine(Me._tempDirectory, "replacement.ini")

            File.WriteAllLines(filePath, _replacementFileLines)

            Using ini As New IniFile()
                ini.CreateNewFile()
                Dim changeCount As Int32
                AddHandler ini.FileContentChanged, Sub(sender, e)
                                                       changeCount += 1
                                                   End Sub

                ini.LoadFile(filePath)

                Assert.AreSequenceEqual(_replacementSections, ini.GetSectionNames())

                Assert.AreEqual("new", ini.GetEntryValue("Replacement", "Key"))
                Assert.IsTrue(ini.FileSaved)
                Assert.AreEqual(1, changeCount)
            End Using
        End Sub

        <TestMethod>
        Public Sub LoadFile_RejectsEmptyPathAndReportsMissingFile()
            Using ini As New IniFile()
                Dim unused1 = Assert.ThrowsExactly(Of ArgumentException)(Sub() ini.LoadFile("  "))
                Dim unused = Assert.ThrowsExactly(Of IOException)(Sub() ini.LoadFile(Path.Combine(Me._tempDirectory, "missing.ini")))
            End Using
        End Sub

        <TestMethod>
        Public Sub AddSection_RaisesChangeEventAndRejectsDuplicateName()
            Using ini As New IniFile()
                ini.CreateNewFile()
                Dim changeCount As Int32
                Dim duplicateCount As Int32
                AddHandler ini.FileContentChanged, Sub(sender, e)
                                                       changeCount += 1
                                                   End Sub
                AddHandler ini.SectionNameExist, Sub(sender, e)
                                                     duplicateCount += 1
                                                 End Sub

                ini.AddSection("Custom")
                ' Der zweite Aufruf darf den serialisierten Inhalt nicht verändern.
                Dim contentAfterFirstAdd = ini.GetFileContent()
                ini.AddSection("Custom")

                Assert.AreEqual(1, changeCount)
                Assert.AreEqual(1, duplicateCount)
                Assert.Contains("Custom", ini.GetSectionNames())
                Assert.HasCount(4, ini.GetSectionNames())
                Assert.AreSequenceEqual(contentAfterFirstAdd, ini.GetFileContent())
            End Using
        End Sub

        <TestMethod>
        Public Sub AddEntryAndSetEntryValue_UpdatesStructureAndSerializedContent()
            Using ini As New IniFile()
                ini.CreateNewFile()
                Dim changeCount As Int32
                AddHandler ini.FileContentChanged, Sub(sender, e)
                                                       changeCount += 1
                                                   End Sub

                ini.AddEntry("Allgemein", "CustomValue")
                Assert.AreEqual(String.Empty, ini.GetEntryValue("Allgemein", "CustomValue"))

                ini.SetEntryValue("Allgemein", "CustomValue", "left=right")

                Assert.AreEqual("left=right", ini.GetEntryValue("Allgemein", "CustomValue"))
                Assert.Contains("CustomValue = left=right", ini.GetFileContent())
                Assert.AreEqual(2, changeCount)
                Assert.IsFalse(ini.FileSaved)
            End Using
        End Sub

        <TestMethod>
        Public Sub AddEntry_RaisesDuplicateEventWithoutChangingContent()
            Using ini As New IniFile()
                ini.CreateNewFile()
                Dim changeCount As Int32
                Dim duplicateCount As Int32
                AddHandler ini.FileContentChanged, Sub(sender, e)
                                                       changeCount += 1
                                                   End Sub
                AddHandler ini.EntryNameExist, Sub(sender, e)
                                                   duplicateCount += 1
                                               End Sub

                ini.AddEntry("Allgemein", "AppName")

                Assert.AreEqual(0, changeCount)
                Assert.AreEqual(1, duplicateCount)

                Assert.AreSequenceEqual(_germanEntryNames, ini.GetEntryNames("Allgemein"))

            End Using
        End Sub

        <TestMethod>
        Public Sub RenameSection_PreservesEntriesAndComments()
            Using ini As New IniFile()
                ini.CreateNewFile()

                ini.RenameSection("Allgemein", "Application")

                Assert.IsNull(ini.GetEntryNames("Allgemein"))

                Assert.AreSequenceEqual(_renamedGermanSections, ini.GetSectionNames())
                Assert.AreSequenceEqual(_germanSectionComment, ini.GetSectionComment("Application"))

                Assert.AreEqual("MeineApp", ini.GetEntryValue("Application", "AppName"))
                Assert.Contains("[Application]", ini.GetFileContent())
            End Using
        End Sub

        <TestMethod>
        Public Sub RenameSection_RaisesDuplicateEventWithoutRenaming()
            Using ini As New IniFile()
                ini.CreateNewFile()
                Dim duplicateCount As Int32
                AddHandler ini.SectionNameExist, Sub(sender, e)
                                                     duplicateCount += 1
                                                 End Sub

                ini.RenameSection("Allgemein", "Datenbank")

                Assert.AreEqual(1, duplicateCount)
                Assert.AreEqual("MeineApp", ini.GetEntryValue("Allgemein", "AppName"))
                Assert.AreEqual("3306", ini.GetEntryValue("Datenbank", "Port"))
            End Using
        End Sub

        <TestMethod>
        Public Sub RenameEntry_PreservesValueAndRejectsDuplicateName()
            Using ini As New IniFile()
                ini.CreateNewFile()
                Dim duplicateCount As Int32
                AddHandler ini.EntryNameExist, Sub(sender, e)
                                                   duplicateCount += 1
                                               End Sub

                ini.RenameEntry("Allgemein", "AppName", "Version")
                Assert.AreEqual(1, duplicateCount)
                Assert.AreEqual("MeineApp", ini.GetEntryValue("Allgemein", "AppName"))

                ini.RenameEntry("Allgemein", "AppName", "ApplicationName")

                Assert.AreEqual("MeineApp", ini.GetEntryValue("Allgemein", "ApplicationName"))
                Assert.DoesNotContain("AppName", ini.GetEntryNames("Allgemein"))
            End Using
        End Sub

        <TestMethod>
        Public Sub DeleteSection_RemovesSectionAndItsComment()
            Using ini As New IniFile()
                ini.CreateNewFile()

                ini.DeleteSection("Allgemein")

                Assert.DoesNotContain("Allgemein", ini.GetSectionNames())
                Assert.IsNull(ini.GetSectionComment("Allgemein"))
                Assert.DoesNotContain("[Allgemein]", ini.GetFileContent())
            End Using
        End Sub

        <TestMethod>
        Public Sub DeleteEntry_RemovesEntryFromSectionAndContent()
            Using ini As New IniFile()
                ini.CreateNewFile()

                ini.DeleteEntry("Allgemein", "AppName")

                Assert.DoesNotContain("AppName", ini.GetEntryNames("Allgemein"))
                Assert.IsEmpty(ini.GetFileContent().Where(Function(line) line.StartsWith("AppName =", StringComparison.Ordinal)))
            End Using
        End Sub

        <TestMethod>
        Public Sub SetComments_ReplacesCommentsAndRegeneratesContent()
            Using ini As New IniFile()
                ini.CreateNewFile("#"c)
                Dim changeCount As Int32
                AddHandler ini.FileContentChanged, Sub(sender, e)
                                                       changeCount += 1
                                                   End Sub

                ini.SetFileComment(_updatedHeader)
                ini.SetSectionComment("Allgemein", _updatedSection)
                Assert.AreSequenceEqual(_updatedHeader, ini.GetFileComment())
                Assert.AreSequenceEqual(_updatedSection, ini.GetSectionComment("Allgemein"))

                Assert.Contains("# Updated header", ini.GetFileContent())
                Assert.Contains("# Updated section", ini.GetFileContent())
                Assert.AreEqual(2, changeCount)
            End Using
        End Sub

        <TestMethod>
        Public Sub SaveFileAs_WritesContentUpdatesPathAndRaisesChangeEvent()
            Using ini As New IniFile()
                ini.CreateNewFile()
                Dim changeCount As Int32
                AddHandler ini.FileContentChanged, Sub(sender, e)
                                                       changeCount += 1
                                                   End Sub
                Dim filePath As String = Path.Combine(Me._tempDirectory, "saved.ini")

                ini.SaveFileAs(filePath)

                Assert.IsTrue(ini.FileSaved)
                Assert.AreEqual(Me._tempDirectory, ini.FilePath)
                Assert.AreEqual("saved.ini", ini.FileName)
                Assert.IsTrue(File.Exists(filePath))
                Assert.Contains("AppName = MeineApp", File.ReadAllLines(filePath))
                Assert.AreEqual(1, changeCount)
            End Using
        End Sub

        <TestMethod>
        Public Sub SaveFileAs_RejectsEmptyPath()
            Using ini As New IniFile()
                Dim unused = Assert.ThrowsExactly(Of ArgumentException)(Sub() ini.SaveFileAs(String.Empty))
            End Using
        End Sub

        <TestMethod>
        Public Sub AutoSave_PersistsChangesAndRaisesOneChangeEvent()
            Using ini As New IniFile()
                ini.CreateNewFile()
                ini.FilePath = Me._tempDirectory
                ini.FileName = "autosave.ini"
                ini.SaveFile()
                ini.AutoSave = True
                Dim changeCount As Int32
                AddHandler ini.FileContentChanged, Sub(sender, e)
                                                       changeCount += 1
                                                   End Sub

                ini.SetEntryValue("Allgemein", "AppName", "AutoSaved")

                Assert.IsTrue(ini.FileSaved)
                Assert.AreEqual(1, changeCount)
                Assert.Contains("AppName = AutoSaved", File.ReadAllLines(Path.Combine(Me._tempDirectory, "autosave.ini")))
            End Using
        End Sub

        <TestMethod>
        Public Sub ContentView_PropertiesSynchronizeWithInnerControls()
            Using control As New ContentView()
                Dim groupBox As GroupBox = FindControl(Of GroupBox)(control, "GroupBox")
                Dim textBox As TextBox = FindControl(Of TextBox)(control, "TextBox")
                Dim lines As String() = {"first", "second"}

                control.TitelText = "INI-Inhalt"
                control.Lines = lines

                Assert.AreEqual("INI-Inhalt", control.TitelText)
                Assert.AreEqual("INI-Inhalt", groupBox.Text)
                Assert.AreSame(lines, control.Lines)
                Assert.AreSequenceEqual(lines, textBox.Lines)
                Assert.IsTrue(textBox.ReadOnly)
            End Using
        End Sub

        <TestMethod>
        Public Sub CommentEdit_CommitRaisesEventWithSectionAndLines()
            Using control As New CommentEdit()
                Dim textBox As TextBox = FindControl(Of TextBox)(control, "TextBox")
                Dim button As Button = FindControl(Of Button)(control, "Button")
                Dim eventArgs As CommentEditEventArgs = Nothing
                control.SectionName = "General"
                AddHandler control.CommentChanged, Sub(sender, e)
                                                       eventArgs = e
                                                   End Sub

                Assert.IsFalse(button.Enabled)
                textBox.Text = "first" & Environment.NewLine & "second"
                Assert.IsTrue(button.Enabled)
                button.PerformClick()

                Assert.IsNotNull(eventArgs)
                Assert.AreEqual("General", eventArgs.Section)

                Assert.AreSequenceEqual(_expectedEventComment, eventArgs.Comment)

                Assert.AreSequenceEqual(eventArgs.Comment, control.Comment)
                Assert.IsFalse(button.Enabled)
            End Using
        End Sub

        <TestMethod>
        Public Sub CommentEdit_PropertiesUpdateEditorState()
            Using control As New CommentEdit()
                Dim groupBox As GroupBox = FindControl(Of GroupBox)(control, "GroupBox")
                Dim textBox As TextBox = FindControl(Of TextBox)(control, "TextBox")
                Dim button As Button = FindControl(Of Button)(control, "Button")
                Dim lines As String() = {"header", "detail"}

                control.TitelText = "Kommentar"
                control.Comment = lines
                control.SectionName = "General"

                Assert.AreEqual("Kommentar", groupBox.Text)
                Assert.AreEqual("General", control.SectionName)
                Assert.AreSequenceEqual(lines, control.Comment)
                Assert.AreSequenceEqual(lines, textBox.Lines)
                Assert.IsFalse(button.Enabled)
            End Using
        End Sub

        <TestMethod>
        Public Sub EntryValueEdit_CommitRaisesEventWithSelectionAndValue()
            Using control As New EntryValueEdit()
                Dim textBox As TextBox = FindControl(Of TextBox)(control, "TextBox")
                Dim button As Button = FindControl(Of Button)(control, "Button")
                Dim eventArgs As EntryValueEditEventArgs = Nothing
                control.SelectedSection = "General"
                control.SelectedEntry = "Name"
                control.Value = "before"
                AddHandler control.ValueChanged, Sub(sender, e)
                                                     eventArgs = e
                                                 End Sub

                textBox.Text = "after"
                Assert.IsTrue(button.Enabled)
                Assert.AreEqual("after", control.Value)
                button.PerformClick()

                Assert.IsNotNull(eventArgs)
                Assert.AreEqual("General", eventArgs.SelectedSection)
                Assert.AreEqual("Name", eventArgs.SelectedEntry)
                Assert.AreEqual("after", eventArgs.NewValue)
                Assert.IsFalse(button.Enabled)
            End Using
        End Sub

        <TestMethod>
        Public Sub EntryValueEdit_PropertiesSynchronizeWithInnerControls()
            Using control As New EntryValueEdit()
                Dim groupBox As GroupBox = FindControl(Of GroupBox)(control, "GroupBox")
                Dim textBox As TextBox = FindControl(Of TextBox)(control, "TextBox")
                Dim button As Button = FindControl(Of Button)(control, "Button")

                control.TitelText = "Wert"
                control.SelectedSection = "General"
                control.SelectedEntry = "Name"
                control.Value = "value"

                Assert.AreEqual("Wert", groupBox.Text)
                Assert.AreEqual("General", control.SelectedSection)
                Assert.AreEqual("Name", control.SelectedEntry)
                Assert.AreEqual("value", control.Value)
                Assert.AreEqual("value", textBox.Text)
                Assert.IsFalse(button.Enabled)
            End Using
        End Sub

        <TestMethod>
        Public Sub ListEdit_ListItemsAndSelectionSynchronizeWithListBox()
            Using control As New ListEdit()
                Dim listBox As ListBox = FindControl(Of ListBox)(control, "ListBox")
                Dim groupBox As GroupBox = FindControl(Of GroupBox)(control, "GroupBox")
                Dim selectedElement As String = Nothing
                AddHandler control.SelectedItemChanged, Sub(sender, e)
                                                            selectedElement = e.SelectedElement
                                                        End Sub

                control.TitelText = "Abschnitte"
                control.ListItems = New String() {"General", "Database"}

                Assert.AreEqual("Abschnitte", groupBox.Text)

                Assert.AreSequenceEqual(_expectedListItems, control.ListItems)

                Assert.AreEqual(2, listBox.Items.Count)
                Assert.AreEqual(String.Empty, control.SelectedElement)

                listBox.SelectedIndex = 1
                Assert.AreEqual("Database", control.SelectedElement)
                Assert.AreEqual("Database", selectedElement)

                control.ListItems = New String() {"Logging"}
                Assert.AreEqual(-1, listBox.SelectedIndex)
                Assert.AreEqual(String.Empty, control.SelectedElement)
                Assert.AreEqual(String.Empty, selectedElement)
            End Using
        End Sub

        <TestMethod>
        Public Sub EventArgs_Constructors_PreservePayloads()
            Dim commentLines As String() = {"one", "two"}
            Dim commentArgs As New CommentEditEventArgs("General", commentLines)
            Dim valueArgs As New EntryValueEditEventArgs("General", "Name", "value")
            Dim addArgs As New ListEditAddEventArgs("New")
            Dim renameArgs As New ListEditRenameEventArgs("Old", "New")
            Dim removeArgs As New ListEditRemoveEventArgs("Remove")
            Dim selectedArgs As New ListEditSelectedElementChangedEventArgs("Selected")

            Assert.AreEqual("General", commentArgs.Section)
            Assert.AreSame(commentLines, commentArgs.Comment)
            Assert.AreEqual("General", valueArgs.SelectedSection)
            Assert.AreEqual("Name", valueArgs.SelectedEntry)
            Assert.AreEqual("value", valueArgs.NewValue)
            Assert.AreEqual("New", addArgs.ItemToAdd)
            Assert.AreEqual("Old", renameArgs.OldName)
            Assert.AreEqual("New", renameArgs.NewName)
            Assert.AreEqual("Remove", removeArgs.ItemToRemove)
            Assert.AreEqual("Selected", selectedArgs.SelectedElement)
        End Sub

        Private Shared Function FindControl(Of T As Control)(root As Control, controlName As String) As T
            For Each child As Control In root.Controls
                If TypeOf child Is T AndAlso String.Equals(child.Name, controlName, StringComparison.Ordinal) Then
                    Return DirectCast(child, T)
                End If

                Dim nested As T = TryFindControl(Of T)(child, controlName)
                If nested IsNot Nothing Then
                    Return nested
                End If
            Next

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
