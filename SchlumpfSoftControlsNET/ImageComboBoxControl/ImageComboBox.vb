' --------------------------------------------------------------------------------------------------------
' Datei: ImageComboBox.vb
' Author: Andreas Sauer
' Datum: 05.07.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing
Imports System.Drawing.Design
Imports System.Windows.Forms
Imports System.ComponentModel

Namespace ImageComboBoxControl

    ''' <summary>
    ''' Eine erweiterte ComboBox mit Symbolen.
    ''' </summary>
    <Description("Eine erweiterte ComboBox mit Symbolen.")>
    <ToolboxItem(True)>
    <ToolboxBitmap(GetType(ImageComboBox), "ImageComboBoxControl.ImageComboBox.bmp")>
    Public Class ImageComboBox

        Inherits ComboBox

        Private _items As ImageComboBoxCollection(Of ImageComboBoxItem)

        ''' <summary>Merkt die von diesem Control zuletzt an Elements gebundene Basissammlung.</summary>
        Private _boundItems As ComboBox.ObjectCollection

        ''' <summary>
        ''' Ruft die Elemente der ComboBox ab.
        ''' </summary>
        ''' <value>
        ''' Die Kollektion der Elemente.
        ''' </value>
        <Browsable(False)>
        <EditorBrowsable(EditorBrowsableState.Never)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Shadows ReadOnly Property Items As ImageComboBoxCollection(Of ImageComboBoxItem)
            Get
                Return Me.Elements
            End Get
        End Property

        ''' <summary>
        ''' Ruft die designbare Elementekollektion der ComboBox ab.
        ''' </summary>
        ''' <value>
        ''' Die Elemente der ComboBox.
        ''' </value>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
        <Editor(GetType(ImageComboBoxCollectionEditor), GetType(UITypeEditor))>
        <MergableProperty(False)>
        <Description("Die Elemente der ComboBox.")>
        <Category("Data")>
        Public ReadOnly Property Elements As ImageComboBoxCollection(Of ImageComboBoxItem)
            Get
                If Me._items Is Nothing Then
                    Me.InitializeItemsCollection()
                End If

                Return Me._items
            End Get
        End Property

        ''' <summary>
        ''' Initialisiert eine neue Instanz der Klasse <see cref="ImageComboBox"/>.
        ''' </summary>
        Public Sub New()

            Me.InitializeComponent()
            Me.DropDownStyle = ComboBoxStyle.DropDownList
            ' OwnerDrawVariable ist erforderlich, damit Bild und Text pro Eintrag gemeinsam gezeichnet werden können.
            Me.DrawMode = DrawMode.OwnerDrawVariable

            Me.InitializeItemsCollection()

            AddHandler DrawItem, AddressOf Me.ComboBoxDrawItemEvent
            AddHandler MeasureItem, AddressOf Me.ComboBoxMeasureItem

        End Sub

        ''' <summary>
        ''' Erstellt die Steuerelementsammlung und stellt sicher, dass die Elementekollektion initialisiert ist.
        ''' </summary>
        ''' <returns>
        ''' Die neu erstellte <see cref="ControlCollection"/>.
        ''' </returns>
        Protected Overrides Function CreateControlsInstance() As ControlCollection

            Dim result As ControlCollection = MyBase.CreateControlsInstance()
            Me.InitializeItemsCollection()
            Return result

        End Function

        ''' <summary>
        ''' Initialisiert die Elementekollektion der ComboBox.
        ''' </summary>
        Private Sub InitializeItemsCollection()

            If Me._items Is Nothing Then
                Me._items = New ImageComboBoxCollection(Of ImageComboBoxItem)()
                Me._items.ValidateBinding = AddressOf Me.ValidateItemsBinding
                AddHandler Me._items.UpdateItems, AddressOf Me.UpdateItems
            End If

            ' Die Basis-Items werden bei jeder Initialisierung neu zugewiesen, damit Designer und Laufzeit synchron bleiben.
            Me._boundItems = MyBase.Items
            Me._items.ItemsBase = Me._boundItems

        End Sub

        ''' <summary>Erkennt den Austausch der Control-Sammlung sowie nicht unterstützte Betriebsarten.</summary>
        Private Sub ValidateItemsBinding()
            If Me._items.ItemsBase Is Me._boundItems AndAlso
                (Me.Sorted OrElse Me.DataSource IsNot Nothing OrElse Me._boundItems IsNot MyBase.Items) Then
                Throw New InvalidOperationException("Sortierung, Datenbindung oder ein Austausch der Basissammlung werden nicht unterstützt.")
            End If
        End Sub

        ''' <summary>
        ''' Aktualisiert die Anzeige der Elemente in der ComboBox.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        Private Sub UpdateItems(sender As Object, e As EventArgs)
            Me.Invalidate()
        End Sub

        ''' <summary>
        ''' Ermittelt die Höhe und Breite der Einträge in der ComboBox, um die Anzeige korrekt zu gestalten.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        Private Sub ComboBoxMeasureItem(sender As Object, e As MeasureItemEventArgs)

            Using format As StringFormat = Me.CreateItemTextFormat()
                Dim maxWidth As Int32 = 0

                ' Die maximale Breite wird vorab ermittelt, damit Einträge mit Bild nicht abgeschnitten werden.
                For Each comboItem As ImageComboBoxItem In Me.Elements

                    Dim itemText As String = String.Empty
                    Dim imageWidth As Int32 = 0

                    If comboItem IsNot Nothing Then
                        itemText = If(comboItem.Value, String.Empty)

                        If comboItem.Image IsNot Nothing Then
                            imageWidth = Me.ItemHeight
                        End If
                    End If

                    Dim textWidth As Int32 = CInt(Math.Ceiling(e.Graphics.MeasureString(itemText, Me.Font, Int32.MaxValue, format).Width))
                    Dim totalWidth As Int32 = imageWidth + textWidth + 8

                    If totalWidth > maxWidth Then
                        maxWidth = totalWidth
                    End If

                Next

                Me.DropDownWidth = Math.Max(maxWidth, Me.Width)
                e.ItemHeight = Me.ItemHeight

            End Using

        End Sub

        ''' <summary>
        ''' Erstellt das gemeinsame einzeilige Textformat für Messung und Darstellung.
        ''' </summary>
        ''' <returns>Ein vom Aufrufer freizugebendes Textformat.</returns>
        Private Function CreateItemTextFormat() As StringFormat
            Dim format As New StringFormat() With {
                .FormatFlags = StringFormatFlags.NoWrap,
                .Trimming = StringTrimming.EllipsisCharacter,
                .LineAlignment = StringAlignment.Center
            }
            If Me.RightToLeft = RightToLeft.Yes Then
                format.FormatFlags = format.FormatFlags Or StringFormatFlags.DirectionRightToLeft
            End If
            Return format
        End Function

        ''' <summary>
        ''' Zeichnet die Einträge in der ComboBox mit Bild und Text.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        Private Sub ComboBoxDrawItemEvent(sender As Object, e As DrawItemEventArgs)

            e.DrawBackground()

            If e.Index >= 0 AndAlso e.Index < Me.Elements.Count Then
                Dim comboboxItem As ImageComboBoxItem = Me.Elements(e.Index)
                If comboboxItem IsNot Nothing Then

                    Dim imageWidth As Int32 = Math.Min(Me.ItemHeight, Math.Min(e.Bounds.Width, e.Bounds.Height))
                    Dim textBounds As Rectangle = e.Bounds

                    If comboboxItem.Image IsNot Nothing AndAlso imageWidth > 0 Then

                        Dim imageLeft As Int32 = If(Me.RightToLeft = RightToLeft.Yes, e.Bounds.Right - imageWidth, e.Bounds.X)
                        e.Graphics.DrawImage(comboboxItem.Image, imageLeft, e.Bounds.Y, imageWidth, imageWidth)
                        If Me.RightToLeft <> RightToLeft.Yes Then
                            textBounds.X += imageWidth
                        End If
                        textBounds.Width -= imageWidth

                    End If

                    Dim text As String = If(comboboxItem.Value, String.Empty)

                    If textBounds.Width > 0 AndAlso textBounds.Height > 0 Then
                        Using format As StringFormat = Me.CreateItemTextFormat(),
                              brush As New SolidBrush(e.ForeColor)
                            e.Graphics.DrawString(text, Me.Font, brush, textBounds, format)
                        End Using
                    End If
                End If

            End If

            e.DrawFocusRectangle()

        End Sub

    End Class

End Namespace