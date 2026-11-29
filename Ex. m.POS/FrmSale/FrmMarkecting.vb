Public Class FrmMarkecting
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

    End Sub
    Private Sub SvData()
        txtName.Text = txtName.Text.Trim
        txtName.Text = txtName.Text.Replace(vbCrLf, " ")
        txtName.Text = txtName.Text.Replace("'", "")
        txtName.Text = txtName.Text.Replace("""", "")

        If txtName.Text = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        End If

        Dim TblName As String = ""
        Dim Rnt As String = ""
        Dim Sq_Lite As String = ""
    End Sub

    Private Sub FrmMarkecting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
End Class