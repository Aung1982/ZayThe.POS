<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPurchaseEdit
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPurchaseEdit))
        Me.txtCurRate = New System.Windows.Forms.TextBox()
        Me.lblRate = New System.Windows.Forms.Label()
        Me.txtRjQty = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtStockQty = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtQty = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtPOrgQty = New System.Windows.Forms.TextBox()
        Me.txtAmt = New System.Windows.Forms.TextBox()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.txtCurStd = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.txtBCode = New System.Windows.Forms.TextBox()
        Me.txtStore = New System.Windows.Forms.TextBox()
        Me.txtpAID = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'txtCurRate
        '
        Me.txtCurRate.Enabled = False
        Me.txtCurRate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCurRate.Location = New System.Drawing.Point(170, 190)
        Me.txtCurRate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtCurRate.Name = "txtCurRate"
        Me.txtCurRate.Size = New System.Drawing.Size(127, 33)
        Me.txtCurRate.TabIndex = 3170
        '
        'lblRate
        '
        Me.lblRate.AutoSize = True
        Me.lblRate.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblRate.Location = New System.Drawing.Point(7, 195)
        Me.lblRate.Name = "lblRate"
        Me.lblRate.Size = New System.Drawing.Size(13, 22)
        Me.lblRate.TabIndex = 3170
        Me.lblRate.Text = "."
        '
        'txtRjQty
        '
        Me.txtRjQty.Enabled = False
        Me.txtRjQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRjQty.Location = New System.Drawing.Point(170, 146)
        Me.txtRjQty.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtRjQty.Name = "txtRjQty"
        Me.txtRjQty.Size = New System.Drawing.Size(127, 33)
        Me.txtRjQty.TabIndex = 3169
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(7, 141)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(155, 52)
        Me.Label2.TabIndex = 3168
        Me.Label2.Text = "အဝယ်စာရင်းမှ နုတ်မည့် " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "အရေအတွက်"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(7, 114)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(225, 19)
        Me.Label1.TabIndex = 3167
        Me.Label1.Text = "မှတ်ချက်။ ဝယ်ယူခဲ့သည့်အရေအတွက်သာထည့်ပါ၊"
        '
        'txtStockQty
        '
        Me.txtStockQty.Enabled = False
        Me.txtStockQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStockQty.Location = New System.Drawing.Point(170, 4)
        Me.txtStockQty.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStockQty.Name = "txtStockQty"
        Me.txtStockQty.Size = New System.Drawing.Size(127, 33)
        Me.txtStockQty.TabIndex = 23
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(7, 8)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(153, 26)
        Me.Label5.TabIndex = 24
        Me.Label5.Text = "လက်ကျန် အရေအတွက်"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(7, 46)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(133, 26)
        Me.Label3.TabIndex = 21
        Me.Label3.Text = "အဝယ် အရေအတွက်"
        '
        'txtQty
        '
        Me.txtQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQty.Location = New System.Drawing.Point(170, 80)
        Me.txtQty.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Size = New System.Drawing.Size(127, 33)
        Me.txtQty.TabIndex = 20
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(7, 84)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(90, 26)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "အရေအတွက်"
        '
        'txtPOrgQty
        '
        Me.txtPOrgQty.Enabled = False
        Me.txtPOrgQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPOrgQty.Location = New System.Drawing.Point(170, 43)
        Me.txtPOrgQty.Name = "txtPOrgQty"
        Me.txtPOrgQty.Size = New System.Drawing.Size(127, 33)
        Me.txtPOrgQty.TabIndex = 3166
        '
        'txtAmt
        '
        Me.txtAmt.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmt.Location = New System.Drawing.Point(457, 188)
        Me.txtAmt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAmt.Name = "txtAmt"
        Me.txtAmt.Size = New System.Drawing.Size(21, 30)
        Me.txtAmt.TabIndex = 19
        Me.txtAmt.Visible = False
        '
        'txtPrice
        '
        Me.txtPrice.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrice.Location = New System.Drawing.Point(457, 152)
        Me.txtPrice.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(21, 30)
        Me.txtPrice.TabIndex = 18
        Me.txtPrice.Visible = False
        '
        'txtCurStd
        '
        Me.txtCurStd.Location = New System.Drawing.Point(477, 189)
        Me.txtCurStd.Name = "txtCurStd"
        Me.txtCurStd.Size = New System.Drawing.Size(30, 28)
        Me.txtCurStd.TabIndex = 3169
        Me.txtCurStd.Visible = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(170, 228)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(127, 35)
        Me.Button1.TabIndex = 3289
        Me.Button1.Text = "Ok"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'txtBCode
        '
        Me.txtBCode.Enabled = False
        Me.txtBCode.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBCode.Location = New System.Drawing.Point(7, 254)
        Me.txtBCode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtBCode.Name = "txtBCode"
        Me.txtBCode.Size = New System.Drawing.Size(26, 30)
        Me.txtBCode.TabIndex = 3171
        Me.txtBCode.Visible = False
        '
        'txtStore
        '
        Me.txtStore.Enabled = False
        Me.txtStore.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStore.Location = New System.Drawing.Point(39, 254)
        Me.txtStore.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStore.Name = "txtStore"
        Me.txtStore.Size = New System.Drawing.Size(26, 30)
        Me.txtStore.TabIndex = 3290
        Me.txtStore.Visible = False
        '
        'txtpAID
        '
        Me.txtpAID.Enabled = False
        Me.txtpAID.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpAID.Location = New System.Drawing.Point(71, 254)
        Me.txtpAID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtpAID.Name = "txtpAID"
        Me.txtpAID.Size = New System.Drawing.Size(26, 30)
        Me.txtpAID.TabIndex = 3291
        Me.txtpAID.Visible = False
        '
        'FrmPurchaseEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(301, 270)
        Me.Controls.Add(Me.txtCurRate)
        Me.Controls.Add(Me.txtpAID)
        Me.Controls.Add(Me.lblRate)
        Me.Controls.Add(Me.txtStore)
        Me.Controls.Add(Me.txtRjQty)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtBCode)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txtStockQty)
        Me.Controls.Add(Me.txtCurStd)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtAmt)
        Me.Controls.Add(Me.txtQty)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtPOrgQty)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPurchaseEdit"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "အဝယ်ပြင်ရန် (အရေအတွက်)"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtPOrgQty As TextBox
    Friend WithEvents txtCurStd As TextBox
    Friend WithEvents txtAmt As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtStockQty As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtQty As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtRjQty As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtCurRate As TextBox
    Friend WithEvents lblRate As Label
    Friend WithEvents txtBCode As TextBox
    Friend WithEvents txtStore As TextBox
    Friend WithEvents txtpAID As TextBox
End Class
