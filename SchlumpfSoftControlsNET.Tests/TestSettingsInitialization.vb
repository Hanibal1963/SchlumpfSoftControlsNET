' --------------------------------------------------------------------------------------------------------
' Datei: TestSettingsInitialization.vb
' Author: Andreas Sauer
' Datum: 30.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Configuration
Imports System.IO

Imports Microsoft.VisualStudio.TestTools.UnitTesting

#Disable Warning MSTEST0016 ' Die Testklasse muss eine Testmethode aufweisen.
''' <summary>Isoliert die Benutzereinstellungen der Controls vor dem ersten Testzugriff.</summary>
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
Public NotInheritable Class TestSettingsInitialization
#Enable Warning MSTEST0016 ' Die Testklasse muss eine Testmethode aufweisen.

    ''' <summary>Enthält den Speicherort des aktuellen Testlaufs.</summary>
    Private Shared _filePath As String

    ''' <summary>Ersetzt den Standardanbieter, bevor Tests auf Einstellungen zugreifen.</summary>
    ''' <param name="context">Kontext des Testlaufs.</param>
    <AssemblyInitialize>
    Public Shared Sub Initialize(context As TestContext)
        _filePath = TestSettingsProvider.CreateFilePath()
        Dim settings = SchlumpfSoft.ControlsNET.My.MySettings.Default
        Dim provider As New TestSettingsProvider(_filePath)
        settings.Providers.Add(provider)
        For Each propertyInfo As SettingsProperty In settings.Properties
            propertyInfo.Provider = provider
        Next
    End Sub

    ''' <summary>Entfernt ausschließlich die Dateien des abgeschlossenen Testlaufs.</summary>
    <AssemblyCleanup>
    Public Shared Sub Cleanup()
        If _filePath IsNot Nothing Then
            If File.Exists(_filePath) Then File.Delete(_filePath)
            Dim settingsDirectory As String = Path.GetDirectoryName(_filePath)
            If Directory.Exists(settingsDirectory) Then Directory.Delete(settingsDirectory)
        End If
    End Sub

End Class