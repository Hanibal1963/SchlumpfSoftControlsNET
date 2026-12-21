' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelFormattedTextEditor.vb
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

	''' <summary>Öffnet den textorientierten Designer-Editor für die FormatedText-Eigenschaft.</summary>
	Public NotInheritable Class TransparentLabelFormattedTextEditor

		Inherits UITypeEditor

		''' <summary>Gibt an, dass der Editor einen modalen Dialog verwendet.</summary>
		''' <param name="context">Kontext der zu bearbeitenden Eigenschaft.</param>
		''' <returns>Der modale Editorstil.</returns>
		Public Overrides Function GetEditStyle(context As ITypeDescriptorContext) As UITypeEditorEditStyle
			Return UITypeEditorEditStyle.Modal
		End Function

		''' <summary>Bearbeitet FormatedText mit dem textorientierten Dialog; Änderungen werden direkt in den Segmenten gespeichert.</summary>
		''' <param name="context">Kontext der zu bearbeitenden Eigenschaft.</param>
		''' <param name="provider">Dienstanbieter des Designers.</param>
		''' <param name="value">Aktueller Textwert.</param>
		''' <returns>Der aktuelle Textwert nach der Bearbeitung.</returns>
		Public Overrides Function EditValue(context As ITypeDescriptorContext, provider As IServiceProvider, value As Object) As Object
			Dim label As TransparentLabel = TryCast(context?.Instance, TransparentLabel)
			If label Is Nothing Then Return value

			Dim unused = EditSegments(label, provider)
			Return value
		End Function

		''' <summary>Öffnet den Texteditor für ein TransparentLabel und übernimmt bestätigte Änderungen.</summary>
		''' <param name="label">Das zu bearbeitende TransparentLabel.</param>
		''' <returns>True, wenn die Änderungen übernommen wurden.</returns>
		Friend Shared Function EditSegments(label As TransparentLabel) As Boolean
			Return EditSegments(label, Nothing)
		End Function

		''' <summary>Öffnet den Texteditor und meldet bestätigte Segmentänderungen an den Windows-Forms-Designer.</summary>
		''' <param name="label">Das zu bearbeitende TransparentLabel.</param>
		''' <param name="provider">Der Dienstanbieter des Designers.</param>
		''' <returns>True, wenn die Änderungen übernommen wurden.</returns>
		Friend Shared Function EditSegments(label As TransparentLabel, provider As IServiceProvider) As Boolean
			ArgumentNullException.ThrowIfNull(label)
			Dim owner As IWin32Window = label.FindForm()
			Using dialog As New TransparentLabelSegmentEditorDialog(label.Font, label.ForeColor, label.Segments)
				dialog.TopMost = True
				If dialog.ShowDialog(owner) <> DialogResult.OK Then Return False
				Dim changeService As IComponentChangeService = TryCast(provider?.GetService(GetType(IComponentChangeService)), IComponentChangeService)
				Dim segmentsProperty As PropertyDescriptor = TypeDescriptor.GetProperties(label)(NameOf(TransparentLabel.Segments))
				changeService?.OnComponentChanging(label, segmentsProperty)
				label.Segments.Clear()
				For Each segment As TransparentLabelSegment In dialog.CreateSegments()
					label.Segments.Add(segment)
				Next
				changeService?.OnComponentChanged(label, segmentsProperty, Nothing, label.Segments)
				Return True
			End Using
        End Function

    End Class

End Namespace
