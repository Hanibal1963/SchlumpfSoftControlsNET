' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSafeDirectWriteFactoryHandle.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Imports Microsoft.Win32.SafeHandles

Namespace TransparentLabelControl

    ''' <summary>Verwaltet eine native COM-Referenz auf eine DirectWrite-Factory.</summary>
    Friend NotInheritable Class TransparentLabelSafeDirectWriteFactoryHandle

        Inherits SafeHandleZeroOrMinusOneIsInvalid

        ''' <summary>Initialisiert ein leeres Handle für den nativen Marshaler.</summary>
        Public Sub New()
            MyBase.New(True)
        End Sub

        ''' <summary>Gibt die verwaltete COM-Referenz genau einmal frei.</summary>
        ''' <returns>Immer True, wenn die Freigabe abgeschlossen wurde.</returns>
        Protected Overrides Function ReleaseHandle() As Boolean
            Dim remainingReferences As Int32 = Marshal.Release(Me.handle)
            Return True
        End Function

    End Class

End Namespace
