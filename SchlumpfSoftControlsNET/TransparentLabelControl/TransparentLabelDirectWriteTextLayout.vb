' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelDirectWriteTextLayout.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

    ''' <summary>Verwaltet ein natives DirectWrite-Textlayout einschließlich seiner Formatbereiche.</summary>
    Partial Friend NotInheritable Class TransparentLabelDirectWriteTextLayout

        Implements IDisposable

        ''' <summary>Hält das native Layout bis zur Freigabe am Leben.</summary>
        Private ReadOnly _layout As TransparentLabelSafeDirectWriteTextHandle

        ''' <summary>Speichert die Länge des unveränderlichen Layouttexts in UTF-16-Codeeinheiten.</summary>
        Private ReadOnly _textLength As Int32

        ''' <summary>Speichert Farbbereiche in der Reihenfolge ihrer Anwendung.</summary>
        Private ReadOnly _colorRanges As New List(Of TransparentLabelColorRange)

        ''' <summary>Übernimmt ein bereits erstelltes natives Layout.</summary>
        ''' <param name="layout">Das zu verwaltende Layout.</param>
        ''' <param name="textLength">Die Länge des zugrunde liegenden Texts.</param>
        Private Sub New(layout As TransparentLabelSafeDirectWriteTextHandle, textLength As Int32)
            Me._layout = layout
            Me._textLength = textLength
        End Sub

        ''' <summary>Stellt die native Layoutreferenz für die Direct2D-Zeichnung bereit.</summary>
        ''' <value>Das während des nativen Aufrufs gegen Freigabe geschützte Layout-Handle.</value>
        Friend ReadOnly Property NativeHandle As TransparentLabelSafeDirectWriteTextHandle
            Get
                Return Me._layout
            End Get
        End Property

        ''' <summary>Stellt die Farbbereiche für die zeitlich begrenzte Direct2D-Zeichnung bereit.</summary>
        ''' <value>Die in ihrer Anwendungsreihenfolge gespeicherten Farbbereiche.</value>
        Friend ReadOnly Property ColorRanges As IReadOnlyList(Of TransparentLabelColorRange)
            Get
                Return Me._colorRanges
            End Get
        End Property

        ''' <summary>Erstellt ein Textlayout mit den angegebenen Basisformaten und Begrenzungen.</summary>
        ''' <param name="text">Der vollständige Text in logischer Reihenfolge.</param>
        ''' <param name="fontFamily">Der Name der Schriftfamilie.</param>
        ''' <param name="fontSize">Die Schriftgröße in geräteunabhängigen Pixeln.</param>
        ''' <param name="width">Die Breite des Layoutbereichs in geräteunabhängigen Pixeln.</param>
        ''' <param name="height">Die Höhe des Layoutbereichs in geräteunabhängigen Pixeln.</param>
        ''' <param name="rightToLeft">Gibt die Leserichtung des Absatzes an.</param>
        ''' <param name="wrap">Gibt an, ob Text an der Layoutbreite umgebrochen wird.</param>
        ''' <param name="ellipsis">Gibt an, ob überlaufender Text mit einem Auslassungszeichen gekürzt wird.</param>
        ''' <returns>Das freizugebende native Layout.</returns>
        Friend Shared Function Create(text As String, fontFamily As String, fontSize As Single, width As Single, height As Single, rightToLeft As Boolean, wrap As Boolean, Optional ellipsis As Boolean = False) As TransparentLabelDirectWriteTextLayout
            ArgumentNullException.ThrowIfNull(text)
            ArgumentException.ThrowIfNullOrEmpty(fontFamily)
            If Not Single.IsFinite(fontSize) OrElse fontSize <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(fontSize))
            If Not Single.IsFinite(width) OrElse width < 0 Then Throw New ArgumentOutOfRangeException(NameOf(width))
            If Not Single.IsFinite(height) OrElse height < 0 Then Throw New ArgumentOutOfRangeException(NameOf(height))

            Using factory As TransparentLabelSafeDirectWriteFactoryHandle = TransparentLabelDirectWriteFactory.Create()
                Dim format As TransparentLabelSafeDirectWriteTextHandle = Nothing
                Dim layout As TransparentLabelSafeDirectWriteTextHandle = Nothing
                Try
                    Dim createFormat As TransparentLabelCreateTextFormatDelegate = GetMethod(Of TransparentLabelCreateTextFormatDelegate)(factory, 15)
                    Marshal.ThrowExceptionForHR(createFormat(factory, fontFamily, IntPtr.Zero, 400, 0, 5, fontSize, String.Empty, format))
                    Dim setDirection As TransparentLabelSetFormatOptionDelegate = GetMethod(Of TransparentLabelSetFormatOptionDelegate)(format, 6)
                    Marshal.ThrowExceptionForHR(setDirection(format, If(rightToLeft, 1, 0)))
                    Dim setWrapping As TransparentLabelSetFormatOptionDelegate = GetMethod(Of TransparentLabelSetFormatOptionDelegate)(format, 5)
                    Marshal.ThrowExceptionForHR(setWrapping(format, If(wrap, 0, 1)))
                    If ellipsis Then
                        Dim sign As TransparentLabelSafeDirectWriteTextHandle = Nothing
                        Try
                            Dim createSign As TransparentLabelCreateEllipsisDelegate = GetMethod(Of TransparentLabelCreateEllipsisDelegate)(factory, 20)
                            Marshal.ThrowExceptionForHR(createSign(factory, format, sign))
                            Dim trimming As New TransparentLabelTrimmingOptions With {.Granularity = 1}
                            Dim setTrimming As TransparentLabelSetTrimmingDelegate = GetMethod(Of TransparentLabelSetTrimmingDelegate)(format, 9)
                            Marshal.ThrowExceptionForHR(setTrimming(format, trimming, sign))
                        Finally
                            If sign IsNot Nothing Then sign.Dispose()
                        End Try
                    End If
                    Dim createLayout As TransparentLabelCreateTextLayoutDelegate = GetMethod(Of TransparentLabelCreateTextLayoutDelegate)(factory, 18)
                    Marshal.ThrowExceptionForHR(createLayout(factory, text, CUInt(text.Length), format, width, height, layout))
                    Return New TransparentLabelDirectWriteTextLayout(layout, text.Length)
                Catch
                    If layout IsNot Nothing Then layout.Dispose()
                    Throw
                Finally
                    If format IsNot Nothing Then format.Dispose()
                End Try
            End Using
        End Function

        ''' <summary>Legt die horizontale und vertikale Ausrichtung innerhalb des Layoutbereichs fest.</summary>
        ''' <param name="horizontal">DirectWrite-Ausrichtung relativ zur Leserichtung.</param>
        ''' <param name="vertical">DirectWrite-Ausrichtung des Absatzes.</param>
        Friend Sub SetAlignment(horizontal As Int32, vertical As Int32)
            Dim setHorizontal As TransparentLabelSetFormatOptionDelegate = GetMethod(Of TransparentLabelSetFormatOptionDelegate)(Me._layout, 3)
            Dim setVertical As TransparentLabelSetFormatOptionDelegate = GetMethod(Of TransparentLabelSetFormatOptionDelegate)(Me._layout, 4)
            Marshal.ThrowExceptionForHR(setHorizontal(Me._layout, horizontal))
            Marshal.ThrowExceptionForHR(setVertical(Me._layout, vertical))
        End Sub

        ''' <summary>Aktiviert die Unterstreichung für ein einzelnes Tastaturkürzel zusätzlich zum vorhandenen Schriftschnitt.</summary>
        ''' <param name="start">Anfang des markierten Zeichens in UTF-16-Codeeinheiten.</param>
        ''' <param name="length">Länge des markierten Zeichens in UTF-16-Codeeinheiten.</param>
        Friend Sub SetMnemonicUnderline(start As Int32, length As Int32)
            If start < 0 OrElse start > Me._textLength Then Throw New ArgumentOutOfRangeException(NameOf(start))
            If length < 0 OrElse length > Me._textLength - start Then Throw New ArgumentOutOfRangeException(NameOf(length))
            If length = 0 Then Return
            Dim range As New TransparentLabelTextRange With {.StartPosition = CUInt(start), .Length = CUInt(length)}
            Me.SetRangeOption(36, 1, range)
        End Sub

        ''' <summary>Legt den Schriftschnitt für einen Bereich des Layouttexts fest.</summary>
        ''' <param name="start">Anfang des Bereichs in UTF-16-Codeeinheiten.</param>
        ''' <param name="length">Länge des Bereichs in UTF-16-Codeeinheiten.</param>
        ''' <param name="style">Die anzuwendenden Schriftschnitt-Flags.</param>
        Friend Sub SetStyle(start As Int32, length As Int32, style As FontStyle)
            If start < 0 OrElse start > Me._textLength Then Throw New ArgumentOutOfRangeException(NameOf(start))
            If length < 0 OrElse length > Me._textLength - start Then Throw New ArgumentOutOfRangeException(NameOf(length))
            If length = 0 Then Return
            Dim range As New TransparentLabelTextRange With {.StartPosition = CUInt(start), .length = CUInt(length)}
            ' Das Layout erbt 25 Methoden von IDWriteTextFormat; die folgenden Plätze enthalten Bereichsformatierungen.
            Me.SetRangeOption(32, If((style And FontStyle.Bold) <> 0, 700, 400), range)
            Me.SetRangeOption(33, If((style And FontStyle.Italic) <> 0, 2, 0), range)
            Me.SetRangeOption(36, If((style And FontStyle.Underline) <> 0, 1, 0), range)
            Me.SetRangeOption(37, If((style And FontStyle.Strikeout) <> 0, 1, 0), range)
        End Sub

        ''' <summary>Merkt eine Vordergrundfarbe für einen Bereich des Layouttexts vor.</summary>
        ''' <param name="start">Anfang des Bereichs in UTF-16-Codeeinheiten.</param>
        ''' <param name="length">Länge des Bereichs in UTF-16-Codeeinheiten.</param>
        ''' <param name="color">Die Vordergrundfarbe oder Color.Empty für die Standardfarbe.</param>
        Friend Sub SetColor(start As Int32, length As Int32, color As Color)
            If start < 0 OrElse start > Me._textLength Then Throw New ArgumentOutOfRangeException(NameOf(start))
            If length < 0 OrElse length > Me._textLength - start Then Throw New ArgumentOutOfRangeException(NameOf(length))
            If length = 0 Then Return
            Me._colorRanges.Add(New TransparentLabelColorRange(start, length, color))
        End Sub

        ''' <summary>Setzt oder entfernt einen nativen Zeicheneffekt für einen gültigen Textbereich.</summary>
        ''' <param name="start">Anfang des Bereichs in UTF-16-Codeeinheiten.</param>
        ''' <param name="length">Länge des Bereichs in UTF-16-Codeeinheiten.</param>
        ''' <param name="effect">Die während des Aufrufs gültige COM-Referenz oder IntPtr.Zero zum Entfernen.</param>
        Friend Sub SetDrawingEffect(start As Int32, length As Int32, effect As IntPtr)
            If start < 0 OrElse start > Me._textLength Then Throw New ArgumentOutOfRangeException(NameOf(start))
            If length < 0 OrElse length > Me._textLength - start Then Throw New ArgumentOutOfRangeException(NameOf(length))
            If length = 0 Then Return
            Dim range As New TransparentLabelTextRange With {.StartPosition = CUInt(start), .Length = CUInt(length)}
            Dim method As TransparentLabelSetDrawingEffectDelegate = GetMethod(Of TransparentLabelSetDrawingEffectDelegate)(Me._layout, 38)
            Marshal.ThrowExceptionForHR(method(Me._layout, effect, range))
        End Sub

        ''' <summary>Liest die Abmessungen des formatierten Texts aus demselben Layout, das später gezeichnet wird.</summary>
        ''' <returns>Die von DirectWrite ermittelten Textmetriken in geräteunabhängigen Pixeln.</returns>
        Friend Function GetMetrics() As TransparentLabelDirectWriteTextMetrics
            Dim metrics As TransparentLabelDirectWriteTextMetrics
            Dim getMetricsMethod As TransparentLabelGetMetricsDelegate = GetMethod(Of TransparentLabelGetMetricsDelegate)(Me._layout, 60)
            Marshal.ThrowExceptionForHR(getMetricsMethod(Me._layout, metrics))
            Return metrics
        End Function

        ''' <summary>Gibt die native Layoutreferenz frei.</summary>
        Public Sub Dispose() Implements IDisposable.Dispose
            Me._layout.Dispose()
        End Sub

        ''' <summary>Setzt eine native Bereichseigenschaft des Textlayouts.</summary>
        ''' <param name="slot">Position der Methode in der nativen VTable.</param>
        ''' <param name="value">Der Wert der Bereichseigenschaft.</param>
        ''' <param name="range">Der betroffene UTF-16-Bereich.</param>
        Private Sub SetRangeOption(slot As Int32, value As Int32, range As TransparentLabelTextRange)
            Dim method As TransparentLabelSetRangeOptionDelegate = GetMethod(Of TransparentLabelSetRangeOptionDelegate)(Me._layout, slot)
            Marshal.ThrowExceptionForHR(method(Me._layout, value, range))
        End Sub

        ''' <summary>Liest eine native COM-Methode, während die Referenz gegen Freigabe geschützt ist.</summary>
        ''' <typeparam name="T">Der zur nativen Methode passende Delegattyp.</typeparam>
        ''' <param name="instance">Die zugehörige COM-Referenz.</param>
        ''' <param name="slot">Position der Methode in der nativen VTable.</param>
        ''' <returns>Ein Delegat für die native Methode.</returns>
        Friend Shared Function GetMethod(Of T As Class)(instance As SafeHandle, slot As Int32) As T
            Dim added As Boolean = False
            Try
                instance.DangerousAddRef(added)
                Dim vtable As IntPtr = Marshal.ReadIntPtr(instance.DangerousGetHandle())
                Dim address As IntPtr = Marshal.ReadIntPtr(vtable, slot * IntPtr.Size)
                Return DirectCast(DirectCast(Marshal.GetDelegateForFunctionPointer(address, GetType(T)), Object), T)
            Finally
                If added Then instance.DangerousRelease()
            End Try
        End Function

    End Class

End Namespace
