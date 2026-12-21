' --------------------------------------------------------------------------------------------------------
' Datei: NotifyFormIconSet.vb
' Author: Andreas Sauer
' Datum: 21.12.2026
' --------------------------------------------------------------------------------------------------------

Namespace NotifyFormControl

	''' <summary>Ordnet jedem Benachrichtigungsstil ein Icon für ein Theme zu.</summary>
	Public NotInheritable Class NotifyFormIconSet

		''' <summary>Initialisiert ein vollständiges Icon-Set.</summary>
		''' <param name="information">Icon für Informationsmeldungen.</param>
		''' <param name="question">Icon für Rückfragen.</param>
		''' <param name="criticalError">Icon für kritische Fehler.</param>
		''' <param name="exclamation">Icon für Warnungen.</param>
		''' <exception cref="ArgumentNullException">Wird ausgelöst, wenn eines der Icons fehlt.</exception>
		Public Sub New(information As Image, question As Image, criticalError As Image, exclamation As Image)
			ArgumentNullException.ThrowIfNull(information)
			ArgumentNullException.ThrowIfNull(question)
			ArgumentNullException.ThrowIfNull(criticalError)
			ArgumentNullException.ThrowIfNull(exclamation)

			Me.Information = information
			Me.Question = question
			Me.CriticalError = criticalError
			Me.Exclamation = exclamation
		End Sub

		''' <summary>Gibt das Informationsicon zurück.</summary>
		''' <value>Das nicht vom Icon-Set verwaltete Informationsbild.</value>
		Public ReadOnly Property Information As Image

		''' <summary>Gibt das Frageicon zurück.</summary>
		''' <value>Das nicht vom Icon-Set verwaltete Fragebild.</value>
		Public ReadOnly Property Question As Image

		''' <summary>Gibt das Icon für kritische Fehler zurück.</summary>
		''' <value>Das nicht vom Icon-Set verwaltete Fehlerbild.</value>
		Public ReadOnly Property CriticalError As Image

		''' <summary>Gibt das Warnicon zurück.</summary>
		''' <value>Das nicht vom Icon-Set verwaltete Warnbild.</value>
		Public ReadOnly Property Exclamation As Image

	End Class

End Namespace
