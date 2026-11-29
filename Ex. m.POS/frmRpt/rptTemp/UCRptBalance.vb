Imports System.Collections.Specialized.BitVector32
Imports System.Data.SqlClient
Imports System.Net.Http
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.Exporting.XPS.Schema
Public Class UCRptBalance
    Public Shared U As UCRptBalance
    Public Shared Dgv_Balance As DataGridView
    Public Shared lbl_Profit As Label
    Public DoSle As String
    'Public Shared S_Cbo As ComboBox
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        cboType.SelectedIndex = 0
        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"

        If x_VrInPoint = True Then
            Dgv_Balance.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Balance.Columns(2).DefaultCellStyle.Format = "N0"
        End If

    End Sub
    Public Sub IniClr()
        btnProfit.BackColor = Color.White
        btnProfit.ForeColor = Color.Black

        btnBalance.BackColor = Color.White
        btnBalance.ForeColor = Color.Black

        Dgv_Balance.Visible = False
        PnlProfitLoss.Visible = False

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
    Private Sub UCRptBalance_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvBalance)
        Dgv_Balance = Me.DgvBalance
        lbl_Profit = Me.lblProfit
        Dgv_Balance.Location = New Point(1, 134)
        Dgv_Balance.Width = 1091
        Dgv_Balance.Height = 478
    End Sub

    Public Sub Std_Visi(ByVal std As Boolean)
        txtSDate.Visible = std
        PicrSDate.Visible = std
        txtEDate.Visible = std
        PicrEDate.Visible = std

    End Sub
    Private Sub btnProfit_Click(sender As Object, e As EventArgs) Handles btnProfit.Click
        If pb_PL_PL = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        UCRptOut.U.Do_Dgv = "Profit"
        IniClr()
        cboMonth.Visible = True
        cboYear.Visible = True
        DoSle = "Profit"
        PnlProfitLoss.Visible = True
        lblTitle.Text = btnProfit.Text
        btnProfit.BackColor = Sl_MainLeft
        btnProfit.ForeColor = Color.White
        Std_Visi(False)
    End Sub

    Private Sub btnBalance_Click(sender As Object, e As EventArgs) Handles btnBalance.Click
        If pb_PL_BL = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        UCRptOut.U.Do_Dgv = "Balance"
        IniClr()
        cboMonth.Visible = False
        cboYear.Visible = False
        DoSle = "Balance"
        Dgv_Balance.Visible = True
        lblTitle.Text = btnBalance.Text
        btnBalance.BackColor = Sl_MainLeft
        btnBalance.ForeColor = Color.White
        Std_Visi(True)
    End Sub

    Private Async Function Button4_ClickAsync(sender As Object, e As EventArgs) As Task Handles PictureBox4.Click
        Me.Cursor = Cursors.WaitCursor
        Select Case DoSle
            Case "Balance"
                If pb_PL_BL = 0 Then
                    MsgBox("Not Allowed!")
                    Me.Cursor = Cursors.Arrow
                    Exit Function
                End If
                UCRptOut.U.Do_Dgv = "Balance"
                'If SrvCloud = "f" Then
                '    Dim Dt1 As String = " and IDate Between '" & txtSDate.Text & "' and '" & txtEDate.Text & "'"
                '    Dim Dt2 As String = " and RDate Between '" & txtSDate.Text & "' and '" & txtEDate.Text & "'"
                '    Dim St As String = ""
                '    If cboStore.Text <> "" Then
                '        St = cboStore.Text ' " and Store = N'" & cboStore.Text & "'"
                '    Else
                '        St = "none"
                '    End If
                '    Dim C_Std As String = "None"
                '    If Std_Currency <> "" Then C_Std = Std_Currency
                '    RptBalance(Dt1, Dt2, St, C_Std)
                'Else
                ReportBalance(txtSDate.Text, txtEDate.Text, cboStore.Text)
                'End If

            Case "Profit"
                If pb_PL_PL = 0 Then
                    MsgBox("Not Allowed!")
                    Me.Cursor = Cursors.Arrow
                    Exit Function
                End If
                UCRptOut.U.Do_Dgv = "Profit"
                If cboYear.Text = "" Then
                    MsgBox("ခုနှစ်ထည့်ပါ")
                    Me.Cursor = Cursors.Arrow
                    Exit Function
                End If
                Dim Mt As Integer = 0
                If cboMonth.Text <> "" Then
                    Mt = cboMonth.Text
                End If
                'ReportProfit(cboYear.Text, Mt, cboStore.Text)
                '=============
                Dim yr As String = cboYear.Text
                Dim mnth As Integer = CInt(cboMonth.SelectedValue) ' လအလိုက် 0 သို့မဟုတ် ဂဏန်း
                Dim storeName As String = If(cboStore.Text = "အားလုံး", "", cboStore.Text)
                Dim profitSys As Integer = If(St_ProfitSys = 1, 1, 0)

                ' API ကို လှမ်းခေါ်ခြင်း
                Dim reportData As ReportProfitResponse = Await GetReportProfitFromApiAsync(DbName, yr, mnth, storeName, profitSys, RegKey)
                If reportData IsNot Nothing Then
                    ' ရလာတဲ့ တန်ဖိုးများကို UI Controls တွေဆီ ထည့်ပြခြင်း
                    txtSellAmt.Text = Tp(reportData.SellAmt)
                    txtCOGS.Text = Tp(reportData.COGS)
                    txtGp.Text = Tp(reportData.GP)
                    txtExpense.Text = Tp(reportData.Expense)
                    txtDMTotal.Text = Tp(reportData.DMTotal)
                    txtFix.Text = Tp(reportData.Fix)
                    txtProfit.Text = Tp(reportData.Profit)
                    txtOthIn.Text = Tp(reportData.OthIn)
                    txtTotal.Text = Tp(reportData.Total)
                    lbl_Profit.Text = reportData.ProfitLabel
                End If
                '============
                AddDgvProfit()
        End Select
        Me.Cursor = Cursors.Arrow
    End Function
    Private Sub AddDgvProfit()
        Dim r_dt As DataTable = New DataTable()
        r_dt.Columns.AddRange(New DataColumn() {New DataColumn("No", GetType(Integer)), New DataColumn("Abt", GetType(String)), New DataColumn("Amt", GetType(Double)), New DataColumn("Store", GetType(String))})
        Dim R As DataRow '= r_dt.NewRow()

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 1, Label2.Text, txtSellAmt.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 2, Label6.Text, txtCOGS.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 3, Label9.Text, txtGp.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 4, Label13.Text, txtExpense.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 5, Label11.Text, txtDMTotal.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 6, Label15.Text, txtFix.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 7, Label17.Text, txtProfit.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 8, Label3.Text, txtOthIn.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 9, Label8.Text, txtTotal.Text, cboStore.Text))

        With Dgv_Balance
            .DataSource = Nothing
            If r_dt.Rows().Count > 0 Then
                .AutoGenerateColumns = False
                .ColumnCount = 4
                .Columns(0).DataPropertyName = "No"
                .Columns(1).DataPropertyName = "Abt"
                .Columns(2).DataPropertyName = "Amt"
                .Columns(3).DataPropertyName = "Store"
                .DataSource = r_dt
            End If
        End With

    End Sub
    Public Sub ReportBalance(ByVal Dt1 As String, ByVal Dt2 As String, ByVal St_2 As String)
        Dim St As String = St_2
        If St_2 = "" Then
            St = "none"
        End If
        Dim Dt As String = " and IDate Between '" & Dt1 & "' and '" & Dt2 & "'"
        Dim DtR As String = " and RDate Between '" & Dt1 & "' and '" & Dt2 & "'"

        'Dim dt_1 As String = Dt.Replace("/", "^")
        'Dim dt_2 As String = DtR.Replace("/", "^")
        'Dim Stroe_ As String = St.Replace("/", "^")
        'Stroe_ = Stroe_.Replace("+", "§")
        Dim C_Std As String = "None"
        If Std_Currency <> "" Then C_Std = Std_Currency

        'Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptData/RptBalance_113/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName &
        '    "/" & RegKey & "/" & dt_1 & "/" & dt_2 & "/" & Stroe_ & "/" & C_Std & "/" & St_ProfitSys
        'Dim dt_get As DataTable = Api_DtTable(url_)

        'String RegKey = Data.GetProperty("regKey").GetString();
        '    String Dt = Data.GetProperty("Dt").GetString();
        '    String DtR = Data.GetProperty("DtR").GetString();
        '    String Sstore = Data.GetProperty("Sstore").GetString();
        '    String cury = Data.GetProperty("cury").GetString();
        '    String St_ProfitSys = Data.GetProperty("St_ProfitSys").GetString();

        Dim dt_get As DataTable
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Dt") = Dt
        jsonObject("DtR") = DtR
        jsonObject("Sstore") = St
        jsonObject("cury") = C_Std
        jsonObject("St_ProfitSys") = St_ProfitSys.ToString
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_2("Updated/RptBalance_113", jsonToSend)
        If api.Success Then
            dt_get = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            dt_get = Nothing
        End If

        With Dgv_Balance
            .DataSource = Nothing
            If dt_get.Rows().Count > 0 Then
                .AutoGenerateColumns = False
                .ColumnCount = 4
                .Columns(0).DataPropertyName = "No"
                .Columns(1).DataPropertyName = "Abt"
                .Columns(2).DataPropertyName = "Amt"
                .Columns(3).DataPropertyName = "Store"
                .DataSource = dt_get
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
            End If
        End With
    End Sub

    'Public Async Function GetReportProfitFromApiAsync(
    'ByVal dbName As String,
    'ByVal year_ As String,
    'ByVal month_ As Integer,
    'ByVal store_ As String,
    'ByVal stProfitSys As Integer,
    'ByVal regKey As String) As Task(Of ReportProfitResponse)

    '    Dim baseUrl As String = HttpPrefix & "/api/report/profit-report/"
    '    'Dim baseUrl As String = "http://localhost:61554/api/report/profit-report/"
    '    ' Query Parameters များကို စုစည်းခြင်း

    '    Dim queryParams As String = "?year=" & Uri.EscapeDataString(year_) &
    '                            "&month=" & month_.ToString() &
    '                            "&store=" & Uri.EscapeDataString(store_) &
    '                            "&stProfitSys=" & stProfitSys.ToString() &
    '                            "&_regKey=" & Uri.EscapeDataString(regKey)
    '    Dim fullUrl As String = baseUrl & Uri.EscapeDataString(dbName) & queryParams
    '    Using client As New HttpClient()
    '        Try
    '            Dim target As Uri = Module_Api.BusinessUri(baseUrl)
    '            client.DefaultRequestHeaders.Add("X-Zaythe-Access-Key", SessionFor(target).Key)
    '            Dim response As HttpResponseMessage = Await client.GetAsync(fullUrl)
    '            If response.IsSuccessStatusCode Then
    '                Dim jsonString As String = Await response.Content.ReadAsStringAsync()
    '                ' Newtonsoft.Json (Json.NET) ကို အသုံးပြု၍ Model သို့ Parse လုပ်ခြင်း
    '                Dim result As ReportProfitResponse = JsonConvert.DeserializeObject(Of ReportProfitResponse)(jsonString)
    '                Return result
    '            Else
    '                Throw New Exception("API Error: " & response.ReasonPhrase)
    '            End If
    '        Catch ex As Exception
    '            MessageBox.Show("Error calling API: " & ex.Message)
    '            Return Nothing
    '        End Try
    '    End Using
    'End Function


    'Public Sub ReportProfit(ByVal Year_ As String, ByVal Month_ As Integer, ByVal Store_ As String) ', ByVal SubQry As String)
    '    Dim StoreStOpeinig As String = " and rKey = '" & RegKey & "'"
    '    Dim StStore As String = "အားလုံး"
    '    Dim F_Month As Integer = 1
    '    If Store_ <> "" Then
    '        StoreStOpeinig = StoreStOpeinig & " and  store = N'" & Store_ & "'"
    '        StStore = Store_
    '    End If
    '    Dim Dy_Opening As Date
    '    Dim Dy_Current As Date

    '    If Year_ <> "" And Month_.ToString <> "0" Then
    '        Dim Mt As Integer = 0
    '        Dim yr As Integer = 0
    '        If Month_ = 1 Then
    '            Mt = 13
    '            yr = CInt(Year_) - 1
    '        Else
    '            Mt = Month_
    '            yr = Year_
    '        End If
    '        Dy_Opening = DateSerial(yr, Mt, 1)
    '        Dy_Current = DateSerial(CInt(Year_), Month_ + 1, 0)
    '    End If
    '    If Month_.ToString = "0" Then
    '        Dim yr As Integer = ChangeNumber(Year_)
    '        Dy_Opening = DateSerial(yr, 1, 1)
    '        Dy_Current = DateSerial(yr, 12, 31)
    '        F_Month = 12
    '    End If

    '    Dim lblProfit As String = "PPrice"
    '    If St_ProfitSys = 1 Then
    '        lblProfit = "PPriceLP"
    '    End If
    '    Dim StRevenue As Double = GetString_to_Double("Select SUM(Qty * (Price - ISNULL(Discount,0))) as Total From TblSale Where IDate Between '" &
    '                                                  Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and Barcode !=''" & StoreStOpeinig)
    '    Dim SrvAmt As Double = GetString_to_Double("Select SUM(Qty * (Price - ISNULL(Discount,0))) as Total From TblSale Where IDate Between '" & Dy_Opening.AddDays(0) &
    '                                               "' and '" & Dy_Current & "' and Barcode = ''" & StoreStOpeinig)
    '    Dim ProfitAmt As Double = GetString_to_Double("Select Sum(Qty * ((Price - Discount) - " & lblProfit & ")) As Amt From TblSale Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and Barcode !=''" & StoreStOpeinig)
    '    txtSellAmt.Text = Tp(StRevenue)
    '    Dim COGS As Double = GetString_to_Double("Select Sum(Qty *  " & lblProfit & ") As Amt From TblSale Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "'" & StoreStOpeinig & " and Barcode !=''")
    '    txtCOGS.Text = Tp(COGS)
    '    Dim GP As Double = ProfitAmt '- SrvAmt
    '    txtGp.Text = Tp(GP)
    '    'အခြားအသုံးစာရင်း ငွေစာရင်းခေါင်းစဉ်အလိုက်
    '    Dim Other_Cost As Double = OtherCost("Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmtC From TblBalance Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and VcFc = '2'" & StoreStOpeinig & " and CAID = '0'", StStore)
    '    txtExpense.Text = Tp(Other_Cost)
    '    Dim U_D1 As Double = GetString_to_Double("Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(PPrice,0)),0) As Amt from TblUsgDmg   Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' And U_Std = 1" & StoreStOpeinig)
    '    Dim U_D2 As Double = GetString_to_Double("Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(PPrice,0)),0) As Amt from TblUsgDmg   Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' And U_Std = 2" & StoreStOpeinig)
    '    txtDMTotal.Text = Tp(U_D1 + U_D2)
    '    Dim Fixed_Cost As Double = Dept_Fix_PL(Dy_Opening.AddDays(0), StoreStOpeinig, F_Month, StStore)
    '    txtFix.Text = Tp(Fixed_Cost)
    '    Dim TFixedCost As Double = Other_Cost + Fixed_Cost
    '    txtProfit.Text = Tp((GP - TFixedCost) - (U_D1 + U_D2))
    '    Dim Other_Income As Double = GetString_to_Double("Select ISNULL(Sum(ISNULL(InAmt,0) - ISNULL(DisAmt,0)),0) As OAmtC From TblBalance Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and InOutType = '7'" & StoreStOpeinig & " and CAID = '0'")
    '    txtOthIn.Text = Tp(Other_Income + SrvAmt)
    '    txtTotal.Text = Tp((Other_Income + SrvAmt) + (GP - TFixedCost)) - (U_D1 + U_D2)
    '    lbl_Profit.Text = cboYear.Text & " - " & cboMonth.Text
    'End Sub
    'Public Sub ReportProfit(ByVal Year_ As String, ByVal Month_ As Integer, ByVal Store_ As String) ', ByVal SubQry As String)
    '    Dim StoreStOpeinig As String = " and rKey = '" & RegKey & "'"
    '    Dim StStore As String = "အားလုံး"
    '    Dim F_Month As Integer = 1
    '    If Store_ <> "" Then
    '        StoreStOpeinig = StoreStOpeinig & " and  store = N'" & Store_ & "'"
    '        StStore = Store_
    '    End If
    '    Dim Dy_Opening As Date
    '    Dim Dy_Current As Date

    '    If Year_ <> "" And Month_.ToString <> "0" Then 'Or Month_.ToString <> "0") Then
    '        Dim Mt As Integer = 0
    '        Dim yr As Integer = 0
    '        If Month_ = 1 Then
    '            Mt = 13
    '            yr = CInt(Year_) - 1
    '        Else
    '            Mt = Month_
    '            yr = Year_
    '        End If
    '        Dy_Opening = DateSerial(yr, Mt, 1)
    '        Dy_Current = DateSerial(CInt(Year_), Month_ + 1, 0)
    '    End If
    '    If Month_.ToString = "0" Then
    '        Dim yr As Integer = ChangeNumber(Year_)
    '        Dy_Opening = DateSerial(yr, 1, 1)
    '        Dy_Current = DateSerial(yr, 12, 31)
    '        F_Month = 12
    '    End If

    '    Dim lblProfit As String = "PPrice"
    '    If St_ProfitSys = 1 Then
    '        lblProfit = "PPriceLP"
    '    End If

    '    Dim StRevenue As Double = GetString_to_Double("Select SUM(Qty * (Price - ISNULL(Discount,0))) as Total From TblSale Where IDate Between '" &
    '                                                  Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and Barcode !=''" & StoreStOpeinig)
    '    Dim SrvAmt As Double = GetString_to_Double("Select SUM(Qty * (Price - ISNULL(Discount,0))) as Total From TblSale Where IDate Between '" & Dy_Opening.AddDays(0) &
    '                                               "' and '" & Dy_Current & "' and Barcode = ''" & StoreStOpeinig)

    '    Dim ProfitAmt As Double = GetString_to_Double("Select Sum(Qty * ((Price - Discount) - " & lblProfit & ")) As Amt From TblSale Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and Barcode !=''" & StoreStOpeinig)

    '    txtSellAmt.Text = Tp(StRevenue)
    '    Dim COGS As Double = GetString_to_Double("Select Sum(Qty *  " & lblProfit & ") As Amt From TblSale Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "'" & StoreStOpeinig & " and Barcode !=''")
    '    txtCOGS.Text = Tp(COGS)
    '    Dim GP As Double = ProfitAmt '- SrvAmt
    '    txtGp.Text = Tp(GP)
    '    'အခြားအသုံးစာရင်း ငွေစာရင်းခေါင်းစဉ်အလိုက်
    '    Dim Other_Cost As Double = OtherCost("Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmtC From TblBalance Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and VcFc = '2'" & StoreStOpeinig & " and CAID = '0'", StStore)
    '    txtExpense.Text = Tp(Other_Cost)

    '    Dim U_D1 As Double = GetString_to_Double("Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(PPrice,0)),0) As Amt from TblUsgDmg   Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' And U_Std = 1" & StoreStOpeinig)
    '    Dim U_D2 As Double = GetString_to_Double("Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(PPrice,0)),0) As Amt from TblUsgDmg   Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' And U_Std = 2" & StoreStOpeinig)
    '    txtDMTotal.Text = Tp(U_D1 + U_D2)
    '    'Depecration အတွက် ထည့်ရန်
    '    Dim Fixed_Cost As Double = Dept_Fix_PL(Dy_Opening.AddDays(0), StoreStOpeinig, F_Month, StStore)
    '    ' Dim FixItem As Double = Dept_Fix_PL(Dy_Opening.AddDays(0), StoreDept, F_Month)
    '    '"INSERT INTO TbFixedAccess (IDate,Store,Title,PrdMonth,LstDate,Amount,PerAmt,Remark,rKey) values ('"
    '    txtFix.Text = Tp(Fixed_Cost)
    '    Dim TFixedCost As Double = Other_Cost + Fixed_Cost
    '    'AddDgv("Total Fixed Cost", StStore, TFixedCost, StRevenue, Color.White)
    '    'AddDGV("Net Profit", StStore, GP - TFixedCost, StRevenue, Color.LightBlue)

    '    txtProfit.Text = Tp((GP - TFixedCost) - (U_D1 + U_D2))
    '    'InOutType = 7
    '    'TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey)
    '    Dim Other_Income As Double = GetString_to_Double("Select ISNULL(Sum(ISNULL(InAmt,0) - ISNULL(DisAmt,0)),0) As OAmtC From TblBalance Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and InOutType = '7'" & StoreStOpeinig & " and CAID = '0'")
    '    'AddDGV("Other Income", StStore, Other_Income, "", Color.White)
    '    txtOthIn.Text = Tp(Other_Income + SrvAmt)
    '    'AddDGV("TOTAL", StStore, Other_Income + (GP - TFixedCost), StRevenue, Color.LightGreen)
    '    txtTotal.Text = Tp((Other_Income + SrvAmt) + (GP - TFixedCost)) - (U_D1 + U_D2)
    '    'Dim Staff_Cost As Double = GetString_to_Double("Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmtC From TblBalance Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and Hr = '1'" & StoreStOpeinig)
    '    'AddDgv("ဝန်ထမ်းနှင့်သက်ဆိုင်သောစားရိတ် (HR)", "မှတ်ချက်", Staff_Cost, StRevenue, Color.LightGray)
    '    lbl_Profit.Text = cboYear.Text & " - " & cboMonth.Text
    'End Sub

    'Private Function Dept_Fix_PL(ByVal SDt As String, ByVal StoStr As String, ByVal NumMonth As Integer, ByVal Store As String) As Double
    '    Dim Rtn As Double = 0
    '    ' '"INSERT INTO TbFixedAccess (IDate,Store,Title,PrdMonth,LstDate,Amount,PerAmt,Remark,rKey) values ('"
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    Dim Sq As String = "Select Title,ISNULL(PerAmt,0) As InAmt,AID,Store,Remark From TbFixedAccess Where LstDate >='" & SDt & "' and IDate <= '" & SDt & "'" & StoStr
    '    If NumMonth = 12 Then
    '        Dim input As String = SDt
    '        Dim dt As Date
    '        If Date.TryParseExact(input, "dd/MM/yyyy", Nothing,
    '                  Globalization.DateTimeStyles.None, dt) Then
    '            Dim lastDayOfYear As Date = New Date(dt.Year, 12, 31)
    '            Dim eDt As String = lastDayOfYear.ToString("yyyy-MM-dd")
    '            Dim sDt_n As String = dt.ToString("yyyy-MM-dd")
    '            Sq = "Select Title,ISNULL(PerAmt,0) As InAmt,AID,Store,Remark From TbFixedAccess Where LstDate >='" & sDt_n & "' and IDate <= '" & eDt & "'" & StoStr
    '        End If
    '    End If
    '    da = New SqlDataAdapter(Sq, conn)
    '    da.Fill(ds, "A")
    '    For J = 0 To ds.Tables("A").Rows.Count - 1
    '        '###
    '        Dim Multip_Month As Integer = 1
    '        If NumMonth = 12 Then
    '            Multip_Month = 0
    '            For k As Integer = 0 To 11
    '                Dim Ck_Date As Date = SDt
    '                Dim New_Dt As Date = Ck_Date.AddMonths(k)
    '                If GetString_to_ID("Select Top(1) AID From TbFixedAccess AS S Where LstDate >='" & New_Dt.ToString("yyyy-MM-dd") & "' and IDate <= '" & New_Dt.ToString("yyyy-MM-dd") &
    '                                   "'" & StoStr & " and AID = '" & ds.Tables("A").Rows(J).Item("AID") & "'") > 0 Then
    '                    Multip_Month += 1
    '                End If
    '            Next
    '        End If
    '        '###
    '        Dim Amt_ As Double = ds.Tables("A").Rows(J).Item("InAmt") * Multip_Month
    '        Rtn += Amt_
    '    Next
    '    Return Rtn
    'End Function

    'Private Function OtherCost(ByVal Str As String, ByVal Store As String) As Double
    '    Dim Rtn As Double = 0
    '    Dim da As SqlClient.SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlClient.SqlDataAdapter(Str, conn)
    '    da.Fill(ds, "A")
    '    For J = 0 To ds.Tables("A").Rows.Count - 1
    '        Dim Amt_ As Double = ds.Tables("A").Rows(J).Item("OAmtC")
    '        If Amt_ <> 0 Then
    '            Rtn += Amt_
    '            'AddDgv(ds.Tables("A").Rows(J).Item("STitle").ToString, Store, Amt_, "", Color.White)
    '        End If
    '    Next
    '    'Next
    '    Return Rtn
    'End Function

    Public Function AdDtRow(ByVal R As DataRow, ByVal no As Integer, ByVal abt As String, ByVal amt As Double, ByVal store As String) As DataRow
        R("No") = no
        R("Abt") = abt
        R("Amt") = amt
        R("Store") = store
        Return R
    End Function
    'Public Function RptBalance(ByVal dt1 As String, ByVal dt2 As String, ByVal store As String, ByVal cury As String)
    '    Dim r_dt As DataTable = New DataTable()
    '    r_dt.Columns.AddRange(New DataColumn() {New DataColumn("No", GetType(Integer)), New DataColumn("Abt", GetType(String)), New DataColumn("Amt", GetType(Double)), New DataColumn("Store", GetType(String))})
    '    Dim Dt As String = dt1 '.Replace("^", "/")
    '    Dim DtR As String = dt2 '.Replace("^", "/")
    '    Dim Sstore As String = store '.Replace("^", "/")
    '    Dim St As String = ""
    '    Dim Sub_Qry As String = ""
    '    Dim Grp_Store As String = ""

    '    If Sstore <> "none" Then
    '        St = " and Store = N'" & Sstore & "'"
    '        Sub_Qry = " and  D1.Store = S.Store"
    '        Grp_Store = " Group By Store "
    '    Else
    '        Sstore = "အားလုံး"
    '    End If

    '    Dim i As Integer = 1

    '    Dim da As SqlDataAdapter
    '    Dim ds As DataSet = New DataSet()
    '    Dim Stro As String = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchasePrice As D1 where  rKey = '" & RegKey & "'" & Sub_Qry & "),0) As RemAmt,"
    '    Dim P1 As String = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" & RegKey & "'" & Dt & Sub_Qry & "),0) As PAmt,"
    '    Dim BkP1 As String = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and CashType <> 'CASH' and rKey = '" & RegKey & "'" & Dt & Sub_Qry & "),0) As bkPAmt,"
    '    Dim P2 As String = "ISNULL((Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" & RegKey & "'" & Dt & Sub_Qry & "),0) As PQty,"
    '    Dim P1F As String = "ISNULL((Select  Sum(Qty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 And rKey = '" & RegKey & "'" & Dt & Sub_Qry & "),0) As PAmtF,"
    '    Dim P2F As String = "ISNULL((Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" & RegKey & "'" & Dt & Sub_Qry & "),0) As PQtyF,"
    '    Dim S01 As String = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & Dt & Sub_Qry & " and CID > 0  and CashType = 'CASH'),0) As CrdSAmt,"
    '    Dim S011 As String = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & Dt & Sub_Qry & " and CID > 0  and CashType = 'CASH' and Barcode <> ''),0) As CrdSAmtNoSrv," 'New Adding
    '    Dim BSale As String = "ISNULL((Select  (Sum(Qty * Price) - Sum(Qty * Discount)) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "' and CashType <> 'CASH'" & Dt & Sub_Qry & "),0) As BkSAmt,"
    '    Dim S2 As String = "ISNULL((Select  Sum(Qty) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & Dt & Sub_Qry & "),0) As SQty,"
    '    Dim PR1 As String = "ISNULL((Select  Sum(RQty * Price) As Amt  from TblPurchase As D1 where CrAID = 0 and rKey = '" & RegKey & "'" & DtR & Sub_Qry & "),0) As PRAmt,"
    '    Dim PR2 As String = "ISNULL((Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" & RegKey & "'" & DtR & Sub_Qry & "),0) As PRQty,"
    '    Dim PR3 As String = "ISNULL((Select  Sum(RQty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" & RegKey & "'" & DtR & Sub_Qry & "),0) As PRAmtF,"
    '    Dim PR4 As String = "ISNULL((Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" & RegKey & "'" & DtR & Sub_Qry & "),0) As PRQtyF,"
    '    Dim SR1 As String = "ISNULL((Select  Sum(RQty * (Price -  ISNULL(Discount,0))) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & DtR & Sub_Qry & "),0) As SRAmt,"
    '    Dim SR2 As String = "ISNULL((Select  Sum(RQty) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & DtR & Sub_Qry & "),0) As SRQty,"

    '    Dim lblProfit As String = "PPrice"
    '    If St_ProfitSys = 1 Then
    '        lblProfit = "PPriceLP"
    '    End If
    '    'Sale/Discount/Profit/Service
    '    Dim S1 As String = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "' and Barcode <> ''" & Dt & Sub_Qry & "),0) As SAmt,"
    '    Dim S6 As String = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "' and Barcode = ''" & Dt & Sub_Qry & "),0) As SrvAmt,"
    '    Dim S3 As String = "ISNULL((Select  Sum(Qty * Discount) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "' and Barcode <> ''" & Dt & Sub_Qry & "),0) As SDisc,"
    '    Dim S3_1 As String = "ISNULL((Select  Sum(Qty * Discount) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "' and Barcode = ''" & Dt & Sub_Qry & "),0) As SrvDisc,"
    '    Dim S5 As String = "ISNULL((Select  Sum(Qty * ((Price - Discount) - " & lblProfit & ")) As Amt  from TblSale As D1 where  rKey = '" &
    '        RegKey & "' and Barcode <> ''" & Dt & Sub_Qry & "),0) As SProfit,"
    '    'End
    '    Dim Sq_ As String = "Select " & PR1 & PR2 & PR3 & PR4 & SR1 & SR2 & S01 & S011 & S1 & S2 & S3 & S3_1 & S5 & S6 & BSale & P1 & BkP1 & P2 & P1F & P2F & Stro & "ISNULL(SUM(Qty),0) As Qt from TblStock As S Where rKey = '" & RegKey & "'" & St & Grp_Store
    '    da = New SqlDataAdapter(Sq_, conn)
    '    Dim R As DataRow = r_dt.NewRow()
    '    da.Fill(ds, "E")

    '    For k As Integer = 0 To ds.Tables("E").Rows.Count - 1
    '        r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables("E").Rows(k)("Qt")), Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း တန်ဘိုး", Convert.ToDouble(ds.Tables("E").Rows(k)("RemAmt")), Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables("E").Rows(k)("PQty")), Sstore))
    '        Dim PurAmt As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("PAmt"))
    '        Dim Bkpur As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("bkPAmt"))

    '        If Bkpur > 0 Then
    '            i += 1
    '            R = r_dt.NewRow()
    '            r_dt.Rows.Add(AdDtRow(R, i, "Bank ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး", Bkpur, Sstore))
    '            i += 1
    '            R = r_dt.NewRow()
    '            r_dt.Rows.Add(AdDtRow(R, i, "Cash ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး", PurAmt - Bkpur, Sstore))
    '        End If

    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း တန်ဘိုး", PurAmt, Sstore))
    '        i += 1

    '        If cury <> "None" Then
    '            R = r_dt.NewRow()
    '            r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း အရေအတွက် (" & cury & ")", Convert.ToDouble(ds.Tables("E").Rows(k)("PQtyF")), Sstore))
    '            i += 1
    '            R = r_dt.NewRow()
    '            r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း တန်ဘိုး (" & cury & ")", Convert.ToDouble(ds.Tables("E").Rows(k)("PAmtF")), Sstore))
    '            i += 1
    '        End If

    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables("E").Rows(k)("SQty")), Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "အကြွေးအရောင်း", Convert.ToDouble(ds.Tables("E").Rows(k)("CrdSAmt")), Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        Dim C_Sale As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("SAmt")) - Convert.ToDouble(ds.Tables("E").Rows(k)("CrdSAmtNoSrv"))
    '        If C_Sale < 0 Then C_Sale = 0
    '        r_dt.Rows.Add(AdDtRow(R, i, "လက်ငင်းအရောင်း", C_Sale, Sstore))
    '        Dim tDis As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("SDisc")) + Convert.ToDouble(ds.Tables("E").Rows(k)("SrvDisc"))
    '        Dim tSale As Double = (Convert.ToDouble(ds.Tables("E").Rows(k)("SAmt")) + Convert.ToDouble(ds.Tables("E").Rows(k)("SrvAmt"))) - tDis
    '        Dim bkSale As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("BkSAmt"))
    '        Dim SrvAmt As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("SrvAmt")) ' - Convert.ToDouble(ds.Tables("E").Rows(k)("SrvDisc"))
    '        'Dim sPrt As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("SrvAmt"))
    '        If bkSale > 0 Then
    '            i += 1
    '            R = r_dt.NewRow()
    '            r_dt.Rows.Add(AdDtRow(R, i, "Bank ဖြင့်ရောင်းရငွေ", bkSale, Sstore))
    '            i += 1
    '            R = r_dt.NewRow()
    '            r_dt.Rows.Add(AdDtRow(R, i, "Cash ဖြင့်ရောင်းရငွေ", (tSale - bkSale), Sstore))
    '        End If

    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း အရောင်းပစ္စည်း တန်ဘိုး", Convert.ToDouble(ds.Tables("E").Rows(k)("SAmt")), Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း ဝန်ဆောင်မှု တန်ဘိုး", SrvAmt, Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "လျော့ငွေ", tDis, Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း ရောင်းရငွေ", tSale, Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းအရောင်းမှ အမြတ်ငွေ", Convert.ToDouble(ds.Tables("E").Rows(k)("SProfit")), Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ အရေအတွက်", Convert.ToDouble(ds.Tables("E").Rows(k)("PRQty")), Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ တန်ဘိုး", Convert.ToDouble(ds.Tables("E").Rows(k)("PRAmt")), Sstore))
    '        i += 1

    '        If cury <> "None" Then
    '            R = r_dt.NewRow()
    '            r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ အရေအတွက် (" & cury & ")", Convert.ToDouble(ds.Tables("E").Rows(k)("PRQtyF")), Sstore))
    '            i += 1
    '            R = r_dt.NewRow()
    '            r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ တန်ဘိုး (" & cury & ")", Convert.ToDouble(ds.Tables("E").Rows(k)("PRAmtF")), Sstore))
    '            i += 1
    '        End If

    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပြန်ဝင် အရေအတွက်", Convert.ToDouble(ds.Tables("E").Rows(k)("SRQty")), Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပြန်ဝင် တန်ဘိုး", Convert.ToDouble(ds.Tables("E").Rows(k)("SRAmt")), Sstore))
    '        i += 1
    '    Next

    '    Dim Stq1 As String = " +  ISNULL(S.OAmt,0)"
    '    Dim Stq2 As String = " +  ISNULL(S.FAmt,0)"
    '    If cboStore.Text <> "" Then
    '        Stq1 = ""
    '        Stq2 = ""
    '    End If

    '    Dim CAmt As Double = 0
    '    Dim PAmt As String = " ISNULL((Select Sum( (ISNULL(InAmt,0) + ISNULL(DisAmt,0))  - ISNULL(OutAmt,0)) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" & RegKey & "'" & St & " Group By D1.CAID),0)"
    '    Dim BuyAmt As String = "(ISNULL((Select (Sum((ISNULL(Price,0) - ISNULL(Discount,0)) * ISNULL(Qty,0)) ) from TblSale As D1 where D1.CID = S.AID and rKey = '" & RegKey & "'" & St & " Group by D1.CID),0)" & Stq1 & ") - "
    '    Dim Sq_c As String = "Select ISNULL((" & BuyAmt & PAmt & "),0) As Blc from TblCProfile As S Where rKey = '" & RegKey & "'"
    '    da = New SqlDataAdapter(Sq_c, conn)
    '    da.Fill(ds, "A")

    '    For j As Integer = 0 To ds.Tables("A").Rows.Count - 1
    '        CAmt += Convert.ToDouble(ds.Tables("A").Rows(j)("Blc"))
    '    Next

    '    R = r_dt.NewRow()
    '    r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်ထံမှ စုစုပေါင်းရရန်ရှိ", CAmt, Sstore))
    '    i += 1

    '    Dim CustPay As Double = 0
    '    Dim Sq_cIO As String = "Select ISNULL(Sum(ISNULL(DisAmt,0)),0) As DAmt,ISNULL(Sum(ISNULL(InAmt,0)),0)  As Blc,ISNULL(Sum(ISNULL(OutAmt,0)),0)  As CustPay from TblBalance As S Where rKey = '" & RegKey & "' and CAID > 0 " & St & Dt
    '    da = New SqlDataAdapter(Sq_cIO, conn)
    '    da.Fill(ds, "B")

    '    For j As Integer = 0 To ds.Tables("B").Rows.Count - 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်မှ သွင်းငွေ", Convert.ToDouble(ds.Tables("B").Rows(j)("Blc")), Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်သို့ လျော့ပေးငွေ", Convert.ToDouble(ds.Tables("B").Rows(j)("DAmt")), Sstore))
    '        i += 1
    '        CustPay = Convert.ToDouble(ds.Tables("B").Rows(j)("CustPay"))
    '    Next

    '    Dim SupAmt As Double = 0
    '    Dim SupAmtF As Double = 0
    '    Dim PAmtS As String = " ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID " & St & " and rKey = '" & RegKey & "' Group By D1.SAID),0)"
    '    Dim BuyAmtS As String = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID " & St & " and rKey = '" & RegKey & "' Group by D1.SID),0)" & Stq1 & ") - "
    '    Dim PAmtCS As String = " ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID " & St & " and rKey = '" & RegKey & "' Group By D1.SAID),0)"
    '    Dim BuyAmtCS As String = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID " & St & " and rKey = '" & RegKey & "'  Group by D1.SID),0)" & Stq2 & ") - "
    '    Dim Sq_s As String = "Select (" & BuyAmtS & PAmtS & ") As Blc,(" & BuyAmtCS & PAmtCS & ") As Blc2 from TblSProfile As S Where rKey = '" & RegKey & "'"
    '    da = New SqlDataAdapter(Sq_s, conn)
    '    da.Fill(ds, "C")

    '    For j As Integer = 0 To ds.Tables("C").Rows.Count - 1
    '        SupAmt += Convert.ToDouble(ds.Tables("C").Rows(j)("Blc"))
    '        SupAmtF += Convert.ToDouble(ds.Tables("C").Rows(j)("Blc2"))
    '    Next

    '    R = r_dt.NewRow()
    '    r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ", SupAmt, Sstore))
    '    i += 1

    '    If cury <> "None" Then
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ (" & cury & ")", SupAmtF, Sstore))
    '        i += 1
    '    End If

    '    Dim Sq_sIO As String = "Select ISNULL(Sum(ISNULL(DisAmtC,0)),0) As DAmtC,ISNULL(Sum(ISNULL(DisAmt,0)),0) As DAmt,ISNULL(Sum(ISNULL(OutAmt,0)),0)  As Blc,"
    '    Sq_sIO = Sq_sIO & "ISNULL(Sum(ISNULL(OutAmtC,0)),0) As Blc2 from TblBalance As S Where rKey = '" & RegKey & "' and SAID > 0 " & St & Dt
    '    da = New SqlDataAdapter(Sq_sIO, conn)
    '    da.Fill(ds, "D")

    '    For j As Integer = 0 To ds.Tables("D").Rows.Count - 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူသို့ ပေးငွေ", Convert.ToDouble(ds.Tables("D").Rows(j)("Blc")), Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူမှ လျော့ငွေ", Convert.ToDouble(ds.Tables("D").Rows(j)("DAmt")), Sstore))
    '        i += 1

    '        If cury <> "None" Then
    '            R = r_dt.NewRow()
    '            r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူသို့ ပေးငွေ (" & cury & ")", Convert.ToDouble(ds.Tables("D").Rows(j)("Blc2")), Sstore))
    '            i += 1
    '            R = r_dt.NewRow()
    '            r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူမှ လျော့ငွေ (" & cury & ")", Convert.ToDouble(ds.Tables("D").Rows(j)("DAmtC")), Sstore))
    '            i += 1
    '        End If
    '    Next
    '    'CustPay
    '    R = r_dt.NewRow()
    '    r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်သို့ ပေးငွေ", CustPay, Sstore))
    '    i += 1

    '    Dim Sq_use As String = "Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(SPrice,0)),0) As Amt,ISNULL(Sum(Qty),0) As Qt   from TblUsgDmg  As S Where rKey = '" & RegKey & "'" & Dt & St & " and U_Std = 1"
    '    da = New SqlDataAdapter(Sq_use, conn)
    '    da.Fill(ds, "F")

    '    For j As Integer = 0 To ds.Tables("F").Rows.Count - 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းယူသုံး အရေအတွက်", Convert.ToDouble(ds.Tables("F").Rows(j)("Qt")), Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းယူသုံး တန်ဘိုး", Convert.ToDouble(ds.Tables("F").Rows(j)("Amt")), Sstore))
    '        i += 1
    '    Next

    '    Dim Sq_Dmg As String = "Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(SPrice,0)),0) As Amt,ISNULL(Sum(Qty),0) As Qt   from TblUsgDmg  As S Where rKey = '" & RegKey & "'" & Dt & St & " and U_Std = 2"
    '    da = New SqlDataAdapter(Sq_Dmg, conn)
    '    da.Fill(ds, "G")

    '    For j As Integer = 0 To ds.Tables("G").Rows.Count - 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "ပျက်စီးဆုံးရှုံး အရေအတွက်", Convert.ToDouble(ds.Tables("G").Rows(j)("Qt")), Sstore))
    '        i += 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "ပျက်စီးဆုံးရှုံး တန်ဘိုး", Convert.ToDouble(ds.Tables("G").Rows(j)("Amt")), Sstore))
    '        i += 1
    '    Next

    '    Dim Sq_IO As String = "Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmt,ISNULL(Sum(ISNULL(OutAmtC,0) - ISNULL(DisAmtC,0)),0) As OAmtC,ISNULL(Sum(ISNULL(InAmt,0) - ISNULL(DisAmt,0)),0) As IAmt from TblBalance  As S Where rKey = '" & RegKey & "' and Edit_Std = '0' and SAID = '0' and CAID = '0'" & Dt & St
    '    da = New SqlDataAdapter(Sq_IO, conn)
    '    da.Fill(ds, "H")

    '    For j As Integer = 0 To ds.Tables("H").Rows.Count - 1
    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "အခြားထွက်ငွေပေါင်း", Convert.ToDouble(ds.Tables("H").Rows(j)("OAmt")), Sstore))
    '        i += 1

    '        If cury <> "None" Then
    '            R = r_dt.NewRow()
    '            r_dt.Rows.Add(AdDtRow(R, i, "အခြားထွက်ငွေပေါင်း (" & cury & ")", Convert.ToDouble(ds.Tables("H").Rows(j)("OAmtC")), Sstore))
    '            i += 1
    '        End If

    '        R = r_dt.NewRow()
    '        r_dt.Rows.Add(AdDtRow(R, i, "အခြားဝင်ငွေပေါင်း", Convert.ToDouble(ds.Tables("H").Rows(j)("IAmt")), Sstore))
    '        i += 1
    '    Next
    '    'Dim dt_get As DataTable = Api_DtTable(url_)
    '    With Dgv_Balance
    '        .DataSource = Nothing
    '        If r_dt.Rows().Count > 0 Then
    '            .AutoGenerateColumns = False
    '            .ColumnCount = 4
    '            .Columns(0).DataPropertyName = "No"
    '            .Columns(1).DataPropertyName = "Abt"
    '            .Columns(2).DataPropertyName = "Amt"
    '            .Columns(3).DataPropertyName = "Store"
    '            .DataSource = r_dt
    '            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '        End If
    '    End With
    '    'Return Ok(DataTableToJSONWithJSONNet(r_dt))
    'End Function

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Dim result As DialogResult = MessageBox.Show("ဆိုင်ဖြင့်ခွဲရှာလျင် ကုန်သွင်းသူ / ဖေါက်သည်များ၏ စာရင်းဖွင့်လက်ကျန်ငွေကို ထည့်သွင်းတွက်ချက်ပေးမည်မဟုတ်ပါ။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Select Case result
            Case DialogResult.OK
                Exit Sub
        End Select
    End Sub

    Private Sub txtEDate_VisibleChanged(sender As Object, e As EventArgs) Handles txtEDate.VisibleChanged
        PictureBox2.Visible = txtEDate.Visible
    End Sub

    Private Sub cboType_DropDownClosed(sender As Object, e As EventArgs) Handles cboType.DropDownClosed
        If cboType.Text = "အရှုံးအမြတ်" Then
            If pb_PL_PL = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If

            UCRptOut.U.Do_Dgv = "Profit"
            IniClr()
            cboMonth.Visible = True
            cboYear.Visible = True
            DoSle = "Profit"
            PnlProfitLoss.Visible = True
            lblTitle.Text = btnProfit.Text
            btnProfit.BackColor = Sl_MainLeft
            btnProfit.ForeColor = Color.White
            Std_Visi(False)
        Else
            If pb_PL_BL = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If
            UCRptOut.U.Do_Dgv = "Balance"
            IniClr()
            cboMonth.Visible = False
            cboYear.Visible = False
            DoSle = "Balance"
            Dgv_Balance.Visible = True
            lblTitle.Text = btnBalance.Text
            btnBalance.BackColor = Sl_MainLeft
            btnBalance.ForeColor = Color.White
            Std_Visi(True)
        End If
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class
Public Class ReportProfitResponse
    Public Property SellAmt As Decimal
    Public Property COGS As Decimal
    Public Property GP As Decimal
    Public Property Expense As Decimal
    Public Property DMTotal As Decimal
    Public Property Fix As Decimal
    Public Property Profit As Decimal
    Public Property OthIn As Decimal
    Public Property Total As Decimal
    Public Property ProfitLabel As String
End Class