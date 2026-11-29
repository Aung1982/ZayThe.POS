<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCRptOut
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.DataGridView7 = New System.Windows.Forms.DataGridView()
        Me.btnPSetting = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnExcel = New System.Windows.Forms.Button()
        Me.lblSP = New System.Windows.Forms.Label()
        Me.lblSC = New System.Windows.Forms.Label()
        Me.lblInOut = New System.Windows.Forms.Label()
        Me.lblProfit = New System.Windows.Forms.Label()
        Me.lblPrintSetting = New System.Windows.Forms.Label()
        Me.lblPrint = New System.Windows.Forms.Label()
        Me.lblExcel = New System.Windows.Forms.Label()
        Me.btnBuySale = New System.Windows.Forms.PictureBox()
        Me.btnSupCust = New System.Windows.Forms.PictureBox()
        Me.btnInOut = New System.Windows.Forms.PictureBox()
        Me.btnProfit = New System.Windows.Forms.PictureBox()
        CType(Me.DataGridView7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnBuySale, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSupCust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnInOut, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnProfit, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView7
        '
        Me.DataGridView7.AllowUserToAddRows = False
        Me.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.DefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView7.Location = New System.Drawing.Point(385, 9)
        Me.DataGridView7.Name = "DataGridView7"
        Me.DataGridView7.RowHeadersWidth = 51
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.RowsDefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView7.RowTemplate.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.Size = New System.Drawing.Size(25, 17)
        Me.DataGridView7.TabIndex = 3291
        Me.DataGridView7.Visible = False
        '
        'btnPSetting
        '
        Me.btnPSetting.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnPSetting.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnPSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPSetting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPSetting.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnPSetting.Location = New System.Drawing.Point(468, 18)
        Me.btnPSetting.Name = "btnPSetting"
        Me.btnPSetting.Size = New System.Drawing.Size(35, 35)
        Me.btnPSetting.TabIndex = 3292
        Me.btnPSetting.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnPSetting.UseVisualStyleBackColor = False
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnPrint.Location = New System.Drawing.Point(316, 18)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(35, 35)
        Me.btnPrint.TabIndex = 3254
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
        Me.btnExcel.Location = New System.Drawing.Point(138, 18)
        Me.btnExcel.Name = "btnExcel"
        Me.btnExcel.Size = New System.Drawing.Size(35, 35)
        Me.btnExcel.TabIndex = 3253
        Me.btnExcel.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnExcel.UseVisualStyleBackColor = False
        '
        'lblSP
        '
        Me.lblSP.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSP.AutoSize = True
        Me.lblSP.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSP.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSP.ForeColor = System.Drawing.Color.White
        Me.lblSP.Location = New System.Drawing.Point(785, 17)
        Me.lblSP.Name = "lblSP"
        Me.lblSP.Size = New System.Drawing.Size(103, 26)
        Me.lblSP.TabIndex = 3293
        Me.lblSP.Text = "အရောင်းအဝယ်"
        '
        'lblSC
        '
        Me.lblSC.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSC.AutoSize = True
        Me.lblSC.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSC.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSC.ForeColor = System.Drawing.Color.White
        Me.lblSC.Location = New System.Drawing.Point(919, 17)
        Me.lblSC.Name = "lblSC"
        Me.lblSC.Size = New System.Drawing.Size(75, 26)
        Me.lblSC.TabIndex = 3294
        Me.lblSC.Text = "ပေး/ရရန်ရှိ"
        '
        'lblInOut
        '
        Me.lblInOut.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblInOut.AutoSize = True
        Me.lblInOut.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblInOut.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInOut.ForeColor = System.Drawing.Color.White
        Me.lblInOut.Location = New System.Drawing.Point(1034, 17)
        Me.lblInOut.Name = "lblInOut"
        Me.lblInOut.Size = New System.Drawing.Size(90, 26)
        Me.lblInOut.TabIndex = 3295
        Me.lblInOut.Text = "အသုံးစားရိတ်"
        '
        'lblProfit
        '
        Me.lblProfit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblProfit.AutoSize = True
        Me.lblProfit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblProfit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblProfit.ForeColor = System.Drawing.Color.White
        Me.lblProfit.Location = New System.Drawing.Point(1157, 17)
        Me.lblProfit.Name = "lblProfit"
        Me.lblProfit.Size = New System.Drawing.Size(81, 26)
        Me.lblProfit.TabIndex = 3296
        Me.lblProfit.Text = "အရှုံးအမြတ်"
        '
        'lblPrintSetting
        '
        Me.lblPrintSetting.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblPrintSetting.AutoSize = True
        Me.lblPrintSetting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPrintSetting.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrintSetting.ForeColor = System.Drawing.Color.White
        Me.lblPrintSetting.Location = New System.Drawing.Point(509, 31)
        Me.lblPrintSetting.Name = "lblPrintSetting"
        Me.lblPrintSetting.Size = New System.Drawing.Size(92, 26)
        Me.lblPrintSetting.TabIndex = 3297
        Me.lblPrintSetting.Text = "Print Setting"
        '
        'lblPrint
        '
        Me.lblPrint.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblPrint.AutoSize = True
        Me.lblPrint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPrint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrint.ForeColor = System.Drawing.Color.White
        Me.lblPrint.Location = New System.Drawing.Point(357, 31)
        Me.lblPrint.Name = "lblPrint"
        Me.lblPrint.Size = New System.Drawing.Size(97, 26)
        Me.lblPrint.TabIndex = 3298
        Me.lblPrint.Text = "Print ထုတ်ရန်"
        '
        'lblExcel
        '
        Me.lblExcel.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblExcel.AutoSize = True
        Me.lblExcel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblExcel.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblExcel.ForeColor = System.Drawing.Color.White
        Me.lblExcel.Location = New System.Drawing.Point(179, 31)
        Me.lblExcel.Name = "lblExcel"
        Me.lblExcel.Size = New System.Drawing.Size(123, 26)
        Me.lblExcel.TabIndex = 3299
        Me.lblExcel.Text = "Excel သို့ပြောင်းရန်"
        '
        'btnBuySale
        '
        Me.btnBuySale.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBuySale.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnBuySale.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBuySale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBuySale.Location = New System.Drawing.Point(798, 46)
        Me.btnBuySale.Name = "btnBuySale"
        Me.btnBuySale.Size = New System.Drawing.Size(75, 11)
        Me.btnBuySale.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnBuySale.TabIndex = 3308
        Me.btnBuySale.TabStop = False
        '
        'btnSupCust
        '
        Me.btnSupCust.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSupCust.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnSupCust.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSupCust.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSupCust.Location = New System.Drawing.Point(919, 46)
        Me.btnSupCust.Name = "btnSupCust"
        Me.btnSupCust.Size = New System.Drawing.Size(75, 11)
        Me.btnSupCust.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnSupCust.TabIndex = 3309
        Me.btnSupCust.TabStop = False
        '
        'btnInOut
        '
        Me.btnInOut.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnInOut.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnInOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnInOut.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInOut.Location = New System.Drawing.Point(1040, 46)
        Me.btnInOut.Name = "btnInOut"
        Me.btnInOut.Size = New System.Drawing.Size(75, 11)
        Me.btnInOut.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnInOut.TabIndex = 3310
        Me.btnInOut.TabStop = False
        '
        'btnProfit
        '
        Me.btnProfit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnProfit.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnProfit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnProfit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnProfit.Location = New System.Drawing.Point(1161, 46)
        Me.btnProfit.Name = "btnProfit"
        Me.btnProfit.Size = New System.Drawing.Size(75, 11)
        Me.btnProfit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnProfit.TabIndex = 3311
        Me.btnProfit.TabStop = False
        '
        'UCRptOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Controls.Add(Me.btnProfit)
        Me.Controls.Add(Me.btnInOut)
        Me.Controls.Add(Me.btnSupCust)
        Me.Controls.Add(Me.btnBuySale)
        Me.Controls.Add(Me.lblExcel)
        Me.Controls.Add(Me.lblPrint)
        Me.Controls.Add(Me.lblPrintSetting)
        Me.Controls.Add(Me.lblProfit)
        Me.Controls.Add(Me.lblInOut)
        Me.Controls.Add(Me.lblSC)
        Me.Controls.Add(Me.lblSP)
        Me.Controls.Add(Me.btnPSetting)
        Me.Controls.Add(Me.DataGridView7)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnExcel)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCRptOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        CType(Me.DataGridView7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnBuySale, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSupCust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnInOut, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnProfit, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnExcel As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents DataGridView7 As DataGridView
    Friend WithEvents btnPSetting As Button
    Friend WithEvents lblSP As Label
    Friend WithEvents lblSC As Label
    Friend WithEvents lblInOut As Label
    Friend WithEvents lblProfit As Label
    Friend WithEvents lblPrintSetting As Label
    Friend WithEvents lblPrint As Label
    Friend WithEvents lblExcel As Label
    Friend WithEvents btnBuySale As PictureBox
    Friend WithEvents btnSupCust As PictureBox
    Friend WithEvents btnInOut As PictureBox
    Friend WithEvents btnProfit As PictureBox
End Class
