' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSetDrawingEffectDelegate.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    Partial Friend NotInheritable Class TransparentLabelDirectWriteTextLayout

        ''' <summary>Verknüpft einen Zeicheneffekt mit einem UTF-16-Textbereich.</summary>
        ''' <param name="layout">Das native Textlayout.</param>
        ''' <param name="effect">Die native IUnknown-Referenz des Effekts oder IntPtr.Zero zum Entfernen.</param>
        ''' <param name="range">Der betroffene Textbereich.</param>
        ''' <returns>Das native HRESULT.</returns>
        <UnmanagedFunctionPointer(CallingConvention.StdCall)>
        Private Delegate Function TransparentLabelSetDrawingEffectDelegate(layout As SafeHandle, effect As IntPtr, range As TransparentLabelTextRange) As Int32

    End Class

End Namespace
