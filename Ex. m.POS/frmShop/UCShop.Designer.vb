<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCShop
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
        Me.components = New System.ComponentModel.Container()
        Me.lblShopName = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblOther = New System.Windows.Forms.Label()
        Me.cboStore = New System.Windows.Forms.ComboBox()
        Me.lblOpening = New System.Windows.Forms.Label()
        Me.txtOpAmt = New System.Windows.Forms.TextBox()
        Me.txtSDate = New System.Windows.Forms.DateTimePicker()
        Me.lblShopDate = New System.Windows.Forms.Label()
        Me.lblStore = New System.Windows.Forms.Label()
        Me.lblCounter = New System.Windows.Forms.Label()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.lblAccount = New System.Windows.Forms.Label()
        Me.cboCounter = New System.Windows.Forms.ComboBox()
        Me.CboUName = New System.Windows.Forms.ComboBox()
        Me.lblExpAmt = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.lblurlShop = New System.Windows.Forms.LinkLabel()
        Me.btnOfftoOn = New System.Windows.Forms.Button()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.lblRegPhNo = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.lblOfflineSale = New System.Windows.Forms.Label()
        Me.lblAcNo = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtAncByShop = New System.Windows.Forms.Label()
        Me.LinkLabel2 = New System.Windows.Forms.LinkLabel()
        Me.lblAccAmt = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblShopName
        '
        Me.lblShopName.AutoSize = True
        Me.lblShopName.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblShopName.Location = New System.Drawing.Point(4, 41)
        Me.lblShopName.Name = "lblShopName"
        Me.lblShopName.Size = New System.Drawing.Size(180, 33)
        Me.lblShopName.TabIndex = 3293
        Me.lblShopName.Text = "အရောင်းအဝယ်စာရင်း"
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Panel1.Location = New System.Drawing.Point(3, 91)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1089, 1)
        Me.Panel1.TabIndex = 3292
        '
        'lblOther
        '
        Me.lblOther.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblOther.AutoSize = True
        Me.lblOther.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOther.Location = New System.Drawing.Point(14, 109)
        Me.lblOther.Name = "lblOther"
        Me.lblOther.Size = New System.Drawing.Size(152, 27)
        Me.lblOther.TabIndex = 3297
        Me.lblOther.Text = "အရောင်းအဝယ်စာရင်း"
        '
        'cboStore
        '
        Me.cboStore.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cboStore.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboStore.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboStore.BackColor = System.Drawing.Color.White
        Me.cboStore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStore.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboStore.ForeColor = System.Drawing.Color.Black
        Me.cboStore.FormattingEnabled = True
        Me.cboStore.Location = New System.Drawing.Point(412, 371)
        Me.cboStore.Name = "cboStore"
        Me.cboStore.Size = New System.Drawing.Size(252, 35)
        Me.cboStore.TabIndex = 3325
        '
        'lblOpening
        '
        Me.lblOpening.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblOpening.AutoSize = True
        Me.lblOpening.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOpening.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblOpening.Location = New System.Drawing.Point(5, 183)
        Me.lblOpening.Name = "lblOpening"
        Me.lblOpening.Size = New System.Drawing.Size(163, 27)
        Me.lblOpening.TabIndex = 3326
        Me.lblOpening.Text = "ကောင်တာစာရင်းဖွင့်ငွေ"
        Me.lblOpening.Visible = False
        '
        'txtOpAmt
        '
        Me.txtOpAmt.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtOpAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOpAmt.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOpAmt.Location = New System.Drawing.Point(412, 249)
        Me.txtOpAmt.Name = "txtOpAmt"
        Me.txtOpAmt.Size = New System.Drawing.Size(252, 40)
        Me.txtOpAmt.TabIndex = 3327
        Me.txtOpAmt.Text = "0"
        Me.txtOpAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtSDate
        '
        Me.txtSDate.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtSDate.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtSDate.Location = New System.Drawing.Point(412, 332)
        Me.txtSDate.Name = "txtSDate"
        Me.txtSDate.Size = New System.Drawing.Size(252, 35)
        Me.txtSDate.TabIndex = 3329
        '
        'lblShopDate
        '
        Me.lblShopDate.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblShopDate.AutoSize = True
        Me.lblShopDate.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblShopDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblShopDate.Location = New System.Drawing.Point(5, 272)
        Me.lblShopDate.Name = "lblShopDate"
        Me.lblShopDate.Size = New System.Drawing.Size(96, 27)
        Me.lblShopDate.TabIndex = 3330
        Me.lblShopDate.Text = "ဆိုင်ဖွင့်ရက်စွဲ"
        Me.lblShopDate.Visible = False
        '
        'lblStore
        '
        Me.lblStore.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblStore.AutoSize = True
        Me.lblStore.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStore.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblStore.Location = New System.Drawing.Point(5, 319)
        Me.lblStore.Name = "lblStore"
        Me.lblStore.Size = New System.Drawing.Size(82, 27)
        Me.lblStore.TabIndex = 3331
        Me.lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ"
        Me.lblStore.Visible = False
        '
        'lblCounter
        '
        Me.lblCounter.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblCounter.AutoSize = True
        Me.lblCounter.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCounter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblCounter.Location = New System.Drawing.Point(5, 366)
        Me.lblCounter.Name = "lblCounter"
        Me.lblCounter.Size = New System.Drawing.Size(81, 27)
        Me.lblCounter.TabIndex = 3332
        Me.lblCounter.Text = "ကောင်တာ"
        Me.lblCounter.Visible = False
        '
        'lblUser
        '
        Me.lblUser.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblUser.AutoSize = True
        Me.lblUser.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblUser.Location = New System.Drawing.Point(5, 413)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(121, 27)
        Me.lblUser.TabIndex = 3333
        Me.lblUser.Text = "အသုံးပြုသူအမည်"
        Me.lblUser.Visible = False
        '
        'lblAccount
        '
        Me.lblAccount.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblAccount.AutoSize = True
        Me.lblAccount.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAccount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblAccount.Location = New System.Drawing.Point(5, 222)
        Me.lblAccount.Name = "lblAccount"
        Me.lblAccount.Size = New System.Drawing.Size(71, 27)
        Me.lblAccount.TabIndex = 3337
        Me.lblAccount.Text = "အ‌ကောင့်"
        Me.lblAccount.Visible = False
        '
        'cboCounter
        '
        Me.cboCounter.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cboCounter.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCounter.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCounter.BackColor = System.Drawing.Color.White
        Me.cboCounter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCounter.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboCounter.ForeColor = System.Drawing.Color.Black
        Me.cboCounter.FormattingEnabled = True
        Me.cboCounter.Location = New System.Drawing.Point(412, 410)
        Me.cboCounter.Name = "cboCounter"
        Me.cboCounter.Size = New System.Drawing.Size(252, 35)
        Me.cboCounter.TabIndex = 3339
        '
        'CboUName
        '
        Me.CboUName.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.CboUName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.CboUName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.CboUName.BackColor = System.Drawing.Color.White
        Me.CboUName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboUName.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboUName.ForeColor = System.Drawing.Color.Black
        Me.CboUName.FormattingEnabled = True
        Me.CboUName.Location = New System.Drawing.Point(412, 449)
        Me.CboUName.Name = "CboUName"
        Me.CboUName.Size = New System.Drawing.Size(252, 35)
        Me.CboUName.TabIndex = 3340
        '
        'lblExpAmt
        '
        Me.lblExpAmt.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblExpAmt.Font = New System.Drawing.Font("Pyidaungsu", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblExpAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblExpAmt.Location = New System.Drawing.Point(872, 545)
        Me.lblExpAmt.Name = "lblExpAmt"
        Me.lblExpAmt.Size = New System.Drawing.Size(164, 39)
        Me.lblExpAmt.TabIndex = 3341
        Me.lblExpAmt.Text = "0.0"
        Me.lblExpAmt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblExpAmt.Visible = False
        '
        'Button4
        '
        Me.Button4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(412, 493)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(252, 35)
        Me.Button4.TabIndex = 3363
        Me.Button4.Text = "Login"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(1039, 557)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(28, 27)
        Me.Label10.TabIndex = 3374
        Me.Label10.Text = "Ks"
        Me.Label10.Visible = False
        '
        'lblurlShop
        '
        Me.lblurlShop.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblurlShop.AutoSize = True
        Me.lblurlShop.Location = New System.Drawing.Point(1016, 394)
        Me.lblurlShop.Name = "lblurlShop"
        Me.lblurlShop.Size = New System.Drawing.Size(57, 21)
        Me.lblurlShop.TabIndex = 3395
        Me.lblurlShop.TabStop = True
        Me.lblurlShop.Text = "copy link"
        Me.lblurlShop.Visible = False
        '
        'btnOfftoOn
        '
        Me.btnOfftoOn.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnOfftoOn.BackColor = System.Drawing.Color.Red
        Me.btnOfftoOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOfftoOn.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOfftoOn.ForeColor = System.Drawing.Color.Yellow
        Me.btnOfftoOn.Location = New System.Drawing.Point(5, 449)
        Me.btnOfftoOn.Name = "btnOfftoOn"
        Me.btnOfftoOn.Size = New System.Drawing.Size(161, 35)
        Me.btnOfftoOn.TabIndex = 3398
        Me.btnOfftoOn.Text = "Offline Sale to Online"
        Me.btnOfftoOn.UseVisualStyleBackColor = False
        Me.btnOfftoOn.Visible = False
        '
        'BackgroundWorker1
        '
        Me.BackgroundWorker1.WorkerReportsProgress = True
        '
        'LinkLabel1
        '
        Me.LinkLabel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Location = New System.Drawing.Point(1013, 370)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(57, 21)
        Me.LinkLabel1.TabIndex = 3402
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "copy link"
        Me.LinkLabel1.Visible = False
        '
        'lblRegPhNo
        '
        Me.lblRegPhNo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblRegPhNo.AutoSize = True
        Me.lblRegPhNo.BackColor = System.Drawing.Color.White
        Me.lblRegPhNo.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblRegPhNo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblRegPhNo.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblRegPhNo.Location = New System.Drawing.Point(181, 563)
        Me.lblRegPhNo.Name = "lblRegPhNo"
        Me.lblRegPhNo.Size = New System.Drawing.Size(190, 44)
        Me.lblRegPhNo.TabIndex = 3403
        Me.lblRegPhNo.Text = "Please call to register your shop " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "091234567 0943244321"
        '
        'Timer1
        '
        Me.Timer1.Interval = 60000
        '
        'lblOfflineSale
        '
        Me.lblOfflineSale.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblOfflineSale.AutoSize = True
        Me.lblOfflineSale.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOfflineSale.ForeColor = System.Drawing.Color.Red
        Me.lblOfflineSale.Location = New System.Drawing.Point(40, 457)
        Me.lblOfflineSale.Name = "lblOfflineSale"
        Me.lblOfflineSale.Size = New System.Drawing.Size(0, 22)
        Me.lblOfflineSale.TabIndex = 3404
        '
        'lblAcNo
        '
        Me.lblAcNo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblAcNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblAcNo.Font = New System.Drawing.Font("Pyidaungsu", 12.0!)
        Me.lblAcNo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblAcNo.Location = New System.Drawing.Point(412, 293)
        Me.lblAcNo.Name = "lblAcNo"
        Me.lblAcNo.ReadOnly = True
        Me.lblAcNo.Size = New System.Drawing.Size(252, 35)
        Me.lblAcNo.TabIndex = 3411
        Me.lblAcNo.Text = "A012347586"
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial Narrow", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(461, 218)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(159, 25)
        Me.Label1.TabIndex = 3413
        Me.Label1.Text = "Standard Version"
        '
        'Panel3
        '
        Me.Panel3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Panel3.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.eseller
        Me.Panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel3.Location = New System.Drawing.Point(490, 109)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(104, 104)
        Me.Panel3.TabIndex = 3412
        '
        'Panel2
        '
        Me.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.Panel2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Panel2.Location = New System.Drawing.Point(412, 493)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(252, 35)
        Me.Panel2.TabIndex = 3410
        '
        'txtAncByShop
        '
        Me.txtAncByShop.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtAncByShop.BackColor = System.Drawing.Color.White
        Me.txtAncByShop.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAncByShop.ForeColor = System.Drawing.Color.Black
        Me.txtAncByShop.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtAncByShop.Location = New System.Drawing.Point(0, 543)
        Me.txtAncByShop.Name = "txtAncByShop"
        Me.txtAncByShop.Size = New System.Drawing.Size(1092, 26)
        Me.txtAncByShop.TabIndex = 3414
        Me.txtAncByShop.Text = "Please call to register your shop 091234567 0943244321"
        Me.txtAncByShop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LinkLabel2
        '
        Me.LinkLabel2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.LinkLabel2.AutoSize = True
        Me.LinkLabel2.Location = New System.Drawing.Point(4, 589)
        Me.LinkLabel2.Name = "LinkLabel2"
        Me.LinkLabel2.Size = New System.Drawing.Size(88, 21)
        Me.LinkLabel2.TabIndex = 3417
        Me.LinkLabel2.TabStop = True
        Me.LinkLabel2.Text = "Manual update"
        '
        'lblAccAmt
        '
        Me.lblAccAmt.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblAccAmt.AutoSize = True
        Me.lblAccAmt.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAccAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblAccAmt.Location = New System.Drawing.Point(691, 557)
        Me.lblAccAmt.Name = "lblAccAmt"
        Me.lblAccAmt.Size = New System.Drawing.Size(183, 27)
        Me.lblAccAmt.TabIndex = 3335
        Me.lblAccAmt.Text = "ငွေဖြည့်အကောင့်လက်ကျန်"
        Me.lblAccAmt.Visible = False
        '
        'UCShop
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.LinkLabel2)
        Me.Controls.Add(Me.txtAncByShop)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.lblAcNo)
        Me.Controls.Add(Me.lblOfflineSale)
        Me.Controls.Add(Me.lblRegPhNo)
        Me.Controls.Add(Me.LinkLabel1)
        Me.Controls.Add(Me.btnOfftoOn)
        Me.Controls.Add(Me.lblurlShop)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.lblExpAmt)
        Me.Controls.Add(Me.CboUName)
        Me.Controls.Add(Me.cboCounter)
        Me.Controls.Add(Me.lblAccount)
        Me.Controls.Add(Me.lblAccAmt)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.lblCounter)
        Me.Controls.Add(Me.lblStore)
        Me.Controls.Add(Me.lblShopDate)
        Me.Controls.Add(Me.txtSDate)
        Me.Controls.Add(Me.txtOpAmt)
        Me.Controls.Add(Me.lblOpening)
        Me.Controls.Add(Me.cboStore)
        Me.Controls.Add(Me.lblOther)
        Me.Controls.Add(Me.lblShopName)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Panel2)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCShop"
        Me.Size = New System.Drawing.Size(1092, 612)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblShopName As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblOther As Label
    Friend WithEvents cboStore As ComboBox
    Friend WithEvents lblOpening As Label
    Friend WithEvents txtOpAmt As TextBox
    Friend WithEvents txtSDate As DateTimePicker
    Friend WithEvents lblShopDate As Label
    Friend WithEvents lblStore As Label
    Friend WithEvents lblCounter As Label
    Friend WithEvents lblUser As Label
    Friend WithEvents lblAccount As Label
    Friend WithEvents cboCounter As ComboBox
    Friend WithEvents CboUName As ComboBox
    Friend WithEvents lblExpAmt As Label
    Friend WithEvents Button4 As Button
    Friend WithEvents Label10 As Label
    Friend WithEvents lblurlShop As LinkLabel
    Friend WithEvents btnOfftoOn As Button
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents lblRegPhNo As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents lblOfflineSale As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblAcNo As TextBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents txtAncByShop As Label
    Friend WithEvents LinkLabel2 As LinkLabel
    Friend WithEvents lblAccAmt As Label
End Class
