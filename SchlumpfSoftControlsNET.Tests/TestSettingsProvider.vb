' --------------------------------------------------------------------------------------------------------
' Datei: TestSettingsProvider.vb
' Author: Andreas Sauer
' Datum: 30.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Configuration
Imports System.IO
Imports System.Reflection
Imports System.Runtime.Versioning
Imports System.Xml.Linq

''' <summary>Speichert die Zeichenfolgeneinstellungen eines Testhosts getrennt von anderen Testläufen.</summary>
Friend NotInheritable Class TestSettingsProvider

    Inherits SettingsProvider

    ''' <summary>Enthält den exklusiven Speicherort dieses Testhosts.</summary>
    Private ReadOnly _filePath As String

    ''' <summary>Initialisiert den Anbieter mit einer eigenen Datei.</summary>
    ''' <param name="filePath">Pfad der Datei für die Testeinstellungen.</param>
    Public Sub New(filePath As String)
        Me._filePath = filePath
        Me.Initialize(NameOf(TestSettingsProvider), Nothing)
    End Sub

    ''' <summary>Bezeichnet die Anwendung, deren Einstellungen dieser Anbieter verwaltet.</summary>
    Public Overrides Property ApplicationName As String = NameOf(SchlumpfSoftControlsNET)

    ''' <summary>Lädt die Einstellungen oder verwendet deren deklarierte Standardwerte.</summary>
    ''' <param name="context">Kontext der Einstellungsgruppe.</param>
    ''' <param name="collection">Angeforderte Einstellungen.</param>
    ''' <returns>Die geladenen Einstellungswerte.</returns>
    Public Overrides Function GetPropertyValues(context As SettingsContext, collection As SettingsPropertyCollection) As SettingsPropertyValueCollection
        Dim document As XDocument = If(File.Exists(Me._filePath), XDocument.Load(Me._filePath), New XDocument(New XElement("settings")))
        Dim result As New SettingsPropertyValueCollection()
        For Each propertyInfo As SettingsProperty In collection
            ValidateProperty(propertyInfo)
            Dim entry As XElement = document.Root.Elements("setting").SingleOrDefault(Function(element) CStr(element.Attribute("name")) = propertyInfo.Name)
            Dim value As New SettingsPropertyValue(propertyInfo)
            If entry IsNot Nothing Then value.PropertyValue = entry.Value
            result.Add(value)
        Next
        Return result
    End Function

    ''' <summary>Speichert die Werte der angeforderten Einstellungen in der Testdatei.</summary>
    ''' <param name="context">Kontext der Einstellungsgruppe.</param>
    ''' <param name="collection">Zu speichernde Einstellungen.</param>
    Public Overrides Sub SetPropertyValues(context As SettingsContext, collection As SettingsPropertyValueCollection)
        Dim document As XDocument = If(File.Exists(Me._filePath), XDocument.Load(Me._filePath), New XDocument(New XElement("settings")))
        For Each value As SettingsPropertyValue In collection
            ValidateProperty(value.Property)
            Dim entry As XElement = document.Root.Elements("setting").SingleOrDefault(Function(element) CStr(element.Attribute("name")) = value.Name)
            If entry Is Nothing Then
                entry = New XElement("setting", New XAttribute("name", value.Name))
                document.Root.Add(entry)
            End If
            entry.Value = CStr(value.PropertyValue)
        Next
        Dim unused = Directory.CreateDirectory(Path.GetDirectoryName(Me._filePath))
        document.Save(Me._filePath)
    End Sub

    ''' <summary>Verhindert, dass zusätzliche Einstellungstypen unbemerkt falsch gespeichert werden.</summary>
    ''' <param name="propertyInfo">Zu prüfende Einstellung.</param>
    Private Shared Sub ValidateProperty(propertyInfo As SettingsProperty)
        If propertyInfo.PropertyType IsNot GetType(String) OrElse Not propertyInfo.Attributes.Contains(GetType(UserScopedSettingAttribute)) Then
            Throw New NotSupportedException($"Die Testeinstellung '{propertyInfo.Name}' muss eine benutzerbezogene Zeichenfolge sein.")
        End If
    End Sub

    ''' <summary>Erzeugt einen nach Zielframework und Testlauf getrennten Dateipfad.</summary>
    ''' <returns>Ein eindeutiger Pfad für den aktuellen Testhost.</returns>
    Friend Shared Function CreateFilePath() As String
        Dim framework As String = GetType(TestSettingsProvider).Assembly.GetCustomAttribute(Of TargetFrameworkAttribute)().FrameworkName
        Return Path.Combine(Path.GetTempPath(), "SchlumpfSoftControlsNET.Tests", framework, Guid.NewGuid().ToString("N"), "user.config")
    End Function

End Class