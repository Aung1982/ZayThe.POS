<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCPaidByVr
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCPaidByVr))
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtRAmt = New System.Windows.Forms.TextBox()
        Me.txtVr = New System.Windows.Forms.TextBox()
        Me.CAID = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtPaidAmt = New System.Windows.Forms.TextBox()
        Me.txtDate = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.cboStation = New System.Windows.Forms.ComboBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.txtSDt = New System.Windows.Forms.TextBox()
        Me.uiBtnAdd = New System.Windows.Forms.Button()
        Me.txtCName = New System.Windows.Forms.TextBox()
        Me.txtPhNo = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.txtSStore = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(6, 186)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(77, 26)
        Me.Label2.TabIndex = 3216
        Me.Label2.Text = "ဘောက်ချာ"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(6, 294)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(57, 26)
        Me.Label1.TabIndex = 3214
        Me.Label1.Text = "ကျန်ငွေ"
        '
        'txtRAmt
        '
        Me.txtRAmt.BackColor = System.Drawing.Color.White
        Me.txtRAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRAmt.Enabled = False
        Me.txtRAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRAmt.Location = New System.Drawing.Point(86, 289)
        Me.txtRAmt.Name = "txtRAmt"
        Me.txtRAmt.Size = New System.Drawing.Size(257, 33)
        Me.txtRAmt.TabIndex = 3213
        Me.txtRAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtVr
        '
        Me.txtVr.BackColor = System.Drawing.Color.White
        Me.txtVr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVr.Enabled = False
        Me.txtVr.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtVr.Location = New System.Drawing.Point(86, 181)
        Me.txtVr.Name = "txtVr"
        Me.txtVr.Size = New System.Drawing.Size(257, 33)
        Me.txtVr.TabIndex = 3215
        Me.txtVr.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'CAID
        '
        Me.CAID.Location = New System.Drawing.Point(375, 253)
        Me.CAID.Name = "CAID"
        Me.CAID.Size = New System.Drawing.Size(30, 28)
        Me.CAID.TabIndex = 3212
        Me.CAID.Visible = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(6, 258)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(68, 26)
        Me.Label4.TabIndex = 3211
        Me.Label4.Text = "ပေးပြီးငွေ"
        '
        'txtPaidAmt
        '
        Me.txtPaidAmt.BackColor = System.Drawing.Color.White
        Me.txtPaidAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPaidAmt.Enabled = False
        Me.txtPaidAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPaidAmt.Location = New System.Drawing.Point(86, 253)
        Me.txtPaidAmt.Name = "txtPaidAmt"
        Me.txtPaidAmt.Size = New System.Drawing.Size(257, 33)
        Me.txtPaidAmt.TabIndex = 3210
        Me.txtPaidAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDate
        '
        Me.txtDate.BackColor = System.Drawing.Color.FromArgb(CType(CType(179, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtDate.Location = New System.Drawing.Point(86, 108)
        Me.txtDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtDate.Name = "txtDate"
        Me.txtDate.Size = New System.Drawing.Size(257, 33)
        Me.txtDate.TabIndex = 3201
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(6, 222)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(54, 26)
        Me.Label3.TabIndex = 3209
        Me.Label3.Text = "သင့်ငွေ"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label17.Location = New System.Drawing.Point(6, 110)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(46, 26)
        Me.Label17.TabIndex = 3200
        Me.Label17.Text = "ရက်စွဲ"
        '
        'txtTotal
        '
        Me.txtTotal.BackColor = System.Drawing.Color.White
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.Location = New System.Drawing.Point(86, 217)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(257, 33)
        Me.txtTotal.TabIndex = 3208
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cboStation
        '
        Me.cboStation.BackColor = System.Drawing.Color.White
        Me.cboStation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStation.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboStation.Location = New System.Drawing.Point(86, 144)
        Me.cboStation.Name = "cboStation"
        Me.cboStation.Size = New System.Drawing.Size(257, 34)
        Me.cboStation.TabIndex = 3180
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(6, 147)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(37, 26)
        Me.Label13.TabIndex = 3178
        Me.Label13.Text = "ဆိုင်/ဆိုင်ခွဲ"
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.Color.White
        Me.txtRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemark.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemark.Location = New System.Drawing.Point(86, 361)
        Me.txtRemark.Multiline = True
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(257, 62)
        Me.txtRemark.TabIndex = 3
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(6, 360)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(64, 26)
        Me.Label9.TabIndex = 33
        Me.Label9.Text = "မှတ်ချက်"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(6, 330)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(48, 26)
        Me.Label6.TabIndex = 26
        Me.Label6.Text = "ပေးငွေ"
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.White
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.Location = New System.Drawing.Point(86, 325)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(257, 33)
        Me.txtCash.TabIndex = 1
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtSDt
        '
        Me.txtSDt.Location = New System.Drawing.Point(390, 309)
        Me.txtSDt.Name = "txtSDt"
        Me.txtSDt.Size = New System.Drawing.Size(15, 28)
        Me.txtSDt.TabIndex = 3167
        Me.txtSDt.Visible = False
        '
        'uiBtnAdd
        '
        Me.uiBtnAdd.BackColor = System.Drawing.Color.White
        Me.uiBtnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.uiBtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.uiBtnAdd.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.uiBtnAdd.ForeColor = System.Drawing.Color.White
        Me.uiBtnAdd.Location = New System.Drawing.Point(209, 428)
        Me.uiBtnAdd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.uiBtnAdd.Name = "uiBtnAdd"
        Me.uiBtnAdd.Size = New System.Drawing.Size(134, 39)
        Me.uiBtnAdd.TabIndex = 3188
        Me.uiBtnAdd.Text = "ငွေချေရန်"
        Me.uiBtnAdd.UseVisualStyleBackColor = False
        '
        'txtCName
        '
        Me.txtCName.BackColor = System.Drawing.Color.White
        Me.txtCName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCName.Enabled = False
        Me.txtCName.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCName.Location = New System.Drawing.Point(86, 3)
        Me.txtCName.Name = "txtCName"
        Me.txtCName.Size = New System.Drawing.Size(257, 30)
        Me.txtCName.TabIndex = 30
        '
        'txtPhNo
        '
        Me.txtPhNo.BackColor = System.Drawing.Color.White
        Me.txtPhNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPhNo.Enabled = False
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhNo.Location = New System.Drawing.Point(86, 36)
        Me.txtPhNo.Name = "txtPhNo"
        Me.txtPhNo.Size = New System.Drawing.Size(257, 33)
        Me.txtPhNo.TabIndex = 2
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(6, 8)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(50, 26)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "အမည်"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(6, 43)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(71, 26)
        Me.Label14.TabIndex = 2
        Me.Label14.Text = "ဖုန်းနံပါတ်"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(6, 79)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(46, 22)
        Me.Label15.TabIndex = 4
        Me.Label15.Text = "လိပ်စာ"
        '
        'txtAddress
        '
        Me.txtAddress.BackColor = System.Drawing.Color.White
        Me.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddress.Enabled = False
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(86, 72)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(257, 33)
        Me.txtAddress.TabIndex = 3
        '
        'txtSStore
        '
        Me.txtSStore.Location = New System.Drawing.Point(390, 343)
        Me.txtSStore.Name = "txtSStore"
        Me.txtSStore.Size = New System.Drawing.Size(15, 28)
        Me.txtSStore.TabIndex = 3191
        Me.txtSStore.Visible = False
        '
        'FrmCPaidByVr
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(346, 473)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtCName)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtSStore)
        Me.Controls.Add(Me.txtRAmt)
        Me.Controls.Add(Me.txtPhNo)
        Me.Controls.Add(Me.txtVr)
        Me.Controls.Add(Me.CAID)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.uiBtnAdd)
        Me.Controls.Add(Me.txtPaidAmt)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.txtDate)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.txtSDt)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.cboStation)
        Me.Controls.Add(Me.txtCash)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtRemark)
        Me.Controls.Add(Me.Label9)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCPaidByVr"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ဘောက်ချာလိုက်ငွေပေးချေရန်"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtDate As DateTimePicker
    Friend WithEvents Label17 As Label
    Friend WithEvents txtSDt As TextBox
    Friend WithEvents cboStation As ComboBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents uiBtnAdd As Button
    Friend WithEvents txtCName As TextBox
    Friend WithEvents txtPhNo As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPaidAmt As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents CAID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtRAmt As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtVr As TextBox
    Friend WithEvents txtSStore As TextBox
End Class
