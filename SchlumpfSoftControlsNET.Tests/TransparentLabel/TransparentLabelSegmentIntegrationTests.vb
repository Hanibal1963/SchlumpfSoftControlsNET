' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelSegmentIntegrationTests.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.ComponentModel
Imports System.Drawing
Imports System.Reflection
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.TransparentLabelControl

Namespace SchlumpfSoftControlsNET.Tests.TransparentLabelControl

    ''' <summary>Prüft die Synchronisierung der Segmentsammlung mit dem Klartext des Controls.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class TransparentLabelSegmentIntegrationTests

        ''' <summary>Prüft Textänderungen durch Einfügen, Bearbeiten und Entfernen von Segmenten.</summary>
        <TestMethod>
        Public Sub Segments_SynchronizeTextAndNotifyChanges()
            Using control As New TransparentLabel()
                Dim notifications As Int32 = 0
                AddHandler control.TextChanged, Sub(sender, e) notifications += 1
                Dim first As New TransparentLabelSegment With {.Text = "Hallo"}
                Dim second As New TransparentLabelSegment With {.Text = " Welt"}
                control.Segments.Add(first)
                control.Segments.Add(second)
                Assert.AreEqual("Hallo Welt", control.Text)
                first.Text = "Guten Tag"
                Assert.AreEqual("Guten Tag Welt", control.Text)
                first.ForeColor = Color.Red
                Assert.AreEqual(3, notifications)
				Dim unused = control.Segments.Remove(second)
				Assert.AreEqual("Guten Tag", control.Text)
				control.Segments.Clear()
                Assert.AreEqual(String.Empty, control.Text)
                Assert.AreEqual(5, notifications)
            End Using
        End Sub

        ''' <summary>Prüft, dass Text als interne Eigenschaft aus dem Designer ausgeblendet ist.</summary>
        <TestMethod>
        Public Sub TextDescriptor_IsHiddenFromDesigner()
            Using control As New TransparentLabel()
                Dim descriptor As PropertyDescriptor = TypeDescriptor.GetProperties(control)(NameOf(TransparentLabel.Text))
                Assert.IsNotNull(descriptor)
                Assert.IsFalse(descriptor.IsBrowsable)
                Dim visibility As DesignerSerializationVisibilityAttribute = DirectCast(descriptor.Attributes(GetType(DesignerSerializationVisibilityAttribute)), DesignerSerializationVisibilityAttribute)
                Assert.AreEqual(DesignerSerializationVisibility.Hidden, visibility.Visibility)
            End Using
        End Sub

        ''' <summary>Prüft den Standardwert und das Zurücksetzen des optionalen Segmentstils.</summary>
        <TestMethod>
        Public Sub SegmentStyleDescriptor_SerializesAndResetsOptionalStyle()
            Dim segment As New TransparentLabelSegment()
            Dim descriptor As PropertyDescriptor = TypeDescriptor.GetProperties(segment)(NameOf(TransparentLabelSegment.Style))
            Assert.IsNotNull(descriptor)
            Assert.IsFalse(descriptor.ShouldSerializeValue(segment))
            segment.Style = FontStyle.Bold Or FontStyle.Italic
            Assert.IsTrue(descriptor.ShouldSerializeValue(segment))
            Assert.IsTrue(descriptor.CanResetValue(segment))
            descriptor.ResetValue(segment)
            Assert.IsFalse(segment.Style.HasValue)
        End Sub

        ''' <summary>Prüft, dass eine Textzuweisung vorhandene Segmente und deren Formatierung erhält.</summary>
        <TestMethod>
        Public Sub TextAssignment_PreservesSegmentsThroughBaseReference()
            Using control As New TransparentLabel()
                control.Segments.Add(New TransparentLabelSegment With {.Text = "Text", .Style = FontStyle.Bold, .ForeColor = Color.Red})
                Dim baseControl As Control = control
                baseControl.Text = "Anderer Text"
                Assert.HasCount(1, control.Segments)
                Assert.AreEqual("Text", control.Text)
                Assert.AreEqual(FontStyle.Bold, control.Segments(0).Style.Value)
                Assert.AreEqual(Color.Red, control.Segments(0).ForeColor)
            End Using
        End Sub

        ''' <summary>Prüft Zuordnung, Aktualisierung und Freigabe der internen Tooltipkomponente.</summary>
        <TestMethod>
        Public Sub EllipsisToolTip_UpdatesAndDisposesComponent()
            Using control As New PaintableTransparentLabel With {.AutoEllipsis = True, .Size = New Size(20, 20), .Text = "&Langer Text"}
                control.EnterWithMouse()
                Dim field As FieldInfo = GetType(TransparentLabel).GetField("_ellipsisToolTip", BindingFlags.Instance Or BindingFlags.NonPublic)
                Assert.IsNotNull(field)
                Dim tooltip As ToolTip = TryCast(field.GetValue(control), ToolTip)
                Assert.IsNotNull(tooltip)
                Assert.AreEqual("Langer Text", tooltip.GetToolTip(control))
                control.Text = "&Anderer langer Text"
                Assert.AreEqual("Anderer langer Text", tooltip.GetToolTip(control))
                control.Size = New Size(1000, 100)
                Assert.AreEqual(String.Empty, tooltip.GetToolTip(control))
                Dim disposed As Boolean = False
                AddHandler tooltip.Disposed, Sub(sender, e) disposed = True
                control.Dispose()
                Assert.IsTrue(disposed)
            End Using
        End Sub

        ''' <summary>Prüft, dass externe Textzuweisungen formatierte Segmente nicht ersetzen.</summary>
        <TestMethod>
        Public Sub TextChanged_ExternalAssignmentPreservesSegments()
            Using control As New TransparentLabel()
                control.Segments.Add(New TransparentLabelSegment With {.Text = "Segment", .Style = FontStyle.Italic})
                control.Text = "Ersatz"
                Assert.HasCount(1, control.Segments)
                Assert.AreEqual("Segment", control.FormatedText)
                Assert.AreEqual(FontStyle.Italic, control.Segments(0).Style.Value)
            End Using
        End Sub

        ''' <summary>Prüft, dass der Designer den Inhalt der Segmentsammlung serialisieren kann.</summary>
        <TestMethod>
        Public Sub Segments_ExposeDesignerContent()
            Dim propertyDescriptor As PropertyDescriptor = TypeDescriptor.GetProperties(GetType(TransparentLabel))(NameOf(TransparentLabel.Segments))
            Assert.IsNotNull(propertyDescriptor)
            Dim visibility As DesignerSerializationVisibilityAttribute = DirectCast(propertyDescriptor.Attributes(GetType(DesignerSerializationVisibilityAttribute)), DesignerSerializationVisibilityAttribute)
            Assert.AreEqual(DesignerSerializationVisibility.Content, visibility.Visibility)
            Assert.IsTrue(propertyDescriptor.IsReadOnly)
            Assert.IsFalse(propertyDescriptor.IsBrowsable)
        End Sub

        ''' <summary>Prüft, dass FormatedText sichtbar und mit dem Texteditor verknüpft ist.</summary>
        <TestMethod>
        Public Sub FormatedText_ExposesTextEditor()
            Dim properties = TypeDescriptor.GetProperties(GetType(TransparentLabel))
            Dim propertyDescriptor As PropertyDescriptor = properties(NameOf(TransparentLabel.FormatedText))
            Assert.IsNotNull(propertyDescriptor)
            Assert.IsTrue(propertyDescriptor.IsBrowsable)
            Dim editor As EditorAttribute = DirectCast(propertyDescriptor.Attributes(GetType(EditorAttribute)), EditorAttribute)
            Assert.IsNotNull(editor)
            Assert.AreEqual(GetType(TransparentLabelFormattedTextEditor).AssemblyQualifiedName, editor.EditorTypeName)
        End Sub

        ''' <summary>Prüft, dass Paint-Abonnenten den unveränderten Klartext und die Segmente sehen.</summary>
        <TestMethod>
        Public Sub Paint_RaisesEventWithAccessibleTextAndSegments()
            Using control As New PaintableTransparentLabel With {.Size = New Size(120, 40)}, bitmap As New Bitmap(120, 40), graphics As Graphics = Graphics.FromImage(bitmap)
                control.Segments.Add(New TransparentLabelSegment With {.Text = "Text"})
                Dim notifications As Int32 = 0
                AddHandler control.Paint, Sub(sender, e)
                                              notifications += 1
                                              Assert.AreEqual("Text", control.Text)
                                              Assert.HasCount(1, control.Segments)
                                          End Sub
                control.PaintTo(graphics)
                Assert.AreEqual(1, notifications)
            End Using
        End Sub

        ''' <summary>Prüft die farbige Darstellung mehrerer Segmente und den Aufruf des Paint-Ereignisses danach.</summary>
        <TestMethod>
        Public Sub Paint_DrawsSegmentColorsBeforePaintEvent()
            Using control As New PaintableTransparentLabel With {.Size = New Size(240, 60), .Font = New Font("Segoe UI", 18)}, bitmap As New Bitmap(240, 60), graphics As Graphics = Graphics.FromImage(bitmap)
                graphics.Clear(Color.White)
                control.Segments.Add(New TransparentLabelSegment With {.Text = "MMMM", .ForeColor = Color.Red})
                control.Segments.Add(New TransparentLabelSegment With {.Text = "MMMM", .ForeColor = Color.Blue, .Style = FontStyle.Bold})
                Dim painted As Boolean = False
                AddHandler control.Paint, Sub(sender, e) painted = True
                control.PaintTo(graphics)
                Dim redPixels As Int32 = 0
                Dim bluePixels As Int32 = 0
                For y As Int32 = 0 To bitmap.Height - 1
                    For x As Int32 = 0 To bitmap.Width - 1
                        Dim pixel As Color = bitmap.GetPixel(x, y)
                        If pixel.R > pixel.B Then redPixels += 1
                        If pixel.B > pixel.R Then bluePixels += 1
                    Next
                Next
                Assert.IsTrue(painted)
                Assert.IsGreaterThan(0, redPixels)
                Assert.IsGreaterThan(0, bluePixels)
            End Using
        End Sub

        ''' <summary>Prüft die Beachtung des Innenabstands bei der Darstellung formatierter Segmente.</summary>
        <TestMethod>
        Public Sub Paint_RespectsPadding()
            Using control As New PaintableTransparentLabel With {.Size = New Size(160, 60), .Padding = New Padding(20), .ForeColor = Color.Red}, bitmap As New Bitmap(160, 60), graphics As Graphics = Graphics.FromImage(bitmap)
                graphics.Clear(Color.White)
                control.Segments.Add(New TransparentLabelSegment With {.Text = "Text"})
                control.PaintTo(graphics)
                For y As Int32 = 0 To bitmap.Height - 1
                    For x As Int32 = 0 To 19
                        Assert.AreEqual(Color.White.ToArgb(), bitmap.GetPixel(x, y).ToArgb())
                    Next
                Next
            End Using
        End Sub

        ''' <summary>Prüft Bildausrichtung, RTL-Spiegelung und den Innenabstand.</summary>
        <TestMethod>
        Public Sub Paint_DrawsImageInsidePaddingAndMirrorsAlignment()
            Using image As New Bitmap(4, 4), control As New PaintableTransparentLabel With {.Size = New Size(30, 20), .Padding = New Padding(3), .Image = image, .ImageAlign = ContentAlignment.TopLeft}, bitmap As New Bitmap(30, 20), graphics As Graphics = Graphics.FromImage(bitmap), imageGraphics As Graphics = Graphics.FromImage(image)
                imageGraphics.Clear(Color.Red)
                graphics.Clear(Color.White)
                control.PaintTo(graphics)
                Assert.AreEqual(Color.Red.ToArgb(), bitmap.GetPixel(3, 3).ToArgb())
                Assert.AreEqual(Color.White.ToArgb(), bitmap.GetPixel(2, 3).ToArgb())
                control.RightToLeft = RightToLeft.Yes
                graphics.Clear(Color.White)
                control.PaintTo(graphics)
                Assert.AreEqual(Color.Red.ToArgb(), bitmap.GetPixel(23, 3).ToArgb())
            End Using
        End Sub

        ''' <summary>Prüft die Bildgröße als Untergrenze der bevorzugten Größe.</summary>
        <TestMethod>
        Public Sub PreferredSize_IncludesImageAndPadding()
            Using image As New Bitmap(120, 80), control As New TransparentLabel With {.Image = image, .Padding = New Padding(5)}
                Dim preferred As Size = control.GetPreferredSize(Size.Empty)
                Assert.IsGreaterThanOrEqualTo(130, preferred.Width)
                Assert.IsGreaterThanOrEqualTo(90, preferred.Height)
            End Using
        End Sub

        ''' <summary>Prüft den Tooltip bei Überlauf, ausreichend Platz und deaktivierter Kürzung.</summary>
        <TestMethod>
        Public Sub EllipsisToolTip_ReflectsOverflowAndMnemonic()
            Using control As New TransparentLabel With {.AutoEllipsis = True, .Size = New Size(20, 20), .Text = "&Langer Text"}
                Assert.AreEqual("Langer Text", control.GetEllipsisToolTipText())
                control.Size = New Size(1000, 100)
                Assert.AreEqual(String.Empty, control.GetEllipsisToolTipText())
                control.Size = New Size(20, 20)
                control.AutoEllipsis = False
                Assert.AreEqual(String.Empty, control.GetEllipsisToolTipText())
            End Using
        End Sub

        ''' <summary>Prüft, dass eine identische Textzuweisung die Formatierung unverändert lässt.</summary>
        <TestMethod>
        Public Sub TextAssignment_IdenticalTextPreservesFormatting()
            Using control As New TransparentLabel()
                control.Segments.Add(New TransparentLabelSegment With {.Text = "Text", .ForeColor = Color.Red})
                control.Text = "Text"
                Assert.HasCount(1, control.Segments)
                Assert.AreEqual(Color.Red, control.Segments(0).ForeColor)
            End Using
        End Sub

        ''' <summary>Erlaubt den expliziten Aufruf des regulären Zeichenpfads für Ereignistests.</summary>
        Private NotInheritable Class PaintableTransparentLabel
            Inherits TransparentLabel

            ''' <summary>Löst den Maus-Eintritt ohne interaktive Oberfläche aus.</summary>
            Friend Sub EnterWithMouse()
                MyBase.OnMouseEnter(EventArgs.Empty)
            End Sub

            ''' <summary>Zeichnet das Control auf die angegebene Testoberfläche.</summary>
            ''' <param name="graphics">Die Zeichenoberfläche des Tests.</param>
            Friend Sub PaintTo(graphics As Graphics)
                Using args As New PaintEventArgs(graphics, Me.ClientRectangle)
                    MyBase.OnPaint(args)
                End Using
            End Sub
        End Class

    End Class

End Namespace
