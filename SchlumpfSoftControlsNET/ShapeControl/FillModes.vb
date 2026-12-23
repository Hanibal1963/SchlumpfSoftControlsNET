' --------------------------------------------------------------------------------------------------------
' Datei: FillModes.vb
' Author: Andreas Sauer
' Datum: 23.12.2026
' --------------------------------------------------------------------------------------------------------

Namespace ShapeControl

    ''' <summary>Legt fest, wie der Innenbereich einer gefüllten Form dargestellt wird.</summary>
    Public Enum FillModes

        ''' <summary>Füllt den Innenbereich gleichmäßig mit <see cref="Shape.FillColor"/>.</summary>
        Solid = 0

        ''' <summary>Füllt den Innenbereich mit einem linearen Verlauf zwischen <see cref="Shape.FillColor"/> und <see cref="Shape.GradientColor"/>.</summary>
        LinearGradient = 1

        ''' <summary>Füllt den Innenbereich mit einem radialen Verlauf um den konfigurierten Mittelpunkt.</summary>
        RadialGradient = 2

    End Enum

End Namespace
