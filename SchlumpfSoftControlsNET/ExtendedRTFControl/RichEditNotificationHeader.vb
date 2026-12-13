' --------------------------------------------------------------------------------------------------------
' Datei: RichEditNotificationHeader.vb
' Author: Andreas Sauer
' Datum: 13.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace ExtendedRTFControl

	''' <summary>Beschreibt den nativ ausgerichteten Header einer Steuerelementbenachrichtigung.</summary>
	<StructLayout(LayoutKind.Sequential)>
	Friend Structure RichEditNotificationHeader

		''' <summary>Handle des sendenden Controls.</summary>
		Public Window As IntPtr

		''' <summary>Native Control-ID.</summary>
		Public Id As UIntPtr

		''' <summary>Kennung der Benachrichtigung.</summary>
		Public Code As Int32

	End Structure

End Namespace