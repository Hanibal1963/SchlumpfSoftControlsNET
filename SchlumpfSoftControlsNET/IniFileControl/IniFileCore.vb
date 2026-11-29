' --------------------------------------------------------------------------------------------------------
' Datei: IniFileCore.vb
' Author: Andreas Sauer
' Datum: 29.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections.Generic
Imports System.IO

Namespace IniFileControl

    ''' <summary>Verarbeitet INI-Dateien unabhängig von Windows Forms und der Komponentenoberfläche.</summary>
    Friend NotInheritable Class IniFileCore

        ''' <summary>Kommentare vor dem ersten Abschnitt.</summary>
        Friend ReadOnly FileComments As New List(Of String)

        ''' <summary>Abschnitte und ihre Einträge in der bisherigen Wörterbuchstruktur.</summary>
        Friend ReadOnly Sections As New Dictionary(Of String, Dictionary(Of String, String))

        ''' <summary>Kommentare der jeweiligen Abschnitte.</summary>
        Friend ReadOnly SectionComments As New Dictionary(Of String, List(Of String))

        ''' <summary>Zeilenbezogene Warnungen der Analyse.</summary>
        Friend ReadOnly Warnings As New List(Of String)

        ''' <summary>Liest den Dateiinhalt mit dem bisherigen BOM- und Kodierungsverhalten.</summary>
        ''' <param name="path">Pfad der Eingabedatei.</param>
        ''' <returns>Die gelesenen Zeilen.</returns>
        Friend Shared Function ReadLines(path As String) As String()
            Return File.ReadAllLines(path)
        End Function

        ''' <summary>Schreibt den Zeilenpuffer zunächst in eine neue Datei im Zielverzeichnis und ersetzt anschließend das Ziel.</summary>
        ''' <param name="path">Pfad der Ausgabedatei.</param>
        ''' <param name="lines">Zu schreibende Zeilen.</param>
        ''' <remarks>Das Ersetzen beziehungsweise Umbenennen muss vom Ziel-Dateisystem unterstützt werden; Fehler werden weitergegeben.</remarks>
        Friend Shared Sub WriteLines(path As String, lines As String())

            Dim destination As String = System.IO.Path.GetFullPath(path)
            Dim directory As String = System.IO.Path.GetDirectoryName(destination)
            Dim temporaryPath As String = System.IO.Path.Combine(directory, System.IO.Path.GetRandomFileName())
            Dim created As Boolean = False

            Try

                Using stream As New FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None)

                    created = True

                    Using writer As New StreamWriter(stream)

                        For Each line As String In lines
                            writer.WriteLine(line)
                        Next

                    End Using

                End Using

                If File.Exists(destination) Then
                    File.Replace(temporaryPath, destination, Nothing)
                Else
                    File.Move(temporaryPath, destination)
                End If

                created = False

            Finally

                If created Then File.Delete(temporaryPath)

            End Try

        End Sub

        ''' <summary>Analysiert Zeilen in ein neues, von der Darstellung unabhängiges Datenmodell.</summary>
        ''' <param name="lines">Zu analysierende Zeilen.</param>
        ''' <param name="commentPrefix">Präfix für Kommentarzeilen.</param>
        ''' <returns>Das analysierte Modell mit Warnungen.</returns>
        Friend Shared Function Parse(lines As String(), commentPrefix As Char) As IniFileCore

            Dim result As New IniFileCore()
            Dim currentSection As String = String.Empty

            For index As Int32 = 0 To lines.Length - 1

                Dim line As String = lines(index).Trim()
                Dim lineNumber As Int32 = index + 1

                If line.Length = 0 Then
                    Continue For
                ElseIf line.Chars(0) = commentPrefix AndAlso String.IsNullOrEmpty(currentSection) Then
                    result.FileComments.Add(line.Substring(1).Trim())
                ElseIf line.Chars(0) = "["c Then

                    If line.Length < 2 OrElse line.Chars(line.Length - 1) <> "]"c OrElse String.IsNullOrWhiteSpace(line.Substring(1, line.Length - 2)) Then
                        currentSection = String.Empty
                        result.Warnings.Add($"Zeile {lineNumber}: Ungültiger Abschnitt; folgende Einträge werden bis zum nächsten Abschnitt ignoriert.")
                    Else

                        currentSection = line.Substring(1, line.Length - 2).Trim()

                        If result.Sections.ContainsKey(currentSection) Then
                            result.Warnings.Add($"Zeile {lineNumber}: Abschnitt '{currentSection}' ist doppelt; Einträge werden zusammengeführt.")
                        Else
                            result.Sections.Add(currentSection, New Dictionary(Of String, String))
                            result.SectionComments.Add(currentSection, New List(Of String))
                        End If

                    End If

                ElseIf Not String.IsNullOrEmpty(currentSection) AndAlso line.Chars(0) = commentPrefix Then
                    result.SectionComments.Item(currentSection).Add(line.Substring(1).Trim())
                ElseIf Not String.IsNullOrEmpty(currentSection) AndAlso line.Contains("="c) Then

                    Dim separator As Int32 = line.IndexOf("="c)
                    Dim name As String = line.Substring(0, separator).Trim()

                    If name.Length = 0 Then
                        result.Warnings.Add($"Zeile {lineNumber}: Eintrag ohne Namen wird ignoriert.")
                    ElseIf result.Sections.Item(currentSection).ContainsKey(name) Then
                        result.Warnings.Add($"Zeile {lineNumber}: Eintrag '{name}' ist doppelt; der erste Wert bleibt erhalten.")
                    Else
                        result.Sections.Item(currentSection).Add(name, line.Substring(separator + 1).Trim())
                    End If

                Else
                    result.Warnings.Add($"Zeile {lineNumber}: Nicht erkannte Zeile wird ignoriert.")
                End If
            Next
            Return result

        End Function

        ''' <summary>Serialisiert das Modell im bisherigen INI-Zeilenformat.</summary>
        ''' <param name="commentPrefix">Präfix für ausgegebene Kommentarzeilen.</param>
        ''' <returns>Ein neuer Zeilenpuffer.</returns>
        Friend Function Serialize(commentPrefix As Char) As String()

            Dim lines As New List(Of String)

            For Each line As String In Me.FileComments
                lines.Add(commentPrefix & " " & line)
            Next

            lines.Add(String.Empty)

            For Each sectionName As String In Me.Sections.Keys

                lines.Add("[" & sectionName & "]")

                For Each comment As String In Me.SectionComments.Item(sectionName)
                    lines.Add(commentPrefix & " " & comment)
                Next

                For Each entryName As String In Me.Sections.Item(sectionName).Keys
                    lines.Add(entryName & " = " & Me.Sections.Item(sectionName).Item(entryName))
                Next

                lines.Add(String.Empty)

            Next

            Return lines.ToArray()

        End Function

    End Class

End Namespace