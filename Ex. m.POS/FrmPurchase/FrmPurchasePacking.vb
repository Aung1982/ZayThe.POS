Public Class FrmPurchasePacking
    Private Sub FrmPurchasePacking_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        txtPackQty.Text = "0"
        txtCoins.Text = "0"
        txtQty.Text = ""
        txtPackQty.Focus()
        txtPackQty.SelectAll()
    End Sub
    Private Sub txtPackSize_TextChanged(sender As Object, e As EventArgs) Handles txtPackSize.TextChanged, txtCoins.TextChanged, txtPackQty.TextChanged
        txtQty.Text = (ChangeNumber(txtPackSize.Text) * ChangeNumber(txtPackQty.Text)) + ChangeNumber(txtCoins.Text)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class