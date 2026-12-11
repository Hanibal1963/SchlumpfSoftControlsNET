' --------------------------------------------------------------------------------------------------------
' Datei: ImageComboBoxKeyboardTests.vb
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.ImageComboBoxControl

Namespace SchlumpfSoftControlsNET.Tests.ImageComboBoxControl

    ''' <summary>Prüft die native Tastaturbedienung der ImageComboBox.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class ImageComboBoxKeyboardTests

        ''' <summary>Die Pfeiltasten ändern die Auswahl ohne eigene Tastaturverarbeitung.</summary>
        <TestMethod>
        Public Sub ArrowKeys_ChangeSelection()
            Using control As New ImageComboBox(), first As New ImageComboBoxItem("Erstes"), second As New ImageComboBoxItem("Zweites"), third As New ImageComboBoxItem("Drittes")
                Dim unused = control.Elements.Add(first)
                Dim unused2 = control.Elements.Add(second)
                Dim unused3 = control.Elements.Add(third)
                control.SelectedIndex = 0
                Dim handle As IntPtr = control.Handle
                Dim ignored = SendMessage(handle, &H100, New IntPtr(CInt(Keys.Down)), IntPtr.Zero)
                Assert.AreEqual(1, control.SelectedIndex)
                ignored = SendMessage(handle, &H100, New IntPtr(CInt(Keys.Up)), IntPtr.Zero)
                Assert.AreEqual(0, control.SelectedIndex)
            End Using
        End Sub

        ''' <summary>Pos1 und Ende erreichen die erste beziehungsweise letzte Auswahl und lösen Auswahlereignisse aus.</summary>
        <TestMethod>
        Public Sub HomeAndEnd_SelectBoundaryItems()
            Using control As New ImageComboBox(), first As New ImageComboBoxItem("Erstes"), second As New ImageComboBoxItem("Zweites"), third As New ImageComboBoxItem("Drittes")
                Dim unused = control.Elements.Add(first)
                Dim unused2 = control.Elements.Add(second)
                Dim unused3 = control.Elements.Add(third)
                control.SelectedIndex = 1
                Dim changes As Int32 = 0
                AddHandler control.SelectedIndexChanged, Sub(sender, e) changes += 1
                Dim handle As IntPtr = control.Handle
                Dim ignored = SendMessage(handle, &H100, New IntPtr(CInt(Keys.End)), IntPtr.Zero)
                Assert.AreEqual(2, control.SelectedIndex)
                ignored = SendMessage(handle, &H100, New IntPtr(CInt(Keys.Home)), IntPtr.Zero)
                Assert.AreEqual(0, control.SelectedIndex)
                Assert.AreEqual(2, changes)
            End Using
        End Sub

        ''' <summary>Sendet eine native Nachricht unmittelbar an das Test-Control.</summary>
        <DllImport("user32.dll", CharSet:=CharSet.Auto)>
        Private Shared Function SendMessage(handle As IntPtr, message As Int32, wParam As IntPtr, lParam As IntPtr) As IntPtr
        End Function
    End Class
End Namespace
