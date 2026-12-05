Imports System.Data.Entity.Core.Common.EntitySql
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class UCRtnEdit
    Public Shared U As UCRtnEdit
    Private _toolTip As New ToolTip()
    Public Shared Dgv_1 As DataGridView
    Public Shared Dgv_StkAdj As DataGridView
    Public Shared Action As String
    Dim DgvEdit As Boolean
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub ToolTpLoad()
        Dim Info1 As String = "ENTER (Search). အရေအတွက်ညှိရန်အတွက် ပြင်သည့် အရေအတွက် တွင် Enter နိပ်ရမည်။"
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(CboSerch, Info1)

    End Sub
    Public Sub LoadIni()
        CtrlAdd()
        ToolTpLoad()
        cboType.SelectedIndex = 0
        If pr_Edit = 1 Then
            MenuStrip1.Font = Ft11
            MenuStrip1.ForeColor = Color.White
            MenuStrip1.Items.Clear()
            MenuStrip1.Items.Add("ရောင်းဈေး ပြင်ရန်", Nothing, New EventHandler(AddressOf EditSalePrice))
            MenuStrip1.Items.Add("အမည်၊ အမျိုးအစား၊ Unit, Reorder ပြင်ရန်", Nothing, New EventHandler(AddressOf EditStock))
            MenuStrip1.Items.Add("Discount ပေးရန်", Nothing, New EventHandler(AddressOf SetDiscount))
            MenuStrip1.Items.Add("Delete Stock", Nothing, New EventHandler(AddressOf DeleteStock))
            MenuStrip1.Hide()
            CboSerch.DataSource = Nothing
            cboDoType.SelectedIndex = 2

            cboStore.Visible = False ' LoginAdmin
            cboStore.SelectedIndex = 0

            cboStore.Enabled = True
            cboDoType.Enabled = True
            CboSerch.Enabled = True
            'New

            Action = "other"
            btnOthCatg.Visible = True
            btnOthCatg2.Enabled = True
            btnDoStkAdj.Visible = False
            Dgv_1.Visible = True
            Dgv_StkAdj.Visible = False
            'btnCust.BackColor = Sl_MainLeft
            'btnCust.ForeColor = Color.White
        Else
            btnOthCatg.Enabled = False
            btnOthCatg2.Enabled = False
            cboStore.Enabled = False
            cboDoType.Enabled = False
            CboSerch.Enabled = False

            If (St_StockAdj = 1) And (pr_EditStkAdj = 1) Then
                Action = "adj"
                Dgv_StkAdj.Visible = True
                'btnIn.BackColor = Sl_MainLeft
                'btnIn.ForeColor = Color.White
            End If
        End If
        'If (St_StockAdj = 1) And (pr_EditStkAdj = 1) Then
        '    btnIn.Enabled = True
        'End If
        CatgSelect()
        DgvEdit = False
        If x_VrInPoint = True Then
            Dgv_1.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(10).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(11).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(12).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(13).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(14).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(15).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(16).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(17).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(18).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(19).DefaultCellStyle.Format = "N2"

            Dgv_1.Columns(22).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(23).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(24).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(25).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(26).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(27).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(28).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(29).DefaultCellStyle.Format = "N2"
        Else
            Dgv_1.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(10).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(11).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(12).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(13).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(14).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(15).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(16).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(17).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(18).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(19).DefaultCellStyle.Format = "N0"

            Dgv_1.Columns(22).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(23).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(24).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(25).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(26).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(27).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(28).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(29).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            If DataGridView1.Rows.Count > 1 Then
                'Dim hitTestInfo As DataGridView.HitTestInfo
                'Dim RIndex As Integer = DataGridView1.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                'Dim IndexRow As Integer
                'If RIndex > 0 Then
                '    For i As Integer = 0 To RIndex - 1
                '        IndexRow = DataGridView1.CurrentRow.Index
                '    Next
                'End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    'hitTestInfo = DataGridView1.HitTest(e.X, e.Y)
                    'If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                    Dim mx As Integer = MousePosition.X
                    Dim my As Integer = MousePosition.Y
                    MenuStrip1.Location = New Point(mx - 200, my - 50)
                    MenuStrip1.Show()
                    'End If
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub UCRtnEdit_Load(sender As Object, e As EventArgs) Handles Me.Load
        btnDoStkAdj.BackgroundImage = My.Resources.sale_credit_sale
        btnOthCatg.BackgroundImage = My.Resources.sale_credit_sale
        btnOthCatg2.BackgroundImage = My.Resources.sale_credit_sale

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
        DataGridView1.Location = New Point(1, 134)
        DataGridView1.Width = 1091
        DataGridView1.Height = 478

        DataGridView2.Location = New Point(1, 134)
        DataGridView2.Width = 1091
        DataGridView2.Height = 478

        cboStore.DataSource = ds.Tables("A") 'Store_Table '
        cboStore.DisplayMember = "Store"
        cboStore.SelectedIndex = 0

        DesignDGV(DataGridView1)
        DesignDGV(DataGridView2)
        DataGridView1.Columns(16).HeaderText = "လက်လီ (" & Std_Currency & ")"
        DataGridView1.Columns(17).HeaderText = "လက်ကား ၁ (" & Std_Currency & ")"
        DataGridView1.Columns(18).HeaderText = "လက်ကား ၂ (" & Std_Currency & ")"
        DataGridView1.Columns(19).HeaderText = "လက်ကား ၃ (" & Std_Currency & ")"

        DataGridView1.Columns(26).HeaderText = "ပါကင်ဈေး ၁ (" & Std_Currency & ")"
        DataGridView1.Columns(27).HeaderText = "ပါကင်ဈေး  ၂ (" & Std_Currency & ")"
        DataGridView1.Columns(28).HeaderText = "ပါကင်ဈေး ၃ (" & Std_Currency & ")"
        DataGridView1.Columns(29).HeaderText = "ပါကင်ဈေး ၄ (" & Std_Currency & ")"
        'Dgv_1 = Me.DataGridView1
        'Dgv_StkAdj = Me.DataGridView2
        'AddHandler DataGridView1.CellMouseClick, AddressOf DataGridView1_MouseClick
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
    'Public Sub ReportSellByDate(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Stro As String = "Catg,Reorder,SPrice1,SPrice2,SPrice3,SPrice4,UName,ISNULL(PkUName,'') As PkUName,"
    '        Stro = Stro & "FSPrice1,FSPrice2,FSPrice3,FSPrice4,"
    '        Stro = Stro & "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,"
    '        Stro = Stro & "ISNULL((PkSale1),0) As PkSale1,ISNULL((PkSale2),0) As PkSale2,ISNULL((PkSale3),0) As PkSale3,ISNULL((PkSale4),0) As PkSale4,"
    '        Stro = Stro & "ISNULL((FPkSale1),0) As FPkSale1,ISNULL((FPkSale2),0) As FPkSale2,ISNULL((FPkSale3),0) As FPkSale3,ISNULL((FPkSale4),0) As FPkSale4,ISNULL((PackSize),0) As PackSize,"
    '        Dim Sq_ As String = "Select " & Stro & "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,(Qty) As Qt,Store,Barcode from TblStock As S " & v1
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_1
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 30
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "Barcode"
    '                .Columns(2).DataPropertyName = "StockName"
    '                .Columns(3).DataPropertyName = "Catg"
    '                .Columns(4).DataPropertyName = "Store"
    '                .Columns(5).DataPropertyName = "Qt"
    '                .Columns(6).DataPropertyName = "UName"
    '                .Columns(7).DataPropertyName = "Reorder"
    '                .Columns(8).DataPropertyName = "SPrice1"
    '                .Columns(9).DataPropertyName = "SPrice2"
    '                .Columns(10).DataPropertyName = "SPrice3"
    '                .Columns(11).DataPropertyName = "SPrice4"

    '                .Columns(12).DataPropertyName = "D1"
    '                .Columns(13).DataPropertyName = "D2"
    '                .Columns(14).DataPropertyName = "D3"
    '                .Columns(15).DataPropertyName = "D4"

    '                .Columns(16).DataPropertyName = "FSPrice1"
    '                .Columns(17).DataPropertyName = "FSPrice2"
    '                .Columns(18).DataPropertyName = "FSPrice3"
    '                .Columns(19).DataPropertyName = "FSPrice4"

    '                .Columns(20).DataPropertyName = "PackSize"
    '                .Columns(21).DataPropertyName = "PkUName"

    '                .Columns(22).DataPropertyName = "PkSale1"
    '                .Columns(23).DataPropertyName = "PkSale2"
    '                .Columns(24).DataPropertyName = "PkSale3"
    '                .Columns(25).DataPropertyName = "PkSale4"

    '                .Columns(26).DataPropertyName = "FPkSale1"
    '                .Columns(27).DataPropertyName = "FPkSale2"
    '                .Columns(28).DataPropertyName = "FPkSale3"
    '                .Columns(29).DataPropertyName = "FPkSale4"

    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r1 As Double = ds.Tables("E").Compute("SUM(Qt)", "")
    '                Dim r2 As Double = ds.Tables("E").Compute("SUM(SPrice1)", "")
    '                Dim r3 As Double = ds.Tables("E").Compute("SUM(SPrice2)", "")
    '                Dim r4 As Double = ds.Tables("E").Compute("SUM(SPrice3)", "")
    '                Dim r5 As Double = ds.Tables("E").Compute("SUM(SPrice4)", "")

    '                R("Store") = "Total"
    '                R("Qt") = r1
    '                R("SPrice1") = r2
    '                R("SPrice2") = r3
    '                R("SPrice3") = r4
    '                R("SPrice4") = r5

    '                Dim r12 As Double = ds.Tables("E").Compute("SUM(FSPrice1)", "")
    '                Dim r13 As Double = ds.Tables("E").Compute("SUM(FSPrice2)", "")
    '                Dim r14 As Double = ds.Tables("E").Compute("SUM(FSPrice3)", "")
    '                Dim r15 As Double = ds.Tables("E").Compute("SUM(FSPrice4)", "")
    '                R("FSPrice1") = r12
    '                R("FSPrice2") = r13
    '                R("FSPrice3") = r14
    '                R("FSPrice4") = r15
    '                ' End If

    '                Dim ar12 As Double = ds.Tables("E").Compute("SUM(PkSale1)", "")
    '                Dim ar13 As Double = ds.Tables("E").Compute("SUM(PkSale2)", "")
    '                Dim ar14 As Double = ds.Tables("E").Compute("SUM(PkSale3)", "")
    '                Dim ar15 As Double = ds.Tables("E").Compute("SUM(PkSale4)", "")
    '                R("PkSale1") = ar12
    '                R("PkSale2") = ar13
    '                R("PkSale3") = ar14
    '                R("PkSale4") = ar15

    '                Dim br12 As Double = ds.Tables("E").Compute("SUM(FPkSale1)", "")
    '                Dim br13 As Double = ds.Tables("E").Compute("SUM(FPkSale2)", "")
    '                Dim br14 As Double = ds.Tables("E").Compute("SUM(FPkSale3)", "")
    '                Dim br15 As Double = ds.Tables("E").Compute("SUM(FPkSale4)", "")
    '                R("FPkSale1") = br12
    '                R("FPkSale2") = br13
    '                R("FPkSale3") = br14
    '                R("FPkSale4") = br15

    '                ds.Tables("E").Rows.Add(R)
    '                .DataSource = ds.Tables("E")

    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '            End If
    '        End With
    '        'MsgBox(Sq_)
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub GetStockForEdit(ByVal cboDoT As String, ByVal CboS As String)
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = LoginStore
            jsonObject("cboDoType") = cboDoT
            jsonObject("CboSerch") = CboS
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_2("Return/GetStockForEdit", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            With Dgv_1
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 30
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Store"
                    .Columns(5).DataPropertyName = "Qt"
                    .Columns(6).DataPropertyName = "UName"
                    .Columns(7).DataPropertyName = "Reorder"
                    .Columns(8).DataPropertyName = "SPrice1"
                    .Columns(9).DataPropertyName = "SPrice2"
                    .Columns(10).DataPropertyName = "SPrice3"
                    .Columns(11).DataPropertyName = "SPrice4"

                    .Columns(12).DataPropertyName = "D1"
                    .Columns(13).DataPropertyName = "D2"
                    .Columns(14).DataPropertyName = "D3"
                    .Columns(15).DataPropertyName = "D4"

                    .Columns(16).DataPropertyName = "FSPrice1"
                    .Columns(17).DataPropertyName = "FSPrice2"
                    .Columns(18).DataPropertyName = "FSPrice3"
                    .Columns(19).DataPropertyName = "FSPrice4"

                    .Columns(20).DataPropertyName = "PackSize"
                    .Columns(21).DataPropertyName = "PkUName"

                    .Columns(22).DataPropertyName = "PkSale1"
                    .Columns(23).DataPropertyName = "PkSale2"
                    .Columns(24).DataPropertyName = "PkSale3"
                    .Columns(25).DataPropertyName = "PkSale4"

                    .Columns(26).DataPropertyName = "FPkSale1"
                    .Columns(27).DataPropertyName = "FPkSale2"
                    .Columns(28).DataPropertyName = "FPkSale3"
                    .Columns(29).DataPropertyName = "FPkSale4"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qt)", "")
                    Dim r2 As Double = dt.Compute("SUM(SPrice1)", "")
                    Dim r3 As Double = dt.Compute("SUM(SPrice2)", "")
                    Dim r4 As Double = dt.Compute("SUM(SPrice3)", "")
                    Dim r5 As Double = dt.Compute("SUM(SPrice4)", "")

                    R("Store") = "Total"
                    R("Qt") = r1
                    R("SPrice1") = r2
                    R("SPrice2") = r3
                    R("SPrice3") = r4
                    R("SPrice4") = r5

                    Dim r12 As Double = dt.Compute("SUM(FSPrice1)", "")
                    Dim r13 As Double = dt.Compute("SUM(FSPrice2)", "")
                    Dim r14 As Double = dt.Compute("SUM(FSPrice3)", "")
                    Dim r15 As Double = dt.Compute("SUM(FSPrice4)", "")
                    R("FSPrice1") = r12
                    R("FSPrice2") = r13
                    R("FSPrice3") = r14
                    R("FSPrice4") = r15

                    Dim ar12 As Double = dt.Compute("SUM(PkSale1)", "")
                    Dim ar13 As Double = dt.Compute("SUM(PkSale2)", "")
                    Dim ar14 As Double = dt.Compute("SUM(PkSale3)", "")
                    Dim ar15 As Double = dt.Compute("SUM(PkSale4)", "")
                    R("PkSale1") = ar12
                    R("PkSale2") = ar13
                    R("PkSale3") = ar14
                    R("PkSale4") = ar15

                    Dim br12 As Double = dt.Compute("SUM(FPkSale1)", "")
                    Dim br13 As Double = dt.Compute("SUM(FPkSale2)", "")
                    Dim br14 As Double = dt.Compute("SUM(FPkSale3)", "")
                    Dim br15 As Double = dt.Compute("SUM(FPkSale4)", "")
                    R("FPkSale1") = br12
                    R("FPkSale2") = br13
                    R("FPkSale3") = br14
                    R("FPkSale4") = br15
                    dt.Rows.Add(R)

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub Visi_Std()
        With Dgv_1
            Select Case St_NumSalePrice
                Case 3
                    .Columns(11).Visible = False
                Case 2
                    .Columns(11).Visible = False
                    .Columns(10).Visible = False
                Case 1
                    .Columns(11).Visible = False
                    .Columns(10).Visible = False
                    .Columns(9).Visible = False
            End Select

            If Std_Currency <> "" Then
                Select Case St_NumSalePrice
                    Case 3
                        .Columns(19).Visible = False
                    Case 2
                        .Columns(19).Visible = False
                        .Columns(18).Visible = False
                    Case 1
                        .Columns(19).Visible = False
                        .Columns(18).Visible = False
                        .Columns(17).Visible = False
                End Select
            Else
                .Columns(19).Visible = False
                .Columns(18).Visible = False
                .Columns(17).Visible = False
                .Columns(16).Visible = False
            End If
            If St_itmPackSize = 0 Then
                For r As Integer = 20 To 29
                    .Columns(r).Visible = False
                Next
            Else
                Select Case St_NumSalePrice
                    Case 3
                        .Columns(25).Visible = False
                    Case 2
                        .Columns(25).Visible = False
                        .Columns(24).Visible = False
                    Case 1
                        .Columns(25).Visible = False
                        .Columns(24).Visible = False
                        .Columns(23).Visible = False
                End Select
                If Std_Currency <> "" Then
                    Select Case St_NumSalePrice
                        Case 3
                            .Columns(29).Visible = False
                        Case 2
                            .Columns(29).Visible = False
                            .Columns(28).Visible = False
                        Case 1
                            .Columns(29).Visible = False
                            .Columns(28).Visible = False
                            .Columns(27).Visible = False
                    End Select
                Else
                    .Columns(26).Visible = False
                    .Columns(27).Visible = False
                    .Columns(28).Visible = False
                    .Columns(29).Visible = False
                End If
            End If
        End With
    End Sub
    'Private Sub DeleteStock()
    '    MenuStrip1.Hide()
    '    Try
    '        If Dgv_1.CurrentRow.Cells(2).Value.ToString = "" Or Dgv_1.CurrentRow.Cells(4).Value.ToString = "" Then
    '            MsgBox("Can't Delete!")
    '            Exit Sub
    '        End If
    '        Dim d2 As Integer = MessageBox.Show("You want to Delete Stock?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Dim Qty_ As Double = ChangeNumber(Dgv_1.CurrentRow.Cells(5).Value)
    '            If Qty_ > 0.001 Or Qty_ < 0 Then
    '                MsgBox("ဖျက်မရပါ၊ လက်ကျန်အရေအတွက်ရှိနေပါသည်။")
    '                Exit Sub
    '            End If
    '            Dim Qrt_ As String = ""
    '            Dim Qy As String = "Barcode = N'" & Dgv_1.CurrentRow.Cells(1).Value.ToString & "'"
    '            Dim Del_Srv As String = "Delete From TblStock Where " & Qy & " and Store = N'" & Dgv_1.CurrentRow.Cells(4).Value.ToString & "' and rKey = '" & RegKey & "';"
    '            Dim delStr As String = "Delete From TblStock Where UPPER(Barcode) = UPPER('" & Dgv_1.CurrentRow.Cells(1).Value.ToString & "') and UPPER(Store) = UPPER('" &
    '                Dgv_1.CurrentRow.Cells(4).Value.ToString & "');"
    '            If Intr_Condi = True Then Del_Srv = Del_Srv & SqLiteUpdateStock(delStr, "TblStockUpd")
    '            If CreateTBL(Del_Srv & Qrt_) = True Then
    '                If SrvCloud = "c" Then
    '                    CreateTBL_Off(delStr)
    '                End If
    '                MsgBox("Delete Complete!")
    '                Dgv_1.Rows.Remove(Dgv_1.CurrentRow)
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub

    Private Sub DeleteStock()
        MenuStrip1.Hide()
        Try
            If Dgv_1.CurrentRow.Cells(2).Value.ToString = "" Or Dgv_1.CurrentRow.Cells(4).Value.ToString = "" Then
                MsgBox("Can't Delete!")
                Exit Sub
            End If
            Dim d2 As Integer = MessageBox.Show("You want to Delete Stock?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Qty_ As Double = ChangeNumber(Dgv_1.CurrentRow.Cells(5).Value)
                If Qty_ > 0.001 Or Qty_ < 0 Then
                    MsgBox("ဖျက်မရပါ၊ လက်ကျန်အရေအတွက်ရှိနေပါသည်။")
                    Exit Sub
                End If
                '===================
                Dim jON As New JObject()
                jON("RegKey") = RegKey
                jON("Barcode") = Dgv_1.CurrentRow.Cells(1).Value.ToString
                jON("Store") = Dgv_1.CurrentRow.Cells(4).Value.ToString
                jON("LoginStore") = LoginStore
                jON("LoginDate") = LoginDate.ToString
                Dim jsonSend As String = jON.ToString()
                Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("Return/DoDeleteStock", jsonSend)
                If rspDict.ContainsKey("message") Then
                    If rspDict("std") = 0 Then
                        Dim Str_Sqlite As String = rspDict("sqlite").ToString()
                        If Str_Sqlite <> "" Then CreateTBL_Off(Str_Sqlite)
                        Dgv_1.Rows.Remove(Dgv_1.CurrentRow)
                        MsgBox("Delete Complete")
                    Else
                        MsgBox(rspDict("message").ToString())
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub EditStock()
        MenuStrip1.Hide()
        Try
            With FrmEditStock
                .txtBarcode.Text = Dgv_1.CurrentRow.Cells(1).Value
                .txtName.Text = Dgv_1.CurrentRow.Cells(2).Value
                .txtStore.Text = Dgv_1.CurrentRow.Cells(4).Value
                .txtReorder.Text = Dgv_1.CurrentRow.Cells(7).Value
                .txtPUnit.Text = Dgv_1.CurrentRow.Cells(21).Value.ToString
                .txtCatg.Text = Dgv_1.CurrentRow.Cells(3).Value.ToString
                .txtUnit.Text = Dgv_1.CurrentRow.Cells(6).Value.ToString
                .txtPkSize.Text = Dgv_1.CurrentRow.Cells(20).Value.ToString
                .ShowDialog()
            End With
        Catch ex As Exception

        End Try
    End Sub

    'Public Sub EditStock_(ByVal Store As String, ByVal StName As String, ByVal Catg As String, ByVal Unit As String, ByVal ROrder As Double, ByVal BCode As String, ByVal Qry As String, ByVal pku As String, ByVal pz As Double)
    '    Dim Qy As String = "Barcode = N'" & BCode & "'"
    '    Dim Str As String = "Update TblStock set Catg = N'" & Catg & "',UName = N'" & Unit & "',Reorder = '" & ROrder &
    '        "',StockName = N'" & StName & "',PkUName = N'" & pku & "',PackSize ='" & pz & "' Where " & Qy
    '    Str = Str & " and Store = N'" & Store & "' and rKey = '" & RegKey & "';"

    '    Str = Str & "Update TblPurchase set Catg = N'" & Catg & "',UName = N'" & Unit & "',StockName = N'" & StName & "' Where " & Qy & " and Store = N'" & Store & "' and rKey = '" & RegKey & "';"
    '    Str = Str & "Update TblSale set Catg = N'" & Catg & "',UName = N'" & Unit & "',StockName = N'" & StName & "' Where " & Qy & " and Store = N'" & Store & "' and rKey = '" & RegKey & "';"
    '    Str = Str & "Update TblUsgDmg set Catg = N'" & Catg & "',UName = N'" & Unit & "',StockName = N'" & StName & "' Where " & Qy & " and Store = N'" & Store & "' and rKey = '" & RegKey & "';"
    '    Str = Str & "Update TblStockTranfer set Catg = N'" & Catg & "',UName = N'" & Unit & "',StockName = N'" & StName & "' Where " & Qy & " and rKey = '" & RegKey & "';"

    '    Dim Str_SqLite As String = "Update TblStock set Catg = '" & Catg & "',UName = '" & Unit & "',Reorder = '" & ROrder & "',SrtSName = '" &
    '        MMWords(StName) & "',StockName = '" & StName & "',PkUName = '" & pku & "',PackSize ='" & pz &
    '        "' Where  UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & Store & "');"

    '    Str = Str & "INSERT INTO TblLog (Action,Usr,rKey,Remark,Date,DTime) values (N'Edit Stock',N'" & LoginUser & "','" & RegKey &
    '                    "',N'အမည်၊ အမျိုးအစား၊ Unit, Reorder, Packing Size ပြင်ခြင်း, Change Packing Size to:  " & pz & ", Packing Name: " & pku & ", Barcode: " & BCode & "','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "');"

    '    If Intr_Condi = True Then Str = Str & SqLiteUpdateStock(Str_SqLite, "TblStockUpd")
    '    If CreateTBL(Str & Qry) = True Then
    '        If SrvCloud = "c" Then CreateTBL_Off(Str_SqLite)
    '        With Dgv_1.CurrentRow
    '            .Cells(2).Value = StName
    '            .Cells(3).Value = Catg
    '            .Cells(6).Value = Unit
    '            .Cells(7).Value = ROrder
    '            .Cells(21).Value = pku
    '        End With
    '        MsgBox("Update Complete")
    '    End If
    'End Sub

    Public Sub EditStock_(ByVal Store As String, ByVal StName As String, ByVal Catg As String, ByVal Unit As String, ByVal ROrder As Double,
                          ByVal BCode As String, ByVal Qry As String, ByVal pku As String, ByVal pz As Double)
        Dim jON As New JObject()
        jON("RegKey") = RegKey
        jON("Barcode") = BCode
        jON("Store") = Store
        jON("Catg") = Catg
        jON("Unit") = Unit
        jON("ROrder") = ROrder.ToString
        jON("StName") = StName
        jON("pku") = pku
        jON("pz") = pz.ToString
        jON("LoginUser") = LoginUser
        jON("LoginDate") = LoginDate.ToString
        'Stock ရဲ့ အမည်၊ အမျိုးအစား၊ Unit, Reorder, Packing Size ပြင်တာ ဖြစ်တဲ့ အတွက်  - other offline db အတွက်လဲ - ပြင်ပေးဖို့လိုမယ် *****
        Dim jsonSend As String = jON.ToString()
        Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("Return/DoEditStock", jsonSend)
        If rspDict.ContainsKey("message") Then
            If rspDict("std") = 0 Then
                '     If Intr_Condi = True Then Str = Str & SqLiteUpdateStock(Str_SqLite, "TblStockUpd")  ဒီလို account 2 ခု offline update အတွက်ကျန်
                Dim Str_Sqlite As String = rspDict("sqlite").ToString()
                If Str_Sqlite <> "" Then CreateTBL_Off(Str_Sqlite)
                With Dgv_1.CurrentRow
                    .Cells(2).Value = StName
                    .Cells(3).Value = Catg
                    .Cells(6).Value = Unit
                    .Cells(7).Value = ROrder
                    .Cells(21).Value = pku
                End With
                MsgBox("Update Complete")
            Else
                MsgBox(rspDict("message").ToString())
            End If
        End If
    End Sub

    Private Sub EditSalePrice()
        MenuStrip1.Hide()
        Try
            With FrmEditSalePrice
                .txtBCode.Text = Dgv_1.CurrentRow.Cells(1).Value
                .txtName.Text = Dgv_1.CurrentRow.Cells(2).Value
                .txtCatg.Text = Dgv_1.CurrentRow.Cells(3).Value
                .txtStore.Text = Dgv_1.CurrentRow.Cells(4).Value
                .txtPrc1.Text = Dgv_1.CurrentRow.Cells(8).Value
                .txtPrc2.Text = Dgv_1.CurrentRow.Cells(9).Value
                .txtPrc3.Text = Dgv_1.CurrentRow.Cells(10).Value
                .txtPrc4.Text = Dgv_1.CurrentRow.Cells(11).Value

                .txtPrcC1.Text = Dgv_1.CurrentRow.Cells(16).Value
                .txtPrcC2.Text = Dgv_1.CurrentRow.Cells(17).Value
                .txtPrcC3.Text = Dgv_1.CurrentRow.Cells(18).Value
                .txtPrcC4.Text = Dgv_1.CurrentRow.Cells(19).Value

                .txtpkPrice1.Text = Dgv_1.CurrentRow.Cells(22).Value
                .txtpkPrice2.Text = Dgv_1.CurrentRow.Cells(23).Value
                .txtpkPrice3.Text = Dgv_1.CurrentRow.Cells(24).Value
                .txtpkPrice4.Text = Dgv_1.CurrentRow.Cells(25).Value

                .txtFpkPrice1.Text = Dgv_1.CurrentRow.Cells(26).Value
                .txtFpkPrice2.Text = Dgv_1.CurrentRow.Cells(27).Value
                .txtFpkPrice3.Text = Dgv_1.CurrentRow.Cells(28).Value
                .txtFpkPrice4.Text = Dgv_1.CurrentRow.Cells(29).Value
                .ShowDialog()
            End With
        Catch ex As Exception

        End Try
    End Sub

    'Public Sub EditSalePrice(ByVal P1 As Double, ByVal P2 As Double, ByVal P3 As Double, ByVal P4 As Double, ByVal PC1 As Double, ByVal PC2 As Double, ByVal PC3 As Double, ByVal PC4 As Double, ByVal StName As String, ByVal Store As String,
    '                         ByVal Bcode As String, ByVal pk1 As Double, ByVal pk2 As Double, ByVal pk3 As Double, ByVal pk4 As Double, ByVal fpk1 As Double, ByVal fpk2 As Double, ByVal fpk3 As Double,
    '                         ByVal fpk4 As Double, ByVal qry As String, ByVal alStore As Boolean)
    '    Dim Qy As String = "Barcode = N'" & Bcode & "'"
    '    Dim SqStore As String = ""
    '    Dim Slite As String = ""
    '    If alStore = False Then
    '        SqStore = "and Store = N'" & Store & "'"
    '        Slite = "and UPPER(Store) = UPPER('" & Store & "')"
    '    End If
    '    Dim Str As String = "Update TblStock set SPrice1 = '" & P1 & "',SPrice2 = '" & P2 & "',SPrice3 = '" & P3 & "',SPrice4 = '" & P4 & "',FSPrice1 = '" & PC1 & "',FSPrice2 = '" & PC2 & "',FSPrice3 = '" & PC3 & "',FSPrice4 = '" & PC4
    '    Str = Str & "',PkSale1 = '" & pk1 & "',PkSale2 = '" & pk2 & "',PkSale3 = '" & pk3 & "',PkSale4 = '" & pk4 & "',FPkSale1 = '" & fpk1 & "',FPkSale2 = '" & fpk2 & "',FPkSale3 = '" & fpk3
    '    Str = Str & "',FPkSale4 = '" & fpk4 & "' Where " & Qy & SqStore & " and rKey = '" & RegKey & "';"

    '    'Dim Qy As String = "Barcode = N'" & Bcode & "'"
    '    Dim Str_Sqlite As String = "Update TblStock set SPrice1 = '" & P1 & "',SPrice2 = '" & P2 & "',SPrice3 = '" & P3 & "',SPrice4 = '" & P4 & "',FSPrice1 = '" & PC1 & "',FSPrice2 = '" & PC2 & "',FSPrice3 = '" & PC3 & "',FSPrice4 = '" & PC4
    '    Str_Sqlite = Str_Sqlite & "',PkSale1 = '" & pk1 & "',PkSale2 = '" & pk2 & "',PkSale3 = '" & pk3 & "',PkSale4 = '" & pk4 & "',FPkSale1 = '" & fpk1 & "',FPkSale2 = '" & fpk2 & "',FPkSale3 = '" & fpk3 & "',FPkSale4 = '" & fpk4 & "'"
    '    Str_Sqlite = Str_Sqlite & "WHERE UPPER(Barcode) = UPPER('" & Bcode & "')" & Slite & ";"

    '    If Intr_Condi = True Then Str = Str & SqLiteUpdateStock(Str_Sqlite, "TblStockUpd")
    '    If CreateTBL(Str & qry) = True Then
    '        If SrvCloud = "c" Then CreateTBL_Off(Str_Sqlite)
    '        With DataGridView1.CurrentRow
    '            .Cells(8).Value = P1
    '            .Cells(9).Value = P2
    '            .Cells(10).Value = P3
    '            .Cells(11).Value = P4

    '            .Cells(16).Value = PC1
    '            .Cells(17).Value = PC2
    '            .Cells(18).Value = PC3
    '            .Cells(19).Value = PC4

    '            .Cells(22).Value = pk1
    '            .Cells(23).Value = pk2
    '            .Cells(24).Value = pk3
    '            .Cells(25).Value = pk4

    '            .Cells(26).Value = fpk1
    '            .Cells(27).Value = fpk2
    '            .Cells(28).Value = fpk3
    '            .Cells(29).Value = fpk4
    '        End With
    '        MsgBox("Update Complete")
    '    End If
    '    'End If
    'End Sub
    Public Sub EditSalePrice(ByVal P1 As Double, ByVal P2 As Double, ByVal P3 As Double, ByVal P4 As Double, ByVal PC1 As Double, ByVal PC2 As Double, ByVal PC3 As Double, ByVal PC4 As Double, ByVal StName As String, ByVal Store As String,
                             ByVal Bcode As String, ByVal pk1 As Double, ByVal pk2 As Double, ByVal pk3 As Double, ByVal pk4 As Double, ByVal fpk1 As Double, ByVal fpk2 As Double, ByVal fpk3 As Double,
                             ByVal fpk4 As Double, ByVal qry As String, ByVal alStore As Boolean)
        Dim jON As New JObject()
        jON("RegKey") = RegKey
        jON("Barcode") = Bcode
        jON("alStore") = alStore
        jON("Store") = Store

        jON("P1") = P1.ToString
        jON("P2") = P2.ToString
        jON("P3") = P3.ToString
        jON("P4") = P4.ToString

        jON("PC1") = PC1.ToString
        jON("PC2") = PC2.ToString
        jON("PC3") = PC3.ToString
        jON("PC4") = PC4.ToString

        jON("pk1") = pk1.ToString
        jON("pk2") = pk2.ToString
        jON("pk3") = pk3.ToString
        jON("pk4") = pk4.ToString

        jON("fpk1") = fpk1.ToString
        jON("fpk2") = fpk2.ToString
        jON("fpk3") = fpk3.ToString
        jON("fpk4") = fpk4.ToString
        Dim jsonSend As String = jON.ToString()
        Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("Return/DoEditSalePrice", jsonSend)
        If rspDict.ContainsKey("message") Then
            If rspDict("std") = 0 Then
                ' If Intr_Condi = True Then Str = Str() & SqLiteUpdateStock(Str_Sqlite, "TblStockUpd")  ဒီလို account 2 ခု offline update အတွက်ကျန်
                Dim Str_Sqlite As String = rspDict("sqlite").ToString()
                If Str_Sqlite <> "" Then CreateTBL_Off(Str_Sqlite)
                With DataGridView1.CurrentRow
                    .Cells(8).Value = P1
                    .Cells(9).Value = P2
                    .Cells(10).Value = P3
                    .Cells(11).Value = P4

                    .Cells(16).Value = PC1
                    .Cells(17).Value = PC2
                    .Cells(18).Value = PC3
                    .Cells(19).Value = PC4

                    .Cells(22).Value = pk1
                    .Cells(23).Value = pk2
                    .Cells(24).Value = pk3
                    .Cells(25).Value = pk4

                    .Cells(26).Value = fpk1
                    .Cells(27).Value = fpk2
                    .Cells(28).Value = fpk3
                    .Cells(29).Value = fpk4
                End With
                MsgBox("Update Complete")
            Else
                MsgBox(rspDict("message").ToString())
            End If
        Else
            MsgBox("Update Fails!")
        End If
    End Sub

    Private Sub SetDiscount()
        MenuStrip1.Hide()
        Try
            With FrmSetDiscount
                .txtBCode.Text = Dgv_1.CurrentRow.Cells(1).Value.ToString
                .txtName.Text = Dgv_1.CurrentRow.Cells(2).Value.ToString
                .txtCatg.Text = Dgv_1.CurrentRow.Cells(3).Value.ToString
                .txtStore.Text = Dgv_1.CurrentRow.Cells(4).Value.ToString
                .txtPrc1.Text = Dgv_1.CurrentRow.Cells(12).Value.ToString
                .txtPrc2.Text = Dgv_1.CurrentRow.Cells(13).Value.ToString
                .txtPrc3.Text = Dgv_1.CurrentRow.Cells(14).Value.ToString
                .txtPrc4.Text = Dgv_1.CurrentRow.Cells(15).Value.ToString
                .ShowDialog()
            End With
        Catch ex As Exception

        End Try
    End Sub
    Public Sub SetDiscount_(ByVal StName As String, ByVal Store As String, ByVal D1 As Double, ByVal D2 As Double, ByVal D3 As Double, ByVal D4 As Double, ByVal BCode As String, ByVal Qry As String)
        Dim jON As New JObject()
        jON("RegKey") = RegKey
        jON("Barcode") = BCode
        jON("Store") = Store
        jON("D1") = D1.ToString
        jON("D2") = D2.ToString
        jON("D3") = D3.ToString
        jON("D4") = D4.ToString

        Dim jsonSend As String = jON.ToString()
        Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("Return/DoSetDiscount", jsonSend)
        If rspDict.ContainsKey("message") Then
            If rspDict("std") = 0 Then
                ' If Intr_Condi = True Then Str = Str() & SqLiteUpdateStock(Str_Sqlite, "TblStockUpd")  ဒီလို account 2 ခု offline update အတွက်ကျန်
                Dim Str_Sqlite As String = rspDict("sqlite").ToString()
                If Str_Sqlite <> "" Then CreateTBL_Off(Str_Sqlite)
                With Dgv_1.CurrentRow
                    .Cells(12).Value = D1
                    .Cells(13).Value = D2
                    .Cells(14).Value = D3
                    .Cells(15).Value = D4
                End With
                MsgBox("Update Complete")
            Else
                MsgBox(rspDict("message").ToString())
            End If
        End If
    End Sub
    'Dim Qy As String = "Barcode = N'" & BCode & "'"
    'Dim Str As String = "Update TblStock set D1 = '" & D1 & "',D2 = '" & D2 & "',D3 = '" & D3 & "',D4 = '" & D4 & "' Where " & Qy & " and Store = N'" & Store & "' and rKey = '" & RegKey & "';"
    'Dim Str_SqLite As String = "Update TblStock set D1 = '" & D1 & "',D2 = '" & D2 & "',D3 = '" & D3 & "',D4 = '" & D4 & "'"
    'Str_SqLite = Str_SqLite & " WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & Store & "');"
    'If Intr_Condi = True Then Str = Str & SqLiteUpdateStock(Str_SqLite, "TblStockUpd")
    'If CreateTBL(Str & Qry) = True Then
    '    If SrvCloud = "c" Then CreateTBL_Off(Str_SqLite)
    '    With Dgv_1.CurrentRow
    '        .Cells(12).Value = D1
    '        .Cells(13).Value = D2
    '        .Cells(14).Value = D3
    '        .Cells(15).Value = D4
    '    End With
    '    MsgBox("Update Complete")
    'End If

    'Public Sub SetDiscount_(ByVal StName As String, ByVal Store As String, ByVal D1 As Double, ByVal D2 As Double, ByVal D3 As Double, ByVal D4 As Double, ByVal BCode As String, ByVal Qry As String)
    '    Dim Qy As String = "Barcode = N'" & BCode & "'"
    '    Dim Str As String = "Update TblStock set D1 = '" & D1 & "',D2 = '" & D2 & "',D3 = '" & D3 & "',D4 = '" & D4 & "' Where " & Qy & " and Store = N'" & Store & "' and rKey = '" & RegKey & "';"
    '    Dim Str_SqLite As String = "Update TblStock set D1 = '" & D1 & "',D2 = '" & D2 & "',D3 = '" & D3 & "',D4 = '" & D4 & "'"
    '    Str_SqLite = Str_SqLite & " WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & Store & "');"
    '    If Intr_Condi = True Then Str = Str & SqLiteUpdateStock(Str_SqLite, "TblStockUpd")
    '    If CreateTBL(Str & Qry) = True Then
    '        If SrvCloud = "c" Then CreateTBL_Off(Str_SqLite)
    '        With Dgv_1.CurrentRow
    '            .Cells(12).Value = D1
    '            .Cells(13).Value = D2
    '            .Cells(14).Value = D3
    '            .Cells(15).Value = D4
    '        End With
    '        MsgBox("Update Complete")
    '    End If
    'End Sub
    Private Sub CboSerch_KeyDown(sender As Object, e As KeyEventArgs) Handles CboSerch.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If CboSerch.Text <> "" Then 'And cboDoType.Text = "Barcode" Then
                    Dim Sq As String = " Where rKey = '" & RegKey & "'"
                    Dim Sc_ As String = " and Store = N'" & LoginStore & "'"
                    Select Case cboDoType.Text
                        Case "Barcode"
                            Sq = Sq & " and Barcode = N'" & CboSerch.Text & "'" & Sc_
                        Case "အမျိုးအစား"
                            Sq = Sq & " and Catg = N'" & CboSerch.Text & "'" & Sc_
                        Case "နေရာ"
                            Sq = Sq & " and  Store = N'" & CboSerch.Text & "'"
                        Case "အမည်"
                            Sq = Sq & " and  StockName = N'" & CboSerch.Text & "'" & Sc_
                    End Select
                    Me.Cursor = Cursors.WaitCursor
                    Visi_Std()
                    If Action = "other" Then
                        GetStockForEdit(cboDoType.Text, CboSerch.Text)
                    Else
                        SearchStkAdj()
                    End If
                    Me.Cursor = Cursors.Arrow
                End If
        End Select
    End Sub
    Private Sub BcodeSet()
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
            da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & "  Group By Barcode", con_off)
            da.Fill(ds, "A")
        'End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Barcode") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        CboSerch.DataSource = ds.Tables("A")
        CboSerch.DisplayMember = "Barcode"
    End Sub
    Private Sub CatgSelect()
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
        CboSerch.DataSource = ds.Tables("A")
        CboSerch.DisplayMember = "Catg"
    End Sub
    Private Sub cboDoType_TextChanged(sender As Object, e As EventArgs) Handles cboDoType.TextChanged
        'CboSerch.Items.Clear()
        Select Case cboDoType.Text
            Case "Barcode"
                BcodeSet()
            Case "အမျိုးအစား"
                CatgSelect()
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

                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "Store"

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
                    da = New SQLiteDataAdapter("Select StockName From TblStock " & qyLite & " Group By StockName", con_off)
                    da.Fill(ds, "A")
                'End If

                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "StockName"
        End Select

    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnOthCatg.Click
        Dim Stro As String = LoginStore
        If Stro = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If
        If cboDoType.Text <> "အမျိုးအစား" Then
            MsgBox("အမျိုးအစားကိုရွေးပါ")
            Exit Sub
        End If
        If CboSerch.Text = "" Then
            MsgBox("ရောင်းဈေးပြင်လိုသည့် အမျိုးအစားကိုရွေးပါ")
            Exit Sub
        End If
        Dim AID_ As Integer = GetStockAID(Stro)
        'GetString_to_ID("Select Top (1) AID From TblStock Where rKey = '" & RegKey & "' and Store = N'" & Stro & "' and Catg = N'" & CboSerch.Text & "'")
        If AID_ = 0 Then
            MsgBox("အမျိုးအစာ မှားနေပါသည်။")
            Exit Sub
        End If
        With FrmEditSalePricePercent
            .txtCatg.Text = CboSerch.Text
            .txtStore.Text = Stro
            .txtPercent.Text = "0"
            .ShowDialog()
        End With
        If CboSerch.Text <> "" Then
            Dim Sq As String = " Where rKey = '" & RegKey & "'"
            Dim Sc_ As String = " and Store = N'" & Stro & "'"
            Sq = Sq & " and Catg = N'" & CboSerch.Text & "'" & Sc_
            Me.Cursor = Cursors.WaitCursor
            Visi_Std()
            GetStockForEdit("အမျိုးအစား", CboSerch.Text)
            'ReportSellByDate(Sq)
            Me.Cursor = Cursors.Arrow
        End If
    End Sub

    Private Sub btnCust_Click(sender As Object, e As EventArgs)
        Action = "other"
        'IniClr()
        btnOthCatg.Visible = True
        btnOthCatg2.Visible = True
        btnDoStkAdj.Visible = False
        Dgv_1.Visible = True
        Dgv_StkAdj.Visible = False

        'btnCust.BackColor = Sl_MainLeft
        'btnCust.ForeColor = Color.White
    End Sub

    Private Sub btnIn_Click(sender As Object, e As EventArgs)
        Action = "adj"
        'IniClr()
        btnOthCatg.Visible = False
        btnOthCatg2.Visible = False
        btnDoStkAdj.Visible = True
        Dgv_1.Visible = False
        Dgv_StkAdj.Visible = True
        'btnIn.BackColor = Sl_MainLeft
        'btnIn.ForeColor = Color.White
    End Sub
    'Public Sub IniClr()
    '    btnCust.BackColor = Color.White
    '    btnCust.ForeColor = Color.Black

    '    btnIn.BackColor = Color.White
    '    btnIn.ForeColor = Color.Black
    'End Sub
    'Public Sub SearchStkAdj(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,(Qty) As Qt,(Qty) as eQt,Store,Barcode,Catg,UName,'' as Edit from TblStock As S " & v1
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_StkAdj
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 9
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "Barcode"
    '                .Columns(2).DataPropertyName = "StockName"
    '                .Columns(3).DataPropertyName = "Catg"
    '                .Columns(4).DataPropertyName = "Store"
    '                .Columns(5).DataPropertyName = "Qt"
    '                .Columns(6).DataPropertyName = "eQt"
    '                .Columns(7).DataPropertyName = "UName"
    '                .Columns(8).DataPropertyName = "Edit"

    '                .Columns(0).ReadOnly = True
    '                .Columns(1).ReadOnly = True
    '                .Columns(2).ReadOnly = True
    '                .Columns(3).ReadOnly = True
    '                .Columns(4).ReadOnly = True
    '                .Columns(5).ReadOnly = True
    '                .Columns(6).ReadOnly = False
    '                .Columns(7).ReadOnly = True
    '                .Columns(8).ReadOnly = True

    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r1 As Double = ds.Tables("E").Compute("SUM(Qt)", "")
    '                .DataSource = ds.Tables("E")

    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '            End If
    '        End With
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub SearchStkAdj()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = LoginStore
            jsonObject("cboDoType") = cboDoType.Text
            jsonObject("CboSerch") = CboSerch.Text
            Dim dt As DataTable
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_2("Return/SearchStkAdj", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,(Qty) As Qt,(Qty) as eQt,Store,Barcode,Catg,UName,'' as Edit from TblStock As S " & v1
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")
            With Dgv_StkAdj
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Store"
                    .Columns(5).DataPropertyName = "Qt"
                    .Columns(6).DataPropertyName = "eQt"
                    .Columns(7).DataPropertyName = "UName"
                    .Columns(8).DataPropertyName = "Edit"

                    .Columns(0).ReadOnly = True
                    .Columns(1).ReadOnly = True
                    .Columns(2).ReadOnly = True
                    .Columns(3).ReadOnly = True
                    .Columns(4).ReadOnly = True
                    .Columns(5).ReadOnly = True
                    .Columns(6).ReadOnly = False
                    .Columns(7).ReadOnly = True
                    .Columns(8).ReadOnly = True
                    'Dim R As DataRow = dt.NewRow
                    'Dim r1 As Double = dt.Compute("SUM(Qt)", "")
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

    Private Sub DataGridView1_EditingControlShowing(sender As System.Object, e As DataGridViewEditingControlShowingEventArgs) 'Handles SDgv.EditingControlShowing
        Dim tb As TextBox = CType(e.Control, TextBox)
        AddHandler tb.PreviewKeyDown, AddressOf TextBox_PreviewKeyDown
        AddHandler tb.TextChanged, AddressOf txt_TextChanged
        DgvEdit = True
    End Sub
    Private Sub txt_TextChanged(sender As Object, e As EventArgs) ' Handles txtPackSize.TextChanged
        Dim txt As TextBox = sender
        Dim Ss As String = txt.Text
    End Sub
    Private Sub TextBox_PreviewKeyDown(ByVal sender As Object, ByVal e As PreviewKeyDownEventArgs)
        If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Return Then
            DgvEdit = True
            If Dgv_StkAdj.CurrentRow.Cells(1).Value.ToString <> "" Then
                Dgv_StkAdj.CurrentRow.Cells(8).Value = "to Edit" 'Dgv_StkAdj.CurrentRow.Cells(1).Value
                Dgv_StkAdj.CurrentRow.Cells(8).Style.SelectionForeColor = Color.Green
                Dim currentRowIndex As Integer = Dgv_StkAdj.CurrentCell.RowIndex
                Dim currentColumnIndex As Integer = Dgv_StkAdj.CurrentCell.ColumnIndex

                If currentRowIndex < Dgv_StkAdj.Rows.Count - 1 Then
                    Dgv_StkAdj.CurrentCell = Dgv_StkAdj.Rows(currentRowIndex).Cells(currentColumnIndex)
                End If
            Else
                Dgv_StkAdj.CurrentRow.Cells(6).Value = 0
            End If
        End If
    End Sub
    Public Sub CtrlAdd()
        Dgv_1 = Me.DataGridView1
        Dgv_StkAdj = Me.DataGridView2
        AddHandler DataGridView1.CellMouseClick, AddressOf DataGridView1_MouseClick
        AddHandler Dgv_StkAdj.EditingControlShowing, AddressOf DataGridView1_EditingControlShowing
    End Sub
    Public Sub CtrlRemove()
        RemoveHandler Dgv_StkAdj.EditingControlShowing, AddressOf DataGridView1_EditingControlShowing
        Dgv_1 = Me.DataGridView1
        Dgv_StkAdj = Me.DataGridView2
        RemoveHandler DataGridView1.CellMouseClick, AddressOf DataGridView1_MouseClick
    End Sub

    Private Sub UCRtnEdit_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        CtrlRemove()
    End Sub

    'Private Sub btnDoStkAdj_Click(sender As Object, e As EventArgs) Handles btnDoStkAdj.Click
    '    Me.Cursor = Cursors.Hand
    '    If (St_StockAdj = 1) And (pr_EditStkAdj = 1) Then
    '        If (DgvEdit = True) Then
    '            DgvEdit = False
    '            Dim ins_ajd As String = ""
    '            Dim exq_c As String = ""
    '            Dim exq_l As String = ""
    '            For i As Integer = 0 To Dgv_StkAdj.Rows.Count - 1
    '                With Dgv_StkAdj.Rows(i)
    '                    If .Cells(8).Value.ToString <> "" Then
    '                        Dim oQty As Double = ChangeNumber(.Cells(5).Value.ToString)
    '                        Dim eQty As Double = ChangeNumber(.Cells(6).Value.ToString)
    '                        Dim b_ As String = .Cells(1).Value.ToString
    '                        Dim st_ As String = .Cells(2).Value.ToString
    '                        Dim ctg_ As String = .Cells(3).Value.ToString
    '                        Dim u_ As String = .Cells(7).Value.ToString
    '                        Dim s_ As String = .Cells(4).Value.ToString
    '                        exq_c = exq_c & "Update TblStock Set Qty ='" & eQty & "' Where Barcode = N'" & b_ & "' and Store = N'" & s_ & "' and rKey = '" & RegKey & "';"
    '                        ins_ajd = ins_ajd & "Insert into TblStkAdj(IDate,ITime,Barcode,StockName,Catg,Store,Unit,oQty,eQty,dfQty,rKey) Values ('" + Today.Date + "','" &
    '                            TimeOfDay() & "',N'" & b_ & "',N'" & st_ & "',N'" & ctg_ & "',N'" & s_ & "',N'" & u_ & "','" & oQty & "','" & eQty & "','" & (eQty - oQty) & "','" & RegKey & "');"
    '                        exq_l = exq_l & "Update TblStock Set Qty ='" & eQty & "' Where UPPER(Barcode) = UPPER('" & b_ & "') and UPPER(Store) = UPPER('" & s_ & "');"
    '                    End If
    '                End With
    '            Next
    '            If Intr_Condi = True Then exq_c = exq_c & SqLiteUpdateStock(exq_l, "TblStockUpd")
    '            If CreateTBL(exq_c & ins_ajd) = True Then
    '                If SrvCloud = "c" Then CreateTBL_Off(exq_l)
    '                For i As Integer = 0 To Dgv_StkAdj.Rows.Count - 1
    '                    With Dgv_StkAdj.Rows(i)
    '                        If .Cells(8).Value.ToString <> "" Then
    '                            Dim b_ As String = .Cells(1).Value.ToString
    '                            Dim s_ As String = .Cells(4).Value.ToString
    '                            UpdCurrentStock_Stj_StoProc(s_, b_)
    '                        End If
    '                    End With
    '                Next
    '                Dgv_StkAdj.DataSource = Nothing
    '                MsgBox("Update Complete")
    '                Me.Cursor = Cursors.Arrow
    '            Else
    '                MsgBox("Update Error!")
    '            End If
    '        Else
    '            MsgBox("ပြင်ဆင်မည့် အရေအတွက် သတ်မှတ်ထားခြင်းမရှိပါ။")
    '        End If
    '    Else
    '        MsgBox("Not Permitted")
    '    End If
    'End Sub

    Private Sub btnDoStkAdj_Click(sender As Object, e As EventArgs) Handles btnDoStkAdj.Click
        Me.Cursor = Cursors.Hand
        If (St_StockAdj = 1) And (pr_EditStkAdj = 1) Then
            If (DgvEdit = True) Then
                DgvEdit = False
                Dim ins_ajd As String = ""
                Dim exq_c As String = ""
                Dim exq_l As String = ""

                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                For i As Integer = 0 To Dgv_StkAdj.Rows.Count - 1
                    With Dgv_StkAdj.Rows(i)
                        If .Cells(8).Value.ToString <> "" Then
                            Dim map As New Dictionary(Of String, String)()
                            map("Barcode") = .Cells(1).Value.ToString
                            map("Store") = .Cells(4).Value.ToString '
                            Dim oQty As Double = ChangeNumber(.Cells(5).Value.ToString)
                            Dim eQty As Double = ChangeNumber(.Cells(6).Value.ToString)
                            map("eQty") = eQty.ToString
                            map("StockName") = .Cells(2).Value.ToString
                            map("Catg") = .Cells(3).Value.ToString
                            map("Unit") = .Cells(7).Value.ToString
                            map("oQty") = oQty.ToString
                            map("defQty") = (eQty - oQty).ToString
                            orderListnew.Add(map)
                        End If
                    End With
                Next
                '        //   ' If Intr_Condi = True Then exq_c = exq_c & SqLiteUpdateStock(exq_l, "TblStockUpd")
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("rkey") = RegKey
                jsonObjectnew("address") = JArray.FromObject(orderListnew)
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Try
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Return/DoStkAdj", jsonToSendnew)
                    Dim std As Boolean = responseDictnew("std")
                    If std = 0 Then
                        Dim Str_Sqlite As String = responseDictnew("sqlite").ToString()
                        If Str_Sqlite <> "" Then CreateTBL_Off(Str_Sqlite)
                        For i As Integer = 0 To Dgv_StkAdj.Rows.Count - 1
                            With Dgv_StkAdj.Rows(i)
                                If .Cells(8).Value.ToString <> "" Then
                                    Dim b_ As String = .Cells(1).Value.ToString
                                    Dim s_ As String = .Cells(4).Value.ToString
                                    UpdCurrentStock_Stj_StoProc(s_, b_)
                                End If
                            End With
                        Next
                        Dgv_StkAdj.DataSource = Nothing
                        MsgBox("Update Complete")
                        Me.Cursor = Cursors.Arrow
                    Else
                        MsgBox(responseDictnew("message").ToString())
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            Else
                MsgBox("ပြင်ဆင်မည့် အရေအတွက် သတ်မှတ်ထားခြင်းမရှိပါ။")
            End If
        Else
            MsgBox("Not Permitted")
        End If
    End Sub

    Private Sub cboType_DropDownClosed(sender As Object, e As EventArgs) Handles cboType.DropDownClosed
        If cboType.Text = "အခြား" Then
            Action = "other"
            'IniClr()
            btnOthCatg.Visible = True
            btnOthCatg2.Visible = True
            btnDoStkAdj.Visible = False
            Dgv_1.Visible = True
            Dgv_StkAdj.Visible = False

            'btnCust.BackColor = Sl_MainLeft
            'btnCust.ForeColor = Color.White
        Else
            Action = "adj"
            'IniClr()
            btnOthCatg.Visible = False
            btnOthCatg2.Visible = False
            btnDoStkAdj.Visible = True
            Dgv_1.Visible = False
            Dgv_StkAdj.Visible = True
            'btnIn.BackColor = Sl_MainLeft
            'btnIn.ForeColor = Color.White
        End If
    End Sub

    Private Sub btnOthCatg2_Click(sender As Object, e As EventArgs) Handles btnOthCatg2.Click
        Dim Stro As String = LoginStore
        If Stro = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If
        If cboDoType.Text <> "အမျိုးအစား" Then
            MsgBox("အမျိုးအစားကိုရွေးပါ")
            Exit Sub
        End If
        If CboSerch.Text = "" Then
            MsgBox("ရောင်းဈေးပြင်လိုသည့် အမျိုးအစားကိုရွေးပါ")
            Exit Sub
        End If
        Dim AID_ As Integer = GetStockAID(Stro)
        If AID_ = 0 Then
            MsgBox("အမျိုးအစာ မှားနေပါသည်။")
            Exit Sub
        End If
        With FrmEditSalePricePercentForPPrice
            .txtCatg.Text = CboSerch.Text
            .txtStore.Text = Stro
            .txtPercent.Text = "0"
            .ShowDialog()
        End With
        If CboSerch.Text <> "" Then
            Dim Sq As String = " Where rKey = '" & RegKey & "'"
            Dim Sc_ As String = " and Store = N'" & Stro & "'"
            Sq = Sq & " and Catg = N'" & CboSerch.Text & "'" & Sc_
            Me.Cursor = Cursors.WaitCursor
            Visi_Std()
            'ReportSellByDate(Sq)
            GetStockForEdit("အမျိုးအစား", CboSerch.Text)
            Me.Cursor = Cursors.Arrow
        End If
    End Sub

    Private Function GetStockAID(ByVal Store As String) As Integer
        Try
            Dim rtn As Integer = 0
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("Store") = Store
            jsonObjectnew("Catg") = CboSerch.Text
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/GetStockAID", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                rtn = ChangeNumber(responseDictnew("message").ToString())
            End If
            Return rtn

        Catch ex As Exception
            Return 0
        End Try
    End Function
End Class
