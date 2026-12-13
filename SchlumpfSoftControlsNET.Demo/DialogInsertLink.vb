' --------------------------------------------------------------------------------------------------------
' Datei: Dialog_InsertLink.vb
' Author: Andreas Sauer
' Datum: 13.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Windows.Forms

Public Class DialogInsertLink

	Public ReadOnly Property Link As String
		Get
			Return Me.TextBox_Link.Text
		End Get
	End Property

	Public ReadOnly Property LinkDescription As String
		Get
			Return Me.TextBox_LinkDescription.Text
		End Get
	End Property

    Public Sub New()
        ' Dieser Aufruf ist für den Designer erforderlich.
        Me.InitializeComponent()
        ' Fügen Sie Initialisierungen nach dem InitializeComponent()-Aufruf hinzu.
        Me.TextBox_Link.Text = String.Empty
        Me.TextBox_LinkDescription.Text = String.Empty
    End Sub

    Private Sub Button_OK_Click(sender As Object, e As EventArgs) Handles Button_OK.Click
        Dim address As Uri = Nothing
        If Not Uri.TryCreate(Me.Link, UriKind.Absolute, address) Then
			Dim unused3 = MessageBox.Show(Me, "Bitte geben Sie eine absolute URI als Linkziel ein, z. B. https://example.com.", "Ungültiges Linkziel", MessageBoxButtons.OK, MessageBoxIcon.Warning)
			Dim unused2 = Me.TextBox_Link.Focus()
			Return
		End If
		If String.IsNullOrWhiteSpace(Me.LinkDescription) OrElse Me.LinkDescription.Any(Function(c) Char.IsControl(c)) Then
			Dim unused1 = MessageBox.Show(Me, "Bitte geben Sie eine einzeilige, nicht leere Linkbeschreibung ein.", "Ungültige Linkbeschreibung", MessageBoxButtons.OK, MessageBoxIcon.Warning)
			Dim unused = Me.TextBox_LinkDescription.Focus()
			Return
		End If
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub Button_Cancel_Click(sender As Object, e As EventArgs) Handles Button_Cancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
