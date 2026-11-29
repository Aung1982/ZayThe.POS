Public Class FrmVrInDeliRemark
    Private Sub FrmVrInDeliRemark_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button16.BackgroundImage = My.Resources.sale_credit_sale
        txtDeliRmk.Text = x_VrIn3inRemarkStr
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Me.Close()
    End Sub

    Private Sub FrmVrInDeliRemark_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtDeliRmk.Text = txtDeliRmk.Text.Trim
        txtDeliRmk.Text = txtDeliRmk.Text.Replace(vbCrLf, " ")
        txtDeliRmk.Text = txtDeliRmk.Text.Replace("'", "")
        txtDeliRmk.Text = txtDeliRmk.Text.Replace("""", "")

        x_VrIn3inRemarkStr = txtDeliRmk.Text
    End Sub
End Class