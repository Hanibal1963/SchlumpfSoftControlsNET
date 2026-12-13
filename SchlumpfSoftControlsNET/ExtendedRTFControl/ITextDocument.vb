' --------------------------------------------------------------------------------------------------------
' Datei: ITextDocument.vb
' Author: Andreas Sauer
' Datum: 13.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace ExtendedRTFControl

	''' <summary>Beschreibt die benötigten Methoden der nativen TOM-Dokumentschnittstelle.</summary>
	''' <remarks>Die nicht verwendeten Methoden erhalten ihre Plätze in der COM-VTable; die Edit-Collection-Methoden und Range werden aufgerufen.</remarks>
	<ComImport, Guid("8CC497C0-A1DF-11CE-8098-00AA0047BE5D"), InterfaceType(ComInterfaceType.InterfaceIsDual)>
	Friend Interface ITextDocument

		''' <summary>Reserviert den nativen VTable-Platz für GetName.</summary>
		Sub GetName()

		''' <summary>Reserviert den nativen VTable-Platz für GetSelection.</summary>
		Sub GetSelection()

		''' <summary>Reserviert den nativen VTable-Platz für GetStoryCount.</summary>
		Sub GetStoryCount()

		''' <summary>Reserviert den nativen VTable-Platz für GetStoryRanges.</summary>
		Sub GetStoryRanges()

		''' <summary>Reserviert den nativen VTable-Platz für GetSaved.</summary>
		Sub GetSaved()

		''' <summary>Reserviert den nativen VTable-Platz für SetSaved.</summary>
		Sub SetSaved()

		''' <summary>Reserviert den nativen VTable-Platz für GetDefaultTabStop.</summary>
		Sub GetDefaultTabStop()

		''' <summary>Reserviert den nativen VTable-Platz für SetDefaultTabStop.</summary>
		Sub SetDefaultTabStop()

		''' <summary>Reserviert den nativen VTable-Platz für New.</summary>
		Sub NewDocument()

		''' <summary>Reserviert den nativen VTable-Platz für Open.</summary>
		Sub Open()

		''' <summary>Reserviert den nativen VTable-Platz für Save.</summary>
		Sub Save()

		''' <summary>Reserviert den nativen VTable-Platz für Freeze.</summary>
		Sub Freeze()

		''' <summary>Reserviert den nativen VTable-Platz für Unfreeze.</summary>
		Sub Unfreeze()

		''' <summary>Beginnt die native Gruppierung von Undo-Operationen.</summary>
		''' <returns>Das unveränderte native HRESULT, insbesondere S_OK oder S_FALSE.</returns>
		<PreserveSig>
		Function BeginEditCollection() As Int32

		''' <summary>Beendet die native Gruppierung von Undo-Operationen.</summary>
		''' <returns>Das unveränderte native HRESULT.</returns>
		<PreserveSig>
		Function EndEditCollection() As Int32

		''' <summary>Reserviert den nativen VTable-Platz für Undo.</summary>
		Sub Undo()

		''' <summary>Reserviert den nativen VTable-Platz für Redo.</summary>
		Sub Redo()

		''' <summary>Ermittelt einen Textbereich anhand nativer Dokumentpositionen.</summary>
		''' <param name="start">Anfang des Bereichs.</param>
		''' <param name="finish">Ende des Bereichs.</param>
		''' <param name="textRange">Empfängt die freizugebende Bereichsschnittstelle.</param>
		''' <returns>Das native HRESULT.</returns>
		<PreserveSig>
		Function Range(start As Int32, finish As Int32, <MarshalAs(UnmanagedType.Interface)> ByRef textRange As ITextRange) As Int32

	End Interface

End Namespace