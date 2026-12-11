' --------------------------------------------------------------------------------------------------------
' Datei: WizardRenderingTests.vb
' Author: Andreas Sauer
' Datum: 06.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing
Imports System.Windows.Forms

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.WizardControl

Namespace SchlumpfSoftControlsNET.Tests.WizardControl

    ''' <summary>Prüft Sichtbarkeit und Darstellung der Assistentenseiten.</summary>
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public Class WizardRenderingTests

        ''' <summary>Prüft die Sichtbarkeit beim Wechsel zwischen Assistentenseiten.</summary>
        <TestMethod>
        Public Sub Navigation_OnlySelectedPageIsVisible()
            Using form As New Form(), wizard As New Wizard()
                form.Controls.Add(wizard)
                Dim first As New WizardPage()
                Dim second As New WizardPage()
                Dim unused = wizard.Pages.Add(first)
                unused = wizard.Pages.Add(second)
                form.Show()
                wizard.SelectedPage = first
                Assert.IsTrue(first.Visible)
                Assert.IsFalse(second.Visible)
                wizard.SelectedPage = second
                Assert.IsFalse(first.Visible)
                Assert.IsTrue(second.Visible)
            End Using
        End Sub

        ''' <summary>Prüft Bildänderungen und Bildwechsel beim Zeichnen sowie die Verfügbarkeit der Bilder nach Freigabe der Seite.</summary>
        <TestMethod>
        Public Sub Rendering_UsesCurrentImageContentsAndDoesNotOwnImages()
            Using wizard As New Wizard(), first As New Bitmap(4, 4), second As New Bitmap(4, 4)
                FillImage(first, Color.Red)
                FillImage(second, Color.Blue)
                Dim page As New RenderPage() With {.Size = New Size(300, 180)}
                Dim unused = wizard.Pages.Add(page)
                wizard.ImageHeader = first
                Assert.AreEqual(Color.Red.ToArgb(), RenderPixel(page, page.Width - 32, 24, 96).ToArgb())
                FillImage(first, Color.Green)
                Assert.AreEqual(Color.Green.ToArgb(), RenderPixel(page, page.Width - 32, 24, 96).ToArgb())
                wizard.ImageHeader = second
                Assert.AreEqual(Color.Blue.ToArgb(), RenderPixel(page, page.Width - 32, 24, 96).ToArgb())
                page.Dispose()
                Assert.AreEqual(Color.Green.ToArgb(), first.GetPixel(0, 0).ToArgb())
                Assert.AreEqual(Color.Blue.ToArgb(), second.GetPixel(0, 0).ToArgb())
            End Using
        End Sub

        ''' <summary>Prüft Bildpositionen bei verschiedenen Seitengrößen und Stilen sowie unterschiedlichen Bitmap-Auflösungen.</summary>
        <TestMethod>
        Public Sub Rendering_UsesCurrentSizeStyleAndGraphicsDpi()
            Using wizard As New Wizard(), image As New Bitmap(4, 4)
                FillImage(image, Color.Red)
                Dim page As New RenderPage()
                Dim unused = wizard.Pages.Add(page)
                wizard.ImageHeader = image
                wizard.ImageWelcome = image
                page.Size = New Size(300, 180)
                Assert.AreEqual(Color.Red.ToArgb(), RenderPixel(page, 268, 24, 96).ToArgb())
                page.Size = New Size(400, 220)
                Assert.AreEqual(Color.Red.ToArgb(), RenderPixel(page, 368, 24, 144).ToArgb())
                page.Style = PageStyle.Welcome
                Assert.AreEqual(Color.Red.ToArgb(), RenderPixel(page, 80, 100, 144).ToArgb())
            End Using
        End Sub

        ''' <summary>Füllt ein fremdes Bild, ohne dessen Identität zu verändern.</summary>
        ''' <param name="image">Das zu ändernde Bild.</param>
        ''' <param name="color">Die neue Farbe.</param>
        Private Shared Sub FillImage(image As Bitmap, color As Color)
            Using graphics As Graphics = Graphics.FromImage(image)
                graphics.Clear(color)
            End Using
        End Sub

        ''' <summary>Zeichnet die Seite in eine Bitmap mit vorgegebener Auflösung.</summary>
        ''' <param name="page">Die zu zeichnende Seite.</param>
        ''' <param name="x">Horizontale Position des Prüfpixels.</param>
        ''' <param name="y">Vertikale Position des Prüfpixels.</param>
        ''' <param name="dpi">Auflösung der Zielbitmap.</param>
        ''' <returns>Die Farbe des Prüfpixels.</returns>
        Private Shared Function RenderPixel(page As RenderPage, x As Int32, y As Int32, dpi As Single) As Color
            Using bitmap As New Bitmap(page.Width, page.Height)
                bitmap.SetResolution(dpi, dpi)
                Using graphics As Graphics = Graphics.FromImage(bitmap)
                    page.Render(graphics)
                End Using
                Return bitmap.GetPixel(x, y)
            End Using
        End Function

        ''' <summary>Stellt den geschützten Zeichenpfad für gezielte Tests bereit.</summary>
        Private NotInheritable Class RenderPage

            Inherits WizardPage

            ''' <summary>Führt den regulären Zeichenpfad auf dem angegebenen Ziel aus.</summary>
            ''' <param name="graphics">Das Zeichenobjekt des Zielbilds.</param>
            Public Sub Render(graphics As Graphics)
                Using args As New PaintEventArgs(graphics, Me.ClientRectangle)
                    Me.OnPaint(args)
                End Using
            End Sub

        End Class

    End Class

End Namespace
