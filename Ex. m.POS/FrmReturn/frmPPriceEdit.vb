Public Class frmPPriceEdit
    Private Sub FrmPurchaseEdit_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        Dim CStd As Integer = ChangeNumber(txtCurStd.Text)
        If CStd > 0 Then
            lblSg1.Text = Std_Currency
        Else
            lblSg1.Text = "Ks"
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim O_Qty As Double = ChangeNumber(OrgQty.Text)
        Dim BPrice As Double = ChangeNumber(txtPrice.Text)
        Dim Cur_Std As Integer = ChangeNumber(txtCurStd.Text)
        UCPRtn.U.EditPurchase(O_Qty, BPrice, Cur_Std) ', "1")
        Me.Close()
        'End If
    End Sub

End Class