Public Class frmFindFix
    Dim Uc_InAmt As UCFix = New UCFix
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Dim Sq As String = " Where rKey = '" & RegKey & "'"
        'If cboStation.Text <> "" Then
        '    Sq = Sq & " and Store = N'" & cboStation.Text & "'"
        'End If
        'Uc_InAmt.ReportSellByDate(Sq & " and IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'")
        Uc_InAmt.FindFixedRecord(cboStation.Text, txtSDate.Text, txtEDate.Text)
        Me.Close()
    End Sub

    Private Sub frmFindFix_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
End Class