' --------------------------------------------------------------------------------------------------------
' Datei: RTFExporter.vb
' Author: Andreas Sauer
' Datum: 06.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.IO
Imports System.Text
Imports System.Threading
Imports System.Windows.Forms

Imports RtfPipe

Namespace RTFExporterControl

    ''' <summary>Zielformat für den Export eines vollständigen RTF-Dokuments.</summary>
    Public Enum RTFExportFormat

        ''' <summary>Unformatierter Text ohne eingebettete Bilder.</summary>
        PlainText

        ''' <summary>HTML mit eingebetteten Bildern.</summary>
        Html

        ''' <summary>Markdown mit einem HTML-Block zur Erhaltung der Formatierung.</summary>
        Markdown

    End Enum

    ''' <summary>Exportiert ein vollständiges RTF-Dokument unabhängig von einem Editor.</summary>
    ''' <remarks>Die Validierung und der Klartext-Export verwenden Windows Rich Edit und erfordern einen STA-Thread. HTML ist nicht für die Anzeige nicht vertrauenswürdiger Eingaben bereinigt.</remarks>
    Public Class RTFExporter

        Inherits Component

        ''' <summary>Konvertiert das vollständige RTF-Dokument in das gewünschte Format.</summary>
        ''' <param name="rtf">Vollständiger RTF-Inhalt.</param>
        ''' <param name="format">Gewünschtes Ausgabeformat.</param>
        ''' <returns>Der konvertierte Inhalt.</returns>
        ''' <exception cref="ArgumentNullException">Der RTF-Inhalt ist Nothing.</exception>
        ''' <exception cref="ArgumentException">Der RTF-Inhalt ist ungültig.</exception>
        ''' <exception cref="ArgumentOutOfRangeException">Das Ausgabeformat ist unbekannt.</exception>
        ''' <exception cref="InvalidOperationException">Der aufrufende Thread ist kein STA-Thread.</exception>
        Public Shared Function Export(rtf As String, format As RTFExportFormat) As String
#If NET8_0_OR_GREATER Then
            ArgumentNullException.ThrowIfNull(rtf)
#Else
            If rtf Is Nothing Then Throw New ArgumentNullException(NameOf(rtf))
#End If
            If format <> RTFExportFormat.PlainText AndAlso format <> RTFExportFormat.Html AndAlso format <> RTFExportFormat.Markdown Then Throw New ArgumentOutOfRangeException(NameOf(format))
            If Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA Then Throw New InvalidOperationException("Der RTF-Export erfordert einen STA-Thread.")

            ' Rich Edit prüft die Eingabe und liefert den Text ohne Änderung eines vorhandenen Editors.
            Using document As New RichTextBox()
                document.Rtf = rtf
                If format = RTFExportFormat.PlainText Then Return document.Text
            End Using

#If NETCOREAPP Then
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)
#End If
            Dim settings As New RtfHtmlSettings With {
                .ImageUriGetter = AddressOf EmbedImage
            }
            Dim source As New RtfSource(New StringReader(rtf))
            Dim html = Global.RtfPipe.Rtf.ToHtml(source, settings)
            Return html
        End Function

        ''' <summary>Schreibt den Export als UTF-8-Datei ohne Byte-Reihenfolge-Markierung.</summary>
        ''' <param name="rtf">Vollständiger RTF-Inhalt.</param>
        ''' <param name="format">Gewünschtes Ausgabeformat.</param>
        ''' <param name="path">Pfad der Ausgabedatei; vorhandene Dateien werden überschrieben.</param>
        Public Shared Sub ExportToFile(rtf As String, format As RTFExportFormat, path As String)
#If NET8_0_OR_GREATER Then
            ArgumentNullException.ThrowIfNull(path)
#Else
            If path Is Nothing Then Throw New ArgumentNullException(NameOf(path))
#End If
            Dim content = Export(rtf, format)
            File.WriteAllText(path, content, New UTF8Encoding(False, True))
        End Sub

        ''' <summary>Bettet unterstützte Bilddaten als Data-URI ein und verweigert nicht browserfähige Formate.</summary>
        ''' <param name="picture">Das aus dem RTF gelesene Bild.</param>
        ''' <returns>Eine Data-URI mit dem Originalbild.</returns>
        Private Shared Function EmbedImage(picture As Picture) As String
            Dim mime = picture.MimeType()
            If picture.Bytes Is Nothing OrElse picture.Bytes.Length = 0 Then Throw New InvalidDataException("Das RTF-Bild enthält keine Bilddaten.")
            If mime <> "image/png" AndAlso mime <> "image/jpeg" Then Throw New NotSupportedException("Nicht unterstütztes RTF-Bildformat: " & mime)
            Return "data:" & mime & ";base64," & Convert.ToBase64String(picture.Bytes)
        End Function

    End Class

End Namespace
