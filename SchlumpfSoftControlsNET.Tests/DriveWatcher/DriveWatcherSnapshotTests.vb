' --------------------------------------------------------------------------------------------------------
' Datei: DriveWatcherSnapshotTests.vb
' Author: Andreas Sauer
' Datum: 15.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.IO
Imports System.Security
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.DriveWatcherControl

Namespace SchlumpfSoftControlsNET.Tests.DriveWatcherControl
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public NotInheritable Class DriveWatcherSnapshotTests

        ''' <summary>Laufwerksnamen für Momentaufnahmen mit zwei unabhängigen Quellen.</summary>
        Private Shared ReadOnly _twoDriveNames As String() = {"X:\", "Y:\"}

        ''' <summary>Laufwerksname für Fehlerfälle einer einzelnen Quelle.</summary>
        Private Shared ReadOnly _singleDriveName As String() = {"X:\"}

        <TestMethod>
        Public Sub ReadCurrent_MultipleDrives_ReturnsIndependentReadOnlySnapshots()
            Dim ready As New FakeSource()
            Dim notReady As New FakeSource With {.Ready = False}
            Dim failure As New IOException("read failed")
            ready.Failures.Add("DriveFormat", failure)
            Dim result = DriveWatcherInfoSnapshotReader.ReadCurrent(_twoDriveNames, Function(name) If(name = "X:\", ready, notReady))
            Assert.HasCount(2, result)
            Assert.AreEqual("X:\", result(0).DriveName)
            Assert.AreEqual(DriveType.Fixed, result(0).DriveType)
            Assert.IsTrue(result(0).IsReady)
            Assert.AreEqual("Data", result(0).VolumeLabel)
            Assert.AreEqual("", result(0).DriveFormat)
            Assert.AreEqual(11L, result(0).AvailableFreeSpace)
            Assert.AreEqual(22L, result(0).TotalFreeSpace)
            Assert.AreEqual(33L, result(0).TotalSize)
            Assert.AreSame(failure, result(0).ReadErrors("DriveFormat"))
            Assert.AreEqual("Y:\", result(1).DriveName)
            Assert.IsFalse(result(1).IsReady)
            Assert.AreEqual(0, notReady.DetailReads)
            Assert.IsEmpty(result(1).ReadErrors)
            Dim unused1 = Assert.ThrowsExactly(Of NotSupportedException)(Sub() DirectCast(result, IList(Of DriveWatcherDriveSnapshot)).Clear())
            Dim unused = Assert.ThrowsExactly(Of NotSupportedException)(Sub() DirectCast(result(0).ReadErrors, IDictionary(Of String, Exception)).Clear())
        End Sub

        <TestMethod>
        Public Sub EventArgs_ConstructorsAndNetworkSource_PreserveNetworkStatus()
            Dim args As New DriveWatcherAddedEventArgs("Z:\", DriveType.Network)
            Assert.IsTrue(args.IsNetwork)
            Assert.IsFalse(args.VolumeSerialNumber.HasValue)
            args = New DriveWatcherAddedEventArgs("Z:\", DriveType.Fixed, True)
            Assert.IsFalse(args.IsNetwork)
            Dim source As New FakeSource With {.Type = DriveType.Network}
            Dim result = DriveWatcherInfoSnapshotReader.Read("Z:\", Function(name) source)
            Assert.IsTrue(result.IsNetwork)
        End Sub

        <TestMethod>
        Public Sub Read_SystemDrive_ObtainsVolumeSerialNumber()
            Dim systemRoot = Path.GetPathRoot(Environment.SystemDirectory)
            Assert.IsNotNull(systemRoot)
            Dim result = DriveWatcherInfoSnapshotReader.Read(systemRoot)
            Assert.IsTrue(result.IsReady)
            Assert.IsFalse(result.ReadErrors.ContainsKey(NameOf(result.VolumeSerialNumber)))
            Assert.IsTrue(result.VolumeSerialNumber.HasValue)
        End Sub

        <TestMethod>
        Public Sub ReadCurrent_EmptyAndUnexpectedFailure_AreNotHidden()
            Dim empty = DriveWatcherInfoSnapshotReader.ReadCurrent(Array.Empty(Of String)(), Function(name) New FakeSource())
            Assert.IsEmpty(empty)
            Dim source As New FakeSource()
            source.Failures.Add("VolumeLabel", New InvalidOperationException("unexpected"))
            Dim unused1 = Assert.ThrowsExactly(Of InvalidOperationException)(
                Sub()
                    Dim unused = DriveWatcherInfoSnapshotReader.ReadCurrent(_singleDriveName, Function(name) source)
                End Sub)
        End Sub

        <TestMethod>
        Public Sub GetCurrentDrives_ContainsSystemDrive()
            Dim snapshots = DriveWatcher.GetCurrentDrives()
            Dim systemRoot = Path.GetPathRoot(Environment.SystemDirectory)
            Assert.IsNotNull(systemRoot)
            Assert.IsNotEmpty(snapshots.Where(Function(drive) String.Equals(drive.DriveName, systemRoot, StringComparison.OrdinalIgnoreCase)))
        End Sub

        <TestMethod>
        Public Sub Read_ReadyDrive_ReturnsAllValues()
            Dim source As New FakeSource()
            Dim result = DriveWatcherInfoSnapshotReader.Read("X:\", Function(name) source)
            Assert.AreEqual("X:\", result.DriveName)
            Assert.AreEqual(DriveType.Fixed, result.DriveType)
            Assert.IsTrue(result.IsReady)
            Assert.AreEqual("Data", result.VolumeLabel)
            Assert.AreEqual(11L, result.AvailableFreeSpace)
            Assert.AreEqual(22L, result.TotalFreeSpace)
            Assert.AreEqual(33L, result.TotalSize)
            Assert.AreEqual("NTFS", result.DriveFormat)
            Assert.AreEqual(CUInt(&H1234ABCD), result.VolumeSerialNumber.Value)
            Assert.IsFalse(result.IsNetwork)
            Assert.IsEmpty(result.ReadErrors)
        End Sub

        <TestMethod>
        <DataRow("VolumeLabel")>
        <DataRow("AvailableFreeSpace")>
        <DataRow("TotalFreeSpace")>
        <DataRow("TotalSize")>
        <DataRow("DriveFormat")>
        <DataRow("DriveType")>
        <DataRow("VolumeSerialNumber")>
        Public Sub Read_IndividualFailure_PreservesOtherValues(propertyName As String)
            Dim source As New FakeSource()
            Dim failure As New IOException("read failed")
            source.Failures.Add(propertyName, failure)
            Dim result = DriveWatcherInfoSnapshotReader.Read("X:\", Function(name) source)
            Assert.HasCount(1, result.ReadErrors)
            Assert.AreSame(failure, result.ReadErrors(propertyName))
            Assert.AreEqual(If(propertyName = "DriveType", DriveType.Unknown, DriveType.Fixed), result.DriveType)
            Assert.IsTrue(result.IsReady)
            Assert.AreEqual(If(propertyName = "VolumeLabel", "", "Data"), result.VolumeLabel)
            Assert.AreEqual(If(propertyName = "AvailableFreeSpace", 0L, 11L), result.AvailableFreeSpace)
            Assert.AreEqual(If(propertyName = "TotalFreeSpace", 0L, 22L), result.TotalFreeSpace)
            Assert.AreEqual(If(propertyName = "TotalSize", 0L, 33L), result.TotalSize)
            Assert.AreEqual(If(propertyName = "DriveFormat", "", "NTFS"), result.DriveFormat)
            If propertyName = "VolumeSerialNumber" Then
                Assert.IsFalse(result.VolumeSerialNumber.HasValue)
            Else
                Assert.AreEqual(CUInt(&H1234ABCD), result.VolumeSerialNumber.Value)
            End If
        End Sub

        <TestMethod>
        Public Sub Read_MultipleFailures_RecordsEachException()
            Dim source As New FakeSource()
            Dim denied As New UnauthorizedAccessException()
            Dim security As New SecurityException()
            Dim win32 As New Win32Exception()
            source.Failures.Add("VolumeLabel", denied)
            source.Failures.Add("TotalSize", security)
            source.Failures.Add("DriveFormat", win32)
            Dim result = DriveWatcherInfoSnapshotReader.Read("X:\", Function(name) source)
            Assert.HasCount(3, result.ReadErrors)
            Assert.AreSame(denied, result.ReadErrors("VolumeLabel"))
            Assert.AreSame(security, result.ReadErrors("TotalSize"))
            Assert.AreSame(win32, result.ReadErrors("DriveFormat"))
            Assert.AreEqual(11L, result.AvailableFreeSpace)
            Assert.AreEqual(22L, result.TotalFreeSpace)
            Dim unused = Assert.ThrowsExactly(Of NotSupportedException)(Sub() DirectCast(result.ReadErrors, IDictionary(Of String, Exception)).Clear())
        End Sub

        <TestMethod>
        Public Sub Read_NotReadyOrReadinessFailure_DoesNotReadDetails()
            Dim source As New FakeSource With {.Ready = False}
            Dim result = DriveWatcherInfoSnapshotReader.Read("X:\", Function(name) source)
            Assert.IsFalse(result.IsReady)
            Assert.IsEmpty(result.ReadErrors)
            Assert.AreEqual(0, source.DetailReads)
            Dim failure As New IOException()
            source.Failures.Add("IsReady", failure)
            result = DriveWatcherInfoSnapshotReader.Read("X:\", Function(name) source)
            Assert.IsFalse(result.IsReady)
            Assert.AreSame(failure, result.ReadErrors("IsReady"))
            Assert.AreEqual(0, source.DetailReads)
        End Sub

        <TestMethod>
        Public Sub Read_FactoryFailure_RetainsNameAndReportsFailure()
            Dim failure As New ArgumentException("invalid drive")
            Dim factory As Func(Of String, IDriveWatcherDriveInfoSource) = Function(name)
                                                                               Throw failure
                                                                           End Function
            Dim result = DriveWatcherInfoSnapshotReader.Read("X:\", factory)
            Assert.AreEqual("X:\", result.DriveName)
            Assert.AreSame(failure, result.ReadErrors("DriveInfo"))
            Assert.AreEqual(DriveType.Unknown, result.DriveType)
            Assert.IsFalse(result.IsReady)
        End Sub

        <TestMethod>
        Public Sub Read_UnexpectedFailure_Propagates()
            Dim source As New FakeSource()
            source.Failures.Add("VolumeLabel", New InvalidOperationException("unexpected"))
            Dim unused = Assert.ThrowsExactly(Of InvalidOperationException)(
                Sub()
                    Dim unused1 = DriveWatcherInfoSnapshotReader.Read("X:\", Function(name) source)
                End Sub)
        End Sub

        Private NotInheritable Class FakeSource

            Implements IDriveWatcherDriveInfoSource

            Friend ReadOnly Failures As New Dictionary(Of String, Exception)()
            Friend Ready As Boolean = True
            Friend Type As DriveType = IO.DriveType.Fixed
            Friend DetailReads As Int32

            Private Function Value(Of T)(name As String, resultValue As T, Optional detail As Boolean = False) As T
                If detail Then Me.DetailReads += 1
                Dim failure As Exception = Nothing
                If Me.Failures.TryGetValue(name, failure) Then Throw failure
                Return resultValue
            End Function

            Public ReadOnly Property DriveType As DriveType Implements IDriveWatcherDriveInfoSource.DriveType
                Get
                    Return Me.Value(NameOf(DriveType), Me.Type)
                End Get
            End Property

            Public ReadOnly Property VolumeSerialNumber As UInt32 Implements IDriveWatcherDriveInfoSource.VolumeSerialNumber
                Get
                    Return Me.Value(NameOf(VolumeSerialNumber), CUInt(&H1234ABCD), True)
                End Get
            End Property

            Public ReadOnly Property IsReady As Boolean Implements IDriveWatcherDriveInfoSource.IsReady
                Get
                    Return Me.Value(NameOf(IsReady), Me.Ready)
                End Get
            End Property

            Public ReadOnly Property VolumeLabel As String Implements IDriveWatcherDriveInfoSource.VolumeLabel
                Get
                    Return Me.Value(NameOf(VolumeLabel), "Data", True)
                End Get
            End Property

            Public ReadOnly Property AvailableFreeSpace As Int64 Implements IDriveWatcherDriveInfoSource.AvailableFreeSpace
                Get
                    Return Me.Value(NameOf(AvailableFreeSpace), 11L, True)
                End Get
            End Property

            Public ReadOnly Property TotalFreeSpace As Int64 Implements IDriveWatcherDriveInfoSource.TotalFreeSpace
                Get
                    Return Me.Value(NameOf(TotalFreeSpace), 22L, True)
                End Get
            End Property

            Public ReadOnly Property TotalSize As Int64 Implements IDriveWatcherDriveInfoSource.TotalSize
                Get
                    Return Me.Value(NameOf(TotalSize), 33L, True)
                End Get
            End Property

            Public ReadOnly Property DriveFormat As String Implements IDriveWatcherDriveInfoSource.DriveFormat
                Get
                    Return Me.Value(NameOf(DriveFormat), "NTFS", True)
                End Get
            End Property

        End Class

    End Class

End Namespace