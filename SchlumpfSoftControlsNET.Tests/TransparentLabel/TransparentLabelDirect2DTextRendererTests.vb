' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelDirect2DTextRendererTests.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Drawing
Imports System.Drawing.Imaging

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.TransparentLabelControl

Namespace SchlumpfSoftControlsNET.Tests.TransparentLabelControl

    ''' <summary>Prüft die transparente Ausgabe des nativen Textlayouts.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class TransparentLabelDirect2DTextRendererTests

        ''' <summary>Prüft, dass Text sichtbar ist und der bestehende Hintergrund erhalten bleibt.</summary>
        <TestMethod>
        Public Sub Draw_PreservesBackgroundAndDrawsText()
            Using bitmap As New Bitmap(180, 60, PixelFormat.Format32bppPArgb), graphics As Graphics = Graphics.FromImage(bitmap), layout As TransparentLabelDirectWriteTextLayout = TransparentLabelDirectWriteTextLayout.Create("Test", "Segoe UI", 28, 180, 60, False, False)
                graphics.Clear(Color.Green)
                TransparentLabelDirect2DTextRenderer.Draw(graphics, New Rectangle(0, 0, 180, 60), layout, Color.Red)
                Assert.AreEqual(Color.Green.ToArgb(), bitmap.GetPixel(170, 55).ToArgb())
                Dim changedPixels As Int32 = 0
                For y As Int32 = 0 To bitmap.Height - 1
                    For x As Int32 = 0 To bitmap.Width - 1
                        Dim pixel As Color = bitmap.GetPixel(x, y)
                        If pixel.R > pixel.G Then changedPixels += 1
                    Next
                Next
                Assert.IsGreaterThan(0, changedPixels)
            End Using
        End Sub

        ''' <summary>Prüft, dass das Zeichnen auf das vorhandene Graphics-Clipping begrenzt bleibt.</summary>
        <TestMethod>
        Public Sub Draw_RespectsGraphicsClip()
            Using bitmap As New Bitmap(180, 60, PixelFormat.Format32bppPArgb), graphics As Graphics = Graphics.FromImage(bitmap), layout As TransparentLabelDirectWriteTextLayout = TransparentLabelDirectWriteTextLayout.Create("MMMMMMMM", "Segoe UI", 28, 180, 60, False, False)
                graphics.Clear(Color.Green)
                graphics.SetClip(New Rectangle(20, 0, 20, 60))
                TransparentLabelDirect2DTextRenderer.Draw(graphics, New Rectangle(0, 0, 180, 60), layout, Color.Red)
                Dim changedInside As Int32 = 0
                For y As Int32 = 0 To bitmap.Height - 1
                    For x As Int32 = 0 To bitmap.Width - 1
                        If bitmap.GetPixel(x, y).ToArgb() <> Color.Green.ToArgb() Then
                            Assert.IsInRange(20, 39, x)
                            changedInside += 1
                        End If
                    Next
                Next
                Assert.IsGreaterThan(0, changedInside)
            End Using
        End Sub

        ''' <summary>Prüft mehrere Farben, transparente Standardfarbe und die Wiederverwendung des Layouts.</summary>
        <TestMethod>
        Public Sub Draw_UsesSegmentColorsAcrossRepeatedTargets()
            Using layout As TransparentLabelDirectWriteTextLayout = TransparentLabelDirectWriteTextLayout.Create("MMMMMMMM", "Segoe UI", 28, 240, 60, False, False)
                layout.SetColor(0, 4, Color.Red)
                layout.SetColor(4, 4, Color.Blue)
                For iteration As Int32 = 0 To 1
                    Using bitmap As New Bitmap(240, 60, PixelFormat.Format32bppPArgb), graphics As Graphics = Graphics.FromImage(bitmap)
                        graphics.Clear(Color.White)
                        TransparentLabelDirect2DTextRenderer.Draw(graphics, New Rectangle(0, 0, 240, 60), layout, Color.Transparent)
                        Dim redPixels As Int32 = 0
                        Dim bluePixels As Int32 = 0
                        For y As Int32 = 0 To bitmap.Height - 1
                            For x As Int32 = 0 To bitmap.Width - 1
                                Dim pixel As Color = bitmap.GetPixel(x, y)
                                If pixel.R > pixel.B Then redPixels += 1
                                If pixel.B > pixel.R Then bluePixels += 1
                            Next
                        Next
                        Assert.IsGreaterThan(0, redPixels)
                        Assert.IsGreaterThan(0, bluePixels)
                    End Using
                Next
            End Using
        End Sub

        ''' <summary>Prüft, dass Color.Empty eine vorherige Bereichsfarbe durch die Standardfarbe ersetzt.</summary>
        <TestMethod>
        Public Sub Draw_EmptyColorRestoresDefaultInOverlappingRange()
            Using bitmap As New Bitmap(240, 60, PixelFormat.Format32bppPArgb), graphics As Graphics = Graphics.FromImage(bitmap), layout As TransparentLabelDirectWriteTextLayout = TransparentLabelDirectWriteTextLayout.Create("MMMMMMMM", "Segoe UI", 28, 240, 60, False, False)
                layout.SetColor(0, 8, Color.Red)
                layout.SetColor(4, 4, Color.Empty)
                graphics.Clear(Color.White)
                TransparentLabelDirect2DTextRenderer.Draw(graphics, New Rectangle(0, 0, 240, 60), layout, Color.Blue)
                Dim redPixels As Int32 = 0
                Dim bluePixels As Int32 = 0
                For y As Int32 = 0 To bitmap.Height - 1
                    For x As Int32 = 0 To bitmap.Width - 1
                        Dim pixel As Color = bitmap.GetPixel(x, y)
                        If pixel.R > pixel.B Then redPixels += 1
                        If pixel.B > pixel.R Then bluePixels += 1
                    Next
                Next
                Assert.IsGreaterThan(0, redPixels)
                Assert.IsGreaterThan(0, bluePixels)
            End Using
        End Sub

    End Class

End Namespace