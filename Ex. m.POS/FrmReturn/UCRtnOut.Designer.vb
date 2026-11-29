<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCRtnOut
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UCRtnOut))
        Me.lblEdit = New System.Windows.Forms.Label()
        Me.lblSRtn = New System.Windows.Forms.Label()
        Me.lblPRtn = New System.Windows.Forms.Label()
        Me.lblRcd = New System.Windows.Forms.Label()
        Me.lblExcel = New System.Windows.Forms.Label()
        Me.lblPrint = New System.Windows.Forms.Label()
        Me.lblPrintSetting = New System.Windows.Forms.Label()
        Me.btnPSetting = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnExcel = New System.Windows.Forms.Button()
        Me.DataGridView7 = New System.Windows.Forms.DataGridView()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.btnEdit = New System.Windows.Forms.PictureBox()
        Me.btnSRtn = New System.Windows.Forms.PictureBox()
        Me.btnPRtn = New System.Windows.Forms.PictureBox()
        Me.btnRtnRcd = New System.Windows.Forms.PictureBox()
        CType(Me.DataGridView7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnEdit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSRtn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnPRtn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnRtnRcd, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblEdit
        '
        Me.lblEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblEdit.AutoSize = True
        Me.lblEdit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblEdit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEdit.ForeColor = System.Drawing.Color.White
        Me.lblEdit.Location = New System.Drawing.Point(831, 17)
        Me.lblEdit.Name = "lblEdit"
        Me.lblEdit.Size = New System.Drawing.Size(83, 26)
        Me.lblEdit.TabIndex = 3260
        Me.lblEdit.Text = "ပြင်ဆင်ခြင်း"
        '
        'lblSRtn
        '
        Me.lblSRtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSRtn.AutoSize = True
        Me.lblSRtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSRtn.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSRtn.ForeColor = System.Drawing.Color.White
        Me.lblSRtn.Location = New System.Drawing.Point(941, 17)
        Me.lblSRtn.Name = "lblSRtn"
        Me.lblSRtn.Size = New System.Drawing.Size(103, 26)
        Me.lblSRtn.TabIndex = 3261
        Me.lblSRtn.Text = "အရောင်းပြန်ဝင်"
        '
        'lblPRtn
        '
        Me.lblPRtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPRtn.AutoSize = True
        Me.lblPRtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPRtn.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPRtn.ForeColor = System.Drawing.Color.White
        Me.lblPRtn.Location = New System.Drawing.Point(1071, 17)
        Me.lblPRtn.Name = "lblPRtn"
        Me.lblPRtn.Size = New System.Drawing.Size(81, 26)
        Me.lblPRtn.TabIndex = 3262
        Me.lblPRtn.Text = "အဝယ်ပြန်ပို့"
        '
        'lblRcd
        '
        Me.lblRcd.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblRcd.AutoSize = True
        Me.lblRcd.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblRcd.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRcd.ForeColor = System.Drawing.Color.White
        Me.lblRcd.Location = New System.Drawing.Point(1179, 17)
        Me.lblRcd.Name = "lblRcd"
        Me.lblRcd.Size = New System.Drawing.Size(88, 26)
        Me.lblRcd.TabIndex = 3263
        Me.lblRcd.Text = "မှတ်တမ်းများ"
        '
        'lblExcel
        '
        Me.lblExcel.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblExcel.AutoSize = True
        Me.lblExcel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblExcel.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblExcel.ForeColor = System.Drawing.Color.White
        Me.lblExcel.Location = New System.Drawing.Point(179, 18)
        Me.lblExcel.Name = "lblExcel"
        Me.lblExcel.Size = New System.Drawing.Size(123, 26)
        Me.lblExcel.TabIndex = 3305
        Me.lblExcel.Text = "Excel သို့ပြောင်းရန်"
        '
        'lblPrint
        '
        Me.lblPrint.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblPrint.AutoSize = True
        Me.lblPrint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPrint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrint.ForeColor = System.Drawing.Color.White
        Me.lblPrint.Location = New System.Drawing.Point(355, 18)
        Me.lblPrint.Name = "lblPrint"
        Me.lblPrint.Size = New System.Drawing.Size(97, 26)
        Me.lblPrint.TabIndex = 3304
        Me.lblPrint.Text = "Print ထုတ်ရန်"
        '
        'lblPrintSetting
        '
        Me.lblPrintSetting.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblPrintSetting.AutoSize = True
        Me.lblPrintSetting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPrintSetting.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrintSetting.ForeColor = System.Drawing.Color.White
        Me.lblPrintSetting.Location = New System.Drawing.Point(505, 18)
        Me.lblPrintSetting.Name = "lblPrintSetting"
        Me.lblPrintSetting.Size = New System.Drawing.Size(92, 26)
        Me.lblPrintSetting.TabIndex = 3303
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
        Me.btnPSetting.Location = New System.Drawing.Point(464, 14)
        Me.btnPSetting.Name = "btnPSetting"
        Me.btnPSetting.Size = New System.Drawing.Size(35, 35)
        Me.btnPSetting.TabIndex = 3302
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
        Me.btnPrint.Location = New System.Drawing.Point(314, 14)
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
        Me.btnExcel.Location = New System.Drawing.Point(138, 14)
        Me.btnExcel.Name = "btnExcel"
        Me.btnExcel.Size = New System.Drawing.Size(35, 35)
        Me.btnExcel.TabIndex = 3300
        Me.btnExcel.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnExcel.UseVisualStyleBackColor = False
        '
        'DataGridView7
        '
        Me.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView7.Location = New System.Drawing.Point(30, 26)
        Me.DataGridView7.Name = "DataGridView7"
        Me.DataGridView7.RowHeadersWidth = 51
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridView7.RowTemplate.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.Size = New System.Drawing.Size(25, 17)
        Me.DataGridView7.TabIndex = 3306
        Me.DataGridView7.Visible = False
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
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnEdit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEdit.Location = New System.Drawing.Point(833, 46)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(75, 11)
        Me.btnEdit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnEdit.TabIndex = 3307
        Me.btnEdit.TabStop = False
        '
        'btnSRtn
        '
        Me.btnSRtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSRtn.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnSRtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSRtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSRtn.Location = New System.Drawing.Point(953, 46)
        Me.btnSRtn.Name = "btnSRtn"
        Me.btnSRtn.Size = New System.Drawing.Size(75, 11)
        Me.btnSRtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnSRtn.TabIndex = 3308
        Me.btnSRtn.TabStop = False
        '
        'btnPRtn
        '
        Me.btnPRtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPRtn.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnPRtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPRtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPRtn.Location = New System.Drawing.Point(1072, 46)
        Me.btnPRtn.Name = "btnPRtn"
        Me.btnPRtn.Size = New System.Drawing.Size(75, 11)
        Me.btnPRtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnPRtn.TabIndex = 3309
        Me.btnPRtn.TabStop = False
        '
        'btnRtnRcd
        '
        Me.btnRtnRcd.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRtnRcd.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnRtnRcd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRtnRcd.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRtnRcd.Location = New System.Drawing.Point(1187, 46)
        Me.btnRtnRcd.Name = "btnRtnRcd"
        Me.btnRtnRcd.Size = New System.Drawing.Size(75, 11)
        Me.btnRtnRcd.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnRtnRcd.TabIndex = 3310
        Me.btnRtnRcd.TabStop = False
        '
        'UCRtnOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Controls.Add(Me.btnRtnRcd)
        Me.Controls.Add(Me.btnPRtn)
        Me.Controls.Add(Me.btnSRtn)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.DataGridView7)
        Me.Controls.Add(Me.lblExcel)
        Me.Controls.Add(Me.lblPrint)
        Me.Controls.Add(Me.lblPrintSetting)
        Me.Controls.Add(Me.btnPSetting)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnExcel)
        Me.Controls.Add(Me.lblRcd)
        Me.Controls.Add(Me.lblPRtn)
        Me.Controls.Add(Me.lblSRtn)
        Me.Controls.Add(Me.lblEdit)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCRtnOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        CType(Me.DataGridView7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnEdit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSRtn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnPRtn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnRtnRcd, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblEdit As Label
    Friend WithEvents lblSRtn As Label
    Friend WithEvents lblPRtn As Label
    Friend WithEvents lblRcd As Label
    Friend WithEvents lblExcel As Label
    Friend WithEvents lblPrint As Label
    Friend WithEvents lblPrintSetting As Label
    Friend WithEvents btnPSetting As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnExcel As Button
    Friend WithEvents DataGridView7 As DataGridView
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents btnEdit As PictureBox
    Friend WithEvents btnSRtn As PictureBox
    Friend WithEvents btnPRtn As PictureBox
    Friend WithEvents btnRtnRcd As PictureBox
End Class
