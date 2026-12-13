' --------------------------------------------------------------------------------------------------------
' Datei: ITextRange.vb
' Author: Andreas Sauer
' Datum: 13.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace ExtendedRTFControl

	''' <summary>Beschreibt den Anfang der nativen TOM-Textbereichsschnittstelle.</summary>
	<ComImport, Guid("8CC497C2-A1DF-11CE-8098-00AA0047BE5D"), InterfaceType(ComInterfaceType.InterfaceIsDual)>
	Friend Interface ITextRange

		''' <summary>Liest den Text des Bereichs einschließlich versteckter Zeichen.</summary>
		''' <param name="text">Empfängt den nativen Text.</param>
		''' <returns>Das native HRESULT.</returns>
		<PreserveSig>
		Function GetText(<MarshalAs(UnmanagedType.BStr)> ByRef text As String) As Int32

	End Interface

End Namespace