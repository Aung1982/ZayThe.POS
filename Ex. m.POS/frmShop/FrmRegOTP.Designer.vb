<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRegOTP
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRegOTP))
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnOtpSend = New System.Windows.Forms.Button()
        Me.txtRegPhNo = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.RadioButton2 = New System.Windows.Forms.RadioButton()
        Me.chkMail = New System.Windows.Forms.RadioButton()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Blue
        Me.Label4.Location = New System.Drawing.Point(258, 52)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(76, 22)
        Me.Label4.TabIndex = 3215
        Me.Label4.Text = "09961238123"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(166, 54)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 19)
        Me.Label1.TabIndex = 3214
        Me.Label1.Text = "Example Ph. No:"
        '
        'btnOtpSend
        '
        Me.btnOtpSend.BackColor = System.Drawing.SystemColors.Control
        Me.btnOtpSend.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOtpSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOtpSend.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOtpSend.ForeColor = System.Drawing.Color.White
        Me.btnOtpSend.Location = New System.Drawing.Point(363, 134)
        Me.btnOtpSend.Name = "btnOtpSend"
        Me.btnOtpSend.Size = New System.Drawing.Size(120, 41)
        Me.btnOtpSend.TabIndex = 3213
        Me.btnOtpSend.Text = "Send OTP"
        Me.btnOtpSend.UseVisualStyleBackColor = False
        '
        'txtRegPhNo
        '
        Me.txtRegPhNo.BackColor = System.Drawing.Color.White
        Me.txtRegPhNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRegPhNo.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRegPhNo.Location = New System.Drawing.Point(170, 18)
        Me.txtRegPhNo.Name = "txtRegPhNo"
        Me.txtRegPhNo.Size = New System.Drawing.Size(298, 33)
        Me.txtRegPhNo.TabIndex = 3208
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.RadioButton2)
        Me.GroupBox1.Controls.Add(Me.chkMail)
        Me.GroupBox1.Controls.Add(Me.txtEmail)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtRegPhNo)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(474, 122)
        Me.GroupBox1.TabIndex = 3216
        Me.GroupBox1.TabStop = False
        '
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = True
        Me.RadioButton2.Checked = True
        Me.RadioButton2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.RadioButton2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.RadioButton2.Location = New System.Drawing.Point(3, 21)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.RadioButton2.Size = New System.Drawing.Size(154, 30)
        Me.RadioButton2.TabIndex = 3220
        Me.RadioButton2.TabStop = True
        Me.RadioButton2.Text = "Registration Ph No."
        Me.RadioButton2.UseVisualStyleBackColor = True
        '
        'chkMail
        '
        Me.chkMail.AutoSize = True
        Me.chkMail.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.chkMail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkMail.Location = New System.Drawing.Point(37, 80)
        Me.chkMail.Name = "chkMail"
        Me.chkMail.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkMail.Size = New System.Drawing.Size(120, 30)
        Me.chkMail.TabIndex = 3219
        Me.chkMail.Text = "eMail Address "
        Me.chkMail.UseVisualStyleBackColor = True
        '
        'txtEmail
        '
        Me.txtEmail.BackColor = System.Drawing.Color.White
        Me.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmail.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmail.Location = New System.Drawing.Point(170, 79)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(298, 33)
        Me.txtEmail.TabIndex = 3216
        '
        'FrmRegOTP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(490, 181)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnOtpSend)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmRegOTP"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PHONE NO."
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label4 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnOtpSend As Button
    Friend WithEvents txtRegPhNo As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents chkMail As RadioButton
    Friend WithEvents txtEmail As TextBox
End Class
