Public Class FrmBarcodeSelect

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If DGPurchase.Rows.Count > 1 Then
            With FrmBarcodePrint
                .dgvHeader.Rows.Clear()
                Dim i As Integer = 0
                For j = 0 To DGPurchase.RowCount - 2
                    If DGPurchase.Rows(j).Cells(0).Value = True Then
                        .dgvHeader.Rows.Add()
                        .dgvHeader.Rows(i).Cells(0).Value = DGPurchase.Rows(j).Cells(1).Value
                        .dgvHeader.Rows(i).Cells(1).Value = DGPurchase.Rows(j).Cells(3).Value
                        .dgvHeader.Rows(i).Cells(2).Value = DGPurchase.Rows(j).Cells(4).Value
                        .dgvHeader.Rows(i).Cells(3).Value = DGPurchase.Rows(j).Cells(2).Value
                        i += 1
                    End If
                Next
                DGPurchase.Rows.Clear()
                Me.Close()
                .ShowDialog()
            End With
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
    Private Sub FrmBarcodeSelect_Load(sender As Object, e As EventArgs) Handles Me.Load
        btnPrint.BackgroundImage = My.Resources.sale_credit_sale
        DesignDGV(DGPurchase)
    End Sub
End Class