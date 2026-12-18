' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelDirect2DTextRenderer.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Runtime.ExceptionServices
Imports System.Runtime.InteropServices

Namespace TransparentLabelControl

	''' <summary>Zeichnet ein DirectWrite-Layout über eine transparente Direct2D-Zwischenfläche.</summary>
	Partial Friend NotInheritable Class TransparentLabelDirect2DTextRenderer

		''' <summary>Bezeichnet die native Schnittstelle ID2D1Factory.</summary>
		Private Shared ReadOnly _factoryInterfaceId As New Guid("06152247-6F50-465A-9245-118BFD3B6007")

		''' <summary>Verhindert das Erstellen von Instanzen dieser Hilfsklasse.</summary>
		Private Sub New()
		End Sub

		''' <summary>Zeichnet ein Layout unter Beachtung des Graphics-Clippings auf die vorhandene Oberfläche.</summary>
		''' <param name="graphics">Die Zieloberfläche.</param>
		''' <param name="bounds">Die Zielrechtecke in Pixeln.</param>
		''' <param name="layout">Das zuvor formatierte DirectWrite-Layout.</param>
		''' <param name="color">Die Standardfarbe des Texts.</param>
		Friend Shared Sub Draw(graphics As Graphics, bounds As Rectangle, layout As TransparentLabelDirectWriteTextLayout, color As Color)
			Draw(graphics, bounds, layout, color, Color.Transparent, Point.Empty, Color.Transparent, 0.0F)
		End Sub

		''' <summary>Zeichnet ein Layout einschließlich der optionalen Effektpässe.</summary>
		''' <param name="graphics">Die Zieloberfläche.</param>
		''' <param name="bounds">Die Zielrechtecke in Pixeln.</param>
		''' <param name="layout">Das zuvor formatierte DirectWrite-Layout.</param>
		''' <param name="color">Die Standardfarbe des Texts.</param>
		''' <param name="shadowColor">Die Schattenfarbe oder transparent.</param>
		''' <param name="shadowOffset">Der Schattenversatz.</param>
		''' <param name="outlineColor">Die Outlinefarbe oder transparent.</param>
		''' <param name="outlineWidth">Die Outlinebreite.</param>
		Friend Shared Sub Draw(graphics As Graphics, bounds As Rectangle, layout As TransparentLabelDirectWriteTextLayout, color As Color, shadowColor As Color, shadowOffset As Point, outlineColor As Color, outlineWidth As Single)
			ArgumentNullException.ThrowIfNull(graphics)
			ArgumentNullException.ThrowIfNull(layout)
			If bounds.Width <= 0 OrElse bounds.Height <= 0 Then Return
			If color.A = 0 AndAlso layout.ColorRanges.Count = 0 Then Return

			' Die Zwischenfläche hält Direct2D- und GDI+-Clipping voneinander getrennt.
			Using bitmap As New Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppPArgb)
				bitmap.SetResolution(graphics.DpiX, graphics.DpiY)
				Using surface As Graphics = Graphics.FromImage(bitmap)
					surface.Clear(Color.Transparent)
					Dim dc As IntPtr = surface.GetHdc()
					Try
						If shadowColor.A > 0 Then DrawToDeviceContext(dc, bounds.Size, graphics.DpiX, graphics.DpiY, layout, shadowColor, shadowOffset)
						If outlineColor.A > 0 AndAlso outlineWidth > 0 Then
							Dim radius As Int32 = CInt(Math.Ceiling(outlineWidth))
							For y As Int32 = -radius To radius
								For x As Int32 = -radius To radius
									If x <> 0 OrElse y <> 0 Then DrawToDeviceContext(dc, bounds.Size, graphics.DpiX, graphics.DpiY, layout, outlineColor, New Point(x, y))
								Next
							Next
						End If
						DrawToDeviceContext(dc, bounds.Size, graphics.DpiX, graphics.DpiY, layout, color, Point.Empty)
					Finally
						surface.ReleaseHdc(dc)
					End Try
				End Using
				graphics.DrawImage(bitmap, bounds, New Rectangle(Point.Empty, bounds.Size), GraphicsUnit.Pixel)
			End Using
		End Sub

		''' <summary>Zeichnet das Layout in den bereitgestellten GDI-Gerätekontext.</summary>
		''' <param name="dc">Der temporäre GDI-Gerätekontext.</param>
		''' <param name="size">Größe der temporären Fläche in Pixeln.</param>
		''' <param name="dpiX">Horizontale Auflösung des Ziels.</param>
		''' <param name="dpiY">Vertikale Auflösung des Ziels.</param>
		''' <param name="layout">Das zu zeichnende Textlayout.</param>
		''' <param name="color">Die Standardfarbe des Texts.</param>
		Private Shared Sub DrawToDeviceContext(dc As IntPtr, size As Size, dpiX As Single, dpiY As Single, layout As TransparentLabelDirectWriteTextLayout, color As Color, offset As Point)
            Dim factory As TransparentLabelSafeDirect2DHandle = Nothing
            Dim target As TransparentLabelSafeDirect2DHandle = Nothing
            Dim brush As TransparentLabelSafeDirect2DHandle = Nothing
            Try
                Dim interfaceId As Guid = _factoryInterfaceId
                Marshal.ThrowExceptionForHR(D2D1CreateFactory(0, interfaceId, IntPtr.Zero, factory))
                Dim properties As New TransparentLabelRenderTargetProperties With {
                    .PixelFormat = New TransparentLabelNativePixelFormat With {.Format = 87, .AlphaMode = 1},
                    .DpiX = dpiX,
                    .DpiY = dpiY
                }
                Dim createTarget As TransparentLabelCreateDCRenderTargetDelegate = TransparentLabelDirectWriteTextLayout.GetMethod(Of TransparentLabelCreateDCRenderTargetDelegate)(factory, 16)
                Marshal.ThrowExceptionForHR(createTarget(factory, properties, target))
                Dim nativeBounds As New TransparentLabelNativeRectangle With {.Right = size.Width, .Bottom = size.Height}
                Dim bind As TransparentLabelBindDCDelegate = TransparentLabelDirectWriteTextLayout.GetMethod(Of TransparentLabelBindDCDelegate)(target, 57)
                Marshal.ThrowExceptionForHR(bind(target, dc, nativeBounds))
                Dim nativeColor As New TransparentLabelNativeColor With {.Red = color.R / 255.0F, .Green = color.G / 255.0F, .Blue = color.B / 255.0F, .Alpha = color.A / 255.0F}
                Dim createBrush As TransparentLabelCreateSolidColorBrushDelegate = TransparentLabelDirectWriteTextLayout.GetMethod(Of TransparentLabelCreateSolidColorBrushDelegate)(target, 8)
                Marshal.ThrowExceptionForHR(createBrush(target, nativeColor, IntPtr.Zero, brush))
                Dim drawingFailure As ExceptionDispatchInfo = Nothing
                Dim cleanupFailure As Exception = Nothing
                Try
                    ' Zeicheneffekte halten die zielgebundenen Pinsel bis zum Entfernen am Layout fest.
                    For Each colorRange As TransparentLabelColorRange In layout.ColorRanges
                        If colorRange.Color.IsEmpty Then
                            layout.SetDrawingEffect(colorRange.Start, colorRange.Length, IntPtr.Zero)
                        Else
                            Dim rangeColor As Color = colorRange.Color
                            Dim rangeNativeColor As New TransparentLabelNativeColor With {.Red = rangeColor.R / 255.0F, .Green = rangeColor.G / 255.0F, .Blue = rangeColor.B / 255.0F, .Alpha = rangeColor.A / 255.0F}
                            Dim rangeBrush As TransparentLabelSafeDirect2DHandle = Nothing
                            Try
                                Marshal.ThrowExceptionForHR(createBrush(target, rangeNativeColor, IntPtr.Zero, rangeBrush))
                                Dim added As Boolean = False
                                Try
                                    rangeBrush.DangerousAddRef(added)
                                    layout.SetDrawingEffect(colorRange.Start, colorRange.Length, rangeBrush.DangerousGetHandle())
                                Finally
                                    If added Then rangeBrush.DangerousRelease()
                                End Try
                            Finally
                                If rangeBrush IsNot Nothing Then rangeBrush.Dispose()
                            End Try
                        End If
                    Next
                    Dim setAntialias As TransparentLabelSetTextAntialiasModeDelegate = TransparentLabelDirectWriteTextLayout.GetMethod(Of TransparentLabelSetTextAntialiasModeDelegate)(target, 34)
                    setAntialias(target, 2)
                    Dim beginDraw As TransparentLabelBeginDrawDelegate = TransparentLabelDirectWriteTextLayout.GetMethod(Of TransparentLabelBeginDrawDelegate)(target, 48)
                    Dim drawLayout As TransparentLabelDrawTextLayoutDelegate = TransparentLabelDirectWriteTextLayout.GetMethod(Of TransparentLabelDrawTextLayoutDelegate)(target, 28)
                    Dim endDraw As TransparentLabelEndDrawDelegate = TransparentLabelDirectWriteTextLayout.GetMethod(Of TransparentLabelEndDrawDelegate)(target, 49)
                    beginDraw(target)
                    Try
                        drawLayout(target, New TransparentLabelNativePoint With {.X = offset.X, .Y = offset.Y}, layout.NativeHandle, brush, 2)
                    Finally
                        Marshal.ThrowExceptionForHR(endDraw(target, IntPtr.Zero, IntPtr.Zero))
					End Try
				Catch ex As Exception
					drawingFailure = ExceptionDispatchInfo.Capture(ex)
				Finally
					Try
						For Each colorRange As TransparentLabelColorRange In layout.ColorRanges
							layout.SetDrawingEffect(colorRange.Start, colorRange.Length, IntPtr.Zero)
						Next
					Catch ex As Exception
						' Ein Layout mit möglicherweise veralteten Zeichenziel-Pinseln darf nicht wiederverwendet werden.
						layout.Dispose()
						cleanupFailure = ex
					End Try
				End Try
				If drawingFailure IsNot Nothing AndAlso cleanupFailure IsNot Nothing Then Throw New AggregateException(drawingFailure.SourceException, cleanupFailure)
				If cleanupFailure IsNot Nothing Then ExceptionDispatchInfo.Capture(cleanupFailure).Throw()
				If drawingFailure IsNot Nothing Then drawingFailure.Throw()
			Finally
				If brush IsNot Nothing Then brush.Dispose()
                If target IsNot Nothing Then target.Dispose()
                If factory IsNot Nothing Then factory.Dispose()
            End Try
        End Sub

        ''' <summary>Erstellt eine native Direct2D-Factory.</summary>
        ''' <param name="factoryType">Threading-Modell der Factory.</param>
        ''' <param name="interfaceId">Kennung der angeforderten Factory-Schnittstelle.</param>
        ''' <param name="options">Optionale Factory-Einstellungen.</param>
        ''' <param name="factory">Empfängt die freizugebende Factory.</param>
        ''' <returns>Das native HRESULT.</returns>
        <DllImport("d2d1.dll", ExactSpelling:=True)>
        Private Shared Function D2D1CreateFactory(factoryType As Int32, ByRef interfaceId As Guid, options As IntPtr, <Out> ByRef factory As TransparentLabelSafeDirect2DHandle) As Int32
        End Function

    End Class

End Namespace
