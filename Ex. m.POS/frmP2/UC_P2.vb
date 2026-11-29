Imports System.Data.SqlClient
Imports System.Drawing.Printing
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq
Public Class UC_P2
    Private GridPrinter As DataGridPrinter
    Public Shared dt_Src As DataTable = New DataTable()
    Public Shared U As UC_P2
    Public Shared SelectedCurrency As String
    Public Shared Dgv As DataGridView
    Public Shared Chk_PurByCury As CheckBox
    Dim ItSelected As Boolean
    Private _toolTip As New ToolTip()
    Dim BCodeEnter As Boolean
    Public Shared CustID, CustName As String
    Public Shared Btn_New As Button
    Public Shared lbl_Total, lbl_TotalQty, lbl_CustomerName As Label
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub ByPack_SPrice()
        Dim screenWidth As Integer = Screen.PrimaryScreen.Bounds.Width
        Dim AddValues As Integer = screenWidth - 1280
        txtSPkPrice4.Visible = True
        txtSPkPrice3.Visible = True
        txtSPkPrice2.Visible = True
        txtSPkPrice1.Visible = True
        Label13.Visible = True
        Select Case St_NumSalePrice
            Case 4
                txtSPkPrice4.Location = New Point(991 + AddValues, txtSPkPrice4.Location.Y)
                txtSPkPrice3.Location = New Point(886 + AddValues, txtSPkPrice3.Location.Y)
                txtSPkPrice2.Location = New Point(781 + AddValues, txtSPkPrice2.Location.Y)
                txtSPkPrice1.Location = New Point(676 + AddValues, txtSPkPrice1.Location.Y)
                Label13.Location = New Point(610 + AddValues, Label13.Location.Y)
            Case 3
                txtSPkPrice4.Visible = False
                txtSPkPrice3.Location = New Point(886 + 105 + AddValues, txtSPkPrice3.Location.Y)
                txtSPkPrice2.Location = New Point(781 + 105 + AddValues, txtSPkPrice2.Location.Y)
                txtSPkPrice1.Location = New Point(676 + 105 + AddValues, txtSPkPrice1.Location.Y)
                Label13.Location = New Point(610 + 105 + AddValues, Label13.Location.Y)
            Case 2
                txtSPkPrice4.Visible = False
                txtSPkPrice3.Visible = False

                txtSPkPrice2.Location = New Point(781 + 105 + 105 + AddValues, txtSPkPrice2.Location.Y)
                txtSPkPrice1.Location = New Point(676 + 105 + 105 + AddValues, txtSPkPrice1.Location.Y)
                Label13.Location = New Point(610 + 105 + 105 + AddValues, Label13.Location.Y)

            Case 1
                txtSPkPrice4.Visible = False
                txtSPkPrice3.Visible = False
                txtSPkPrice2.Visible = False

                txtSPkPrice1.Location = New Point(676 + 105 + 105 + 105 + AddValues, txtSPkPrice1.Location.Y)
                Label13.Location = New Point(610 + 105 + 105 + 105 + AddValues, Label13.Location.Y)
        End Select
    End Sub
    Private Sub ByNoPack_SPrice()
        Dim screenWidth As Integer = Screen.PrimaryScreen.Bounds.Width
        Dim AddValues As Integer = screenWidth - 1280
        txtSPrice4.Visible = True
        txtSPrice3.Visible = True
        txtSPrice2.Visible = True
        txtSPrice1.Visible = True
        'Label13.Visible = False

        Select Case St_NumSalePrice
            Case 4
                txtSPrice4.Location = New Point(991 + AddValues, txtSPrice4.Location.Y)
                txtSPrice3.Location = New Point(886 + AddValues, txtSPrice3.Location.Y)
                txtSPrice2.Location = New Point(781 + AddValues, txtSPrice2.Location.Y)
                txtSPrice1.Location = New Point(676 + AddValues, txtSPrice1.Location.Y)
                Label6.Location = New Point(608 + AddValues, Label6.Location.Y)
            Case 3
                txtSPrice4.Visible = False

                txtSPrice3.Location = New Point(886 + 105 + AddValues, txtSPrice3.Location.Y)
                txtSPrice2.Location = New Point(781 + 105 + AddValues, txtSPrice2.Location.Y)
                txtSPrice1.Location = New Point(676 + 105 + AddValues, txtSPrice1.Location.Y)
                Label6.Location = New Point(608 + 105 + AddValues, Label6.Location.Y)
            Case 2
                txtSPrice4.Visible = False
                txtSPrice3.Visible = False

                txtSPrice2.Location = New Point(781 + 105 + 105 + AddValues, txtSPrice2.Location.Y)
                txtSPrice1.Location = New Point(676 + 105 + 105 + AddValues, txtSPrice1.Location.Y)
                Label6.Location = New Point(608 + 105 + 105 + AddValues, Label6.Location.Y)
            Case 1
                txtSPrice4.Visible = False
                txtSPrice3.Visible = False
                txtSPrice2.Visible = False

                txtSPrice1.Location = New Point(676 + 105 + 105 + 105 + AddValues, txtSPrice1.Location.Y)
                Label6.Location = New Point(608 + 105 + 105 + 105 + AddValues, Label6.Location.Y)

        End Select
    End Sub
    Private Sub ChkPurByCury_CheckedChanged(sender As Object, e As EventArgs) 'Handles ChkPurByCury.CheckedChanged
        chkSaleCury.Visible = Chk_PurByCury.Checked
        If Chk_PurByCury.Checked = True Then
            SelectedCurrency = Std_Currency
            lblCurcy.Text = SelectedCurrency
        Else
            SelectedCurrency = ""
            lblCurcy.Text = "Ks"
        End If
    End Sub
    Private Sub Dgv_RowAdd(ByVal sender As Object, e As DataGridViewRowsAddedEventArgs)
        If Dgv.Rows.Count > 1 Then
            Chk_PurByCury.Enabled = False
        Else
            Chk_PurByCury.Enabled = True
        End If
    End Sub
    Private Sub Dgv_RowRmv(ByVal sender As Object, e As DataGridViewRowsRemovedEventArgs)
        If Dgv.Rows.Count > 1 Then
            Chk_PurByCury.Enabled = False
        Else
            Chk_PurByCury.Enabled = True
        End If
    End Sub
    Private Sub LoadCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select Catg From TblCatg", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off)
            da.Fill(ds, "A")
        'End If
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        CboItCatgII.DataSource = ds.Tables("A")
        CboItCatgII.DisplayMember = "Catg"
    End Sub
    Private Sub LoadUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select UName From TblUnit Where Std <> 'Pk' and UName != '' and UName IS NOT NULL", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select DISTINCT UName From TblStock Where UName != '' and UName IS NOT NULL", con_off)
            da.Fill(ds, "A")
        'End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboUnitII.DataSource = ds.Tables("A")
        cboUnitII.DisplayMember = "UName"
        LoadUnitPk()
    End Sub
    Private Sub LoadUnitPk()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select UName as PkUName From TblUnit Where Std = 'Pk' and UName != '' and UName IS NOT NULL", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select DISTINCT PkUName From TblStock Where PkUName != '' and PkUName IS NOT NULL", con_off)
            da.Fill(ds, "A")
        'End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("PkUName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboUnitPk.DataSource = ds.Tables("A")
        cboUnitPk.DisplayMember = "PkUName"
    End Sub
    Private Sub DgvIni()
        With DGVSell
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke
            .DefaultCellStyle.BackColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub LoadBankAcc()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select AccNo From TblBankAcc", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select AccNo From TblBankAcc", con_off)
            da.Fill(ds, "A")
        'End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("AccNo") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmPurchaseSupplier2.cboBankAcc.DataSource = ds.Tables("A")
        FrmPurchaseSupplier2.cboBankAcc.DisplayMember = "AccNo"

        FrmSetBankAcc.cboBankAcc.DataSource = ds.Tables("A")
        FrmSetBankAcc.cboBankAcc.DisplayMember = "AccNo"
    End Sub
    Private Sub UC_P2_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvIni()
    End Sub

    Public Sub LoadIni()
        If pp_Purchase = 0 Then
            txtBCode.Enabled = False
            MsgBox("Not Allowed!")
        Else
            txtBCode.Enabled = True
        End If
        cboUnitPk.DropDownHeight = 550
        cboUnitII.DropDownHeight = 550
        CboItCatgII.DropDownHeight = 500
        Chk_PurByCury = Me.ChkPurByCury
        BCodeEnter = False
        If Currency_Rate > 0 Then
            If Std_Currency = "" Then
                Chk_PurByCury.Visible = False
                lblCurcy.Text = "Ks"
            Else
                Chk_PurByCury.Visible = True
                If Chk_PurByCury.Checked = True Then
                    lblCurcy.Text = SelectedCurrency
                Else
                    lblCurcy.Text = "Ks"
                End If
            End If
        Else
            Chk_PurByCury.Visible = False
            lblCurcy.Text = "Ks"
        End If
        chkSaleCury.Visible = Chk_PurByCury.Checked
        AddHandler Chk_PurByCury.CheckedChanged, AddressOf ChkPurByCury_CheckedChanged
        lbl_CustomerName = Me.lblCustomerName
        Btn_New = Me.BtnNew
        lbl_TotalQty = Me.lblTotalQty

        Panel3.Visible = False
        ByNoPack_SPrice()
        If St_itmPackSize = 1 Then
            ByPack_SPrice()
        Else
            txtSPkPrice4.Visible = False
            txtSPkPrice3.Visible = False
            txtSPkPrice2.Visible = False
            txtSPkPrice1.Visible = False
            Label13.Visible = False
        End If

        If St_itmPackSize = 1 Then
            lblPaking.Visible = True
            BtnPacking.Visible = True
            lblPakingPk.Visible = True
            cboUnitPk.Visible = True
            txtQty.Width = 74
            cboUnitII.Width = 89
        Else
            lblPaking.Visible = False
            BtnPacking.Visible = False
            lblPakingPk.Visible = False
            cboUnitPk.Visible = False
            txtQty.Width = 170
            cboUnitII.Width = 170
        End If

        Dgv = Me.DGVSell

        lbl_Total = Me.lblTotal
        AddHandler Dgv.RowsAdded, AddressOf Dgv_RowAdd
        AddHandler Dgv.RowsRemoved, AddressOf Dgv_RowRmv
        AddHandler Dgv.MouseClick, AddressOf DataGridView1_MouseClick
        UC_POut2.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
        LoadCatg()
        LoadUnit()
        If St_BankCash = 1 Then LoadBankAcc()

        If dt_Src.Columns.Count = 0 Then
            dt_Src.Columns.AddRange(New DataColumn() {
          New DataColumn("No.", GetType(Integer)),
          New DataColumn("Barcode", GetType(String)),
          New DataColumn("StockName", GetType(String)),
          New DataColumn("Catg", GetType(String)),
         New DataColumn("Reorder", GetType(Double)),
         New DataColumn("UName", GetType(String)),
         New DataColumn("BPrice", GetType(Double)),
         New DataColumn("BDisPer", GetType(Double)),
         New DataColumn("BDis", GetType(Double)),
         New DataColumn("SPD1", GetType(Double)),
         New DataColumn("SPrice1", GetType(Double)),
         New DataColumn("SPD2", GetType(Double)),
         New DataColumn("SPrice2", GetType(Double)),
         New DataColumn("SPD3", GetType(Double)),
         New DataColumn("SPrice3", GetType(Double)),
         New DataColumn("SPD4", GetType(Double)),
         New DataColumn("SPrice4", GetType(Double)),
         New DataColumn("Qty", GetType(Double)),
         New DataColumn("Remark", GetType(String)),
         New DataColumn("Station", GetType(String)),
         New DataColumn("PkSale1", GetType(String)),
         New DataColumn("PkSale2", GetType(String)),
         New DataColumn("PkSale3", GetType(String)),
         New DataColumn("PkSale4", GetType(String)),
         New DataColumn("PackingSize", GetType(String)),
          New DataColumn("CrStd", GetType(Integer)),
               New DataColumn("Total", GetType(Double)),
               New DataColumn("PkUName", GetType(String))
        })
        End If

        dt_Src.Rows.Clear()
        ItSelected = False
        ToolTpLoad()
        txtClrs_1()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("စာရင်းအား ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
        MenuStrip1.Items.Add("စာရင်းအား ဖျက်ရန်", Nothing, New EventHandler(AddressOf DeleteStock))
        MenuStrip1.Hide()
        cboUnitPk.Enabled = False

        If x_VrInPoint = True Then
            Dgv.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv.Columns(8).DefaultCellStyle.Format = "N2"
        Else
            Dgv.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv.Columns(8).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Private Sub Edit_()
        MenuStrip1.Hide()
        Try
            If Dgv.CurrentRow.Cells(1).Value.ToString = "" Then
                MsgBox("Can't Edit!")
                Exit Sub
            End If
            Dim rows As DataRow() = dt_Src.Select(" Barcode = '" & Dgv.CurrentRow.Cells(1).Value.ToString & "'") '& "' and Station = '" & LoginStore 
            If rows.Count > 0 Then
                txtBCode.Text = rows(0).Item("Barcode").ToString
                cboItemName.Text = rows(0).Item("StockName").ToString
                Try
                    Dim ixd As Integer = CboItCatgII.FindString(rows(0).Item("Catg").ToString)
                    CboItCatgII.SelectedIndex = ixd
                    If ixd < 0 Then CboItCatgII.Text = rows(0).Item("Catg").ToString

                Catch ex As Exception

                End Try
                Try
                    Dim ixd As Integer = cboUnitII.FindString(rows(0).Item("UName").ToString)
                    cboUnitII.SelectedIndex = ixd
                    If ixd < 0 Then cboUnitII.Text = rows(0).Item("UName").ToString
                Catch ex As Exception

                End Try
                ' cboUnitII.Text = rows(0).Item("UName").ToString
                txtRdr.Text = rows(0).Item("Reorder").ToString
                txtPPrice.Text = rows(0).Item("BPrice").ToString
                txtQty.Text = rows(0).Item("Qty").ToString
                txtSPrice1.Text = rows(0).Item("SPrice1").ToString
                txtSPrice2.Text = rows(0).Item("SPrice2").ToString
                txtSPrice3.Text = rows(0).Item("SPrice3").ToString
                txtSPrice4.Text = rows(0).Item("SPrice4").ToString

                txtSPkPrice1.Text = rows(0).Item("PkSale1").ToString
                txtSPkPrice2.Text = rows(0).Item("PkSale2").ToString
                txtSPkPrice3.Text = rows(0).Item("PkSale3").ToString
                txtSPkPrice4.Text = rows(0).Item("PkSale4").ToString
                txtPacking.Text = rows(0).Item("PackingSize").ToString
                Try
                    Dim ixd As Integer = cboUnitPk.FindString(rows(0).Item("PkUName").ToString)
                    cboUnitPk.SelectedIndex = ixd
                    If ixd < 0 Then cboUnitPk.Text = rows(0).Item("PkUName").ToString
                Catch ex As Exception

                End Try
                ' cboUnitPk.Text = rows(0).Item("PkUName").ToString
                'PkUName
                txtBCode.Enabled = False
                cboItemName.Enabled = False
                CboItCatgII.Enabled = False

                BCodeEnter = True
                Panel3.Visible = False
                txtQty.Focus()

                Dim Dr() As DataRow
                Dr = dt_Src.Select("Barcode = '" & Dgv.CurrentRow.Cells(1).Value.ToString & "'")
                For i As Integer = 0 To Dr.Length - 1
                    If Dr(i).Item("Barcode") = Dgv.CurrentRow.Cells(1).Value.ToString Then
                        dt_Src.Rows.Remove(Dr(i))
                        Exit For
                    End If
                Next
                dt_Src.AcceptChanges()
                AddingToDgv()

            Else
                txtBCode.Enabled = True
                cboItemName.Enabled = True
                CboItCatgII.Enabled = True
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub DeleteStock()
        MenuStrip1.Hide()
        Try
            If Dgv.CurrentRow.Cells(1).Value.ToString = "" Then
                MsgBox("Can't Delete!")
                Exit Sub
            End If
            Dim d2 As Integer = MessageBox.Show("You want to Delete Stock?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Dr() As DataRow
                Dr = dt_Src.Select("Barcode = '" & Dgv.CurrentRow.Cells(1).Value.ToString & "'")
                For i As Integer = 0 To Dr.Length - 1
                    If Dr(i).Item("Barcode") = Dgv.CurrentRow.Cells(1).Value.ToString Then
                        dt_Src.Rows.Remove(Dr(i))
                        Exit For
                    End If
                Next
                dt_Src.AcceptChanges()
                AddingToDgv()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            If Dgv.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 250)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ToolTpLoad()

        Dim Info1 As String = "F1 (ADD Stock),F2 (CASH),F7 (CASH By Supplier),F8 (SAVE DRAFT)."
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info

        _toolTip.SetToolTip(txtQty, "F4 (PACKING).")
        _toolTip.SetToolTip(txtBCode, "F1 (Purchase Not Print),F2 (Purchase and Print),F3 (FIND STOCK),F6 (Purchase By C. Rate),F7 (CASH By Supplier),F8 (SAVE DRAFT),F10 (SET DISCOUNT).")

        _toolTip.SetToolTip(txtSPrice1, Info1)
        _toolTip.SetToolTip(txtSPrice2, Info1)
        _toolTip.SetToolTip(txtSPrice3, Info1)
        _toolTip.SetToolTip(txtSPrice4, Info1)

        _toolTip.SetToolTip(txtSPkPrice1, Info1)
        _toolTip.SetToolTip(txtSPkPrice2, Info1)
        _toolTip.SetToolTip(txtSPkPrice3, Info1)
        _toolTip.SetToolTip(txtSPkPrice4, Info1)

    End Sub
    Private Sub SaveToDt(ByVal Qty As Double)
        txtBCode.Text = txtBCode.Text.Trim
        txtBCode.Text = txtBCode.Text.Replace(vbCrLf, " ")
        txtBCode.Text = txtBCode.Text.Replace("'", "")
        txtBCode.Text = txtBCode.Text.Replace("""", "")

        cboItemName.Text = cboItemName.Text.Trim
        cboItemName.Text = cboItemName.Text.Replace(vbCrLf, " ")
        cboItemName.Text = cboItemName.Text.Replace("'", "")
        cboItemName.Text = cboItemName.Text.Replace("""", "")

        CboItCatgII.Text = CboItCatgII.Text.Trim
        CboItCatgII.Text = CboItCatgII.Text.Replace(vbCrLf, " ")
        CboItCatgII.Text = CboItCatgII.Text.Replace("'", "")
        CboItCatgII.Text = CboItCatgII.Text.Replace("""", "")

        cboUnitII.Text = cboUnitII.Text.Trim
        cboUnitII.Text = cboUnitII.Text.Replace(vbCrLf, " ")
        cboUnitII.Text = cboUnitII.Text.Replace("'", "")
        cboUnitII.Text = cboUnitII.Text.Replace("""", "")

        cboUnitPk.Text = cboUnitPk.Text.Trim
        cboUnitPk.Text = cboUnitPk.Text.Replace(vbCrLf, " ")
        cboUnitPk.Text = cboUnitPk.Text.Replace("'", "")
        cboUnitPk.Text = cboUnitPk.Text.Replace("""", "")

        Dim BPrice As Double = ChangeNumber(txtPPrice.Text)
        Dim BDisPer As Double = 0 ' ChangeNumber(txtBDisPer.Text)
        Dim BDis As Double = 0 ' ChangeNumber(txtBDis.Text)
        Dim Rdr As Double = ChangeNumber(txtRdr.Text)

        Dim SPrice1 As Double = 0
        If "လက်လီ" <> txtSPrice1.Text Then SPrice1 = ChangeNumber(txtSPrice1.Text)
        Dim SPrice2 As Double = 0
        If "လက်ကား ၁" <> txtSPrice2.Text Then SPrice2 = ChangeNumber(txtSPrice2.Text)
        Dim SPrice3 As Double = 0
        If "လက်ကား ၂" <> txtSPrice3.Text Then SPrice3 = ChangeNumber(txtSPrice3.Text)
        Dim SPrice4 As Double = 0
        If "လက်ကား ၃" <> txtSPrice4.Text Then SPrice4 = ChangeNumber(txtSPrice4.Text)

        Dim Spk1 As Double = 0
        If "လက်လီ" <> txtSPkPrice1.Text Then Spk1 = ChangeNumber(txtSPkPrice1.Text)
        Dim Spk2 As Double = 0
        If "လက်ကား ၁" <> txtSPkPrice2.Text Then Spk2 = ChangeNumber(txtSPkPrice2.Text)
        Dim Spk3 As Double = 0
        If "လက်ကား ၂" <> txtSPkPrice3.Text Then Spk3 = ChangeNumber(txtSPkPrice3.Text)
        Dim Spk4 As Double = 0
        If "လက်ကား ၃" <> txtSPkPrice4.Text Then Spk4 = ChangeNumber(txtSPkPrice4.Text)

        Dim pSize As Double = ChangeNumber(txtPacking.Text)
        If pSize = 0 Then cboUnitPk.Text = ""
        Dim CrStd As Integer = 0
        If SelectedCurrency <> "" And chkSaleCury.Checked = True Then CrStd = 1

        Dim rows As DataRow() = dt_Src.Select(" Barcode = '" & txtBCode.Text.Trim & "' and Station = '" & LoginStore & "'")
        If rows.Count > 0 Then
            If CrStd <> rows(0).Item("CrStd") Then
                MsgBox("ရောင်းဈေးသတ်မှတ်ထားသည့် Currency မတူသဖြင့် စာရင်းသွင်းမရပါ။")
                Exit Sub
            End If
            Dim Saled_Qty As Double = Qty + rows(0).Item("Qty")
            If Saled_Qty < 0 Then
                MsgBox("အရေအတွက် (-) ဖြစ်နေပါသည်")
                Exit Sub
            End If
            rows(0).Item("Qty") = Saled_Qty
            rows(0).Item("Reorder") = Rdr
            rows(0).Item("UName") = cboUnitII.Text
            rows(0).Item("BPrice") = BPrice
            rows(0).Item("BDisPer") = 0
            rows(0).Item("BDis") = 0
            rows(0).Item("SPD1") = 0
            rows(0).Item("SPrice1") = SPrice1
            rows(0).Item("SPD2") = 0
            rows(0).Item("SPrice2") = SPrice2
            rows(0).Item("SPD3") = 0
            rows(0).Item("SPrice3") = SPrice3
            rows(0).Item("SPD4") = 0
            rows(0).Item("SPrice4") = SPrice4
            rows(0).Item("Remark") = ""
            rows(0).Item("Station") = LoginStore
            rows(0).Item("PkSale1") = Spk1
            rows(0).Item("PkSale2") = Spk2
            rows(0).Item("PkSale3") = Spk3
            rows(0).Item("PkSale4") = Spk4
            rows(0).Item("PackingSize") = pSize
            rows(0).Item("Total") = (BPrice - BDis) * (rows(0).Item("Qty"))
            rows(0).Item("PkUName") = cboUnitPk.Text

        Else
            If Qty < 0 Then
                MsgBox("အရေအတွက် (-) ဖြစ်နေပါသည်")
                Exit Sub
            End If
            dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, txtBCode.Text.Trim, cboItemName.Text,
                    CboItCatgII.Text, Rdr, cboUnitII.Text, BPrice, 0, 0, 0, SPrice1, 0, SPrice2, 0, SPrice3, 0, SPrice4, Qty, "", LoginStore,
                   Spk1, Spk2, Spk3, Spk4, pSize, CrStd, (BPrice - BDis) * Qty, cboUnitPk.Text})
        End If

        AddingToDgv()
    End Sub
    Private Sub txtClrs()
        CboItCatgII.Text = ""
        cboItemName.Text = ""
        txtPPrice.Text = ""
        txtQty.Text = "1"
        txtRdr.Text = ""
        cboUnitPk.Text = ""
        cboUnitII.Text = ""
        ItSelected = False
        cboUnitPk.Text = ""
        txtSPrice1.Text = "လက်လီ"
        txtSPrice2.Text = "လက်ကား ၁"
        txtSPrice3.Text = "လက်ကား ၂"
        txtSPrice4.Text = "လက်ကား ၃"

        txtSPkPrice1.Text = "လက်လီ"
        txtSPkPrice2.Text = "လက်ကား ၁"
        txtSPkPrice3.Text = "လက်ကား ၂"
        txtSPkPrice4.Text = "လက်ကား ၃"

        txtPacking.Text = "0"
        txtBCode.Enabled = True

    End Sub

    Private Sub itmBcode_QtyEnter()
        Dim Qty As Double = ChangeNumber(txtQty.Text)
        If CboItCatgII.Text.Trim = "" Or cboItemName.Text.Trim = "" Or txtBCode.Text = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        Else
            If Chk_MMKCur() = False Then
                Dim msg As String = "Stock Name " & cboItemName.Text & " သည် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် MMK  ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
                msg = "Stock Name " & cboItemName.Text & " သည် MMK ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
                MsgBox(msg)
                cboItemName.Focus()
                Exit Sub
            End If
            SaveToDt(Qty)
            txtBCode.Text = ""
            txtQty.Text = "1"
            txtBCode.Focus()
        End If
    End Sub

    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown ', txtRemark.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If BCodeEnter = False Then
                    MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtBCode.Focus()
                Else
                    txtQty.Focus()
                End If
            Case Keys.F4
                If St_itmPackSize = 1 Then
                    If BCodeEnter = False Then
                        MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        txtBCode.Focus()
                        Exit Sub
                    End If
                    With FrmPurchasePacking
                        txtQty.Enabled = False
                        .txtPackQty.Focus()
                        .txtPackSize.Text = txtPacking.Text
                        .ShowDialog()
                        cboUnitPk.Enabled = True
                        txtPacking.Text = .txtPackSize.Text
                        txtQty.Text = .txtQty.Text
                        cboUnitII.Focus()
                    End With
                End If
        End Select
    End Sub
    Public Shared Sub toCash()
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        'If Intr_Condi = True Then
        If CustID = "" Then
                Btn_New.BackgroundImage = My.Resources.add_customer
                CustID = ""
                CustName = ""
                lbl_CustomerName.Text = ""
                FrmSupplierList.ShowDialog()
                If CustID <> "" Then
                    lbl_CustomerName.Text = CustName
                    Btn_New.BackgroundImage = My.Resources.added_customer
                Else
                    MsgBox("ကုန်သွင်းသူအမည် ရွေးချယ်ပါ။")
                    Exit Sub
                End If
            End If
        'Else
        '    MsgBox("Offline အဝယ်တွင် အကြွေးဖြင့်စာရင်းသွင်းမရပါ")
        '    Exit Sub
        'End If
        With FrmPurchaseSupplier2
            .txtRemKs.Text = "0"
            .txtRemC.Text = "0"
            .txtRemain.Text = "0"
            .txtTotalRemain.Text = "0"
            .txtSubTotal.Text = FrmPurchaseDiscount.lblSubTotal.Text
            .txtDiscount.Text = FrmPurchaseDiscount.txtDiscount.Text
            .txtTotal.Text = lbl_Total.Text
            .txtCurStd.Text = SelectedCurrency
            .ShowDialog()
        End With

    End Sub
    Public Function Chk_MMKCur() As Boolean
        Dim CrStd As Integer = 1
        If SelectedCurrency <> "" And chkSaleCury.Checked = True Then CrStd = 0
        Dim ChkAID As Integer

        'If SrvCloud = "f" Then
        '    Dim strQuery As String = " Barcode = N'" & txtBCode.Text & "' and Store = N'" & LoginStore & "'"
        '    strQuery = strQuery & " and CrStd = '" & CStr(CrStd) & "'"
        '    ChkAID = GetString_to_ID("Select Top(1) AID From TblStock Where " & strQuery)
        'Else
        Dim strQuery As String = " Barcode = '" & txtBCode.Text & "' and Store = '" & LoginStore & "'"
        strQuery = strQuery & " and CrStd = '" & CStr(CrStd) & "'"
            ChkAID = GetString_to_ID_off("Select AID From TblStock Where " & strQuery & " LIMIT 1")
        'End If
        If ChkAID > 0 Then
            Return False
        Else
            Return True
        End If
    End Function

    'Public Sub SaveDraft(ByVal pName As String)
    '    Panel3.Visible = False
    '    If dt_Src.Rows.Count = 0 Then
    '        MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
    '        Exit Sub
    '    End If
    '    Me.Cursor = Cursors.WaitCursor
    '    Dim CaNo As String = ""
    '    If LoginUser.Count > 1 Then
    '        CaNo = LoginUser.Substring(0, 2)
    '    Else
    '        CaNo = LoginUser
    '    End If
    '    Dim pCury As Integer = 0
    '    If ChkPurByCury.Visible = True And ChkPurByCury.Checked = True Then pCury = 1

    '    Dim VrAID As Integer = GetString_to_ID("Select Top(1) AVrID  From  TblPurchase Where rKey = '" & RegKey & "' Order By AID DESC")
    '    Dim VID As String = "p." & CaNo & "." & VrAID + 1 & Now.Year & Now.Day & Now.Minute & Now.Second
    '    Dim M_ As String = ""
    '    For i As Integer = 0 To dt_Src.Rows.Count - 1
    '        With dt_Src.Rows(i)
    '            M_ = M_ & "INSERT INTO TblPSaveDraft (IDate,VrNo,Barcode,StockName,Catg,Reorder,UName,BPrice,BDisPer,BDis,SPD1,SPrice1,SPD2,SPrice2,SPD3,SPrice3,SPD4,SPrice4,Qty,Remark,Station,Time,SID,SelectedCurrency,rKey,"
    '            M_ = M_ & "PkSale1,PkSale2,PkSale3,PkSale4,PackingSize,CrStd,Total,SName,PkUName,pCury) values ('"
    '            M_ = M_ & LoginDate & "',N'" & VID & "',N'" & .Item("Barcode").ToString & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','"
    '            M_ = M_ & .Item("Reorder") & "',N'" & .Item("UName").ToString & "','" & .Item("BPrice") & "','" & .Item("BDisPer") & "','" & .Item("BDis") & "','"
    '            M_ = M_ & .Item("SPD1") & "','" & .Item("SPrice1") & "','" & .Item("SPD2") & "','" & .Item("SPrice2") & "','" & .Item("SPD3") & "','" & .Item("SPrice3") & "','" & .Item("SPD4") & "','" & .Item("SPrice4") & "','"
    '            M_ = M_ & .Item("Qty") & "',N'" & .Item("Remark").ToString & "',N'" & .Item("Station").ToString & "',N'" & CStr(TimeOfDay) & "','0',N'" & SelectedCurrency & "','" & RegKey & "','"
    '            M_ = M_ & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','" & .Item("PkSale4") & "','" & .Item("PackingSize") & "','" & .Item("CrStd") & "','"
    '            M_ = M_ & .Item("Total") & "',N'" & pName & "',N'" & .Item("PkUName").ToString & "','" & pCury & "');"
    '        End With
    '    Next
    '    If M_ <> "" Then
    '        If CreateTBL(M_) = True Then
    '            MsgBox("Save Complete!")
    '            dt_Src.Rows.Clear()
    '            Dgv.DataSource = Nothing
    '            txtClrs()
    '            txtBCode.Text = ""
    '            txtBCode.Focus()
    '            lbl_Total.Text = ""
    '        End If
    '    End If
    '    Me.Cursor = Cursors.Arrow
    'End Sub

    Public Sub SaveDraft(ByVal pName As String)
        Panel3.Visible = False
        If dt_Src.Rows.Count = 0 Then
            'With FrmNoData
            '    .data_ = ("စာရင်းသွင်းရန် Data မရှိပါ")
            '    .ShowDialog()
            'End With
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        Dim CaNo As String = ""
        If RegAcNo.Count > 1 Then
            CaNo = RegAcNo.Substring(0, 2)
        Else
            CaNo = RegAcNo
        End If
        Dim pCury As Integer = 0
        If ChkPurByCury.Visible = True And ChkPurByCury.Checked = True Then pCury = 1

        'Dim SID_ As Integer = ChangeNumber(CustID)
        'Dim VrAID As Integer = GetDataFromApi("http://" & SrvIPAddress & ":8090/api/Purchase/VrAID/" & DbName & "/" & RegKey)
        '=============================
        Dim VrAID As Integer = 1
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        Dim jsonToSend As String = jsonObject.ToString()
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetVrNo_2", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            VrAID = ChangeNumber(api.val_1)
        End If
        Dim VID As String = "p.Drf" & CaNo & "." & VrAID + 1 & Now.Year & Now.Day & Now.Minute & Now.Second
        '==========================
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        For Each row As DataRow In dt_Src.Rows
            Dim map As New Dictionary(Of String, String)()
            map("Barcode") = row("Barcode").ToString()
            map("StockName") = row("StockName").ToString()
            map("Catg") = row("Catg").ToString()
            map("Reorder") = row("Reorder").ToString()
            map("UName") = row("UName").ToString()
            map("BPrice") = row("BPrice").ToString()
            map("BDisPer") = row("BDisPer").ToString()
            map("BDis") = row("BDis").ToString()
            map("SPD1") = row("SPD1").ToString()
            map("SPrice1") = row("SPrice1").ToString()
            map("SPD2") = row("SPD2").ToString()
            map("SPrice2") = row("SPrice2").ToString()
            map("SPD3") = row("SPD3").ToString()
            map("SPrice3") = row("SPrice3").ToString()
            map("SPD4") = row("SPD4").ToString()
            map("SPrice4") = row("SPrice4").ToString()
            map("Qty") = row("Qty").ToString()
            map("Remark") = row("Remark").ToString()
            map("Station") = row("Station").ToString()
            map("PkSale1") = row("PkSale1").ToString()
            map("PkSale2") = row("PkSale2").ToString()
            map("PkSale3") = row("PkSale3").ToString()
            map("PkSale4") = row("PkSale4").ToString()
            map("PackingSize") = row("PackingSize").ToString()
            map("CrStd") = row("CrStd").ToString()
            map("Total") = row("Total").ToString()
            map("PkUName") = row("PkUName").ToString() '27

            orderListnew.Add(map)
        Next
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
        jsonObjectnew("VID") = VID
        jsonObjectnew("pCury") = pCury.ToString
        jsonObjectnew("SelectedCurrency") = SelectedCurrency
        jsonObjectnew("pName") = pName
        jsonObjectnew("address") = JArray.FromObject(orderListnew)
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Try
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/SaveDraft", jsonToSendnew)
            Dim std As Boolean = responseDictnew("std")
            If std Then
                MsgBox("Save Complete!")
                dt_Src.Rows.Clear()
                Dgv.DataSource = Nothing
                txtClrs()
                txtBCode.Text = ""
                txtBCode.Focus()
                lbl_Total.Text = ""
            Else
                MsgBox(responseDictnew("message").ToString())
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'Public Sub CallSaveDraft(ByVal val As String, ByVal Cury_Std As String) ', ByVal SName As String)
    '    If Cury_Std <> SelectedCurrency Then
    '        MsgBox("Save Draft သိမ်းစည်းမှုသည် Currency နှင့်ကိုက်ညီမှုမရှိပါ။ Change Currency Type!")
    '        Exit Sub
    '    End If
    '    Dim pCury As Integer = 0
    '    Me.Cursor = Cursors.WaitCursor
    '    dt_Src.Rows.Clear()
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlDataAdapter("SELECT * FROM TblPSaveDraft As S Where S.rKey = '" & RegKey & "' and VrNo = N'" & val & "'", conn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows().Count > 0 Then
    '        For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '            With ds.Tables("E").Rows(j)
    '                pCury = ChangeNumber(ds.Tables("E").Rows(0).Item("pCury").ToString)
    '                dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("Barcode").ToString, .Item("StockName").ToString,
    '                          .Item("Catg").ToString, .Item("Reorder"), .Item("UName").ToString, .Item("BPrice"), .Item("BDisPer"), .Item("BDis"), .Item("SPD1"), .Item("SPrice1"),
    '                          .Item("SPD2"), .Item("SPrice2"), .Item("SPD3"), .Item("SPrice3"), .Item("SPD4"), .Item("SPrice4"), .Item("Qty"), .Item("Remark").ToString, .Item("Station").ToString,
    '                         .Item("PkSale1"), .Item("PkSale2"), .Item("PkSale3"), .Item("PkSale4"), .Item("PackingSize"), .Item("CrStd"), .Item("Total"), .Item("PkUName").ToString})
    '            End With
    '        Next
    '        CreateTBL("Delete From TblPSaveDraft Where rKey = '" & RegKey & "' and VrNo = N'" & val & "'")
    '        AddingToDgv()
    '        txtClrs()
    '        Chk_PurByCury.Enabled = True
    '        chkSaleCury.Visible = Chk_PurByCury.Checked
    '        If Cury_Std <> "" And pCury = 1 Then
    '            Chk_PurByCury.Checked = True
    '        End If
    '        txtBCode.Text = ""
    '        txtBCode.Focus()
    '        MsgBox("Draft Call Complete")
    '    End If
    '    Me.Cursor = Cursors.Arrow
    'End Sub

    Public Sub CallSaveDraft(ByVal val As String, ByVal Cury_Std As String) ', ByVal SName As String)
        If Cury_Std <> SelectedCurrency Then
            MsgBox("Save Draft သိမ်းစည်းမှုသည် Currency နှင့်ကိုက်ညီမှုမရှိပါ။ Change Currency Type!")
            Exit Sub
        End If
        Dim pCury As Integer = 0
        dt_Src.Rows.Clear()
        '===========
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("VrNo") = val
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/CallSaveDraft_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                'With FrmNoData
                '    .data_ = api.ErrorCode
                '    .ShowDialog()
                'End With
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            '===========
            '    Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter("SELECT * FROM TblPSaveDraft As S Where S.rKey = '" & RegKey & "' and VrNo = N'" & val & "'", conn)
            'da.Fill(ds, "E")
            If dt.Rows().Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    With dt.Rows(j)
                        pCury = ChangeNumber(dt.Rows(0).Item("pCury").ToString)
                        dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("Barcode").ToString, .Item("StockName").ToString,
                              .Item("Catg").ToString, .Item("Reorder"), .Item("UName").ToString, .Item("BPrice"), .Item("BDisPer"), .Item("BDis"), .Item("SPD1"), .Item("SPrice1"),
                              .Item("SPD2"), .Item("SPrice2"), .Item("SPD3"), .Item("SPrice3"), .Item("SPD4"), .Item("SPrice4"), .Item("Qty"), .Item("Remark").ToString, .Item("Station").ToString,
                             .Item("PkSale1"), .Item("PkSale2"), .Item("PkSale3"), .Item("PkSale4"), .Item("PackingSize"), .Item("CrStd"), .Item("Total"), .Item("PkUName").ToString})
                    End With
                Next

                Dim std As Boolean = False
                Dim jsonObj As New JObject()
                jsonObj("RegKey") = RegKey
                jsonObj("VrNo") = val
                Dim jsonSend As String = jsonObj.ToString()
                'Dim api_2 As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/DeleteCallSaveDraft_2", jsonSend)
                'std = api_2.Success
                'If api_2.Success = False Then
                '    MsgBox("Error: " & api_2.Message & " (Code: " & api_2.ErrorCode & ")")
                '    Exit Sub
                'End If
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/DeleteCallSaveDraft_2", jsonSend)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") <> 0 Then
                        MsgBox(responseDictnew("message"))
                        Exit Sub
                    Else
                        std = True
                    End If
                Else
                    MsgBox(responseDictnew("message"))
                    Exit Sub
                End If

                'End
                'CreateTBL("Delete From TblPSaveDraft Where rKey = '" & RegKey & "' and VrNo = N'" & val & "'")
                If std Then
                    AddingToDgv()
                    txtClrs()
                    Chk_PurByCury.Enabled = True
                    chkSaleCury.Visible = Chk_PurByCury.Checked
                    If Cury_Std <> "" And pCury = 1 Then
                        Chk_PurByCury.Checked = True
                    End If
                    txtBCode.Text = ""
                    txtBCode.Focus()
                    MsgBox("Draft Call Complete")
                Else
                    MsgBox("Delete Draft Error!")
                End If
            End If

        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Public Sub AddingToDgv()
        With Dgv
            .DataSource = Nothing
            If dt_Src.Rows().Count > 0 Then
                .AutoGenerateColumns = False
                .ColumnCount = 12
                .Columns(0).DataPropertyName = "No"
                .Columns(1).DataPropertyName = "Barcode"
                .Columns(2).DataPropertyName = "StockName"
                .Columns(3).DataPropertyName = "Qty"
                .Columns(4).DataPropertyName = "BPrice"
                .Columns(5).DataPropertyName = "Total"
                .Columns(6).DataPropertyName = "SPD1"
                .Columns(7).DataPropertyName = "SPrice1"
                .Columns(8).DataPropertyName = "Total"
                'New
                .Columns(9).DataPropertyName = "UName"
                .Columns(10).DataPropertyName = "PackingSize"
                .Columns(11).DataPropertyName = "PkUName"
                .Columns(9).Visible = False
                .Columns(10).Visible = False
                .Columns(11).Visible = False
                'End
                .Columns(5).Visible = False
                '.Columns(7).Visible = False
            End If
        End With
        Dgv.DataSource = dt_Src
        Cal_Total()
    End Sub

    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBCode.TextChanged
        If txtBCode.Text <> "" Then

            Panel3.Visible = True
            Dim CrStd As Integer = 0
            If SelectedCurrency <> "" And chkSaleCury.Checked = True Then CrStd = 1
            'If SrvCloud = "f" Then
            '    Find_List(" Barcode like N'" & txtBCode.Text & "%' and Store = N'" & LoginStore & "' and CrStd = '" & CrStd & "'  order by Barcode")
            'Else
            Find_List(" UPPER(Barcode) like UPPER('" & txtBCode.Text & "%') and UPPER(Store) = UPPER('" & LoginStore & "') and CrStd = '" & CrStd & "'  order by Barcode")
            'End If
        Else
            Panel3.Visible = False
        End If
    End Sub
    Private Sub Find_List(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    da = New SqlDataAdapter("Select Top(100) Barcode,StockName,Catg,Store From TblStock Where " & v1, conn)
            '    da.Fill(ds, "A")
            'Else
            Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Barcode,StockName,Catg,Store From TblStock Where " & v1 & " LIMIT 100", con_off)
                da.Fill(ds, "A")
            'End If
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("Catg").ToString
                        DataGridView2.Rows(j).Cells(3).Value = .Item("Store").ToString
                        DataGridView2.Rows(j).Height = 25
                    End With
                Next
                'Else
                '    If SrvCloud = "c" Then
                '        If CkDownToSqLite() <> "" Then
                '            MsgBox("Cloud မှ Data များ Local Database အတွင်း Download လုပ်နေသောကြောင့် ခဏစောင့်ပေးပါ။")
                '        End If
                '    End If
                '    Panel3.Visible = False
            End If

        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        Try
            txtBCode.Text = DataGridView2.CurrentRow.Cells(0).Value
            txtBCode.Focus()
        Catch ex As Exception
        End Try
        Panel3.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtBCode.Text = DataGridView2.CurrentRow.Cells(0).Value
                    txtBCode.Focus()
                Catch ex As Exception
                End Try
                Panel3.Visible = False
            Case Keys.Up
                If Panel3.Visible = True And DataGridView2.RowCount > 1 And DataGridView2.CurrentRow.Index = 0 Then
                    txtBCode.Focus()
                End If
        End Select
    End Sub

    Private Sub txtBCode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBCode.KeyDown
        Select Case e.KeyData
            Case Keys.F8
                Action_Purchase(Keys.F8)
            Case Keys.Enter
                NoItmBCode_BEnter()
            Case Keys.F2
                Action_Purchase(Keys.F2)
            Case Keys.F1
                Action_Purchase(Keys.F1)
            Case Keys.F7
                Action_Purchase(Keys.F7)
            Case Keys.F10
                FrmPurchaseDiscount.ShowDialog()
            Case Keys.F3
                Action_Purchase(Keys.F3)

            Case Keys.Down
                If Panel3.Visible = True And DataGridView2.RowCount > 1 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If
            Case Keys.F6
                Action_Purchase(Keys.F6)

            Case Keys.F11
                Action_Purchase(Keys.F11)

        End Select
    End Sub
    Public Sub Action_Purchase(ByVal k As Keys)
        Select Case k
            Case Keys.F1
                Dim d2 As Integer = MessageBox.Show("အဝယ်စာရင်းသွင်းမည် / အဝယ်ဘောက်ချာမထုတ်ပါ Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    CashSave(False, "CASH")
                End If
            Case Keys.F2
                Dim d2 As Integer = MessageBox.Show("အဝယ်စာရင်းသွင်းမည် / အဝယ်ဘောက်ချာထုတ်မည် Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    CashSave(True, "CASH")
                End If
            Case Keys.F3
                Try
                    'If Intr_Condi = True Then
                    With FrmSerchStockItemII
                        .lblAll.Visible = True
                    End With
                    'Else
                    '    With FrmSerchStockItemII
                    '        .lblAll.Visible = False
                    '        .lblF1.Visible = False
                    '    End With
                    'End If
                    Dim pName As String = "Download_stock_for_own"
                    Dim psList() As Process
                    psList = Process.GetProcesses()
                    For Each p As Process In psList
                        If (pName = p.ProcessName) Then
                            'MsgBox("Cloud မှ Data များ Local Database အတွင်း Download လုပ်နေသောကြောင့် ခဏစောင့်ပေးပါ။")
                            'Exit Sub
                            With FrmSerchStockItemII
                                .lblAll.Visible = False
                            End With
                        End If
                    Next p
                Catch ex As Exception
                End Try
                Panel3.Visible = False
                With FrmSerchStockItemII
                    .StName = LoginStore
                    .ShowDialog()
                    txtBCode.Text = .SelectBCode
                End With
                Panel3.Hide()
            Case Keys.F6
                If chkSaleCury.Checked = True Then
                    chkSaleCury.Checked = False
                Else
                    chkSaleCury.Checked = True
                End If
            Case Keys.F7
                toCash()
            Case Keys.F8
                Dim CName As String = ""
                Dim d2 As Integer = MessageBox.Show("ကုန်သွင်းသူအမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    With FrmPurchaseDraftPName
                        .ShowDialog()
                        CName = .txtSearch.Text
                    End With
                End If
                SaveDraft(CName)
            Case Keys.F11
                Dim BName As String = ""
                If St_BankCash = 1 Then
                    With FrmSetBankAcc
                        .txtTotal.Text = lbl_Total.Text
                        .ShowDialog()
                        If .SaleDone = False Then Exit Sub
                        CashSave(.chkPrint.Checked, .cBank)
                    End With
                Else
                    MsgBox("Not permitted!")
                End If

        End Select
    End Sub

    'Private Sub NoItmBCode_BEnter()
    '    If txtBCode.Text <> "" Then
    '        BCodeEnter = True
    '        Panel3.Visible = False
    '        Dim CrStd As Integer = 0
    '        If SelectedCurrency <> "" And chkSaleCury.Checked = True Then CrStd = 1

    '        Dim ds As New DataSet
    '        ds = New DataSet()
    '        If SrvCloud = "f" Then
    '            Dim da As SqlDataAdapter
    '            Dim QQ As String = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,Store,ISNULL(PackSize,0) As PackSize,CrStd,"
    '            QQ = QQ + "ISNULL(SPrice1,0) As SPrice1,ISNULL(SPrice2,0) As SPrice2,ISNULL(SPrice3,0) As SPrice3,ISNULL(SPrice4,0) As SPrice4,"
    '            QQ = QQ + "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,"
    '            QQ = QQ + "ISNULL(FSPrice1,0) As FSPrice1,ISNULL(FSPrice2,0) As FSPrice2,ISNULL(FSPrice3,0) As FSPrice3,ISNULL(FSPrice4,0) As FSPrice4,"
    '            QQ = QQ + "ISNULL(PkSale1,0) As PkSale1,ISNULL(PkSale2,0) As PkSale2,ISNULL(PkSale3,0) As PkSale3,ISNULL(PkSale4,0) As PkSale4,"
    '            QQ = QQ + "ISNULL(FPkSale1,0) As FPkSale1,ISNULL(FPkSale2,0) As FPkSale2,ISNULL(FPkSale3,0) As FPkSale3,ISNULL(FPkSale4,0) As FPkSale4,"
    '            QQ = QQ + "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode  Order By AID DESC),0) As Price,"
    '            QQ = QQ + "ISNULL((Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode  Order By AID DESC),0) As FPrice,"
    '            QQ = QQ + "ISNULL(DSP1,0) As DSP1,ISNULL(DSP2,0) As DSP2,ISNULL(DSP3,0) As DSP3,ISNULL(DSP4,0) As DSP4,ISNULL(PkUName,'') As PkUName"
    '            Dim qry As String = "Select Top(1) " + QQ + " From TblStock As S Where Barcode = N'" & txtBCode.Text & "' and Store = N'" & LoginStore & "'"

    '            'Dim strQuery As String = " Barcode = N'" & txtBCode.Text & "' and Store = N'" & LoginStore & "'"
    '            da = New SqlDataAdapter(qry, conn)
    '            da.Fill(ds, "A")
    '        Else
    '            Dim da As SQLiteDataAdapter
    '            Dim strQuery As String = " UPPER(Barcode) = UPPER('" & txtBCode.Text & "') and UPPER(Store) = UPPER('" & LoginStore & "')"
    '            da = New SQLiteDataAdapter("Select * From TblStock Where " & strQuery & " LIMIT 1", con_off)
    '            da.Fill(ds, "A")
    '        End If

    '        If ds.Tables("A").Rows().Count > 0 Then
    '            With ds.Tables("A").Rows(0)
    '                If .Item("CrStd") <> CrStd Then
    '                    MsgBox("Barcode: " & txtBCode.Text & " ရောင်းဈေးသတ်မှတ်ထားသည့် Currency မတူသဖြင့် စာရင်းသွင်းမရပါ။")
    '                    Exit Sub
    '                End If
    '                cboItemName.Text = .Item("StockName").ToString
    '                CboItCatgII.Text = .Item("Catg").ToString
    '                cboItemName.Enabled = False
    '                CboItCatgII.Enabled = False

    '                If CrStd = 0 Then
    '                    txtSPrice1.Text = .Item("SPrice1")
    '                    txtSPrice2.Text = .Item("SPrice2")
    '                    txtSPrice3.Text = .Item("SPrice3")
    '                    txtSPrice4.Text = .Item("SPrice4")

    '                    txtSPkPrice1.Text = .Item("PkSale1")
    '                    txtSPkPrice2.Text = .Item("PkSale2")
    '                    txtSPkPrice3.Text = .Item("PkSale3")
    '                    txtSPkPrice4.Text = .Item("PkSale4")
    '                Else
    '                    txtSPrice1.Text = .Item("FSPrice1")
    '                    txtSPrice2.Text = .Item("FSPrice2")
    '                    txtSPrice3.Text = .Item("FSPrice3")
    '                    txtSPrice4.Text = .Item("FSPrice4")

    '                    txtSPkPrice1.Text = .Item("FPkSale1")
    '                    txtSPkPrice2.Text = .Item("FPkSale2")
    '                    txtSPkPrice3.Text = .Item("FPkSale3")
    '                    txtSPkPrice4.Text = .Item("FPkSale4")
    '                End If
    '                If Chk_PurByCury.Checked = True Then
    '                    If SrvCloud = "f" Then
    '                        txtPPrice.Text = Math.Round(.Item("FPrice"), 2)
    '                    Else
    '                        txtPPrice.Text = Math.Round(GetString_to_Double("Select Top(1) FPrice From TblPurchase Where Barcode = N'" & txtBCode.Text & "' and Store = N'" & LoginStore & "' and rKey = '" & RegKey & "' Order By AID DESC"), 2)
    '                    End If
    '                Else
    '                    If SrvCloud = "f" Then
    '                        txtPPrice.Text = Math.Round(.Item("Price"), 2)
    '                    Else
    '                        txtPPrice.Text = Math.Round(GetString_to_Double("Select Top(1) Price From TblPurchase Where Barcode = N'" & txtBCode.Text & "' and Store = N'" & LoginStore & "' and rKey = '" & RegKey & "' Order By AID DESC"), 2)
    '                    End If
    '                End If
    '                ItSelected = True
    '                Dim PSzie As Double = .Item("PackSize")
    '                cboUnitII.Text = .Item("UName")
    '                cboUnitPk.Text = .Item("PkUName").ToString
    '                txtRdr.Text = .Item("Reorder")
    '                txtPacking.Text = CStr(PSzie)
    '                FrmPurchasePacking.txtPackSize.Enabled = False ' ၁၀-၀၅-၂၀၂၆ တွင်ထည့်ထား
    '                If PSzie > 0 Then
    '                    txtQty.Enabled = False
    '                    With FrmPurchasePacking
    '                        .txtPackSize.Text = txtPacking.Text

    '                        .txtPackQty.Focus()
    '                        .ShowDialog()
    '                        cboUnitPk.Enabled = True
    '                        txtPacking.Text = .txtPackSize.Text
    '                        txtQty.Text = .txtQty.Text
    '                        cboUnitII.Focus()
    '                    End With
    '                Else
    '                    'FrmPurchasePacking.txtPackSize.Enabled = True
    '                    txtQty.Enabled = True
    '                    If txtBCode.Text <> "" Then
    '                        txtQty.Focus()
    '                    End If
    '                End If
    '            End With
    '        Else
    '            FrmPurchasePacking.txtPackSize.Enabled = True ' ၁၀-၀၅-၂၀၂၆ တွင်ထည့်ထား
    '            txtClrs()
    '            txtQty.Enabled = True
    '            txtQty.Focus()
    '            cboItemName.Enabled = True
    '            CboItCatgII.Enabled = True
    '        End If
    '    Else
    '        cboItemName.Enabled = True
    '        CboItCatgII.Enabled = True
    '        txtBCode.Text = ""
    '        txtClrs()
    '    End If
    'End Sub

    Private Sub NoItmBCode_BEnter()
        If txtBCode.Text <> "" Then
            BCodeEnter = True
            Panel3.Visible = False
            Dim CrStd As Integer = 0
            If SelectedCurrency <> "" And chkSaleCury.Checked = True Then CrStd = 1
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtBCode") = txtBCode.Text
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Purchase/Purchase_NoItmBCode_BEnter", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            'Dim ds As New DataSet
            'ds = New DataSet()
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    Dim QQ As String = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,Store,ISNULL(PackSize,0) As PackSize,CrStd,"
            '    QQ = QQ + "ISNULL(SPrice1,0) As SPrice1,ISNULL(SPrice2,0) As SPrice2,ISNULL(SPrice3,0) As SPrice3,ISNULL(SPrice4,0) As SPrice4,"
            '    QQ = QQ + "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,"
            '    QQ = QQ + "ISNULL(FSPrice1,0) As FSPrice1,ISNULL(FSPrice2,0) As FSPrice2,ISNULL(FSPrice3,0) As FSPrice3,ISNULL(FSPrice4,0) As FSPrice4,"
            '    QQ = QQ + "ISNULL(PkSale1,0) As PkSale1,ISNULL(PkSale2,0) As PkSale2,ISNULL(PkSale3,0) As PkSale3,ISNULL(PkSale4,0) As PkSale4,"
            '    QQ = QQ + "ISNULL(FPkSale1,0) As FPkSale1,ISNULL(FPkSale2,0) As FPkSale2,ISNULL(FPkSale3,0) As FPkSale3,ISNULL(FPkSale4,0) As FPkSale4,"
            '    QQ = QQ + "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode  Order By AID DESC),0) As Price,"
            '    QQ = QQ + "ISNULL((Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode  Order By AID DESC),0) As FPrice,"
            '    QQ = QQ + "ISNULL(DSP1,0) As DSP1,ISNULL(DSP2,0) As DSP2,ISNULL(DSP3,0) As DSP3,ISNULL(DSP4,0) As DSP4,ISNULL(PkUName,'') As PkUName"
            '    Dim qry As String = "Select Top(1) " + QQ + " From TblStock As S Where Barcode = N'" & txtBCode.Text & "' and Store = N'" & LoginStore & "'"
            '    da = New SqlDataAdapter(qry, conn)
            '    da.Fill(ds, "A")
            'Else
            '    Dim da As SQLiteDataAdapter
            '    Dim strQuery As String = " UPPER(Barcode) = UPPER('" & txtBCode.Text & "') and UPPER(Store) = UPPER('" & LoginStore & "')"
            '    da = New SQLiteDataAdapter("Select * From TblStock Where " & strQuery & " LIMIT 1", con_off)
            '    da.Fill(ds, "A")
            'End If
            If dt.Rows().Count > 0 Then
                With dt.Rows(0)
                    If .Item("CrStd") <> CrStd Then
                        MsgBox("Barcode: " & txtBCode.Text & " ရောင်းဈေးသတ်မှတ်ထားသည့် Currency မတူသဖြင့် စာရင်းသွင်းမရပါ။")
                        Exit Sub
                    End If
                    cboItemName.Text = .Item("StockName").ToString
                    CboItCatgII.Text = .Item("Catg").ToString
                    cboItemName.Enabled = False
                    CboItCatgII.Enabled = False

                    If CrStd = 0 Then
                        txtSPrice1.Text = .Item("SPrice1")
                        txtSPrice2.Text = .Item("SPrice2")
                        txtSPrice3.Text = .Item("SPrice3")
                        txtSPrice4.Text = .Item("SPrice4")

                        txtSPkPrice1.Text = .Item("PkSale1")
                        txtSPkPrice2.Text = .Item("PkSale2")
                        txtSPkPrice3.Text = .Item("PkSale3")
                        txtSPkPrice4.Text = .Item("PkSale4")
                    Else
                        txtSPrice1.Text = .Item("FSPrice1")
                        txtSPrice2.Text = .Item("FSPrice2")
                        txtSPrice3.Text = .Item("FSPrice3")
                        txtSPrice4.Text = .Item("FSPrice4")

                        txtSPkPrice1.Text = .Item("FPkSale1")
                        txtSPkPrice2.Text = .Item("FPkSale2")
                        txtSPkPrice3.Text = .Item("FPkSale3")
                        txtSPkPrice4.Text = .Item("FPkSale4")
                    End If
                    If Chk_PurByCury.Checked = True Then
                        txtPPrice.Text = Math.Round(.Item("FPrice"), 2)
                        'If SrvCloud = "f" Then
                        '    txtPPrice.Text = Math.Round(.Item("FPrice"), 2)
                        'Else
                        '    txtPPrice.Text = Math.Round(.Item("Price"), 2)
                        '    'Math.Round(GetString_to_Double("Select Top(1) FPrice From TblPurchase Where Barcode = N'" & txtBCode.Text & "' and Store = N'" & LoginStore & "' and rKey = '" & RegKey & "' Order By AID DESC"), 2)
                        'End If
                    Else
                        txtPPrice.Text = Math.Round(.Item("Price"), 2)
                        'If SrvCloud = "f" Then
                        '    txtPPrice.Text = Math.Round(.Item("Price"), 2)
                        'Else
                        '    txtPPrice.Text = Math.Round(GetString_to_Double("Select Top(1) Price From TblPurchase Where Barcode = N'" & txtBCode.Text & "' and Store = N'" & LoginStore & "' and rKey = '" & RegKey & "' Order By AID DESC"), 2)
                        'End If
                    End If
                    ItSelected = True
                    Dim PSzie As Double = .Item("PackSize")
                    cboUnitII.Text = .Item("UName")
                    cboUnitPk.Text = .Item("PkUName").ToString
                    txtRdr.Text = .Item("Reorder")
                    txtPacking.Text = CStr(PSzie)
                    FrmPurchasePacking.txtPackSize.Enabled = False ' ၁၀-၀၅-၂၀၂၆ တွင်ထည့်ထား
                    If PSzie > 0 Then
                        txtQty.Enabled = False
                        With FrmPurchasePacking
                            .txtPackSize.Text = txtPacking.Text

                            .txtPackQty.Focus()
                            .ShowDialog()
                            cboUnitPk.Enabled = True
                            txtPacking.Text = .txtPackSize.Text
                            txtQty.Text = .txtQty.Text
                            cboUnitII.Focus()
                        End With
                    Else
                        'FrmPurchasePacking.txtPackSize.Enabled = True
                        txtQty.Enabled = True
                        If txtBCode.Text <> "" Then
                            txtQty.Focus()
                        End If
                    End If
                End With
            Else
                FrmPurchasePacking.txtPackSize.Enabled = True ' ၁၀-၀၅-၂၀၂၆ တွင်ထည့်ထား
                txtClrs()
                txtQty.Enabled = True
                txtQty.Focus()
                cboItemName.Enabled = True
                CboItCatgII.Enabled = True
            End If
        Else
            cboItemName.Enabled = True
            CboItCatgII.Enabled = True
            txtBCode.Text = ""
            txtClrs()
        End If
    End Sub

    Private Sub txtSPrice1_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSPrice1.KeyDown, txtSPkPrice1.KeyDown, txtSPrice2.KeyDown, txtSPkPrice2.KeyDown, txtSPrice3.KeyDown, txtSPkPrice3.KeyDown, txtSPrice4.KeyDown, txtSPkPrice4.KeyDown
        Select Case e.KeyData
            Case Keys.F1
                If BCodeEnter = False Then
                    MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtBCode.Focus()
                    Exit Sub
                End If
                If txtBCode.Text = "" Then
                    MsgBox("Barcode ထည့်ပါ။")
                    Exit Sub
                End If
                Dim Qty As Double = ChangeNumber(txtQty.Text)
                If CboItCatgII.Text.Trim = "" Or cboItemName.Text.Trim = "" Then
                    MsgBox("Fill Data Complete!")
                    Exit Sub

                Else
                    If Chk_MMKCur() = False Then
                        Dim msg As String = "Stock Name " & cboItemName.Text & " သည် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် MMK  ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
                        msg = "Stock Name " & cboItemName.Text & " သည် MMK ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
                        MsgBox(msg)
                        txtBCode.Focus()
                        Exit Sub
                    End If
                    SaveToDt(Qty)

                    cboItemName.Enabled = True
                    CboItCatgII.Enabled = True
                    txtBCode.Enabled = True
                    txtQty.Enabled = True

                    txtClrs()
                    txtBCode.Text = ""
                    BCodeEnter = False
                    txtBCode.Focus()
                End If
            Case Keys.F2
                Action_Purchase(Keys.F2)

            Case Keys.F7
                Action_Purchase(Keys.F7)
            Case Keys.F10
                FrmPurchaseDiscount.ShowDialog()
            Case Keys.F8
                Action_Purchase(Keys.F8)

        End Select
    End Sub
    Private Sub CashSave(ByVal Prt_ As Boolean, ByVal CashBank As String)
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        Dim PayAmt As Double = ChangeNumber(lbl_Total.Text)
        Dim pName As String = ""
        Dim pAdd As String = ""
        Dim pPh As String = ""
        If CustID <> "" Then
            Dim ds As New DataSet
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    da = New SqlDataAdapter("Select Top(1) SName,PhNo,Address From TblSProfile Where AID = '" & CustID & "'", conn)
            '    da.Fill(ds, "E")
            'Else
            Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SName,PhNo,Address From TblSProfile Where AID = '" & CustID & "' LIMIT 1", con_off)
                da.Fill(ds, "E")
            'End If
            If ds.Tables("E").Rows.Count > 0 Then
                pName = ds.Tables("E").Rows(0).Item("SName").ToString
                pAdd = ds.Tables("E").Rows(0).Item("Address").ToString
                pPh = ds.Tables("E").Rows(0).Item("PhNo").ToString
            End If
        End If
        CustID = ""
        CustName = ""
        lbl_CustomerName.Text = ""

        Dim S_Total As Double = ChangeNumber(FrmPurchaseDiscount.lblSubTotal.Text)
        Dim D_Amt As Double = ChangeNumber(FrmPurchaseDiscount.txtDiscount.Text)
        Dim TotalAmt As Double = ChangeNumber(lbl_Total.Text)

        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = Vr_Footer_SubTotal
        Lbl_P(1) = Vr_Footer_Dis
        Lbl_P(2) = ""
        Lbl_P(3) = ""
        Lbl_P(4) = Vr_Footer_Total
        Lbl_P(5) = Vr_Footer_Ca_Cash
        Lbl_P(6) = ""
        Lbl_P(7) = ""
        Lbl_P(8) = ""
        'If x_VrInChange = True Then
        '    Lbl_P(9) = Vr_Footer_Change
        'Else
        Lbl_P(9) = ""
        'End If
        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tp(S_Total)
        Lbl_Dta(1) = Tp(D_Amt)
        Lbl_Dta(2) = Tp(0)
        Lbl_Dta(3) = Tp(0)
        Lbl_Dta(4) = Tp(TotalAmt)
        Lbl_Dta(5) = Tp(TotalAmt) '"Cash_Show
        Lbl_Dta(6) = "0"
        Lbl_Dta(7) = ""
        Lbl_Dta(8) = ""
        'If x_VrInChange = True Then
        '    Lbl_Dta(9) = dta10
        'Else
        Lbl_Dta(9) = ""
        'End If

        Dim V_lbl() As String
        ReDim V_lbl(9)
        V_lbl(0) = pName 'CName
        V_lbl(1) = pAdd
        V_lbl(2) = pPh
        V_lbl(3) = ""
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = LoginUser
        V_lbl(6) = ""
        V_lbl(7) = "0"
        V_lbl(8) = ""
        'End
        SaveToPurchase(0, PayAmt, CashBank, pName, Prt_, Lbl_P, Lbl_Dta, V_lbl)
    End Sub
    Public Function GetVrNo()
        Dim rtn() As String
        ReDim rtn(1)
        Dim CaNo As String = ""
        If LoginStore.Count > 1 Then
            CaNo = LoginStore.Substring(0, 1)
        Else
            CaNo = LoginStore
        End If
        Dim AcNo As String = ""
        If RegAcNo.Count > 1 Then
            AcNo = RegAcNo.Substring(0, 1)
        Else
            AcNo = RegAcNo
        End If
        Dim StVr As Integer = 1

        '===============
        'Try
        '    Dim get2() As String = GetData2valFromApi(HttpPrefix & "/api/Purchase/GetVrNo/" & DbName & "/" & RegKey)
        '    StVr = ChangeNumber(get2(0)) + 1
        '    If St_BackDateSale = 1 Then
        '        If get2(1) <> 0 Then
        '            LoginDate = get2(1)
        '        End If
        '    End If
        'Catch ex As Exception

        'End Try
        '===============
        Dim g2 As String = Today.ToString("yyyy-MM-dd")
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        Dim jsonToSend As String = jsonObject.ToString()
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetVrNo_2", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            StVr = ChangeNumber(api.val_1) + 1
            'g1 = ChangeNumber(api.val_1)
            g2 = api.val_2
        End If
        If St_BackDateSale = 1 Then
            If g2 <> "" Then
                LoginDate = g2
            End If
        End If
        '===================
        rtn(0) = "p." & LoginDate & "." & AcNo & "." & Now.TimeOfDay.Hours & Now.TimeOfDay.Minutes & Now.TimeOfDay.Seconds & "." & CaNo & "." & StVr
        rtn(1) = StVr
        Return rtn
    End Function

    'Public Sub SaveToPurchase(ByVal S_AID As Integer, ByVal Out_Amt As Double, ByVal SpName As String, ByVal SpPayAmt As Double, ByVal CashType As String,
    '                          ByVal ch_sup As String, ByVal Prt As Boolean, ByVal P_lbl() As String, ByVal P_Dta() As String, ByVal P_Vr() As String)
    '    Me.Cursor = Cursors.WaitCursor
    '    Try
    '        Dim STime As String = Now.TimeOfDay().ToString()
    '        Dim StUpdSqLiteOth As String = ""
    '        Dim g() As String = GetVrNo()
    '        Dim VrAID As Integer = ChangeNumber(g(1))
    '        Dim VrNo As String = g(0)
    '        P_Vr(3) = VrNo
    '        Dim M_ As String = ""
    '        Dim SqLite_Sq As String = ""
    '        Dim Upd_SrtSName As String = ""

    '        For i As Integer = 0 To dt_Src.Rows.Count - 1
    '            With dt_Src.Rows(i)
    '                Dim BCode As String = .Item("Barcode").ToString
    '                Dim P_cur_Price As String = "'" & .Item("BPrice") - .Item("BDis") & "','0'"
    '                Dim u_cur_Price As String = "Price = '" & .Item("BPrice") - .Item("BDis") & "',FPrice = '0'"
    '                If SelectedCurrency <> "" Then
    '                    P_cur_Price = "'0','" & .Item("BPrice") - .Item("BDis") & "'"
    '                    u_cur_Price = "Price = '0',FPrice = '" & .Item("BPrice") - .Item("BDis") & "'"
    '                End If
    '                Upd_SrtSName = Upd_SrtSName & "Update TblStock Set SrtSName = N'" & MMWords(.Item("StockName").ToString) & "' Where Barcode = '" & BCode & "' and Store = N'" & .Item("Station").ToString & "';"

    '                If .Item("CrStd") = 0 Then
    '                    Dim StQry As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,rKey,"
    '                    StQry = StQry & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,PkUName) values (N'"
    '                    StQry = StQry & BCode & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("SPrice1") & "','"
    '                    StQry = StQry & .Item("SPrice2") & "','" & .Item("SPrice3") & "','" & .Item("SPrice4") & "','" & .Item("SPD1") & "','" & .Item("SPD2") & "','" & .Item("SPD3") & "','" & .Item("SPD4") & "','" & .Item("Reorder")
    '                    StQry = StQry & "',N'" & .Item("Station").ToString & "',N'" & .Item("UName").ToString & "','0','0','0','0','0','" & RegKey & "','"
    '                    StQry = StQry & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','" & .Item("PkSale4") & "','0','0','0','0','" & .Item("PackingSize") & "',N'" & .Item("PkUName").ToString & "')"

    '                    Dim S_ As String = ",PkSale1 = '" & .Item("PkSale1") & "',PkSale2 = '" & .Item("PkSale2") & "',PkSale3 = '" & .Item("PkSale3") & "',PkSale4 = '" & .Item("PkSale4") & "'"
    '                    Dim StUpd As String = "Update TblStock set Qty = Qty + '" & .Item("Qty") & "',Catg=N'" & .Item("Catg").ToString & "',SPrice1 = '" & .Item("SPrice1") & "',SPrice2 = '" & .Item("SPrice2") & "',SPrice3 = '" & .Item("SPrice3")
    '                    StUpd = StUpd & "',SPrice4 = '" & .Item("SPrice4") & "',DSP1 = '" & .Item("SPD1") & "',DSP2 = '" & .Item("SPD2") & "',DSP3 = '" & .Item("SPD3") & "',DSP4 = '" & .Item("SPD4")
    '                    StUpd = StUpd & "',Reorder = '" & .Item("Reorder") & "',UName= N'" & .Item("UName").ToString & "',PkUName = N'" & .Item("PkUName").ToString & "'" & S_

    '                    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock"
    '                    M_ = M_ & " WHERE Barcode = N'" & BCode & "' AND rKey= '" & RegKey & "' and Store = N'" & .Item("Station").ToString & "') BEGIN "
    '                    M_ = M_ & StQry & "  End ELSE "
    '                    M_ = M_ & StUpd & " Where Barcode = N'" & BCode & "' and rKey = '" & RegKey & "' and Store = N'" & .Item("Station").ToString & "';"

    '                    Dim StUpd_Lite As String = "Update TblStock set Qty = Qty + '" & .Item("Qty") & "',Catg='" & .Item("Catg").ToString & "',SPrice1 = '" & .Item("SPrice1") & "',SPrice2 = '" & .Item("SPrice2") & "',SPrice3 = '" & .Item("SPrice3")
    '                    StUpd_Lite = StUpd_Lite & "',SPrice4 = '" & .Item("SPrice4") & "',DSP1 = '" & .Item("SPD1") & "',DSP2 = '" & .Item("SPD2") & "',DSP3 = '" & .Item("SPD3") & "',DSP4 = '" & .Item("SPD4")
    '                    StUpd_Lite = StUpd_Lite & "',Reorder = '" & .Item("Reorder") & "',UName= '" & .Item("UName").ToString & "'," & u_cur_Price & ",PkUName = '" & .Item("PkUName").ToString & "'"
    '                    StUpd_Lite = StUpd_Lite & ",PkSale1 = '" & .Item("PkSale1") & "',PkSale2 = '" & .Item("PkSale2") & "',PkSale3 = '" & .Item("PkSale3") & "',PkSale4 = '" & .Item("PkSale4") & "'"

    '                    Dim StQry_Syn As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,"
    '                    StQry_Syn = StQry_Syn & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,D1,D2,D3,D4,Price,FPrice,PkUName,SrtSName) values ('"
    '                    StQry_Syn = StQry_Syn & BCode & "','" & .Item("StockName").ToString & "','" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("SPrice1") & "','"
    '                    StQry_Syn = StQry_Syn & .Item("SPrice2") & "','" & .Item("SPrice3") & "','" & .Item("SPrice4") & "','" & .Item("SPD1") & "','" & .Item("SPD2") & "','" & .Item("SPD3") & "','" & .Item("SPD4") & "','" & .Item("Reorder")
    '                    StQry_Syn = StQry_Syn & "','" & .Item("Station").ToString & "','" & .Item("UName").ToString & "','0','0','0','0','0','"
    '                    StQry_Syn = StQry_Syn & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','" & .Item("PkSale4") & "','0','0','0','0','" & .Item("PackingSize")
    '                    StQry_Syn = StQry_Syn & "','0','0','0','0'," & P_cur_Price & ",'" & .Item("PkUName").ToString & "','" & MMWords(.Item("StockName").ToString) & "');"

    '                    StUpdSqLiteOth = StUpdSqLiteOth & StQry_Syn
    '                    StUpdSqLiteOth = StUpdSqLiteOth & "¢" & StUpd_Lite & " WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & .Item("Station").ToString & "') and CrStd = '0';" & "¢" & BCode & "¢" & .Item("Station").ToString & "¢"
    '                    If GetID_to_String_off("Select Barcode From TblStock Where UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & .Item("Station").ToString & "') and CrStd = '0'") = "" Then
    '                        SqLite_Sq = SqLite_Sq & StQry_Syn
    '                    Else
    '                        SqLite_Sq = SqLite_Sq & StUpd_Lite & " WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & .Item("Station").ToString & "') and CrStd = '0';"
    '                    End If
    '                Else
    '                    Dim StQry As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,FSPrice1,FSPrice2,FSPrice3,FSPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,SPrice1,SPrice2,SPrice3,SPrice4,CrStd,rKey,"
    '                    StQry = StQry & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,PkUName) values (N'"
    '                    StQry = StQry & BCode & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("SPrice1") & "','"
    '                    StQry = StQry & .Item("SPrice2") & "','" & .Item("SPrice3") & "','" & .Item("SPrice4") & "','" & .Item("SPD1") & "','" & .Item("SPD2") & "','" & .Item("SPD3") & "','" & .Item("SPD4") & "','" & .Item("Reorder")
    '                    StQry = StQry & "',N'" & .Item("Station").ToString & "',N'" & .Item("UName").ToString & "','0','0','0','0','1','" & RegKey & "','0','0','0','0','"
    '                    StQry = StQry & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','" & .Item("PkSale4") & "','" & .Item("PackingSize") & "',N'" & .Item("PkUName").ToString & "')"

    '                    'Dim S_ As String = ",FPkSale1 = '" & .Item("PkSale1") & "',FPkSale2 = '" & .Item("PkSale2") & "',FPkSale3 = '" & .Item("PkSale3") & "',FPkSale4 = '" & .Item("PkSale4") & "',PackSize = '" & .Item("PackingSize") & "'"
    '                    Dim S_ As String = ",FPkSale1 = '" & .Item("PkSale1") & "',FPkSale2 = '" & .Item("PkSale2") & "',FPkSale3 = '" & .Item("PkSale3") & "',FPkSale4 = '" & .Item("PkSale4") & "'"
    '                    Dim StUpd As String = "Update TblStock set Qty = Qty + '" & .Item("Qty") & "',Catg=N'" & .Item("Catg").ToString & "',FSPrice1 = '" & .Item("SPrice1") & "',FSPrice2 = '" & .Item("SPrice2") & "',FSPrice3 = '" & .Item("SPrice3")
    '                    StUpd = StUpd & "',FSPrice4 = '" & .Item("SPrice4") & "',DSP1 = '" & .Item("SPD1") & "',DSP2 = '" & .Item("SPD2") & "',DSP3 = '" & .Item("SPD3") & "',DSP4 = '" & .Item("SPD4")
    '                    StUpd = StUpd & "',Reorder = '" & .Item("Reorder") & "',UName= N'" & .Item("UName").ToString & "',PkUName = N'" & .Item("PkUName").ToString & "'" & S_

    '                    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock"
    '                    M_ = M_ & " WHERE Barcode = N'" & BCode & "' AND rKey= '" & RegKey & "' and Store = N'" & .Item("Station").ToString & "') BEGIN "
    '                    M_ = M_ & StQry & " End ELSE "
    '                    M_ = M_ & StUpd & " Where Barcode = N'" & BCode & "' and rKey = '" & RegKey & "' and Store = N'" & .Item("Station").ToString & "';"

    '                    Dim StUpd_Lite As String = "Update TblStock set Qty = Qty + '" & .Item("Qty") & "',Catg='" & .Item("Catg").ToString & "',FSPrice1 = '" & .Item("SPrice1") & "',FSPrice2 = '" & .Item("SPrice2") & "',FSPrice3 = '" & .Item("SPrice3")
    '                    StUpd_Lite = StUpd_Lite & "',FSPrice4 = '" & .Item("SPrice4") & "',DSP1 = '" & .Item("SPD1") & "',DSP2 = '" & .Item("SPD2") & "',DSP3 = '" & .Item("SPD3") & "',DSP4 = '" & .Item("SPD4")
    '                    StUpd_Lite = StUpd_Lite & "',Reorder = '" & .Item("Reorder") & "',UName= '" & .Item("UName").ToString & "'," & u_cur_Price & ",PkUName = '" & .Item("PkUName").ToString & "'"
    '                    StUpd_Lite = StUpd_Lite & ",FPkSale1 = '" & .Item("PkSale1") & "',FPkSale2 = '" & .Item("PkSale2") & "',FPkSale3 = '" & .Item("PkSale3") & "',FPkSale4 = '" & .Item("PkSale4") & "'"
    '                    'StUpd_Lite = StUpd_Lite & ",FPkSale1 = '" & .Item("PkSale1") & "',FPkSale2 = '" & .Item("PkSale2") & "',FPkSale3 = '" & .Item("PkSale3") & "',FPkSale4 = '" & .Item("PkSale4") & "',PackSize = '" & .Item("PackingSize") & "'"

    '                    Dim StQry_Syn As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,FSPrice1,FSPrice2,FSPrice3,FSPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,SPrice1,SPrice2,SPrice3,SPrice4,CrStd,"
    '                    StQry_Syn = StQry_Syn & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,D1,D2,D3,D4,Price,FPrice,PkUName,SrtSName) values ('"
    '                    StQry_Syn = StQry_Syn & BCode & "','" & .Item("StockName").ToString & "','" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("SPrice1") & "','"
    '                    StQry_Syn = StQry_Syn & .Item("SPrice2") & "','" & .Item("SPrice3") & "','" & .Item("SPrice4") & "','" & .Item("SPD1") & "','" & .Item("SPD2") & "','" & .Item("SPD3") & "','" & .Item("SPD4") & "','" & .Item("Reorder")
    '                    StQry_Syn = StQry_Syn & "','" & .Item("Station").ToString & "','" & .Item("UName").ToString & "','0','0','0','0','1','0','0','0','0','"
    '                    StQry_Syn = StQry_Syn & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','" & .Item("PkSale4") & "','" & .Item("PackingSize") & "','0','0','0','0'," & P_cur_Price
    '                    StQry_Syn = StQry_Syn & ",'" & .Item("PkUName").ToString & "','" & MMWords(.Item("StockName").ToString) & "');"
    '                    ' StQry_Syn = StQry_Syn & " Where Not EXISTS(SELECT 1 FROM TblStock  WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & .Item("Station").ToString & "') and CrStd = '1');"

    '                    StUpdSqLiteOth = StUpdSqLiteOth & StQry_Syn
    '                    StUpdSqLiteOth = StUpdSqLiteOth & "¢" & StUpd_Lite & " WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & .Item("Station").ToString & "') and CrStd = '1';" & "¢" & BCode & "¢" & .Item("Station").ToString & "¢"
    '                    If GetID_to_String_off("Select Barcode From TblStock  WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & .Item("Station").ToString & "') and CrStd = '1'") = "" Then
    '                        SqLite_Sq = SqLite_Sq & StQry_Syn
    '                    Else
    '                        SqLite_Sq = SqLite_Sq & StUpd_Lite & " WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & .Item("Station").ToString & "') and CrStd = '1';"
    '                    End If
    '                End If

    '                Dim PPQty As Double = .Item("Qty")
    '                Dim CrStkQty As Double = GetString_to_Double("Select Top(1) Qty From TblStock Where rKey = '" & RegKey & "' and Barcode = N'" & BCode & "' and Store = N'" & .Item("Station").ToString & "'")
    '                If CrStkQty < 0 Then
    '                    PPQty = .Item("Qty") + CrStkQty
    '                End If

    '                If SelectedCurrency = "" Then
    '                    M_ = M_ & "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,AVrID,UName,Remark,SID,FPrice,CrAID,CrRate,RQty,RQtyRcd,RDateRcd," &
    '                        "CashType,rKey,Ch_sup) values ('"
    '                    M_ = M_ & LoginDate & "',N'" & VrNo & "',N'" & BCode & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','"
    '                    M_ = M_ & .Item("Qty") & "','" & .Item("BPrice") - .Item("BDis") & "',N'" & .Item("Station").ToString & "','" & VrAID & "',N'"
    '                    M_ = M_ & .Item("UName").ToString & "',N'" & .Item("Remark").ToString & "','" & S_AID & "','0','0','0','0','','',N'" & CashType & "','" & RegKey & "',N'" & ch_sup & "');"
    '                    If PPQty > 0 Then
    '                        M_ = M_ & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
    '                        M_ = M_ & BCode & "','" & PPQty & "','" & .Item("BPrice") - .Item("BDis") & "',N'" & .Item("Station").ToString & "','" & RegKey & "');"
    '                        '.Item("Qty")
    '                        SqLite_Sq = SqLite_Sq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store) values ('"
    '                        SqLite_Sq = SqLite_Sq & BCode & "','" & PPQty & "','" & (.Item("BPrice") - .Item("BDis")) & "','" & .Item("Station").ToString & "');"
    '                        '.Item("Qty")
    '                    End If
    '                Else
    '                    M_ = M_ & "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,AVrID,UName,Remark,SID,FPrice,CrAID,CrRate,RQty,RQtyRcd,RDateRcd," &
    '                        "CashType,rKey,Ch_sup) values ('"
    '                    M_ = M_ & LoginDate & "',N'" & VrNo & "',N'" & BCode & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','"
    '                    M_ = M_ & .Item("Qty") & "','0',N'" & .Item("Station").ToString & "','" & VrAID & "',N'"
    '                    M_ = M_ & .Item("UName").ToString & "',N'" & .Item("Remark").ToString & "','" & S_AID & "','" & .Item("BPrice") - .Item("BDis") & "','" & Currency_AID & "','"
    '                    M_ = M_ & Currency_Rate & "','0','','',N'CASH','" & RegKey & "',N'" & ch_sup & "');"

    '                    If PPQty > 0 Then
    '                        M_ = M_ & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
    '                        M_ = M_ & BCode & "','" & PPQty & "','" & (.Item("BPrice") - .Item("BDis")) * Currency_Rate & "',N'" & .Item("Station").ToString & "','" & RegKey & "');"
    '                        'Item("Qty")
    '                        SqLite_Sq = SqLite_Sq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store) values ('"
    '                        SqLite_Sq = SqLite_Sq & BCode & "','" & PPQty & "','" & (.Item("BPrice") - .Item("BDis")) * Currency_Rate & "','" & .Item("Station").ToString & "');"
    '                    End If
    '                    '.Item("Qty")
    '                End If

    '                Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & .Item("Catg").ToString & "' LIMIT 1")
    '                If StdCatg = "" Then
    '                    CreateTBL_Off("INSERT INTO TblCatg (Catg) values ('" & .Item("Catg").ToString & "');")
    '                End If
    '                Dim StdUnit As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & .Item("UName").ToString & "' and Std <> 'Pk' LIMIT 1")
    '                If StdUnit = "" Then
    '                    CreateTBL_Off("INSERT INTO TblUnit (UName,Std) values ('" & .Item("UName").ToString & "','');")
    '                End If

    '                Dim StdUnitPk As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & .Item("PkUName").ToString & "' and Std = 'Pk' LIMIT 1")
    '                If StdUnitPk = "" Then
    '                    CreateTBL_Off("INSERT INTO TblUnit (UName,Std) values ('" & .Item("PkUName").ToString & "','Pk');")
    '                End If

    '                M_ = M_ & "IF NOT EXISTS (SELECT Top(1) Catg FROM TblCatg"
    '                M_ = M_ & " WHERE Catg = N'" & .Item("Catg").ToString & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblCatg (Catg,rKey) values (N'" & .Item("Catg").ToString & "','" & RegKey & "') End;"

    '                M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit"
    '                M_ = M_ & " WHERE UName = N'" & .Item("UName").ToString & "' AND rKey= '" & RegKey & "' and Std <> 'Pk') BEGIN INSERT INTO TblUnit (UName,rKey,Std) values (N'"
    '                M_ = M_ & .Item("UName").ToString & "','" & RegKey & "','') End;"

    '                M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit"
    '                M_ = M_ & " WHERE UName = N'" & .Item("PkUName").ToString & "' AND rKey= '" & RegKey & "' and Std = 'Pk') BEGIN INSERT INTO TblUnit (UName,rKey,Std) values (N'"
    '                M_ = M_ & .Item("PkUName").ToString & "','" & RegKey & "','Pk') End;"
    '            End With
    '        Next

    '        Dim Abt As String = "ကုန်ဝယ်အတွက် ပေးငွေ"
    '        Dim FroNiti As String = " Ks"
    '        If SelectedCurrency = "" Then
    '            M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Edit_Std,InOutType,Store,CashType,rKey,sTime) values ('"
    '            M_ = M_ & LoginDate & "',N'" & VrNo & "','0','" & Out_Amt & "','0','0','0','0','" & S_AID & "','0',N'" & Abt & "','','0','0','1','1',N'" & LoginStore & "',N'" & CashType & "','" & RegKey & "','" & STime & "');"
    '            M_ = M_ & InOut_Qry(0, Out_Amt, "ကုန်ဝယ် vrno. " & VrNo, "by ks", CashType, VrNo, STime)
    '        Else
    '            M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Edit_Std,InOutType,Store,CashType,rKey,sTime) values ('"
    '            M_ = M_ & LoginDate & "',N'" & VrNo & "','0','0','0','" & Out_Amt & "','0','0','" & S_AID & "','0',N'" & Abt & "','','" & Currency_AID & "','" & Currency_Rate & "','1','1',N'" & LoginStore & "',N'CASH','" & RegKey & "','" & STime & "');"
    '            M_ = M_ & InOut_Qry(0, Out_Amt * Currency_Rate, "ကုန်ဝယ် vrno. " & VrNo, "by " & SelectedCurrency, "CASH", VrNo, STime)
    '            FroNiti = " " & SelectedCurrency
    '        End If

    '        'If c_PurcCrd = 1 And S_AID > 0 Then M_ = M_ & InsNoti("ကုန်သွင်းသူထံမှအကြွေးယူ", "ကုန်သွင်းသူအမည် " & SpName & ", Credit Amount. " & Tp(SpPayAmt) & FroNiti)
    '        If Intr_Condi = True Then
    '            If isShowLocalQty Then M_ = M_ & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '        End If
    '        If M_ <> "" Then
    '            Dim CompleteStd As Boolean = False
    '            CompleteStd = DoPurchaseProcedure(M_, "")
    '            If CompleteStd Then
    '                If SrvCloud = "c" Then
    '                    If SqLite_Sq <> "" Then CreateTBL_Off(SqLite_Sq)
    '                    'If Intr_Condi = True Then GetStockUpdateApi()
    '                End If
    '                If Prt Then
    '                    AddToVrDGV()
    '                    x_VrIn3inRemarkStr = ""
    '                    Global_Print(P_lbl, P_Dta, P_Vr, x_VrPrtCopy, x_CrPrintPreview, x_PrinterName, x_CrPrintVrSize, P_Vr(0), "")
    '                End If
    '                If Upd_SrtSName <> "" And SrvCloud = "f" Then
    '                    CreateTBL(Upd_SrtSName)
    '                End If
    '                Me.Cursor = Cursors.Arrow
    '                MsgBox("Purchase Complete!")
    '                Dgv.DataSource = Nothing
    '                dt_Src.Rows.Clear()

    '                'If S_AID <> 0 Then
    '                '    Get_Supllier()
    '                'End If
    '                If SrvCloud = "c" And Std_Currency <> "" Then
    '                    Currency_Rate = GetString_to_Double_off("Select  Amt From TblCurrency Order by AID DESC LIMIT 1")
    '                    Currency_AID = GetString_to_ID_off("Select AID From TblCurrency Order by AID DESC LIMIT 1")
    '                End If

    '                LoadCatg()
    '                LoadUnit()
    '                txtClrs_1()
    '                cboUnitPk.Enabled = False
    '                If SrvLogin = False And SrvCloud = "c" Then
    '                    Dim ChkInt As String = ChkLoginUserStd()
    '                    If ChkInt <> "" Then
    '                        MsgBox(ChkInt)
    '                        End
    '                    End If
    '                    'If LoginBalance < 2000 Then
    '                    '    Dim TupMsg As String = "ငွေလက်ကျန်နည်းနေပါသည် Topup ဖြည့်ပေးပါရန် အကြောင်းကြားအပ်ပါသည်။"
    '                    '    MessageBox.Show(TupMsg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    '                    'End If
    '                    'If ChkLoginUserStd() = False Then
    '                    '    MsgBox(LoginUser & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
    '                    '    End
    '                    'End If
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '    End Try

    'End Sub

    Public Sub SaveToPurchase(ByVal S_AID As Integer, ByVal Out_Amt As Double, ByVal CashType As String,
                              ByVal ch_sup As String, ByVal Prt As Boolean, ByVal P_lbl() As String, ByVal P_Dta() As String, ByVal P_Vr() As String)
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim g() As String = GetVrNo()
            Dim VrAID As Integer = ChangeNumber(g(1))
            Dim VrNo As String = g(0)
            P_Vr(3) = VrNo
            Dim SqLite_Sq As String = ""
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()
            For i As Integer = 0 To dt_Src.Rows.Count - 1
                With dt_Src.Rows(i)
                    Dim BCode As String = .Item("Barcode").ToString
                    Dim map As New Dictionary(Of String, String)()
                    map("Barcode") = BCode
                    map("StockName") = .Item("StockName").ToString()
                    map("Catg") = .Item("Catg").ToString()
                    map("Qty") = .Item("Qty")
                    map("SPrice1") = .Item("SPrice1").ToString()
                    map("SPrice2") = .Item("SPrice2").ToString()
                    map("SPrice3") = .Item("SPrice3").ToString()
                    map("SPrice4") = .Item("SPrice4").ToString()
                    map("SPD1") = .Item("SPD1").ToString()
                    map("SPD2") = .Item("SPD2").ToString()
                    map("SPD3") = .Item("SPD3").ToString()
                    map("SPD4") = .Item("SPD4").ToString()
                    map("Reorder") = .Item("Reorder").ToString()
                    map("Station") = .Item("Station").ToString()
                    map("UName") = .Item("UName").ToString()
                    map("PkSale1") = .Item("PkSale1").ToString()
                    map("PkSale2") = .Item("PkSale2").ToString()
                    map("PkSale3") = .Item("PkSale3").ToString()
                    map("PkSale4") = .Item("PkSale4").ToString()
                    map("PackingSize") = .Item("PackingSize").ToString()
                    map("PkUName") = .Item("PkUName").ToString()

                    map("CrStd") = .Item("CrStd").ToString()
                    map("PkUName") = .Item("PkUName").ToString()
                    map("PkUName") = .Item("PkUName").ToString()

                    map("BPrice") = .Item("BPrice").ToString()
                    map("BDis") = .Item("BDis").ToString()
                    map("PkUName") = .Item("PkUName").ToString()
                    map("Remark") = .Item("Remark").ToString()

                    orderListnew.Add(map)

                    Dim P_cur_Price As String = "'" & .Item("BPrice") - .Item("BDis") & "','0'"
                    Dim u_cur_Price As String = "Price = '" & .Item("BPrice") - .Item("BDis") & "',FPrice = '0'"
                    If SelectedCurrency <> "" Then
                        P_cur_Price = "'0','" & .Item("BPrice") - .Item("BDis") & "'"
                        u_cur_Price = "Price = '0',FPrice = '" & .Item("BPrice") - .Item("BDis") & "'"
                    End If

                    If .Item("CrStd") = 0 Then
                        Dim StUpd_Lite As String = "Update TblStock set Qty = Qty + '" & .Item("Qty") & "',Catg='" & .Item("Catg").ToString & "',SPrice1 = '" & .Item("SPrice1") & "',SPrice2 = '" & .Item("SPrice2") & "',SPrice3 = '" & .Item("SPrice3")
                        StUpd_Lite = StUpd_Lite & "',SPrice4 = '" & .Item("SPrice4") & "',DSP1 = '" & .Item("SPD1") & "',DSP2 = '" & .Item("SPD2") & "',DSP3 = '" & .Item("SPD3") & "',DSP4 = '" & .Item("SPD4")
                        StUpd_Lite = StUpd_Lite & "',Reorder = '" & .Item("Reorder") & "',UName= '" & .Item("UName").ToString & "'," & u_cur_Price & ",PkUName = '" & .Item("PkUName").ToString & "'"
                        StUpd_Lite = StUpd_Lite & ",PkSale1 = '" & .Item("PkSale1") & "',PkSale2 = '" & .Item("PkSale2") & "',PkSale3 = '" & .Item("PkSale3") & "',PkSale4 = '" & .Item("PkSale4") & "'"

                        Dim StQry_Syn As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,"
                        StQry_Syn = StQry_Syn & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,D1,D2,D3,D4,Price,FPrice,PkUName,SrtSName) values ('"
                        StQry_Syn = StQry_Syn & BCode & "','" & .Item("StockName").ToString & "','" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("SPrice1") & "','"
                        StQry_Syn = StQry_Syn & .Item("SPrice2") & "','" & .Item("SPrice3") & "','" & .Item("SPrice4") & "','" & .Item("SPD1") & "','" & .Item("SPD2") & "','" & .Item("SPD3") & "','" & .Item("SPD4") & "','" & .Item("Reorder")
                        StQry_Syn = StQry_Syn & "','" & .Item("Station").ToString & "','" & .Item("UName").ToString & "','0','0','0','0','0','"
                        StQry_Syn = StQry_Syn & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','" & .Item("PkSale4") & "','0','0','0','0','" & .Item("PackingSize")
                        StQry_Syn = StQry_Syn & "','0','0','0','0'," & P_cur_Price & ",'" & .Item("PkUName").ToString & "','" & MMWords(.Item("StockName").ToString) & "');"

                        If GetID_to_String_off("Select Barcode From TblStock Where UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & .Item("Station").ToString & "') and CrStd = '0'") = "" Then
                            SqLite_Sq = SqLite_Sq & StQry_Syn
                        Else
                            SqLite_Sq = SqLite_Sq & StUpd_Lite & " WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & .Item("Station").ToString & "') and CrStd = '0';"
                        End If
                    Else
                        Dim StUpd_Lite As String = "Update TblStock set Qty = Qty + '" & .Item("Qty") & "',Catg='" & .Item("Catg").ToString & "',FSPrice1 = '" & .Item("SPrice1") & "',FSPrice2 = '" & .Item("SPrice2") & "',FSPrice3 = '" & .Item("SPrice3")
                        StUpd_Lite = StUpd_Lite & "',FSPrice4 = '" & .Item("SPrice4") & "',DSP1 = '" & .Item("SPD1") & "',DSP2 = '" & .Item("SPD2") & "',DSP3 = '" & .Item("SPD3") & "',DSP4 = '" & .Item("SPD4")
                        StUpd_Lite = StUpd_Lite & "',Reorder = '" & .Item("Reorder") & "',UName= '" & .Item("UName").ToString & "'," & u_cur_Price & ",PkUName = '" & .Item("PkUName").ToString & "'"
                        StUpd_Lite = StUpd_Lite & ",FPkSale1 = '" & .Item("PkSale1") & "',FPkSale2 = '" & .Item("PkSale2") & "',FPkSale3 = '" & .Item("PkSale3") & "',FPkSale4 = '" & .Item("PkSale4") & "'"

                        Dim StQry_Syn As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,FSPrice1,FSPrice2,FSPrice3,FSPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,SPrice1,SPrice2,SPrice3,SPrice4,CrStd,"
                        StQry_Syn = StQry_Syn & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,D1,D2,D3,D4,Price,FPrice,PkUName,SrtSName) values ('"
                        StQry_Syn = StQry_Syn & BCode & "','" & .Item("StockName").ToString & "','" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("SPrice1") & "','"
                        StQry_Syn = StQry_Syn & .Item("SPrice2") & "','" & .Item("SPrice3") & "','" & .Item("SPrice4") & "','" & .Item("SPD1") & "','" & .Item("SPD2") & "','" & .Item("SPD3") & "','" & .Item("SPD4") & "','" & .Item("Reorder")
                        StQry_Syn = StQry_Syn & "','" & .Item("Station").ToString & "','" & .Item("UName").ToString & "','0','0','0','0','1','0','0','0','0','"
                        StQry_Syn = StQry_Syn & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','" & .Item("PkSale4") & "','" & .Item("PackingSize") & "','0','0','0','0'," & P_cur_Price
                        StQry_Syn = StQry_Syn & ",'" & .Item("PkUName").ToString & "','" & MMWords(.Item("StockName").ToString) & "');"

                        If GetID_to_String_off("Select Barcode From TblStock  WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & .Item("Station").ToString & "') and CrStd = '1'") = "" Then
                            SqLite_Sq = SqLite_Sq & StQry_Syn
                        Else
                            SqLite_Sq = SqLite_Sq & StUpd_Lite & " WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & .Item("Station").ToString & "') and CrStd = '1';"
                        End If
                    End If

                    Dim PPQty As Double = .Item("Qty")
                    'Dim CrStkQty As Double = GetString_to_Double("Select Top(1) Qty From TblStock Where rKey = '" & RegKey & "' and Barcode = N'" & BCode & "' and Store = N'" & .Item("Station").ToString & "'")
                    'If CrStkQty < 0 Then
                    '    PPQty = .Item("Qty") + CrStkQty
                    'End If
                    If SelectedCurrency = "" Then
                        If PPQty > 0 Then
                            SqLite_Sq = SqLite_Sq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store) values ('"
                            SqLite_Sq = SqLite_Sq & BCode & "','" & PPQty & "','" & (.Item("BPrice") - .Item("BDis")) & "','" & .Item("Station").ToString & "');"
                        End If
                    Else
                        If PPQty > 0 Then
                            SqLite_Sq = SqLite_Sq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store) values ('"
                            SqLite_Sq = SqLite_Sq & BCode & "','" & PPQty & "','" & (.Item("BPrice") - .Item("BDis")) * Currency_Rate & "','" & .Item("Station").ToString & "');"
                        End If
                    End If

                    Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & .Item("Catg").ToString & "' LIMIT 1")
                    If StdCatg = "" Then
                        CreateTBL_Off("INSERT INTO TblCatg (Catg) values ('" & .Item("Catg").ToString & "');")
                    End If
                    Dim StdUnit As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & .Item("UName").ToString & "' and Std <> 'Pk' LIMIT 1")
                    If StdUnit = "" Then
                        CreateTBL_Off("INSERT INTO TblUnit (UName,Std) values ('" & .Item("UName").ToString & "','');")
                    End If

                    Dim StdUnitPk As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & .Item("PkUName").ToString & "' and Std = 'Pk' LIMIT 1")
                    If StdUnitPk = "" Then
                        CreateTBL_Off("INSERT INTO TblUnit (UName,Std) values ('" & .Item("PkUName").ToString & "','Pk');")
                    End If
                End With
            Next
            jsonObjectnew("SelectedCurrency") = SelectedCurrency
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
            jsonObjectnew("CashType") = CashType
            jsonObjectnew("LoginUser") = RegAcNo
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("Out_Amt") = Out_Amt
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("VrAID") = VrAID
            jsonObjectnew("CustID") = S_AID
            jsonObjectnew("ch_sup") = ch_sup
            jsonObjectnew("Currency_AID") = Currency_AID
            jsonObjectnew("Currency_Rate") = Currency_Rate
            jsonObjectnew("LoginCounter") = LoginCounter
            jsonObjectnew("Ctr_Section_AID") = Ctr_Section_AID

            Dim P_lbllist As New List(Of Dictionary(Of String, String))()
            Dim P_Dtalist As New List(Of Dictionary(Of String, String))()
            Dim P_Vrlist As New List(Of Dictionary(Of String, String))()
            For Each lbl As String In P_lbl
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_lbllist.Add(dict)
            Next
            For Each lbl As String In P_Dta
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_Dtalist.Add(dict)
            Next
            For Each lbl As String In P_Vr
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_Vrlist.Add(dict)
            Next
            jsonObjectnew("P_lbllist") = JArray.FromObject(P_lbllist)
            jsonObjectnew("P_Dtalist") = JArray.FromObject(P_Dtalist)
            jsonObjectnew("P_Vrlist") = JArray.FromObject(P_Vrlist)

            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Me.Cursor = Cursors.WaitCursor

            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/SaveToPurchase", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    'If SrvCloud = "c" Then
                    If SqLite_Sq <> "" Then CreateTBL_Off(SqLite_Sq)
                    'End If
                    If Prt Then
                        AddToVrDGV()
                        x_VrIn3inRemarkStr = ""
                        Global_Print(P_lbl, P_Dta, P_Vr, x_VrPrtCopy, x_CrPrintPreview, x_PrinterName, x_CrPrintVrSize, P_Vr(0), "")
                    End If
                    'If Upd_SrtSName <> "" And SrvCloud = "f" Then
                    '    CreateTBL(Upd_SrtSName)
                    'End If
                    Me.Cursor = Cursors.Arrow
                    MsgBox("Purchase Complete!")
                    Dgv.DataSource = Nothing
                    dt_Src.Rows.Clear()

                    'If S_AID <> 0 Then
                    '    Get_Supllier()
                    'End If
                    If Std_Currency <> "" Then
                        Currency_Rate = GetString_to_Double_off("Select  Amt From TblCurrency Order by AID DESC LIMIT 1")
                        Currency_AID = GetString_to_ID_off("Select AID From TblCurrency Order by AID DESC LIMIT 1")
                    End If

                    LoadCatg()
                    LoadUnit()
                    txtClrs_1()
                    cboUnitPk.Enabled = False
                    If SrvLogin = False Then
                        Dim ChkInt As String = ChkLoginUserStd()
                        If ChkInt <> "" Then
                            MsgBox(ChkInt)
                            End
                        End If
                        'If LoginBalance < 2000 Then
                        '    Dim TupMsg As String = "ငွေလက်ကျန်နည်းနေပါသည် Topup ဖြည့်ပေးပါရန် အကြောင်းကြားအပ်ပါသည်။"
                        '    MessageBox.Show(TupMsg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        'End If
                        'If ChkLoginUserStd() = False Then
                        '    MsgBox(LoginUser & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
                        '    End
                        'End If
                    End If
                Else
                    MsgBox(responseDictnew("message"))
                End If
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Sub AddToVrDGV()
        Prt_Vr_DGV_2.Rows.Clear()
        For j = 0 To Dgv.RowCount - 2
            With Dgv.Rows(j)
                Prt_Vr_DGV_2.Rows.Add()
                Prt_Vr_DGV_2.Rows(j).Cells(0).Value = .Cells(0).Value
                Prt_Vr_DGV_2.Rows(j).Cells(1).Value = .Cells(2).Value
                Prt_Vr_DGV_2.Rows(j).Cells(2).Value = .Cells(3).Value '& " " &
                Prt_Vr_DGV_2.Rows(j).Cells(3).Value = Tp(.Cells(4).Value)
                Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tp(.Cells(8).Value)
                Prt_Vr_DGV_2.Rows(j).Cells(5).Value = Tp(.Cells(6).Value) 'Dis Adding
                Prt_Vr_DGV_2.Rows(j).Cells(6).Value = "" ' unit .Cells(4).Value.ToString

                'Dim Pk As Double = ChangeNumber(.Cells(10).Value)
                'If Pk > 0 Then
                '    Prt_Vr_DGV_2.Rows(j).Cells(6).Value = .Cells(11).Value.ToString
                'Else
                Prt_Vr_DGV_2.Rows(j).Cells(6).Value = .Cells(9).Value.ToString
                'End If
                '.Columns(0).DataPropertyName = "No"
                '.Columns(1).DataPropertyName = "Barcode"
                '.Columns(2).DataPropertyName = "StockName"
                '.Columns(3).DataPropertyName = "Qty"
                '.Columns(4).DataPropertyName = "BPrice"
                '.Columns(5).DataPropertyName = "Total"
                '.Columns(6).DataPropertyName = "SPD1"
                '.Columns(7).DataPropertyName = "SPrice1"
                '.Columns(8).DataPropertyName = "Total"
            End With
        Next
    End Sub
    Private Sub txtClrs_1()
        lbl_Total.Text = ""
        UC_POut2.lbl_SubTotal.Text = "0"
        CustID = ""
        CustName = ""
        lbl_CustomerName.Text = ""
        Btn_New.BackgroundImage = My.Resources.add_customer
        lbl_TotalQty.Text = "0"
    End Sub
    Public Sub Cal_Total()
        Dim Total_ As Double = 0
        Dim s_total As Double = 0
        Dim Dis_ As Double = 0
        Dim Qty As Double = 0
        For i As Integer = 0 To Dgv.Rows.Count - 1
            Qty += Dgv.Rows(i).Cells(3).Value
            Total_ += Dgv.Rows(i).Cells(3).Value * Dgv.Rows(i).Cells(4).Value
            Dis_ += Dgv.Rows(i).Cells(6).Value
            If i < Dgv.Rows.Count - 1 Then Dgv.Rows(i).Cells(0).Value = i + 1
        Next
        lbl_Total.Text = Tp(Total_ - Dis_)
        lbl_TotalQty.Text = Qty
        UC_POut2.lbl_SubTotal.Text = Tp(Total_ - Dis_)

        FrmPurchaseDiscount.lblSubTotal.Text = Tp(Total_) '+ Dis_)
        FrmPurchaseDiscount.txtDiscount.Text = Tp(Dis_)

        FrmPurchaseSupplier2.txtSubTotal.Text = Tp(Total_) '+ Dis_)
        FrmPurchaseSupplier2.txtDiscount.Text = Tp(Dis_)
    End Sub
#Region "Text Over lay"

    'Sell Price Color Over Lay
    Private Sub txtSPrice1_TextChanged(sender As Object, e As EventArgs) Handles txtSPrice1.TextChanged
        If (txtSPrice1.Text = "လက်လီ") Then
            txtSPrice1.ForeColor = Color.Silver
            txtSPrice1.Font = Ft12_I
        Else
            txtSPrice1.ForeColor = Color.Black
            txtSPrice1.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPrice1_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPrice1.MouseDown
        If txtSPrice1.Text = "လက်လီ" Then
            txtSPrice1.Text = "0"
        End If
    End Sub
    Private Sub txtSPrice1_GotFocus(sender As Object, e As EventArgs) Handles txtSPrice1.GotFocus
        If txtSPrice1.Text = "လက်လီ" Then
            txtSPrice1.Text = "0"
        End If
    End Sub
    Private Sub txtSPrice2_TextChanged(sender As Object, e As EventArgs) Handles txtSPrice2.TextChanged
        If (txtSPrice2.Text = "လက်ကား ၁") Then
            txtSPrice2.ForeColor = Color.Silver
            txtSPrice2.Font = Ft12_I
        Else
            txtSPrice2.ForeColor = Color.Black
            txtSPrice2.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPrice2_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPrice2.MouseDown
        If txtSPrice2.Text = "လက်ကား ၁" Then
            txtSPrice2.Text = "0"
        End If
    End Sub
    Private Sub txtSPrice2_GotFocus(sender As Object, e As EventArgs) Handles txtSPrice2.GotFocus
        If txtSPrice2.Text = "လက်ကား ၁" Then
            txtSPrice2.Text = "0"
        End If
    End Sub

    Private Sub txtSPrice3_TextChanged(sender As Object, e As EventArgs) Handles txtSPrice3.TextChanged
        If (txtSPrice3.Text = "လက်ကား ၂") Then
            txtSPrice3.ForeColor = Color.Silver
            txtSPrice3.Font = Ft12_I
        Else
            txtSPrice3.ForeColor = Color.Black
            txtSPrice3.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPrice3_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPrice3.MouseDown
        If txtSPrice3.Text = "လက်ကား ၂" Then
            txtSPrice3.Text = "0"
        End If
    End Sub
    Private Sub txtSPrice3_GotFocus(sender As Object, e As EventArgs) Handles txtSPrice3.GotFocus
        If txtSPrice3.Text = "လက်ကား ၂" Then
            txtSPrice3.Text = "0"
        End If
    End Sub

    Private Sub txtSPrice4_TextChanged(sender As Object, e As EventArgs) Handles txtSPrice4.TextChanged
        If (txtSPrice4.Text = "လက်ကား ၃") Then
            txtSPrice4.ForeColor = Color.Silver
            txtSPrice4.Font = Ft12_I
        Else
            txtSPrice4.ForeColor = Color.Black
            txtSPrice4.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPrice4_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPrice4.MouseDown
        If txtSPrice4.Text = "လက်ကား ၃" Then
            txtSPrice4.Text = "0"
        End If
    End Sub
    Private Sub txtSPrice4_GotFocus(sender As Object, e As EventArgs) Handles txtSPrice4.GotFocus
        If txtSPrice4.Text = "လက်ကား ၃" Then
            txtSPrice4.Text = "0"
        End If
    End Sub

    'Packing
    Private Sub txtSPkPrice1_TextChanged(sender As Object, e As EventArgs) Handles txtSPkPrice1.TextChanged
        If (txtSPkPrice1.Text = "လက်လီ") Then
            txtSPkPrice1.ForeColor = Color.Silver
            txtSPkPrice1.Font = Ft12_I
        Else
            txtSPkPrice1.ForeColor = Color.Black
            txtSPkPrice1.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPkPrice1_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPkPrice1.MouseDown
        If txtSPkPrice1.Text = "လက်လီ" Then
            txtSPkPrice1.Text = "0"
        End If
    End Sub
    Private Sub txtSPkPrice1_GotFocus(sender As Object, e As EventArgs) Handles txtSPkPrice1.GotFocus
        If txtSPkPrice1.Text = "လက်လီ" Then
            txtSPkPrice1.Text = "0"
        End If
    End Sub


    Private Sub txtSPkPrice2_TextChanged(sender As Object, e As EventArgs) Handles txtSPkPrice2.TextChanged
        If (txtSPkPrice2.Text = "လက်ကား ၁") Then
            txtSPkPrice2.ForeColor = Color.Silver
            txtSPkPrice2.Font = Ft12_I
        Else
            txtSPkPrice2.ForeColor = Color.Black
            txtSPkPrice2.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPkPrice2_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPkPrice2.MouseDown
        If txtSPkPrice2.Text = "လက်ကား ၁" Then
            txtSPkPrice2.Text = "0"
        End If
    End Sub
    Private Sub txtSPkPrice2_GotFocus(sender As Object, e As EventArgs) Handles txtSPkPrice2.GotFocus
        If txtSPkPrice2.Text = "လက်ကား ၁" Then
            txtSPkPrice2.Text = "0"
        End If
    End Sub

    Private Sub txtSPkPrice3_TextChanged(sender As Object, e As EventArgs) Handles txtSPkPrice3.TextChanged
        If (txtSPkPrice3.Text = "လက်ကား ၂") Then
            txtSPkPrice3.ForeColor = Color.Silver
            txtSPkPrice3.Font = Ft12_I
        Else
            txtSPkPrice3.ForeColor = Color.Black
            txtSPkPrice3.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPkPrice3_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPkPrice3.MouseDown
        If txtSPkPrice3.Text = "လက်ကား ၂" Then
            txtSPkPrice3.Text = "0"
        End If
    End Sub
    Private Sub txtSPkPrice3_GotFocus(sender As Object, e As EventArgs) Handles txtSPkPrice3.GotFocus
        If txtSPkPrice3.Text = "လက်ကား ၂" Then
            txtSPkPrice3.Text = "0"
        End If
    End Sub

    Private Sub txtSPkPrice4_TextChanged(sender As Object, e As EventArgs) Handles txtSPkPrice4.TextChanged
        If (txtSPkPrice4.Text = "လက်ကား ၃") Then
            txtSPkPrice4.ForeColor = Color.Silver
            txtSPkPrice4.Font = Ft12_I
        Else
            txtSPkPrice4.ForeColor = Color.Black
            txtSPkPrice4.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPkPrice4_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPkPrice4.MouseDown
        If txtSPkPrice4.Text = "လက်ကား ၃" Then
            txtSPkPrice4.Text = "0"
        End If
    End Sub
    Private Sub txtSPkPrice4_GotFocus(sender As Object, e As EventArgs) Handles txtSPkPrice4.GotFocus
        If txtSPkPrice4.Text = "လက်ကား ၃" Then
            txtSPkPrice4.Text = "0"
        End If
    End Sub

    Private Sub BtnPacking_Click(sender As Object, e As EventArgs) Handles BtnPacking.Click, lblPaking.Click
        If St_itmPackSize = 1 Then
            If BCodeEnter = False Then
                MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                txtBCode.Focus()
                Exit Sub
            End If
            With FrmPurchasePacking
                txtQty.Enabled = False
                .txtPackQty.Focus()
                .txtPackSize.Text = txtPacking.Text
                .ShowDialog()
                cboUnitPk.Enabled = True
                txtPacking.Text = .txtPackSize.Text
                txtQty.Text = .txtQty.Text
                cboUnitII.Focus()
            End With
        End If
    End Sub
    Private Sub btnFresh_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles btnFresh.LinkClicked
        'GetStockUpdateApi()
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        Me.Cursor = Cursors.WaitCursor
        Try
            'Dim ds As New DataSet
            'ds = New DataSet()
            'Dim da As SqlDataAdapter
            'da = New SqlDataAdapter("Select UName From TblUnit Where Std <> 'Pk' and rKey = '" & RegKey & "'", conn)
            'da.Fill(ds, "A")

            Dim dt_c As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Purchase/GetUnitDataInPurchase", jsonToSend)
            If api.Success Then
                dt_c = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt_c = Nothing
            End If

            Dim R As DataRow = dt_c.NewRow
            R("UName") = ""
            dt_c.Rows.InsertAt(R, 0)
            FillCopy_SqLite_Dt("Delete From TblUnit Where Std <> 'Pk'", "TblUnit", dt_c)
            cboUnitII.DataSource = dt_c
            cboUnitII.DisplayMember = "UName"
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("er. " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
        'Me.Cursor = Cursors.WaitCursor
        'Dim Qry_Unit As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getUnit_v58/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        'FillCopy_SqLite_JsonAsp("TblUnit", Qry_Unit)
        'LoadUnit()
        'Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click
        Me.Cursor = Cursors.WaitCursor
        Try
            'Dim ds As New DataSet
            'ds = New DataSet()
            'Dim da As SqlDataAdapter
            'da = New SqlDataAdapter("Select Catg From TblCatg Where rKey = '" & RegKey & "'", conn)
            'da.Fill(ds, "A")

            Dim dt_c As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Purchase/GetCatgDataInPurchase", jsonToSend)
            If api.Success Then
                dt_c = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt_c = Nothing
            End If

            Dim R As DataRow = dt_c.NewRow
            R("Catg") = ""
            dt_c.Rows.InsertAt(R, 0)
            FillCopy_SqLite_Dt("Delete From TblCatg", "TblCatg", dt_c)
            CboItCatgII.DataSource = dt_c
            CboItCatgII.DisplayMember = "Catg"
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("er. " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
        'Me.Cursor = Cursors.WaitCursor
        'Dim Qry_Catg As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCatg/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        'FillCopy_SqLite_JsonAsp("TblCatg", Qry_Catg)
        'LoadCatg()
        'Me.Cursor = Cursors.Arrow
    End Sub

#End Region
    Private Function CkDownToSqLite() As String
        Try
            Dim pName As String = "Download_stock_for_own"
            Dim psList() As Process
            psList = Process.GetProcesses()
            For Each p As Process In psList
                If (pName = p.ProcessName) Then
                    Return "Cloud မှ Data များ Local Database အတွင်း Download လုပ်နေသောကြောင့် ခဏစောင့်ပေးပါ။"
                End If
            Next p
        Catch ex As Exception
            Return ""
        End Try
        Return ""
        ' MsgBox("Barcode အား Register ထည့်သွင်းထားခြင်းမရှိပါ သို့မဟုတ် Refesh ကိုနိပ်ပါ!")
    End Function

    Private Sub BtnNew_Click(sender As Object, e As EventArgs) Handles BtnNew.Click
        Btn_New.BackgroundImage = My.Resources.add_customer
        CustID = ""
        lbl_CustomerName.Text = ""
        CustName = ""
        FrmSupplierList.ShowDialog()
        If CustID <> "" Then
            lbl_CustomerName.Text = CustName
            Btn_New.BackgroundImage = My.Resources.added_customer
        End If
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles lblPakingPk.Click
        Me.Cursor = Cursors.WaitCursor
        Try
            'Dim ds As New DataSet
            'ds = New DataSet()
            'Dim da As SqlDataAdapter
            'da = New SqlDataAdapter("Select UName From TblUnit Where Std = 'Pk' and rKey = '" & RegKey & "'", conn)
            'da.Fill(ds, "A")

            Dim dt_c As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Purchase/GetUnitDataInPurchase", jsonToSend)
            If api.Success Then
                dt_c = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt_c = Nothing
            End If

            Dim R As DataRow = dt_c.NewRow
            R("UName") = ""
            dt_c.Rows.InsertAt(R, 0)
            FillCopy_SqLite_Dt("Delete From TblUnit Where Std = 'Pk'", "TblUnit", dt_c)
            cboUnitPk.DataSource = dt_c
            cboUnitPk.DisplayMember = "UName"
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("er. " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow

    End Sub
End Class

