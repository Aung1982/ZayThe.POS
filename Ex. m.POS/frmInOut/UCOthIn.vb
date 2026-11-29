Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UCOthIn
    Public Shared U As UCOthIn
    Public Shared Dgv_Cust As DataGridView
    Public Shared Dgv_ByVr As DataGridView
    Public Shared DoSle As String
    Public Shared lbl_YaAmt As Label
    Public Shared Pnl_SupCust As Panel
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()

        cboType.SelectedIndex = 0
        cboOption.SelectedIndex = 0
        lbl_YaAmt.Text = "0"
        cboName.Visible = False
        txtSCName.Visible = True
        cboName.Text = ""
        txtSCName.Text = ""
        cboName.DataSource = About_Table
        cboName.DisplayMember = "Abt"
        Pnl_SupCust = Me.PnlSupCust
        Pnl_SupCust.Visible = False

        lblCustTitle.Visible = True
        cboType.Visible = True
        lblName.Text = "ဖေါက်သည်"
        lblReamin.Visible = True
        txtRemain.Visible = True

        FrmFindInAmt.cboCust.DataSource = AllLoadCust()
        FrmFindInAmt.cboCust.DisplayMember = "CName"

        If x_VrInPoint = True Then
            Dgv_Cust.Columns(3).DefaultCellStyle.Format = "N2"
            Dgv_Cust.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_Cust.Columns(5).DefaultCellStyle.Format = "N2"

            Dgv_ByVr.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_ByVr.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_ByVr.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_ByVr.Columns(8).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Cust.Columns(3).DefaultCellStyle.Format = "N0"
            Dgv_Cust.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_Cust.Columns(5).DefaultCellStyle.Format = "N0"

            Dgv_ByVr.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_ByVr.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_ByVr.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_ByVr.Columns(8).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Private Sub UCOthIn_Load(sender As Object, e As EventArgs) Handles Me.Load
        Pnl_SupCust = Me.PnlSupCust
        lbl_YaAmt = Me.lblTotal
        Dgv_Cust = Me.DgvCust
        Dgv_ByVr = Me.DGVSale2
        DesignDGV(Dgv_Cust)
        DesignDGV(Dgv_ByVr)
        Dgv_Cust.Location = New Point(1, 154)
        Dgv_Cust.Width = 1091
        Dgv_Cust.Height = 455
        '1089, 455
        Dgv_ByVr.Location = New Point(1, 154)
        Dgv_ByVr.Width = 1091
        Dgv_ByVr.Height = 455

        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("ဘောက်ချာလိုက်ငွေချေရန်", Nothing, New EventHandler(AddressOf PaidByVr))
        MenuStrip2.Items.Add("ဘောက်ချာလိုက် ပေးငွေစာရင်းပြင်ရန်", Nothing, New EventHandler(AddressOf EditByVr))
        MenuStrip2.Hide()
        AddHandler Dgv_ByVr.MouseClick, AddressOf DataGridView2_MouseClick

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ဝင်ငွေ ပြင်ရန်", Nothing, New EventHandler(AddressOf EditInAmt))
        MenuStrip1.Items.Add("ဝင်ငွေ ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelInAmt))
        MenuStrip1.Hide()

        AddHandler Dgv_Cust.MouseClick, AddressOf DataGridView1_MouseClick
        txtSDate.Text = LoginDate
        'PnlAll.Visible = True
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select Store From TblStore", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
            da.Fill(ds, "A")
        'End If

        FrmCPaidByVr.cboStation.DataSource = ds.Tables("A")
        FrmCPaidByVr.cboStation.DisplayMember = "Store"
        FrmCPaidByVr.cboStation.SelectedIndex = 0

        Pnl_SupCust.Location = New Point(txtSCName.Location.X, txtSCName.Location.Y + 33)
        Pnl_SupCust.Visible = False
    End Sub
    Private Sub EditByVr()
        MenuStrip2.Hide()
        Try
            Dim CAID_ As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(10).Value.ToString)
            If CAID_ = 0 Then
                MsgBox("Invalid Customer!")
                Exit Sub
            End If
            If Dgv_ByVr.CurrentRow.Cells(2).Value.ToString = "" Then
                MsgBox("Invalid Vr No.!")
                Exit Sub
            End If
            Dim CAmt As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(6).Value.ToString)
            Dim PAmt As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(7).Value.ToString)
            Dim BAmt As Double = CAmt - PAmt
            If BAmt > 0 Then
                With FrmCEditByVr
                    .txtTotal.Text = CAmt
                    .txtPaidAmt.Text = PAmt
                    .txtOrgPaidAmt.Text = PAmt
                    .txtVr.Text = Dgv_ByVr.CurrentRow.Cells(2).Value
                    .txtSDt.Text = Dgv_ByVr.CurrentRow.Cells(1).Value
                    .txtSStore.Text = Dgv_ByVr.CurrentRow.Cells(9).Value
                    .CAID.Text = CAID_
                    'Dim da As SqlDataAdapter
                    'Dim ds As New DataSet
                    'Dim Qry As String = "Select Top(1) AID,CName,PhNo,Address from TblCProfile As S Where rKey = '" & RegKey & "' and AID = N'" & CAID_ & "'"
                    'da = New SqlDataAdapter(Qry, conn)
                    'da.Fill(ds, "E")

                    Dim jsonObject As New JObject()
                    jsonObject("RegKey") = RegKey
                    jsonObject("AID") = CAID_
                    Dim jsonToSend As String = jsonObject.ToString()
                    Dim dt As DataTable
                    Me.Cursor = Cursors.WaitCursor
                    Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/GetCustomerProfileInSale", jsonToSend)
                    Me.Cursor = Cursors.Arrow
                    If api.Success Then
                        dt = api.Table
                    Else
                        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                        Exit Sub
                    End If

                    If dt.Rows().Count > 0 Then
                        .txtAddress.Text = dt.Rows(0).Item("Address").ToString
                        .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                        .txtCName.Text = dt.Rows(0).Item("CName").ToString
                    Else
                        .CAID.Text = ""
                        .txtCName.Text = ""
                        .txtPhNo.Text = ""
                        .txtAddress.Text = ""
                        MsgBox("Invalid Customer!")
                        Exit Sub
                    End If
                    .ShowDialog()
                End With
            Else
                MsgBox("Invalid Qty!")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub PaidByVr()
        MenuStrip2.Hide()
        Try
            Dim CAID_ As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(10).Value.ToString)
            If CAID_ = 0 Then
                MsgBox("Invalid Customer!")
                Exit Sub
            End If
            If Dgv_ByVr.CurrentRow.Cells(2).Value.ToString = "" Then
                MsgBox("Invalid Vr No.!")
                Exit Sub
            End If
            Dim CAmt As Double = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(6).Value.ToString)
            Dim PAmt As Double = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(7).Value.ToString)
            Dim BAmt As Double = CAmt - PAmt
            If BAmt > 0 Then
                With FrmCPaidByVr
                    .txtCash.Text = "0" 'Dgv_ByVr.CurrentRow.Cells(3).Value
                    .txtRAmt.Text = BAmt ' Dgv_ByVr.CurrentRow.Cells(3).Value
                    .txtTotal.Text = CAmt
                    .txtPaidAmt.Text = PAmt

                    .txtRemark.Text = "" ' Dgv_ByVr.CurrentRow.Cells(8).Value
                    .cboStation.Text = Dgv_ByVr.CurrentRow.Cells(9).Value
                    .txtVr.Text = Dgv_ByVr.CurrentRow.Cells(2).Value
                    .txtSDt.Text = Dgv_ByVr.CurrentRow.Cells(1).Value
                    .txtSStore.Text = Dgv_ByVr.CurrentRow.Cells(9).Value

                    .CAID.Text = CAID_
                    'Dim da As SqlDataAdapter
                    'Dim ds As New DataSet
                    'Dim Qry As String = "Select Top(1) AID,CName,PhNo,Address from TblCProfile As S Where rKey = '" & RegKey & "' and AID = N'" & CAID_ & "'"
                    'da = New SqlDataAdapter(Qry, conn)
                    'da.Fill(ds, "E")
                    'ISNULL(limitAmt,0) as limitAmt,AID,CName,PhNo,Address,OAmt,Remark,ISNULL(Town,'') as Town From TblCProfile
                    Dim jsonObject As New JObject()
                    jsonObject("RegKey") = RegKey
                    jsonObject("AID") = CAID_
                    Dim jsonToSend As String = jsonObject.ToString()
                    Dim dt As DataTable
                    Me.Cursor = Cursors.WaitCursor
                    Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/GetCustomerProfileInSale", jsonToSend)
                    Me.Cursor = Cursors.Arrow
                    If api.Success Then
                        dt = api.Table
                    Else
                        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                        Exit Sub
                    End If

                    If dt.Rows().Count > 0 Then
                        .txtAddress.Text = dt.Rows(0).Item("Address").ToString
                        .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                        .txtCName.Text = dt.Rows(0).Item("CName").ToString
                    Else
                        .CAID.Text = ""
                        .txtCName.Text = ""
                        .txtPhNo.Text = ""
                        .txtAddress.Text = ""
                        MsgBox("Invalid Customer!")
                        Exit Sub
                    End If
                    .ShowDialog()
                End With
            Else
                MsgBox("Invalid Amount!")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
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

    'Public Sub FindInAmtRcd(ByVal v1 As String)
    '    'PnlAll.Visible = True
    '    Pnl_SupCust.Visible = False
    '    Try
    '        'InAmt,DisAmt,OutAmt
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim SupName As String = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CAID and rKey = '" & RegKey & "'),'') As CName,"
    '        Dim Sq_ As String = "Select " & SupName & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,IDate,VNo,InAmt,DisAmt,CAID,Abt,Remark,Store,AID,Edit_Std,OutAmt from TblBalance As S " & v1 & " Order By AID"
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_Cust
    '            .Visible = True
    '            '.Rows.Clear()
    '            Dgv_ByVr.Visible = False
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 13
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "InAmt"
    '                .Columns(4).DataPropertyName = "OutAmt"
    '                .Columns(5).DataPropertyName = "DisAmt"
    '                .Columns(6).DataPropertyName = "CName"
    '                .Columns(7).DataPropertyName = "Store"
    '                .Columns(8).DataPropertyName = "Abt"
    '                .Columns(9).DataPropertyName = "Remark"
    '                .Columns(10).DataPropertyName = "AID"
    '                .Columns(11).DataPropertyName = "CAID"
    '                .Columns(12).DataPropertyName = "Edit_Std"

    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r1 As Double = ds.Tables("E").Compute("SUM(InAmt)", "")
    '                Dim r2 As Double = ds.Tables("E").Compute("SUM(DisAmt)", "")
    '                Dim r3 As Double = ds.Tables("E").Compute("SUM(OutAmt)", "")

    '                R("VNo") = "Total"
    '                R("InAmt") = r1
    '                R("DisAmt") = r2
    '                R("OutAmt") = r3
    '                ds.Tables("E").Rows.Add(R)
    '                .DataSource = ds.Tables("E")

    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '                lbl_YaAmt.Text = Tp(CStr(r1 - r3))
    '                'Label3.Text = Tp(CStr(r1 - r3))
    '                'lbl_YaAmt.Text = "10000"
    '            End If
    '        End With
    '        Pnl_SupCust.Visible = False
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub

    Public Sub FindInRecord(ByVal sDate As String, ByVal eDate As String, ByVal Store As String,
                            ByVal CName As String, ByVal isCustomer As Boolean, ByVal caid_ As String)
        Pnl_SupCust.Visible = False
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = Store
            jsonObject("sDate") = sDate
            jsonObject("eDate") = eDate
            jsonObject("CName") = CName
            jsonObject("isCustomer") = isCustomer
            jsonObject("caid_") = caid_
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_2("InOut/GetIO_InRecord", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            With Dgv_Cust
                .Visible = True
                Dgv_ByVr.Visible = False
                .DataSource = Nothing
                If dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 13
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "InAmt"
                    .Columns(4).DataPropertyName = "OutAmt"
                    .Columns(5).DataPropertyName = "DisAmt"
                    .Columns(6).DataPropertyName = "CName"
                    .Columns(7).DataPropertyName = "Store"
                    .Columns(8).DataPropertyName = "Abt"
                    .Columns(9).DataPropertyName = "Remark"
                    .Columns(10).DataPropertyName = "AID"
                    .Columns(11).DataPropertyName = "CAID"
                    .Columns(12).DataPropertyName = "Edit_Std"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(InAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(DisAmt)", "")
                    Dim r3 As Double = dt.Compute("SUM(OutAmt)", "")

                    R("VNo") = "Total"
                    R("InAmt") = r1
                    R("DisAmt") = r2
                    R("OutAmt") = r3
                    dt.Rows.Add(R)
                    .DataSource = dt

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lbl_YaAmt.Text = Tp(CStr(r1 - r3))
                End If
            End With
            Pnl_SupCust.Visible = False
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    'Public Sub ReportSell_2(ByVal dt_f As String) ', ByVal v1 As String)
    '    Try
    '        Pnl_SupCust.Visible = False
    '        Dgv_ByVr.Visible = True
    '        Dim dt As DataTable
    '        Dim x As String = ""
    '        Dim A1 As String = "(Select Top(1) D.IDate from TblSale As D where D.VNo = S.VNo and D.CID = S.CID) As IDate,"
    '        Dim A2 As String = "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo and D.CID = S.CID) As Store,"
    '        Dim A3 As String = "(Select Top(1) D.ChCustomer from TblSale As D where D.VNo = S.VNo and D.CID = S.CID) As CName,"
    '        Dim sq As String = "Select " + A1 + A2 + A3 + "ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,CID,Sum(Qty) As Qty," &
    '            "ROUND(SUM((Qty * (Price - Discount))),2) as Total,"
    '        sq = sq + "ROUND(SUM((Qty * ISNULL(Discount,0))),2) as DisTotal," &
    '            "SUM(ISNULL(VrPaid,0)) as paidAmt," &
    '            "ROUND(SUM((Qty * (Price - Discount))) -SUM(ISNULL(VrPaid,0)),2)  as BlcAmt" &
    '            " from TblSale As S " + dt_f + " Group By VNo,CID Order by Max(AID) ASC" ' and Qty <> 0
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        da = New SqlDataAdapter(sq, conn)
    '        da.Fill(ds, "E")
    '        dt = ds.Tables("E")
    '        'Else
    '        '    Dim v_ As String = v1.Replace("/", "^")
    '        '    v_ = v_.Replace("+", "§")
    '        '    Dim dtf As String = dt_f.Replace("/", "^")
    '        '    Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptData/RptSale3V72/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & dtf & "/" & v_
    '        '    dt = Api_DtTable(url_)
    '        'End If

    '        With Dgv_ByVr
    '            .Visible = True
    '            Dgv_Cust.Visible = False
    '            .DataSource = Nothing
    '            If dt.Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 11
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "CName"
    '                .Columns(4).DataPropertyName = "Qty"
    '                .Columns(5).DataPropertyName = "DisTotal"
    '                .Columns(6).DataPropertyName = "Total"
    '                .Columns(7).DataPropertyName = "paidAmt"
    '                .Columns(8).DataPropertyName = "BlcAmt"
    '                .Columns(9).DataPropertyName = "Store"
    '                .Columns(10).DataPropertyName = "CID"

    '                Dim R As DataRow = dt.NewRow
    '                Dim r1 As Double = dt.Compute("SUM(Qty)", "")
    '                Dim r2 As Double = dt.Compute("SUM(Total)", "")
    '                Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
    '                Dim r4 As Double = dt.Compute("SUM(paidAmt)", "")
    '                Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
    '                R("VNo") = "Total"
    '                R("Qty") = r1
    '                R("Total") = r2
    '                R("DisTotal") = r3
    '                R("paidAmt") = r4
    '                R("BlcAmt") = r5

    '                dt.Rows.Add(R)
    '                .DataSource = dt
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '                'lblTotalQty.Text = Tp(CStr(r1))
    '                lblTotal.Text = Tp(CStr(r2))
    '            End If
    '        End With
    '        Me.Cursor = Cursors.Arrow
    '        Pnl_SupCust.Visible = False
    '        ' PnlAll.Visible = False
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '        Me.Cursor = Cursors.Arrow
    '    End Try
    'End Sub

    Public Sub FindInOutRecord(ByVal sDate As String, ByVal eDate As String, ByVal CAID As String, ByVal Store As String,
                               ByVal CName As String)
        Try
            Pnl_SupCust.Visible = False
            Dgv_ByVr.Visible = True
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sDate") = sDate
            jsonObject("eDate") = eDate
            jsonObject("CAID") = CAID
            jsonObject("Store") = Store
            jsonObject("CName") = CName
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_2("InOut/GetInOutRecord", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            '======================
            With Dgv_ByVr
                .Visible = True
                Dgv_Cust.Visible = False
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 11
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "CName"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "DisTotal"
                    .Columns(6).DataPropertyName = "Total"
                    .Columns(7).DataPropertyName = "paidAmt"
                    .Columns(8).DataPropertyName = "BlcAmt"
                    .Columns(9).DataPropertyName = "Store"
                    .Columns(10).DataPropertyName = "CID"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(paidAmt)", "")
                    Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
                    R("VNo") = "Total"
                    R("Qty") = r1
                    R("Total") = r2
                    R("DisTotal") = r3
                    R("paidAmt") = r4
                    R("BlcAmt") = r5

                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Me.Cursor = Cursors.Arrow
            Pnl_SupCust.Visible = False
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.MouseLeave
        MenuStrip2.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip2.Paint
        Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles Dgv_Cust.MouseClick
        Try
            If Dgv_Cust.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv_Cust.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv_Cust.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv_Cust.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 130)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub DataGridView2_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Try
            If Dgv_ByVr.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv_ByVr.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv_ByVr.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv_ByVr.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip2.Location = New Point(e.X, e.Y + 140)
                        MenuStrip2.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub EditInAmt()
        MenuStrip1.Hide()
        Try
            Dim Chk_ As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(12).Value.ToString)
            If Chk_ = 1 Then
                MsgBox("ဝယ်နှင့် အရောင်းမှ ဝင်ငွေ ထွက်ငွေများကိုပြင်မရပါ။")
                Exit Sub
            End If
            Dim Qty As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(10).Value.ToString)
            If Qty > 0 Then
                With FrmInEditAmt
                    Dim InAmt As Double = ChangeNumber(Dgv_Cust.CurrentRow.Cells(3).Value.ToString)
                    Dim OutAmt As Double = ChangeNumber(Dgv_Cust.CurrentRow.Cells(4).Value.ToString)
                    If OutAmt > 0 Then
                        .txtOrgAmt.Text = OutAmt
                        .txtCash.Enabled = False
                        .txtOutAmt.Enabled = True
                    Else
                        .txtOrgAmt.Text = InAmt
                        .txtCash.Enabled = True
                        .txtOutAmt.Enabled = False
                    End If
                    .txtCash.Text = InAmt
                    .txtOutAmt.Text = OutAmt

                    Dim DAmt As Double = Dgv_Cust.CurrentRow.Cells(5).Value
                    If DAmt <> 0 Then
                        .txtDisc.Enabled = True
                    Else
                        .txtDisc.Enabled = False
                    End If
                    .txtDate.Text = Dgv_Cust.CurrentRow.Cells(1).Value
                    .txtDisc.Text = DAmt
                    .txtRemark.Text = Dgv_Cust.CurrentRow.Cells(9).Value
                    .cboStation.Text = Dgv_Cust.CurrentRow.Cells(7).Value
                    Dim CAID_ As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(11).Value.ToString)
                    Try
                        .CboAbt.Text = Dgv_Cust.CurrentRow.Cells(8).Value
                        .CboAbt.SelectedItem = Dgv_Cust.CurrentRow.Cells(8).Value
                        .CboAbt.Enabled = True
                    Catch ex As Exception

                    End Try
                    .AID.Text = Qty
                    If CAID_ > 0 Then
                        .CAID.Text = CAID_
                        '======================
                        Dim Jo As New JObject()
                        Jo("RegKey") = RegKey
                        Jo("CAID_") = CAID_.ToString
                        Dim Jts As String = Jo.ToString()
                        Me.Cursor = Cursors.WaitCursor
                        Dim api_2 As ApiResult = PostJsonToApi_2("InOut/FindCustomerByCAID", Jts)
                        Dim Dt_2 As DataTable
                        Me.Cursor = Cursors.Arrow
                        If api_2.Success Then
                            Dt_2 = api_2.Table
                        Else
                            MsgBox("Error: " & api_2.Message & " (Code: " & api_2.ErrorCode & ")")
                            Dt_2 = Nothing
                        End If
                        If Dt_2.Rows().Count > 0 Then
                            .txtAddress.Text = Dt_2.Rows(0).Item("Address").ToString
                            .txtPhNo.Text = Dt_2.Rows(0).Item("PhNo").ToString
                            .txtCName.Text = Dt_2.Rows(0).Item("CName").ToString
                        Else
                            .CAID.Text = ""
                            .txtCName.Text = ""
                            .txtPhNo.Text = ""
                            .txtAddress.Text = ""
                        End If
                    Else
                        .CAID.Text = ""
                        .txtCName.Text = ""
                        .txtPhNo.Text = ""
                        .txtAddress.Text = ""
                    End If
                    .ShowDialog()
                End With
            Else
                MsgBox("Invalid Qty!")
            End If
            'End If
        Catch ex As Exception

        End Try
    End Sub
    'Private Sub DelInAmt()
    '    MenuStrip1.Hide()
    '    Try
    '        Dim Chk_ As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(12).Value.ToString)
    '        If Chk_ = 1 Then
    '            MsgBox("ဝယ်နှင့် အရောင်းမှ ဝင်ငွေ ထွက်ငွေများကိုပြင်မရပါ။")
    '            Exit Sub
    '        End If
    '        Dim Qty As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(10).Value.ToString)
    '        Dim Amt As Double = ChangeNumber(Dgv_Cust.CurrentRow.Cells(3).Value.ToString)
    '        Dim Amt_out As Double = ChangeNumber(Dgv_Cust.CurrentRow.Cells(4).Value.ToString)
    '        Dim STime As String = Now.TimeOfDay().ToString()
    '        If Qty > 0 Then
    '            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            If d2 = 6 Then
    '                Dim Sqlite_Qry As String = ""
    '                If Amt_out > 0 Then
    '                    Sqlite_Qry = InOut_Qry(Amt_out, 0, Dgv_Cust.CurrentRow.Cells(8).Value.ToString, "ဝင်ငွေ/ထွက်ငွေဖျက်ခြင်းမှ", "CASH", "", STime)
    '                Else
    '                    Sqlite_Qry = InOut_Qry(0, Amt, Dgv_Cust.CurrentRow.Cells(8).Value.ToString, "ဝင်ငွေ/ထွက်ငွေဖျက်ခြင်းမှ", "CASH", "", STime)
    '                End If
    '                'Dim log_ As String = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'ဝင်ငွေ ဖျက်ခြင်း','" & LoginDate & "','" &
    '                '    Now.TimeOfDay().ToString() & "',N'" & LoginUser & "',N'" & RegAcNo & "','" & RegKey &
    '                '    "',N'Amount: " & Amt & "');"

    '                If CreateTBL("Delete From TblBalance Where AID = '" & Qty & "' and rKey = '" & RegKey & "';" & Sqlite_Qry) = True Then
    '                    Dgv_Cust.Rows.Remove(Dgv_Cust.CurrentRow)
    '                    MsgBox("Delete Complete!")
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub

    Private Sub DelInAmt()
        MenuStrip1.Hide()
        Try
            Dim Chk_ As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(12).Value.ToString)
            If Chk_ = 1 Then
                MsgBox("ဝယ်နှင့် အရောင်းမှ ဝင်ငွေ ထွက်ငွေများကိုပြင်မရပါ။")
                Exit Sub
            End If
            Dim AID As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(10).Value.ToString)
            Dim Amt As Double = ChangeNumber(Dgv_Cust.CurrentRow.Cells(3).Value.ToString)
            Dim Amt_out As Double = ChangeNumber(Dgv_Cust.CurrentRow.Cells(4).Value.ToString)
            'Dim STime As String = Now.TimeOfDay().ToString()
            If AID > 0 Then
                Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim jON As New JObject()
                    jON("RegKey") = RegKey
                    jON("AID") = AID.ToString
                    jON("Amt_out") = Convert.ToDecimal(Amt_out)
                    jON("Amt") = Convert.ToDecimal(Amt)
                    jON("LoginDate") = LoginDate.ToString
                    jON("LoginCounter") = LoginCounter
                    jON("LoginUser") = LoginUser
                    jON("LoginStore") = LoginStore
                    jON("CboAbt") = Dgv_Cust.CurrentRow.Cells(8).Value.ToString
                    jON("Ctr_Section_AID") = Ctr_Section_AID.ToString
                    jON("VNo") = ""
                    Dim jsonSend As String = jON.ToString()
                    Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("InOut/DoDeleteInAmt", jsonSend)
                    If rspDict.ContainsKey("message") Then
                        If rspDict("std") = 0 Then
                            Dgv_Cust.Rows.Remove(Dgv_Cust.CurrentRow)
                            MsgBox("Delete Complete!")
                        Else
                            MsgBox(rspDict("message").ToString())
                        End If
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button2.Click
        txtRemain.Text = ""
        lbl_YaAmt.Text = "0"
        FrmFindInAmt.ShowDialog()
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Dim Rmk As String = txtRemark.Text.Trim
        Rmk = Rmk.Replace(vbCrLf, " ")
        Rmk = Rmk.Replace("'", "")
        Rmk = Rmk.Replace("""", "")

        Dim CName As String = ""
        If cboType.Text = "" Then
            MsgBox("ခေါင်းစဉ်ရွေးချယ်ပါ")
            Exit Sub
        End If
        Dim Amt As Double = ChangeNumber(txtCash.Text)
        Dim Disc As Double = ChangeNumber(txtDis.Text)
        If Amt = 0 Then
            MsgBox("Set the Cash Amount!")
            Exit Sub
        End If

        Dim VNo As String = cboType.Text
        Dim Abt As String = ""
        If DoSle = "Customer" Then
            CName = txtSCName.Text.Trim
            CName = CName.Replace(vbCrLf, " ")
            CName = CName.Replace("'", "")
            CName = CName.Replace("""", "")
            If AID.Text = "" Or AID.Text = "0" Then
                MsgBox("ဖေါက်သည်အမည် ရွေးချယ်ပါ!")
                Exit Sub
            End If
            Abt = cboType.Text
        Else
            CName = cboName.Text.Trim
            CName = CName.Replace(vbCrLf, " ")
            CName = CName.Replace("'", "")
            CName = CName.Replace("""", "")
            If CName = "" Then
                MsgBox("အကြောင်းအရာ ရွေးချယ်ပါ!")
                Exit Sub
            End If
            Abt = CName
            VNo = CName
        End If
        Dim SvStore As String = LoginStore
        Dim aid_ As Integer = ChangeNumber(AID.Text)

        Dim jON As New JObject()
        jON("RegKey") = RegKey
        jON("DoSle") = DoSle
        jON("cboType") = cboType.Text
        jON("Amt") = Convert.ToDecimal(Amt)
        jON("Disc") = Convert.ToDecimal(Disc)
        jON("AID") = aid_.ToString
        jON("txtSDate") = txtSDate.Text
        jON("Abt") = Abt
        jON("Rmk") = Rmk
        jON("SvStore") = SvStore
        jON("LoginDate") = LoginDate.ToString
        jON("LoginCounter") = LoginCounter
        jON("LoginUser") = LoginUser
        jON("LoginStore") = LoginStore
        jON("Ctr_Section_AID") = Ctr_Section_AID.ToString
        jON("VNo") = ""

        Dim jsonSend As String = jON.ToString()
        Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("InOut/DoInsertInOutAmount", jsonSend)
        If rspDict.ContainsKey("message") Then
            If rspDict("std") = 0 Then
                FindInRecord(txtSDate.Text, txtSDate.Text, SvStore, "", False, aid_)
                If DoSle <> "Customer" Then
                    Get_AboutTitle()
                    cboName.DataSource = About_Table
                    cboName.DisplayMember = "Abt"
                End If
                txtClrs()
                cboName.Text = ""
            Else
                MsgBox(rspDict("message").ToString())
            End If
        End If
    End Sub
    'Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
    '    Dim Rmk As String = txtRemark.Text.Trim
    '    Rmk = Rmk.Replace(vbCrLf, " ")
    '    Rmk = Rmk.Replace("'", "")
    '    Rmk = Rmk.Replace("""", "")

    '    Dim CName As String = ""
    '    If cboType.Text = "" Then
    '        MsgBox("ခေါင်းစဉ်ရွေးချယ်ပါ")
    '        Exit Sub
    '    End If
    '    Dim Amt As Double = ChangeNumber(txtCash.Text)
    '    Dim Disc As Double = ChangeNumber(txtDis.Text)
    '    If Amt = 0 Then
    '        MsgBox("Set the Cash Amount!")
    '        Exit Sub
    '    End If

    '    Dim VNo As String = cboType.Text '"အခြားဝင်ငွေ"
    '    Dim Abt As String = ""
    '    If DoSle = "Customer" Then
    '        CName = txtSCName.Text.Trim
    '        CName = CName.Replace(vbCrLf, " ")
    '        CName = CName.Replace("'", "")
    '        CName = CName.Replace("""", "")
    '        If AID.Text = "" Or AID.Text = "0" Then
    '            MsgBox("ဖေါက်သည်အမည် ရွေးချယ်ပါ!")
    '            Exit Sub
    '        End If
    '        Abt = cboType.Text
    '    Else
    '        CName = cboName.Text.Trim
    '        CName = CName.Replace(vbCrLf, " ")
    '        CName = CName.Replace("'", "")
    '        CName = CName.Replace("""", "")
    '        If CName = "" Then
    '            MsgBox("အကြောင်းအရာ ရွေးချယ်ပါ!")
    '            Exit Sub
    '        End If
    '        Abt = CName
    '        VNo = CName
    '    End If
    '    Dim SvStore As String = LoginStore
    '    Dim In_Amt As Double = 0
    '    Dim Out_Amt As Double = 0
    '    Dim Clm As String = ""
    '    If DoSle = "Customer" Then
    '        Select Case cboType.Text
    '            Case "ပေးရန်ရှိ(သွင်း)"
    '                In_Amt = Amt
    '                Clm = "'" & Amt & "','" & Disc & "','0'"
    '            Case "အကြွေး(ရ) ငွေ" '+
    '                In_Amt = Amt
    '                Clm = "'" & Amt & "','" & Disc & "','0'"
    '            Case "စရံ(ရ)" '+
    '                In_Amt = Amt
    '                Clm = "'" & Amt & "','" & Disc & "','0'"
    '            Case "ပေးရန်ရှိ(ပေး)" '' -
    '                Out_Amt = Amt
    '                Clm = "'0','" & Disc & "','" & Amt & "'"
    '            Case "ရရန်ရှိ(သွင်း)" '-
    '                Out_Amt = Amt
    '                Clm = "'0','" & Disc & "','" & Amt & "'"
    '        End Select
    '    Else
    '        In_Amt = Amt
    '        Clm = "'" & Amt & "','0','0'"
    '    End If

    '    Dim aid_ As Integer = ChangeNumber(AID.Text)
    '    Dim STime As String = Now.TimeOfDay().ToString()

    '    Dim M_ As String = ""
    '    M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,DisAmt,OutAmt,InAmtC,OutAmtC,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('"
    '    M_ = M_ & txtSDate.Text & "',N'" & VNo & "'," & Clm & ",'0','0','0','0','" & aid_ & "',N'" & Abt & "',N'" & Rmk & "','0','0',N'" & SvStore & "','0','7','" & RegKey & "','" & STime & "');"
    '    Dim Sqlite_Q As String = InOut_Qry(In_Amt, Out_Amt, VNo, Rmk, "CASH", "", STime)

    '    If CreateTBL(M_ & Sqlite_Q) = True Then
    '        'Dim Sq As String = " Where S.rKey = '" & RegKey & "' and S.Store = N'" & SvStore & "'"
    '        'If DoSle = "Customer" Then
    '        '    Sq = Sq & " and S.CAID = '" & aid_ & "'"
    '        'Else
    '        '    Sq = Sq & " and S.CAID = '0'"
    '        'End If
    '        FindInRecord(txtSDate.Text, txtSDate.Text, SvStore, "", False, aid_)
    '        'FindInAmtRcd(Sq & " and S.IDate = '" & txtSDate.Text & "' and  S.InOutType = 7 and   SAID = '0'")
    '        If DoSle <> "Customer" Then
    '            Get_AboutTitle()
    '            cboName.DataSource = About_Table
    '            cboName.DisplayMember = "Abt"
    '        End If
    '        txtClrs()
    '        cboName.Text = ""
    '    Else
    '        MsgBox("Fail!")
    '    End If
    'End Sub
    Private Sub cboType_DropDownClosed(sender As Object, e As EventArgs) Handles cboType.DropDownClosed

        Select Case cboType.Text
            Case "ပေးရန်ရှိ(သွင်း)"
                txtDis.Enabled = False
                txtDis.Text = "0"
            Case "အကြွေး(ရ) ငွေ"
                txtDis.Enabled = True
                txtDis.Text = "0"
            Case "စရံ(ရ)"
                txtDis.Enabled = True
                txtDis.Text = "0"
            Case "ပေးရန်ရှိ(ပေး)"
                txtDis.Enabled = False
                txtDis.Text = "0"
            Case "ရရန်ရှိ(သွင်း)"
                txtDis.Enabled = False
                txtDis.Text = "0"
        End Select

    End Sub
    Public Sub txtClrs()
        txtCash.Text = ""
        txtRemark.Text = ""
        txtDis.Text = ""
        AID.Text = ""
        txtRemain.Text = ""
        'lblTotal.Text = ""
    End Sub


    Private Sub txtSCName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            Pnl_SupCust.Visible = True
            'If SrvCloud = "f" Then
            '    Find_List("CName like N'%" & txtSCName.Text & "%' order by CName")
            'Else
            Find_List("UPPER(CName) like UPPER('%" & txtSCName.Text & "%')  order by CName")
            'End If
        Else
            Pnl_SupCust.Visible = False
        End If
    End Sub

    Private Sub Find_List(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    da = New SqlDataAdapter("Select Top(100)  AID,CName,PhNo,Address From TblCProfile Where " & v1, conn)
            '    da.Fill(ds, "A")
            'Else
            Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select  AID,CName,PhNo,Address From TblCProfile Where " & v1 & " LIMIT 100", con_off)
                da.Fill(ds, "A")
            'End If
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("CName").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("PhNo").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("Address").ToString
                        DataGridView2.Rows(j).Cells(3).Value = .Item("AID")
                        DataGridView2.Rows(j).Height = 25
                    End With
                Next
            Else
                Pnl_SupCust.Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        Try
            txtSCName.Text = DataGridView2.CurrentRow.Cells(0).Value
            txtSCName.Focus()
            cboName_TextChanged()
        Catch ex As Exception
        End Try
        Pnl_SupCust.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtSCName.Text = DataGridView2.CurrentRow.Cells(0).Value
                    txtSCName.Focus()
                    cboName_TextChanged()
                Catch ex As Exception
                End Try
                Pnl_SupCust.Visible = False
            Case Keys.Up
                If Pnl_SupCust.Visible = True And DataGridView2.RowCount > 1 And DataGridView2.CurrentRow.Index = 0 Then
                    txtSCName.Focus()
                End If
        End Select
    End Sub
    Private Sub txtSCName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSCName.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If Pnl_SupCust.Visible = True And DataGridView2.RowCount > 1 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If
            Case Keys.Enter
                Pnl_SupCust.Visible = False
                cboName_TextChanged()
        End Select
    End Sub
    Private Sub cboName_TextChanged() 'sender As Object, e As EventArgs)
        If DoSle = "Customer" Then

            Dim Jo As New JObject()
            Jo("RegKey") = RegKey
            Jo("CName") = txtSCName.Text
            Dim Jts As String = Jo.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api_2 As ApiResult = PostJsonToApi_2("InOut/FindCustomerByNameWithBalance", Jts)
            Dim Dt_2 As DataTable
            Me.Cursor = Cursors.Arrow
            If api_2.Success Then
                Dt_2 = api_2.Table
            Else
                MsgBox("Error: " & api_2.Message & " (Code: " & api_2.ErrorCode & ")")
                Dt_2 = Nothing
            End If
            '            Dim ds As New DataSet
            '            'If SrvCloud = "f" Then
            '            Dim da As SqlDataAdapter
            '            Dim QRY As String = "Select ((ISNULL((Select  Sum(((Price -  ISNULL(Discount,0)) *  Qty)) As Amt from TblSale As D where D.CID = S.AID  and rKey = '" & RegKey & "' Group By D.CID),0) +  
            'ISNULL(S.OAmt,0))  - ISNULL((Select Sum((InAmt  + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" & RegKey & "' Group By D1.CAID),0)) As Amt,AID From TblCProfile AS S Where CName = N'" &
            'txtSCName.Text & "' and rKey = '" & RegKey & "'"
            '            da = New SqlDataAdapter(QRY, conn)
            '            da.Fill(ds, "E")
            If Dt_2.Rows.Count > 0 Then
                Dim Amt As Double = Dt_2.Rows(0).Item("Amt")
                If Amt > 0 Then
                    txtRemain.Text = Tp(CStr(Amt))
                    lblReamin.Text = "ရရန်ရှိ"
                Else
                    txtRemain.Text = Tp(CStr(-1 * Amt))
                    lblReamin.Text = "ပေးရန်ရှိ"
                End If
                AID.Text = Dt_2.Rows(0).Item("AID").ToString
            Else
                txtClrs()
            End If
        Else
            txtClrs()
        End If
    End Sub
    '    Private Sub cboName_TextChanged() 'sender As Object, e As EventArgs)
    '        If DoSle = "Customer" Then

    '            Dim ds As New DataSet
    '            'If SrvCloud = "f" Then
    '            Dim da As SqlDataAdapter
    '            Dim QRY As String = "Select ((ISNULL((Select  Sum(((Price -  ISNULL(Discount,0)) *  Qty)) As Amt from TblSale As D where D.CID = S.AID  and rKey = '" & RegKey & "' Group By D.CID),0) +  
    'ISNULL(S.OAmt,0))  - ISNULL((Select Sum((InAmt  + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" & RegKey & "' Group By D1.CAID),0)) As Amt,AID From TblCProfile AS S Where CName = N'" &
    'txtSCName.Text & "' and rKey = '" & RegKey & "'"

    '            da = New SqlDataAdapter(QRY, conn)
    '            da.Fill(ds, "E")
    '            If ds.Tables("E").Rows.Count > 0 Then
    '                Dim Amt As Double = ds.Tables("E").Rows(0).Item("Amt")
    '                If Amt > 0 Then
    '                    txtRemain.Text = Tp(CStr(Amt))
    '                    lblReamin.Text = "ရရန်ရှိ"
    '                Else
    '                    txtRemain.Text = Tp(CStr(-1 * Amt))
    '                    lblReamin.Text = "ပေးရန်ရှိ"
    '                End If
    '                AID.Text = ds.Tables("E").Rows(0).Item("AID").ToString
    '            Else
    '                txtClrs()
    '            End If
    '        Else
    '            txtClrs()
    '        End If
    '    End Sub
    Private Sub cboOption_DropDownClosed(sender As Object, e As EventArgs) Handles cboOption.DropDownClosed
        If cboOption.Text = "ဖေါက်သည်မှ" Then
            txtClrs()
            txtRemain.Text = ""
            DoSle = "Customer"
            txtDis.Enabled = True
            txtDis.Text = "0"
            lbl_YaAmt.Text = ""

            FrmFindInAmt.cboCust.DataSource = AllLoadCust()
            FrmFindInAmt.cboCust.DisplayMember = "CName"

            cboName.Visible = False
            FrmFindInAmt.Label2.Text = "ဖေါက်သည်"
            cboName.Text = ""
            txtSCName.Text = ""

            txtSCName.Visible = True
            Pnl_SupCust.Visible = False

            lblCustTitle.Visible = True
            cboType.Visible = True
            lblName.Text = "ဖေါက်သည်"
            lblReamin.Visible = True
            txtRemain.Visible = True
        Else
            txtClrs()
            txtRemain.Text = ""
            lbl_YaAmt.Text = ""
            txtDis.Enabled = False
            txtDis.Text = "0"
            DoSle = "Other"
            Try
                If About_Table.Rows.Count = 0 Then
                    Get_AboutTitle()
                End If
            Catch ex As Exception
                Get_AboutTitle()
            End Try

            cboName.DataSource = About_Table
            cboName.DisplayMember = "Abt"

            FrmFindInAmt.cboCust.DataSource = About_Table
            FrmFindInAmt.cboCust.DisplayMember = "Abt"

            FrmFindInAmt.Label2.Text = "ခေါင်းစဉ်"
            txtSCName.Text = ""
            cboName.Text = ""

            txtSCName.Visible = False
            cboName.Visible = True

            lblCustTitle.Visible = False
            cboType.Visible = False
            lblName.Text = "ခေါင်းစဉ်"
            lblReamin.Visible = False
            txtRemain.Visible = False

        End If
    End Sub

End Class
