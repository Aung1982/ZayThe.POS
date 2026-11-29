<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCSale
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle23 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle24 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle21 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle22 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle25 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle30 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle26 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle27 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle28 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle29 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.cboSlaeType = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.txtQty = New System.Windows.Forms.TextBox()
        Me.txtBarCode = New System.Windows.Forms.TextBox()
        Me.txtTotal = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SaleDgv = New System.Windows.Forms.DataGridView()
        Me.ID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmployeeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DgvQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RadByPack = New System.Windows.Forms.RadioButton()
        Me.RadByOne = New System.Windows.Forms.RadioButton()
        Me.chkEditPrice = New System.Windows.Forms.CheckBox()
        Me.chkQty = New System.Windows.Forms.CheckBox()
        Me.lblQty = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnFresh = New System.Windows.Forms.LinkLabel()
        Me.DataGridView2 = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtItDiscount = New System.Windows.Forms.TextBox()
        Me.txtPackSize = New System.Windows.Forms.TextBox()
        Me.txtPerPrice = New System.Windows.Forms.TextBox()
        Me.chkDisPer = New System.Windows.Forms.CheckBox()
        Me.bgWorker = New System.ComponentModel.BackgroundWorker()
        Me.txtBcodeEnt = New System.Windows.Forms.TextBox()
        Me.lblDisPer = New System.Windows.Forms.Label()
        Me.lblSearchSign = New System.Windows.Forms.Label()
        Me.lblTotalQty = New System.Windows.Forms.Label()
        Me.lblCustomerName = New System.Windows.Forms.Label()
        Me.BtnNew = New System.Windows.Forms.Button()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        CType(Me.SaleDgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cboSlaeType
        '
        Me.cboSlaeType.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboSlaeType.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.cboSlaeType.ForeColor = System.Drawing.Color.Black
        Me.cboSlaeType.FormattingEnabled = True
        Me.cboSlaeType.Items.AddRange(New Object() {"Retails (F10)", "Wholesales 1", "Wholesales 2", "Wholesales 3"})
        Me.cboSlaeType.Location = New System.Drawing.Point(623, 106)
        Me.cboSlaeType.Name = "cboSlaeType"
        Me.cboSlaeType.Size = New System.Drawing.Size(130, 41)
        Me.cboSlaeType.TabIndex = 3202
        Me.cboSlaeType.Text = "Wholesale 2"
        '
        'Label7
        '
        Me.Label7.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 9.75!)
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label7.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label7.Location = New System.Drawing.Point(920, 102)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(52, 22)
        Me.Label7.TabIndex = 3201
        Me.Label7.Text = "ဈေးနှုန်း"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtPrice
        '
        Me.txtPrice.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPrice.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.txtPrice.ForeColor = System.Drawing.Color.Black
        Me.txtPrice.Location = New System.Drawing.Point(975, 106)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(115, 40)
        Me.txtPrice.TabIndex = 3
        Me.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtQty
        '
        Me.txtQty.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtQty.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.txtQty.ForeColor = System.Drawing.Color.Black
        Me.txtQty.Location = New System.Drawing.Point(553, 106)
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Size = New System.Drawing.Size(65, 40)
        Me.txtQty.TabIndex = 2
        '
        'txtBarCode
        '
        Me.txtBarCode.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtBarCode.Font = New System.Drawing.Font("Pyidaungsu", 18.0!, System.Drawing.FontStyle.Bold)
        Me.txtBarCode.ForeColor = System.Drawing.Color.Black
        Me.txtBarCode.Location = New System.Drawing.Point(93, 106)
        Me.txtBarCode.Name = "txtBarCode"
        Me.txtBarCode.Size = New System.Drawing.Size(246, 49)
        Me.txtBarCode.TabIndex = 1
        '
        'txtTotal
        '
        Me.txtTotal.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtTotal.Font = New System.Drawing.Font("Arial", 39.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.ForeColor = System.Drawing.Color.Black
        Me.txtTotal.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtTotal.Location = New System.Drawing.Point(223, 26)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(558, 63)
        Me.txtTotal.TabIndex = 3193
        Me.txtTotal.Text = "0"
        Me.txtTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label2.Location = New System.Drawing.Point(1053, 62)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(35, 27)
        Me.Label2.TabIndex = 3192
        Me.Label2.Text = "Qty"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label1.Location = New System.Drawing.Point(1, 43)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(81, 33)
        Me.Label1.TabIndex = 3191
        Me.Label1.Text = "အရောင်း"
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Panel1.Location = New System.Drawing.Point(0, 92)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1091, 1)
        Me.Panel1.TabIndex = 3190
        '
        'SaleDgv
        '
        Me.SaleDgv.AllowUserToAddRows = False
        Me.SaleDgv.AllowUserToDeleteRows = False
        DataGridViewCellStyle16.BackColor = System.Drawing.Color.WhiteSmoke
        Me.SaleDgv.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle16
        Me.SaleDgv.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SaleDgv.BackgroundColor = System.Drawing.Color.White
        Me.SaleDgv.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.SaleDgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        DataGridViewCellStyle17.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        DataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        DataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SaleDgv.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle17
        Me.SaleDgv.ColumnHeadersHeight = 50
        Me.SaleDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.SaleDgv.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ID, Me.Column5, Me.EmployeeID, Me.DgvQty, Me.Column6, Me.Column2, Me.Column4, Me.Column1, Me.Column3, Me.Column8, Me.Column10, Me.Column11, Me.Column12})
        DataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle23.BackColor = System.Drawing.Color.FromArgb(CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer))
        DataGridViewCellStyle23.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        DataGridViewCellStyle23.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle23.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle23.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle23.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.SaleDgv.DefaultCellStyle = DataGridViewCellStyle23
        Me.SaleDgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.SaleDgv.EnableHeadersVisualStyles = False
        Me.SaleDgv.GridColor = System.Drawing.Color.White
        Me.SaleDgv.Location = New System.Drawing.Point(3, 162)
        Me.SaleDgv.Name = "SaleDgv"
        DataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle24.BackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle24.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        DataGridViewCellStyle24.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle24.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle24.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SaleDgv.RowHeadersDefaultCellStyle = DataGridViewCellStyle24
        Me.SaleDgv.RowHeadersVisible = False
        Me.SaleDgv.RowHeadersWidth = 51
        Me.SaleDgv.RowTemplate.Height = 28
        Me.SaleDgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.SaleDgv.Size = New System.Drawing.Size(1089, 450)
        Me.SaleDgv.TabIndex = 3189
        '
        'ID
        '
        Me.ID.HeaderText = "စဉ်"
        Me.ID.MinimumWidth = 6
        Me.ID.Name = "ID"
        Me.ID.Width = 60
        '
        'Column5
        '
        Me.Column5.HeaderText = "Barcode"
        Me.Column5.MinimumWidth = 6
        Me.Column5.Name = "Column5"
        Me.Column5.Width = 200
        '
        'EmployeeID
        '
        Me.EmployeeID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.EmployeeID.HeaderText = "အမျိုးအမည်"
        Me.EmployeeID.MinimumWidth = 6
        Me.EmployeeID.Name = "EmployeeID"
        '
        'DgvQty
        '
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.DgvQty.DefaultCellStyle = DataGridViewCellStyle18
        Me.DgvQty.HeaderText = "အရေအတွက်"
        Me.DgvQty.MinimumWidth = 6
        Me.DgvQty.Name = "DgvQty"
        Me.DgvQty.Width = 125
        '
        'Column6
        '
        Me.Column6.HeaderText = "Unit"
        Me.Column6.MinimumWidth = 6
        Me.Column6.Name = "Column6"
        Me.Column6.Width = 125
        '
        'Column2
        '
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle19.Format = "N2"
        Me.Column2.DefaultCellStyle = DataGridViewCellStyle19
        Me.Column2.HeaderText = "ဈေးနှုန်း"
        Me.Column2.MinimumWidth = 6
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 120
        '
        'Column4
        '
        DataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle20.Format = "N2"
        Me.Column4.DefaultCellStyle = DataGridViewCellStyle20
        Me.Column4.HeaderText = "လျော့ငွေ"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        Me.Column4.Width = 125
        '
        'Column1
        '
        DataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle21.Format = "N2"
        Me.Column1.DefaultCellStyle = DataGridViewCellStyle21
        Me.Column1.HeaderText = "ကျသင့်ငွေ"
        Me.Column1.MinimumWidth = 6
        Me.Column1.Name = "Column1"
        Me.Column1.Visible = False
        Me.Column1.Width = 120
        '
        'Column3
        '
        Me.Column3.HeaderText = "Services"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        Me.Column3.Visible = False
        Me.Column3.Width = 125
        '
        'Column8
        '
        Me.Column8.HeaderText = "OQty"
        Me.Column8.MinimumWidth = 6
        Me.Column8.Name = "Column8"
        Me.Column8.Visible = False
        Me.Column8.Width = 125
        '
        'Column10
        '
        Me.Column10.HeaderText = "PerPrice"
        Me.Column10.MinimumWidth = 6
        Me.Column10.Name = "Column10"
        Me.Column10.Visible = False
        Me.Column10.Width = 125
        '
        'Column11
        '
        DataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle22.Format = "N2"
        Me.Column11.DefaultCellStyle = DataGridViewCellStyle22
        Me.Column11.HeaderText = "ကျသင့်ငွေ"
        Me.Column11.MinimumWidth = 8
        Me.Column11.Name = "Column11"
        Me.Column11.Width = 120
        '
        'Column12
        '
        Me.Column12.HeaderText = "pkSize"
        Me.Column12.Name = "Column12"
        Me.Column12.Visible = False
        '
        'RadByPack
        '
        Me.RadByPack.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RadByPack.AutoSize = True
        Me.RadByPack.Font = New System.Drawing.Font("Pyidaungsu", 9.75!)
        Me.RadByPack.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.RadByPack.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.RadByPack.Location = New System.Drawing.Point(344, 126)
        Me.RadByPack.Name = "RadByPack"
        Me.RadByPack.Size = New System.Drawing.Size(86, 26)
        Me.RadByPack.TabIndex = 3230
        Me.RadByPack.Text = "ပါကင် (F9)"
        Me.RadByPack.UseVisualStyleBackColor = True
        '
        'RadByOne
        '
        Me.RadByOne.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RadByOne.AutoSize = True
        Me.RadByOne.Checked = True
        Me.RadByOne.Font = New System.Drawing.Font("Pyidaungsu", 9.75!)
        Me.RadByOne.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.RadByOne.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.RadByOne.Location = New System.Drawing.Point(344, 100)
        Me.RadByOne.Name = "RadByOne"
        Me.RadByOne.Size = New System.Drawing.Size(106, 26)
        Me.RadByOne.TabIndex = 3229
        Me.RadByOne.TabStop = True
        Me.RadByOne.Text = "တစ်ခုချင်း (F4)"
        Me.RadByOne.UseVisualStyleBackColor = True
        '
        'chkEditPrice
        '
        Me.chkEditPrice.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkEditPrice.AutoSize = True
        Me.chkEditPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkEditPrice.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.chkEditPrice.Location = New System.Drawing.Point(923, 127)
        Me.chkEditPrice.Name = "chkEditPrice"
        Me.chkEditPrice.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkEditPrice.Size = New System.Drawing.Size(49, 25)
        Me.chkEditPrice.TabIndex = 3231
        Me.chkEditPrice.Text = "(F6)"
        Me.chkEditPrice.UseVisualStyleBackColor = True
        '
        'chkQty
        '
        Me.chkQty.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkQty.AutoSize = True
        Me.chkQty.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkQty.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.chkQty.Location = New System.Drawing.Point(501, 127)
        Me.chkQty.Name = "chkQty"
        Me.chkQty.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkQty.Size = New System.Drawing.Size(49, 25)
        Me.chkQty.TabIndex = 3233
        Me.chkQty.Text = "(F5)"
        Me.chkQty.UseVisualStyleBackColor = True
        '
        'lblQty
        '
        Me.lblQty.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblQty.AutoSize = True
        Me.lblQty.Font = New System.Drawing.Font("Pyidaungsu", 9.75!)
        Me.lblQty.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblQty.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblQty.Location = New System.Drawing.Point(472, 102)
        Me.lblQty.Name = "lblQty"
        Me.lblQty.Size = New System.Drawing.Size(78, 22)
        Me.lblQty.TabIndex = 3232
        Me.lblQty.Text = "အရေအတွက်"
        Me.lblQty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.btnFresh)
        Me.Panel3.Controls.Add(Me.DataGridView2)
        Me.Panel3.Location = New System.Drawing.Point(91, 152)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(899, 457)
        Me.Panel3.TabIndex = 3234
        '
        'Label3
        '
        Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(2, 435)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(841, 19)
        Me.Label3.TabIndex = 3396
        Me.Label3.Text = "အပေါ်ဇယားမှာ ဖေါ်ပြထားသောအရေအတွက်များသည် အမှန်တကယ်ရှိသောအရေအတွက်များနှင့်အနည်းငယ်" &
    "ကွဲလွဲမှုရှိနိုင်သည်။ Local database မှ data များကိုဖေါ်ပြထားသောကြောင့်ဖြစ်သည်။"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnFresh
        '
        Me.btnFresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFresh.AutoSize = True
        Me.btnFresh.BackColor = System.Drawing.Color.White
        Me.btnFresh.Font = New System.Drawing.Font("Pyidaungsu", 8.25!)
        Me.btnFresh.Location = New System.Drawing.Point(856, 436)
        Me.btnFresh.Name = "btnFresh"
        Me.btnFresh.Size = New System.Drawing.Size(41, 19)
        Me.btnFresh.TabIndex = 3395
        Me.btnFresh.TabStop = True
        Me.btnFresh.Text = "refresh"
        '
        'DataGridView2
        '
        Me.DataGridView2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView2.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.DataGridView2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.DataGridView2.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle25.BackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle25.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        DataGridViewCellStyle25.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle25.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle25.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle25.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView2.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle25
        Me.DataGridView2.ColumnHeadersHeight = 45
        Me.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView2.ColumnHeadersVisible = False
        Me.DataGridView2.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.Column7, Me.DataGridViewTextBoxColumn10, Me.Column9, Me.DataGridViewTextBoxColumn1, Me.Column16})
        DataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle30.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle30.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        DataGridViewCellStyle30.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle30.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(179, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle30.SelectionForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle30.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView2.DefaultCellStyle = DataGridViewCellStyle30
        Me.DataGridView2.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DataGridView2.EnableHeadersVisualStyles = False
        Me.DataGridView2.GridColor = System.Drawing.Color.Silver
        Me.DataGridView2.Location = New System.Drawing.Point(0, 0)
        Me.DataGridView2.Name = "DataGridView2"
        Me.DataGridView2.RowHeadersVisible = False
        Me.DataGridView2.RowHeadersWidth = 51
        Me.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView2.Size = New System.Drawing.Size(899, 432)
        Me.DataGridView2.TabIndex = 4
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.HeaderText = "BCode"
        Me.DataGridViewTextBoxColumn7.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        Me.DataGridViewTextBoxColumn7.Width = 130
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn8.HeaderText = "Name"
        Me.DataGridViewTextBoxColumn8.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.HeaderText = "Category"
        Me.DataGridViewTextBoxColumn9.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.Width = 125
        '
        'Column7
        '
        DataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle26.Format = "N2"
        Me.Column7.DefaultCellStyle = DataGridViewCellStyle26
        Me.Column7.HeaderText = "Qty"
        Me.Column7.MinimumWidth = 6
        Me.Column7.Name = "Column7"
        Me.Column7.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Column7.Width = 60
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.HeaderText = "Shop"
        Me.DataGridViewTextBoxColumn10.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.Width = 125
        '
        'Column9
        '
        DataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle27.Format = "N2"
        Me.Column9.DefaultCellStyle = DataGridViewCellStyle27
        Me.Column9.HeaderText = "Price ၁"
        Me.Column9.MinimumWidth = 6
        Me.Column9.Name = "Column9"
        Me.Column9.Width = 80
        '
        'DataGridViewTextBoxColumn1
        '
        DataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle28.Format = "N2"
        Me.DataGridViewTextBoxColumn1.DefaultCellStyle = DataGridViewCellStyle28
        Me.DataGridViewTextBoxColumn1.HeaderText = "Packing Price"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Width = 80
        '
        'Column16
        '
        DataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle29.Format = "N2"
        Me.Column16.DefaultCellStyle = DataGridViewCellStyle29
        Me.Column16.HeaderText = "Discount %"
        Me.Column16.MinimumWidth = 6
        Me.Column16.Name = "Column16"
        Me.Column16.Width = 35
        '
        'txtItDiscount
        '
        Me.txtItDiscount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtItDiscount.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.txtItDiscount.Location = New System.Drawing.Point(819, 106)
        Me.txtItDiscount.Name = "txtItDiscount"
        Me.txtItDiscount.Size = New System.Drawing.Size(102, 40)
        Me.txtItDiscount.TabIndex = 3236
        Me.txtItDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtPackSize
        '
        Me.txtPackSize.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.txtPackSize.Location = New System.Drawing.Point(106, 3)
        Me.txtPackSize.Name = "txtPackSize"
        Me.txtPackSize.Size = New System.Drawing.Size(28, 40)
        Me.txtPackSize.TabIndex = 3237
        Me.txtPackSize.Visible = False
        '
        'txtPerPrice
        '
        Me.txtPerPrice.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.txtPerPrice.Location = New System.Drawing.Point(140, 3)
        Me.txtPerPrice.Name = "txtPerPrice"
        Me.txtPerPrice.Size = New System.Drawing.Size(28, 40)
        Me.txtPerPrice.TabIndex = 3238
        Me.txtPerPrice.Visible = False
        '
        'chkDisPer
        '
        Me.chkDisPer.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkDisPer.AutoSize = True
        Me.chkDisPer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkDisPer.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.chkDisPer.Location = New System.Drawing.Point(761, 127)
        Me.chkDisPer.Name = "chkDisPer"
        Me.chkDisPer.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkDisPer.Size = New System.Drawing.Size(55, 25)
        Me.chkDisPer.TabIndex = 3394
        Me.chkDisPer.Text = "(F12)"
        Me.chkDisPer.UseVisualStyleBackColor = True
        '
        'bgWorker
        '
        Me.bgWorker.WorkerReportsProgress = True
        '
        'txtBcodeEnt
        '
        Me.txtBcodeEnt.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.txtBcodeEnt.Location = New System.Drawing.Point(72, 3)
        Me.txtBcodeEnt.Name = "txtBcodeEnt"
        Me.txtBcodeEnt.Size = New System.Drawing.Size(28, 40)
        Me.txtBcodeEnt.TabIndex = 3395
        Me.txtBcodeEnt.Visible = False
        '
        'lblDisPer
        '
        Me.lblDisPer.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDisPer.AutoSize = True
        Me.lblDisPer.Font = New System.Drawing.Font("Pyidaungsu", 9.75!)
        Me.lblDisPer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblDisPer.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblDisPer.Location = New System.Drawing.Point(764, 102)
        Me.lblDisPer.Name = "lblDisPer"
        Me.lblDisPer.Size = New System.Drawing.Size(41, 22)
        Me.lblDisPer.TabIndex = 3396
        Me.lblDisPer.Text = "Dis %"
        Me.lblDisPer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblSearchSign
        '
        Me.lblSearchSign.AutoSize = True
        Me.lblSearchSign.Font = New System.Drawing.Font("Pyidaungsu", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSearchSign.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblSearchSign.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblSearchSign.Location = New System.Drawing.Point(20, 140)
        Me.lblSearchSign.Name = "lblSearchSign"
        Me.lblSearchSign.Size = New System.Drawing.Size(47, 19)
        Me.lblSearchSign.TabIndex = 3397
        Me.lblSearchSign.Text = "Barcode"
        Me.lblSearchSign.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTotalQty
        '
        Me.lblTotalQty.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTotalQty.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalQty.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblTotalQty.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblTotalQty.Location = New System.Drawing.Point(939, 57)
        Me.lblTotalQty.Name = "lblTotalQty"
        Me.lblTotalQty.Size = New System.Drawing.Size(108, 27)
        Me.lblTotalQty.TabIndex = 3398
        Me.lblTotalQty.Text = "1.0"
        Me.lblTotalQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblCustomerName
        '
        Me.lblCustomerName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCustomerName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCustomerName.Location = New System.Drawing.Point(769, 7)
        Me.lblCustomerName.Name = "lblCustomerName"
        Me.lblCustomerName.Size = New System.Drawing.Size(265, 26)
        Me.lblCustomerName.TabIndex = 3476
        Me.lblCustomerName.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'BtnNew
        '
        Me.BtnNew.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNew.BackColor = System.Drawing.Color.White
        Me.BtnNew.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.added_customer
        Me.BtnNew.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BtnNew.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.BtnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnNew.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnNew.ForeColor = System.Drawing.Color.Black
        Me.BtnNew.Location = New System.Drawing.Point(1044, 0)
        Me.BtnNew.Name = "BtnNew"
        Me.BtnNew.Size = New System.Drawing.Size(40, 40)
        Me.BtnNew.TabIndex = 3475
        Me.BtnNew.UseVisualStyleBackColor = False
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.shortname
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.PictureBox2.Location = New System.Drawing.Point(7, 105)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(83, 35)
        Me.PictureBox2.TabIndex = 3196
        Me.PictureBox2.TabStop = False
        '
        'UCSale
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.lblCustomerName)
        Me.Controls.Add(Me.BtnNew)
        Me.Controls.Add(Me.lblTotalQty)
        Me.Controls.Add(Me.lblDisPer)
        Me.Controls.Add(Me.txtBcodeEnt)
        Me.Controls.Add(Me.txtPerPrice)
        Me.Controls.Add(Me.txtPackSize)
        Me.Controls.Add(Me.txtItDiscount)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.chkQty)
        Me.Controls.Add(Me.lblQty)
        Me.Controls.Add(Me.chkEditPrice)
        Me.Controls.Add(Me.RadByPack)
        Me.Controls.Add(Me.RadByOne)
        Me.Controls.Add(Me.cboSlaeType)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.txtQty)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.txtBarCode)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.SaleDgv)
        Me.Controls.Add(Me.chkDisPer)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.lblSearchSign)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "UCSale"
        Me.Size = New System.Drawing.Size(1092, 612)
        CType(Me.SaleDgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cboSlaeType As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtQty As TextBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents txtBarCode As TextBox
    Friend WithEvents txtTotal As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents SaleDgv As DataGridView
    Friend WithEvents RadByPack As RadioButton
    Friend WithEvents RadByOne As RadioButton
    Friend WithEvents chkEditPrice As CheckBox
    Friend WithEvents chkQty As CheckBox
    Friend WithEvents lblQty As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents txtItDiscount As TextBox
    Friend WithEvents txtPackSize As TextBox
    Friend WithEvents txtPerPrice As TextBox
    Friend WithEvents chkDisPer As CheckBox
    Friend WithEvents btnFresh As LinkLabel
    Friend WithEvents bgWorker As System.ComponentModel.BackgroundWorker
    Friend WithEvents txtBcodeEnt As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents lblDisPer As Label
    Friend WithEvents lblSearchSign As Label
    Friend WithEvents lblTotalQty As Label
    Friend WithEvents lblCustomerName As Label
    Friend WithEvents BtnNew As Button
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents EmployeeID As DataGridViewTextBoxColumn
    Friend WithEvents DgvQty As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents Column10 As DataGridViewTextBoxColumn
    Friend WithEvents Column11 As DataGridViewTextBoxColumn
    Friend WithEvents Column12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewButtonColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents Column9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents Column16 As DataGridViewTextBoxColumn
End Class
