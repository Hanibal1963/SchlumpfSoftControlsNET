' --------------------------------------------------------------------------------------------------------
' Datei: AniGifDesigner.vb
' Author: Andreas Sauer
' Datum: 20.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System.ComponentModel
#If NETFRAMEWORK Then
Imports System.ComponentModel.Design
Imports System.Windows.Forms.Design
#Else
Imports Microsoft.DotNet.DesignTools.Designers
Imports Microsoft.DotNet.DesignTools.Designers.Actions
#End If

Namespace AniGifControl

	''' <summary>Stellt die Smart-Tag-Aktionen im Windows-Forms-Designer des jeweiligen Zielframeworks bereit.</summary>
	Friend NotInheritable Class AniGifDesigner

		Inherits ControlDesigner

		''' <summary>Zwischengespeicherte Aktionsliste für diese Designerinstanz.</summary>
		Private _actions As DesignerActionListCollection

		''' <summary>Gibt die Aktionen für das vom Designer verwaltete AniGif-Control zurück.</summary>
		Public Overrides ReadOnly Property ActionLists As DesignerActionListCollection
			Get
				If Me._actions Is Nothing Then
					Me._actions = MyBase.ActionLists
					Me._actions.Add(New AniGifActionList(DirectCast(Me.Component, AniGif)))
				End If
				Return Me._actions
			End Get
		End Property

	End Class

End Namespace
