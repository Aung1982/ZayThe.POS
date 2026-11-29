Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq

Public Class FrmEditPPriceList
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

    Private Sub FrmEditPPriceList_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvEdit.Columns(3).HeaderText = "ဝယ်ဈေး (" & Std_Currency & ")"
        If Std_Currency <> "" Then
            DgvEdit.Columns(3).Visible = True
            DgvEdit.Columns(4).Visible = True
        Else
            DgvEdit.Columns(3).Visible = False
            DgvEdit.Columns(4).Visible = False
        End If
        DesignDGV(DgvEdit)
        LoadDGV()

        If x_VrInPoint = True Then
            For i As Integer = 2 To 4
                DgvEdit.Columns(i).DefaultCellStyle.Format = "N2"
            Next
        Else
            For i As Integer = 2 To 4
                DgvEdit.Columns(i).DefaultCellStyle.Format = "N0"
            Next
        End If
    End Sub
    Private Sub LoadDGV()
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Barcode") = FrmEditSalePrice.txtBCode.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_2("Return/GetEditPPriceList", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            'Dim sq As String = "Select ROW_NUMBER() OVER(ORDER BY AID DESC) AS Row,Store,IDate,ROUND(Price,2) as Price,ROUND(FPrice,2) As FPrice,"
            'sq = sq + "CrRate,Qty from TblPurchase Where Barcode = N'" & FrmEditSalePrice.txtBCode.Text & "' and rKey = '" & RegKey & "' Order by AID DESC"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(sq, conn)
            'da.Fill(ds, "E")
            With DgvEdit
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Price"
                    .Columns(3).DataPropertyName = "FPrice"
                    .Columns(4).DataPropertyName = "CrRate"
                    .Columns(5).DataPropertyName = "Store"
                    .Columns(6).DataPropertyName = "Qty"
                    .DataSource = dt
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch Ex As Exception
            MsgBox("Error: " & Ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
End Class