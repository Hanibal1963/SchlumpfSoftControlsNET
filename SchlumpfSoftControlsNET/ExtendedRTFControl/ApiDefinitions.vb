' --------------------------------------------------------------------------------------------------------
' Datei: ApiDefinitions.vb
' Author: Andreas Sauer
' Datum: 13.12.2026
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

End Namespace
