' --------------------------------------------------------------------------------------------------------
' Datei: NotifyFormTheme.vb
' Author: Andreas Sauer
' Datum: 06.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing

Namespace NotifyFormControl

    ''' <summary>Beschreibt die wiederverwendbaren Farben, Schriften und Symbole eines Benachrichtigungsthemas.</summary>
    Public NotInheritable Class NotifyFormTheme

        ''' <summary>Initialisiert ein Theme mit den vollständigen Darstellungswerten und dem zugehörigen Icon-Set.</summary>
        ''' <param name="backgroundColor">Hintergrundfarbe des Popup-Formulars.</param>
        ''' <param name="textFieldColor">Hintergrundfarbe des Nachrichtentextfeldes.</param>
        ''' <param name="titleBarColor">Hintergrundfarbe der Titelzeile.</param>
        ''' <param name="fontColor">Textfarbe für Titel, Nachricht und Schließen-Schaltfläche.</param>
        ''' <param name="font">Schrift für Titel und Nachricht; die Instanz wird nicht vom Theme freigegeben.</param>
        ''' <param name="icons">Icon-Set für die vier Werte von <see cref="NotifyFormStyle"/>.</param>
        ''' <exception cref="ArgumentNullException">Wird ausgelöst, wenn <paramref name="font"/> oder <paramref name="icons"/> fehlt.</exception>
        Public Sub New(backgroundColor As Color, textFieldColor As Color, titleBarColor As Color, fontColor As Color, font As Font, icons As NotifyFormIconSet)
            ArgumentNullException.ThrowIfNull(font)
            ArgumentNullException.ThrowIfNull(icons)

            Me.BackgroundColor = backgroundColor
            Me.TextFieldColor = textFieldColor
            Me.TitleBarColor = titleBarColor
            Me.FontColor = fontColor
            Me.Font = font
            Me.Icons = icons
        End Sub

        ''' <summary>Gibt die Hintergrundfarbe des Popup-Formulars zurück.</summary>
        ''' <value>Die Hintergrundfarbe der gesamten Benachrichtigung.</value>
        Public ReadOnly Property BackgroundColor As Color

        ''' <summary>Gibt die Hintergrundfarbe des Nachrichtentextfeldes zurück.</summary>
        ''' <value>Die Hintergrundfarbe der Nachrichtenfläche.</value>
        Public ReadOnly Property TextFieldColor As Color

        ''' <summary>Gibt die Hintergrundfarbe der Titelzeile zurück.</summary>
        ''' <value>Die Farbe von Titelzeile, Trennbereich und Schließen-Schaltfläche.</value>
        Public ReadOnly Property TitleBarColor As Color

        ''' <summary>Gibt die Textfarbe der Benachrichtigung zurück.</summary>
        ''' <value>Die Vordergrundfarbe für Titel, Nachricht und Schließen-Schaltfläche.</value>
        Public ReadOnly Property FontColor As Color

        ''' <summary>Gibt die für Titel und Nachricht vorgesehene Schrift zurück.</summary>
        ''' <value>Eine vom Aufrufer bereitgestellte, wiederverwendbare Schriftinstanz.</value>
        Public ReadOnly Property Font As Font

        ''' <summary>Gibt das zu diesem Theme gehörende Icon-Set zurück.</summary>
        ''' <value>Die vier stilabhängigen Symbole des Themes.</value>
        Public ReadOnly Property Icons As NotifyFormIconSet

    End Class

End Namespace
