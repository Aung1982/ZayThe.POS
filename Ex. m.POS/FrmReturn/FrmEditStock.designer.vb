<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEditStock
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEditStock))
        Me.txtPkSize = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblPUnit = New System.Windows.Forms.LinkLabel()
        Me.lblUnit = New System.Windows.Forms.LinkLabel()
        Me.lblCatg = New System.Windows.Forms.LinkLabel()
        Me.cboUnitPk = New System.Windows.Forms.ComboBox()
        Me.txtBarcode = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cboUnit = New System.Windows.Forms.ComboBox()
        Me.CboItCatg = New System.Windows.Forms.ComboBox()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtReorder = New System.Windows.Forms.TextBox()
        Me.txtStore = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.txtCatg = New System.Windows.Forms.TextBox()
        Me.txtUnit = New System.Windows.Forms.TextBox()
        Me.txtPUnit = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'txtPkSize
        '
        Me.txtPkSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPkSize.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPkSize.Location = New System.Drawing.Point(222, 261)
        Me.txtPkSize.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPkSize.Name = "txtPkSize"
        Me.txtPkSize.Size = New System.Drawing.Size(62, 33)
        Me.txtPkSize.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(155, 251)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 52)
        Me.Label2.TabIndex = 3166
        Me.Label2.Text = "Packing" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "size"
        '
        'lblPUnit
        '
        Me.lblPUnit.AutoSize = True
        Me.lblPUnit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPUnit.Location = New System.Drawing.Point(4, 222)
        Me.lblPUnit.Name = "lblPUnit"
        Me.lblPUnit.Size = New System.Drawing.Size(80, 26)
        Me.lblPUnit.TabIndex = 3164
        Me.lblPUnit.TabStop = True
        Me.lblPUnit.Text = "ပါကင် Unit"
        '
        'lblUnit
        '
        Me.lblUnit.AutoSize = True
        Me.lblUnit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUnit.Location = New System.Drawing.Point(4, 185)
        Me.lblUnit.Name = "lblUnit"
        Me.lblUnit.Size = New System.Drawing.Size(39, 26)
        Me.lblUnit.TabIndex = 3163
        Me.lblUnit.TabStop = True
        Me.lblUnit.Text = "Unit"
        '
        'lblCatg
        '
        Me.lblCatg.AutoSize = True
        Me.lblCatg.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCatg.Location = New System.Drawing.Point(4, 145)
        Me.lblCatg.Name = "lblCatg"
        Me.lblCatg.Size = New System.Drawing.Size(78, 26)
        Me.lblCatg.TabIndex = 3162
        Me.lblCatg.TabStop = True
        Me.lblCatg.Text = "အမျိုးအစား"
        '
        'cboUnitPk
        '
        Me.cboUnitPk.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboUnitPk.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboUnitPk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboUnitPk.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboUnitPk.Location = New System.Drawing.Point(94, 216)
        Me.cboUnitPk.Name = "cboUnitPk"
        Me.cboUnitPk.Size = New System.Drawing.Size(190, 34)
        Me.cboUnitPk.TabIndex = 3160
        '
        'txtBarcode
        '
        Me.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBarcode.Enabled = False
        Me.txtBarcode.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarcode.Location = New System.Drawing.Point(94, 38)
        Me.txtBarcode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtBarcode.Name = "txtBarcode"
        Me.txtBarcode.Size = New System.Drawing.Size(190, 33)
        Me.txtBarcode.TabIndex = 3159
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(4, 43)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 26)
        Me.Label3.TabIndex = 3157
        Me.Label3.Text = "Barcode"
        '
        'cboUnit
        '
        Me.cboUnit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboUnit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboUnit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboUnit.Location = New System.Drawing.Point(94, 178)
        Me.cboUnit.Name = "cboUnit"
        Me.cboUnit.Size = New System.Drawing.Size(190, 34)
        Me.cboUnit.TabIndex = 2
        '
        'CboItCatg
        '
        Me.CboItCatg.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.CboItCatg.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.CboItCatg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboItCatg.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.CboItCatg.Location = New System.Drawing.Point(94, 141)
        Me.CboItCatg.Name = "CboItCatg"
        Me.CboItCatg.Size = New System.Drawing.Size(190, 34)
        Me.CboItCatg.TabIndex = 1
        '
        'txtName
        '
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(94, 73)
        Me.txtName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtName.Multiline = True
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(190, 65)
        Me.txtName.TabIndex = 23
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(4, 77)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 26)
        Me.Label1.TabIndex = 21
        Me.Label1.Text = "အမည်"
        '
        'txtReorder
        '
        Me.txtReorder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReorder.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReorder.Location = New System.Drawing.Point(94, 261)
        Me.txtReorder.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtReorder.Name = "txtReorder"
        Me.txtReorder.Size = New System.Drawing.Size(56, 33)
        Me.txtReorder.TabIndex = 3
        '
        'txtStore
        '
        Me.txtStore.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStore.Enabled = False
        Me.txtStore.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStore.Location = New System.Drawing.Point(94, 3)
        Me.txtStore.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStore.Name = "txtStore"
        Me.txtStore.Size = New System.Drawing.Size(190, 33)
        Me.txtStore.TabIndex = 18
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(4, 8)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(46, 26)
        Me.Label14.TabIndex = 2
        Me.Label14.Text = "နေရာ"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(4, 264)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(61, 26)
        Me.Label15.TabIndex = 4
        Me.Label15.Text = "Reorder"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(150, 306)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(134, 35)
        Me.Button1.TabIndex = 5
        Me.Button1.Text = "Ok"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'txtCatg
        '
        Me.txtCatg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCatg.Enabled = False
        Me.txtCatg.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCatg.Location = New System.Drawing.Point(14, 354)
        Me.txtCatg.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtCatg.Name = "txtCatg"
        Me.txtCatg.Size = New System.Drawing.Size(26, 30)
        Me.txtCatg.TabIndex = 3165
        Me.txtCatg.Visible = False
        '
        'txtUnit
        '
        Me.txtUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUnit.Enabled = False
        Me.txtUnit.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUnit.Location = New System.Drawing.Point(49, 354)
        Me.txtUnit.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtUnit.Name = "txtUnit"
        Me.txtUnit.Size = New System.Drawing.Size(26, 30)
        Me.txtUnit.TabIndex = 3176
        Me.txtUnit.Visible = False
        '
        'txtPUnit
        '
        Me.txtPUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPUnit.Enabled = False
        Me.txtPUnit.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPUnit.Location = New System.Drawing.Point(81, 354)
        Me.txtPUnit.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPUnit.Name = "txtPUnit"
        Me.txtPUnit.Size = New System.Drawing.Size(26, 30)
        Me.txtPUnit.TabIndex = 3177
        Me.txtPUnit.Visible = False
        '
        'FrmEditStock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(287, 348)
        Me.Controls.Add(Me.txtPkSize)
        Me.Controls.Add(Me.txtPUnit)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtUnit)
        Me.Controls.Add(Me.lblPUnit)
        Me.Controls.Add(Me.txtCatg)
        Me.Controls.Add(Me.lblUnit)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.lblCatg)
        Me.Controls.Add(Me.cboUnitPk)
        Me.Controls.Add(Me.txtReorder)
        Me.Controls.Add(Me.txtBarcode)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.cboUnit)
        Me.Controls.Add(Me.txtStore)
        Me.Controls.Add(Me.CboItCatg)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtName)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmEditStock"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "အမျိုးအစား၊ Unit, Reorder ပြင်ရန်"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtName As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtReorder As TextBox
    Friend WithEvents txtStore As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents CboItCatg As ComboBox
    Friend WithEvents cboUnit As ComboBox
    Friend WithEvents txtBarcode As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents cboUnitPk As ComboBox
    Friend WithEvents lblPUnit As LinkLabel
    Friend WithEvents lblUnit As LinkLabel
    Friend WithEvents lblCatg As LinkLabel
    Friend WithEvents txtCatg As TextBox
    Friend WithEvents txtUnit As TextBox
    Friend WithEvents txtPUnit As TextBox
    Friend WithEvents txtPkSize As TextBox
    Friend WithEvents Label2 As Label
End Class
