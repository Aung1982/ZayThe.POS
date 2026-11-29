Public Class FrmPCashSupplier
    Private Sub FrmPCashSupplier_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Button16.BackgroundImage = My.Resources.sale_credit_sale
        txtClrs()
    End Sub
    Private Sub txtClrs()
        txtName.Text = ""

    End Sub
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Me.Close()

    End Sub

    Private Sub FrmPCashSupplier_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtName.Text = txtName.Text.Trim
        txtName.Text = txtName.Text.Replace(vbCrLf, " ")
        txtName.Text = txtName.Text.Replace("'", "")
        txtName.Text = txtName.Text.Replace("""", "")

    End Sub
End Class