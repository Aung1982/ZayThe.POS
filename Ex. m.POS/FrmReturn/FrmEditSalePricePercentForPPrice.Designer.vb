<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEditSalePricePercentForPPrice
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEditSalePricePercentForPPrice))
        Me.Label2 = New System.Windows.Forms.Label()
        Me.uiBtnAdd = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtPercent = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtStore = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtCatg = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(4, 99)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 26)
        Me.Label2.TabIndex = 3294
        Me.Label2.Text = "ရောင်းဈေး"
        '
        'uiBtnAdd
        '
        Me.uiBtnAdd.BackColor = System.Drawing.Color.White
        Me.uiBtnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.uiBtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.uiBtnAdd.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.uiBtnAdd.ForeColor = System.Drawing.Color.White
        Me.uiBtnAdd.Location = New System.Drawing.Point(235, 137)
        Me.uiBtnAdd.Name = "uiBtnAdd"
        Me.uiBtnAdd.Size = New System.Drawing.Size(134, 35)
        Me.uiBtnAdd.TabIndex = 3287
        Me.uiBtnAdd.Text = "Ok"
        Me.uiBtnAdd.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(120, 101)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(24, 26)
        Me.Label1.TabIndex = 3292
        Me.Label1.Text = "%"
        '
        'txtPercent
        '
        Me.txtPercent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPercent.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPercent.Location = New System.Drawing.Point(84, 97)
        Me.txtPercent.Name = "txtPercent"
        Me.txtPercent.Size = New System.Drawing.Size(32, 33)
        Me.txtPercent.TabIndex = 3286
        Me.txtPercent.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(4, 62)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(46, 26)
        Me.Label14.TabIndex = 3289
        Me.Label14.Text = "နေရာ"
        '
        'txtStore
        '
        Me.txtStore.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStore.Enabled = False
        Me.txtStore.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStore.Location = New System.Drawing.Point(84, 59)
        Me.txtStore.Name = "txtStore"
        Me.txtStore.Size = New System.Drawing.Size(285, 33)
        Me.txtStore.TabIndex = 3291
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(4, 13)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(78, 26)
        Me.Label10.TabIndex = 3288
        Me.Label10.Text = "အမျိုးအစား"
        '
        'txtCatg
        '
        Me.txtCatg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCatg.Enabled = False
        Me.txtCatg.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCatg.Location = New System.Drawing.Point(84, 12)
        Me.txtCatg.Multiline = True
        Me.txtCatg.Name = "txtCatg"
        Me.txtCatg.Size = New System.Drawing.Size(285, 44)
        Me.txtCatg.TabIndex = 3290
        '
        'FrmEditSalePricePercentForPPrice
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(375, 178)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.uiBtnAdd)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtPercent)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.txtStore)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtCatg)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmEditSalePricePercentForPPrice"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ရောင်းဈေးသတ်မှတ်ရန် ( ဝယ်ဈေးအပေါ် % ) "
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents uiBtnAdd As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtPercent As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txtStore As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtCatg As TextBox
End Class
