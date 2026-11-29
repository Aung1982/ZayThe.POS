<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCRptBalance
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.lblProfit = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cboStore = New System.Windows.Forms.ComboBox()
        Me.btnProfit = New System.Windows.Forms.Button()
        Me.txtEDate = New System.Windows.Forms.DateTimePicker()
        Me.txtSDate = New System.Windows.Forms.DateTimePicker()
        Me.btnBalance = New System.Windows.Forms.Button()
        Me.PnlProfitLoss = New System.Windows.Forms.Panel()
        Me.txtDMTotal = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtTotal = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtOthIn = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtProfit = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtFix = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtExpense = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtGp = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtCOGS = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtSellAmt = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.DgvBalance = New System.Windows.Forms.DataGridView()
        Me.ID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cboMonth = New System.Windows.Forms.ComboBox()
        Me.cboYear = New System.Windows.Forms.ComboBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.PicrEDate = New System.Windows.Forms.PictureBox()
        Me.PicrSDate = New System.Windows.Forms.PictureBox()
        Me.cboType = New System.Windows.Forms.ComboBox()
        Me.PnlProfitLoss.SuspendLayout()
        CType(Me.DgvBalance, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicrEDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicrSDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblProfit
        '
        Me.lblProfit.AutoSize = True
        Me.lblProfit.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.lblProfit.Location = New System.Drawing.Point(384, 4)
        Me.lblProfit.Name = "lblProfit"
        Me.lblProfit.Size = New System.Drawing.Size(0, 33)
        Me.lblProfit.TabIndex = 3372
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(4, 41)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(205, 33)
        Me.lblTitle.TabIndex = 3361
        Me.lblTitle.Text = "အရှုံးအမြတ်နှင့်စာရင်းချုပ်"
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Panel1.Location = New System.Drawing.Point(3, 90)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1089, 2)
        Me.Panel1.TabIndex = 3360
        '
        'cboStore
        '
        Me.cboStore.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cboStore.BackColor = System.Drawing.Color.White
        Me.cboStore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStore.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboStore.ForeColor = System.Drawing.Color.Black
        Me.cboStore.FormattingEnabled = True
        Me.cboStore.Items.AddRange(New Object() {"ဘောက်ချာနံပါတ်"})
        Me.cboStore.Location = New System.Drawing.Point(501, 95)
        Me.cboStore.Name = "cboStore"
        Me.cboStore.Size = New System.Drawing.Size(156, 34)
        Me.cboStore.TabIndex = 3363
        '
        'btnProfit
        '
        Me.btnProfit.BackColor = System.Drawing.Color.White
        Me.btnProfit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnProfit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProfit.ForeColor = System.Drawing.Color.Black
        Me.btnProfit.Location = New System.Drawing.Point(649, 19)
        Me.btnProfit.Name = "btnProfit"
        Me.btnProfit.Size = New System.Drawing.Size(110, 35)
        Me.btnProfit.TabIndex = 3364
        Me.btnProfit.Text = "အရှုံးအမြတ်"
        Me.btnProfit.UseVisualStyleBackColor = False
        Me.btnProfit.Visible = False
        '
        'txtEDate
        '
        Me.txtEDate.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtEDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtEDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEDate.Location = New System.Drawing.Point(842, 96)
        Me.txtEDate.Name = "txtEDate"
        Me.txtEDate.Size = New System.Drawing.Size(110, 33)
        Me.txtEDate.TabIndex = 3371
        '
        'txtSDate
        '
        Me.txtSDate.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtSDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtSDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtSDate.Location = New System.Drawing.Point(695, 96)
        Me.txtSDate.Name = "txtSDate"
        Me.txtSDate.Size = New System.Drawing.Size(110, 33)
        Me.txtSDate.TabIndex = 3370
        '
        'btnBalance
        '
        Me.btnBalance.BackColor = System.Drawing.Color.White
        Me.btnBalance.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBalance.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBalance.ForeColor = System.Drawing.Color.Black
        Me.btnBalance.Location = New System.Drawing.Point(762, 19)
        Me.btnBalance.Name = "btnBalance"
        Me.btnBalance.Size = New System.Drawing.Size(140, 35)
        Me.btnBalance.TabIndex = 3365
        Me.btnBalance.Text = "လက်ကျန်ရှင်းတမ်း"
        Me.btnBalance.UseVisualStyleBackColor = False
        Me.btnBalance.Visible = False
        '
        'PnlProfitLoss
        '
        Me.PnlProfitLoss.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PnlProfitLoss.Controls.Add(Me.txtDMTotal)
        Me.PnlProfitLoss.Controls.Add(Me.Label11)
        Me.PnlProfitLoss.Controls.Add(Me.Label5)
        Me.PnlProfitLoss.Controls.Add(Me.txtTotal)
        Me.PnlProfitLoss.Controls.Add(Me.Label8)
        Me.PnlProfitLoss.Controls.Add(Me.Label1)
        Me.PnlProfitLoss.Controls.Add(Me.txtOthIn)
        Me.PnlProfitLoss.Controls.Add(Me.Label3)
        Me.PnlProfitLoss.Controls.Add(Me.Label19)
        Me.PnlProfitLoss.Controls.Add(Me.Label18)
        Me.PnlProfitLoss.Controls.Add(Me.txtProfit)
        Me.PnlProfitLoss.Controls.Add(Me.Label17)
        Me.PnlProfitLoss.Controls.Add(Me.txtFix)
        Me.PnlProfitLoss.Controls.Add(Me.Label15)
        Me.PnlProfitLoss.Controls.Add(Me.txtExpense)
        Me.PnlProfitLoss.Controls.Add(Me.Label13)
        Me.PnlProfitLoss.Controls.Add(Me.txtGp)
        Me.PnlProfitLoss.Controls.Add(Me.Label9)
        Me.PnlProfitLoss.Controls.Add(Me.txtCOGS)
        Me.PnlProfitLoss.Controls.Add(Me.Label6)
        Me.PnlProfitLoss.Controls.Add(Me.txtSellAmt)
        Me.PnlProfitLoss.Controls.Add(Me.Label2)
        Me.PnlProfitLoss.Controls.Add(Me.lblProfit)
        Me.PnlProfitLoss.Location = New System.Drawing.Point(115, 140)
        Me.PnlProfitLoss.Name = "PnlProfitLoss"
        Me.PnlProfitLoss.Size = New System.Drawing.Size(851, 472)
        Me.PnlProfitLoss.TabIndex = 3374
        '
        'txtDMTotal
        '
        Me.txtDMTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDMTotal.Location = New System.Drawing.Point(437, 220)
        Me.txtDMTotal.Name = "txtDMTotal"
        Me.txtDMTotal.Size = New System.Drawing.Size(171, 33)
        Me.txtDMTotal.TabIndex = 3394
        Me.txtDMTotal.Text = "0.0"
        Me.txtDMTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(214, 224)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(163, 26)
        Me.Label11.TabIndex = 3393
        Me.Label11.Text = "ဆိုင်သုံးနှင့် အပျက်တန်ဘိုး"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(218, 440)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(543, 26)
        Me.Label5.TabIndex = 3392
        Me.Label5.Text = "ဆိုင်လက်ကျန်အရေတွက်တွင် (-) အနုတ်များရှိနေလျင် အရှုံးအမြတ်နှင့်စာရင်းချုပ် မမှန်န" &
    "ိုင်ပါ။"
        '
        'txtTotal
        '
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.Location = New System.Drawing.Point(438, 404)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(171, 33)
        Me.txtTotal.TabIndex = 3391
        Me.txtTotal.Text = "0.0"
        Me.txtTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(215, 408)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(119, 26)
        Me.Label8.TabIndex = 3390
        Me.Label8.Text = "အသားတင်အမြတ်"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(215, 376)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(364, 27)
        Me.Label1.TabIndex = 3389
        Me.Label1.Text = "____________________________________________"
        '
        'txtOthIn
        '
        Me.txtOthIn.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOthIn.Location = New System.Drawing.Point(438, 349)
        Me.txtOthIn.Name = "txtOthIn"
        Me.txtOthIn.Size = New System.Drawing.Size(171, 33)
        Me.txtOthIn.TabIndex = 3388
        Me.txtOthIn.Text = "0.0"
        Me.txtOthIn.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(215, 353)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(85, 26)
        Me.Label3.TabIndex = 3387
        Me.Label3.Text = "အခြားဝင်ငွေ"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(218, 287)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(364, 27)
        Me.Label19.TabIndex = 3386
        Me.Label19.Text = "____________________________________________"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(218, 107)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(364, 27)
        Me.Label18.TabIndex = 3385
        Me.Label18.Text = "____________________________________________"
        '
        'txtProfit
        '
        Me.txtProfit.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProfit.Location = New System.Drawing.Point(438, 314)
        Me.txtProfit.Name = "txtProfit"
        Me.txtProfit.Size = New System.Drawing.Size(171, 33)
        Me.txtProfit.TabIndex = 3384
        Me.txtProfit.Text = "0.0"
        Me.txtProfit.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(215, 318)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(81, 26)
        Me.Label17.TabIndex = 3383
        Me.Label17.Text = "အရှုံးအမြတ်"
        '
        'txtFix
        '
        Me.txtFix.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFix.Location = New System.Drawing.Point(438, 260)
        Me.txtFix.Name = "txtFix"
        Me.txtFix.Size = New System.Drawing.Size(171, 33)
        Me.txtFix.TabIndex = 3382
        Me.txtFix.Text = "0.0"
        Me.txtFix.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(215, 264)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(167, 26)
        Me.Label15.TabIndex = 3381
        Me.Label15.Text = "လစဉ်ပုံသေကုန်ကျစားရိတ်"
        '
        'txtExpense
        '
        Me.txtExpense.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpense.Location = New System.Drawing.Point(438, 182)
        Me.txtExpense.Name = "txtExpense"
        Me.txtExpense.Size = New System.Drawing.Size(171, 33)
        Me.txtExpense.TabIndex = 3380
        Me.txtExpense.Text = "0.0"
        Me.txtExpense.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(215, 186)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(90, 26)
        Me.Label13.TabIndex = 3379
        Me.Label13.Text = "အသုံးစားရိတ်"
        '
        'txtGp
        '
        Me.txtGp.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGp.Location = New System.Drawing.Point(438, 139)
        Me.txtGp.Name = "txtGp"
        Me.txtGp.Size = New System.Drawing.Size(171, 33)
        Me.txtGp.TabIndex = 3378
        Me.txtGp.Text = "0.0"
        Me.txtGp.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(215, 143)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(100, 26)
        Me.Label9.TabIndex = 3377
        Me.Label9.Text = "အကြမ်းအမြတ်"
        '
        'txtCOGS
        '
        Me.txtCOGS.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCOGS.Location = New System.Drawing.Point(438, 75)
        Me.txtCOGS.Name = "txtCOGS"
        Me.txtCOGS.Size = New System.Drawing.Size(171, 33)
        Me.txtCOGS.TabIndex = 3376
        Me.txtCOGS.Text = "0.0"
        Me.txtCOGS.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(215, 79)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(154, 26)
        Me.Label6.TabIndex = 3375
        Me.Label6.Text = "ကုန်ပစ္စည်းအရင်းတန်ဘိုး"
        '
        'txtSellAmt
        '
        Me.txtSellAmt.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSellAmt.Location = New System.Drawing.Point(438, 32)
        Me.txtSellAmt.Name = "txtSellAmt"
        Me.txtSellAmt.Size = New System.Drawing.Size(171, 33)
        Me.txtSellAmt.TabIndex = 3374
        Me.txtSellAmt.Text = "0.0"
        Me.txtSellAmt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(215, 36)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(129, 26)
        Me.Label2.TabIndex = 3373
        Me.Label2.Text = "စုစုပေါင်းရောင်းရငွေ"
        '
        'DgvBalance
        '
        Me.DgvBalance.AllowUserToAddRows = False
        Me.DgvBalance.AllowUserToDeleteRows = False
        Me.DgvBalance.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DgvBalance.BackgroundColor = System.Drawing.Color.White
        Me.DgvBalance.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvBalance.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DgvBalance.ColumnHeadersHeight = 50
        Me.DgvBalance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DgvBalance.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ID, Me.Column2, Me.Column1, Me.Column3})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DgvBalance.DefaultCellStyle = DataGridViewCellStyle3
        Me.DgvBalance.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DgvBalance.EnableHeadersVisualStyles = False
        Me.DgvBalance.GridColor = System.Drawing.Color.White
        Me.DgvBalance.Location = New System.Drawing.Point(3, 135)
        Me.DgvBalance.Name = "DgvBalance"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvBalance.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.DgvBalance.RowHeadersVisible = False
        Me.DgvBalance.RowHeadersWidth = 62
        Me.DgvBalance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvBalance.Size = New System.Drawing.Size(151, 474)
        Me.DgvBalance.TabIndex = 3375
        '
        'ID
        '
        Me.ID.HeaderText = "စဉ်"
        Me.ID.Name = "ID"
        Me.ID.Width = 50
        '
        'Column2
        '
        Me.Column2.HeaderText = "အကြောင်းအရာ"
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 500
        '
        'Column1
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        Me.Column1.DefaultCellStyle = DataGridViewCellStyle2
        Me.Column1.HeaderText = "Amount"
        Me.Column1.Name = "Column1"
        Me.Column1.Width = 200
        '
        'Column3
        '
        Me.Column3.HeaderText = "ဆိုင်/ဆိုင်ခွဲ"
        Me.Column3.Name = "Column3"
        Me.Column3.Width = 200
        '
        'cboMonth
        '
        Me.cboMonth.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cboMonth.BackColor = System.Drawing.Color.White
        Me.cboMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMonth.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboMonth.ForeColor = System.Drawing.Color.Black
        Me.cboMonth.FormattingEnabled = True
        Me.cboMonth.Items.AddRange(New Object() {"", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12"})
        Me.cboMonth.Location = New System.Drawing.Point(380, 95)
        Me.cboMonth.Name = "cboMonth"
        Me.cboMonth.Size = New System.Drawing.Size(117, 34)
        Me.cboMonth.TabIndex = 3376
        '
        'cboYear
        '
        Me.cboYear.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cboYear.BackColor = System.Drawing.Color.White
        Me.cboYear.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboYear.ForeColor = System.Drawing.Color.Black
        Me.cboYear.FormattingEnabled = True
        Me.cboYear.Items.AddRange(New Object() {"2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030"})
        Me.cboYear.Location = New System.Drawing.Point(260, 95)
        Me.cboYear.Name = "cboYear"
        Me.cboYear.Size = New System.Drawing.Size(117, 34)
        Me.cboYear.TabIndex = 3377
        '
        'PictureBox2
        '
        Me.PictureBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox2.Location = New System.Drawing.Point(558, 41)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(30, 34)
        Me.PictureBox2.TabIndex = 3404
        Me.PictureBox2.TabStop = False
        '
        'PictureBox4
        '
        Me.PictureBox4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PictureBox4.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.enter_img
        Me.PictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox4.Location = New System.Drawing.Point(956, 94)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(36, 36)
        Me.PictureBox4.TabIndex = 3465
        Me.PictureBox4.TabStop = False
        '
        'PicrEDate
        '
        Me.PicrEDate.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PicrEDate.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.calender
        Me.PicrEDate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicrEDate.Location = New System.Drawing.Point(808, 96)
        Me.PicrEDate.Name = "PicrEDate"
        Me.PicrEDate.Size = New System.Drawing.Size(32, 32)
        Me.PicrEDate.TabIndex = 3464
        Me.PicrEDate.TabStop = False
        '
        'PicrSDate
        '
        Me.PicrSDate.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PicrSDate.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.calender
        Me.PicrSDate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicrSDate.Location = New System.Drawing.Point(661, 96)
        Me.PicrSDate.Name = "PicrSDate"
        Me.PicrSDate.Size = New System.Drawing.Size(32, 32)
        Me.PicrSDate.TabIndex = 3463
        Me.PicrSDate.TabStop = False
        '
        'cboType
        '
        Me.cboType.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cboType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboType.BackColor = System.Drawing.Color.White
        Me.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboType.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboType.ForeColor = System.Drawing.Color.Black
        Me.cboType.FormattingEnabled = True
        Me.cboType.Items.AddRange(New Object() {"အရှုံးအမြတ်", "လက်ကျန်ရှင်းတမ်း"})
        Me.cboType.Location = New System.Drawing.Point(124, 96)
        Me.cboType.Name = "cboType"
        Me.cboType.Size = New System.Drawing.Size(132, 34)
        Me.cboType.TabIndex = 3484
        '
        'UCRptBalance
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.cboType)
        Me.Controls.Add(Me.PictureBox4)
        Me.Controls.Add(Me.PicrEDate)
        Me.Controls.Add(Me.PicrSDate)
        Me.Controls.Add(Me.PnlProfitLoss)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.cboYear)
        Me.Controls.Add(Me.cboMonth)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.cboStore)
        Me.Controls.Add(Me.btnProfit)
        Me.Controls.Add(Me.txtEDate)
        Me.Controls.Add(Me.txtSDate)
        Me.Controls.Add(Me.btnBalance)
        Me.Controls.Add(Me.DgvBalance)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCRptBalance"
        Me.Size = New System.Drawing.Size(1092, 612)
        Me.PnlProfitLoss.ResumeLayout(False)
        Me.PnlProfitLoss.PerformLayout()
        CType(Me.DgvBalance, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicrEDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicrSDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblProfit As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents cboStore As ComboBox
    Friend WithEvents btnProfit As Button
    Friend WithEvents txtEDate As DateTimePicker
    Friend WithEvents txtSDate As DateTimePicker
    Friend WithEvents btnBalance As Button
    Friend WithEvents PnlProfitLoss As Panel
    Friend WithEvents Label19 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents txtProfit As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents txtFix As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents txtExpense As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents txtGp As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtCOGS As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtSellAmt As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents DgvBalance As DataGridView
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents cboMonth As ComboBox
    Friend WithEvents txtOthIn As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTotal As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents cboYear As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents txtDMTotal As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PicrEDate As PictureBox
    Friend WithEvents PicrSDate As PictureBox
    Friend WithEvents cboType As ComboBox
End Class
