Imports System.Security.Policy

Public Class FrmSaleVrChange
    Dim UC_Sale As UCSale = New UCSale
    Public SaleDone As Boolean
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        calTotal()
    End Sub

    Private Sub txtCash_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCash.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Dim Cash As Double = ChangeNumber(txtCash.Text)
                Dim Total As Double = ChangeNumber(txtTotal.Text)
                If Cash >= Total Then
                    SaleDone = True
                    Me.Close()
                Else
                    MsgBox("Fill Amount")
                    Exit Sub
                End If
        End Select
    End Sub
    Private Sub calTotal()
        Dim SubTotal As Double = ChangeNumber(lblSubTotal.Text)
        Dim Discount As Double = ChangeNumber(txtDiscount.Text)
        Dim Total As Double = SubTotal - Discount
        Dim Cash As Double = ChangeNumber(txtCash.Text)
        txtTotal.Text = Tp(Total)
        If Cash >= Total Then
            txtChange.Text = Tp(Cash - Total)
        Else
            txtChange.Text = "0"
        End If
    End Sub
    Private Sub FrmSaleVrChange_Load(sender As Object, e As EventArgs) Handles Me.Load
        SaleDone = False
        txtCash.Focus()
        txtCash.SelectAll()
        txtOrgDis.Text = txtDiscount.Text
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Cash As Double = ChangeNumber(txtCash.Text)
        Dim Total As Double = ChangeNumber(txtTotal.Text)
        If Cash >= Total Then
            If x_VrIn3inRemark Then
                FrmVrInDeliRemark.ShowDialog()
            End If
            SaleDone = True
            Me.Close()
        Else
            MsgBox("Fill Amount")
            Exit Sub
        End If
    End Sub

    Private Sub DisKeyDown()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
        Dim DisRate As Double = 0
        UCSale.DoDisEnter = True
        DisRate = (100 * Discount_) / SubTotal_
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
        calTotal()
    End Sub
    Private Sub txtDiscount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DisKeyDown()
                txtCash.Focus()
        End Select
    End Sub
    Private Sub txtDiscountLostFocus(sender As Object, e As EventArgs) Handles txtDiscount.LostFocus
        Dim dis As Double = ChangeNumber(txtDiscount.Text)
        Dim o_dis As Double = ChangeNumber(txtOrgDis.Text)
        If dis <> o_dis Then
            'UCSale.DoDisByVr = True
        End If
        If dis > 0 Then
            DisKeyDown()
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        SaleDone = False
        Me.Close()
    End Sub
End Class