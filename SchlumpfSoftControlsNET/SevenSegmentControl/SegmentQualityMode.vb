' --------------------------------------------------------------------------------------------------------
' Datei: SegmentQualityMode.vb
' Author: Andreas Sauer
' Datum: 05.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.ComponentModel

Namespace SevenSegmentControl

	''' <summary>Legt das Verhältnis zwischen Zeichengeschwindigkeit und Kantenglättung fest.</summary>
	''' <remarks>Die Einstellung wird von Einzel- und Mehrfachanzeigen verwendet.</remarks>
	Public Enum SegmentQualityMode

		''' <summary>Zeichnet ohne Kantenglättung und bevorzugt Geschwindigkeit.</summary>
		''' <remarks>Verwendet den schnellen Glättungs- und Pixelversatzmodus.</remarks>
		Performance = 0

		''' <summary>Zeichnet mit Kantenglättung und dem bisherigen Pixelversatz.</summary>
		''' <remarks>Verwendet Antialiasing und den Standard-Pixelversatz.</remarks>
		HighQuality = 1

	End Enum


End Namespace