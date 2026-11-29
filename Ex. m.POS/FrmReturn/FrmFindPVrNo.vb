Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq

Public Class FrmFindPVrNo
    Public GetvrNo As String
    Private Sub TxtName_TextChanged(sender As Object, e As EventArgs) Handles TxtName.TextChanged
        If cboStore.Text = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If
        'Dim Sq_ As String = " Where S.rKey = '" & RegKey & "' and Qty > 0"
        'If cboStore.Text <> "" Then
        '    Sq_ = Sq_ & " and S.Store = N'" & cboStore.Text & "'"
        'Else
        '    MsgBox("Select Store!")
        '    Exit Sub
        'End If
        'Sq_ = Sq_ & " and S.IDate = '" & txtDate.Text & "'"
        'If cboDoType.Text <> "" Then
        '    Select Case cboDoType.Text
        '        Case "ဘောက်ချာနံပါတ်"
        '            Sq_ = Sq_ & " and S.VNo Like N'" & TxtName.Text & "%'"
        '        Case "Barcode"
        '            Sq_ = Sq_ & " and S.Barcode Like N'" & TxtName.Text & "%'"
        '        Case "အမျိုးအမည်"
        '            Sq_ = Sq_ & " and S.StockName Like N'" & TxtName.Text & "%'"
        '        Case "ကုန်သွင်းသူ" 'Ch_sup
        '            Sq_ = Sq_ & " and S.Ch_sup Like N'" & TxtName.Text & "%'"
        '    End Select
        'End If
        GetFindPVrNo()
        'ReportSellByDate(Sq_)
    End Sub

    Private Sub FrmFindPVrNo_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGVSell)
        DGVSell.Columns(7).HeaderText = "ကျသင့်ငွေ (" & Std_Currency & ")"
        GetvrNo = ""
        DGVSell.DataSource = Nothing
        TxtName.Text = ""
        cboStore.Text = LoginStore

        If x_VrInPoint = True Then
            DGVSell.Columns(5).DefaultCellStyle.Format = "N2"
            DGVSell.Columns(6).DefaultCellStyle.Format = "N2"
            DGVSell.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            DGVSell.Columns(5).DefaultCellStyle.Format = "N0"
            DGVSell.Columns(6).DefaultCellStyle.Format = "N0"
            DGVSell.Columns(7).DefaultCellStyle.Format = "N0"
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
    Private Sub DGVSell_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DGVSell.CellDoubleClick
        Try
            GetvrNo = DGVSell.CurrentRow.Cells(1).Value.ToString
            Me.Close()
        Catch ex As Exception
        End Try
    End Sub
    'Public Sub ReportSellByDate(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim SupName As String = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID And rKey = '" & RegKey & "'),'') As SName,"
    '        Dim P_Std As String = "CASE WHEN ISNULL(FPrice,0) > 0 THEN ISNULL(FPrice,0) ELSE Price END As BPrice,"
    '        Dim Sq_ As String = ""
    '        Sq_ = "Select " & SupName & P_Std & "Price,FPrice,Barcode,StockName,Store,IDate,VNo,(Qty) As Qt,"
    '        Sq_ = Sq_ & "(Qty * Price) as Total,(Qty * ISNULL(FPrice,0)) as FTotal from TblPurchase As S " & v1

    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With DGVSell
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 10
    '                .Columns(0).DataPropertyName = "IDate"
    '                .Columns(1).DataPropertyName = "VNo"
    '                .Columns(2).DataPropertyName = "Barcode"
    '                .Columns(3).DataPropertyName = "StockName"
    '                .Columns(4).DataPropertyName = "Qt"
    '                .Columns(5).DataPropertyName = "BPrice"
    '                .Columns(6).DataPropertyName = "Total"
    '                .Columns(7).DataPropertyName = "FTotal"
    '                If Std_Currency <> "" Then
    '                    .Columns(7).Visible = True
    '                Else
    '                    .Columns(7).Visible = False
    '                End If
    '                .Columns(8).DataPropertyName = "Store"
    '                .Columns(9).DataPropertyName = "SName"
    '                .DataSource = ds.Tables("E")

    '            End If
    '        End With

    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub GetFindPVrNo()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboStore") = cboStore.Text
            jsonObject("txtDate") = txtDate.Text
            jsonObject("cboDoType") = cboDoType.Text
            jsonObject("TxtName") = TxtName.Text
            Dim dt As DataTable
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_2("Return/GetFindPVrNo", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            With DGVSell
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "IDate"
                    .Columns(1).DataPropertyName = "VNo"
                    .Columns(2).DataPropertyName = "Barcode"
                    .Columns(3).DataPropertyName = "StockName"
                    .Columns(4).DataPropertyName = "Qt"
                    .Columns(5).DataPropertyName = "BPrice"
                    .Columns(6).DataPropertyName = "Total"
                    .Columns(7).DataPropertyName = "FTotal"
                    If Std_Currency <> "" Then
                        .Columns(7).Visible = True
                    Else
                        .Columns(7).Visible = False
                    End If
                    .Columns(8).DataPropertyName = "Store"
                    .Columns(9).DataPropertyName = "SName"
                    .DataSource = dt
                End If
            End With

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
End Class