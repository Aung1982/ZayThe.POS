Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UCOthOut
    Public Shared U As UCOthOut
    Public Shared Dgv_Sup As DataGridView
    Public Shared DoSle As String

    Public Shared lbl_PayAmtKs As Label
    Public Shared lbl_PayAmtC As Label
    Public Shared pnl_Sup As Panel
    Public Shared pnl_Oth As Panel

    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        lbl_PayAmtKs.Text = "0"
        lbl_PayAmtC.Text = "0"
        PnlSupCust.Location = New Point(pnlSup.Location.X + 3, pnlSup.Location.Y + 60)
        PnlSupCust.Visible = False
        If Std_Currency <> "" Then
            Label12.Visible = True
            Label13.Visible = True

            Label12.Visible = True
            Label13.Visible = True
            txtPayC.Visible = True
            txtDisC.Visible = True
            lblPayAmtC.Visible = True
            lblPayC.Visible = True

            txtSAmtC.Visible = True
            lblSAmtC.Visible = True
        Else
            Label12.Visible = True
            Label13.Visible = True
            Label12.Visible = False
            Label13.Visible = False
            txtPayC.Visible = False
            txtDisC.Visible = False

            lblPayAmtC.Visible = False
            lblPayC.Visible = False

            txtSAmtC.Visible = False
            lblSAmtC.Visible = False
        End If
        'cboAdmStore.Visible = False ' LoginAdmin
        cboAdmStore.SelectedIndex = 0

        'cboAdmStore2.Visible = False 'LoginAdmin
        cboAdmStore2.SelectedIndex = 0
        cboType.SelectedIndex = 0
        'If LoginAdmin = True Then
        '    txtODate.Width = 128
        'Else
        'txtODate.Width = 249

        If x_VrInPoint = True Then
            Dgv_Sup.Columns(3).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(6).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Sup.Columns(3).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(6).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Public Sub IniClr()
        btnSup.BackColor = Color.White
        btnSup.ForeColor = Color.Black

        btnUsed.BackColor = Color.White
        btnUsed.ForeColor = Color.Black
    End Sub
    Private Sub UCOthIn_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvSup)
        lbl_PayAmtKs = Me.lblPayAmtKs
        lbl_PayAmtC = Me.lblPayAmtC
        lblPayC.Text = Std_Currency
        Dgv_Sup = Me.DgvSup

        Dgv_Sup.Location = New Point(1, 166)
        '1091, 403
        Dgv_Sup.Width = 1091
        Dgv_Sup.Height = 450

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ထွက်ငွေ ပြင်ရန်", Nothing, New EventHandler(AddressOf EditInAmt))
        MenuStrip1.Items.Add("ထွက်ငွေ ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelInAmt))
        MenuStrip1.Hide()

        AddHandler Dgv_Sup.MouseClick, AddressOf DataGridView1_MouseClick

        Try
            If AboutOut_Table.Rows.Count = 0 Then
                Get_AboutTitleOut()
            End If
        Catch ex As Exception
            Get_AboutTitleOut()
        End Try

        FrmOutEditAmt.CboAbt.DataSource = AboutOut_Table
        FrmOutEditAmt.CboAbt.DisplayMember = "Abt"

        pnl_Sup = Me.pnlSup
        pnl_Oth = Me.pnlOut

        Label12.Text = "ပေးငွေ " & Std_Currency
        Label13.Text = "လျော့ငွေ " & Std_Currency

        txtSDate.Text = LoginDate
        txtODate.Text = LoginDate

        DgvSup.Columns(5).HeaderText = "ထွက်ငွေ (" & Std_Currency & ")"
        DgvSup.Columns(6).HeaderText = "လျော့ငွေ (" & Std_Currency & ")"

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

        cboAdmStore.DataSource = ds.Tables("A")
        cboAdmStore.DisplayMember = "Store"
        cboAdmStore.SelectedIndex = 0

        cboAdmStore2.DataSource = ds.Tables("A")
        cboAdmStore2.DisplayMember = "Store"
        cboAdmStore2.SelectedIndex = 0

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
    Public Sub txtClrs()
        lblSAmtC.Text = ""
        lblSAmtKs.Text = ""

        txtSAmtC.Text = ""
        txtSAmtKs.Text = ""

        txtPayKs.Text = ""
        txtDisKs.Text = ""
        txtPayC.Text = ""
        txtDisC.Text = ""
        txtSRemark.Text = ""

        txtOPay.Text = ""
        txtORemark.Text = ""
        AID.Text = ""
        lblPayAmtKs.Text = ""
        lblPayAmtC.Text = ""
    End Sub
    Private Sub btnUsed_Click(sender As Object, e As EventArgs) Handles btnUsed.Click
        txtSAmtC.Text = ""
        txtSAmtKs.Text = ""
        DoSle = "Used"

        cboOAbt.DataSource = AboutOut_Table
        cboOAbt.DisplayMember = "Abt"

        FrmFindOutAmt.cboSup.DataSource = AboutOut_Table
        FrmFindOutAmt.cboSup.DisplayMember = "Abt"
        FrmFindOutAmt.Label2.Text = "ခေါင်းစဉ်"

        pnl_Oth.Visible = True
        pnl_Sup.Visible = False

        IniClr()
        btnUsed.BackColor = Sl_MainLeft
        btnUsed.ForeColor = Color.White
        txtClrs()
        PnlSupCust.Visible = False
    End Sub

    Private Sub btnSup_Click(sender As Object, e As EventArgs) Handles btnSup.Click
        lblSAmtC.Text = ""
        lblSAmtKs.Text = ""
        txtSAmtC.Text = ""
        txtSAmtKs.Text = ""
        DoSle = "Supplier"

        FrmFindOutAmt.cboSup.DataSource = AllLoadSupplier()
        FrmFindOutAmt.cboSup.DisplayMember = "SName"
        FrmFindOutAmt.Label2.Text = "ကုန်သွင်းသူ"

        pnl_Oth.Visible = False
        pnl_Sup.Visible = True

        IniClr()
        btnSup.BackColor = Sl_MainLeft
        btnSup.ForeColor = Color.White
        txtClrs()
        PnlSupCust.Visible = False
    End Sub
    'Private Sub cboSName_TextChanged(sender As Object, e As EventArgs)
    '    UpdCust()
    'End Sub
    'Private Sub UpdCust()
    '    If DoSle = "Supplier" Then
    '        Dim rows As DataRow() = Sup_Table.Select("SName = '" & cboSName.Text & "'")
    '        If rows.Count > 0 Then
    '            Dim Amt As Double = rows(0).Item("Amt")
    '            Dim FrAmt As Double = rows(0).Item("FrAmt")
    '            If Amt > 0 Then
    '                lblSAmtKs.Text = "ပေးရန်ရှိ၊ " & Tp(CStr(Amt)) & " ks"
    '            Else
    '                lblSAmtKs.Text = "ရရန်ရှိ၊ " & Tp(CStr(-1 * Amt)) & " ks"
    '            End If

    '            If FrAmt > 0 Then
    '                lblSAmtC.Text = "ပေးရန်ရှိ၊ " & Tp(CStr(FrAmt)) & " " & Std_Currency
    '            Else
    '                lblSAmtC.Text = "ရရန်ရှိ၊ " & Tp(CStr(-1 * FrAmt)) & " " & Std_Currency
    '            End If
    '            AID.Text = rows(0).Item("AID").ToString
    '        Else
    '            txtClrs()
    '        End If
    '    Else
    '        txtClrs()
    '    End If
    'End Sub

    'Public Sub FindOutAmtRcd(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim SupName As String = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SAID and rKey = '" & RegKey & "'),'') As CName,"
    '        Dim Sq_ As String = "Select " & SupName & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,IDate,VNo,OutAmt,DisAmt,OutAmtC,DisAmtC,SAID,Abt,Remark,Store,AID,CrAID,Edit_Std from TblBalance As S " & v1 & " Order By AID"
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_Sup
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 15
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "OutAmt"
    '                .Columns(4).DataPropertyName = "DisAmt"
    '                .Columns(5).DataPropertyName = "OutAmtC"
    '                .Columns(6).DataPropertyName = "DisAmtC"
    '                .Columns(7).DataPropertyName = "CName"
    '                .Columns(8).DataPropertyName = "Store"
    '                .Columns(9).DataPropertyName = "Abt"
    '                .Columns(10).DataPropertyName = "Remark"
    '                .Columns(11).DataPropertyName = "AID"
    '                .Columns(12).DataPropertyName = "SAID"
    '                .Columns(13).DataPropertyName = "CrAID"
    '                .Columns(14).DataPropertyName = "Edit_Std"
    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r1 As Double = ds.Tables("E").Compute("SUM(OutAmt)", "")
    '                Dim r2 As Double = ds.Tables("E").Compute("SUM(DisAmt)", "")
    '                Dim r3 As Double = ds.Tables("E").Compute("SUM(OutAmtC)", "")
    '                Dim r4 As Double = ds.Tables("E").Compute("SUM(DisAmtC)", "")
    '                R("VNo") = "Total"
    '                R("OutAmt") = r1
    '                R("DisAmt") = r2
    '                R("OutAmtC") = r3
    '                R("DisAmtC") = r4
    '                ds.Tables("E").Rows.Add(R)
    '                .DataSource = ds.Tables("E")

    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '                If r1 > 0 Then
    '                    lbl_PayAmtKs.Text = Tp(CStr(r1))
    '                Else
    '                    lbl_PayAmtKs.Text = "0"
    '                End If
    '                If r3 > 0 Then
    '                    lbl_PayAmtC.Text = Tp(CStr(r3))
    '                Else
    '                    lbl_PayAmtC.Text = "0"
    '                End If
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub

    'No.1 
    'Dim isSup As Boolean = False
    'Dim oQry As String = "  and  (OutAmt <> 0  or OutAmtC <> 0)"
    'If UCOthOut.DoSle = "Supplier" Then
    '        isSup = True
    '        oQry = oQry & "  and   S.CAID ='0' and  InOutType = 3"
    '    Else
    '        oQry = oQry & "  and S.CAID = '0' and  InOutType = 5"
    '    End If
    ''No.2 "Refind"
    'Dim oQry As String = " and (InOutType = 5 or InOutType = 3) and (OutAmt <> 0  or OutAmtC <> 0)"
    ''No.3 "Refind"
    'Dim oQry As String = " and (InOutType = 5 or InOutType = 3) and (OutAmt <> 0  or OutAmtC <> 0)"
    ''No.4 "Paid"
    'Dim oQry As String = " and  InOutType = 3 and (OutAmt <> 0  or OutAmtC <> 0)"
    ''No.5 "Expense"
    'Dim oQry As String = " and InOutType = 5 and (OutAmt <> 0  or OutAmtC <> 0)"

    Public Sub FindIO_OutRecord(ByVal Store As String, ByVal sDate As String, ByVal eDate As String, ByVal SName As String,
                                ByVal OthQry As String, ByVal said_ As String, ByVal isSupplier As Boolean)
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = Store
            jsonObject("sDate") = sDate
            jsonObject("eDate") = eDate
            jsonObject("SName") = SName
            jsonObject("OthQry") = OthQry
            jsonObject("said_") = said_
            jsonObject("isSupplier") = isSupplier
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_2("InOut/FindIO_OutRecord", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            With Dgv_Sup
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 15
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "OutAmt"
                    .Columns(4).DataPropertyName = "DisAmt"
                    .Columns(5).DataPropertyName = "OutAmtC"
                    .Columns(6).DataPropertyName = "DisAmtC"
                    .Columns(7).DataPropertyName = "CName"
                    .Columns(8).DataPropertyName = "Store"
                    .Columns(9).DataPropertyName = "Abt"
                    .Columns(10).DataPropertyName = "Remark"
                    .Columns(11).DataPropertyName = "AID"
                    .Columns(12).DataPropertyName = "SAID"
                    .Columns(13).DataPropertyName = "CrAID"
                    .Columns(14).DataPropertyName = "Edit_Std"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(OutAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(DisAmt)", "")
                    Dim r3 As Double = dt.Compute("SUM(OutAmtC)", "")
                    Dim r4 As Double = dt.Compute("SUM(DisAmtC)", "")
                    R("VNo") = "Total"
                    R("OutAmt") = r1
                    R("DisAmt") = r2
                    R("OutAmtC") = r3
                    R("DisAmtC") = r4
                    dt.Rows.Add(R)
                    .DataSource = dt

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    If r1 > 0 Then
                        lbl_PayAmtKs.Text = Tp(CStr(r1))
                    Else
                        lbl_PayAmtKs.Text = "0"
                    End If
                    If r3 > 0 Then
                        lbl_PayAmtC.Text = Tp(CStr(r3))
                    Else
                        lbl_PayAmtC.Text = "0"
                    End If
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) ' Handles Dgv_Sup.MouseClick
        Try

            If Dgv_Sup.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv_Sup.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv_Sup.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv_Sup.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 170)
                        MenuStrip1.Show()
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
            Dim Qty As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(14).Value.ToString)
            If Qty = 1 Then
                MsgBox("ဝယ်နှင့် အရောင်းမှ ဝင်ငွေ ထွက်ငွေများကိုပြင်မရပါ။")
                Exit Sub
            End If
            Dim AID As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(11).Value.ToString)
            If AID > 0 Then
                With FrmOutEditAmt
                    Dim CAmt As Double = Dgv_Sup.CurrentRow.Cells(3).Value
                    .txtOrgAmt.Text = Dgv_Sup.CurrentRow.Cells(3).Value
                    .txtCash.Text = CAmt
                    If CAmt <> 0 Then
                        .txtCash.Enabled = True
                    Else
                        .txtCash.Enabled = False
                    End If

                    Dim DAmt As Double = Dgv_Sup.CurrentRow.Cells(4).Value
                    If DAmt <> 0 Then
                        .txtDisc.Enabled = True
                    Else
                        .txtDisc.Enabled = False
                    End If
                    .txtDisc.Text = DAmt
                    'Currency
                    Dim CAmtC As Double = Dgv_Sup.CurrentRow.Cells(5).Value
                    .txtOrgAmtC.Text = CAmtC
                    .txtCashC.Text = CAmtC
                    If CAmtC <> 0 Then
                        .txtCashC.Enabled = True
                    Else
                        .txtCashC.Enabled = False
                    End If

                    Dim DAmtC As Double = Dgv_Sup.CurrentRow.Cells(6).Value
                    If DAmtC <> 0 Then
                        .txtDiscC.Enabled = True
                    Else
                        .txtDiscC.Enabled = False
                    End If
                    .txtDiscC.Text = DAmtC
                    'End
                    Dim CAID_ As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(12).Value.ToString)
                    .cboStation.Text = Dgv_Sup.CurrentRow.Cells(8).Value
                    Try
                        If CAID_ > 0 Then
                            .CboAbt.SelectedIndex = 0
                            .CboAbt.Enabled = False
                        Else
                            .CboAbt.Text = Dgv_Sup.CurrentRow.Cells(9).Value
                            .CboAbt.SelectedItem = Dgv_Sup.CurrentRow.Cells(9).Value
                            .CboAbt.Enabled = True
                        End If
                    Catch ex As Exception

                    End Try
                    .txtRemark.Text = Dgv_Sup.CurrentRow.Cells(10).Value
                    .CrAID.Text = Dgv_Sup.CurrentRow.Cells(13).Value
                    .txtDate.Text = Dgv_Sup.CurrentRow.Cells(1).Value
                    .AID.Text = AID
                    'Dim CAID_ As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(12).Value.ToString)
                    If CAID_ > 0 Then
                        .CAID.Text = CAID_
                        'Dim da As SqlDataAdapter
                        'Dim ds As New DataSet
                        'Dim Qry As String = "Select AID,SName,PhNo,Address from TblSProfile As S Where rKey = '" & RegKey & "' and AID = N'" & CAID_ &
                        '    "' Order By AID DESC"
                        'da = New SqlDataAdapter(Qry, conn)
                        'da.Fill(ds, "E")
                        '======================
                        Dim Jo As New JObject()
                        Jo("RegKey") = RegKey
                        Jo("CAID_") = CAID_.ToString
                        Dim Jts As String = Jo.ToString()
                        Me.Cursor = Cursors.WaitCursor
                        Dim api_2 As ApiResult = PostJsonToApi_2("InOut/FindSupplierBySAID", Jts)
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
                            .txtSupplier.Text = Dt_2.Rows(0).Item("SName").ToString
                        Else
                            .CAID.Text = ""
                            .txtSupplier.Text = ""
                            .txtPhNo.Text = ""
                            .txtAddress.Text = ""
                        End If
                    Else
                        .CAID.Text = ""
                        .txtSupplier.Text = ""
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
    '        Dim Chk_ As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(14).Value.ToString)
    '        If Chk_ = 1 Then
    '            MsgBox("ဝယ်နှင့် အရောင်းမှ ဝင်ငွေ ထွက်ငွေများကိုပြင်မရပါ။")
    '            Exit Sub
    '        End If
    '        Dim Amt As Double = ChangeNumber(Dgv_Sup.CurrentRow.Cells(3).Value.ToString)
    '        Dim AmtC As Double = ChangeNumber(Dgv_Sup.CurrentRow.Cells(5).Value.ToString)
    '        Dim DefAmt As Double = Amt
    '        Dim lbl As String = " by ks"
    '        If AmtC > 0 Then
    '            DefAmt = AmtC * Currency_Rate
    '            lbl = " by" & Std_Currency
    '        End If
    '        Dim Qty As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(11).Value.ToString)
    '        If Qty > 0 Then
    '            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            If d2 = 6 Then

    '                Dim STime As String = Now.TimeOfDay().ToString()
    '                Dim Sqlite_Qry As String = InOut_Qry(DefAmt, 0, Dgv_Sup.CurrentRow.Cells(9).Value.ToString, "ထွက်ငွေဖျက်ခြင်းမှ" & lbl, "CASH", "", STime)
    '                If CreateTBL("Delete From TblBalance Where AID = '" & Qty & "';" & Sqlite_Qry) = True Then
    '                    If ChangeNumber(Dgv_Sup.CurrentRow.Cells(12).Value.ToString) > 0 Then
    '                        Dim Sq As String = " Where rKey = '" & RegKey & "'"
    '                        If AID.Text <> "" Then Sq = Sq & " and S.SAID = '" & AID.Text & "'"
    '                        FindOutAmtRcd(Sq & " and S.IDate BETWEEN '" & FrmFindOutAmt.txtSDate.Text & "' AND '" &
    '                                      FrmFindOutAmt.txtEDate.Text & "' and (InOutType = 5 or InOutType = 3) and (OutAmt <> 0  or OutAmtC <> 0)")
    '                        Dim oQry As String = " and (InOutType = 5 or InOutType = 3) and (OutAmt <> 0  or OutAmtC <> 0)"
    '                        FindIO_OutRecord("", FrmFindOutAmt.txtSDate.Text, FrmFindOutAmt.txtEDate.Text, "", oQry, AID.Text, False)
    '                    Else
    '                        Dgv_Sup.Rows.Remove(Dgv_Sup.CurrentRow)
    '                    End If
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
            Dim Chk_ As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(14).Value.ToString)
            If Chk_ = 1 Then
                MsgBox("ဝယ်နှင့် အရောင်းမှ ဝင်ငွေ ထွက်ငွေများကိုပြင်မရပါ။")
                Exit Sub
            End If
            Dim Amt As Double = ChangeNumber(Dgv_Sup.CurrentRow.Cells(3).Value.ToString)
            Dim AmtC As Double = ChangeNumber(Dgv_Sup.CurrentRow.Cells(5).Value.ToString)
            Dim DefAmt As Double = Amt
            Dim lbl As String = " by ks"
            If AmtC > 0 Then
                DefAmt = AmtC * Currency_Rate
                lbl = " by" & Std_Currency
            End If
            Dim AID As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(11).Value.ToString)
            If AID > 0 Then
                Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim jON As New JObject()
                    jON("RegKey") = RegKey
                    jON("AID") = AID.ToString
                    jON("DefAmt") = Convert.ToDecimal(DefAmt)
                    jON("LoginDate") = LoginDate.ToString
                    jON("LoginCounter") = LoginCounter
                    jON("LoginUser") = LoginUser
                    jON("LoginStore") = LoginStore
                    jON("Abt") = Dgv_Sup.CurrentRow.Cells(9).Value.ToString
                    jON("Ctr_Section_AID") = Ctr_Section_AID.ToString
                    jON("VNo") = ""
                    jON("lbl") = lbl
                    Dim jsonSend As String = jON.ToString()
                    Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("InOut/DoDeleteOutAmt", jsonSend)
                    If rspDict.ContainsKey("message") Then
                        If rspDict("std") = 0 Then
                            If ChangeNumber(Dgv_Sup.CurrentRow.Cells(12).Value.ToString) > 0 Then
                                'Dim oQry As String = " and (InOutType = 5 or InOutType = 3) and (OutAmt <> 0  or OutAmtC <> 0)"
                                Dim oQry As String = "Refind"
                                FindIO_OutRecord("", FrmFindOutAmt.txtSDate.Text, FrmFindOutAmt.txtEDate.Text, "", oQry, AID.ToString, False)
                            Else
                                Dgv_Sup.Rows.Remove(Dgv_Sup.CurrentRow)
                            End If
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

    'Private Sub btnCashSup_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
    '    Dim SRmk As String = txtSRemark.Text.Trim
    '    SRmk = SRmk.Replace(vbCrLf, " ")
    '    SRmk = SRmk.Replace("'", "")
    '    SRmk = SRmk.Replace("""", "")
    '    Dim SvStore As String = LoginStore
    '    If AID.Text = "" Then
    '        MsgBox("Select Supplier!")
    '        Exit Sub
    '    End If
    '    Dim Amt As Double = ChangeNumber(txtPayKs.Text)
    '    Dim AmtC As Double = ChangeNumber(txtPayC.Text)
    '    Dim Disc As Double = ChangeNumber(txtDisKs.Text)
    '    Dim DiscC As Double = ChangeNumber(txtDisC.Text)

    '    Dim PrvAmt As Double = ChangeNumber(lbl_PayAmtKs.Text)
    '    Dim PrvAmtC As Double = ChangeNumber(lbl_PayAmtC.Text)

    '    If ((Amt) = 0 And (AmtC) = 0) Then
    '        MsgBox("Set the Cash Amount!")
    '        Exit Sub
    '    End If
    '    Dim STime As String = Now.TimeOfDay().ToString()
    '    Dim DefAmt As Double = Amt
    '    Dim lbl As String = " by ks"
    '    If AmtC > 0 Then
    '        DefAmt = AmtC * Currency_Rate
    '        lbl = " by " & Std_Currency
    '    End If
    '    Dim Abt As String = "ကုန်သွင်းသူသို့ ပေးငွေ"
    '    Dim VNo As String = "အကြွေးဆပ်"
    '    Dim aid_ As Integer = ChangeNumber(AID.Text)
    '    Dim M_ As String = ""
    '    M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('"
    '    M_ = M_ & txtSDate.Text & "',N'" & VNo & "','0','" & Amt & "','0','" & AmtC & "','" & Disc & "','" & DiscC & "','" & aid_ & "','0',N'" & Abt & "',N'" & SRmk & "','" & Currency_AID & "','"
    '    M_ = M_ & Currency_Rate & "',N'" & SvStore & "','0','3','" & RegKey & "','" & STime & "');"

    '    Dim Sqlite_Qry As String = InOut_Qry(0, DefAmt, VNo & ", " & Abt, SRmk & lbl, "CASH", "", STime)

    '    If CreateTBL(M_ & Sqlite_Qry) = True Then
    '        'Dim Sq As String = " Where rKey = '" & RegKey & "' and S.SAID = '" & aid_ & "' and Store = N'" & SvStore & "'"
    '        'FindOutAmtRcd(Sq & " and IDate = '" & txtSDate.Text & "' and  InOutType = 3 and (OutAmt <> 0  or OutAmtC <> 0)")

    '        Dim oQry As String = " and  InOutType = 3 and (OutAmt <> 0  or OutAmtC <> 0)"
    '        FindIO_OutRecord(SvStore, txtSDate.Text, txtSDate.Text, "", oQry, aid_, False)

    '        txtSCName.Text = ""
    '        txtClrs()
    '    Else
    '        MsgBox("Fail!")
    '    End If
    'End Sub
    Private Sub btnCashSup_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Dim SRmk As String = txtSRemark.Text.Trim
        SRmk = SRmk.Replace(vbCrLf, " ")
        SRmk = SRmk.Replace("'", "")
        SRmk = SRmk.Replace("""", "")
        Dim SvStore As String = LoginStore
        If AID.Text = "" Then
            MsgBox("Select Supplier!")
            Exit Sub
        End If
        Dim Amt As Double = ChangeNumber(txtPayKs.Text)
        Dim AmtC As Double = ChangeNumber(txtPayC.Text)
        Dim Disc As Double = ChangeNumber(txtDisKs.Text)
        Dim DiscC As Double = ChangeNumber(txtDisC.Text)
        'Dim PrvAmt As Double = ChangeNumber(lbl_PayAmtKs.Text)
        'Dim PrvAmtC As Double = ChangeNumber(lbl_PayAmtC.Text)
        If ((Amt) = 0 And (AmtC) = 0) Then
            MsgBox("Set the Cash Amount!")
            Exit Sub
        End If
        Dim STime As String = Now.TimeOfDay().ToString()
        Dim DefAmt As Double = Amt
        Dim lbl As String = " by ks"
        If AmtC > 0 Then
            DefAmt = AmtC * Currency_Rate
            lbl = " by " & Std_Currency
        End If
        Dim Abt As String = "ကုန်သွင်းသူသို့ ပေးငွေ"
        Dim VNo As String = "အကြွေးဆပ်"
        Dim aid_ As Integer = ChangeNumber(AID.Text)

        Dim jON As New JObject()
        jON("RegKey") = RegKey
        jON("txtSDate") = txtSDate.Text
        jON("VNo") = VNo
        jON("Amt") = Convert.ToDecimal(Amt)
        jON("AmtC") = Convert.ToDecimal(AmtC)
        jON("Disc") = Convert.ToDecimal(Disc)
        jON("DiscC") = Convert.ToDecimal(DiscC)
        jON("AID") = aid_.ToString
        jON("Abt") = Abt
        jON("Currency_AID") = Currency_AID.ToString
        jON("Currency_Rate") = Convert.ToDecimal(Currency_Rate)
        jON("SvStore") = SvStore
        jON("DefAmt") = Convert.ToDecimal(DefAmt)
        jON("LoginDate") = LoginDate.ToString
        jON("LoginCounter") = LoginCounter
        jON("LoginUser") = LoginUser
        jON("LoginStore") = LoginStore
        jON("Ctr_Section_AID") = Ctr_Section_AID.ToString
        jON("SRmk") = SRmk
        jON("lbl") = lbl

        Dim jsonSend As String = jON.ToString()
        Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("InOut/DoPaidToSupplier", jsonSend)
        If rspDict.ContainsKey("message") Then
            If rspDict("std") = 0 Then
                Dim oQry As String = "Paid" '" and  InOutType = 3 and (OutAmt <> 0  or OutAmtC <> 0)"
                FindIO_OutRecord(SvStore, txtSDate.Text, txtSDate.Text, "", oQry, aid_, False)
                txtSCName.Text = ""
                txtClrs()
            Else
                MsgBox(rspDict("message").ToString())
            End If
        End If
    End Sub

    'Private Sub btnCashOut_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
    '    Dim Rmk As String = txtORemark.Text.Trim
    '    Rmk = Rmk.Replace(vbCrLf, " ")
    '    Rmk = Rmk.Replace("'", "")
    '    Rmk = Rmk.Replace("""", "")

    '    Dim Abt As String = cboOAbt.Text.Trim
    '    Abt = Abt.Replace(vbCrLf, " ")
    '    Abt = Abt.Replace("'", "")
    '    Abt = Abt.Replace("""", "")

    '    Dim SvStore As String = LoginStore

    '    If Abt = "" Then
    '        MsgBox("အကြောင်းအရာ !")
    '        Exit Sub
    '    End If
    '    Dim STime As String = Now.TimeOfDay().ToString()
    '    Dim C_Type As Integer = 5
    '    Dim Amt As Double = ChangeNumber(txtOPay.Text)
    '    If Amt <= 0 Then
    '        MsgBox("Wrong Amount!")
    '        Exit Sub
    '    End If
    '    Dim VNo As String = "အသုံးစားရိတ်"
    '    Dim M_ As String = ""
    '    M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,VcFc,Hr,rKey) values ('"
    '    M_ = M_ & txtODate.Text & "',N'" & VNo & "','0','" & Amt & "','0','0','0','0','0','0',N'" & Abt & "',N'" & Rmk & "','0','0',N'" & SvStore & "','0','" & C_Type & "','2','0','" & RegKey & "');"
    '    Dim Sqlite_Qry As String = InOut_Qry(0, Amt, Abt & ", " & VNo, Rmk, "CASH", "", STime)

    '    If CreateTBL(M_ & Sqlite_Qry) = True Then
    '        'Dim Sq As String = " Where rKey = '" & RegKey & "' and Store = N'" & SvStore & "'"
    '        'Sq = Sq & " and S.SAID = '0'"
    '        'FindOutAmtRcd(Sq & " and S.IDate = '" & txtSDate.Text & "' and InOutType = 5 and (OutAmt <> 0  or OutAmtC <> 0)")
    '        Dim oQry As String = " and InOutType = 5 and (OutAmt <> 0  or OutAmtC <> 0)"
    '        FindIO_OutRecord(SvStore, txtSDate.Text, txtSDate.Text, "", oQry, "0", False)
    '        Get_AboutTitleOut()
    '        cboOAbt.DataSource = AboutOut_Table
    '        cboOAbt.DisplayMember = "Abt"
    '        'End If
    '        txtClrs()
    '    Else
    '        MsgBox("Fail!")
    '    End If
    'End Sub

    Private Sub btnCashOut_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Dim Rmk As String = txtORemark.Text.Trim
        Rmk = Rmk.Replace(vbCrLf, " ")
        Rmk = Rmk.Replace("'", "")
        Rmk = Rmk.Replace("""", "")

        Dim Abt As String = cboOAbt.Text.Trim
        Abt = Abt.Replace(vbCrLf, " ")
        Abt = Abt.Replace("'", "")
        Abt = Abt.Replace("""", "")

        Dim SvStore As String = LoginStore

        If Abt = "" Then
            MsgBox("အကြောင်းအရာ !")
            Exit Sub
        End If
        'Dim STime As String = Now.TimeOfDay().ToString()
        Dim C_Type As Integer = 5
        Dim Amt As Double = ChangeNumber(txtOPay.Text)
        If Amt <= 0 Then
            MsgBox("Wrong Amount!")
            Exit Sub
        End If
        Dim VNo As String = "အသုံးစားရိတ်"

        Dim jON As New JObject()
        jON("RegKey") = RegKey
        jON("txtODate") = txtODate.Text
        jON("VNo") = VNo
        jON("Amt") = Convert.ToDecimal(Amt)
        jON("Abt") = Abt
        jON("Rmk") = Rmk
        jON("SvStore") = SvStore
        jON("C_Type") = C_Type.ToString
        jON("LoginDate") = LoginDate.ToString
        jON("LoginCounter") = LoginCounter
        jON("LoginUser") = LoginUser
        jON("LoginStore") = LoginStore
        jON("Ctr_Section_AID") = Ctr_Section_AID.ToString

        Dim jsonSend As String = jON.ToString()
        Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("InOut/DoInsertExpense", jsonSend)
        If rspDict.ContainsKey("message") Then
            If rspDict("std") = 0 Then
                Dim oQry As String = "Expense" ' " and InOutType = 5 and (OutAmt <> 0  or OutAmtC <> 0)"
                FindIO_OutRecord(SvStore, txtSDate.Text, txtSDate.Text, "", oQry, "0", False)
                Get_AboutTitleOut()
                cboOAbt.DataSource = AboutOut_Table
                cboOAbt.DisplayMember = "Abt"
                txtClrs()
            Else
                MsgBox(rspDict("message").ToString())
            End If
        End If

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtSAmtC.Text = ""
        txtSAmtKs.Text = ""
        FrmFindOutAmt.ShowDialog()
    End Sub

    Private Sub txtSCName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            PnlSupCust.Visible = True
            If DoSle = "Supplier" Then
                Find_List_Sup(txtSCName.Text)
            End If
        Else
            PnlSupCust.Visible = False
        End If
    End Sub
    Private Sub Find_List_Sup(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    da = New SqlDataAdapter("Select Top(100)  AID,SName,PhNo,Address From TblSProfile Where SName like N'%" &
            '                            v1 & "%' order by SName", conn)
            '    da.Fill(ds, "A")
            'Else
            Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select  AID,SName,PhNo,Address From TblSProfile Where UPPER(SName) like UPPER('%" &
                                           v1 & "%')  order by SName", con_off)
                da.Fill(ds, "A")
            'End If
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("SName").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("PhNo").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("Address").ToString
                        DataGridView2.Rows(j).Cells(3).Value = .Item("AID")
                        DataGridView2.Rows(j).Height = 25
                    End With
                Next
            Else
                PnlSupCust.Visible = False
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
        PnlSupCust.Visible = False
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
                PnlSupCust.Visible = False
            Case Keys.Up
                If PnlSupCust.Visible = True And DataGridView2.RowCount > 1 And DataGridView2.CurrentRow.Index = 0 Then
                    txtSCName.Focus()
                End If
        End Select
    End Sub
    Private Sub txtSCName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSCName.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If PnlSupCust.Visible = True And DataGridView2.RowCount > 1 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If
            Case Keys.Enter
                PnlSupCust.Visible = False
                cboName_TextChanged()
        End Select
    End Sub

    'Private Sub cboName_TextChanged() 'sender As Object, e As EventArgs)
    '    If DoSle = "Supplier" Then
    '        Dim Q1 As String = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.OAmt) "
    '        Q1 = Q1 & " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID   Group By D1.SAID),0)) As Amt,"
    '        Q1 = Q1 & "((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.FAmt) "
    '        Q1 = Q1 & " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID  Group By D1.SAID),0)) As FrAmt"
    '        Dim ds As New DataSet
    '        ds = New DataSet()
    '        Dim da As SqlDataAdapter
    '        da = New SqlDataAdapter("Select Top(1)  AID," & Q1 & " From TblSProfile As S Where SName = N'" & txtSCName.Text & "' and rKey = '" & RegKey & "'", conn)
    '        da.Fill(ds, "A")
    '        If ds.Tables("A").Rows().Count > 0 Then
    '            Dim Amt As Double = ds.Tables("A").Rows(0).Item("Amt")
    '            Dim FrAmt As Double = ds.Tables("A").Rows(0).Item("FrAmt")
    '            If Amt > 0 Then
    '                lblSAmtKs.Text = "ပေးရန်ရှိ ks"
    '                txtSAmtKs.Text = Tp(CStr(Amt))
    '            Else
    '                lblSAmtKs.Text = "ရရန်ရှိ ks"
    '                txtSAmtKs.Text = Tp(CStr(-1 * Amt))
    '            End If

    '            If FrAmt > 0 Then
    '                lblSAmtC.Text = "ပေးရန်ရှိ" & Std_Currency
    '                txtSAmtC.Text = Tp(CStr(FrAmt))
    '            Else
    '                lblSAmtC.Text = "ရရန်ရှိ" & Std_Currency
    '                txtSAmtC.Text = Tp(CStr(-1 * FrAmt))
    '            End If
    '            AID.Text = ds.Tables("A").Rows(0).Item("AID").ToString
    '        Else
    '            txtClrs()
    '        End If
    '    Else
    '        txtClrs()
    '    End If
    'End Sub

    Private Sub cboName_TextChanged()
        If DoSle = "Supplier" Then
            'Dim Q1 As String = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.OAmt) "
            'Q1 = Q1 & " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID   Group By D1.SAID),0)) As Amt,"
            'Q1 = Q1 & "((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.FAmt) "
            'Q1 = Q1 & " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID  Group By D1.SAID),0)) As FrAmt"
            'Dim ds As New DataSet
            'ds = New DataSet()
            'Dim da As SqlDataAdapter
            'da = New SqlDataAdapter("Select Top(1)  AID," & Q1 & " From TblSProfile As S Where SName = N'" & txtSCName.Text & "' and rKey = '" & RegKey & "'", conn)
            'da.Fill(ds, "A")

            Dim Jo As New JObject()
            Jo("RegKey") = RegKey
            Jo("CName") = txtSCName.Text
            Dim Jts As String = Jo.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api_2 As ApiResult = PostJsonToApi_2("InOut/FindSupplierByNameWithBalance", Jts)
            Dim Dt_2 As DataTable
            Me.Cursor = Cursors.Arrow
            If api_2.Success Then
                Dt_2 = api_2.Table
            Else
                MsgBox("Error: " & api_2.Message & " (Code: " & api_2.ErrorCode & ")")
                Dt_2 = Nothing
            End If

            If Dt_2.Rows().Count > 0 Then
                Dim Amt As Double = Dt_2.Rows(0).Item("Amt")
                Dim FrAmt As Double = Dt_2.Rows(0).Item("FrAmt")
                If Amt > 0 Then
                    lblSAmtKs.Text = "ပေးရန်ရှိ ks"
                    txtSAmtKs.Text = Tp(CStr(Amt))
                Else
                    lblSAmtKs.Text = "ရရန်ရှိ ks"
                    txtSAmtKs.Text = Tp(CStr(-1 * Amt))
                End If
                If FrAmt > 0 Then
                    lblSAmtC.Text = "ပေးရန်ရှိ" & Std_Currency
                    txtSAmtC.Text = Tp(CStr(FrAmt))
                Else
                    lblSAmtC.Text = "ရရန်ရှိ" & Std_Currency
                    txtSAmtC.Text = Tp(CStr(-1 * FrAmt))
                End If
                AID.Text = Dt_2.Rows(0).Item("AID").ToString
            Else
                txtClrs()
            End If
        Else
            txtClrs()
        End If
    End Sub

    Private Sub cboType_DropDownClosed(sender As Object, e As EventArgs) Handles cboType.DropDownClosed
        If cboType.Text = "ကုန်သွင်းသူထံသို့" Then
            txtSAmtC.Text = ""
            txtSAmtKs.Text = ""
            DoSle = "Supplier"

            FrmFindOutAmt.cboSup.DataSource = AllLoadSupplier()
            FrmFindOutAmt.cboSup.DisplayMember = "SName"
            FrmFindOutAmt.Label2.Text = "ကုန်သွင်းသူ"

            pnl_Oth.Visible = False
            pnl_Sup.Visible = True

            IniClr()
            btnSup.BackColor = Sl_MainLeft
            btnSup.ForeColor = Color.White
            txtClrs()
            PnlSupCust.Visible = False
        Else
            txtSAmtC.Text = ""
            txtSAmtKs.Text = ""
            DoSle = "Used"

            cboOAbt.DataSource = AboutOut_Table
            cboOAbt.DisplayMember = "Abt"

            FrmFindOutAmt.cboSup.DataSource = AboutOut_Table
            FrmFindOutAmt.cboSup.DisplayMember = "Abt"
            FrmFindOutAmt.Label2.Text = "ခေါင်းစဉ်"

            pnl_Oth.Visible = True
            pnl_Sup.Visible = False

            IniClr()
            btnUsed.BackColor = Sl_MainLeft
            btnUsed.ForeColor = Color.White
            txtClrs()
            PnlSupCust.Visible = False
        End If
    End Sub
End Class
