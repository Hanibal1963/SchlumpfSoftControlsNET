' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelDirectWriteTextMetrics.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    ''' <summary>Enthält die von DirectWrite berechneten Gesamtmetriken eines Textlayouts.</summary>
    <StructLayout(LayoutKind.Sequential)>
    Friend Structure TransparentLabelDirectWriteTextMetrics
        ''' <summary>Linker Abstand der Textfläche im Layoutbereich.</summary>
        Public Left As Single
        ''' <summary>Oberer Abstand der Textfläche im Layoutbereich.</summary>
        Public Top As Single
        ''' <summary>Textbreite ohne abschließende Leerzeichen.</summary>
        Public Width As Single
        ''' <summary>Textbreite einschließlich abschließender Leerzeichen.</summary>
        Public WidthIncludingTrailingWhitespace As Single
        ''' <summary>Höhe der formatierten Textfläche.</summary>
        Public Height As Single
        ''' <summary>Breite des vorgegebenen Layoutbereichs.</summary>
        Public LayoutWidth As Single
        ''' <summary>Höhe des vorgegebenen Layoutbereichs.</summary>
        Public LayoutHeight As Single
        ''' <summary>Maximale Verschachtelungstiefe bidirektionaler Textläufe.</summary>
        Public MaxBidiReorderingDepth As UInt32
        ''' <summary>Anzahl der formatierten Zeilen.</summary>
        Public LineCount As UInt32
    End Structure

End Namespace
