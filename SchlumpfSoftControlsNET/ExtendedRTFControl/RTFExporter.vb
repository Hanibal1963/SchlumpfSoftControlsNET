' --------------------------------------------------------------------------------------------------------
' Datei: RTFExporter.vb
' Author: Andreas Sauer
' Datum: 06.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.IO
Imports System.Text
Imports System.Threading
Imports System.Windows.Forms

Imports RtfPipe

Namespace ExtendedRTFControl

    ''' <summary>Stellt die gemeinsame Konvertierungslogik für ExtendedRTF bereit.</summary>
    ''' <remarks>Die Validierung und der Klartext-Export verwenden Windows Rich Edit und erfordern einen STA-Thread. HTML ist nicht für die Anzeige nicht vertrauenswürdiger Eingaben bereinigt.</remarks>
    Friend NotInheritable Class RTFExporter

        ''' <summary>Verhindert die Instanziierung des internen Exporthelfers.</summary>
        Private Sub New()
        End Sub

        ''' <summary>Konvertiert das vollständige RTF-Dokument in das gewünschte Format.</summary>
        ''' <param name="rtf">Vollständiger RTF-Inhalt.</param>
        ''' <param name="format">Gewünschtes Ausgabeformat.</param>
        ''' <returns>Der konvertierte Inhalt.</returns>
        ''' <exception cref="ArgumentNullException">Der RTF-Inhalt ist Nothing.</exception>
        ''' <exception cref="ArgumentException">Der RTF-Inhalt ist ungültig.</exception>
        ''' <exception cref="ArgumentOutOfRangeException">Das Ausgabeformat ist unbekannt.</exception>
        ''' <exception cref="InvalidOperationException">Der aufrufende Thread ist kein STA-Thread.</exception>
        Friend Shared Function Export(rtf As String, format As RTFExportFormat) As String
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
        Friend Shared Sub ExportToFile(rtf As String, format As RTFExportFormat, path As String)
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
