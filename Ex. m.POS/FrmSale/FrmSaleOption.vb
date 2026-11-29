Imports System.Data.SQLite

Public Class FrmSaleOption
    Dim UC_Sale As UCSale = New UCSale
    Private Sub btnDiscount_Click(sender As Object, e As EventArgs) Handles btnDiscount.Click
        Me.Close()
        FrmSaleDiscount.ShowDialog()
    End Sub

    Private Sub btnCrdSale_Click(sender As Object, e As EventArgs) Handles btnCrdSale.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.F7)
    End Sub

    Private Sub btnOrder_Click(sender As Object, e As EventArgs) Handles btnOrder.Click
        Me.Close()
        FrmAddServices.ShowDialog()
    End Sub

    Private Sub btnBank_Click(sender As Object, e As EventArgs) Handles btnBank.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.F11)
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Me.Close()
        FrmSelectVrSetup.ShowDialog()
    End Sub

    Private Sub btnTras_Click(sender As Object, e As EventArgs) Handles btnTras.Click
        If ps_Transfer = 0 Then
            MsgBox("Not Allowed!")
            Me.Close()
            Exit Sub
        End If
        With FrmSale_Tran_Usg_Dmg
            .ChkTrnPrice.Visible = True
            .Text = "ပြောင်းရွှေ့ရန်"
            .cboToStore.Visible = True
            .Label1.Visible = True
            Me.Close()
            .ShowDialog()
        End With
    End Sub

    Private Sub btnUsed_Click(sender As Object, e As EventArgs) Handles btnUsed.Click
        With FrmSale_Tran_Usg_Dmg
            .ChkTrnPrice.Visible = False
            .Text = "အသုံးစာရင်းသွင်းရန်"
            .cboToStore.Visible = False
            .Label1.Visible = False
            Me.Close()
            .ShowDialog()
        End With
    End Sub

    Private Sub btnDmg_Click(sender As Object, e As EventArgs) Handles btnDmg.Click
        With FrmSale_Tran_Usg_Dmg
            .ChkTrnPrice.Visible = False
            .Text = "အပျက်စာရင်းသွင်းရန် "
            .cboToStore.Visible = False
            .Label1.Visible = False
            Me.Close()
            .ShowDialog()
        End With
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnHome_Click(sender As Object, e As EventArgs) Handles btnHome.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.F1)
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.F2)
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.F3)
    End Sub

    Private Sub btnDraft_Click(sender As Object, e As EventArgs) Handles btnDraft.Click
        If ps_Draft = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Me.Close()
        UC_Sale.Action_Sale(Keys.F8)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ps_Order = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Me.Close()
        UC_Sale.Order()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.Escape)
    End Sub
End Class