<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormExtendedRTF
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
		Me.ExtendedRTF = New ExtendedRTF()
		Me.TableLayoutPanel = New TableLayoutPanel()
		Me.ToolStrip_Format = New ToolStrip()
		Me.ToolStripButton_Bold = New ToolStripButton()
		Me.ToolStripButton_Italic = New ToolStripButton()
		Me.ToolStripButton_UnderLine = New ToolStripButton()
		Me.ToolStripButton_Strikeout = New ToolStripButton()
		Me.ToolStripButton_FontFormat = New ToolStripButton()
		Me.ToolStripButton_FontSizeUp = New ToolStripButton()
		Me.ToolStripButton_FontSizeDown = New ToolStripButton()
		Me.ToolStripButton_ForeColor = New ToolStripButton()
		Me.ToolStripButton_BackColor = New ToolStripButton()
		Me.ToolStripButton_DelFormat = New ToolStripButton()
		Me.ToolStripButton_ToggleBullets = New ToolStripButton()
		Me.ToolStripButton_LeftIndentUp = New ToolStripButton()
		Me.ToolStripButton_LeftIndentDown = New ToolStripButton()
		Me.ToolStripButton_TextLeft = New ToolStripButton()
		Me.ToolStripButton_TextCenter = New ToolStripButton()
		Me.ToolStripButton_TextRight = New ToolStripButton()
		Me.ToolStrip_Bearbeiten = New ToolStrip()
		Me.ToolStripButton_Load = New ToolStripButton()
		Me.ToolStripButton_Save = New ToolStripButton()
		Me.ToolStripSeparator1 = New ToolStripSeparator()
		Me.ToolStripButton_Undo = New ToolStripButton()
		Me.ToolStripButton_Redo = New ToolStripButton()
		Me.ToolStripSeparator2 = New ToolStripSeparator()
		Me.ToolStripButton_Export = New ToolStripButton()
		Me.ToolStripSeparator3 = New ToolStripSeparator()
		Me.ToolStripButton_InsertImage = New ToolStripButton()
		Me.ToolStripButton_InsertLink = New ToolStripButton()
		Me.ToolStripButton_InsertTable = New ToolStripButton()
		Me.SaveFileDialog_Export = New SaveFileDialog()
		Me.SaveFileDialog = New SaveFileDialog()
		Me.OpenFileDialog = New OpenFileDialog()
		Me.TableLayoutPanel.SuspendLayout()
		Me.ToolStrip_Format.SuspendLayout()
		Me.ToolStrip_Bearbeiten.SuspendLayout()
		Me.SuspendLayout()
		' 
		' ExtendedRTF
		' 
		Me.ExtendedRTF.Dock = DockStyle.Fill
		Me.ExtendedRTF.Location = New Point(4, 51)
		Me.ExtendedRTF.Margin = New Padding(4, 3, 4, 3)
		Me.ExtendedRTF.Name = "ExtendedRTF"
		Me.ExtendedRTF.Size = New Size(935, 594)
		Me.ExtendedRTF.TabIndex = 0
		Me.ExtendedRTF.Text = ""
		' 
		' TableLayoutPanel
		' 
		Me.TableLayoutPanel.ColumnCount = 1
		Me.TableLayoutPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
		Me.TableLayoutPanel.Controls.Add(Me.ToolStrip_Format, 0, 0)
		Me.TableLayoutPanel.Controls.Add(Me.ExtendedRTF, 0, 3)
		Me.TableLayoutPanel.Controls.Add(Me.ToolStrip_Bearbeiten, 0, 2)
		Me.TableLayoutPanel.Dock = DockStyle.Fill
		Me.TableLayoutPanel.Location = New Point(0, 0)
		Me.TableLayoutPanel.Margin = New Padding(4, 3, 4, 3)
		Me.TableLayoutPanel.Name = "TableLayoutPanel"
		Me.TableLayoutPanel.RowCount = 4
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle())
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle())
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 23F))
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
		Me.TableLayoutPanel.Size = New Size(943, 648)
		Me.TableLayoutPanel.TabIndex = 1
		' 
		' ToolStrip_Format
		' 
		Me.ToolStrip_Format.Items.AddRange(New ToolStripItem() {Me.ToolStripButton_Bold, Me.ToolStripButton_Italic, Me.ToolStripButton_UnderLine, Me.ToolStripButton_Strikeout, Me.ToolStripButton_FontFormat, Me.ToolStripButton_FontSizeUp, Me.ToolStripButton_FontSizeDown, Me.ToolStripButton_ForeColor, Me.ToolStripButton_BackColor, Me.ToolStripButton_DelFormat, Me.ToolStripButton_ToggleBullets, Me.ToolStripButton_LeftIndentUp, Me.ToolStripButton_LeftIndentDown, Me.ToolStripButton_TextLeft, Me.ToolStripButton_TextCenter, Me.ToolStripButton_TextRight})
		Me.ToolStrip_Format.Location = New Point(0, 0)
		Me.ToolStrip_Format.Name = "ToolStrip_Format"
		Me.ToolStrip_Format.Size = New Size(943, 25)
		Me.ToolStrip_Format.TabIndex = 1
		Me.ToolStrip_Format.Text = "ToolStrip_Format"
		' 
		' ToolStripButton_Bold
		' 
		Me.ToolStripButton_Bold.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_Bold.Image = My.Resources.Resources.ExtendedRTF_Bold
		Me.ToolStripButton_Bold.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_Bold.Name = "ToolStripButton_Bold"
		Me.ToolStripButton_Bold.Size = New Size(23, 22)
		Me.ToolStripButton_Bold.Text = "ToolStripButton_Bold"
		Me.ToolStripButton_Bold.ToolTipText = "Markierung fett formatieren"
		' 
		' ToolStripButton_Italic
		' 
		Me.ToolStripButton_Italic.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_Italic.Image = My.Resources.Resources.ExtendedRTF_Italic
		Me.ToolStripButton_Italic.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_Italic.Name = "ToolStripButton_Italic"
		Me.ToolStripButton_Italic.Size = New Size(23, 22)
		Me.ToolStripButton_Italic.Text = "ToolStripButton_Italic"
		Me.ToolStripButton_Italic.ToolTipText = "Markierung kursiv formatieren"
		' 
		' ToolStripButton_UnderLine
		' 
		Me.ToolStripButton_UnderLine.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_UnderLine.Image = My.Resources.Resources.ExtendedRTF_Underline
		Me.ToolStripButton_UnderLine.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_UnderLine.Name = "ToolStripButton_UnderLine"
		Me.ToolStripButton_UnderLine.Size = New Size(23, 22)
		Me.ToolStripButton_UnderLine.Text = "ToolStripButton_UnderLine"
		Me.ToolStripButton_UnderLine.ToolTipText = "Markierung unterstrichen formatieren"
		' 
		' ToolStripButton_Strikeout
		' 
		Me.ToolStripButton_Strikeout.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_Strikeout.Image = My.Resources.Resources.ExtendedRTF_Strikeout
		Me.ToolStripButton_Strikeout.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_Strikeout.Name = "ToolStripButton_Strikeout"
		Me.ToolStripButton_Strikeout.Size = New Size(23, 22)
		Me.ToolStripButton_Strikeout.Text = "ToolStripButton_Strikeout"
		Me.ToolStripButton_Strikeout.ToolTipText = "Markierung durchgestrichen formatieren"
		' 
		' ToolStripButton_FontFormat
		' 
		Me.ToolStripButton_FontFormat.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_FontFormat.Image = My.Resources.Resources.ExtendedRTF_Fontformat
		Me.ToolStripButton_FontFormat.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_FontFormat.Name = "ToolStripButton_FontFormat"
		Me.ToolStripButton_FontFormat.Size = New Size(23, 22)
		Me.ToolStripButton_FontFormat.Text = "ToolStripButton_FontFormat"
		Me.ToolStripButton_FontFormat.ToolTipText = "Schriftart für Markierung auswählen"
		' 
		' ToolStripButton_FontSizeUp
		' 
		Me.ToolStripButton_FontSizeUp.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_FontSizeUp.Image = My.Resources.Resources.ExtendedRTF_Fontup
		Me.ToolStripButton_FontSizeUp.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_FontSizeUp.Name = "ToolStripButton_FontSizeUp"
		Me.ToolStripButton_FontSizeUp.Size = New Size(23, 22)
		Me.ToolStripButton_FontSizeUp.Text = "ToolStripButton_FontSizeUp"
		Me.ToolStripButton_FontSizeUp.ToolTipText = "Schrift der Markierung vergrössern"
		' 
		' ToolStripButton_FontSizeDown
		' 
		Me.ToolStripButton_FontSizeDown.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_FontSizeDown.Image = My.Resources.Resources.ExtendedRTF_Fontdown
		Me.ToolStripButton_FontSizeDown.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_FontSizeDown.Name = "ToolStripButton_FontSizeDown"
		Me.ToolStripButton_FontSizeDown.Size = New Size(23, 22)
		Me.ToolStripButton_FontSizeDown.Text = "ToolStripButton_FontSizeDown"
		Me.ToolStripButton_FontSizeDown.ToolTipText = "Scrift der Markierung verkleinern"
		' 
		' ToolStripButton_ForeColor
		' 
		Me.ToolStripButton_ForeColor.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_ForeColor.Image = My.Resources.Resources.ExtendedRTF_Forecolor
		Me.ToolStripButton_ForeColor.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_ForeColor.Name = "ToolStripButton_ForeColor"
		Me.ToolStripButton_ForeColor.Size = New Size(23, 22)
		Me.ToolStripButton_ForeColor.Text = "ToolStripButton_ForeColor"
		Me.ToolStripButton_ForeColor.ToolTipText = "Schriftfarbe der Markierung auswählen"
		' 
		' ToolStripButton_BackColor
		' 
		Me.ToolStripButton_BackColor.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_BackColor.Image = My.Resources.Resources.ExtendedRTF_Backcolor
		Me.ToolStripButton_BackColor.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_BackColor.Name = "ToolStripButton_BackColor"
		Me.ToolStripButton_BackColor.Size = New Size(23, 22)
		Me.ToolStripButton_BackColor.Text = "ToolStripButton_BackColor"
		Me.ToolStripButton_BackColor.ToolTipText = "Hintergrundfarbe der Markierung auswählen"
		' 
		' ToolStripButton_DelFormat
		' 
		Me.ToolStripButton_DelFormat.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_DelFormat.Image = My.Resources.Resources.ExtendedRTF_Delformat
		Me.ToolStripButton_DelFormat.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_DelFormat.Name = "ToolStripButton_DelFormat"
		Me.ToolStripButton_DelFormat.Size = New Size(23, 22)
		Me.ToolStripButton_DelFormat.Text = "ToolStripButton_DelFormat"
		Me.ToolStripButton_DelFormat.ToolTipText = "Formatierung der Markierung entfernen"
		' 
		' ToolStripButton_ToggleBullets
		' 
		Me.ToolStripButton_ToggleBullets.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_ToggleBullets.Image = My.Resources.Resources.ExtendedRTF_Togglebullets
		Me.ToolStripButton_ToggleBullets.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_ToggleBullets.Name = "ToolStripButton_ToggleBullets"
		Me.ToolStripButton_ToggleBullets.Size = New Size(23, 22)
		Me.ToolStripButton_ToggleBullets.Text = "ToolStripButton_ToggleBullets"
		Me.ToolStripButton_ToggleBullets.ToolTipText = "Bullets der Markierung umschalten"
		' 
		' ToolStripButton_LeftIndentUp
		' 
		Me.ToolStripButton_LeftIndentUp.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_LeftIndentUp.Image = My.Resources.Resources.ExtendedRTF_LeftIndentUp
		Me.ToolStripButton_LeftIndentUp.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_LeftIndentUp.Name = "ToolStripButton_LeftIndentUp"
		Me.ToolStripButton_LeftIndentUp.Size = New Size(23, 22)
		Me.ToolStripButton_LeftIndentUp.Text = "ToolStripButton_LeftIndentUp"
		Me.ToolStripButton_LeftIndentUp.ToolTipText = "Einzug der Markierung vergrössern"
		' 
		' ToolStripButton_LeftIndentDown
		' 
		Me.ToolStripButton_LeftIndentDown.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_LeftIndentDown.Image = My.Resources.Resources.ExtendedRTF_LeftIndentDown
		Me.ToolStripButton_LeftIndentDown.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_LeftIndentDown.Name = "ToolStripButton_LeftIndentDown"
		Me.ToolStripButton_LeftIndentDown.Size = New Size(23, 22)
		Me.ToolStripButton_LeftIndentDown.Text = "ToolStripButton_LeftIndentDown"
		Me.ToolStripButton_LeftIndentDown.ToolTipText = "Einzug der Markierung verkleinern"
		' 
		' ToolStripButton_TextLeft
		' 
		Me.ToolStripButton_TextLeft.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_TextLeft.Image = My.Resources.Resources.ExtendedRTF_Textleft
		Me.ToolStripButton_TextLeft.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_TextLeft.Name = "ToolStripButton_TextLeft"
		Me.ToolStripButton_TextLeft.Size = New Size(23, 22)
		Me.ToolStripButton_TextLeft.Text = "ToolStripButton_TextLeft"
		Me.ToolStripButton_TextLeft.ToolTipText = "Markierung Linksbündig formatieren"
		' 
		' ToolStripButton_TextCenter
		' 
		Me.ToolStripButton_TextCenter.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_TextCenter.Image = My.Resources.Resources.ExtendedRTF_Textcenter
		Me.ToolStripButton_TextCenter.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_TextCenter.Name = "ToolStripButton_TextCenter"
		Me.ToolStripButton_TextCenter.Size = New Size(23, 22)
		Me.ToolStripButton_TextCenter.Text = "ToolStripButton_TextCenter"
		Me.ToolStripButton_TextCenter.ToolTipText = "Markierung zentriert formatieren"
		' 
		' ToolStripButton_TextRight
		' 
		Me.ToolStripButton_TextRight.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_TextRight.Image = My.Resources.Resources.ExtendedRTF_Textright
		Me.ToolStripButton_TextRight.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_TextRight.Name = "ToolStripButton_TextRight"
		Me.ToolStripButton_TextRight.Size = New Size(23, 22)
		Me.ToolStripButton_TextRight.Text = "ToolStripButton_TextRight"
		Me.ToolStripButton_TextRight.ToolTipText = "Markierung Rechtsbündig formatieren"
		' 
		' ToolStrip_Bearbeiten
		' 
		Me.ToolStrip_Bearbeiten.Items.AddRange(New ToolStripItem() {Me.ToolStripButton_Load, Me.ToolStripButton_Save, Me.ToolStripSeparator1, Me.ToolStripButton_Undo, Me.ToolStripButton_Redo, Me.ToolStripSeparator2, Me.ToolStripButton_Export, Me.ToolStripSeparator3, Me.ToolStripButton_InsertImage, Me.ToolStripButton_InsertLink, Me.ToolStripButton_InsertTable})
		Me.ToolStrip_Bearbeiten.Location = New Point(0, 25)
		Me.ToolStrip_Bearbeiten.Name = "ToolStrip_Bearbeiten"
		Me.ToolStrip_Bearbeiten.Size = New Size(943, 23)
		Me.ToolStrip_Bearbeiten.TabIndex = 2
		Me.ToolStrip_Bearbeiten.Text = "ToolStrip1"
		' 
		' ToolStripButton_Load
		' 
		Me.ToolStripButton_Load.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_Load.Image = My.Resources.Resources.ExtendedRTF_Load
		Me.ToolStripButton_Load.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_Load.Name = "ToolStripButton_Load"
		Me.ToolStripButton_Load.Size = New Size(23, 20)
		Me.ToolStripButton_Load.Text = "ToolStripButton_Load"
		Me.ToolStripButton_Load.ToolTipText = "Datei öffnen"
		' 
		' ToolStripButton_Save
		' 
		Me.ToolStripButton_Save.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_Save.Image = My.Resources.Resources.ExtendedRTF_Save
		Me.ToolStripButton_Save.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_Save.Name = "ToolStripButton_Save"
		Me.ToolStripButton_Save.Size = New Size(23, 20)
		Me.ToolStripButton_Save.Text = "ToolStripButton_Save"
		Me.ToolStripButton_Save.ToolTipText = "Datei speichern"
		' 
		' ToolStripSeparator1
		' 
		Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
		Me.ToolStripSeparator1.Size = New Size(6, 23)
		' 
		' ToolStripButton_Undo
		' 
		Me.ToolStripButton_Undo.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_Undo.Image = My.Resources.Resources.ExtendedRTF_Undo
		Me.ToolStripButton_Undo.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_Undo.Name = "ToolStripButton_Undo"
		Me.ToolStripButton_Undo.Size = New Size(23, 20)
		Me.ToolStripButton_Undo.Text = "ToolStripButton_Undo"
		Me.ToolStripButton_Undo.ToolTipText = "Rückgängig"
		' 
		' ToolStripButton_Redo
		' 
		Me.ToolStripButton_Redo.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_Redo.Image = My.Resources.Resources.ExtendedRTF_Redo
		Me.ToolStripButton_Redo.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_Redo.Name = "ToolStripButton_Redo"
		Me.ToolStripButton_Redo.Size = New Size(23, 20)
		Me.ToolStripButton_Redo.Text = "ToolStripButton_Redo"
		Me.ToolStripButton_Redo.ToolTipText = "Wiederherstellen"
		' 
		' ToolStripSeparator2
		' 
		Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
		Me.ToolStripSeparator2.Size = New Size(6, 23)
		' 
		' ToolStripButton_Export
		' 
		Me.ToolStripButton_Export.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_Export.Image = My.Resources.Resources.ExtendedRTF_Export
		Me.ToolStripButton_Export.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_Export.Name = "ToolStripButton_Export"
		Me.ToolStripButton_Export.Size = New Size(23, 20)
		Me.ToolStripButton_Export.Text = "ToolStripButton_Export"
		Me.ToolStripButton_Export.ToolTipText = "Datei exportieren"
		' 
		' ToolStripSeparator3
		' 
		Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
		Me.ToolStripSeparator3.Size = New Size(6, 23)
		' 
		' ToolStripButton_InsertImage
		' 
		Me.ToolStripButton_InsertImage.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_InsertImage.Image = My.Resources.Resources.ExtendedRTF_InsertImage
		Me.ToolStripButton_InsertImage.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_InsertImage.Name = "ToolStripButton_InsertImage"
		Me.ToolStripButton_InsertImage.Size = New Size(23, 20)
		Me.ToolStripButton_InsertImage.Text = "ToolStripButton_InsertImage"
		Me.ToolStripButton_InsertImage.ToolTipText = "Bild einfügen"
		' 
		' ToolStripButton_InsertLink
		' 
		Me.ToolStripButton_InsertLink.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_InsertLink.Image = My.Resources.Resources.ExtendedRTF_InsertLink
		Me.ToolStripButton_InsertLink.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_InsertLink.Name = "ToolStripButton_InsertLink"
		Me.ToolStripButton_InsertLink.Size = New Size(23, 20)
		Me.ToolStripButton_InsertLink.Text = "ToolStripButton_InsertLink"
		Me.ToolStripButton_InsertLink.ToolTipText = "Link einfügen"
		' 
		' ToolStripButton_InsertTable
		' 
		Me.ToolStripButton_InsertTable.DisplayStyle = ToolStripItemDisplayStyle.Image
		Me.ToolStripButton_InsertTable.Image = My.Resources.Resources.ExtendedRTF_InsertTable
		Me.ToolStripButton_InsertTable.ImageTransparentColor = Color.Magenta
		Me.ToolStripButton_InsertTable.Name = "ToolStripButton_InsertTable"
		Me.ToolStripButton_InsertTable.Size = New Size(23, 20)
		Me.ToolStripButton_InsertTable.Text = "ToolStripButton_InsertTable"
		Me.ToolStripButton_InsertTable.ToolTipText = "Tabelle einfügen"
		' 
		' SaveFileDialog_Export
		' 
		Me.SaveFileDialog_Export.FileName = "RTF-Export"
		Me.SaveFileDialog_Export.Filter = "Text-Dateien|*.txt|HTML-Dateien|*.html|Markdown-Dateien|*md"
		Me.SaveFileDialog_Export.Title = "Datei exportieren"
		' 
		' SaveFileDialog
		' 
		Me.SaveFileDialog.CheckFileExists = True
		Me.SaveFileDialog.DefaultExt = "rtf"
		Me.SaveFileDialog.Filter = "RTF-dateien|*.rtf"
		Me.SaveFileDialog.Title = "aktuelle Datei speichern"
		' 
		' OpenFileDialog
		' 
		Me.OpenFileDialog.RestoreDirectory = True
		Me.OpenFileDialog.SelectReadOnly = False
		' 
		' FormExtendedRTF
		' 
		Me.AutoScaleDimensions = New SizeF(7F, 15F)
		Me.AutoScaleMode = AutoScaleMode.Font
		Me.ClientSize = New Size(943, 648)
		Me.Controls.Add(Me.TableLayoutPanel)
		Me.FormBorderStyle = FormBorderStyle.FixedDialog
		Me.Margin = New Padding(4, 3, 4, 3)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FormExtendedRTF"
		Me.StartPosition = FormStartPosition.CenterParent
		Me.Text = "ExtendedRTF Demo"
		Me.TableLayoutPanel.ResumeLayout(False)
		Me.TableLayoutPanel.PerformLayout()
		Me.ToolStrip_Format.ResumeLayout(False)
		Me.ToolStrip_Format.PerformLayout()
		Me.ToolStrip_Bearbeiten.ResumeLayout(False)
		Me.ToolStrip_Bearbeiten.PerformLayout()
		Me.ResumeLayout(False)
	End Sub
	Private WithEvents ExtendedRTF As SchlumpfSoft.ControlsNET.ExtendedRTFControl.ExtendedRTF
    Private WithEvents TableLayoutPanel As TableLayoutPanel
    Private WithEvents ToolStrip_Format As ToolStrip
    Private WithEvents ToolStripButton_Bold As ToolStripButton
    Private WithEvents ToolStripButton_Italic As ToolStripButton
    Private WithEvents ToolStripButton_UnderLine As ToolStripButton
    Private WithEvents ToolStripButton_Strikeout As ToolStripButton
    Private WithEvents ToolStripButton_ToggleBullets As ToolStripButton
    Private WithEvents ToolStripButton_FontSizeUp As ToolStripButton
    Private WithEvents ToolStripButton_FontSizeDown As ToolStripButton
    Private WithEvents ToolStripButton_ForeColor As ToolStripButton
    Private WithEvents ToolStripButton_BackColor As ToolStripButton
    Private WithEvents ToolStripButton_DelFormat As ToolStripButton
    Private WithEvents ToolStripButton_LeftIndentUp As ToolStripButton
    Private WithEvents ToolStripButton_LeftIndentDown As ToolStripButton
    Private WithEvents ToolStripButton_TextLeft As ToolStripButton
    Private WithEvents ToolStripButton_TextCenter As ToolStripButton
    Private WithEvents ToolStripButton_TextRight As ToolStripButton
    Private WithEvents ToolStripButton_FontFormat As ToolStripButton
    Private WithEvents SaveFileDialog_Export As SaveFileDialog
	Friend WithEvents ToolStrip_Bearbeiten As ToolStrip
	Private WithEvents ToolStripButton_Undo As ToolStripButton
	Private WithEvents ToolStripButton_Redo As ToolStripButton
	Private WithEvents ToolStripSeparator2 As ToolStripSeparator
	Private WithEvents ToolStripButton_Export As ToolStripButton
	Private WithEvents SaveFileDialog As SaveFileDialog
	Private WithEvents OpenFileDialog As OpenFileDialog
	Private WithEvents ToolStripButton_Save As ToolStripButton
	Private WithEvents ToolStripSeparator1 As ToolStripSeparator
	Private WithEvents ToolStripButton_Load As ToolStripButton
	Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
	Private WithEvents ToolStripButton_InsertImage As ToolStripButton
	Private WithEvents ToolStripButton_InsertLink As ToolStripButton
	Friend WithEvents ToolStripButton_InsertTable As ToolStripButton
End Class
