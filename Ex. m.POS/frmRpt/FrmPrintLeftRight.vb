Public Class FrmPrintLeftRight
    Public Left_print As Integer

    Private Sub FrmPrintLeftRight_Load(sender As Object, e As EventArgs) Handles Me.Load
        Left_print = 0
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Left_print = 1
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Left_print = 2
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Left_print = 3
        Me.Close()
    End Sub
End Class