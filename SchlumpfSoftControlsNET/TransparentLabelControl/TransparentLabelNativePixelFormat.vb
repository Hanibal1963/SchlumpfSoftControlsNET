' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelNativePixelFormat.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

        ''' <summary>Beschreibt ein natives Direct2D-Pixelformat.</summary>
        <StructLayout(LayoutKind.Sequential)>
        Private Structure TransparentLabelNativePixelFormat
            ''' <summary>DXGI-Pixelformat.</summary>
            Public Format As Int32
            ''' <summary>Alphadarstellung des Pixelformats.</summary>
            Public AlphaMode As Int32
        End Structure

    End Class

End Namespace
