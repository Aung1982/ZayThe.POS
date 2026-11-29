<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPPriceEdit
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPPriceEdit))
        Me.Button1 = New System.Windows.Forms.Button()
        Me.lblSg2 = New System.Windows.Forms.Label()
        Me.lblSg1 = New System.Windows.Forms.Label()
        Me.txtStockQty = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtQty = New System.Windows.Forms.TextBox()
        Me.txtAmt = New System.Windows.Forms.TextBox()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.txtCurStd = New System.Windows.Forms.TextBox()
        Me.OrgQty = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.AID = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(195, 5)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(63, 35)
        Me.Button1.TabIndex = 3294
        Me.Button1.Text = "Ok"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'lblSg2
        '
        Me.lblSg2.AutoSize = True
        Me.lblSg2.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSg2.Location = New System.Drawing.Point(718, 226)
        Me.lblSg2.Name = "lblSg2"
        Me.lblSg2.Size = New System.Drawing.Size(23, 22)
        Me.lblSg2.TabIndex = 25
        Me.lblSg2.Text = "Ks"
        Me.lblSg2.Visible = False
        '
        'lblSg1
        '
        Me.lblSg1.AutoSize = True
        Me.lblSg1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSg1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblSg1.Location = New System.Drawing.Point(146, 8)
        Me.lblSg1.Name = "lblSg1"
        Me.lblSg1.Size = New System.Drawing.Size(27, 26)
        Me.lblSg1.TabIndex = 24
        Me.lblSg1.Text = "Ks"
        '
        'txtStockQty
        '
        Me.txtStockQty.Enabled = False
        Me.txtStockQty.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStockQty.Location = New System.Drawing.Point(268, 220)
        Me.txtStockQty.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStockQty.Name = "txtStockQty"
        Me.txtStockQty.Size = New System.Drawing.Size(141, 30)
        Me.txtStockQty.TabIndex = 23
        Me.txtStockQty.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(134, 224)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(116, 22)
        Me.Label1.TabIndex = 21
        Me.Label1.Text = "အဝယ် အရေအတွက်"
        Me.Label1.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(250, 223)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(13, 22)
        Me.Label2.TabIndex = 22
        Me.Label2.Text = ":"
        Me.Label2.Visible = False
        '
        'txtQty
        '
        Me.txtQty.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQty.Location = New System.Drawing.Point(268, 255)
        Me.txtQty.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Size = New System.Drawing.Size(141, 30)
        Me.txtQty.TabIndex = 20
        Me.txtQty.Visible = False
        '
        'txtAmt
        '
        Me.txtAmt.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmt.Location = New System.Drawing.Point(573, 223)
        Me.txtAmt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAmt.Name = "txtAmt"
        Me.txtAmt.Size = New System.Drawing.Size(141, 30)
        Me.txtAmt.TabIndex = 19
        Me.txtAmt.Visible = False
        '
        'txtPrice
        '
        Me.txtPrice.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrice.Location = New System.Drawing.Point(3, 5)
        Me.txtPrice.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(141, 33)
        Me.txtPrice.TabIndex = 18
        Me.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCurStd
        '
        Me.txtCurStd.Location = New System.Drawing.Point(51, 165)
        Me.txtCurStd.Name = "txtCurStd"
        Me.txtCurStd.Size = New System.Drawing.Size(30, 28)
        Me.txtCurStd.TabIndex = 3292
        Me.txtCurStd.Visible = False
        '
        'OrgQty
        '
        Me.OrgQty.Location = New System.Drawing.Point(15, 165)
        Me.OrgQty.Name = "OrgQty"
        Me.OrgQty.Size = New System.Drawing.Size(30, 28)
        Me.OrgQty.TabIndex = 3290
        Me.OrgQty.Visible = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(134, 259)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(121, 22)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "ပြင်မည့် အရေအတွက်"
        Me.Label10.Visible = False
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(250, 258)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(13, 22)
        Me.Label18.TabIndex = 15
        Me.Label18.Text = ":"
        Me.Label18.Visible = False
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(555, 227)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(13, 22)
        Me.Label19.TabIndex = 17
        Me.Label19.Text = ":"
        Me.Label19.Visible = False
        '
        'AID
        '
        Me.AID.Location = New System.Drawing.Point(87, 165)
        Me.AID.Name = "AID"
        Me.AID.Size = New System.Drawing.Size(30, 28)
        Me.AID.TabIndex = 3293
        Me.AID.Visible = False
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(439, 228)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(63, 22)
        Me.Label15.TabIndex = 4
        Me.Label15.Text = "ကျသင့်ငွေ"
        Me.Label15.Visible = False
        '
        'frmPPriceEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(264, 44)
        Me.Controls.Add(Me.lblSg1)
        Me.Controls.Add(Me.lblSg2)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txtCurStd)
        Me.Controls.Add(Me.txtAmt)
        Me.Controls.Add(Me.txtStockQty)
        Me.Controls.Add(Me.OrgQty)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Label19)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.AID)
        Me.Controls.Add(Me.txtQty)
        Me.Controls.Add(Me.Label18)
        Me.Controls.Add(Me.Label10)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPPriceEdit"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "အဝယ်ပြင်ရန် (ဝယ်ဈေး)"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents lblSg2 As Label
    Friend WithEvents lblSg1 As Label
    Friend WithEvents txtStockQty As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtQty As TextBox
    Friend WithEvents txtAmt As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtCurStd As TextBox
    Friend WithEvents OrgQty As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents AID As TextBox
    Friend WithEvents Label15 As Label
End Class
