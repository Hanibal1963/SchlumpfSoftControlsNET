<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormShape
    Inherits System.Windows.Forms.Form

    'Das Formular überschreibt den Löschvorgang, um die Komponentenliste zu bereinigen.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Wird vom Windows Form-Designer benötigt.
    Private components As System.ComponentModel.IContainer

	'Hinweis: Die folgende Prozedur ist für den Windows Form-Designer erforderlich.
	'Das Bearbeiten ist mit dem Windows Form-Designer möglich.  
	'Das Bearbeiten mit dem Code-Editor ist nicht möglich.
	<System.Diagnostics.DebuggerStepThrough()>
	Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormShape))
		Me.PictureBox = New PictureBox()
		Me.ComboBox_ShapeMode = New ComboBox()
		Me.Label_ShapeMode = New Label()
		Me.GroupBox_Options = New GroupBox()
		Me.NumericUpDown_GradientRadius = New NumericUpDown()
		Me.Label_GradientRadius = New Label()
		Me.NumericUpDown_GradientAngle = New NumericUpDown()
		Me.Label_GradientAngle = New Label()
		Me.Button_TransparentGradientColor = New Button()
		Me.Label1 = New Label()
		Me.Button_GradientColor = New Button()
		Me.ComboBox_FillMode = New ComboBox()
		Me.Label_FillMode = New Label()
		Me.ComboBox_DashStyle = New ComboBox()
		Me.Label_DashStyle = New Label()
		Me.NumericUpDown_ArrowHeadRatio = New NumericUpDown()
		Me.Label_ArrowHeadRatio = New Label()
		Me.ComboBox_ArrowDirection = New ComboBox()
		Me.Label_ArrowDirection = New Label()
		Me.NumericUpDown_StarInnerRadiusRatio = New NumericUpDown()
		Me.Label_StarInnerRadiusRatio = New Label()
		Me.NumericUpDown_StarPointCount = New NumericUpDown()
		Me.Label_StarPointCount = New Label()
		Me.NumericUpDown_CornerRadius = New NumericUpDown()
		Me.Label_CornerRadius = New Label()
		Me.NumericUpDown_PolygonPointCount = New NumericUpDown()
		Me.Label_PolygonPointCount = New Label()
		Me.Button_FillColor = New Button()
		Me.Button_LineColor = New Button()
		Me.Label_LineWidth = New Label()
		Me.NumericUpDown_LineWidth = New NumericUpDown()
		Me.Label_DiagonalLineMode = New Label()
		Me.ComboBox_DiagonalLineMode = New ComboBox()
		Me.Shape = New Shape()
		Me.ColorDialog = New ColorDialog()
		Me.Label_GradientCenter = New Label()
		Me.NumericUpDown_GradientCenter = New NumericUpDown()
		CType(Me.PictureBox, ComponentModel.ISupportInitialize).BeginInit()
		Me.GroupBox_Options.SuspendLayout()
		CType(Me.NumericUpDown_GradientRadius, ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.NumericUpDown_GradientAngle, ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.NumericUpDown_ArrowHeadRatio, ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.NumericUpDown_StarInnerRadiusRatio, ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.NumericUpDown_StarPointCount, ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.NumericUpDown_CornerRadius, ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.NumericUpDown_PolygonPointCount, ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.NumericUpDown_LineWidth, ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.NumericUpDown_GradientCenter, ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		' 
		' PictureBox
		' 
		Me.PictureBox.Image = My.Resources.Resources.PapaSchlumpf1
		Me.PictureBox.Location = New Point(27, 37)
		Me.PictureBox.Margin = New Padding(4, 3, 4, 3)
		Me.PictureBox.Name = "PictureBox"
		Me.PictureBox.Size = New Size(158, 156)
		Me.PictureBox.SizeMode = PictureBoxSizeMode.StretchImage
		Me.PictureBox.TabIndex = 1
		Me.PictureBox.TabStop = False
		' 
		' ComboBox_ShapeMode
		' 
		Me.ComboBox_ShapeMode.FormattingEnabled = True
		Me.ComboBox_ShapeMode.Location = New Point(105, 27)
		Me.ComboBox_ShapeMode.Margin = New Padding(4, 3, 4, 3)
		Me.ComboBox_ShapeMode.Name = "ComboBox_ShapeMode"
		Me.ComboBox_ShapeMode.Size = New Size(270, 23)
		Me.ComboBox_ShapeMode.TabIndex = 2
		' 
		' Label_ShapeMode
		' 
		Me.Label_ShapeMode.AutoSize = True
		Me.Label_ShapeMode.Location = New Point(19, 30)
		Me.Label_ShapeMode.Margin = New Padding(4, 0, 4, 0)
		Me.Label_ShapeMode.Name = "Label_ShapeMode"
		Me.Label_ShapeMode.Size = New Size(47, 15)
		Me.Label_ShapeMode.TabIndex = 3
		Me.Label_ShapeMode.Text = "Modus:"
		' 
		' GroupBox_Options
		' 
		Me.GroupBox_Options.Controls.Add(Me.NumericUpDown_GradientCenter)
		Me.GroupBox_Options.Controls.Add(Me.Label_GradientCenter)
		Me.GroupBox_Options.Controls.Add(Me.NumericUpDown_GradientRadius)
		Me.GroupBox_Options.Controls.Add(Me.Label_GradientRadius)
		Me.GroupBox_Options.Controls.Add(Me.NumericUpDown_GradientAngle)
		Me.GroupBox_Options.Controls.Add(Me.Label_GradientAngle)
		Me.GroupBox_Options.Controls.Add(Me.Button_TransparentGradientColor)
		Me.GroupBox_Options.Controls.Add(Me.Label1)
		Me.GroupBox_Options.Controls.Add(Me.Button_GradientColor)
		Me.GroupBox_Options.Controls.Add(Me.ComboBox_FillMode)
		Me.GroupBox_Options.Controls.Add(Me.Label_FillMode)
		Me.GroupBox_Options.Controls.Add(Me.ComboBox_DashStyle)
		Me.GroupBox_Options.Controls.Add(Me.Label_DashStyle)
		Me.GroupBox_Options.Controls.Add(Me.NumericUpDown_ArrowHeadRatio)
		Me.GroupBox_Options.Controls.Add(Me.Label_ArrowHeadRatio)
		Me.GroupBox_Options.Controls.Add(Me.ComboBox_ArrowDirection)
		Me.GroupBox_Options.Controls.Add(Me.Label_ArrowDirection)
		Me.GroupBox_Options.Controls.Add(Me.NumericUpDown_StarInnerRadiusRatio)
		Me.GroupBox_Options.Controls.Add(Me.Label_StarInnerRadiusRatio)
		Me.GroupBox_Options.Controls.Add(Me.NumericUpDown_StarPointCount)
		Me.GroupBox_Options.Controls.Add(Me.Label_StarPointCount)
		Me.GroupBox_Options.Controls.Add(Me.NumericUpDown_CornerRadius)
		Me.GroupBox_Options.Controls.Add(Me.Label_CornerRadius)
		Me.GroupBox_Options.Controls.Add(Me.NumericUpDown_PolygonPointCount)
		Me.GroupBox_Options.Controls.Add(Me.Label_PolygonPointCount)
		Me.GroupBox_Options.Controls.Add(Me.Button_FillColor)
		Me.GroupBox_Options.Controls.Add(Me.Button_LineColor)
		Me.GroupBox_Options.Controls.Add(Me.Label_LineWidth)
		Me.GroupBox_Options.Controls.Add(Me.NumericUpDown_LineWidth)
		Me.GroupBox_Options.Controls.Add(Me.Label_DiagonalLineMode)
		Me.GroupBox_Options.Controls.Add(Me.ComboBox_DiagonalLineMode)
		Me.GroupBox_Options.Controls.Add(Me.ComboBox_ShapeMode)
		Me.GroupBox_Options.Controls.Add(Me.Label_ShapeMode)
		Me.GroupBox_Options.Location = New Point(235, 27)
		Me.GroupBox_Options.Margin = New Padding(4, 3, 4, 3)
		Me.GroupBox_Options.Name = "GroupBox_Options"
		Me.GroupBox_Options.Padding = New Padding(4, 3, 4, 3)
		Me.GroupBox_Options.Size = New Size(391, 554)
		Me.GroupBox_Options.TabIndex = 4
		Me.GroupBox_Options.TabStop = False
		Me.GroupBox_Options.Text = "Optionen"
		' 
		' NumericUpDown_GradientRadius
		' 
		Me.NumericUpDown_GradientRadius.Location = New Point(313, 203)
		Me.NumericUpDown_GradientRadius.Margin = New Padding(4, 3, 4, 3)
		Me.NumericUpDown_GradientRadius.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
		Me.NumericUpDown_GradientRadius.Name = "NumericUpDown_GradientRadius"
		Me.NumericUpDown_GradientRadius.Size = New Size(62, 23)
		Me.NumericUpDown_GradientRadius.TabIndex = 32
		Me.NumericUpDown_GradientRadius.Value = New Decimal(New Integer() {50, 0, 0, 0})
		' 
		' Label_GradientRadius
		' 
		Me.Label_GradientRadius.AutoSize = True
		Me.Label_GradientRadius.Location = New Point(19, 205)
		Me.Label_GradientRadius.Margin = New Padding(4, 0, 4, 0)
		Me.Label_GradientRadius.Name = "Label_GradientRadius"
		Me.Label_GradientRadius.Size = New Size(184, 15)
		Me.Label_GradientRadius.TabIndex = 31
		Me.Label_GradientRadius.Text = "Radius des radialen Farbverlaufes:"
		' 
		' NumericUpDown_GradientAngle
		' 
		Me.NumericUpDown_GradientAngle.Increment = New Decimal(New Integer() {10, 0, 0, 0})
		Me.NumericUpDown_GradientAngle.Location = New Point(313, 174)
		Me.NumericUpDown_GradientAngle.Margin = New Padding(4, 3, 4, 3)
		Me.NumericUpDown_GradientAngle.Maximum = New Decimal(New Integer() {360, 0, 0, 0})
		Me.NumericUpDown_GradientAngle.Name = "NumericUpDown_GradientAngle"
		Me.NumericUpDown_GradientAngle.Size = New Size(62, 23)
		Me.NumericUpDown_GradientAngle.TabIndex = 30
		' 
		' Label_GradientAngle
		' 
		Me.Label_GradientAngle.AutoSize = True
		Me.Label_GradientAngle.Location = New Point(19, 176)
		Me.Label_GradientAngle.Margin = New Padding(4, 0, 4, 0)
		Me.Label_GradientAngle.Name = "Label_GradientAngle"
		Me.Label_GradientAngle.Size = New Size(185, 15)
		Me.Label_GradientAngle.TabIndex = 29
		Me.Label_GradientAngle.Text = "Winkel des linearen Farbverlaufes:"
		' 
		' Button_TransparentGradientColor
		' 
		Me.Button_TransparentGradientColor.Location = New Point(250, 508)
		Me.Button_TransparentGradientColor.Name = "Button_TransparentGradientColor"
		Me.Button_TransparentGradientColor.Size = New Size(125, 30)
		Me.Button_TransparentGradientColor.TabIndex = 28
		Me.Button_TransparentGradientColor.Text = "Transparent"
		Me.Button_TransparentGradientColor.UseVisualStyleBackColor = True
		' 
		' Label1
		' 
		Me.Label1.AutoSize = True
		Me.Label1.Location = New Point(213, 516)
		Me.Label1.Name = "Label1"
		Me.Label1.Size = New Size(31, 15)
		Me.Label1.TabIndex = 27
		Me.Label1.Text = "oder"
		' 
		' Button_GradientColor
		' 
		Me.Button_GradientColor.Location = New Point(19, 508)
		Me.Button_GradientColor.Margin = New Padding(4, 3, 4, 3)
		Me.Button_GradientColor.Name = "Button_GradientColor"
		Me.Button_GradientColor.Size = New Size(187, 30)
		Me.Button_GradientColor.TabIndex = 26
		Me.Button_GradientColor.Text = "Verlaufsfarbe auswählen ..."
		Me.Button_GradientColor.UseVisualStyleBackColor = True
		' 
		' ComboBox_FillMode
		' 
		Me.ComboBox_FillMode.FormattingEnabled = True
		Me.ComboBox_FillMode.Location = New Point(105, 116)
		Me.ComboBox_FillMode.Margin = New Padding(4, 3, 4, 3)
		Me.ComboBox_FillMode.Name = "ComboBox_FillMode"
		Me.ComboBox_FillMode.Size = New Size(270, 23)
		Me.ComboBox_FillMode.TabIndex = 25
		' 
		' Label_FillMode
		' 
		Me.Label_FillMode.AutoSize = True
		Me.Label_FillMode.Location = New Point(19, 119)
		Me.Label_FillMode.Margin = New Padding(4, 0, 4, 0)
		Me.Label_FillMode.Name = "Label_FillMode"
		Me.Label_FillMode.Size = New Size(66, 15)
		Me.Label_FillMode.TabIndex = 24
		Me.Label_FillMode.Text = "Füllmodus:"
		' 
		' ComboBox_DashStyle
		' 
		Me.ComboBox_DashStyle.FormattingEnabled = True
		Me.ComboBox_DashStyle.Location = New Point(105, 87)
		Me.ComboBox_DashStyle.Margin = New Padding(4, 3, 4, 3)
		Me.ComboBox_DashStyle.Name = "ComboBox_DashStyle"
		Me.ComboBox_DashStyle.Size = New Size(270, 23)
		Me.ComboBox_DashStyle.TabIndex = 23
		' 
		' Label_DashStyle
		' 
		Me.Label_DashStyle.AutoSize = True
		Me.Label_DashStyle.Location = New Point(19, 90)
		Me.Label_DashStyle.Margin = New Padding(4, 0, 4, 0)
		Me.Label_DashStyle.Name = "Label_DashStyle"
		Me.Label_DashStyle.Size = New Size(56, 15)
		Me.Label_DashStyle.TabIndex = 22
		Me.Label_DashStyle.Text = "Linienart:"
		' 
		' NumericUpDown_ArrowHeadRatio
		' 
		Me.NumericUpDown_ArrowHeadRatio.Increment = New Decimal(New Integer() {5, 0, 0, 0})
		Me.NumericUpDown_ArrowHeadRatio.Location = New Point(313, 377)
		Me.NumericUpDown_ArrowHeadRatio.Margin = New Padding(4, 3, 4, 3)
		Me.NumericUpDown_ArrowHeadRatio.Maximum = New Decimal(New Integer() {90, 0, 0, 0})
		Me.NumericUpDown_ArrowHeadRatio.Minimum = New Decimal(New Integer() {10, 0, 0, 0})
		Me.NumericUpDown_ArrowHeadRatio.Name = "NumericUpDown_ArrowHeadRatio"
		Me.NumericUpDown_ArrowHeadRatio.Size = New Size(62, 23)
		Me.NumericUpDown_ArrowHeadRatio.TabIndex = 21
		Me.NumericUpDown_ArrowHeadRatio.Value = New Decimal(New Integer() {35, 0, 0, 0})
		' 
		' Label_ArrowHeadRatio
		' 
		Me.Label_ArrowHeadRatio.AutoSize = True
		Me.Label_ArrowHeadRatio.Location = New Point(19, 379)
		Me.Label_ArrowHeadRatio.Margin = New Padding(4, 0, 4, 0)
		Me.Label_ArrowHeadRatio.Name = "Label_ArrowHeadRatio"
		Me.Label_ArrowHeadRatio.Size = New Size(187, 15)
		Me.Label_ArrowHeadRatio.TabIndex = 20
		Me.Label_ArrowHeadRatio.Text = "Anteil der Pfeillänge für die Spitze:" & vbCrLf
		' 
		' ComboBox_ArrowDirection
		' 
		Me.ComboBox_ArrowDirection.FormattingEnabled = True
		Me.ComboBox_ArrowDirection.Location = New Point(105, 145)
		Me.ComboBox_ArrowDirection.Margin = New Padding(4, 3, 4, 3)
		Me.ComboBox_ArrowDirection.Name = "ComboBox_ArrowDirection"
		Me.ComboBox_ArrowDirection.Size = New Size(270, 23)
		Me.ComboBox_ArrowDirection.TabIndex = 19
		' 
		' Label_ArrowDirection
		' 
		Me.Label_ArrowDirection.AutoSize = True
		Me.Label_ArrowDirection.Location = New Point(19, 148)
		Me.Label_ArrowDirection.Margin = New Padding(4, 0, 4, 0)
		Me.Label_ArrowDirection.Name = "Label_ArrowDirection"
		Me.Label_ArrowDirection.Size = New Size(78, 15)
		Me.Label_ArrowDirection.TabIndex = 18
		Me.Label_ArrowDirection.Text = "Pfeilrichtung:"
		' 
		' NumericUpDown_StarInnerRadiusRatio
		' 
		Me.NumericUpDown_StarInnerRadiusRatio.Location = New Point(313, 348)
		Me.NumericUpDown_StarInnerRadiusRatio.Margin = New Padding(4, 3, 4, 3)
		Me.NumericUpDown_StarInnerRadiusRatio.Maximum = New Decimal(New Integer() {9, 0, 0, 0})
		Me.NumericUpDown_StarInnerRadiusRatio.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
		Me.NumericUpDown_StarInnerRadiusRatio.Name = "NumericUpDown_StarInnerRadiusRatio"
		Me.NumericUpDown_StarInnerRadiusRatio.Size = New Size(62, 23)
		Me.NumericUpDown_StarInnerRadiusRatio.TabIndex = 17
		Me.NumericUpDown_StarInnerRadiusRatio.Value = New Decimal(New Integer() {5, 0, 0, 0})
		' 
		' Label_StarInnerRadiusRatio
		' 
		Me.Label_StarInnerRadiusRatio.AutoSize = True
		Me.Label_StarInnerRadiusRatio.Location = New Point(19, 350)
		Me.Label_StarInnerRadiusRatio.Margin = New Padding(4, 0, 4, 0)
		Me.Label_StarInnerRadiusRatio.Name = "Label_StarInnerRadiusRatio"
		Me.Label_StarInnerRadiusRatio.Size = New Size(243, 15)
		Me.Label_StarInnerRadiusRatio.TabIndex = 16
		Me.Label_StarInnerRadiusRatio.Text = "Verhältnis innerer/äusserer Radius des Sterns:"
		' 
		' NumericUpDown_StarPointCount
		' 
		Me.NumericUpDown_StarPointCount.Location = New Point(313, 319)
		Me.NumericUpDown_StarPointCount.Margin = New Padding(4, 3, 4, 3)
		Me.NumericUpDown_StarPointCount.Maximum = New Decimal(New Integer() {32, 0, 0, 0})
		Me.NumericUpDown_StarPointCount.Minimum = New Decimal(New Integer() {3, 0, 0, 0})
		Me.NumericUpDown_StarPointCount.Name = "NumericUpDown_StarPointCount"
		Me.NumericUpDown_StarPointCount.Size = New Size(62, 23)
		Me.NumericUpDown_StarPointCount.TabIndex = 15
		Me.NumericUpDown_StarPointCount.Value = New Decimal(New Integer() {5, 0, 0, 0})
		' 
		' Label_StarPointCount
		' 
		Me.Label_StarPointCount.AutoSize = True
		Me.Label_StarPointCount.Location = New Point(19, 321)
		Me.Label_StarPointCount.Margin = New Padding(4, 0, 4, 0)
		Me.Label_StarPointCount.Name = "Label_StarPointCount"
		Me.Label_StarPointCount.Size = New Size(163, 15)
		Me.Label_StarPointCount.TabIndex = 14
		Me.Label_StarPointCount.Text = "Anzahl der Zacken des Sterns:"
		' 
		' NumericUpDown_CornerRadius
		' 
		Me.NumericUpDown_CornerRadius.Location = New Point(313, 290)
		Me.NumericUpDown_CornerRadius.Margin = New Padding(4, 3, 4, 3)
		Me.NumericUpDown_CornerRadius.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
		Me.NumericUpDown_CornerRadius.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
		Me.NumericUpDown_CornerRadius.Name = "NumericUpDown_CornerRadius"
		Me.NumericUpDown_CornerRadius.Size = New Size(62, 23)
		Me.NumericUpDown_CornerRadius.TabIndex = 13
		Me.NumericUpDown_CornerRadius.Value = New Decimal(New Integer() {8, 0, 0, 0})
		' 
		' Label_CornerRadius
		' 
		Me.Label_CornerRadius.AutoSize = True
		Me.Label_CornerRadius.Location = New Point(19, 292)
		Me.Label_CornerRadius.Margin = New Padding(4, 0, 4, 0)
		Me.Label_CornerRadius.Name = "Label_CornerRadius"
		Me.Label_CornerRadius.Size = New Size(176, 15)
		Me.Label_CornerRadius.TabIndex = 12
		Me.Label_CornerRadius.Text = "Radius der Ecken des Rechtecks:"
		' 
		' NumericUpDown_PolygonPointCount
		' 
		Me.NumericUpDown_PolygonPointCount.Location = New Point(313, 261)
		Me.NumericUpDown_PolygonPointCount.Margin = New Padding(4, 3, 4, 3)
		Me.NumericUpDown_PolygonPointCount.Maximum = New Decimal(New Integer() {32, 0, 0, 0})
		Me.NumericUpDown_PolygonPointCount.Minimum = New Decimal(New Integer() {3, 0, 0, 0})
		Me.NumericUpDown_PolygonPointCount.Name = "NumericUpDown_PolygonPointCount"
		Me.NumericUpDown_PolygonPointCount.Size = New Size(62, 23)
		Me.NumericUpDown_PolygonPointCount.TabIndex = 11
		Me.NumericUpDown_PolygonPointCount.Value = New Decimal(New Integer() {6, 0, 0, 0})
		' 
		' Label_PolygonPointCount
		' 
		Me.Label_PolygonPointCount.AutoSize = True
		Me.Label_PolygonPointCount.Location = New Point(19, 263)
		Me.Label_PolygonPointCount.Margin = New Padding(4, 0, 4, 0)
		Me.Label_PolygonPointCount.Name = "Label_PolygonPointCount"
		Me.Label_PolygonPointCount.Size = New Size(173, 15)
		Me.Label_PolygonPointCount.TabIndex = 10
		Me.Label_PolygonPointCount.Text = "Anzahl der Ecken des Polygons:"
		' 
		' Button_FillColor
		' 
		Me.Button_FillColor.Location = New Point(19, 472)
		Me.Button_FillColor.Margin = New Padding(4, 3, 4, 3)
		Me.Button_FillColor.Name = "Button_FillColor"
		Me.Button_FillColor.Size = New Size(356, 30)
		Me.Button_FillColor.TabIndex = 9
		Me.Button_FillColor.Text = "Füllfarbe auswählen ..."
		Me.Button_FillColor.UseVisualStyleBackColor = True
		' 
		' Button_LineColor
		' 
		Me.Button_LineColor.Location = New Point(19, 435)
		Me.Button_LineColor.Margin = New Padding(4, 3, 4, 3)
		Me.Button_LineColor.Name = "Button_LineColor"
		Me.Button_LineColor.Size = New Size(356, 30)
		Me.Button_LineColor.TabIndex = 8
		Me.Button_LineColor.Text = "Linienfarbe auswählen ..."
		Me.Button_LineColor.UseVisualStyleBackColor = True
		' 
		' Label_LineWidth
		' 
		Me.Label_LineWidth.AutoSize = True
		Me.Label_LineWidth.Location = New Point(19, 408)
		Me.Label_LineWidth.Margin = New Padding(4, 0, 4, 0)
		Me.Label_LineWidth.Name = "Label_LineWidth"
		Me.Label_LineWidth.Size = New Size(180, 15)
		Me.Label_LineWidth.TabIndex = 7
		Me.Label_LineWidth.Text = "Breite der Linien in Pixeln (1-10) :"
		' 
		' NumericUpDown_LineWidth
		' 
		Me.NumericUpDown_LineWidth.Location = New Point(313, 406)
		Me.NumericUpDown_LineWidth.Margin = New Padding(4, 3, 4, 3)
		Me.NumericUpDown_LineWidth.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
		Me.NumericUpDown_LineWidth.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
		Me.NumericUpDown_LineWidth.Name = "NumericUpDown_LineWidth"
		Me.NumericUpDown_LineWidth.Size = New Size(62, 23)
		Me.NumericUpDown_LineWidth.TabIndex = 6
		Me.NumericUpDown_LineWidth.Value = New Decimal(New Integer() {1, 0, 0, 0})
		' 
		' Label_DiagonalLineMode
		' 
		Me.Label_DiagonalLineMode.AutoSize = True
		Me.Label_DiagonalLineMode.Location = New Point(19, 61)
		Me.Label_DiagonalLineMode.Margin = New Padding(4, 0, 4, 0)
		Me.Label_DiagonalLineMode.Name = "Label_DiagonalLineMode"
		Me.Label_DiagonalLineMode.Size = New Size(58, 15)
		Me.Label_DiagonalLineMode.TabIndex = 5
		Me.Label_DiagonalLineMode.Text = "Linie von "
		' 
		' ComboBox_DiagonalLineMode
		' 
		Me.ComboBox_DiagonalLineMode.FormattingEnabled = True
		Me.ComboBox_DiagonalLineMode.Location = New Point(105, 58)
		Me.ComboBox_DiagonalLineMode.Margin = New Padding(4, 3, 4, 3)
		Me.ComboBox_DiagonalLineMode.Name = "ComboBox_DiagonalLineMode"
		Me.ComboBox_DiagonalLineMode.Size = New Size(270, 23)
		Me.ComboBox_DiagonalLineMode.TabIndex = 4
		' 
		' Shape
		' 
		Me.Shape.GradientCenter = CType(resources.GetObject("Shape.GradientCenter"), PointF)
		Me.Shape.Location = New Point(13, 27)
		Me.Shape.Margin = New Padding(4, 3, 4, 3)
		Me.Shape.Name = "Shape"
		Me.Shape.Size = New Size(186, 186)
		Me.Shape.TabIndex = 0
		' 
		' ColorDialog
		' 
		Me.ColorDialog.AnyColor = True
		Me.ColorDialog.FullOpen = True
		' 
		' Label_GradientCenter
		' 
		Me.Label_GradientCenter.AutoSize = True
		Me.Label_GradientCenter.Location = New Point(19, 234)
		Me.Label_GradientCenter.Margin = New Padding(4, 0, 4, 0)
		Me.Label_GradientCenter.Name = "Label_GradientCenter"
		Me.Label_GradientCenter.Size = New Size(211, 15)
		Me.Label_GradientCenter.TabIndex = 33
		Me.Label_GradientCenter.Text = "Mittelpunkt des radialen Farbverlaufes:"
		' 
		' NumericUpDown_GradientCenter
		' 
		Me.NumericUpDown_GradientCenter.Location = New Point(313, 232)
		Me.NumericUpDown_GradientCenter.Margin = New Padding(4, 3, 4, 3)
		Me.NumericUpDown_GradientCenter.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
		Me.NumericUpDown_GradientCenter.Name = "NumericUpDown_GradientCenter"
		Me.NumericUpDown_GradientCenter.Size = New Size(62, 23)
		Me.NumericUpDown_GradientCenter.TabIndex = 34
		Me.NumericUpDown_GradientCenter.Value = New Decimal(New Integer() {50, 0, 0, 0})
		' 
		' FormShape
		' 
		Me.AutoScaleDimensions = New SizeF(7F, 15F)
		Me.AutoScaleMode = AutoScaleMode.Font
		Me.ClientSize = New Size(646, 603)
		Me.Controls.Add(Me.GroupBox_Options)
		Me.Controls.Add(Me.Shape)
		Me.Controls.Add(Me.PictureBox)
		Me.FormBorderStyle = FormBorderStyle.FixedDialog
		Me.Margin = New Padding(4, 3, 4, 3)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FormShape"
		Me.StartPosition = FormStartPosition.CenterParent
		Me.Text = "Shape Demo"
		CType(Me.PictureBox, ComponentModel.ISupportInitialize).EndInit()
		Me.GroupBox_Options.ResumeLayout(False)
		Me.GroupBox_Options.PerformLayout()
		CType(Me.NumericUpDown_GradientRadius, ComponentModel.ISupportInitialize).EndInit()
		CType(Me.NumericUpDown_GradientAngle, ComponentModel.ISupportInitialize).EndInit()
		CType(Me.NumericUpDown_ArrowHeadRatio, ComponentModel.ISupportInitialize).EndInit()
		CType(Me.NumericUpDown_StarInnerRadiusRatio, ComponentModel.ISupportInitialize).EndInit()
		CType(Me.NumericUpDown_StarPointCount, ComponentModel.ISupportInitialize).EndInit()
		CType(Me.NumericUpDown_CornerRadius, ComponentModel.ISupportInitialize).EndInit()
		CType(Me.NumericUpDown_PolygonPointCount, ComponentModel.ISupportInitialize).EndInit()
		CType(Me.NumericUpDown_LineWidth, ComponentModel.ISupportInitialize).EndInit()
		CType(Me.NumericUpDown_GradientCenter, ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Private WithEvents Shape As SchlumpfSoft.ControlsNET.ShapeControl.Shape
    Private WithEvents PictureBox As PictureBox
    Private WithEvents ComboBox_ShapeMode As ComboBox
    Private WithEvents Label_ShapeMode As Label
    Private WithEvents GroupBox_Options As GroupBox
    Private WithEvents ComboBox_DiagonalLineMode As ComboBox
    Private WithEvents Label_DiagonalLineMode As Label
    Private WithEvents NumericUpDown_LineWidth As NumericUpDown
    Private WithEvents Label_LineWidth As Label
    Private WithEvents Button_LineColor As Button
    Private WithEvents Button_FillColor As Button
    Private WithEvents ColorDialog As ColorDialog
	Private WithEvents NumericUpDown_PolygonPointCount As NumericUpDown
	Private WithEvents Label_PolygonPointCount As Label
	Private WithEvents NumericUpDown_CornerRadius As NumericUpDown
	Private WithEvents Label_CornerRadius As Label
	Private WithEvents NumericUpDown_StarPointCount As NumericUpDown
	Private WithEvents Label_StarPointCount As Label
	Private WithEvents Label_StarInnerRadiusRatio As Label
	Private WithEvents NumericUpDown_StarInnerRadiusRatio As NumericUpDown
	Private WithEvents ComboBox_ArrowDirection As ComboBox
	Private WithEvents Label_ArrowDirection As Label
	Private WithEvents NumericUpDown_ArrowHeadRatio As NumericUpDown
	Private WithEvents Label_ArrowHeadRatio As Label
	Private WithEvents ComboBox_DashStyle As ComboBox
	Private WithEvents Label_DashStyle As Label
	Private WithEvents ComboBox_FillMode As ComboBox
	Private WithEvents Label_FillMode As Label
	Private WithEvents Button_GradientColor As Button
	Private WithEvents Button_TransparentGradientColor As Button
	Private WithEvents Label1 As Label
	Private WithEvents NumericUpDown_GradientAngle As NumericUpDown
	Private WithEvents Label_GradientAngle As Label
	Private WithEvents NumericUpDown_GradientRadius As NumericUpDown
	Private WithEvents Label_GradientRadius As Label
	Private WithEvents NumericUpDown_GradientCenter As NumericUpDown
	Private WithEvents Label_GradientCenter As Label
End Class
