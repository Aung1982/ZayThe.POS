Public Class FrmSetRntRmk
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub FrmSetRntRmk_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        txtRmk.Text = ""
    End Sub

    Private Sub txtRmk_KeyDown(sender As Object, e As KeyEventArgs) Handles txtRmk.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Me.Close()
        End Select
    End Sub
End Class