' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSafeDirect2DHandle.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Imports Microsoft.Win32.SafeHandles

Namespace TransparentLabelControl

	''' <summary>Verwaltet eine native Direct2D-COM-Referenz.</summary>
	Friend NotInheritable Class TransparentLabelSafeDirect2DHandle

		Inherits SafeHandleZeroOrMinusOneIsInvalid

		''' <summary>Initialisiert ein leeres Handle für den nativen Marshaler.</summary>
		Public Sub New()
			MyBase.New(True)
		End Sub

		''' <summary>Gibt die verwaltete COM-Referenz frei.</summary>
		''' <returns>Immer True nach der Freigabe.</returns>
		Protected Overrides Function ReleaseHandle() As Boolean
			Dim remainingReferences As Int32 = Marshal.Release(Me.handle)
			Return True
		End Function

	End Class

End Namespace
