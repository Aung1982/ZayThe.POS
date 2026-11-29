Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq

Public Class FrmFindRePrintVr
    Public GetvrNo As String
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
    'Public Sub FindByDate()
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim St As String = " Where rKey = '" & RegKey & "' and IDate Between '" & txtDate.Text & "' and '" & DateTimePicker1.Text & "'"
    '        If cboStore.Text <> "" Then St = St & " and Store = N'" & cboStore.Text & "'"

    '        Dim A1 As String = "(Select Top(1) D.IDate from TblSale As D where D.VNo = S.VNo) As IDate,"
    '        Dim A2 As String = "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo) As Store,"
    '        Dim A3 As String = "ISNULL((Select Top(1) D.ChCustomer from TblSale As D where D.VNo = S.VNo),'') As CName,"
    '        Dim sq As String = "Select " + A1 + A2 + A3 + "VNo,Sum(Qty) As Qty,ROUND(SUM((Qty * (Price - Discount))),2) as Total"
    '        sq = sq + " from TblSale As S " + St + " and Qty <> 0 Group By VNo Order by Max(AID) ASC"
    '        da = New SqlDataAdapter(sq, conn)
    '        da.Fill(ds, "E")
    '        With DGVSell
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 6
    '                .Columns(0).DataPropertyName = "IDate"
    '                .Columns(1).DataPropertyName = "VNo"
    '                .Columns(2).DataPropertyName = "Qty"
    '                .Columns(3).DataPropertyName = "Total"
    '                .Columns(4).DataPropertyName = "Store"
    '                .Columns(5).DataPropertyName = "CName"
    '                .DataSource = ds.Tables("E")
    '            End If
    '        End With

    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub FindByDate()
        Try
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'Dim St As String = " Where rKey = '" & RegKey & "' and IDate Between '" & txtDate.Text & "' and '" & DateTimePicker1.Text & "'"
            'If cboStore.Text <> "" Then St = St & " and Store = N'" & cboStore.Text & "'"
            'Dim A1 As String = "(Select Top(1) D.IDate from TblSale As D where D.VNo = S.VNo) As IDate,"
            'Dim A2 As String = "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo) As Store,"
            'Dim A3 As String = "ISNULL((Select Top(1) D.ChCustomer from TblSale As D where D.VNo = S.VNo),'') As CName,"
            'Dim sq As String = "Select " + A1 + A2 + A3 + "VNo,Sum(Qty) As Qty,ROUND(SUM((Qty * (Price - Discount))),2) as Total"
            'sq = sq + " from TblSale As S " + St + " and Qty <> 0 Group By VNo Order by Max(AID) ASC"
            'da = New SqlDataAdapter(sq, conn)
            'da.Fill(ds, "E")

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtsDate") = txtDate.Text
            jsonObject("txteDate") = DateTimePicker1.Text
            jsonObject("cboStore") = cboStore.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/GetSaleVrForReprint", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DGVSell
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "IDate"
                    .Columns(1).DataPropertyName = "VNo"
                    .Columns(2).DataPropertyName = "Qty"
                    .Columns(3).DataPropertyName = "Total"
                    .Columns(4).DataPropertyName = "Store"
                    .Columns(5).DataPropertyName = "CName"
                    .DataSource = dt
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub FrmFindRePrintVr_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        DesignDGV(DGVSell)
        GetvrNo = ""
        DGVSell.DataSource = Nothing
        cboStore.Text = LoginStore

        If x_VrInPoint = True Then
            DGVSell.Columns(3).DefaultCellStyle.Format = "N2"
        Else
            DGVSell.Columns(3).DefaultCellStyle.Format = "N0"
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FindByDate()
    End Sub
End Class