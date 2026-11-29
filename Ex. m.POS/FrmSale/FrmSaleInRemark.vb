Public Class FrmSaleInRemark
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Me.Close()
    End Sub

    Private Sub FrmSaleInRemark_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button16.BackgroundImage = My.Resources.sale_credit_sale
        txtRmk.Text = ""
    End Sub

    Private Sub FrmSaleInRemark_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtRmk.Text = txtRmk.Text.Trim
        txtRmk.Text = txtRmk.Text.Replace(vbCrLf, " ")
        txtRmk.Text = txtRmk.Text.Replace("'", "")
        txtRmk.Text = txtRmk.Text.Replace("""", "")

    End Sub
End Class