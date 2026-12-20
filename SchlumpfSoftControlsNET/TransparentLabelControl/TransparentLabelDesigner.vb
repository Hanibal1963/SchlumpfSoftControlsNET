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
            properties(NameOf(TransparentLabel.FormatedText)) = New TransparentLabelFormattedTextPropertyDescriptor(descriptor)
        End Sub

        ''' <summary>Öffnet den gemeinsamen Editor aus dem Designer-Kontextmenü.</summary>
        ''' <param name="sender">Das Designerobjekt.</param>
        ''' <param name="e">Ereignisdaten.</param>
        Private Sub EditText(sender As Object, e As EventArgs)
            Dim label As TransparentLabel = DirectCast(Me.Component, TransparentLabel)
            TransparentLabelFormattedTextEditor.EditSegments(label, label.Site)
        End Sub

    End Class

    ''' <summary>Stellt FormatedText im PropertyGrid als editor-only Property mit modaler Bearbeitung bereit.</summary>
    Friend NotInheritable Class TransparentLabelFormattedTextPropertyDescriptor

        Inherits PropertyDescriptor

        Private ReadOnly _baseDescriptor As PropertyDescriptor

        ''' <summary>Erstellt einen Descriptor auf Basis der ursprünglichen FormatedText-Metadaten.</summary>
        ''' <param name="baseDescriptor">Der ursprüngliche PropertyDescriptor.</param>
        Public Sub New(baseDescriptor As PropertyDescriptor)
            MyBase.New(baseDescriptor.Name, {
                New BrowsableAttribute(True),
                New DescriptionAttribute("Zeigt den formatierten Text an und wird ausschließlich über den Formatierungseditor bearbeitet."),
                New DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility.Visible),
                New EditorAttribute(GetType(TransparentLabelFormattedTextEditor), GetType(UITypeEditor))})
            Me._baseDescriptor = baseDescriptor
        End Sub

        ''' <summary>Gibt den Komponententyp der ursprünglichen Eigenschaft zurück.</summary>
        ''' <value>Der Typ, der FormatedText bereitstellt.</value>
        Public Overrides ReadOnly Property ComponentType As Type
            Get
                Return Me._baseDescriptor.ComponentType
            End Get
        End Property

        ''' <summary>Gibt den Datentyp der FormatedText-Eigenschaft zurück.</summary>
        ''' <value>Der Stringtyp der Eigenschaft.</value>
        Public Overrides ReadOnly Property PropertyType As Type
            Get
                Return Me._baseDescriptor.PropertyType
            End Get
        End Property

        ''' <summary>Gibt an, dass der Wert im PropertyGrid gelesen werden kann.</summary>
        ''' <value>Immer True.</value>
        Public Overrides ReadOnly Property IsReadOnly As Boolean
            Get
                Return False
            End Get
        End Property

        ''' <summary>Liest den formatierten Klartext des Controls.</summary>
        ''' <param name="component">Das zu lesende Control.</param>
        ''' <returns>Der aktuelle Klartext.</returns>
        Public Overrides Function GetValue(component As Object) As Object
            Return Me._baseDescriptor.GetValue(component)
        End Function

        ''' <summary>Verhindert das Zurückschreiben eines Strings durch den PropertyGrid.</summary>
        ''' <param name="component">Das betroffene Control.</param>
        ''' <param name="value">Der vom PropertyGrid angebotene Wert.</param>
        Public Overrides Sub SetValue(component As Object, value As Object)
        End Sub

        ''' <summary>Meldet, ob die editor-only Property einen gespeicherten Wert besitzt.</summary>
        ''' <param name="component">Das betroffene Control.</param>
        ''' <returns>Die Serialisierungsentscheidung der ursprünglichen Property.</returns>
        Public Overrides Function ShouldSerializeValue(component As Object) As Boolean
            Return Me._baseDescriptor.ShouldSerializeValue(component)
        End Function

        ''' <summary>Gibt an, ob der ursprüngliche Descriptor den Wert zurücksetzen kann.</summary>
        ''' <param name="component">Das betroffene Control.</param>
        ''' <returns>Die Resetfähigkeit der ursprünglichen Property.</returns>
        Public Overrides Function CanResetValue(component As Object) As Boolean
            Return Me._baseDescriptor.CanResetValue(component)
        End Function

        ''' <summary>Setzt den PropertyGrid-Wert zurück; editor-only Änderungen erfolgen ausschließlich im Dialog.</summary>
        ''' <param name="component">Das betroffene Control.</param>
        Public Overrides Sub ResetValue(component As Object)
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
            TransparentLabelFormattedTextEditor.EditSegments(Me._control, Me._control.Site)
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
