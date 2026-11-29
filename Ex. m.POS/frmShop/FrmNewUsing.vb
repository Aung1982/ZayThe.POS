Public Class FrmNewUsing
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub FrmNewUsing_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
End Class