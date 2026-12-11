' --------------------------------------------------------------------------------------------------------
' Datei: ImageComboBoxImageCacheTests.vb
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.ImageComboBoxControl

Namespace SchlumpfSoftControlsNET.Tests.ImageComboBoxControl

    ''' <summary>Prüft die optionale Bildzwischenspeicherung und den Platzhalter.</summary>
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public Class ImageComboBoxImageCacheTests

        ''' <summary>Ein geändertes Original wird nach explizitem Leeren erneut übernommen.</summary>
        <TestMethod>
        Public Sub Cache_MutatedImageIsRefreshedAfterClear()
            Using control As New TestImageComboBox(), source As New Bitmap(20, 20), item As New ImageComboBoxItem("", source)
                control.ItemHeight = 20
                control.ImageCacheEnabled = True
                Dim unused = control.Elements.Add(item)
                Using graphics As Graphics = Graphics.FromImage(source)
                    graphics.Clear(Color.Blue)
                End Using
                Assert.AreEqual(Color.Blue.ToArgb(), DrawCenter(control))
                Using graphics As Graphics = Graphics.FromImage(source)
                    graphics.Clear(Color.Red)
                End Using
                Assert.AreEqual(Color.Blue.ToArgb(), DrawCenter(control))
                control.ClearImageCache()
                Assert.AreEqual(Color.Red.ToArgb(), DrawCenter(control))
            End Using
        End Sub

        ''' <summary>Eine andere DPI-Stufe darf keine Vorschau der bisherigen DPI-Stufe verwenden.</summary>
        <TestMethod>
        Public Sub Cache_DifferentDpiUsesSeparatePreview()
            Using control As New TestImageComboBox(), source As New Bitmap(20, 20), item As New ImageComboBoxItem("", source)
                control.ItemHeight = 20
                control.ImageCacheEnabled = True
                Dim unused = control.Elements.Add(item)
                Using graphics As Graphics = Graphics.FromImage(source)
                    graphics.Clear(Color.Blue)
                End Using
                Assert.AreEqual(Color.Blue.ToArgb(), DrawCenter(control, 96))
                Using graphics As Graphics = Graphics.FromImage(source)
                    graphics.Clear(Color.Red)
                End Using
                Assert.AreEqual(Color.Red.ToArgb(), DrawCenter(control, 144))
                Assert.AreEqual(Color.Blue.ToArgb(), DrawCenter(control, 96))
            End Using
        End Sub

        ''' <summary>Der optionale Platzhalter zeichnet für Nothing sichtbar in den reservierten Bildbereich.</summary>
        <TestMethod>
        Public Sub Placeholder_ForMissingImageIsOptional()
            Using control As New TestImageComboBox(), item As New ImageComboBoxItem("", Nothing), canvas As New Bitmap(100, 30), graphics As Graphics = Graphics.FromImage(canvas)
                control.ItemHeight = 20
                Dim unused = control.Elements.Add(item)
                Dim args As New DrawItemEventArgs(graphics, control.Font, New Rectangle(0, 0, 100, 20), 0, DrawItemState.None, Color.Black, Color.White)
                control.Draw(args)
                Assert.AreEqual(Color.White.ToArgb(), canvas.GetPixel(4, 4).ToArgb())
                control.ShowMissingImagePlaceholder = True
                control.Draw(args)
                Assert.AreEqual(SystemColors.GrayText.ToArgb(), canvas.GetPixel(4, 4).ToArgb())
            End Using
        End Sub

        ''' <summary>Die erneute Zuweisung eines Bildes darf keinen alten Cacheeintrag anzeigen.</summary>
        <TestMethod>
        Public Sub Cache_ChangedImageReferenceUsesNewImage()
            Using control As New TestImageComboBox(), source As New Bitmap(20, 20), replacement As New Bitmap(20, 20), item As New ImageComboBoxItem("", source)
                control.ItemHeight = 20
                control.ImageCacheEnabled = True
                Using graphics As Graphics = Graphics.FromImage(source)
                    graphics.Clear(Color.Blue)
                End Using
                Using graphics As Graphics = Graphics.FromImage(replacement)
                    graphics.Clear(Color.Red)
                End Using
                Dim unused = control.Elements.Add(item)
                Assert.AreEqual(Color.Blue.ToArgb(), DrawCenter(control))
                item.Image = replacement
                Assert.AreEqual(Color.Red.ToArgb(), DrawCenter(control))
            End Using
        End Sub

        ''' <summary>Ein abgeschalteter Cache zeigt Änderungen unmittelbar und entsorgt kein Originalbild.</summary>
        <TestMethod>
        Public Sub Cache_DisabledRendersChangesAndKeepsSourceAlive()
            Using source As New Bitmap(20, 20), item As New ImageComboBoxItem("", source)
                Using control As New TestImageComboBox()
                    control.ItemHeight = 20
                    Assert.IsFalse(control.ImageCacheEnabled)
                    Assert.IsFalse(control.ShowMissingImagePlaceholder)
                    Dim unused = control.Elements.Add(item)
                    Using graphics As Graphics = Graphics.FromImage(source)
                        graphics.Clear(Color.Blue)
                    End Using
                    Assert.AreEqual(Color.Blue.ToArgb(), DrawCenter(control))
                    Using graphics As Graphics = Graphics.FromImage(source)
                        graphics.Clear(Color.Red)
                    End Using
                    Assert.AreEqual(Color.Red.ToArgb(), DrawCenter(control))
                End Using
                Assert.AreEqual(20, source.Width)
            End Using
        End Sub

        ''' <summary>Zeichnet einen Eintrag und liest die Farbe in der Bildmitte.</summary>
        Private Shared Function DrawCenter(control As TestImageComboBox, Optional dpi As Single = 96) As Int32
            Using canvas As New Bitmap(100, 30)
                canvas.SetResolution(dpi, dpi)
                Using graphics As Graphics = Graphics.FromImage(canvas)
                    Dim args As New DrawItemEventArgs(graphics, control.Font, New Rectangle(0, 0, 100, 20), 0, DrawItemState.None, Color.Black, Color.White)
                    control.Draw(args)
                    Return canvas.GetPixel(10, 10).ToArgb()
                End Using
            End Using
        End Function

        ''' <summary>Stellt den Owner-Draw-Ereignispfad für Tests bereit.</summary>
        Private NotInheritable Class TestImageComboBox
            Inherits ImageComboBox

            ''' <summary>Zeichnet einen Eintrag über das reguläre Ereignis.</summary>
            Public Sub Draw(e As DrawItemEventArgs)
                MyBase.OnDrawItem(e)
            End Sub
        End Class
    End Class
End Namespace
