Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Windows.Input
Imports Newtonsoft.Json.Linq

Public Class FrmSerchStockItem
    Dim Cls As UCSale = New UCSale
    Public SelectBCode As String
    Public StName As String
    Private _toolTip As New ToolTip()
    Private dt As DataTable
    Private SLiteQry As String

    Private Sub cboDoType_TextChanged(sender As Object, e As EventArgs) Handles cboDoType.TextChanged
        Dim Sq As String = " Where Store = N'" & LoginStore & "'"
        Dim SqLite_ As String = " Where Store = '" & LoginStore & "'"
        Select Case cboDoType.Text
            Case "အမျိုးအစား"
                Dim ds As New DataSet
                ds = New DataSet()
                'If SrvCloud = "f" Then
                '    Dim da As SqlDataAdapter
                '    da = New SqlDataAdapter("Select Catg From TblCatg" & Sq, conn)
                '    da.Fill(ds, "A")
                'Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Catg From TblCatg" & SqLite_, con_off)
                da.Fill(ds, "A")
                'End If
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Catg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "Catg"

            Case "အမည်"
                Dim ds As New DataSet
                ds = New DataSet()
                'If SrvCloud = "f" Then
                '    Dim da As SqlDataAdapter
                '    da = New SqlDataAdapter("Select StockName From TblStock " & Sq & " Group By StockName", conn)
                '    da.Fill(ds, "A")
                'Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select StockName From TblStock " & SqLite_ & " Group By StockName", con_off)
                da.Fill(ds, "A")
                'End If
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "StockName"

            Case "Barcode"
                Dim ds As New DataSet
                ds = New DataSet()
                'If SrvCloud = "f" Then
                '    Dim da As SqlDataAdapter
                '    da = New SqlDataAdapter("Select Barcode From TblStock " & Sq & "  Group By Barcode", conn)
                '    da.Fill(ds, "A")
                'Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Barcode From TblStock " & SqLite_ & " Group By Barcode", con_off)
                da.Fill(ds, "A")
                'End If
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Barcode") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "Barcode"
        End Select
    End Sub
    Private Sub LoadDGV(ByVal v1 As String)
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim jsonObject As New JObject()
            jsonObject("rkey") = RegKey
            jsonObject("qy") = v1
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Updated/getStock", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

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
                    .DataSource = dt
                End With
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
                    If CtoL = True Then
                        BackgroundWorker1.RunWorkerAsync()
                    End If
                End If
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
    Private Sub TxtName_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cboSearch.KeyDown
        Try
            Select Case e.KeyData
                Case Keys.Enter
                    SLiteQry = "Delete From TblStock"
                    Dim Sq As String = " Where S.rKey = '" & RegKey & "'"
                    Select Case cboDoType.Text
                        Case "Barcode"
                            If cboSearch.Text <> "" Then
                                Sq = Sq & " and S.Barcode = N'" & cboSearch.Text & "' and S.Store = N'" & LoginStore & "'"
                                SLiteQry = SLiteQry & " Where Upper(Barcode) = Upper('" & cboSearch.Text & "') and Upper(Store) = Upper('" & LoginStore & "')"
                            End If
                        Case "အမည်"
                            If cboSearch.Text <> "" Then
                                Sq = Sq & " and S.StockName = N'" & cboSearch.Text & "' and S.Store = N'" & LoginStore & "'"
                                SLiteQry = SLiteQry & " Where Upper(StockName) = Upper('" & cboSearch.Text & "') and Upper(Store) = Upper('" & LoginStore & "')"
                            End If
                        Case "အမျိုးအစား"
                            If cboSearch.Text <> "" Then
                                Sq = Sq & " and S.Catg = N'" & cboSearch.Text & "' and S.Store = N'" & LoginStore & "'"
                                SLiteQry = SLiteQry & " Where Upper(Catg) = Upper('" & cboSearch.Text & "') and Upper(Store) = Upper('" & LoginStore & "')"
                            End If
                            'Case "Store"
                            '    If cboSearch.Text <> "" Then
                            '        Sq = Sq & " and S.Store = N'" & cboSearch.Text & "'"
                            '        SLiteQry = SLiteQry & " Where Upper(Store) = Upper('" & cboSearch.Text & "')"
                            '    End If
                    End Select
                    LoadDGV(Sq)
                Case Keys.Tab
                    DGVStock.Focus()
                Case Keys.Down
                    If DGVStock.RowCount > 1 Then
                        DGVStock.Focus()
                        DGVStock.Rows(0).Selected = True
                    End If
                Case Keys.F2
                    Try
                        If DGVStock.Rows(0).Cells(1).Value.ToString <> "" Then
                            SelectBCode = DGVStock.Rows(0).Cells(1).Value.ToString
                            Me.Close()
                        End If
                    Catch ex As Exception

                    End Try

            End Select
        Catch ex As Exception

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
        DesignDGV(DGVStock)
        DGVStock.Columns(30).HeaderText = "ဝယ်ဈေးနှုန်း (" & Std_Currency & ")"
        AddCombo()
        cboDoType.SelectedIndex = 0
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(cboSearch, "Press enter find stock, Press F2 Select and close.")
        cboSearch.Focus()

    End Sub
    Public Sub AddCombo()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("အမည်")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမျိုးအစား")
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
        FillCopy_SqLite_() '"TblBankAcc", Qry_BAcc)
    End Sub
    Private Sub FillCopy_SqLite_()
        If CreateTBL_Off(SLiteQry) = True Then
            Try
                If dt.Rows.Count > 0 Then
                    Dim ClmName As String = ""
                    Dim Clm_Count As Integer = dt.Columns.Count - 1
                    For i As Integer = 0 To Clm_Count
                        ClmName = ClmName & dt.Columns(i).ColumnName
                        If i <> Clm_Count Then
                            ClmName = ClmName & ","
                        End If
                    Next
                    Dim Ins_1 As String = "Insert Into TblStock (" & ClmName & ") values "
                    For k As Integer = 0 To dt.Rows.Count - 1
                        Dim Add_Dta As String = "("
                        For j As Integer = 0 To Clm_Count
                            With dt
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "'"
                                Else
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
                                End If
                            End With
                        Next
                        If k = dt.Rows.Count - 1 Then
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

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        Dim Sq As String = " Where S.rKey = '" & RegKey & "' and S.Store = N'" & LoginStore & "'"
        LoadDGV(Sq)
    End Sub
End Class