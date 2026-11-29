Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.HtmlConverter

Public Class FrmSerchStockItemII
    Dim Cls As UCSale = New UCSale
    Public Shared SelectBCode As String
    Public StName As String
    Private _toolTip As New ToolTip()
    Private dt_c As DataTable
    Private SLiteQry As String

    Private Sub TxtName_TextChanged(sender As Object, e As EventArgs) Handles TxtName.TextChanged
        Dim Sq_ As String = ""
        Select Case True
            Case Rad1.Checked
                'If SrvCloud = "c" Then
                Sq_ = "UPPER(StockName) like UPPER('%" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                'Else
                '    Sq_ = " and StockName like N'%" & TxtName.Text & "%' and Store = N'" & StName & "'"
                'End If

                    Case Rad1_S.Checked
                'If SrvCloud = "c" Then
                Sq_ = "UPPER(SrtSName) like UPPER('%" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                'Else
                '    Sq_ = " and SrtSName like N'%" & TxtName.Text & "%' and Store = N'" & StName & "'"
                'End If

                    Case Rad2.Checked
                'If SrvCloud = "c" Then
                Sq_ = "UPPER(Barcode) like UPPER('%" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                'Else
                '    Sq_ = " and Barcode like N'%" & TxtName.Text & "%' and Store = N'" & StName & "'"
                'End If

                    Case Rad3.Checked
                'If SrvCloud = "c" Then
                Sq_ = "UPPER(Catg) like UPPER('%" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                'Else
                '    Sq_ = " and Catg like N'%" & TxtName.Text & "%' and Store = N'" & StName & "'"
                'End If

        End Select
        If TxtName.Text <> "" Then LoadDGV(Sq_)
    End Sub

    Private Sub LoadDGV(ByVal v1 As String)
        Me.Cursor = Cursors.WaitCursor
        Dim dt As DataTable
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            'If SrvCloud = "c" Then
            Dim q As String = "CAST(Qty AS TEXT) as Qty"
            If isShowLocalQty = False Then
                q = "'Click' as Qty"
            End If
            Dim pprice As String = "CASE WHEN Price > 0 THEN CAST(Price AS TEXT)  ELSE 'Click Me'  END AS Price,"
            Dim fprice As String = "CASE WHEN FPrice > 0 THEN CAST(FPrice AS TEXT)  ELSE 'Click Me'  END AS FPrice,"
            Dim QQ As String = "AID,Barcode,StockName,Catg," & q & ",Reorder,UName,Store,PackSize,CrStd," &
                "SPrice1,SPrice2,SPrice3,SPrice4,D1,D2,D3,D4," & pprice & fprice &
            "FSPrice1,FSPrice2,FSPrice3,FSPrice4,PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,DSP1,DSP2,DSP3,DSP4"

            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select  " & QQ & " From TblStock Where " & v1 & " LIMIT 40", con_off)
            da.Fill(ds, "A")
            dt = ds.Tables("A")
            'Else

            'Dim jsonObject As New JObject()
            '    jsonObject("RegKey") = RegKey
            '    jsonObject("v1") = v1
            '    Dim jsonToSend As String = jsonObject.ToString()

            '    Me.Cursor = Cursors.WaitCursor
            '    Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetSockListForSerch", jsonToSend)
            '    If api.Success Then
            '        dt = api.Table
            '    Else
            '        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            '        Exit Sub
            '    End If
            'End If

            If dt.Rows().Count > 0 Then
                With DGVStock
                    .DataSource = Nothing
                    .AutoGenerateColumns = False
                    .ColumnCount = 31
                    If St_SalePPrice = 1 Then
                        DGVStock.Columns(29).Visible = True
                        If Std_Currency <> "" Then
                            DGVStock.Columns(30).Visible = True
                        Else
                            DGVStock.Columns(30).Visible = False
                        End If
                    Else
                        DGVStock.Columns(29).Visible = False
                        DGVStock.Columns(30).Visible = False
                    End If
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Store"
                    .Columns(5).DataPropertyName = "Qty"
                    .Columns(6).DataPropertyName = "UName"
                    .Columns(7).DataPropertyName = "Reorder"
                    .Columns(8).DataPropertyName = "PackSize"

                    .Columns(9).DataPropertyName = "SPrice1"
                    .Columns(10).DataPropertyName = "SPrice2"
                    .Columns(11).DataPropertyName = "SPrice3"
                    .Columns(12).DataPropertyName = "SPrice4"

                    .Columns(13).DataPropertyName = "D1"
                    .Columns(14).DataPropertyName = "D2"
                    .Columns(15).DataPropertyName = "D3"
                    .Columns(16).DataPropertyName = "D4"

                    .Columns(17).DataPropertyName = "FSPrice1"
                    .Columns(18).DataPropertyName = "FSPrice2"
                    .Columns(19).DataPropertyName = "FSPrice3"
                    .Columns(20).DataPropertyName = "FSPrice4"

                    .Columns(21).DataPropertyName = "PkSale1"
                    .Columns(22).DataPropertyName = "PkSale2"
                    .Columns(23).DataPropertyName = "PkSale3"
                    .Columns(24).DataPropertyName = "PkSale4"

                    .Columns(25).DataPropertyName = "FPkSale1"
                    .Columns(26).DataPropertyName = "FPkSale2"
                    .Columns(27).DataPropertyName = "FPkSale3"
                    .Columns(28).DataPropertyName = "FPkSale4"

                    .Columns(29).DataPropertyName = "Price"
                    .Columns(30).DataPropertyName = "FPrice"
                    '.Columns(31).DataPropertyName = "Price"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End With
            End If
            If chkStock.Checked = False Then
                ChkVisi(False)
            Else
                ChkVisi(True)
                Visi_Std()
            End If
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Sub DGVStock_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) Handles DGVStock.CellContentClick
        Dim senderGrid = DirectCast(sender, DataGridView)
        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
        e.RowIndex >= 0 Then
            Dim bcode As String = DGVStock.CurrentRow.Cells(1).Value.ToString
            Dim sto As String = DGVStock.CurrentRow.Cells(4).Value.ToString
            Dim std As String = DGVStock.CurrentRow.Cells(29).Value.ToString
            If (std = "Click Me") And (e.ColumnIndex = 29 Or e.ColumnIndex = 30) Then
                Try
                    Me.Cursor = Cursors.WaitCursor
                    Dim slite As String = ""
                    If e.ColumnIndex = 29 Then

                        Dim jsonObjectnew As New JObject()
                        jsonObjectnew("RegKey") = RegKey
                        jsonObjectnew("bcode") = bcode
                        jsonObjectnew("LoginStore") = LoginStore
                        jsonObjectnew("Clm") = "Price"
                        Dim jsonToSendnew As String = jsonObjectnew.ToString()
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/GetSockListForSerch_Price", jsonToSendnew)
                        If responseDictnew.ContainsKey("message") Then
                            Dim price As Double = ChangeNumber(responseDictnew("message").ToString())
                            'Dim price As Double = GetString_to_Double("Select Top(1) Price from TblPurchase   where Barcode = N'" & bcode & "' and rKey = '" + RegKey + "' and Store = N'" & LoginStore & "' Order By AID DESC")
                            DGVStock.CurrentRow.Cells(29).Value = price
                            slite = "Update TblStock set Price = '" & price & "' Where Barcode = '" & bcode & "' and Store = '" & sto & "'"
                        End If


                    End If
                    If e.ColumnIndex = 30 Then

                        Dim jsonObjectnew As New JObject()
                        jsonObjectnew("RegKey") = RegKey
                        jsonObjectnew("bcode") = bcode
                        jsonObjectnew("LoginStore") = LoginStore
                        jsonObjectnew("Clm") = "FPrice"
                        Dim jsonToSendnew As String = jsonObjectnew.ToString()
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/GetSockListForSerch_Price", jsonToSendnew)
                        If responseDictnew.ContainsKey("message") Then
                            Dim FPrice As Double = ChangeNumber(responseDictnew("message").ToString())
                            'Dim price As Double = GetString_to_Double("Select Top(1) Price from TblPurchase   where Barcode = N'" & bcode & "' and rKey = '" + RegKey + "' and Store = N'" & LoginStore & "' Order By AID DESC")
                            DGVStock.CurrentRow.Cells(30).Value = FPrice
                            slite = "Update TblStock set Price = '" & FPrice & "' Where Barcode = '" & bcode & "' and Store = '" & sto & "'"
                        End If
                        'Dim FPrice As Double = GetString_to_Double("Select Top(1) FPrice from TblPurchase   where Barcode = N'" & bcode & "' and rKey = '" + RegKey + "' and Store = N'" & LoginStore & "' Order By AID DESC")
                        'DGVStock.CurrentRow.Cells(30).Value = FPrice
                        'slite = "Update TblStock set Price = '" & FPrice & "' Where Barcode = '" & bcode & "' and Store = '" & sto & "'"
                    End If
                    If slite <> "" Then
                        CreateTBL_Off(slite)
                    End If

                    Me.Cursor = Cursors.Arrow
                Catch ex As Exception
                    Me.Cursor = Cursors.Arrow
                End Try
                Me.Cursor = Cursors.Arrow
            Else

                'Qty Click
                Dim Qtystd As String = DGVStock.CurrentRow.Cells(5).Value.ToString
                If (Qtystd = "Click" And e.ColumnIndex = 5) Then
                    Dim slite As String = ""
                    If e.ColumnIndex = 5 Then
                        Try
                            Me.Cursor = Cursors.WaitCursor

                            Dim jsonObjectnew As New JObject()
                            jsonObjectnew("RegKey") = RegKey
                            jsonObjectnew("bcode") = bcode
                            jsonObjectnew("LoginStore") = LoginStore
                            Dim jsonToSendnew As String = jsonObjectnew.ToString()
                            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/GetSockListForSerch_Qty", jsonToSendnew)
                            If responseDictnew.ContainsKey("message") Then
                                Dim Qt As Double = ChangeNumber(responseDictnew("message").ToString())
                                'Dim price As Double = GetString_to_Double("Select Top(1) Price from TblPurchase   where Barcode = N'" & bcode & "' and rKey = '" + RegKey + "' and Store = N'" & LoginStore & "' Order By AID DESC")
                                DGVStock.CurrentRow.Cells(5).Value = Qt
                                CreateTBL_Off("Update TblStock set Qty = '" & Qt & "' Where Barcode = '" & bcode & "' and Store = '" & sto & "'")
                            End If
                            'Dim sl As String = ""
                            'Dim qt As Double = GetString_to_Double("Select Qty from TblStock   where Barcode = N'" & bcode & "' and rKey = '" + RegKey +
                            '                                       "' and Store = N'" & LoginStore & "'")
                            Me.Cursor = Cursors.Arrow
                        Catch ex As Exception
                            Me.Cursor = Cursors.Arrow
                        End Try
                    End If
                End If
                'End Qty
            End If
        End If
    End Sub

    Private Sub ChkVisi(ByVal Std As Boolean)

        With DGVStock
            .Columns(13).Visible = Std
            .Columns(14).Visible = Std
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
        End With
    End Sub
    Public Sub Visi_Std()
        With DGVStock
            Select Case St_NumSalePrice
                Case 3
                    .Columns(12).Visible = False
                    .Columns(16).Visible = False
                Case 2
                    .Columns(12).Visible = False
                    .Columns(11).Visible = False
                    .Columns(15).Visible = False
                    .Columns(16).Visible = False
                Case 1
                    .Columns(12).Visible = False
                    .Columns(11).Visible = False
                    .Columns(10).Visible = False

                    .Columns(14).Visible = False
                    .Columns(15).Visible = False
                    .Columns(16).Visible = False
            End Select

            If Std_Currency <> "" Then
                Select Case St_NumSalePrice
                    Case 3
                        .Columns(20).Visible = False
                    Case 2
                        .Columns(20).Visible = False
                        .Columns(19).Visible = False
                    Case 1
                        .Columns(20).Visible = False
                        .Columns(19).Visible = False
                        .Columns(18).Visible = False
                End Select
            Else
                .Columns(20).Visible = False
                .Columns(19).Visible = False
                .Columns(18).Visible = False
                .Columns(17).Visible = False
            End If
            If St_itmPackSize = 0 Then
                .Columns(8).Visible = False
                For r As Integer = 21 To 28
                    .Columns(r).Visible = False
                Next
            Else
                Select Case St_NumSalePrice
                    Case 3
                        .Columns(24).Visible = False
                    Case 2
                        .Columns(24).Visible = False
                        .Columns(23).Visible = False
                    Case 1
                        .Columns(24).Visible = False
                        .Columns(23).Visible = False
                        .Columns(22).Visible = False
                End Select
                If Std_Currency <> "" Then
                    Select Case St_NumSalePrice
                        Case 3
                            .Columns(28).Visible = False
                        Case 2
                            .Columns(28).Visible = False
                            .Columns(27).Visible = False
                        Case 1
                            .Columns(28).Visible = False
                            .Columns(27).Visible = False
                            .Columns(26).Visible = False
                    End Select
                Else
                    .Columns(25).Visible = False
                    .Columns(26).Visible = False
                    .Columns(27).Visible = False
                    .Columns(28).Visible = False
                End If
            End If
        End With
    End Sub
    Private Sub TxtName_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtName.KeyDown
        Try
            Select Case e.KeyData
                'Case Keys.F1
                '    If Intr_Condi = True And lblF1.Visible = True Then
                '        SLiteQry = "Delete From TblStock"
                '        Dim Sq As String = " Where S.rKey = '" & RegKey & "'"
                '        Select Case True
                '            Case Rad2.Checked
                '                If TxtName.Text <> "" Then
                '                    Sq = Sq & " and S.Barcode = N'" & TxtName.Text & "' and S.Store = N'" & LoginStore & "'"
                '                    SLiteQry = SLiteQry & " Where Upper(Barcode) = Upper('" & TxtName.Text & "') and Upper(Store) = Upper('" & LoginStore & "')"
                '                End If
                '            Case Rad1.Checked
                '                If TxtName.Text <> "" Then
                '                    Sq = Sq & " and S.StockName = N'" & TxtName.Text & "' and S.Store = N'" & LoginStore & "'"
                '                    SLiteQry = SLiteQry & " Where Upper(StockName) = Upper('" & TxtName.Text & "') and Upper(Store) = Upper('" & LoginStore & "')"
                '                End If
                '            Case Rad3.Checked
                '                If TxtName.Text <> "" Then
                '                    Sq = Sq & " and S.Catg = N'" & TxtName.Text & "' and S.Store = N'" & LoginStore & "'"
                '                    SLiteQry = SLiteQry & " Where Upper(Catg) = Upper('" & TxtName.Text & "') and Upper(Store) = Upper('" & LoginStore & "')"
                '                End If
                '        End Select
                '        If Sq <> "" And lblF1.Visible = True Then Load_to_SqLite(Sq)
                '    End If
                Case Keys.Enter
                    SelectBCode = DGVStock.CurrentRow.Cells(1).Value.ToString
                    Me.Close()
                Case Keys.Tab
                    DGVStock.Focus()
                Case Keys.Down
                    If DGVStock.RowCount > 1 Then
                        DGVStock.Focus()
                        DGVStock.Rows(0).Selected = True
                    End If
            End Select
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Load_to_SqLite(ByVal v1 As String)
        Me.Cursor = Cursors.WaitCursor
        If BackgroundWorker1.IsBusy = False Then
            Dim CtoL As Boolean = True
            Try
                Dim pName As String = "Download_stock_for_own"
                Dim psList() As Process
                psList = Process.GetProcesses()
                For Each p As Process In psList
                    If (pName = p.ProcessName) Then
                        CtoL = False
                        Exit Sub
                    End If
                Next p
            Catch ex As Exception
            End Try
            If CtoL = False Then
                MsgBox("Try, again!")
                Me.Cursor = Cursors.Arrow
                Exit Sub
            End If
        Else
            Me.Cursor = Cursors.Arrow
            MsgBox("Busy, Try again!")
            Exit Sub
        End If

        Try
            'Dim ds As New DataSet
            'ds = New DataSet()
            'Dim QQ As String = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,Store,PackSize,CrStd,"
            'QQ = QQ + "SPrice1,SPrice2,SPrice3,SPrice4,"
            'QQ = QQ + "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,"
            'QQ = QQ + "FSPrice1,FSPrice2,FSPrice3,FSPrice4,"
            'QQ = QQ + "PkSale1,PkSale2,PkSale3,PkSale4,"
            'QQ = QQ + "FPkSale1,FPkSale2,FPkSale3,FPkSale4,"
            'QQ = QQ + "0 As Price,0 as FPrice,"
            'QQ = QQ + "DSP1,DSP2,DSP3,DSP4"
            'Dim qry As String = "Select " + QQ + " From TblStock As S " + v1
            'Dim da As SqlDataAdapter
            'da = New SqlDataAdapter(qry, conn)
            'da.Fill(ds, "A")
            'dt_c = ds.Tables("A")

            Dim dt_c As DataTable
            Dim jsonObject As New JObject()
            jsonObject("v1") = v1
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Sale/GetStockDataInSale", jsonToSend)
            If api.Success Then
                dt_c = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt_c = Nothing
            End If

            If dt_c.Rows().Count > 0 Then
                BackgroundWorker1.RunWorkerAsync()
            End If
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("er. " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DGVStock.CellDoubleClick
        Try
            SelectBCode = DGVStock.CurrentRow.Cells(1).Value.ToString
            Me.Close()
        Catch ex As Exception
        End Try
    End Sub
    Private Sub DataGridView1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DGVStock.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SelectBCode = DGVStock.CurrentRow.Cells(1).Value.ToString
                Me.Close()
            Case Keys.Up
                If DGVStock.RowCount > 1 And DGVStock.CurrentRow.Index = 0 Then
                    TxtName.Focus()
                End If

        End Select
    End Sub
    Private Sub FrmSerchStockItem_Load(sender As Object, e As EventArgs) Handles Me.Load
        SelectBCode = ""
        TxtName.Text = ""
        DesignDGV(DGVStock)
        DGVStock.Columns(30).HeaderText = "ဝယ်ဈေးနှုန်း (" & Std_Currency & ")"
        If St_SalePPrice = 1 Then
            lblPPrice.Visible = True
        Else
            lblPPrice.Visible = False
        End If
        If x_VrInPoint = True Then
            For i As Integer = 8 To 28
                DGVStock.Columns(i).DefaultCellStyle.Format = "N2"
            Next
        Else
            For i As Integer = 8 To 28
                DGVStock.Columns(i).DefaultCellStyle.Format = "N0"
            Next
        End If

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
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        FillCopy_SqLite_()
    End Sub
    Private Sub FillCopy_SqLite_()
        If CreateTBL_Off(SLiteQry) = True Then
            Try
                If dt_c.Rows.Count > 0 Then
                    Dim ClmName As String = ""
                    Dim Clm_Count As Integer = dt_c.Columns.Count - 1
                    For i As Integer = 0 To Clm_Count
                        ClmName = ClmName & dt_c.Columns(i).ColumnName
                        If i <> Clm_Count Then
                            ClmName = ClmName & ","
                        End If
                    Next
                    ClmName = ClmName & ",SrtSName"
                    Dim Ins_1 As String = "Insert Into TblStock (" & ClmName & ") values "
                    For k As Integer = 0 To dt_c.Rows.Count - 1
                        Dim Add_Dta As String = "("
                        For j As Integer = 0 To Clm_Count
                            With dt_c
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "','" & MMWords(.Rows(k).Item("StockName")) & "'"
                                Else
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
                                End If
                            End With
                        Next
                        If k = dt_c.Rows.Count - 1 Then
                            Add_Dta = Add_Dta & ");"
                        Else
                            Add_Dta = Add_Dta & "),"
                        End If
                        Ins_1 = Ins_1 & Add_Dta
                    Next
                    CreateTBL_Off(Ins_1)
                End If

            Catch Ex As Exception
                MsgBox("Copy TblStock Data to offline datebase error, Error Details: " & Ex.Message)
            End Try
        End If
        'End If
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        reFind()
    End Sub
    Private Sub reFind()
        Dim Sq_ As String = ""
        Select Case True
            Case Rad1.Checked
                'If SrvCloud = "c" Then
                Sq_ = "UPPER(SrtSName) like UPPER('" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                'Else
                '    Sq_ = " and SrtSName like N'" & TxtName.Text & "%' and Store = N'" & StName & "'"
                'End If

                    Case Rad2.Checked
                'If SrvCloud = "c" Then
                Sq_ = "UPPER(Barcode) like UPPER('" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                'Else
                '    Sq_ = " and Barcode like N'" & TxtName.Text & "%' and Store = N'" & StName & "'"
                'End If

                    Case Rad3.Checked
                'If SrvCloud = "c" Then
                Sq_ = "UPPER(Catg) like UPPER('" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                'Else
                '    Sq_ = " and Catg like N'" & TxtName.Text & "%' and Store = N'" & StName & "'"
                'End If
        End Select
        LoadDGV(Sq_)
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblAll.LinkClicked
        If Intr_Condi = True And lblAll.Visible = True Then
            With Form1
                If .bgWorker.IsBusy = True Then
                    MsgBox("Busy, Try Again!")
                Else
                    .lblDfStore.Text = "Download data from cloud....."
                    .bgWorker.RunWorkerAsync()
                End If
            End With
        End If
    End Sub
End Class