<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmToWeb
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmToWeb))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtMinPrc = New System.Windows.Forms.TextBox()
        Me.cboSType = New System.Windows.Forms.ComboBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.cboChildCatg = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtBrd = New System.Windows.Forms.TextBox()
        Me.txtDrp = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cboSubCatg = New System.Windows.Forms.ComboBox()
        Me.cboCatg = New System.Windows.Forms.ComboBox()
        Me.AID = New System.Windows.Forms.TextBox()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtexpdate = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtItmQty = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.cboSTypeAID = New System.Windows.Forms.ComboBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtMinPrc)
        Me.GroupBox1.Controls.Add(Me.cboSType)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.cboChildCatg)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.txtBrd)
        Me.GroupBox1.Controls.Add(Me.txtDrp)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.cboSubCatg)
        Me.GroupBox1.Controls.Add(Me.cboCatg)
        Me.GroupBox1.Controls.Add(Me.AID)
        Me.GroupBox1.Controls.Add(Me.txtDiscount)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.txtPrice)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtName)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Location = New System.Drawing.Point(511, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(609, 435)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        '
        'txtMinPrc
        '
        Me.txtMinPrc.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMinPrc.Location = New System.Drawing.Point(129, 394)
        Me.txtMinPrc.Name = "txtMinPrc"
        Me.txtMinPrc.Size = New System.Drawing.Size(105, 33)
        Me.txtMinPrc.TabIndex = 8
        '
        'cboSType
        '
        Me.cboSType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSType.BackColor = System.Drawing.Color.White
        Me.cboSType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSType.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSType.ForeColor = System.Drawing.Color.Black
        Me.cboSType.FormattingEnabled = True
        Me.cboSType.Location = New System.Drawing.Point(129, 357)
        Me.cboSType.Name = "cboSType"
        Me.cboSType.Size = New System.Drawing.Size(474, 34)
        Me.cboSType.TabIndex = 7
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(5, 361)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(124, 26)
        Me.Label13.TabIndex = 3334
        Me.Label13.Text = "လက်လီ/လက်ကား"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label12.Location = New System.Drawing.Point(7, 397)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(74, 26)
        Me.Label12.TabIndex = 3333
        Me.Label12.Text = "Low Price"
        '
        'cboChildCatg
        '
        Me.cboChildCatg.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboChildCatg.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboChildCatg.BackColor = System.Drawing.Color.White
        Me.cboChildCatg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboChildCatg.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboChildCatg.ForeColor = System.Drawing.Color.Black
        Me.cboChildCatg.FormattingEnabled = True
        Me.cboChildCatg.Location = New System.Drawing.Point(129, 320)
        Me.cboChildCatg.Name = "cboChildCatg"
        Me.cboChildCatg.Size = New System.Drawing.Size(474, 34)
        Me.cboChildCatg.TabIndex = 6
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label11.Location = New System.Drawing.Point(7, 323)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(106, 26)
        Me.Label11.TabIndex = 3332
        Me.Label11.Text = "Child Category"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(7, 213)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(50, 26)
        Me.Label7.TabIndex = 3330
        Me.Label7.Text = "Brand"
        '
        'txtBrd
        '
        Me.txtBrd.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBrd.Location = New System.Drawing.Point(129, 213)
        Me.txtBrd.Name = "txtBrd"
        Me.txtBrd.Size = New System.Drawing.Size(474, 33)
        Me.txtBrd.TabIndex = 3
        '
        'txtDrp
        '
        Me.txtDrp.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDrp.Location = New System.Drawing.Point(129, 72)
        Me.txtDrp.Multiline = True
        Me.txtDrp.Name = "txtDrp"
        Me.txtDrp.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDrp.Size = New System.Drawing.Size(474, 139)
        Me.txtDrp.TabIndex = 2
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(7, 76)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(83, 26)
        Me.Label5.TabIndex = 3329
        Me.Label5.Text = "Description"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(577, 399)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(21, 22)
        Me.Label4.TabIndex = 3328
        Me.Label4.Text = "%"
        '
        'cboSubCatg
        '
        Me.cboSubCatg.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSubCatg.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSubCatg.BackColor = System.Drawing.Color.White
        Me.cboSubCatg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSubCatg.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSubCatg.ForeColor = System.Drawing.Color.Black
        Me.cboSubCatg.FormattingEnabled = True
        Me.cboSubCatg.Location = New System.Drawing.Point(129, 284)
        Me.cboSubCatg.Name = "cboSubCatg"
        Me.cboSubCatg.Size = New System.Drawing.Size(474, 34)
        Me.cboSubCatg.TabIndex = 5
        '
        'cboCatg
        '
        Me.cboCatg.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCatg.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCatg.BackColor = System.Drawing.Color.White
        Me.cboCatg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCatg.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboCatg.ForeColor = System.Drawing.Color.Black
        Me.cboCatg.FormattingEnabled = True
        Me.cboCatg.Location = New System.Drawing.Point(129, 248)
        Me.cboCatg.Name = "cboCatg"
        Me.cboCatg.Size = New System.Drawing.Size(474, 34)
        Me.cboCatg.TabIndex = 4
        '
        'AID
        '
        Me.AID.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AID.Location = New System.Drawing.Point(7, 44)
        Me.AID.Name = "AID"
        Me.AID.Size = New System.Drawing.Size(34, 33)
        Me.AID.TabIndex = 21
        Me.AID.Visible = False
        '
        'txtDiscount
        '
        Me.txtDiscount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscount.Location = New System.Drawing.Point(530, 394)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(40, 33)
        Me.txtDiscount.TabIndex = 10
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(459, 397)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(67, 26)
        Me.Label10.TabIndex = 15
        Me.Label10.Text = "Discount"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(7, 287)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(97, 26)
        Me.Label8.TabIndex = 12
        Me.Label8.Text = "Sub Category"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(7, 252)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(69, 26)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "Category"
        '
        'txtPrice
        '
        Me.txtPrice.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrice.Location = New System.Drawing.Point(337, 394)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(119, 33)
        Me.txtPrice.TabIndex = 9
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(237, 397)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(83, 26)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Hight Price"
        '
        'txtName
        '
        Me.txtName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(129, 15)
        Me.txtName.Multiline = True
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(474, 56)
        Me.txtName.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(7, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "အမည်"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(7, 16)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(103, 26)
        Me.Label14.TabIndex = 18
        Me.Label14.Text = "လက်ကျန် Post"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.White
        Me.Button2.Location = New System.Drawing.Point(1033, 457)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(87, 66)
        Me.Button2.TabIndex = 11
        Me.Button2.Text = "Post"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtexpdate)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.txtItmQty)
        Me.GroupBox2.Controls.Add(Me.Label14)
        Me.GroupBox2.Location = New System.Drawing.Point(511, 445)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(504, 85)
        Me.GroupBox2.TabIndex = 22
        Me.GroupBox2.TabStop = False
        '
        'txtexpdate
        '
        Me.txtexpdate.BackColor = System.Drawing.Color.White
        Me.txtexpdate.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtexpdate.Enabled = False
        Me.txtexpdate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtexpdate.ForeColor = System.Drawing.Color.Blue
        Me.txtexpdate.Location = New System.Drawing.Point(156, 50)
        Me.txtexpdate.Name = "txtexpdate"
        Me.txtexpdate.Size = New System.Drawing.Size(334, 26)
        Me.txtexpdate.TabIndex = 3396
        Me.txtexpdate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(7, 50)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(140, 26)
        Me.Label9.TabIndex = 3395
        Me.Label9.Text = "Package expire date"
        '
        'txtItmQty
        '
        Me.txtItmQty.BackColor = System.Drawing.Color.White
        Me.txtItmQty.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtItmQty.Enabled = False
        Me.txtItmQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItmQty.ForeColor = System.Drawing.Color.Blue
        Me.txtItmQty.Location = New System.Drawing.Point(156, 16)
        Me.txtItmQty.Name = "txtItmQty"
        Me.txtItmQty.Size = New System.Drawing.Size(334, 26)
        Me.txtItmQty.TabIndex = 3394
        Me.txtItmQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(4, 510)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 22)
        Me.Label3.TabIndex = 23
        Me.Label3.Text = "5 in x 5 in"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Location = New System.Drawing.Point(5, 7)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(500, 500)
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        'cboSTypeAID
        '
        Me.cboSTypeAID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSTypeAID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSTypeAID.BackColor = System.Drawing.Color.White
        Me.cboSTypeAID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSTypeAID.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSTypeAID.ForeColor = System.Drawing.Color.Black
        Me.cboSTypeAID.FormattingEnabled = True
        Me.cboSTypeAID.Location = New System.Drawing.Point(620, 551)
        Me.cboSTypeAID.Name = "cboSTypeAID"
        Me.cboSTypeAID.Size = New System.Drawing.Size(263, 34)
        Me.cboSTypeAID.TabIndex = 3335
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.Red
        Me.Label15.Location = New System.Drawing.Point(317, 398)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(18, 26)
        Me.Label15.TabIndex = 3335
        Me.Label15.Text = "*"
        '
        'FrmToWeb
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1127, 533)
        Me.Controls.Add(Me.cboSTypeAID)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Button2)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmToWeb"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Post တင်ရန်"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents Label8 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents AID As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtItmQty As TextBox
    Friend WithEvents cboCatg As ComboBox
    Friend WithEvents cboSubCatg As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtBrd As TextBox
    Friend WithEvents txtDrp As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtexpdate As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents cboChildCatg As ComboBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtMinPrc As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents cboSType As ComboBox
    Friend WithEvents Label13 As Label
    Friend WithEvents cboSTypeAID As ComboBox
    Friend WithEvents Label15 As Label
End Class
