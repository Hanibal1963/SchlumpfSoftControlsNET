' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSegmentEditor.vb
' Author: Andreas Sauer
' Datum: 19.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.Drawing
Imports System.Drawing.Design
Imports System.Windows.Forms

Namespace TransparentLabelControl

    ''' <summary>Öffnet den textorientierten Designer-Editor für die Segmentsammlung.</summary>
    Public NotInheritable Class TransparentLabelSegmentEditor

        Inherits CollectionEditor

        ''' <summary>Erstellt den CollectionEditor für TransparentLabel-Segmente.</summary>
        Public Sub New()
            MyBase.New(GetType(TransparentLabelSegmentCollection))
        End Sub

        ''' <summary>Gibt an, dass der Editor einen modalen Dialog verwendet.</summary>
        ''' <param name="context">Kontext der zu bearbeitenden Eigenschaft.</param>
        ''' <returns>Der modale Editorstil.</returns>
        Public Overrides Function GetEditStyle(context As ITypeDescriptorContext) As UITypeEditorEditStyle
            Return UITypeEditorEditStyle.Modal
        End Function

        ''' <summary>Bearbeitet die Segmentsammlung als formatierten Text und übernimmt sie bei Bestätigung.</summary>
        ''' <param name="context">Kontext der zu bearbeitenden Eigenschaft.</param>
        ''' <param name="provider">Dienstanbieter des Designers.</param>
        ''' <param name="value">Aktuelle Segmentsammlung.</param>
        ''' <returns>Die bearbeitete Sammlung oder den ursprünglichen Wert.</returns>
        Public Overrides Function EditValue(context As ITypeDescriptorContext, provider As IServiceProvider, value As Object) As Object
            Dim label As TransparentLabel = TryCast(context?.Instance, TransparentLabel)
            Dim segments As TransparentLabelSegmentCollection = TryCast(value, TransparentLabelSegmentCollection)
            If label Is Nothing OrElse segments Is Nothing Then Return value

            EditSegments(label)
            Return value
        End Function

        ''' <summary>Öffnet den Texteditor für ein TransparentLabel und übernimmt bestätigte Änderungen.</summary>
        ''' <param name="label">Das zu bearbeitende TransparentLabel.</param>
        ''' <returns>True, wenn die Änderungen übernommen wurden.</returns>
        Friend Shared Function EditSegments(label As TransparentLabel) As Boolean
            ArgumentNullException.ThrowIfNull(label)
            Dim owner As IWin32Window = label.FindForm()
            Using dialog As New TransparentLabelSegmentEditorDialog(label.Font, label.ForeColor, label.Segments)
                If dialog.ShowDialog(owner) <> DialogResult.OK Then Return False
                label.Segments.Clear()
                For Each segment As TransparentLabelSegment In dialog.CreateSegments()
                    label.Segments.Add(segment)
                Next
                Return True
            End Using
        End Function

    End Class

End Namespace
