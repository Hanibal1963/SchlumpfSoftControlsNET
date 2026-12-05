' --------------------------------------------------------------------------------------------------------
' Datei: CharacterPattern.vb
' Author: Andreas Sauer
' Datum: 06.05.2026
' --------------------------------------------------------------------------------------------------------

Namespace SevenSegmentControl

    ''' <summary>Dies sind die verschiedenen Bitmuster, die Zeichen auf dem Siebensegment-Display abbilden.</summary>
    ''' <remarks>Die Bits 0 bis 6 entsprechen den einzelnen Segmenten; ein gesetztes Bit aktiviert das jeweilige Segment.</remarks>
    Friend Enum CharacterPattern

        ''' <summary>Leeres Zeichenmuster.</summary>
        ''' <remarks>Kein Segment ist aktiv.</remarks>
        None = &H0

        ''' <summary>Zeichenmuster für 0.</summary>
        ''' <remarks>Aktiviert alle Segmente außer dem mittleren.</remarks>
        Zero = &H77

        ''' <summary>Zeichenmuster für 1.</summary>
        ''' <remarks>Aktiviert die beiden rechten Segmente.</remarks>
        One = &H24

        ''' <summary>Zeichenmuster für 2.</summary>
        ''' <remarks>Die Bitmaske legt die leuchtenden Segmente fest.</remarks>
        Two = &H5D

        ''' <summary>Zeichenmuster für 3.</summary>
        ''' <remarks>Die Bitmaske legt die leuchtenden Segmente fest.</remarks>
        Three = &H6D

        ''' <summary>Zeichenmuster für 4.</summary>
        ''' <remarks>Die Bitmaske legt die leuchtenden Segmente fest.</remarks>
        Four = &H2E

        ''' <summary>Zeichenmuster für 5.</summary>
        ''' <remarks>Wird auch für S und s verwendet.</remarks>
        Five = &H6B

        ''' <summary>Zeichenmuster für 6.</summary>
        ''' <remarks>Die Bitmaske legt die leuchtenden Segmente fest.</remarks>
        Six = &H7B

        ''' <summary>Zeichenmuster für 7.</summary>
        ''' <remarks>Die Bitmaske legt die leuchtenden Segmente fest.</remarks>
        Seven = &H25

        ''' <summary>Zeichenmuster für 8.</summary>
        ''' <remarks>Alle sieben Segmente sind aktiv.</remarks>
        Eight = &H7F

        ''' <summary>Zeichenmuster für 9.</summary>
        ''' <remarks>Die Bitmaske legt die leuchtenden Segmente fest.</remarks>
        Nine = &H6F

        ''' <summary>Zeichenmuster für A.</summary>
        ''' <remarks>Wird auch für a verwendet.</remarks>
        A = &H3F

        ''' <summary>Zeichenmuster für B.</summary>
        ''' <remarks>Wird auch für b verwendet.</remarks>
        B = &H7A

        ''' <summary>Zeichenmuster für C.</summary>
        ''' <remarks>Wird auch für öffnende eckige und geschweifte Klammern verwendet.</remarks>
        C = &H53

        ''' <summary>Zeichenmuster für das kleine c.</summary>
        ''' <remarks>Unterscheidet sich vom Muster des großen C.</remarks>
        cField = &H58

        ''' <summary>Zeichenmuster für D.</summary>
        ''' <remarks>Wird auch für d verwendet.</remarks>
        D = &H7C

        ''' <summary>Zeichenmuster für E.</summary>
        ''' <remarks>Wird auch für e verwendet.</remarks>
        E = &H5B

        ''' <summary>Zeichenmuster für F.</summary>
        ''' <remarks>Wird auch für f verwendet.</remarks>
        F = &H1B

        ''' <summary>Zeichenmuster für G.</summary>
        ''' <remarks>Wird auch für g verwendet.</remarks>
        G = &H73

        ''' <summary>Zeichenmuster für H.</summary>
        ''' <remarks>Unterscheidet sich vom Muster des kleinen h.</remarks>
        H = &H3E

        ''' <summary>Zeichenmuster für das kleine h.</summary>
        ''' <remarks>Unterscheidet sich vom Muster des großen H.</remarks>
        hField = &H3A

        ''' <summary>Zeichenmuster für das kleine i.</summary>
        ''' <remarks>Für das große I wird das Muster der Ziffer 1 verwendet.</remarks>
        i = &H20

        ''' <summary>Zeichenmuster für J.</summary>
        ''' <remarks>Wird auch für j verwendet.</remarks>
        J = &H74

        ''' <summary>Zeichenmuster für L.</summary>
        ''' <remarks>Wird auch für l verwendet.</remarks>
        L = &H52

        ''' <summary>Zeichenmuster für N.</summary>
        ''' <remarks>Wird auch für n verwendet.</remarks>
        N = &H38

        ''' <summary>Zeichenmuster für das kleine o.</summary>
        ''' <remarks>Für das große O wird das Muster der Ziffer 0 verwendet.</remarks>
        o = &H78

        ''' <summary>Zeichenmuster für P.</summary>
        ''' <remarks>Wird auch für p verwendet.</remarks>
        P = &H1F

        ''' <summary>Zeichenmuster für Q.</summary>
        ''' <remarks>Wird auch für q verwendet.</remarks>
        Q = &H2F

        ''' <summary>Zeichenmuster für R.</summary>
        ''' <remarks>Wird auch für r verwendet.</remarks>
        R = &H18

        ''' <summary>Zeichenmuster für T.</summary>
        ''' <remarks>Wird auch für t verwendet.</remarks>
        T = &H5A

        ''' <summary>Zeichenmuster für U.</summary>
        ''' <remarks>Unterscheidet sich vom Muster des kleinen u.</remarks>
        U = &H76

        ''' <summary>Zeichenmuster für das kleine u.</summary>
        ''' <remarks>Wird auch für das Mikrozeichen und den griechischen Buchstaben μ verwendet.</remarks>
        uField = &H70

        ''' <summary>Zeichenmuster für Y.</summary>
        ''' <remarks>Wird auch für y verwendet.</remarks>
        Y = &H6E

        ''' <summary>Zeichenmuster für einen Bindestrich.</summary>
        ''' <remarks>Es leuchtet nur das mittlere Segment.</remarks>
        Dash = &H8

        ''' <summary>Zeichenmuster für das Gleichheitszeichen.</summary>
        ''' <remarks>Das mittlere und das untere Segment sind aktiv.</remarks>
        Equals = &H48

        ''' <summary>Zeichenmuster für das Gradzeichen.</summary>
        ''' <remarks>Die Bitmaske bildet das Zeichen im oberen Anzeigebereich ab.</remarks>
        Degrees = &HF

        ''' <summary>Zeichenmuster für den Apostroph.</summary>
        ''' <remarks>Es leuchtet ein oberes Segment.</remarks>
        Apostrophe = &H2

        ''' <summary>Zeichenmuster für das Anführungszeichen.</summary>
        ''' <remarks>Es leuchten die beiden oberen seitlichen Segmente.</remarks>
        Quote = &H6

        ''' <summary>Zeichenmuster für eine rechte Klammer.</summary>
        ''' <remarks>Wird für schließende eckige und geschweifte Klammern verwendet.</remarks>
        RBracket = &H65

        ''' <summary>Zeichenmuster für den Unterstrich.</summary>
        ''' <remarks>Es leuchtet nur das untere Segment.</remarks>
        Underscore = &H40

        ''' <summary>Zeichenmuster für das Identisch-Zeichen.</summary>
        ''' <remarks>Die drei waagerechten Segmente sind aktiv.</remarks>
        Identical = &H49

        ''' <summary>Zeichenmuster für das logische NOT-Zeichen.</summary>
        ''' <remarks>Die Bitmaske bildet das Zeichen mit zwei Segmenten ab.</remarks>
        [Not] = &H28

    End Enum

End Namespace
