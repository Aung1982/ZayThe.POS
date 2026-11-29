<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmOTP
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmOTP))
        Me.txtOTP = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.lblRegPhNo = New System.Windows.Forms.TextBox()
        Me.BackgroundWorker2 = New System.ComponentModel.BackgroundWorker()
        Me.lblreSend = New System.Windows.Forms.LinkLabel()
        Me.lblDisplay = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'txtOTP
        '
        Me.txtOTP.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtOTP.Font = New System.Drawing.Font("Pyidaungsu", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOTP.ForeColor = System.Drawing.Color.Blue
        Me.txtOTP.Location = New System.Drawing.Point(478, 249)
        Me.txtOTP.Name = "txtOTP"
        Me.txtOTP.Size = New System.Drawing.Size(184, 61)
        Me.txtOTP.TabIndex = 3359
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.Black
        Me.Panel3.Location = New System.Drawing.Point(476, 294)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(186, 1)
        Me.Panel3.TabIndex = 3362
        '
        'lblRegPhNo
        '
        Me.lblRegPhNo.BackColor = System.Drawing.Color.White
        Me.lblRegPhNo.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lblRegPhNo.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRegPhNo.ForeColor = System.Drawing.Color.Blue
        Me.lblRegPhNo.Location = New System.Drawing.Point(502, 107)
        Me.lblRegPhNo.Name = "lblRegPhNo"
        Me.lblRegPhNo.ReadOnly = True
        Me.lblRegPhNo.Size = New System.Drawing.Size(150, 33)
        Me.lblRegPhNo.TabIndex = 3363
        Me.lblRegPhNo.Text = "+9591234567"
        Me.lblRegPhNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'BackgroundWorker2
        '
        Me.BackgroundWorker2.WorkerReportsProgress = True
        '
        'lblreSend
        '
        Me.lblreSend.AutoSize = True
        Me.lblreSend.Location = New System.Drawing.Point(561, 143)
        Me.lblreSend.Name = "lblreSend"
        Me.lblreSend.Size = New System.Drawing.Size(30, 21)
        Me.lblreSend.TabIndex = 3364
        Me.lblreSend.TabStop = True
        Me.lblreSend.Text = "60 s"
        '
        'lblDisplay
        '
        Me.lblDisplay.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lblDisplay.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDisplay.ForeColor = System.Drawing.Color.Blue
        Me.lblDisplay.Location = New System.Drawing.Point(442, 68)
        Me.lblDisplay.Name = "lblDisplay"
        Me.lblDisplay.Size = New System.Drawing.Size(256, 33)
        Me.lblDisplay.TabIndex = 3365
        '
        'FrmOTP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.OTP_Send
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(784, 521)
        Me.Controls.Add(Me.lblDisplay)
        Me.Controls.Add(Me.lblreSend)
        Me.Controls.Add(Me.lblRegPhNo)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.txtOTP)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmOTP"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "O T P"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtOTP As TextBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblRegPhNo As TextBox
    Friend WithEvents BackgroundWorker2 As System.ComponentModel.BackgroundWorker
    Friend WithEvents lblreSend As LinkLabel
    Friend WithEvents lblDisplay As TextBox
End Class
