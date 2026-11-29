Imports Newtonsoft.Json.Linq

Public Class FrmPurchaseEdit

    'Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    Dim O_Qty As Double = ChangeNumber(txtPOrgQty.Text)
    '    Dim E_Qty As Double = ChangeNumber(txtQty.Text)
    '    Dim S_Qty As Double = ChangeNumber(txtStockQty.Text)
    '    If St_StockQtyNoSale = 0 Then
    '        If Intr_Condi = True Or SrvCloud = "f" Then
    '            If txtBCode.Text <> "" Then
    '                Dim BStr As String = txtBCode.Text
    '                Dim QStr As String = (O_Qty - E_Qty).ToString
    '                Dim pQtyStr As String = (O_Qty - E_Qty).ToString
    '                Dim SStr As String = txtStore.Text
    '                Dim pAidStr As String = txtpAID.Text
    '                Dim Str As String = GetID_to_String("SELECT  dbo.chk_pRtn_qty(N'" & BStr & "', '" & QStr & "', N'" & SStr & "','" & RegKey & "','" & pAidStr & "','" & pQtyStr & "','|') AS Result")
    '                If Str <> "" Then
    '                    MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
    '                    Exit Sub
    '                End If
    '            End If

    '        End If
    '        If (O_Qty - E_Qty) > S_Qty Then
    '            MsgBox("ဆိုင်လက်ကျန်အရေအတွက်ထက် အဝယ်ပြင်သောအရေအတွက်ကများနေပါသည်။ ပြင်မရပါ")
    '            txtQty.Focus()
    '            txtQty.SelectAll()
    '            Exit Sub
    '        End If
    '    End If

    '    If O_Qty = E_Qty Then
    '        MsgBox("အရေအတွက်တူနေပါသည် ပြင်မရပါ။")
    '        txtQty.Focus()
    '        txtQty.SelectAll()
    '        Exit Sub
    '    End If
    '    Dim DefQty As Double = O_Qty - E_Qty

    '    If E_Qty > O_Qty Then
    '        MsgBox("အဝယ်အရေအတွက်ထက် အဝယ်ပြင်သောအရေအတွက်ကများနေပါသည်။")
    '        txtQty.Focus()
    '        txtQty.SelectAll()
    '        Exit Sub
    '    Else
    '        Dim BPrice As Double = ChangeNumber(txtPrice.Text)
    '        Dim Cur_Std As Integer = ChangeNumber(txtCurStd.Text)
    '        UCPRtn.U.EditPurchase(E_Qty, BPrice, Cur_Std) ', "")
    '        Me.Close()
    '    End If
    'End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim O_Qty As Double = ChangeNumber(txtPOrgQty.Text)
        Dim E_Qty As Double = ChangeNumber(txtQty.Text)
        Dim S_Qty As Double = ChangeNumber(txtStockQty.Text)
        If St_StockQtyNoSale = 0 Then
            'If Intr_Condi = True Then
            If txtBCode.Text <> "" Then
                    'string BStr, string QStr,string SStr,string RegKey,string pAidStr,string pQtyStr
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("BStr") = txtBCode.Text
                    jsonObjectnew("QStr") = (O_Qty - E_Qty).ToString
                    jsonObjectnew("SStr") = txtStore.Text
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("pAidStr") = txtpAID.Text
                    jsonObjectnew("pQtyStr") = (O_Qty - E_Qty).ToString()
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Return/PurchaseEdit", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        Dim Str As String = responseDictnew("message").ToString()
                        If Str <> "" Then
                            MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                            Exit Sub
                        End If
                    End If
                End If
            End If
            If (O_Qty - E_Qty) > S_Qty Then
                MsgBox("ဆိုင်လက်ကျန်အရေအတွက်ထက် အဝယ်ပြင်သောအရေအတွက်ကများနေပါသည်။ ပြင်မရပါ")
                txtQty.Focus()
                txtQty.SelectAll()
                Exit Sub
            End If
        'End If

        If O_Qty = E_Qty Then
            MsgBox("အရေအတွက်တူနေပါသည် ပြင်မရပါ။")
            txtQty.Focus()
            txtQty.SelectAll()
            Exit Sub
        End If
        Dim DefQty As Double = O_Qty - E_Qty

        If E_Qty > O_Qty Then
            MsgBox("အဝယ်အရေအတွက်ထက် အဝယ်ပြင်သောအရေအတွက်ကများနေပါသည်။")
            txtQty.Focus()
            txtQty.SelectAll()
            Exit Sub
        Else
            Dim BPrice As Double = ChangeNumber(txtPrice.Text)
            Dim Cur_Std As Integer = ChangeNumber(txtCurStd.Text)
            UCPRtn.U.EditPurchase(E_Qty, BPrice, Cur_Std) ', "")
            Me.Close()
        End If
    End Sub

    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged
        If txtQty.Text <> "" Then
            Dim O_Qty As Double = ChangeNumber(txtPOrgQty.Text)
            Dim E_Qty As Double = ChangeNumber(txtQty.Text)
            txtRjQty.Text = O_Qty - E_Qty
        Else
            txtRjQty.Text = "0"
        End If
    End Sub

    Private Sub FrmPurchaseEdit_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        Dim Cur_Std As Integer = ChangeNumber(txtCurStd.Text)
        If Cur_Std > 0 Then
            lblRate.Visible = True
            txtCurRate.Visible = True
            Me.Height = 333
            'GrpStore.Height = 240
            Button1.Location = New Point(165, 254)
            lblRate.Text = Std_Currency & " ပေါက်ဈေး"
        Else
            lblRate.Visible = False
            txtCurRate.Visible = False
            Me.Height = 296
            'GrpStore.Height = 204
            Button1.Location = New Point(165, 218)
        End If
    End Sub
End Class