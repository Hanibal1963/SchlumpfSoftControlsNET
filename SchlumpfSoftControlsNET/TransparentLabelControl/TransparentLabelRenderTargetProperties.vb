' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelRenderTargetProperties.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

	Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

		''' <summary>Beschreibt die Konfiguration eines nativen Direct2D-Zeichenziels.</summary>
		<StructLayout(LayoutKind.Sequential)>
		Private Structure TransparentLabelRenderTargetProperties

			''' <summary>Art des Zeichenziels.</summary>
			Public TargetType As Int32

			''' <summary>Format und Alphamodus.</summary>
			Public PixelFormat As TransparentLabelNativePixelFormat

			''' <summary>Horizontale Auflösung.</summary>
			Public DpiX As Single

			''' <summary>Vertikale Auflösung.</summary>
			Public DpiY As Single

			''' <summary>Verwendungsoptionen.</summary>
			Public Usage As Int32

			''' <summary>Minimale Direct2D-Featurestufe.</summary>
			Public MinimumLevel As Int32

		End Structure

	End Class

End Namespace
