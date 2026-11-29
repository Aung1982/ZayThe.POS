
Public Class FrmSaleEdit

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim O_Qty As Double = ChangeNumber(OrgQty.Text)
        Dim E_Qty As Double = ChangeNumber(txtQty.Text)
        Dim DefQty As Double = O_Qty - E_Qty
        If E_Qty > O_Qty Then
            MsgBox("အရောင်းအရေအတွက်ထက် ပြင်သောအရေအတွက်ကများနေပါသည်။")
            txtQty.Focus()
            txtQty.SelectAll()
            Exit Sub
        Else
            UCSRtn.U.EditPurchase(E_Qty)
            Me.Close()
        End If
    End Sub

    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged, txtPrice.TextChanged
        Dim P_Price As Double = ChangeNumber(txtPrice.Text)
        Dim E_Qty As Double = ChangeNumber(txtQty.Text)
        txtAmt.Text = P_Price * E_Qty
    End Sub

    Private Sub FrmSaleEdit_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
End Class