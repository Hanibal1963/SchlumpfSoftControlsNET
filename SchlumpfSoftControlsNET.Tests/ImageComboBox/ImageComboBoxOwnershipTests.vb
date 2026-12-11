' --------------------------------------------------------------------------------------------------------
' Datei: ImageComboBoxOwnershipTests.vb
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.ImageComboBoxControl

Namespace SchlumpfSoftControlsNET.Tests.ImageComboBoxControl

    ''' <summary>Prüft die optionale Übernahme aktuell zugewiesener Bilder.</summary>
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public Class ImageComboBoxOwnershipTests

        ''' <summary>Ohne aktivierte Option bleibt das Bild nach Control-Dispose verwendbar.</summary>
        <TestMethod>
        Public Sub Dispose_Default_DoesNotDisposeImage()
            Using image As New Bitmap(3, 4), item As New ImageComboBoxItem("A", image)
                Dim control As New ImageComboBox()
                Assert.IsFalse(control.DisposeItemImages)
                Dim unused = control.Elements.Add(item)
                control.Dispose()
                control.DisposeItemImages = True
                control.Dispose()
                Assert.AreEqual(3, image.Width)
            End Using
        End Sub

        ''' <summary>Das Control gibt gemeinsam genutzte aktuelle Bilder und den Cache frei.</summary>
        <TestMethod>
        Public Sub Dispose_OwnershipEnabled_DisposesCurrentSharedImage()
            Using image As New Bitmap(3, 4), first As New ImageComboBoxItem("A", image), second As New ImageComboBoxItem("B", image)
                Dim control As New ImageComboBox With {.DisposeItemImages = True, .ImageCacheEnabled = True}
                Dim unused = control.Elements.Add(first)
                Dim unused2 = control.Elements.Add(second)
                control.Dispose()
                control.Dispose()
                Dim unusedException = Assert.ThrowsExactly(Of ArgumentException)(Sub() GetImageWidth(image))
            End Using
        End Sub

        ''' <summary>Ersetzte oder entfernte Bilder bleiben in der Verantwortung des Aufrufers.</summary>
        <TestMethod>
        Public Sub Dispose_DoesNotDisposeFormerImages()
            Using oldImage As New Bitmap(3, 4), newImage As New Bitmap(5, 6), removedImage As New Bitmap(7, 8),
                    item As New ImageComboBoxItem("A", oldImage), removed As New ImageComboBoxItem("B", removedImage)
                Using control As New ImageComboBox With {.DisposeItemImages = True}
                    Dim unused = control.Elements.Add(item)
                    Dim unused2 = control.Elements.Add(removed)
                    item.Image = newImage
                    Assert.IsTrue(control.Elements.Remove(removed))
                End Using
                Assert.AreEqual(3, oldImage.Width)
                Assert.AreEqual(7, removedImage.Width)
                Dim unusedException = Assert.ThrowsExactly(Of ArgumentException)(Sub() GetImageWidth(newImage))
            End Using
        End Sub

        ''' <summary>Liest die Bildbreite, um eine Freigabe über die öffentliche API zu prüfen.</summary>
        Private Shared Sub GetImageWidth(image As Image)
            Dim unused = image.Width
        End Sub
    End Class
End Namespace
