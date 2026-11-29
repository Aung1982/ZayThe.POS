<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSelectVrSetup
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSelectVrSetup))
        Me.Button4 = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CboPVrStyle = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CboPVrSize = New System.Windows.Forms.ComboBox()
        Me.cboPrinterName = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.chkPrinterMiddle = New System.Windows.Forms.CheckBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.chkA45Sign = New System.Windows.Forms.CheckBox()
        Me.chkA45Line = New System.Windows.Forms.CheckBox()
        Me.chkPrinterLeft = New System.Windows.Forms.CheckBox()
        Me.ChkPrintPrv = New System.Windows.Forms.CheckBox()
        Me.ChkVrMyanmar = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCopy = New System.Windows.Forms.TextBox()
        Me.ChkVrInPoint = New System.Windows.Forms.CheckBox()
        Me.ChkVrInRemark = New System.Windows.Forms.CheckBox()
        Me.chkSlip3InNo = New System.Windows.Forms.CheckBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(291, 383)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(99, 35)
        Me.Button4.TabIndex = 46
        Me.Button4.Text = "Save"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.CboPVrStyle)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.CboPVrSize)
        Me.GroupBox1.Controls.Add(Me.cboPrinterName)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(383, 146)
        Me.GroupBox1.TabIndex = 47
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Printer and Voucher Setting For PC"
        '
        'CboPVrStyle
        '
        Me.CboPVrStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboPVrStyle.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.CboPVrStyle.FormattingEnabled = True
        Me.CboPVrStyle.Items.AddRange(New Object() {"Normal", "Simple", "Simple 2"})
        Me.CboPVrStyle.Location = New System.Drawing.Point(109, 99)
        Me.CboPVrStyle.Name = "CboPVrStyle"
        Me.CboPVrStyle.Size = New System.Drawing.Size(268, 34)
        Me.CboPVrStyle.TabIndex = 3396
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(6, 104)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(98, 26)
        Me.Label3.TabIndex = 3397
        Me.Label3.Text = "Voucher Style"
        '
        'CboPVrSize
        '
        Me.CboPVrSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboPVrSize.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.CboPVrSize.FormattingEnabled = True
        Me.CboPVrSize.Items.AddRange(New Object() {"", "A4", "A5", "4 in Paper", "3 in Slip", "2 in Slip"})
        Me.CboPVrSize.Location = New System.Drawing.Point(109, 62)
        Me.CboPVrSize.Name = "CboPVrSize"
        Me.CboPVrSize.Size = New System.Drawing.Size(268, 34)
        Me.CboPVrSize.TabIndex = 3
        '
        'cboPrinterName
        '
        Me.cboPrinterName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPrinterName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboPrinterName.FormattingEnabled = True
        Me.cboPrinterName.Location = New System.Drawing.Point(109, 25)
        Me.cboPrinterName.Name = "cboPrinterName"
        Me.cboPrinterName.Size = New System.Drawing.Size(268, 34)
        Me.cboPrinterName.TabIndex = 1
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(6, 29)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(96, 26)
        Me.Label10.TabIndex = 32
        Me.Label10.Text = "Printer Name"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(6, 65)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(97, 26)
        Me.Label14.TabIndex = 34
        Me.Label14.Text = "Voucher Type"
        '
        'chkPrinterMiddle
        '
        Me.chkPrinterMiddle.AutoSize = True
        Me.chkPrinterMiddle.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.chkPrinterMiddle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkPrinterMiddle.Location = New System.Drawing.Point(6, 20)
        Me.chkPrinterMiddle.Name = "chkPrinterMiddle"
        Me.chkPrinterMiddle.Size = New System.Drawing.Size(180, 30)
        Me.chkPrinterMiddle.TabIndex = 48
        Me.chkPrinterMiddle.Text = "အလယ်ဆွဲ (eg. Cannon)"
        Me.chkPrinterMiddle.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkA45Sign)
        Me.GroupBox2.Controls.Add(Me.chkA45Line)
        Me.GroupBox2.Controls.Add(Me.chkPrinterLeft)
        Me.GroupBox2.Controls.Add(Me.chkPrinterMiddle)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 199)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(383, 95)
        Me.GroupBox2.TabIndex = 49
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "For Vr. A5"
        '
        'chkA45Sign
        '
        Me.chkA45Sign.AutoSize = True
        Me.chkA45Sign.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkA45Sign.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkA45Sign.Location = New System.Drawing.Point(212, 56)
        Me.chkA45Sign.Name = "chkA45Sign"
        Me.chkA45Sign.Size = New System.Drawing.Size(140, 30)
        Me.chkA45Sign.TabIndex = 3405
        Me.chkA45Sign.Text = "လက်မှတ်မထည့်ပါ"
        Me.chkA45Sign.UseVisualStyleBackColor = True
        '
        'chkA45Line
        '
        Me.chkA45Line.AutoSize = True
        Me.chkA45Line.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkA45Line.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkA45Line.Location = New System.Drawing.Point(6, 57)
        Me.chkA45Line.Name = "chkA45Line"
        Me.chkA45Line.Size = New System.Drawing.Size(155, 30)
        Me.chkA45Line.TabIndex = 51
        Me.chkA45Line.Text = "မျဉ်းကြောင်းမထည့်ပါ"
        Me.chkA45Line.UseVisualStyleBackColor = True
        '
        'chkPrinterLeft
        '
        Me.chkPrinterLeft.AutoSize = True
        Me.chkPrinterLeft.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.chkPrinterLeft.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkPrinterLeft.Location = New System.Drawing.Point(212, 20)
        Me.chkPrinterLeft.Name = "chkPrinterLeft"
        Me.chkPrinterLeft.Size = New System.Drawing.Size(151, 30)
        Me.chkPrinterLeft.TabIndex = 49
        Me.chkPrinterLeft.Text = "ဘေးဆွဲ (eg. Epson)"
        Me.chkPrinterLeft.UseVisualStyleBackColor = True
        '
        'ChkPrintPrv
        '
        Me.ChkPrintPrv.AutoSize = True
        Me.ChkPrintPrv.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.ChkPrintPrv.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.ChkPrintPrv.Location = New System.Drawing.Point(11, 335)
        Me.ChkPrintPrv.Name = "ChkPrintPrv"
        Me.ChkPrintPrv.Size = New System.Drawing.Size(116, 30)
        Me.ChkPrintPrv.TabIndex = 50
        Me.ChkPrintPrv.Text = "Print Preview"
        Me.ChkPrintPrv.UseVisualStyleBackColor = True
        '
        'ChkVrMyanmar
        '
        Me.ChkVrMyanmar.AutoSize = True
        Me.ChkVrMyanmar.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.ChkVrMyanmar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.ChkVrMyanmar.Location = New System.Drawing.Point(13, 163)
        Me.ChkVrMyanmar.Name = "ChkVrMyanmar"
        Me.ChkVrMyanmar.Size = New System.Drawing.Size(219, 30)
        Me.ChkVrMyanmar.TabIndex = 51
        Me.ChkVrMyanmar.Text = "ဘောက်ချာတွင် မြန်မာလိုပေါ်ရန်"
        Me.ChkVrMyanmar.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(310, 333)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(79, 26)
        Me.Label1.TabIndex = 52
        Me.Label1.Text = "Print Copy"
        '
        'txtCopy
        '
        Me.txtCopy.BackColor = System.Drawing.Color.White
        Me.txtCopy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCopy.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCopy.Location = New System.Drawing.Point(269, 330)
        Me.txtCopy.Name = "txtCopy"
        Me.txtCopy.Size = New System.Drawing.Size(40, 33)
        Me.txtCopy.TabIndex = 53
        Me.txtCopy.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ChkVrInPoint
        '
        Me.ChkVrInPoint.AutoSize = True
        Me.ChkVrInPoint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.ChkVrInPoint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.ChkVrInPoint.Location = New System.Drawing.Point(11, 371)
        Me.ChkVrInPoint.Name = "ChkVrInPoint"
        Me.ChkVrInPoint.Size = New System.Drawing.Size(187, 56)
        Me.ChkVrInPoint.TabIndex = 3400
        Me.ChkVrInPoint.Text = "ဘောက်ချာတွင် ငွေများကို" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "ဒသမနှစ်လုံးထိ ဖေါ်ပြမည်။"
        Me.ChkVrInPoint.UseVisualStyleBackColor = True
        '
        'ChkVrInRemark
        '
        Me.ChkVrInRemark.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.ChkVrInRemark.AutoSize = True
        Me.ChkVrInRemark.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.ChkVrInRemark.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.ChkVrInRemark.Location = New System.Drawing.Point(11, 431)
        Me.ChkVrInRemark.Name = "ChkVrInRemark"
        Me.ChkVrInRemark.Size = New System.Drawing.Size(292, 30)
        Me.ChkVrInRemark.TabIndex = 3404
        Me.ChkVrInRemark.Text = "3in ဘောက်ချာတွင် deli မှတ်ချက်ဖေါ်ပြမည်။"
        Me.ChkVrInRemark.UseVisualStyleBackColor = True
        Me.ChkVrInRemark.Visible = False
        '
        'chkSlip3InNo
        '
        Me.chkSlip3InNo.AutoSize = True
        Me.chkSlip3InNo.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkSlip3InNo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkSlip3InNo.Location = New System.Drawing.Point(11, 300)
        Me.chkSlip3InNo.Name = "chkSlip3InNo"
        Me.chkSlip3InNo.Size = New System.Drawing.Size(221, 30)
        Me.chkSlip3InNo.TabIndex = 3405
        Me.chkSlip3InNo.Text = "3in Slip တွင် နံပါတ်စဉ်ထည့်မည်"
        Me.chkSlip3InNo.UseVisualStyleBackColor = True
        '
        'FrmSelectVrSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(397, 465)
        Me.Controls.Add(Me.chkSlip3InNo)
        Me.Controls.Add(Me.ChkVrInRemark)
        Me.Controls.Add(Me.ChkVrInPoint)
        Me.Controls.Add(Me.txtCopy)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ChkVrMyanmar)
        Me.Controls.Add(Me.ChkPrintPrv)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSelectVrSetup"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Select Voucher Setting"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button4 As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents CboPVrSize As ComboBox
    Friend WithEvents cboPrinterName As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents chkPrinterMiddle As CheckBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents chkPrinterLeft As CheckBox
    Friend WithEvents ChkPrintPrv As CheckBox
    Friend WithEvents ChkVrMyanmar As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtCopy As TextBox
    Friend WithEvents CboPVrStyle As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents ChkVrInPoint As CheckBox
    Friend WithEvents ChkVrInRemark As CheckBox
    Friend WithEvents chkA45Line As CheckBox
    Friend WithEvents chkA45Sign As CheckBox
    Friend WithEvents chkSlip3InNo As CheckBox
End Class
