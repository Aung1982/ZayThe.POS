Public Class FrmFeedback
    Private Sub FrmFeedback_Load(sender As Object, e As EventArgs) Handles Me.Load
        btnCancel.BackgroundImage = My.Resources.sale_credit_sale
        btnSend.BackgroundImage = My.Resources.sale_credit_sale
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub btnSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        txtName.Text = txtName.Text.Trim
        txtName.Text = txtName.Text.Replace(vbCrLf, " ")
        txtName.Text = txtName.Text.Replace("'", "")
        txtName.Text = txtName.Text.Replace("""", "")

        Dim v_ As String = txtName.Text.Replace("/", "^")
        v_ = v_.Replace("+", "§")
        Try
            Dim Amt As Integer = 0
            Dim dt As DataTable
            Dim Qry_Login As String = "https://zaythe.shop/api/ControlRpt/SendFeedBack/" & RegKey &
                "/" & v_
            dt = Api_DtTable(Qry_Login)
            If dt.Rows().Count > 0 Then
                Amt = dt.Rows(0).Item("AID")
            Else
                Amt = 0
            End If
            If Amt = 1 Then
                MsgBox("Feedback Send!")
            Else
                MsgBox("Fails!")
            End If
        Catch ex As Exception
            Return
        End Try

        Me.Close()
    End Sub
End Class