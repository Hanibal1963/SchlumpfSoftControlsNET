# SchlumpfSoftControlsNET

Eine Sammlung verschiedener Controls.

Diese Sammlung funktioniert unter .NET Framework 4.6.2 bis 4.8 und unter .NET 8.0 bis .NET 11.0 (Windows Forms).

Es wurden gegenüber der vorherigen Versionen einige Änderungen vorgenommen und neue Controls hinzugefügt sowie die Struktur geändert.

Die Tests verwenden für die benutzerbezogenen Control-Einstellungen einen eigenen Anbieter. Dessen temporäre `user.config` liegt unter `%TEMP%\SchlumpfSoftControlsNET.Tests` in einem nach Zielframework und Testlauf getrennten Verzeichnis und wird nach regulärem Testende gelöscht. Bei einem abgebrochenen Testlauf können Dateien zurückbleiben. Der Anbieter unterstützt derzeit benutzerbezogene Zeichenfolgeneinstellungen; produktive Einstellungen bleiben unverändert.

> &#x26A0; **Hinweis**
>
> *Die beiden ersten Versionen sind mittlerweile nicht mehr im Marketplace verfügbar.*
>
> *Die Codes wurden archiviert:*
>
> [Version 1.](https://github.com/Hanibal1963/SchlumpfSoftControls)
>
> [Version 2.](https://github.com/Hanibal1963/SchlumpfSoftControls2)
>
> Die [3.Version](https://github.com/Hanibal1963/SchlumpfSoftControls3) ist weiterhin verfügbar, wird allerdings nicht mehr gepflegt.

---

## Die Sammlung enthält aktuell folgende Controls

- **[AniGifControl](SchlumpfSoftControlsNET/AniGifControl/AniGifControl.md)** - Ein Control zum Anzeigen von animierten GIF - Grafiken.

- **[ColorProgressBarControl](SchlumpfSoftControlsNET/ColorProgressBarControl/ColorProgressBarControl.md)** - Ein Control zum Anzeigen eines anpassbaren Fortschrittsbalkens mit verschiedenen Farben.

- **[DriveWatcherControl](SchlumpfSoftControlsNET/DriveWatcherControl/DriveWatcherControl.md)** - Ein Control zum Überwachen von Laufwerken und Anzeigen von Informationen über diese.

- **[ExplorerTreeViewControl](SchlumpfSoftControlsNET/ExplorerTreeViewControl/ExplorerTreeViewControl.md)** - Ein Control zum Anzeigen und Navigieren der Windows Verzeichnisstruktur (ähnlich dem linken Bereich des Windows Explorers).

- **[ExtendedRTFControl](SchlumpfSoftControlsNET/ExtendedRTFControl/ExtendedRTFControl.md)** - Ein Control zum Anzeigen von Rich Text Format (RTF) Inhalten mit erweiterten Funktionen.

- **[FileListControl](SchlumpfSoftControlsNET/FileListControl/FileListControl.md)** - Ein Control zum Anzeigen von Dateien in einer Liste mit verschiedenen Ansichten und Funktionen.

- **[IniFileControl](SchlumpfSoftControlsNET/IniFileControl/IniFileControl.md)** - Ein Control zum Anzeigen und Bearbeiten von INI-Dateien mit einer benutzerfreundlichen Oberfläche.

- **[NotifyFormControl](SchlumpfSoftControlsNET/NotifyFormControl/NotifyFormControl.md)** - Ein Control zum Erstellen von Benachrichtigungsformularen, die über der Taskleiste oder anderen Anwendungen angezeigt werden können.

- **[SevenSegmentControl](SchlumpfSoftControlsNET/SevenSegmentControl/SevenSegmentControl.md)** - Ein Control zum Anzeigen von Zahlen im Sieben-Segment-Stil, ähnlich wie bei digitalen Anzeigen.

- **[ShapeControl](SchlumpfSoftControlsNET/ShapeControl/ShapeControl.md)** - Ein Control zum Zeichnen von verschiedenen geometrischen Formen wie Rechtecken, Ellipsen, Linien usw.

- **[TransparentLabelControl](SchlumpfSoftControlsNET/TransparentLabelControl/TransparentLabelControl.md)** - Ein Control zum Anzeigen von transparenten Texten über anderen Steuerelementen oder Hintergründen.

- **[WizardControl](SchlumpfSoftControlsNET/WizardControl/WizardControl.md)** - Ein Control zum Erstellen von mehrseitigen Assistenten (Wizards) mit benutzerdefinierten Seiten und Navigation.

- **[ImageComboBoxControl](SchlumpfSoftControlsNET/ImageComboBoxControl/ImageComboBoxControl.md)** - Ein Control zum Anzeigen einer Combobox mit Symbolen.

- **[PasswordControl](SchlumpfSoftControlsNET/PasswordControl/PasswordControl.md)** - Ein Control zum Eingeben und Validieren von Passwörtern.

- **[RTFExporterControl](SchlumpfSoftControlsNET/RTFExporterControl/RTFExporter.md)** - Ein Control zum Exportieren von Rich Text Format (RTF) Inhalten nach Plaintext, HTML und Markdown. (Die Exportfunktionen werden für die RTF Inhalte des [ExtendedRTFControl](SchlumpfSoftControlsNET/ExtendedRTFControl/ExtendedRTFControl.md) bereitgestellt.)

---

## geplante Änderungen und Erweiterungen

- &#x1F525; Bisher vorhandene Controls auf Optimierungen und Erweiterungen prüfen und umsetzen.

- &#x1F4A1; Neues Control zum anzeigen eines vertikalen Labels hinzufügen.

- &#x1F4A1; Neues Control zum Auslesen und Bearbeiten der EXIF Tags von Bildern hinzufügen.

- &#x1F4A1; Neues Control zum Auslesen und Bearbeiten von ID3 Tags von Musikdateien hinzufügen.

- &#x1F4A1; Neues Control zum Auswählen einer Uhrzeit hinzufügen.

- &#x1F4A1; Neues Control zur Anzeige und Extraktion von Icons aus DLLs oder EXEs.
