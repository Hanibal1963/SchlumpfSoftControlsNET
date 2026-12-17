' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelDirectWriteFactory.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    ''' <summary>Erstellt die native DirectWrite-Factory für das spätere Textlayout.</summary>
    Friend NotInheritable Class TransparentLabelDirectWriteFactory

        ''' <summary>Bezeichnet die native Schnittstelle IDWriteFactory.</summary>
        Private Shared ReadOnly _factoryInterfaceId As New Guid("B859EE5A-D838-4B5B-A2E8-1ADC7D93DB48")

        ''' <summary>Verhindert das Erstellen von Instanzen dieser Hilfsklasse.</summary>
        Private Sub New()
        End Sub

        ''' <summary>Erstellt eine Referenz auf die gemeinsam verwendete DirectWrite-Factory.</summary>
        ''' <returns>Ein freizugebendes Handle auf die Factory.</returns>
        Friend Shared Function Create() As TransparentLabelSafeDirectWriteFactoryHandle
            Dim factory As TransparentLabelSafeDirectWriteFactoryHandle = Nothing
            Dim interfaceId As Guid = _factoryInterfaceId
            Dim result As Int32 = DWriteCreateFactory(0, interfaceId, factory)
            Try
                Marshal.ThrowExceptionForHR(result)
                If factory Is Nothing OrElse factory.IsInvalid Then
                    Throw New InvalidOperationException("DirectWrite hat keine gültige Factory zurückgegeben.")
                End If
                Return factory
            Catch
                If factory IsNot Nothing Then factory.Dispose()
                Throw
            End Try
        End Function

        ''' <summary>Ruft die native DirectWrite-Factory ab.</summary>
        ''' <param name="factoryType">Die Art der Factory; null bezeichnet eine gemeinsam verwendete Factory.</param>
        ''' <param name="interfaceId">Die Schnittstellenkennung der Factory.</param>
        ''' <param name="factory">Empfängt die freizugebende Factory-Referenz.</param>
        ''' <returns>Das native HRESULT.</returns>
        <DllImport("dwrite.dll", ExactSpelling:=True)>
        Private Shared Function DWriteCreateFactory(factoryType As Int32, ByRef interfaceId As Guid, <Out> ByRef factory As TransparentLabelSafeDirectWriteFactoryHandle) As Int32
        End Function

    End Class

End Namespace
