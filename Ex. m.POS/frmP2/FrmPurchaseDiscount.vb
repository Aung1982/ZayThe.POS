Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class FrmPurchaseDiscount
    Dim UC_Purchase As UC_P2 = New UC_P2
    Dim UC_PurchaseDraft As UC_PDraft2 = New UC_PDraft2
    Private _toolTip As New ToolTip()
    Public Shared SetBank As Boolean
    Private isDisKDownAmt As Double
    Private isDiscountKDownAmt As Double
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info

        _toolTip.SetToolTip(txtDiscount, "ENTER (Set Discount),F1 (Purchase Not Print),F2 (Purchase and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
        _toolTip.SetToolTip(txtDisP, "ENTER (Set Discount),F1 (Purchase Not Print),F2 (Purchase and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
    End Sub
    Private Sub txtDiscount_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.F11
                UC_Purchase.Action_Purchase(Keys.F11)
                Me.Close()
            Case Keys.F1
                UC_Purchase.Action_Purchase(Keys.F1)
                Me.Close()
            Case Keys.F2
                UC_Purchase.Action_Purchase(Keys.F2)
                Me.Close()
            Case Keys.F7
                UC_Purchase.Action_Purchase(Keys.F7)
                Me.Close()
            Case Keys.Enter
                DisKeyDown()
                Me.Close()
        End Select
    End Sub
    Private Function ChkDisSet() As Boolean
        Dim D_Amt As Double = ChangeNumber(txtDiscount.Text)
        Dim Dp_Amt As Double = ChangeNumber(txtDisP.Text)
        If D_Amt <> isDiscountKDownAmt Or Dp_Amt <> isDisKDownAmt Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub DisKeyDown()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
        isDiscountKDownAmt = Discount_
        Dim DisRate As Double = 0
        DisRate = (100 * Discount_) / SubTotal_
        For i As Integer = 0 To UC_P2.dt_Src.Rows.Count - 1
            With UC_P2.dt_Src.Rows(i)
                Dim d_s As Double = (.Item("BPrice") * DisRate) / 100
                .Item("BDis") = d_s
                .Item("Total") = (.Item("BPrice") - d_s) * (.Item("Qty"))
                .Item("SPD1") = d_s * (.Item("Qty"))
            End With
        Next
        UC_Purchase.AddingToDgv()
    End Sub
    Private Sub txtDisP_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDisP.KeyDown
        Select Case e.KeyData
            Case Keys.F11
                UC_Purchase.Action_Purchase(Keys.F11)
                Me.Close()
            Case Keys.F1
                UC_Purchase.Action_Purchase(Keys.F1)
                Me.Close()
            Case Keys.F2 'Keys.F4,
                UC_Purchase.Action_Purchase(Keys.F2)
                Me.Close()
            Case Keys.F7
                UC_Purchase.Action_Purchase(Keys.F7)
                Me.Close()
            Case Keys.Enter
                DisPKeyDown()
                Me.Close()
        End Select
    End Sub
    Private Sub DisPKeyDown()
        Dim Discount_ As Double = 0
        Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        isDisKDownAmt = DisRate
        For i As Integer = 0 To UC_P2.dt_Src.Rows.Count - 1
            With UC_P2.dt_Src.Rows(i)
                Dim d_s As Double = (.Item("BPrice") * DisRate) / 100
                .Item("BDis") = d_s
                .Item("Total") = (.Item("BPrice") - d_s) * (.Item("Qty"))
                .Item("SPD1") = d_s * (.Item("Qty"))
            End With
        Next
        UC_Purchase.AddingToDgv()
    End Sub

    Private Sub FrmPurchaseDiscount_Load(sender As Object, e As EventArgs) Handles Me.Load
        isDisKDownAmt = 0
        isDiscountKDownAmt = 0
    End Sub
End Class