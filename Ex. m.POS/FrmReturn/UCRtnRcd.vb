Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Drawing.Printing
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq
Public Class UCRtnRcd
    Public Shared U As UCRtnRcd
    Dim UC_CloseShop As UCCloseShop = New UCCloseShop
    Private GridPrinter As DataGridPrinter
    Public Shared Dgv_Rpt As DataGridView
    Public Shared Dgv_RptStkAdj As DataGridView
    Public Shared Dgv_History As DataGridView
    Public Shared Sr_Type As String
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        Dgv_Rpt = Me.DataGridView1
        Dgv_RptStkAdj = Me.DataGridView2
        Dgv_History = Me.DgvHistory
        Sr_Type = ""
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("အပျက်စာရင်း (or) ဆိုင်သုံးစာရင်း ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele_Dmg_Usage))
        MenuStrip1.Hide()

        SetBarcode()

        AddComboNormal()
        If x_VrInPoint = True Then
            Dgv_Rpt.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_Rpt.Columns(9).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Rpt.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_Rpt.Columns(9).DefaultCellStyle.Format = "N0"
        End If
        LoadShop()
        cboDoType.SelectedIndex = 0

        cboStoreFrom.Visible = False
        cboStoreTo.Visible = False
        cboValue.Visible = True
    End Sub

    'Private Function GetTbl() As String
    '    Dim Rnt As String = ""
    '    Dim Sq As String = ""
    '    If cboStore.Text <> "" Then
    '        Sq = Sq & " and Store = N'" & cboStore.Text & "'"
    '    End If
    '    Dim Sq_Tran As String = ""
    '    If cboValue.Text <> "" Then
    '        Select Case cboTrnDataType.Text
    '            Case "Barcode"
    '                Sq_Tran = Sq_Tran & " and Barcode = N'" & cboValue.Text & "'"
    '            Case "အမည်"
    '                Sq_Tran = Sq_Tran & " and StockName = N'" & cboValue.Text & "'"
    '            Case "အမျိုးအစား"
    '                Sq_Tran = Sq_Tran & " and Catg = N'" & cboValue.Text & "'"
    '            Case "နေရာ"
    '                Sq_Tran = Sq_Tran & " and Store = N'" & cboValue.Text & "'"
    '        End Select
    '    End If
    '    Select Case cboTrnDataType.Text
    '        Case "နေရာ မှ"
    '            If cboStoreFrom.Text = "" Then
    '                MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ။")
    '                Exit Function
    '            End If
    '            Sq_Tran = Sq_Tran & " and FrmStore = N'" & cboStoreFrom.Text & "'"
    '            If cboStoreTo.Text <> "" Then
    '                Sq_Tran = Sq_Tran & " and ToStore = N'" & cboStoreTo.Text & "'"
    '            End If
    '        Case "နေရာ သို့"
    '            If cboStoreFrom.Text = "" Then
    '                MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ။")
    '                Exit Function
    '            End If
    '            Sq_Tran = Sq_Tran & " and ToStore = N'" & cboStoreFrom.Text & "'"
    '            If cboStoreTo.Text <> "" Then
    '                Sq_Tran = Sq_Tran & " and FrmStore = N'" & cboStoreTo.Text & "'"
    '            End If
    '    End Select

    '    'အရေအတွက်ညှိခြင်း
    '    'ပစ္စည်းရာဇဝင်ကြည့်ရန်
    '    Select Case cboDoType.Text
    '        Case "အရောင်းပြန်ဝင်"
    '            Dim SupName As String = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID  and rKey = '" & RegKey & "'),'') As SC_Name,"
    '            Dim Stro As String = "Catg,UName,RQtyRcd,RDateRcd,Barcode,0 as U_Std,0 as PPrice,AID,"
    '            Dim Sq_ As String = "Select " & SupName & Stro & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,StockName,Store,RDate,VNo,(RQty) As Qt,(RQty * (Price - ISNULL(Discount,0))) as Total,ISNULL(Remark,'') as Rmk"
    '            Sq_ = Sq_ & " from TblSale As S Where RQty > 0  " & Sq_Tran & Sq & " and rKey = '" & RegKey & "' and RDate BETWEEN '" & txtSDate.Text & "' and '" &
    '                txtEDate.Text & "' Order by AID"
    '            Rnt = Sq_
    '            Dgv_Rpt.Columns(9).HeaderText = "ကျသင့်ငွေ (" & Std_Currency & ")"
    '        Case "အဝယ်ပြန်ပို့"
    '            Dim SupName As String = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" & RegKey & "'),'') As SC_Name,"
    '            Dim P_Std As String = "(RQty * Price)  As Total,"
    '            Dim P_StdF As String = "(RQty * FPrice)  As TotalF,"
    '            Dim Stro As String = "Catg,UName,RQtyRcd,RDateRcd,Barcode,0 as U_Std,0 as PPrice,AID,"
    '            Dim Sq_ As String = "Select " & SupName & Stro & P_Std & P_StdF & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,StockName,Store,RDate,VNo,(RQty) As Qt,ISNULL(rRemark,'') as Rmk"
    '            Sq_ = Sq_ & " from TblPurchase As S Where RQty > 0  " & Sq_Tran & Sq & " and rKey = '" & RegKey & "' and RDate BETWEEN '" & txtSDate.Text &
    '                "' and '" & txtEDate.Text & "'  Order By AID"
    '            Rnt = Sq_
    '        Case "အပြောင်းအရွှေ့"
    '            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' as  VNo,Barcode,StockName,Catg,(UName) as Store,(Qty) as Qt,"
    '            Sq_ = Sq_ & "FrmStore as SC_Name,ToStore as RDateRcd,(Remark) as RQtyRcd,(Qty * ISNULL(PPrice,0)) as Total,0  as TotalF,0 as U_Std,0 as PPrice,AID" &
    '                " From TblStockTranfer  Where rKey = '" & RegKey & "'" & Sq_Tran & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
    '            Rnt = Sq_
    '        Case "အပျက်စာရင်း"
    '            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' As VNo,Barcode,StockName,Catg,(Qty) as Qt,"
    '            Sq_ = Sq_ & "Store,(Qty * SPrice) As Total,(UName) as SC_Name,(Remark) as RQtyRcd,0  As TotalF,U_Std,PPrice,AID From TblUsgDmg Where U_Std = 2 and rKey = '" &
    '                RegKey & "'" & Sq_Tran & Sq & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
    '            Rnt = Sq_
    '        Case "ဆိုင်သုံးစာရင်း"
    '            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' As VNo,Barcode,StockName,Catg,(Qty) as Qt,"
    '            Sq_ = Sq_ & "Store,(Qty * SPrice) As Total,(UName) as SC_Name,(Remark) as RQtyRcd,0  As TotalF,U_Std,PPrice,AID From TblUsgDmg Where U_Std = 1 and rKey = '" &
    '                RegKey & "'" & Sq_Tran & Sq & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
    '            Rnt = Sq_
    '    End Select
    '    Sr_Type = cboDoType.Text
    '    Return Rnt
    'End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        If cboDoType.Text = "" Then
            MsgBox("Select ရှာဖွေမှုပုံစံ")
            Exit Sub
        End If
        Label1.Text = cboDoType.Text & " မှတ်တမ်း"
        If cboDoType.Text = "အရေအတွက်ညှိခြင်း" Then
            Sr_Type = cboDoType.Text
            Dgv_Rpt.Visible = False
            Dgv_RptStkAdj.Visible = True
            Dgv_History.Visible = False
            Dim Str As String = " Where IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' and rKey = '" & RegKey & "'"
            If cboValue.Text <> "" Then
                Select Case cboTrnDataType.Text
                    Case "Barcode"
                        Str = Str & " and Barcode = N'" & cboValue.Text & "'"
                    Case "အမည်"
                        Str = Str & " and StockName = N'" & cboValue.Text & "'"
                    Case "အမျိုးအစား"
                        Str = Str & " and Catg = N'" & cboValue.Text & "'"
                    Case "နေရာ"
                        Str = Str & " and Store = N'" & cboValue.Text & "'"
                End Select
            End If
            'SearchStkAdj(Str & " Order by AID")
            GetRtnRcd_StkAdj()
        ElseIf cboDoType.Text = "ပစ္စည်းရာဇဝင်ကြည့်ရန်" Then
            If cboValue.Text = "" Then
                MsgBox("Select barcode!")
                Exit Sub
            End If
            If cboTrnDataType.Text = "" Then
                MsgBox("Select Store!")
                Exit Sub
            End If

            Dgv_Rpt.Visible = False
            Dgv_RptStkAdj.Visible = False
            Dgv_History.Visible = True
            '  UCCloseShop.U.UpdCurrentStock()
            GetRtnRcd_History()
        Else
            Dgv_Rpt.Visible = True
            Dgv_RptStkAdj.Visible = False
            Dgv_History.Visible = False

            GetAllRecord() 'ဒီနေရာကစပြင်
            'GetRtnAllRecord(GetTbl(), cboDoType.SelectedIndex.ToString)
            'ReportSellByDate(GetTbl(), cboDoType.SelectedIndex.ToString)
        End If
    End Sub

    'Private Sub GetAllRecord()
    '    'Dim Sq_Tran As String = ""
    '    If cboValue.Text <> "" Then
    '        Select Case cboTrnDataType.Text
    '            Case "Barcode"
    '                Sq_Tran = Sq_Tran & " and Barcode = N'" & cboValue.Text & "'"
    '            Case "အမည်"
    '                Sq_Tran = Sq_Tran & " and StockName = N'" & cboValue.Text & "'"
    '            Case "အမျိုးအစား"
    '                Sq_Tran = Sq_Tran & " and Catg = N'" & cboValue.Text & "'"
    '            Case "နေရာ"
    '                Sq_Tran = Sq_Tran & " and Store = N'" & cboValue.Text & "'"
    '        End Select
    '    End If
    '    Select Case cboTrnDataType.Text
    '        Case "နေရာ မှ"
    '            If cboStoreFrom.Text = "" Then
    '                MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ။")
    '                Exit Sub
    '            End If
    '            Sq_Tran = Sq_Tran & " and FrmStore = N'" & cboStoreFrom.Text & "'"
    '            If cboStoreTo.Text <> "" Then
    '                Sq_Tran = Sq_Tran & " and ToStore = N'" & cboStoreTo.Text & "'"
    '            End If
    '        Case "နေရာ သို့"
    '            If cboStoreFrom.Text = "" Then
    '                MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ။")
    '                Exit Sub
    '            End If
    '            Sq_Tran = Sq_Tran & " and ToStore = N'" & cboStoreFrom.Text & "'"
    '            If cboStoreTo.Text <> "" Then
    '                Sq_Tran = Sq_Tran & " and FrmStore = N'" & cboStoreTo.Text & "'"
    '            End If
    '    End Select
    '    If cboDoType.Text = "အရောင်းပြန်ဝင်" Then
    '        Dgv_Rpt.Columns(9).HeaderText = "ကျသင့်ငွေ (" & Std_Currency & ")"
    '    End If
    '    Sr_Type = cboDoType.Text
    '    GetRtnAllRecord(Sq_Tran, cboDoType.SelectedIndex.ToString)
    'End Sub
    Private Sub GetAllRecord()

        Dim FilterType As String = "all"
        Dim FilterValue As String = ""
        Dim StoreFrom As String = ""
        Dim StoreTo As String = ""

        Select Case cboTrnDataType.Text
            Case "Barcode"
                FilterType = "barcode"
                FilterValue = cboValue.Text

            Case "အမည်"
                FilterType = "name"
                FilterValue = cboValue.Text

            Case "အမျိုးအစား"
                FilterType = "category"
                FilterValue = cboValue.Text

            Case "နေရာ"
                FilterType = "store"
                FilterValue = cboValue.Text

            Case "နေရာ မှ"

                If cboStoreFrom.Text = "" Then
                    MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ။")
                    Exit Sub
                End If

                FilterType = "from_store"
                StoreFrom = cboStoreFrom.Text
                StoreTo = cboStoreTo.Text

            Case "နေရာ သို့"

                If cboStoreFrom.Text = "" Then
                    MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ။")
                    Exit Sub
                End If

                FilterType = "to_store"
                StoreFrom = cboStoreTo.Text
                StoreTo = cboStoreFrom.Text

        End Select

        If cboDoType.Text = "အရောင်းပြန်ဝင်" Then
            Dgv_Rpt.Columns(9).HeaderText =
            "ကျသင့်ငွေ (" & Std_Currency & ")"
        End If

        Sr_Type = cboDoType.Text
        GetRtnAllRecord(FilterType, FilterValue, StoreFrom, StoreTo, cboDoType.SelectedIndex.ToString())

    End Sub
    Public Sub GetRtnAllRecord(ByVal FilterType As String, ByVal FilterValue As String, ByVal StoreFrom As String, ByVal StoreTo As String, ByVal FindType As String)
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()

            jsonObject("RegKey") = RegKey
            jsonObject("FindType") = FindType
            jsonObject("Store") = cboStore.Text
            jsonObject("StartDate") = txtSDate.Text
            jsonObject("EndDate") = txtEDate.Text

            jsonObject("FilterType") = FilterType
            jsonObject("FilterValue") = FilterValue

            jsonObject("StoreFrom") = StoreFrom
            jsonObject("StoreTo") = StoreTo

            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Return/GetRtnAllRecord", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            With DataGridView1
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 17
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "RDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Store"
                    .Columns(7).DataPropertyName = "Qt"
                    .Columns(8).DataPropertyName = "Total"
                    .Columns(9).DataPropertyName = "TotalF"
                    .Columns(6).HeaderText = "ဆိုင်/ဆိုင်ခွဲ"
                    .Columns(8).HeaderText = "Total"
                    If FindType = "0" Then
                        .Columns(10).HeaderText = "ဖေါက်သည်"
                    Else
                        .Columns(10).HeaderText = "ကုန်သွင်းသူ"
                    End If

                    .Columns(11).HeaderText = "Record Date"
                    .Columns(12).HeaderText = "Record Qty"
                    .Columns(13).DataPropertyName = "Rmk"
                    .Columns(14).DataPropertyName = "U_Std"
                    .Columns(15).DataPropertyName = "PPrice"
                    .Columns(16).DataPropertyName = "AID"
                    .Columns(14).Visible = False
                    .Columns(15).Visible = False
                    .Columns(16).Visible = False
                    If (FindType = "3" Or FindType = "4") Then
                        .Columns(1).HeaderText = "ရက်စွဲ"
                        .Columns(9).Visible = False
                        .Columns(2).Visible = False
                        .Columns(10).Visible = False
                        .Columns(11).Visible = False
                        .Columns(12).HeaderText = "မှတ်ချက်"
                    Else
                        .Columns(9).Visible = True
                        .Columns(2).Visible = True
                        .Columns(10).Visible = True
                        .Columns(11).Visible = True
                    End If
                    If FindType = "2" Then
                        .Columns(2).Visible = False
                        .Columns(8).Visible = True

                        .Columns(9).Visible = False
                    Else
                        .Columns(2).Visible = True
                        .Columns(9).Visible = True
                    End If
                    If FindType = "1" Then
                        .Columns(9).Visible = True
                    Else
                        .Columns(9).Visible = False
                    End If
                    .Columns(10).DataPropertyName = "SC_Name"
                    .Columns(11).DataPropertyName = "RDateRcd"
                    .Columns(12).DataPropertyName = "RQtyRcd"
                    If FindType = "2" Then
                        .Columns(1).HeaderText = "ရက်စွဲ"
                        .Columns(6).HeaderText = "Unit"
                        .Columns(10).HeaderText = "ဆိုင်မှ"
                        .Columns(11).HeaderText = "ဆိုင်သို့"
                        .Columns(12).HeaderText = "မှတ်ချက်"
                        .Columns(8).HeaderText = "Total (ဝယ်ဈေး)"
                        If pr_Record_BPrice = 1 Then
                            .Columns(8).Visible = True
                        Else
                            .Columns(8).Visible = False
                        End If
                    End If

                    If FindType = "1" Or FindType = "0" Then
                        .Columns(13).Visible = True
                    Else
                        .Columns(13).Visible = False
                    End If

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qt)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    If FindType = "1" Then
                        Dim r3 As Double = dt.Compute("SUM(TotalF)", "")
                        R("TotalF") = r3
                    End If
                    R("Store") = "Total"
                    R("Qt") = r1
                    R("Total") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub


    'Public Async Sub UpdCurrentStock_One()
    '    Dim bc_ As String = cboValue.Text
    '    Dim st_ As String = cboTrnDataType.Text
    '    Dim StAdj As String = ""
    '    If (St_StockAdj = 1) Then
    '        StAdj = "+ ISNULL((Select Sum(dfQty) From TblStkAdj As ad Where ad.Barcode = N'" & bc_ & "' and ad.Store = N'" & st_ &
    '            "' and ad.rKey = '" & RegKey & "' Group By ad.Barcode,ad.Store),0)"
    '    End If
    '    Dim Exq_ As String = ""
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet

    '    Dim Pt1 As String = "ISNULL((Select Sum(ISNULL(Qty,0)) from TblPurchase As D Where D.Barcode = N'" & bc_ &
    '        "' and D.Store = N'" & st_ & "' and D.rKey = '" & RegKey & "' Group By Barcode,Store),0)"
    '    Dim Pt1_1 As String = "ISNULL((Select Sum(ISNULL(Qty,0)) from TblStockTranfer As D Where D.Barcode = N'" & bc_ &
    '        "' and D.FrmStore = N'" & st_ & "' and D.rKey = '" & RegKey & "'  Group By Barcode,FrmStore),0)"
    '    Dim Pt1_2 As String = "ISNULL((Select Sum(ISNULL(Qty,0)) from TblStockTranfer As D Where D.Barcode = N'" & bc_ &
    '        "' and D.ToStore = N'" & st_ & "' and D.rKey = '" & RegKey & "'  Group By Barcode,ToStore),0)"
    '    Dim Pt2 As String = "ISNULL((Select Sum(ISNULL(Qty,0)) from TblSale As D Where D.Barcode = N'" & bc_ &
    '        "' and D.Store = N'" & st_ & "' and D.rKey = '" & RegKey & "'  Group By Barcode,Store),0)"
    '    Dim Pt4 As String = "ISNULL((Select Sum(ISNULL(Qty,0)) from TblUsgDmg As D Where D.Barcode = N'" & bc_ &
    '        "' and D.Store = N'" & st_ & "' and D.rKey = '" & RegKey & "'  Group By Barcode,Store),0)"
    '    Dim Exc_Sq As String = "round(((" & Pt1 & " + " & Pt1_2 & " - " & Pt1_1 & ") - (" & Pt2 & " + " & Pt4 & ")),5) " & StAdj & " As EQQty,"

    '    Dim Pprice As String = "ISNULL((Select Sum(ISNULL(Qty,0)) from TblPurchasePrice As D Where D.SName = N'" & bc_ & "' and D.Store = N'" &
    '        st_ & "' and D.rKey = '" & RegKey & "' Group By SName,Store),0) as PPQty,"
    '    Dim dd As String = "Select " & Pprice & Exc_Sq & "Barcode,Store,round(Sum(ISNULL(Qty,0)),5)  As Quantity From TblStock  As S   Where S.rKey = '" &
    '        RegKey & "' and Store = N'" & LoginStore & "' and Barcode = N'" & bc_ & "'  Group By Barcode,Store"
    '    da = New SqlDataAdapter(dd, conn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows().Count > 0 Then
    '        For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '            If ds.Tables("E").Rows(j).Item("Quantity") <> ds.Tables("E").Rows(j).Item("EQQty") Then
    '                Exq_ = Exq_ & "UPDATE TblStock  set Qty = '" & ds.Tables("E").Rows(j).Item("EQQty") & "' where  Barcode = N'" &
    '                    ds.Tables("E").Rows(j).Item("Barcode").ToString & "' and Store = N'" & ds.Tables("E").Rows(j).Item("Store").ToString & "'  and rKey = '" & RegKey & "';"
    '            End If
    '            If ds.Tables("E").Rows(j).Item("PPQty") <> ds.Tables("E").Rows(j).Item("EQQty") Then
    '                Exq_ = Exq_ & UC_CloseShop.JustPPrice_off(ds.Tables("E").Rows(j).Item("Barcode").ToString, ds.Tables("E").Rows(j).Item("EQQty"), ds.Tables("E").Rows(j).Item("Store").ToString)
    '            End If
    '        Next
    '    End If
    '    'End If
    '    If Exq_ <> "" Then
    '        Await CreateTBLAsync(Exq_)
    '    End If
    'End Sub

    'Public Sub StockHistory()
    '    Try
    '        Dim InQty As Double = 0
    '        Dim OutQty As Double = 0
    '        Dim bc_ As String = cboValue.Text
    '        Dim st_ As String = cboTrnDataType.Text
    '        Dim Ord As String = " UNION ALL SELECT '0' AS InQty,N'အော်ဒါ' AS Expr1,convert(varchar,IDate,101) as IDate,Qty AS OutQty,UName FROM TblSSaveDraft AS tout WHERE  (BCode = N'" &
    '            bc_ & "') AND (rKey = '" & RegKey & "') AND (OdType = '1') and (Store = N'" & st_ & "') "
    '        Dim Qy As String = "SELECT Qty AS InQty, N'အဝယ်' AS ID,convert(varchar,IDate,101) as IDate, '0' AS OutQty,UName FROM TblPurchase AS p" &
    '            " WHERE  (Barcode = N'" & bc_ & "') AND (Store = N'" & st_ & "') AND (rKey = '" & RegKey & "') UNION ALL" &
    '            " SELECT Qty AS InQty,N'အပြောင်းအ‌ရွှေ့ အဝင်' AS Expr1,convert(varchar,IDate,101) as IDate,'0' AS OutQty,UName" &
    '            " FROM TblStockTranfer AS tin WHERE  (Barcode = N'" & bc_ & "') AND (ToStore = N'" & st_ & "') AND (rKey = '" & RegKey & "') UNION ALL" &
    '            " SELECT '0' AS InQty, N'အပြောင်းအ‌ရွှေ့ အထွက်' AS Expr1,convert(varchar,IDate,101) as IDate,Qty AS OutQty,UName FROM TblStockTranfer" &
    '            " AS tout WHERE  (Barcode = N'" & bc_ & "') AND (rKey = '" & RegKey & "') AND (FrmStore = N'" & st_ & "') UNION ALL" &
    '            " SELECT '0' AS InQty,N'အရောင်း' AS Expr1,convert(varchar,IDate,101) as IDate, Qty AS OutQty,UName FROM TblSale AS tout" &
    '            " WHERE  (Barcode = N'" & bc_ & "') AND (rKey = '" & RegKey & "') AND (Store = N'" & st_ & "') UNION ALL" &
    '            " SELECT   CASE   WHEN dfQty > 0 THEN  dfQty  ELSE '0'  END AS InQty,N'အရေအတွက်ညှိ' AS Expr1," &
    '            "convert(varchar,IDate,101) as IDate,CASE WHEN dfQty < 0 THEN ((-1) * dfQty)  ELSE '0'  END AS OutQty," &
    '            "Unit as UName FROM TblStkAdj AS tin WHERE  (Barcode = N'" & bc_ & "') AND (Store = N'" & st_ &
    '            "') AND (rKey = '" & RegKey & "') UNION ALL" &
    '            " SELECT '0' AS InQty,N'ဆိုင်သုံး' AS Expr1,convert(varchar,IDate,101) as IDate,Qty AS OutQty,UName FROM TblUsgDmg" &
    '            " AS tout WHERE  (Barcode = N'" & bc_ & "') AND (rKey = '" & RegKey & "') AND (U_Std = '1') and (Store = N'" & st_ & "') UNION ALL" &
    '            " SELECT '0' AS InQty,N'အပျက်' AS Expr1,convert(varchar,IDate,101) as IDate, Qty AS OutQty,UName FROM TblUsgDmg AS tout" &
    '            " WHERE  (Barcode = N'" & bc_ & "') AND (rKey = '" & RegKey & "') AND (U_Std = '2') and (Store = N'" & st_ & "') " & Ord & " ORDER BY IDate ASC"
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet

    '        da = New SqlDataAdapter(Qy, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_History
    '            .Rows.Clear()
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '                    Dgv_History.Rows.Add()
    '                    With ds.Tables("E").Rows(j)
    '                        Dgv_History.Rows(j).Cells(0).Value = j + 1
    '                        Dgv_History.Rows(j).Cells(1).Value = .Item("IDate").ToString
    '                        Dgv_History.Rows(j).Cells(2).Value = .Item("ID").ToString
    '                        Dgv_History.Rows(j).Cells(3).Value = .Item("InQty")
    '                        Dgv_History.Rows(j).Cells(4).Value = .Item("OutQty")
    '                        Dgv_History.Rows(j).Cells(5).Value = .Item("UName").ToString
    '                        InQty += .Item("InQty")
    '                        OutQty += .Item("OutQty")
    '                    End With
    '                Next

    '                Dgv_History.Rows.Add()
    '                Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(2).Value = "Total"
    '                Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(3).Value = InQty
    '                Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(4).Value = OutQty
    '                Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(3).Style.Font = Ft11b
    '                Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(4).Style.Font = Ft11b

    '                Dim rQty As Double = 0
    '                Dim jsonObjectnew As New JObject()
    '                jsonObjectnew("rkey") = RegKey
    '                jsonObjectnew("Barcode") = bc_
    '                jsonObjectnew("Store") = st_
    '                Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Return/GetStockQty", jsonToSendnew)
    '                If responseDictnew.ContainsKey("message") Then
    '                    rQty = ChangeNumber(responseDictnew("message").ToString())
    '                End If
    '                'Dim stQy As String = "Select Qty From TblStock WHERE  (Barcode = N'" &
    '                '                                         bc_ & "') AND (Store = N'" & st_ & "') AND (rKey = '" & RegKey & "')"
    '                'Dim rQty As Double = GetString_to_Double(stQy)
    '                Dgv_History.Rows.Add()
    '                Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(2).Value = "ဆိုင်လက်ကျန်"
    '                Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(3).Value = rQty
    '                Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(4).Value = 0
    '                Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(3).Style.Font = Ft13b

    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

    '            End If
    '        End With
    '        'MsgBox(Sq_)
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub GetRtnRcd_History()
        Try
            Dim InQty As Double = 0
            Dim OutQty As Double = 0
            Dim bc_ As String = cboValue.Text
            Dim st_ As String = cboTrnDataType.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("bc_") = bc_
            jsonObject("st_") = st_
            Dim dt As DataTable
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_2("Return/GetRtnRcd_History", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            With Dgv_History
                .Rows.Clear()
                If dt.Rows().Count > 0 Then
                    For j As Integer = 0 To dt.Rows().Count - 1
                        Dgv_History.Rows.Add()
                        With dt.Rows(j)
                            Dgv_History.Rows(j).Cells(0).Value = j + 1
                            Dgv_History.Rows(j).Cells(1).Value = .Item("IDate").ToString
                            Dgv_History.Rows(j).Cells(2).Value = .Item("ID").ToString
                            Dgv_History.Rows(j).Cells(3).Value = .Item("InQty")
                            Dgv_History.Rows(j).Cells(4).Value = .Item("OutQty")
                            Dgv_History.Rows(j).Cells(5).Value = .Item("UName").ToString
                            InQty += .Item("InQty")
                            OutQty += .Item("OutQty")
                        End With
                    Next

                    Dgv_History.Rows.Add()
                    Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(2).Value = "Total"
                    Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(3).Value = InQty
                    Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(4).Value = OutQty
                    Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(3).Style.Font = Ft11b
                    Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(4).Style.Font = Ft11b

                    Dim rQty As Double = 0
                    Try
                        Dim jsonObjectnew As New JObject()
                        jsonObjectnew("rkey") = RegKey
                        jsonObjectnew("bc_") = bc_
                        jsonObjectnew("st_") = st_
                        Dim jsonToSendnew As String = jsonObjectnew.ToString()
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Return/GetRtnHistoryForQty", jsonToSendnew)
                        If responseDictnew.ContainsKey("message") Then
                            Dim Out_Amt As String = responseDictnew("message").ToString()
                            rQty = ChangeNumber(Out_Amt)
                        End If
                    Catch ex As Exception

                    End Try

                    'Dim stQy As String = "Select Qty From TblStock WHERE  (Barcode = N'" & bc_ & "') AND (Store = N'" & st_ & "') AND (rKey = '" & RegKey & "')"
                    'Dim rQty As Double = GetString_to_Double(stQy)

                    Dgv_History.Rows.Add()
                    Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(2).Value = "ဆိုင်လက်ကျန်"
                    Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(3).Value = rQty
                    Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(4).Value = 0
                    Dgv_History.Rows(Dgv_History.Rows.Count - 1).Cells(3).Style.Font = Ft13b

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                End If
            End With
            'MsgBox(Sq_)
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    'Public Sub SearchStkAdj(ByVal v1 As String)
    '    Try '    ' TblStkAdj(IDate,ITime,Barcode,StockName,Catg,Store,Unit,oQty,eQty) 
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,ITime,Barcode,StockName,Catg,Store,Unit,oQty,eQty from TblStkAdj  " & v1
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_RptStkAdj
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 10
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "ITime"
    '                .Columns(3).DataPropertyName = "Barcode"
    '                .Columns(4).DataPropertyName = "StockName"
    '                .Columns(5).DataPropertyName = "Catg"
    '                .Columns(6).DataPropertyName = "Store"
    '                .Columns(7).DataPropertyName = "oQty"
    '                .Columns(8).DataPropertyName = "eQty"
    '                .Columns(9).DataPropertyName = "Unit"

    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r1 As Double = ds.Tables("E").Compute("SUM(eQty)", "")

    '                .DataSource = ds.Tables("E")

    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '            End If
    '        End With
    '        'MsgBox(Sq_)
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub GetRtnRcd_StkAdj()
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtSDate") = txtSDate.Text
            jsonObject("txtEDate") = txtEDate.Text
            jsonObject("cboValue") = cboValue.Text
            jsonObject("cboTrnDataType") = cboTrnDataType.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Return/GetRtnRcd_StkAdj", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            With Dgv_RptStkAdj
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "ITime"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Store"
                    .Columns(7).DataPropertyName = "oQty"
                    .Columns(8).DataPropertyName = "eQty"
                    .Columns(9).DataPropertyName = "Unit"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(eQty)", "")
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub UCRtnRcd_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DataGridView1)
        DesignDGV(DataGridView2)
        DesignDGV(DgvHistory)

        DataGridView1.Location = New Point(1, 134)
        DataGridView1.Width = 1091
        DataGridView1.Height = 478

        DataGridView2.Location = New Point(1, 134)
        DataGridView2.Width = 1091
        DataGridView2.Height = 478


        DgvHistory.Location = New Point(1, 134)
        DgvHistory.Width = 1091
        DgvHistory.Height = 478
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

    Private Sub Dele_Dmg_Usage()
        MenuStrip1.Hide()
        Try
            Dim str As String = ""
            Dim std As Double = ChangeNumber(DataGridView1.CurrentRow.Cells(14).Value.ToString)
            Select Case std
                Case 1
                    str = "ဆိုင်သုံးစာရင်း"
                Case 2
                    str = "အပျက်စာရင်း"
                Case Else
                    Exit Sub
            End Select
            Dim d2 As Integer = MessageBox.Show(str + " ဖျက်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Qty As Double = ChangeNumber(DataGridView1.CurrentRow.Cells(7).Value.ToString)
                If Qty > 0 Then
                    Delete_DmgUsg(str)
                Else
                    MsgBox("Invalid Qty!")
                End If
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
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DataGridView1.MouseClick
        Try
            Dim Qty As Double = ChangeNumber(DataGridView1.CurrentRow.Cells(14).Value.ToString)
            If Qty <= 0 Then
                'MsgBox("Invalid Delete!")
                Exit Sub
            End If
            If DataGridView1.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DataGridView1.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DataGridView1.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DataGridView1.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 120)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub

    'Public Sub ReportSellByDate(ByVal v1 As String, ByVal FindType As String)
    '    Try

    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        da = New SqlDataAdapter(v1, conn)
    '        da.Fill(ds, "E")
    '        With DataGridView1
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 17
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "RDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "Barcode"
    '                .Columns(4).DataPropertyName = "StockName"
    '                .Columns(5).DataPropertyName = "Catg"
    '                .Columns(6).DataPropertyName = "Store"
    '                .Columns(7).DataPropertyName = "Qt"
    '                .Columns(8).DataPropertyName = "Total"
    '                .Columns(9).DataPropertyName = "TotalF"
    '                .Columns(6).HeaderText = "ဆိုင်/ဆိုင်ခွဲ"
    '                .Columns(8).HeaderText = "Total"
    '                If FindType = "0" Then
    '                    .Columns(10).HeaderText = "ဖေါက်သည်"
    '                Else
    '                    .Columns(10).HeaderText = "ကုန်သွင်းသူ"
    '                End If

    '                .Columns(11).HeaderText = "Record Date"
    '                .Columns(12).HeaderText = "Record Qty"
    '                .Columns(13).DataPropertyName = "Rmk"
    '                .Columns(14).DataPropertyName = "U_Std"
    '                .Columns(15).DataPropertyName = "PPrice"
    '                .Columns(16).DataPropertyName = "AID"
    '                .Columns(14).Visible = False
    '                .Columns(15).Visible = False
    '                .Columns(16).Visible = False
    '                If (FindType = "3" Or FindType = "4") Then
    '                    .Columns(1).HeaderText = "ရက်စွဲ"
    '                    .Columns(9).Visible = False
    '                    .Columns(2).Visible = False
    '                    .Columns(10).Visible = False
    '                    .Columns(11).Visible = False
    '                    .Columns(12).HeaderText = "မှတ်ချက်"
    '                Else
    '                    .Columns(9).Visible = True
    '                    .Columns(2).Visible = True
    '                    .Columns(10).Visible = True
    '                    .Columns(11).Visible = True
    '                End If
    '                If FindType = "2" Then
    '                    .Columns(2).Visible = False
    '                    .Columns(8).Visible = True

    '                    .Columns(9).Visible = False
    '                Else
    '                    .Columns(2).Visible = True
    '                    .Columns(9).Visible = True
    '                End If
    '                If FindType = "1" Then
    '                    .Columns(9).Visible = True
    '                Else
    '                    .Columns(9).Visible = False
    '                End If
    '                .Columns(10).DataPropertyName = "SC_Name"
    '                .Columns(11).DataPropertyName = "RDateRcd"
    '                .Columns(12).DataPropertyName = "RQtyRcd"
    '                If FindType = "2" Then
    '                    .Columns(1).HeaderText = "ရက်စွဲ"
    '                    .Columns(6).HeaderText = "Unit"
    '                    .Columns(10).HeaderText = "ဆိုင်မှ"
    '                    .Columns(11).HeaderText = "ဆိုင်သို့"
    '                    .Columns(12).HeaderText = "မှတ်ချက်"
    '                    .Columns(8).HeaderText = "Total (ဝယ်ဈေး)"
    '                    If pr_Record_BPrice = 1 Then
    '                        .Columns(8).Visible = True
    '                    Else
    '                        .Columns(8).Visible = False
    '                    End If
    '                End If

    '                If FindType = "1" Or FindType = "0" Then
    '                    .Columns(13).Visible = True
    '                Else
    '                    .Columns(13).Visible = False
    '                End If

    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r1 As Double = ds.Tables("E").Compute("SUM(Qt)", "")
    '                Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")
    '                If FindType = "1" Then
    '                    Dim r3 As Double = ds.Tables("E").Compute("SUM(TotalF)", "")
    '                    R("TotalF") = r3
    '                End If
    '                R("Store") = "Total"
    '                R("Qt") = r1
    '                R("Total") = r2
    '                ds.Tables("E").Rows.Add(R)
    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                'UCRptExcelPrint.U.txtRptType.Text = FindType
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub

    'Public Sub Delete_(ByVal Del_Section As String)
    '    Try
    '        Dim StUpdSqLiteOth As String = ""
    '        Dim ExSq As String = ""
    '        Dim Ex_Sqlite As String = ""
    '        Dim K_StName As String = ""
    '        With DataGridView1.CurrentRow
    '            Dim DefQty As Double = .Cells(7).Value
    '            Dim K_Bcode As String = .Cells(3).Value
    '            Dim K_Store As String = .Cells(6).Value
    '            Dim K_Date As Date = .Cells(1).Value
    '            Dim K_BPrice As Double = .Cells(15).Value
    '            Dim AID As Integer = .Cells(16).Value
    '            K_StName = .Cells(4).Value
    '            If DefQty <> 0 Then
    '                ExSq = ExSq & "Delete From TblUsgDmg  WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                If K_Bcode <> "" Then
    '                    ExSq = ExSq & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where Barcode = N'" & K_Bcode & "' and  Store = N'" & K_Store & "' and rKey = '" & RegKey & "';"
    '                    Ex_Sqlite = Ex_Sqlite & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
    '                    StUpdSqLiteOth = StUpdSqLiteOth & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
    '                    ExSq = ExSq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
    '                    ExSq = ExSq & K_Bcode & "','" & DefQty & "','" & K_BPrice & "',N'" & K_Store & "','" & RegKey & "');"
    '                End If
    '            End If
    '        End With

    '        If ExSq <> "" Then
    '            ExSq = ExSq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'" + Del_Section + " ဖျက်ခြင်း','" & LoginDate & "','" &
    '            Now.TimeOfDay().ToString() & "',N'" & LoginUser & "','" & RegKey & "',N'" & K_StName & "');"
    '            If Intr_Condi = True Then
    '                If isShowLocalQty Then ExSq = ExSq & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '            End If
    '            If ExSq <> "" Then
    '                If CreateTBL(ExSq) = True Then
    '                    If Ex_Sqlite <> "" Then CreateTBL_Off(Ex_Sqlite)
    '                    DataGridView1.Rows.Remove(DataGridView1.CurrentRow)
    '                    MsgBox(Del_Section + " ဖျက်ပြီးပါပြီ။")
    '                Else
    '                    MsgBox("Error")
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
    Public Sub Delete_DmgUsg(ByVal Del_Section As String)
        Dim DefQty As Double = DataGridView1.CurrentRow.Cells(7).Value
        Dim K_Bcode As String = DataGridView1.CurrentRow.Cells(3).Value
        Dim K_Store As String = DataGridView1.CurrentRow.Cells(6).Value
        Dim K_Date As Date = DataGridView1.CurrentRow.Cells(1).Value
        Dim K_BPrice As Double = DataGridView1.CurrentRow.Cells(15).Value
        Dim AID As Integer = DataGridView1.CurrentRow.Cells(16).Value
        Dim K_StName As String = DataGridView1.CurrentRow.Cells(4).Value

        If DefQty = 0 Then
            MsgBox("Quantity is zero.")
            Exit Sub
        End If
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("K_Bcode") = K_Bcode
        jsonObjectnew("K_Store") = K_Store
        jsonObjectnew("K_Date") = K_Date
        jsonObjectnew("K_BPrice") = K_BPrice.ToString
        jsonObjectnew("AID") = AID.ToString
        jsonObjectnew("DefQty") = DefQty.ToString
        jsonObjectnew("K_StName") = K_StName
        jsonObjectnew("Del_Section") = Del_Section
        jsonObjectnew("LoginDate") = LoginDate
        jsonObjectnew("LoginUser") = LoginUser
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Return/DoDeleteDmgUsg", jsonToSendnew)
            Dim std As Boolean = responseDictnew("std")
            If std = 0 Then
                DataGridView1.Rows.Remove(DataGridView1.CurrentRow)
                MsgBox(Del_Section + " ဖျက်ပြီးပါပြီ။")
                Me.Cursor = Cursors.Arrow
            Else
                MsgBox(responseDictnew("message").ToString())
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Public Sub AddComboNormal()
        AllStoreLoad()
        cboTrnDataType.Items.Clear()
        cboTrnDataType.Items.Add("")
        cboTrnDataType.Items.Add("Barcode")
        cboTrnDataType.Items.Add("အမည်")
        cboTrnDataType.Items.Add("အမျိုးအစား")
        cboTrnDataType.Items.Add("နေရာ")
    End Sub
    Public Sub AddComboTran()
        cboTrnDataType.Items.Clear()
        cboTrnDataType.Items.Add("")
        cboTrnDataType.Items.Add("Barcode")
        cboTrnDataType.Items.Add("အမည်")
        cboTrnDataType.Items.Add("အမျိုးအစား")
        cboTrnDataType.Items.Add("နေရာ မှ")
        cboTrnDataType.Items.Add("နေရာ သို့")
    End Sub

    Private Sub LoadShop()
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
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Store") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboStore.DataSource = ds.Tables("A")
        cboStore.DisplayMember = "Store"

        cboStoreFrom.DataSource = ds.Tables("A").Copy
        cboStoreFrom.DisplayMember = "Store"

        cboStoreTo.DataSource = ds.Tables("A").Copy
        cboStoreTo.DisplayMember = "Store"
    End Sub
    Private Sub Load_Store()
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
        cboTrnDataType.Items.Clear()
        For i As Integer = 0 To ds.Tables("A").Rows.Count - 1
            If ds.Tables("A").Rows(i).Item("Store").ToString <> "" Then cboTrnDataType.Items.Add(ds.Tables("A").Rows(i).Item("Store").ToString)
        Next
    End Sub
    Private Sub cboDoType_DropDownClosed(sender As Object, e As EventArgs) Handles cboDoType.DropDownClosed
        cboStoreFrom.Visible = False
        cboStoreTo.Visible = False
        cboValue.Visible = True

        txtSDate.Visible = True
        PicrSDate.Visible = True
        txtEDate.Visible = True
        PicrEDate.Visible = True
        Select Case cboDoType.Text
            Case "ပစ္စည်းရာဇဝင်ကြည့်ရန်"
                txtSDate.Visible = False
                PicrSDate.Visible = False
                txtEDate.Visible = False
                PicrEDate.Visible = False
                Load_Store()
                cboTrnDataType.Text = LoginStore
                SetBarcode()
                cboStore.Visible = False

            Case "အပြောင်းအရွှေ့"
                cboStore.Visible = False
                AddComboTran()
            Case "အရေအတွက်ညှိခြင်း"
                cboStore.Visible = False
            Case Else
                cboStore.Visible = True
                AddComboNormal()
        End Select
    End Sub

    Private Sub cboTrnDataType_DropDownClosed(sender As Object, e As EventArgs) Handles cboTrnDataType.TextChanged
        cboStoreFrom.Visible = False
        cboStoreTo.Visible = False
        cboValue.Visible = True
        Select Case cboTrnDataType.Text
            Case "Barcode"
                SetBarcode()
            Case "အမည်"
                Dim qy As String = ""
                Dim qyLite As String = ""

                qy = " Where Store = N'" & LoginStore & "'"
                qyLite = " Where Store = '" & LoginStore & "'"
                Dim ds As New DataSet
                ds = New DataSet()
                'If SrvCloud = "f" Then
                '    Dim da As SqlDataAdapter
                '    da = New SqlDataAdapter("Select StockName From TblStock " & qy & " Group By StockName", conn)
                '    da.Fill(ds, "A")
                'Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select StockName From TblStock  " & qyLite & " Group By StockName", con_off)
                    da.Fill(ds, "A")
                'End If
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboValue.DataSource = ds.Tables("A")
                cboValue.DisplayMember = "StockName"
            Case "အမျိုးအစား"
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
                cboValue.DataSource = ds.Tables("A")
                cboValue.DisplayMember = "Catg"
            Case "နေရာ မှ", "နေရာ သို့", "နေရာ"
                cboValue.DataSource = Store_Table
                cboValue.DisplayMember = "Store"
                cboValue.Text = LoginStore
                If cboTrnDataType.Text = "နေရာ မှ" Or cboTrnDataType.Text = "နေရာ သို့" Then
                    cboStoreFrom.Visible = True
                    cboStoreTo.Visible = True
                    cboValue.Visible = False
                End If
        End Select
    End Sub
    Private Sub SetBarcode()
        Dim qy As String = ""
        Dim qyLite As String = ""

        qy = " Where Store = N'" & LoginStore & "'"
        qyLite = " Where Store = '" & LoginStore & "'"

        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select Barcode From TblStock " & qy & " Group By Barcode", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & " Group By Barcode", con_off)
            da.Fill(ds, "A")
        'End If
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Barcode") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboValue.DataSource = ds.Tables("A")
        cboValue.DisplayMember = "Barcode"
    End Sub

End Class
