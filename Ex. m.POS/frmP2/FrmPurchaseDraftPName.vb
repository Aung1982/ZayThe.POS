Public Class FrmPurchaseDraftPName
    Private Sub FrmSaleSdraftCName_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtSearch.Text = ""
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        Select Case e.KeyData
            Case Keys.Enter

                Me.Close()
        End Select
    End Sub

    Private Sub FrmSaleSdraftCName_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtSearch.Text = txtSearch.Text.Trim
        txtSearch.Text = txtSearch.Text.Replace(vbCrLf, " ")
        txtSearch.Text = txtSearch.Text.Replace("'", "")
        txtSearch.Text = txtSearch.Text.Replace("""", "")
    End Sub
End Class