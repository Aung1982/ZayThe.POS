Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.IO
Imports System.Net
Imports System.Windows.Input
Imports Newtonsoft.Json.Linq

Public Class UCRpt_PS
    Public Shared U As UCRpt_PS
    Public Shared Dgv_Sale As DataGridView
    Public Shared Dgv_SaleBSelling As DataGridView
    Public Shared Dgv_Purchase As DataGridView
    Public Shared Dgv_Stock As DataGridView
    Public Shared Dgv_Sale3 As DataGridView
    Public Shared Dgv_Sale4 As DataGridView
    Public Shared Dgv_Sale2 As DataGridView

    Public Shared DoSle As String
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        'အရောင်းစာရင်း
        'အဝယ်စာရင်း
        'လက်ကျန်စာရင်း
        Dgv_Sale3 = Me.DGVSale3
        Dgv_Sale4 = Me.DGVSale4
        Dgv_Sale2 = Me.DGVSale2
        Dgv_Sale = Me.DGVSale
        Dgv_SaleBSelling = Me.DGVSaleBSelling
        Dgv_Purchase = Me.DGVPurchase
        Dgv_Stock = Me.DGVStock

        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
        chkStock.Visible = False
        cboSearch.DataSource = Nothing
        lblCury.Text = Std_Currency
        lbl_CAmt(False)
        'GetStockUpdateApi()
        cboType.SelectedIndex = 0
        cboSType.SelectedIndex = 0
        DGVStock.Columns(19).HeaderText = "လက်လီ (" & Std_Currency & ")"
        DGVStock.Columns(20).HeaderText = "လက်ကား ၁ (" & Std_Currency & ")"
        DGVStock.Columns(21).HeaderText = "လက်ကား ၂ (" & Std_Currency & ")"
        DGVStock.Columns(22).HeaderText = "လက်ကား ၃ (" & Std_Currency & ")"

        DGVStock.Columns(27).HeaderText = "ပါကင်ဈေး ၁ (" & Std_Currency & ")"
        DGVStock.Columns(28).HeaderText = "ပါကင်ဈေး ၂ (" & Std_Currency & ")"
        DGVStock.Columns(29).HeaderText = "ပါကင်ဈေး ၃ (" & Std_Currency & ")"
        DGVStock.Columns(30).HeaderText = "ပါကင်ဈေး ၄ (" & Std_Currency & ")"

        DGVPurchase.Columns(9).HeaderText = "ဝယ်ဈေးနှုန်း (" & Std_Currency & ")"
        DGVPurchase.Columns(11).HeaderText = "ကျသင့်ငွေ (" & Std_Currency & ")"
        DGVPurchase.Columns(15).HeaderText = Std_Currency & " (ပေါက်ဈေး)"

        If x_VrInPoint = True Then
            Dgv_Sale.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_Sale.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv_Sale.Columns(10).DefaultCellStyle.Format = "N2"
            Dgv_Sale.Columns(11).DefaultCellStyle.Format = "N2"

            Dgv_Sale2.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_Sale2.Columns(5).DefaultCellStyle.Format = "N2"

            Dgv_Sale3.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_Sale3.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv_Sale3.Columns(10).DefaultCellStyle.Format = "N2"

            Dgv_Sale4.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_Sale4.Columns(6).DefaultCellStyle.Format = "N2"

            Dgv_Purchase.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_Purchase.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv_Purchase.Columns(10).DefaultCellStyle.Format = "N2"
            Dgv_Purchase.Columns(11).DefaultCellStyle.Format = "N2"
            Dgv_Purchase.Columns(15).DefaultCellStyle.Format = "N2"

            For i As Integer = 11 To 30
                Dgv_Stock.Columns(i).DefaultCellStyle.Format = "N2"
            Next

        Else
            Dgv_Sale.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_Sale.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv_Sale.Columns(10).DefaultCellStyle.Format = "N0"
            Dgv_Sale.Columns(11).DefaultCellStyle.Format = "N0"

            Dgv_Sale2.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_Sale2.Columns(5).DefaultCellStyle.Format = "N0"

            Dgv_Sale3.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_Sale3.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv_Sale3.Columns(10).DefaultCellStyle.Format = "N0"

            Dgv_Sale4.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_Sale4.Columns(6).DefaultCellStyle.Format = "N0"

            Dgv_Purchase.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_Purchase.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv_Purchase.Columns(10).DefaultCellStyle.Format = "N0"
            Dgv_Purchase.Columns(11).DefaultCellStyle.Format = "N0"
            Dgv_Purchase.Columns(15).DefaultCellStyle.Format = "N0"

            For i As Integer = 11 To 30
                Dgv_Stock.Columns(i).DefaultCellStyle.Format = "N0"
            Next
        End If
        Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
        If Chk > 0 Then
            Me.Cursor = Cursors.WaitCursor
            If BackgroundWorker1.IsBusy = False Then BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        OfflineSaleOnline()
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub UCRptPurSell_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadIni()

        DesignDGV(DGVSale)
        DesignDGV(DGVSaleBSelling)
        DesignDGV(DGVPurchase)
        DesignDGV(DGVStock)

        DesignDGV(DGVSale3)
        DesignDGV(DGVSale4)
        DesignDGV(DGVSale2)
        Dgv_Sale3.Location = New Point(1, 133)
        Dgv_Sale3.Width = 1091
        Dgv_Sale3.Height = 480

        Dgv_Sale4.Location = New Point(1, 133)
        Dgv_Sale4.Width = 1091
        Dgv_Sale4.Height = 480

        Dgv_Sale2.Location = New Point(1, 133)
        Dgv_Sale2.Width = 1091
        Dgv_Sale2.Height = 480

        Dgv_Sale.Location = New Point(1, 133)
        Dgv_Sale.Width = 1091
        Dgv_Sale.Height = 480

        Dgv_SaleBSelling.Location = New Point(1, 133)
        Dgv_SaleBSelling.Width = 1091
        Dgv_SaleBSelling.Height = 480

        Dgv_Purchase.Location = New Point(1, 133)
        Dgv_Purchase.Width = 1091
        Dgv_Purchase.Height = 480

        Dgv_Stock.Location = New Point(1, 133)
        Dgv_Stock.Width = 1091
        Dgv_Stock.Height = 480
        Visi_Std()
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
    Public Sub IniClr()
        btnSale.BackColor = Color.White
        btnSale.ForeColor = Color.Black

        btnPurchase.BackColor = Color.White
        btnPurchase.ForeColor = Color.Black

        btnStock.BackColor = Color.White
        btnStock.ForeColor = Color.Black

        Dgv_Sale3.Visible = False
        Dgv_Sale4.Visible = False
        Dgv_Sale2.Visible = False

        Dgv_Purchase.Visible = False
        Dgv_Sale.Visible = False
        Dgv_SaleBSelling.Visible = False
        Dgv_Stock.Visible = False

        DGVPurchase.Visible = False
        DGVSale.Visible = False
        DGVSaleBSelling.Visible = False
        DGVStock.Visible = False
    End Sub


    Private Sub btnSale_Click(sender As Object, e As EventArgs) Handles btnSale.Click
        If pb_SP_S = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        chkStock.Visible = False
        cboSType.Visible = True
        cboSType.SelectedIndex = 0
        lblTitle.Text = btnSale.Text
        DoSle = "Sale"
        IniClr()

        btnSale.BackColor = Sl_MainLeft
        btnSale.ForeColor = Color.White
        Dgv_Sale.Visible = True
        AddCombo()
        StLblVisi(True)
        DGVSale.Visible = True
        lblTotalQty.Text = "0"
        lblTotal.Text = "0"
        lbl_CAmt(False)
    End Sub

    Private Sub btnPurchase_Click(sender As Object, e As EventArgs) Handles btnPurchase.Click
        If pb_SP_P = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        chkStock.Visible = False
        cboSType.Visible = False
        lblTitle.Text = btnPurchase.Text
        DoSle = "Purchase"
        IniClr()
        btnPurchase.BackColor = Sl_MainLeft
        btnPurchase.ForeColor = Color.White
        Dgv_Purchase.Visible = True
        AddCombo_Purchase()
        StLblVisi(True)
        DGVPurchase.Visible = True
        lblTotalQty.Text = "0"
        lblTotal.Text = "0"
        lblBalanceC.Text = "0"
        lbl_CAmt(True)
    End Sub
    Private Sub lbl_CAmt(ByVal Std As Boolean)
        lblBalanceC.Visible = False
        lblCury.Visible = False
        If Std_Currency <> "" = True And Std = True Then
            lblBalanceC.Visible = True
            lblCury.Visible = True
        End If
    End Sub
    Private Sub btnStock_Click(sender As Object, e As EventArgs) Handles btnStock.Click
        If pb_SP_St = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        lblTitle.Text = btnStock.Text
        cboSType.Visible = False
        DoSle = "Stock"
        IniClr()
        btnStock.BackColor = Sl_MainLeft
        btnStock.ForeColor = Color.White
        Dgv_Stock.Visible = True
        chkStock.Visible = True
        AddCombo_Stock()
        StLblVisi(False)
        DGVStock.Visible = True
        lblTotalQty.Text = "0"
        lblTotal.Text = "0"
        lbl_CAmt(False)
    End Sub
    Private Sub cboDoType_TextChanged(sender As Object, e As EventArgs) Handles cboDoType.TextChanged

        Dim qy As String = ""
        Dim qyLite As String = ""
        If cboStore.Text <> "" Then
            qy = " Where Store = N'" & cboStore.Text & "'"
            qyLite = " Where Store = '" & cboStore.Text & "'"
        End If

        Select Case cboDoType.Text
            Case "အနည်းဆုံးလက်ကျန်အောက်", "အများဆုံးလက်ကျန်",
    "အနည်းဆုံးလက်ကျန်", "လက်ကျန်မရှိသောစာရင်း", "အားလုံးရှာရန်",
        "ဘောက်ချာနံပါတ်", "အရောင်းအကောင်းဆုံးပစ္စည်းများ", "အရောင်းထိုင်သောပစ္စည်းများ", "အမြတ်အများဆုံးပစ္စည်းစာရင်း"
                cboSearch.DataSource = Nothing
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
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "Catg"

            Case "နေရာ"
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
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "Store"

            Case "အမည်"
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
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "StockName"

            Case "ဝယ်သူအမည်", "လက်ငင်းအရောင်း", "အကြွေးအရောင်း"
                cboSearch.DataSource = AllLoadCust()
                cboSearch.DisplayMember = "CName"

            Case "အရောင်းဝန်ထမ်း"
                Dim ds As New DataSet
                ds = New DataSet()
                'If SrvCloud = "f" Then
                '    Dim da As SqlDataAdapter
                '    da = New SqlDataAdapter("Select SPName From TblSaleInSP", conn)
                '    da.Fill(ds, "A")
                'Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SPName From TblSaleInSP", con_off)
                da.Fill(ds, "A")
                'End If
                Dim R As DataRow = ds.Tables("A").NewRow
                R("SPName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "SPName"
                'End If
            Case "ကုန်သွင်းသူအမည်", "လက်ငင်းအဝယ်", "အကြွေးအဝယ်"

                cboSearch.DataSource = AllLoadSupplier()
                cboSearch.DisplayMember = "SName"

            Case "Barcode"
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
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "Barcode"
            Case "ကောင်တာ"
                Dim ds As New DataSet
                ds = New DataSet()
                'If SrvCloud = "f" Then
                '    Dim da As SqlDataAdapter
                '    da = New SqlDataAdapter("Select Counter From TblCounter", conn)
                '    da.Fill(ds, "A")
                'Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Counter From TblCounter", con_off)
                da.Fill(ds, "A")
                'End If
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Counter") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "Counter"

            Case "အသုံးပြုသူအမည်"
                Dim ds As New DataSet
                ds = New DataSet()
                'If SrvCloud = "f" Then
                '    Dim da As SqlDataAdapter
                '    da = New SqlDataAdapter("Select UserName From TblLogin", conn)
                '    da.Fill(ds, "A")
                'Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select UserName From TblLogin", con_off)
                da.Fill(ds, "A")
                'End If
                Dim R As DataRow = ds.Tables("A").NewRow
                R("UserName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "UserName"

            Case "မြို့အမည်"
                Try
                    LoadTextFiles()
                Catch ex As Exception

                End Try
        End Select

    End Sub
    Private Sub LoadTextFiles() 'folderPath As String)
        'If Directory.Exists(folderPath) Then
        Dim fl As String = Application.StartupPath & "\Town.txt"
        If System.IO.File.Exists(fl) Then
            'If File.Exists(filePath) Then
            Dim lines As String() = File.ReadAllLines(fl) ' Read all lines into an array
            cboSearch.Items.Clear()
            cboSearch.Items.AddRange(lines) ' Add lines to ComboBox

        End If
        'End If
    End Sub
    Public Sub AddCombo()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမည်")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("ဘောက်ချာနံပါတ်")
        cboDoType.Items.Add("ဝယ်သူအမည်")
        cboDoType.Items.Add("မြို့အမည်")
        cboDoType.Items.Add("အရောင်းဝန်ထမ်း")
        cboDoType.Items.Add("ကောင်တာ")
        cboDoType.Items.Add("အသုံးပြုသူအမည်")
        cboDoType.Items.Add("အရောင်းအကောင်းဆုံးပစ္စည်းများ")
        cboDoType.Items.Add("အရောင်းထိုင်းသောပစ္စည်းများ")
        cboDoType.Items.Add("အမြတ်အများဆုံးပစ္စည်းစာရင်း")
        cboDoType.Items.Add("အားလုံးရှာရန်")
        cboDoType.Items.Add("လက်လီ")
        If St_NumSalePrice > 1 Then cboDoType.Items.Add("လက်ကား ၁")
        If St_NumSalePrice > 2 Then cboDoType.Items.Add("လက်ကား ၂")
        If St_NumSalePrice > 3 Then cboDoType.Items.Add("လက်ကား ၃")
        cboDoType.Items.Add("လက်ဆောင်")
        If cboSType.Text = "Type 1" Then
            cboDoType.Items.Add("လက်ငင်းအရောင်း")
            cboDoType.Items.Add("အကြွေးအရောင်း")
        End If
    End Sub
    Public Sub AddCombo_Purchase()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမည်")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("ဘောက်ချာနံပါတ်")
        cboDoType.Items.Add("ကုန်သွင်းသူအမည်")
        'cboDoType.Items.Add("ကုန်သွင်းသူအမည် (လက်ငင်း)")
        cboDoType.Items.Add("လက်ငင်းအဝယ်")
        cboDoType.Items.Add("အကြွေးအဝယ်")
        cboDoType.Items.Add("အားလုံးရှာရန်")


    End Sub
    Public Sub AddCombo_Stock()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမည်")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("အနည်းဆုံးလက်ကျန်အောက်")
        cboDoType.Items.Add("အများဆုံးလက်ကျန်")
        cboDoType.Items.Add("အနည်းဆုံးလက်ကျန်")
        cboDoType.Items.Add("လက်ကျန်မရှိသောစာရင်း")
        cboDoType.Items.Add("Discount %")
    End Sub
    Private Sub StLblVisi(ByVal Std As Boolean)
        txtSDate.Visible = Std
        txtEDate.Visible = Std
        PicrSDate.Visible = Std
        PicrEDate.Visible = Std
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Me.Cursor = Cursors.WaitCursor
        Select Case DoSle
            Case "Sale"
                If pb_SP_S = 0 Then
                    MsgBox("Not Allowed!")
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End If
                StLblVisi(True)
                Select Case cboDoType.Text
                    Case "အရောင်းအကောင်းဆုံးပစ္စည်းများ"
                        UCRptOut.U.Do_Dgv = "Sale2"
                        ReportSell_BSelItm("Qty DESC")
                        Exit Sub
                    Case "အရောင်းထိုင်းသောပစ္စည်းများ"
                        UCRptOut.U.Do_Dgv = "Sale2"
                        ReportSell_BSelItm("Qty ASC")
                        Exit Sub
                    Case "အမြတ်အများဆုံးပစ္စည်းစာရင်း"

                        UCRptOut.U.Do_Dgv = "Sale2"
                        ReportSell_BSelItm("Amt DESC")
                        Exit Sub
                End Select
                '===============
                Dim jsonObject As New JObject()
                jsonObject("rkey") = RegKey
                jsonObject("StartDate") = CDate(txtSDate.Text).ToString("yyyy-MM-dd")
                jsonObject("EndDate") = CDate(txtEDate.Text).ToString("yyyy-MM-dd")
                jsonObject("Store") = cboStore.Text
                jsonObject("DoType") = cboDoType.Text
                jsonObject("Search") = cboSearch.Text
                jsonObject("St_ProfitSys") = St_ProfitSys.ToString()
                Select Case cboSType.SelectedIndex
                    Case 0
                        UCRptOut.U.Do_Dgv = "Sale1"
                        ReportSell(jsonObject)
                    Case 1
                        UCRptOut.U.Do_Dgv = "Sale3"
                        ReportSell_2(jsonObject)
                    Case 2
                        UCRptOut.U.Do_Dgv = "Sale4"
                        ReportSell_3(jsonObject)
                    Case 3
                        UCRptOut.U.Do_Dgv = "Sale5"
                        ReportSell_4(jsonObject)
                End Select

            Case "Purchase"
                If pb_SP_P = 0 Then
                    MsgBox("Not Allowed!")
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End If
                StLblVisi(True)
                UCRptOut.U.Do_Dgv = "Purchase"
                Dim jsonObject As New JObject()

                jsonObject("rkey") = RegKey
                jsonObject("StartDate") = CDate(txtSDate.Text).ToString("yyyy-MM-dd")
                jsonObject("EndDate") = CDate(txtEDate.Text).ToString("yyyy-MM-dd")
                jsonObject("Store") = cboStore.Text
                jsonObject("DoType") = cboDoType.Text
                jsonObject("Search") = cboSearch.Text

                ReportPurchase(jsonObject)
            Case "Stock"
                If pb_SP_St = 0 Then
                    MsgBox("Not Allowed!")
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End If
                StLblVisi(False)
                UCRptOut.U.Do_Dgv = "Stock"

                Dim jsonObject As New JObject()
                jsonObject("rkey") = RegKey
                jsonObject("Store") = cboStore.Text
                jsonObject("DoType") = cboDoType.Text
                jsonObject("Search") = cboSearch.Text
                jsonObject("RmQty") = chkRmQty.Checked
                ReportStock(jsonObject)

        End Select
        Me.Cursor = Cursors.Arrow
    End Sub

    Public Sub ReportStock(ByVal jsonObject As JObject) 'ByVal v1 As String, ByVal OrdBy As String)
        Try
            Dim dt As DataTable

            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/RptStock_V58", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            With Dgv_Stock
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 31
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Store"
                    .Columns(5).DataPropertyName = "Qt"
                    .Columns(6).DataPropertyName = "UName"
                    .Columns(7).DataPropertyName = "Reorder"
                    .Columns(8).DataPropertyName = "PackSize"
                    .Columns(9).DataPropertyName = "pk"
                    .Columns(10).DataPropertyName = "PkUName"
                    .Columns(11).DataPropertyName = "SPrice1"
                    .Columns(12).DataPropertyName = "SPrice2"
                    .Columns(13).DataPropertyName = "SPrice3"
                    .Columns(14).DataPropertyName = "SPrice4"

                    .Columns(15).DataPropertyName = "D1"
                    .Columns(16).DataPropertyName = "D2"
                    .Columns(17).DataPropertyName = "D3"
                    .Columns(18).DataPropertyName = "D4"

                    .Columns(19).DataPropertyName = "FSPrice1"
                    .Columns(20).DataPropertyName = "FSPrice2"
                    .Columns(21).DataPropertyName = "FSPrice3"
                    .Columns(22).DataPropertyName = "FSPrice4"

                    .Columns(23).DataPropertyName = "PkSale1"
                    .Columns(24).DataPropertyName = "PkSale2"
                    .Columns(25).DataPropertyName = "PkSale3"
                    .Columns(26).DataPropertyName = "PkSale4"

                    .Columns(27).DataPropertyName = "FPkSale1"
                    .Columns(28).DataPropertyName = "FPkSale2"
                    .Columns(29).DataPropertyName = "FPkSale3"
                    .Columns(30).DataPropertyName = "FPkSale4"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qt)", "")
                    Dim r2 As Double = dt.Compute("SUM(sp1)", "")
                    Dim r3 As Double = dt.Compute("SUM(sp2)", "")
                    Dim r4 As Double = dt.Compute("SUM(sp3)", "")
                    Dim r5 As Double = dt.Compute("SUM(sp4)", "")

                    R("Store") = "Total"
                    R("Qt") = r1
                    R("SPrice1") = r2
                    R("SPrice2") = r3
                    R("SPrice3") = r4
                    R("SPrice4") = r5

                    Dim r12 As Double = dt.Compute("SUM(fsp1)", "")
                    Dim r13 As Double = dt.Compute("SUM(fsp2)", "")
                    Dim r14 As Double = dt.Compute("SUM(fsp3)", "")
                    Dim r15 As Double = dt.Compute("SUM(fsp4)", "")
                    R("FSPrice1") = r12
                    R("FSPrice2") = r13
                    R("FSPrice3") = r14
                    R("FSPrice4") = r15

                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblTotalQty.Text = Tp(CStr(r1))
                    lblTotal.Text = Tp(CStr(r2))

                    If chkStock.Checked = False Then
                        ChkVisi(False)
                    Else
                        ChkVisi(True)
                        Visi_Std()
                    End If
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub ChkVisi(ByVal Std As Boolean)
        With Dgv_Stock
            .Columns(15).Visible = Std
            .Columns(16).Visible = Std
            .Columns(17).Visible = Std
            .Columns(18).Visible = Std

            .Columns(19).Visible = Std
            .Columns(20).Visible = Std
            .Columns(21).Visible = Std
            .Columns(22).Visible = Std

            .Columns(23).Visible = Std
            .Columns(24).Visible = Std
            .Columns(25).Visible = Std
            .Columns(26).Visible = Std

            .Columns(27).Visible = Std
            .Columns(28).Visible = Std
            .Columns(29).Visible = Std
            .Columns(30).Visible = Std
        End With
    End Sub
    Public Sub Visi_Std()
        With Dgv_Stock
            Select Case St_NumSalePrice
                Case 3
                    .Columns(14).Visible = False
                    .Columns(18).Visible = False
                Case 2
                    .Columns(13).Visible = False
                    .Columns(14).Visible = False
                    .Columns(17).Visible = False
                    .Columns(18).Visible = False
                Case 1
                    .Columns(12).Visible = False
                    .Columns(13).Visible = False
                    .Columns(14).Visible = False

                    .Columns(16).Visible = False
                    .Columns(17).Visible = False
                    .Columns(18).Visible = False
            End Select

            If Std_Currency <> "" Then
                Select Case St_NumSalePrice
                    Case 3
                        .Columns(22).Visible = False
                    Case 2
                        .Columns(22).Visible = False
                        .Columns(21).Visible = False
                    Case 1
                        .Columns(22).Visible = False
                        .Columns(21).Visible = False
                        .Columns(20).Visible = False
                End Select
            Else
                .Columns(22).Visible = False
                .Columns(21).Visible = False
                .Columns(20).Visible = False
                .Columns(19).Visible = False
            End If
            If St_itmPackSize = 0 Then
                .Columns(8).Visible = False
                .Columns(9).Visible = False
                .Columns(10).Visible = False
                For r As Integer = 23 To 20
                    .Columns(r).Visible = False
                Next
            Else
                Select Case St_NumSalePrice
                    Case 3
                        .Columns(26).Visible = False
                    Case 2
                        .Columns(26).Visible = False
                        .Columns(25).Visible = False
                    Case 1
                        .Columns(26).Visible = False
                        .Columns(25).Visible = False
                        .Columns(24).Visible = False
                End Select
                If Std_Currency <> "" Then
                    Select Case St_NumSalePrice
                        Case 3
                            .Columns(30).Visible = False
                        Case 2
                            .Columns(30).Visible = False
                            .Columns(29).Visible = False
                        Case 1
                            .Columns(30).Visible = False
                            .Columns(29).Visible = False
                            .Columns(28).Visible = False
                    End Select
                Else
                    .Columns(27).Visible = False
                    .Columns(28).Visible = False
                    .Columns(29).Visible = False
                    .Columns(30).Visible = False
                End If
            End If
        End With
    End Sub

    Public Sub ReportPurchase(ByVal jsonObject As JObject) 'ByVal dt_f As String, ByVal v1 As String)
        Try
            Dim dt As DataTable
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/RptPurchase78", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            With Dgv_Purchase
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 16
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Qty"
                    .Columns(7).DataPropertyName = "UName"
                    .Columns(8).DataPropertyName = "Price"
                    .Columns(9).DataPropertyName = "FPrice"
                    If Std_Currency <> "" Then
                        .Columns(9).Visible = True
                    Else
                        .Columns(9).Visible = False
                    End If
                    .Columns(10).DataPropertyName = "Total"
                    .Columns(11).DataPropertyName = "FTotal"
                    If Std_Currency <> "" Then
                        .Columns(11).Visible = True
                        .Columns(15).Visible = True
                    Else
                        .Columns(11).Visible = False
                        .Columns(15).Visible = False
                    End If
                    .Columns(14).Visible = False
                    .Columns(12).DataPropertyName = "Store"
                    .Columns(13).DataPropertyName = "Ch_sup"
                    .Columns(14).DataPropertyName = "Remark"
                    .Columns(15).DataPropertyName = "CrRate"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    R("Catg") = "Total"
                    R("Qty") = r1
                    R("Total") = r2
                    Dim r3 As Double = dt.Compute("SUM(FTotal)", "")
                    R("FTotal") = r3
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblTotalQty.Text = Tp(CStr(r1))
                    lblTotal.Text = Tp(CStr(r2))
                    lblBalanceC.Text = Tp(CStr(r3))
                    'UCRptExcelPrint.U.txtRptType.Text = "Purchase"
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Public Sub ReportSell_BSelItm(ByVal Ord As String) 'ByVal dt_f As String, ByVal v1 As String, ByVal Ord As String)
        Try

            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = cboStore.Text
            jsonObject("Sorting") = "1"
            jsonObject("txtSDate") = txtSDate.Text
            jsonObject("txtEDate") = txtEDate.Text

            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/RptSale_BSelItm", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            With Dgv_SaleBSelling
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "UName"
                    .Columns(6).DataPropertyName = "Store"

                    dt.DefaultView.Sort = Ord
                    .DataSource = dt 'ds.Tables("E")
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Amt)", "")

                    For P As Integer = 0 To .Rows.Count - 1
                        .Rows(P).Cells(0).Value = P + 1
                    Next

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblTotalQty.Text = CStr(r1) 'Label ထည့်ရန်
                    lblTotal.Text = CStr(r2)
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Public Sub ReportSell(ByVal jsonObject As JObject) 'ByVal dt_f As String, ByVal v1 As String)
        Try
            Dim dt As DataTable
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/RptSaleV13", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            With Dgv_Sale
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 18
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Qty"
                    .Columns(7).DataPropertyName = "UName"
                    .Columns(8).DataPropertyName = "Price"
                    .Columns(9).DataPropertyName = "DisTotal"
                    .Columns(10).DataPropertyName = "Total"
                    .Columns(11).DataPropertyName = "gProfit"
                    .Columns(12).DataPropertyName = "SaleType"
                    .Columns(13).DataPropertyName = "Store"
                    '  .Columns(14).DataPropertyName = "CName"
                    .Columns(14).DataPropertyName = "ChCustomer"
                    .Columns(15).DataPropertyName = "Counter"
                    .Columns(16).DataPropertyName = "Cashier"
                    .Columns(17).DataPropertyName = "SPName"
                    'Counter,Cashier
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(gProfit)", "")
                    R("Catg") = "Total"
                    R("Qty") = r1
                    R("Total") = r2
                    R("DisTotal") = r3
                    R("gProfit") = r4
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblTotalQty.Text = Tp(CStr(r1))
                    lblTotal.Text = Tp(CStr(r2))
                    If pb_SP_S_Prt = 1 Then
                        .Columns(11).Visible = True
                    Else
                        .Columns(11).Visible = False
                    End If
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Sub cboDoType_DropDownClosed(sender As Object, e As EventArgs) Handles cboDoType.DropDownClosed
        If DoSle = "Sale" Then
            If cboDoType.Text = "အရောင်းအကောင်းဆုံးပစ္စည်းများ" Or cboDoType.Text = "အရောင်းထိုင်းသောပစ္စည်းများ" Or cboDoType.Text = "အမြတ်အများဆုံးပစ္စည်းစာရင်း" Then
                Dgv_SaleBSelling.Visible = True
                'Dgv_Sale.Visible = False
                DGVSaleBSelling.Visible = True
                'DGVSale.Visible = False
                dgvFalse()
            Else
                Dgv_SaleBSelling.Visible = False
                'Dgv_Sale.Visible = True
                DGVSaleBSelling.Visible = False
                StypeIndChange()
                'DGVSale.Visible = True
            End If
        Else
            Dgv_SaleBSelling.Visible = False
            'Dgv_Sale.Visible = False
            DGVSaleBSelling.Visible = False
            'DGVSale.Visible = False
            dgvFalse()
        End If
    End Sub

    Private Sub cboSType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSType.SelectedIndexChanged
        StypeIndChange()
    End Sub
    Private Sub StypeIndChange()
        dgvFalse()
        Select Case cboSType.SelectedIndex
            Case 0
                Dgv_Sale.Visible = True
                Dim sys As Integer = cboDoType.FindString("လက်ငင်းအရောင်း")
                If sys <= 0 Then cboDoType.Items.Add("လက်ငင်းအရောင်း")
                Dim ggg As Integer = cboDoType.FindString("အကြွေးအရောင်း")
                If ggg <= 0 Then cboDoType.Items.Add("အကြွေးအရောင်း")
            Case 1
                Dgv_Sale2.Visible = True

            Case 2
                Dgv_Sale3.Visible = True
            Case 3
                Dgv_Sale4.Visible = True
        End Select
        If cboSType.SelectedIndex <> 0 Then
            Dim sys As Integer = cboDoType.FindString("လက်ငင်းအရောင်း")
            If sys > 0 Then
                cboDoType.Items.RemoveAt(sys)
            End If
            Dim ggg As Integer = cboDoType.FindString("အကြွေးအရောင်း")
            If ggg > 0 Then
                cboDoType.Items.RemoveAt(ggg)
            End If
        End If
    End Sub
    Private Sub dgvFalse()
        Dgv_Sale.Visible = False
        Dgv_Sale3.Visible = False
        Dgv_Sale4.Visible = False
        Dgv_Sale2.Visible = False
    End Sub

    Public Sub ReportSell_2(ByVal jsonObject As JObject) 'ByVal dt_f As String, ByVal v1 As String)
        Try
            Dim dt As DataTable
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/RptSale3V72", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            With Dgv_Sale2
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Qty"
                    .Columns(4).DataPropertyName = "DisTotal"
                    .Columns(5).DataPropertyName = "Total"
                    .Columns(6).DataPropertyName = "Store"
                    .Columns(7).DataPropertyName = "CName"
                    .Columns(8).DataPropertyName = "SPName"
                    'Counter,Cashier
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    R("VNo") = "Total"
                    R("Qty") = r1
                    R("Total") = r2
                    R("DisTotal") = r3

                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblTotalQty.Text = Tp(CStr(r1))
                    lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Public Sub ReportSell_3(ByVal jsonObject As JObject) 'ByVal dt_f As String, ByVal v1 As String)
        Try
            Dim All_Total As Double = 0
            Dim All_Qty As Double = 0
            Dim All_Disc As Double = 0
            Dim dt As DataTable
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/RptSale4V2026", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            With Dgv_Sale3
                .Rows.Clear()
                If dt.Rows().Count > 0 Then
                    Dim Chk_VID As String = dt.Rows(0).Item("VNo").ToString
                    Dim Loop_Total As Double = 0
                    Dim Loop_Disc As Double = 0
                    Dim Loop_Qty As Double = 0
                    Dim i As Integer = .Rows.Count
                    For j As Integer = 0 To dt.Rows().Count - 1
                        Dim Temp_Tot As Double = dt.Rows(j).Item("Total")
                        Dim Temp_Disc As Double = dt.Rows(j).Item("DisTotal")
                        Dim Temp_Qty As Double = dt.Rows(j).Item("Qty")
                        If Chk_VID <> dt.Rows(j).Item("VNo").ToString Then
                            .Rows.Add()
                            .Rows(i).Cells(5).Value = "Total"
                            .Rows(i).Cells(6).Value = Loop_Qty
                            .Rows(i).Cells(9).Value = Loop_Disc
                            .Rows(i).Cells(10).Value = Loop_Total
                            .Rows(i).DefaultCellStyle.BackColor = Color.LightBlue
                            i += 1
                            Loop_Disc = Temp_Disc
                            Loop_Total = Temp_Tot
                            Loop_Qty = Temp_Qty
                        Else
                            Loop_Disc += Temp_Disc
                            Loop_Total += Temp_Tot
                            Loop_Qty += Temp_Qty
                        End If
                        .Rows.Add()
                        .Rows(i).Cells(0).Value = j + 1
                        .Rows(i).Cells(1).Value = dt.Rows(j).Item("IDate")
                        .Rows(i).Cells(2).Value = dt.Rows(j).Item("VNo").ToString
                        .Rows(i).Cells(3).Value = dt.Rows(j).Item("Barcode").ToString
                        .Rows(i).Cells(4).Value = dt.Rows(j).Item("StockName").ToString
                        .Rows(i).Cells(5).Value = dt.Rows(j).Item("Catg").ToString
                        .Rows(i).Cells(6).Value = dt.Rows(j).Item("Qty")
                        .Rows(i).Cells(7).Value = dt.Rows(j).Item("UName").ToString
                        .Rows(i).Cells(8).Value = dt.Rows(j).Item("Price")
                        .Rows(i).Cells(9).Value = Temp_Disc
                        .Rows(i).Cells(10).Value = Temp_Tot
                        .Rows(i).Cells(11).Value = dt.Rows(j).Item("Store").ToString
                        '.Rows(i).Cells(12).Value = dt.Rows(j).Item("CName").ToString
                        .Rows(i).Cells(12).Value = dt.Rows(j).Item("ChCustomer").ToString
                        .Rows(i).Cells(13).Value = dt.Rows(j).Item("Counter").ToString
                        .Rows(i).Cells(14).Value = dt.Rows(j).Item("Cashier").ToString
                        .Rows(i).Cells(15).Value = dt.Rows(j).Item("SPName").ToString
                        All_Total += Temp_Tot
                        All_Qty += Temp_Qty
                        All_Disc += Temp_Disc
                        i = i + 1
                        Chk_VID = dt.Rows(j).Item("VNo").ToString
                    Next
                    .Rows.Add()
                    .Rows(i).Cells(5).Value = "Total"
                    .Rows(i).Cells(6).Value = Loop_Qty
                    .Rows(i).Cells(9).Value = Loop_Disc
                    .Rows(i).Cells(10).Value = Loop_Total
                    .Rows(i).DefaultCellStyle.BackColor = Color.LightBlue
                    i += 1
                    .Rows.Add()
                    .Rows(i).Cells(5).Value = "All Total"
                    .Rows(i).Cells(6).Value = All_Qty
                    .Rows(i).Cells(9).Value = All_Disc
                    .Rows(i).Cells(10).Value = All_Total
                    .Rows(i).DefaultCellStyle.BackColor = Color.LightGreen
                End If
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Public Sub ReportSell_4(ByVal jsonObject As JObject)
        Try
            Dim dt As DataTable
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/RptSale5v2026", jsonObject.ToString())
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            If dt Is Nothing Then Return
            With Dgv_Sale4
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "SName"
                    .Columns(3).DataPropertyName = "Cg"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "DisTotal"
                    .Columns(6).DataPropertyName = "Total"
                    .Columns(7).DataPropertyName = "Store"
                    .Columns(8).DataPropertyName = "SQty"
                    'Counter,Cashier
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(SQty)", "")
                    R("Cg") = "Total"
                    R("Qty") = r1
                    R("Total") = r2
                    R("DisTotal") = r3
                    R("SQty") = r4
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblTotalQty.Text = Tp(CStr(r1))
                    lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub


    Private Sub chkStock_VisibleChanged(sender As Object, e As EventArgs) Handles chkStock.VisibleChanged
        chkRmQty.Visible = chkStock.Visible
    End Sub

    Private Sub cboType_DropDownClosed(sender As Object, e As EventArgs) Handles cboType.DropDownClosed
        Select Case cboType.Text
            Case "အရောင်းစာရင်း"
                If pb_SP_S = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If

                chkStock.Visible = False
                cboSType.Visible = True
                cboSType.SelectedIndex = 0
                lblTitle.Text = btnSale.Text
                DoSle = "Sale"
                IniClr()

                btnSale.BackColor = Sl_MainLeft
                btnSale.ForeColor = Color.White
                Dgv_Sale.Visible = True
                AddCombo()
                StLblVisi(True)
                DGVSale.Visible = True
                lblTotalQty.Text = "0"
                lblTotal.Text = "0"
                lbl_CAmt(False)
            Case "အဝယ်စာရင်း"
                If pb_SP_P = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                chkStock.Visible = False
                cboSType.Visible = False
                lblTitle.Text = btnPurchase.Text
                DoSle = "Purchase"
                IniClr()
                btnPurchase.BackColor = Sl_MainLeft
                btnPurchase.ForeColor = Color.White
                Dgv_Purchase.Visible = True
                AddCombo_Purchase()
                StLblVisi(True)
                DGVPurchase.Visible = True
                lblTotalQty.Text = "0"
                lblTotal.Text = "0"
                lblBalanceC.Text = "0"
                lbl_CAmt(True)
            Case "လက်ကျန်စာရင်း"
                If pb_SP_St = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                lblTitle.Text = btnStock.Text
                cboSType.Visible = False
                DoSle = "Stock"
                IniClr()
                btnStock.BackColor = Sl_MainLeft
                btnStock.ForeColor = Color.White
                Dgv_Stock.Visible = True
                chkStock.Visible = True
                AddCombo_Stock()
                StLblVisi(False)
                DGVStock.Visible = True
                lblTotalQty.Text = "0"
                lblTotal.Text = "0"
                lbl_CAmt(False)
        End Select
    End Sub
End Class

