<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCSaleOut
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UCSaleOut))
        Me.lblExRate = New System.Windows.Forms.Label()
        Me.lblDraft = New System.Windows.Forms.Label()
        Me.lblSale = New System.Windows.Forms.Label()
        Me.lblReprint = New System.Windows.Forms.Label()
        Me.PnlSaveDraft = New System.Windows.Forms.Panel()
        Me.lblExcel = New System.Windows.Forms.Label()
        Me.lblPrint = New System.Windows.Forms.Label()
        Me.lblPrintSetting = New System.Windows.Forms.Label()
        Me.btnPSetting = New System.Windows.Forms.Button()
        Me.DataGridView7 = New System.Windows.Forms.DataGridView()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnExcel = New System.Windows.Forms.Button()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        Me.btnReprint = New System.Windows.Forms.PictureBox()
        Me.btnDraft = New System.Windows.Forms.PictureBox()
        Me.btnsale = New System.Windows.Forms.PictureBox()
        Me.PicExLogo = New System.Windows.Forms.PictureBox()
        Me.PnlSaveDraft.SuspendLayout()
        CType(Me.DataGridView7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnReprint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnDraft, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnsale, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicExLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblExRate
        '
        Me.lblExRate.AutoSize = True
        Me.lblExRate.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblExRate.ForeColor = System.Drawing.Color.White
        Me.lblExRate.Location = New System.Drawing.Point(73, 16)
        Me.lblExRate.Name = "lblExRate"
        Me.lblExRate.Size = New System.Drawing.Size(73, 33)
        Me.lblExRate.TabIndex = 3232
        Me.lblExRate.Text = "1560 ks"
        '
        'lblDraft
        '
        Me.lblDraft.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDraft.AutoSize = True
        Me.lblDraft.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblDraft.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDraft.ForeColor = System.Drawing.Color.White
        Me.lblDraft.Location = New System.Drawing.Point(1055, 17)
        Me.lblDraft.Name = "lblDraft"
        Me.lblDraft.Size = New System.Drawing.Size(105, 26)
        Me.lblDraft.TabIndex = 3245
        Me.lblDraft.Text = "ခဏသိမ်းစာရင်း"
        '
        'lblSale
        '
        Me.lblSale.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSale.AutoSize = True
        Me.lblSale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSale.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSale.ForeColor = System.Drawing.Color.White
        Me.lblSale.Location = New System.Drawing.Point(974, 17)
        Me.lblSale.Name = "lblSale"
        Me.lblSale.Size = New System.Drawing.Size(64, 26)
        Me.lblSale.TabIndex = 3248
        Me.lblSale.Text = "အရောင်း"
        '
        'lblReprint
        '
        Me.lblReprint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblReprint.AutoSize = True
        Me.lblReprint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblReprint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReprint.ForeColor = System.Drawing.Color.White
        Me.lblReprint.Location = New System.Drawing.Point(1175, 17)
        Me.lblReprint.Name = "lblReprint"
        Me.lblReprint.Size = New System.Drawing.Size(58, 26)
        Me.lblReprint.TabIndex = 3250
        Me.lblReprint.Text = "Reprint"
        '
        'PnlSaveDraft
        '
        Me.PnlSaveDraft.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PnlSaveDraft.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.PnlSaveDraft.Controls.Add(Me.lblExcel)
        Me.PnlSaveDraft.Controls.Add(Me.lblPrint)
        Me.PnlSaveDraft.Controls.Add(Me.lblPrintSetting)
        Me.PnlSaveDraft.Controls.Add(Me.btnPSetting)
        Me.PnlSaveDraft.Controls.Add(Me.DataGridView7)
        Me.PnlSaveDraft.Controls.Add(Me.btnPrint)
        Me.PnlSaveDraft.Controls.Add(Me.btnExcel)
        Me.PnlSaveDraft.Location = New System.Drawing.Point(280, 0)
        Me.PnlSaveDraft.Name = "PnlSaveDraft"
        Me.PnlSaveDraft.Size = New System.Drawing.Size(539, 65)
        Me.PnlSaveDraft.TabIndex = 3244
        '
        'lblExcel
        '
        Me.lblExcel.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblExcel.AutoSize = True
        Me.lblExcel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblExcel.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblExcel.ForeColor = System.Drawing.Color.White
        Me.lblExcel.Location = New System.Drawing.Point(79, 23)
        Me.lblExcel.Name = "lblExcel"
        Me.lblExcel.Size = New System.Drawing.Size(123, 26)
        Me.lblExcel.TabIndex = 3306
        Me.lblExcel.Text = "Excel သို့ပြောင်းရန်"
        '
        'lblPrint
        '
        Me.lblPrint.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblPrint.AutoSize = True
        Me.lblPrint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPrint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrint.ForeColor = System.Drawing.Color.White
        Me.lblPrint.Location = New System.Drawing.Point(257, 23)
        Me.lblPrint.Name = "lblPrint"
        Me.lblPrint.Size = New System.Drawing.Size(97, 26)
        Me.lblPrint.TabIndex = 3305
        Me.lblPrint.Text = "Print ထုတ်ရန်"
        '
        'lblPrintSetting
        '
        Me.lblPrintSetting.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblPrintSetting.AutoSize = True
        Me.lblPrintSetting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPrintSetting.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrintSetting.ForeColor = System.Drawing.Color.White
        Me.lblPrintSetting.Location = New System.Drawing.Point(409, 23)
        Me.lblPrintSetting.Name = "lblPrintSetting"
        Me.lblPrintSetting.Size = New System.Drawing.Size(92, 26)
        Me.lblPrintSetting.TabIndex = 3304
        Me.lblPrintSetting.Text = "Print Setting"
        '
        'btnPSetting
        '
        Me.btnPSetting.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnPSetting.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnPSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPSetting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPSetting.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnPSetting.Location = New System.Drawing.Point(368, 10)
        Me.btnPSetting.Name = "btnPSetting"
        Me.btnPSetting.Size = New System.Drawing.Size(35, 35)
        Me.btnPSetting.TabIndex = 3303
        Me.btnPSetting.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnPSetting.UseVisualStyleBackColor = False
        '
        'DataGridView7
        '
        Me.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView7.Location = New System.Drawing.Point(414, 61)
        Me.DataGridView7.Name = "DataGridView7"
        Me.DataGridView7.RowHeadersWidth = 51
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridView7.RowTemplate.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.Size = New System.Drawing.Size(25, 17)
        Me.DataGridView7.TabIndex = 3302
        Me.DataGridView7.Visible = False
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnPrint.Location = New System.Drawing.Point(216, 10)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(35, 35)
        Me.btnPrint.TabIndex = 3301
        Me.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnPrint.UseVisualStyleBackColor = False
        '
        'btnExcel
        '
        Me.btnExcel.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnExcel.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnExcel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnExcel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExcel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnExcel.Location = New System.Drawing.Point(38, 10)
        Me.btnExcel.Name = "btnExcel"
        Me.btnExcel.Size = New System.Drawing.Size(35, 35)
        Me.btnExcel.TabIndex = 3300
        Me.btnExcel.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnExcel.UseVisualStyleBackColor = False
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        'btnOption
        '
        Me.btnOption.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.enter_img
        Me.btnOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOption.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOption.Location = New System.Drawing.Point(180, 11)
        Me.btnOption.Name = "btnOption"
        Me.btnOption.Size = New System.Drawing.Size(45, 45)
        Me.btnOption.TabIndex = 3312
        Me.btnOption.TabStop = False
        '
        'btnReprint
        '
        Me.btnReprint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnReprint.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnReprint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnReprint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReprint.Location = New System.Drawing.Point(1169, 46)
        Me.btnReprint.Name = "btnReprint"
        Me.btnReprint.Size = New System.Drawing.Size(75, 11)
        Me.btnReprint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnReprint.TabIndex = 3311
        Me.btnReprint.TabStop = False
        '
        'btnDraft
        '
        Me.btnDraft.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDraft.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnDraft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDraft.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDraft.Location = New System.Drawing.Point(1070, 46)
        Me.btnDraft.Name = "btnDraft"
        Me.btnDraft.Size = New System.Drawing.Size(75, 11)
        Me.btnDraft.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnDraft.TabIndex = 3310
        Me.btnDraft.TabStop = False
        '
        'btnsale
        '
        Me.btnsale.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnsale.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnsale.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnsale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnsale.Location = New System.Drawing.Point(968, 46)
        Me.btnsale.Name = "btnsale"
        Me.btnsale.Size = New System.Drawing.Size(75, 11)
        Me.btnsale.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnsale.TabIndex = 3309
        Me.btnsale.TabStop = False
        '
        'PicExLogo
        '
        Me.PicExLogo.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.US
        Me.PicExLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicExLogo.Location = New System.Drawing.Point(24, 7)
        Me.PicExLogo.Name = "PicExLogo"
        Me.PicExLogo.Size = New System.Drawing.Size(45, 45)
        Me.PicExLogo.TabIndex = 3231
        Me.PicExLogo.TabStop = False
        '
        'UCSaleOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Controls.Add(Me.btnOption)
        Me.Controls.Add(Me.btnReprint)
        Me.Controls.Add(Me.btnDraft)
        Me.Controls.Add(Me.btnsale)
        Me.Controls.Add(Me.lblReprint)
        Me.Controls.Add(Me.lblSale)
        Me.Controls.Add(Me.lblDraft)
        Me.Controls.Add(Me.lblExRate)
        Me.Controls.Add(Me.PicExLogo)
        Me.Controls.Add(Me.PnlSaveDraft)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "UCSaleOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        Me.PnlSaveDraft.ResumeLayout(False)
        Me.PnlSaveDraft.PerformLayout()
        CType(Me.DataGridView7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnReprint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnDraft, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnsale, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicExLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblExRate As Label
    Friend WithEvents PicExLogo As PictureBox
    Friend WithEvents lblDraft As Label
    Friend WithEvents lblSale As Label
    Friend WithEvents lblReprint As Label
    Friend WithEvents PnlSaveDraft As Panel
    Friend WithEvents lblExcel As Label
    Friend WithEvents lblPrint As Label
    Friend WithEvents lblPrintSetting As Label
    Friend WithEvents btnPSetting As Button
    Friend WithEvents DataGridView7 As DataGridView
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnExcel As Button
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents btnsale As PictureBox
    Friend WithEvents btnDraft As PictureBox
    Friend WithEvents btnReprint As PictureBox
    Friend WithEvents btnOption As PictureBox
End Class
