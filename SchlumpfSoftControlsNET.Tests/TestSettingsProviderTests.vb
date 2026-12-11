' --------------------------------------------------------------------------------------------------------
' Datei: TestSettingsProviderTests.vb
' Author: Andreas Sauer
' Datum: 30.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Configuration
Imports System.IO
Imports System.Reflection
Imports System.Runtime.Versioning

Imports Microsoft.VisualStudio.TestTools.UnitTesting

''' <summary>Prüft die Isolation und den Dateizugriff des testseitigen Einstellungsanbieters.</summary>
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
Public Class TestSettingsProviderTests

    ''' <summary>Stellt sicher, dass die tatsächlichen Control-Einstellungen den Testanbieter verwenden.</summary>
    <TestMethod>
    Public Sub Initialization_UsesTestProvider()
        Dim propertyInfo = SchlumpfSoft.ControlsNET.My.MySettings.Default.Properties("ListViewColumnOrder")
        Dim unused = Assert.IsInstanceOfType(Of TestSettingsProvider)(propertyInfo.Provider)
    End Sub

    ''' <summary>Prüft Standardwert, Speicherung, erneutes Laden und Isolation zweier Dateien.</summary>
    <TestMethod>
    Public Sub Settings_ArePersistedAndIsolated()
        Dim firstPath As String = TestSettingsProvider.CreateFilePath()
        Dim secondPath As String = TestSettingsProvider.CreateFilePath()
        Dim context As New SettingsContext()
        Dim properties = SchlumpfSoft.ControlsNET.My.MySettings.Default.Properties
        Dim first As New TestSettingsProvider(firstPath)
        Dim second As New TestSettingsProvider(secondPath)
        Try
            Assert.AreNotEqual(firstPath, secondPath)
            Dim values = first.GetPropertyValues(context, properties)
            Assert.AreEqual(String.Empty, CStr(values("ListViewColumnOrder").PropertyValue))
            values("ListViewColumnOrder").PropertyValue = "Name;Größe & Typ <Test>"
            first.SetPropertyValues(context, values)
            Dim reloaded As New TestSettingsProvider(firstPath)
            Assert.AreEqual("Name;Größe & Typ <Test>", CStr(reloaded.GetPropertyValues(context, properties)("ListViewColumnOrder").PropertyValue))
            Assert.AreEqual(String.Empty, CStr(second.GetPropertyValues(context, properties)("ListViewColumnOrder").PropertyValue))
            Dim framework As String = GetType(TestSettingsProvider).Assembly.GetCustomAttribute(Of TargetFrameworkAttribute)().FrameworkName
            Assert.AreEqual(framework, Directory.GetParent(Path.GetDirectoryName(firstPath)).Name)
        Finally
            If File.Exists(firstPath) Then File.Delete(firstPath)
            Dim settingsDirectory As String = Path.GetDirectoryName(firstPath)
            If Directory.Exists(settingsDirectory) Then Directory.Delete(settingsDirectory)
        End Try
    End Sub

    ''' <summary>Verhindert die unbemerkte Verwendung nicht unterstützter Einstellungstypen.</summary>
    <TestMethod>
    Public Sub Settings_RejectUnsupportedTypes()
        Dim properties As New SettingsPropertyCollection()
        Dim propertyInfo As New SettingsProperty("Number") With {.PropertyType = GetType(Int32)}
        properties.Add(propertyInfo)
        Dim provider As New TestSettingsProvider(TestSettingsProvider.CreateFilePath())
        Dim unused = Assert.ThrowsExactly(Of NotSupportedException)(
            Sub()
                Dim unused1 = provider.GetPropertyValues(New SettingsContext(), properties)
            End Sub)
    End Sub

End Class