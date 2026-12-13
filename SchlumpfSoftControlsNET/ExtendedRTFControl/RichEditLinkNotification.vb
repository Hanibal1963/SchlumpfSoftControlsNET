' --------------------------------------------------------------------------------------------------------
' Datei: RichEditLinkNotification.vb
' Author: Andreas Sauer
' Datum: 13.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace ExtendedRTFControl

	''' <summary>Beschreibt die auf vier Byte ausgerichtete native ENLINK-Benachrichtigung.</summary>
	<StructLayout(LayoutKind.Sequential, Pack:=4)>
	Friend Structure RichEditLinkNotification

		''' <summary>Nativ ausgerichteter Benachrichtigungskopf einschließlich seiner Auffüllbytes.</summary>
		Public Header As RichEditNotificationHeader

		''' <summary>Auslösende Fensternachricht.</summary>
		Public Message As Int32

		''' <summary>Erster Nachrichtenparameter.</summary>
		Public WParam As IntPtr

		''' <summary>Zweiter Nachrichtenparameter.</summary>
		Public LParam As IntPtr

		''' <summary>Erste native Zeichenposition des Linkziels.</summary>
		Public Start As Int32

		''' <summary>Exklusive letzte native Zeichenposition des Linkziels.</summary>
		Public Finish As Int32

	End Structure

End Namespace