Public Class FrmSetDiscount
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If txtName.Text = "" And txtStore.Text = "" Then
            MsgBox("Unable to Edit!")
            Exit Sub
        End If
        If txtCatg.Text = "" Then
            MsgBox("Select Categores!")
            Exit Sub
        End If
        Dim Qrt_ As String = ""
        'If c_RtnDist = 1 Then Qrt_ = InsNoti(" Discount % ထည့်", LoginStore & ", Counter: " & LoginCounter & ". " & txtName.Text & ". ဆိုင်/ဆိုင်ခွဲ၊ " & txtStore.Text & ")") 'Prtn
        UCRtnEdit.U.SetDiscount_(txtName.Text, txtStore.Text, ChangeNumber(txtPrc1.Text),
                                 ChangeNumber(txtPrc2.Text), ChangeNumber(txtPrc3.Text), ChangeNumber(txtPrc4.Text),
                                 txtBCode.Text, Qrt_)
        Me.Close()
    End Sub

    Private Sub FrmSetDiscount_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
End Class