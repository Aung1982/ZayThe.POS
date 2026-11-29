Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.IO.Ports
Imports Newtonsoft.Json.Linq
Imports Seagull.BarTender.Print
Public Class UCSale
    Public Shared dt_Src As DataTable = New DataTable()
    Dim UC_ShopClose As UCCloseShop = New UCCloseShop
    Dim UC_Shop As UCShop = New UCShop
    Public Shared U As UCSale
    Public Shared SDgv As DataGridView
    Dim StockCur_Std As Integer
    Public Shared tx_Total, lbl_TotalQty, lbl_CustomerName As Label
    Public Shared Cbo_SType As ComboBox
    Public Shared Btn_New As Button
    Private _toolTip As New ToolTip()
    Dim DgvEdit As Boolean
    Public Shared DoOther As Boolean
    Public Shared DoDisEnter As Boolean
    Dim NotiFOC As String
    Dim NotiSalePEdit As String
    Dim NotiReorder As String
    Dim NotiQty As String
    Dim SearchType As Boolean
    Public Shared CustID, CustName As String
    Private isMouseClick As Boolean = False
    Public Shared AddCtrlStd As Boolean
    Private Sub MainClrs()
        txtBarCode.Text = ""
        txtQty.Text = "1"
        txtPrice.Text = "0"
        txtItDiscount.Text = "0"
        txtBcodeEnt.Text = ""
        txtPackSize.Text = ""
        txtPerPrice.Text = ""
        txtBarCode.Focus()
    End Sub
    Private Sub LoadSP()
        Cbo_SType.Items.Clear()
        Select Case St_NumSalePrice
            Case 1
                Cbo_SType.Items.Add("လက်လီ")
                Cbo_SType.Items.Add("လက်ဆောင်")
            Case 2
                Cbo_SType.Items.Add("လက်လီ")
                Cbo_SType.Items.Add("လက်ကား ၁")
                Cbo_SType.Items.Add("လက်ဆောင်")
            Case 3
                Cbo_SType.Items.Add("လက်လီ")
                Cbo_SType.Items.Add("လက်ကား ၁")
                Cbo_SType.Items.Add("လက်ကား ၂")
                Cbo_SType.Items.Add("လက်ဆောင်")
            Case 4
                Cbo_SType.Items.Add("လက်လီ")
                Cbo_SType.Items.Add("လက်ကား ၁")
                Cbo_SType.Items.Add("လက်ကား ၂")
                Cbo_SType.Items.Add("လက်ကား ၃")
                Cbo_SType.Items.Add("လက်ဆောင်")
            Case Else
                Cbo_SType.Items.Add("လက်လီ")
                Cbo_SType.Items.Add("လက်ဆောင်")
        End Select
    End Sub

    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(txtBarCode, "F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft),Esc (ဘောက်ချာကြိုထုတ်).")
        _toolTip.SetToolTip(txtItDiscount, "Discount % or amount, rate.")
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
        FrmSetBankAcc.cboBankAcc.DataSource = ds.Tables("A")
        FrmSetBankAcc.cboBankAcc.DisplayMember = "AccNo"

        FrmSaleCustomer2.cboBankAcc.DataSource = ds.Tables("A")
        FrmSaleCustomer2.cboBankAcc.DisplayMember = "AccNo"
    End Sub
    Private Sub LoadSrvUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select UName From TblUnit Where Std <> 'Pk' and UName != '' and UName IS NOT NULL", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select DISTINCT UName From TblStock Where UName != '' and UName IS NOT NULL and Store = '" & LoginStore & "'", con_off)
            da.Fill(ds, "A")
        'End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmAddServices.cboUnit.DataSource = ds.Tables("A")
        FrmAddServices.cboUnit.DisplayMember = "UName"
    End Sub
    Private Sub LoadSrvName()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select SName From TblServices Group By SName", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select SName From TblServices Group By SName", con_off)
            da.Fill(ds, "A")
        'End If
        Dim R As DataRow = ds.Tables("A").NewRow
        R("SName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmAddServices.CboName.DataSource = ds.Tables("A")
        FrmAddServices.CboName.DisplayMember = "SName"
        LoadSrvUnit()
    End Sub
    Private Sub UCSale_Load(sender As Object, e As EventArgs) Handles Me.Load
        'LoadSaleSetting()
        'Cbo_SType.SelectedIndex = 0
        'AddHandler SDgv.CellEndEdit, AddressOf SaleDgv_CellEndEdit

        With SaleDgv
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

    Public Sub CtrlAdd()
        Cbo_SType = Me.cboSlaeType
        tx_Total = Me.txtTotal
        lbl_CustomerName = Me.lblCustomerName
        Btn_New = Me.BtnNew
        lbl_TotalQty = Me.lblTotalQty

        ' DataGridView reference
        SDgv = Me.SaleDgv
        If SDgv Is Nothing Then Exit Sub   ' 🔒 safety

        ' 🔥 duplicate handler မဖြစ်အောင် reset
        RemoveHandler SDgv.EditingControlShowing, AddressOf DataGridView1_EditingControlShowing

        ' 🔥 single handler attach
        AddHandler SDgv.EditingControlShowing,
        AddressOf DataGridView1_EditingControlShowing

    End Sub
    Public Sub CtrlRemove()
        If SDgv Is Nothing Then Exit Sub
        RemoveHandler SDgv.EditingControlShowing,
        AddressOf DataGridView1_EditingControlShowing
    End Sub
    Public Function LoadSaleSetting() As Boolean
        Try
            CtrlAdd()
            CustName = ""
            CustID = ""
            lbl_CustomerName.Text = ""
            'If SrvCloud = "f" Then
            '    If ps_Sale = 0 Then
            '        txtBarCode.Enabled = False
            '        MsgBox("Not Allowed!")
            '    Else
            '        txtBarCode.Enabled = True
            '    End If
            'Else
            If Intr_Condi = True Then
                    If ps_Sale = 0 Then
                        txtBarCode.Enabled = False
                        MsgBox("Not Allowed!")
                    Else
                        'GetStockUpdateApi()
                        txtBarCode.Enabled = True
                    End If
                End If
            'End If
            LoadQtyChk()
            If ps_edSale = 1 Then
                chkEditPrice.Enabled = True
                txtPrice.Enabled = True
            Else
                chkEditPrice.Enabled = False
                txtPrice.Enabled = False
                chkEditPrice.Checked = False
            End If
            SearchType = True
            PictureBox2.BackgroundImage = My.Resources.bcode
            lblSearchSign.Text = "Barcode"

            LoadSrvName() 'Net
            If St_BankCash = 1 Then LoadBankAcc() 'Net

            Dim screenWidth As Integer = Screen.PrimaryScreen.Bounds.Width
            Dim screenHeight As Integer = Screen.PrimaryScreen.Bounds.Height
            Dim AddValues As Integer = screenWidth - 1280
            Dim DisDefLoc As Integer = 0
            If St_SaleInDis = 0 Then
                chkDisPer.Visible = False
                lblDisPer.Visible = False
                txtItDiscount.Visible = False
                cboSlaeType.Location = New Point(623 + 168 + AddValues, 106)
                txtQty.Location = New Point(553 + 168 + AddValues, 106)
                chkQty.Location = New Point(501 + 168 + AddValues, 127)
                lblQty.Location = New Point(472 + 168 + AddValues, 102)
                DisDefLoc = 168
                RadByOne.Location = New Point(344 + 168 + AddValues, 100)
                RadByPack.Location = New Point(344 + 168 + AddValues, 126)
                SaleDgv.Columns(6).Visible = False
            Else
                chkDisPer.Visible = True
                lblDisPer.Visible = True
                txtItDiscount.Visible = True
                cboSlaeType.Location = New Point(623 + AddValues, 106)
                txtQty.Location = New Point(553 + AddValues, 106)
                chkQty.Location = New Point(501 + AddValues, 127)
                lblQty.Location = New Point(472 + AddValues, 102)

                RadByOne.Location = New Point(344 + AddValues, 100)
                RadByPack.Location = New Point(344 + AddValues, 126)
                SaleDgv.Columns(6).Visible = True
            End If
            DoOther = False
            DgvEdit = False
            DoDisEnter = False
            If St_itmPackSize = 0 Then
                RadByOne.Checked = True
                RadByOne.Visible = False
                RadByPack.Visible = False
                txtBarCode.Width = 343 + AddValues + DisDefLoc
            Else
                RadByOne.Visible = True
                RadByPack.Visible = True
                txtBarCode.Width = 246 + AddValues + DisDefLoc
            End If
            UCSaleOut.U.lblExRate.Text = (Currency_Rate) & " Ks"
            ToolTpLoad()

            LoadSP()
            If dt_Src.Columns.Count = 0 Then
                dt_Src.Columns.AddRange(New DataColumn() {
              New DataColumn("No", GetType(Integer)),
              New DataColumn("StockName", GetType(String)),
              New DataColumn("Qty", GetType(Double)),
              New DataColumn("BCode", GetType(String)),
               New DataColumn("Catg", GetType(String)),
                New DataColumn("Discount", GetType(Double)),
                 New DataColumn("Price", GetType(Double)),
                  New DataColumn("Store", GetType(String)),
                   New DataColumn("SaleType", GetType(String)),
                     New DataColumn("UName", GetType(String)),
                      New DataColumn("Services", GetType(String)),
                        New DataColumn("CrStd", GetType(String)),
                 New DataColumn("pSize", GetType(Double)),
                New DataColumn("DpyQty", GetType(Double)),
                 New DataColumn("Total", GetType(Double)),
                 New DataColumn("DpyPrice", GetType(Double)),
                 New DataColumn("SUName", GetType(String))
            })
            End If
            If x_VrInPoint = True Then
                SDgv.Columns(5).DefaultCellStyle.Format = "N2"
                SDgv.Columns(7).DefaultCellStyle.Format = "N2"
                SDgv.Columns(10).DefaultCellStyle.Format = "N2"
                SDgv.Columns(11).DefaultCellStyle.Format = "N2"

                DataGridView2.Columns(5).DefaultCellStyle.Format = "N2"
                DataGridView2.Columns(6).DefaultCellStyle.Format = "N2"
            Else
                SDgv.Columns(5).DefaultCellStyle.Format = "N0"
                SDgv.Columns(7).DefaultCellStyle.Format = "N0"
                SDgv.Columns(10).DefaultCellStyle.Format = "N0"
                SDgv.Columns(11).DefaultCellStyle.Format = "N0"

                DataGridView2.Columns(5).DefaultCellStyle.Format = "N0"
                DataGridView2.Columns(6).DefaultCellStyle.Format = "N0"
            End If
            'DataGridView2.Columns(3).Visible = isShowLocalQty
            dt_Src.Rows.Clear()
            txtClrs_2()
            Panel3.Visible = False
            SDgv.Rows.Clear()
            Cbo_SType.SelectedIndex = 0

            txtQty.Enabled = chkQty.Checked
            'txtItDiscount.Enabled = chkDisPer.Checked
            txtPrice.Enabled = chkEditPrice.Checked
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub SaveToDt(ByVal Qty As Double, ByVal StName As String, ByVal BCode As String, ByVal StCatg As String, ByVal DpyPrice As Double,
                         ByVal SType As String, ByVal UName As String, ByVal SrvStd As String, ByVal CStd As Integer, ByVal Dis As Double, ByVal PkSize As Double,
                         ByVal perPrice As Double, ByVal Sale_UName As String)
        If LoginStore = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If

        '  Dim DpyUnit As String = ""
        Dim rows As DataRow() = dt_Src.Select(" BCode = '" & BCode & "' and Store = '" & LoginStore & "' and DpyPrice = '" & DpyPrice & "' and pSize = '" & PkSize & "' and  CrStd = '" & CStd & "' and Services = '0'")
        If rows.Count > 0 Then
            Dim OQty As Double = Qty + rows(0).Item("Qty")
            If St_StockQtyNoSale = 0 And BCode <> "" Then
                Dim rQtyData As String = ChkExitsQty(OQty, BCode, LoginStore)
                If rQtyData <> "" Then
                    MsgBox(rQtyData)
                    Exit Sub
                End If
            End If

            Dim DpyQty As Double = 0
            If PkSize > 0 Then
                DpyQty = CStr(OQty / PkSize)
                '   DpyUnit = " ပါကင်"
            Else
                DpyQty = OQty
                '    DpyUnit = UName
            End If
            rows(0).Item("Qty") = OQty
            rows(0).Item("UName") = UName ' DpyUnit
            rows(0).Item("Discount") = Dis
            rows(0).Item("DpyQty") = DpyQty
            rows(0).Item("Total") = DpyQty * DpyPrice
        Else
            If St_StockQtyNoSale = 0 And BCode <> "" Then
                Dim rQtyData As String = ChkExitsQty(Qty, BCode, LoginStore)
                If rQtyData <> "" Then
                    MsgBox(rQtyData)
                    Exit Sub
                End If
            End If

            Dim OQty As Double = Qty
            Dim DpyQty As Double = 0
            If PkSize > 0 Then
                DpyQty = CStr(Qty / PkSize)
                'DpyUnit = " ပါကင်"
            Else
                DpyQty = OQty
                ' DpyUnit = UName
            End If
            dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, StName, Qty, BCode, StCatg, Dis, perPrice, LoginStore, SType, UName, SrvStd, CStd, PkSize, DpyQty, DpyQty * DpyPrice, DpyPrice, Sale_UName})
        End If
        AddingToDgv()
    End Sub
    Private Function ChkExitsQty(ByVal qt As Double, ByVal b_Code As String, ByVal st As String) As String
        Dim eQty As Double = 0
        'If SrvCloud = "f" Then
        '    eQty = GetString_to_Double("Select Qty From TblStock Where  Barcode = N'" & b_Code & "' and Store = N'" & st & "'")
        'Else
        If isQtyByCloud Then

                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("b_Code") = b_Code
                jsonObjectnew("st") = st
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/GetSaleChkExitsQty", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    eQty = ChangeNumber(responseDictnew("message").ToString())
                End If
                'eQty = GetString_to_Double("Select Qty From TblStock Where  Barcode = N'" & b_Code & "' and Store = N'" & st & "' and rKey = '" & RegKey & "'")
                Dim soff As String = "Update TblStock set Qty = '" & eQty & "' Where UPPER( Barcode) = UPPER('" & b_Code & "') and UPPER(Store) = UPPER('" & st & "')"
                CreateTBL_Off(soff)
            Else
                eQty = GetString_to_Double_off("Select Qty From TblStock Where UPPER( Barcode) = UPPER('" & b_Code & "') and UPPER(Store) = UPPER('" & st & "')")
            End If
        'End If

        If eQty < qt Then
            Return ("အရေအတွက် မလုံလောက်ပါ လက်ကျန် (" & eQty & ") ရှိသည်။")
        Else
            Return ""
        End If
    End Function
    'Private Function ChkExitsQty(ByVal qt As Double, ByVal b_Code As String, ByVal st As String) As String
    '    Dim eQty As Double = 0
    '    If SrvCloud = "f" Then
    '        eQty = GetString_to_Double("Select Qty From TblStock Where  Barcode = N'" & b_Code & "' and Store = N'" & st & "'")
    '    Else
    '        If isQtyByCloud Then
    '            eQty = GetString_to_Double("Select Qty From TblStock Where  Barcode = N'" & b_Code & "' and Store = N'" & st & "' and rKey = '" & RegKey & "'")
    '            Dim soff As String = "Update TblStock set Qty = '" & eQty & "' Where UPPER( Barcode) = UPPER('" & b_Code & "') and UPPER(Store) = UPPER('" & st & "')"
    '            CreateTBL_Off(soff)
    '        Else
    '            eQty = GetString_to_Double_off("Select Qty From TblStock Where UPPER( Barcode) = UPPER('" & b_Code & "') and UPPER(Store) = UPPER('" & st & "')")
    '        End If
    '    End If

    '    If eQty < qt Then
    '        Return ("အရေအတွက် မလုံလောက်ပါ လက်ကျန် (" & eQty & ") ရှိသည်။")
    '    Else
    '        Return ""
    '    End If
    'End Function
    Private Sub txtBarCode_MouseDown(sender As Object, e As KeyEventArgs) Handles txtBarCode.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If Panel3.Visible = True And DataGridView2.RowCount > 1 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If
            Case Keys.F3
                Action_Sale(Keys.F3)
            Case Keys.F2
                Action_Sale(Keys.F2)
            Case Keys.F1
                Action_Sale(Keys.F1)

            Case Keys.F7
                Action_Sale(Keys.F7)

            Case Keys.Enter
                If LoginStore = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                Panel3.Visible = False

                If St_itmPackSize = 0 Then
                    BCodeKeyDown("")
                Else
                    Dim strQuery As String
                    Dim g_Chk As Integer
                    'If SrvCloud = "f" Then
                    '    strQuery = "Barcode = N'" & txtBarCode.Text & "' and Store = N'" & LoginStore & "'"
                    '    g_Chk = GetString_to_ID("Select Top(1) Count(Barcode) From TblStock Where " & strQuery)
                    'Else
                    strQuery = "UPPER(Barcode) = UPPER('" & txtBarCode.Text & "') and UPPER(Store) = UPPER('" & LoginStore & "')"
                        g_Chk = GetString_to_ID_off("Select Count(Barcode) From TblStock Where " & strQuery & " LIMIT 1")
                    'End If

                    If g_Chk > 0 Then
                        Dim PkSize As Double
                        'If SrvCloud = "f" Then
                        '    PkSize = GetString_to_Double("Select Top(1) PackSize From TblStock Where " & strQuery)
                        'Else
                        PkSize = GetString_to_Double_off("Select PackSize From TblStock Where " & strQuery & " LIMIT 1")
                        'End If
                        If PkSize > 0 Then
                            SelectPack()
                        Else
                            RadByOne.Focus()
                            BCodeKeyDown("")
                        End If
                    Else
                        txtBcodeEnt.Text = ""
                        CkDownToSqLite()
                        txtBarCode.Focus()
                    End If
                End If
            Case Keys.F8

                Action_Sale(Keys.F8)

            Case Keys.F10
                Action_Sale(Keys.F10)
            Case Keys.F11
                Action_Sale(Keys.F11)

            Case Keys.F5
                Action_Sale(Keys.F5)

            Case Keys.F12
                Action_Sale(Keys.F12)

            Case Keys.F6
                Action_Sale(Keys.F6)

            Case Keys.F4
                isMouseClick = False
                'isKeyPress = True
                Action_Sale(Keys.F4)

            Case Keys.F9
                Action_Sale(Keys.F9)

        End Select

    End Sub
    Public Sub Action_Sale(ByVal k As Keys)
        Select Case k
            Case Keys.Escape
                Dim d2 As Integer = MessageBox.Show("ဘောက်ချာကြိုထုတ်မည် Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    SaveToPurchase(False, "CASH", "", "", True)
                End If
            Case Keys.F1
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, Without Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    SaveToPurchase(False, "CASH", "", "", False)
                End If
            Case Keys.F2
                Dim v_Change As String = ""
                Dim V_Cash As String = ""
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim CashTp As String = "CASH"
                    If x_VrInChange = True Then
                        With FrmSaleVrChange
                            .lblSubTotal.Text = ChangeNumber(FrmSaleDiscount.txtDiscount.Text) + ChangeNumber(tx_Total.Text)
                            .txtDiscount.Text = ChangeNumber(FrmSaleDiscount.txtDiscount.Text)
                            .txtTotal.Text = tx_Total.Text
                            .txtCash.Text = tx_Total.Text
                            .ShowDialog()
                            v_Change = Tp(ChangeNumber(.txtChange.Text))
                            V_Cash = Tp(ChangeNumber(.txtCash.Text))
                            If .SaleDone = False Then Exit Sub
                        End With
                    End If
                    If x_VrIn3inRemark Then
                        FrmVrInDeliRemark.ShowDialog()
                    End If
                    SaveToPurchase(True, CashTp, v_Change, V_Cash, False)
                End If
            Case Keys.F3
                Try
                    If Intr_Condi = True Then
                        With FrmSerchStockItemII
                            .lblAll.Visible = True
                        End With
                    Else
                        With FrmSerchStockItemII
                            .lblAll.Visible = False
                        End With
                    End If

                    Dim pName As String = "Download_stock_for_own"
                    Dim psList() As Process
                    psList = Process.GetProcesses()
                    For Each p As Process In psList
                        If (pName = p.ProcessName) Then
                            With FrmSerchStockItemII
                                .lblAll.Visible = False
                            End With
                        End If
                    Next p
                Catch ex As Exception
                End Try

                With FrmSerchStockItemII
                    .StName = LoginStore
                    .ShowDialog()
                    txtBarCode.Text = .SelectBCode
                End With

                Panel3.Hide()
            Case Keys.F5

                If chkQty.Checked = False Then
                    chkQty.Checked = True
                Else
                    chkQty.Checked = False
                End If
            Case Keys.F7
                CustSale()
            Case Keys.F8
                If Intr_Condi = True Then
                    If ps_Draft = 0 Then
                        MsgBox("Not Allowed!")
                        Exit Sub
                    End If
                    Dim CName As String = ""
                    If CustID <> "" Then
                        Dim ds As New DataSet
                        Dim da As SQLiteDataAdapter
                        da = New SQLiteDataAdapter("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1", con_off)
                        da.Fill(ds, "E")
                        If ds.Tables("E").Rows.Count > 0 Then
                            CName = ds.Tables("E").Rows(0).Item("CName").ToString
                        End If
                    End If
                    If CName = "" Then
                        Dim d2 As Integer = MessageBox.Show("ဖေါက်သည်အမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        If d2 = 6 Then
                            With FrmSaleSdraftCName
                                .ShowDialog()
                                CName = .txtSearch.Text
                            End With
                        End If
                    End If
                    SaveDraft(CName, 0, ChangeNumber(CustID))
                Else
                    MsgBox("Offline အရောင်းတွင် ခဏသိမ်းမရပါ")
                End If
            Case Keys.F10
                FrmSaleDiscount.ShowDialog()

            Case Keys.F11
                Dim BName As String = ""
                With FrmSetBankAcc
                    If St_BankCash = 1 Then
                        .txtTotal.Text = tx_Total.Text
                        .ShowDialog()
                        If .SaleDone = False Then Exit Sub
                        If x_VrIn3inRemark Then
                            FrmVrInDeliRemark.ShowDialog()
                        End If
                        SaveToPurchase(.chkPrint.Checked, .cBank, "", "", False)
                    End If
                End With
            Case Keys.F12
                If chkDisPer.Checked = False Then
                    chkDisPer.Checked = True
                Else
                    chkDisPer.Checked = False
                End If
            Case Keys.F6
                If ps_edSale = 1 Then
                    If chkEditPrice.Checked = False Then
                        chkEditPrice.Checked = True
                    Else
                        chkEditPrice.Checked = False
                    End If
                Else
                    chkEditPrice.Checked = False
                End If
            Case Keys.F4
                If St_itmPackSize = 1 Then RadByOne.Checked = True
            Case Keys.F9
                If St_itmPackSize = 1 Then RadByPack.Checked = True
        End Select
    End Sub
    Public Sub Order()
        If ps_Draft = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        If Intr_Condi = True Then
            Dim CName As String = ""
            If CustID <> "" Then
                Dim ds As New DataSet
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1", con_off)
                da.Fill(ds, "E")
                If ds.Tables("E").Rows.Count > 0 Then
                    CName = ds.Tables("E").Rows(0).Item("CName").ToString
                End If
            Else
                Btn_New.BackgroundImage = My.Resources.add_customer
                CustID = ""
                CustName = ""
                lbl_CustomerName.Text = ""
                FrmAddCustomerList.ShowDialog()
                If CustID <> "" Then
                    lbl_CustomerName.Text = CustName
                    Btn_New.BackgroundImage = My.Resources.added_customer
                    CName = GetID_to_String_off("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1")
                Else
                    MsgBox("ဝယ်သူမရွေးချယ်ထားပါ။")
                    Exit Sub
                End If
            End If
            SaveDraft(CName, 1, ChangeNumber(CustID))
        Else
            MsgBox("Offline အရောင်းတွင် အော်ဒါကောက်မရပါ")
        End If
    End Sub
    Private Sub SelectPack()
        If St_itmPackSize = 1 Then
            If txtBarCode.Text = "" Then
                Exit Sub
            End If
            If RadByPack.Checked = True Then
                BCodeKeyDown("Pack")
            Else
                BCodeKeyDown("")
            End If
        End If
    End Sub
    Private Sub BCodeKeyDown(ByVal pSizeStr As String)
        Dim Q_Sp As Double = 0
        Dim Dis_ As Double = 0
        Dim pkSale As Double = 0
        Dim PkSize As Double = 0

        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    Dim strQuery As String = "Barcode = N'" & txtBarCode.Text & "' and Store = N'" & LoginStore & "'"
        '    da = New SqlDataAdapter("Select * From TblStock Where " & strQuery, conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            Dim strQuery As String = "UPPER(Barcode) = UPPER('" & txtBarCode.Text & "') and UPPER(Store) = UPPER('" & LoginStore & "')"
            da = New SQLiteDataAdapter("Select * From TblStock Where " & strQuery, con_off)
            da.Fill(ds, "A")
        'End If

        If ds.Tables("A").Rows().Count > 0 Then
            With ds.Tables("A").Rows(0)
                txtBcodeEnt.Text = .Item("Barcode").ToString
                StockCur_Std = .Item("CrStd")
                PkSize = .Item("PackSize")
                Select Case Cbo_SType.Text
                    Case "လက်လီ"
                        Q_Sp = .Item("SPrice1")
                        pkSale = .Item("PkSale1")
                        Dis_ = ChangeNumber(.Item("D1").ToString)
                        If StockCur_Std = 1 Then
                            If Std_Currency <> "" Then
                                Q_Sp = .Item("FSPrice1") * Currency_Rate
                                pkSale = .Item("FPkSale1") * Currency_Rate
                            End If
                        End If
                    Case "လက်ကား ၁"
                        pkSale = .Item("PkSale2")
                        Q_Sp = .Item("SPrice2")
                        Dis_ = ChangeNumber(.Item("D2").ToString)
                        If StockCur_Std = 1 Then
                            If Std_Currency <> "" Then
                                Q_Sp = .Item("FSPrice2") * Currency_Rate
                                pkSale = .Item("FPkSale2") * Currency_Rate
                            End If
                        End If
                    Case "လက်ကား ၂"
                        pkSale = .Item("PkSale3")
                        Q_Sp = .Item("SPrice3")
                        Dis_ = ChangeNumber(.Item("D3").ToString)
                        If StockCur_Std = 1 Then
                            If Std_Currency <> "" Then
                                Q_Sp = .Item("FSPrice3") * Currency_Rate
                                pkSale = .Item("FPkSale3") * Currency_Rate
                            End If
                        End If

                    Case "လက်ကား ၃"
                        pkSale = .Item("PkSale4")
                        Q_Sp = .Item("SPrice4")
                        Dis_ = ChangeNumber(.Item("D4").ToString)
                        If StockCur_Std = 1 Then
                            If Std_Currency <> "" Then
                                Q_Sp = .Item("FSPrice4") * Currency_Rate
                                pkSale = .Item("FPkSale4") * Currency_Rate
                            End If
                        End If
                    Case "လက်ဆောင်"
                        pkSale = 0
                        Q_Sp = 0
                        Dis_ = 0
                End Select
            End With
        Else
            txtBcodeEnt.Text = ""
            CkDownToSqLite()
            txtBarCode.Focus()
            Exit Sub
        End If
        txtQty.Text = "1"
        txtItDiscount.Text = Dis_
        If Dis_ > 0 Then
            chkDisPer.Checked = True
        End If
        If pSizeStr <> "" Then
            txtPackSize.Text = PkSize
            txtPerPrice.Text = pkSale / PkSize
            txtPrice.Text = pkSale
        Else
            txtPackSize.Text = ""
            txtPrice.Text = Q_Sp
            txtPerPrice.Text = ""
        End If
        Select Case True
            Case chkQty.Checked
                txtQty.Focus()
                txtQty.SelectAll()
            Case chkDisPer.Visible 'chkDisPer.Checked ဒီနေရာပြောင်းထားတယ် 28-04-2026
                txtItDiscount.Focus()
                txtItDiscount.SelectAll()
            Case chkEditPrice.Checked
                txtPrice.Focus()
                txtPrice.SelectAll()
            Case Else
                AddToSell()
        End Select
    End Sub
    Private Sub RadioPackingChange()
        If txtBcodeEnt.Text <> "" And isMouseClick Then
            isMouseClick = False
            Dim Q_Sp As Double = 0
            Dim pkSale As Double = 0
            Dim PkSize As Double = 0

            Dim ds As New DataSet
            ds = New DataSet()
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    Dim strQuery As String = "Barcode = N'" & txtBarCode.Text & "' and Store = N'" & LoginStore & "'"
            '    da = New SqlDataAdapter("Select * From TblStock Where " & strQuery, conn)
            '    da.Fill(ds, "A")
            'Else
            Dim da As SQLiteDataAdapter
                Dim strQuery As String = "UPPER(Barcode) = UPPER('" & txtBarCode.Text & "') and UPPER(Store) = UPPER('" & LoginStore & "')"
                da = New SQLiteDataAdapter("Select * From TblStock Where " & strQuery, con_off)
                da.Fill(ds, "A")
            'End If

            If ds.Tables("A").Rows().Count > 0 Then
                With ds.Tables("A").Rows(0)
                    txtBcodeEnt.Text = .Item("Barcode").ToString
                    StockCur_Std = .Item("CrStd")
                    PkSize = .Item("PackSize")
                    Select Case Cbo_SType.Text
                        Case "လက်လီ"
                            Q_Sp = .Item("SPrice1")
                            pkSale = .Item("PkSale1")
                            If StockCur_Std = 1 Then
                                If Std_Currency <> "" Then
                                    Q_Sp = .Item("FSPrice1") * Currency_Rate
                                    pkSale = .Item("FPkSale1") * Currency_Rate
                                End If
                            End If
                        Case "လက်ကား ၁"
                            pkSale = .Item("PkSale2")
                            Q_Sp = .Item("SPrice2")
                            If StockCur_Std = 1 Then
                                If Std_Currency <> "" Then
                                    Q_Sp = .Item("FSPrice2") * Currency_Rate
                                    pkSale = .Item("FPkSale2") * Currency_Rate
                                End If
                            End If
                        Case "လက်ကား ၂"
                            pkSale = .Item("PkSale3")
                            Q_Sp = .Item("SPrice3")
                            If StockCur_Std = 1 Then
                                If Std_Currency <> "" Then
                                    Q_Sp = .Item("FSPrice3") * Currency_Rate
                                    pkSale = .Item("FPkSale3") * Currency_Rate
                                End If
                            End If

                        Case "လက်ကား ၃"
                            pkSale = .Item("PkSale4")
                            Q_Sp = .Item("SPrice4")
                            If StockCur_Std = 1 Then
                                If Std_Currency <> "" Then
                                    Q_Sp = .Item("FSPrice4") * Currency_Rate
                                    pkSale = .Item("FPkSale4") * Currency_Rate
                                End If
                            End If
                        Case "လက်ဆောင်"
                            pkSale = 0
                            Q_Sp = 0
                    End Select
                End With
                If RadByOne.Checked = True Then
                    txtPackSize.Text = ""
                    txtPrice.Text = Q_Sp
                    txtPerPrice.Text = ""
                Else
                    If PkSize > 0 Then
                        txtPackSize.Text = PkSize
                        txtPerPrice.Text = pkSale / PkSize
                        txtPrice.Text = pkSale
                    Else
                        txtPackSize.Text = ""
                        txtPrice.Text = Q_Sp
                        txtPerPrice.Text = ""
                    End If
                End If
            End If

        End If
    End Sub
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtBcodeEnt.Text = "" Then
                    MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
                    txtBarCode.Focus()
                    Exit Sub
                End If
                If LoginStore = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                If chkDisPer.Visible Then 'And txtItDiscount.Enabled Then ' Visible မှ ပြောင်းထား chkDisPer.Checked And
                    'txtItDiscount.Enabled = True
                    txtItDiscount.Focus()
                    txtItDiscount.SelectAll()
                Else
                    If chkEditPrice.Checked = True Then
                        txtPrice.Focus()
                        txtPrice.SelectAll()
                    Else
                        AddToSell()
                    End If
                End If
        End Select
    End Sub

    Private Sub RadByOne_CheckedChanged(sender As Object, e As EventArgs) Handles RadByOne.CheckedChanged
        If RadByOne.Checked = True Then
            RadioPackingChange()
        End If
    End Sub
    Private Sub RadByOne_MouseDown(sender As Object, e As MouseEventArgs) Handles RadByOne.MouseDown
        isMouseClick = True
    End Sub

    Private Sub RadByPack_CheckedChanged(sender As Object, e As EventArgs) Handles RadByPack.CheckedChanged
        If RadByPack.Checked = True Then
            RadioPackingChange()
        End If
    End Sub
    Private Sub RadByPack_MouseDown(sender As Object, e As MouseEventArgs) Handles RadByPack.MouseDown
        isMouseClick = True
    End Sub

    Private Sub txtItDiscount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtBcodeEnt.Text = "" Then
                    MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
                    txtBarCode.Focus()
                    Exit Sub
                End If
                If LoginStore = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                If chkEditPrice.Checked = True Then
                    txtPrice.Focus()
                    txtPrice.SelectAll()
                Else
                    AddToSell()
                End If
        End Select
    End Sub
    Private Sub txtPrice_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPrice.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtBcodeEnt.Text = "" Then
                    MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
                    txtBarCode.Focus()
                    Exit Sub
                End If
                If LoginStore = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                AddToSell()
        End Select
    End Sub
    Private Sub txtPrice_TextChanged(sender As Object, e As EventArgs) Handles txtPrice.TextChanged
        If txtPackSize.Text <> "" Then
            Dim PSize As Double = ChangeNumber(txtPackSize.Text)
            txtPerPrice.Text = ChangeNumber(txtPrice.Text) / PSize
        Else
            txtPerPrice.Text = txtPrice.Text
        End If
    End Sub
    Private Sub AddToSell()
        If txtBcodeEnt.Text = "" Then
            MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
            txtBarCode.Focus()
            Exit Sub
        End If
        Dim SaleRow As Integer = SDgv.Rows.Count()
        If SaleRow >= 99 Then
            MsgBox("ဘောက်ချာတစ်ဆောင်တွင် ပစ္စည်းအမျိုးအမည် ၁၀၀ ကြောင်းထက်ပိုရောင်းမရပါ။")
            txtBarCode.Text = ""
            txtBarCode.Focus()
            Exit Sub
        End If
        If txtBarCode.Text <> "" Then
            Dim O_Sp As Double = ChangeNumber(txtPrice.Text)
            Dim Qty As Double = ChangeNumber(txtQty.Text)
            Dim Qt As Double = Qty 'ChangeNumber(txtQty.Text)
            Dim Dis_ As Double = ChangeNumber(txtItDiscount.Text)
            Dim Dis_Rate As Double = 0
            If chkDisPer.Checked = False Then
                Dis_Rate = ChangeNumber(txtItDiscount.Text)
                Dis_ = (100 * Dis_Rate) / O_Sp
            End If
            Dis_ = ChangeNumber(Dis_)
            Dim pSize As Double = ChangeNumber(txtPackSize.Text)
            Dim Q_Sp As Double = O_Sp
            If txtPackSize.Text <> "" Then
                Q_Sp = ChangeNumber(txtPerPrice.Text)
                Qt = Qty * pSize
            End If
            If Qt <= 0 Then
                MsgBox("Invalid Qty!")
                txtQty.Focus()
                Exit Sub
            End If

            Dim Sale_Type As String = "လက်လီ"
            Dim ds As New DataSet
            ds = New DataSet()
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    Dim Chk_Sql As String = "Select * From TblStock Where Barcode = N'" & txtBarCode.Text & "' and Store = N'" & LoginStore & "' and CrStd = '" & StockCur_Std & "'"
            '    da = New SqlDataAdapter(Chk_Sql, conn)
            '    da.Fill(ds, "A")
            'Else
            Dim da As SQLiteDataAdapter
                Dim Chk_Sql As String = "Select * From TblStock Where UPPER(Barcode) = UPPER('" & txtBarCode.Text & "') and UPPER(Store) = UPPER('" & LoginStore & "') and CrStd = '" & StockCur_Std & "'"
                da = New SQLiteDataAdapter(Chk_Sql, con_off)
                da.Fill(ds, "A")
            'End If
            If ds.Tables("A").Rows().Count > 0 Then
                Select Case Cbo_SType.Text
                    Case "လက်ကား ၁"
                        Sale_Type = "လက်ကား ၁"
                    Case "လက်ကား ၂"
                        Sale_Type = "လက်ကား ၂"
                    Case "လက်ကား ၃"
                        Sale_Type = "လက်ကား ၃"
                    Case "လက်ဆောင်"
                        Sale_Type = "လက်ဆောင်"
                End Select
                With ds.Tables("A").Rows(0)
                    Dim u_Name As String = .Item("UName").ToString
                    Dim SUName As String = .Item("UName").ToString
                    If txtPackSize.Text <> "" Then
                        u_Name = .Item("PkUName").ToString
                        If u_Name = "" Then
                            u_Name = reStorePkUnit(.Item("Barcode").ToString, LoginStore)
                        End If
                    End If
                    SaveToDt(Qt, .Item("StockName").ToString, .Item("Barcode").ToString,
                             .Item("Catg").ToString, O_Sp, Sale_Type, u_Name, "0",
                             .Item("CrStd"), Dis_, pSize, Q_Sp, SUName)
                End With
            Else
                MsgBox("Invalid Stock!")
                txtBarCode.Focus()
                Exit Sub
            End If
            MainClrs()
        End If
    End Sub
    Private Function reStorePkUnit(ByVal BCode As String, ByVal Sto As String) As String
        Dim pkUnit As String = ""
        If Intr_Condi = True Then

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("BCode") = BCode
            jsonObjectnew("Store") = Sto
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/GetPackingUnitName", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                pkUnit = responseDictnew("message").ToString()
            End If
            'pkUnit = GetID_to_String("Select Top(1) PkUName From TblStock Where Barcode = N'" &
            '                         BCode & "' and Store = N'" & Sto & "' and rKey = '" & RegKey & "'")
            If pkUnit <> "" Then
                Dim upd As String = "Update TblStock Set PkUName = '" & pkUnit & "' Where Barcode = '" &
                                                   BCode & "' and Store = '" & Sto & "';"
                CreateTBL_Off(upd)
            End If
        End If
        Return pkUnit
    End Function
    Private Sub txtClrs_2()
        FrmSaleDiscount.txtDiscount.Text = "0"
        FrmSaleDiscount.txtDisP.Text = "0"
        CustID = ""
        CustName = ""
        lbl_CustomerName.Text = ""
        Btn_New.BackgroundImage = My.Resources.add_customer
        tx_Total.Text = ""
        lbl_TotalQty.Text = "0"
    End Sub
    Private Sub SendDisplay(ByVal Amt As String, ByVal qt As String)
        Try
            If x_cPort <> "" And x_BuadRate > 0 And x_ComPort > 0 Then
                Dim availableSerialPorts As System.Collections.ObjectModel.ReadOnlyCollection(Of String) = My.Computer.Ports.SerialPortNames
                If availableSerialPorts.Contains(x_cPort) Then
                    Dim sp As SerialPort = New SerialPort(x_cPort, x_BuadRate, Parity.None, x_ComPort, StopBits.One)
                    If sp.IsOpen = False Then sp.Open()
                    sp.Write(New Byte() {&HC}, 0, 1)
                    sp.Write("Total Qty = " & qt)
                    sp.Write(New Byte() {&HA, &HD}, 0, 2)
                    sp.Write("Total     = " & Tp(Amt))
                    '    Thread.Sleep(500) '3000
                    If sp.IsOpen = True Then sp.Close()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Function ValD(v As Object) As Double
        If v Is Nothing OrElse IsDBNull(v) Then Return 0
        Dim d As Double = 0
        Double.TryParse(v.ToString(), d)
        Return d
    End Function
    Private Sub GetTota()
        SDgv.EndEdit()

        Dim Total_ As Double = 0
        Dim Srv_ As Double = 0
        Dim Dis_ As Double = 0
        Dim tQty As Double = 0
        For i As Integer = 0 To SDgv.Rows.Count - 1
            If SDgv.Rows(i).IsNewRow Then Continue For
            If ValD(SDgv.Rows(i).Cells(8).Value) = 0 Then
                Total_ += ValD(SDgv.Rows(i).Cells(7).Value)
            Else
                Srv_ += ValD(SDgv.Rows(i).Cells(7).Value)
            End If
            Dis_ += ValD(SDgv.Rows(i).Cells(6).Value)
            tQty += ValD(SDgv.Rows(i).Cells(9).Value)
        Next
        Dim NetTotal_ As Double = (Total_ + Srv_) - Dis_
        tx_Total.Text = Tp(NetTotal_)
        lbl_TotalQty.Text = tQty.ToString()
        FrmSaleDiscount.lblSubTotal.Text = Tp(Total_ + Srv_)
        FrmSaleDiscount.txtDiscount.Text = Tp(Dis_)

        FrmSaleCustomer2.txtSubTotal.Text = Tp(Total_ + Srv_)
        FrmSaleCustomer2.txtDiscount.Text = Tp(Dis_)
    End Sub

    Private Sub AddToVrDGV()
        Prt_Vr_DGV_2.Rows.Clear()
        For j As Integer = 0 To dt_Src.Rows.Count - 1
            With SDgv.Rows(j)
                Prt_Vr_DGV_2.Rows.Add()
                Prt_Vr_DGV_2.Rows(j).Cells(0).Value = j + 1
                Prt_Vr_DGV_2.Rows(j).Cells(1).Value = dt_Src.Rows(j).Item("StockName") ' .Cells(2).Value
                Prt_Vr_DGV_2.Rows(j).Cells(2).Value = dt_Src.Rows(j).Item("DpyQty") ' .Cells(3).Value '& " " &
                Prt_Vr_DGV_2.Rows(j).Cells(3).Value = Tp(dt_Src.Rows(j).Item("DpyPrice")) ' Tp(.Cells(5).Value)
                Dim DRate As Double = ((dt_Src.Rows(j).Item("Price") * ChangeNumber(dt_Src.Rows(j).Item("Discount").ToString)) / 100)
                If DoDisEnter = True Then
                    Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tp(dt_Src.Rows(j).Item("Qty") * dt_Src.Rows(j).Item("Price")) ' Tp(.Cells(9).Value * .Cells(10).Value)
                Else
                    Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tp(dt_Src.Rows(j).Item("Total") - (DRate * dt_Src.Rows(j).Item("Qty"))) ' Tp(.Cells(11).Value)
                End If

                Prt_Vr_DGV_2.Rows(j).Cells(5).Value = Tp(DRate * dt_Src.Rows(j).Item("Qty")) ' Tp(.Cells(6).Value) 'Dis Adding
                Prt_Vr_DGV_2.Rows(j).Cells(6).Value = dt_Src.Rows(j).Item("UName") ' .Cells(4).Value.ToString
            End With
        Next
    End Sub

    Public Sub SaveToPurchase(ByVal Prt As Boolean, ByVal CashTp As String, ByVal dta10 As String, ByVal Cash As String, ByVal isPrePrint As Boolean)
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        '############
        If isPrePrint = False Then
            If Intr_Condi = True Then
                Dim BStr As String = ""
                Dim QStr As String = ""
                Dim SStr As String = ""
                Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
                For Each grp In fruitGroups
                    If grp.First().Field(Of String)("BCode").ToString <> "" Then
                        BStr = BStr & grp.First().Field(Of String)("BCode").ToString & "|"
                        QStr = QStr & grp.Sum(Function(row) row.Field(Of Double)("Qty")) & "|"
                        SStr = SStr & LoginStore & "|"
                    End If
                Next
                If BStr <> "" Then BStr = BStr.Substring(0, BStr.Length - 1)
                If QStr <> "" Then QStr = QStr.Substring(0, QStr.Length - 1)
                If SStr <> "" Then SStr = SStr.Substring(0, SStr.Length - 1)
                '###########
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("BStr") = BStr
                jsonObjectnew("QStr") = QStr
                jsonObjectnew("SStr") = SStr
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/CheckQtyForSale", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    Dim Str As String = responseDictnew("message").ToString()
                    If Str <> "" Then
                        If St_StockQtyNoSale = 0 Then
                            MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                            Exit Sub
                        Else
                            Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့်ရောင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ရောင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                            Select Case result
                                Case DialogResult.Yes
                                Case DialogResult.No
                                    Exit Sub
                            End Select
                        End If
                    End If
                End If
            End If
        End If

        Dim TotalAmt As Double = ChangeNumber(tx_Total.Text)
        Dim InAmt As Double = TotalAmt

        Dim Cash_Show As String = Tp(TotalAmt)
        If Cash <> "" Then
            Cash_Show = Cash
        End If

        Dim S_Total As Double = ChangeNumber(FrmSaleDiscount.lblSubTotal.Text)
        Dim D_Amt As Double = ChangeNumber(FrmSaleDiscount.txtDiscount.Text)
        Dim T_Amt As Double = 0
        Dim Srv_Amt As Double = 0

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
        If x_VrInChange = True Then
            Lbl_P(9) = Vr_Footer_Change
        Else
            Lbl_P(9) = ""
        End If
        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tp(S_Total)
        Lbl_Dta(1) = Tp(D_Amt)
        Lbl_Dta(2) = Tp(T_Amt)
        Lbl_Dta(3) = Tp(Srv_Amt)
        Lbl_Dta(4) = Tp(TotalAmt)
        Lbl_Dta(5) = Cash_Show
        Lbl_Dta(6) = ""
        Lbl_Dta(7) = ""
        Lbl_Dta(8) = ""
        If x_VrInChange = True Then
            Lbl_Dta(9) = dta10
        Else
            Lbl_Dta(9) = ""
        End If
        Dim CName As String = ""
        Dim CAddress As String = ""
        Dim CPh As String = ""
        Dim CTown As String = ""
        If CustID <> "" Then
            Dim ds As New DataSet
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    da = New SqlDataAdapter("Select Top(1) CName,PhNo,Address,ISNULL(Town,'') as Town From TblCProfile Where AID = '" & CustID & "'", conn)
            '    da.Fill(ds, "E")
            'Else
            Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select CName,PhNo,Address,IFNULL(Town,'') as Town From TblCProfile Where AID = '" & CustID & "' LIMIT 1", con_off)
                da.Fill(ds, "E")
            'End If
            If ds.Tables("E").Rows.Count > 0 Then
                CName = ds.Tables("E").Rows(0).Item("CName").ToString
                CAddress = ds.Tables("E").Rows(0).Item("Address").ToString
                CPh = ds.Tables("E").Rows(0).Item("PhNo").ToString
                CTown = ds.Tables("E").Rows(0).Item("Town").ToString
            End If
        End If
        CustID = ""
        CustName = ""
        lbl_CustomerName.Text = ""
        Dim V_lbl() As String
        ReDim V_lbl(9)
        V_lbl(0) = CName
        V_lbl(1) = CAddress
        V_lbl(2) = CPh
        V_lbl(3) = ""
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = Selected_SalePerson
        V_lbl(6) = "Qty: " & lbl_TotalQty.Text
        V_lbl(7) = "0"
        V_lbl(8) = CTown
        If isPrePrint = True Then
            PrePrint(Lbl_P, Lbl_Dta, V_lbl, 0, InAmt, Prt, x_CrPrintPreview, CashTp)
        Else
            SaveSale(Lbl_P, Lbl_Dta, V_lbl, 0, InAmt, Prt, x_CrPrintPreview, CashTp)
        End If
    End Sub
    Public Sub PrePrint(ByVal P_lbl() As String, ByVal P_Dta() As String, ByVal P_Vr() As String, ByVal CrdPurchase As Integer, ByVal InAmt_ As Double, ByVal Prt As Boolean, ByVal PrtPrv As Boolean, ByVal CashType As String)
        Prt_Vr_DGV_2.Rows.Clear()
        Prt_Vr_DGV.Rows.Clear()

        P_Vr(3) = "Pre-print"
        AddToVrDGV()
        Global_Print(P_lbl, P_Dta, P_Vr, x_VrPrtCopy, PrtPrv, x_PrinterName, x_CrPrintVrSize, P_Vr(0), "")
    End Sub

    'Public Sub SaveDraft(ByVal CName As String, ByVal drfType As Integer, ByVal CID_ As String)
    '    If dt_Src.Rows.Count = 0 Then
    '        MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
    '        Exit Sub
    '    End If
    '    If (drfType = 1) Then
    '        If Intr_Condi = True Or SrvCloud = "f" Then
    '            Dim BStr As String = ""
    '            Dim QStr As String = ""
    '            Dim SStr As String = ""
    '            Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
    '            For Each grp In fruitGroups
    '                If grp.First().Field(Of String)("BCode").ToString <> "" Then
    '                    BStr = BStr & grp.First().Field(Of String)("BCode").ToString & "|"
    '                    QStr = QStr & grp.Sum(Function(row) row.Field(Of Double)("Qty")) & "|"
    '                    SStr = SStr & LoginStore & "|"
    '                End If
    '            Next
    '            If BStr <> "" Then BStr = BStr.Substring(0, BStr.Length - 1)
    '            If QStr <> "" Then QStr = QStr.Substring(0, QStr.Length - 1)
    '            If SStr <> "" Then SStr = SStr.Substring(0, SStr.Length - 1)

    '            Dim jsonObjectnew As New JObject()
    '            jsonObjectnew("BStr") = BStr
    '            jsonObjectnew("QStr") = QStr
    '            jsonObjectnew("SStr") = SStr
    '            jsonObjectnew("RegKey") = RegKey
    '            Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/CheckQtyForSale", jsonToSendnew)
    '            If responseDictnew.ContainsKey("message") Then
    '                Dim Str As String = responseDictnew("message").ToString()
    '                If Str <> "" Then
    '                    If St_StockQtyNoSale = 0 Then
    '                        MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
    '                        Me.Cursor = Cursors.Arrow
    '                        Exit Sub
    '                    Else
    '                        Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                        Select Case result
    '                            Case DialogResult.Yes
    '                            Case DialogResult.No
    '                                Me.Cursor = Cursors.Arrow
    '                                Exit Sub
    '                        End Select
    '                    End If
    '                End If
    '            End If

    '            '    Dim Str As String = GetID_to_String("SELECT  dbo.chk_sale_qty(N'" & BStr & "', '" & QStr & "', N'" & SStr & "','" & RegKey & "', '|') AS Result")
    '            'If Str <> "" Then
    '            '    If St_StockQtyNoSale = 0 Then
    '            '        MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
    '            '        Me.Cursor = Cursors.Arrow
    '            '        Exit Sub
    '            '    Else
    '            '        Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            '        Select Case result
    '            '            Case DialogResult.Yes
    '            '            Case DialogResult.No
    '            '                Me.Cursor = Cursors.Arrow
    '            '                Exit Sub
    '            '        End Select
    '            '    End If
    '            'End If
    '        End If
    '    End If

    '    Dim M_ As String = ""
    '    Dim Sqlite_Qry As String = ""
    '    Dim StUpdSqLiteOth As String = ""
    '    Me.Cursor = Cursors.WaitCursor
    '    Dim VID As String = LoginUser & ".Drf." & Now.Year & Now.Day & Now.Minute & Now.Second
    '    Dim off_m As String = ""
    '    For i As Integer = 0 To dt_Src.Rows.Count - 1
    '        With dt_Src.Rows(i)
    '            off_m = off_m & "INSERT INTO TblSSaveDraft (IDate,VrNo,StockName,Qty,BCode,Catg,Discount,Price,Store,SaleType,UName,Services,Time,CID,CrStd,pSize,DpyQty,Total,DpyPrice,CName,rKey,SUName,OdType) values ('"
    '            off_m = off_m & LoginDate & "',N'" & VID & "',N'" & .Item("StockName").ToString & "','" & .Item("Qty") & "',N'" & .Item("BCode").ToString & "',N'"
    '            off_m = off_m & .Item("Catg") & "','" & .Item("Discount") & "','" & .Item("Price") & "',N'" & .Item("Store").ToString & "',N'" & .Item("SaleType").ToString & "',N'"
    '            off_m = off_m & .Item("UName").ToString & "',N'" & .Item("Services").ToString & "','" & CStr(TimeOfDay()) & "','" & CID_ & "','" & .Item("CrStd") & "','"
    '            off_m = off_m & .Item("pSize") & "','" & .Item("DpyQty") & "','" & .Item("Total") & "','" & .Item("DpyPrice") & "',N'" & CName & "','" & RegKey &
    '                "',N'" & .Item("SUName").ToString & "','" & drfType & "');"

    '            If drfType = 1 Then
    '                Dim UpdSqlite() As String
    '                UpdSqlite = UpdStock(.Item("BCode").ToString, .Item("Store").ToString, .Item("Qty"), .Item("CrStd"))

    '                StUpdSqLiteOth = StUpdSqLiteOth & UpdSqlite(1)
    '                M_ = M_ & UpdSqlite(0)
    '                Sqlite_Qry = Sqlite_Qry & UpdSqlite(1)
    '            End If
    '        End With
    '    Next

    '    If off_m <> "" Then
    '        If Intr_Condi = True And StUpdSqLiteOth <> "" Then M_ = M_ & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '        If CreateTBL(off_m & M_) = True Then
    '            If Sqlite_Qry <> "" And SrvCloud = "c" Then CreateTBL_Off(Sqlite_Qry)
    '            If drfType = 0 Then
    '                MsgBox("Save Draft Complete!")
    '            Else
    '                MsgBox("Save Order Complete!")
    '            End If

    '            SDgv.Rows.Clear()
    '            dt_Src.Rows.Clear()
    '            txtClrs_2()
    '        End If
    '    End If
    '    Me.Cursor = Cursors.Arrow
    'End Sub

    Public Sub SaveDraft(ByVal CName As String, ByVal drfType As Integer, ByVal CID_ As String)
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        If (drfType = 1) Then
            If Intr_Condi = True Then
                Dim BStr As String = ""
                Dim QStr As String = ""
                Dim SStr As String = ""
                Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
                For Each grp In fruitGroups
                    If grp.First().Field(Of String)("BCode").ToString <> "" Then
                        BStr = BStr & grp.First().Field(Of String)("BCode").ToString & "|"
                        QStr = QStr & grp.Sum(Function(row) row.Field(Of Double)("Qty")) & "|"
                        SStr = SStr & LoginStore & "|"
                    End If
                Next
                If BStr <> "" Then BStr = BStr.Substring(0, BStr.Length - 1)
                If QStr <> "" Then QStr = QStr.Substring(0, QStr.Length - 1)
                If SStr <> "" Then SStr = SStr.Substring(0, SStr.Length - 1)

                Dim jsonObjectnew As New JObject()
                jsonObjectnew("BStr") = BStr
                jsonObjectnew("QStr") = QStr
                jsonObjectnew("SStr") = SStr
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/CheckQtyForSale", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    Dim Str As String = responseDictnew("message").ToString()
                    If Str <> "" Then
                        If St_StockQtyNoSale = 0 Then
                            MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                            Me.Cursor = Cursors.Arrow
                            Exit Sub
                        Else
                            Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                            Select Case result
                                Case DialogResult.Yes
                                Case DialogResult.No
                                    Me.Cursor = Cursors.Arrow
                                    Exit Sub
                            End Select
                        End If
                    End If
                End If
            End If
        End If

        Try
            Dim VID As String = LoginUser & ".Drf." & Now.Year & Now.Day & Now.Minute & Now.Second
            Dim orderList As New List(Of Dictionary(Of String, String))()
            Dim jsonObject As New JObject()
            For Each row As DataRow In dt_Src.Rows
                Dim map As New Dictionary(Of String, String)()
                map("StockName") = row("StockName").ToString()
                map("Qty") = row("Qty").ToString()
                map("BCode") = row("BCode").ToString()
                map("Catg") = row("Catg").ToString()
                map("Discount") = row("Discount").ToString()
                map("Price") = row("Price").ToString()
                map("Store") = row("Store").ToString()
                map("SaleType") = row("SaleType").ToString()
                map("UName") = row("UName").ToString()
                map("Services") = row("Services").ToString()
                map("CrStd") = row("CrStd").ToString()
                map("pSize") = row("pSize").ToString()
                map("DpyQty") = row("DpyQty").ToString()
                map("Total") = row("Total").ToString()
                map("DpyPrice") = row("DpyPrice").ToString()
                map("SUName") = row("SUName").ToString()
                orderList.Add(map)
            Next

            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LoginDate.ToString
            jsonObject("VID") = VID
            jsonObject("CID_") = CID_
            jsonObject("CName") = CName
            jsonObject("drfType") = drfType.ToString

            jsonObject("address1") = JArray.FromObject(orderList)
            Dim jsonToSendnew1 As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew1 As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveDraft", jsonToSendnew1)
            If responseDictnew1.ContainsKey("message") Then
                If responseDictnew1("std") = 0 Then
                    If drfType = 0 Then
                        MsgBox("Save Draft Complete!")
                    Else
                        MsgBox("Save Order Complete!")
                    End If
                    SDgv.Rows.Clear()
                    dt_Src.Rows.Clear()
                    txtClrs_2()
                Else
                    MsgBox(responseDictnew1("message"))
                End If
            End If
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    'Public Sub UsgDmg(ByVal Std As Integer, ByVal Rmk As String, ByVal Msg As String)
    '    Me.Cursor = Cursors.WaitCursor
    '    If St_StockQtyNoSale = 0 Then
    '        If Intr_Condi = True Or SrvCloud = "f" Then
    '            Dim BStr As String = ""
    '            Dim QStr As String = ""
    '            Dim SStr As String = ""
    '            Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
    '            For Each grp In fruitGroups
    '                If grp.First().Field(Of String)("BCode").ToString <> "" Then
    '                    BStr = BStr & grp.First().Field(Of String)("BCode").ToString & "|"
    '                    QStr = QStr & grp.Sum(Function(row) row.Field(Of Double)("Qty")) & "|"
    '                    SStr = SStr & LoginStore & "|"
    '                End If
    '            Next
    '            If BStr <> "" Then BStr = BStr.Substring(0, BStr.Length - 1)
    '            If QStr <> "" Then QStr = QStr.Substring(0, QStr.Length - 1)
    '            If SStr <> "" Then SStr = SStr.Substring(0, SStr.Length - 1)
    '            Dim Str As String = GetID_to_String("SELECT  dbo.chk_sale_qty(N'" & BStr & "', '" & QStr & "', N'" & SStr & "','" & RegKey & "', '|') AS Result")
    '            If Str <> "" Then
    '                If St_StockQtyNoSale = 0 Then
    '                    MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
    '                    Me.Cursor = Cursors.Arrow
    '                    Exit Sub
    '                Else
    '                    Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                    Select Case result
    '                        Case DialogResult.Yes
    '                        Case DialogResult.No
    '                            Me.Cursor = Cursors.Arrow
    '                            Exit Sub
    '                    End Select
    '                End If
    '            End If
    '        End If
    '    End If

    '    Dim M_ As String = ""
    '    Dim Sqlite_Qry As String = ""
    '    'Dim Noti_ As String = ""
    '    Dim StUpdSqLiteOth As String = ""
    '    For i As Integer = 0 To dt_Src.Rows.Count - 1
    '        With dt_Src.Rows(i)
    '            If .Item("BCode").ToString <> "" Then
    '                Dim Get_PPrice() As String
    '                Get_PPrice = GetPPrice(.Item("BCode").ToString, .Item("Qty"), .Item("Store").ToString)
    '                M_ = M_ & "INSERT INTO TblUsgDmg (IDate,Barcode,StockName,Catg,Qty,SPrice,Store,PPrice,UName,Remark,U_Std,rKey) values ('"
    '                M_ = M_ & LoginDate & "',N'" & .Item("BCode").ToString & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("Price")
    '                M_ = M_ & "',N'" & .Item("Store").ToString & "','" & Get_PPrice(0) & "',N'" & .Item("UName").ToString & "',N'" & Rmk & "','" & Std & "','" & RegKey & "');"
    '                'Noti_ = Noti_ & .Item("StockName").ToString & " . " & .Item("Qty").ToString & ", "

    '                Dim UpdSqlite() As String
    '                UpdSqlite = UpdStock(.Item("BCode").ToString, .Item("Store").ToString, .Item("Qty"), .Item("CrStd"))
    '                StUpdSqLiteOth = StUpdSqLiteOth & UpdSqlite(1)
    '                M_ = M_ & UpdSqlite(0)
    '                Sqlite_Qry = Sqlite_Qry & UpdSqlite(1)
    '                M_ = M_ & Get_PPrice(1)
    '            End If
    '        End With
    '    Next
    '    'If Std = 1 Then
    '    '    If c_SleUse = 1 Then M_ = M_ & InsNoti("ဆိုင်သုံးစာရင်းသွင်း", LoginStore & ", Counter: " & LoginCounter & ". (" & Noti_ & ")" & Rmk)
    '    'Else
    '    '    If c_SleDmge = 1 Then M_ = M_ & InsNoti("အပျက်စာရင်းသွင်း", LoginStore & ", Counter: " & LoginCounter & ". (" & Noti_ & ")" & Rmk)
    '    'End If
    '    If Intr_Condi = True Then M_ = M_ & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '    If M_ <> "" Then
    '        If CreateTBL(M_) = True Then
    '            If Sqlite_Qry <> "" And SrvCloud = "c" Then CreateTBL_Off(Sqlite_Qry)
    '            MsgBox(Msg)
    '            SDgv.Rows.Clear()
    '            dt_Src.Rows.Clear()
    '            txtClrs_2()
    '            txtBarCode.Focus()
    '        End If
    '    End If
    '    Me.Cursor = Cursors.Arrow
    'End Sub
    Public Sub UsgDmg(ByVal Std As Integer, ByVal Rmk As String, ByVal Msg As String)

        If St_StockQtyNoSale = 0 Then
            If Intr_Condi = True Then
                Dim BStr As String = ""
                Dim QStr As String = ""
                Dim SStr As String = ""
                Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
                For Each grp In fruitGroups
                    If grp.First().Field(Of String)("BCode").ToString <> "" Then
                        BStr = BStr & grp.First().Field(Of String)("BCode").ToString & "|"
                        QStr = QStr & grp.Sum(Function(row) row.Field(Of Double)("Qty")) & "|"
                        SStr = SStr & LoginStore & "|"
                    End If
                Next
                If BStr <> "" Then BStr = BStr.Substring(0, BStr.Length - 1)
                If QStr <> "" Then QStr = QStr.Substring(0, QStr.Length - 1)
                If SStr <> "" Then SStr = SStr.Substring(0, SStr.Length - 1)

                Dim jsonObjectnew As New JObject()
                jsonObjectnew("BStr") = BStr
                jsonObjectnew("QStr") = QStr
                jsonObjectnew("SStr") = SStr
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Me.Cursor = Cursors.WaitCursor
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/CheckQtyForSale", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    Dim Str As String = responseDictnew("message").ToString()
                    If Str <> "" Then
                        If St_StockQtyNoSale = 0 Then
                            MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                            Me.Cursor = Cursors.Arrow
                            Exit Sub
                        Else
                            Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                            Select Case result
                                Case DialogResult.Yes
                                Case DialogResult.No
                                    Me.Cursor = Cursors.Arrow
                                    Exit Sub
                            End Select
                        End If
                    End If
                End If
            End If
        End If

        Try
            Dim orderList As New List(Of Dictionary(Of String, String))()
            Dim jsonObject As New JObject()
            For Each row As DataRow In dt_Src.Rows
                Dim map As New Dictionary(Of String, String)()
                map("StockName") = row("StockName").ToString()
                map("BCode") = row("BCode").ToString()
                map("Catg") = row("Catg").ToString()
                map("Qty") = row("Qty").ToString()
                map("Price") = row("Price").ToString()
                map("Store") = row("Store").ToString()
                map("UName") = row("UName").ToString()
                map("CrStd") = row("CrStd").ToString()
                orderList.Add(map)
            Next

            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LoginDate.ToString
            jsonObject("Rmk") = Rmk
            jsonObject("Std") = Std.ToString()

            jsonObject("address1") = JArray.FromObject(orderList)
            Dim jsonToSendnew1 As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew1 As Dictionary(Of String, Object) = PostJsonToApi("Sale/UsgDmg", jsonToSendnew1)
            Me.Cursor = Cursors.Arrow
            If responseDictnew1.ContainsKey("message") Then
                If responseDictnew1("std") = 0 Then
                    MsgBox(Msg)
                    SDgv.Rows.Clear()
                    dt_Src.Rows.Clear()
                    txtClrs_2()
                    txtBarCode.Focus()
                Else
                    MsgBox(responseDictnew1("message"))
                End If
            End If
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    'Public Sub StoreTransfer(ByVal FrmStore As String, ByVal ToStore As String, ByVal Rmk As String, ByVal P_Std As Boolean)
    '    Me.Cursor = Cursors.WaitCursor
    '    If Intr_Condi = True Or SrvCloud = "f" Then
    '        Dim BStr As String = ""
    '        Dim QStr As String = ""
    '        Dim SStr As String = ""
    '        Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
    '        For Each grp In fruitGroups
    '            If grp.First().Field(Of String)("BCode").ToString <> "" Then
    '                BStr = BStr & grp.First().Field(Of String)("BCode").ToString & "|"
    '                QStr = QStr & grp.Sum(Function(row) row.Field(Of Double)("Qty")) & "|"
    '                SStr = SStr & LoginStore & "|"
    '            End If
    '        Next
    '        If BStr <> "" Then BStr = BStr.Substring(0, BStr.Length - 1)
    '        If QStr <> "" Then QStr = QStr.Substring(0, QStr.Length - 1)
    '        If SStr <> "" Then SStr = SStr.Substring(0, SStr.Length - 1)
    '        '###########

    '        Dim Str As String = GetID_to_String("SELECT  dbo.chk_sale_qty(N'" & BStr & "', '" & QStr & "', N'" & SStr & "','" & RegKey & "', '|') AS Result")
    '        If Str <> "" Then
    '            If St_StockQtyNoSale = 0 Then
    '                MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
    '                Me.Cursor = Cursors.Arrow
    '                Exit Sub
    '            Else
    '                Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် Store Transfer လုပ်လျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ Transfer လုပ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                Select Case result
    '                    Case DialogResult.Yes
    '                    Case DialogResult.No
    '                        Me.Cursor = Cursors.Arrow
    '                        Exit Sub
    '                End Select
    '            End If
    '        End If
    '    End If

    '    Dim M_ As String = ""
    '    'Dim Noti_ As String = ""
    '    Dim SqLite_Sq As String = ""
    '    Dim StUpdSqLiteOth As String = ""
    '    Dim StUpdSqLiteOth_Line As String = ""
    '    Dim Tr_Str As String = ""
    '    For i As Integer = 0 To dt_Src.Rows.Count - 1
    '        With dt_Src.Rows(i)
    '            If .Item("BCode").ToString <> "" Then

    '                Dim Get_PPrice() As String
    '                Get_PPrice = GetPPrice(.Item("BCode").ToString, .Item("Qty"), .Item("Store").ToString)

    '                Dim Get_PPrice_off() As String
    '                Get_PPrice_off = GetPPrice_off(.Item("BCode").ToString, .Item("Qty"), .Item("Store").ToString)

    '                M_ = M_ & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
    '                M_ = M_ & .Item("BCode").ToString & "','" & .Item("Qty") & "','" & Get_PPrice(0) & "',N'" & ToStore & "','" & RegKey & "');"

    '                SqLite_Sq = SqLite_Sq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store) values ('"
    '                SqLite_Sq = SqLite_Sq & .Item("BCode").ToString & "','" & .Item("Qty") & "','" & Get_PPrice(0) & "','" & ToStore & "');"
    '                'End
    '                M_ = M_ & "INSERT INTO TblStockTranfer (IDate,Barcode,StockName,Catg,Qty,UName,Remark,FrmStore,ToStore,rKey,PPrice) values ('"
    '                M_ = M_ & LoginDate & "',N'" & .Item("BCode").ToString & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','" & .Item("Qty") & "',N'" & .Item("DpyQty").ToString & " " & .Item("UName").ToString
    '                M_ = M_ & "',N'" & Rmk & "',N'" & FrmStore & "',N'" & ToStore & "','" & RegKey & "','" & Get_PPrice(0) & "');"
    '                Dim Upd_SqLite() As String
    '                Upd_SqLite = UpdStock(.Item("BCode").ToString, .Item("Store").ToString, .Item("Qty"), .Item("CrStd"))
    '                M_ = M_ & Upd_SqLite(0) & Get_PPrice(1)
    '                SqLite_Sq = SqLite_Sq & Get_PPrice_off(1)

    '                StUpdSqLiteOth_Line = StUpdSqLiteOth_Line & Upd_SqLite(1)
    '                SqLite_Sq = SqLite_Sq & Upd_SqLite(1)
    '                '#############
    '                'Noti_ = Noti_ & .Item("StockName").ToString & ". " & .Item("Qty").ToString & ", "
    '                Dim StQry As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,rKey,"
    '                StQry = StQry & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,PkUName) "
    '                StQry = StQry & "Select Top(1) Barcode,StockName,Catg,'" & .Item("Qty") & "' as Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,N'" & ToStore & "' as Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,rKey,"
    '                StQry = StQry & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,PkUName  From TblStock "
    '                StQry = StQry & "Where Barcode = N'" & .Item("BCode").ToString & "' and Store = N'" & FrmStore & "' and rKey = '" & RegKey & "'"

    '                Dim uPrice As String = ""
    '                If P_Std = True Then
    '                    uPrice = TrnStr_ChPrice(.Item("BCode").ToString, FrmStore)
    '                End If

    '                Dim StUpd As String = "Update TblStock set Qty= Qty + '" & .Item("Qty") & "'" & uPrice & " Where Barcode = N'" & .Item("BCode").ToString & "' and rKey = '" &
    '                    RegKey & "' and Store = N'" & ToStore & "' and CrStd = '" & .Item("CrStd") & "';"
    '                M_ = M_ & "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock"
    '                M_ = M_ & " WHERE Barcode = N'" & .Item("BCode").ToString & "' AND rKey= '" & RegKey & "' and Store = N'" & ToStore & "' and CrStd = '" & .Item("CrStd") & "') BEGIN "
    '                M_ = M_ & StQry & "  End ELSE "
    '                M_ = M_ & StUpd

    '                Dim StQry_Syn As String = StSaveSqlite(.Item("Qty"), ToStore, FrmStore, .Item("BCode").ToString)
    '                StUpdSqLiteOth = StUpdSqLiteOth & StQry_Syn
    '                StUpdSqLiteOth = StUpdSqLiteOth & "¢Update TblStock set Qty = Qty + '" & .Item("Qty") & "'" & uPrice & " WHERE UPPER(Barcode) = UPPER('" & .Item("BCode").ToString & "') and UPPER(Store) = UPPER('" & ToStore
    '                StUpdSqLiteOth = StUpdSqLiteOth & "') and CrStd = '" & .Item("CrStd") & "';¢" & .Item("BCode").ToString & "¢" & ToStore & "¢"

    '                If GetID_to_String_off("Select Barcode From TblStock  WHERE UPPER(Barcode) = UPPER('" & .Item("BCode").ToString & "') and UPPER(Store) = UPPER('" &
    '                                       ToStore & "') and CrStd = '" & .Item("CrStd") & "'") = "" Then
    '                    SqLite_Sq = SqLite_Sq & StQry_Syn
    '                Else
    '                    SqLite_Sq = SqLite_Sq & "Update TblStock set Qty = Qty + '" & .Item("Qty") & "'" & uPrice & " WHERE UPPER(Barcode) = UPPER('" &
    '                        .Item("BCode").ToString & "') and UPPER(Store) = UPPER('" & ToStore & "') and CrStd = '" & .Item("CrStd") & "';"
    '                End If
    '            End If
    '        End With
    '    Next
    '    If Intr_Condi = True Then
    '        M_ = M_ & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '        M_ = M_ & SqLiteUpdateStock(StUpdSqLiteOth_Line, "TblStockUpd")
    '    End If
    '    'If c_SleTrans = 1 Then M_ = M_ & InsNoti("ကုန်ပစ္စည်းအပြောင်းအရွှေ့", "From: " & FrmStore & ", To: " & ToStore & ". (" & Noti_ & ")")
    '    If M_ <> "" Then
    '        If CreateTBL(M_) = True Then
    '            If SqLite_Sq <> "" And SrvCloud = "c" Then CreateTBL_Off(SqLite_Sq)
    '            MsgBox("ကုန်ပစ္စည်း ဆိုင်/ဆိုင်ခွဲပြောင်းပြီးဖြစ်ပါသည်။")
    '            SDgv.Rows.Clear()
    '            dt_Src.Rows.Clear()
    '            txtClrs_2()
    '            txtBarCode.Focus()
    '        End If
    '    End If
    '    Me.Cursor = Cursors.Arrow
    'End Sub

    Public Sub StoreTransfer(ByVal FrmStore As String, ByVal ToStore As String, ByVal Rmk As String, ByVal P_Std As Boolean)
        Me.Cursor = Cursors.WaitCursor
        If Intr_Condi = True Then
            Dim BStr As String = ""
            Dim QStr As String = ""
            Dim SStr As String = ""
            Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
            For Each grp In fruitGroups
                If grp.First().Field(Of String)("BCode").ToString <> "" Then
                    BStr = BStr & grp.First().Field(Of String)("BCode").ToString & "|"
                    QStr = QStr & grp.Sum(Function(row) row.Field(Of Double)("Qty")) & "|"
                    SStr = SStr & LoginStore & "|"
                End If
            Next
            If BStr <> "" Then BStr = BStr.Substring(0, BStr.Length - 1)
            If QStr <> "" Then QStr = QStr.Substring(0, QStr.Length - 1)
            If SStr <> "" Then SStr = SStr.Substring(0, SStr.Length - 1)

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("BStr") = BStr
            jsonObjectnew("QStr") = QStr
            jsonObjectnew("SStr") = SStr
            jsonObjectnew("RegKey") = RegKey
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/CheckQtyForSale", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                Dim Str As String = responseDictnew("message").ToString()
                If Str <> "" Then
                    If St_StockQtyNoSale = 0 Then
                        MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                        Me.Cursor = Cursors.Arrow
                        Exit Sub
                    Else
                        Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် Store Transfer လုပ်လျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ Transfer လုပ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        Select Case result
                            Case DialogResult.Yes
                            Case DialogResult.No
                                Me.Cursor = Cursors.Arrow
                                Exit Sub
                        End Select
                    End If
                End If
            End If

        End If
        Try
            Dim orderList As New List(Of Dictionary(Of String, String))()
            Dim jsonObject As New JObject()
            For Each row As DataRow In dt_Src.Rows
                Dim map As New Dictionary(Of String, String)()
                map("StockName") = row("StockName").ToString()
                map("BCode") = row("BCode").ToString()
                map("Catg") = row("Catg").ToString()
                map("Qty") = row("Qty").ToString()
                map("DpyQty") = row("DpyQty").ToString()
                map("UName") = row("UName").ToString()
                map("Store") = row("Store").ToString()
                map("CrStd") = row("CrStd").ToString()
                orderList.Add(map)
            Next
            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LoginDate.ToString
            jsonObject("ToStore") = ToStore
            jsonObject("FrmStore") = FrmStore
            jsonObject("Rmk") = Rmk
            jsonObject("ToStore") = ToStore
            If P_Std Then
                jsonObject("P_Std") = 1
            Else
                jsonObject("P_Std") = 0
            End If


            jsonObject("address1") = JArray.FromObject(orderList)
            Dim jsonToSendnew1 As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew1 As Dictionary(Of String, Object) = PostJsonToApi("Sale/StoreTransfer", jsonToSendnew1)
            Me.Cursor = Cursors.Arrow
            If responseDictnew1.ContainsKey("message") Then
                If responseDictnew1("std") = 0 Then
                    MsgBox("ကုန်ပစ္စည်း ဆိုင်/ဆိုင်ခွဲပြောင်းပြီးဖြစ်ပါသည်။")
                    SDgv.Rows.Clear()
                    dt_Src.Rows.Clear()
                    txtClrs_2()
                    txtBarCode.Focus()
                Else
                    MsgBox(responseDictnew1("message"))
                End If
            End If
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    'Private Function StSaveSqlite(ByVal qty As Double, ByVal tStore As String, ByVal fStore As String, ByVal bCode As String) As String
    '    Dim StQry_Syn As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,"
    '    StQry_Syn = StQry_Syn & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,D1,D2,D3,D4,Price,FPrice,PkUName,SrtSName) values ('"

    '    Dim ds As New DataSet
    '    ds = New DataSet()
    '    Dim da As SQLiteDataAdapter
    '    Dim strQuery As String = "Select Barcode,StockName,Catg,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,"
    '    strQuery = strQuery & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,D1,D2,D3,D4,Price,FPrice,PkUName  From TblStock As S "
    '    strQuery = strQuery & "  WHERE UPPER(Barcode) = UPPER('" & bCode & "') and UPPER(Store) = UPPER('" & fStore & "') LIMIT 1"
    '    da = New SQLiteDataAdapter(strQuery, con_off)
    '    da.Fill(ds, "A")
    '    If ds.Tables("A").Rows().Count > 0 Then
    '        With ds.Tables("A").Rows(0)
    '            StQry_Syn = StQry_Syn & .Item("Barcode").ToString & "','" & .Item("StockName").ToString & "','" & .Item("Catg").ToString & "','" & qty & "','" & .Item("SPrice1") & "','" & .Item("SPrice2") & "','" & .Item("SPrice3") & "','"
    '            StQry_Syn = StQry_Syn & .Item("SPrice4") & "','" & .Item("DSP1") & "','" & .Item("DSP2") & "','" & .Item("DSP3") & "','" & .Item("DSP4") & "','" & .Item("Reorder") & "','" & tStore & "','" & .Item("UName") & "','"
    '            StQry_Syn = StQry_Syn & .Item("FSPrice1") & "','" & .Item("FSPrice2") & "','" & .Item("FSPrice3") & "','" & .Item("FSPrice4") & "','" & .Item("CrStd") & "','" & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','"
    '            StQry_Syn = StQry_Syn & .Item("PkSale4") & "','" & .Item("FPkSale1") & "','" & .Item("FPkSale2") & "','" & .Item("FPkSale3") & "','" & .Item("FPkSale4") & "','" & .Item("PackSize") & "','" & .Item("D1") & "','"
    '            StQry_Syn = StQry_Syn & .Item("D2") & "','" & .Item("D3") & "','" & .Item("D4") & "','" & .Item("Price") & "','" & .Item("FPrice") & "','" & .Item("PkUName") & "','" & MMWords(.Item("StockName").ToString) & "');"
    '        End With
    '        Return StQry_Syn
    '    Else
    '        Return ""
    '    End If
    'End Function
    'Private Function TrnStr_ChPrice(ByVal bCode As String, ByVal fStore As String) As String
    '    Dim rtn As String = ""
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    Dim Sq As String = "SELECT Top(1) SPrice1,SPrice2,SPrice3,SPrice4,FSPrice1,FSPrice2,FSPrice3,FSPrice4," &
    '        "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4 FROM TblStock " &
    '     "Where Barcode = N'" & bCode & "' and Store = N'" & fStore & "' and rKey = '" & RegKey & "'"
    '    da = New SqlDataAdapter(Sq, conn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows().Count > 0 Then
    '        With ds.Tables("E").Rows(0)
    '            rtn = rtn & ",SPrice1 = '" & .Item("SPrice1") & "',SPrice2 = '" & .Item("SPrice2") & "',SPrice3 = '" & .Item("SPrice3") & "',SPrice4 = '" & .Item("SPrice4")
    '            rtn = rtn & "',FSPrice1 = '" & .Item("FSPrice1") & "',FSPrice2 = '" & .Item("FSPrice2") & "',FSPrice3 = '" & .Item("FSPrice3") & "',FSPrice4 = '" & .Item("FSPrice4")
    '            rtn = rtn & "',PkSale1 = '" & .Item("PkSale1") & "',PkSale2 = '" & .Item("PkSale2") & "',PkSale3 = '" & .Item("PkSale3") & "',PkSale4 = '" & .Item("PkSale4")
    '            rtn = rtn & "',FPkSale1 = '" & .Item("FPkSale1") & "',FPkSale2 = '" & .Item("FPkSale2") & "',FPkSale3 = '" & .Item("FPkSale3") & "',FPkSale4 = '" & .Item("FPkSale4") & "'"
    '        End With
    '    End If
    '    Return rtn
    'End Function

    Public Sub CallSaveDraft(ByVal val As String, ByVal odType As String, ByVal d_cid As String)
        Try
            dt_Src.Rows.Clear()
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = val
            jsonObject("OdType") = odType
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_2("Sale/GetCallSaveDraft", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            If dt.Rows().Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    With dt.Rows(j)
                        dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("StockName").ToString, .Item("Qty"),
                                  .Item("BCode").ToString, .Item("Catg").ToString, .Item("Discount"), .Item("Price"), .Item("Store").ToString, .Item("SaleType").ToString, .Item("UName").ToString,
                                  .Item("Services").ToString, .Item("CrStd"), .Item("pSize"), .Item("DpyQty"), .Item("Total"), .Item("DpyPrice"), .Item("SUName")})
                    End With
                Next
                If (odType = "1") Then
                    MsgBox("Order Call Complete")
                Else
                    MsgBox("Draft Call Complete")
                End If
                AddingToDgv()
                txtClrs_2()
                GetTota()
            End If
            Dim c_ As Integer = ChangeNumber(d_cid)
            If c_ > 0 Then
                CustID = c_
                lbl_CustomerName.Text = GetID_to_String_off("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1")
                Btn_New.BackgroundImage = My.Resources.added_customer
            Else
                CustID = ""
                CustName = ""
                lbl_CustomerName.Text = ""
                Btn_New.BackgroundImage = My.Resources.add_customer
            End If
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    'Public Sub CallSaveDraft(ByVal val As String, ByVal odType As String, ByVal d_cid As String) 'ByVal CName As String,
    '    Me.Cursor = Cursors.WaitCursor
    '    Dim M_ As String = ""
    '    Dim StUpdSqLiteOth As String = ""
    '    Dim Sqlite_Qry As String = ""
    '    dt_Src.Rows.Clear()
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlDataAdapter("SELECT * FROM TblSSaveDraft As S Where VrNo = N'" & val & "' and rKey = '" & RegKey & "'", conn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows().Count > 0 Then
    '        For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '            With ds.Tables("E").Rows(j)
    '                dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("StockName").ToString, .Item("Qty"),
    '                          .Item("BCode").ToString, .Item("Catg").ToString, .Item("Discount"), .Item("Price"), .Item("Store").ToString, .Item("SaleType").ToString, .Item("UName").ToString,
    '                          .Item("Services").ToString, .Item("CrStd"), .Item("pSize"), .Item("DpyQty"), .Item("Total"), .Item("DpyPrice"), .Item("SUName")})

    '                If (odType = "1") Then
    '                    StUpdSqLiteOth = StUpdSqLiteOth & "UPDATE TblStock SET Qty=Qty + '" & .Item("Qty") & "' WHERE UPPER(Barcode) = UPPER('" & .Item("BCode").ToString &
    '                        "') and UPPER(Store) = UPPER('" & .Item("Store").ToString & "') and CrStd = '" & .Item("CrStd") & "';" ' UpdSqlite(1)

    '                    M_ = M_ & "UPDATE TblStock SET Qty= Qty + '" & .Item("Qty") & "' WHERE Barcode = N'" & .Item("BCode").ToString & "' and Store = N'" & .Item("Store").ToString &
    '                        "' and rKey = '" & RegKey & "' and CrStd = '" & .Item("CrStd") & "';" 'UpdSqlite(0)

    '                    Sqlite_Qry = Sqlite_Qry & "UPDATE TblStock SET Qty=Qty + '" & .Item("Qty") & "' WHERE UPPER(Barcode) = UPPER('" & .Item("BCode").ToString &
    '                        "') and UPPER(Store) = UPPER('" & .Item("Store").ToString & "') and CrStd = '" & .Item("CrStd") & "';" 'UpdSqlite(1)
    '                End If

    '            End With
    '        Next
    '        If (odType = "1") Then
    '            M_ = M_ & "Delete From TblSSaveDraft Where VrNo = N'" & val & "' and rKey = '" & RegKey & "';"
    '            If Intr_Condi = True And StUpdSqLiteOth <> "" Then M_ = M_ & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '            If M_ <> "" Then
    '                If CreateTBL(M_) = True Then
    '                    If Sqlite_Qry <> "" And SrvCloud = "c" Then CreateTBL_Off(Sqlite_Qry)
    '                    AddingToDgv()
    '                    txtClrs_2()
    '                    GetTota()
    '                    MsgBox("Order Call Complete")
    '                End If
    '            End If
    '        Else
    '            CreateTBL("Delete From TblSSaveDraft Where VrNo = N'" & val & "' and rKey = '" & RegKey & "'")
    '            AddingToDgv()
    '            txtClrs_2()
    '            GetTota()
    '            MsgBox("Draft Call Complete")
    '        End If
    '    End If

    '    Dim c_ As Integer = ChangeNumber(d_cid)
    '    If c_ > 0 Then
    '        CustID = c_
    '        lbl_CustomerName.Text = GetID_to_String_off("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1")
    '        Btn_New.BackgroundImage = My.Resources.added_customer
    '    Else
    '        CustID = ""
    '        CustName = ""
    '        lbl_CustomerName.Text = ""
    '        Btn_New.BackgroundImage = My.Resources.add_customer
    '    End If
    '    Me.Cursor = Cursors.Arrow
    'End Sub

    Public Sub AddingToDgv()
        Try
            SDgv.Rows.Clear()
            For j As Integer = 0 To dt_Src.Rows.Count - 1
                SDgv.Rows.Add()
                With SDgv.Rows(j)
                    .Cells(0).Value = j + 1
                    .Cells(1).Value = dt_Src.Rows(j).Item("BCode")
                    .Cells(2).Value = dt_Src.Rows(j).Item("StockName")
                    .Cells(3).Value = dt_Src.Rows(j).Item("DpyQty")
                    .Cells(4).Value = dt_Src.Rows(j).Item("UName")
                    .Cells(5).Value = dt_Src.Rows(j).Item("DpyPrice")
                    Dim DRate As Double = ((dt_Src.Rows(j).Item("Price") * ChangeNumber(dt_Src.Rows(j).Item("Discount").ToString)) / 100) 'Item("Discount")
                    .Cells(6).Value = DRate * dt_Src.Rows(j).Item("Qty")
                    .Cells(7).Value = dt_Src.Rows(j).Item("Total")
                    .Cells(8).Value = dt_Src.Rows(j).Item("Services")
                    .Cells(9).Value = dt_Src.Rows(j).Item("Qty")
                    .Cells(10).Value = dt_Src.Rows(j).Item("Price")
                    .Cells(11).Value = dt_Src.Rows(j).Item("Total") - (DRate * dt_Src.Rows(j).Item("Qty"))
                    .Cells(12).Value = dt_Src.Rows(j).Item("pSize")
                    'pSize
                    .Cells(0).ReadOnly = True
                    .Cells(1).ReadOnly = True
                    .Cells(2).ReadOnly = True
                    .Cells(3).ReadOnly = False
                    .Cells(4).ReadOnly = True
                    .Cells(5).ReadOnly = True
                    .Cells(6).ReadOnly = True
                    .Cells(7).ReadOnly = True
                    .Cells(8).ReadOnly = True
                    .Cells(9).ReadOnly = True
                    .Cells(10).ReadOnly = True
                    .Cells(11).ReadOnly = True
                    .Cells(12).ReadOnly = True
                End With
            Next
            If dt_Src.Rows.Count > 0 Then
                SDgv.Rows(dt_Src.Rows.Count - 1).Cells(3).Style.BackColor = Color.FromArgb(255, 255, 192)
            Else
                SDgv.Rows(0).Cells(3).Style.BackColor = Color.FromArgb(255, 255, 192)
            End If
            GetTota()

        Catch ex As Exception
            'MsgBox("error. " & ex.Message)
        End Try
    End Sub

    Public Function GetVrNo(ByVal i_Std As Integer)
        Dim CaNo As String = ""
        If LoginStore.Count > 1 Then
            'CaNo = LoginStore.Substring(LoginStore.Count - 3, 3)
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
        Dim Pre_ As String = ""
        Try
            If i_Std = 1 Then
                'Dim a As String = "Select Top(1) StartNum,CONVERT(varchar(10), GETDATE(), 23) AS FormattedDateTime  From  TblStore  Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'"
                Dim g1 As Integer = 0
                Dim g2 As String = Today.ToString("yyyy-MM-dd")
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("LoginStore") = LoginStore
                Dim jsonToSend As String = jsonObject.ToString()
                Me.Cursor = Cursors.WaitCursor
                Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/GetVrNo_2", jsonToSend)
                Me.Cursor = Cursors.Arrow
                If api.Success Then
                    g1 = ChangeNumber(api.val_1)
                    g2 = api.val_2
                End If
                StVr = g1 + 1 ' ChangeNumber(get2(0)) + 1
                'LoginDate = g2 ' get2(1)
                If St_BackDateSale = 1 Then LoginDate = g2
                'Dim get2() As String = GetString_to_2Val(a)
                'StVr = ChangeNumber(get2(0)) + 1
                'If St_BackDateSale = 1 Then LoginDate = get2(1)
            Else
                StVr = GetString_to_ID_off("Select StartNum From  TblStore  Where  Store = '" & LoginStore & "' LIMIT 1") + 1
                Pre_ = "off."
            End If
        Catch ex As Exception
            Pre_ = "off."
        End Try
        Return Pre_ & LoginDate & "." & AcNo & "." & Now.TimeOfDay.Hours & Now.TimeOfDay.Minutes & Now.TimeOfDay.Seconds & "." & CaNo & "." & StVr
    End Function
    'Private Function NotiFroSalePrice(ByVal BCode As String, ByVal Store As String, ByVal Stype As String, ByVal pack As Integer) As Double
    '    Dim Q_Sp As Double = 0
    '    Dim pkSale As Double = 0

    '    Dim ds As New DataSet
    '    ds = New DataSet() ' Yadanar minimart  09-5098535 အတွက် ပြင်ထား
    '    If SrvCloud = "f" Then
    '        Dim da As SqlDataAdapter
    '        Dim strQuery As String = "Barcode = N'" & BCode & "' and Store = N'" & Store & "'"
    '        da = New SqlDataAdapter("Select Top(1) * From TblStock Where " & strQuery, conn)
    '        da.Fill(ds, "A")
    '    Else
    '        Dim da As SQLiteDataAdapter
    '        Dim strQuery As String = "UPPER( Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & Store & "') LIMIT 1"
    '        da = New SQLiteDataAdapter("Select * From TblStock Where " & strQuery, con_off)
    '        da.Fill(ds, "A")
    '    End If
    '    If ds.Tables("A").Rows().Count > 0 Then
    '        With ds.Tables("A").Rows(0)
    '            StockCur_Std = .Item("CrStd")
    '            Select Case Stype
    '                Case "လက်လီ"
    '                    Q_Sp = .Item("SPrice1")
    '                    pkSale = .Item("PkSale1")
    '                    If StockCur_Std = 1 Then
    '                        If Std_Currency <> "" Then
    '                            Q_Sp = .Item("FSPrice1") * Currency_Rate
    '                            pkSale = .Item("FPkSale1") * Currency_Rate
    '                        End If
    '                    End If
    '                Case "လက်ကား ၁"
    '                    pkSale = .Item("PkSale2")
    '                    Q_Sp = .Item("SPrice2")
    '                    If StockCur_Std = 1 Then
    '                        If Std_Currency <> "" Then
    '                            Q_Sp = .Item("FSPrice2") * Currency_Rate
    '                            pkSale = .Item("FPkSale2") * Currency_Rate
    '                        End If
    '                    End If
    '                Case "လက်ကား ၂"
    '                    pkSale = .Item("PkSale3")
    '                    Q_Sp = .Item("SPrice3")
    '                    If StockCur_Std = 1 Then
    '                        If Std_Currency <> "" Then
    '                            Q_Sp = .Item("FSPrice3") * Currency_Rate
    '                            pkSale = .Item("FPkSale3") * Currency_Rate
    '                        End If
    '                    End If
    '                Case "လက်ကား ၃"
    '                    pkSale = .Item("PkSale4")
    '                    Q_Sp = .Item("SPrice4")
    '                    If StockCur_Std = 1 Then
    '                        If Std_Currency <> "" Then
    '                            Q_Sp = .Item("FSPrice4") * Currency_Rate
    '                            pkSale = .Item("FPkSale4") * Currency_Rate
    '                        End If
    '                    End If
    '                Case "လက်ဆောင်"
    '                    Q_Sp = .Item("SPrice1")
    '                    pkSale = .Item("PkSale1")
    '                    If StockCur_Std = 1 Then
    '                        If Std_Currency <> "" Then
    '                            Q_Sp = .Item("FSPrice1") * Currency_Rate
    '                            pkSale = .Item("FPkSale1") * Currency_Rate
    '                        End If
    '                    End If
    '            End Select
    '        End With
    '    End If

    '    If pack > 0 Then
    '        Return pkSale
    '    Else
    '        Return Q_Sp
    '    End If
    'End Function

    'Public Sub SaveSale(ByVal P_lbl() As String, ByVal P_Dta() As String, ByVal P_Vr() As String, ByVal CrdPurchase As Integer, ByVal InAmt_ As Double, ByVal Prt As Boolean, ByVal PrtPrv As Boolean, ByVal CashType As String) ', ByVal SPName As String) ', ByVal CDis_ As Double)
    '    txtBarCode.Enabled = False
    '    Try
    '        If IsConnectedToInternet() = False And SrvCloud = "c" And Intr_Condi = True Then
    '            Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းလုပ်မည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            Select Case result
    '                Case DialogResult.Yes
    '                    Intr_Condi = False
    '                    UC_ShopClose.Close_ShopFunction()
    '                Case DialogResult.No
    '                    Exit Sub
    '            End Select
    '        End If
    '        NotiFOC = ""
    '        NotiSalePEdit = ""
    '        NotiReorder = ""
    '        NotiQty = ""
    '        Prt_Vr_DGV_2.Rows.Clear()
    '        Prt_Vr_DGV.Rows.Clear()
    '        Dim STime As String = Now.TimeOfDay().ToString()
    '        Dim SaleType As Integer = 1
    '        If Intr_Condi = False Then SaleType = 2
    '        P_Vr(3) = GetVrNo(SaleType)
    '        'New Adding
    '        If CrdPurchase > 0 Then
    '            If P_Vr(0) = "" Then
    '                Dim ds As New DataSet
    '                If SrvCloud = "f" Then
    '                    Dim da As SqlDataAdapter
    '                    da = New SqlDataAdapter("Select Top(1) CName,PhNo,Address,ISNULL(Town,'') as Town From TblCProfile Where AID = '" & CrdPurchase & "'", conn)
    '                    da.Fill(ds, "E")
    '                Else
    '                    Dim da As SQLiteDataAdapter
    '                    da = New SQLiteDataAdapter("Select CName,PhNo,Address,IFNULL(Town,'') as Town From TblCProfile Where AID = '" & CrdPurchase & "' LIMIT 1", con_off)
    '                    da.Fill(ds, "E")
    '                End If
    '                If ds.Tables("E").Rows.Count > 0 Then
    '                    P_Vr(0) = ds.Tables("E").Rows(0).Item("CName").ToString
    '                    P_Vr(1) = ds.Tables("E").Rows(0).Item("Address").ToString
    '                    P_Vr(2) = ds.Tables("E").Rows(0).Item("PhNo").ToString
    '                    P_Vr(8) = ds.Tables("E").Rows(0).Item("Town").ToString
    '                End If
    '            End If
    '        End If
    '        'End Adding

    '        Me.Cursor = Cursors.WaitCursor
    '        Dim T_Per As Double = 0
    '        Dim Di As Double = ChangeNumber(P_Dta(1))
    '        Dim SrvStd As Boolean = False

    '        Dim Online_Sale As String = ""
    '        Dim Offline_Sale As String = ""
    '        Dim Offline_Sale2 As String = ""
    '        Dim Sqlite_Qry As String = ""
    '        Dim StUpdSqLiteOth As String = ""
    '        For i As Integer = 0 To dt_Src.Rows.Count - 1
    '            With dt_Src.Rows(i)
    '                Dim M_ As String = ""
    '                Dim DlyDRate As Double = ((.Item("Price") * ChangeNumber(.Item("Discount").ToString)) / 100)
    '                Dim DlyTotal As String = ""
    '                Dim DlyDisAmt As String = Tp(DlyDRate * .Item("Qty"))
    '                If DoDisEnter = True Then
    '                    DlyTotal = Tp(.Item("Price") * .Item("Qty"))
    '                Else
    '                    DlyTotal = Tp(.Item("Total") - (DlyDRate * .Item("Qty")))
    '                End If
    '                M_ = M_ & "INSERT INTO TblRePrint (Description,Qty,Price,Amount,VrNo,DTime,CName,CAddress,CPh,STotal,Discount,Tax,Services,Total,Cash,Reamin,PrvAmt"
    '                M_ = M_ & ",L_STotal,L_Discount,L_Tax,L_Services,L_Total,L_Cash,L_Reamin,L_PrvAmt,Cashier,L_TRemAmt,TRemAmt,DisAmt,Change,L_Change,rpType,rKey,x_VrIn3inRemark) values (N'"
    '                M_ = M_ & .Item("StockName").ToString & "',N'" & .Item("DpyQty").ToString & "',N'" & Tp(.Item("DpyPrice")) & "',N'"
    '                M_ = M_ & DlyTotal & "',N'" & P_Vr(3) & "',N'" & P_Vr(4) & "',N'" & P_Vr(0) & "',N'" & P_Vr(1) & "',N'" & P_Vr(2) & "',N'"
    '                M_ = M_ & P_Dta(0) & "',N'" & P_Dta(1) & "',N'" & P_Dta(2) & "',N'" & P_Dta(3) & "',N'" & P_Dta(4) & "',N'" & P_Dta(5) & "',N'" & P_Dta(6) & "',N'" & P_Dta(7) & "',N'"
    '                M_ = M_ & P_lbl(0) & "',N'" & P_lbl(1) & "',N'" & P_Vr(6) & "',N'" & .Item("UName").ToString & "',N'" & P_lbl(4) & "',N'" & P_lbl(5) & "',N'" & P_lbl(6) & "',N'" & P_lbl(7) & "',N'" & P_Vr(5)
    '                M_ = M_ & "',N'" & P_lbl(8) & "',N'" & P_Dta(8) & "','" & DlyDisAmt & "',N'" & P_Dta(9) & "',N'" & P_lbl(9) & "','Pc','" & RegKey & "',N'" & x_VrIn3inRemarkStr & "');"
    '                Dim Get_PPrice() As String
    '                Dim gPPriceLP As String = ""
    '                If .Item("BCode").ToString <> "" Then
    '                    gPPriceLP = "(Select Top(1) Case When Price > 0 Then Price else FPrice * " & Currency_Rate &
    '                        " END  From TblPurchase Where  Barcode = N'" & .Item("BCode").ToString &
    '                        "' and rKey = '" & RegKey & "'  Order By AID DESC)"

    '                    If SaleType = 1 Or SrvCloud = "f" Then
    '                        Get_PPrice = GetPPrice(.Item("BCode").ToString, .Item("Qty"), .Item("Store").ToString)
    '                    Else
    '                        Get_PPrice = GetPPrice_off(.Item("BCode").ToString, .Item("Qty"), .Item("Store").ToString)
    '                    End If
    '                Else
    '                    ReDim Get_PPrice(2)
    '                    Get_PPrice(0) = "0"
    '                    Get_PPrice(1) = ""
    '                    gPPriceLP = "'0'"
    '                End If

    '                Dim gPPrice As String = "'" & Get_PPrice(0) & "'"
    '                If ChangeNumber(Get_PPrice(0)) = 0 And .Item("BCode").ToString <> "" Then
    '                    gPPrice = "(Select Top(1) Case When Price > 0 Then Price else FPrice * " & Currency_Rate &
    '                        " END  From TblPurchase Where  Barcode = N'" & .Item("BCode").ToString &
    '                        "' and rKey = '" & RegKey & "' Order By AID DESC)"
    '                End If

    '                Dim DRate As Double = ((.Item("Price") * ChangeNumber(.Item("Discount").ToString)) / 100) 'Item("Discount")
    '                Dim TxRate As Double = 0
    '                'Dim NotiPk As Integer = 0
    '                Dim OUnit_ As String = .Item("SUName").ToString
    '                'If ChangeNumber(.Item("pSize").ToString) > 0 Then NotiPk = 1
    '                Dim s_paid_c As Double = 0
    '                If CrdPurchase > 0 And i = 0 And InAmt_ > 0 Then s_paid_c = InAmt_
    '                M_ = M_ & "INSERT INTO TblSale (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,CID,Discount,SaleType,PPrice,Tax,UName,RQty,RQtyRcd,RDateRcd," &
    '                    "CashType,ChCustomer,Counter,Cashier,rKey,SPName,VrPaid,Town,PPriceLP) values ('"
    '                M_ = M_ & LoginDate & "',N'" & P_Vr(3) & "',N'" & .Item("BCode").ToString & "',N'" & .Item("StockName").ToString &
    '                    "',N'" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("Price")
    '                M_ = M_ & "',N'" & .Item("Store").ToString & "','" & CrdPurchase & "','" & DRate & "',N'" & .Item("SaleType").ToString & "'," & gPPrice & ",'"
    '                M_ = M_ & TxRate & "',N'" & OUnit_ & "','0','','',N'" & CashType & "',N'" & P_Vr(0) & ", " & P_Vr(2) & ", " & P_Vr(8) & "',N'" & LoginCounter &
    '                    "',N'" & LoginUser & "','" & RegKey & "',N'" & Selected_SalePerson & "','" & s_paid_c & "',N'" & P_Vr(8) & "'," & gPPriceLP & ");"
    '                M_ = M_ & "Update TblSale Set VrPaid = '0'  Where Counter IS NULL and rKey = '" & RegKey & "';"

    '                If .Item("Services").ToString = "1" Then
    '                    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) SName FROM TblServices"
    '                    M_ = M_ & " WHERE SName = N'" & .Item("StockName").ToString & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblServices (SName,Price,UName,rKey) values (N'"
    '                    M_ = M_ & .Item("StockName").ToString & "','" & .Item("Price") & "',N'" & .Item("UName").ToString & "','" & RegKey & "') End;"

    '                    'ToSave SQLite
    '                    Dim Std As String = GetID_to_String_off("SELECT SName FROM TblServices  WHERE UPPER(SName )= UPPER('" & .Item("StockName").ToString & "') LIMIT 1")
    '                    If Std = "" Then
    '                        Sqlite_Qry = Sqlite_Qry & "INSERT INTO TblServices (SName,Price,UName) values ('" & .Item("StockName").ToString & "','" & .Item("Price").ToString & "','" & .Item("UName").ToString & "');"
    '                    End If
    '                    SrvStd = True
    '                End If

    '                Dim Upd_Stock() As String
    '                Upd_Stock = UpdStock(.Item("BCode").ToString, .Item("Store").ToString, .Item("Qty"), .Item("CrStd"))

    '                Dim Upd_Stock_off() As String
    '                Upd_Stock_off = UpdStock_Off(.Item("BCode").ToString, .Item("Store").ToString, .Item("Qty"), .Item("CrStd"))
    '                StUpdSqLiteOth = StUpdSqLiteOth & Upd_Stock_off(1)
    '                Online_Sale = Online_Sale & M_ & Upd_Stock(0) & Get_PPrice(1)
    '                Offline_Sale = Offline_Sale & M_
    '                Offline_Sale2 = Offline_Sale2 & Upd_Stock(0) & "§" & .Item("Qty").ToString & "§" & .Item("BCode").ToString & "£"
    '                Sqlite_Qry = Sqlite_Qry & Upd_Stock_off(1)
    '                If SaleType = 2 Then Sqlite_Qry = Sqlite_Qry & Get_PPrice(1)
    '            End With
    '        Next

    '        Dim Abt As String = "ကုန်ရောင်းမှ ရငွေ"
    '        Dim O_ As String = "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Edit_Std,InOutType,Store,CashType,rKey,sTime) values ('"
    '        O_ = O_ & LoginDate & "',N'" & P_Vr(3) & "','" & InAmt_ & "','0','0','0','0','0','0','" & CrdPurchase & "',N'" & Abt & "','','0','0','1','2',N'" & LoginStore & "',N'" & CashType & "','" & RegKey & "','" & STime & "');"
    '        O_ = O_ & "Update TblStore Set StartNum = StartNum + '1' where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "';"
    '        Sqlite_Qry = Sqlite_Qry & "Update TblStore Set StartNum = StartNum + '1' where  Store = '" & LoginStore & "';"

    '        If Selected_SalePerson <> "" Then
    '            Dim chk_Stock As String = GetID_to_String_off("SELECT SPName FROM TblSaleInSP WHERE SPName = '" & Selected_SalePerson & "'")
    '            If (chk_Stock = "") Then
    '                O_ = O_ & "IF NOT EXISTS (SELECT Top(1) SPName FROM TblSaleInSP" &
    '                  " WHERE SPName = N'" & Selected_SalePerson & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblSaleInSP (SPName,rKey) values (N'" &
    '                Selected_SalePerson & "','" & RegKey & "') End;"
    '                Sqlite_Qry = Sqlite_Qry & "Insert Into TblSaleInSP (SPName) Values ('" & Selected_SalePerson & "');"
    '            End If
    '        End If

    '        Online_Sale = Online_Sale & O_
    '        Online_Sale = Online_Sale & InOut_Qry(InAmt_, 0, "ကုန်ရောင်း vr. no. " & P_Vr(3), "", CashType, P_Vr(3), STime)

    '        Offline_Sale = Offline_Sale & O_
    '        Offline_Sale = Offline_Sale & InOut_Qry(InAmt_, 0, "ကုန်ရောင်း vr. no. " & P_Vr(3), "", CashType, P_Vr(3), STime)

    '        Dim CompleteStd As Boolean = False
    '        If SrvCloud = "f" Then
    '            CompleteStd = CreateTBL(Online_Sale)
    '        Else
    '            Select Case SaleType
    '                Case 1
    '                    If IsConnectedToInternet() = True Then
    '                        If isShowLocalQty Then Online_Sale = Online_Sale & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '                        CompleteStd = DoSaleProcedure(Online_Sale, P_Vr(3))
    '                        Try
    '                            If CompleteStd = False Then 'DoSaleProcedure Process မပြီးရင်  TblOffSale2 save စစ်ဆေးနိုင်ရန်အတွက်
    '                                Dim SqLiteSave As String = "INSERT INTO TblOffSale2 (IDate,SvData,SvData2,VrNo) values ('" &
    '                                    Today.Date & "',""" & Offline_Sale & """,""" & Offline_Sale2 & """,'" & P_Vr(3) & "')"
    '                                CreateTBL_Off(SqLiteSave)
    '                            End If
    '                        Catch ex As Exception

    '                        End Try
    '                    Else
    '                        CompleteStd = False
    '                    End If
    '                Case 2
    '                    Dim SqLiteSave As String = "INSERT INTO TblOffSale (IDate,SvData,SvData2,VrNo) values ('" & Today.Date & "',""" & Offline_Sale & """,""" & Offline_Sale2 & """,'" & P_Vr(3) & "')"
    '                    CompleteStd = CreateTBL_Off(SqLiteSave)
    '                    Dim offQy As String = InOut_OffSale(InAmt_, 0, "ကုန်ရောင်း vr. no. " & P_Vr(0), "Offline Sale", CashType, P_Vr(3))
    '                    CreateTBL_Off(offQy)
    '                Case 3
    '                    Exit Sub
    '            End Select
    '        End If
    '        'When online sale false to off sale
    '        If SaleType = 1 And CompleteStd = False And SrvCloud = "c" Then
    '            Dim SqLiteSave As String = "INSERT INTO TblOffSale (IDate,SvData,SvData2,VrNo) values ('" & Today.Date & "',""" & Offline_Sale & """,""" & Offline_Sale2 & """,'" & P_Vr(3) & "')"
    '            CompleteStd = CreateTBL_Off(SqLiteSave)
    '            OffLineSale_have = 2
    '        End If
    '        'end 
    '        If CompleteStd = True Then
    '            If SrvCloud = "c" Then
    '                If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
    '            End If

    '            If Prt = True Then
    '                AddToVrDGV()
    '                Global_Print(P_lbl, P_Dta, P_Vr, x_VrPrtCopy, PrtPrv, x_PrinterName, x_CrPrintVrSize, P_Vr(0), "")
    '            End If

    '            Me.Cursor = Cursors.Arrow
    '            AutoCloseMsgBox.ShowMessage("Sale Complete!", "Message!", 1)
    '            SDgv.Rows.Clear()
    '            dt_Src.Rows.Clear()

    '            DoDisEnter = False
    '            txtClrs_2()
    '            txtPrice.Text = "0"
    '            txtQty.Text = "1"
    '            txtItDiscount.Text = "0"
    '            NotiFOC = ""
    '            NotiSalePEdit = ""
    '            FrmSaleDiscount.lblSubTotal.Text = "0"
    '            FrmSaleDiscount.txtDiscount.Text = "0"
    '            FrmSaleDiscount.txtDisP.Text = "0"
    '            If SrvStd = True Then
    '                LoadSrvName() 'Net
    '            End If

    '            If SrvCloud = "c" And Std_Currency <> "" Then
    '                Currency_Rate = GetString_to_Double_off("Select  Amt From TblCurrency Order by AID DESC LIMIT 1")
    '                Currency_AID = GetString_to_ID_off("Select AID From TblCurrency Order by AID DESC LIMIT 1")
    '            End If

    '            If SaleType = 1 And SrvCloud = "c" Then
    '                If SrvLogin = False Then
    '                    Dim ChkInt As String = ChkLoginUserStd()
    '                    If ChkInt <> "" Then
    '                        MsgBox(ChkInt)
    '                        End
    '                    End If
    '                    If OffLineSale_have = 2 Then
    '                        UC_Shop.OffSaleTimer.Start()
    '                    End If
    '                End If
    '            End If
    '        End If
    '    Catch Ex As Exception
    '        MsgBox("Internet connection error. " & Ex.Message)
    '        Me.Cursor = Cursors.Arrow
    '    End Try

    '    txtBarCode.Enabled = True
    '    txtBarCode.Select()
    '    txtBarCode.Focus()
    'End Sub

    Public Sub SaveSale(ByVal P_lbl() As String, ByVal P_Dta() As String, ByVal P_Vr() As String, ByVal CrdPurchase As Integer, ByVal InAmt_ As Double, ByVal Prt As Boolean, ByVal PrtPrv As Boolean, ByVal CashType As String) ', ByVal SPName As String) ', ByVal CDis_ As Double)
        txtBarCode.Enabled = False
        Try
            If IsConnectedToInternet() = False And Intr_Condi = True Then
                Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းလုပ်မည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                Select Case result
                    Case DialogResult.Yes
                        Intr_Condi = False
                        UC_ShopClose.Close_ShopFunction()
                    Case DialogResult.No
                        Exit Sub
                End Select
            End If
            NotiFOC = ""
            NotiSalePEdit = ""
            NotiReorder = ""
            NotiQty = ""
            Prt_Vr_DGV_2.Rows.Clear()
            Prt_Vr_DGV.Rows.Clear()
            Dim STime As String = Now.TimeOfDay().ToString()
            Dim SaleType As Integer = 1
            If Intr_Condi = False Then SaleType = 2
            P_Vr(3) = GetVrNo(SaleType)
            'New Adding
            If CrdPurchase > 0 Then
                If P_Vr(0) = "" Then
                    Dim ds As New DataSet
                    'If SrvCloud = "f" Then
                    '    Dim da As SqlDataAdapter
                    '    da = New SqlDataAdapter("Select Top(1) CName,PhNo,Address,ISNULL(Town,'') as Town From TblCProfile Where AID = '" & CrdPurchase & "'", conn)
                    '    da.Fill(ds, "E")
                    'Else
                    Dim da As SQLiteDataAdapter
                        da = New SQLiteDataAdapter("Select CName,PhNo,Address,IFNULL(Town,'') as Town From TblCProfile Where AID = '" & CrdPurchase & "' LIMIT 1", con_off)
                        da.Fill(ds, "E")
                    'End If
                    If ds.Tables("E").Rows.Count > 0 Then
                        P_Vr(0) = ds.Tables("E").Rows(0).Item("CName").ToString
                        P_Vr(1) = ds.Tables("E").Rows(0).Item("Address").ToString
                        P_Vr(2) = ds.Tables("E").Rows(0).Item("PhNo").ToString
                        P_Vr(8) = ds.Tables("E").Rows(0).Item("Town").ToString
                    End If
                End If
            End If
            'End Adding
            Me.Cursor = Cursors.WaitCursor
            Dim T_Per As Double = 0
            Dim Di As Double = ChangeNumber(P_Dta(1))
            Dim SrvStd As Boolean = False

            Dim Online_Sale As String = ""
            Dim Offline_Sale As String = ""
            'Dim Offline_Sale2 As String = ""
            Dim Sqlite_Qry As String = ""
            Dim StUpdSqLiteOth As String = ""

            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()
            For i As Integer = 0 To dt_Src.Rows.Count - 1
                With dt_Src.Rows(i)
                    '========================================
                    Dim map As New Dictionary(Of String, String)()
                    map("Price") = .Item("Price").ToString()
                    map("Qty") = .Item("Qty").ToString()
                    map("Discount") = .Item("Discount").ToString()
                    map("Total") = .Item("Total").ToString()
                    map("StockName") = .Item("StockName").ToString()
                    map("DpyQty") = .Item("DpyQty").ToString()
                    map("DpyPrice") = .Item("DpyPrice").ToString()
                    map("UName") = .Item("UName").ToString()
                    map("BCode") = .Item("BCode").ToString()
                    map("Store") = .Item("Store").ToString()
                    map("Catg") = .Item("Catg").ToString()
                    map("SaleType") = .Item("SaleType").ToString()
                    map("CrStd") = .Item("CrStd").ToString()
                    map("Services") = .Item("Services").ToString()
                    map("SUName") = .Item("SUName").ToString()

                    If .Item("Services").ToString = "1" Then
                        Dim Std As String = GetID_to_String_off("SELECT SName FROM TblServices  WHERE UPPER(SName )= UPPER('" & .Item("StockName").ToString & "') LIMIT 1")
                        If Std = "" Then
                            Sqlite_Qry = Sqlite_Qry & "INSERT INTO TblServices (SName,Price,UName) values ('" & .Item("StockName").ToString & "','" & .Item("Price").ToString & "','" & .Item("UName").ToString & "');"
                        End If
                        SrvStd = True
                    End If
                    orderListnew.Add(map)
                End With
            Next

            If Selected_SalePerson <> "" Then
                Dim chk_Stock As String = GetID_to_String_off("SELECT SPName FROM TblSaleInSP WHERE SPName = '" & Selected_SalePerson & "'")
                If (chk_Stock = "") Then
                    Sqlite_Qry = Sqlite_Qry & "Insert Into TblSaleInSP (SPName) Values ('" & Selected_SalePerson & "');"
                End If
            End If
            Sqlite_Qry = Sqlite_Qry & "Update TblStore Set StartNum = StartNum + '1' where  Store = '" & LoginStore & "';"
            '==========================
            jsonObjectnew("RegKey") = RegKey
            If DoDisEnter Then
                jsonObjectnew("DoDisEnter") = "1"
            Else
                jsonObjectnew("DoDisEnter") = "0"
            End If
            jsonObjectnew("x_VrIn3inRemarkStr") = x_VrIn3inRemarkStr
            jsonObjectnew("Currency_Rate") = Currency_Rate
            jsonObjectnew("CrdPurchase") = CrdPurchase
            jsonObjectnew("InAmt_") = InAmt_
            jsonObjectnew("LoginDate") = LoginDate.ToString()
            jsonObjectnew("CashType") = CashType
            jsonObjectnew("LoginCounter") = LoginCounter
            jsonObjectnew("LoginUser") = LoginUser
            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("Ctr_Section_AID") = Ctr_Section_AID.ToString()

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
            '==========================
            Dim CompleteStd As Boolean = False
            'If SrvCloud = "f" Then
            '    CompleteStd = CreateTBL(Online_Sale)
            'Else
            Select Case SaleType
                    Case 1
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveSale", jsonToSendnew)
                        If responseDictnew.ContainsKey("message") Then
                            CompleteStd = responseDictnew("std")
                        End If
                        'If IsConnectedToInternet() = True Then
                        '    If isShowLocalQty Then Online_Sale = Online_Sale & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
                        '    CompleteStd = DoSaleProcedure(Online_Sale, P_Vr(3))
                        '    Try
                        '        If CompleteStd = False Then 'DoSaleProcedure Process မပြီးရင်  TblOffSale2 save စစ်ဆေးနိုင်ရန်အတွက်
                        '            Dim SqLiteSave As String = "INSERT INTO TblOffSale2 (IDate,SvData,SvData2,VrNo) values ('" &
                        '                Today.Date & "',""" & Offline_Sale & """,""" & Offline_Sale2 & """,'" & P_Vr(3) & "')"
                        '            CreateTBL_Off(SqLiteSave)
                        '        End If
                        '    Catch ex As Exception

                        '    End Try
                        'Else
                        '    CompleteStd = False
                        'End If
                    Case 2
                        'Dim SqLiteSave As String = "INSERT INTO TblOffSale (IDate,SvData,SvData2,VrNo) values ('" & Today.Date & "',""" & Offline_Sale & """,""" & Offline_Sale2 & """,'" & P_Vr(3) & "')"
                        'CompleteStd = CreateTBL_Off(SqLiteSave)
                        'Dim offQy As String = InOut_OffSale(InAmt_, 0, "ကုန်ရောင်း vr. no. " & P_Vr(0), "Offline Sale", CashType, P_Vr(3))
                        'CreateTBL_Off(offQy)
                        CompleteStd = SaveOfflineSale(jsonToSendnew, "TblOffSale")
                    Case 3
                        Exit Sub
                End Select
                'End If
                'When online sale false to off sale
                If SaleType = 1 And CompleteStd = False Then
                CompleteStd = SaveOfflineSale(jsonToSendnew, "TblOffSale")
                OffLineSale_have = 2
            End If

            'If SaleType = 1 And CompleteStd = False And SrvCloud = "c" Then
            '    Dim SqLiteSave As String = "INSERT INTO TblOffSale (IDate,SvData,SvData2,VrNo) values ('" & Today.Date & "',""" & Offline_Sale & """,""" & Offline_Sale2 & """,'" & P_Vr(3) & "')"
            '    CompleteStd = CreateTBL_Off(SqLiteSave)
            '    OffLineSale_have = 2
            'End If
            'end 
            If CompleteStd = True Then
                'If SrvCloud = "c" Then
                If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
                'End If
                If Prt = True Then
                    AddToVrDGV()
                    Global_Print(P_lbl, P_Dta, P_Vr, x_VrPrtCopy, PrtPrv, x_PrinterName, x_CrPrintVrSize, P_Vr(0), "")
                End If
                Me.Cursor = Cursors.Arrow
                AutoCloseMsgBox.ShowMessage("Sale Complete!", "Message!", 1)
                SDgv.Rows.Clear()
                dt_Src.Rows.Clear()

                DoDisEnter = False
                txtClrs_2()
                txtPrice.Text = "0"
                txtQty.Text = "1"
                txtItDiscount.Text = "0"
                NotiFOC = ""
                NotiSalePEdit = ""
                FrmSaleDiscount.lblSubTotal.Text = "0"
                FrmSaleDiscount.txtDiscount.Text = "0"
                FrmSaleDiscount.txtDisP.Text = "0"
                If SrvStd = True Then
                    LoadSrvName() 'Net
                End If

                If Std_Currency <> "" Then
                    Currency_Rate = GetString_to_Double_off("Select  Amt From TblCurrency Order by AID DESC LIMIT 1")
                    Currency_AID = GetString_to_ID_off("Select AID From TblCurrency Order by AID DESC LIMIT 1")
                End If

                If SaleType = 1 Then
                    If SrvLogin = False Then
                        Dim ChkInt As String = ChkLoginUserStd()
                        If ChkInt <> "" Then
                            MsgBox(ChkInt)
                            End
                        End If
                        If OffLineSale_have = 2 Then
                            UC_Shop.OffSaleTimer.Start()
                        End If
                    End If
                End If
            End If
        Catch Ex As Exception
            MsgBox("Internet connection error. " & Ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try

        txtBarCode.Enabled = True
        txtBarCode.Select()
        txtBarCode.Focus()
    End Sub


    'Private Function InOut_OffSale(ByVal InAmt As Double, ByVal OutAmt As Double, ByVal Abt As String, ByVal Rmk As String, ByVal CaBk As String, ByVal VrNo As String) As String
    '    Dim M_ As String = "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime,CashType,VrNo,SOpStd,OpAmt,ExtAmt,Ctr_Section_AID) values ('"
    '    M_ = M_ & LoginDate & "','" & LoginCounter & "','" & LoginUser & "','" & LoginStore & "','" & InAmt & "','" & OutAmt & "','" & Abt & "','" & Rmk & "','','','" & CaBk & "','" & VrNo
    '    M_ = M_ & "','1','0','0','" & Ctr_Section_AID & "');"
    '    Return M_
    'End Function
    'Private Function GetPPrice(ByVal SName As String, ByVal Qty As Double, ByVal Sro As String) As Array
    '    Dim RtnLst() As String
    '    ReDim RtnLst(1)
    '    Dim Rtn As String = "Delete From TblPurchasePrice Where Qty <= 0 and rKey = '" & RegKey & "';"
    '    Dim RtnPrice As Double = 0
    '    Dim LoopCount As Double = 0
    '    Dim OQty As Double = Qty
    '    Dim da1 As SqlDataAdapter
    '    Dim ds1 As New DataSet
    '    Dim Sq_ As String = "Select Qty,AID,ISNULL(Price,0) as Price from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & Sro & "' Order By AID ASC"
    '    da1 = New SqlDataAdapter(Sq_, conn)
    '    da1.Fill(ds1, "F")
    '    If ds1.Tables("F").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
    '            If OQty > 0 Then
    '                If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
    '                    RtnPrice += ds1.Tables("F").Rows(i).Item("Price") * OQty
    '                    LoopCount += OQty
    '                    If ds1.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    If ds1.Tables("F").Rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Qty - '" & OQty & "' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    If LoopCount <> 0 Then
    '                        RtnLst(0) = RtnPrice / LoopCount
    '                    Else
    '                        RtnLst(0) = RtnPrice
    '                    End If
    '                    RtnLst(1) = Rtn
    '                    Return RtnLst
    '                Else
    '                    If ds1.Tables("F").Rows(i).Item("Qty") > 0 Then
    '                        RtnPrice += ds1.Tables("F").Rows(i).Item("Price") * ds1.Tables("F").Rows(i).Item("Qty")
    '                        LoopCount += ds1.Tables("F").Rows(i).Item("Qty")
    '                        OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
    '                    End If
    '                    Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                End If
    '            Else
    '                If LoopCount <> 0 Then
    '                    RtnLst(0) = RtnPrice / LoopCount
    '                Else
    '                    RtnLst(0) = RtnPrice
    '                End If
    '                Return RtnLst
    '            End If
    '        Next
    '    Else
    '        RtnLst(0) = GetString_to_Double("Select Top(1) Price From TblPurchase Where  Barcode = N'" & SName & "' and rKey = '" & RegKey & "' and Price > 0 Order By AID DESC")
    '        RtnLst(1) = Rtn
    '        Return RtnLst
    '    End If
    '    If OQty > 0 Then
    '        If RtnPrice = 0 Then RtnPrice = GetString_to_Double("Select Top(1) Price From TblPurchase Where  Barcode = N'" & SName & "' and rKey = '" & RegKey & "' and Price > 0 Order By AID DESC")
    '        If LoopCount <> 0 Then
    '            RtnLst(0) = RtnPrice / LoopCount
    '        Else
    '            RtnLst(0) = RtnPrice
    '        End If
    '        RtnLst(1) = Rtn
    '    End If
    '    Return RtnLst
    'End Function
    'Private Function GetPPrice_off(ByVal SName As String, ByVal Qty As Double, ByVal Sro As String) As Array
    '    Dim RtnLst() As String
    '    ReDim RtnLst(1)
    '    RtnLst(0) = GetString_to_Double_off("Select Top(1) Price from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "')and UPPER(Store) = UPPER('" & Sro & "') Order By AID DESC")
    '    RtnLst(1) = ""
    '    Return RtnLst
    'End Function

    'Private Function UpdStock(ByVal BCode As String, ByVal St As String, ByVal Qty As Double, ByVal CrStd As Integer) As Array
    '    Dim RtnLst() As String
    '    ReDim RtnLst(2)
    '    Dim Sq_ As String = "Select Top(1) Qty,AID from TblStock Where Barcode = N'" & BCode & "' and Store = N'" & St & "' and rKey = '" & RegKey & "' and CrStd = '" & CrStd & "' Order By AID ASC"
    '    RtnLst(0) = "UPDATE TblStock SET Qty= Qty - '" & Qty & "' WHERE Barcode = N'" & BCode & "' and Store = N'" & St & "' and rKey = '" & RegKey & "' and CrStd = '" & CrStd & "';"
    '    RtnLst(1) = "UPDATE TblStock SET Qty=Qty - '" & Qty & "' WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & St & "') and CrStd = '" & CrStd & "';"
    '    RtnLst(2) = Sq_
    '    Return RtnLst
    'End Function
    'Private Function UpdStock_Off(ByVal BCode As String, ByVal St As String, ByVal Qty As Double, ByVal CrStd As Integer) As Array
    '    Dim RtnLst() As String
    '    ReDim RtnLst(2)
    '    RtnLst(0) = "UPDATE TblStock SET Qty= Qty - '" & Qty & "' WHERE Barcode = '" & BCode & "' and Store = '" & St & "' and rKey = '" & RegKey & "' and CrStd = '" & CrStd & "';"
    '    RtnLst(1) = "UPDATE TblStock SET Qty=Qty - '" & Qty & "' WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & St & "') and CrStd = '" & CrStd & "';"
    '    RtnLst(2) = ""
    '    Return RtnLst
    'End Function
    Public Sub SetServices(ByVal Qty As Double, ByVal SvName As String, ByVal Sprice As Double, ByVal Uit As String, ByVal D_ As Double) ', ByVal Store_ As String)
        Dim Sale_Type As String = "လက်လီ"
        Select Case Cbo_SType.Text
            Case "လက်ကား ၁"
                Sale_Type = "လက်ကား ၁"
            Case "လက်ကား ၂"
                Sale_Type = "လက်ကား ၂"
            Case "လက်ကား ၃"
                Sale_Type = "လက်ကား ၃"
            Case "လက်ဆောင်"
                Sale_Type = "လက်ဆောင်"
        End Select
        SaveToDt(Qty, SvName, "", "Services", Sprice, Sale_Type, Uit, "1", 0, D_, 0, Sprice, Uit)
        MainClrs()
    End Sub
    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.TextChanged
        Dim clm As String = ""
        Dim sg As String = ""
        If lblSearchSign.Text = "Barcode" Then
            clm = "Barcode"
        Else
            clm = "SrtSName"
            sg = "%"
        End If
        If txtBarCode.Text <> "" Then
            Panel3.Visible = True
            'If SrvCloud = "f" Then
            '    Find_List(clm & " like N'" & txtBarCode.Text & "%' and Store = N'" & LoginStore & "' order by  " & clm)
            'Else
            Find_List("UPPER(" + clm + ") like UPPER('" & sg & txtBarCode.Text & "%') and UPPER(Store) = UPPER('" & LoginStore & "') order by " + clm)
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
            '    da = New SqlDataAdapter("Select Top(100) * From TblStock Where " & v1, conn)
            '    da.Fill(ds, "A")
            'Else
            Dim q As String = "CAST(Qty AS TEXT) as Qty"
                If isShowLocalQty = False Then
                    q = "'Qty' as Qty"
                End If
                Dim ad_ As String = ",SPrice1, SPrice2,SPrice3, SPrice4, DSP1, DSP2, DSP3, DSP4, UName, FSPrice1, FSPrice2, FSPrice3, FSPrice4, CrStd, D1, D2, D3, D4, PkSale1, PkSale2, PkSale3, PkSale4, 
                  FPkSale1, FPkSale2, FPkSale3, FPkSale4, PackSize"
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Barcode,StockName,Catg,Store,CrStd," & q & ad_ & " From TblStock Where " & v1 & " LIMIT 100", con_off)
                da.Fill(ds, "A")
            'End If

            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("Catg").ToString
                        DataGridView2.Rows(j).Cells(3).Value = .Item("Qty")
                        DataGridView2.Rows(j).Cells(4).Value = .Item("Store").ToString
                        Dim Str() As String = SelectSPrice(.Item("CrStd")).Split("/")
                        If .Item("CrStd") = 1 And Std_Currency <> "" Then
                            DataGridView2.Rows(j).Cells(5).Value = .Item(Str(0)) * Currency_Rate
                            DataGridView2.Rows(j).Cells(6).Value = .Item(Str(1)) * Currency_Rate
                        Else
                            DataGridView2.Rows(j).Cells(5).Value = .Item(Str(0))
                            DataGridView2.Rows(j).Cells(6).Value = .Item(Str(1))
                        End If
                        DataGridView2.Rows(j).Cells(7).Value = .Item(Str(2))
                        DataGridView2.Rows(j).Height = 25
                        'j += 1
                    End With
                Next
            Else
                Panel3.Visible = False
            End If

            If St_itmPackSize = 0 Then
                DataGridView2.Columns(6).Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
            'If ex.Message = "unable to open database file" Then
            '    ReConnecting()
            'End If
        End Try
    End Sub
    Private Function SelectSPrice(ByVal CStd As Integer) As String
        'FSPrice1,PkSale1,D1
        Select Case Cbo_SType.Text
            Case "လက်လီ"
                If CStd = 1 And Std_Currency <> "" Then
                    Return "FSPrice1/PkSale1/D1"
                Else
                    Return "SPrice1/FPkSale1/D1"
                End If

            Case "လက်ကား ၁"
                If CStd = 1 And Std_Currency <> "" Then
                    Return "FSPrice2/PkSale2/D2"
                Else
                    Return "SPrice2/FPkSale2/D2"
                End If

            Case "လက်ကား ၂"
                If CStd = 1 And Std_Currency <> "" Then
                    Return "FSPrice3/PkSale3/D3"
                Else
                    Return "SPrice3/FPkSale3/D3"
                End If

            Case "လက်ကား ၃"
                If CStd = 1 And Std_Currency <> "" Then
                    Return "FSPrice4/PkSale4/D4"
                Else
                    Return "SPrice4/FPkSale4/D4"
                End If
            Case "လက်ဆောင်"
                If CStd = 1 And Std_Currency <> "" Then
                    Return "FSPrice1/PkSale1/D1"
                Else
                    Return "SPrice1/FPkSale1/D1"
                End If
            Case Else
                Return "SPrice1/PkSale1/D1"
        End Select
    End Function
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        Try
            txtBarCode.Text = DataGridView2.CurrentRow.Cells(0).Value
            txtBarCode.Focus()
        Catch ex As Exception
        End Try
        Panel3.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtBarCode.Text = DataGridView2.CurrentRow.Cells(0).Value
                    txtBarCode.Focus()
                Catch ex As Exception
                End Try
                Panel3.Visible = False
            Case Keys.Up
                If Panel3.Visible = True And DataGridView2.RowCount > 1 And DataGridView2.CurrentRow.Index = 0 Then
                    txtBarCode.Focus()
                End If
        End Select
    End Sub
    Public Shared Sub CustSale()
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        If Intr_Condi = True Then
            If CustID = "" Then
                Btn_New.BackgroundImage = My.Resources.add_customer
                CustID = ""
                CustName = ""
                lbl_CustomerName.Text = ""
                FrmAddCustomerList.ShowDialog()
                If CustID <> "" Then
                    lbl_CustomerName.Text = CustName
                    Btn_New.BackgroundImage = My.Resources.added_customer
                Else
                    MsgBox("ဝယ်သူအမည် ရွေးချယ်ပါ။")
                    Exit Sub
                End If
            End If
        Else
            MsgBox("Offline အရောင်းတွင် အကြွေးဖြင့်ရောင်းမရပါ")
        End If

        If Intr_Condi = True Then
            With FrmSaleCustomer2
                .txtSubTotal.Text = FrmSaleDiscount.lblSubTotal.Text
                .txtDiscount.Text = FrmSaleDiscount.txtDiscount.Text
                .txtDisP.Text = "0" 'UCSaleOut.lbl_DisP.Text
                .txtTotal.Text = tx_Total.Text
                .txtCash.Text = "0"
                .txtRemain.Text = "0"
                .txtTotalRemain.Text = "0"
                .ShowDialog()
            End With
        Else
            MsgBox("Offline အရောင်းတွင် အကြွေးဖြင့်ရောင်းမရပါ")
        End If
    End Sub

    Private Sub chkQty_CheckedChanged(sender As Object, e As EventArgs) Handles chkQty.CheckedChanged
        txtQty.Enabled = chkQty.Checked
    End Sub
    Private Sub chkEditPrice_CheckedChanged(sender As Object, e As EventArgs) Handles chkEditPrice.CheckedChanged
        txtPrice.Enabled = chkEditPrice.Checked
    End Sub
    Private Sub DataGridView1_EditingControlShowing(sender As System.Object, e As DataGridViewEditingControlShowingEventArgs) 'Handles SDgv.EditingControlShowing
        If DgvEdit = False Then
            Dim tb As TextBox = CType(e.Control, TextBox)
            AddHandler tb.PreviewKeyDown, AddressOf TextBox_PreviewKeyDown
            'AddHandler tb.TextChanged, AddressOf txt_TextChanged
            DgvEdit = True
        End If
    End Sub
    Private Sub TextBox_PreviewKeyDown(ByVal sender As Object, ByVal e As PreviewKeyDownEventArgs)
        If e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Return Then
            Dim txt As TextBox = DirectCast(sender, TextBox)
            Dim Ss As String = txt.Text.Trim()
            If Ss <> "" Then
                Edit_Qty(Ss)
            End If
            SDgv.EndEdit()
            GetTota()
            txtBarCode.Focus()
        End If
    End Sub
    Private Sub Edit_Qty(ByVal q As String)
        Try
            Dim RtQt As Double = ChangeNumber(q)
            Dim bCode As String = SDgv.CurrentRow.Cells(1).Value
            Dim cPrc As Double = ChangeNumber(SDgv.CurrentRow.Cells(5).Value)
            Dim pSize As Double = ChangeNumber(SDgv.CurrentRow.Cells(12).Value)
            If RtQt > 0 Then
                EditSaleDgv(bCode, RtQt, cPrc, pSize)
            Else
                DelSaleDgv(bCode, cPrc, pSize)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub EditSaleDgv(ByVal b_Code As String, ByVal EQt As Double, ByVal Price As Double, ByVal pz As Double)
        If LoginStore = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If

        Dim qy As String = " BCode = '" & b_Code & "' and DpyPrice = '" & Price & "' and pSize = '" & pz & "'"
        If b_Code = "" Then qy = " StockName = '" & SDgv.CurrentRow.Cells(2).Value.ToString & "' and DpyPrice = '" & Price & "'"
        Dim DpyUnit As String = ""
        Dim rows As DataRow() = dt_Src.Select(qy)
        If rows.Count > 0 Then
            Dim OQty As Double = 0
            Dim Pk As Double = rows(0).Item("pSize")
            If Pk > 0 Then
                OQty = EQt * Pk
            Else
                OQty = EQt
            End If
            rows(0).Item("DpyQty") = EQt
            rows(0).Item("Qty") = OQty
            rows(0).Item("Total") = EQt * rows(0).Item("DpyPrice")

            With SDgv.CurrentRow
                .Cells(3).Value = EQt
                .Cells(9).Value = OQty
                .Cells(7).Value = EQt * rows(0).Item("DpyPrice")
                Dim DRate As Double = ((rows(0).Item("Price") * ChangeNumber(rows(0).Item("Discount").ToString)) / 100) 'Item("Discount")
                .Cells(11).Value = (EQt * rows(0).Item("DpyPrice")) - (DRate * OQty)
            End With
            AddingToDgv()
        Else
            MsgBox("ပြင်မရပါ")
            Exit Sub
        End If
    End Sub
    Private Sub DelSaleDgv(ByVal b_Code As String, ByVal Price As Double, ByVal pz As Double)
        For Each row As DataRow In dt_Src.Rows
            If row.Item("BCode") = b_Code And row.Item("DpyPrice") = Price And row.Item("pSize") = pz Then
                dt_Src.Rows.Remove(row)
                SDgv.Rows.Remove(SDgv.CurrentRow)
                'AddingToDgv()
                For i As Integer = 0 To SDgv.Rows.Count - 1
                    SDgv.Rows(i).Cells(0).Value = i + 1
                Next
                Exit Sub
            End If
        Next
    End Sub

    Private Sub UCSale_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        Dim p_ As Integer = 0
        If chkQty.Checked = True Then p_ = 1

        Dim e_ As Integer = 0
        If chkEditPrice.Checked = True Then e_ = 1
        Dim q_ As String = "Update TblConfig Set Valx = '" & p_ & "' Where Title = 'SaleChkQty';Update TblConfig Set Valx = '" & e_ & "' Where Title = 'SaleChkPrice';"
        CreateTBL_Off(q_)

        CtrlRemove()
    End Sub
    Private Sub UCSaleFuel_Enter(sender As Object, e As EventArgs) Handles Me.Enter
        CtrlAdd()
    End Sub
    Private Sub LoadQtyChk()
        Dim ckQty_ As Integer = GetString_to_ID_off("Select Valx From TblConfig Where Title = 'SaleChkQty' LIMIT 1")
        If ckQty_ > 0 Then
            chkQty.Checked = True
        Else
            chkQty.Checked = False
        End If
        Dim ckPrc_ As Integer = GetString_to_ID_off("Select Valx From TblConfig Where Title = 'SaleChkPrice' LIMIT 1")
        If ckPrc_ > 0 Then
            chkEditPrice.Checked = True
        Else
            chkEditPrice.Checked = False
        End If
    End Sub

    Private Sub btnFresh_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles btnFresh.LinkClicked
        'GetStockUpdateApi()
    End Sub
    Private Sub CkDownToSqLite()
        Try
            Dim pName As String = "Download_stock_for_own"
            Dim psList() As Process
            psList = Process.GetProcesses()
            For Each p As Process In psList
                If (pName = p.ProcessName) Then
                    MsgBox("Cloud မှ Data များ Local Database အတွင်း Download လုပ်နေသောကြောင့် ခဏစောင့်ပေးပါ။")
                    Exit Sub
                End If
            Next p
        Catch ex As Exception
        End Try
        MsgBox("Refesh သို့မဟုတ် ကိုနိပ်ပါ Barcode အား Register ထည့်သွင်းထားခြင်းမရှိပါ")
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs)
        FrmSerchStockItem.ShowDialog()
    End Sub

    Private Sub BtnNew_Click(sender As Object, e As EventArgs) Handles BtnNew.Click
        Btn_New.BackgroundImage = My.Resources.add_customer
        CustID = ""
        lbl_CustomerName.Text = ""
        CustName = ""
        FrmAddCustomerList.ShowDialog()
        If CustID <> "" Then
            lbl_CustomerName.Text = CustName
            Btn_New.BackgroundImage = My.Resources.added_customer
        End If
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If (SearchType) Then
            PictureBox2.BackgroundImage = My.Resources.bcode
            SearchType = False
            lblSearchSign.Text = "Barcode"
        Else
            SearchType = True
            PictureBox2.BackgroundImage = My.Resources.shortname
            lblSearchSign.Text = "Short name"
        End If
    End Sub
    'ClickMe
    Private Sub DataGridView2_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
        e.RowIndex >= 0 Then
                Dim bcode As String = DataGridView2.CurrentRow.Cells(0).Value.ToString
                Dim sto As String = DataGridView2.CurrentRow.Cells(4).Value.ToString
                'Dim std As String = DataGridView2.CurrentRow.Cells(3).Value.ToString
                If (e.ColumnIndex = 3) Then '(std = "Qty") And
                    'Dim slite As String = ""
                    Dim qt As Double = 0
                    Me.Cursor = Cursors.WaitCursor
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("rkey") = RegKey
                    jsonObjectnew("bcode") = bcode
                    jsonObjectnew("LoginStore") = sto
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/GetStockQtyInSaleDgv", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        Dim Out_Amt As String = responseDictnew("message").ToString()
                        qt = ChangeNumber(Out_Amt)
                    End If
                    'Dim qt As Double = GetString_to_Double("Select Qty from TblStock   where Barcode = N'" & bcode & "' and rKey = '" + RegKey + "' and Store = N'" & LoginStore & "'")
                    Me.Cursor = Cursors.Arrow
                    DataGridView2.CurrentRow.Cells(3).Value = qt
                    'CreateTBL_Off("Update TblStock set Qty = '" & qt & "' Where Barcode = '" & bcode & "' and Store = '" & sto & "'")
                End If
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

End Class
