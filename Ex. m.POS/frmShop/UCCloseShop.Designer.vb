<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCCloseShop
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
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblShopDate = New System.Windows.Forms.Label()
        Me.lblOpening = New System.Windows.Forms.Label()
        Me.lblShop = New System.Windows.Forms.Label()
        Me.lblCounter = New System.Windows.Forms.Label()
        Me.lblCashire = New System.Windows.Forms.Label()
        Me.lblInAmt = New System.Windows.Forms.Label()
        Me.lblOutAmt = New System.Windows.Forms.Label()
        Me.lblCtrAmt = New System.Windows.Forms.Label()
        Me.txtOpening = New System.Windows.Forms.Label()
        Me.txtInAmt = New System.Windows.Forms.Label()
        Me.txtOutAmt = New System.Windows.Forms.Label()
        Me.txtBalance = New System.Windows.Forms.Label()
        Me.btnCloseShop = New System.Windows.Forms.Button()
        Me.btnLogOut = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtOutBank = New System.Windows.Forms.Label()
        Me.lblInBank = New System.Windows.Forms.Label()
        Me.txtInBank = New System.Windows.Forms.Label()
        Me.lblOutBank = New System.Windows.Forms.Label()
        Me.btnSection = New System.Windows.Forms.Button()
        Me.btnDay = New System.Windows.Forms.Button()
        Me.PnlSection = New System.Windows.Forms.Panel()
        Me.PnlDay = New System.Windows.Forms.Panel()
        Me.txtCustOut = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtPAmtCreditC = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtPAmt = New System.Windows.Forms.Label()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.txtTotalOutC = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtTotalOut = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtOthOutC = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtOthOut = New System.Windows.Forms.Label()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.txtIn6 = New System.Windows.Forms.Label()
        Me.txtIn8 = New System.Windows.Forms.Label()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.txtIn7 = New System.Windows.Forms.Label()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtSupOut = New System.Windows.Forms.Label()
        Me.txtPAmtCash = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txtPAmtCredit = New System.Windows.Forms.Label()
        Me.txtPAmtC = New System.Windows.Forms.Label()
        Me.txtPAmtBank = New System.Windows.Forms.Label()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.txtSupOutC = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtIn5 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtIn2 = New System.Windows.Forms.Label()
        Me.txtIn4 = New System.Windows.Forms.Label()
        Me.txtIn3 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtIn9 = New System.Windows.Forms.Label()
        Me.txtIn1 = New System.Windows.Forms.Label()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.PnlSection.SuspendLayout()
        Me.PnlDay.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTotal
        '
        Me.lblTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTotal.Font = New System.Drawing.Font("Pyidaungsu", 32.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.Location = New System.Drawing.Point(683, 24)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(358, 63)
        Me.lblTotal.TabIndex = 3355
        Me.lblTotal.Text = "0"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(790, 1)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 27)
        Me.Label2.TabIndex = 3354
        Me.Label2.Text = "Total"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(4, 42)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(102, 33)
        Me.lblTitle.TabIndex = 3353
        Me.lblTitle.Text = "ဆိုင်ပိတ်ရန်"
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Panel1.Location = New System.Drawing.Point(3, 91)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1089, 1)
        Me.Panel1.TabIndex = 3352
        '
        'lblShopDate
        '
        Me.lblShopDate.AutoSize = True
        Me.lblShopDate.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblShopDate.ForeColor = System.Drawing.Color.Blue
        Me.lblShopDate.Location = New System.Drawing.Point(10, 147)
        Me.lblShopDate.Name = "lblShopDate"
        Me.lblShopDate.Size = New System.Drawing.Size(80, 27)
        Me.lblShopDate.TabIndex = 3359
        Me.lblShopDate.Text = "30/7/2021"
        '
        'lblOpening
        '
        Me.lblOpening.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblOpening.AutoSize = True
        Me.lblOpening.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOpening.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblOpening.Location = New System.Drawing.Point(68, 38)
        Me.lblOpening.Name = "lblOpening"
        Me.lblOpening.Size = New System.Drawing.Size(86, 26)
        Me.lblOpening.TabIndex = 3356
        Me.lblOpening.Text = "စာရင်းဖွင့်ငွေ"
        '
        'lblShop
        '
        Me.lblShop.AutoSize = True
        Me.lblShop.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblShop.ForeColor = System.Drawing.Color.Blue
        Me.lblShop.Location = New System.Drawing.Point(10, 185)
        Me.lblShop.Name = "lblShop"
        Me.lblShop.Size = New System.Drawing.Size(75, 27)
        Me.lblShop.TabIndex = 3360
        Me.lblShop.Text = "ဆိုင်ခွဲ (၁)"
        '
        'lblCounter
        '
        Me.lblCounter.AutoSize = True
        Me.lblCounter.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCounter.ForeColor = System.Drawing.Color.Blue
        Me.lblCounter.Location = New System.Drawing.Point(10, 223)
        Me.lblCounter.Name = "lblCounter"
        Me.lblCounter.Size = New System.Drawing.Size(107, 27)
        Me.lblCounter.TabIndex = 3361
        Me.lblCounter.Text = "ကောင်တာ (၁)"
        '
        'lblCashire
        '
        Me.lblCashire.AutoSize = True
        Me.lblCashire.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCashire.ForeColor = System.Drawing.Color.Blue
        Me.lblCashire.Location = New System.Drawing.Point(10, 261)
        Me.lblCashire.Name = "lblCashire"
        Me.lblCashire.Size = New System.Drawing.Size(86, 27)
        Me.lblCashire.TabIndex = 3362
        Me.lblCashire.Text = "မောင်မောင်"
        '
        'lblInAmt
        '
        Me.lblInAmt.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblInAmt.AutoSize = True
        Me.lblInAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblInAmt.Location = New System.Drawing.Point(68, 97)
        Me.lblInAmt.Name = "lblInAmt"
        Me.lblInAmt.Size = New System.Drawing.Size(100, 26)
        Me.lblInAmt.TabIndex = 3363
        Me.lblInAmt.Text = "ဝင်ငွေစုစုပေါင်း"
        '
        'lblOutAmt
        '
        Me.lblOutAmt.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblOutAmt.AutoSize = True
        Me.lblOutAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOutAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblOutAmt.Location = New System.Drawing.Point(68, 156)
        Me.lblOutAmt.Name = "lblOutAmt"
        Me.lblOutAmt.Size = New System.Drawing.Size(114, 26)
        Me.lblOutAmt.TabIndex = 3364
        Me.lblOutAmt.Text = "ထွက်ငွေစုစုပေါင်း"
        '
        'lblCtrAmt
        '
        Me.lblCtrAmt.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblCtrAmt.AutoSize = True
        Me.lblCtrAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCtrAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblCtrAmt.Location = New System.Drawing.Point(68, 318)
        Me.lblCtrAmt.Name = "lblCtrAmt"
        Me.lblCtrAmt.Size = New System.Drawing.Size(179, 26)
        Me.lblCtrAmt.TabIndex = 3365
        Me.lblCtrAmt.Text = "ကောင်တာတွင်ကျန်ရမည်ငွေ"
        '
        'txtOpening
        '
        Me.txtOpening.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtOpening.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOpening.Location = New System.Drawing.Point(271, 38)
        Me.txtOpening.Name = "txtOpening"
        Me.txtOpening.Size = New System.Drawing.Size(159, 27)
        Me.txtOpening.TabIndex = 3366
        Me.txtOpening.Text = "150000"
        Me.txtOpening.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtInAmt
        '
        Me.txtInAmt.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtInAmt.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInAmt.Location = New System.Drawing.Point(271, 97)
        Me.txtInAmt.Name = "txtInAmt"
        Me.txtInAmt.Size = New System.Drawing.Size(159, 27)
        Me.txtInAmt.TabIndex = 3367
        Me.txtInAmt.Text = "150000"
        Me.txtInAmt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtOutAmt
        '
        Me.txtOutAmt.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtOutAmt.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOutAmt.Location = New System.Drawing.Point(271, 156)
        Me.txtOutAmt.Name = "txtOutAmt"
        Me.txtOutAmt.Size = New System.Drawing.Size(159, 27)
        Me.txtOutAmt.TabIndex = 3368
        Me.txtOutAmt.Text = "150000"
        Me.txtOutAmt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtBalance
        '
        Me.txtBalance.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtBalance.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBalance.Location = New System.Drawing.Point(277, 318)
        Me.txtBalance.Name = "txtBalance"
        Me.txtBalance.Size = New System.Drawing.Size(159, 32)
        Me.txtBalance.TabIndex = 3369
        Me.txtBalance.Text = "150000"
        Me.txtBalance.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnCloseShop
        '
        Me.btnCloseShop.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnCloseShop.BackColor = System.Drawing.Color.White
        Me.btnCloseShop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCloseShop.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCloseShop.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCloseShop.ForeColor = System.Drawing.Color.White
        Me.btnCloseShop.Location = New System.Drawing.Point(3, 574)
        Me.btnCloseShop.Name = "btnCloseShop"
        Me.btnCloseShop.Size = New System.Drawing.Size(129, 35)
        Me.btnCloseShop.TabIndex = 3370
        Me.btnCloseShop.Text = "ဆိုင်ပိတ်မည်"
        Me.btnCloseShop.UseVisualStyleBackColor = False
        '
        'btnLogOut
        '
        Me.btnLogOut.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnLogOut.BackColor = System.Drawing.Color.White
        Me.btnLogOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogOut.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogOut.ForeColor = System.Drawing.Color.White
        Me.btnLogOut.Location = New System.Drawing.Point(963, 574)
        Me.btnLogOut.Name = "btnLogOut"
        Me.btnLogOut.Size = New System.Drawing.Size(129, 35)
        Me.btnLogOut.TabIndex = 3371
        Me.btnLogOut.Text = "ထွက်ရန်"
        Me.btnLogOut.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(1039, 54)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(34, 33)
        Me.Label4.TabIndex = 3372
        Me.Label4.Text = "Ks"
        '
        'txtOutBank
        '
        Me.txtOutBank.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtOutBank.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOutBank.Location = New System.Drawing.Point(271, 212)
        Me.txtOutBank.Name = "txtOutBank"
        Me.txtOutBank.Size = New System.Drawing.Size(159, 27)
        Me.txtOutBank.TabIndex = 3396
        Me.txtOutBank.Text = "150000"
        Me.txtOutBank.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblInBank
        '
        Me.lblInBank.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblInBank.AutoSize = True
        Me.lblInBank.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInBank.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblInBank.Location = New System.Drawing.Point(68, 212)
        Me.lblInBank.Name = "lblInBank"
        Me.lblInBank.Size = New System.Drawing.Size(164, 26)
        Me.lblInBank.TabIndex = 3395
        Me.lblInBank.Text = "ဘဏ်အကောင့်ဖြင့် အဝယ်"
        '
        'txtInBank
        '
        Me.txtInBank.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtInBank.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInBank.Location = New System.Drawing.Point(271, 265)
        Me.txtInBank.Name = "txtInBank"
        Me.txtInBank.Size = New System.Drawing.Size(159, 27)
        Me.txtInBank.TabIndex = 3398
        Me.txtInBank.Text = "150000"
        Me.txtInBank.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblOutBank
        '
        Me.lblOutBank.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblOutBank.AutoSize = True
        Me.lblOutBank.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOutBank.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblOutBank.Location = New System.Drawing.Point(68, 265)
        Me.lblOutBank.Name = "lblOutBank"
        Me.lblOutBank.Size = New System.Drawing.Size(177, 26)
        Me.lblOutBank.TabIndex = 3397
        Me.lblOutBank.Text = "ဘဏ်အကောင့်ဖြင့် အရောင်း"
        '
        'btnSection
        '
        Me.btnSection.BackColor = System.Drawing.Color.White
        Me.btnSection.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSection.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSection.ForeColor = System.Drawing.Color.Black
        Me.btnSection.Location = New System.Drawing.Point(205, 96)
        Me.btnSection.Name = "btnSection"
        Me.btnSection.Size = New System.Drawing.Size(200, 35)
        Me.btnSection.TabIndex = 3401
        Me.btnSection.Text = "Cashier အလိုက် ဝင်ငွေ/ထွက်ငွေ"
        Me.btnSection.UseVisualStyleBackColor = False
        '
        'btnDay
        '
        Me.btnDay.BackColor = System.Drawing.Color.White
        Me.btnDay.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDay.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDay.ForeColor = System.Drawing.Color.Black
        Me.btnDay.Location = New System.Drawing.Point(3, 96)
        Me.btnDay.Name = "btnDay"
        Me.btnDay.Size = New System.Drawing.Size(200, 35)
        Me.btnDay.TabIndex = 3400
        Me.btnDay.Text = "တနေ့တာ ဝင်ငွေ/ထွက်ငွေ"
        Me.btnDay.UseVisualStyleBackColor = False
        '
        'PnlSection
        '
        Me.PnlSection.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PnlSection.Controls.Add(Me.lblOpening)
        Me.PnlSection.Controls.Add(Me.lblInAmt)
        Me.PnlSection.Controls.Add(Me.lblOutAmt)
        Me.PnlSection.Controls.Add(Me.lblCtrAmt)
        Me.PnlSection.Controls.Add(Me.txtInBank)
        Me.PnlSection.Controls.Add(Me.txtOpening)
        Me.PnlSection.Controls.Add(Me.lblOutBank)
        Me.PnlSection.Controls.Add(Me.txtInAmt)
        Me.PnlSection.Controls.Add(Me.txtOutBank)
        Me.PnlSection.Controls.Add(Me.txtOutAmt)
        Me.PnlSection.Controls.Add(Me.lblInBank)
        Me.PnlSection.Controls.Add(Me.txtBalance)
        Me.PnlSection.Location = New System.Drawing.Point(317, 147)
        Me.PnlSection.Name = "PnlSection"
        Me.PnlSection.Size = New System.Drawing.Size(520, 377)
        Me.PnlSection.TabIndex = 3402
        '
        'PnlDay
        '
        Me.PnlDay.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PnlDay.Controls.Add(Me.txtCustOut)
        Me.PnlDay.Controls.Add(Me.Label19)
        Me.PnlDay.Controls.Add(Me.txtPAmtCreditC)
        Me.PnlDay.Controls.Add(Me.Label14)
        Me.PnlDay.Controls.Add(Me.Label8)
        Me.PnlDay.Controls.Add(Me.txtPAmt)
        Me.PnlDay.Controls.Add(Me.Label27)
        Me.PnlDay.Controls.Add(Me.txtTotalOutC)
        Me.PnlDay.Controls.Add(Me.Label12)
        Me.PnlDay.Controls.Add(Me.txtTotalOut)
        Me.PnlDay.Controls.Add(Me.Label10)
        Me.PnlDay.Controls.Add(Me.txtOthOutC)
        Me.PnlDay.Controls.Add(Me.Label7)
        Me.PnlDay.Controls.Add(Me.txtOthOut)
        Me.PnlDay.Controls.Add(Me.Label31)
        Me.PnlDay.Controls.Add(Me.txtIn6)
        Me.PnlDay.Controls.Add(Me.txtIn8)
        Me.PnlDay.Controls.Add(Me.Label30)
        Me.PnlDay.Controls.Add(Me.txtIn7)
        Me.PnlDay.Controls.Add(Me.Label28)
        Me.PnlDay.Controls.Add(Me.Label15)
        Me.PnlDay.Controls.Add(Me.Label16)
        Me.PnlDay.Controls.Add(Me.Label17)
        Me.PnlDay.Controls.Add(Me.Label18)
        Me.PnlDay.Controls.Add(Me.txtSupOut)
        Me.PnlDay.Controls.Add(Me.txtPAmtCash)
        Me.PnlDay.Controls.Add(Me.Label21)
        Me.PnlDay.Controls.Add(Me.txtPAmtCredit)
        Me.PnlDay.Controls.Add(Me.txtPAmtC)
        Me.PnlDay.Controls.Add(Me.txtPAmtBank)
        Me.PnlDay.Controls.Add(Me.Label25)
        Me.PnlDay.Controls.Add(Me.txtSupOutC)
        Me.PnlDay.Controls.Add(Me.Label1)
        Me.PnlDay.Controls.Add(Me.Label3)
        Me.PnlDay.Controls.Add(Me.Label5)
        Me.PnlDay.Controls.Add(Me.Label6)
        Me.PnlDay.Controls.Add(Me.txtIn5)
        Me.PnlDay.Controls.Add(Me.Label9)
        Me.PnlDay.Controls.Add(Me.txtIn2)
        Me.PnlDay.Controls.Add(Me.txtIn4)
        Me.PnlDay.Controls.Add(Me.txtIn3)
        Me.PnlDay.Controls.Add(Me.Label13)
        Me.PnlDay.Controls.Add(Me.txtIn9)
        Me.PnlDay.Controls.Add(Me.txtIn1)
        Me.PnlDay.Location = New System.Drawing.Point(134, 133)
        Me.PnlDay.Name = "PnlDay"
        Me.PnlDay.Size = New System.Drawing.Size(885, 435)
        Me.PnlDay.TabIndex = 3403
        '
        'txtCustOut
        '
        Me.txtCustOut.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtCustOut.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustOut.Location = New System.Drawing.Point(655, 173)
        Me.txtCustOut.Name = "txtCustOut"
        Me.txtCustOut.Size = New System.Drawing.Size(192, 27)
        Me.txtCustOut.TabIndex = 3430
        Me.txtCustOut.Text = "0"
        Me.txtCustOut.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label19
        '
        Me.Label19.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label19.Location = New System.Drawing.Point(421, 173)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(138, 26)
        Me.Label19.TabIndex = 3429
        Me.Label19.Text = "ဖေါက်သည်သို့ ပေးငွေ"
        '
        'txtPAmtCreditC
        '
        Me.txtPAmtCreditC.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtPAmtCreditC.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPAmtCreditC.Location = New System.Drawing.Point(655, 301)
        Me.txtPAmtCreditC.Name = "txtPAmtCreditC"
        Me.txtPAmtCreditC.Size = New System.Drawing.Size(192, 27)
        Me.txtPAmtCreditC.TabIndex = 3428
        Me.txtPAmtCreditC.Text = "0"
        Me.txtPAmtCreditC.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label14
        '
        Me.Label14.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(421, 301)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(204, 26)
        Me.Label14.TabIndex = 3427
        Me.Label14.Text = "အကြွေးအဝယ်ပစ္စည်း တန်ဘိုး (c)"
        '
        'Label8
        '
        Me.Label8.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(421, 109)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(151, 26)
        Me.Label8.TabIndex = 3425
        Me.Label8.Text = "စုစုပေါင်း အဝယ်တန်ဘိုး"
        '
        'txtPAmt
        '
        Me.txtPAmt.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtPAmt.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPAmt.Location = New System.Drawing.Point(655, 109)
        Me.txtPAmt.Name = "txtPAmt"
        Me.txtPAmt.Size = New System.Drawing.Size(192, 27)
        Me.txtPAmt.TabIndex = 3426
        Me.txtPAmt.Text = "0"
        Me.txtPAmt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label27
        '
        Me.Label27.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label27.Location = New System.Drawing.Point(421, 397)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(135, 26)
        Me.Label27.TabIndex = 3423
        Me.Label27.Text = "စုစုပေါင်း ထွက်ငွေ(c)"
        '
        'txtTotalOutC
        '
        Me.txtTotalOutC.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtTotalOutC.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalOutC.Location = New System.Drawing.Point(655, 397)
        Me.txtTotalOutC.Name = "txtTotalOutC"
        Me.txtTotalOutC.Size = New System.Drawing.Size(192, 27)
        Me.txtTotalOutC.TabIndex = 3424
        Me.txtTotalOutC.Text = "0"
        Me.txtTotalOutC.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label12
        '
        Me.Label12.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label12.Location = New System.Drawing.Point(421, 237)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(118, 26)
        Me.Label12.TabIndex = 3421
        Me.Label12.Text = "စုစုပေါင်း ထွက်ငွေ"
        '
        'txtTotalOut
        '
        Me.txtTotalOut.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtTotalOut.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalOut.Location = New System.Drawing.Point(655, 237)
        Me.txtTotalOut.Name = "txtTotalOut"
        Me.txtTotalOut.Size = New System.Drawing.Size(192, 27)
        Me.txtTotalOut.TabIndex = 3422
        Me.txtTotalOut.Text = "0"
        Me.txtTotalOut.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(421, 365)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(155, 26)
        Me.Label10.TabIndex = 3419
        Me.Label10.Text = "အခြားထွက်ငွေပေါင်း (c)"
        '
        'txtOthOutC
        '
        Me.txtOthOutC.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtOthOutC.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold)
        Me.txtOthOutC.Location = New System.Drawing.Point(655, 365)
        Me.txtOthOutC.Name = "txtOthOutC"
        Me.txtOthOutC.Size = New System.Drawing.Size(192, 27)
        Me.txtOthOutC.TabIndex = 3420
        Me.txtOthOutC.Text = "0"
        Me.txtOthOutC.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label7
        '
        Me.Label7.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(421, 205)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(133, 26)
        Me.Label7.TabIndex = 3417
        Me.Label7.Text = "အခြားထွက်ငွေပေါင်း"
        '
        'txtOthOut
        '
        Me.txtOthOut.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtOthOut.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold)
        Me.txtOthOut.Location = New System.Drawing.Point(655, 205)
        Me.txtOthOut.Name = "txtOthOut"
        Me.txtOthOut.Size = New System.Drawing.Size(192, 27)
        Me.txtOthOut.TabIndex = 3418
        Me.txtOthOut.Text = "0"
        Me.txtOthOut.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label31
        '
        Me.Label31.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label31.Location = New System.Drawing.Point(34, 182)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(133, 26)
        Me.Label31.TabIndex = 3415
        Me.Label31.Text = "စုစုပေါင်း ရောင်းရငွေ"
        '
        'txtIn6
        '
        Me.txtIn6.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtIn6.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold)
        Me.txtIn6.Location = New System.Drawing.Point(180, 179)
        Me.txtIn6.Name = "txtIn6"
        Me.txtIn6.Size = New System.Drawing.Size(192, 32)
        Me.txtIn6.TabIndex = 3416
        Me.txtIn6.Text = "0"
        Me.txtIn6.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtIn8
        '
        Me.txtIn8.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtIn8.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIn8.Location = New System.Drawing.Point(178, 265)
        Me.txtIn8.Name = "txtIn8"
        Me.txtIn8.Size = New System.Drawing.Size(192, 27)
        Me.txtIn8.TabIndex = 3414
        Me.txtIn8.Text = "0"
        Me.txtIn8.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label30
        '
        Me.Label30.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label30.Location = New System.Drawing.Point(32, 265)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(119, 26)
        Me.Label30.TabIndex = 3413
        Me.Label30.Text = "အခြားဝင်ငွေပေါင်း"
        '
        'txtIn7
        '
        Me.txtIn7.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtIn7.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIn7.Location = New System.Drawing.Point(180, 223)
        Me.txtIn7.Name = "txtIn7"
        Me.txtIn7.Size = New System.Drawing.Size(192, 27)
        Me.txtIn7.TabIndex = 3412
        Me.txtIn7.Text = "0"
        Me.txtIn7.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label28
        '
        Me.Label28.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label28.Location = New System.Drawing.Point(34, 223)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(138, 26)
        Me.Label28.TabIndex = 3411
        Me.Label28.Text = "ဖေါက်သည်မှ သွင်းငွေ"
        '
        'Label15
        '
        Me.Label15.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(421, 13)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(190, 26)
        Me.Label15.TabIndex = 3399
        Me.Label15.Text = "လက်ငင်းအဝယ်ပစ္စည်း တန်ဘိုး"
        '
        'Label16
        '
        Me.Label16.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label16.Location = New System.Drawing.Point(421, 45)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(182, 26)
        Me.Label16.TabIndex = 3400
        Me.Label16.Text = "အကြွေးအဝယ်ပစ္စည်း တန်ဘိုး"
        '
        'Label17
        '
        Me.Label17.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label17.Location = New System.Drawing.Point(421, 77)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(197, 26)
        Me.Label17.TabIndex = 3401
        Me.Label17.Text = "Bank ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး"
        '
        'Label18
        '
        Me.Label18.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label18.Location = New System.Drawing.Point(421, 333)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(157, 26)
        Me.Label18.TabIndex = 3402
        Me.Label18.Text = "ကုန်သွင်းသူသို့ ပေးငွေ(c)"
        '
        'txtSupOut
        '
        Me.txtSupOut.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtSupOut.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSupOut.Location = New System.Drawing.Point(655, 141)
        Me.txtSupOut.Name = "txtSupOut"
        Me.txtSupOut.Size = New System.Drawing.Size(192, 27)
        Me.txtSupOut.TabIndex = 3410
        Me.txtSupOut.Text = "0"
        Me.txtSupOut.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtPAmtCash
        '
        Me.txtPAmtCash.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtPAmtCash.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPAmtCash.Location = New System.Drawing.Point(655, 13)
        Me.txtPAmtCash.Name = "txtPAmtCash"
        Me.txtPAmtCash.Size = New System.Drawing.Size(192, 27)
        Me.txtPAmtCash.TabIndex = 3403
        Me.txtPAmtCash.Text = "0"
        Me.txtPAmtCash.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label21
        '
        Me.Label21.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label21.Location = New System.Drawing.Point(421, 141)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(139, 26)
        Me.Label21.TabIndex = 3409
        Me.Label21.Text = "ကုန်သွင်းသူသို့ ပေးငွေ"
        '
        'txtPAmtCredit
        '
        Me.txtPAmtCredit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtPAmtCredit.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPAmtCredit.Location = New System.Drawing.Point(655, 45)
        Me.txtPAmtCredit.Name = "txtPAmtCredit"
        Me.txtPAmtCredit.Size = New System.Drawing.Size(192, 27)
        Me.txtPAmtCredit.TabIndex = 3404
        Me.txtPAmtCredit.Text = "0"
        Me.txtPAmtCredit.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtPAmtC
        '
        Me.txtPAmtC.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtPAmtC.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPAmtC.Location = New System.Drawing.Point(655, 269)
        Me.txtPAmtC.Name = "txtPAmtC"
        Me.txtPAmtC.Size = New System.Drawing.Size(192, 27)
        Me.txtPAmtC.TabIndex = 3408
        Me.txtPAmtC.Text = "0"
        Me.txtPAmtC.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtPAmtBank
        '
        Me.txtPAmtBank.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtPAmtBank.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPAmtBank.Location = New System.Drawing.Point(655, 77)
        Me.txtPAmtBank.Name = "txtPAmtBank"
        Me.txtPAmtBank.Size = New System.Drawing.Size(192, 27)
        Me.txtPAmtBank.TabIndex = 3405
        Me.txtPAmtBank.Text = "0"
        Me.txtPAmtBank.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label25
        '
        Me.Label25.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label25.Location = New System.Drawing.Point(421, 269)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(158, 26)
        Me.Label25.TabIndex = 3407
        Me.Label25.Text = "အဝယ်ပစ္စည်း တန်ဘိုး (c)"
        '
        'txtSupOutC
        '
        Me.txtSupOutC.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtSupOutC.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold)
        Me.txtSupOutC.Location = New System.Drawing.Point(655, 333)
        Me.txtSupOutC.Name = "txtSupOutC"
        Me.txtSupOutC.Size = New System.Drawing.Size(192, 27)
        Me.txtSupOutC.TabIndex = 3406
        Me.txtSupOutC.Text = "0"
        Me.txtSupOutC.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(34, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(118, 26)
        Me.Label1.TabIndex = 3356
        Me.Label1.Text = "လက်ငင်းအရောင်း"
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(34, 57)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(110, 26)
        Me.Label3.TabIndex = 3363
        Me.Label3.Text = "အကြွေးအရောင်း"
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(34, 98)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(134, 26)
        Me.Label5.TabIndex = 3364
        Me.Label5.Text = "Bank ဖြင့်ရောင်းရငွေ"
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(34, 308)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(104, 26)
        Me.Label6.TabIndex = 3365
        Me.Label6.Text = "စုစုပေါင်း ဝင်ငွေ"
        '
        'txtIn5
        '
        Me.txtIn5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtIn5.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIn5.Location = New System.Drawing.Point(181, 377)
        Me.txtIn5.Name = "txtIn5"
        Me.txtIn5.Size = New System.Drawing.Size(192, 27)
        Me.txtIn5.TabIndex = 3398
        Me.txtIn5.Text = "0"
        Me.txtIn5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.txtIn5.Visible = False
        '
        'Label9
        '
        Me.Label9.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(24, 377)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(184, 26)
        Me.Label9.TabIndex = 3397
        Me.Label9.Text = "စုစုပေါင်း ဝန်ဆောင်မှု တန်ဘိုး"
        Me.Label9.Visible = False
        '
        'txtIn2
        '
        Me.txtIn2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtIn2.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIn2.Location = New System.Drawing.Point(180, 57)
        Me.txtIn2.Name = "txtIn2"
        Me.txtIn2.Size = New System.Drawing.Size(192, 27)
        Me.txtIn2.TabIndex = 3367
        Me.txtIn2.Text = "0"
        Me.txtIn2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtIn4
        '
        Me.txtIn4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtIn4.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIn4.Location = New System.Drawing.Point(180, 140)
        Me.txtIn4.Name = "txtIn4"
        Me.txtIn4.Size = New System.Drawing.Size(192, 27)
        Me.txtIn4.TabIndex = 3396
        Me.txtIn4.Text = "0"
        Me.txtIn4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtIn3
        '
        Me.txtIn3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtIn3.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIn3.Location = New System.Drawing.Point(180, 98)
        Me.txtIn3.Name = "txtIn3"
        Me.txtIn3.Size = New System.Drawing.Size(192, 27)
        Me.txtIn3.TabIndex = 3368
        Me.txtIn3.Text = "0"
        Me.txtIn3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label13
        '
        Me.Label13.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(34, 140)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(133, 26)
        Me.Label13.TabIndex = 3395
        Me.Label13.Text = "Cash ဖြင့်ရောင်းရငွေ"
        '
        'txtIn9
        '
        Me.txtIn9.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtIn9.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIn9.Location = New System.Drawing.Point(180, 305)
        Me.txtIn9.Name = "txtIn9"
        Me.txtIn9.Size = New System.Drawing.Size(192, 32)
        Me.txtIn9.TabIndex = 3369
        Me.txtIn9.Text = "0"
        Me.txtIn9.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtIn1
        '
        Me.txtIn1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtIn1.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIn1.Location = New System.Drawing.Point(180, 17)
        Me.txtIn1.Name = "txtIn1"
        Me.txtIn1.Size = New System.Drawing.Size(192, 27)
        Me.txtIn1.TabIndex = 3366
        Me.txtIn1.Text = "0"
        Me.txtIn1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'BackgroundWorker1
        '
        '
        'UCCloseShop
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.PnlDay)
        Me.Controls.Add(Me.btnSection)
        Me.Controls.Add(Me.btnDay)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.btnLogOut)
        Me.Controls.Add(Me.btnCloseShop)
        Me.Controls.Add(Me.lblCashire)
        Me.Controls.Add(Me.lblCounter)
        Me.Controls.Add(Me.lblShop)
        Me.Controls.Add(Me.lblShopDate)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.PnlSection)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCCloseShop"
        Me.Size = New System.Drawing.Size(1092, 612)
        Me.PnlSection.ResumeLayout(False)
        Me.PnlSection.PerformLayout()
        Me.PnlDay.ResumeLayout(False)
        Me.PnlDay.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTotal As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblShopDate As Label
    Friend WithEvents lblOpening As Label
    Friend WithEvents lblShop As Label
    Friend WithEvents lblCounter As Label
    Friend WithEvents lblCashire As Label
    Friend WithEvents lblInAmt As Label
    Friend WithEvents lblOutAmt As Label
    Friend WithEvents lblCtrAmt As Label
    Friend WithEvents txtOpening As Label
    Friend WithEvents txtInAmt As Label
    Friend WithEvents txtOutAmt As Label
    Friend WithEvents txtBalance As Label
    Friend WithEvents btnCloseShop As Button
    Friend WithEvents btnLogOut As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents txtOutBank As Label
    Friend WithEvents lblInBank As Label
    Friend WithEvents txtInBank As Label
    Friend WithEvents lblOutBank As Label
    Friend WithEvents btnSection As Button
    Friend WithEvents btnDay As Button
    Friend WithEvents PnlSection As Panel
    Friend WithEvents PnlDay As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtIn5 As Label
    Friend WithEvents txtIn1 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtIn2 As Label
    Friend WithEvents txtIn4 As Label
    Friend WithEvents txtIn3 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents txtIn9 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents txtSupOut As Label
    Friend WithEvents txtPAmtCash As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents txtPAmtCredit As Label
    Friend WithEvents txtPAmtC As Label
    Friend WithEvents txtPAmtBank As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents txtSupOutC As Label
    Friend WithEvents txtIn7 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents txtIn8 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents Label31 As Label
    Friend WithEvents txtIn6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtOthOut As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents txtOthOutC As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents txtTotalOutC As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtTotalOut As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtPAmt As Label
    Friend WithEvents txtPAmtCreditC As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents txtCustOut As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
End Class
