' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelDesigner.vb
' Author: Andreas Sauer
' Datum: 19.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Collections
Imports System.ComponentModel
Imports System.Drawing.Design
#If NETFRAMEWORK Then
Imports System.ComponentModel.Design
Imports System.Windows.Forms.Design
#Else
Imports Microsoft.DotNet.DesignTools.Designers
Imports Microsoft.DotNet.DesignTools.Designers.Actions
#End If

Namespace TransparentLabelControl

    ''' <summary>Stellt die Design-Time-Eigenschaften des TransparentLabel bereit.</summary>
    Friend NotInheritable Class TransparentLabelDesigner

        Inherits ControlDesigner

        Private ReadOnly _verbs As New System.ComponentModel.Design.DesignerVerbCollection()
        Private _actions As DesignerActionListCollection

        ''' <summary>Initialisiert die Designerbefehle für die formatierte Textbearbeitung.</summary>
        Public Sub New()
            Me._verbs.Add(New System.ComponentModel.Design.DesignerVerb("Text und Formatierung bearbeiten ...", AddressOf Me.EditText))
        End Sub

        ''' <summary>Stellt den Befehl im Kontextmenü des Designers bereit.</summary>
        ''' <value>Der Designerbefehl zum Öffnen des Texteditors.</value>
        Public Overrides ReadOnly Property Verbs As System.ComponentModel.Design.DesignerVerbCollection
            Get
                Return Me._verbs
            End Get
        End Property

        ''' <summary>Stellt die Smart-Tag-Aktion des Controls bereit.</summary>
        ''' <value>Die Designer-Aktionslisten einschließlich der Textbearbeitung.</value>
        Public Overrides ReadOnly Property ActionLists As DesignerActionListCollection
            Get
                If Me._actions Is Nothing Then
                    Me._actions = MyBase.ActionLists
                    Me._actions.Add(New TransparentLabelActionList(DirectCast(Me.Component, TransparentLabel)))
                End If
                Return Me._actions
            End Get
        End Property

        ''' <summary>Verknüpft den textorientierten Editor mit der FormatedText-Eigenschaft.</summary>
        ''' <param name="properties">Eigenschaftsdeskriptoren des Controls.</param>
        Protected Overrides Sub PostFilterProperties(properties As IDictionary)
            MyBase.PostFilterProperties(properties)

            Dim textDescriptor As PropertyDescriptor = TryCast(properties(NameOf(TransparentLabel.Text)), PropertyDescriptor)
            If textDescriptor IsNot Nothing Then
                properties(NameOf(TransparentLabel.Text)) = TypeDescriptor.CreateProperty(
                    textDescriptor.ComponentType,
                    textDescriptor,
                    New BrowsableAttribute(False),
                    New EditorBrowsableAttribute(EditorBrowsableState.Never),
                    New DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility.Hidden))
            End If

            Dim descriptor As PropertyDescriptor = TryCast(properties(NameOf(TransparentLabel.FormatedText)), PropertyDescriptor)
            If descriptor Is Nothing Then Return
            properties(NameOf(TransparentLabel.FormatedText)) = TypeDescriptor.CreateProperty(
                descriptor.ComponentType,
                descriptor,
                New BrowsableAttribute(True),
                New DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility.Visible),
                New EditorAttribute(GetType(TransparentLabelFormattedTextEditor), GetType(UITypeEditor)))
        End Sub

        ''' <summary>Öffnet den gemeinsamen Editor aus dem Designer-Kontextmenü.</summary>
        ''' <param name="sender">Das Designerobjekt.</param>
        ''' <param name="e">Ereignisdaten.</param>
        Private Sub EditText(sender As Object, e As EventArgs)
            TransparentLabelFormattedTextEditor.EditSegments(DirectCast(Me.Component, TransparentLabel))
        End Sub

    End Class

    ''' <summary>Stellt die Smart-Tag-Aktion für die formatierte Textbearbeitung bereit.</summary>
    Friend NotInheritable Class TransparentLabelActionList

        Inherits DesignerActionList

        Private ReadOnly _control As TransparentLabel

        ''' <summary>Erstellt eine Aktionsliste für das angegebene TransparentLabel.</summary>
        ''' <param name="control">Das vom Designer verwaltete Control.</param>
        Public Sub New(control As TransparentLabel)
            MyBase.New(control)
            Me._control = control
        End Sub

        ''' <summary>Öffnet den textorientierten Editor aus dem Smart-Tag.</summary>
        Public Sub EditFormattedText()
            TransparentLabelFormattedTextEditor.EditSegments(Me._control)
        End Sub

        ''' <summary>Erstellt die im Smart-Tag angezeigten Aktionen.</summary>
        ''' <returns>Die sortierte Liste der Smart-Tag-Einträge.</returns>
        Public Overrides Function GetSortedActionItems() As DesignerActionItemCollection
            Return New DesignerActionItemCollection From {
                New DesignerActionHeaderItem("Inhalt"),
                New DesignerActionMethodItem(Me, NameOf(EditFormattedText), "Text und Formatierung bearbeiten ...", "Inhalt")}
        End Function

    End Class

End Namespace
