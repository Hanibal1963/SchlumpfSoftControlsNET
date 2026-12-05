Namespace ShapeControl

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class Shape
        Inherits System.Windows.Forms.Control

        ''' <summary>Gibt Komponenten und zwischengespeicherte Zeichenmittel frei.</summary>
        ''' <param name="disposing">Gibt an, ob verwaltete Ressourcen freigegeben werden.</param>
        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing Then
                    Try
                        If components IsNot Nothing Then components.Dispose()
                    Finally
                        Me.DisposeDrawingResources()
                    End Try
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        Private components As System.ComponentModel.IContainer

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.SuspendLayout()
            Me.ResumeLayout(False)
        End Sub

    End Class

End Namespace
