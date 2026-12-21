' --------------------------------------------------------------------------------------------------------
' Datei: NotifyFormThemes.vb
' Author: Andreas Sauer
' Datum: 06.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing
Imports System.Windows.Forms

Namespace NotifyFormControl

	''' <summary>Stellt die mitgelieferten, wiederverwendbaren Themes des NotifyFormControl bereit.</summary>
	Public NotInheritable Class NotifyFormThemes

		''' <summary>Verhindert die Instanziierung der Sammlung statischer Theme-Presets.</summary>
		Private Sub New()
		End Sub

		''' <summary>Helles Theme mit neutraler Titelzeile und schwarzer Schrift.</summary>
		''' <value>Das gemeinsam verwendete helle Standardtheme.</value>
		Public Shared ReadOnly Property Bright As NotifyFormTheme = CreateBrightTheme()

		''' <summary>Farbiges Theme mit hellblauem Inhaltsbereich und türkisfarbener Titelzeile.</summary>
		''' <value>Das gemeinsam verwendete farbige Theme.</value>
		Public Shared ReadOnly Property Colorful As NotifyFormTheme = CreateColorfulTheme()

		''' <summary>Dunkles Theme mit kontrastreicher weißer Schrift.</summary>
		''' <value>Das gemeinsam verwendete dunkle Theme.</value>
		Public Shared ReadOnly Property Dark As NotifyFormTheme = CreateDarkTheme()

		''' <summary>Erstellt das helle Standardtheme aus den vorhandenen Ressourcen.</summary>
		''' <returns>Ein vollständiges helles Theme.</returns>
		Private Shared Function CreateBrightTheme() As NotifyFormTheme
			Return New NotifyFormTheme(Color.White, Color.White, Color.Gray, Color.Black, Control.DefaultFont, CreateDefaultIconSet())
		End Function

		''' <summary>Erstellt das farbige Theme aus den vorhandenen Ressourcen.</summary>
		''' <returns>Ein vollständiges farbiges Theme.</returns>
		Private Shared Function CreateColorfulTheme() As NotifyFormTheme
			Return New NotifyFormTheme(Color.LightBlue, Color.LightBlue, Color.LightSeaGreen, Color.White, Control.DefaultFont, CreateDefaultIconSet())
		End Function

		''' <summary>Erstellt das dunkle Theme aus den vorhandenen Ressourcen.</summary>
		''' <returns>Ein vollständiges dunkles Theme.</returns>
		Private Shared Function CreateDarkTheme() As NotifyFormTheme
			Dim darkColor As Color = Color.FromArgb(83, 79, 75)
			Return New NotifyFormTheme(darkColor, darkColor, Color.FromArgb(60, 57, 54), Color.White, Control.DefaultFont, CreateDefaultIconSet())
		End Function

		''' <summary>Ordnet die vorhandenen Standardressourcen den vier Benachrichtigungsstilen zu.</summary>
		''' <returns>Ein Icon-Set mit den unveränderten Projektressourcen.</returns>
		Private Shared Function CreateDefaultIconSet() As NotifyFormIconSet
            Return New NotifyFormIconSet(
                My.Resources.NotifyFormControl_Information,
                My.Resources.NotifyFormControl_Question,
                My.Resources.NotifyFormControl_CriticalError,
                My.Resources.NotifyFormControl_Warning)
        End Function

    End Class

End Namespace
