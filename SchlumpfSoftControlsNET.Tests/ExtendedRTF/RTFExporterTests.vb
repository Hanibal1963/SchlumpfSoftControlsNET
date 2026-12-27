' --------------------------------------------------------------------------------------------------------
' Datei: RTFExporterTests.vb
' Author: Andreas Sauer
' Datum: 06.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Text
Imports System.Threading
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.ExtendedRTFControl

Namespace SchlumpfSoftControlsNET.Tests.ExtendedRTFControl

    ''' <summary>Prüft die Exportformate und die Integration des Exporthelfers in ExtendedRTF.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class RTFExporterTests

        ''' <summary>RTF-Testdokument mit Unicodezeichen, Formatierung und mehreren Zeilen.</summary>
        Private Const Document As String = "{\rtf1\ansi\ansicpg1252 Gr\'fc\u223?e \b Welt\b0\par Zweite Zeile}"

        ''' <summary>RTF-Testdokument mit einem eingebetteten PNG-Bild.</summary>
        Private Const ImageDocument As String = "{\rtf1\ansi Bild: {\pict\pngblip\picw1\pich1 89504E470D0A1A0A0000000D49484452000000010000000108060000001F15C4890000000D49444154789C63606060F80F0001040100B5B8E5C50000000049454E44AE426082}}"

        ''' <summary>Die von der direkten Export-API unterstützten Ausgabeformate.</summary>
        Private Shared ReadOnly ExportFormats As RTFExportFormat() = {RTFExportFormat.PlainText, RTFExportFormat.Html, RTFExportFormat.Markdown}

        ''' <summary>Der Exporthelfer ist keine öffentliche oder als Komponente verwendbare Klasse.</summary>
        <TestMethod>
        Public Sub Exporter_IsNotAPublicComponent()
            Assert.IsFalse(GetType(RTFExporter).IsPublic)
            Assert.IsFalse(GetType(System.ComponentModel.Component).IsAssignableFrom(GetType(RTFExporter)))
            Assert.AreEqual(GetType(ExtendedRTF).Namespace, GetType(RTFExportFormat).Namespace)
        End Sub

        ''' <summary>Der Export verwendet das gesamte Editor-Dokument und verändert dessen Auswahl nicht.</summary>
        <TestMethod>
        Public Sub Export_ExtendedRtfExportsWholeDocumentWithoutChangingSelection()
            Using editor As New ExtendedRTF()
                editor.Text = "Erster Teil und zweiter Teil"
                editor.Select(0, 6)
                editor.SelectionBold = True
                editor.Select(7, 4)
                Dim originalRtf = editor.Rtf

                For Each exportFormat In ExportFormats
                    Dim result = editor.Export(exportFormat)
                    Assert.AreEqual(RTFExporter.Export(originalRtf, exportFormat), result)
                    Dim visibleText = If(exportFormat = RTFExportFormat.PlainText, result, GetVisibleHtmlText(result))
                    Assert.Contains("Erster", visibleText)
                    Assert.Contains("zweiter Teil", visibleText)
                    Assert.AreEqual(7, editor.SelectionStart)
                    Assert.AreEqual(4, editor.SelectionLength)
                    Assert.AreEqual(originalRtf, editor.Rtf)
                Next
            End Using
        End Sub

        ''' <summary>Der HTML-Texttest berücksichtigt getrennte Formatierungselemente und HTML-Entities.</summary>
        <TestMethod>
        Public Sub VisibleHtmlText_CombinesElementsAndDecodesEntities()
            Dim text = GetVisibleHtmlText("<div><strong>E</strong><strong>rster</strong> &amp; zweiter Teil</div>")
            Assert.Contains("Erster & zweiter Teil", text)
        End Sub

        ''' <summary>Liest den dargestellten Text eines kontrollierten HTML-Testfragments über das Browser-DOM.</summary>
        ''' <param name="html">Ein vom Test erzeugtes HTML-Fragment ohne externe Ressourcen oder Skripte.</param>
        ''' <returns>Der vom Browser dargestellte Text des Dokuments.</returns>
        Private Shared Function GetVisibleHtmlText(html As String) As String
            Using browser As New WebBrowser()
                Dim loaded = False
                AddHandler browser.DocumentCompleted, Sub(sender, args) loaded = True
                browser.DocumentText = html
                Dim timeout = Stopwatch.StartNew()
                While Not loaded AndAlso timeout.Elapsed < TimeSpan.FromSeconds(10)
                    Application.DoEvents()
                    Thread.Sleep(10)
                End While
                Assert.IsTrue(loaded, "Das HTML-Testdokument wurde nicht rechtzeitig geladen.")
                Assert.IsNotNull(browser.Document)
                Assert.IsNotNull(browser.Document.Body)
                Return browser.Document.Body.InnerText
            End Using
        End Function

        ''' <summary>Die direkte Datei-API exportiert den Editorinhalt und erhält die Auswahl.</summary>
        <TestMethod>
        Public Sub ExportToFile_ExtendedRtfWritesWholeDocument()
            Dim path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString() & ".txt")
            Try
                Using editor As New ExtendedRTF()
                    editor.Rtf = Document
                    editor.Select(1, 2)
                    Dim originalRtf = editor.Rtf
                    editor.ExportToFile(RTFExportFormat.PlainText, path)
                    Assert.AreEqual(editor.Export(RTFExportFormat.PlainText), File.ReadAllText(path, New UTF8Encoding(False, True)))
                    Assert.AreEqual(1, editor.SelectionStart)
                    Assert.AreEqual(2, editor.SelectionLength)
                    Assert.AreEqual(originalRtf, editor.Rtf)
                End Using
            Finally
                If File.Exists(path) Then File.Delete(path)
            End Try
        End Sub

        ''' <summary>Die direkte Export-API gibt Fehler für ungültige Formate und Pfade weiter.</summary>
        <TestMethod>
        Public Sub Export_ExtendedRtfRejectsInvalidArguments()
            Using editor As New ExtendedRTF()
                Assert.AreEqual(String.Empty, editor.Export(RTFExportFormat.PlainText))
                Dim formatError = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(
                    Sub()
                        Dim unused = editor.Export(CType(99, RTFExportFormat))
                    End Sub)
                Assert.AreEqual("format", formatError.ParamName)
                Dim pathError = Assert.ThrowsExactly(Of ArgumentNullException)(Sub() editor.ExportToFile(RTFExportFormat.PlainText, Nothing))
                Assert.AreEqual("path", pathError.ParamName)
            End Using
        End Sub

        ''' <summary>Alle Formate enthalten den Unicode-Text des gesamten Dokuments.</summary>
        <TestMethod>
        Public Sub Export_UnicodeAndFormatting()
            Dim text = RTFExporter.Export(Document, RTFExportFormat.PlainText)
            Dim html = RTFExporter.Export(Document, RTFExportFormat.Html)
            Dim markdown = RTFExporter.Export(Document, RTFExportFormat.Markdown)
            Assert.Contains("Grüße Welt", text)
            Assert.Contains("Zweite Zeile", text)
            Assert.Contains("Welt", html)
            Assert.Contains("Zweite Zeile", html)
            Assert.Contains("<", html)
            Assert.AreEqual(html, markdown)
        End Sub

        ''' <summary>PNG-Bilder bleiben in HTML und Markdown als Daten-URI erhalten.</summary>
        <TestMethod>
        Public Sub Export_EmbedsPng()
            For Each exportFormat As RTFExportFormat In {RTFExportFormat.Html, RTFExportFormat.Markdown}
                Dim result = RTFExporter.Export(ImageDocument, exportFormat)
                Assert.Contains("data:image/png;base64,", result)
                Assert.Contains("Bild:", result)
            Next
        End Sub

        ''' <summary>Ein über die Einfüge-API konvertiertes Bild bleibt beim Gesamtdokumentexport erhalten.</summary>
        <TestMethod>
        Public Sub Export_InsertedImagePreservesDocumentAndSelection()
            Using editor As New ExtendedRTF(), bitmap As New Bitmap(2, 2), stream As New MemoryStream()
                bitmap.SetPixel(0, 0, Color.Red)
                bitmap.Save(stream, ImageFormat.Jpeg)
                editor.Text = "Vorher Nachher"
                editor.Select(7, 0)
                editor.InsertImage(stream.ToArray())
                editor.Select(0, 3)
                Dim originalRtf = editor.Rtf
                Dim originalText = editor.Text
                Dim selectionStart = editor.SelectionStart
                Dim selectionLength = editor.SelectionLength
                For Each exportFormat In ExportFormats
                    Dim result = editor.Export(exportFormat)
                    Assert.Contains("Vorher", result)
                    Assert.Contains("Nachher", result)
                    If exportFormat <> RTFExportFormat.PlainText Then
                        Const prefix As String = "data:image/png;base64,"
                        Assert.Contains(prefix, result)
                        Dim start = result.IndexOf(prefix, StringComparison.Ordinal) + prefix.Length
                        Dim finish = result.IndexOf(""""c, start)
                        Assert.IsGreaterThan(start, finish)
                        Dim imageData = Convert.FromBase64String(result.Substring(start, finish - start))
                        Using imageStream As New MemoryStream(imageData), image As Image = Image.FromStream(imageStream)
                            Assert.AreEqual(2, image.Width)
                            Assert.AreEqual(2, image.Height)
                        End Using
                    End If
                    Assert.AreEqual(originalRtf, editor.Rtf)
                    Assert.AreEqual(originalText, editor.Text)
                    Assert.AreEqual(selectionStart, editor.SelectionStart)
                    Assert.AreEqual(selectionLength, editor.SelectionLength)
                Next
            End Using
        End Sub

        ''' <summary>Ein eingefügter Link wird ohne Änderung des Dokuments oder der Auswahl exportiert.</summary>
        <TestMethod>
        Public Sub Export_InsertedLinkPreservesDocumentAndSelection()
            Using editor As New ExtendedRTF()
                editor.Text = "Vorher Nachher"
                editor.Select(7, 0)
                editor.InsertLink("Grüße", "https://example.org/path")
                editor.Select(0, 3)
                Dim originalRtf = editor.Rtf
                Dim originalText = editor.Text
                Dim selectionStart = editor.SelectionStart
                Dim selectionLength = editor.SelectionLength
                For Each exportFormat In ExportFormats
                    Dim result = editor.Export(exportFormat)
                    Dim visibleText = If(exportFormat = RTFExportFormat.PlainText, result, GetVisibleHtmlText(result))
                    Assert.Contains("Vorher", visibleText)
                    Assert.Contains("Grüße", visibleText)
                    Assert.Contains("Nachher", visibleText)
                    If exportFormat <> RTFExportFormat.PlainText Then
                        Assert.Contains("href=", result)
                        Assert.Contains("https://example.org/path", result)
                    End If
                    Assert.AreEqual(originalRtf, editor.Rtf)
                    Assert.AreEqual(originalText, editor.Text)
                    Assert.AreEqual(selectionStart, editor.SelectionStart)
                    Assert.AreEqual(selectionLength, editor.SelectionLength)
                Next
            End Using
        End Sub

        ''' <summary>Der Datei-Export eines eingefügten Links verwendet in allen Formaten UTF-8 ohne BOM.</summary>
        <TestMethod>
        Public Sub ExportToFile_InsertedLinkWritesUtf8WithoutChangingDocument()
            Dim path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString())
            Try
                Using editor As New ExtendedRTF()
                    editor.InsertLink("Grüße", "https://example.org/path")
                    editor.Select(0, 3)
                    Dim originalRtf = editor.Rtf
                    Dim originalText = editor.Text
                    Dim selectionStart = editor.SelectionStart
                    Dim selectionLength = editor.SelectionLength
                    For Each exportFormat In ExportFormats
                        Dim expected = editor.Export(exportFormat)
                        editor.ExportToFile(exportFormat, path)
                        Dim bytes = File.ReadAllBytes(path)
                        Assert.IsNotEmpty(bytes)
                        Assert.AreNotEqual(CByte(&HEF), bytes(0))
                        Assert.AreEqual(expected, New UTF8Encoding(False, True).GetString(bytes))
                        Assert.AreEqual(originalRtf, editor.Rtf)
                        Assert.AreEqual(originalText, editor.Text)
                        Assert.AreEqual(selectionStart, editor.SelectionStart)
                        Assert.AreEqual(selectionLength, editor.SelectionLength)
                    Next
                End Using
            Finally
                If File.Exists(path) Then File.Delete(path)
            End Try
        End Sub

        ''' <summary>Der Datei-Export schreibt unveränderten Inhalt in UTF-8 ohne BOM.</summary>
        <TestMethod>
        Public Sub ExportToFile_WritesUtf8()
            Dim path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString() & ".txt")
            Try
                RTFExporter.ExportToFile(Document, RTFExportFormat.PlainText, path)
                Dim bytes = File.ReadAllBytes(path)
                Assert.AreEqual(RTFExporter.Export(Document, RTFExportFormat.PlainText), New UTF8Encoding(False, True).GetString(bytes))
                Assert.AreNotEqual(CByte(&HEF), bytes(0))
            Finally
                If File.Exists(path) Then File.Delete(path)
            End Try
        End Sub

        ''' <summary>Ungültige Eingaben werden nicht als Text interpretiert.</summary>
        <TestMethod>
        Public Sub Export_RejectsInvalidInput()
            Dim nullError = Assert.ThrowsExactly(Of ArgumentNullException)(
                Sub()
                    Dim unused = RTFExporter.Export(Nothing, RTFExportFormat.Html)
                End Sub)
            Assert.AreEqual("rtf", nullError.ParamName)
            Dim formatError = Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(
                Sub()
                    Dim unused = RTFExporter.Export(Document, CType(99, RTFExportFormat))
                End Sub)
            Assert.AreEqual("format", formatError.ParamName)
            Dim invalidError = Assert.ThrowsExactly(Of ArgumentException)(
                Sub()
                    Dim unused = RTFExporter.Export("kein RTF", RTFExportFormat.Html)
                End Sub)
            Assert.IsNotNull(invalidError)
        End Sub

    End Class

End Namespace
