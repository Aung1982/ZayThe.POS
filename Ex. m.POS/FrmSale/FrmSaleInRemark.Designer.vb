<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSaleInRemark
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSaleInRemark))
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtRmk = New System.Windows.Forms.TextBox()
        Me.Button16 = New System.Windows.Forms.Button()
        Me.ChkTrnPrice = New System.Windows.Forms.CheckBox()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtRmk)
        Me.GroupBox3.Location = New System.Drawing.Point(5, 8)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(538, 120)
        Me.GroupBox3.TabIndex = 7
        Me.GroupBox3.TabStop = False
        '
        'txtRmk
        '
        Me.txtRmk.BackColor = System.Drawing.Color.White
        Me.txtRmk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRmk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtRmk.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRmk.Location = New System.Drawing.Point(3, 24)
        Me.txtRmk.Multiline = True
        Me.txtRmk.Name = "txtRmk"
        Me.txtRmk.Size = New System.Drawing.Size(532, 93)
        Me.txtRmk.TabIndex = 1
        '
        'Button16
        '
        Me.Button16.BackColor = System.Drawing.Color.White
        Me.Button16.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button16.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button16.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button16.ForeColor = System.Drawing.Color.White
        Me.Button16.Location = New System.Drawing.Point(419, 147)
        Me.Button16.Name = "Button16"
        Me.Button16.Size = New System.Drawing.Size(124, 35)
        Me.Button16.TabIndex = 2
        Me.Button16.Text = "Close"
        Me.Button16.UseVisualStyleBackColor = False
        '
        'ChkTrnPrice
        '
        Me.ChkTrnPrice.AutoSize = True
        Me.ChkTrnPrice.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkTrnPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.ChkTrnPrice.Location = New System.Drawing.Point(5, 132)
        Me.ChkTrnPrice.Name = "ChkTrnPrice"
        Me.ChkTrnPrice.Size = New System.Drawing.Size(401, 56)
        Me.ChkTrnPrice.TabIndex = 2
        Me.ChkTrnPrice.Text = "Main Store - ရောင်းဈေးအတိုင်း Transfer လုပ်မည် (Check) Or " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Main Store ရောင်းဈေး " &
    "အတိုင်းထားမည် (Uncheck)။"
        Me.ChkTrnPrice.UseVisualStyleBackColor = True
        '
        'FrmSaleInRemark
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(551, 190)
        Me.Controls.Add(Me.ChkTrnPrice)
        Me.Controls.Add(Me.Button16)
        Me.Controls.Add(Me.GroupBox3)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSaleInRemark"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "မှတ်ချက်ထည့်ရန်"
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents txtRmk As TextBox
    Friend WithEvents Button16 As Button
    Friend WithEvents ChkTrnPrice As CheckBox
End Class
