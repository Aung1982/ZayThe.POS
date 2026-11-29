<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Panel_Main = New System.Windows.Forms.Panel()
        Me.Panel_Out = New System.Windows.Forms.Panel()
        Me.lblShop = New System.Windows.Forms.Label()
        Me.lblNet = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.BtnExit = New System.Windows.Forms.Button()
        Me.BtnSetting = New System.Windows.Forms.Button()
        Me.btnInOut = New System.Windows.Forms.Button()
        Me.btnBalance = New System.Windows.Forms.Button()
        Me.btnReturn = New System.Windows.Forms.Button()
        Me.btnPurchase = New System.Windows.Forms.Button()
        Me.btnSale = New System.Windows.Forms.Button()
        Me.btnHome = New System.Windows.Forms.Button()
        Me.bgWorker = New System.ComponentModel.BackgroundWorker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblSfVr = New System.Windows.Forms.Label()
        Me.lblDfStore = New System.Windows.Forms.Label()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.pnlTypeSection = New System.Windows.Forms.Panel()
        Me.lblSalerName = New System.Windows.Forms.Label()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PnlHalder = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblHalder = New System.Windows.Forms.Label()
        Me.btnDownload = New System.Windows.Forms.Button()
        Me.btnConnection = New System.Windows.Forms.Button()
        Me.PicLogo = New System.Windows.Forms.PictureBox()
        Me.pnlTypeSection.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PnlHalder.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel_Main
        '
        Me.Panel_Main.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel_Main.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel_Main.Location = New System.Drawing.Point(184, 32)
        Me.Panel_Main.Name = "Panel_Main"
        Me.Panel_Main.Size = New System.Drawing.Size(1096, 670)
        Me.Panel_Main.TabIndex = 3185
        '
        'Panel_Out
        '
        Me.Panel_Out.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel_Out.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel_Out.Location = New System.Drawing.Point(0, 703)
        Me.Panel_Out.Name = "Panel_Out"
        Me.Panel_Out.Size = New System.Drawing.Size(1280, 65)
        Me.Panel_Out.TabIndex = 3186
        '
        'lblShop
        '
        Me.lblShop.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblShop.ForeColor = System.Drawing.Color.Black
        Me.lblShop.Location = New System.Drawing.Point(3, 53)
        Me.lblShop.Name = "lblShop"
        Me.lblShop.Size = New System.Drawing.Size(42, 22)
        Me.lblShop.TabIndex = 3197
        Me.lblShop.Text = "ဆိုင်ခွဲ (၁)"
        Me.lblShop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblShop.Visible = False
        '
        'lblNet
        '
        Me.lblNet.AutoSize = True
        Me.lblNet.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblNet.ForeColor = System.Drawing.Color.White
        Me.lblNet.Location = New System.Drawing.Point(2, 3)
        Me.lblNet.Name = "lblNet"
        Me.lblNet.Size = New System.Drawing.Size(0, 21)
        Me.lblNet.TabIndex = 3198
        '
        'Timer1
        '
        Me.Timer1.Interval = 5000
        '
        'BtnExit
        '
        Me.BtnExit.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.BtnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BtnExit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnExit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.BtnExit.ForeColor = System.Drawing.Color.White
        Me.BtnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnExit.Location = New System.Drawing.Point(2, 571)
        Me.BtnExit.Name = "BtnExit"
        Me.BtnExit.Size = New System.Drawing.Size(180, 64)
        Me.BtnExit.TabIndex = 3184
        Me.BtnExit.Text = "ဆိုင်ပိတ်ရန်"
        Me.BtnExit.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnExit.UseVisualStyleBackColor = False
        '
        'BtnSetting
        '
        Me.BtnSetting.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.BtnSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BtnSetting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnSetting.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.BtnSetting.ForeColor = System.Drawing.Color.White
        Me.BtnSetting.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnSetting.Location = New System.Drawing.Point(2, 507)
        Me.BtnSetting.Name = "BtnSetting"
        Me.BtnSetting.Size = New System.Drawing.Size(180, 64)
        Me.BtnSetting.TabIndex = 3183
        Me.BtnSetting.Text = "Setting"
        Me.BtnSetting.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnSetting.UseVisualStyleBackColor = False
        '
        'btnInOut
        '
        Me.btnInOut.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnInOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnInOut.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInOut.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnInOut.ForeColor = System.Drawing.Color.White
        Me.btnInOut.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnInOut.Location = New System.Drawing.Point(2, 379)
        Me.btnInOut.Name = "btnInOut"
        Me.btnInOut.Size = New System.Drawing.Size(180, 64)
        Me.btnInOut.TabIndex = 3182
        Me.btnInOut.Text = "ဝင်ငွေထွက်ငွေ"
        Me.btnInOut.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnInOut.UseVisualStyleBackColor = False
        '
        'btnBalance
        '
        Me.btnBalance.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnBalance.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBalance.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBalance.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBalance.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnBalance.ForeColor = System.Drawing.Color.White
        Me.btnBalance.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBalance.Location = New System.Drawing.Point(2, 443)
        Me.btnBalance.Name = "btnBalance"
        Me.btnBalance.Size = New System.Drawing.Size(180, 64)
        Me.btnBalance.TabIndex = 3181
        Me.btnBalance.Text = "စာရင်းချုပ်"
        Me.btnBalance.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnBalance.UseVisualStyleBackColor = False
        '
        'btnReturn
        '
        Me.btnReturn.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnReturn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnReturn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReturn.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReturn.ForeColor = System.Drawing.Color.White
        Me.btnReturn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReturn.Location = New System.Drawing.Point(2, 315)
        Me.btnReturn.Name = "btnReturn"
        Me.btnReturn.Size = New System.Drawing.Size(180, 64)
        Me.btnReturn.TabIndex = 3180
        Me.btnReturn.Text = "ပြင်ဆင်ခြင်း"
        Me.btnReturn.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnReturn.UseVisualStyleBackColor = False
        '
        'btnPurchase
        '
        Me.btnPurchase.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnPurchase.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPurchase.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPurchase.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnPurchase.ForeColor = System.Drawing.Color.White
        Me.btnPurchase.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPurchase.Location = New System.Drawing.Point(2, 251)
        Me.btnPurchase.Name = "btnPurchase"
        Me.btnPurchase.Size = New System.Drawing.Size(180, 64)
        Me.btnPurchase.TabIndex = 3178
        Me.btnPurchase.Text = "အဝယ်"
        Me.btnPurchase.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnPurchase.UseVisualStyleBackColor = False
        '
        'btnSale
        '
        Me.btnSale.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnSale.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnSale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSale.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSale.ForeColor = System.Drawing.Color.White
        Me.btnSale.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSale.Location = New System.Drawing.Point(2, 187)
        Me.btnSale.Name = "btnSale"
        Me.btnSale.Size = New System.Drawing.Size(180, 64)
        Me.btnSale.TabIndex = 3177
        Me.btnSale.Text = "အရောင်း"
        Me.btnSale.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSale.UseVisualStyleBackColor = False
        '
        'btnHome
        '
        Me.btnHome.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHome.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHome.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnHome.ForeColor = System.Drawing.Color.White
        Me.btnHome.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnHome.Location = New System.Drawing.Point(2, 123)
        Me.btnHome.Name = "btnHome"
        Me.btnHome.Size = New System.Drawing.Size(180, 64)
        Me.btnHome.TabIndex = 3175
        Me.btnHome.Text = "ဆိုင်"
        Me.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnHome.UseVisualStyleBackColor = False
        '
        'bgWorker
        '
        Me.bgWorker.WorkerReportsProgress = True
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(3, 89)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(35, 22)
        Me.Label1.TabIndex = 3200
        Me.Label1.Text = "Standard Edition"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Label1.Visible = False
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(11, 32)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(163, 22)
        Me.Label2.TabIndex = 3201
        Me.Label2.Text = "Excellent POS"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Label2.Visible = False
        '
        'lblSfVr
        '
        Me.lblSfVr.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSfVr.ForeColor = System.Drawing.Color.Gray
        Me.lblSfVr.Location = New System.Drawing.Point(75, 63)
        Me.lblSfVr.Name = "lblSfVr"
        Me.lblSfVr.Size = New System.Drawing.Size(107, 20)
        Me.lblSfVr.TabIndex = 3202
        Me.lblSfVr.Text = "Version 1.0.0.7"
        Me.lblSfVr.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblDfStore
        '
        Me.lblDfStore.AutoSize = True
        Me.lblDfStore.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblDfStore.ForeColor = System.Drawing.SystemColors.Control
        Me.lblDfStore.Location = New System.Drawing.Point(4, 5)
        Me.lblDfStore.Name = "lblDfStore"
        Me.lblDfStore.Size = New System.Drawing.Size(0, 21)
        Me.lblDfStore.TabIndex = 3203
        '
        'BackgroundWorker1
        '
        Me.BackgroundWorker1.WorkerReportsProgress = True
        '
        'pnlTypeSection
        '
        Me.pnlTypeSection.Controls.Add(Me.lblSalerName)
        Me.pnlTypeSection.Controls.Add(Me.PictureBox3)
        Me.pnlTypeSection.Controls.Add(Me.lblShop)
        Me.pnlTypeSection.Location = New System.Drawing.Point(4, 86)
        Me.pnlTypeSection.Name = "pnlTypeSection"
        Me.pnlTypeSection.Size = New System.Drawing.Size(178, 35)
        Me.pnlTypeSection.TabIndex = 3407
        '
        'lblSalerName
        '
        Me.lblSalerName.AutoSize = True
        Me.lblSalerName.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSalerName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSalerName.Location = New System.Drawing.Point(37, 6)
        Me.lblSalerName.Name = "lblSalerName"
        Me.lblSalerName.Size = New System.Drawing.Size(126, 26)
        Me.lblSalerName.TabIndex = 3407
        Me.lblSalerName.Text = "ဝန်ထမ်းရွေးချယ်ရန်"
        '
        'PictureBox3
        '
        Me.PictureBox3.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.staff2
        Me.PictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox3.Location = New System.Drawing.Point(7, 4)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(26, 26)
        Me.PictureBox3.TabIndex = 3406
        Me.PictureBox3.TabStop = False
        '
        'PnlHalder
        '
        Me.PnlHalder.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PnlHalder.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.PnlHalder.Controls.Add(Me.PictureBox1)
        Me.PnlHalder.Controls.Add(Me.lblHalder)
        Me.PnlHalder.Location = New System.Drawing.Point(0, 0)
        Me.PnlHalder.Name = "PnlHalder"
        Me.PnlHalder.Size = New System.Drawing.Size(1280, 32)
        Me.PnlHalder.TabIndex = 3187
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.BackColor = System.Drawing.Color.White
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Location = New System.Drawing.Point(1243, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 6)
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'lblHalder
        '
        Me.lblHalder.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblHalder.AutoSize = True
        Me.lblHalder.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.lblHalder.ForeColor = System.Drawing.Color.White
        Me.lblHalder.Location = New System.Drawing.Point(549, 3)
        Me.lblHalder.Name = "lblHalder"
        Me.lblHalder.Size = New System.Drawing.Size(100, 26)
        Me.lblHalder.TabIndex = 0
        Me.lblHalder.Text = "Excellent POS"
        '
        'btnDownload
        '
        Me.btnDownload.BackColor = System.Drawing.Color.Transparent
        Me.btnDownload.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.download_data
        Me.btnDownload.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDownload.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDownload.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDownload.ForeColor = System.Drawing.Color.White
        Me.btnDownload.Location = New System.Drawing.Point(51, 56)
        Me.btnDownload.Name = "btnDownload"
        Me.btnDownload.Size = New System.Drawing.Size(26, 20)
        Me.btnDownload.TabIndex = 3415
        Me.btnDownload.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnDownload.UseVisualStyleBackColor = False
        '
        'btnConnection
        '
        Me.btnConnection.BackColor = System.Drawing.Color.Transparent
        Me.btnConnection.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.connect
        Me.btnConnection.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnConnection.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnConnection.ForeColor = System.Drawing.Color.White
        Me.btnConnection.Location = New System.Drawing.Point(9, 56)
        Me.btnConnection.Name = "btnConnection"
        Me.btnConnection.Size = New System.Drawing.Size(26, 20)
        Me.btnConnection.TabIndex = 3414
        Me.btnConnection.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnConnection.UseVisualStyleBackColor = False
        '
        'PicLogo
        '
        Me.PicLogo.BackColor = System.Drawing.Color.White
        Me.PicLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicLogo.Location = New System.Drawing.Point(169, 156)
        Me.PicLogo.Name = "PicLogo"
        Me.PicLogo.Size = New System.Drawing.Size(13, 33)
        Me.PicLogo.TabIndex = 3176
        Me.PicLogo.TabStop = False
        Me.PicLogo.Visible = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1280, 768)
        Me.Controls.Add(Me.PnlHalder)
        Me.Controls.Add(Me.btnDownload)
        Me.Controls.Add(Me.btnConnection)
        Me.Controls.Add(Me.pnlTypeSection)
        Me.Controls.Add(Me.lblDfStore)
        Me.Controls.Add(Me.lblSfVr)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblNet)
        Me.Controls.Add(Me.Panel_Out)
        Me.Controls.Add(Me.Panel_Main)
        Me.Controls.Add(Me.BtnExit)
        Me.Controls.Add(Me.BtnSetting)
        Me.Controls.Add(Me.btnInOut)
        Me.Controls.Add(Me.btnBalance)
        Me.Controls.Add(Me.btnReturn)
        Me.Controls.Add(Me.btnPurchase)
        Me.Controls.Add(Me.btnSale)
        Me.Controls.Add(Me.btnHome)
        Me.Controls.Add(Me.PicLogo)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Excellent POS"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlTypeSection.ResumeLayout(False)
        Me.pnlTypeSection.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PnlHalder.ResumeLayout(False)
        Me.PnlHalder.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnExit As Button
    Friend WithEvents BtnSetting As Button
    Friend WithEvents btnInOut As Button
    Friend WithEvents btnBalance As Button
    Friend WithEvents btnReturn As Button
    Friend WithEvents btnPurchase As Button
    Friend WithEvents btnSale As Button
    Friend WithEvents btnHome As Button
    Friend WithEvents Panel_Main As Panel
    Friend WithEvents Panel_Out As Panel
    Friend WithEvents lblShop As Label
    Friend WithEvents lblNet As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents PicLogo As PictureBox
    Friend WithEvents bgWorker As System.ComponentModel.BackgroundWorker
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblSfVr As Label
    Friend WithEvents lblDfStore As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlTypeSection As Panel
    Friend WithEvents lblSalerName As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents btnDownload As Button
    Friend WithEvents btnConnection As Button
    Friend WithEvents PnlHalder As Panel
    Friend WithEvents lblHalder As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
