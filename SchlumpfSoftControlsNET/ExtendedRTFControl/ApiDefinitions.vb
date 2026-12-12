' --------------------------------------------------------------------------------------------------------
' Datei: ApiDefinitions.vb
' Author: Andreas Sauer
' Datum: 06.05.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Runtime.InteropServices
Imports System

Namespace ExtendedRTFControl

    ''' <summary>Stellt die für ExtendedRTF benötigten nativen Windows-Nachrichtenaufrufe bereit.</summary>
    Friend Module ApiDefinitions

        ''' <summary>Fragt eine native Zeichenformatstruktur ab.</summary>
        ''' <param name="hWnd">Handle des Rich-Edit-Steuerelements.</param>
        ''' <param name="msg">Nachricht zur Zeichenformatabfrage.</param>
        ''' <param name="wParam">Bereich der Abfrage.</param>
        ''' <param name="format">Struktur für die abgefragten Attribute.</param>
        ''' <returns>Maske der einheitlichen Attribute.</returns>
        <DllImport("user32.dll", EntryPoint:="SendMessageW")>
        Friend Function GetCharacterFormat(hWnd As IntPtr, msg As Int32, wParam As IntPtr, ByRef format As CharacterFormat) As IntPtr
        End Function

        ''' <summary>Fragt eine native Absatzformatstruktur ab.</summary>
        ''' <param name="hWnd">Handle des Rich-Edit-Steuerelements.</param>
        ''' <param name="msg">Nachricht zur Absatzformatabfrage.</param>
        ''' <param name="wParam">Für diese Abfrage null.</param>
        ''' <param name="format">Struktur für die abgefragten Attribute.</param>
        ''' <returns>Maske der einheitlichen Attribute.</returns>
        <DllImport("user32.dll", EntryPoint:="SendMessageW")>
        Friend Function GetParagraphFormat(hWnd As IntPtr, msg As Int32, wParam As IntPtr, ByRef format As ParagraphFormat) As IntPtr
        End Function

		''' <summary>Ruft die COM-Schnittstelle des Rich-Edit-Steuerelements ab.</summary>
		''' <param name="hWnd">Handle des Rich-Edit-Steuerelements.</param>
		''' <param name="msg">Nachricht zum Abrufen der OLE-Schnittstelle.</param>
		''' <param name="wParam">Nicht verwendeter Parameter; muss null sein.</param>
		''' <param name="richEditOle">Empfängt eine vom Aufrufer freizugebende COM-Referenz.</param>
		''' <returns>Ein Wert ungleich null bei Erfolg, sonst null.</returns>
		<DllImport("user32.dll", EntryPoint:="SendMessageW")>
		Friend Function GetRichEditOle(hWnd As IntPtr, msg As Int32, wParam As IntPtr, ByRef richEditOle As IntPtr) As IntPtr
		End Function

		''' <summary>Sendet eine Nachricht synchron an die Fensterprozedur des angegebenen Fensters.</summary>
		''' <param name="hWnd">Handle des Fensters, das die Nachricht empfängt.</param>
		''' <param name="msg">Kennung der zu sendenden Nachricht, hier insbesondere WM_SETREDRAW.</param>
		''' <param name="wParam">Bei WM_SETREDRAW: True aktiviert und False unterdrückt das Neuzeichnen.</param>
		''' <param name="lParam">Zusätzlicher nachrichtenspezifischer Parameter; bei WM_SETREDRAW IntPtr.Zero.</param>
		''' <returns>Der von der Fensterprozedur zurückgegebene nachrichtenspezifische Wert.</returns>
		<DllImport("user32.dll")>
		Friend Function SendMessage(hWnd As IntPtr, msg As Int32, wParam As Boolean, lParam As IntPtr) As IntPtr
		End Function

	End Module

	''' <summary>Beschreibt die benötigten Methoden der nativen TOM-Dokumentschnittstelle.</summary>
	''' <remarks>Die nicht verwendeten Methoden erhalten ihre Plätze in der COM-VTable; ausschließlich die beiden Edit-Collection-Methoden werden aufgerufen.</remarks>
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
	End Interface

End Namespace
