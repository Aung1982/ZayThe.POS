<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_POut2
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UC_POut2))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.lblExRate = New System.Windows.Forms.Label()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.lblDraft = New System.Windows.Forms.Label()
        Me.lblSup = New System.Windows.Forms.Label()
        Me.lblPurchase = New System.Windows.Forms.Label()
        Me.PnlPDraft = New System.Windows.Forms.Panel()
        Me.lblExcel = New System.Windows.Forms.Label()
        Me.lblPrint = New System.Windows.Forms.Label()
        Me.lblPrintSetting = New System.Windows.Forms.Label()
        Me.btnPSetting = New System.Windows.Forms.Button()
        Me.DataGridView7 = New System.Windows.Forms.DataGridView()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnExcel = New System.Windows.Forms.Button()
        Me.btnSupplier = New System.Windows.Forms.PictureBox()
        Me.btnDraft = New System.Windows.Forms.PictureBox()
        Me.btnPurchase = New System.Windows.Forms.PictureBox()
        Me.PicExLogo = New System.Windows.Forms.PictureBox()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        Me.PnlPDraft.SuspendLayout()
        CType(Me.DataGridView7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSupplier, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnDraft, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnPurchase, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicExLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblExRate
        '
        Me.lblExRate.AutoSize = True
        Me.lblExRate.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblExRate.ForeColor = System.Drawing.Color.White
        Me.lblExRate.Location = New System.Drawing.Point(73, 20)
        Me.lblExRate.Name = "lblExRate"
        Me.lblExRate.Size = New System.Drawing.Size(73, 33)
        Me.lblExRate.TabIndex = 3231
        Me.lblExRate.Text = "1560 ks"
        '
        'lblSubTotal
        '
        Me.lblSubTotal.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblSubTotal.ForeColor = System.Drawing.Color.White
        Me.lblSubTotal.Location = New System.Drawing.Point(127, 41)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(54, 36)
        Me.lblSubTotal.TabIndex = 3225
        Me.lblSubTotal.Text = "0"
        Me.lblSubTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblSubTotal.Visible = False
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
        'lblDraft
        '
        Me.lblDraft.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDraft.AutoSize = True
        Me.lblDraft.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblDraft.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDraft.ForeColor = System.Drawing.Color.White
        Me.lblDraft.Location = New System.Drawing.Point(1031, 17)
        Me.lblDraft.Name = "lblDraft"
        Me.lblDraft.Size = New System.Drawing.Size(105, 26)
        Me.lblDraft.TabIndex = 3260
        Me.lblDraft.Text = "ခဏသိမ်းစာရင်း"
        '
        'lblSup
        '
        Me.lblSup.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSup.AutoSize = True
        Me.lblSup.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSup.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSup.ForeColor = System.Drawing.Color.White
        Me.lblSup.Location = New System.Drawing.Point(1173, 17)
        Me.lblSup.Name = "lblSup"
        Me.lblSup.Size = New System.Drawing.Size(64, 26)
        Me.lblSup.TabIndex = 3261
        Me.lblSup.Text = "Supplier"
        '
        'lblPurchase
        '
        Me.lblPurchase.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPurchase.AutoSize = True
        Me.lblPurchase.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPurchase.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPurchase.ForeColor = System.Drawing.Color.White
        Me.lblPurchase.Location = New System.Drawing.Point(951, 17)
        Me.lblPurchase.Name = "lblPurchase"
        Me.lblPurchase.Size = New System.Drawing.Size(51, 26)
        Me.lblPurchase.TabIndex = 3265
        Me.lblPurchase.Text = "အဝယ်"
        '
        'PnlPDraft
        '
        Me.PnlPDraft.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PnlPDraft.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.PnlPDraft.Controls.Add(Me.lblExcel)
        Me.PnlPDraft.Controls.Add(Me.lblPrint)
        Me.PnlPDraft.Controls.Add(Me.lblPrintSetting)
        Me.PnlPDraft.Controls.Add(Me.btnPSetting)
        Me.PnlPDraft.Controls.Add(Me.DataGridView7)
        Me.PnlPDraft.Controls.Add(Me.btnPrint)
        Me.PnlPDraft.Controls.Add(Me.btnExcel)
        Me.PnlPDraft.Location = New System.Drawing.Point(280, 0)
        Me.PnlPDraft.Name = "PnlPDraft"
        Me.PnlPDraft.Size = New System.Drawing.Size(539, 65)
        Me.PnlPDraft.TabIndex = 3269
        '
        'lblExcel
        '
        Me.lblExcel.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblExcel.AutoSize = True
        Me.lblExcel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblExcel.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblExcel.ForeColor = System.Drawing.Color.White
        Me.lblExcel.Location = New System.Drawing.Point(79, 25)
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
        Me.lblPrint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblPrint.ForeColor = System.Drawing.Color.White
        Me.lblPrint.Location = New System.Drawing.Point(257, 25)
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
        Me.lblPrintSetting.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblPrintSetting.ForeColor = System.Drawing.Color.White
        Me.lblPrintSetting.Location = New System.Drawing.Point(409, 25)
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
        Me.btnPSetting.Location = New System.Drawing.Point(368, 11)
        Me.btnPSetting.Name = "btnPSetting"
        Me.btnPSetting.Size = New System.Drawing.Size(35, 35)
        Me.btnPSetting.TabIndex = 3303
        Me.btnPSetting.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnPSetting.UseVisualStyleBackColor = False
        '
        'DataGridView7
        '
        Me.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.DefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView7.Location = New System.Drawing.Point(285, 9)
        Me.DataGridView7.Name = "DataGridView7"
        Me.DataGridView7.RowHeadersWidth = 51
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.RowsDefaultCellStyle = DataGridViewCellStyle2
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
        Me.btnPrint.Location = New System.Drawing.Point(216, 11)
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
        Me.btnExcel.Location = New System.Drawing.Point(38, 11)
        Me.btnExcel.Name = "btnExcel"
        Me.btnExcel.Size = New System.Drawing.Size(35, 35)
        Me.btnExcel.TabIndex = 3300
        Me.btnExcel.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnExcel.UseVisualStyleBackColor = False
        '
        'btnSupplier
        '
        Me.btnSupplier.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSupplier.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select_empty
        Me.btnSupplier.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSupplier.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSupplier.Location = New System.Drawing.Point(1169, 46)
        Me.btnSupplier.Name = "btnSupplier"
        Me.btnSupplier.Size = New System.Drawing.Size(75, 11)
        Me.btnSupplier.TabIndex = 3274
        Me.btnSupplier.TabStop = False
        '
        'btnDraft
        '
        Me.btnDraft.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDraft.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select_empty
        Me.btnDraft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDraft.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDraft.Location = New System.Drawing.Point(1049, 46)
        Me.btnDraft.Name = "btnDraft"
        Me.btnDraft.Size = New System.Drawing.Size(75, 11)
        Me.btnDraft.TabIndex = 3273
        Me.btnDraft.TabStop = False
        '
        'btnPurchase
        '
        Me.btnPurchase.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPurchase.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnPurchase.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPurchase.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPurchase.Location = New System.Drawing.Point(941, 46)
        Me.btnPurchase.Name = "btnPurchase"
        Me.btnPurchase.Size = New System.Drawing.Size(75, 11)
        Me.btnPurchase.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnPurchase.TabIndex = 3272
        Me.btnPurchase.TabStop = False
        '
        'PicExLogo
        '
        Me.PicExLogo.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.US
        Me.PicExLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicExLogo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PicExLogo.Location = New System.Drawing.Point(24, 11)
        Me.PicExLogo.Name = "PicExLogo"
        Me.PicExLogo.Size = New System.Drawing.Size(45, 45)
        Me.PicExLogo.TabIndex = 3230
        Me.PicExLogo.TabStop = False
        '
        'btnOption
        '
        Me.btnOption.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.enter_img
        Me.btnOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOption.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOption.Location = New System.Drawing.Point(180, 11)
        Me.btnOption.Name = "btnOption"
        Me.btnOption.Size = New System.Drawing.Size(45, 45)
        Me.btnOption.TabIndex = 3313
        Me.btnOption.TabStop = False
        '
        'UC_POut2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Controls.Add(Me.btnOption)
        Me.Controls.Add(Me.btnSupplier)
        Me.Controls.Add(Me.btnDraft)
        Me.Controls.Add(Me.btnPurchase)
        Me.Controls.Add(Me.lblPurchase)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Controls.Add(Me.lblSup)
        Me.Controls.Add(Me.lblDraft)
        Me.Controls.Add(Me.lblExRate)
        Me.Controls.Add(Me.PicExLogo)
        Me.Controls.Add(Me.PnlPDraft)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UC_POut2"
        Me.Size = New System.Drawing.Size(1280, 65)
        Me.PnlPDraft.ResumeLayout(False)
        Me.PnlPDraft.PerformLayout()
        CType(Me.DataGridView7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSupplier, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnDraft, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnPurchase, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicExLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblExRate As Label
    Friend WithEvents PicExLogo As PictureBox
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents lblDraft As Label
    Friend WithEvents lblSup As Label
    Friend WithEvents lblPurchase As Label
    Friend WithEvents PnlPDraft As Panel
    Friend WithEvents lblExcel As Label
    Friend WithEvents lblPrint As Label
    Friend WithEvents lblPrintSetting As Label
    Friend WithEvents btnPSetting As Button
    Friend WithEvents DataGridView7 As DataGridView
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnExcel As Button
    Friend WithEvents btnSupplier As PictureBox
    Friend WithEvents btnDraft As PictureBox
    Friend WithEvents btnPurchase As PictureBox
    Friend WithEvents btnOption As PictureBox
End Class
