' --------------------------------------------------------------------------------------------------------
' Datei: FormShape.vb
' Author: Andreas Sauer
' Datum: 09.09.2026
' --------------------------------------------------------------------------------------------------------

Imports System.ComponentModel

Imports SchlumpfSoft.ControlsNET

Public Class FormShape

	' Einträge für Auswahlbox der Formen
	Private Shared ReadOnly ShapeModeStrings() As String = New String() _
		{"horizontale Linie", "vertikale Linie", "diagonale Linie", "Rechteck", "gefülltes Rechteck", "Elipse", "gefüllte Elipse",
		"Polygon", "gefülltes Polygon", "abgerundetes Rechteck", "gefülltes abgerundetes Rechteck", "Pfeil", "gefüllter Pfeil", "Stern", "gefüllter Stern"}

	' Einträge für Auswahlbox der Linienführung diagonale Linie
	Private Shared ReadOnly DiagonalLineModeStrings() As String = New String() _
		{"oben links nach unten rechts", "unten links nach oben rechts"}

	' Einträge für Auswahlbox der Pfeilrichtung
	Private Shared ReadOnly ArrowDirectionStrings() As String = New String() _
		{"nach oben", "nach rechts", "nach unten", "nach links"}

	' Einträge für Auswahlbox Linienart
	Private Shared ReadOnly LineStyleStrings() As String = New String() _
		{"durchgezogen", "gestrichelt", "gepunktet", "Strich-Punkt", "Strich-Punkt-Punkt"}

	' Einträge für Auswahlbox Füllmodus
	Private Shared ReadOnly FillModeStrings() As String = New String() _
		{"Vollton", "Linearer Gradient", "Radialer Gradient"}

	Public Sub New()
		Me.InitializeComponent()
		Me.InitializeComboBoxes()
		Me.InitializeShapeControl()
	End Sub

	''' <summary>
	''' Standardauswahl für die ComboBoxen festlegen.
	''' </summary>
	Private Sub InitializeComboBoxes()
		Me.ComboBox_ShapeMode.Items.AddRange(ShapeModeStrings)
		Me.ComboBox_ShapeMode.SelectedIndex = 0
		Me.ComboBox_DiagonalLineMode.Items.AddRange(DiagonalLineModeStrings)
		Me.ComboBox_DiagonalLineMode.SelectedIndex = 0
		Me.ComboBox_ArrowDirection.Items.AddRange(ArrowDirectionStrings)
		Me.ComboBox_ArrowDirection.SelectedIndex = 0
		Me.ComboBox_DashStyle.Items.AddRange(LineStyleStrings)
		Me.ComboBox_DashStyle.SelectedIndex = 0
		Me.ComboBox_FillMode.Items.AddRange(FillModeStrings)
		Me.ComboBox_FillMode.SelectedIndex = 0
	End Sub

	''' <summary>
	''' Anfangswerte aus den Steuerelementen in das Shape-Control übernehmen.
	''' </summary>
	Private Sub InitializeShapeControl()
		Me.LoadSettings
		Me.Shape.ShapeModus = CType(Me.ComboBox_ShapeMode.SelectedIndex, ShapeControl.ShapeModes)
		Me.Shape.DiagonalLineModus = CType(Me.ComboBox_DiagonalLineMode.SelectedIndex, ShapeControl.DiagonalLineModes)
		Me.Shape.ArrowDirection = CType(Me.ComboBox_ArrowDirection.SelectedIndex, ShapeControl.ArrowDirections)
		Me.Shape.FillMode = CType(Me.ComboBox_FillMode.SelectedIndex, ShapeControl.FillModes)
	End Sub

	''' <summary>
	''' gesicherte Einstellungen laden und in die Steuerelemente übernehmen.
	''' </summary>
	Private Sub LoadSettings()
		Me.Shape.LineColor = My.Settings.Shape_LineColor ' Linienfarbe
		Me.Shape.LineWidth = My.Settings.Shape_LineWidth ' Linienstärke
		Me.NumericUpDown_LineWidth.Value = My.Settings.Shape_LineWidth
		Me.Shape.FillColor = My.Settings.Shape_FillColor ' Füllfarbe
		Me.Shape.PolygonPointCount = My.Settings.Shape_PolygonPointCount ' Eckenzahl Polygon
		Me.NumericUpDown_PolygonPointCount.Value = My.Settings.Shape_PolygonPointCount
		Me.Shape.CornerRadius = My.Settings.Shape_CornerRadius ' Eckradius abgerundetes Rechteck
		Me.NumericUpDown_CornerRadius.Value = My.Settings.Shape_CornerRadius
		Me.Shape.StarPointCount = My.Settings.Shape_StarPointCount ' Zackenanzahl des Sterns
		Me.NumericUpDown_StarPointCount.Value = My.Settings.Shape_StarPointCount
		Me.Shape.StarInnerRadiusRatio = My.Settings.Shape_StarInnerRadiusRatio / 10 ' Verhältnis innerer/äusserer Radius des Sterns
		Me.NumericUpDown_StarInnerRadiusRatio.Value = My.Settings.Shape_StarInnerRadiusRatio
		Me.Shape.ArrowHeadRatio = My.Settings.Shape_ArrowHeadRatio / 100 ' Verhältnis Pfeilspitze zur Pfeillänge
		Me.NumericUpDown_ArrowHeadRatio.Value = My.Settings.Shape_ArrowHeadRatio
	End Sub

	''' <summary>
	''' Reagiert auf Änderungen des Shape-Modus und aktiviert abhängig vom Modus zusätzliche Eingabesteuerelemente.
	''' </summary>
	''' <param name="sender">Die auslösende <see cref="ComboBox"/>.</param>
	''' <param name="e">Ereignisdaten der Auswahländerung.</param>
	Private Sub ComboBox_ShapeMode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles _
		ComboBox_ShapeMode.SelectedIndexChanged

		' Zusatzoptionen standardmäßig deaktivieren und nur bei Bedarf einschalten.
		Me.ComboBox_DiagonalLineMode.Enabled = False
		Me.Button_FillColor.Enabled = False
		Me.NumericUpDown_PolygonPointCount.Enabled = False
		Me.NumericUpDown_CornerRadius.Enabled = False
		Me.NumericUpDown_StarPointCount.Enabled = False
		Me.NumericUpDown_StarInnerRadiusRatio.Enabled = False
		Me.ComboBox_ArrowDirection.Enabled = False
		Me.NumericUpDown_ArrowHeadRatio.Enabled = False
		Me.ComboBox_FillMode.Enabled = False

		Dim selindex As Int32 = CType(sender, ComboBox).SelectedIndex
		' Ausgewählten Index auf den zugehörigen Shape-Modus abbilden.
		Select Case selindex

			Case 0 ' horizontale Linie
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.HorizontalLine

			Case 1 ' vertikale Linie 
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.VerticalLine

			Case 2 ' diagonale Linie
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.DiagonalLine
				Me.ComboBox_DiagonalLineMode.Enabled = True

			Case 3 ' Rechteck
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.Rectangle

			Case 4 ' gefülltes Rechteck
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.FilledRectangle
				Me.Button_FillColor.Enabled = True
				Me.ComboBox_FillMode.Enabled = True

			Case 5 ' Ellipse
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.Ellipse

			Case 6 ' gefüllte Ellipse
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.FilledEllipse
				Me.Button_FillColor.Enabled = True
				Me.ComboBox_FillMode.Enabled = True

			Case 7 ' Polygon
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.Polygon
				Me.NumericUpDown_PolygonPointCount.Value = Me.Shape.PolygonPointCount
				Me.NumericUpDown_PolygonPointCount.Enabled = True

			Case 8 ' gefülltes Polygon
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.FilledPolygon
				Me.Button_FillColor.Enabled = True
				Me.NumericUpDown_PolygonPointCount.Value = Me.Shape.PolygonPointCount
				Me.NumericUpDown_PolygonPointCount.Enabled = True
				Me.ComboBox_FillMode.Enabled = True

			Case 9 ' abgerundetes Rechteck
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.RoundedRectangle
				Me.NumericUpDown_CornerRadius.Value = Me.Shape.CornerRadius
				Me.NumericUpDown_CornerRadius.Enabled = True

			Case 10 ' gefülltes abgerundetes Rechteck
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.FilledRoundedRectangle
				Me.Button_FillColor.Enabled = True
				Me.NumericUpDown_CornerRadius.Value = Me.Shape.CornerRadius
				Me.NumericUpDown_CornerRadius.Enabled = True
				Me.ComboBox_FillMode.Enabled = True

			Case 11 ' Pfeil
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.Arrow
				Me.ComboBox_ArrowDirection.Enabled = True
				Me.NumericUpDown_ArrowHeadRatio.Value = Me.Shape.ArrowHeadRatio * 100
				Me.NumericUpDown_ArrowHeadRatio.Enabled = True

			Case 12 ' gefüllter Pfeil
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.FilledArrow
				Me.Button_FillColor.Enabled = True
				Me.ComboBox_ArrowDirection.Enabled = True
				Me.NumericUpDown_ArrowHeadRatio.Value = Me.Shape.ArrowHeadRatio * 100
				Me.NumericUpDown_ArrowHeadRatio.Enabled = True
				Me.ComboBox_FillMode.Enabled = True

			Case 13 ' Stern
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.Star
				Me.NumericUpDown_StarPointCount.Value = Me.Shape.StarPointCount
				Me.NumericUpDown_StarPointCount.Enabled = True
				Me.NumericUpDown_StarInnerRadiusRatio.Value = Me.Shape.StarInnerRadiusRatio * 10
				Me.NumericUpDown_StarInnerRadiusRatio.Enabled = True

			Case 14 ' gefüllter Stern
				Me.Shape.ShapeModus = ShapeControl.ShapeModes.FilledStar
				Me.Button_FillColor.Enabled = True
				Me.NumericUpDown_StarPointCount.Value = Me.Shape.StarPointCount
				Me.NumericUpDown_StarPointCount.Enabled = True
				Me.NumericUpDown_StarInnerRadiusRatio.Value = Me.Shape.StarInnerRadiusRatio * 10
				Me.NumericUpDown_StarInnerRadiusRatio.Enabled = True
				Me.ComboBox_FillMode.Enabled = True

		End Select

	End Sub

	''' <summary>
	''' Reagiert auf Änderungen des Diagonal-Line-Modus und setzt die gewünschte Linienrichtung.
	''' </summary>
	''' <param name="sender">Die auslösende <see cref="ComboBox"/>.</param>
	''' <param name="e">Ereignisdaten der Auswahländerung.</param>
	Private Sub ComboBox_DiagonalLineMode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles _
		ComboBox_DiagonalLineMode.SelectedIndexChanged

		Dim selindex As Int32 = CType(sender, ComboBox).SelectedIndex
		' Gewählte Richtung für die diagonale Linie übernehmen.
		Select Case selindex

			Case 0 ' links oben nach rechts unten
				Me.Shape.DiagonalLineModus = ShapeControl.DiagonalLineModes.TopLeftToBottomRight

			Case 1 ' links unten nach rechts oben
				Me.Shape.DiagonalLineModus = ShapeControl.DiagonalLineModes.BottomLeftToTopRight

		End Select

	End Sub

	''' <summary>
	''' Reagiert auf Änderungen der Pfeilrichtung und setzt die gewünschte Richtung für den Pfeil.
	''' </summary>
	''' <param name="sender">Die auslösende <see cref="ComboBox"/>.</param>
	''' <param name="e">Ereignisdaten der Auswahländerung.</param>
	Private Sub ComboBox_ArrowDirection_SelectedIndexChanged(sender As Object, e As EventArgs) Handles _
		ComboBox_ArrowDirection.SelectedIndexChanged

		Dim selindex As Int32 = CType(sender, ComboBox).SelectedIndex
		' gewählte Richtung für den pfeil übernehmen
		Select Case selindex

			Case 0 ' nach oben
				Me.Shape.ArrowDirection = ShapeControl.ArrowDirections.Up

			Case 1 ' nach rechts
				Me.Shape.ArrowDirection = ShapeControl.ArrowDirections.Right

			Case 2 ' nach unten
				Me.Shape.ArrowDirection = ShapeControl.ArrowDirections.Down

			Case 3 ' nach links
				Me.Shape.ArrowDirection = ShapeControl.ArrowDirections.Left

		End Select
	End Sub


	''' <summary>
	''' Reagiert auf Änderungen der Linienart und setzt die gewünschte Linienart.
	''' </summary>
	''' <param name="sender">Die auslösende <see cref="ComboBox"/>.</param>
	''' <param name="e">Ereignisdaten der Auswahländerung.</param>
	Private Sub ComboBox_DashStyle_SelectedIndexChanged(sender As Object, e As EventArgs) Handles _
		ComboBox_DashStyle.SelectedIndexChanged

		Dim selindex As Int32 = CType(sender, ComboBox).SelectedIndex
		' Gewählte Linienart übernehmen
		Select Case selindex
			Case 0 ' durchgezogen
				Me.Shape.DashStyle = Drawing2D.DashStyle.Solid

			Case 1 ' gestrichelt
				Me.Shape.DashStyle = Drawing2D.DashStyle.Dash

			Case 2 ' gepunktet
				Me.Shape.DashStyle = Drawing2D.DashStyle.Dot

			Case 3 ' Strich-Punkt
				Me.Shape.DashStyle = Drawing2D.DashStyle.DashDot

			Case 4 ' Strich-Punkt-Punkt
				Me.Shape.DashStyle = Drawing2D.DashStyle.DashDotDot

		End Select

	End Sub

	''' <summary>
	''' Reagiert auf Änderungen des Füllmodus und setzt den gewünschten Füllmodus.
	''' </summary>
	''' <param name="sender">Die auslösende <see cref="ComboBox"/>.</param>
	''' <param name="e">Ereignisdaten der Auswahländerung.</param>
	Private Sub ComboBox_FillMode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles _
		ComboBox_FillMode.SelectedIndexChanged

		' Zusatzoptionen standardmäßig deaktivieren und nur bei Bedarf einschalten.
		Me.Button_GradientColor.Enabled = False
		Me.Button_TransparentGradientColor.Enabled = False
		Me.NumericUpDown_GradientAngle.Enabled = False
		Me.NumericUpDown_GradientRadius.Enabled = False
		Me.NumericUpDown_GradientCenter.Enabled = False

		Dim selindex As Int32 = CType(sender, ComboBox).SelectedIndex
		' Gewählten Füllmodus übernehmen
		Select Case selindex

			Case 0 ' Vollton
				Me.Shape.FillMode = ShapeControl.FillModes.Solid

			Case 1 ' Linearer Gradient
				Me.Shape.FillMode = ShapeControl.FillModes.LinearGradient
				Me.Button_GradientColor.Enabled = True
				Me.Button_TransparentGradientColor.Enabled = True
				Me.NumericUpDown_GradientAngle.Enabled = True

			Case 2 ' Radialer Gradient
				Me.Shape.FillMode = ShapeControl.FillModes.RadialGradient
				Me.Button_GradientColor.Enabled = True
				Me.Button_TransparentGradientColor.Enabled = True
				Me.NumericUpDown_GradientRadius.Enabled = True
				Me.NumericUpDown_GradientCenter.Enabled = True

		End Select

	End Sub

	''' <summary>
	''' Reagiert auf Änderungen der Werte der NumericUpDown-Steuerelemente und setzt die entsprechenden Eigenschaften der FormShape.
	''' </summary>
	''' <param name="sender">Das auslösende <see cref="System.Windows.Forms.NumericUpDown"/>-Steuerelement.</param>
	''' <param name="e">Ereignisdaten der Wertänderung.</param>
	Private Sub NumericUpDown_LineWidth_ValueChanged(sender As Object, e As EventArgs) Handles _
		NumericUpDown_LineWidth.ValueChanged,
		NumericUpDown_PolygonPointCount.ValueChanged,
		NumericUpDown_CornerRadius.ValueChanged,
		NumericUpDown_StarPointCount.ValueChanged,
		NumericUpDown_StarInnerRadiusRatio.ValueChanged,
		NumericUpDown_ArrowHeadRatio.ValueChanged,
		NumericUpDown_GradientAngle.ValueChanged,
		NumericUpDown_GradientRadius.ValueChanged,
		NumericUpDown_GradientCenter.ValueChanged

		Dim value = CType(sender, NumericUpDown).Value
		Select Case True

			Case sender Is Me.NumericUpDown_LineWidth ' Linienstärke
				Me.Shape.LineWidth = value

			Case sender Is Me.NumericUpDown_PolygonPointCount  'Eckenzahl Polygon
				Me.Shape.PolygonPointCount = value

			Case sender Is Me.NumericUpDown_CornerRadius ' Eckradius abgerundetes Rechteck
				Me.Shape.CornerRadius = value

			Case sender Is Me.NumericUpDown_StarPointCount ' Zackenanzahl des Sterns
				Me.Shape.StarPointCount = value

			Case sender Is Me.NumericUpDown_StarInnerRadiusRatio ' Verhältnis innerer/äusserer Radius des Sterns
				Me.Shape.StarInnerRadiusRatio = value / 10

			Case sender Is Me.NumericUpDown_ArrowHeadRatio ' Verhältnis Pfeilspitze zur Pfeillänge
				Me.Shape.ArrowHeadRatio = value / 100

			Case sender Is Me.NumericUpDown_GradientAngle ' Winkel des Farbverlaufs
				Me.Shape.GradientAngle = value / 10

			Case sender Is Me.NumericUpDown_GradientRadius ' Radius des Farbverlaufs
				Me.Shape.GradientRadius = value

			Case sender Is Me.NumericUpDown_GradientCenter ' Mittelpunkt des Farbverlaufs
				Me.Shape.GradientCenter = New PointF(value / 100, value / 100)

		End Select

	End Sub

	''' <summary>
	''' Öffnet den Farbdialog zur Auswahl der Linienfarbe und übernimmt die Auswahl bei Bestätigung.
	''' </summary>
	''' <param name="sender">Das auslösende Schaltflächen-Steuerelement.</param>
	''' <param name="e">Ereignisdaten des Klicks.</param>
	Private Sub Button_LineColor_Click(sender As Object, e As EventArgs) Handles Button_LineColor.Click

		' Aktuelle Linienfarbe vorbelegen, damit der Dialog den Ist-Zustand zeigt.
		Me.ColorDialog.Color = Me.Shape.LineColor

		Dim result As DialogResult = Me.ColorDialog.ShowDialog(Me)
		' Nur bestätigte Auswahl übernehmen.
		If result = DialogResult.OK Then
			Me.Shape.LineColor = Me.ColorDialog.Color
		End If

	End Sub

	''' <summary>
	''' Öffnet den Farbdialog zur Auswahl der Füllfarbe und übernimmt die Auswahl bei Bestätigung.
	''' </summary>
	''' <param name="sender">Das auslösende Schaltflächen-Steuerelement.</param>
	''' <param name="e">Ereignisdaten des Klicks.</param>
	Private Sub Button_FillColor_Click(sender As Object, e As EventArgs) Handles Button_FillColor.Click

		' Aktuelle Füllfarbe vorbelegen, damit der Dialog den Ist-Zustand zeigt.
		Me.ColorDialog.Color = Me.Shape.FillColor

		Dim result As DialogResult = Me.ColorDialog.ShowDialog(Me)
		' Nur bestätigte Auswahl übernehmen.
		If result = DialogResult.OK Then
			Me.Shape.FillColor = Me.ColorDialog.Color
		End If

	End Sub

	''' <summary>
	''' Öffnet den Farbdialog zur Auswahl der zweiten Farbe für den Farbverlauf und übernimmt die Auswahl bei Bestätigung.
	''' </summary>
	''' <param name="sender">Das auslösende Schaltflächen-Steuerelement.</param>
	''' <param name="e">Ereignisdaten des Klicks.</param>
	Private Sub Button_GradientColor_Click(sender As Object, e As EventArgs) Handles Button_GradientColor.Click

		' Aktuelle zweite Farbe vorbelegen, damit der Dialog den Ist-Zustand zeigt.
		Me.ColorDialog.Color = Me.Shape.GradientColor

		Dim result As DialogResult = Me.ColorDialog.ShowDialog(Me)
		' Nur bestätigte Auswahl übernehmen.
		If result = DialogResult.OK Then
			Me.Shape.GradientColor = Me.ColorDialog.Color
		End If

	End Sub

	''' <summary>
	''' Setzt die zweite Farbe auf Transparent .
	''' </summary>
	''' <param name="sender">Das auslösende Schaltflächen-Steuerelement.</param>
	''' <param name="e">Ereignisdaten des Klicks.</param>
	Private Sub Button_TransparentGradientColor_Click(sender As Object, e As EventArgs) Handles _
		Button_TransparentGradientColor.Click

		Me.Shape.GradientColor = Color.Transparent

	End Sub

	Protected Overrides Sub OnClosing(e As CancelEventArgs)
		' Einstellungen sichern
		My.Settings.Shape_LineColor = Me.Shape.LineColor ' Linienfarbe
		My.Settings.Shape_LineWidth = Me.Shape.LineWidth ' Linienstärke
		My.Settings.Shape_FillColor = Me.Shape.FillColor ' Füllfarbe
		My.Settings.Save()
	End Sub

End Class