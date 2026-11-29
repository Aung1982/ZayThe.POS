Imports System.Data.SqlClient
Imports System.Drawing.Printing
Imports Newtonsoft.Json.Linq
Public Class UC_PSup2
    Public Shared U As UC_PSup2
    Private _toolTip As New ToolTip()
    Private GridPrinter As DataGridPrinter

    Public Shared Dgv_Sup As DataGridView
    Public Shared Dgv_Sup2 As DataGridView
    Public Shared Dgv_All As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        If Std_Currency <> "" Then
            DGVAllList.Columns(5).HeaderText = "ပေးရန်ကျန် (" & Std_Currency & ")"
            DgvSup.Columns(4).HeaderText = "ပေးရန်ကျန် (" & Std_Currency & ")"

            DgvSup2.Columns(5).HeaderText = "ပေးငွေ (" & Std_Currency & ")"
            DgvSup2.Columns(6).HeaderText = "လျော့ငွေ (" & Std_Currency & ")"
        Else
            DGVAllList.Columns(5).Visible = False
            DgvSup.Columns(4).Visible = False

            DgvSup2.Columns(5).Visible = False
            DgvSup2.Columns(6).Visible = False
        End If

        PicrSDate.Visible = False
        PicrEDate.Visible = False
        PictureBox4.Visible = False

        lblAddress.Visible = False

        CboSName.Visible = False
        txtSDate.Visible = False
        txtEDate.Visible = False
        chkAll.Visible = False

        If Std_Currency <> "" Then
            lblBalanceC.Visible = True
            lblCury.Visible = True
            lblCury.Text = Std_Currency
        Else
            lblBalanceC.Visible = False
            lblCury.Visible = False
        End If
        GetAllSupplierByList() '" Where  rKey = '" & RegKey & "'")

        If x_VrInPoint = True Then
            Dgv_All.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_All.Columns(5).DefaultCellStyle.Format = "N2"

            Dgv_Sup.Columns(3).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(4).DefaultCellStyle.Format = "N2"

            Dgv_Sup2.Columns(3).DefaultCellStyle.Format = "N2"
            Dgv_Sup2.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_Sup2.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_Sup2.Columns(6).DefaultCellStyle.Format = "N2"
        Else
            Dgv_All.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_All.Columns(5).DefaultCellStyle.Format = "N0"

            Dgv_Sup.Columns(3).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(4).DefaultCellStyle.Format = "N0"

            Dgv_Sup2.Columns(3).DefaultCellStyle.Format = "N0"
            Dgv_Sup2.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_Sup2.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_Sup2.Columns(6).DefaultCellStyle.Format = "N0"
        End If
        cboSearchType.SelectedIndex = 1
    End Sub
    Private Sub ToolTpLoad()
        Dim Info1 As String = "ENTER (Find)."
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(CboSName, Info1)
    End Sub
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSearchType.SelectedIndexChanged
        If cboSearchType.Text = "တစ်ဦးချင်း" Then
            Dgv_All.Visible = False
            Dgv_Sup.Visible = True
            Dgv_Sup2.Visible = True
            PicrSDate.Visible = True
            PicrEDate.Visible = True
            PictureBox4.Visible = True
            lblAddress.Visible = True

            CboSName.Visible = True
            txtSDate.Visible = True
            txtEDate.Visible = True
            chkAll.Visible = True
            GetAllSupplierByList() '" Where  rKey = '" & RegKey & "'")
        Else
            Dgv_All.Visible = True
            Dgv_Sup.Visible = False
            Dgv_Sup2.Visible = False

            PicrSDate.Visible = False
            PicrEDate.Visible = False
            PictureBox4.Visible = False
            lblAddress.Visible = False

            CboSName.Visible = False
            txtSDate.Visible = False
            txtEDate.Visible = False
            chkAll.Visible = False
            CboSName.DataSource = AllLoadSupplier()
            CboSName.DisplayMember = "SName"
        End If
    End Sub

    'Public Sub LoadDgvAll(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim PAmt As String = " ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)"
    '        Dim BuyAmt As String = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID and rKey = '" & RegKey & "' Group by D1.SID),0) +  ISNULL(S.OAmt,0)) - "

    '        Dim PAmtC As String = " ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)"
    '        Dim BuyAmtC As String = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID and rKey = '" & RegKey & "' Group by D1.SID),0) +  ISNULL(S.FAmt,0)) - "
    '        Dim Sq_ As String = "Select (" & BuyAmt & PAmt & ") As Blc,(" & BuyAmtC & PAmtC & ") As Blc2,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,SName,PhNo,Address,AID,OAmt,FAmt from TblSProfile As S " & v1

    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With DGVAllList
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 9
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "SName"
    '                .Columns(2).DataPropertyName = "PhNo"
    '                .Columns(3).DataPropertyName = "Address"
    '                .Columns(4).DataPropertyName = "Blc"
    '                .Columns(5).DataPropertyName = "Blc2"
    '                If Std_Currency <> "" Then
    '                    .Columns(5).Visible = True
    '                Else
    '                    .Columns(5).Visible = False
    '                End If
    '                .Columns(6).DataPropertyName = "AID"
    '                .Columns(7).DataPropertyName = "OAmt"
    '                .Columns(8).DataPropertyName = "FAmt"
    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r0 As Double = ds.Tables("E").Compute("SUM(Blc)", "")
    '                Dim r2 As Double = ds.Tables("E").Compute("SUM(Blc2)", "")
    '                R("Address") = "Total"
    '                R("Blc") = r0
    '                R("Blc2") = r2
    '                ds.Tables("E").Rows.Add(R)
    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b

    '                lblBalanceKs.Text = CStr(r0)
    '                lblBalanceC.Text = CStr(r2)
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub

    Public Sub GetAllSupplierByList()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetAllSupplierByList", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DGVAllList
                .DataSource = Nothing
                If dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "SName"
                    .Columns(2).DataPropertyName = "PhNo"
                    .Columns(3).DataPropertyName = "Address"
                    .Columns(4).DataPropertyName = "Blc"
                    .Columns(5).DataPropertyName = "Blc2"
                    If Std_Currency <> "" Then
                        .Columns(5).Visible = True
                    Else
                        .Columns(5).Visible = False
                    End If
                    .Columns(6).DataPropertyName = "AID"
                    .Columns(7).DataPropertyName = "OAmt"
                    .Columns(8).DataPropertyName = "FAmt"
                    Dim R As DataRow = dt.NewRow
                    Dim r0 As Double = dt.Compute("SUM(Blc)", "")
                    Dim r2 As Double = dt.Compute("SUM(Blc2)", "")
                    R("Address") = "Total"
                    R("Blc") = r0
                    R("Blc2") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b

                    lblBalanceKs.Text = CStr(r0)
                    lblBalanceC.Text = CStr(r2)
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub UCPSupplierList_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dgv_All = Me.DGVAllList
        Dgv_Sup = Me.DgvSup
        Dgv_Sup2 = Me.DgvSup2

        Dgv_All.Location = New Point(1, 134)
        Dgv_All.Width = 1091
        Dgv_All.Height = 478

        Dgv_Sup.Location = New Point(1, 134)
        Dgv_Sup.Width = 533
        Dgv_Sup.Height = 478

        Dgv_Sup2.Location = New Point(534, 134)
        Dgv_Sup2.Width = 558
        Dgv_Sup2.Height = 478

        Dgv_All.Visible = True
        Dgv_Sup.Visible = False
        Dgv_Sup2.Visible = False

        DesignDGV(DGVAllList)
        DesignDGV(DgvSup)
        DesignDGV(DgvSup2)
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
    Private Sub FindDta()
        If CboSName.Text = "" Then
            MsgBox("ကုန်သွင်းသူကို ရွေးချယ်ပါ။")
            Exit Sub
        End If
        Dim Sq As String = ""

        If chkAll.Checked = False Then
            Sq = " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'"
        End If
        'LoadByOne(Sq, CboSName.Text)
        GetSupplierNameByList(Sq, CboSName.Text)
    End Sub
    Private Sub GetSupplierNameByOne(ByVal S_Name As String)
        Dim SetStr As String = ""
        Dim Str2 As String = ""

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("S_Name") = S_Name
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        'Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetSupplierNameByOne", jsonToSend)
        'Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        If dt.Rows().Count > 0 Then
            lblAddress.Text = "Address: " & dt.Rows(0).Item("Address").ToString & ",  Ph.No. " & dt.Rows(0).Item("PhNo").ToString
            Dim Amt As Double = dt.Rows(0).Item("Amt")
            If Amt > 0 Then
                SetStr = SetStr & "ပေးရန်ရှိငွေ၊ " & Amt & ",  "
            Else
                SetStr = SetStr & "ကြိုတင်ငွေ၊ " & (-1 * Amt) & ",  "
            End If

            Dim AmtC As Double = dt.Rows(0).Item("FrAmt")
            If AmtC > 0 Then
                Str2 = Str2 & "ပေးရန်ရှိငွေ (C)၊ " & AmtC & "."
            Else
                Str2 = Str2 & "ကြိုတင်ငွေ (C)၊ " & (-1 * AmtC) & "."
            End If
            lblBalanceKs.Text = CStr(Amt)
            lblBalanceC.Text = CStr(AmtC)
        End If
    End Sub
    'Private Sub SupGetAmt(ByVal S_Name As String)
    '    Dim SetStr As String = ""
    '    Dim Str2 As String = ""
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    Dim Q1 As String = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" & RegKey & "' Group By D.SID),0) + S.OAmt) "
    '    Q1 = Q1 & " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)) As Amt,"
    '    Q1 = Q1 & "ISNULL(((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" & RegKey & "' Group By D.SID),0) + S.FAmt) "
    '    Q1 = Q1 & " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)),0) As FrAmt"
    '    Dim Qry As String = "Select Top(1) AID,SName,PhNo,Address," & Q1 & " from TblSProfile As S Where rKey = '" & RegKey & "' and SName = N'" & S_Name & "' Order By AID DESC"

    '    da = New SqlDataAdapter(Qry, conn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows().Count > 0 Then
    '        lblAddress.Text = "Address: " & ds.Tables("E").Rows(0).Item("Address").ToString & ",  Ph.No. " & ds.Tables("E").Rows(0).Item("PhNo").ToString
    '        Dim Amt As Double = ds.Tables("E").Rows(0).Item("Amt")
    '        If Amt > 0 Then
    '            SetStr = SetStr & "ပေးရန်ရှိငွေ၊ " & Amt & ",  "
    '        Else
    '            SetStr = SetStr & "ကြိုတင်ငွေ၊ " & (-1 * Amt) & ",  "
    '        End If

    '        Dim AmtC As Double = ds.Tables("E").Rows(0).Item("FrAmt")
    '        If AmtC > 0 Then
    '            Str2 = Str2 & "ပေးရန်ရှိငွေ (C)၊ " & AmtC & "."
    '        Else
    '            Str2 = Str2 & "ကြိုတင်ငွေ (C)၊ " & (-1 * AmtC) & "."
    '        End If
    '        lblBalanceKs.Text = CStr(Amt)
    '        lblBalanceC.Text = CStr(AmtC)
    '    End If
    'End Sub
    'Public Sub LoadByOne(ByVal valDate As String, ByVal SName As String)
    '    Try

    '        GetSupplierNameByOne(SName)

    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim SupName As String = " and S.SID = (Select Top(1) AID From TblSProfile Where SName = N'" & SName & "' and rKey = '" & RegKey & "')"
    '        Dim Sq As String = " Where  rKey = '" & RegKey & "'"
    '        Dim Sq_ As String = "Select  ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,Max(Store) Store,Max(IDate) as IDate,VNo,Sum(Qty * Price) as Total,Sum(Qty * ISNULL(FPrice,0)) as FTotal from TblPurchase As S "
    '        Sq_ = Sq_ & Sq & valDate & SupName & " Group By VNo"
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_Sup
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 6
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "Total"
    '                .Columns(4).DataPropertyName = "FTotal"
    '                If Std_Currency <> "" Then
    '                    .Columns(4).Visible = True
    '                Else
    '                    .Columns(4).Visible = False
    '                End If
    '                .Columns(5).DataPropertyName = "Store"

    '                'New 
    '                Dim r01() As String
    '                'Dim r02 As Double = 0
    '                Dim A1 As Double = 0
    '                Dim A2 As Double = 0
    '                If chkAll.Checked = True And cboSearchType.Text = "တစ်ဦးချင်း" Then
    '                    'Add Starting Amount
    '                    Dim R0 As DataRow = ds.Tables("E").NewRow
    '                    r01 = GetString_to_2Val("Select ISNULL(OAmt,0) As Amt,ISNULL(FAmt,0) As FAmt From TblSProfile Where  rKey = '" & RegKey & "' and SName = N'" & SName & "'")
    '                    R0("VNo") = "စာရင်းဖွင့်လက်ကျန်"
    '                    A1 = ChangeNumber(r01(0))
    '                    A2 = ChangeNumber(r01(1))
    '                    R0("Total") = A1
    '                    R0("FTotal") = A2
    '                    ds.Tables("E").Rows.Add(R0)
    '                End If
    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")
    '                Dim r3 As Double = ds.Tables("E").Compute("SUM(FTotal)", "")
    '                R("VNo") = "Total"
    '                R("Total") = r2 '+ A1
    '                R("FTotal") = r3 '+ A2
    '                ds.Tables("E").Rows.Add(R)
    '                'End
    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '            End If
    '        End With
    '        ReportSub(valDate, SName)
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub GetSupplierNameByList(ByVal valDate As String, ByVal SName As String)
        Try
            GetSupplierNameByOne(SName)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("S_Name") = SName
            jsonObject("valDate") = valDate
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            'Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetSupplierNameByList", jsonToSend)
            'Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With Dgv_Sup
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Total"
                    .Columns(4).DataPropertyName = "FTotal"
                    If Std_Currency <> "" Then
                        .Columns(4).Visible = True
                    Else
                        .Columns(4).Visible = False
                    End If
                    .Columns(5).DataPropertyName = "Store"
                    'Dim r01() As String
                    Dim A1 As Double = 0
                    Dim A2 As Double = 0
                    If chkAll.Checked = True And cboSearchType.Text = "တစ်ဦးချင်း" Then

                        Dim JO As New JObject()
                        JO("RegKey") = RegKey
                        JO("S_Name") = SName
                        Dim JTS As String = JO.ToString()
                        Dim dt_2 As DataTable
                        Dim api_2 As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetSupplierOpeningAmount", JTS)
                        'Me.Cursor = Cursors.Arrow
                        If api.Success Then
                            dt_2 = api_2.Table
                        Else
                            MsgBox("Error: " & api_2.Message & " (Code: " & api_2.ErrorCode & ")")
                            Exit Sub
                        End If

                        If dt_2.Rows().Count > 0 Then
                            A1 = dt_2.Rows(0).Item("Amt")
                            A2 = dt_2.Rows(0).Item("FAmt")
                        End If
                        'r01 = GetString_to_2Val("Select ISNULL(OAmt,0) As Amt,ISNULL(FAmt,0) As FAmt From TblSProfile Where  rKey = '" & RegKey & "' and SName = N'" & SName & "'")
                        Dim R0 As DataRow = dt.NewRow
                        R0("VNo") = "စာရင်းဖွင့်လက်ကျန်"
                        R0("Total") = A1
                        R0("FTotal") = A2
                        dt.Rows.Add(R0)
                    End If

                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(FTotal)", "")
                    R("VNo") = "Total"
                    R("Total") = r2 '+ A1
                    R("FTotal") = r3 '+ A2
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
            GetSupplierNameByListForRight(valDate, SName)
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub GetSupplierNameByListForRight(ByVal valDate_ As String, ByVal SName_ As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("SName_") = SName_
            jsonObject("valDate_") = valDate_
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            'Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetSupplierNameByListForRight", jsonToSend)
            'Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With Dgv_Sup2
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Abt"
                    .Columns(3).DataPropertyName = "OutAmt"
                    .Columns(4).DataPropertyName = "DisAmt"
                    .Columns(5).DataPropertyName = "OutAmtC"
                    .Columns(6).DataPropertyName = "DisAmtC"
                    If Std_Currency <> "" Then
                        .Columns(5).Visible = True
                        .Columns(6).Visible = True
                    Else
                        .Columns(5).Visible = False
                        .Columns(6).Visible = False
                    End If
                    .Columns(7).DataPropertyName = "Store"
                    .Columns(8).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(OutAmt)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisAmt)", "")
                    Dim r4 As Double = dt.Compute("SUM(OutAmtC)", "")
                    Dim r5 As Double = dt.Compute("SUM(DisAmtC)", "")
                    R("Abt") = "Total"
                    R("OutAmt") = r2
                    R("DisAmt") = r3
                    R("OutAmtC") = r4
                    R("DisAmtC") = r5
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    'Public Sub ReportSub(ByVal valDate_ As String, ByVal SName_ As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim SupName As String = " and S.SAID = (Select Top(1) AID From TblSProfile Where SName = N'" & SName_ & "' and rKey = '" & RegKey & "')"
    '        Dim Sq As String = " Where  rKey = '" & RegKey & "'"
    '        Dim Sq_ As String = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,IDate,OutAmt,OutAmtC,DisAmt,DisAmtC,Abt,Remark,Store from TblBalance As S "
    '        Sq_ = Sq_ & Sq & valDate_ & SupName
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_Sup2
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 9
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "Abt"
    '                .Columns(3).DataPropertyName = "OutAmt"
    '                .Columns(4).DataPropertyName = "DisAmt"
    '                .Columns(5).DataPropertyName = "OutAmtC"
    '                .Columns(6).DataPropertyName = "DisAmtC"
    '                If Std_Currency <> "" Then
    '                    .Columns(5).Visible = True
    '                    .Columns(6).Visible = True
    '                Else
    '                    .Columns(5).Visible = False
    '                    .Columns(6).Visible = False
    '                End If
    '                .Columns(7).DataPropertyName = "Store"
    '                .Columns(8).DataPropertyName = "Remark"
    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r2 As Double = ds.Tables("E").Compute("SUM(OutAmt)", "")
    '                Dim r3 As Double = ds.Tables("E").Compute("SUM(DisAmt)", "")
    '                Dim r4 As Double = ds.Tables("E").Compute("SUM(OutAmtC)", "")
    '                Dim r5 As Double = ds.Tables("E").Compute("SUM(DisAmtC)", "")
    '                R("Abt") = "Total"
    '                R("OutAmt") = r2
    '                R("DisAmt") = r3
    '                R("OutAmtC") = r4
    '                R("DisAmtC") = r5
    '                ds.Tables("E").Rows.Add(R)
    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        If cboSearchType.Text = "တစ်ဦးချင်း" Then
            FindDta()
        Else
            GetAllSupplierByList() '" Where  rKey = '" & RegKey & "'")
        End If
    End Sub

    Private Sub cboSearchType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSearchType.DropDownClosed
        If cboSearchType.Text = "တစ်ဦးချင်း" Then
            Dgv_Sup.Visible = True
            Dgv_Sup2.Visible = True
        Else
            Dgv_All.Visible = True
        End If
    End Sub

End Class

