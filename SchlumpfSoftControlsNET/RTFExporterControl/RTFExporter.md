# RTFExporter

`RTFExporter` exportiert ein vollständiges RTF-Dokument unabhängig von einem Editor als Klartext, HTML oder Markdown. Die Methoden sind Shared und benötigen einen STA-Thread unter Windows.

## 1. Konstruktoren

Der parameterlose Konstruktor erstellt eine Komponente; die Exportmethoden können auch ohne Instanz aufgerufen werden.

## 2. Ereignisse

Es gelten die von `Component` geerbten Ereignisse.

## 3. Eigenschaften

Es gelten die von `Component` geerbten Eigenschaften.

## 4. Funktionen

- `Export(rtf As String, format As RTFExportFormat) As String` konvertiert das vollständige Dokument. `Nothing` verursacht `ArgumentNullException`, ein unbekanntes Format `ArgumentOutOfRangeException`, ungültiges RTF eine Ausnahme von Rich Edit und ein anderer Apartmentzustand `InvalidOperationException`.

- `ExportToFile(rtf As String, format As RTFExportFormat, path As String)` schreibt das Ergebnis als UTF-8 ohne BOM und überschreibt vorhandene Dateien. Konvertierung erfolgt vor dem Öffnen der Datei; Pfad- und Dateifehler werden weitergegeben.

## 5. Hilfstypen/Strukturen

`RTFExportFormat` enthält `PlainText`, `Html` und `Markdown`. Markdown besteht aus dem HTML-Block, um Formatierung und Bilder möglichst zu erhalten; die Darstellung erfordert einen Markdown-Renderer, der HTML und Data-URIs zulässt.

## 6. Hinweise

- Klartext enthält keine Bilder und keine Formatierung. HTML und Markdown betten PNG- und JPEG-Bilder als Data-URI ein; andere erkannte Bildformate verursachen `NotSupportedException`. Nicht alle RTF-Konstrukte werden von RtfPipe unterstützt; insbesondere können komplexe Dokumente vom Original abweichen.

- RtfPipe 2.0.7677.4303 steht unter der [MIT-Lizenz](https://github.com/erdomke/RtfPipe/blob/master/LICENSE). Für moderne .NET-Ziele wird `System.Text.Encoding.CodePages` registriert. BracketPipe wird nicht benötigt, da Markdown HTML enthalten darf.

- HTML-Ausgaben sind nicht bereinigt; nicht vertrauenswürdige Dokumente dürfen nicht ungeprüft in einem Browser dargestellt werden. Insbesondere können RTF-Dokumente gekapseltes HTML oder externe Verweise enthalten.

- Namespace: `SchlumpfSoft.ControlsNET.RTFExporterControl`. Der Aufruf von Windows Rich Edit setzt Windows und einen STA-Thread voraus.

## 7. geplante Optimierungen

Keine.

## 8. geplante Erweiterungen

Keine.
